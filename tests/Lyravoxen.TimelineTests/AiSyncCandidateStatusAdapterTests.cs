using Lyravoxen.Services;

public static class AiSyncCandidateStatusAdapterTests
{
    public static void Run()
    {
        var ready = new AiSyncIncrementalSessionContract.Session(
            "session-1", "playback-1", 4,
            AiSyncIncrementalSessionContract.State.Ready, 8, 8);
        Check(AiSyncCandidateStatusAdapter.TryCreate(
            ready, "session-1", "playback-1", 4, out var candidate),
            "14G.1 aceita somente sessão Ready com identidade exata");
        Check(candidate.Stage == "candidate_review" &&
              candidate.IsCandidateForReview &&
              candidate.OverallProgress == 100 &&
              !candidate.CanProject &&
              candidate.StatusCode == "candidate_requires_human_review",
            "Ready incremental vira candidato para revisão, nunca autorização de projeção");

        var queued = ready with
        {
            CurrentState = AiSyncIncrementalSessionContract.State.Queued,
            CompletedWorkUnits = 0
        };
        Check(AiSyncCandidateStatusAdapter.TryCreate(
            queued, "session-1", "playback-1", 4, out var pending) &&
              pending.Stage == "queued" &&
              !pending.IsCandidateForReview &&
              pending.OverallProgress == 0 &&
              !pending.CanProject,
            "estado em fila é exibido sem candidato nem projeção");

        var unknownProgress = queued with { TotalWorkUnits = 0, CompletedWorkUnits = 0 };
        Check(AiSyncCandidateStatusAdapter.TryCreate(
            unknownProgress, "session-1", "playback-1", 4, out var unknown) &&
              unknown.OverallProgress is null,
            "progresso não medido permanece desconhecido, não é inventado");

        foreach (var terminal in new[]
        {
            AiSyncIncrementalSessionContract.State.Abstained,
            AiSyncIncrementalSessionContract.State.Cancelled,
            AiSyncIncrementalSessionContract.State.Failed
        })
        {
            var ended = queued with { CurrentState = terminal };
            Check(AiSyncCandidateStatusAdapter.TryCreate(
                ended, "session-1", "playback-1", 4, out var result) &&
                  !result.IsCandidateForReview && !result.CanProject,
                "estado terminal " + terminal + " não cria candidato nem projeta");
        }

        Check(!AiSyncCandidateStatusAdapter.TryCreate(
            ready, "other-session", "playback-1", 4, out _),
            "14G.1 rejeita SessionId divergente");
        Check(!AiSyncCandidateStatusAdapter.TryCreate(
            ready, "session-1", "other-playback", 4, out _),
            "14G.1 rejeita PlaybackId divergente");
        Check(!AiSyncCandidateStatusAdapter.TryCreate(
            ready, "session-1", "playback-1", 3, out _),
            "14G.1 rejeita revisão obsoleta");
        Check(!AiSyncCandidateStatusAdapter.TryCreate(
            ready with { CompletedWorkUnits = 9 }, "session-1", "playback-1", 4, out _),
            "14G.1 rejeita sessão estruturalmente inválida");

        Console.WriteLine("OK: 14G.1 status de candidato incremental isolado e sem permissão de projeção");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
