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
/// Diagnoses agreement across independently versioned engines. It deliberately does not
/// average timestamps, select a winner, or create a merged/promoted timeline.
/// </summary>
public static class AlignmentEngineConsensusService
{
    private const int MaximumEngines = 12;
    private const int MaximumCues = 2500;

    public static AlignmentEngineConsensusReport Compare(
        IReadOnlyList<AlignmentEngineTimeline>? timelines,
        int expectedWordCount,
        double agreementToleranceMilliseconds = 80,
        double minimumCoverage = 0.8)
    {
        var issues = new List<string>();
        if (timelines is null || expectedWordCount <= 0 ||
            !double.IsFinite(agreementToleranceMilliseconds) || agreementToleranceMilliseconds is < 1 or > 2000 ||
            !double.IsFinite(minimumCoverage) || minimumCoverage is < 0.1 or > 1)
            return Empty("invalid_input");
        if (timelines.Count < 2 || timelines.Count > MaximumEngines)
            return Empty("at_least_two_and_at_most_twelve_engines_required");

        var eligible = timelines.Where(t => !string.IsNullOrWhiteSpace(t.EngineId) &&
            !string.IsNullOrWhiteSpace(t.EngineVersion) && t.Cues is { Count: > 0 and <= MaximumCues } &&
            WordCueTimelineValidator.IsValid(t.Cues)).ToArray();
        if (eligible.Length < 2)
            return Empty("fewer_than_two_valid_versioned_engine_timelines");

        var duplicateIds = eligible.GroupBy(t => t.EngineId, StringComparer.Ordinal)
            .Any(group => group.Count() > 1);
        if (duplicateIds) return Empty("engine_ids_must_be_unique_per_comparison");

        var tokenConflicts = 0;
        var boundaryDeltas = new List<double>();
        var compared = 0;
        for (var wordIndex = 0; wordIndex < expectedWordCount; wordIndex++)
        {
            var present = eligible.Where(t => wordIndex < t.Cues.Count).ToArray();
            if (present.Length < 2) continue;
            var tokens = present.Select(t => LyricsPreviewService.Normalize(t.Cues[wordIndex].Text)).ToArray();
            if (tokens.Any(token => token.Length == 0) || tokens.Distinct(StringComparer.Ordinal).Count() > 1)
            {
                tokenConflicts++;
                continue;
            }
            compared++;
            for (var i = 0; i < present.Length; i++)
            for (var j = i + 1; j < present.Length; j++)
            {
                boundaryDeltas.Add(Math.Abs(present[i].Cues[wordIndex].StartSeconds -
                    present[j].Cues[wordIndex].StartSeconds) * 1000d);
                boundaryDeltas.Add(Math.Abs(present[i].Cues[wordIndex].EndSeconds -
                    present[j].Cues[wordIndex].EndSeconds) * 1000d);
            }
        }

        var coverage = (double)compared / expectedWordCount;
        if (boundaryDeltas.Count == 0)
            return new(AlignmentConsensusStatus.InsufficientEvidence, eligible.Length, compared,
                tokenConflicts, coverage, null, null,
                new[] { "no_common_token_positions_with_two_engines" });

        var sorted = boundaryDeltas.OrderBy(value => value).ToArray();
        var p95 = Percentile(sorted, 0.95);
        var max = sorted[^1];
        var status = coverage >= minimumCoverage && tokenConflicts == 0 &&
            p95 <= agreementToleranceMilliseconds
            ? AlignmentConsensusStatus.Consensus : AlignmentConsensusStatus.Divergent;
        if (tokenConflicts > 0) issues.Add($"{tokenConflicts} word position(s) have token disagreement.");
        if (coverage < minimumCoverage) issues.Add("Common token coverage is below threshold.");
        if (p95 > agreementToleranceMilliseconds) issues.Add("P95 boundary disagreement exceeds tolerance.");
        issues.Add("Diagnostic only: no timestamp averaging, engine selection, or cue promotion performed.");
        return new(status, eligible.Length, compared, tokenConflicts, coverage, p95, max, issues);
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
