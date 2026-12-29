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

public sealed record VocalAlignmentOccurrenceDiagnostic(
    string SectionId,
    string OccurrenceId,
    bool IsComparable,
    int OriginalWordCount,
    int VocalWordCount,
    int MatchedWordCount,
    int MissingWordCount,
    int ExtraWordCount,
    double? MedianBoundaryDeltaMilliseconds,
    double? P95BoundaryDeltaMilliseconds,
    double? MaximumBoundaryDeltaMilliseconds,
    double? InitialStartOffsetMilliseconds,
    double? FinalStartOffsetMilliseconds,
    double? CumulativeDriftMilliseconds,
    IReadOnlyList<string> Issues);

public sealed record VocalAlignmentDiagnosticsReport(
    VocalAlignmentComparisonReport Comparison,
    IReadOnlyList<VocalAlignmentSegmentDiagnostic> Segments,
    bool NeedsReview,
    IReadOnlyList<string> ReviewReasons)
{
    public IReadOnlyList<VocalAlignmentOccurrenceDiagnostic> Occurrences { get; init; } =
        Array.Empty<VocalAlignmentOccurrenceDiagnostic>();
}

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
        var occurrences = AnalyzeOccurrences(originalCues, vocalCues);
        foreach (var occurrence in occurrences.Where(item => !item.IsComparable))
            reasons.Add($"Occurrence {occurrence.SectionId}/{occurrence.OccurrenceId}: " +
                        string.Join(" ", occurrence.Issues));

        // This diagnostic report never approves or promotes an engine result.
        return new VocalAlignmentDiagnosticsReport(comparison, segments, true,
            reasons.Distinct(StringComparer.Ordinal).ToArray())
        { Occurrences = occurrences };
    }

    private static IReadOnlyList<VocalAlignmentOccurrenceDiagnostic> AnalyzeOccurrences(
        IReadOnlyList<WordCue> originalCues,
        IReadOnlyList<WordCue> vocalCues)
    {
        // Legacy timelines without stable occurrence identity retain the original global report.
        if (originalCues.Any(cue => string.IsNullOrWhiteSpace(cue.SectionId) ||
                                   string.IsNullOrWhiteSpace(cue.OccurrenceId)) ||
            vocalCues.Any(cue => string.IsNullOrWhiteSpace(cue.SectionId) ||
                                string.IsNullOrWhiteSpace(cue.OccurrenceId)))
            return Array.Empty<VocalAlignmentOccurrenceDiagnostic>();

        var originalGroups = originalCues.GroupBy(cue => (cue.SectionId, cue.OccurrenceId))
            .ToDictionary(group => group.Key, group => group.ToArray());
        var vocalGroups = vocalCues.GroupBy(cue => (cue.SectionId, cue.OccurrenceId))
            .ToDictionary(group => group.Key, group => group.ToArray());
        var keys = originalGroups.Keys.Concat(vocalGroups.Keys).Distinct()
            .Select(key => new
            {
                Key = key,
                FirstTime = Math.Min(
                    originalGroups.TryGetValue(key, out var original) ? original[0].StartSeconds : double.PositiveInfinity,
                    vocalGroups.TryGetValue(key, out var vocal) ? vocal[0].StartSeconds : double.PositiveInfinity)
            })
            .OrderBy(item => item.FirstTime)
            .ThenBy(item => item.Key.SectionId, StringComparer.Ordinal)
            .ThenBy(item => item.Key.OccurrenceId, StringComparer.Ordinal)
            .ToArray();

        var results = new List<VocalAlignmentOccurrenceDiagnostic>(keys.Length);
        foreach (var item in keys)
        {
            var hasOriginal = originalGroups.TryGetValue(item.Key, out var original);
            var hasVocal = vocalGroups.TryGetValue(item.Key, out var vocal);
            if (!hasOriginal)
            {
                results.Add(new(item.Key.SectionId, item.Key.OccurrenceId, false, 0,
                    vocal!.Length, 0, 0, vocal.Length, null, null, null, null, null, null,
                    new[] { "candidate_occurrence_not_in_reference" }));
                continue;
            }
            if (!hasVocal)
            {
                results.Add(new(item.Key.SectionId, item.Key.OccurrenceId, false, original!.Length,
                    0, 0, original.Length, 0, null, null, null, null, null, null,
                    new[] { "reference_occurrence_missing_from_candidate" }));
                continue;
            }

            var comparison = VocalAlignmentComparisonService.Compare(original!, vocal!);
            results.Add(new(item.Key.SectionId, item.Key.OccurrenceId, comparison.IsComparable,
                comparison.OriginalWordCount, comparison.VocalWordCount,
                comparison.MatchedWordCount, comparison.MissingFromVocalCount,
                comparison.ExtraInVocalCount, comparison.MedianBoundaryDeltaMilliseconds,
                comparison.P95BoundaryDeltaMilliseconds, comparison.MaximumBoundaryDeltaMilliseconds,
                comparison.InitialStartOffsetMilliseconds, comparison.FinalStartOffsetMilliseconds,
                comparison.CumulativeDriftMilliseconds, comparison.Issues));
        }
        return results;
    }
}
