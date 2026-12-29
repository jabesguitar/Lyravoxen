using System.Globalization;

namespace Lyravoxen.Services;

internal static class VocalInstrumentalTransferDiagnostics
{
    public static string DescribeUnavailable(LocalVocalInstrumentalGroundTruthMatchResult reference) =>
        reference is { IsLoaded: true, GroundTruth.IsSuccess: true }
            ? "Referência local carregada. Sessão sem candidatos para comparar."
            : "Referência local indisponível para este par — " +
                string.Join(", ", reference.Errors.DefaultIfEmpty(reference.ReasonCode));

    public static IEnumerable<string> DescribeMatches(VocalInstrumentalTransferEvaluationReport report)
    {
        if (!report.IsComparable) yield break;

        yield return "Candidatos com par — " +
            Rate(report.CandidateMatchPercent, report.MatchedEventCount, report.CandidateEventCount);
        foreach (var row in report.Occurrences)
        {
            var coverage = Rate(row.ReferenceCoveragePercent, row.MatchedEventCount, row.GroundTruthEventCount);
            var candidates = Rate(row.CandidateMatchPercent, row.MatchedEventCount, row.CandidateEventCount);
            var p95 = row.P95AbsoluteTargetErrorMilliseconds is { } error
                ? error.ToString("0.0", CultureInfo.InvariantCulture) + " ms" : "n/d";
            var drift = row.DriftMillisecondsPerMinute is { } slope
                ? slope.ToString("0.0", CultureInfo.InvariantCulture) + " ms/min" : "n/d";
            yield return $"{row.SectionId}/{row.OccurrenceId} | cobertura {coverage} | " +
                $"candidatos com par {candidates} | P95 {p95} | deriva {drift}";
        }
    }

    private static string Rate(double? percent, int matched, int total) =>
        percent is { } value ? FormattableString.Invariant($"{value:0.0}% ({matched}/{total})") : "n/d";
}
