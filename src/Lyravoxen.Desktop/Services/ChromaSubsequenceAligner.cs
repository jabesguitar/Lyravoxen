namespace Lyravoxen.Services;

public sealed record SubsequenceMatchCandidate(
    int ReferenceStartIndex,
    int ReferenceEndIndex,
    int PlaybackStartIndex,
    int PlaybackEndIndex,
    double Similarity,
    double Coverage,
    int TranspositionSemitones);

public sealed record SubsequenceAlignmentResult(
    bool IsComparable,
    bool NeedsReview,
    SubsequenceMatchCandidate? Best,
    double? RunnerUpSimilarity,
    double Margin,
    string ReasonCode);

/// <summary>
/// Discovery-only sliding subsequence matcher for timestamped chroma frames.
/// A match is never authorization to transfer timings or drive projection.
/// </summary>
public static class ChromaSubsequenceAligner
{
    public static SubsequenceAlignmentResult Align(
        IReadOnlyList<TemporalChromaFrame> reference,
        IReadOnlyList<TemporalChromaFrame> playback,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6)
    {
        if (reference is null || playback is null ||
            !double.IsFinite(minimumSimilarity) || minimumSimilarity is < 0 or > 1 ||
            !double.IsFinite(minimumMargin) || minimumMargin is < 0 or > 1 ||
            minimumReferenceFrames is < 3 or > 10000)
            return Empty("invalid_subsequence_input");
        if (reference.Count < minimumReferenceFrames || playback.Count < reference.Count)
            return Empty("insufficient_frame_coverage");
        if (!ValidFrames(reference) || !ValidFrames(playback))
            return Empty("invalid_temporal_frames");

        var candidates = new List<SubsequenceMatchCandidate>();
        for (var shift = 0; shift < 12; shift++)
        {
            for (var start = 0; start <= playback.Count - reference.Count; start++)
            {
                var total = 0d;
                var matched = 0;
                for (var i = 0; i < reference.Count; i++)
                {
                    var score = Cosine(reference[i].Values, playback[start + i].Values, shift);
                    if (!double.IsFinite(score)) continue;
                    total += score;
                    matched++;
                }
                var coverage = matched / (double)reference.Count;
                if (matched == 0) continue;
                var similarity = total / matched;
                if (!double.IsFinite(similarity)) continue;
                candidates.Add(new SubsequenceMatchCandidate(
                    0, reference.Count - 1, start, start + reference.Count - 1,
                    Math.Clamp(similarity, 0, 1), coverage, shift));
            }
        }
        if (candidates.Count == 0) return Empty("no_valid_subsequence_candidate");

        var ranked = candidates
            .OrderByDescending(x => x.Similarity)
            .ThenByDescending(x => x.Coverage)
            .ThenBy(x => x.PlaybackStartIndex)
            .ThenBy(x => x.TranspositionSemitones)
            .ToArray();
        var distinctStart = ranked.Where(x => x.PlaybackStartIndex != ranked[0].PlaybackStartIndex ||
                                              x.TranspositionSemitones != ranked[0].TranspositionSemitones)
            .ToArray();
        var runnerUp = distinctStart.FirstOrDefault()?.Similarity ?? 0d;
        var margin = Math.Max(0d, ranked[0].Similarity - runnerUp);
        if (ranked[0].Similarity < minimumSimilarity)
            return new SubsequenceAlignmentResult(false, true, null, runnerUp, margin,
                "best_subsequence_below_similarity_threshold");
        if (margin < minimumMargin)
            return new SubsequenceAlignmentResult(false, true, null, runnerUp, margin,
                "subsequence_candidates_too_close");
        return new SubsequenceAlignmentResult(true, true, ranked[0], runnerUp, margin,
            "subsequence_discovery_requires_acoustic_validation");
    }

    private static bool ValidFrames(IReadOnlyList<TemporalChromaFrame> frames)
    {
        for (var i = 0; i < frames.Count; i++)
        {
            var f = frames[i];
            if (f is null || !double.IsFinite(f.StartSeconds) || !double.IsFinite(f.EndSeconds) ||
                f.StartSeconds < 0 || f.EndSeconds <= f.StartSeconds || f.Values is null ||
                f.Values.Count != 12 || f.Values.Any(v => !double.IsFinite(v) || v < 0) ||
                (i > 0 && (f.StartSeconds <= frames[i - 1].StartSeconds ||
                           f.EndSeconds <= frames[i - 1].EndSeconds)))
                return false;
        }
        return true;
    }

    private static double Cosine(IReadOnlyList<double> a, IReadOnlyList<double> b, int shift)
    {
        if (a.Count != 12 || b.Count != 12) return double.NaN;
        var dot = 0d;
        var na = 0d;
        var nb = 0d;
        for (var p = 0; p < 12; p++)
        {
            var av = a[p];
            var bv = b[(p + shift) % 12];
            dot += av * bv;
            na += av * av;
            nb += bv * bv;
        }
        if (na <= 1e-12 || nb <= 1e-12) return 0d;
        return Math.Clamp(dot / Math.Sqrt(na * nb), 0d, 1d);
    }

    private static SubsequenceAlignmentResult Empty(string reason) =>
        new(false, true, null, null, 0d, reason);
}