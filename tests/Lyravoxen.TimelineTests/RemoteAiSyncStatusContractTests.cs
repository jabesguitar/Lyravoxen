using Lyravoxen.Services;

public static class RemoteAiSyncStatusContractTests
{
    public static void Run()
    {
        var legacyJson = """{"SessionId":"legacy-session","Revision":"legacy-revision","Stage":"alignment","StageProgress":40,"OverallProgress":52,"StatusCode":"in_progress","CanProject":false}""";
        var legacyRoundTrip = System.Text.Json.JsonSerializer.Deserialize<RemoteAiSyncStatusSnapshot>(legacyJson);
        if (!RemoteAiSyncStatusContract.IsValid(legacyRoundTrip) ||
            legacyRoundTrip!.IsCandidateForReview || legacyRoundTrip.PlaybackId is not null)
            throw new Exception("JSON remoto legado sem os campos aditivos deve continuar válido.");

        var candidate = new RemoteAiSyncStatusSnapshot(
            "session-candidate", "revision-7", "candidate_review", 100, 100,
            "candidate_requires_human_review", false)
        {
            IsCandidateForReview = true,
            PlaybackId = "playback-exact-7"
        };
        if (!RemoteAiSyncStatusContract.IsValid(candidate) || candidate.CanProject)
            throw new Exception("Candidato completo deve ser exibido para revisão sem liberar projeção.");
        var candidateJson = System.Text.Json.JsonSerializer.Serialize(candidate);
        var candidateRoundTrip = System.Text.Json.JsonSerializer.Deserialize<RemoteAiSyncStatusSnapshot>(candidateJson);
        if (!RemoteAiSyncStatusContract.IsValid(candidateRoundTrip) ||
            !candidateRoundTrip!.IsCandidateForReview || candidateRoundTrip.PlaybackId != "playback-exact-7")
            throw new Exception("Metadados opcionais de candidato devem sobreviver à serialização JSON.");
        if (RemoteAiSyncStatusContract.IsValid(candidate with { IsCandidateForReview = false }) ||
            RemoteAiSyncStatusContract.IsValid(candidate with { CanProject = true }) ||
            RemoteAiSyncStatusContract.IsValid(candidate with { OverallProgress = 99 }) ||
            RemoteAiSyncStatusContract.IsValid(candidate with { PlaybackId = null }) ||
            RemoteAiSyncStatusContract.IsValid(candidate with { StatusCode = "validated" }))
            throw new Exception("Contrato deve rejeitar candidato não marcado, projetável, incompleto ou sem identidade/status exatos.");

        var waiting = RemoteAiSyncStatusSnapshot.NotStarted("session-1", "revision-1");
        if (!RemoteAiSyncStatusContract.IsValid(waiting) || waiting.CanProject)
            throw new Exception("Controle remoto deve iniciar sem projetar nem inventar progresso.");
        var informational = waiting with { PreparationSummary = "Ao Vivo: Preparação disponível" };
        var informationalJson = System.Text.Json.JsonSerializer.Serialize(informational);
        var informationalRead = System.Text.Json.JsonSerializer.Deserialize<RemoteAiSyncStatusSnapshot>(informationalJson);
        if (!RemoteAiSyncStatusContract.IsValid(informationalRead) ||
            informationalRead!.CanProject || informationalRead.PreparationSummary != informational.PreparationSummary)
            throw new Exception("Estado informativo de preparação deve preservar bloqueio de projeção e sobreviver ao JSON.");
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
