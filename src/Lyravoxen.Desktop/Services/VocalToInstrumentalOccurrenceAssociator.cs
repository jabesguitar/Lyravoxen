using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Candidate-only association between a matched chroma path and one existing, validated
/// vocal-to-instrumental occurrence. Frame sets carry recording provenance; timestamps are
/// used only to validate containment and are never returned or transferred into cues.
/// </summary>
public static class VocalToInstrumentalOccurrenceAssociator
{
    public enum AssociationStatus { Associated, Ambiguous, Abstain }

    public sealed record FrameSequence(
        string RecordingId,
        string AudioSha256,
        IReadOnlyList<ArrangementSubsequenceMatcher.ChromaFrame> Frames);

    public sealed record Result(
        AssociationStatus Status,
        string ReasonCode,
        string VocalRecordingId,
        string PlaybackRecordingId,
        string SectionId,
        string OccurrenceId,
        string Layer,
        IReadOnlyList<int> ReferenceFrameIndices,
        IReadOnlyList<int> PlaybackFrameIndices,
        string EvidenceSetId)
    {
        public bool IsAssociated => Status == AssociationStatus.Associated;
        public static Result Abstain(string reason) =>
            new(AssociationStatus.Abstain, reason, "", "", "", "", "",
                Array.Empty<int>(), Array.Empty<int>(), "");
    }

    public static Result Associate(
        ArrangementSubsequenceMatcher.Result? match,
        VocalToInstrumentalMapBundle? map,
        FrameSequence? vocalSequence,
        FrameSequence? playbackSequence)
    {
        if (match is null) return Result.Abstain("match_missing");
        if (match.Status != ArrangementSubsequenceMatcher.MatchStatus.Matched)
            return Result.Abstain("match_not_confident");
        if (!double.IsFinite(match.Score) || match.Score is < 0 or > 1 ||
            !double.IsFinite(match.Margin) || match.Margin is < 0 or > 1)
            return Result.Abstain("match_confidence_invalid");

        var validation = VocalToInstrumentalMapValidator.Validate(map);
        if (!validation.IsValid || map is null)
            return Result.Abstain("map_not_valid");

        if (vocalSequence is null || playbackSequence is null ||
            vocalSequence.Frames is null || playbackSequence.Frames is null ||
            match.Path is null || match.Path.Count < 2)
            return Result.Abstain("path_or_frames_missing");

        if (!string.Equals(vocalSequence.RecordingId, map.VocalRecording.RecordingId, StringComparison.Ordinal) ||
            !string.Equals(playbackSequence.RecordingId, map.PlaybackRecording.RecordingId, StringComparison.Ordinal) ||
            !string.Equals(vocalSequence.AudioSha256, map.VocalRecording.AudioSha256, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(playbackSequence.AudioSha256, map.PlaybackRecording.AudioSha256, StringComparison.OrdinalIgnoreCase))
            return Result.Abstain("frame_recording_identity_mismatch");

        var vocalFrames = vocalSequence.Frames;
        var playbackFrames = playbackSequence.Frames;
        var referenceIndices = new List<int>(match.Path.Count);
        var playbackIndices = new List<int>(match.Path.Count);
        var previousReference = -1;
        var previousPlayback = -1;
        double previousVocalTime = double.NegativeInfinity;
        double previousPlaybackTime = double.NegativeInfinity;
        VocalToInstrumentalMapSegment? selected = null;

        foreach (var point in match.Path)
        {
            // DTW paths may repeat one axis on a horizontal/vertical step. They must be
            // non-decreasing on both axes, advance at least one axis, and never repeat a pair.
            if (point.ReferenceIndex < previousReference ||
                point.PlaybackIndex < previousPlayback ||
                (point.ReferenceIndex == previousReference && point.PlaybackIndex == previousPlayback) ||
                point.ReferenceIndex < 0 || point.ReferenceIndex >= vocalFrames.Count ||
                point.PlaybackIndex < 0 || point.PlaybackIndex >= playbackFrames.Count)
                return Result.Abstain("path_indices_invalid_or_regressive");

            var vocalFrame = vocalFrames[point.ReferenceIndex];
            var playbackFrame = playbackFrames[point.PlaybackIndex];
            if (vocalFrame is null || playbackFrame is null)
                return Result.Abstain("path_frame_missing");

            var vocalTime = vocalFrame.TimeSeconds;
            var playbackTime = playbackFrame.TimeSeconds;
            if (!double.IsFinite(vocalTime) || !double.IsFinite(playbackTime) ||
                vocalTime < previousVocalTime || playbackTime < previousPlaybackTime ||
                vocalTime < 0 || vocalTime >= map.VocalRecording.DurationSeconds ||
                playbackTime < 0 || playbackTime >= map.PlaybackRecording.DurationSeconds)
                return Result.Abstain("path_timestamps_invalid_or_out_of_bounds");

            var covering = map.Segments.Where(segment =>
                segment.IsMapped &&
                vocalTime >= segment.VocalStartSeconds && vocalTime < segment.VocalEndSeconds &&
                playbackTime >= segment.PlaybackStartSeconds && playbackTime < segment.PlaybackEndSeconds)
                .ToArray();

            if (covering.Length == 0)
                return Result.Abstain("path_crosses_gap_or_unmapped_segment");
            if (covering.Length > 1)
                return Result.Abstain("path_segment_coverage_ambiguous");

            var current = covering[0];
            if (selected is null)
                selected = current;
            else if (!string.Equals(selected.SectionId, current.SectionId, StringComparison.Ordinal) ||
                     !string.Equals(selected.OccurrenceId, current.OccurrenceId, StringComparison.Ordinal) ||
                     !string.Equals(selected.Layer, current.Layer, StringComparison.Ordinal))
                return Result.Abstain("path_crosses_musical_occurrence");

            referenceIndices.Add(point.ReferenceIndex);
            playbackIndices.Add(point.PlaybackIndex);
            previousReference = point.ReferenceIndex;
            previousPlayback = point.PlaybackIndex;
            previousVocalTime = vocalTime;
            previousPlaybackTime = playbackTime;
        }

        if (selected is null)
            return Result.Abstain("occurrence_not_resolved");

        var hasAnchorEvidence = map.Anchors.Any(pair =>
            pair is not null &&
            pair.VocalAnchor is not null &&
            pair.PlaybackAnchor is not null &&
            string.Equals(pair.VocalAnchor.SectionId, selected.SectionId, StringComparison.Ordinal) &&
            string.Equals(pair.PlaybackAnchor.SectionId, selected.SectionId, StringComparison.Ordinal) &&
            string.Equals(pair.VocalAnchor.OccurrenceId, selected.OccurrenceId, StringComparison.Ordinal) &&
            string.Equals(pair.PlaybackAnchor.OccurrenceId, selected.OccurrenceId, StringComparison.Ordinal) &&
            string.Equals(pair.VocalAnchor.Layer, selected.Layer, StringComparison.Ordinal) &&
            string.Equals(pair.PlaybackAnchor.Layer, selected.Layer, StringComparison.Ordinal));
        if (!hasAnchorEvidence)
            return Result.Abstain("occurrence_anchor_evidence_missing");

        return new Result(
            AssociationStatus.Associated,
            "occurrence_association_candidate_shadow_only",
            map.VocalRecording.RecordingId,
            map.PlaybackRecording.RecordingId,
            selected.SectionId,
            selected.OccurrenceId,
            selected.Layer,
            referenceIndices,
            playbackIndices,
            map.EvidenceSetId);
    }
}
