namespace Lyravoxen.Services;

/// <summary>
/// Projects an incremental sync session into a review-only candidate snapshot.
/// This adapter never grants projection permission.
/// </summary>
public static class AiSyncCandidateStatusAdapter
{
    public sealed record Snapshot(
        string SessionId,
        string PlaybackId,
        int Revision,
        string Stage,
        double? OverallProgress,
        bool IsCandidateForReview,
        bool CanProject,
        string StatusCode);

    public static bool TryCreate(
        AiSyncIncrementalSessionContract.Session? session,
        string? expectedSessionId,
        string? expectedPlaybackId,
        int expectedRevision,
        out Snapshot snapshot)
    {
        snapshot = new Snapshot("", "", 0, "unavailable", null, false, false,
            "session_unavailable");

        if (!AiSyncIncrementalSessionContract.Validate(session).IsValid ||
            string.IsNullOrWhiteSpace(expectedSessionId) ||
            string.IsNullOrWhiteSpace(expectedPlaybackId) ||
            expectedRevision < 1 ||
            !string.Equals(session!.SessionId, expectedSessionId, StringComparison.Ordinal) ||
            !string.Equals(session.PlaybackId, expectedPlaybackId, StringComparison.Ordinal) ||
            session.Revision != expectedRevision)
            return false;

        var progress = AiSyncIncrementalSessionContract.ProgressPercent(session);
        var (stage, code, candidate) = session.CurrentState switch
        {
            AiSyncIncrementalSessionContract.State.Queued =>
                ("queued", "incremental_sync_queued", false),
            AiSyncIncrementalSessionContract.State.ExtractingAudio =>
                ("extracting_audio", "incremental_sync_extracting_audio", false),
            AiSyncIncrementalSessionContract.State.AligningVocal =>
                ("aligning_vocal", "incremental_sync_aligning_vocal", false),
            AiSyncIncrementalSessionContract.State.MappingPlayback =>
                ("mapping_playback", "incremental_sync_mapping_playback", false),
            AiSyncIncrementalSessionContract.State.Ready =>
                ("candidate_review", "candidate_requires_human_review", true),
            AiSyncIncrementalSessionContract.State.Abstained =>
                ("abstained", "incremental_sync_abstained", false),
            AiSyncIncrementalSessionContract.State.Cancelled =>
                ("cancelled", "incremental_sync_cancelled", false),
            AiSyncIncrementalSessionContract.State.Failed =>
                ("failed", "incremental_sync_failed", false),
            _ => ("unavailable", "incremental_sync_state_unknown", false)
        };

        snapshot = new Snapshot(
            session.SessionId,
            session.PlaybackId,
            session.Revision,
            stage,
            progress,
            candidate,
            false,
            code);
        return true;
    }
}
