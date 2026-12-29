namespace Lyravoxen.Services;

public static class ArrangementFeatureComparer
{
    private const int FeatureSegmentCount = 48;
    private const string FeaturePrefix = "chroma-features-v1:";

    public static double Compare(string? left, string? right)
    {
        if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right) ||
            !left.StartsWith(FeaturePrefix, StringComparison.Ordinal) ||
            !right.StartsWith(FeaturePrefix, StringComparison.Ordinal))
            return 0;

        byte[] a, b;
        try
        {
            a = Convert.FromBase64String(left[FeaturePrefix.Length..]);
            b = Convert.FromBase64String(right[FeaturePrefix.Length..]);
        }
        catch (FormatException) { return 0; }

        var expectedLength = FeatureSegmentCount * 12;
        if (a.Length != expectedLength || b.Length != expectedLength) return 0;
        // Empty chroma is silence/invalid evidence, never a perfect match.
        if (!a.Any(value => value != 0) || !b.Any(value => value != 0)) return 0;

        const int band = 12;
        var best = 0d;
        for (var shift = 0; shift < 12; shift++)
        {
            var costs = new double[FeatureSegmentCount + 1, FeatureSegmentCount + 1];
            var steps = new int[FeatureSegmentCount + 1, FeatureSegmentCount + 1];
            for (var i = 0; i <= FeatureSegmentCount; i++)
            for (var j = 0; j <= FeatureSegmentCount; j++)
                costs[i, j] = double.PositiveInfinity;
            costs[0, 0] = 0;

            for (var i = 1; i <= FeatureSegmentCount; i++)
            {
                var firstJ = Math.Max(1, i - band);
                var lastJ = Math.Min(FeatureSegmentCount, i + band);
                for (var j = firstJ; j <= lastJ; j++)
                {
                    var predecessorCost = costs[i - 1, j - 1];
                    var predecessorSteps = steps[i - 1, j - 1];
                    if (costs[i - 1, j] < predecessorCost)
                    {
                        predecessorCost = costs[i - 1, j];
                        predecessorSteps = steps[i - 1, j];
                    }
                    if (costs[i, j - 1] < predecessorCost)
                    {
                        predecessorCost = costs[i, j - 1];
                        predecessorSteps = steps[i, j - 1];
                    }
                    if (!double.IsFinite(predecessorCost)) continue;

                    var dot = 0d;
                    var normA = 0d;
                    var normB = 0d;
                    for (var pitch = 0; pitch < 12; pitch++)
                    {
                        var av = a[(i - 1) * 12 + pitch];
                        var bv = b[(j - 1) * 12 + (pitch + shift) % 12];
                        dot += av * bv;
                        normA += av * av;
                        normB += bv * bv;
                    }
                    var localDistance = normA <= 0 && normB <= 0
                        ? 0d
                        : normA <= 0 || normB <= 0
                            ? 1d
                            : 1d - Math.Clamp(dot / Math.Sqrt(normA * normB), 0d, 1d);
                    costs[i, j] = predecessorCost + localDistance;
                    steps[i, j] = predecessorSteps + 1;
                }
            }

            var pathLength = steps[FeatureSegmentCount, FeatureSegmentCount];
            if (pathLength == 0) continue;
            var similarity = 1d - costs[FeatureSegmentCount, FeatureSegmentCount] / pathLength;
            best = Math.Max(best, Math.Clamp(similarity, 0d, 1d));
        }
        return best;
    }

}
