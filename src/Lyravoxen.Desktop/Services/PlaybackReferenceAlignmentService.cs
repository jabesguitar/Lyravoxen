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
            var effectiveMaximumPlaybackStart = ResolveEffectiveMaximumPlaybackStartSeconds(
                referenceFrames, playbackFrames, segment, minimumPlaybackStart);
            if (effectiveMaximumPlaybackStart.HasValue &&
                effectiveMaximumPlaybackStart.Value < minimumPlaybackStart)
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
                effectiveMaximumPlaybackStart,
                cancellationToken);
            if ((!match.IsComparable || match.Best is null) &&
                effectiveMaximumPlaybackStart.HasValue &&
                (!segment.MaximumPlaybackStartSeconds.HasValue || effectiveMaximumPlaybackStart.Value < segment.MaximumPlaybackStartSeconds.Value))
            {
                var fallback = ChromaSubsequenceAligner.AlignTempoWarped(
                    referenceSlice,
                    playbackFrames,
                    minimumSimilarity,
                    minimumMargin,
                    minimumReferenceFrames,
                    minimumPlaybackStart,
                    segment.MaximumPlaybackStartSeconds,
                    cancellationToken);
                if (fallback.IsComparable && fallback.Best is not null)
                    match = fallback;
            }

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

    private static double? ResolveEffectiveMaximumPlaybackStartSeconds(
        IReadOnlyList<TemporalChromaFrame> referenceFrames,
        IReadOnlyList<TemporalChromaFrame> playbackFrames,
        VocalReferenceSegment segment,
        double minimumPlaybackStartSeconds)
    {
        var explicitMax = segment.MaximumPlaybackStartSeconds;
        if (referenceFrames.Count == 0 || playbackFrames.Count == 0)
            return explicitMax;

        var referenceStart = Math.Max(0d, referenceFrames[0].StartSeconds);
        var referenceEnd = Math.Max(referenceStart + 0.001d, referenceFrames[^1].EndSeconds);
        var referenceDuration = referenceEnd - referenceStart;
        var playbackEnd = Math.Max(0d, playbackFrames[^1].EndSeconds);
        var relativePosition = Math.Clamp((segment.StartSeconds - referenceStart) / referenceDuration, 0d, 1d);
        var estimated = relativePosition * playbackEnd;
        var marginSeconds = Math.Max(45d, playbackEnd * 0.35d);
        var heuristicMax = Math.Clamp(estimated + marginSeconds, 0d, playbackEnd);
        var minimumUsefulWindow = Math.Max(120d, playbackEnd * 0.20d);

        if (heuristicMax < minimumPlaybackStartSeconds + minimumUsefulWindow)
            return explicitMax;
        if (explicitMax.HasValue)
            return Math.Min(explicitMax.Value, heuristicMax);
        return heuristicMax;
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
