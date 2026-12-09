using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Candidate-only association between a matched chroma path and one existing, validated
/// vocal-to-instrumental occurrence. It never transfers timestamps or creates cues.
/// </summary>
public static class VocalToInstrumentalOccurrenceAssociator
{
    public enum AssociationStatus { Associated, Ambiguous, Abstain }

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
        IReadOnlyList<ArrangementSubsequenceMatcher.ChromaFrame>? vocalFrames,
        IReadOnlyList<ArrangementSubsequenceMatcher.ChromaFrame>? playbackFrames)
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

        if (vocalFrames is null || playbackFrames is null || match.Path is null ||
            match.Path.Count < 2)
            return Result.Abstain("path_or_frames_missing");

        var referenceIndices = new List<int>(match.Path.Count);
        var playbackIndices = new List<int>(match.Path.Count);
        var previousReference = -1;
        var previousPlayback = -1;
        double previousVocalTime = double.NegativeInfinity;
        double previousPlaybackTime = double.NegativeInfinity;
        VocalToInstrumentalMapSegment? selected = null;

        foreach (var point in match.Path)
        {
            if (point.ReferenceIndex <= previousReference ||
                point.PlaybackIndex <= previousPlayback ||
                point.ReferenceIndex < 0 || point.ReferenceIndex >= vocalFrames.Count ||
                point.PlaybackIndex < 0 || point.PlaybackIndex >= playbackFrames.Count)
                return Result.Abstain("path_indices_invalid_or_not_strict");

            var vocalTime = vocalFrames[point.ReferenceIndex].TimeSeconds;
            var playbackTime = playbackFrames[point.PlaybackIndex].TimeSeconds;
            if (!double.IsFinite(vocalTime) || !double.IsFinite(playbackTime) ||
                vocalTime <= previousVocalTime || playbackTime <= previousPlaybackTime ||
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
