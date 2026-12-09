using Lyravoxen.Services;

public static class RemoteAiSyncStatusContractTests
{
    public static void Run()
    {
        var waiting = RemoteAiSyncStatusSnapshot.NotStarted("session-1", "revision-1");
        if (!RemoteAiSyncStatusContract.IsValid(waiting) || waiting.CanProject)
            throw new Exception("Controle remoto deve iniciar sem projetar nem inventar progresso.");
        var partial = new RemoteAiSyncStatusSnapshot("s", "r", "alignment", 40, 52,
            "in_progress", false);
        if (!RemoteAiSyncStatusContract.IsValid(partial))
            throw new Exception("Snapshot parcial válido deve ser exibível sem liberar projeção.");
        var ready = new RemoteAiSyncStatusSnapshot("s", "r", "ready", 100, 100,
            "validated", true);
        if (!RemoteAiSyncStatusContract.IsValid(ready))
            throw new Exception("Somente estado Ready completo pode liberar projeção.");
        var premature = ready with { OverallProgress = 99 };
        if (RemoteAiSyncStatusContract.IsValid(premature))
            throw new Exception("Ready com menos de 100% deve ser rejeitado.");
        var falseSuccess = partial with { OverallProgress = 100 };
        if (RemoteAiSyncStatusContract.IsValid(falseSuccess))
            throw new Exception("100% fora do estado Ready deve ser rejeitado.");
        var lyricsReady = partial with
        {
            Stage = "awaiting_validation",
            StageProgress = 0,
            OverallProgress = 0,
            StatusCode = "lyrics_ready_requires_validated_sync_profile",
            CanProject = false
        };
        if (!RemoteAiSyncStatusContract.IsValid(lyricsReady) || lyricsReady.CanProject)
            throw new Exception("Lyrics Ready não equivale a sincronização validada e não pode liberar projeção.");
        var nonProjectingStages = new[]
        {
            "queued", "identifying", "looking_up_profile", "finding_lyrics",
            "aligning", "saving", "awaiting_validation", "needs_review", "failed", "cancelled"
        };
        foreach (var stage in nonProjectingStages)
        {
            var snapshot = partial with
            {
                Stage = stage,
                StageProgress = 0,
                OverallProgress = 0,
                StatusCode = "test_" + stage,
                CanProject = false
            };
            if (!RemoteAiSyncStatusContract.IsValid(snapshot) || snapshot.CanProject)
                throw new Exception("Transição " + stage + " deve ser exibida sem liberar projeção.");
        }
        var invalidReady = ready with { CanProject = false };
        if (RemoteAiSyncStatusContract.IsValid(invalidReady))
            throw new Exception("Ready sem autorização explícita de projeção deve ser rejeitado.");
        var unsafeReview = partial with { Stage = "needs_review", CanProject = true };
        if (RemoteAiSyncStatusContract.IsValid(unsafeReview))
            throw new Exception("NeedsReview nunca pode liberar projeção.");
        Console.WriteLine("OK: contrato remoto espelha progresso real e bloqueia projeção prematura");
    }
}
