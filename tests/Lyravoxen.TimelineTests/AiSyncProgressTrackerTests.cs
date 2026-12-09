using Lyravoxen.Services;

public static class AiSyncProgressTrackerTests
{
    public static void Run()
    {
        var tracker = new AiSyncProgressTracker();
        var identity = tracker.Update("job-1", "rev-1", AiSyncProgressStage.Identity, 1);
        if (identity.OverallProgress >= 1 || identity.CanProject)
            throw new Exception("100% e projeção não podem ocorrer após identidade apenas.");
        var lyrics = tracker.Update("job-1", "rev-1", AiSyncProgressStage.Lyrics, 1);
        var vocal = tracker.Update("job-1", "rev-1", AiSyncProgressStage.VocalReference, 1);
        var align = tracker.Update("job-1", "rev-1", AiSyncProgressStage.Alignment, 1);
        var acoustic = tracker.Update("job-1", "rev-1", AiSyncProgressStage.AcousticValidation, 1);
        var queue = tracker.Update("job-1", "rev-1", AiSyncProgressStage.ProjectionQueue, 1);
        if (queue.OverallProgress >= 1 || queue.CanProject)
            throw new Exception("100% somente no estado terminal Ready.");
        var ready = tracker.Update("job-1", "rev-1", AiSyncProgressStage.Ready, 1, "validated_ready");
        if (ready.OverallProgress != 1 || !ready.CanProject || !ready.IsTerminal)
            throw new Exception("Ready deve liberar 100% e handoff controlado.");
        var restarted = tracker.Update("job-1", "rev-2", AiSyncProgressStage.Identity, .1);
        if (restarted.Revision != "rev-2" || restarted.OverallProgress >= ready.OverallProgress)
            throw new Exception("Nova revisão deve reiniciar o progresso da sessão.");
        var failed = tracker.Update("job-2", "rev-1", AiSyncProgressStage.Failed, 0, "low_confidence");
        if (failed.OverallProgress != 0 || failed.CanProject)
            throw new Exception("Falha/baixa confiança não pode ser apresentada como conclusão.");
        var blocked = false;
        try { tracker.Update("job-3", "rev-1", AiSyncProgressStage.Lyrics, 1); }
        catch (InvalidOperationException) { blocked = true; }
        if (!blocked) throw new Exception("Fluxo deve começar pela identificação.");
        blocked = false;
        try { tracker.Update("job-4", "rev-1", AiSyncProgressStage.Ready, 1); }
        catch (InvalidOperationException) { blocked = true; }
        if (!blocked) throw new Exception("Ready antecipado deve ser bloqueado.");
        Console.WriteLine("OK: progresso ponderado incremental, revisão, abstinência e liberação somente após validação");
    }
}
