using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Lyravoxen.Services;

// V438-P6: Day 2 cascade foundation. Shadow-only, generic evaluator for the four
// user scenarios. It never writes files, never changes cues, drafts or the library,
// and never grants projection or voice authority. No song, artist or VideoId is
// special-cased here.
internal enum SyncCascadeScenario
{
    RegisteredVerifiedSync,
    RegisteredIncompleteOrDriftedSync,
    RegisteredLyricMismatch,
    NoRegisteredLyric
}

internal enum SyncCascadeConfidenceBand { High, Medium, Low, Rejected }

internal sealed record SyncCascadeCue(double? Seconds, bool NeedsReview);

// One PreparationCache entry (or library record) as observed, read-only.
internal sealed record SyncCascadeRegistration(
    string? VideoId,
    string? SourceVideoId,
    bool ArtistMatches,
    int Availability,
    string? PlainText,
    IReadOnlyList<SyncCascadeCue>? Cues);

internal sealed record SyncCascadeRequest(
    string? RequestedVideoId,
    SyncCascadeRegistration? Registration,
    bool VisualOptOut = false,
    bool TextBudgetExhausted = false,
    string? ReferenceArrangementFeatures = null,
    IReadOnlyList<ArrangementCandidate>? ArrangementCandidates = null,
    IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>? ReferenceChroma = null,
    IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>? PlaybackChroma = null);

internal sealed record SyncCascadeChromaEvidence(
    bool Provided,
    string Status,
    string ReasonCode,
    int? DetectedSemitoneShift,
    int? GlobalPitchShift,
    double Score,
    double Margin);

internal sealed record SyncCascadeAssessment(
    SyncCascadeScenario Scenario,
    bool Quarantined,
    bool ExactVideoIdPreserved,
    int? DetectedSemitoneShift,
    double ConfidenceScore,
    SyncCascadeConfidenceBand ConfidenceBand,
    string DiagnosticReason,
    IReadOnlyList<string> SurfacedBlocks,
    IReadOnlyList<string> Plan,
    bool ArrangementRankerInvoked,
    ArrangementMatchResult? ArrangementRanking,
    SyncCascadeChromaEvidence Chroma,
    int LyricLineCount,
    int CueCount,
    int TimedCueCount,
    double TimedCoverage)
{
    public bool ProjectionAuthority => false;
    public bool VoiceAuthority => false;

    public string Format()
    {
        var inv = CultureInfo.InvariantCulture;
        return $"scenario={Scenario} quarantined={Quarantined} exact_video_id={ExactVideoIdPreserved} " +
            $"shift={(DetectedSemitoneShift.HasValue ? DetectedSemitoneShift.Value.ToString(inv) : "n/a")} " +
            $"confidence={ConfidenceScore.ToString("0.000", inv)} band={ConfidenceBand} " +
            $"reason={DiagnosticReason} blocks={(SurfacedBlocks.Count == 0 ? "none" : string.Join(",", SurfacedBlocks))} " +
            $"ranker={(ArrangementRankerInvoked ? ArrangementRanking?.Status.ToString() ?? "none" : "not_invoked")} " +
            $"chroma={Chroma.Status}:{Chroma.ReasonCode} lines={LyricLineCount} cues={CueCount} timed={TimedCueCount} " +
            $"coverage={TimedCoverage.ToString("0.000", inv)} projection_authority={ProjectionAuthority} voz={VoiceAuthority}";
    }
}

internal static class SyncCascadeV438
{
    // Mirrors LyricsAvailability: Library=0, Synced=1, PlainOnly=2, NotFound=3, ...
    internal const int AvailabilityLibrary = 0;
    internal const int AvailabilitySynced = 1;
    internal const double MinimumVerifiedCoverage = 0.90;
    internal const double HighConfidenceScore = 0.90;

    internal static readonly string[] EarlyPreparationCascade =
    {
        "metadata_title",
        "visual_ocr_when_available",
        "sung_equivalent_chroma_12_semitones",
        "manual_safe_fallback"
    };

    internal static readonly string[] ShadowRepairCascade =
    {
        "visual_ocr_when_available",
        "sung_equivalent_chroma_12_semitones",
        "manual_safe_fallback"
    };

    internal static readonly string[] MismatchQuarantinePlan =
    {
        "quarantine_registered_lyric",
        "safe_search_fallback",
        "manual_safe_fallback"
    };

    internal static int ToSignedSemitones(int globalPitchShift)
    {
        var normalized = ((globalPitchShift % 12) + 12) % 12;
        return normalized >= 6 ? normalized - 12 : normalized;
    }

    internal static SyncCascadeChromaEvidence EvaluateChroma(
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>? reference,
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>? playback)
    {
        if (reference is null || playback is null)
            return new SyncCascadeChromaEvidence(false, "NotProvided", "chroma_not_provided", null, null, 0d, 0d);
        // V438-P11 (real-audio finding): real YouTube audio starts or ends with silent
        // chroma frames, and a full song at the default 0.25 s hop exceeds the matcher's
        // 512-frame reference limit. Prepare both sequences generically before matching:
        // drop silent edges, tolerate bounded interior rests, and average consecutive
        // frames (same factor on both sides) until the reference fits the limit.
        var preparedReference = PrepareChromaForCascade(reference, out var referenceGroup);
        var preparedPlayback = PoolChroma(TrimSilentChromaEdges(playback), referenceGroup);
        // V438-P14 (real-audio calibration): full-mix worship audio carries a dense, nearly
        // flat chroma background, so raw cosine similarity stays around 0.87-0.92 even for
        // completely different songs and the margin between competing shifts collapses.
        // Quadratic peak sharpening (each bin squared, then L2-normalized) is generic DSP:
        // it is invariant to pitch-class rotation, keeps every value non-negative, and
        // suppresses the common background so unrelated songs fall under the unchanged
        // matcher thresholds while same-song alignments keep a clear margin.
        preparedReference = SharpenChromaContrast(preparedReference);
        preparedPlayback = SharpenChromaContrast(preparedPlayback);
        var result = TempoWarpedChromaSubsequenceMatcher.Match(preparedReference, preparedPlayback,
            new TempoWarpedChromaSubsequenceMatcher.Options(AllowBoundedReferenceRests: true));
        var status = result.Status switch
        {
            TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched => "Matched",
            TempoWarpedChromaSubsequenceMatcher.MatchStatus.Ambiguous => "Ambiguous",
            _ => "Abstain"
        };
        // A shift is only reported when the real matcher accepted the alignment.
        int? signed = result.Status == TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched
            ? ToSignedSemitones(result.GlobalPitchShift)
            : null;
        int? global = signed.HasValue ? result.GlobalPitchShift : null;
        return new SyncCascadeChromaEvidence(true, status, result.ReasonCode, signed, global,
            double.IsFinite(result.Score) ? Math.Clamp(result.Score, 0d, 1d) : 0d,
            double.IsFinite(result.Margin) ? Math.Clamp(result.Margin, 0d, 1d) : 0d);
    }

    private static bool IsSilentChroma(TempoWarpedChromaSubsequenceMatcher.ChromaFrame? frame) =>
        frame?.Values is null || frame.Values.Count == 0 || frame.Values.All(v => !(v > 0d));

    internal static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] TrimSilentChromaEdges(
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> frames)
    {
        var start = 0;
        var end = frames.Count - 1;
        while (start <= end && IsSilentChroma(frames[start])) start++;
        while (end >= start && IsSilentChroma(frames[end])) end--;
        var result = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame[Math.Max(0, end - start + 1)];
        for (var i = 0; i < result.Length; i++) result[i] = frames[start + i];
        return result;
    }

    internal static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] PoolChroma(
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> frames, int group)
    {
        if (group <= 1) return frames.ToArray();
        var result = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        for (var i = 0; i < frames.Count; i += group)
        {
            var end = Math.Min(frames.Count, i + group);
            var sum = new double[TempoWarpedChromaSubsequenceMatcher.PitchClassCount];
            for (var k = i; k < end; k++)
            {
                var values = frames[k]?.Values;
                if (values is null || values.Count != sum.Length) continue;
                for (var p = 0; p < sum.Length; p++)
                    if (double.IsFinite(values[p]) && values[p] > 0d) sum[p] += values[p];
            }
            var norm = Math.Sqrt(sum.Sum(v => v * v));
            if (norm > 1e-12)
                for (var p = 0; p < sum.Length; p++) sum[p] /= norm;
            else
                Array.Clear(sum);
            result.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(frames[i].TimeSeconds, sum));
        }
        return result.ToArray();
    }

    // V438-P14: u[i] = v[i]^2 for every pitch class, then L2 normalization. A frame whose
    // sharpened norm is below 1e-6 (or that is malformed) becomes a silent frame, which the
    // matcher already treats as a bounded rest. No thresholds of the matcher are changed.
    internal static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] SharpenChromaContrast(
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> frames)
    {
        var result = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame[frames.Count];
        for (var i = 0; i < result.Length; i++)
        {
            var frame = frames[i];
            var u = new double[TempoWarpedChromaSubsequenceMatcher.PitchClassCount];
            var values = frame?.Values;
            if (values is not null && values.Count == u.Length)
            {
                for (var p = 0; p < u.Length; p++)
                {
                    var v = values[p];
                    u[p] = double.IsFinite(v) && v > 0d ? v * v : 0d;
                }
                var norm = Math.Sqrt(u.Sum(x => x * x));
                if (norm >= 1e-6)
                    for (var p = 0; p < u.Length; p++) u[p] /= norm;
                else
                    Array.Clear(u);
            }
            result[i] = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(frame?.TimeSeconds ?? 0d, u);
        }
        return result;
    }

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] PrepareChromaForCascade(
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> reference, out int group)
    {
        var trimmed = TrimSilentChromaEdges(reference);
        group = Math.Max(1, (int)Math.Ceiling(trimmed.Length / (double)TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames));
        return PoolChroma(trimmed, group);
    }
    internal static SyncCascadeAssessment Evaluate(SyncCascadeRequest request)
    {
        request ??= new SyncCascadeRequest(null, null);
        var blocks = new List<string>();
        if (request.VisualOptOut) blocks.Add("visual_opt_out");
        if (request.TextBudgetExhausted) blocks.Add("text_budget_exhausted");

        var chroma = EvaluateChroma(request.ReferenceChroma, request.PlaybackChroma);

        var rankerInvoked = false;
        ArrangementMatchResult? ranking = null;
        if (!string.IsNullOrWhiteSpace(request.ReferenceArrangementFeatures) || request.ArrangementCandidates is not null)
        {
            rankerInvoked = true;
            ranking = ArrangementCandidateRanker.Rank(request.ReferenceArrangementFeatures, request.ArrangementCandidates);
        }

        var reg = request.Registration;
        var lines = SplitLines(reg?.PlainText);
        var cues = reg?.Cues ?? Array.Empty<SyncCascadeCue>();
        var timed = cues.Where(c => c is not null && c.Seconds.HasValue && double.IsFinite(c.Seconds.Value) && c.Seconds.Value >= 0).ToArray();
        var review = timed.Count(c => c.NeedsReview);
        var monotonic = true;
        for (var i = 1; i < timed.Length; i++)
            if (timed[i].Seconds!.Value < timed[i - 1].Seconds!.Value) { monotonic = false; break; }
        var coverage = lines.Length == 0 ? (timed.Length > 0 ? 1d : 0d) : Math.Min(1d, timed.Length / (double)lines.Length);
        var hasLyric = lines.Length > 0 || cues.Count > 0;

        SyncCascadeScenario scenario;
        string reason;
        bool quarantined = false;
        bool exact;

        if (string.IsNullOrEmpty(request.RequestedVideoId))
        {
            exact = false;
            if (hasLyric) { scenario = SyncCascadeScenario.RegisteredLyricMismatch; quarantined = true; reason = "requested_video_id_missing"; }
            else { scenario = SyncCascadeScenario.NoRegisteredLyric; reason = "requested_video_id_missing"; }
        }
        else if (reg is null || !hasLyric)
        {
            exact = reg is null || string.Equals(reg.VideoId, request.RequestedVideoId, StringComparison.Ordinal);
            scenario = SyncCascadeScenario.NoRegisteredLyric;
            reason = reg is null ? "no_registered_lyric" : "registered_entry_without_lyric";
            if (!exact) reason += ";cache_entry_other_video_ignored";
        }
        else if (!string.Equals(reg.VideoId, request.RequestedVideoId, StringComparison.Ordinal))
        {
            exact = false;
            scenario = SyncCascadeScenario.RegisteredLyricMismatch; quarantined = true;
            reason = "registered_video_id_mismatch";
        }
        else
        {
            exact = true;
            if (!string.IsNullOrEmpty(reg.SourceVideoId) &&
                !string.Equals(reg.SourceVideoId, request.RequestedVideoId, StringComparison.Ordinal))
            {
                scenario = SyncCascadeScenario.RegisteredLyricMismatch; quarantined = true;
                reason = "source_video_id_divergent";
            }
            else if (!reg.ArtistMatches)
            {
                scenario = SyncCascadeScenario.RegisteredLyricMismatch; quarantined = true;
                reason = "artist_matches_false";
            }
            else if (chroma.Provided && chroma.Status == "Abstain")
            {
                scenario = SyncCascadeScenario.RegisteredLyricMismatch; quarantined = true;
                reason = "chroma_alignment_rejected:" + chroma.ReasonCode;
            }
            else if (timed.Length == 0)
            {
                scenario = SyncCascadeScenario.RegisteredIncompleteOrDriftedSync;
                reason = "sync_missing_no_timed_cues";
            }
            else if (coverage < MinimumVerifiedCoverage)
            {
                scenario = SyncCascadeScenario.RegisteredIncompleteOrDriftedSync;
                reason = "sync_incomplete_low_coverage";
            }
            else if (!monotonic)
            {
                scenario = SyncCascadeScenario.RegisteredIncompleteOrDriftedSync;
                reason = "sync_drifted_non_monotonic_cues";
            }
            else if (review > 0)
            {
                scenario = SyncCascadeScenario.RegisteredIncompleteOrDriftedSync;
                reason = "sync_cues_need_review";
            }
            else if (chroma.Provided && chroma.Status == "Ambiguous")
            {
                scenario = SyncCascadeScenario.RegisteredIncompleteOrDriftedSync;
                reason = "chroma_alignment_ambiguous:" + chroma.ReasonCode;
            }
            else
            {
                scenario = SyncCascadeScenario.RegisteredVerifiedSync;
                reason = "registered_sync_verified_exact_video_id";
            }
        }

        var plan = scenario switch
        {
            SyncCascadeScenario.RegisteredVerifiedSync => new[] { "reuse_registered_sync_without_reprocessing" },
            SyncCascadeScenario.RegisteredIncompleteOrDriftedSync => ShadowRepairCascade,
            SyncCascadeScenario.RegisteredLyricMismatch => MismatchQuarantinePlan,
            _ => EarlyPreparationCascade
        };
        // Surface user opt-out and quota blocks; never bypass them. The visual step stays
        // listed but is marked as blocked by the user's own choice.
        if (request.VisualOptOut)
            plan = plan.Select(step => step == "visual_ocr_when_available" ? "visual_ocr_blocked_visual_opt_out" : step).ToArray();

        double confidence;
        SyncCascadeConfidenceBand band;
        if (quarantined || scenario == SyncCascadeScenario.RegisteredLyricMismatch)
        {
            confidence = 0d; band = SyncCascadeConfidenceBand.Rejected;
        }
        else if (chroma.Provided)
        {
            confidence = chroma.Score;
            band = chroma.Status switch
            {
                "Matched" => chroma.Score >= HighConfidenceScore ? SyncCascadeConfidenceBand.High : SyncCascadeConfidenceBand.Medium,
                "Ambiguous" => SyncCascadeConfidenceBand.Low,
                _ => SyncCascadeConfidenceBand.Rejected
            };
        }
        else if (scenario == SyncCascadeScenario.RegisteredVerifiedSync)
        {
            confidence = coverage; band = SyncCascadeConfidenceBand.Medium; // textual/timing coverage only, no acoustic proof yet
        }
        else if (scenario == SyncCascadeScenario.RegisteredIncompleteOrDriftedSync)
        {
            confidence = coverage * 0.5d; band = SyncCascadeConfidenceBand.Low;
        }
        else
        {
            confidence = 0d; band = SyncCascadeConfidenceBand.Rejected;
        }

        if (blocks.Count > 0) reason += ";" + string.Join(";", blocks);

        return new SyncCascadeAssessment(scenario, quarantined, exact, chroma.DetectedSemitoneShift,
            Math.Clamp(confidence, 0d, 1d), band, reason, blocks, plan, rankerInvoked, ranking, chroma,
            lines.Length, cues.Count, timed.Length, coverage);
    }

    // Read-only loader for a PreparationCache directory. Opens files with shared read
    // access only and selects the newest entry whose VideoId equals the requested one
    // exactly (case-sensitive). Returns null when no exact entry exists.
    internal static SyncCascadeRegistration? ReadRegistrationReadOnly(string? cacheDir, string? requestedVideoId,
        out int filesScanned, out int exactEntries)
    {
        filesScanned = 0; exactEntries = 0;
        if (string.IsNullOrWhiteSpace(cacheDir) || string.IsNullOrEmpty(requestedVideoId)) return null;
        string[] files;
        try
        {
            if (!Directory.Exists(cacheDir)) return null;
            files = Directory.GetFiles(cacheDir, "*.prep.json", SearchOption.TopDirectoryOnly);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { return null; }
        Array.Sort(files, StringComparer.Ordinal);
        SyncCascadeRegistration? best = null;
        var bestCreated = DateTime.MinValue;
        foreach (var file in files)
        {
            filesScanned++;
            try
            {
                var info = new FileInfo(file);
                if (info.Length <= 0 || info.Length > 4 * 1024 * 1024) continue;
                using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var doc = JsonDocument.Parse(stream);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object) continue;
                var vid = Str(root, "VideoId");
                if (!string.Equals(vid, requestedVideoId, StringComparison.Ordinal)) continue;
                exactEntries++;
                var created = info.LastWriteTimeUtc;
                if (Str(root, "CreatedAtUtc") is { } c && DateTime.TryParse(c, CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed))
                    created = parsed;
                if (best is not null && created < bestCreated) continue;
                var cues = new List<SyncCascadeCue>();
                if (root.TryGetProperty("Cues", out var cueArr) && cueArr.ValueKind == JsonValueKind.Array)
                    foreach (var cue in cueArr.EnumerateArray())
                    {
                        if (cue.ValueKind != JsonValueKind.Object) continue;
                        double? seconds = null;
                        if (cue.TryGetProperty("Seconds", out var s) && s.ValueKind == JsonValueKind.Number && s.TryGetDouble(out var sv)) seconds = sv;
                        var needsReview = cue.TryGetProperty("NeedsReview", out var nr) && nr.ValueKind == JsonValueKind.True;
                        cues.Add(new SyncCascadeCue(seconds, needsReview));
                    }
                var availability = root.TryGetProperty("Availability", out var av) && av.ValueKind == JsonValueKind.Number && av.TryGetInt32(out var avn) ? avn : -1;
                var artistMatches = !(root.TryGetProperty("ArtistMatches", out var am) && am.ValueKind == JsonValueKind.False);
                best = new SyncCascadeRegistration(vid, Str(root, "SourceVideoId"), artistMatches, availability, Str(root, "PlainText"), cues);
                bestCreated = created;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException)
            {
            }
        }
        return best;
    }

    private static string? Str(JsonElement root, string name) =>
        root.TryGetProperty(name, out var el) && el.ValueKind == JsonValueKind.String ? el.GetString() : null;

    internal static string[] SplitLines(string? text) =>
        (text ?? "").Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
