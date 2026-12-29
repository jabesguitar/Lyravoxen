using System.IO;

namespace Lyravoxen.Services;

public sealed record VocalPlaybackIncrementalSessionResult(
    AiSyncIncrementalSessionContract.Session Session,
    bool IsComparable,
    bool NeedsReview,
    PlaybackReferenceMapResult? Map,
    IReadOnlyList<PlaybackReferenceSegmentDiagnostic> Segments,
    string ReasonCode,
    string VocalSequenceProvenanceId,
    string PlaybackSequenceProvenanceId)
{
    public double? ProgressPercent => AiSyncIncrementalSessionContract.ProgressPercent(Session);
    public AcousticAnchorCandidateProductionResult? CandidateEvidence { get; init; }

    /// <summary>
    /// This orchestrator emits unsigned diagnostic candidates only. Promotion requires a
    /// separate signed-evidence trust path and is never authorized by this result.
    /// </summary>
    public bool CanPromoteToTimeline => false;
}

/// <summary>
/// Runs the bounded vocal-reference to instrumental-playback candidate path under the
/// incremental session contract. It never creates cues, changes the live timeline, or projects.
/// </summary>
public sealed class VocalPlaybackIncrementalSessionOrchestrator
{
    private readonly Func<string, CancellationToken, Task<IReadOnlyList<TemporalChromaFrame>>> _extractFrames;

    public VocalPlaybackIncrementalSessionOrchestrator(
        Func<string, CancellationToken, Task<IReadOnlyList<TemporalChromaFrame>>> extractFrames)
    {
        ArgumentNullException.ThrowIfNull(extractFrames);
        _extractFrames = extractFrames;
    }

    public async Task<VocalPlaybackIncrementalSessionResult> AlignAsync(
        AiSyncIncrementalSessionContract.Session session,
        int resultRevision,
        string playbackId,
        string trackIdentity,
        string lyricRevisionId,
        string cancellationGenerationId,
        string vocalSourceId,
        string playbackSourceId,
        string vocalAudioPath,
        string playbackAudioPath,
        IReadOnlyList<VocalReferenceSegment> segments,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(segments);
        var validation = AiSyncIncrementalSessionContract.ValidateBoundSession(session);
        if (!validation.IsValid)
            return Invalid(session, validation.ReasonCode);
        var binding = session.Binding!;
        if (session.CurrentState != AiSyncIncrementalSessionContract.State.Queued ||
            !string.Equals(session.PlaybackId, playbackId, StringComparison.Ordinal) ||
            !string.Equals(binding.TrackIdentity, trackIdentity, StringComparison.Ordinal) ||
            !string.Equals(binding.LyricRevisionId, lyricRevisionId, StringComparison.Ordinal) ||
            !string.Equals(binding.CancellationGenerationId, cancellationGenerationId, StringComparison.Ordinal) ||
            !string.Equals(binding.VocalSourceId, vocalSourceId, StringComparison.Ordinal) ||
            !string.Equals(binding.PlaybackSourceId, playbackSourceId, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(vocalAudioPath) || string.IsNullOrWhiteSpace(playbackAudioPath))
            return Invalid(session, "session_binding_or_source_mismatch");
        // Reject impossible segment batches before hashing or decoding either audio file.
        if (segments.Count is < 2 or > PlaybackReferenceAlignmentService.MaxReferenceSegments)
            return Invalid(session, "reference_segment_count_out_of_range");

        var current = session;
        var vocalProvenance = "";
        var playbackProvenance = "";
        if (!AiSyncIncrementalSessionContract.TryTransition(current, current.Revision,
                AiSyncIncrementalSessionContract.State.ExtractingAudio, out current) ||
            !AiSyncIncrementalSessionContract.TryUpdateProgress(current, current.Revision, 0, 4, out current))
            return Invalid(session, "session_transition_to_extracting_failed");

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!File.Exists(vocalAudioPath) || !File.Exists(playbackAudioPath))
                return Abstain(current, "audio_source_missing", vocalProvenance, playbackProvenance);
            var vocalAudioSha256Before = ComputeAudioFileSha256(vocalAudioPath, cancellationToken);
            var playbackAudioSha256Before = ComputeAudioFileSha256(playbackAudioPath, cancellationToken);
            if (!string.Equals(vocalAudioSha256Before, binding.VocalAudioSha256, StringComparison.OrdinalIgnoreCase))
                return Abstain(current, "vocal_audio_identity_mismatch", vocalProvenance, playbackProvenance);
            if (!string.Equals(playbackAudioSha256Before, binding.PlaybackAudioSha256, StringComparison.OrdinalIgnoreCase))
                return Abstain(current, "playback_audio_identity_mismatch", vocalProvenance, playbackProvenance);
            var vocalPcmReason = AcousticAnchorCandidateProducer.ValidateWavPcm(vocalAudioPath, cancellationToken);
            if (vocalPcmReason is not null)
                return Abstain(current, "source_audio_" + vocalPcmReason, vocalProvenance, playbackProvenance);
            var playbackPcmReason = AcousticAnchorCandidateProducer.ValidateWavPcm(playbackAudioPath, cancellationToken);
            if (playbackPcmReason is not null)
                return Abstain(current, "target_audio_" + playbackPcmReason, vocalProvenance, playbackProvenance);
            var vocalFrames = await _extractFrames(vocalAudioPath, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (vocalFrames.Count > TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames)
                return Abstain(current, "vocal_sequence_frame_limit_exceeded", vocalProvenance, playbackProvenance);
            vocalProvenance = ComputeSequenceProvenance(vocalFrames, cancellationToken);
            if (!string.Equals(vocalProvenance, binding.VocalSequenceProvenanceId, StringComparison.Ordinal))
                return Abstain(current, "vocal_sequence_provenance_mismatch", vocalProvenance, playbackProvenance);
            if (!AiSyncIncrementalSessionContract.TryUpdateProgress(current, current.Revision, 1, 4, out current))
                return Failed(current, "vocal_extraction_progress_rejected", vocalProvenance, playbackProvenance);

            var playbackFrames = await _extractFrames(playbackAudioPath, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (playbackFrames.Count > TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames)
                return Abstain(current, "sequence_frame_limit_exceeded", vocalProvenance, playbackProvenance);
            playbackProvenance = ComputeSequenceProvenance(playbackFrames, cancellationToken);
            if (!string.Equals(playbackProvenance, binding.PlaybackSequenceProvenanceId, StringComparison.Ordinal))
                return Abstain(current, "playback_sequence_provenance_mismatch", vocalProvenance, playbackProvenance);
            if (!AiSyncIncrementalSessionContract.TryUpdateProgress(current, current.Revision, 2, 4, out current) ||
                !AiSyncIncrementalSessionContract.TryTransition(current, current.Revision,
                    AiSyncIncrementalSessionContract.State.AligningVocal, out current))
                return Failed(current, "playback_extraction_progress_rejected", vocalProvenance, playbackProvenance);

            cancellationToken.ThrowIfCancellationRequested();
            var vocalAudioSha256After = ComputeAudioFileSha256(vocalAudioPath, cancellationToken);
            var playbackAudioSha256After = ComputeAudioFileSha256(playbackAudioPath, cancellationToken);
            if (!string.Equals(vocalAudioSha256Before, vocalAudioSha256After, StringComparison.Ordinal) ||
                !string.Equals(playbackAudioSha256Before, playbackAudioSha256After, StringComparison.Ordinal))
                return Abstain(current, "audio_file_changed_during_extraction", vocalProvenance, playbackProvenance);

            var evidence = AcousticAnchorCandidateProducer.ProduceFromFrames(
                session.SessionId, vocalAudioSha256Before, playbackAudioSha256Before,
                vocalFrames, playbackFrames, segments, cancellationToken: cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (!AiSyncIncrementalSessionContract.TryUpdateProgress(current, current.Revision, 3, 4, out current))
                return Failed(current, "alignment_progress_rejected", vocalProvenance, playbackProvenance);
            if (!evidence.IsComparable || !evidence.NeedsReview ||
                evidence.Candidates.Count < 4 ||
                evidence.Segments.Count != segments.Count ||
                evidence.Segments.Any(item => !item.IsComparable))
                return Abstain(current, string.IsNullOrWhiteSpace(evidence.ReasonCode)
                    ? "segment_alignment_abstained" : evidence.ReasonCode, vocalProvenance, playbackProvenance,
                    evidence.Segments);

            if (!AiSyncIncrementalSessionContract.TryTransition(current, current.Revision,
                    AiSyncIncrementalSessionContract.State.MappingPlayback, out current))
                return Failed(current, "transition_to_mapping_failed", vocalProvenance, playbackProvenance,
                    evidence.Segments);

            cancellationToken.ThrowIfCancellationRequested();
            var map = PlaybackReferenceMapper.Build(evidence.Candidates.Select(candidate =>
                new PlaybackReferenceAnchor(candidate.SourceTimeSeconds, candidate.TargetTimeSeconds,
                    candidate.SectionId, candidate.OccurrenceId)).ToArray());
            var blockValidated = map.IsComparable && map.NeedsReview &&
                map.Anchors.Count >= 4 &&
                evidence.Candidates.Count == map.Anchors.Count;
            cancellationToken.ThrowIfCancellationRequested();
            var canPublish = AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
                current, resultRevision, playbackId, trackIdentity, lyricRevisionId,
                cancellationGenerationId, vocalSourceId, playbackSourceId,
                vocalProvenance, playbackProvenance, blockValidated);
            if (!canPublish)
                return Abstain(current, "candidate_binding_or_revision_stale", vocalProvenance,
                    playbackProvenance, evidence.Segments);

            cancellationToken.ThrowIfCancellationRequested();
            if (!AiSyncIncrementalSessionContract.TryUpdateProgress(current, current.Revision, 4, 4, out current) ||
                !AiSyncIncrementalSessionContract.TryTransition(current, current.Revision,
                    AiSyncIncrementalSessionContract.State.Ready, out current))
                return Failed(current, "ready_transition_rejected", vocalProvenance, playbackProvenance,
                    evidence.Segments);

            return new VocalPlaybackIncrementalSessionResult(current, true, true, map,
                evidence.Segments, "candidate_ready_requires_human_review", vocalProvenance, playbackProvenance)
            { CandidateEvidence = evidence };
        }
        catch (OperationCanceledException)
        {
            return Terminal(current, AiSyncIncrementalSessionContract.State.Cancelled,
                "session_cancelled", vocalProvenance, playbackProvenance);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
            InvalidDataException or ArgumentException or InvalidOperationException)
        {
            return Terminal(current, AiSyncIncrementalSessionContract.State.Failed,
                "session_failed_" + ex.GetType().Name, vocalProvenance, playbackProvenance);
        }
    }

    private static string ComputeAudioFileSha256(string path, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            1024 * 1024, FileOptions.SequentialScan);
        using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(
            System.Security.Cryptography.HashAlgorithmName.SHA256);
        var buffer = new byte[1024 * 1024];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            hash.AppendData(buffer, 0, read);
        }
        cancellationToken.ThrowIfCancellationRequested();
        return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    }

    public static string ComputeSequenceProvenance(
        IReadOnlyList<TemporalChromaFrame> frames, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(frames);
        if (frames.Count < 1)
            throw new ArgumentException("Temporal sequence is empty.", nameof(frames));
        var canonical = new FrameProvenance[frames.Count];
        var previousStart = double.NegativeInfinity;
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = frames[i];
            if (frame is null || !double.IsFinite(frame.StartSeconds) ||
                !double.IsFinite(frame.EndSeconds) || frame.StartSeconds < 0 ||
                frame.EndSeconds <= frame.StartSeconds || frame.StartSeconds <= previousStart ||
                frame.Values is null || frame.Values.Count != 12 ||
                frame.Values.Any(value => !double.IsFinite(value) || value < 0))
                throw new ArgumentException("Temporal chroma frame identity is invalid.", nameof(frames));
            canonical[i] = new FrameProvenance(frame.StartSeconds, frame.EndSeconds, frame.Values.ToArray());
            previousStart = frame.StartSeconds;
        }
        cancellationToken.ThrowIfCancellationRequested();
        var bytes = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(canonical);
        cancellationToken.ThrowIfCancellationRequested();
        var hash = System.Security.Cryptography.SHA256.HashData(bytes);
        cancellationToken.ThrowIfCancellationRequested();
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static VocalPlaybackIncrementalSessionResult Invalid(
        AiSyncIncrementalSessionContract.Session session, string reason) =>
        new(session, false, true, null, Array.Empty<PlaybackReferenceSegmentDiagnostic>(),
            reason, "", "");

    private static VocalPlaybackIncrementalSessionResult Abstain(
        AiSyncIncrementalSessionContract.Session session, string reason, string vocal, string playback,
        IReadOnlyList<PlaybackReferenceSegmentDiagnostic>? diagnostics = null) =>
        Terminal(session, AiSyncIncrementalSessionContract.State.Abstained, reason, vocal, playback, diagnostics);

    private static VocalPlaybackIncrementalSessionResult Failed(
        AiSyncIncrementalSessionContract.Session session, string reason, string vocal, string playback,
        IReadOnlyList<PlaybackReferenceSegmentDiagnostic>? diagnostics = null) =>
        Terminal(session, AiSyncIncrementalSessionContract.State.Failed, reason, vocal, playback, diagnostics);

    private static VocalPlaybackIncrementalSessionResult Terminal(
        AiSyncIncrementalSessionContract.Session session,
        AiSyncIncrementalSessionContract.State state,
        string reason,
        string vocal,
        string playback,
        IReadOnlyList<PlaybackReferenceSegmentDiagnostic>? diagnostics = null)
    {
        if (session.CurrentState != state &&
            AiSyncIncrementalSessionContract.TryTransition(session, session.Revision, state, out var updated))
            session = updated;
        return new VocalPlaybackIncrementalSessionResult(session, false, true, null,
            diagnostics ?? Array.Empty<PlaybackReferenceSegmentDiagnostic>(), reason, vocal, playback);
    }

    private sealed record FrameProvenance(double StartSeconds, double EndSeconds, double[] Values);
}
