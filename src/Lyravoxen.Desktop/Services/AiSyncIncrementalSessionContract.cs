namespace Lyravoxen.Services;

/// <summary>
/// Versioned state contract for incremental AI synchronization preparation.
/// Progress is measured from completed work units; only validated current-revision blocks publish.
/// </summary>
public static class AiSyncIncrementalSessionContract
{
    public enum State
    {
        Queued,
        ExtractingAudio,
        AligningVocal,
        MappingPlayback,
        Ready,
        Abstained,
        Cancelled,
        Failed
    }

    /// <summary>
    /// Correlation identifiers for one independently sourced vocal/playback candidate pair.
    /// CancellationGenerationId identifies the runtime cancellation generation; the actual
    /// CancellationToken remains an in-process runtime value and is never persisted here.
    /// </summary>
    public sealed record SourceBinding(
        string VocalSourceId,
        string PlaybackSourceId,
        string TrackIdentity,
        string LyricRevisionId,
        string CancellationGenerationId,
        string VocalSequenceProvenanceId,
        string PlaybackSequenceProvenanceId)
    {
        // Physical file identities are bound independently from derived sequence fingerprints.
        public string? VocalAudioSha256 { get; init; }
        public string? PlaybackAudioSha256 { get; init; }
    }

    public sealed record Session(
        string SessionId,
        string PlaybackId,
        int Revision,
        State CurrentState,
        long CompletedWorkUnits,
        long TotalWorkUnits)
    {
        /// <summary>
        /// Optional for legacy v1 callers. New source-paired candidate flows must use
        /// ValidateBoundSession/CanPublishBoundCandidate before accepting a result.
        /// </summary>
        public SourceBinding? Binding { get; init; }
    }

    public sealed record Validation(bool IsValid, string ReasonCode);

    public static Validation Validate(Session? session)
    {
        if (session is null) return Invalid("session_missing");
        if (string.IsNullOrWhiteSpace(session.SessionId) ||
            string.IsNullOrWhiteSpace(session.PlaybackId) ||
            session.Revision < 1 || !Enum.IsDefined(session.CurrentState))
            return Invalid("session_identity_invalid");
        if (session.CompletedWorkUnits < 0 || session.TotalWorkUnits < 0 ||
            session.CompletedWorkUnits > session.TotalWorkUnits)
            return Invalid("session_progress_invalid");
        if (session.CurrentState == State.Ready &&
            (session.TotalWorkUnits == 0 || session.CompletedWorkUnits != session.TotalWorkUnits))
            return Invalid("ready_requires_completed_work");
        return new Validation(true, "session_valid");
    }

    /// <summary>
    /// Validates the complete source/track/lyrics/cancellation/sequence binding.
    /// Legacy sessions remain valid under Validate, but cannot pass this stricter gate.
    /// </summary>
    public static Validation ValidateBoundSession(Session? session)
    {
        var sessionValidation = Validate(session);
        if (!sessionValidation.IsValid) return sessionValidation;

        var binding = session!.Binding;
        if (binding is null) return Invalid("session_source_binding_missing");
        if (string.IsNullOrWhiteSpace(binding.VocalSourceId) ||
            string.IsNullOrWhiteSpace(binding.PlaybackSourceId) ||
            string.IsNullOrWhiteSpace(binding.TrackIdentity) ||
            string.IsNullOrWhiteSpace(binding.LyricRevisionId) ||
            string.IsNullOrWhiteSpace(binding.CancellationGenerationId) ||
            string.IsNullOrWhiteSpace(binding.VocalSequenceProvenanceId) ||
            string.IsNullOrWhiteSpace(binding.PlaybackSequenceProvenanceId) ||
            !IsSha256(binding.VocalAudioSha256) ||
            !IsSha256(binding.PlaybackAudioSha256))
            return Invalid("session_source_binding_incomplete");
        if (string.Equals(binding.VocalSourceId, binding.PlaybackSourceId, StringComparison.Ordinal))
            return Invalid("session_sources_not_independent");
        if (string.Equals(binding.VocalAudioSha256, binding.PlaybackAudioSha256, StringComparison.OrdinalIgnoreCase))
            return Invalid("session_audio_files_not_independent");
        if (string.Equals(binding.VocalSequenceProvenanceId,
                binding.PlaybackSequenceProvenanceId, StringComparison.Ordinal))
            return Invalid("session_sequence_provenance_not_independent");
        return new Validation(true, "session_source_binding_valid");
    }

    /// <summary>
    /// Accepts a candidate result only when every source, track, lyric revision,
    /// cancellation generation and sequence provenance matches the current session.
    /// This method never grants projection permission.
    /// </summary>
    public static bool CanPublishBoundCandidate(
        Session? session,
        int resultRevision,
        string? playbackId,
        string? trackIdentity,
        string? lyricRevisionId,
        string? cancellationGenerationId,
        string? vocalSourceId,
        string? playbackSourceId,
        string? vocalSequenceProvenanceId,
        string? playbackSequenceProvenanceId,
        bool blockValidated)
    {
        if (!ValidateBoundSession(session).IsValid || !blockValidated ||
            session!.CurrentState is not (State.MappingPlayback or State.Ready) ||
            resultRevision != session.Revision ||
            !string.Equals(session.PlaybackId, playbackId, StringComparison.Ordinal))
            return false;

        var binding = session.Binding!;
        return string.Equals(binding.TrackIdentity, trackIdentity, StringComparison.Ordinal) &&
               string.Equals(binding.LyricRevisionId, lyricRevisionId, StringComparison.Ordinal) &&
               string.Equals(binding.CancellationGenerationId, cancellationGenerationId, StringComparison.Ordinal) &&
               string.Equals(binding.VocalSourceId, vocalSourceId, StringComparison.Ordinal) &&
               string.Equals(binding.PlaybackSourceId, playbackSourceId, StringComparison.Ordinal) &&
               string.Equals(binding.VocalSequenceProvenanceId, vocalSequenceProvenanceId, StringComparison.Ordinal) &&
               string.Equals(binding.PlaybackSequenceProvenanceId, playbackSequenceProvenanceId, StringComparison.Ordinal);
    }

    public static double? ProgressPercent(Session? session)
    {
        if (!Validate(session).IsValid || session!.TotalWorkUnits == 0) return null;
        return Math.Clamp(session.CompletedWorkUnits * 100d / session.TotalWorkUnits, 0d, 100d);
    }

    public static bool CanStartPlayback(Session? session)
    {
        if (!Validate(session).IsValid) return false;
        return session!.CurrentState is State.AligningVocal or State.MappingPlayback or State.Ready ||
               (session.CurrentState == State.ExtractingAudio &&
                session.TotalWorkUnits > 0 && session.CompletedWorkUnits > 0);
    }

    public static bool CanPublishValidatedBlock(
        Session? session,
        int resultRevision,
        string? playbackId,
        bool blockValidated) =>
        Validate(session).IsValid &&
        blockValidated &&
        session!.CurrentState is State.MappingPlayback or State.Ready &&
        resultRevision == session.Revision &&
        string.Equals(session.PlaybackId, playbackId, StringComparison.Ordinal);

    public static bool TryUpdateProgress(
        Session? session,
        int expectedRevision,
        long completedWorkUnits,
        long totalWorkUnits,
        out Session updated)
    {
        updated = session ?? new Session("", "", 0, State.Failed, 0, 0);
        if (!Validate(session).IsValid || session!.Revision != expectedRevision ||
            IsTerminal(session.CurrentState) ||
            completedWorkUnits < session.CompletedWorkUnits ||
            totalWorkUnits < session.TotalWorkUnits ||
            (session.TotalWorkUnits > 0 && totalWorkUnits != session.TotalWorkUnits) ||
            completedWorkUnits < 0 || totalWorkUnits < 0 ||
            completedWorkUnits > totalWorkUnits)
            return false;
        updated = session with
        {
            CompletedWorkUnits = completedWorkUnits,
            TotalWorkUnits = totalWorkUnits
        };
        return true;
    }

    public static bool TryTransition(
        Session? session,
        int expectedRevision,
        State nextState,
        out Session updated)
    {
        updated = session ?? new Session("", "", 0, State.Failed, 0, 0);
        if (!Validate(session).IsValid || session!.Revision != expectedRevision ||
            !CanTransition(session, nextState))
            return false;
        if (nextState == State.Ready &&
            (session.TotalWorkUnits == 0 || session.CompletedWorkUnits != session.TotalWorkUnits))
            return false;
        updated = session with { CurrentState = nextState };
        return true;
    }

    private static bool CanTransition(Session session, State next)
    {
        if (IsTerminal(session.CurrentState)) return false;
        if (next is State.Abstained or State.Cancelled or State.Failed) return true;
        return (session.CurrentState, next) switch
        {
            (State.Queued, State.ExtractingAudio) => true,
            (State.ExtractingAudio, State.AligningVocal) => true,
            (State.AligningVocal, State.MappingPlayback) => true,
            (State.MappingPlayback, State.Ready) => true,
            _ => false
        };
    }

    private static bool IsTerminal(State state) =>
        state is State.Ready or State.Abstained or State.Cancelled or State.Failed;

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private static Validation Invalid(string reason) => new(false, reason);
}
