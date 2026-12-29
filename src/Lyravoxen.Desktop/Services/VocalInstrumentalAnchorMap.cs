namespace Lyravoxen.Services;

public enum AnchorMapStatus { Mapped, InsufficientAnchors, InvalidAnchors, LowCoverage, LowConfidence }

public sealed record AcousticAnchorEvidence(
    string ProducerId, string ProducerVersion, string MethodId,
    string VocalAudioSha256, string InstrumentalAudioSha256, string EvidenceArtifactSha256);

public interface IAcousticAnchorEvidenceTrustProvider
{
    bool IsTrusted(AcousticAnchorEvidence evidence);
}

public sealed record AcousticAlignmentAnchor(
    string AnchorId, double VocalSeconds, double InstrumentalSeconds,
    double Confidence, AcousticAnchorEvidence? Evidence);

public sealed record VocalInstrumentalAnchorMapReport(
    AnchorMapStatus Status, double Coverage, double MedianOffsetMilliseconds,
    double OffsetDriftMilliseconds, double MaximumLocalDriftMilliseconds,
    double UncertaintyProxyMilliseconds, IReadOnlyList<AcousticAlignmentAnchor> Anchors,
    string ReasonCode)
{
    public bool CanMapTimes => Status == AnchorMapStatus.Mapped;
    public bool RequiresHumanReview => true;
}

/// <summary>
/// Builds a monotonic, piecewise-linear time map only from independently trusted acoustic events.
/// It never creates or applies lyric cues. The uncertainty field is a confidence-derived proxy,
/// not an empirically measured timing error. Missing trust provider means fail-closed abstention.
/// </summary>
public static class VocalInstrumentalAnchorMap
{
    private const int MaxAnchors = 512;

    public static VocalInstrumentalAnchorMapReport Build(
        IReadOnlyList<AcousticAlignmentAnchor>? anchors,
        double vocalDurationSeconds,
        double instrumentalDurationSeconds,
        double minimumCoverage = 0.35,
        double minimumConfidence = 0.75) =>
        Build(anchors, vocalDurationSeconds, instrumentalDurationSeconds, null,
            minimumCoverage, minimumConfidence);

    public static VocalInstrumentalAnchorMapReport Build(
        IReadOnlyList<AcousticAlignmentAnchor>? anchors,
        double vocalDurationSeconds,
        double instrumentalDurationSeconds,
        IAcousticAnchorEvidenceTrustProvider? evidenceTrustProvider,
        double minimumCoverage = 0.35,
        double minimumConfidence = 0.75)
    {
        if (anchors is null || !double.IsFinite(vocalDurationSeconds) ||
            !double.IsFinite(instrumentalDurationSeconds) ||
            vocalDurationSeconds <= 0 || instrumentalDurationSeconds <= 0 ||
            !double.IsFinite(minimumCoverage) || minimumCoverage is < 0.1 or > 1 ||
            !double.IsFinite(minimumConfidence) || minimumConfidence is < 0 or > 1)
            return Empty(AnchorMapStatus.InvalidAnchors, "invalid_input");

        if (anchors.Count < 3)
            return Empty(AnchorMapStatus.InsufficientAnchors, "at_least_three_acoustic_anchors_required");
        if (anchors.Count > MaxAnchors || anchors.Any(a =>
            string.IsNullOrWhiteSpace(a.AnchorId) ||
            !double.IsFinite(a.VocalSeconds) || !double.IsFinite(a.InstrumentalSeconds) ||
            !double.IsFinite(a.Confidence) || a.Confidence < 0 || a.Confidence > 1 ||
            a.VocalSeconds < 0 || a.VocalSeconds > vocalDurationSeconds ||
            a.InstrumentalSeconds < 0 || a.InstrumentalSeconds > instrumentalDurationSeconds) ||
            anchors.Select(a => a.AnchorId).Distinct(StringComparer.Ordinal).Count() != anchors.Count)
            return Empty(AnchorMapStatus.InvalidAnchors, "anchor_invalid_or_duplicate");

        if (evidenceTrustProvider is null)
            return Empty(AnchorMapStatus.InvalidAnchors, "acoustic_evidence_trust_provider_required");

        try
        {
            if (anchors.Any(a => !HasCompleteEvidence(a.Evidence) ||
                !evidenceTrustProvider.IsTrusted(a.Evidence!)))
                return Empty(AnchorMapStatus.InvalidAnchors, "acoustic_evidence_untrusted_or_incomplete");
        }
        catch (Exception)
        {
            return Empty(AnchorMapStatus.InvalidAnchors, "acoustic_evidence_trust_provider_failed");
        }

        var sessionEvidence = anchors[0].Evidence!;
        if (anchors.Skip(1).Any(a => !SameEvidenceSession(sessionEvidence, a.Evidence!)))
            return Empty(AnchorMapStatus.InvalidAnchors, "acoustic_evidence_session_mismatch");

        for (var i = 1; i < anchors.Count; i++)
            if (anchors[i].VocalSeconds <= anchors[i - 1].VocalSeconds ||
                anchors[i].InstrumentalSeconds <= anchors[i - 1].InstrumentalSeconds)
                return Empty(AnchorMapStatus.InvalidAnchors, "anchors_must_be_strictly_monotonic");

        var coverage = Math.Min(
            (anchors[^1].VocalSeconds - anchors[0].VocalSeconds) / vocalDurationSeconds,
            (anchors[^1].InstrumentalSeconds - anchors[0].InstrumentalSeconds) / instrumentalDurationSeconds);
        if (coverage < minimumCoverage)
            return new(AnchorMapStatus.LowCoverage, coverage, 0, 0, 0, 0, anchors,
                "acoustic_anchor_coverage_below_threshold");
        if (anchors.Any(a => a.Confidence < minimumConfidence))
            return new(AnchorMapStatus.LowConfidence, coverage, 0, 0, 0, 0, anchors,
                "one_or_more_acoustic_anchors_below_confidence_threshold");

        var offsets = anchors.Select(a => (a.InstrumentalSeconds - a.VocalSeconds) * 1000d).ToArray();
        var sorted = offsets.OrderBy(x => x).ToArray();
        var median = sorted.Length % 2 == 1 ? sorted[sorted.Length / 2] :
            (sorted[sorted.Length / 2 - 1] + sorted[sorted.Length / 2]) / 2d;
        var localDrifts = offsets.Zip(offsets.Skip(1), (left, right) => Math.Abs(right - left)).ToArray();
        var uncertainty = anchors.Average(a => (1d - a.Confidence) * 250d);
        return new(AnchorMapStatus.Mapped, coverage, median, offsets[^1] - offsets[0],
            localDrifts.Max(), uncertainty, anchors.ToArray(), "trusted_monotonic_acoustic_anchor_map_ready_review_required");
    }

    public static double? MapTime(VocalInstrumentalAnchorMapReport report, double vocalSeconds)
    {
        if (!report.CanMapTimes || !double.IsFinite(vocalSeconds) ||
            vocalSeconds < report.Anchors[0].VocalSeconds ||
            vocalSeconds > report.Anchors[^1].VocalSeconds) return null;

        for (var i = 1; i < report.Anchors.Count; i++)
        {
            var left = report.Anchors[i - 1];
            var right = report.Anchors[i];
            if (vocalSeconds > right.VocalSeconds) continue;
            var ratio = (vocalSeconds - left.VocalSeconds) / (right.VocalSeconds - left.VocalSeconds);
            return left.InstrumentalSeconds +
                ratio * (right.InstrumentalSeconds - left.InstrumentalSeconds);
        }
        return report.Anchors[^1].InstrumentalSeconds;
    }

    private static bool HasCompleteEvidence(AcousticAnchorEvidence? evidence)
    {
        if (evidence is null) return false;
        return !string.IsNullOrWhiteSpace(evidence.ProducerId) &&
               !string.IsNullOrWhiteSpace(evidence.ProducerVersion) &&
               !string.IsNullOrWhiteSpace(evidence.MethodId) &&
               IsSha256(evidence.VocalAudioSha256) &&
               IsSha256(evidence.InstrumentalAudioSha256) &&
               IsSha256(evidence.EvidenceArtifactSha256);
    }

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private static bool SameEvidenceSession(AcousticAnchorEvidence expected, AcousticAnchorEvidence actual) =>
        string.Equals(expected.ProducerId, actual.ProducerId, StringComparison.Ordinal) &&
        string.Equals(expected.ProducerVersion, actual.ProducerVersion, StringComparison.Ordinal) &&
        string.Equals(expected.MethodId, actual.MethodId, StringComparison.Ordinal) &&
        string.Equals(expected.VocalAudioSha256, actual.VocalAudioSha256, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(expected.InstrumentalAudioSha256, actual.InstrumentalAudioSha256, StringComparison.OrdinalIgnoreCase);

    private static VocalInstrumentalAnchorMapReport Empty(AnchorMapStatus status, string reason) =>
        new(status, 0, 0, 0, 0, 0, Array.Empty<AcousticAlignmentAnchor>(), reason);
}
