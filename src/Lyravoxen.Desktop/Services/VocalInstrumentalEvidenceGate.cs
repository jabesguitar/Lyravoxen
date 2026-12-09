using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Candidate-only evidence gate. Binds the independently validated playback source to
/// the playback recording provenance in the supplied map; never creates cues or projects.
/// </summary>
public static class VocalInstrumentalEvidenceGate
{
    public sealed record Result(
        bool IsCandidate,
        string Status,
        string ReasonCode,
        VocalToInstrumentalOccurrenceAssociator.Result? Association)
    {
        public bool CanProject => false;
    }

    public static Result Evaluate(
        VocalToInstrumentalMapBundle? map,
        RecordingAudioSourceDescriptor? playbackSource,
        VocalToInstrumentalOccurrenceAssociator.FrameSequence? vocalSequence,
        VocalToInstrumentalOccurrenceAssociator.FrameSequence? playbackSequence,
        ArrangementSubsequenceMatcher.Result? match,
        RecordingAudioSourceDescriptor? vocalSource = null)
    {
        var source = RecordingSourceProvenance.Validate(
            playbackSource, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
        if (!source.IsValid || !source.CanBeInstrumentalPlayback)
            return Block("playback_source_" + source.ReasonCode);

        var validation = VocalToInstrumentalMapValidator.Validate(map);
        if (!validation.IsValid || map is null)
            return Block("map_" + validation.ReasonCode);

        var sourceId = playbackSource?.SourceId;
        if (string.IsNullOrWhiteSpace(sourceId) ||
            !string.Equals(map.PlaybackRecording.Provenance, sourceId, StringComparison.Ordinal))
            return Block("playback_source_provenance_mismatch");

        var vocalSourceValidation = RecordingSourceProvenance.Validate(
            vocalSource, VocalToInstrumentalRecordingRole.VocalReference);
        if (!vocalSourceValidation.IsValid)
            return Block("vocal_source_" + vocalSourceValidation.ReasonCode);
        if (!string.Equals(map.VocalRecording.Provenance, vocalSource?.SourceId, StringComparison.Ordinal))
            return Block("vocal_source_provenance_mismatch");

        if (vocalSequence is null || playbackSequence is null)
            return Block("frame_sequences_missing");
        if (string.IsNullOrWhiteSpace(vocalSequence.RecordingId) ||
            string.IsNullOrWhiteSpace(playbackSequence.RecordingId) ||
            vocalSequence.RecordingId == playbackSequence.RecordingId)
            return Block("recording_ids_not_independent");
        if (string.IsNullOrWhiteSpace(vocalSequence.AudioSha256) ||
            string.IsNullOrWhiteSpace(playbackSequence.AudioSha256) ||
            string.Equals(vocalSequence.AudioSha256, playbackSequence.AudioSha256,
                StringComparison.OrdinalIgnoreCase))
            return Block("recording_hashes_not_independent");

        var association = VocalToInstrumentalOccurrenceAssociator.Associate(
            match, map, vocalSequence, playbackSequence);
        if (!association.IsAssociated)
            return Block("occurrence_" + association.ReasonCode, association);

        return new Result(
            true,
            "NeedsReview",
            "independent_vocal_instrumental_evidence_candidate",
            association);
    }

    private static Result Block(
        string reason,
        VocalToInstrumentalOccurrenceAssociator.Result? association = null) =>
        new(false, "Abstain", reason, association);
}
