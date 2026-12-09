namespace Lyravoxen.Services;

public enum AiSyncProgressStage
{
    Identity = 0, Lyrics = 1, VocalReference = 2, Alignment = 3,
    AcousticValidation = 4, ProjectionQueue = 5, Ready = 6,
    NeedsReview = 7, Failed = 8, Cancelled = 9
}

public sealed record AiSyncProgressSnapshot(
    string JobId, string Revision, AiSyncProgressStage Stage,
    double StageProgress, double OverallProgress, bool IsTerminal,
    bool CanProject, string StatusCode);

/// <summary>Weighted progress contract. Completion is 100% only after every evidence gate and queue handoff.</summary>
public sealed class AiSyncProgressTracker
{
    private static readonly double[] Weights = { .12, .13, .15, .22, .22, .16 };
    private readonly object _gate = new();
    private readonly Dictionary<string, AiSyncProgressSnapshot> _jobs = new(StringComparer.Ordinal);

    public AiSyncProgressSnapshot Update(
        string jobId, string revision, AiSyncProgressStage stage,
        double stageProgress, string statusCode = "in_progress")
    {
        if (string.IsNullOrWhiteSpace(jobId) || string.IsNullOrWhiteSpace(revision))
            throw new ArgumentException("Job identity and revision are required.");
        if (!double.IsFinite(stageProgress) || stageProgress is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(stageProgress));

        lock (_gate)
        {
            var key = jobId.Trim();
            if (_jobs.TryGetValue(key, out var previous) &&
                !string.Equals(previous.Revision, revision, StringComparison.Ordinal))
                _jobs.Remove(key);

            _jobs.TryGetValue(key, out previous);
            if (stage is AiSyncProgressStage.Ready or AiSyncProgressStage.NeedsReview or
                AiSyncProgressStage.Failed or AiSyncProgressStage.Cancelled)
            {
                if (stage == AiSyncProgressStage.Ready)
                {
                    var complete = previous is not null &&
                        previous.OverallProgress >= 0.999999 &&
                        previous.Stage == AiSyncProgressStage.ProjectionQueue &&
                        previous.StageProgress >= 1;
                    if (!complete)
                        throw new InvalidOperationException("Ready requires all evidence stages and projection queue completed.");
                    var ready = new AiSyncProgressSnapshot(key, revision, stage, 1, 1, true, true, statusCode);
                    _jobs[key] = ready;
                    return ready;
                }
                var terminal = new AiSyncProgressSnapshot(key, revision, stage, stageProgress,
                    previous?.OverallProgress ?? 0, true, false, statusCode);
                _jobs[key] = terminal;
                return terminal;
            }

            if ((int)stage > 5)
                throw new ArgumentOutOfRangeException(nameof(stage));
            if (previous is not null)
            {
                if (previous.IsTerminal) throw new InvalidOperationException("Terminal jobs cannot be updated.");
                if ((int)stage < (int)previous.Stage)
                    throw new InvalidOperationException("Progress stage cannot move backwards.");
                if (stage == previous.Stage && stageProgress < previous.StageProgress)
                    throw new InvalidOperationException("Stage progress cannot move backwards.");
                if (stage > previous.Stage && previous.StageProgress < 1)
                    throw new InvalidOperationException("Previous evidence stage must complete before advancing.");
            }
            else if (stage != AiSyncProgressStage.Identity)
                throw new InvalidOperationException("A job must begin with identity validation.");

            var overall = 0d;
            for (var i = 0; i < (int)stage; i++) overall += Weights[i];
            overall += Weights[(int)stage] * stageProgress;
            overall = Math.Clamp(overall, 0, .999999);
            var snapshot = new AiSyncProgressSnapshot(key, revision, stage, stageProgress,
                overall, false, false, statusCode);
            _jobs[key] = snapshot;
            return snapshot;
        }
    }

    public AiSyncProgressSnapshot? Get(string jobId)
    {
        lock (_gate) return _jobs.TryGetValue(jobId, out var snapshot) ? snapshot : null;
    }
}
