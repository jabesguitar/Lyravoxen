using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record VocalAlignmentWordDelta(
    string Token,
    int OriginalIndex,
    int VocalIndex,
    double StartDeltaMilliseconds,
    double EndDeltaMilliseconds);

public sealed record VocalAlignmentComparisonReport(
    bool IsComparable,
    int OriginalWordCount,
    int VocalWordCount,
    int MatchedWordCount,
    int MissingFromVocalCount,
    int ExtraInVocalCount,
    double? MedianBoundaryDeltaMilliseconds,
    double? P95BoundaryDeltaMilliseconds,
    double? MaximumBoundaryDeltaMilliseconds,
    double? InitialStartOffsetMilliseconds,
    double? FinalStartOffsetMilliseconds,
    double? CumulativeDriftMilliseconds,
    IReadOnlyList<VocalAlignmentWordDelta> WordDeltas,
    IReadOnlyList<string> Issues)
{
    /// <summary>Comparison metrics never authorize automatic profile approval or application.</summary>
    public bool RequiresHumanReview => true;
}

/// <summary>
/// Compares word timelines generated from the original mix and an isolated vocal stem.
/// This is a diagnostic comparator only: it does not align audio, alter cues, or approve results.
/// </summary>
public static class VocalAlignmentComparisonService
{
    private const int MaximumCueCount = 2500;

    public static VocalAlignmentComparisonReport Compare(
        IReadOnlyList<WordCue> originalCues,
        IReadOnlyList<WordCue> vocalCues)
    {
        ArgumentNullException.ThrowIfNull(originalCues);
        ArgumentNullException.ThrowIfNull(vocalCues);

        var issues = new List<string>();
        if (originalCues.Count == 0 || originalCues.Count > MaximumCueCount ||
            vocalCues.Count == 0 || vocalCues.Count > MaximumCueCount)
            issues.Add("Timeline is empty or exceeds the comparison safety limit.");

        if (issues.Count == 0 && !WordCueTimelineValidator.IsValid(originalCues))
            issues.Add("Original-mix timeline is invalid or out of order.");
        if (issues.Count == 0 && !WordCueTimelineValidator.IsValid(vocalCues))
            issues.Add("Vocal-stem timeline is invalid or out of order.");

        var originalTokens = originalCues.Select(cue => LyricsPreviewService.Normalize(cue.Text)).ToArray();
        var vocalTokens = vocalCues.Select(cue => LyricsPreviewService.Normalize(cue.Text)).ToArray();
        if (issues.Count == 0 &&
            (originalTokens.Any(token => token.Length == 0 || token.Contains(' ')) ||
             vocalTokens.Any(token => token.Length == 0 || token.Contains(' '))))
            issues.Add("Each cue must contain exactly one normalizable word.");

        var usesOccurrenceIdentity = originalCues.Concat(vocalCues).Any(HasAnyOccurrenceIdentity);
        if (issues.Count == 0 && usesOccurrenceIdentity &&
            (originalCues.Any(cue => !HasCompleteOccurrenceIdentity(cue)) ||
             vocalCues.Any(cue => !HasCompleteOccurrenceIdentity(cue))))
            issues.Add("When occurrence identity is used, every cue must include section_id, occurrence_id and layer.");

        if (issues.Count > 0)
            return NotComparable(originalCues.Count, vocalCues.Count, issues);

        var originalKeys = usesOccurrenceIdentity
            ? originalCues.Select((cue, index) => BuildOccurrenceKey(cue, originalTokens[index])).ToArray()
            : originalTokens;
        var vocalKeys = usesOccurrenceIdentity
            ? vocalCues.Select((cue, index) => BuildOccurrenceKey(cue, vocalTokens[index])).ToArray()
            : vocalTokens;

        var n = originalTokens.Length;
        var m = vocalTokens.Length;
        var lcs = new int[n + 1, m + 1];
        for (var i = n - 1; i >= 0; i--)
        {
            for (var j = m - 1; j >= 0; j--)
            {
                lcs[i, j] = string.Equals(originalKeys[i], vocalKeys[j], StringComparison.Ordinal)
                    ? lcs[i + 1, j + 1] + 1
                    : Math.Max(lcs[i + 1, j], lcs[i, j + 1]);
            }
        }

        var deltas = new List<VocalAlignmentWordDelta>(lcs[0, 0]);
        var originalIndex = 0;
        var vocalIndex = 0;
        while (originalIndex < n && vocalIndex < m)
        {
            if (string.Equals(originalKeys[originalIndex], vocalKeys[vocalIndex], StringComparison.Ordinal))
            {
                var original = originalCues[originalIndex];
                var vocal = vocalCues[vocalIndex];
                deltas.Add(new VocalAlignmentWordDelta(
                    originalTokens[originalIndex],
                    originalIndex,
                    vocalIndex,
                    Math.Abs(vocal.StartSeconds - original.StartSeconds) * 1000d,
                    Math.Abs(vocal.EndSeconds - original.EndSeconds) * 1000d));
                originalIndex++;
                vocalIndex++;
            }
            else if (lcs[originalIndex + 1, vocalIndex] >= lcs[originalIndex, vocalIndex + 1])
            {
                originalIndex++;
            }
            else
            {
                vocalIndex++;
            }
        }

        if (deltas.Count == 0)
            return NotComparable(n, m, new[] { "No matching word occurrences were found between timelines." });

        var boundaryDeltas = deltas
            .SelectMany(delta => new[] { delta.StartDeltaMilliseconds, delta.EndDeltaMilliseconds })
            .OrderBy(value => value)
            .ToArray();
        var offsets = deltas.Select(delta =>
            (vocalCues[delta.VocalIndex].StartSeconds - originalCues[delta.OriginalIndex].StartSeconds) * 1000d).ToArray();

        var missing = n - deltas.Count;
        var extra = m - deltas.Count;
        if (missing > 0) issues.Add($"{missing} original word occurrence(s) are missing from the vocal timeline.");
        if (extra > 0) issues.Add($"{extra} extra word occurrence(s) exist in the vocal timeline.");

        return new VocalAlignmentComparisonReport(
            true,
            n,
            m,
            deltas.Count,
            missing,
            extra,
            Percentile(boundaryDeltas, 0.50),
            Percentile(boundaryDeltas, 0.95),
            boundaryDeltas[^1],
            offsets[0],
            offsets[^1],
            Math.Abs(offsets[^1] - offsets[0]),
            deltas,
            issues);
    }

    private static bool HasAnyOccurrenceIdentity(WordCue cue) =>
        !string.IsNullOrWhiteSpace(cue.SectionId) ||
        !string.IsNullOrWhiteSpace(cue.OccurrenceId) ||
        !string.IsNullOrWhiteSpace(cue.Layer);

    private static bool HasCompleteOccurrenceIdentity(WordCue cue) =>
        !string.IsNullOrWhiteSpace(cue.SectionId) &&
        !string.IsNullOrWhiteSpace(cue.OccurrenceId) &&
        !string.IsNullOrWhiteSpace(cue.Layer);

    private static string BuildOccurrenceKey(WordCue cue, string normalizedWord)
    {
        var section = cue.SectionId.Trim();
        var occurrence = cue.OccurrenceId.Trim();
        var layer = cue.Layer.Trim();
        return $"{section.Length}:{section}{occurrence.Length}:{occurrence}{layer.Length}:{layer}{normalizedWord.Length}:{normalizedWord}";
    }

    private static VocalAlignmentComparisonReport NotComparable(
        int originalCount,
        int vocalCount,
        IReadOnlyList<string> issues) =>
        new(false, originalCount, vocalCount, 0, originalCount, vocalCount,
            null, null, null, null, null, null,
            Array.Empty<VocalAlignmentWordDelta>(), issues);

    private static double Percentile(IReadOnlyList<double> sortedValues, double percentile)
    {
        if (sortedValues.Count == 0) return 0;
        var position = (sortedValues.Count - 1) * percentile;
        var lower = (int)Math.Floor(position);
        var upper = (int)Math.Ceiling(position);
        if (lower == upper) return sortedValues[lower];
        var fraction = position - lower;
        return sortedValues[lower] + (sortedValues[upper] - sortedValues[lower]) * fraction;
    }
}
