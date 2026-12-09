namespace Lyravoxen.Services;

public sealed record ArrangementFrameMap(int ReferenceFrame, int PlaybackFrame);
public sealed record ArrangementSubsequenceMatchResult(
    bool IsMatch,
    int TranspositionSemitones,
    int StartPlaybackFrame,
    int EndPlaybackFrame,
    double Similarity,
    IReadOnlyList<ArrangementFrameMap> FrameMap,
    string ReasonCode);

/// <summary>
/// Finds a complete reference passage inside a longer playback, allowing transposition
/// and bounded tempo variation. Discovery only: it does not validate composition identity
/// or authorize lyric-timing transfer.
/// </summary>
public static class ArrangementSubsequenceMatcher
{
    private const int PitchCount = 12;
    private const int MinimumFrames = 8;
    private const long MaximumCells = 4_000_000;

    public static ArrangementSubsequenceMatchResult Match(
        IReadOnlyList<double[]>? referenceFrames,
        IReadOnlyList<double[]>? playbackFrames,
        double minimumSimilarity = 0.78,
        double maximumTempoRatio = 2.0)
    {
        if (!Valid(referenceFrames) || !Valid(playbackFrames) ||
            referenceFrames!.Count < MinimumFrames || playbackFrames!.Count < referenceFrames.Count ||
            !double.IsFinite(minimumSimilarity) || minimumSimilarity is < 0 or > 1 ||
            !double.IsFinite(maximumTempoRatio) || maximumTempoRatio is < 1 or > 3 ||
            (long)(referenceFrames.Count + 1) * (playbackFrames.Count + 1) > MaximumCells)
            return Empty("invalid_or_oversized_sequence");

        Candidate? best = null;
        for (var shift = 0; shift < PitchCount; shift++)
        {
            var candidate = Align(referenceFrames, playbackFrames, shift, maximumTempoRatio);
            if (candidate is not null && (best is null || candidate.Score > best.Score))
                best = candidate;
        }

        if (best is null)
            return Empty("no_valid_subsequence_path");

        if (best.Score < minimumSimilarity)
            return new(false, best.Shift, best.Start, best.End, best.Score,
                Array.Empty<ArrangementFrameMap>(), "subsequence_below_similarity_threshold");

        return new(true, best.Shift, best.Start, best.End, best.Score, best.Map,
            "subsequence_found_discovery_only");
    }

    private static Candidate? Align(IReadOnlyList<double[]> query, IReadOnlyList<double[]> target,
        int shift, double maximumTempoRatio)
    {
        var m = query.Count;
        var n = target.Count;
        var costs = new double[m + 1, n + 1];
        var steps = new int[m + 1, n + 1];
        var previous = new byte[m + 1, n + 1]; // 1 diagonal, 2 query advance, 3 target advance
        for (var i = 0; i <= m; i++)
            for (var j = 0; j <= n; j++)
                costs[i, j] = double.PositiveInfinity;
        for (var j = 0; j <= n; j++) costs[0, j] = 0d;

        for (var i = 1; i <= m; i++)
        {
            for (var j = 1; j <= n; j++)
            {
                var bestCost = costs[i - 1, j - 1];
                var bestSteps = steps[i - 1, j - 1];
                byte direction = 1;
                if (costs[i - 1, j] < bestCost)
                {
                    bestCost = costs[i - 1, j];
                    bestSteps = steps[i - 1, j];
                    direction = 2;
                }
                if (costs[i, j - 1] < bestCost)
                {
                    bestCost = costs[i, j - 1];
                    bestSteps = steps[i, j - 1];
                    direction = 3;
                }
                if (!double.IsFinite(bestCost)) continue;
                costs[i, j] = bestCost + Distance(query[i - 1], target[j - 1], shift);
                steps[i, j] = bestSteps + 1;
                previous[i, j] = direction;
            }
        }

        var end = -1;
        var bestAverage = double.PositiveInfinity;
        for (var j = 1; j <= n; j++)
        {
            var count = steps[m, j];
            if (count == 0) continue;
            var average = costs[m, j] / count;
            if (average < bestAverage) { bestAverage = average; end = j; }
        }
        if (end < 0) return null;

        var pairs = new List<(int Query, int Target)>();
        var qi = m;
        var tj = end;
        while (qi > 0 && tj > 0)
        {
            pairs.Add((qi - 1, tj - 1));
            switch (previous[qi, tj])
            {
                case 1: qi--; tj--; break;
                case 2: qi--; break;
                case 3: tj--; break;
                default: return null;
            }
        }
        if (qi != 0 || pairs.Count == 0) return null;
        var start = pairs.Min(pair => pair.Target);
        var finish = pairs.Max(pair => pair.Target);
        var span = finish - start + 1;
        if (span < Math.Ceiling(m / maximumTempoRatio) || span > Math.Ceiling(m * maximumTempoRatio))
            return null;

        var map = pairs.GroupBy(pair => pair.Query)
            .OrderBy(group => group.Key)
            .Select(group => new ArrangementFrameMap(group.Key,
                (int)Math.Round(group.Average(pair => pair.Target))))
            .ToArray();
        if (map.Length != m) return null;
        var score = Math.Clamp(1d - bestAverage, 0d, 1d);
        return new Candidate(shift, start, finish, score, map);
    }

    private static double Distance(double[] a, double[] b, int shift)
    {
        var dot = 0d; var normA = 0d; var normB = 0d;
        for (var pitch = 0; pitch < PitchCount; pitch++)
        {
            var av = a[pitch];
            var bv = b[(pitch + shift) % PitchCount];
            dot += av * bv; normA += av * av; normB += bv * bv;
        }
        if (normA <= 0 || normB <= 0) return 1d;
        return 1d - Math.Clamp(dot / Math.Sqrt(normA * normB), 0d, 1d);
    }

    private static bool Valid(IReadOnlyList<double[]>? frames) =>
        frames is not null && frames.All(frame => frame is { Length: PitchCount } &&
            frame.All(value => double.IsFinite(value) && value >= 0) && frame.Any(value => value > 0));

    private static ArrangementSubsequenceMatchResult Empty(string reason) =>
        new(false, 0, -1, -1, 0d, Array.Empty<ArrangementFrameMap>(), reason);

    private sealed record Candidate(int Shift, int Start, int End, double Score,
        IReadOnlyList<ArrangementFrameMap> Map);
}
