namespace Lyravoxen.Services;

public sealed record RemoteAiSyncStatusSnapshot(
    string SessionId,
    string Revision,
    string Stage,
    double StageProgress,
    double OverallProgress,
    string StatusCode,
    bool CanProject)
{
    public static RemoteAiSyncStatusSnapshot NotStarted(string sessionId = "", string revision = "") =>
        new(sessionId, revision, "not_started", 0, 0, "awaiting_desktop_sync_engine", false);
}

public static class RemoteAiSyncStatusContract
{
    public static bool IsValid(RemoteAiSyncStatusSnapshot? snapshot)
    {
        if (snapshot is null ||
            string.IsNullOrWhiteSpace(snapshot.Stage) ||
            string.IsNullOrWhiteSpace(snapshot.StatusCode) ||
            !double.IsFinite(snapshot.StageProgress) ||
            !double.IsFinite(snapshot.OverallProgress) ||
            snapshot.StageProgress is < 0 or > 100 ||
            snapshot.OverallProgress is < 0 or > 100)
            return false;

        if (snapshot.Stage == "ready")
            return snapshot.OverallProgress == 100 && snapshot.StageProgress == 100 && snapshot.CanProject;
        if (snapshot.CanProject || snapshot.OverallProgress >= 100)
            return false;
        if (snapshot.Stage is "needs_review" or "failed" or "cancelled")
            return !snapshot.CanProject;
        return true;
    }
}
