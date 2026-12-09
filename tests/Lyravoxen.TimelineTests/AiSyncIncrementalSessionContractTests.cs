using Lyravoxen.Services;

public static class AiSyncIncrementalSessionContractTests
{
    public static void Run()
    {
        var session = new AiSyncIncrementalSessionContract.Session(
            "session-1", "playback-1", 7,
            AiSyncIncrementalSessionContract.State.Queued, 0, 0);
        Check(AiSyncIncrementalSessionContract.Validate(session).IsValid &&
              AiSyncIncrementalSessionContract.ProgressPercent(session) is null,
            "14F não inventa percentual quando o trabalho total ainda não foi medido");
        Check(!AiSyncIncrementalSessionContract.CanStartPlayback(session),
            "14F não inicia playback antes da preparação mínima");

        Check(AiSyncIncrementalSessionContract.TryTransition(
            session, 7, AiSyncIncrementalSessionContract.State.ExtractingAudio, out session),
            "14F inicia extração a partir da fila");
        Check(AiSyncIncrementalSessionContract.TryTransition(
            session, 7, AiSyncIncrementalSessionContract.State.AligningVocal, out session),
            "14F avança para alinhamento vocal");
        Check(AiSyncIncrementalSessionContract.TryTransition(
            session, 7, AiSyncIncrementalSessionContract.State.MappingPlayback, out session),
            "14F avança para mapeamento instrumental");

        Check(AiSyncIncrementalSessionContract.TryUpdateProgress(
            session, 7, 3, 10, out session) &&
              Math.Abs(AiSyncIncrementalSessionContract.ProgressPercent(session)!.Value - 30) < 1e-9,
            "14F calcula progresso a partir de unidades concluídas");
        Check(AiSyncIncrementalSessionContract.CanStartPlayback(session),
            "14F permite iniciar playback antes de toda a sincronização terminar");
        Check(AiSyncIncrementalSessionContract.CanPublishValidatedBlock(session, 7, "playback-1", true),
            "14F permite publicar bloco já validado durante o processamento incremental");
        Check(!AiSyncIncrementalSessionContract.TryUpdateProgress(
            session, 6, 4, 10, out _) &&
              !AiSyncIncrementalSessionContract.TryTransition(
                  session, 6, AiSyncIncrementalSessionContract.State.Cancelled, out _),
            "14F rejeita atualizações e transições de uma revisão obsoleta");
        Check(!AiSyncIncrementalSessionContract.CanPublishValidatedBlock(session, 6, "playback-1", true) &&
              !AiSyncIncrementalSessionContract.CanPublishValidatedBlock(session, 7, "other-playback", true) &&
              !AiSyncIncrementalSessionContract.CanPublishValidatedBlock(session, 7, "playback-1", false),
            "14F rejeita resultado obsoleto, faixa diferente ou bloco não validado");
        Check(!AiSyncIncrementalSessionContract.TryUpdateProgress(
            session, 7, 2, 10, out _),
            "14F rejeita regressão de progresso");
        Check(!AiSyncIncrementalSessionContract.TryUpdateProgress(
            session, 7, 4, 12, out _),
            "14F mantém estável o denominador após medir o total de trabalho");

        Check(!AiSyncIncrementalSessionContract.TryTransition(
            session, 7, AiSyncIncrementalSessionContract.State.Ready, out _),
            "14F não declara pronto antes de concluir todo o trabalho");
        Check(AiSyncIncrementalSessionContract.TryUpdateProgress(
            session, 7, 10, 10, out session) &&
              AiSyncIncrementalSessionContract.TryTransition(
                  session, 7, AiSyncIncrementalSessionContract.State.Ready, out session),
            "14F só conclui sessão após finalizar todas as unidades");

        var cancelled = session with { CurrentState = AiSyncIncrementalSessionContract.State.MappingPlayback };
        Check(AiSyncIncrementalSessionContract.TryTransition(
            cancelled, 7, AiSyncIncrementalSessionContract.State.Cancelled, out cancelled) &&
              !AiSyncIncrementalSessionContract.CanPublishValidatedBlock(cancelled, 7, "playback-1", true),
            "14F bloqueia publicação após cancelamento");
        Check(!AiSyncIncrementalSessionContract.TryTransition(
            cancelled, 7, AiSyncIncrementalSessionContract.State.Ready, out _),
            "14F não permite reabrir sessão cancelada");
        Check(!AiSyncIncrementalSessionContract.Validate(session with { CompletedWorkUnits = 11 }).IsValid,
            "14F rejeita progresso maior que o total");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
