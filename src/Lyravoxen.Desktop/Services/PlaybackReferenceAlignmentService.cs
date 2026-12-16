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
