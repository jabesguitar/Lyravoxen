using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record BenchmarkHumanAnnotation(
    string RecordingId,
    string AnnotatorId,
    IReadOnlyList<WordCue> Cues,
    bool IsAdjudicated);

public sealed record BenchmarkEngineExecution(
    string RecordingId,
    string RunId,
    string EngineId,
    string EngineVersion,
    double ElapsedMilliseconds,
    IReadOnlyList<WordCue> Cues);

public sealed record LyricSyncBenchmarkRecordingResult(
    string RecordingId,
    bool Eligible,
    int IndependentAnnotatorCount,
    bool HasAdjudicatedReference,
    int ExecutionCount,
    double? MedianLatencyMilliseconds,
    double? P95LatencyMilliseconds,
    double? MaximumLatencyMilliseconds,
    int MatchedOccurrences,
    int MissingOccurrences,
    int ExtraOccurrences,
    double? LexicalPrecision,
    double? LexicalCoverage,
    double? MedianObservedDriftMilliseconds,
    IReadOnlyList<string> Issues)
{
    public bool RequiresHumanReview => true;
    public int IndependentAnnotationPairCount { get; init; }
    public int InterAnnotatorMatchedWordCount { get; init; }
    public int InterAnnotatorMissingWordCount { get; init; }
    public int InterAnnotatorExtraWordCount { get; init; }
    public double? InterAnnotatorLexicalAgreement { get; init; }
    public double? MedianInterAnnotatorBoundaryDeltaMilliseconds { get; init; }
    public double? P95InterAnnotatorBoundaryDeltaMilliseconds { get; init; }
    public double? MaximumInterAnnotatorBoundaryDeltaMilliseconds { get; init; }
}

/// <summary>
/// Computes reproducible diagnostics only when independent human annotations, an independently
/// identified adjudication, and repeated comparable engine runs are supplied.
/// This service never creates or certifies acoustic ground truth.
/// </summary>
public static class LyricSyncBenchmarkService
{
    public static LyricSyncBenchmarkRecordingResult AnalyzeRecording(
        string recordingId,
        IReadOnlyList<BenchmarkHumanAnnotation> annotations,
        IReadOnlyList<BenchmarkEngineExecution> executions)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recordingId);
        ArgumentNullException.ThrowIfNull(annotations);
        ArgumentNullException.ThrowIfNull(executions);

        var issues = new List<string>();
        if (annotations.Any(item => item is null))
            issues.Add("Human annotation collection contains a null entry.");
        if (executions.Any(item => item is null))
            issues.Add("Engine execution collection contains a null entry.");
        if (issues.Count > 0)
            return Ineligible(recordingId, 0, false, 0, issues);

        var relevantAnnotations = annotations.Where(item =>
            string.Equals(item.RecordingId, recordingId, StringComparison.Ordinal)).ToArray();
        var relevantRuns = executions.Where(item =>
            string.Equals(item.RecordingId, recordingId, StringComparison.Ordinal)).ToArray();

        var independent = relevantAnnotations.Where(item => !item.IsAdjudicated).ToArray();
        var annotatorIds = independent.Select(item => item.AnnotatorId)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.Ordinal).ToArray();
        var annotatorCount = annotatorIds.Length;
        var adjudicated = relevantAnnotations.Where(item => item.IsAdjudicated).ToArray();

        if (annotatorCount < 2)
            issues.Add("At least two independent human annotators with distinct IDs are required.");
        if (independent.Any(item => string.IsNullOrWhiteSpace(item.AnnotatorId)))
            issues.Add("Every independent human annotation must identify its annotator.");
        if (adjudicated.Length != 1)
            issues.Add("Exactly one adjudicated human reference is required.");
        else
        {
            if (string.IsNullOrWhiteSpace(adjudicated[0].AnnotatorId))
                issues.Add("The adjudicator must have an independent non-empty identity.");
            else if (annotatorIds.Contains(adjudicated[0].AnnotatorId, StringComparer.Ordinal))
                issues.Add("The adjudicator identity cannot be shared with an independent annotator.");
        }

        if (relevantRuns.Length < 2)
            issues.Add("At least two engine executions are required for this recording.");
        if (relevantRuns.Any(run => string.IsNullOrWhiteSpace(run.RunId) ||
                                    string.IsNullOrWhiteSpace(run.EngineId) ||
                                    string.IsNullOrWhiteSpace(run.EngineVersion)))
            issues.Add("Every engine execution must identify its run, engine and engine version.");
        if (relevantRuns.Where(run => !string.IsNullOrWhiteSpace(run.RunId))
                .Select(run => run.RunId).Distinct(StringComparer.Ordinal).Count() != relevantRuns.Length)
            issues.Add("Engine execution RunIds must be unique for this recording.");
        if (relevantRuns.Any(run => !double.IsFinite(run.ElapsedMilliseconds) || run.ElapsedMilliseconds < 0))
            issues.Add("Execution latency contains invalid values.");
        if (relevantRuns.Any(run => run.Cues is null))
            issues.Add("Every engine execution must contain a word timeline.");
        if (relevantRuns.Select(run => run.EngineId + "@" + run.EngineVersion)
                .Distinct(StringComparer.Ordinal).Count() > 1)
            issues.Add("A recording report must contain executions from one engine version only.");

        if (adjudicated.Length == 1 && adjudicated[0].Cues is null)
            issues.Add("Adjudicated reference cues are required.");
        if (independent.Any(item => item.Cues is null || !WordCueTimelineValidator.IsValid(item.Cues)))
            issues.Add("Every independent human annotation must contain a valid word timeline.");

        if (adjudicated.Length == 1 && adjudicated[0].Cues is not null &&
            WordCueTimelineValidator.IsValid(adjudicated[0].Cues))
        {
            var reference = adjudicated[0].Cues;
            foreach (var annotation in independent.Where(item => item.Cues is not null))
            {
                var comparison = VocalAlignmentComparisonService.Compare(reference, annotation.Cues);
                if (!comparison.IsComparable)
                    issues.Add("An independent human annotation cannot be compared with the adjudicated reference.");
            }
            foreach (var run in relevantRuns.Where(item => item.Cues is not null))
            {
                var comparison = VocalAlignmentComparisonService.Compare(reference, run.Cues);
                if (!comparison.IsComparable)
                    issues.Add("An engine execution is not comparable with the adjudicated reference.");
            }
        }

        var interAnnotatorComparisons = new List<VocalAlignmentComparisonReport>();
        if (independent.Length >= 2 &&
            independent.All(item => item.Cues is not null && WordCueTimelineValidator.IsValid(item.Cues)))
        {
            for (var left = 0; left < independent.Length; left++)
            {
                for (var right = left + 1; right < independent.Length; right++)
                {
                    var pair = VocalAlignmentComparisonService.Compare(
                        independent[left].Cues!, independent[right].Cues!);
                    if (!pair.IsComparable)
                        issues.Add("Independent human annotations are not pairwise comparable: " +
                                   string.Join(" ", pair.Issues));
                    else
                        interAnnotatorComparisons.Add(pair);
                }
            }
        }

        if (issues.Count > 0)
            return Ineligible(recordingId, annotatorCount, adjudicated.Length == 1, relevantRuns.Length, issues);

        var referenceCues = adjudicated[0].Cues;
        var comparisons = relevantRuns.Select(run =>
            VocalAlignmentComparisonService.Compare(referenceCues, run.Cues)).ToArray();

        var matched = comparisons.Sum(report => report.MatchedWordCount);
        var missing = comparisons.Sum(report => report.MissingFromVocalCount);
        var extra = comparisons.Sum(report => report.ExtraInVocalCount);
        var precisionDenominator = matched + extra;
        var coverageDenominator = matched + missing;
        var drifts = comparisons.Where(report => report.CumulativeDriftMilliseconds.HasValue)
            .Select(report => report.CumulativeDriftMilliseconds!.Value).OrderBy(value => value).ToArray();
        var latencies = relevantRuns.Select(run => run.ElapsedMilliseconds).OrderBy(value => value).ToArray();

        var interMatched = interAnnotatorComparisons.Sum(report => report.MatchedWordCount);
        var interMissing = interAnnotatorComparisons.Sum(report => report.MissingFromVocalCount);
        var interExtra = interAnnotatorComparisons.Sum(report => report.ExtraInVocalCount);
        var interLexicalDenominator = interMatched + interMissing + interExtra;
        var interBoundaryDeltas = interAnnotatorComparisons
            .SelectMany(report => report.WordDeltas)
            .SelectMany(delta => new[] { delta.StartDeltaMilliseconds, delta.EndDeltaMilliseconds })
            .OrderBy(value => value).ToArray();

        return new LyricSyncBenchmarkRecordingResult(
            recordingId, true, annotatorCount, true, relevantRuns.Length,
            Percentile(latencies, 0.50), Percentile(latencies, 0.95), latencies[^1],
            matched, missing, extra,
            precisionDenominator == 0 ? null : (double)matched / precisionDenominator,
            coverageDenominator == 0 ? null : (double)matched / coverageDenominator,
            drifts.Length == 0 ? null : Percentile(drifts, 0.50),
            Array.Empty<string>())
        {
            IndependentAnnotationPairCount = interAnnotatorComparisons.Count,
            InterAnnotatorMatchedWordCount = interMatched,
            InterAnnotatorMissingWordCount = interMissing,
            InterAnnotatorExtraWordCount = interExtra,
            InterAnnotatorLexicalAgreement = interLexicalDenominator == 0
                ? null : (double)interMatched / interLexicalDenominator,
            MedianInterAnnotatorBoundaryDeltaMilliseconds = interBoundaryDeltas.Length == 0
                ? null : Percentile(interBoundaryDeltas, 0.50),
            P95InterAnnotatorBoundaryDeltaMilliseconds = interBoundaryDeltas.Length == 0
                ? null : Percentile(interBoundaryDeltas, 0.95),
            MaximumInterAnnotatorBoundaryDeltaMilliseconds = interBoundaryDeltas.Length == 0
                ? null : interBoundaryDeltas[^1]
        };
    }

    private static LyricSyncBenchmarkRecordingResult Ineligible(
        string recordingId, int annotators, bool hasAdjudication, int executions, IReadOnlyList<string> issues) =>
        new(recordingId, false, annotators, hasAdjudication, executions,
            null, null, null, 0, 0, 0, null, null, null, issues);

    private static double Percentile(IReadOnlyList<double> sorted, double percentile)
    {
        if (sorted.Count == 0) return 0;
        var position = (sorted.Count - 1) * percentile;
        var lower = (int)Math.Floor(position);
        var upper = (int)Math.Ceiling(position);
        if (lower == upper) return sorted[lower];
        var fraction = position - lower;
        return sorted[lower] + (sorted[upper] - sorted[lower]) * fraction;
    }
}
