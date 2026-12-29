using Lyravoxen.Models;

namespace Lyravoxen.Services;

public enum AlignmentConsensusStatus { Consensus, Divergent, InsufficientEvidence }

public sealed record AlignmentEngineTimeline(
    string EngineId, string EngineVersion, IReadOnlyList<WordCue> Cues);

public sealed record AlignmentEngineConsensusReport(
    AlignmentConsensusStatus Status, int EligibleEngineCount, int ComparedWordCount,
    int TokenConflictCount, double Coverage, double? P95BoundaryDisagreementMilliseconds,
    double? MaximumBoundaryDisagreementMilliseconds, IReadOnlyList<string> Issues)
{
    public bool RequiresHumanReview => true;
    public bool ProducesMergedTimeline => false;
}

/// <summary>
/// Diagnoses agreement across every engine pair. Timelines are aligned by ordered token
/// sequence (and occurrence identity when supplied), never by raw array index. It does not
/// average timestamps, select a winner, merge timelines, or promote cues.
/// </summary>
public static class AlignmentEngineConsensusService
{
    private const int MaximumEngines = 12;
    private const int MaximumCues = 2500;
    private const int MaximumLcsCellsPerPair = 1_000_000;
    private const long MaximumTotalLcsCells = 8_000_000;

    public static AlignmentEngineConsensusReport Compare(
        IReadOnlyList<AlignmentEngineTimeline>? timelines,
        int expectedWordCount,
        double agreementToleranceMilliseconds = 80,
        double minimumCoverage = 0.8)
    {
        if (timelines is null || expectedWordCount is <= 0 or > MaximumCues ||
            !double.IsFinite(agreementToleranceMilliseconds) || agreementToleranceMilliseconds is < 1 or > 2000 ||
            !double.IsFinite(minimumCoverage) || minimumCoverage is < 0.1 or > 1)
            return Empty("invalid_input");
        if (timelines.Count < 2 || timelines.Count > MaximumEngines)
            return Empty("at_least_two_and_at_most_twelve_engines_required");

        var eligible = timelines.Where(t => !string.IsNullOrWhiteSpace(t.EngineId) &&
            !string.IsNullOrWhiteSpace(t.EngineVersion) && t.Cues is { Count: > 0 and <= MaximumCues } &&
            WordCueTimelineValidator.IsValid(t.Cues) &&
            t.Cues.All(c => !string.IsNullOrWhiteSpace(LyricsPreviewService.Normalize(c.Text)))).ToArray();
        if (eligible.Length < 2)
            return Empty("fewer_than_two_valid_versioned_engine_timelines");

        if (eligible.GroupBy(t => t.EngineId, StringComparer.Ordinal).Any(group => group.Count() > 1))
            return Empty("engine_ids_must_be_unique_per_comparison");

        var usesOccurrenceIdentity = eligible.SelectMany(t => t.Cues).Any(HasOccurrenceIdentity);
        if (usesOccurrenceIdentity && eligible.SelectMany(t => t.Cues).Any(c => !HasCompleteOccurrenceIdentity(c)))
            return Empty("incomplete_occurrence_identity");

        var boundaryDeltas = new List<double>();
        var pairMatchedCounts = new List<int>();
        var unmatchedCount = 0;
        long totalLcsCells = 0;

        for (var leftEngine = 0; leftEngine < eligible.Length; leftEngine++)
        {
            var leftCues = eligible[leftEngine].Cues;
            var leftKeys = leftCues.Select(c => BuildKey(c, usesOccurrenceIdentity)).ToArray();
            for (var rightEngine = leftEngine + 1; rightEngine < eligible.Length; rightEngine++)
            {
                var rightCues = eligible[rightEngine].Cues;
                var rightKeys = rightCues.Select(c => BuildKey(c, usesOccurrenceIdentity)).ToArray();
                var cells = (long)leftKeys.Length * rightKeys.Length;
                if (cells > MaximumLcsCellsPerPair || totalLcsCells + cells > MaximumTotalLcsCells)
                    return Empty("sequence_alignment_budget_exceeded");
                totalLcsCells += cells;

                var mapping = AlignByLcs(leftKeys, rightKeys);
                var matchedCount = mapping.Count(index => index >= 0);
                pairMatchedCounts.Add(matchedCount);
                unmatchedCount += (leftCues.Count - matchedCount) + (rightCues.Count - matchedCount);

                for (var wordIndex = 0; wordIndex < mapping.Length; wordIndex++)
                {
                    var mappedIndex = mapping[wordIndex];
                    if (mappedIndex < 0) continue;
                    var left = leftCues[wordIndex];
                    var right = rightCues[mappedIndex];
                    boundaryDeltas.Add(Math.Abs(left.StartSeconds - right.StartSeconds) * 1000d);
                    boundaryDeltas.Add(Math.Abs(left.EndSeconds - right.EndSeconds) * 1000d);
                }
            }
        }

        var compared = pairMatchedCounts.Min();
        var coverage = Math.Min(1d, (double)compared / expectedWordCount);
        if (boundaryDeltas.Count == 0)
            return new(AlignmentConsensusStatus.InsufficientEvidence, eligible.Length, compared,
                unmatchedCount, coverage, null, null,
                new[] { "no_common_token_positions_between_engine_pairs" });

        var sorted = boundaryDeltas.OrderBy(value => value).ToArray();
        var p95 = Percentile(sorted, 0.95);
        var max = sorted[^1];
        var status = coverage >= minimumCoverage && unmatchedCount == 0 &&
            p95 <= agreementToleranceMilliseconds
            ? AlignmentConsensusStatus.Consensus : AlignmentConsensusStatus.Divergent;
        var issues = new List<string>();
        if (unmatchedCount > 0)
            issues.Add($"{unmatchedCount} unmatched sequence token(s) across pairwise engine comparisons (substitution, omission, or insertion).");
        if (coverage < minimumCoverage) issues.Add("Minimum pairwise common-token coverage is below threshold.");
        if (p95 > agreementToleranceMilliseconds) issues.Add("P95 pairwise boundary disagreement exceeds tolerance.");
        issues.Add("Pairwise diagnostic only: no timestamp averaging, engine selection, timeline merge, or cue promotion performed.");
        return new(status, eligible.Length, compared, unmatchedCount, coverage, p95, max, issues);
    }

    private static int[] AlignByLcs(IReadOnlyList<string> left, IReadOnlyList<string> right)
    {
        var n = left.Count;
        var m = right.Count;
        var lcs = new int[n + 1, m + 1];
        for (var i = n - 1; i >= 0; i--)
        for (var j = m - 1; j >= 0; j--)
            lcs[i, j] = string.Equals(left[i], right[j], StringComparison.Ordinal)
                ? lcs[i + 1, j + 1] + 1
                : Math.Max(lcs[i + 1, j], lcs[i, j + 1]);

        var mapping = Enumerable.Repeat(-1, n).ToArray();
        var leftIndex = 0;
        var rightIndex = 0;
        while (leftIndex < n && rightIndex < m)
        {
            if (string.Equals(left[leftIndex], right[rightIndex], StringComparison.Ordinal))
            {
                mapping[leftIndex++] = rightIndex++;
            }
            else if (lcs[leftIndex + 1, rightIndex] >= lcs[leftIndex, rightIndex + 1])
            {
                leftIndex++;
            }
            else
            {
                rightIndex++;
            }
        }
        return mapping;
    }

    private static bool HasOccurrenceIdentity(WordCue cue) =>
        !string.IsNullOrWhiteSpace(cue.SectionId) ||
        !string.IsNullOrWhiteSpace(cue.OccurrenceId) ||
        !string.IsNullOrWhiteSpace(cue.Layer);

    private static bool HasCompleteOccurrenceIdentity(WordCue cue) =>
        !string.IsNullOrWhiteSpace(cue.SectionId) &&
        !string.IsNullOrWhiteSpace(cue.OccurrenceId) &&
        !string.IsNullOrWhiteSpace(cue.Layer);

    private static string BuildKey(WordCue cue, bool useIdentity)
    {
        var token = LyricsPreviewService.Normalize(cue.Text);
        if (!useIdentity) return token;
        var section = cue.SectionId.Trim();
        var occurrence = cue.OccurrenceId.Trim();
        var layer = cue.Layer.Trim();
        return $"{section.Length}:{section}{occurrence.Length}:{occurrence}{layer.Length}:{layer}{token.Length}:{token}";
    }

    private static double Percentile(IReadOnlyList<double> sorted, double percentile)
    {
        var position = (sorted.Count - 1) * percentile;
        var lower = (int)Math.Floor(position);
        var upper = (int)Math.Ceiling(position);
        return lower == upper ? sorted[lower] :
            sorted[lower] + (sorted[upper] - sorted[lower]) * (position - lower);
    }

    private static AlignmentEngineConsensusReport Empty(string reason) =>
        new(AlignmentConsensusStatus.InsufficientEvidence, 0, 0, 0, 0, null, null, new[] { reason });
}
