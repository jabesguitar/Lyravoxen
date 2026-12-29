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
        var extractingAtZero = session with { TotalWorkUnits = 10, CompletedWorkUnits = 0 };
        Check(!AiSyncIncrementalSessionContract.CanStartPlayback(extractingAtZero),
            "14F.7 keeps playback blocked while extraction has no measurable completed work");
        var extractingAtTenPercent = extractingAtZero with { CompletedWorkUnits = 1 };
        Check(AiSyncIncrementalSessionContract.CanStartPlayback(extractingAtTenPercent),
            "14F.7 allows playback at 10 percent while audio extraction continues");
        Check(!AiSyncIncrementalSessionContract.CanPublishValidatedBlock(
                extractingAtTenPercent, 7, "playback-1", true),
            "14F.7 early playback permission does not release unvalidated lyric blocks");
        var extractingAtTwentyPercent = extractingAtZero with { CompletedWorkUnits = 2 };
        Check(AiSyncIncrementalSessionContract.CanStartPlayback(extractingAtTwentyPercent),
            "14F.7 allows playback at 20 percent while audio extraction continues");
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

        var bound = session with
        {
            CurrentState = AiSyncIncrementalSessionContract.State.MappingPlayback,
            Binding = new AiSyncIncrementalSessionContract.SourceBinding(
                "vocal-source-01", "playback-source-01", "youtube:track-01",
                "lyrics-revision-sha-01", "cancel-generation-01",
                "vocal-sequence-prov-01", "playback-sequence-prov-01")
            {
                VocalAudioSha256 = new string('a',64),
                PlaybackAudioSha256 = new string('b',64)
            }
        };
        Check(AiSyncIncrementalSessionContract.ValidateBoundSession(bound).IsValid,
            "14H.1 valida binding completo da sessão sem quebrar o contrato legado");
        var duplicateAudioBound = bound with
        {
            Binding = bound.Binding! with { PlaybackAudioSha256 = new string('A',64) }
        };
        Check(AiSyncIncrementalSessionContract.ValidateBoundSession(duplicateAudioBound).ReasonCode ==
              "session_audio_files_not_independent",
            "14I rejects identical physical file hashes regardless of source IDs and SHA casing");
        bool CanPublishBound(AiSyncIncrementalSessionContract.Session candidate)
        {
            var candidateBinding = candidate.Binding!;
            return AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
                candidate, candidate.Revision, candidate.PlaybackId,
                candidateBinding.TrackIdentity, candidateBinding.LyricRevisionId,
                candidateBinding.CancellationGenerationId, candidateBinding.VocalSourceId,
                candidateBinding.PlaybackSourceId, candidateBinding.VocalSequenceProvenanceId,
                candidateBinding.PlaybackSequenceProvenanceId, true);
        }
        var earlyBoundPlayback = bound with
        {
            CurrentState = AiSyncIncrementalSessionContract.State.ExtractingAudio,
            CompletedWorkUnits = 1,
            TotalWorkUnits = 10
        };
        Check(AiSyncIncrementalSessionContract.CanStartPlayback(earlyBoundPlayback) &&
              !CanPublishBound(earlyBoundPlayback),
            "14F.8 early playback at 10 percent cannot publish a bound candidate during extraction");
        Check(!CanPublishBound(bound with { CurrentState = AiSyncIncrementalSessionContract.State.Abstained }) &&
              !CanPublishBound(bound with { CurrentState = AiSyncIncrementalSessionContract.State.Failed }),
            "14F.8 abstained and failed sessions cannot publish bound candidates");
        var cancelledBound = bound with { CurrentState = AiSyncIncrementalSessionContract.State.Cancelled };
        Check(!CanPublishBound(cancelledBound) &&
              !AiSyncIncrementalSessionContract.CanStartPlayback(cancelledBound),
            "14F.8 cancelled bound sessions cannot publish candidates or authorize playback");
        Check(AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision, bound.PlaybackId, "youtube:track-01",
            "lyrics-revision-sha-01", "cancel-generation-01",
            "vocal-source-01", "playback-source-01",
            "vocal-sequence-prov-01", "playback-sequence-prov-01", true),
            "14H.1 aceita candidato somente quando todas as identidades e proveniências correspondem");
        Check(!AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision - 1, bound.PlaybackId, "youtube:track-01",
            "lyrics-revision-sha-01", "cancel-generation-01",
            "vocal-source-01", "playback-source-01",
            "vocal-sequence-prov-01", "playback-sequence-prov-01", true) &&
              !AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision, "other-playback", "youtube:track-01",
            "lyrics-revision-sha-01", "cancel-generation-01",
            "vocal-source-01", "playback-source-01",
            "vocal-sequence-prov-01", "playback-sequence-prov-01", true),
            "14H.1 rejeita revisão obsoleta e playback divergente");
        Check(!AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision, bound.PlaybackId, "other-track",
            "lyrics-revision-sha-01", "cancel-generation-01",
            "vocal-source-01", "playback-source-01",
            "vocal-sequence-prov-01", "playback-sequence-prov-01", true) &&
              !AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision, bound.PlaybackId, "youtube:track-01",
            "other-lyrics-revision", "cancel-generation-01",
            "vocal-source-01", "playback-source-01",
            "vocal-sequence-prov-01", "playback-sequence-prov-01", true),
            "14H.1 rejeita faixa e revisão da letra divergentes");
        Check(!AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision, bound.PlaybackId, "youtube:track-01",
            "lyrics-revision-sha-01", "other-cancel-generation",
            "vocal-source-01", "playback-source-01",
            "vocal-sequence-prov-01", "playback-sequence-prov-01", true) &&
              !AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision, bound.PlaybackId, "youtube:track-01",
            "lyrics-revision-sha-01", "cancel-generation-01",
            "other-vocal-source", "playback-source-01",
            "vocal-sequence-prov-01", "playback-sequence-prov-01", true),
            "14H.1 rejeita geração de cancelamento e fonte vocal divergentes");
        Check(!AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision, bound.PlaybackId, "youtube:track-01",
            "lyrics-revision-sha-01", "cancel-generation-01",
            "vocal-source-01", "other-playback-source",
            "vocal-sequence-prov-01", "playback-sequence-prov-01", true) &&
              !AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision, bound.PlaybackId, "youtube:track-01",
            "lyrics-revision-sha-01", "cancel-generation-01",
            "vocal-source-01", "playback-source-01",
            "other-vocal-sequence", "playback-sequence-prov-01", true) &&
              !AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            bound, bound.Revision, bound.PlaybackId, "youtube:track-01",
            "lyrics-revision-sha-01", "cancel-generation-01",
            "vocal-source-01", "playback-source-01",
            "vocal-sequence-prov-01", "other-playback-sequence", true),
            "14H.1 rejeita source playback e proveniências de sequência divergentes");
        Check(!AiSyncIncrementalSessionContract.ValidateBoundSession(
            bound with { Binding = null }).IsValid &&
              !AiSyncIncrementalSessionContract.ValidateBoundSession(
            bound with { Binding = bound.Binding! with { VocalSourceId = "playback-source-01" } }).IsValid &&
              !AiSyncIncrementalSessionContract.ValidateBoundSession(
            bound with { Binding = bound.Binding! with { PlaybackSequenceProvenanceId = "vocal-sequence-prov-01" } }).IsValid,
            "14H.1 rejeita binding ausente, fontes não independentes e provenance compartilhada");
        Check(!AiSyncIncrementalSessionContract.ValidateBoundSession(
            bound with { Binding = bound.Binding! with { LyricRevisionId = "" } }).IsValid &&
              !AiSyncIncrementalSessionContract.ValidateBoundSession(
            bound with { Binding = bound.Binding! with { CancellationGenerationId = "" } }).IsValid &&
              !AiSyncIncrementalSessionContract.ValidateBoundSession(
            bound with { Binding = bound.Binding! with { TrackIdentity = "" } }).IsValid,
            "14H.1 exige identidade de faixa, revisão de letra e geração de cancelamento");
        var boundCancelled = bound with
        {
            CurrentState = AiSyncIncrementalSessionContract.State.Cancelled
        };
        Check(!AiSyncIncrementalSessionContract.CanPublishBoundCandidate(
            boundCancelled, boundCancelled.Revision, boundCancelled.PlaybackId,
            "youtube:track-01", "lyrics-revision-sha-01", "cancel-generation-01",
            "vocal-source-01", "playback-source-01",
            "vocal-sequence-prov-01", "playback-sequence-prov-01", true),
            "14H.1 bloqueia candidate após cancelamento da sessão");

    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
