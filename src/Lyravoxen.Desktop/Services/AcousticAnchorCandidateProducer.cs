using System.Security.Cryptography;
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
    IReadOnlyList<AcousticAnchorCandidateEvent> Candidates,
    IReadOnlyList<PlaybackReferenceSegmentDiagnostic> Segments);

/// <summary>
/// Produces deterministic, unsigned acoustic anchor candidates from independently
/// extracted vocal/playback chroma. This is diagnostic evidence only: it does not
/// sign trust, create WordCue values, promote a map, or authorize projection.
/// </summary>
public static class AcousticAnchorCandidateProducer
{
    public const string ProducerId = "lyravoxen.acoustic-anchor-candidate-producer";
    public const string ProducerVersion = "1.0.0";
    public const string MethodId = "timestamped-chroma-subsequence-v1";
    private const int ArtifactSchemaVersion = 1;

    public static AcousticAnchorCandidateProductionResult ProduceFromAudioFiles(
        string sessionId,
        string sourceVocalAudioPath,
        string targetPlaybackAudioPath,
        IReadOnlyList<VocalReferenceSegment> segments,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return Blocked(sessionId ?? "", "", "", "session_id_missing");
        if (string.IsNullOrWhiteSpace(sourceVocalAudioPath) || !File.Exists(sourceVocalAudioPath))
            return Blocked(sessionId, "", "", "source_audio_missing");
        if (string.IsNullOrWhiteSpace(targetPlaybackAudioPath) || !File.Exists(targetPlaybackAudioPath))
            return Blocked(sessionId, "", "", "target_audio_missing");

        string sourceBefore;
        string targetBefore;
        try
        {
            sourceBefore = HashFile(sourceVocalAudioPath);
            targetBefore = HashFile(targetPlaybackAudioPath);
            var sourceFrames = LocalAudioFingerprintService.ExtractTemporalChromaFrames(sourceVocalAudioPath);
            var targetFrames = LocalAudioFingerprintService.ExtractTemporalChromaFrames(targetPlaybackAudioPath);
            var sourceAfter = HashFile(sourceVocalAudioPath);
            var targetAfter = HashFile(targetPlaybackAudioPath);
            if (!string.Equals(sourceBefore, sourceAfter, StringComparison.Ordinal) ||
                !string.Equals(targetBefore, targetAfter, StringComparison.Ordinal))
                return Blocked(sessionId, sourceAfter, targetAfter, "audio_file_changed_during_extraction");

            return ProduceFromFrames(sessionId, sourceBefore, targetBefore,
                sourceFrames, targetFrames, segments, minimumSimilarity, minimumMargin, minimumReferenceFrames);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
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
        int minimumReferenceFrames = 6)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return Blocked("", sourceAudioSha256, targetAudioSha256, "session_id_missing");
        if (!IsSha256(sourceAudioSha256) || !IsSha256(targetAudioSha256))
            return Blocked(sessionId, sourceAudioSha256, targetAudioSha256, "audio_sha256_invalid");
        if (sourceFrames is null || targetFrames is null || segments is null)
            return Blocked(sessionId, sourceAudioSha256, targetAudioSha256, "invalid_alignment_input");

        var alignment = PlaybackReferenceAlignmentService.AlignSegments(
            sourceFrames, targetFrames, segments, minimumSimilarity, minimumMargin, minimumReferenceFrames);
        if (!alignment.IsComparable || alignment.Map is null || !alignment.Map.NeedsReview)
            return new AcousticAnchorCandidateProductionResult(false, true, alignment.ReasonCode,
                sessionId, ProducerId, ProducerVersion, MethodId, sourceAudioSha256, targetAudioSha256,
                "", Array.Empty<AcousticAnchorCandidateEvent>(), alignment.Segments);

        var candidates = new List<AcousticAnchorCandidateEvent>(alignment.Map.Anchors.Count);
        var ordinal = 0;
        foreach (var anchor in alignment.Map.Anchors)
        {
            var diagnostic = alignment.Segments.FirstOrDefault(item =>
                string.Equals(item.SectionId, anchor.SectionId, StringComparison.Ordinal) &&
                string.Equals(item.OccurrenceId, anchor.OccurrenceId, StringComparison.Ordinal));
            var sourceFrame = FindFrame(sourceFrames, anchor.ReferenceSeconds);
            var targetFrame = FindFrame(targetFrames, anchor.PlaybackSeconds);
            if (diagnostic is null || sourceFrame is null || targetFrame is null ||
                !diagnostic.IsComparable || diagnostic.Similarity is null || diagnostic.Margin is null)
                return Blocked(sessionId, sourceAudioSha256, targetAudioSha256,
                    "candidate_event_frame_or_diagnostic_missing", alignment.Segments);

            var fingerprint = HashBytes(JsonSerializer.SerializeToUtf8Bytes(new
            {
                schemaVersion = ArtifactSchemaVersion,
                sourceFrame.StartSeconds,
                sourceFrame.EndSeconds,
                sourceFrame.Values,
                targetFrame.StartSeconds,
                targetFrame.EndSeconds,
                targetFrame.Values
            }));
            var identity = $"{sessionId}|{anchor.SectionId}|{anchor.OccurrenceId}|{ordinal}|{anchor.ReferenceSeconds:R}|{anchor.PlaybackSeconds:R}";
            var sourceId = "vocal-" + HashText(identity + "|source")[..24];
            var targetId = "playback-" + HashText(identity + "|target")[..24];
            candidates.Add(new AcousticAnchorCandidateEvent(
                sourceId, targetId, anchor.ReferenceSeconds, anchor.PlaybackSeconds,
                diagnostic.Similarity.Value, diagnostic.Margin.Value, fingerprint,
                anchor.SectionId, anchor.OccurrenceId));
            ordinal++;
        }

        var payload = JsonSerializer.SerializeToUtf8Bytes(new CanonicalEvidenceArtifact(
            ArtifactSchemaVersion, sessionId, ProducerId, ProducerVersion, MethodId,
            sourceAudioSha256.ToLowerInvariant(), targetAudioSha256.ToLowerInvariant(), candidates));
        var artifactHash = HashBytes(payload);
        return new AcousticAnchorCandidateProductionResult(true, true,
            "candidate_artifact_requires_external_signature_and_human_review",
            sessionId, ProducerId, ProducerVersion, MethodId,
            sourceAudioSha256.ToLowerInvariant(), targetAudioSha256.ToLowerInvariant(),
            artifactHash, candidates.ToArray(), alignment.Segments);
    }

    private static TemporalChromaFrame? FindFrame(
        IReadOnlyList<TemporalChromaFrame> frames, double timeSeconds) =>
        frames.FirstOrDefault(frame =>
            timeSeconds >= frame.StartSeconds && timeSeconds <= frame.EndSeconds);

    private static string HashFile(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            1024 * 1024, FileOptions.SequentialScan);
        return HashBytes(SHA256.HashData(stream));
    }

    private static string HashBytes(byte[] bytes) =>
        Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private static string HashText(string value) =>
        HashBytes(System.Text.Encoding.UTF8.GetBytes(value));

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(c =>
            c is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F');

    private static AcousticAnchorCandidateProductionResult Blocked(
        string sessionId, string sourceHash, string targetHash, string reason,
        IReadOnlyList<PlaybackReferenceSegmentDiagnostic>? diagnostics = null) =>
        new(false, true, reason, sessionId, ProducerId, ProducerVersion, MethodId,
            sourceHash, targetHash, "", Array.Empty<AcousticAnchorCandidateEvent>(),
            diagnostics ?? Array.Empty<PlaybackReferenceSegmentDiagnostic>());

    private sealed record CanonicalEvidenceArtifact(
        int SchemaVersion,
        string SessionId,
        string ProducerId,
        string ProducerVersion,
        string MethodId,
        string SourceAudioSha256,
        string TargetAudioSha256,
        IReadOnlyList<AcousticAnchorCandidateEvent> Candidates);
}
