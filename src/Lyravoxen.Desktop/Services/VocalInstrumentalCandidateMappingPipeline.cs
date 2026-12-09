using System.Security.Cryptography;
using System.Text;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Composes the validated session, independent vocal/playback sources, extraction profiles,
/// occurrence map, matcher and singing alignment into one candidate-only playback onset result.
/// No cues are created and nothing is published to the scheduler or projection.
/// </summary>
public static class VocalInstrumentalCandidateMappingPipeline
{
    public sealed record Result(
        bool Success,
        string Status,
        string ReasonCode,
        string VocalRecordingId,
        string PlaybackRecordingId,
        string SectionId,
        string OccurrenceId,
        string Layer,
        string EvidenceSetId,
        bool CandidateOnly,
        bool PublishedToScheduler,
        IReadOnlyList<VocalPlaybackWordOnsetMapper.MappedWordOnset> Words)
    {
        public bool CanProject => false;
    }

    /// <summary>
    /// Creates a source-specific provenance ID. The extraction-profile fingerprint may be
    /// identical for two recordings; binding it to RecordingId and AudioSha256 keeps each
    /// sequence identity independent while proving that both used the same extraction profile.
    /// </summary>
    public static string CreateSequenceProvenanceId(
        VocalToInstrumentalOccurrenceAssociator.FrameSequence? sequence,
        ChromaExtractionProvenance? extractionProvenance)
    {
        if (sequence is null || string.IsNullOrWhiteSpace(sequence.RecordingId) ||
            !IsSha256(sequence.AudioSha256) ||
            !ChromaExtractionProvenance.Validate(extractionProvenance).IsValid)
            return string.Empty;

        var canonical = string.Join("|",
            sequence.RecordingId,
            sequence.AudioSha256.ToLowerInvariant(),
            extractionProvenance!.Fingerprint.ToLowerInvariant());
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)))
            .ToLowerInvariant();
    }

    public static Result Create(
        AiSyncIncrementalSessionContract.Session? session,
        int expectedRevision,
        string? playbackId,
        string? trackIdentity,
        string? lyricRevisionId,
        string? cancellationGenerationId,
        RecordingAudioSourceDescriptor? vocalSource,
        RecordingAudioSourceDescriptor? playbackSource,
        ChromaExtractionProvenance? vocalExtractionProvenance,
        ChromaExtractionProvenance? playbackExtractionProvenance,
        VocalToInstrumentalOccurrenceAssociator.FrameSequence? vocalFrames,
        VocalToInstrumentalOccurrenceAssociator.FrameSequence? playbackFrames,
        VocalToInstrumentalMapBundle? map,
        ArrangementSubsequenceMatcher.Result? match,
        SingingAlignmentBenchmarkContract.CandidateResult? vocalAlignment,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sessionValidation = AiSyncIncrementalSessionContract.ValidateBoundSession(session);
        if (!sessionValidation.IsValid)
            return Failure("session_" + sessionValidation.ReasonCode);

        var vocalProfileValidation = ChromaExtractionProvenance.Validate(vocalExtractionProvenance);
        if (!vocalProfileValidation.IsValid)
            return Failure("vocal_extraction_" + vocalProfileValidation.ReasonCode);
        var playbackProfileValidation = ChromaExtractionProvenance.Validate(playbackExtractionProvenance);
        if (!playbackProfileValidation.IsValid)
            return Failure("playback_extraction_" + playbackProfileValidation.ReasonCode);
        if (!string.Equals(vocalExtractionProvenance!.Fingerprint,
                playbackExtractionProvenance!.Fingerprint, StringComparison.Ordinal))
            return Failure("chroma_extraction_profile_mismatch");

        if (vocalFrames is null || playbackFrames is null)
            return Failure("frame_sequences_missing");

        var vocalSequenceProvenanceId = CreateSequenceProvenanceId(
            vocalFrames, vocalExtractionProvenance);
        var playbackSequenceProvenanceId = CreateSequenceProvenanceId(
            playbackFrames, playbackExtractionProvenance);
        if (string.IsNullOrWhiteSpace(vocalSequenceProvenanceId) ||
            string.IsNullOrWhiteSpace(playbackSequenceProvenanceId))
            return Failure("sequence_provenance_invalid");
        if (string.Equals(vocalSequenceProvenanceId, playbackSequenceProvenanceId,
                StringComparison.Ordinal))
            return Failure("sequence_provenance_not_independent");

        var evidence = VocalInstrumentalEvidenceGate.Evaluate(
            map, playbackSource, vocalFrames, playbackFrames, match, vocalSource);
        if (!evidence.IsCandidate)
            return Failure("evidence_gate_" + evidence.ReasonCode);

        cancellationToken.ThrowIfCancellationRequested();
        var mapping = VocalPlaybackWordOnsetMapper.Map(
            vocalAlignment, match, map, vocalFrames, playbackFrames);
        if (!mapping.Success)
            return Failure("word_onset_mapping_" + mapping.ReasonCode);

        cancellationToken.ThrowIfCancellationRequested();
        if (!AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
                session,
                expectedRevision,
                playbackId,
                trackIdentity,
                lyricRevisionId,
                cancellationGenerationId,
                vocalSource?.SourceId,
                playbackSource?.SourceId,
                vocalSequenceProvenanceId,
                playbackSequenceProvenanceId,
                blockValidated: true))
            return Failure("session_binding_mismatch_or_stale");

        return new Result(
            true,
            "NeedsReview",
            "vocal_instrumental_word_onsets_candidate_shadow_only",
            mapping.VocalRecordingId,
            mapping.PlaybackRecordingId,
            mapping.SectionId,
            mapping.OccurrenceId,
            mapping.Layer,
            mapping.EvidenceSetId,
            CandidateOnly: true,
            PublishedToScheduler: false,
            mapping.Words);
    }

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private static Result Failure(string reasonCode) =>
        new(false, "Abstain", reasonCode, "", "", "", "", "", "",
            CandidateOnly: true, PublishedToScheduler: false,
            Array.Empty<VocalPlaybackWordOnsetMapper.MappedWordOnset>());
}
