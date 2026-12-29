using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

// A reference must have passed the existing exact validated profile gate before
// entering this planner. This pure method never claims acoustic validation.
internal enum SavedTimelineAuditDisposition { Preserve, RepairSelective, RebuildTiming, ReidentifyComposition, Uncertain, CompleteMissingTiming }
internal sealed record SavedTimelineRepairChange(int CueIndex, double OriginalSeconds, double ProposedSeconds);
internal sealed record SavedTimelineRepairPlan(bool IsComparable, string ReasonCode,
    IReadOnlyList<LyricCue> Candidate, IReadOnlyList<SavedTimelineRepairChange> Changes,
    int PreservedCount, int UncertainCount)
{
    public bool RequiresReview => !IsComparable || Changes.Count > 0 || UncertainCount > 0;
    public bool CanApplyAutomatically => false;
    // This is a route recommendation, not a validation or permission to save.
    public SavedTimelineAuditDisposition Disposition => !IsComparable
        ? ReasonCode switch
        {
            "lyrics_occurrence_mismatch" => SavedTimelineAuditDisposition.ReidentifyComposition,
            "saved_occurrences_missing" => SavedTimelineAuditDisposition.CompleteMissingTiming,
            _ => SavedTimelineAuditDisposition.Uncertain
        }
        : UncertainCount > 0 ? SavedTimelineAuditDisposition.Uncertain
        : Changes.Count == 0 ? SavedTimelineAuditDisposition.Preserve
        : PreservedCount == 0 ? SavedTimelineAuditDisposition.RebuildTiming
        : SavedTimelineAuditDisposition.RepairSelective;
}

internal static class SavedTimelineSelectiveRepair
{
    // Conservative diagnostic thresholds; not calibrated acoustic acceptance.
    internal const double PreserveToleranceSeconds = 0.35;
    internal const double RepairThresholdSeconds = 0.75;
    internal const int MaximumItems = 5000;

    // Promote only a correction derived from an already validated, exact YouTube profile.
    // A new model output or a conflicting manual cue never qualifies here.
    internal static bool TryBuildExactValidatedYouTubeRepair(LibraryVideo video, SyncProfile profile,
        double measuredDurationSeconds, out IReadOnlyList<LyricCue> corrected)
    {
        corrected = Array.Empty<LyricCue>();
        // Explicit null collections from damaged/legacy JSON are not empty
        // validated data. Reject before dereferencing or creating any draft.
        if (video is null || profile is null || video.Cues is null ||
            video.Sections is null || video.ExecutionOrder is null ||
            video.TimelineAdjustments is null || profile.Words is null ||
            video.IsOffline || string.IsNullOrWhiteSpace(video.VideoId) ||
            string.IsNullOrWhiteSpace(video.FullLyrics) || video.TimelineAdjustments.Count != 0 ||
            profile.ExpectedWordCount <= 0 || profile.Words.Count != profile.ExpectedWordCount ||
            !SyncProfileStore.IsExactValidatedSourceVideoProfile(profile,
                SyncProfileStore.BuildCompositionKey(video.TrackName, video.Artist, video.Composer),
                video.VideoId, measuredDurationSeconds, SyncProfileStore.ComputeLyricsRevision(video.FullLyrics)))
            return false;
        var plan = Plan(video.Cues, profile.Words.OrderBy(word => word.StartSeconds).ToArray(), measuredDurationSeconds);
        if (!plan.IsComparable || plan.UncertainCount != 0 || plan.Changes.Count == 0 ||
            plan.Changes.Any(change => video.Cues[change.CueIndex].IsManual))
            return false;
        var result = plan.Candidate.Select(LyricsPreviewService.CopyCue).ToArray();
        foreach (var change in plan.Changes)
        {
            var cue = result[change.CueIndex];
            // Derivation from a previously validated profile, not new acoustic confidence.
            cue.NeedsReview = false;
            cue.IsManual = false;
        }
        if (!result.All(CueTimeline.IsAutomaticProjectionEligible)) return false;
        corrected = Array.AsReadOnly(result);
        return true;
    }

    // Build a review-only completion from the complete canonical plain lyric and
    // an already validated exact profile. No newly inferred timestamps, no save.
    // Structured records require explicit persisted occurrence/card identity;
    // legacy records keep the unique plain-line route.
    internal static bool TryBuildExactValidatedMissingTimingCandidate(LibraryVideo video, SyncProfile profile,
        double measuredDurationSeconds, out IReadOnlyList<LyricCue> completed)
    {
        completed = Array.Empty<LyricCue>();
        // Explicit null collections from damaged/legacy JSON are not empty
        // validated data. Reject before dereferencing or creating any draft.
        if (video is null || profile is null || video.Cues is null ||
            video.Sections is null || video.ExecutionOrder is null ||
            video.TimelineAdjustments is null || profile.Words is null ||
            video.IsOffline || string.IsNullOrWhiteSpace(video.VideoId) ||
            string.IsNullOrWhiteSpace(video.FullLyrics) || video.TimelineAdjustments.Count != 0 ||
            profile.ExpectedWordCount <= 0 || profile.Words.Count != profile.ExpectedWordCount ||
            !SyncProfileStore.IsExactValidatedSourceVideoProfile(profile,
                SyncProfileStore.BuildCompositionKey(video.TrackName, video.Artist, video.Composer),
                video.VideoId, measuredDurationSeconds, SyncProfileStore.ComputeLyricsRevision(video.FullLyrics)))
            return false;
        var words = profile.Words.OrderBy(word => word.StartSeconds).ToArray();
        var plan = Plan(video.Cues, words, measuredDurationSeconds);
        // Explicit persisted card identities can resolve lexical ambiguity, but
        // a guessed identity or an incomplete reference can never do so.
        // Partial persisted structure cannot safely fall back to plain-line
        // recovery: missing occurrence/card identity must be repaired explicitly.
        if ((video.Sections.Count > 0) != (video.ExecutionOrder.Count > 0))
            return false;
        if (video.Sections.Count > 0 && video.ExecutionOrder.Count > 0)
        {
            if (plan.Disposition != SavedTimelineAuditDisposition.CompleteMissingTiming &&
                plan.ReasonCode != "saved_occurrences_ambiguous") return false;
            return TryBuildStructuredCompletion(video, words, out completed);
        }
        if (plan.Disposition != SavedTimelineAuditDisposition.CompleteMissingTiming) return false;

        var lines = video.FullLyrics.Replace("\r", "").Split('\n')
            .Select(line => line.Trim()).Where(line => line.Length > 0).ToArray();
        if (lines.Length <= video.Cues.Count || lines.Length > MaximumItems ||
            lines.Any(line => line.StartsWith("[", StringComparison.Ordinal) &&
                line.EndsWith("]", StringComparison.Ordinal))) return false;

        var result = new List<LyricCue>(lines.Length);
        var position = 0;
        var savedIndex = 0;
        foreach (var line in lines)
        {
            var normalized = LyricsPreviewService.Normalize(line);
            var tokens = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0 || tokens.Length > words.Length - position) return false;
            var start = words[position].StartSeconds;
            foreach (var token in tokens)
                if (!string.Equals(token, LyricsPreviewService.Normalize(words[position++].Text),
                    StringComparison.Ordinal)) return false;

            if (savedIndex < video.Cues.Count &&
                string.Equals(normalized, LyricsPreviewService.Normalize(video.Cues[savedIndex].Text),
                    StringComparison.Ordinal))
            {
                var old = video.Cues[savedIndex++];
                if (Math.Abs(old.Seconds - start) > PreserveToleranceSeconds ||
                    old.NeedsReview && !old.IsManual) return false;
                result.Add(LyricsPreviewService.CopyCue(old));
            }
            else
            {
                // No guessed section/occurrence metadata; review must resolve it
                // before the existing transactional persistence path can be used.
                result.Add(new LyricCue { Text = line, Seconds = start, NeedsReview = true });
            }
        }
        if (position != words.Length || savedIndex != video.Cues.Count ||
            result.Count <= video.Cues.Count) return false;
        for (var i = 1; i < result.Count; i++)
            if (result[i].Seconds <= result[i - 1].Seconds) return false;
        completed = result.AsReadOnly();
        return true;
    }

    // Expand only the existing persisted structure, preserving its exact
    // section/occurrence/card identities. No section or repetition is inferred.
    private static bool TryBuildStructuredCompletion(LibraryVideo video, IReadOnlyList<WordCue> words,
        out IReadOnlyList<LyricCue> completed)
    {
        completed = Array.Empty<LyricCue>();
        if (video.Sections.Count > MaximumItems || video.ExecutionOrder.Count > MaximumItems)
            return false;
        var source = LyricsStructureAnalyzer.Analyze(video.FullLyrics);
        if (source.Sections.Count != video.Sections.Count) return false;
        var sections = new Dictionary<string, LyricsSectionBlock>(StringComparer.Ordinal);
        foreach (var section in video.Sections)
        {
            if (section is null || string.IsNullOrWhiteSpace(section.SectionId) ||
                section.Lines.Count == 0 || section.Lines.Count > MaximumItems ||
                !sections.TryAdd(section.SectionId, section)) return false;
            var canonical = source.Sections.FirstOrDefault(item => item.SectionId == section.SectionId);
            if (canonical is null || !canonical.Lines.Select(LyricsPreviewService.Normalize)
                    .SequenceEqual(section.Lines.Select(LyricsPreviewService.Normalize), StringComparer.Ordinal))
                return false;
        }
        var keys = new HashSet<(string SectionId, int Occurrence)>();
        var usedSections = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<LyricCue>();
        var position = 0;
        var savedIndex = 0;
        foreach (var occurrence in video.ExecutionOrder)
        {
            if (occurrence is null || occurrence.OccurrenceIndex <= 0 ||
                !sections.TryGetValue(occurrence.SectionId, out var section) ||
                !keys.Add((occurrence.SectionId, occurrence.OccurrenceIndex))) return false;
            usedSections.Add(section.SectionId);
            var starts = occurrence.LineOrder.Count == 0
                ? Enumerable.Range(0, section.Lines.Count).ToArray()
                : occurrence.LineOrder.ToArray();
            if (starts.Length > section.Lines.Count ||
                starts.Any(start => start < 0 || start >= section.Lines.Count) ||
                starts.Distinct().Count() != starts.Length) return false;
            var sorted = starts.OrderBy(start => start).ToArray();
            if (sorted[0] != 0) return false;
            var width = sorted.Length > 1 ? sorted[1] : section.Lines.Count;
            if (width is < 1 or > 10 ||
                sorted.Where((start, i) => start != i * width).Any() ||
                section.Lines.Count - sorted[^1] > width) return false;

            foreach (var start in starts)
            {
                var text = string.Join(Environment.NewLine, section.Lines.Skip(start).Take(width));
                var normalized = LyricsPreviewService.Normalize(text);
                var tokens = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length == 0 || tokens.Length > words.Count - position || result.Count >= MaximumItems)
                    return false;
                var seconds = words[position].StartSeconds;
                foreach (var token in tokens)
                    if (!string.Equals(token, LyricsPreviewService.Normalize(words[position++].Text),
                            StringComparison.Ordinal)) return false;

                if (savedIndex < video.Cues.Count &&
                    video.Cues[savedIndex].SectionId == section.SectionId &&
                    video.Cues[savedIndex].OccurrenceIndex == occurrence.OccurrenceIndex &&
                    video.Cues[savedIndex].SourceLineIndex == start)
                {
                    var old = video.Cues[savedIndex++];
                    if (LyricsPreviewService.Normalize(old.Text) != normalized ||
                        Math.Abs(old.Seconds - seconds) > PreserveToleranceSeconds ||
                        old.NeedsReview && !old.IsManual) return false;
                    result.Add(LyricsPreviewService.CopyCue(old));
                }
                else
                    result.Add(new LyricCue { Text = text, Seconds = seconds, NeedsReview = true,
                        SectionId = section.SectionId, OccurrenceIndex = occurrence.OccurrenceIndex,
                        SourceLineIndex = start });
            }
        }
        if (usedSections.Count != sections.Count || position != words.Count || savedIndex != video.Cues.Count ||
            result.Count <= video.Cues.Count) return false;
        for (var i = 1; i < result.Count; i++)
            if (result[i].Seconds <= result[i - 1].Seconds) return false;
        completed = result.AsReadOnly();
        return true;
    }

    // Recover a complete initial timeline from an already validated exact
    // profile, without the arbitrary word-count chunks of the legacy adapter.
    // Existing saved cues are never replaced by this initialization route.
    internal static bool TryBuildCoverageOrCombinedCandidate(LibraryVideo video, SyncProfile profile,
        double measuredDurationSeconds, out IReadOnlyList<LyricCue> completed)
    {
        if (TryBuildExactValidatedMissingTimingCandidate(video, profile, measuredDurationSeconds, out completed))
            return true;
        var mixed = CombinedExactTimelineRepair.Plan(video, profile, measuredDurationSeconds);
        completed = mixed?.Cues ?? Array.Empty<LyricCue>();
        return mixed is not null;
    }

    internal static bool TryBuildExactValidatedInitialTimeline(LibraryVideo video, SyncProfile profile,
        double measuredDurationSeconds, out IReadOnlyList<LyricCue> initial)
    {
        initial = Array.Empty<LyricCue>();
        if (video is null || video.Cues is null || video.Cues.Count != 0 ||
            !TryBuildExactValidatedMissingTimingCandidate(video, profile,
                measuredDurationSeconds, out var candidate)) return false;
        var result = candidate.Select(LyricsPreviewService.CopyCue).ToArray();
        foreach (var cue in result) cue.NeedsReview = false;
        if (!result.All(CueTimeline.IsAutomaticProjectionEligible)) return false;
        initial = Array.AsReadOnly(result);
        return true;
    }

    internal static SavedTimelineRepairPlan Plan(IReadOnlyList<LyricCue>? saved,
        IReadOnlyList<WordCue>? reference, double durationSeconds)
    {
        static SavedTimelineRepairPlan Abstain(string reason) =>
            new(false, reason, Array.Empty<LyricCue>(), Array.Empty<SavedTimelineRepairChange>(), 0, 0);
        if (saved is null || reference is null || saved.Count > MaximumItems ||
            reference.Count is < 1 or > MaximumItems || !double.IsFinite(durationSeconds) || durationSeconds <= 0)
            return Abstain("invalid_input");
        double last = -1;
        foreach (var cue in saved)
        {
            if (cue is null || !double.IsFinite(cue.Seconds) || cue.Seconds < 0 ||
                cue.Seconds <= last || cue.Seconds > durationSeconds || string.IsNullOrWhiteSpace(cue.Text))
                return Abstain("saved_timeline_invalid");
            last = cue.Seconds;
        }
        last = -1;
        foreach (var word in reference)
        {
            if (word is null || !word.IsValid || word.Confidence < 0.82 ||
                word.StartSeconds <= last || word.EndSeconds > durationSeconds + 0.05 ||
                LyricsPreviewService.Normalize(word.Text).Split(' ', StringSplitOptions.RemoveEmptyEntries).Length != 1)
                return Abstain("reference_timeline_invalid");
            last = word.StartSeconds;
        }
        if (saved.Count == 0) return Abstain("saved_occurrences_missing");

        // Detect a strict ordered subset of complete saved phrases first.
        // An omitted phrase is not evidence of a different composition.
        // Use earliest and latest feasible non-overlapping phrase positions;
        // ambiguity in repeated refrains must not authorize a repair.
        var tokensByCue = saved.Select(cue => LyricsPreviewService.Normalize(cue.Text)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToArray();
        var referenceTokens = reference.Select(word => LyricsPreviewService.Normalize(word.Text)).ToArray();
        var savedTokenCount = tokensByCue.Sum(tokens => tokens.Length);
        if (savedTokenCount < referenceTokens.Length && tokensByCue.All(tokens => tokens.Length > 0))
        {
            bool MatchesAt(string[] tokens, int start)
            {
                for (var k = 0; k < tokens.Length; k++)
                    if (!string.Equals(tokens[k], referenceTokens[start + k], StringComparison.Ordinal)) return false;
                return true;
            }
            var earliest = new int[tokensByCue.Length];
            var latest = new int[tokensByCue.Length];
            var cursor = 0;
            var subset = true;
            for (var i = 0; i < tokensByCue.Length; i++)
            {
                var tokens = tokensByCue[i];
                while (cursor <= referenceTokens.Length - tokens.Length && !MatchesAt(tokens, cursor)) cursor++;
                if (cursor > referenceTokens.Length - tokens.Length) { subset = false; break; }
                earliest[i] = cursor;
                cursor += tokens.Length;
            }
            if (subset)
            {
                cursor = referenceTokens.Length;
                for (var i = tokensByCue.Length - 1; i >= 0; i--)
                {
                    var tokens = tokensByCue[i];
                    var start = cursor - tokens.Length;
                    while (start >= 0 && !MatchesAt(tokens, start)) start--;
                    if (start < 0) { subset = false; break; }
                    latest[i] = start;
                    cursor = start;
                }
                if (subset)
                    return Abstain(earliest.SequenceEqual(latest)
                        ? "saved_occurrences_missing"
                        : "saved_occurrences_ambiguous");
            }
        }

        // Full ordered token sequence must match exactly. No fuzzy text match,
        // partial matching or repeated chorus reassignment is permitted.
        var starts = new double[saved.Count];
        var position = 0;
        for (var i = 0; i < saved.Count; i++)
        {
            var tokens = LyricsPreviewService.Normalize(saved[i].Text).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0 || tokens.Length > reference.Count - position)
                return Abstain("lyrics_occurrence_mismatch");
            starts[i] = reference[position].StartSeconds;
            foreach (var token in tokens)
                if (!string.Equals(token, LyricsPreviewService.Normalize(reference[position++].Text), StringComparison.Ordinal))
                    return Abstain("lyrics_occurrence_mismatch");
        }
        if (position != reference.Count) return Abstain("lyrics_occurrence_mismatch");

        var proposed = saved.Select(LyricsPreviewService.CopyCue).ToArray();
        var changes = new List<SavedTimelineRepairChange>();
        var preserved = 0;
        var uncertain = 0;
        for (var i = 0; i < saved.Count; i++)
        {
            var error = Math.Abs(saved[i].Seconds - starts[i]);
            if (error <= PreserveToleranceSeconds)
            {
                if (saved[i].NeedsReview && !saved[i].IsManual) uncertain++;
                else preserved++;
                continue;
            }
            if (error < RepairThresholdSeconds)
            {
                uncertain++;
                continue;
            }
            changes.Add(new(i, saved[i].Seconds, starts[i]));
            proposed[i].Seconds = starts[i];
            // The candidate is not a human correction or an approved timeline.
            proposed[i].NeedsReview = true;
            proposed[i].IsManual = false;
            proposed[i].Confidence = null;
        }
        for (var i = 1; i < proposed.Length; i++)
            if (proposed[i].Seconds <= proposed[i - 1].Seconds)
                return Abstain("repair_crosses_preserved_boundary");
        return new(true, changes.Count > 0 ? "selective_repair_candidate" :
            uncertain > 0 ? "uncertain_saved_timing" : "saved_timing_preserved",
            proposed, changes, preserved, uncertain);
    }
}

// Bounded session deduplication, used on the UI dispatcher. A full cache
// must not permanently exclude new recordings during a long session.
internal sealed class SavedTimelineAuditDedup
{
    private readonly int _capacity;
    private readonly Dictionary<string, (string Fingerprint, long Sequence)> _items = new(StringComparer.Ordinal);
    private long _sequence;

    internal SavedTimelineAuditDedup(int capacity = 200)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
    }

    internal bool TryStart(string key, string fingerprint)
    {
        if (_items.TryGetValue(key, out var existing) &&
            string.Equals(existing.Fingerprint, fingerprint, StringComparison.Ordinal))
        {
            _items[key] = (fingerprint, ++_sequence);
            return false;
        }

        if (_items.Count >= _capacity && !_items.ContainsKey(key))
            _items.Remove(_items.OrderBy(item => item.Value.Sequence).First().Key);
        _items[key] = (fingerprint, ++_sequence);
        return true;
    }

    internal void Forget(string key, string fingerprint)
    {
        if (_items.TryGetValue(key, out var existing) &&
            string.Equals(existing.Fingerprint, fingerprint, StringComparison.Ordinal))
            _items.Remove(key);
    }
}

// UI-dispatcher-owned single flight per recording/mode; pending is replaced by
// the latest request rather than joining a task using the previous revision.
internal sealed class SavedTimelineAuditCoalescer<T>
{
    private readonly HashSet<string> _running = new(StringComparer.Ordinal);
    private readonly Dictionary<string, T> _pending = new(StringComparer.Ordinal);
    internal bool TryBegin(string key, T request)
    {
        if (_running.Add(key)) return true;
        _pending[key] = request;
        return false;
    }
    internal bool Finish(string key, out T pending)
    {
        _running.Remove(key);
        return _pending.Remove(key, out pending!);
    }
    internal static string RevisionKey(LibraryVideo video) =>
        RecordingLyricsHoldStore.Fingerprint(video) + ":" +
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        {
            video.VideoId, video.IsOffline, video.Url, video.AudioContentHash,
            video.LyricsRevision, video.TrackName, video.Artist, video.Composer,
            video.Sections, video.ExecutionOrder, video.TimelineAdjustments
        })));

    // A stored duration is preliminary, never an observed player clock.
    // Return a count only for an exact, complete, review-only candidate.
    internal static int CountPreliminaryMissingCards(LibraryVideo video, SyncProfile profile) =>
        SavedTimelineSelectiveRepair.TryBuildExactValidatedMissingTimingCandidate(video, profile,
            profile.SourceDurationSeconds, out var draft) ? draft.Count - video.Cues.Count : 0;
}


// Immutable local review evidence; a diagnostic is never an approval or an applied repair.
// The caller must have passed the exact profile/real measured duration gate first.
internal static class SavedTimelineRepairJournal
{
    private const int MaxDocumentBytes = 16 * 1024 * 1024;
    internal sealed record Evidence(int SchemaVersion, string RecordingIdentity, string VideoId, string OriginalRevision,
        string OriginalFingerprint, string ProfileId, string ProfileLyricsRevision,
        string ReferenceHash, double MeasuredDurationSeconds, LibraryVideo Original,
        SavedTimelineRepairChange[] Changes, LyricCue[] Candidate, int PreservedCount, int UncertainCount,
        bool CanApplyAutomatically);

    // Missing coverage has a different shape from same-length time repair.
    // Store it separately and rederive it from the exact source before reuse.
    internal sealed record CoverageEvidence(int SchemaVersion, string OriginalHash,
        string ReferenceHash, double MeasuredDurationSeconds, LibraryVideo Original, LyricCue[] Candidate);

    private static string Hash<T>(T value) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value)));

    // Playback position is transient navigation state, not a lyric revision.
    // Keep all other persisted fields bound to the evidence; verify old journal
    // bytes with their original hash before comparing the normalized identity.
    private static LibraryVideo CoverageSnapshot(LibraryVideo video)
    {
        var snapshot = JsonSerializer.Deserialize<LibraryVideo>(JsonSerializer.SerializeToUtf8Bytes(video))
            ?? throw new InvalidDataException("Ficha original indisponível.");
        snapshot.LastPlaybackPositionSeconds = 0;
        return snapshot;
    }

    internal static string PreserveCompletion(string directory, LibraryVideo video, SyncProfile profile,
        double measuredDurationSeconds)
    {
        var original = CoverageSnapshot(video);
        if (!SavedTimelineSelectiveRepair.TryBuildCoverageOrCombinedCandidate(original, profile,
                measuredDurationSeconds, out var candidate))
            throw new InvalidDataException("Cobertura não comparável com perfil exato.");
        var evidence = new CoverageEvidence(1, Hash(original), Hash(profile),
            measuredDurationSeconds, original, candidate.Select(LyricsPreviewService.CopyCue).ToArray());
        return WriteImmutable(directory, "coverage-v1-", JsonSerializer.SerializeToUtf8Bytes(evidence));
    }

    internal static IReadOnlyList<LyricCue> BuildCompletionDraft(string path, LibraryVideo current,
        SyncProfile profile, double measuredDurationSeconds)
    {
        var bytes = ReadVerifiedBytes(path, "coverage-v1-");
        var evidence = JsonSerializer.Deserialize<CoverageEvidence>(bytes)
            ?? throw new InvalidDataException("Proposta de cobertura vazia.");
        if (evidence.SchemaVersion != 1 || evidence.Original is null || evidence.Candidate is null ||
            evidence.OriginalHash != Hash(evidence.Original) ||
            Hash(CoverageSnapshot(evidence.Original)) != Hash(CoverageSnapshot(current)) ||
            evidence.ReferenceHash != Hash(profile) || !double.IsFinite(measuredDurationSeconds) ||
            !double.IsFinite(evidence.MeasuredDurationSeconds) ||
            Math.Abs(evidence.MeasuredDurationSeconds - measuredDurationSeconds) > 0.05 ||
            !SavedTimelineSelectiveRepair.TryBuildCoverageOrCombinedCandidate(current, profile,
                measuredDurationSeconds, out var candidate) ||
            Hash(evidence.Candidate) != Hash(candidate.ToArray()))
            throw new InvalidDataException("Ficha ou referência mudou; proposta de cobertura preservada para auditoria.");
        return Array.AsReadOnly(candidate.Select(LyricsPreviewService.CopyCue).ToArray());
    }

    internal static string Preserve(string directory, LibraryVideo video, SyncProfile profile,
        double measuredDurationSeconds, SavedTimelineRepairPlan plan)
    {
        ArgumentNullException.ThrowIfNull(video);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(plan);
        // The upstream exact gate is different for source-video and local-audio profiles.
        // Preserve that distinction; a similar arrangement is never an exact audio identity.
        var identityMatches = video.IsOffline
            ? !string.IsNullOrWhiteSpace(video.AudioContentHash) &&
              string.Equals(video.AudioContentHash, profile.ArrangementFingerprint, StringComparison.Ordinal)
            : !string.IsNullOrWhiteSpace(video.VideoId) &&
              string.IsNullOrWhiteSpace(profile.ArrangementFingerprint) &&
              string.Equals(video.VideoId, profile.SourceVideoId, StringComparison.Ordinal);
        var knownDurationMatches = double.IsFinite(profile.SourceDurationSeconds) &&
            (video.IsOffline && profile.SourceDurationSeconds == 0 ||
             profile.SourceDurationSeconds > 0 &&
             Math.Abs(profile.SourceDurationSeconds - measuredDurationSeconds) <= 0.5);
        if (!plan.IsComparable || plan.Changes.Count == 0 || !identityMatches ||
            profile.Status != SyncProfileStatus.Validated ||
            !double.IsFinite(measuredDurationSeconds) || measuredDurationSeconds <= 0 ||
            !knownDurationMatches)
            throw new InvalidDataException("Proposta sem identidade/duração qualificada.");
        var identity = video.IsOffline ? "audio:" + video.AudioContentHash : "youtube:" + video.VideoId;
        var originalBytes = JsonSerializer.SerializeToUtf8Bytes(video);
        if (originalBytes.Length > MaxDocumentBytes)
            throw new InvalidDataException("Ficha excede o limite do diário.");
        var original = JsonSerializer.Deserialize<LibraryVideo>(originalBytes)
            ?? throw new InvalidDataException("Ficha original não pôde ser clonada.");
        var recalculated = SavedTimelineSelectiveRepair.Plan(original.Cues,
            profile.Words.OrderBy(word => word.StartSeconds).ToArray(), measuredDurationSeconds);
        if (!recalculated.IsComparable || recalculated.Changes.Count == 0 ||
            !recalculated.Changes.SequenceEqual(plan.Changes))
            throw new InvalidDataException("A ficha mudou desde a comparação; não gravar proposta antiga.");
        var evidence = new Evidence(2, identity, original.VideoId, original.LyricsRevision,
            RecordingLyricsHoldStore.Fingerprint(original), profile.ProfileId, profile.LyricsRevision,
            Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
            {
                profile.ProfileId, profile.CompositionKey, profile.SourceVideoId,
                profile.SourceDurationSeconds, profile.ArrangementFingerprint, profile.LyricsRevision, profile.Words
            }))), measuredDurationSeconds, original, recalculated.Changes.ToArray(),
            recalculated.Candidate.Select(LyricsPreviewService.CopyCue).ToArray(),
            recalculated.PreservedCount, recalculated.UncertainCount, false);
        return WriteImmutable(directory, "v2-", JsonSerializer.SerializeToUtf8Bytes(evidence));
    }

    private static string WriteImmutable(string directory, string prefix, byte[] bytes)
    {
        if (bytes.Length > MaxDocumentBytes)
            throw new InvalidDataException("Proposta excede o limite do diário.");
        // Content-addressed: recording ID, revision, all original metadata and
        // evidence are included; different recordings cannot replace one another.
        var digest = Convert.ToHexString(SHA256.HashData(bytes));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, prefix + digest + ".json");
        if (File.Exists(path))
        {
            VerifyExisting(path, bytes);
            return path;
        }
        if (Directory.EnumerateFiles(directory, prefix + "*.json").Take(2000).Count() >= 2000)
            throw new InvalidDataException("Diário de revisões cheio; exporte evidências sem apagar automaticamente.");
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 64 * 1024, FileOptions.WriteThrough))
            {
                output.Write(bytes);
                output.Flush(flushToDisk: true);
            }
            try { File.Move(temporary, path, overwrite: false); }
            catch (IOException) when (File.Exists(path)) { VerifyExisting(path, bytes); }
            return path;
        }
        finally { try { if (File.Exists(temporary)) File.Delete(temporary); } catch { } }
    }

    private static byte[] ReadVerifiedBytes(string path, string prefix)
    {
        var info = new FileInfo(path);
        if (!info.Exists || (info.Attributes & FileAttributes.ReparsePoint) != 0 ||
            info.Length <= 0 || info.Length > MaxDocumentBytes)
            throw new InvalidDataException("Diário ausente, inválido ou acima do limite.");
        using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (input.Length <= 0 || input.Length > MaxDocumentBytes)
            throw new InvalidDataException("Diário acima do limite.");
        var bytes = new byte[checked((int)input.Length)];
        input.ReadExactly(bytes);
        if (input.ReadByte() != -1 || !string.Equals(info.Name,
            prefix + Convert.ToHexString(SHA256.HashData(bytes)) + ".json", StringComparison.Ordinal))
            throw new InvalidDataException("Diário não corresponde ao conteúdo original.");
        return bytes;
    }

    internal static Evidence OpenVerified(string path)
    {
        var bytes = ReadVerifiedBytes(path, "v2-");
        var result = JsonSerializer.Deserialize<Evidence>(bytes)
            ?? throw new InvalidDataException("Diário vazio.");
        if (result.SchemaVersion != 2 || result.CanApplyAutomatically || result.Original is null ||
            result.Changes is null || result.Candidate is null ||
            result.Changes.Length == 0 || result.Candidate.Length != result.Original.Cues.Count ||
            !string.Equals(result.OriginalRevision, result.Original.LyricsRevision, StringComparison.Ordinal) ||
            !string.Equals(result.OriginalFingerprint, RecordingLyricsHoldStore.Fingerprint(result.Original), StringComparison.Ordinal))
            throw new InvalidDataException("Estrutura de revisão inconsistente.");
        return result;
    }

    // Compare current record and current exact source evidence before presenting a
    // selective reviewed draft. The actual reviewer/authorization is external.
    // This method never saves, validates acoustics, or clears NeedsReview.
    internal static IReadOnlyList<LyricCue> BuildReviewDraft(string path, LibraryVideo current,
        SyncProfile profile, double measuredDurationSeconds, IReadOnlyCollection<int> selectedCueIndexes)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(selectedCueIndexes);
        var evidence = OpenVerified(path);
        var identity = current.IsOffline ? "audio:" + current.AudioContentHash : "youtube:" + current.VideoId;
        if (!string.Equals(evidence.RecordingIdentity, identity, StringComparison.Ordinal) ||
            !string.Equals(evidence.VideoId, current.VideoId, StringComparison.Ordinal) ||
            !string.Equals(evidence.OriginalRevision, current.LyricsRevision, StringComparison.Ordinal) ||
            !string.Equals(evidence.OriginalFingerprint, RecordingLyricsHoldStore.Fingerprint(current), StringComparison.Ordinal) ||
            !string.Equals(evidence.Original.Composer, current.Composer, StringComparison.Ordinal) ||
            !JsonSerializer.SerializeToUtf8Bytes(evidence.Original.Sections).AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(current.Sections)) ||
            !JsonSerializer.SerializeToUtf8Bytes(evidence.Original.ExecutionOrder).AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(current.ExecutionOrder)) ||
            !JsonSerializer.SerializeToUtf8Bytes(evidence.Original.TimelineAdjustments).AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(current.TimelineAdjustments)) ||
            profile.Status != SyncProfileStatus.Validated || !double.IsFinite(measuredDurationSeconds) ||
            Math.Abs(evidence.MeasuredDurationSeconds - measuredDurationSeconds) > 0.05)
            throw new InvalidDataException("Ficha, revisão ou duração mudou; nova comparação exigida.");
        var referenceHash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        {
            profile.ProfileId, profile.CompositionKey, profile.SourceVideoId,
            profile.SourceDurationSeconds, profile.ArrangementFingerprint, profile.LyricsRevision, profile.Words
        })));
        if (!string.Equals(referenceHash, evidence.ReferenceHash, StringComparison.Ordinal))
            throw new InvalidDataException("Perfil de referência mudou.");
        var plan = SavedTimelineSelectiveRepair.Plan(current.Cues,
            profile.Words.OrderBy(word => word.StartSeconds).ToArray(), measuredDurationSeconds);
        if (!plan.IsComparable || !plan.Changes.SequenceEqual(evidence.Changes))
            throw new InvalidDataException("Proposta não corresponde à comparação atual.");
        var chosen = selectedCueIndexes.ToHashSet();
        if (chosen.Count == 0 || chosen.Count != selectedCueIndexes.Count ||
            chosen.Any(index => !plan.Changes.Any(change => change.CueIndex == index)))
            throw new InvalidDataException("Seleção contém correção inexistente ou repetida.");
        var draft = current.Cues.Select(LyricsPreviewService.CopyCue).ToArray();
        foreach (var change in plan.Changes.Where(change => chosen.Contains(change.CueIndex)))
            draft[change.CueIndex] = LyricsPreviewService.CopyCue(plan.Candidate[change.CueIndex]);
        for (var i = 1; i < draft.Length; i++)
            if (draft[i].Seconds <= draft[i - 1].Seconds)
                throw new InvalidDataException("Seleção parcial cruza tempos preservados.");
        return Array.AsReadOnly(draft);
    }

    private static void VerifyExisting(string path, byte[] expected)
    {
        var info = new FileInfo(path);
        if ((info.Attributes & FileAttributes.ReparsePoint) != 0 ||
            info.Length != expected.Length || info.Length > MaxDocumentBytes ||
            !File.ReadAllBytes(path).AsSpan().SequenceEqual(expected))
            throw new InvalidDataException("Diário existente divergente; arquivo preservado, não sobrescrito.");
    }
}
