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
    IReadOnlyList<string> Issues);

/// <summary>
/// Computes reproducible diagnostics only when independent human annotations, adjudication,
/// and repeated engine runs are supplied. It does not create or certify acoustic ground truth.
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

        var relevantAnnotations = annotations.Where(item => item.RecordingId == recordingId).ToArray();
        var relevantRuns = executions.Where(item => item.RecordingId == recordingId).ToArray();
        var annotatorCount = relevantAnnotations.Where(item => !item.IsAdjudicated)
            .Select(item => item.AnnotatorId)
            .Where(item => !string.IsNullOrWhiteSpace(item)).Distinct(StringComparer.Ordinal).Count();
        var adjudicated = relevantAnnotations.Where(item => item.IsAdjudicated).ToArray();
        var issues = new List<string>();

        if (annotatorCount < 2) issues.Add("At least two independent human annotators are required.");
        if (adjudicated.Length != 1) issues.Add("Exactly one adjudicated human reference is required.");
        if (relevantRuns.Length < 2) issues.Add("At least two engine executions are required for this recording.");
        if (relevantRuns.Any(run => !double.IsFinite(run.ElapsedMilliseconds) || run.ElapsedMilliseconds < 0))
            issues.Add("Execution latency contains invalid values.");
        if (relevantRuns.Select(run => run.EngineId + "@" + run.EngineVersion).Distinct(StringComparer.Ordinal).Count() > 1)
            issues.Add("A recording report must contain executions from one engine version only.");

        if (issues.Count > 0)
            return new LyricSyncBenchmarkRecordingResult(recordingId, false, annotatorCount,
                adjudicated.Length == 1, relevantRuns.Length, null, null, null, 0, 0, 0,
                null, null, null, issues);

        var reference = adjudicated[0].Cues;
        if (!WordCueTimelineValidator.IsValid(reference))
        {
            issues.Add("Adjudicated reference timeline is invalid.");
            return new LyricSyncBenchmarkRecordingResult(recordingId, false, annotatorCount,
                true, relevantRuns.Length, null, null, null, 0, 0, 0, null, null, null, issues);
        }

        var comparisons = relevantRuns.Select(run =>
            VocalAlignmentComparisonService.Compare(reference, run.Cues)).ToArray();
        if (comparisons.Any(report => !report.IsComparable))
        {
            issues.Add("At least one engine execution is not comparable with the adjudicated reference.");
            return new LyricSyncBenchmarkRecordingResult(recordingId, false, annotatorCount,
                true, relevantRuns.Length, null, null, null, 0, 0, 0, null, null, null, issues);
        }

        var matched = comparisons.Sum(report => report.MatchedWordCount);
        var missing = comparisons.Sum(report => report.MissingFromVocalCount);
        var extra = comparisons.Sum(report => report.ExtraInVocalCount);
        var precisionDenominator = matched + extra;
        var coverageDenominator = matched + missing;
        var drifts = comparisons.Where(report => report.CumulativeDriftMilliseconds.HasValue)
            .Select(report => report.CumulativeDriftMilliseconds!.Value).OrderBy(value => value).ToArray();
        var latencies = relevantRuns.Select(run => run.ElapsedMilliseconds).OrderBy(value => value).ToArray();

        return new LyricSyncBenchmarkRecordingResult(
            recordingId, true, annotatorCount, true, relevantRuns.Length,
            Percentile(latencies, 0.50), Percentile(latencies, 0.95), latencies[^1],
            matched, missing, extra,
            precisionDenominator == 0 ? null : (double)matched / precisionDenominator,
            coverageDenominator == 0 ? null : (double)matched / coverageDenominator,
            drifts.Length == 0 ? null : Percentile(drifts, 0.50),
            Array.Empty<string>());
    }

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
