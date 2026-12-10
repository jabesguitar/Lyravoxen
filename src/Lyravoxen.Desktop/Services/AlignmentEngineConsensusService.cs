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
/// Diagnoses agreement across independently versioned engines. Timelines are aligned by
/// ordered token sequence (and occurrence identity when supplied), not by raw array index.
/// It deliberately does not average timestamps, select a winner, or promote a timeline.
/// </summary>
public static class AlignmentEngineConsensusService
{
    private const int MaximumEngines = 12;
    private const int MaximumCues = 2500;
    private const int MaximumLcsCells = 1_000_000;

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

        var reference = eligible[0].Cues;
        var referenceKeys = reference.Select(c => BuildKey(c, usesOccurrenceIdentity)).ToArray();
        var alignments = new List<int[]>(eligible.Length) { Enumerable.Range(0, reference.Count).ToArray() };
        var unmatchedCount = 0;

        for (var engineIndex = 1; engineIndex < eligible.Length; engineIndex++)
        {
            var candidate = eligible[engineIndex].Cues;
            var candidateKeys = candidate.Select(c => BuildKey(c, usesOccurrenceIdentity)).ToArray();
            if ((long)referenceKeys.Length * candidateKeys.Length > MaximumLcsCells)
                return Empty("sequence_alignment_budget_exceeded");
            var mapping = AlignByLcs(referenceKeys, candidateKeys);
            alignments.Add(mapping);
            unmatchedCount += mapping.Count(index => index < 0);
            var matchedCandidate = mapping.Where(index => index >= 0).ToHashSet();
            unmatchedCount += candidateKeys.Length - matchedCandidate.Count;
        }

        var boundaryDeltas = new List<double>();
        var compared = 0;
        for (var wordIndex = 0; wordIndex < reference.Count; wordIndex++)
        {
            var matched = new List<WordCue>();
            for (var engineIndex = 0; engineIndex < eligible.Length; engineIndex++)
            {
                var mappedIndex = alignments[engineIndex][wordIndex];
                if (mappedIndex >= 0) matched.Add(eligible[engineIndex].Cues[mappedIndex]);
            }
            if (matched.Count < 2) continue;
            compared++;
            for (var i = 0; i < matched.Count; i++)
            for (var j = i + 1; j < matched.Count; j++)
            {
                boundaryDeltas.Add(Math.Abs(matched[i].StartSeconds - matched[j].StartSeconds) * 1000d);
                boundaryDeltas.Add(Math.Abs(matched[i].EndSeconds - matched[j].EndSeconds) * 1000d);
            }
        }

        var coverage = (double)compared / expectedWordCount;
        if (boundaryDeltas.Count == 0)
            return new(AlignmentConsensusStatus.InsufficientEvidence, eligible.Length, compared,
                unmatchedCount, coverage, null, null,
                new[] { "no_common_token_positions_with_two_engines" });

        var sorted = boundaryDeltas.OrderBy(value => value).ToArray();
        var p95 = Percentile(sorted, 0.95);
        var max = sorted[^1];
        var status = coverage >= minimumCoverage && unmatchedCount == 0 &&
            p95 <= agreementToleranceMilliseconds
            ? AlignmentConsensusStatus.Consensus : AlignmentConsensusStatus.Divergent;
        var issues = new List<string>();
        if (unmatchedCount > 0)
            issues.Add($"{unmatchedCount} sequence position(s) were unmatched (substitution, omission, or insertion).");
        if (coverage < minimumCoverage) issues.Add("Common token coverage is below threshold.");
        if (p95 > agreementToleranceMilliseconds) issues.Add("P95 boundary disagreement exceeds tolerance.");
        issues.Add("Diagnostic only: sequence alignment was used for comparison; no timestamp averaging, engine selection, or cue promotion performed.");
        return new(status, eligible.Length, compared, unmatchedCount, coverage, p95, max, issues);
    }

    private static int[] AlignByLcs(IReadOnlyList<string> reference, IReadOnlyList<string> candidate)
    {
        var n = reference.Count;
        var m = candidate.Count;
        var lcs = new int[n + 1, m + 1];
        for (var i = n - 1; i >= 0; i--)
        for (var j = m - 1; j >= 0; j--)
            lcs[i, j] = string.Equals(reference[i], candidate[j], StringComparison.Ordinal)
                ? lcs[i + 1, j + 1] + 1
                : Math.Max(lcs[i + 1, j], lcs[i, j + 1]);

        var mapping = Enumerable.Repeat(-1, n).ToArray();
        var ri = 0;
        var ci = 0;
        while (ri < n && ci < m)
        {
            if (string.Equals(reference[ri], candidate[ci], StringComparison.Ordinal))
            {
                mapping[ri++] = ci++;
            }
            else if (lcs[ri + 1, ci] >= lcs[ri, ci + 1])
            {
                ri++;
            }
            else
            {
                ci++;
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
