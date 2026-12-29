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


public sealed record PlaybackReferenceOccurrenceAgreement(
    string SectionId,
    string OccurrenceId,
    double CommonReferenceStartSeconds,
    double CommonReferenceEndSeconds,
    double AlternativeMinusBaselineStartMilliseconds,
    double AlternativeMinusBaselineEndMilliseconds)
{
    // Both maps are linear within the paired anchors, so the maximum absolute
    // disagreement on the common interval is attained at one of its endpoints.
    public double MaximumAbsoluteDisagreementMilliseconds =>
        Math.Max(Math.Abs(AlternativeMinusBaselineStartMilliseconds),
            Math.Abs(AlternativeMinusBaselineEndMilliseconds));
}

public sealed record PlaybackReferenceMapAgreement(
    bool IsComparable,
    int BaselineOccurrenceCount,
    int AlternativeOccurrenceCount,
    IReadOnlyList<PlaybackReferenceOccurrenceAgreement> ComparedOccurrences,
    int MissingOrNonOverlappingOccurrenceCount,
    string ReasonCode)
{
    public bool NeedsReview => true;
    public bool CanApplyAutomatically => false;
    public bool IsAcousticAcceptanceEvidence => false;
    public bool AllOccurrencesCompared => IsComparable && MissingOrNonOverlappingOccurrenceCount == 0;
    public double? MaximumAbsoluteDisagreementMilliseconds => ComparedOccurrences.Count == 0
        ? null : ComparedOccurrences.Max(x => x.MaximumAbsoluteDisagreementMilliseconds);
}

/// <summary>
/// Diagnostic-only transfer map from a vocal reference recording to an instrumental
/// playback. It never creates WordCue values or authorizes projection.
/// </summary>
public static class PlaybackReferenceMapper
{
    /// <summary>
    /// Allowed playback/reference duration ratio inside one occurrence. Normal real-audio
    /// stanzas stay within about 0.84x..1.07x; a held playback plateau compresses a stanza
    /// to about 0.69x or less. Diagnostic only; it does not authorize projection.
    /// </summary>
    public const double MinimumOccurrenceDurationRatio = 0.70;
    public const double MaximumOccurrenceDurationRatio = 1.45;
    public const double MinimumDurationRatioSpanSeconds = 8;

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
            // V438-P18: the continuity bound limits the silence/jump BETWEEN occurrences.
            // The span from the start anchor to the end anchor of the SAME occurrence is the
            // duration of that matched stanza (segments may hold up to 512 frames, about 128 s),
            // so a stanza longer than the bound is continuous evidence, not a discontinuity.
            (!string.Equals(pair.First.OccurrenceId, pair.Second.OccurrenceId, StringComparison.Ordinal) &&
             (pair.Second.ReferenceSeconds - pair.First.ReferenceSeconds > maximumAnchorGapSeconds ||
              pair.Second.PlaybackSeconds - pair.First.PlaybackSeconds > maximumAnchorGapSeconds))))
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

        // V438-P20: consecutive anchors of the SAME occurrence bound one matched stanza.
        // A monotonic path can still be badly distorted when the alignment holds the playback
        // still while the reference advances (or the reverse), so the stanza is squeezed or
        // stretched far beyond normal tempo variation. Judge that duration ratio only on spans
        // of at least MinimumDurationRatioSpanSeconds, where frame quantization is negligible.
        for (var i = 1; i < anchors.Count; i++)
        {
            var previous = anchors[i - 1];
            var current = anchors[i];
            if (!string.Equals(previous.OccurrenceId, current.OccurrenceId, StringComparison.Ordinal))
                continue;
            var referenceSpan = current.ReferenceSeconds - previous.ReferenceSeconds;
            var playbackSpan = current.PlaybackSeconds - previous.PlaybackSeconds;
            if (referenceSpan < MinimumDurationRatioSpanSeconds)
                continue;
            var durationRatio = playbackSpan / referenceSpan;
            if (durationRatio < MinimumOccurrenceDurationRatio ||
                durationRatio > MaximumOccurrenceDurationRatio)
                return Empty("occurrence_duration_ratio_out_of_range");
        }

        var offsets = anchors.Select(a => (a.PlaybackSeconds - a.ReferenceSeconds) * 1000d).ToArray();
        var median = Percentile(offsets.OrderBy(x => x).ToArray(), 0.50);
        var residuals = offsets.Select(x => Math.Abs(x - median)).OrderBy(x => x).ToArray();
        return new PlaybackReferenceMapResult(true, true, anchors.ToArray(), median,
            Percentile(residuals, 0.95), residuals[^1], "diagnostic_map_requires_acoustic_validation");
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


    /// <summary>
    /// Maps an interval only within its own diagnostic occurrence pair.
    /// No extrapolation, trust promotion, or UI dependency.
    /// </summary>
    public static bool TryMapOccurrenceInterval(
        PlaybackReferenceMapResult? map, string sectionId, string occurrenceId,
        double startSeconds, double endSeconds, out double mappedStart, out double mappedEnd)
    {
        mappedStart = mappedEnd = 0;
        return TryCreateOccurrenceIntervalMapper(map, out var transfer) &&
            transfer!(sectionId, occurrenceId, startSeconds, endSeconds, out mappedStart, out mappedEnd);
    }

    public delegate bool OccurrenceIntervalMapper(string sectionId, string occurrenceId,
        double startSeconds, double endSeconds, out double mappedStart, out double mappedEnd);

    /// <summary>
    /// Validates and snapshots the candidate map once for repeated line/word lookups.
    /// The captured occurrence pairs are independent of later changes to the caller's list.
    /// Diagnostic only: this does not grant cue or projection authority.
    /// </summary>
    public static bool TryCreateOccurrenceIntervalMapper(PlaybackReferenceMapResult? map,
        out OccurrenceIntervalMapper? transfer, CancellationToken cancellationToken = default)
    {
        transfer = null;
        cancellationToken.ThrowIfCancellationRequested();
        if (!TryGetOccurrencePairs(map, cancellationToken, out var pairs)) return false;
        transfer = (string sectionId, string occurrenceId, double startSeconds, double endSeconds,
            out double mappedStart, out double mappedEnd) =>
        {
            mappedStart = mappedEnd = 0;
            if (string.IsNullOrWhiteSpace(sectionId) || string.IsNullOrWhiteSpace(occurrenceId) ||
                !double.IsFinite(startSeconds) || !double.IsFinite(endSeconds) || endSeconds <= startSeconds ||
                !pairs.TryGetValue((sectionId, occurrenceId), out var pair) ||
                startSeconds < pair.Start.ReferenceSeconds || endSeconds > pair.End.ReferenceSeconds)
                return false;
            var start = MapWithinPair(pair, startSeconds);
            var end = MapWithinPair(pair, endSeconds);
            if (!double.IsFinite(start) || !double.IsFinite(end) || start < 0 || end <= start) return false;
            mappedStart = start;
            mappedEnd = end;
            return true;
        };
        return true;
    }

    /// <summary>
    /// Compares two diagnostic maps for the same caller-identified recording pair
    /// (e.g. FFT chroma versus Basic Pitch notes). Only matching occurrence IDs
    /// with overlapping source intervals are compared; never extrapolates or
    /// crosses an occurrence boundary. Agreement is not accuracy or approval.
    /// Requires exactly two anchors per occurrence, as emitted for one segment.
    /// </summary>
    public static PlaybackReferenceMapAgreement CompareDiagnosticMaps(
        PlaybackReferenceMapResult? baseline, PlaybackReferenceMapResult? alternative,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!TryGetOccurrencePairs(baseline, cancellationToken, out var left) ||
            !TryGetOccurrencePairs(alternative, cancellationToken, out var right))
            return new(false, 0, 0, Array.Empty<PlaybackReferenceOccurrenceAgreement>(), 0,
                "diagnostic_map_invalid_or_not_two_anchors_per_occurrence");

        var compared = new List<PlaybackReferenceOccurrenceAgreement>();
        var missing = 0;
        foreach (var pair in left)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!right.TryGetValue(pair.Key, out var other))
            {
                missing++;
                continue;
            }
            var start = Math.Max(pair.Value.Start.ReferenceSeconds, other.Start.ReferenceSeconds);
            var end = Math.Min(pair.Value.End.ReferenceSeconds, other.End.ReferenceSeconds);
            if (end <= start)
            {
                missing++;
                continue;
            }
            var startDelta = (MapWithinPair(other, start) - MapWithinPair(pair.Value, start)) * 1000d;
            var endDelta = (MapWithinPair(other, end) - MapWithinPair(pair.Value, end)) * 1000d;
            if (!double.IsFinite(startDelta) || !double.IsFinite(endDelta))
                return new(false, left.Count, right.Count, Array.Empty<PlaybackReferenceOccurrenceAgreement>(),
                    0, "diagnostic_map_disagreement_nonfinite");
            compared.Add(new(pair.Key.Section, pair.Key.Occurrence, start, end, startDelta, endDelta));
        }
        foreach (var key in right.Keys)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!left.ContainsKey(key)) missing++;
        }
        return new(compared.Count > 0, left.Count, right.Count, compared.AsReadOnly(), missing,
            compared.Count == 0 ? "diagnostic_maps_no_common_occurrence_interval" :
            missing > 0 ? "diagnostic_maps_partial_occurrence_agreement" :
            "diagnostic_maps_compared_requires_acoustic_validation");
    }

    private static bool TryGetOccurrencePairs(
        PlaybackReferenceMapResult? map, CancellationToken cancellationToken,
        out Dictionary<(string Section, string Occurrence),
            (PlaybackReferenceAnchor Start, PlaybackReferenceAnchor End)> pairs)
    {
        pairs = new();
        if (map is not { IsComparable: true, NeedsReview: true } ||
            map.Anchors is null || map.Anchors.Count is < 2 or > 5000 ||
            map.Anchors.Count % 2 != 0)
            return false;
        var occurrences = new HashSet<string>(StringComparer.Ordinal);
        PlaybackReferenceAnchor? previous = null;
        for (var index = 0; index < map.Anchors.Count; index += 2)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var start = map.Anchors[index];
            var end = map.Anchors[index + 1];
            if (!ValidAgreementAnchor(start) || !ValidAgreementAnchor(end) ||
                !string.Equals(start.SectionId, end.SectionId, StringComparison.Ordinal) ||
                !string.Equals(start.OccurrenceId, end.OccurrenceId, StringComparison.Ordinal) ||
                end.ReferenceSeconds <= start.ReferenceSeconds ||
                end.PlaybackSeconds <= start.PlaybackSeconds ||
                (previous is not null && (start.ReferenceSeconds <= previous.ReferenceSeconds ||
                    start.PlaybackSeconds <= previous.PlaybackSeconds)) ||
                !occurrences.Add(start.OccurrenceId))
                return false;
            pairs.Add((start.SectionId, start.OccurrenceId), (start, end));
            previous = end;
        }
        return true;
    }

    private static bool ValidAgreementAnchor(PlaybackReferenceAnchor? anchor) =>
        anchor is not null && double.IsFinite(anchor.ReferenceSeconds) &&
        double.IsFinite(anchor.PlaybackSeconds) && anchor.ReferenceSeconds >= 0 &&
        anchor.PlaybackSeconds >= 0 && !string.IsNullOrWhiteSpace(anchor.SectionId) &&
        !string.IsNullOrWhiteSpace(anchor.OccurrenceId);

    private static double MapWithinPair(
        (PlaybackReferenceAnchor Start, PlaybackReferenceAnchor End) pair, double sourceSeconds) =>
        pair.Start.PlaybackSeconds +
        (sourceSeconds - pair.Start.ReferenceSeconds) /
        (pair.End.ReferenceSeconds - pair.Start.ReferenceSeconds) *
        (pair.End.PlaybackSeconds - pair.Start.PlaybackSeconds);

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
