using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Maps candidate vocal word onsets onto an instrumental timeline through an occurrence-aware
/// chroma path. Vocal timestamps are never copied to playback; this type never publishes cues.
/// </summary>
public static class VocalPlaybackWordOnsetMapper
{
    public sealed record MappedWordOnset(
        string Token,
        double PlaybackStartSeconds,
        double? LexicalConfidence,
        double? AcousticConfidence);

    public sealed record Result(
        bool Success,
        string ReasonCode,
        string VocalRecordingId,
        string PlaybackRecordingId,
        string SectionId,
        string OccurrenceId,
        string Layer,
        string EvidenceSetId,
        bool CandidateOnly,
        bool PublishedToScheduler,
        IReadOnlyList<MappedWordOnset> Words);

    private sealed record TimePair(double VocalSeconds, double PlaybackSeconds);

    public static Result Map(
        SingingAlignmentBenchmarkContract.CandidateResult? vocalAlignment,
        ArrangementSubsequenceMatcher.Result? match,
        VocalToInstrumentalMapBundle? map,
        VocalToInstrumentalOccurrenceAssociator.FrameSequence? vocalFrames,
        VocalToInstrumentalOccurrenceAssociator.FrameSequence? playbackFrames)
    {
        if (vocalAlignment is null) return Failure("vocal_alignment_missing");
        var alignmentValidation = SingingAlignmentBenchmarkContract.ValidateCandidate(vocalAlignment);
        if (!alignmentValidation.IsValid || vocalAlignment.Abstained)
            return Failure("vocal_alignment_not_usable");
        if (match is null || match.Status != ArrangementSubsequenceMatcher.MatchStatus.Matched)
            return Failure("musical_match_not_confident");
        if (map is null || !VocalToInstrumentalMapValidator.Validate(map).IsValid)
            return Failure("occurrence_map_not_valid");
        if (vocalFrames is null || playbackFrames is null ||
            !string.Equals(vocalAlignment.RecordingId, vocalFrames.RecordingId, StringComparison.Ordinal) ||
            !string.Equals(vocalAlignment.AudioSha256, vocalFrames.AudioSha256, StringComparison.OrdinalIgnoreCase) ||
            Math.Abs(vocalAlignment.DurationSeconds - map.VocalRecording.DurationSeconds) > 0.05)
            return Failure("vocal_recording_provenance_mismatch");

        var association = VocalToInstrumentalOccurrenceAssociator.Associate(
            match, map, vocalFrames, playbackFrames);
        if (!association.IsAssociated)
            return Failure("occurrence_association_" + association.ReasonCode);

        var pairs = BuildTimePairs(match.Path, vocalFrames.Frames, playbackFrames.Frames);
        if (pairs.Count < 2) return Failure("matched_path_has_insufficient_time_pairs");

        var mapped = new List<MappedWordOnset>(vocalAlignment.Words.Count);
        var previousPlaybackOnset = double.NegativeInfinity;
        foreach (var word in vocalAlignment.Words)
        {
            if (!TryInterpolate(pairs, word.StartSeconds, out var playbackOnset))
                return Failure("word_onset_outside_matched_vocal_path");
            if (!double.IsFinite(playbackOnset) || playbackOnset < previousPlaybackOnset ||
                playbackOnset < 0 || playbackOnset >= map.PlaybackRecording.DurationSeconds)
                return Failure("mapped_playback_onset_invalid_or_regressive");

            var covered = map.Segments.Any(segment =>
                segment.IsMapped &&
                string.Equals(segment.SectionId, association.SectionId, StringComparison.Ordinal) &&
                string.Equals(segment.OccurrenceId, association.OccurrenceId, StringComparison.Ordinal) &&
                string.Equals(segment.Layer, association.Layer, StringComparison.Ordinal) &&
                word.StartSeconds >= segment.VocalStartSeconds &&
                word.StartSeconds < segment.VocalEndSeconds &&
                playbackOnset >= segment.PlaybackStartSeconds &&
                playbackOnset < segment.PlaybackEndSeconds);
            if (!covered) return Failure("word_onset_outside_validated_occurrence");

            mapped.Add(new MappedWordOnset(
                word.Token, playbackOnset, word.LexicalConfidence, word.AcousticConfidence));
            previousPlaybackOnset = playbackOnset;
        }

        return new Result(true, "playback_onsets_candidate_shadow_only",
            vocalFrames.RecordingId, playbackFrames.RecordingId,
            association.SectionId, association.OccurrenceId, association.Layer,
            association.EvidenceSetId, true, false, mapped);
    }

    private static IReadOnlyList<TimePair> BuildTimePairs(
        IReadOnlyList<ArrangementSubsequenceMatcher.PathPoint> path,
        IReadOnlyList<ArrangementSubsequenceMatcher.ChromaFrame> vocal,
        IReadOnlyList<ArrangementSubsequenceMatcher.ChromaFrame> playback)
    {
        return path
            .GroupBy(point => point.ReferenceIndex)
            .OrderBy(group => group.Key)
            .Select(group => new TimePair(
                vocal[group.Key].TimeSeconds,
                group.Select(point => playback[point.PlaybackIndex].TimeSeconds)
                    .OrderBy(time => time)
                    .ElementAt(group.Count() / 2)))
            .ToArray();
    }

    private static bool TryInterpolate(
        IReadOnlyList<TimePair> pairs,
        double vocalSeconds,
        out double playbackSeconds)
    {
        playbackSeconds = 0;
        if (pairs.Count < 2 || !double.IsFinite(vocalSeconds) ||
            vocalSeconds < pairs[0].VocalSeconds ||
            vocalSeconds > pairs[^1].VocalSeconds)
            return false;

        for (var index = 0; index < pairs.Count - 1; index++)
        {
            var left = pairs[index];
            var right = pairs[index + 1];
            if (vocalSeconds < left.VocalSeconds || vocalSeconds > right.VocalSeconds)
                continue;
            var span = right.VocalSeconds - left.VocalSeconds;
            if (span <= 0) return false;
            var ratio = (vocalSeconds - left.VocalSeconds) / span;
            playbackSeconds = left.PlaybackSeconds +
                ratio * (right.PlaybackSeconds - left.PlaybackSeconds);
            return true;
        }
        return false;
    }

    private static Result Failure(string reason) =>
        new(false, reason, "", "", "", "", "", "", true, false,
            Array.Empty<MappedWordOnset>());
}
