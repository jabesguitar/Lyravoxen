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
    string ReasonCode)
{
    public double? DriftMillisecondsPerMinute { get; init; }
}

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
        // One occurrence must retain one section identity and may not reappear
        // after the sequence has advanced to a later occurrence.
        var completedOccurrences = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 1; i < anchors.Count; i++)
        {
            var previous = anchors[i - 1];
            var current = anchors[i];
            if (string.Equals(previous.OccurrenceId, current.OccurrenceId, StringComparison.Ordinal))
            {
                if (!string.Equals(previous.SectionId, current.SectionId, StringComparison.Ordinal))
                    return Empty("occurrence_section_identity_conflict");
                continue;
            }

            completedOccurrences.Add(previous.OccurrenceId);
            if (completedOccurrences.Contains(current.OccurrenceId))
                return Empty("occurrence_reappears_after_later_occurrence");
        }

        var offsets = anchors.Select(a => (a.PlaybackSeconds - a.ReferenceSeconds) * 1000d).ToArray();
        var median = Percentile(offsets.OrderBy(x => x).ToArray(), 0.50);
        var residuals = offsets.Select(x => Math.Abs(x - median)).OrderBy(x => x).ToArray();
        var drift = CalculateDriftMillisecondsPerMinute(anchors, offsets);
        return new PlaybackReferenceMapResult(true, true, anchors.ToArray(), median,
            Percentile(residuals, 0.95), residuals[^1], "diagnostic_map_requires_acoustic_validation")
            { DriftMillisecondsPerMinute = drift };
    }

    /// <summary>
    /// Interpolates a candidate playback time between monotonic anchors.
    /// The result remains diagnostic-only because Build always sets NeedsReview=true.
    /// Extrapolation is intentionally prohibited.
    /// </summary>
    public static bool TryMapPlaybackSeconds(
        PlaybackReferenceMapResult? map, double referenceSeconds, out double playbackSeconds)
    {
        playbackSeconds = 0;
        if (map is null || !map.IsComparable || map.Anchors is null || map.Anchors.Count < 2 ||
            !double.IsFinite(referenceSeconds))
            return false;

        var anchors = map.Anchors;
        if (referenceSeconds < anchors[0].ReferenceSeconds ||
            referenceSeconds > anchors[^1].ReferenceSeconds)
            return false;

        for (var i = 1; i < anchors.Count; i++)
        {
            var right = anchors[i];
            if (referenceSeconds > right.ReferenceSeconds) continue;
            var left = anchors[i - 1];
            var referenceSpan = right.ReferenceSeconds - left.ReferenceSeconds;
            var playbackSpan = right.PlaybackSeconds - left.PlaybackSeconds;
            if (referenceSpan <= 0 || playbackSpan <= 0) return false;
            var fraction = (referenceSeconds - left.ReferenceSeconds) / referenceSpan;
            playbackSeconds = left.PlaybackSeconds + fraction * playbackSpan;
            return double.IsFinite(playbackSeconds) && playbackSeconds >= 0;
        }

        return false;
    }

    private static double? CalculateDriftMillisecondsPerMinute(IReadOnlyList<PlaybackReferenceAnchor> anchors, IReadOnlyList<double> offsetsMilliseconds)
    {
        if (anchors.Count != offsetsMilliseconds.Count || anchors.Count < 2) return null;
        var meanTime = anchors.Average(a => a.ReferenceSeconds);
        var meanOffset = offsetsMilliseconds.Average();
        var covariance = 0d;
        var variance = 0d;
        for (var i = 0; i < anchors.Count; i++)
        {
            var deltaTime = anchors[i].ReferenceSeconds - meanTime;
            covariance += deltaTime * (offsetsMilliseconds[i] - meanOffset);
            variance += deltaTime * deltaTime;
        }
        if (!double.IsFinite(variance) || variance <= 1e-12) return null;
        var drift = covariance / variance * 60d;
        return double.IsFinite(drift) ? drift : null;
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
