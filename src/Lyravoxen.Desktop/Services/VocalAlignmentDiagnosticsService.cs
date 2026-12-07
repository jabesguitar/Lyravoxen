using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record VocalAlignmentSegmentDiagnostic(
    int SegmentIndex,
    int OriginalStartIndex,
    int OriginalWordCount,
    int MatchedWordCount,
    int MissingWordCount,
    int ExtraWordCount,
    double? InitialStartOffsetMilliseconds,
    double? FinalStartOffsetMilliseconds,
    double? SegmentDriftMilliseconds);

public sealed record VocalAlignmentDiagnosticsReport(
    VocalAlignmentComparisonReport Comparison,
    IReadOnlyList<VocalAlignmentSegmentDiagnostic> Segments,
    bool NeedsReview,
    IReadOnlyList<string> ReviewReasons);

/// <summary>
/// Adds deterministic, text/time diagnostic windows to an existing original-vocal timeline comparison.
/// These are not acoustic-confidence or phoneme-accuracy metrics.
/// </summary>
public static class VocalAlignmentDiagnosticsService
{
    public static VocalAlignmentDiagnosticsReport Analyze(
        IReadOnlyList<WordCue> originalCues,
        IReadOnlyList<WordCue> vocalCues,
        int wordsPerSegment = 25)
    {
        ArgumentNullException.ThrowIfNull(originalCues);
        ArgumentNullException.ThrowIfNull(vocalCues);
        if (wordsPerSegment is < 1 or > 500)
            throw new ArgumentOutOfRangeException(nameof(wordsPerSegment));

        var comparison = VocalAlignmentComparisonService.Compare(originalCues, vocalCues);
        var reasons = new List<string>();
        var segments = new List<VocalAlignmentSegmentDiagnostic>();

        if (!comparison.IsComparable)
        {
            reasons.AddRange(comparison.Issues);
            reasons.Add("Timeline comparison is not valid; human review is mandatory.");
            return new VocalAlignmentDiagnosticsReport(comparison, segments, true, reasons);
        }

        var deltas = comparison.WordDeltas;
        for (var start = 0; start < originalCues.Count; start += wordsPerSegment)
        {
            var end = Math.Min(start + wordsPerSegment, originalCues.Count);
            var matched = deltas.Where(delta => delta.OriginalIndex >= start && delta.OriginalIndex < end)
                .OrderBy(delta => delta.OriginalIndex).ToArray();
            var matchedVocalIndices = deltas.Select(delta => delta.VocalIndex).ToHashSet();
            var extra = 0;
            for (var vocalIndex = 0; vocalIndex < vocalCues.Count; vocalIndex++)
            {
                if (matchedVocalIndices.Contains(vocalIndex))
                    continue;
                var previousMatch = deltas.Where(delta => delta.VocalIndex < vocalIndex)
                    .OrderBy(delta => delta.VocalIndex).LastOrDefault();
                var assignedOriginalIndex = previousMatch?.OriginalIndex ?? 0;
                if (assignedOriginalIndex >= start && assignedOriginalIndex < end ||
                    previousMatch is null && start == 0)
                    extra++;
            }
            var missing = (end - start) - matched.Length;
            double? initialOffset = matched.Length == 0 ? null :
                (vocalCues[matched[0].VocalIndex].StartSeconds - originalCues[matched[0].OriginalIndex].StartSeconds) * 1000d;
            double? finalOffset = matched.Length == 0 ? null :
                (vocalCues[matched[^1].VocalIndex].StartSeconds - originalCues[matched[^1].OriginalIndex].StartSeconds) * 1000d;
            var drift = initialOffset.HasValue && finalOffset.HasValue
                ? finalOffset.Value - initialOffset.Value
                : (double?)null;

            segments.Add(new VocalAlignmentSegmentDiagnostic(
                segments.Count, start, end - start, matched.Length, missing, extra,
                initialOffset, finalOffset, drift));

            if (missing > 0 || extra > 0)
                reasons.Add($"Segment {segments.Count}: {missing} omission(s), {extra} extra word(s).");
            if (drift.HasValue && Math.Abs(drift.Value) > 120)
                reasons.Add($"Segment {segments.Count}: observed start-offset drift exceeds 120 ms.");
            if (matched.Length == 0)
                reasons.Add($"Segment {segments.Count}: no matched occurrences.");
        }

        // This diagnostic report never approves or promotes an engine result.
        return new VocalAlignmentDiagnosticsReport(comparison, segments, true,
            reasons.Distinct(StringComparer.Ordinal).ToArray());
    }
}
