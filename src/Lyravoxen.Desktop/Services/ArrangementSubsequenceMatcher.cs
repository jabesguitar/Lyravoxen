namespace Lyravoxen.Services;

public enum ArrangementSubsequenceStatus { Matched, Ambiguous, NoMatch, InvalidInput }

public sealed record ArrangementSubsequenceResult(
    ArrangementSubsequenceStatus Status,
    int CandidateStartIndex,
    int CandidateEndIndexExclusive,
    double Similarity,
    double Coverage,
    double Margin,
    string ReasonCode);

/// <summary>
/// Finds a bounded, contiguous arrangement match while allowing candidate-only intros/outros.
/// This is a feature-sequence discovery aid, not composition identity or acoustic timing proof.
/// </summary>
public static class ArrangementSubsequenceMatcher
{
    private static readonly double[] WindowRatios = { 0.75, 0.85, 0.95, 1.0, 1.05, 1.15, 1.25 };
    private const int MaximumSegments = 160;

    public static ArrangementSubsequenceResult Match(
        IReadOnlyList<double[]>? reference,
        IReadOnlyList<double[]>? candidate,
        double minimumSimilarity = 0.82,
        double minimumCoverage = 0.75,
        double minimumMargin = 0.04)
    {
        if (reference is null || candidate is null ||
            reference.Count is < 8 or > MaximumSegments ||
            candidate.Count is < 8 or > MaximumSegments ||
            !double.IsFinite(minimumSimilarity) || minimumSimilarity is < 0 or > 1 ||
            !double.IsFinite(minimumCoverage) || minimumCoverage is < 0.5 or > 1 ||
            !double.IsFinite(minimumMargin) || minimumMargin is < 0 or > 1 ||
            !ValidFeatures(reference) || !ValidFeatures(candidate))
            return Empty(ArrangementSubsequenceStatus.InvalidInput, "invalid_features_or_threshold");

        var windows = new List<(int Start, int End, double Score, double Coverage)>();
        var lengths = WindowRatios.Select(ratio => Math.Clamp(
                (int)Math.Round(reference.Count * ratio, MidpointRounding.AwayFromZero), 8, MaximumSegments))
            .Distinct().OrderBy(length => length).ToArray();

        for (var start = 0; start < candidate.Count; start++)
        {
            foreach (var length in lengths)
            {
                var end = start + length;
                if (end > candidate.Count) continue;
                var coverage = Math.Min(1d, (double)Math.Min(reference.Count, length) / reference.Count);
                if (coverage < minimumCoverage) continue;
                var score = Similarity(reference, candidate, start, end);
                if (double.IsFinite(score))
                    windows.Add((start, end, score, coverage));
            }
        }

        if (windows.Count == 0)
            return Empty(ArrangementSubsequenceStatus.NoMatch, "no_candidate_window_meets_coverage");

        var ranked = windows.OrderByDescending(window => window.Score)
            .ThenBy(window => window.Start).ThenBy(window => window.End).ToArray();
        var best = ranked[0];
        // Overlapping windows around the same occurrence are one hypothesis. A second
        // non-overlapping strong window represents a genuinely repeated/ambiguous passage.
        var runnerUp = ranked.Skip(1).FirstOrDefault(window =>
            OverlapRatio(best.Start, best.End, window.Start, window.End) < 0.5);
        var margin = runnerUp == default ? 1d : Math.Max(0d, best.Score - runnerUp.Score);

        if (best.Score < minimumSimilarity)
            return new ArrangementSubsequenceResult(ArrangementSubsequenceStatus.NoMatch,
                best.Start, best.End, best.Score, best.Coverage, margin, "best_window_below_similarity_threshold");
        if (runnerUp != default && margin < minimumMargin)
            return new ArrangementSubsequenceResult(ArrangementSubsequenceStatus.Ambiguous,
                best.Start, best.End, best.Score, best.Coverage, margin, "multiple_non_overlapping_windows_too_similar");

        return new ArrangementSubsequenceResult(ArrangementSubsequenceStatus.Matched,
            best.Start, best.End, best.Score, best.Coverage, margin, "subsequence_discovery_only_not_validated");
    }

    private static bool ValidFeatures(IReadOnlyList<double[]> features)
    {
        foreach (var vector in features)
        {
            if (vector is null || vector.Length != 12 ||
                vector.Any(value => !double.IsFinite(value) || value < 0) ||
                vector.All(value => value == 0))
                return false;
        }
        return true;
    }

    private static double Similarity(IReadOnlyList<double[]> reference,
        IReadOnlyList<double[]> candidate, int start, int end)
    {
        var n = reference.Count;
        var m = end - start;
        var costs = new double[n + 1, m + 1];
        var steps = new int[n + 1, m + 1];
        for (var i = 0; i <= n; i++)
        for (var j = 0; j <= m; j++)
            costs[i, j] = double.PositiveInfinity;
        costs[0, 0] = 0;

        for (var i = 1; i <= n; i++)
        for (var j = 1; j <= m; j++)
        {
            var predecessor = costs[i - 1, j - 1];
            var predecessorSteps = steps[i - 1, j - 1];
            if (costs[i - 1, j] < predecessor)
            {
                predecessor = costs[i - 1, j];
                predecessorSteps = steps[i - 1, j];
            }
            if (costs[i, j - 1] < predecessor)
            {
                predecessor = costs[i, j - 1];
                predecessorSteps = steps[i, j - 1];
            }
            if (!double.IsFinite(predecessor)) continue;
            costs[i, j] = predecessor + CosineDistance(reference[i - 1], candidate[start + j - 1]);
            steps[i, j] = predecessorSteps + 1;
        }

        var pathLength = steps[n, m];
        return pathLength == 0 ? double.NaN :
            Math.Clamp(1d - costs[n, m] / pathLength, 0d, 1d);
    }

    private static double CosineDistance(double[] left, double[] right)
    {
        var dot = 0d;
        var leftNorm = 0d;
        var rightNorm = 0d;
        for (var i = 0; i < 12; i++)
        {
            dot += left[i] * right[i];
            leftNorm += left[i] * left[i];
            rightNorm += right[i] * right[i];
        }
        if (leftNorm <= 0 || rightNorm <= 0) return 1d;
        return 1d - Math.Clamp(dot / Math.Sqrt(leftNorm * rightNorm), 0d, 1d);
    }

    private static double OverlapRatio(int firstStart, int firstEnd, int secondStart, int secondEnd)
    {
        var overlap = Math.Max(0, Math.Min(firstEnd, secondEnd) - Math.Max(firstStart, secondStart));
        var shorter = Math.Min(firstEnd - firstStart, secondEnd - secondStart);
        return shorter == 0 ? 0 : (double)overlap / shorter;
    }

    private static ArrangementSubsequenceResult Empty(ArrangementSubsequenceStatus status, string reason) =>
        new(status, -1, -1, 0, 0, 0, reason);
}
