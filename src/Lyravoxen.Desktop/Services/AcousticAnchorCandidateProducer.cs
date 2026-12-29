using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record AcousticAnchorCandidateEvent(
    string SourceEventId,
    string TargetEventId,
    double SourceTimeSeconds,
    double TargetTimeSeconds,
    double FeatureSimilarity,
    double AmbiguityMargin,
    string FingerprintSha256,
    string FeatureFingerprintSha256,
    string SectionId,
    string OccurrenceId);

public sealed record AcousticAnchorCandidateProductionResult(
    bool IsComparable,
    bool NeedsReview,
    string ReasonCode,
    string SessionId,
    string ProducerId,
    string ProducerVersion,
    string MethodId,
    string SourceAudioSha256,
    string TargetAudioSha256,
    string EvidenceArtifactSha256,
    string EvidenceArtifactJson,
    IReadOnlyList<AcousticAnchorCandidateEvent> Candidates,
    IReadOnlyList<PlaybackReferenceSegmentDiagnostic> Segments);

/// <summary>
/// Produces deterministic, unsigned acoustic anchor candidates from independently
/// extracted vocal/playback chroma. The host injects the extractor; this keeps the
/// cross-platform contract suite independent from WPF and NAudio.
/// This is diagnostic evidence only: it does not sign trust, create WordCue values,
/// promote a map, or authorize projection.
/// </summary>
public static class AcousticAnchorCandidateProducer
{
    public const string ProducerId = "lyravoxen.acoustic-anchor-candidate-producer";
    public const string ProducerVersion = "1.0.0";
    public const string MethodId = "timestamped-chroma-subsequence-v1";
    private const int ArtifactSchemaVersion = 1;
    private const int MaximumSessionIdLength = 128;

    public static AcousticAnchorCandidateProductionResult ProduceFromAudioFiles(
        string sessionId,
        string sourceVocalAudioPath,
        string targetPlaybackAudioPath,
        IReadOnlyList<VocalReferenceSegment> segments,
        Func<string, IReadOnlyList<TemporalChromaFrame>> extractFrames,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6,
        CancellationToken cancellationToken = default)
    {
        if (extractFrames is null)
            return Blocked(sessionId ?? "", "", "", "temporal_extractor_missing");

        return ProduceFromAudioFilesWithCancellation(
            sessionId, sourceVocalAudioPath, targetPlaybackAudioPath, segments,
            (path, _) => extractFrames(path), minimumSimilarity, minimumMargin,
            minimumReferenceFrames, cancellationToken);
    }

    /// <summary>
    /// Token-aware audio-file entry point. The extractor receives the same token
    /// used for validation, hashing and downstream alignment, so cancellation can
    /// interrupt decoding rather than merely being observed after it returns.
    /// </summary>
    public static AcousticAnchorCandidateProductionResult ProduceFromAudioFilesWithCancellation(
        string sessionId,
        string sourceVocalAudioPath,
        string targetPlaybackAudioPath,
        IReadOnlyList<VocalReferenceSegment> segments,
        Func<string, CancellationToken, IReadOnlyList<TemporalChromaFrame>> extractFrames,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(sessionId) || sessionId.Length > MaximumSessionIdLength)
            return Blocked(sessionId ?? "", "", "", "session_id_missing_or_invalid");
        if (string.IsNullOrWhiteSpace(sourceVocalAudioPath) || !File.Exists(sourceVocalAudioPath))
            return Blocked(sessionId, "", "", "source_audio_missing");
        if (string.IsNullOrWhiteSpace(targetPlaybackAudioPath) || !File.Exists(targetPlaybackAudioPath))
            return Blocked(sessionId, "", "", "target_audio_missing");
        if (extractFrames is null)
            return Blocked(sessionId, "", "", "temporal_extractor_missing");

        try
        {
            var sourceReason = ValidateWavPcm(sourceVocalAudioPath, cancellationToken);
            if (sourceReason is not null)
                return Blocked(sessionId, "", "", "source_audio_" + sourceReason);
            var targetReason = ValidateWavPcm(targetPlaybackAudioPath, cancellationToken);
            if (targetReason is not null)
                return Blocked(sessionId, "", "", "target_audio_" + targetReason);

            cancellationToken.ThrowIfCancellationRequested();
            var sourceBefore = HashFile(sourceVocalAudioPath, cancellationToken);
            var targetBefore = HashFile(targetPlaybackAudioPath, cancellationToken);
            if (string.Equals(sourceBefore, targetBefore, StringComparison.OrdinalIgnoreCase))
                return Blocked(sessionId, sourceBefore, targetBefore, "audio_files_not_independent");
            cancellationToken.ThrowIfCancellationRequested();
            var sourceFrames = extractFrames(sourceVocalAudioPath, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            var targetFrames = extractFrames(targetPlaybackAudioPath, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            var sourceAfter = HashFile(sourceVocalAudioPath, cancellationToken);
            var targetAfter = HashFile(targetPlaybackAudioPath, cancellationToken);
            if (!string.Equals(sourceBefore, sourceAfter, StringComparison.Ordinal) ||
                !string.Equals(targetBefore, targetAfter, StringComparison.Ordinal))
                return Blocked(sessionId, sourceAfter, targetAfter, "audio_file_changed_during_extraction");

            return ProduceFromFrames(sessionId, sourceBefore, targetBefore,
                sourceFrames, targetFrames, segments, minimumSimilarity, minimumMargin, minimumReferenceFrames,
                cancellationToken);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidDataException)
        {
            return Blocked(sessionId, "", "", ex is InvalidDataException
                ? "audio_extraction_rejected"
                : "audio_file_unavailable_or_invalid");
        }
    }

    /// <summary>
    /// Deterministic core used by the audio-file entry point and contract tests.
    /// Hashes must be the independently measured SHA-256 identities of the input files.
    /// </summary>
    public static AcousticAnchorCandidateProductionResult ProduceFromFrames(
        string sessionId,
        string sourceAudioSha256,
        string targetAudioSha256,
        IReadOnlyList<TemporalChromaFrame> sourceFrames,
        IReadOnlyList<TemporalChromaFrame> targetFrames,
        IReadOnlyList<VocalReferenceSegment> segments,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(sessionId) || sessionId.Length > MaximumSessionIdLength)
            return Blocked(sessionId ?? "", sourceAudioSha256, targetAudioSha256, "session_id_missing_or_invalid");
        if (!IsSha256(sourceAudioSha256) || !IsSha256(targetAudioSha256))
            return Blocked(sessionId, sourceAudioSha256, targetAudioSha256, "audio_sha256_invalid");
        if (string.Equals(sourceAudioSha256, targetAudioSha256, StringComparison.OrdinalIgnoreCase))
            return Blocked(sessionId, sourceAudioSha256, targetAudioSha256, "audio_files_not_independent");
        if (sourceFrames is null || targetFrames is null || segments is null)
            return Blocked(sessionId, sourceAudioSha256, targetAudioSha256, "invalid_alignment_input");
        if (segments.Count is < 2 or > PlaybackReferenceAlignmentService.MaxReferenceSegments)
            return Blocked(sessionId, sourceAudioSha256, targetAudioSha256, "reference_segment_count_out_of_range");

        cancellationToken.ThrowIfCancellationRequested();
        // V438-P24: windowless alignment first; the global-guide fallback runs only
        // when that alignment abstains on ambiguous repeated candidates. The result
        // stays an unsigned, review-only candidate artifact.
        var alignment = PlaybackReferenceAlignmentService.AlignSegmentsWithGlobalGuideFallback(
            sourceFrames, targetFrames, segments, minimumSimilarity, minimumMargin, minimumReferenceFrames,
            cancellationToken: cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        if (!alignment.IsComparable || alignment.Map is null || !alignment.Map.NeedsReview)
            return new AcousticAnchorCandidateProductionResult(false, true, alignment.ReasonCode,
                sessionId, ProducerId, ProducerVersion, MethodId, sourceAudioSha256, targetAudioSha256,
                "", "", Array.Empty<AcousticAnchorCandidateEvent>(), alignment.Segments);

        var diagnosticsByIdentity = new Dictionary<(string SectionId, string OccurrenceId), PlaybackReferenceSegmentDiagnostic>();
        foreach (var item in alignment.Segments)
        {
            cancellationToken.ThrowIfCancellationRequested();
            diagnosticsByIdentity.TryAdd((item.SectionId, item.OccurrenceId), item);
        }

        var drafts = new List<CanonicalCandidateEvent>(alignment.Map.Anchors.Count);
        var ordinal = 0;
        foreach (var anchor in alignment.Map.Anchors)
        {
            cancellationToken.ThrowIfCancellationRequested();
            diagnosticsByIdentity.TryGetValue((anchor.SectionId, anchor.OccurrenceId), out var diagnostic);
            var sourceFrame = FindFrame(sourceFrames, anchor.ReferenceSeconds, cancellationToken);
            var targetFrame = FindFrame(targetFrames, anchor.PlaybackSeconds, cancellationToken);
            if (diagnostic is null || sourceFrame is null || targetFrame is null ||
                !diagnostic.IsComparable || diagnostic.Similarity is null || diagnostic.Margin is null)
                return Blocked(sessionId, sourceAudioSha256, targetAudioSha256,
                    "candidate_event_frame_or_diagnostic_missing", alignment.Segments);

            var featureFingerprint = HashBytes(JsonSerializer.SerializeToUtf8Bytes(new
            {
                schemaVersion = ArtifactSchemaVersion,
                source = new { sourceFrame.StartSeconds, sourceFrame.EndSeconds, sourceFrame.Values },
                target = new { targetFrame.StartSeconds, targetFrame.EndSeconds, targetFrame.Values }
            }));
            // The evidence hash must not depend on Windows regional settings.
            var identity = FormattableString.Invariant($"{sessionId}|{anchor.SectionId}|{anchor.OccurrenceId}|{ordinal}|{anchor.ReferenceSeconds:R}|{anchor.PlaybackSeconds:R}");
            var sourceId = "vocal-" + HashText(identity + "|source")[..24];
            var targetId = "playback-" + HashText(identity + "|target")[..24];
            drafts.Add(new CanonicalCandidateEvent(
                sourceId, targetId, anchor.ReferenceSeconds, anchor.PlaybackSeconds,
                diagnostic.Similarity.Value, diagnostic.Margin.Value, featureFingerprint,
                anchor.SectionId, anchor.OccurrenceId));
            ordinal++;
        }

        cancellationToken.ThrowIfCancellationRequested();
        var canonical = new CanonicalEvidenceArtifact(
            ArtifactSchemaVersion, sessionId, ProducerId, ProducerVersion, MethodId,
            sourceAudioSha256.ToLowerInvariant(), targetAudioSha256.ToLowerInvariant(), drafts);
        var payload = JsonSerializer.SerializeToUtf8Bytes(canonical);
        var artifactHash = HashBytes(payload);
        var artifactJson = Encoding.UTF8.GetString(payload);
        var candidates = drafts.Select(draft => new AcousticAnchorCandidateEvent(
            draft.SourceEventId, draft.TargetEventId, draft.SourceTimeSeconds, draft.TargetTimeSeconds,
            draft.FeatureSimilarity, draft.AmbiguityMargin, artifactHash, draft.FeatureFingerprintSha256,
            draft.SectionId, draft.OccurrenceId)).ToArray();

        return new AcousticAnchorCandidateProductionResult(true, true,
            "candidate_artifact_requires_external_signature_and_human_review",
            sessionId, ProducerId, ProducerVersion, MethodId,
            sourceAudioSha256.ToLowerInvariant(), targetAudioSha256.ToLowerInvariant(),
            artifactHash, artifactJson, candidates, alignment.Segments);
    }

    private static TemporalChromaFrame? FindFrame(
        IReadOnlyList<TemporalChromaFrame> frames, double timeSeconds, CancellationToken cancellationToken)
    {
        // Temporal alignment validates strictly increasing frame end times before a comparable
        // result can reach this producer. Lower-bound search preserves FirstOrDefault semantics
        // for overlapping windows while avoiding a full scan for every anchor.
        var low = 0;
        var high = frames.Count;
        while (low < high)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var middle = low + ((high - low) / 2);
            if (frames[middle].EndSeconds < timeSeconds)
                low = middle + 1;
            else
                high = middle;
        }

        if (low >= frames.Count) return null;
        var candidate = frames[low];
        return timeSeconds >= candidate.StartSeconds && timeSeconds <= candidate.EndSeconds
            ? candidate
            : null;
    }

    /// <summary>
    /// Structural RIFF/WAVE PCM check (header only, no decoding). Returns null when valid,
    /// otherwise a stable reason suffix. Never throws for malformed content.
    /// </summary>
    internal static string? ValidateWavPcm(string path, CancellationToken cancellationToken)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var reader = new BinaryReader(stream, Encoding.ASCII, leaveOpen: true);
            var length = stream.Length;
            if (length < 12) return "wav_invalid";
            if (new string(reader.ReadChars(4)) != "RIFF") return "wav_invalid";
            var riffSize = reader.ReadUInt32();
            if (riffSize < 4) return "wav_invalid";
            var riffEnd = 8L + riffSize;
            if (riffEnd > length) return "wav_truncated";
            if (new string(reader.ReadChars(4)) != "WAVE") return "wav_invalid";

            var fmtSeen = false;
            var dataSeen = false;
            var bytesPerFrame = 0;
            while (stream.Position + 8 <= riffEnd)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var id = new string(reader.ReadChars(4));
                var size = reader.ReadUInt32();
                var body = stream.Position;
                if (id == "fmt ")
                {
                    if (fmtSeen || dataSeen || size < 16) return "wav_invalid";
                    if (body + size > riffEnd) return "wav_truncated";
                    var tag = reader.ReadUInt16();
                    var channels = reader.ReadUInt16();
                    var sampleRate = reader.ReadUInt32();
                    var byteRate = reader.ReadUInt32();
                    var blockAlign = reader.ReadUInt16();
                    var bits = reader.ReadUInt16();
                    if (tag == 0xFFFE)
                    {
                        if (size < 40) return "wav_invalid";
                        var extensionSize = reader.ReadUInt16();
                        if (extensionSize < 22 || 18u + extensionSize > size) return "wav_invalid";
                        var validBits = reader.ReadUInt16();
                        if (validBits > bits) return "wav_invalid";
                        reader.ReadUInt32(); // channel mask
                        // SubFormat is a full GUID, not merely the low 16 bits of a format tag.
                        var subFormat = new Guid(reader.ReadBytes(16));
                        if (subFormat != new Guid("00000001-0000-0010-8000-00aa00389b71"))
                            return "not_pcm";
                        tag = 1;
                    }
                    if (tag != 1) return "not_pcm";
                    if (channels is < 1 or > 8 || sampleRate is < 8000 or > 384000 ||
                        bits is not (8 or 16 or 24 or 32)) return "pcm_format_unsupported";
                    bytesPerFrame = channels * bits / 8;
                    if (blockAlign != bytesPerFrame || byteRate != sampleRate * (uint)bytesPerFrame)
                        return "wav_invalid";
                    fmtSeen = true;
                }
                else if (id == "data")
                {
                    if (!fmtSeen || dataSeen) return "wav_invalid";
                    var available = riffEnd - body;
                    if (size == 0 || available <= 0) return "pcm_empty";
                    if (size > available) return "wav_truncated";
                    if (size % (uint)bytesPerFrame != 0) return "wav_invalid";
                    dataSeen = true;
                }
                var next = body + size + (size & 1);
                if (next > riffEnd) return "wav_truncated";
                stream.Position = next;
            }
            return fmtSeen && dataSeen && stream.Position == riffEnd ? null : "wav_invalid";
        }
        catch (Exception ex) when (ex is IOException or EndOfStreamException or ArgumentException or UnauthorizedAccessException)
        {
            return "wav_invalid";
        }
    }

    private static string HashFile(string path, CancellationToken cancellationToken)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            1024 * 1024, FileOptions.SequentialScan);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[1024 * 1024];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            hash.AppendData(buffer, 0, read);
        }
        cancellationToken.ThrowIfCancellationRequested();
        return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    }

    private static string HashBytes(byte[] bytes) =>
        Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private static string HashText(string value) =>
        HashBytes(Encoding.UTF8.GetBytes(value));

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(c =>
            c is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F');

    private static AcousticAnchorCandidateProductionResult Blocked(
        string sessionId, string sourceHash, string targetHash, string reason,
        IReadOnlyList<PlaybackReferenceSegmentDiagnostic>? diagnostics = null) =>
        new(false, true, reason, sessionId, ProducerId, ProducerVersion, MethodId,
            sourceHash, targetHash, "", "", Array.Empty<AcousticAnchorCandidateEvent>(),
            diagnostics ?? Array.Empty<PlaybackReferenceSegmentDiagnostic>());

    private sealed record CanonicalCandidateEvent(
        string SourceEventId,
        string TargetEventId,
        double SourceTimeSeconds,
        double TargetTimeSeconds,
        double FeatureSimilarity,
        double AmbiguityMargin,
        string FeatureFingerprintSha256,
        string SectionId,
        string OccurrenceId);

    private sealed record CanonicalEvidenceArtifact(
        int SchemaVersion,
        string SessionId,
        string ProducerId,
        string ProducerVersion,
        string MethodId,
        string SourceAudioSha256,
        string TargetAudioSha256,
        IReadOnlyList<CanonicalCandidateEvent> Candidates);
}
