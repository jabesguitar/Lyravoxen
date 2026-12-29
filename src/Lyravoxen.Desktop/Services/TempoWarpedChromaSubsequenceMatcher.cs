namespace Lyravoxen.Services;

/// <summary>
/// Candidate-only local subsequence alignment over already extracted chroma frames.
/// This type never writes cues, profiles, playback state, or projection data.
/// </summary>
public static class TempoWarpedChromaSubsequenceMatcher
{
    public const int PitchClassCount = 12;
    public const int MaxReferenceFrames = 512;
    public const int MaxPlaybackFrames = 4096;
    public const int MaxTemporalFeatureFrames = 24000;
    public const long MaxCostCells = 2_000_000;

    public enum MatchStatus
    {
        Matched,
        Ambiguous,
        Abstain
    }

    public sealed record ChromaFrame(double TimeSeconds, IReadOnlyList<double> Values);

    public sealed record Options(
        double MinimumScore = 0.78,
        double MinimumMargin = 0.06,
        int MinimumPathFrames = 8,
        double MaximumLocalWarpRatio = 2.5,
        long MaximumCostCells = MaxCostCells,
        double MinimumPlaybackStartSeconds = 0,
        double? MaximumPlaybackStartSeconds = null,
        bool AllowBoundedReferenceRests = false);

    public sealed record PathPoint(int ReferenceIndex, int PlaybackIndex);

    public sealed record Result(
        MatchStatus Status,
        string ReasonCode,
        double Score,
        double Margin,
        int GlobalPitchShift,
        double? PlaybackStartSeconds,
        double? PlaybackEndSeconds,
        IReadOnlyList<PathPoint> Path)
    {
        public bool IsCandidate => Status == MatchStatus.Matched;
        public static Result Abstain(string reason) =>
            new(MatchStatus.Abstain, reason, 0, 0, 0, null, null, Array.Empty<PathPoint>());
    }

    private sealed record Candidate(
        double Score,
        int Shift,
        int Start,
        int End,
        int Length,
        IReadOnlyList<PathPoint> Path);

    private sealed record CandidateMetadata(
        double Score,
        int Shift,
        int Start,
        int End,
        int Length);

    /// <summary>
    /// Aligns every reference frame to a contiguous local subsequence of playback.
    /// Playback prefix/suffix are free; the reference must be covered end-to-end.
    /// One pitch-class rotation is held constant for the entire path.
    /// </summary>
    public static Result Match(
        IReadOnlyList<ChromaFrame>? reference,
        IReadOnlyList<ChromaFrame>? playback,
        Options? options = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        options ??= new Options();

        if (reference is null || playback is null)
            return Result.Abstain("sequence_missing");
        if (reference.Count < options.MinimumPathFrames || playback.Count < options.MinimumPathFrames)
            return Result.Abstain("sequence_too_short");
        if (reference.Count > MaxReferenceFrames || playback.Count > MaxPlaybackFrames)
            return Result.Abstain("sequence_frame_limit_exceeded");
        if (options.MaximumCostCells <= 0 || options.MaximumCostCells > MaxCostCells ||
            ((long)reference.Count + 1) * ((long)playback.Count + 1) > options.MaximumCostCells)
            return Result.Abstain("cost_budget_exceeded");
        if (!double.IsFinite(options.MinimumScore) || options.MinimumScore is < 0 or > 1 ||
            !double.IsFinite(options.MinimumMargin) || options.MinimumMargin is < 0 or > 1 ||
            options.MinimumPathFrames < 2 ||
            !double.IsFinite(options.MaximumLocalWarpRatio) || options.MaximumLocalWarpRatio < 1 ||
            !double.IsFinite(options.MinimumPlaybackStartSeconds) || options.MinimumPlaybackStartSeconds < 0 ||
            (options.MaximumPlaybackStartSeconds.HasValue &&
             (!double.IsFinite(options.MaximumPlaybackStartSeconds.Value) ||
              options.MaximumPlaybackStartSeconds.Value < options.MinimumPlaybackStartSeconds)))
            return Result.Abstain("options_invalid");

        if (!TryNormalize(reference, out var normalizedReference, out var reason, cancellationToken,
                allowSilentFrames: options.AllowBoundedReferenceRests))
            return Result.Abstain("reference_" + reason);
        if (options.AllowBoundedReferenceRests)
        {
            // A short breath inside a vocal phrase is not matching evidence.
            // Keep its original timestamp and charge full cosine distance (1);
            // do not delete the frame, inflate the score, or infer silent anchors.
            var active = normalizedReference.Select(frame => frame.Any(value => value > 0d)).ToArray();
            var activeCount = active.Count(value => value);
            if (!active[0] || !active[^1] || activeCount < options.MinimumPathFrames ||
                (long)activeCount * 5 < (long)active.Length * 4)
                return Result.Abstain("reference_low_energy_frame");
        }
        if (!TryNormalize(playback, out var normalizedPlayback, out reason, cancellationToken, allowSilentFrames: true))
            return Result.Abstain("playback_" + reason);
        var playbackUsable = normalizedPlayback.Select(frame => frame.Any(value => value > 0d)).ToArray();
        if (!playbackUsable.Any(value => value))
            return Result.Abstain("playback_low_energy_frame");

        // No allowed non-silent start means every DP path is unreachable.
        // Preserve the existing abstention reason without allocating twelve matrices.
        var hasEligibleStart = false;
        for (var index = 0; index < playback.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var seconds = playback[index].TimeSeconds;
            if (playbackUsable[index] && seconds >= options.MinimumPlaybackStartSeconds &&
                (!options.MaximumPlaybackStartSeconds.HasValue ||
                 seconds <= options.MaximumPlaybackStartSeconds.Value))
            {
                hasEligibleStart = true;
                break;
            }
        }
        if (!hasEligibleStart)
            return Result.Abstain("no_valid_subsequence_path");

        var candidates = new List<Candidate>(PitchClassCount * 4);
        for (var shift = 0; shift < PitchClassCount; shift++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            candidates.AddRange(AlignForShift(
                normalizedReference, normalizedPlayback, playbackUsable, playback, shift, options, cancellationToken));
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (candidates.Count == 0)
            return Result.Abstain("no_valid_subsequence_path");

        // Collapse matches of the same playback location across tonal shifts before
        // computing the margin. Different shifts at one location are not separate occurrences.
        var ordered = candidates
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Start)
            .ToArray();
        // Only the first two greedy location peaks affect the result. Before
        // accepting the second peak, every candidate is compared solely to best.
        // Ordered scores guarantee no later peak can improve the competitor.
        var best = ordered[0];
        var competitor = 0d;
        for (var index = 1; index < ordered.Length; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var candidate = ordered[index];
            var tolerance = Math.Max(2, Math.Min(best.Length, candidate.Length) / 10);
            if (Math.Abs(best.Start - candidate.Start) > tolerance)
            {
                competitor = candidate.Score;
                break;
            }
        }
        var margin = Math.Clamp(best.Score - competitor, 0, 1);

        if (best.Path.Count < options.MinimumPathFrames)
            return Result.Abstain("matched_path_too_short");
        if (best.Score < options.MinimumScore)
            return new Result(MatchStatus.Abstain, "subsequence_score_below_threshold",
                best.Score, margin, best.Shift, null, null, Array.Empty<PathPoint>());
        if (margin < options.MinimumMargin)
            return new Result(MatchStatus.Ambiguous, "competing_subsequence_margin_low",
                best.Score, margin, best.Shift, null, null, Array.Empty<PathPoint>());

        return new Result(
            MatchStatus.Matched,
            "subsequence_candidate_shadow_only",
            best.Score,
            margin,
            best.Shift,
            playback[best.Path[0].PlaybackIndex].TimeSeconds,
            playback[best.Path[^1].PlaybackIndex].TimeSeconds,
            best.Path);
    }


    /// <summary>Adapts timestamped chroma intervals to the tempo-warped frame matcher.</summary>
    public static Result MatchTemporal(
        IReadOnlyList<TemporalChromaFrame>? reference,
        IReadOnlyList<TemporalChromaFrame>? playback,
        Options? options = null,
        CancellationToken cancellationToken = default)
    {
        if (reference is null || playback is null)
            return Result.Abstain("sequence_missing");
        if (reference.Count > MaxReferenceFrames || playback.Count > MaxPlaybackFrames)
            return Result.Abstain("sequence_frame_limit_exceeded");
        cancellationToken.ThrowIfCancellationRequested();
        if (!ValidTemporalFrames(reference, cancellationToken))
            return Result.Abstain("reference_temporal_frames_invalid");
        if (!ValidTemporalFrames(playback, cancellationToken))
            return Result.Abstain("playback_temporal_frames_invalid");
        // Use interval starts for search-window comparisons. Midpoints shift every
        // reported anchor by half a hop and can incorrectly exclude an inclusive boundary.
        var referenceFrames = new ChromaFrame[reference.Count];
        for (var i = 0; i < reference.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = reference[i];
            referenceFrames[i] = new ChromaFrame(frame.StartSeconds, frame.Values);
        }
        var playbackFrames = new ChromaFrame[playback.Count];
        for (var i = 0; i < playback.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = playback[i];
            playbackFrames[i] = new ChromaFrame(frame.StartSeconds, frame.Values);
        }
        var result = Match(referenceFrames, playbackFrames, options, cancellationToken);
        if (result.Status != MatchStatus.Matched || result.Path.Count == 0)
            return result;

        // The matched path's final frame represents an interval, so report its end
        // boundary rather than its start timestamp.
        return result with
        {
            PlaybackStartSeconds = playback[result.Path[0].PlaybackIndex].StartSeconds,
            PlaybackEndSeconds = playback[result.Path[^1].PlaybackIndex].EndSeconds
        };
    }

    private static bool ValidTemporalFrames(
        IReadOnlyList<TemporalChromaFrame> frames, CancellationToken cancellationToken)
    {
        var previousStart = double.NegativeInfinity;
        var previousEnd = double.NegativeInfinity;
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = frames[i];
            if (frame is null || !double.IsFinite(frame.StartSeconds) ||
                !double.IsFinite(frame.EndSeconds) || frame.StartSeconds < 0 ||
                frame.EndSeconds <= frame.StartSeconds || frame.StartSeconds <= previousStart ||
                frame.EndSeconds <= previousEnd || frame.Values is null ||
                frame.Values.Count != PitchClassCount ||
                frame.Values.Any(value => !double.IsFinite(value) || value < 0))
                return false;
            previousStart = frame.StartSeconds;
            previousEnd = frame.EndSeconds;
        }
        return true;
    }

    private static IReadOnlyList<Candidate> AlignForShift(
        double[][] reference,
        double[][] playback,
        bool[] playbackUsable,
        IReadOnlyList<ChromaFrame> playbackFrames,
        int shift,
        Options options,
        CancellationToken cancellationToken)
    {
        var n = reference.Length;
        var m = playback.Length;
        var maximumPossiblePathLength = n + m - 1;
        var requestedMaxPathLength = options.MaximumLocalWarpRatio * n;
        var maxPathLength = requestedMaxPathLength >= maximumPossiblePathLength
            ? maximumPossiblePathLength
            : (int)Math.Ceiling(requestedMaxPathLength);
        var previousCost = Enumerable.Repeat(double.PositiveInfinity, m + 1).ToArray();
        var currentCost = new double[m + 1];
        var previousLength = new int[m + 1];
        var currentLength = new int[m + 1];
        // A byte per cell is enough for the predecessor: 1 diagonal, 2 vertical,
        // 3 horizontal, 0 unreachable. The caller has already bounded the matrix size.
        var predecessors = new byte[n + 1, m + 1];

        // Constrain starts before optimizing. Post-filtering only the winning path
        // per endpoint can discard a valid in-window path dominated by an earlier repeat.
        // Row zero uses the diagonal predecessor j-1 for a start at playback frame j-1.
        var firstStart = m;
        var lastStart = -1;
        for (var start = 0; start < m; start++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var seconds = playbackFrames[start].TimeSeconds;
            if (playbackUsable[start] && seconds >= options.MinimumPlaybackStartSeconds &&
                (!options.MaximumPlaybackStartSeconds.HasValue ||
                 seconds <= options.MaximumPlaybackStartSeconds.Value))
            {
                previousCost[start] = 0d;
                firstStart = Math.Min(firstStart, start);
                lastStart = start;
            }
        }
        if (lastStart < 0)
            return Array.Empty<Candidate>();

        // Every path starts at an allowed frame and advances at most one column
        // per step. No cell before the first start or beyond lastStart + maxPathLength
        // can participate in a valid path. Keep absolute indices and the existing
        // matrix budget; only skip unreachable work, never narrow the caller's window.
        var firstColumn = firstStart + 1;
        var lastColumn = Math.Min(m, lastStart + maxPathLength);
        for (var i = 1; i <= n; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            currentCost[firstColumn - 1] = double.PositiveInfinity;
            currentLength[firstColumn - 1] = 0;

            for (var j = firstColumn; j <= lastColumn; j++)
            {
                // Bound cancellation latency even in the widest DP rows.
                if ((j & 63) == 0) cancellationToken.ThrowIfCancellationRequested();
                // A silent playback frame is not acoustic evidence. It blocks paths
                // through that column, but unrelated occurrences remain searchable.
                if (!playbackUsable[j - 1])
                {
                    currentCost[j] = double.PositiveInfinity;
                    currentLength[j] = 0;
                    continue;
                }
                // Diagonal consumes one frame from each recording.
                var bestCost = previousCost[j - 1];
                var bestLength = previousLength[j - 1];
                byte direction = 1;

                // Vertical and horizontal paths allow moderate tempo differences.
                // Repeated same-axis steps are bounded by a global path-length ratio.
                if (i > 1 && previousCost[j] < bestCost)
                {
                    bestCost = previousCost[j];
                    bestLength = previousLength[j];
                    direction = 2;
                }
                if (currentCost[j - 1] < bestCost)
                {
                    bestCost = currentCost[j - 1];
                    bestLength = currentLength[j - 1];
                    direction = 3;
                }

                if (!double.IsFinite(bestCost) || bestLength >=
                    maxPathLength)
                {
                    currentCost[j] = double.PositiveInfinity;
                    currentLength[j] = 0;
                    continue;
                }

                // No cosine work is necessary for an unreachable predecessor.
                var local = CosineDistance(reference[i - 1], playback[j - 1], shift);
                currentCost[j] = bestCost + local;
                currentLength[j] = bestLength + 1;
                predecessors[i, j] = direction;
            }

            (previousCost, currentCost) = (currentCost, previousCost);
            (previousLength, currentLength) = (currentLength, previousLength);
        }

        var candidateMetadata = new List<CandidateMetadata>();
        for (var end = firstColumn; end <= lastColumn; end++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!double.IsFinite(previousCost[end])) continue;
            if (!TryGetPathMetadata(predecessors, n, end, cancellationToken,
                    out var candidateStart, out var pathLength) ||
                pathLength < options.MinimumPathFrames)
                continue;

            var candidateStartSeconds = playbackFrames[candidateStart].TimeSeconds;
            if (candidateStartSeconds < options.MinimumPlaybackStartSeconds ||
                (options.MaximumPlaybackStartSeconds.HasValue &&
                 candidateStartSeconds > options.MaximumPlaybackStartSeconds.Value))
                continue;

            // Normalize by the full reference sequence. Keep every endpoint as metadata
            // for the ambiguity gate, but defer PathPoint allocation until local peaks survive.
            var score = 1d - previousCost[end] / n;
            if (score < 0) continue;
            candidateMetadata.Add(new CandidateMetadata(
                Math.Clamp(score, 0, 1), shift, candidateStart, end - 1, pathLength));
        }

        // Keep local maxima only. Use bounded start-index buckets instead of a quadratic
        // scan; the exact candidate-length radius and score ordering remain unchanged.
        var ordered = candidateMetadata
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Start)
            .ToArray();
        const int bucketSize = 52;
        var peakBuckets = new Dictionary<int, List<CandidateMetadata>>();
        var peakMetadata = new List<CandidateMetadata>();
        foreach (var candidate in ordered)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var radius = Math.Max(2, candidate.Length / 10);
            var bucket = candidate.Start / bucketSize;
            var bucketRadius = (radius + bucketSize - 1) / bucketSize;
            var sameLocation = false;
            for (var offset = -bucketRadius; offset <= bucketRadius && !sameLocation; offset++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!peakBuckets.TryGetValue(bucket + offset, out var nearby))
                    continue;
                foreach (var existing in nearby)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (existing.Shift == candidate.Shift &&
                        Math.Abs(existing.Start - candidate.Start) <= radius)
                    {
                        sameLocation = true;
                        break;
                    }
                }
            }

            if (sameLocation) continue;
            peakMetadata.Add(candidate);
            if (!peakBuckets.TryGetValue(bucket, out var bucketCandidates))
            {
                bucketCandidates = new List<CandidateMetadata>();
                peakBuckets.Add(bucket, bucketCandidates);
            }
            bucketCandidates.Add(candidate);
        }

        var peaks = new List<Candidate>(peakMetadata.Count);
        foreach (var candidate in peakMetadata)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var path = Reconstruct(predecessors, n, candidate.End + 1, cancellationToken);
            peaks.Add(new Candidate(candidate.Score, candidate.Shift, candidate.Start,
                candidate.End, candidate.Length, path));
        }
        return peaks;
    }

    private static bool TryGetPathMetadata(
        byte[,] predecessors, int referenceCount, int playbackEnd,
        CancellationToken cancellationToken, out int playbackStart, out int pathLength)
    {
        playbackStart = -1;
        pathLength = 0;
        var i = referenceCount;
        var j = playbackEnd;
        while (i > 0 && j > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            playbackStart = j - 1;
            pathLength++;
            var direction = predecessors[i, j];
            if (direction == 1) { i--; j--; }
            else if (direction == 2) i--;
            else if (direction == 3) j--;
            else return false;
        }
        return i == 0 && playbackStart >= 0;
    }

    private static IReadOnlyList<PathPoint> Reconstruct(
        byte[,] predecessors, int referenceCount, int playbackEnd, CancellationToken cancellationToken)
    {
        var path = new List<PathPoint>(referenceCount);
        var i = referenceCount;
        var j = playbackEnd;
        while (i > 0 && j > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            path.Add(new PathPoint(i - 1, j - 1));
            var direction = predecessors[i, j];
            if (direction == 1) { i--; j--; }
            else if (direction == 2) i--;
            else if (direction == 3) j--;
            else break;
        }
        path.Reverse();
        return path;
    }

    private static bool TryNormalize(
        IReadOnlyList<ChromaFrame> frames,
        out double[][] normalized,
        out string reason,
        CancellationToken cancellationToken,
        bool allowSilentFrames = false)
    {
        normalized = new double[frames.Count][];
        reason = string.Empty;
        var priorTime = double.NegativeInfinity;
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = frames[i];
            cancellationToken.ThrowIfCancellationRequested();
            if (frame is null || !double.IsFinite(frame.TimeSeconds) || frame.TimeSeconds < 0 || frame.TimeSeconds <= priorTime)
            {
                reason = "timestamps_invalid_or_not_strict";
                return false;
            }
            if (frame.Values is null || frame.Values.Count != PitchClassCount)
            {
                reason = "chroma_dimension_invalid";
                return false;
            }

            var vector = new double[PitchClassCount];
            var norm = 0d;
            for (var pitch = 0; pitch < PitchClassCount; pitch++)
            {
                var value = frame.Values[pitch];
                if (!double.IsFinite(value) || value < 0)
                {
                    reason = "chroma_value_invalid";
                    return false;
                }
                vector[pitch] = value;
                norm += value * value;
            }
            if (!double.IsFinite(norm))
            {
                reason = "low_energy_frame";
                return false;
            }
            if (norm <= 1e-12)
            {
                if (!allowSilentFrames)
                {
                    reason = "low_energy_frame";
                    return false;
                }
                normalized[i] = new double[PitchClassCount];
                priorTime = frame.TimeSeconds;
                continue;
            }

            var inverseNorm = 1d / Math.Sqrt(norm);
            for (var pitch = 0; pitch < PitchClassCount; pitch++)
                vector[pitch] *= inverseNorm;
            normalized[i] = vector;
            priorTime = frame.TimeSeconds;
        }
        return true;
    }

    // A fixed rotation has exactly one wrap. Split there instead of evaluating
    // modulo for every multiplication. Preserve the summation order, reachable-cell
    // pruning, per-shift predecessor budget and cancellation checks in AlignForShift.
    internal static double CosineDistance(double[] reference, double[] playback, int shift)
    {
        var dot = 0d;
        var wrap = PitchClassCount - shift;
        for (var pitch = 0; pitch < wrap; pitch++)
            dot += reference[pitch] * playback[pitch + shift];
        for (var pitch = wrap; pitch < PitchClassCount; pitch++)
            dot += reference[pitch] * playback[pitch - wrap];
        return 1d - Math.Clamp(dot, 0d, 1d);
    }
}
