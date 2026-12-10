namespace Lyravoxen.Services;

public sealed record PlaybackReferenceAnchor(
    double ReferenceSeconds,
    double PlaybackSeconds,
    string SectionId,
    string OccurrenceId);

public sealed record PlaybackReferenceMapResult(
    bool IsComparable,
    bool NeedsReview,
    IReadOnlyList<PlaybackReferenceAnchor> Anchors,
    double? MedianOffsetMilliseconds,
    double? P95ResidualMilliseconds,
    double? MaximumResidualMilliseconds,
    string ReasonCode);

/// <summary>
/// Diagnostic-only transfer map from a vocal reference recording to an instrumental
/// playback. It never creates WordCue values or authorizes projection.
/// </summary>
public static class PlaybackReferenceMapper
{
    public static PlaybackReferenceMapResult Build(
        IReadOnlyList<PlaybackReferenceAnchor> anchors,
        int minimumAnchors = 4,
        double maximumAnchorGapSeconds = 20)
    {
        ArgumentNullException.ThrowIfNull(anchors);
        if (minimumAnchors is < 2 or > 1000 ||
            !double.IsFinite(maximumAnchorGapSeconds) || maximumAnchorGapSeconds <= 0)
            return Empty("invalid_mapper_options");
        if (anchors.Count < minimumAnchors)
            return Empty("insufficient_anchors");
        if (anchors.Any(a => a is null ||
            !double.IsFinite(a.ReferenceSeconds) || !double.IsFinite(a.PlaybackSeconds) ||
            a.ReferenceSeconds < 0 || a.PlaybackSeconds < 0 ||
            string.IsNullOrWhiteSpace(a.SectionId) || string.IsNullOrWhiteSpace(a.OccurrenceId)))
            return Empty("invalid_anchor");
        if (anchors.Zip(anchors.Skip(1)).Any(pair =>
            pair.First.ReferenceSeconds >= pair.Second.ReferenceSeconds ||
            pair.First.PlaybackSeconds >= pair.Second.PlaybackSeconds ||
            pair.Second.ReferenceSeconds - pair.First.ReferenceSeconds > maximumAnchorGapSeconds ||
            pair.Second.PlaybackSeconds - pair.First.PlaybackSeconds > maximumAnchorGapSeconds))
            return Empty("non_monotonic_or_discontinuous_path");
        // Consecutive anchors must stay within the same occurrence or advance to a new one;
        // an occurrence cannot reappear after a later section without an explicit new ID.
        for (var i = 1; i < anchors.Count; i++)
        {
            if (string.Equals(anchors[i - 1].OccurrenceId, anchors[i].OccurrenceId, StringComparison.Ordinal) &&
                !string.Equals(anchors[i - 1].SectionId, anchors[i].SectionId, StringComparison.Ordinal))
                return Empty("occurrence_section_identity_conflict");
        }

        var offsets = anchors.Select(a => (a.PlaybackSeconds - a.ReferenceSeconds) * 1000d).ToArray();
        var median = Percentile(offsets.OrderBy(x => x).ToArray(), 0.50);
        var residuals = offsets.Select(x => Math.Abs(x - median)).OrderBy(x => x).ToArray();
        return new PlaybackReferenceMapResult(true, true, anchors.ToArray(), median,
            Percentile(residuals, 0.95), residuals[^1], "diagnostic_map_requires_acoustic_validation");
    }

    private static PlaybackReferenceMapResult Empty(string reason) =>
        new(false, true, Array.Empty<PlaybackReferenceAnchor>(), null, null, null, reason);

    private static double Percentile(IReadOnlyList<double> values, double percentile)
    {
        var position = (values.Count - 1) * percentile;
        var lower = (int)Math.Floor(position);
        var upper = (int)Math.Ceiling(position);
        return lower == upper ? values[lower] :
            values[lower] + (values[upper] - values[lower]) * (position - lower);
    }
}
