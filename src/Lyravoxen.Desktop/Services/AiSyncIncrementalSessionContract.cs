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

    public sealed record Session(
        string SessionId,
        string PlaybackId,
        int Revision,
        State CurrentState,
        long CompletedWorkUnits,
        long TotalWorkUnits);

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

    public static double? ProgressPercent(Session? session)
    {
        if (!Validate(session).IsValid || session!.TotalWorkUnits == 0) return null;
        return Math.Clamp(session.CompletedWorkUnits * 100d / session.TotalWorkUnits, 0d, 100d);
    }

    public static bool CanStartPlayback(Session? session) =>
        Validate(session).IsValid &&
        session!.CurrentState is State.AligningVocal or State.MappingPlayback or State.Ready;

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

    private static Validation Invalid(string reason) => new(false, reason);
}
