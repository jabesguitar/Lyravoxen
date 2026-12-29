namespace Lyravoxen.Services;

public sealed record VocalReferenceSegment(
    string SectionId,
    string OccurrenceId,
    double StartSeconds,
    double EndSeconds,
    double? MinimumPlaybackStartSeconds = null,
    double? MaximumPlaybackStartSeconds = null);

public sealed record PlaybackReferenceSegmentDiagnostic(
    string SectionId,
    string OccurrenceId,
    bool IsComparable,
    int? PlaybackStartIndex,
    double? PlaybackStartSeconds,
    double? Similarity,
    double? Margin,
    string ReasonCode);

public sealed record PlaybackReferenceAlignmentResult(
    bool IsComparable,
    bool NeedsReview,
    PlaybackReferenceMapResult? Map,
    IReadOnlyList<PlaybackReferenceSegmentDiagnostic> Segments,
    string ReasonCode);

/// <summary>
/// Aligns ordered sections from a vocal reference to an instrumental playback.
/// It produces diagnostic anchors only; it never creates cues or authorizes projection.
/// </summary>
public static class PlaybackReferenceAlignmentService
{
    public const int MaxReferenceSegments = 2500;

    public static PlaybackReferenceAlignmentResult AlignSegments(
        IReadOnlyList<TemporalChromaFrame> referenceFrames,
        IReadOnlyList<TemporalChromaFrame> playbackFrames,
        IReadOnlyList<VocalReferenceSegment> segments,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6,
        double minimumPlaybackGapSeconds = 0.05,
        double maximumAnchorGapSeconds = 20,
        CancellationToken cancellationToken = default)
    {
        var primary = AlignSegmentsCore(
            referenceFrames, playbackFrames, segments, minimumSimilarity, minimumMargin,
            minimumReferenceFrames, minimumPlaybackGapSeconds, maximumAnchorGapSeconds,
            cancellationToken);
        if (primary.IsComparable || referenceFrames is null || playbackFrames is null)
            return primary;
        // V438-P22: raw full-mix chroma keeps a dense background, so repeated worship
        // sections can sit inside the unchanged margin even when the best peak is the
        // correct occurrence. Retry once with the same quadratic contrast sharpening
        // already used by the global chroma cascade. Thresholds stay unchanged, and a
        // sharpened retry is used only when it produces a comparable diagnostic map.
        // The original abstention is preserved otherwise, including repeated-occurrence
        // fail-closed cases.
        if (!primary.Segments.Any(segment => segment.ReasonCode == "subsequence_candidates_too_close"))
            return primary;
        cancellationToken.ThrowIfCancellationRequested();
        var sharpenedReference = SharpenTemporalContrast(referenceFrames, cancellationToken);
        var sharpenedPlayback = SharpenTemporalContrast(playbackFrames, cancellationToken);
        var retry = AlignSegmentsCore(
            sharpenedReference, sharpenedPlayback, segments, minimumSimilarity, minimumMargin,
            minimumReferenceFrames, minimumPlaybackGapSeconds, maximumAnchorGapSeconds,
            cancellationToken);
        return retry.IsComparable ? retry : primary;
    }


    /// <summary>
    /// V438-P23: conservative segment alignment guided by the strict full-song global
    /// chroma match. The windowless <see cref="AlignSegments"/> path is unchanged.
    /// If the global full-song match is not accepted, this method abstains immediately
    /// (<c>global_guide_abstained</c>), so a different song cannot gain a segment map
    /// from a local window. When the global match is accepted, each segment that does
    /// not already carry its own search window receives a window around the playback
    /// time predicted by the global path, and the unchanged strict segment matcher and
    /// mapper (including the occurrence duration-ratio guard) decide the result.
    /// Diagnostic only: never creates cues or authorizes projection or voice.
    /// </summary>
    public const double GlobalGuideSearchMarginSeconds = 1.5;

    public static PlaybackReferenceAlignmentResult AlignSegmentsWithGlobalGuide(
        IReadOnlyList<TemporalChromaFrame> referenceFrames,
        IReadOnlyList<TemporalChromaFrame> playbackFrames,
        IReadOnlyList<VocalReferenceSegment> segments,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6,
        double minimumPlaybackGapSeconds = 0.05,
        double maximumAnchorGapSeconds = 20,
        double guideSearchMarginSeconds = GlobalGuideSearchMarginSeconds,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (referenceFrames is null || playbackFrames is null || segments is null)
            return Empty("invalid_alignment_input");
        if (!double.IsFinite(guideSearchMarginSeconds) || guideSearchMarginSeconds <= 0)
            return Empty("invalid_alignment_options");
        if (playbackFrames.Count == 0 || referenceFrames.Count == 0)
            return Empty("global_guide_abstained");
        if (playbackFrames.Count > TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames ||
            referenceFrames.Count > TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames)
            return Empty("sequence_frame_limit_exceeded");

        if (!TryBuildGlobalGuide(referenceFrames, playbackFrames, cancellationToken, out var guide))
            return Empty("global_guide_abstained");

        var playbackDuration = playbackFrames[^1].EndSeconds;
        if (!double.IsFinite(playbackDuration) || playbackDuration <= 0)
            return Empty("global_guide_abstained");

        var guided = new VocalReferenceSegment[segments.Count];
        for (var i = 0; i < segments.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var segment = segments[i];
            if (segment is null ||
                segment.MinimumPlaybackStartSeconds.HasValue ||
                segment.MaximumPlaybackStartSeconds.HasValue ||
                !double.IsFinite(segment.StartSeconds))
            {
                // A caller window is already a tighter constraint; keep it as given.
                guided[i] = segment!;
                continue;
            }
            if (!guide.TryPredictPlaybackSeconds(segment.StartSeconds, out var predicted))
            {
                guided[i] = segment;
                continue;
            }
            var minimum = Math.Max(0d, predicted - guideSearchMarginSeconds);
            var maximum = Math.Min(playbackDuration, predicted + guideSearchMarginSeconds);
            if (maximum < minimum)
            {
                guided[i] = segment;
                continue;
            }
            guided[i] = segment with
            {
                MinimumPlaybackStartSeconds = minimum,
                MaximumPlaybackStartSeconds = maximum
            };
        }

        return AlignSegments(
            referenceFrames, playbackFrames, guided, minimumSimilarity, minimumMargin,
            minimumReferenceFrames, minimumPlaybackGapSeconds, maximumAnchorGapSeconds,
            cancellationToken);
    }

    /// <summary>
    /// V438-P24: conservative diagnostic entry point for production callers of the
    /// windowless <see cref="AlignSegments"/>. The windowless path itself is unchanged.
    /// The unchanged <see cref="AlignSegments"/> runs first and its result is returned
    /// as-is whenever it is comparable, or whenever it abstained for any reason other
    /// than ambiguous repeated candidates (<c>subsequence_candidates_too_close</c>).
    /// Only that ambiguity triggers one attempt of <see cref="AlignSegmentsWithGlobalGuide"/>,
    /// which itself abstains unless the strict full-song global chroma match is accepted,
    /// keeps caller-provided windows, and still applies the strict segment matcher and
    /// the occurrence duration-ratio guard. The guided result is used only when it is a
    /// comparable map that still requires review; otherwise the original abstention is
    /// preserved. Diagnostic only: never creates cues or authorizes projection or voice.
    /// </summary>
    public static PlaybackReferenceAlignmentResult AlignSegmentsWithGlobalGuideFallback(
        IReadOnlyList<TemporalChromaFrame> referenceFrames,
        IReadOnlyList<TemporalChromaFrame> playbackFrames,
        IReadOnlyList<VocalReferenceSegment> segments,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6,
        double minimumPlaybackGapSeconds = 0.05,
        double maximumAnchorGapSeconds = 20,
        CancellationToken cancellationToken = default)
    {
        var primary = AlignSegments(
            referenceFrames, playbackFrames, segments, minimumSimilarity, minimumMargin,
            minimumReferenceFrames, minimumPlaybackGapSeconds, maximumAnchorGapSeconds,
            cancellationToken);
        if (primary.IsComparable || primary.Segments is null)
            return primary;
        if (!primary.Segments.Any(segment =>
                string.Equals(segment.ReasonCode, "subsequence_candidates_too_close", StringComparison.Ordinal)))
            return primary;
        cancellationToken.ThrowIfCancellationRequested();
        var guided = AlignSegmentsWithGlobalGuide(
            referenceFrames, playbackFrames, segments, minimumSimilarity, minimumMargin,
            minimumReferenceFrames, minimumPlaybackGapSeconds, maximumAnchorGapSeconds,
            cancellationToken: cancellationToken);
        return guided.IsComparable && guided.NeedsReview && guided.Map is { NeedsReview: true }
            ? guided
            : primary;
    }

    private sealed class GlobalGuidePath
    {
        private readonly double[] _referenceSeconds;
        private readonly double[] _playbackSeconds;

        public GlobalGuidePath(double[] referenceSeconds, double[] playbackSeconds)
        {
            _referenceSeconds = referenceSeconds;
            _playbackSeconds = playbackSeconds;
        }

        public bool TryPredictPlaybackSeconds(double referenceSeconds, out double playbackSeconds)
        {
            playbackSeconds = 0d;
            if (_referenceSeconds.Length == 0) return false;
            if (referenceSeconds <= _referenceSeconds[0])
            {
                playbackSeconds = _playbackSeconds[0] + (referenceSeconds - _referenceSeconds[0]);
                return double.IsFinite(playbackSeconds);
            }
            var last = _referenceSeconds.Length - 1;
            if (referenceSeconds >= _referenceSeconds[last])
            {
                playbackSeconds = _playbackSeconds[last] + (referenceSeconds - _referenceSeconds[last]);
                return double.IsFinite(playbackSeconds);
            }
            var low = 0;
            var high = last;
            while (low < high)
            {
                var middle = low + ((high - low) / 2);
                if (_referenceSeconds[middle] < referenceSeconds) low = middle + 1;
                else high = middle;
            }
            var right = low;
            var left = Math.Max(0, right - 1);
            var span = _referenceSeconds[right] - _referenceSeconds[left];
            if (span <= 0d)
                playbackSeconds = _playbackSeconds[left];
            else
            {
                var fraction = (referenceSeconds - _referenceSeconds[left]) / span;
                playbackSeconds = _playbackSeconds[left] +
                    fraction * (_playbackSeconds[right] - _playbackSeconds[left]);
            }
            return double.IsFinite(playbackSeconds);
        }
    }

    // Same preparation as SyncCascadeV438.EvaluateChroma, inlined because
    // PlaybackReferenceMapper.Tests compiles this file without SyncCascadeV438:
    // trim silent edges, pool both sides by the same factor until the reference fits
    // the matcher limit, apply the V438-P14 quadratic sharpening, then run the strict
    // matcher with bounded reference rests. Thresholds are the matcher defaults
    // (score 0.78, margin 0.06) and are not changed here.
    private static bool TryBuildGlobalGuide(
        IReadOnlyList<TemporalChromaFrame> referenceFrames,
        IReadOnlyList<TemporalChromaFrame> playbackFrames,
        CancellationToken cancellationToken,
        out GlobalGuidePath guide)
    {
        guide = null!;
        var reference = ToChromaFrames(referenceFrames, cancellationToken);
        var playback = ToChromaFrames(playbackFrames, cancellationToken);
        var trimmedReference = TrimSilentGuideEdges(reference);
        if (trimmedReference.Length == 0) return false;
        var group = Math.Max(1, (int)Math.Ceiling(
            trimmedReference.Length / (double)TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames));
        var preparedReference = SharpenGuideContrast(PoolGuideChroma(trimmedReference, group));
        var preparedPlayback = SharpenGuideContrast(PoolGuideChroma(TrimSilentGuideEdges(playback), group));
        if (preparedReference.Length == 0 || preparedPlayback.Length == 0) return false;

        var result = TempoWarpedChromaSubsequenceMatcher.Match(
            preparedReference,
            preparedPlayback,
            new TempoWarpedChromaSubsequenceMatcher.Options(AllowBoundedReferenceRests: true),
            cancellationToken);
        if (result.Status != TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched ||
            result.Path.Count == 0)
            return false;

        // One playback time per reference index: the earliest playback frame aligned
        // to that reference frame, so a stalled path stays visible as a flat span.
        var byReference = new SortedDictionary<int, int>();
        foreach (var point in result.Path)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (point.ReferenceIndex < 0 || point.ReferenceIndex >= preparedReference.Length ||
                point.PlaybackIndex < 0 || point.PlaybackIndex >= preparedPlayback.Length)
                return false;
            if (!byReference.TryGetValue(point.ReferenceIndex, out var existing) ||
                point.PlaybackIndex < existing)
                byReference[point.ReferenceIndex] = point.PlaybackIndex;
        }
        if (byReference.Count == 0) return false;
        var referenceSeconds = new double[byReference.Count];
        var playbackSeconds = new double[byReference.Count];
        var n = 0;
        foreach (var pair in byReference)
        {
            referenceSeconds[n] = preparedReference[pair.Key].TimeSeconds;
            playbackSeconds[n] = preparedPlayback[pair.Value].TimeSeconds;
            n++;
        }
        guide = new GlobalGuidePath(referenceSeconds, playbackSeconds);
        return true;
    }

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] ToChromaFrames(
        IReadOnlyList<TemporalChromaFrame> frames,
        CancellationToken cancellationToken)
    {
        var converted = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame[frames.Count];
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = frames[i];
            converted[i] = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(
                frame?.StartSeconds ?? 0d,
                frame?.Values ?? Array.Empty<double>());
        }
        return converted;
    }

    private static bool IsSilentGuideFrame(TempoWarpedChromaSubsequenceMatcher.ChromaFrame? frame) =>
        frame?.Values is null || frame.Values.Count == 0 || frame.Values.All(v => !(v > 0d));

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] TrimSilentGuideEdges(
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> frames)
    {
        var start = 0;
        var end = frames.Count - 1;
        while (start <= end && IsSilentGuideFrame(frames[start])) start++;
        while (end >= start && IsSilentGuideFrame(frames[end])) end--;
        var result = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame[Math.Max(0, end - start + 1)];
        for (var i = 0; i < result.Length; i++) result[i] = frames[start + i];
        return result;
    }

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] PoolGuideChroma(
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> frames, int group)
    {
        if (group <= 1) return frames.ToArray();
        var result = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        for (var i = 0; i < frames.Count; i += group)
        {
            var end = Math.Min(frames.Count, i + group);
            var sum = new double[TempoWarpedChromaSubsequenceMatcher.PitchClassCount];
            for (var k = i; k < end; k++)
            {
                var values = frames[k]?.Values;
                if (values is null || values.Count != sum.Length) continue;
                for (var p = 0; p < sum.Length; p++)
                    if (double.IsFinite(values[p]) && values[p] > 0d) sum[p] += values[p];
            }
            var norm = Math.Sqrt(sum.Sum(v => v * v));
            if (norm > 1e-12)
                for (var p = 0; p < sum.Length; p++) sum[p] /= norm;
            else
                Array.Clear(sum);
            result.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(frames[i].TimeSeconds, sum));
        }
        return result.ToArray();
    }

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] SharpenGuideContrast(
        IReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> frames)
    {
        var result = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame[frames.Count];
        for (var i = 0; i < result.Length; i++)
        {
            var frame = frames[i];
            var u = new double[TempoWarpedChromaSubsequenceMatcher.PitchClassCount];
            var values = frame?.Values;
            if (values is not null && values.Count == u.Length)
            {
                for (var p = 0; p < u.Length; p++)
                {
                    var v = values[p];
                    u[p] = double.IsFinite(v) && v > 0d ? v * v : 0d;
                }
                var norm = Math.Sqrt(u.Sum(x => x * x));
                if (norm >= 1e-6)
                    for (var p = 0; p < u.Length; p++) u[p] /= norm;
                else
                    Array.Clear(u);
            }
            result[i] = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(frame?.TimeSeconds ?? 0d, u);
        }
        return result;
    }

    private static IReadOnlyList<TemporalChromaFrame> SharpenTemporalContrast(
        IReadOnlyList<TemporalChromaFrame> frames,
        CancellationToken cancellationToken)
    {
        var converted = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame[frames.Count];
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = frames[i];
            converted[i] = new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(
                frame?.StartSeconds ?? 0d,
                frame?.Values ?? Array.Empty<double>());
        }
        // Same V438-P14 transform, inlined because PlaybackReferenceMapper.Tests
        // compiles this file without SyncCascadeV438: square each pitch class, then L2-normalize.
        var sharpened = new double[converted.Length][];
        for (var i = 0; i < converted.Length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var values = converted[i].Values;
            var u = new double[TempoWarpedChromaSubsequenceMatcher.PitchClassCount];
            if (values is not null && values.Count == u.Length)
            {
                for (var p = 0; p < u.Length; p++)
                {
                    var v = values[p];
                    u[p] = double.IsFinite(v) && v > 0d ? v * v : 0d;
                }
                var norm = 0d;
                for (var p = 0; p < u.Length; p++) norm += u[p] * u[p];
                norm = Math.Sqrt(norm);
                if (norm >= 1e-6)
                    for (var p = 0; p < u.Length; p++) u[p] /= norm;
                else
                    Array.Clear(u);
            }
            sharpened[i] = u;
        }
        var result = new TemporalChromaFrame[frames.Count];
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = frames[i];
            if (frame is null)
            {
                result[i] = null!;
                continue;
            }
            result[i] = new TemporalChromaFrame(frame.StartSeconds, frame.EndSeconds, sharpened[i]);
        }
        return result;
    }

    private static PlaybackReferenceAlignmentResult AlignSegmentsCore(
        IReadOnlyList<TemporalChromaFrame> referenceFrames,
        IReadOnlyList<TemporalChromaFrame> playbackFrames,
        IReadOnlyList<VocalReferenceSegment> segments,
        double minimumSimilarity = 0.78,
        double minimumMargin = 0.06,
        int minimumReferenceFrames = 6,
        double minimumPlaybackGapSeconds = 0.05,
        double maximumAnchorGapSeconds = 20,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (referenceFrames is null || playbackFrames is null || segments is null)
            return Empty("invalid_alignment_input");
        if (segments.Count < 2)
            return Empty("insufficient_reference_segments");
        if (segments.Count > MaxReferenceSegments)
            return Empty("reference_segment_count_out_of_range");
        if (playbackFrames.Count > TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames)
            return Empty("sequence_frame_limit_exceeded");
        if (referenceFrames.Count > TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames)
            return Empty("reference_sequence_frame_limit_exceeded");
        if (!HasValidReferenceTimeline(referenceFrames, cancellationToken))
            return Empty("invalid_reference_frame_sequence");
        if (!double.IsFinite(minimumPlaybackGapSeconds) || minimumPlaybackGapSeconds < 0 ||
            !double.IsFinite(maximumAnchorGapSeconds) || maximumAnchorGapSeconds <= 0 ||
            minimumReferenceFrames is < 3 or > 10000)
            return Empty("invalid_alignment_options");
        if (segments.Any(segment => segment is null ||
            string.IsNullOrWhiteSpace(segment.SectionId) ||
            string.IsNullOrWhiteSpace(segment.OccurrenceId) ||
            !double.IsFinite(segment.StartSeconds) ||
            !double.IsFinite(segment.EndSeconds) ||
            segment.StartSeconds < 0 ||
            segment.EndSeconds <= segment.StartSeconds ||
            (segment.MinimumPlaybackStartSeconds.HasValue &&
             (!double.IsFinite(segment.MinimumPlaybackStartSeconds.Value) ||
              segment.MinimumPlaybackStartSeconds.Value < 0)) ||
            (segment.MaximumPlaybackStartSeconds.HasValue &&
             (!double.IsFinite(segment.MaximumPlaybackStartSeconds.Value) ||
              segment.MaximumPlaybackStartSeconds.Value < 0))))
            return Empty("invalid_reference_segment");

        // Each actual pass through a section needs its own identity. Reject
        // duplicates before expensive acoustic searches, including when the
        // duplicated ID is hidden in an otherwise chronological segment list.
        var occurrenceIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var segment in segments)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!occurrenceIds.Add(segment.OccurrenceId))
                return Empty("duplicate_reference_occurrence_identity");
        }

        for (var i = 1; i < segments.Count; i++)
        {
            if (segments[i].StartSeconds < segments[i - 1].EndSeconds ||
                segments[i].StartSeconds <= segments[i - 1].StartSeconds)
                return Empty("non_monotonic_reference_segments");
        }

        var anchors = new List<PlaybackReferenceAnchor>(segments.Count * 2);
        var diagnostics = new List<PlaybackReferenceSegmentDiagnostic>(segments.Count);
        double? previousPlaybackEndSeconds = null;

        foreach (var segment in segments)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var firstFrame = FindFirstFrameEndingAfter(referenceFrames, segment.StartSeconds, cancellationToken);
            var afterLastFrame = FindFirstFrameStartingAtOrAfter(referenceFrames, segment.EndSeconds, cancellationToken);
            afterLastFrame = Math.Max(firstFrame, afterLastFrame);
            var referenceFrameCount = afterLastFrame - firstFrame;
            if (referenceFrameCount > TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames)
            {
                diagnostics.Add(new PlaybackReferenceSegmentDiagnostic(
                    segment.SectionId, segment.OccurrenceId, false, null, null, null, null,
                    "reference_segment_frame_limit_exceeded"));
                return Failure(diagnostics, "segment_alignment_abstained");
            }
            var referenceSlice = new List<TemporalChromaFrame>(referenceFrameCount);
            for (var frameIndex = firstFrame; frameIndex < afterLastFrame; frameIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                referenceSlice.Add(referenceFrames[frameIndex]);
            }
            if (referenceSlice.Count < minimumReferenceFrames)
            {
                diagnostics.Add(new PlaybackReferenceSegmentDiagnostic(
                    segment.SectionId, segment.OccurrenceId, false, null, null, null, null,
                    "insufficient_reference_segment_frames"));
                return Failure(diagnostics, "segment_alignment_abstained");
            }

            var minimumPlaybackStart = Math.Max(
                segment.MinimumPlaybackStartSeconds ?? 0,
                previousPlaybackEndSeconds.HasValue
                    ? previousPlaybackEndSeconds.Value + minimumPlaybackGapSeconds
                    : 0);
            if (segment.MaximumPlaybackStartSeconds.HasValue &&
                segment.MaximumPlaybackStartSeconds.Value < minimumPlaybackStart)
            {
                diagnostics.Add(new PlaybackReferenceSegmentDiagnostic(
                    segment.SectionId, segment.OccurrenceId, false, null, null, null, null,
                    "playback_search_window_conflicts_with_sequence"));
                return Failure(diagnostics, "segment_alignment_abstained");
            }

            var match = ChromaSubsequenceAligner.AlignTempoWarped(
                referenceSlice,
                playbackFrames,
                minimumSimilarity,
                minimumMargin,
                minimumReferenceFrames,
                minimumPlaybackStart,
                segment.MaximumPlaybackStartSeconds,
                cancellationToken);

            if (!match.IsComparable || match.Best is null)
            {
                diagnostics.Add(new PlaybackReferenceSegmentDiagnostic(
                    segment.SectionId, segment.OccurrenceId, false,
                    match.Best?.PlaybackStartIndex,
                    match.Best?.PlaybackStartSeconds,
                    match.Best?.Similarity,
                    match.Margin,
                    match.ReasonCode));
                return Failure(diagnostics, "segment_alignment_abstained");
            }

            var best = match.Best;
            anchors.Add(new PlaybackReferenceAnchor(
                referenceSlice[0].StartSeconds,
                best.PlaybackStartSeconds,
                segment.SectionId,
                segment.OccurrenceId));
            anchors.Add(new PlaybackReferenceAnchor(
                referenceSlice[^1].EndSeconds,
                best.PlaybackEndSeconds,
                segment.SectionId,
                segment.OccurrenceId));
            diagnostics.Add(new PlaybackReferenceSegmentDiagnostic(
                segment.SectionId, segment.OccurrenceId, true,
                best.PlaybackStartIndex,
                best.PlaybackStartSeconds,
                best.Similarity,
                match.Margin,
                match.ReasonCode));
            previousPlaybackEndSeconds = best.PlaybackEndSeconds;
        }

        var map = PlaybackReferenceMapper.Build(
            anchors,
            minimumAnchors: 4,
            maximumAnchorGapSeconds: maximumAnchorGapSeconds);
        if (!map.IsComparable)
            return new PlaybackReferenceAlignmentResult(
                false, true, null, diagnostics.ToArray(), map.ReasonCode);

        return new PlaybackReferenceAlignmentResult(
            true, true, map, diagnostics.ToArray(),
            "segment_map_requires_acoustic_validation");
    }

    private static bool HasValidReferenceTimeline(
        IReadOnlyList<TemporalChromaFrame> frames,
        CancellationToken cancellationToken)
    {
        TemporalChromaFrame? previous = null;
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = frames[i];
            if (frame is null || !double.IsFinite(frame.StartSeconds) ||
                !double.IsFinite(frame.EndSeconds) || frame.StartSeconds < 0 ||
                frame.EndSeconds <= frame.StartSeconds ||
                (previous is not null &&
                 (frame.StartSeconds <= previous.StartSeconds ||
                  frame.EndSeconds <= previous.EndSeconds)))
                return false;
            previous = frame;
        }
        return true;
    }

    private static int FindFirstFrameEndingAfter(
        IReadOnlyList<TemporalChromaFrame> frames,
        double seconds,
        CancellationToken cancellationToken)
    {
        var low = 0;
        var high = frames.Count;
        while (low < high)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var middle = low + ((high - low) / 2);
            if (frames[middle].EndSeconds <= seconds)
                low = middle + 1;
            else
                high = middle;
        }
        return low;
    }

    private static int FindFirstFrameStartingAtOrAfter(
        IReadOnlyList<TemporalChromaFrame> frames,
        double seconds,
        CancellationToken cancellationToken)
    {
        var low = 0;
        var high = frames.Count;
        while (low < high)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var middle = low + ((high - low) / 2);
            if (frames[middle].StartSeconds < seconds)
                low = middle + 1;
            else
                high = middle;
        }
        return low;
    }

    private static PlaybackReferenceAlignmentResult Empty(string reason) =>
        new(false, true, null, Array.Empty<PlaybackReferenceSegmentDiagnostic>(), reason);

    private static PlaybackReferenceAlignmentResult Failure(
        IReadOnlyList<PlaybackReferenceSegmentDiagnostic> diagnostics, string reason) =>
        new(false, true, null, diagnostics.ToArray(), reason);
}
