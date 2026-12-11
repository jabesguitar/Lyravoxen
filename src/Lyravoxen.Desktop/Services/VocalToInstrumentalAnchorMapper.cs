using Lyravoxen.Models;

namespace Lyravoxen.Services;

public enum VocalToInstrumentalTransferStatus { MappedForReview, Blocked }

/// <summary>
/// Verifiable provenance asserted by an evidence producer for one matched event.
/// The session fields must be identical across all anchors; the artifact hash is per event.
/// </summary>
public sealed record AcousticAnchorPairEvidence(
    string SessionId,
    string ProducerId,
    string ProducerVersion,
    string MethodId,
    string SourceAudioSha256,
    string TargetAudioSha256,
    string EvidenceArtifactSha256,
    int SchemaVersion = 1,
    string KeyId = "",
    DateTimeOffset IssuedAtUtc = default,
    DateTimeOffset ExpiresAtUtc = default,
    string SignatureBase64 = "",
    string SourceEventId = "",
    string TargetEventId = "",
    double SourceTimeSeconds = double.NaN,
    double TargetTimeSeconds = double.NaN,
    double FeatureSimilarity = double.NaN,
    double AmbiguityMargin = double.NaN,
    string FingerprintSha256 = "");

public interface IAcousticAnchorPairEvidenceTrustProvider
{
    bool IsTrusted(AcousticAnchorPairEvidence evidence);
}

/// <summary>
/// Legacy IndependentlyExtracted is retained for source compatibility only and is never
/// accepted as proof. Evidence must be supplied and accepted by a trusted provider.
/// </summary>
public sealed record AcousticAnchorPair(
    string SourceEventId,
    string TargetEventId,
    double SourceTimeSeconds,
    double TargetTimeSeconds,
    double FeatureSimilarity,
    double AmbiguityMargin,
    string FingerprintSha256,
    bool IndependentlyExtracted,
    AcousticAnchorPairEvidence? Evidence = null);

public sealed record VocalToInstrumentalTransferReport(
    VocalToInstrumentalTransferStatus Status,
    IReadOnlyList<WordCue> MappedCues,
    int AcceptedAnchorCount,
    double MinimumLocalScale,
    double MaximumLocalScale,
    IReadOnlyList<string> Issues)
{
    public bool RequiresHumanReview => true;
    public bool CanApplyAutomatically => false;
}

/// <summary>
/// Maps a vocal reference timeline onto an instrumental playback timeline using only
/// independently extracted acoustic anchor pairs with trusted, same-session provenance.
/// It never estimates anchors from lyrics, copies raw timestamps, extrapolates outside the
/// anchor span, or applies cues to playback.
/// </summary>
public static class VocalToInstrumentalAnchorMapper
{
    public const int MinimumAnchorCount = 3;
    public const int MaximumAnchorCount = 5000;
    public const int MaximumCueCount = 10000;

    /// <summary>
    /// Compatibility overload. Without an external trust provider the mapper abstains.
    /// The legacy IndependentlyExtracted flag is deliberately not treated as evidence.
    /// </summary>
    public static VocalToInstrumentalTransferReport Map(
        IReadOnlyList<WordCue> vocalCues,
        IReadOnlyList<AcousticAnchorPair> anchors,
        double sourceDurationSeconds,
        double targetDurationSeconds,
        double minimumFeatureSimilarity = 0.85,
        double minimumAmbiguityMargin = 0.10,
        double minimumLocalScale = 0.50,
        double maximumLocalScale = 2.00) =>
        Map(vocalCues, anchors, sourceDurationSeconds, targetDurationSeconds, null,
            minimumFeatureSimilarity, minimumAmbiguityMargin, minimumLocalScale, maximumLocalScale);

    public static VocalToInstrumentalTransferReport Map(
        IReadOnlyList<WordCue> vocalCues,
        IReadOnlyList<AcousticAnchorPair> anchors,
        double sourceDurationSeconds,
        double targetDurationSeconds,
        IAcousticAnchorPairEvidenceTrustProvider? evidenceTrustProvider,
        double minimumFeatureSimilarity = 0.85,
        double minimumAmbiguityMargin = 0.10,
        double minimumLocalScale = 0.50,
        double maximumLocalScale = 2.00)
    {
        ArgumentNullException.ThrowIfNull(vocalCues);
        ArgumentNullException.ThrowIfNull(anchors);
        var issues = new List<string>();
        if (!double.IsFinite(sourceDurationSeconds) || sourceDurationSeconds <= 0 ||
            !double.IsFinite(targetDurationSeconds) || targetDurationSeconds <= 0)
            issues.Add("audio_duration_invalid");
        if (!double.IsFinite(minimumFeatureSimilarity) || minimumFeatureSimilarity is < 0.5 or > 1 ||
            !double.IsFinite(minimumAmbiguityMargin) || minimumAmbiguityMargin is < 0 or > 1 ||
            !double.IsFinite(minimumLocalScale) || !double.IsFinite(maximumLocalScale) ||
            minimumLocalScale <= 0 || maximumLocalScale < minimumLocalScale)
            issues.Add("mapping_thresholds_invalid");
        if (vocalCues.Count == 0 || vocalCues.Count > MaximumCueCount ||
            !WordCueTimelineValidator.IsValid(vocalCues))
            issues.Add("vocal_timeline_invalid");
        if (anchors.Count < MinimumAnchorCount || anchors.Count > MaximumAnchorCount)
            issues.Add("insufficient_or_excessive_acoustic_anchors");

        if (evidenceTrustProvider is null)
            issues.Add("acoustic_anchor_evidence_trust_provider_required");

        var sourceIds = new HashSet<string>(StringComparer.Ordinal);
        var targetIds = new HashSet<string>(StringComparer.Ordinal);
        AcousticAnchorPairEvidence? session = null;
        foreach (var anchor in anchors)
        {
            if (anchor is null || string.IsNullOrWhiteSpace(anchor.SourceEventId) ||
                string.IsNullOrWhiteSpace(anchor.TargetEventId) ||
                !sourceIds.Add(anchor.SourceEventId) || !targetIds.Add(anchor.TargetEventId))
                issues.Add("anchor_event_identity_missing_or_duplicate");
            if (anchor is null || !double.IsFinite(anchor.SourceTimeSeconds) ||
                !double.IsFinite(anchor.TargetTimeSeconds) || anchor.SourceTimeSeconds < 0 ||
                anchor.TargetTimeSeconds < 0 || anchor.SourceTimeSeconds > sourceDurationSeconds ||
                anchor.TargetTimeSeconds > targetDurationSeconds)
                issues.Add("anchor_time_outside_audio");
            if (anchor is null || !double.IsFinite(anchor.FeatureSimilarity) ||
                anchor.FeatureSimilarity < minimumFeatureSimilarity ||
                !double.IsFinite(anchor.AmbiguityMargin) || anchor.AmbiguityMargin < minimumAmbiguityMargin)
                issues.Add("anchor_match_is_weak_or_ambiguous");

            var evidence = anchor?.Evidence;
            if (anchor is null || !HasCompleteEvidence(evidence) ||
                !AlignmentEvidenceValidator.IsSha256(anchor.FingerprintSha256) ||
                !string.Equals(anchor.FingerprintSha256, evidence!.EvidenceArtifactSha256,
                    StringComparison.OrdinalIgnoreCase))
            {
                issues.Add("anchor_lacks_independent_acoustic_provenance");
                continue;
            }

            if (!EvidenceMatchesAnchor(evidence!, anchor))
                issues.Add("anchor_fields_do_not_match_signed_evidence");

            if (session is null)
                session = evidence;
            else if (!SameEvidenceSession(session, evidence!))
                issues.Add("anchor_evidence_session_mismatch");

            try
            {
                if (evidenceTrustProvider is not null && !evidenceTrustProvider.IsTrusted(evidence!))
                    issues.Add("anchor_evidence_untrusted_or_incomplete");
            }
            catch (Exception)
            {
                issues.Add("anchor_evidence_trust_provider_failed");
            }
        }

        if (issues.Count > 0) return Blocked(anchors.Count, issues);

        var ordered = anchors.OrderBy(anchor => anchor.SourceTimeSeconds).ToArray();
        var scales = new List<double>(ordered.Length - 1);
        for (var i = 1; i < ordered.Length; i++)
        {
            var sourceDelta = ordered[i].SourceTimeSeconds - ordered[i - 1].SourceTimeSeconds;
            var targetDelta = ordered[i].TargetTimeSeconds - ordered[i - 1].TargetTimeSeconds;
            if (sourceDelta < 0.05 || targetDelta < 0.05)
                issues.Add("anchor_order_not_strictly_monotonic");
            else
            {
                var scale = targetDelta / sourceDelta;
                scales.Add(scale);
                if (!double.IsFinite(scale) || scale < minimumLocalScale || scale > maximumLocalScale)
                    issues.Add("local_time_scale_out_of_bounds");
            }
        }
        if (issues.Count > 0) return Blocked(ordered.Length, issues);

        var first = ordered[0].SourceTimeSeconds;
        var last = ordered[^1].SourceTimeSeconds;
        if (vocalCues.Any(cue => cue.StartSeconds < first || cue.EndSeconds > last))
            return Blocked(ordered.Length, new[] { "cue_outside_anchor_span_extrapolation_forbidden" });

        var mapped = new List<WordCue>(vocalCues.Count);
        foreach (var cue in vocalCues)
        {
            var start = MapTime(cue.StartSeconds, ordered);
            var end = MapTime(cue.EndSeconds, ordered);
            if (start is null || end is null || end <= start)
                return Blocked(ordered.Length, new[] { "mapped_interval_invalid" });
            mapped.Add(new WordCue
            {
                StartSeconds = start.Value,
                EndSeconds = end.Value,
                Text = cue.Text,
                Confidence = cue.Confidence,
                AlignmentScore = cue.AlignmentScore,
                SectionId = cue.SectionId,
                OccurrenceId = cue.OccurrenceId,
                Layer = cue.Layer
            });
        }

        if (!WordCueTimelineValidator.IsValid(mapped) ||
            mapped.Any(cue => cue.EndSeconds > targetDurationSeconds + 0.05))
            return Blocked(ordered.Length, new[] { "mapped_timeline_invalid" });

        return new VocalToInstrumentalTransferReport(
            VocalToInstrumentalTransferStatus.MappedForReview,
            mapped,
            ordered.Length,
            scales.Min(),
            scales.Max(),
            new[] { "diagnostic_mapping_only_human_review_required" });
    }

    private static bool HasCompleteEvidence(AcousticAnchorPairEvidence? evidence) =>
        evidence is not null &&
        !string.IsNullOrWhiteSpace(evidence.SessionId) &&
        !string.IsNullOrWhiteSpace(evidence.ProducerId) &&
        !string.IsNullOrWhiteSpace(evidence.ProducerVersion) &&
        !string.IsNullOrWhiteSpace(evidence.MethodId) &&
        AlignmentEvidenceValidator.IsSha256(evidence.SourceAudioSha256) &&
        AlignmentEvidenceValidator.IsSha256(evidence.TargetAudioSha256) &&
        AlignmentEvidenceValidator.IsSha256(evidence.EvidenceArtifactSha256) &&
        !string.IsNullOrWhiteSpace(evidence.SourceEventId) &&
        !string.IsNullOrWhiteSpace(evidence.TargetEventId) &&
        double.IsFinite(evidence.SourceTimeSeconds) &&
        double.IsFinite(evidence.TargetTimeSeconds) &&
        double.IsFinite(evidence.FeatureSimilarity) &&
        double.IsFinite(evidence.AmbiguityMargin) &&
        AlignmentEvidenceValidator.IsSha256(evidence.FingerprintSha256);

    private static bool EvidenceMatchesAnchor(AcousticAnchorPairEvidence evidence, AcousticAnchorPair anchor) =>
        string.Equals(evidence.SourceEventId, anchor.SourceEventId, StringComparison.Ordinal) &&
        string.Equals(evidence.TargetEventId, anchor.TargetEventId, StringComparison.Ordinal) &&
        evidence.SourceTimeSeconds.Equals(anchor.SourceTimeSeconds) &&
        evidence.TargetTimeSeconds.Equals(anchor.TargetTimeSeconds) &&
        evidence.FeatureSimilarity.Equals(anchor.FeatureSimilarity) &&
        evidence.AmbiguityMargin.Equals(anchor.AmbiguityMargin) &&
        string.Equals(evidence.FingerprintSha256, anchor.FingerprintSha256, StringComparison.OrdinalIgnoreCase);

    private static bool SameEvidenceSession(AcousticAnchorPairEvidence expected, AcousticAnchorPairEvidence actual) =>
        string.Equals(expected.SessionId, actual.SessionId, StringComparison.Ordinal) &&
        string.Equals(expected.ProducerId, actual.ProducerId, StringComparison.Ordinal) &&
        string.Equals(expected.ProducerVersion, actual.ProducerVersion, StringComparison.Ordinal) &&
        string.Equals(expected.MethodId, actual.MethodId, StringComparison.Ordinal) &&
        expected.SchemaVersion == actual.SchemaVersion &&
        string.Equals(expected.KeyId, actual.KeyId, StringComparison.Ordinal) &&
        string.Equals(expected.SourceAudioSha256, actual.SourceAudioSha256, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(expected.TargetAudioSha256, actual.TargetAudioSha256, StringComparison.OrdinalIgnoreCase);

    private static double? MapTime(double sourceTime, IReadOnlyList<AcousticAnchorPair> anchors)
    {
        if (sourceTime < anchors[0].SourceTimeSeconds || sourceTime > anchors[^1].SourceTimeSeconds)
            return null;
        for (var i = 1; i < anchors.Count; i++)
        {
            var left = anchors[i - 1];
            var right = anchors[i];
            if (sourceTime > right.SourceTimeSeconds) continue;
            var fraction = (sourceTime - left.SourceTimeSeconds) /
                           (right.SourceTimeSeconds - left.SourceTimeSeconds);
            return left.TargetTimeSeconds +
                   fraction * (right.TargetTimeSeconds - left.TargetTimeSeconds);
        }
        return anchors[^1].TargetTimeSeconds;
    }

    private static VocalToInstrumentalTransferReport Blocked(int count, IReadOnlyList<string> issues) =>
        new(VocalToInstrumentalTransferStatus.Blocked, Array.Empty<WordCue>(), count,
            0, 0, issues.Distinct(StringComparer.Ordinal).ToArray());
}
