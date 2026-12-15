namespace Lyravoxen.Services;

public sealed record TemporalChromaFrame(double StartSeconds, double EndSeconds, IReadOnlyList<double> Values);

public sealed record SubsequenceMatchCandidate(
    int ReferenceStartIndex,
    int ReferenceEndIndex,
    int PlaybackStartIndex,
    int PlaybackEndIndex,
    double Similarity,
    double Coverage,
    int TranspositionSemitones,
    double PlaybackStartSeconds,
    double PlaybackEndSeconds);

public sealed record SubsequenceAlignmentResult(
    bool IsComparable,
    bool NeedsReview,
    SubsequenceMatchCandidate? Best,
    double? RunnerUpSimilarity,
    double Margin,
    string ReasonCode);

/// <summary>
/// Discovery-only sliding subsequence matcher for timestamped chroma frames.
/// Current v1 uses a fixed frame correspondence; variable-tempo DTW is a later extension.
/// It never creates word cues or authorizes projection.
/// </summary>
public static class ChromaSubsequenceAligner
{
    private const double SameOccurrenceOverlapThreshold = 0.74;
    public const int MaximumReferenceFrames = TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames;
    public const int MaximumPlaybackFrames = TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames;
    private const int MaximumCandidateCount = 40000;
    private const long MaximumSimilarityOperations = 100_000_000;
    public static SubsequenceAlignmentResult Align(
        IReadOnlyList<TemporalChromaFrame> reference,
        IReadOnlyList<TemporalChromaFrame> playback,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6,
        double minimumPlaybackStartSeconds = 0,
        double? maximumPlaybackStartSeconds = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (reference is null || playback is null ||
            !double.IsFinite(minimumSimilarity) || minimumSimilarity is < 0 or > 1 ||
            !double.IsFinite(minimumMargin) || minimumMargin is < 0 or > 1 ||
            minimumReferenceFrames is < 3 or > 10000 ||
            !double.IsFinite(minimumPlaybackStartSeconds) || minimumPlaybackStartSeconds < 0 ||
            (maximumPlaybackStartSeconds.HasValue &&
             (!double.IsFinite(maximumPlaybackStartSeconds.Value) ||
              maximumPlaybackStartSeconds.Value < minimumPlaybackStartSeconds)))
            return Empty("invalid_subsequence_input");
        if (reference.Count > MaximumReferenceFrames)
            return Empty("reference_sequence_frame_limit_exceeded");
        if (playback.Count > MaximumPlaybackFrames)
            return Empty("sequence_frame_limit_exceeded");
        if (reference.Count < minimumReferenceFrames || playback.Count < reference.Count)
            return Empty("insufficient_frame_coverage");
        if (!ValidFrames(reference, cancellationToken) || !ValidFrames(playback, cancellationToken))
            return Empty("invalid_temporal_frames");
        var referenceHop = MedianHop(reference);
        var playbackHop = MedianHop(playback);
        if (!double.IsFinite(referenceHop) || !double.IsFinite(playbackHop) ||
            Math.Abs(referenceHop - playbackHop) > Math.Max(0.02, referenceHop * 0.10))
            return Empty("incompatible_frame_hop");

        var eligibleStarts = new List<int>(playback.Count - reference.Count + 1);
        for (var start = 0; start <= playback.Count - reference.Count; start++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var candidateStartSeconds = playback[start].StartSeconds;
            if (candidateStartSeconds >= minimumPlaybackStartSeconds &&
                (!maximumPlaybackStartSeconds.HasValue ||
                 candidateStartSeconds <= maximumPlaybackStartSeconds.Value))
                eligibleStarts.Add(start);
        }

        if ((long)eligibleStarts.Count * 12 > MaximumCandidateCount)
            return Empty("subsequence_candidate_budget_exceeded");
        var similarityOperations = (long)eligibleStarts.Count * reference.Count * 12 * 12;
        if (similarityOperations > MaximumSimilarityOperations)
            return Empty("similarity_operation_budget_exceeded");

        var normalizedReference = NormalizeFrames(reference, cancellationToken);
        var normalizedPlayback = NormalizeFrames(playback, cancellationToken);
        var candidates = new List<SubsequenceMatchCandidate>(eligibleStarts.Count * 12);
        for (var shift = 0; shift < 12; shift++)
        foreach (var start in eligibleStarts)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var total = 0d;
            var matched = 0;
            for (var i = 0; i < reference.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var score = Cosine(normalizedReference[i], normalizedPlayback[start + i], shift);
                if (!double.IsFinite(score)) continue;
                total += score;
                matched++;
            }
            var coverage = matched / (double)reference.Count;
            if (matched == 0) continue;
            var similarity = total / matched;
            if (!double.IsFinite(similarity)) continue;
            var startSeconds = playback[start].StartSeconds;
            var endSeconds = playback[start + reference.Count - 1].EndSeconds;
            candidates.Add(new SubsequenceMatchCandidate(
                0, reference.Count - 1, start, start + reference.Count - 1,
                Math.Clamp(similarity, 0, 1), coverage, shift, startSeconds, endSeconds));
        }
        if (candidates.Count == 0) return Empty("no_valid_subsequence_candidate");
        cancellationToken.ThrowIfCancellationRequested();
        var ranked = candidates.OrderByDescending(x => x.Similarity)
            .ThenByDescending(x => x.Coverage)
            .ThenBy(x => x.PlaybackStartIndex)
            .ThenBy(x => x.TranspositionSemitones).ToArray();

        // Sliding windows around one physical occurrence overlap heavily. Suppress
        // neighboring windows before computing ambiguity; repeated phrases at
        // separate playback locations remain independent candidates.
        var occurrencePeaks = new List<SubsequenceMatchCandidate>();
        const int occurrenceBucketSize = 16;
        var occurrenceBuckets = new Dictionary<int, List<SubsequenceMatchCandidate>>();
        foreach (var candidate in ranked)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var candidateStartBucket = candidate.PlaybackStartIndex / occurrenceBucketSize;
            var searchRadius = (reference.Count + occurrenceBucketSize - 1) / occurrenceBucketSize + 1;
            var sameOccurrence = false;
            for (var bucketOffset = -searchRadius;
                 bucketOffset <= searchRadius && !sameOccurrence;
                 bucketOffset++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!occurrenceBuckets.TryGetValue(candidateStartBucket + bucketOffset, out var nearby))
                    continue;
                foreach (var peak in nearby)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (TemporalOverlapRatio(candidate, peak) >= SameOccurrenceOverlapThreshold)
                    {
                        sameOccurrence = true;
                        break;
                    }
                }
            }
            if (sameOccurrence) continue;
            occurrencePeaks.Add(candidate);
            if (!occurrenceBuckets.TryGetValue(candidateStartBucket, out var bucketCandidates))
            {
                bucketCandidates = new List<SubsequenceMatchCandidate>();
                occurrenceBuckets.Add(candidateStartBucket, bucketCandidates);
            }
            bucketCandidates.Add(candidate);
        }

        var best = occurrencePeaks[0];
        var runnerUp = occurrencePeaks.Skip(1).FirstOrDefault()?.Similarity ?? 0d;
        var margin = Math.Max(0d, best.Similarity - runnerUp);
        if (best.Similarity < minimumSimilarity)
            return new SubsequenceAlignmentResult(false, true, null, runnerUp, margin,
                "best_subsequence_below_similarity_threshold");
        if (margin < minimumMargin)
            return new SubsequenceAlignmentResult(false, true, null, runnerUp, margin,
                "subsequence_candidates_too_close");
        return new SubsequenceAlignmentResult(true, true, best, runnerUp, margin,
            "subsequence_discovery_requires_acoustic_validation");
    }

    /// <summary>
    /// Tempo-warped candidate path used by vocal-reference to instrumental-playback mapping.
    /// The result remains diagnostic and requires independent acoustic validation and review.
    /// </summary>
    public static SubsequenceAlignmentResult AlignTempoWarped(
        IReadOnlyList<TemporalChromaFrame> reference,
        IReadOnlyList<TemporalChromaFrame> playback,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6,
        double minimumPlaybackStartSeconds = 0,
        double? maximumPlaybackStartSeconds = null,
        CancellationToken cancellationToken = default)
    {
        if (reference is null || playback is null)
            return Empty("invalid_subsequence_input");
        var options = new TempoWarpedChromaSubsequenceMatcher.Options(
            MinimumScore: minimumSimilarity,
            MinimumMargin: minimumMargin,
            // The caller's minimum reference-frame contract is authoritative. Requiring
            // eight here rejects valid six-frame vocal sections before DTW can align them.
            MinimumPathFrames: minimumReferenceFrames,
            MaximumLocalWarpRatio: 2.5,
            MaximumCostCells: TempoWarpedChromaSubsequenceMatcher.MaxCostCells,
            MinimumPlaybackStartSeconds: minimumPlaybackStartSeconds,
            MaximumPlaybackStartSeconds: maximumPlaybackStartSeconds);
        var result = TempoWarpedChromaSubsequenceMatcher.MatchTemporal(
            reference, playback, options, cancellationToken);
        var runnerUp = Math.Max(0d, result.Score - result.Margin);
        if (result.Status != TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched ||
            result.Path.Count == 0 || !result.PlaybackStartSeconds.HasValue ||
            !result.PlaybackEndSeconds.HasValue)
        {
            // Preserve the public subsequence reason contract consumed by the
            // section-level abstention diagnostics and existing callers.
            var reason = result.ReasonCode == "competing_subsequence_margin_low"
                ? "subsequence_candidates_too_close"
                : result.ReasonCode;
            return new SubsequenceAlignmentResult(false, true, null, runnerUp,
                result.Margin, reason);
        }

        var best = new SubsequenceMatchCandidate(
            0, reference.Count - 1,
            result.Path[0].PlaybackIndex, result.Path[^1].PlaybackIndex,
            result.Score, 1d, result.GlobalPitchShift,
            result.PlaybackStartSeconds.Value, result.PlaybackEndSeconds.Value);
        return new SubsequenceAlignmentResult(true, true, best, runnerUp,
            result.Margin, "tempo_warped_subsequence_candidate_requires_acoustic_validation");
    }

    private static double TemporalOverlapRatio(SubsequenceMatchCandidate left, SubsequenceMatchCandidate right)
    {
        var intersection = Math.Max(0d,
            Math.Min(left.PlaybackEndSeconds, right.PlaybackEndSeconds) -
            Math.Max(left.PlaybackStartSeconds, right.PlaybackStartSeconds));
        var shorterDuration = Math.Min(
            left.PlaybackEndSeconds - left.PlaybackStartSeconds,
            right.PlaybackEndSeconds - right.PlaybackStartSeconds);
        return shorterDuration <= 0 ? 0d : intersection / shorterDuration;
    }

    private static double MedianHop(IReadOnlyList<TemporalChromaFrame> frames)
    {
        if (frames.Count < 2) return double.NaN;
        var deltas = frames.Zip(frames.Skip(1), (a, b) => b.StartSeconds - a.StartSeconds)
            .OrderBy(x => x).ToArray();
        var i = deltas.Length / 2;
        return deltas.Length % 2 == 0 ? (deltas[i - 1] + deltas[i]) / 2d : deltas[i];
    }

    private static bool ValidFrames(IReadOnlyList<TemporalChromaFrame> frames, CancellationToken cancellationToken)
    {
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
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

    private static double[][] NormalizeFrames(
        IReadOnlyList<TemporalChromaFrame> frames,
        CancellationToken cancellationToken)
    {
        var normalized = new double[frames.Count][];
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var values = frames[i].Values;
            var norm = 0d;
            for (var pitch = 0; pitch < 12; pitch++)
                norm += values[pitch] * values[pitch];

            var vector = new double[12];
            if (!double.IsFinite(norm))
            {
                Array.Fill(vector, double.NaN);
            }
            else if (norm > 1e-12)
            {
                var inverseNorm = 1d / Math.Sqrt(norm);
                for (var pitch = 0; pitch < 12; pitch++)
                    vector[pitch] = values[pitch] * inverseNorm;
            }
            normalized[i] = vector;
        }
        return normalized;
    }

    private static double Cosine(IReadOnlyList<double> a, IReadOnlyList<double> b, int shift)
    {
        var dot = 0d;
        for (var p = 0; p < 12; p++)
        {
            var av = a[p];
            var bv = b[(p + shift) % 12];
            dot += av * bv;
        }
        return Math.Clamp(dot, 0d, 1d);
    }

    private static SubsequenceAlignmentResult Empty(string reason) =>
        new(false, true, null, null, 0d, reason);
}