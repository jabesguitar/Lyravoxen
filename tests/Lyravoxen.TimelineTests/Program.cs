using System.Diagnostics;
using Lyravoxen.Integration;
using Lyravoxen.Models;
using Lyravoxen.Services;
using System.Text.Json;

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception("Falha: " + name);
    Console.WriteLine("OK: " + name);
}

Check(!new WordCue { StartSeconds = 1.0, EndSeconds = 1.0, Text = "Aleluia" }.IsValid,
    "word cue: rejeita palavra sem duração temporal");
Check(!new WordCue { StartSeconds = 2.0, EndSeconds = 1.0, Text = "Aleluia" }.IsValid,
    "word cue: rejeita fim anterior ao início");
Check(new WordCue { StartSeconds = 1.0, EndSeconds = 1.25, Text = "Aleluia" }.IsValid,
    "word cue: aceita intervalo temporal positivo");
var boundedStatusFeed = new AiPreparationStatusFeed();
for (var statusIndex = 0; statusIndex < 250; statusIndex++)
{
    boundedStatusFeed.Publish(new AiPreparationStatus(
        "status-" + statusIndex, "video-" + statusIndex,
        AiPreparationMode.Hybrid, AiPreparationPriority.Background,
        AiPreparationStage.Queued, DateTime.UtcNow.AddMilliseconds(statusIndex)));
}
Check(boundedStatusFeed.Snapshot().Count == 200 &&
      boundedStatusFeed.Snapshot().Any(status => status.VideoId == "video-249"),
    "status feed: limita histórico em memória e preserva os estados mais recentes");
var orderedWordTimeline = new[]
{
    new WordCue { StartSeconds = 0.0, EndSeconds = 0.4, Text = "Santo" },
    new WordCue { StartSeconds = 0.38, EndSeconds = 0.8, Text = "Senhor" }
};
var overlappingWordTimeline = new[]
{
    new WordCue { StartSeconds = 0.0, EndSeconds = 0.6, Text = "Santo" },
    new WordCue { StartSeconds = 0.35, EndSeconds = 0.8, Text = "Senhor" }
};
Check(WordCueTimelineValidator.IsValid(orderedWordTimeline),
    "word timeline: aceita pequena sobreposição de até 80 ms");
Check(!WordCueTimelineValidator.IsValid(overlappingWordTimeline),
    "word timeline: rejeita sobreposição temporal excessiva");
Check(WordCueProjectionAdapter.ToPhraseCues(overlappingWordTimeline).Count == 0,
    "projeção: não transforma linha do tempo com sobreposição excessiva em frases");
Check(WordCueProjectionAdapter.ToPhraseCues(new[]
    { new WordCue { StartSeconds = 1.0, EndSeconds = 1.0, Text = "Inválida" } }).Count == 0,
    "projeção: não descarta silenciosamente palavra inválida");

var holyricsSlides = HolyricsWordSlideBuilder.Build(new[]
{
    new WordCue { StartSeconds = 0.0, EndSeconds = 0.3, Text = "Jesus" },
    new WordCue { StartSeconds = 0.35, EndSeconds = 0.6, Text = "é" },
    new WordCue { StartSeconds = 0.7, EndSeconds = 1.0, Text = "fiel." },
    new WordCue { StartSeconds = 2.5, EndSeconds = 2.9, Text = "sempre" }
});
Check(holyricsSlides.Slides.Count == 4 &&
      holyricsSlides.WordToSlideIndex.SequenceEqual(new[] { 0, 1, 2, 3 }) &&
      holyricsSlides.Slides[0].Contains("<color:00FFFF><b>Jesus</b></color>") &&
      holyricsSlides.Slides[1].Contains("<color:00FFFF><b>é</b></color>") &&
      holyricsSlides.Slides[3].Contains("<color:00FFFF><b>sempre</b></color>"),
    "Holyrics: gera um slide por palavra com a palavra ativa destacada e mapeamento estável");
var holyricsEscaped = HolyricsWordSlideBuilder.Build(new[]
{
    new WordCue { StartSeconds = 0.0, EndSeconds = 0.3, Text = "graça" },
    new WordCue { StartSeconds = 0.4, EndSeconds = 0.8, Text = "<vida>" }
});
Check(holyricsEscaped.Slides.Count == 2 &&
      holyricsEscaped.Slides[1].Contains("&lt;vida&gt;"),
    "Holyrics: escapa texto da letra antes de aplicar StyledText");
var holyricsUnsorted = HolyricsWordSlideBuilder.Build(new[]
{
    new WordCue { StartSeconds = 1.0, EndSeconds = 1.3, Text = "depois" },
    new WordCue { StartSeconds = 0.2, EndSeconds = 0.5, Text = "antes" }
});
Check(holyricsUnsorted.Slides.Count == 0,
    "Holyrics: rejeita cues fora de ordem para preservar o mapeamento palavra-slide");

var whisperXValidJson = """
{"protocol_version":1,"status":"ok","engine":"whisperx","language_code":"pt","duration_seconds":8.0,"alignment_model":"jonatasgrosman/wav2vec2-large-xlsr-53-portuguese","resources":{"cpu_percent":32.5,"ram_mb":512.0,"elapsed_seconds":4.2},"words":[{"start":0.5,"end":0.9,"word":"Jesus","score":0.96},{"start":1.0,"end":1.4,"word":"Cristo","score":0.93}]}
""";
var whisperXParsed = WhisperXForcedAlignmentClient.ParseWorkerOutput(whisperXValidJson, "Jesus Cristo");
Check(whisperXParsed.Words.Count == 2 &&
      whisperXParsed.LexicalCoverage == 1.0 &&
      whisperXParsed.Words[0].AlignmentScore == 0.96 &&
      whisperXParsed.Words[0].Confidence == 1.0 &&
      whisperXParsed.Resources is { CpuPercent: 32.5, RamMb: 512.0, ElapsedSeconds: 4.2 } &&
      whisperXParsed.AlignmentModel == "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
    "WhisperX: valida protocolo v1 e mantém score acústico separado da cobertura lexical");
var whisperXOverlapRejected = false;
try
{
    WhisperXForcedAlignmentClient.ParseWorkerOutput("""
    {"protocol_version":1,"status":"ok","engine":"whisperx","language_code":"pt","duration_seconds":8.0,"words":[{"start":0.5,"end":1.2,"word":"Jesus"},{"start":0.7,"end":1.4,"word":"Cristo"}]}
    """, "Jesus Cristo");
}
catch (InvalidDataException) { whisperXOverlapRejected = true; }
Check(whisperXOverlapRejected,
    "WhisperX: rejeita timeline com sobreposição acima de 80 ms");
var whisperXProtocolRejected = false;
try
{
    WhisperXForcedAlignmentClient.ParseWorkerOutput("""
    {"protocol_version":2,"status":"ok","engine":"whisperx","language_code":"pt","duration_seconds":8.0,"words":[{"start":0.5,"end":0.9,"word":"Jesus"},{"start":1.0,"end":1.4,"word":"Cristo"}]}
    """, "Jesus Cristo");
}
catch (InvalidDataException) { whisperXProtocolRejected = true; }
Check(whisperXProtocolRejected,
    "WhisperX: rejeita versão de protocolo desconhecida");

var whisperXInvalidResourcesRejected = false;
try
{
    WhisperXForcedAlignmentClient.ParseWorkerOutput("""
    {"protocol_version":1,"status":"ok","engine":"whisperx","language_code":"pt","duration_seconds":8.0,"resources":{"cpu_percent":-1},"words":[{"start":0.5,"end":0.9,"word":"Jesus"},{"start":1.0,"end":1.4,"word":"Cristo"}]}
    """, "Jesus Cristo");
}
catch (InvalidDataException) { whisperXInvalidResourcesRejected = true; }
Check(whisperXInvalidResourcesRejected,
    "WhisperX: rejeita métricas de recursos negativas ou inválidas");

var whisperXUnexpectedModelRejected = false;
try
{
    WhisperXForcedAlignmentClient.ParseWorkerOutput("""
    {"protocol_version":1,"status":"ok","engine":"whisperx","language_code":"pt","alignment_model":"unexpected/model","duration_seconds":8.0,"words":[{"start":0.5,"end":0.9,"word":"Jesus"},{"start":1.0,"end":1.4,"word":"Cristo"}]}
    """, "Jesus Cristo");
}
catch (InvalidDataException) { whisperXUnexpectedModelRejected = true; }
Check(whisperXUnexpectedModelRejected,
    "WhisperX: rejeita identificador de modelo não aprovado");

var whisperXPartial = WhisperXForcedAlignmentClient.ParseWorkerOutput("""
{"protocol_version":1,"status":"ok","engine":"whisperx","language_code":"pt","duration_seconds":8.0,"words":[{"start":0.5,"end":0.9,"word":"Jesus"},{"start":1.0,"end":1.4,"word":"outro"}]}
""", "Jesus Cristo");
Check(whisperXPartial.LexicalCoverage < 0.9 &&
      whisperXPartial.Words.All(word => word.Confidence < 0.9),
    "WhisperX: cobertura lexical parcial permanece abaixo do gate de aprovação");

using var strongMatchDocument = JsonDocument.Parse("""
[
  {"trackName":"Aleluia","artistName":"Cantor X","syncedLyrics":"[00:01.00]Aleluia\n[00:02.00]Senhor"}
]
""");
var strongMatch = LyricsPreviewService.Pick(
    strongMatchDocument.RootElement.EnumerateArray(), "Aleluia - Cantor X", "Cantor X");
Check(LyricsPreviewService.IsSafeAutomaticMatch(strongMatch) &&
      strongMatch.MatchScore >= 6 && strongMatch.CandidateCount == 1,
      "letra automática: aceita correspondência sincronizada exata e sem ambiguidade");

using var ambiguousMatchDocument = JsonDocument.Parse("""
[
  {"trackName":"Aleluia","artistName":"Cantor X","syncedLyrics":"[00:01.00]Aleluia\n[00:02.00]Senhor"},
  {"trackName":"Aleluia","artistName":"Cantor X","syncedLyrics":"[00:01.00]Aleluia\n[00:02.00]Senhor"}
]
""");
var ambiguousMatch = LyricsPreviewService.Pick(
    ambiguousMatchDocument.RootElement.EnumerateArray(), "Aleluia - Cantor X", "Cantor X");
Check(!LyricsPreviewService.IsSafeAutomaticMatch(ambiguousMatch) && ambiguousMatch.MatchMargin == 0,
      "letra automática: não escolhe entre resultados igualmente plausíveis");

using var plainOnlyDocument = JsonDocument.Parse("""
[
  {"trackName":"Aleluia","artistName":"Cantor X","plainLyrics":"Aleluia\nSenhor"}
]
""");
var plainOnlyMatch = LyricsPreviewService.Pick(
    plainOnlyDocument.RootElement.EnumerateArray(), "Aleluia - Cantor X", "Cantor X");
Check(!LyricsPreviewService.IsSafeAutomaticMatch(plainOnlyMatch),
      "letra automática: não aprova automaticamente letra sem tempos");
var missingMatchMetrics = strongMatch with { CandidateCount = 0, MatchMargin = 10 };
Check(!LyricsPreviewService.IsSafeAutomaticMatch(missingMatchMetrics),
      "letra automática: rejeita resultado sem métricas de candidatos");
var invalidMatchMargin = strongMatch with { CandidateCount = 2, MatchMargin = double.NaN };
Check(!LyricsPreviewService.IsSafeAutomaticMatch(invalidMatchMargin),
      "letra automática: rejeita margem de ambiguidade inválida");

var schedulerStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
var releaseSchedulerBlock = new TaskCompletionSource<LyricsPreview>(TaskCreationOptions.RunContinuationsAsynchronously);
var scheduledOrder = new List<string>();
var schedulerOrderGate = new object();
var scheduler = new AiPreparationCoordinator(1, async (videoId, _) =>
{
    if (videoId == "blocker")
    {
        schedulerStarted.TrySetResult(true);
        return await releaseSchedulerBlock.Task;
    }
    lock (schedulerOrderGate) scheduledOrder.Add(videoId);
    return new LyricsPreview { Availability = LyricsAvailability.NotFound };
});
var noLibrary = Array.Empty<LibraryFolder>();
var offlineOnlyId = "offline-" + Guid.NewGuid().ToString("N");
var offlineMiss = LyricsPreviewService.CheckLocal(offlineOnlyId, noLibrary);
Check(offlineMiss.Availability == LyricsAvailability.OfflineNotFound,
    "offline lookup reports a local miss without using the online catalog");
var offlineLibraryId = "offline-library-" + Guid.NewGuid().ToString("N");
var offlineLibrary = new[]
{
    new LibraryFolder
    {
        Name = "Local",
        Videos = new List<LibraryVideo>
        {
            new()
            {
                VideoId = offlineLibraryId, TrackName = "Louvor local", FullLyrics = "Letra já salva",
                Cues = new List<LyricCue> { new() { Seconds = 3.5, Text = "Letra já salva" } }
            }
        }
    }
};
var offlineHit = LyricsPreviewService.CheckLocal(offlineLibraryId, offlineLibrary);
Check(offlineHit.Availability == LyricsAvailability.Library,
    "offline lookup reuses lyrics already saved in the local library");
var offlineNameHit = LyricsPreviewService.SearchLocalByNames("Louvor local", "", offlineLibrary);
Check(offlineNameHit.Availability == LyricsAvailability.Library,
    "offline title search finds a saved local lyric by title");
var offlineNameMiss = LyricsPreviewService.SearchLocalByNames("música inexistente", "", offlineLibrary);
Check(offlineNameMiss.Availability == LyricsAvailability.OfflineNotFound,
    "offline title search reports a miss without network fallback");
var policyOnlineCalls = 0;
Task<LyricsPreview> PolicyOnlineLookup(string _, string __)
{
    Interlocked.Increment(ref policyOnlineCalls);
    return Task.FromResult(new LyricsPreview { Availability = LyricsAvailability.Synced });
}
var policyOfflineHit = await LyricsPreviewService.SearchByNamesAsync(
    "Louvor local", "", offlineLibrary, AiPreparationMode.Offline, PolicyOnlineLookup);
Check(policyOfflineHit.Availability == LyricsAvailability.Library && policyOnlineCalls == 0 &&
      policyOfflineHit.SourceVideoId == offlineLibraryId &&
      policyOfflineHit.PlainText == "Letra já salva" && policyOfflineHit.Cues.Count == 1 &&
      policyOfflineHit.Cues[0].Seconds == 3.5,
    "política por nome: Offline recupera texto, tempos e origem local sem invocar rede");
var policyOfflineMiss = await LyricsPreviewService.SearchByNamesAsync(
    "Louvor inexistente", "", offlineLibrary, AiPreparationMode.Offline, PolicyOnlineLookup);
Check(policyOfflineMiss.Availability == LyricsAvailability.OfflineNotFound && policyOnlineCalls == 0,
    "política por nome: Offline não chama rede nem quando não encontra resultado");
var policyHybridHit = await LyricsPreviewService.SearchByNamesAsync(
    "Louvor local", "", offlineLibrary, AiPreparationMode.Hybrid, PolicyOnlineLookup);
Check(policyHybridHit.Availability == LyricsAvailability.Library && policyOnlineCalls == 0,
    "política por nome: Hybrid prioriza letra local e evita consulta externa desnecessária");
var policyHybridMiss = await LyricsPreviewService.SearchByNamesAsync(
    "Louvor inexistente", "", offlineLibrary, AiPreparationMode.Hybrid, PolicyOnlineLookup);
Check(policyHybridMiss.Availability == LyricsAvailability.Synced && policyOnlineCalls == 1,
    "política por nome: Hybrid usa fallback online somente após ausência local");
var policyOnlineHit = await LyricsPreviewService.SearchByNamesAsync(
    "Louvor local", "", offlineLibrary, AiPreparationMode.Online, PolicyOnlineLookup);
Check(policyOnlineHit.Availability == LyricsAvailability.Synced && policyOnlineCalls == 2,
    "política por nome: Online consulta catálogo externo mesmo quando existe letra local");

var hybridLookupCalls = 0;
var onlineLookupCalls = 0;
var modeProbe = new AiPreparationCoordinator(
    1,
    (videoId, _) =>
    {
        Interlocked.Increment(ref hybridLookupCalls);
        return Task.FromResult(new LyricsPreview { Availability = LyricsAvailability.NotFound });
    },
    (videoId, _) =>
    {
        Interlocked.Increment(ref onlineLookupCalls);
        return Task.FromResult(new LyricsPreview { Availability = LyricsAvailability.NotFound });
    });
var sameModeProbeId = "mode-probe-" + Guid.NewGuid().ToString("N");
var strictOfflineResult = await modeProbe.PrepareLyricsAsync(
    sameModeProbeId, noLibrary, AiPreparationPriority.CurrentPlayback, AiPreparationMode.Offline, force: true);
Check(strictOfflineResult.Availability == LyricsAvailability.OfflineNotFound &&
      hybridLookupCalls == 0 && onlineLookupCalls == 0,
    "offline preparation never invokes a network-capable lookup, including force refresh");
await modeProbe.PrepareLyricsAsync(
    sameModeProbeId, noLibrary, AiPreparationPriority.CurrentPlayback, AiPreparationMode.Hybrid);
Check(hybridLookupCalls == 1 && onlineLookupCalls == 0,
    "hybrid preparation uses the local-first fallback lookup");
await modeProbe.PrepareLyricsAsync(
    sameModeProbeId, noLibrary, AiPreparationPriority.CurrentPlayback, AiPreparationMode.Online);
Check(onlineLookupCalls == 1,
    "online preparation uses the external catalog lookup");

var blockerTask = scheduler.PrepareLyricsAsync("blocker", noLibrary, AiPreparationPriority.Background);
await schedulerStarted.Task.WaitAsync(TimeSpan.FromSeconds(3));
var blockerDuplicateTask = scheduler.PrepareLyricsAsync("blocker", noLibrary, AiPreparationPriority.CurrentPlayback);
var lowPriorityTask = scheduler.PrepareLyricsAsync("low", noLibrary, AiPreparationPriority.Background);
var requestPriorityTask = scheduler.PrepareLyricsAsync("request", noLibrary, AiPreparationPriority.Request);
var nextPriorityTask = scheduler.PrepareLyricsAsync("next", noLibrary, AiPreparationPriority.NextTrack);
var currentPriorityTask = scheduler.PrepareLyricsAsync("current", noLibrary, AiPreparationPriority.CurrentPlayback);
var promotedTaskA = scheduler.PrepareLyricsAsync("promoted", noLibrary, AiPreparationPriority.Background);
var promotedTaskB = scheduler.PrepareLyricsAsync("promoted", noLibrary, AiPreparationPriority.CurrentPlayback);
Check(scheduler.TryGetStatus("blocker", AiPreparationMode.Hybrid, out var blockerRunning, out _) && blockerRunning,
    "scheduler exposes running state for the active track");
Check(scheduler.TryGetStatus("low", AiPreparationMode.Hybrid, out var lowRunning, out var lowPriority) &&
      !lowRunning && lowPriority == AiPreparationPriority.Background,
    "scheduler exposes queued state for background requests");
Check(scheduler.TryGetStatus("promoted", AiPreparationMode.Hybrid, out var promotedRunning, out var promotedPriority) &&
      !promotedRunning && promotedPriority == AiPreparationPriority.CurrentPlayback,
    "queued duplicate is promoted and exposes its new priority");
releaseSchedulerBlock.TrySetResult(new LyricsPreview { Availability = LyricsAvailability.NotFound });
await Task.WhenAll(blockerTask, blockerDuplicateTask, lowPriorityTask, requestPriorityTask, nextPriorityTask, currentPriorityTask, promotedTaskA, promotedTaskB)
    .WaitAsync(TimeSpan.FromSeconds(5));
Check(scheduledOrder.SequenceEqual(new[] { "current", "promoted", "next", "request", "low" }),
    "scheduler orders current track, promoted next track, next, requests and background work");
Check(ReferenceEquals(await promotedTaskA, await promotedTaskB),
    "duplicate candidate joins the same in-flight preparation result");
Check(ReferenceEquals(await blockerTask, await blockerDuplicateTask),
    "duplicate candidate joins an already running preparation without launching a second worker job");


var cancellationStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
var releaseCancellationBlocker = new TaskCompletionSource<LyricsPreview>(TaskCreationOptions.RunContinuationsAsynchronously);
var secondCancellationStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
var releaseSecondCancellationBlocker = new TaskCompletionSource<LyricsPreview>(TaskCreationOptions.RunContinuationsAsynchronously);
var sentinelStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
var sharedLookupCalls = 0;
var abandonedLookupCalls = 0;
var cancellationScheduler = new AiPreparationCoordinator(1, async (videoId, _) =>
{
    if (videoId == "cancel-blocker")
    {
        cancellationStarted.TrySetResult(true);
        return await releaseCancellationBlocker.Task;
    }
    if (videoId == "cancel-blocker-2")
    {
        secondCancellationStarted.TrySetResult(true);
        return await releaseSecondCancellationBlocker.Task;
    }
    if (videoId == "shared-cancel-target") Interlocked.Increment(ref sharedLookupCalls);
    if (videoId == "abandoned") Interlocked.Increment(ref abandonedLookupCalls);
    if (videoId == "sentinel") sentinelStarted.TrySetResult(true);
    return new LyricsPreview { Availability = LyricsAvailability.NotFound };
});
var cancellationBlockerTask = cancellationScheduler.PrepareLyricsAsync(
    "cancel-blocker", noLibrary, AiPreparationPriority.CurrentPlayback);
await cancellationStarted.Task.WaitAsync(TimeSpan.FromSeconds(3));
using (var oneCallerCancellation = new CancellationTokenSource())
{
    var callerOne = cancellationScheduler.PrepareLyricsAsync(
        "shared-cancel-target", noLibrary, AiPreparationPriority.Request,
        cancellationToken: oneCallerCancellation.Token);
    var callerTwo = cancellationScheduler.PrepareLyricsAsync(
        "shared-cancel-target", noLibrary, AiPreparationPriority.NextTrack);
    oneCallerCancellation.Cancel();
    try
    {
        await callerOne;
        throw new Exception("Falha: cancelamento de um solicitante não deveria concluir como sucesso.");
    }
    catch (OperationCanceledException) { }
    Check(cancellationScheduler.TryGetStatus("shared-cancel-target", AiPreparationMode.Hybrid,
          out var sharedStillQueued, out _) && !sharedStillQueued,
          "coordenador: cancelamento de um solicitante preserva trabalho ainda referenciado por outro");
    releaseCancellationBlocker.TrySetResult(new LyricsPreview { Availability = LyricsAvailability.NotFound });
    await Task.WhenAll(cancellationBlockerTask, callerTwo).WaitAsync(TimeSpan.FromSeconds(5));
    Check(sharedLookupCalls == 1,
          "coordenador: trabalho compartilhado continua uma única vez após cancelamento parcial");
}

var secondBlockerTask = cancellationScheduler.PrepareLyricsAsync(
    "cancel-blocker-2", noLibrary, AiPreparationPriority.CurrentPlayback);
await secondCancellationStarted.Task.WaitAsync(TimeSpan.FromSeconds(3));
using (var lastCallerCancellation = new CancellationTokenSource())
{
    var abandonedTask = cancellationScheduler.PrepareLyricsAsync(
        "abandoned", noLibrary, AiPreparationPriority.Background,
        cancellationToken: lastCallerCancellation.Token);
    lastCallerCancellation.Cancel();
    try
    {
        await abandonedTask;
        throw new Exception("Falha: tarefa sem solicitantes deveria ser cancelada.");
    }
    catch (OperationCanceledException) { }
    Check(!cancellationScheduler.TryGetStatus("abandoned", AiPreparationMode.Hybrid, out _, out _) &&
          cancellationScheduler.StatusFeed.Snapshot().Any(status =>
              status.VideoId == "abandoned" && status.Stage == AiPreparationStage.Cancelled),
          "coordenador: cancela trabalho enfileirado quando o último solicitante sai");

    var sentinelTask = cancellationScheduler.PrepareLyricsAsync(
        "sentinel", noLibrary, AiPreparationPriority.Background);
    releaseSecondCancellationBlocker.TrySetResult(new LyricsPreview { Availability = LyricsAvailability.NotFound });
    await Task.WhenAll(secondBlockerTask, sentinelTask).WaitAsync(TimeSpan.FromSeconds(5));
    await sentinelStarted.Task.WaitAsync(TimeSpan.FromSeconds(3));
    Check(abandonedLookupCalls == 0,
          "coordenador: trabalho cancelado é removido antes de consumir worker");
}

var profileDirectory = Path.Combine(Path.GetTempPath(), "LyravoxenProfileTests", Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(profileDirectory);
try
{
    var reviewableDraft = new SyncProfile
    {
        ProfileId = Guid.NewGuid().ToString("N"),
        CompositionKey = "louvor exemplo|interprete",
        ArrangementFingerprint = "sha256:local-audio",
        LyricsRevision = "sha256:lyrics-v1",
        Status = SyncProfileStatus.NeedsReview,
        Confidence = 0.95,
        Words = new List<WordCue> { new() { StartSeconds = 1.0, EndSeconds = 1.4, Text = "Aleluia" } }
    };
    Check(SyncProfileStore.TryValidateDraft(reviewableDraft, "louvor exemplo|interprete",
        "sha256:local-audio", "sha256:lyrics-v1", 0.90, out _) &&
        reviewableDraft.Status == SyncProfileStatus.Validated,
        "perfil: validação manual exige identidade exata e confiança mínima");
    var mismatchedDraft = new SyncProfile
    {
        ProfileId = Guid.NewGuid().ToString("N"),
        CompositionKey = "louvor exemplo|interprete",
        ArrangementFingerprint = "sha256:wrong-audio",
        LyricsRevision = "sha256:lyrics-v1",
        Status = SyncProfileStatus.NeedsReview,
        Confidence = 0.99,
        Words = new List<WordCue> { new() { StartSeconds = 1.0, EndSeconds = 1.4, Text = "Aleluia" } }
    };
    Check(!SyncProfileStore.TryValidateDraft(mismatchedDraft, "louvor exemplo|interprete",
        "sha256:local-audio", "sha256:lyrics-v1", 0.90, out _) &&
        mismatchedDraft.Status == SyncProfileStatus.NeedsReview,
        "perfil: bloqueia validação quando fingerprint não corresponde");
    var lowConfidenceDraft = new SyncProfile
    {
        ProfileId = Guid.NewGuid().ToString("N"),
        CompositionKey = "louvor exemplo|interprete",
        ArrangementFingerprint = "sha256:local-audio",
        LyricsRevision = "sha256:lyrics-v1",
        Status = SyncProfileStatus.NeedsReview,
        Confidence = 0.80,
        Words = new List<WordCue> { new() { StartSeconds = 1.0, EndSeconds = 1.4, Text = "Aleluia" } }
    };
    Check(!SyncProfileStore.TryValidateDraft(lowConfidenceDraft, "louvor exemplo|interprete",
        "sha256:local-audio", "sha256:lyrics-v1", 0.90, out _) &&
        lowConfidenceDraft.Status == SyncProfileStatus.NeedsReview,
        "perfil: bloqueia aprovação abaixo de 90% de confiança");

var lowWordConfidenceDraft = new SyncProfile
    {
        ProfileId = Guid.NewGuid().ToString("N"),
        CompositionKey = "louvor exemplo|interprete",
        ArrangementFingerprint = "sha256:local-audio",
        LyricsRevision = "sha256:lyrics-v1",
        Status = SyncProfileStatus.NeedsReview,
        Confidence = 0.98,
        Words = new List<WordCue>
        {
            new() { StartSeconds = 1.0, EndSeconds = 1.4, Text = "Aleluia", Confidence = 0.70 }
        }
    };
    Check(!SyncProfileStore.TryValidateDraft(lowWordConfidenceDraft, "louvor exemplo|interprete",
        "sha256:local-audio", "sha256:lyrics-v1", 0.90, out _) &&
        lowWordConfidenceDraft.Status == SyncProfileStatus.NeedsReview,
        "perfil: rejeita aprovação quando uma palavra tem confiança individual baixa");

var exactProfile = new SyncProfile
    {
        ProfileId = Guid.NewGuid().ToString("N"),
        CompositionKey = "louvor exemplo|interprete",
        ArrangementFingerprint = "arrangement-a",
        LyricsRevision = "lyrics-v1",
        Status = SyncProfileStatus.Validated,
        Confidence = 0.97,
        AlignmentCpuPercent = 31.5,
        AlignmentRamMb = 640.0,
        AlignmentElapsedSeconds = 18.2,
        AlignmentModel = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
        Words = new List<WordCue> { new() { StartSeconds = 1.2, EndSeconds = 1.6, Text = "Aleluia" } }
    };
    var alternateProfile = new SyncProfile
    {
        ProfileId = Guid.NewGuid().ToString("N"),
        CompositionKey = "louvor exemplo|interprete",
        ArrangementFingerprint = "arrangement-b",
        LyricsRevision = "lyrics-v1",
        Status = SyncProfileStatus.Validated,
        Confidence = 0.99,
        Words = new List<WordCue> { new() { StartSeconds = 2.2, EndSeconds = 2.6, Text = "Aleluia" } }
    };
    await SyncProfileStore.SaveAsync(profileDirectory, exactProfile);
    await SyncProfileStore.SaveAsync(profileDirectory, alternateProfile);
    var downgradeRejected = false;
    try
    {
        await SyncProfileStore.SaveAsync(profileDirectory, new SyncProfile
        {
            ProfileId = exactProfile.ProfileId,
            CompositionKey = exactProfile.CompositionKey,
            ArrangementFingerprint = exactProfile.ArrangementFingerprint,
            LyricsRevision = exactProfile.LyricsRevision,
            Status = SyncProfileStatus.Prepared,
            Confidence = 0.25,
            Words = new List<WordCue> { new() { StartSeconds = 0.1, EndSeconds = 0.2, Text = "rascunho" } }
        });
    }
    catch (InvalidOperationException) { downgradeRejected = true; }
    Check(downgradeRejected, "validated profile rejects lower-confidence overwrite");
    var protectedProfile = await SyncProfileStore.LoadAsync(profileDirectory, exactProfile.ProfileId);
    Check(protectedProfile?.Status == SyncProfileStatus.Validated && Math.Abs(protectedProfile.Confidence - 0.97) < 1e-9,
        "validated profile remains intact after rejected downgrade");
    Check(protectedProfile?.AlignmentCpuPercent == 31.5 &&
          protectedProfile?.AlignmentRamMb == 640.0 &&
          protectedProfile?.AlignmentElapsedSeconds == 18.2 &&
          protectedProfile?.AlignmentModel == "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
        "sync profile persists WhisperX model identity, CPU, RSS RAM and elapsed telemetry");
    await File.WriteAllTextAsync(Path.Combine(profileDirectory, "damaged.sync.json"), "{");
    var profileCandidates = await SyncProfileStore.FindCandidatesAsync(profileDirectory, "louvor exemplo|interprete");
    Check(profileCandidates.Count == 2, "local profile discovery ignores a damaged profile file");
    var exactMatch = await SyncProfileStore.FindBestExactArrangementAsync(
        profileDirectory, "louvor exemplo|interprete", "arrangement-a", "lyrics-v1");
    Check(exactMatch?.ProfileId == exactProfile.ProfileId,
        "profile lookup requires exact arrangement and lyrics revision");
    var wrongArrangement = await SyncProfileStore.FindBestExactArrangementAsync(
        profileDirectory, "louvor exemplo|interprete", "arrangement-c", "lyrics-v1");
    Check(wrongArrangement is null, "profile lookup never reuses timings from a different arrangement");
    var missingRevision = await SyncProfileStore.FindBestExactArrangementAsync(
        profileDirectory, "louvor exemplo|interprete", "arrangement-a", "");
    Check(missingRevision is null, "profile lookup fails closed when lyrics revision is missing");

    var youtubeDraft = new SyncProfile
    {
        ProfileId = Guid.NewGuid().ToString("N"),
        CompositionKey = "louvor exemplo|interprete",
        SourceVideoId = "abc123xyz00",
        SourceDurationSeconds = 180.0,
        LyricsRevision = "lyrics-youtube-v1",
        Status = SyncProfileStatus.NeedsReview,
        Confidence = 0.96,
        Words = new List<WordCue>
        {
            new() { StartSeconds = 1.0, EndSeconds = 1.25, Text = "Jesus" },
            new() { StartSeconds = 1.3, EndSeconds = 1.55, Text = "é" },
            new() { StartSeconds = 1.6, EndSeconds = 1.95, Text = "fiel" }
        }
    };
    Check(SyncProfileStore.CanValidateDraftForSourceVideo(
              youtubeDraft, "louvor exemplo|interprete", "abc123xyz00", 180.0,
              "lyrics-youtube-v1", 0.90, out _) &&
          !SyncProfileStore.CanValidateDraftForSourceVideo(
              youtubeDraft, "louvor exemplo|interprete", "different-video", 180.0,
              "lyrics-youtube-v1", 0.90, out _) &&
          !SyncProfileStore.CanValidateDraftForSourceVideo(
              youtubeDraft, "louvor exemplo|interprete", "abc123xyz00", 181.0,
              "lyrics-youtube-v1", 0.90, out _) &&
          !SyncProfileStore.CanValidateDraftForSourceVideo(
              youtubeDraft, "louvor exemplo|interprete", "abc123xyz00", 180.0,
              "lyrics-youtube-v2", 0.90, out _),
        "YouTube profile: validation requires exact source ID and duration within 0.5s");
    Check(SyncProfileStore.TryValidateDraftForSourceVideo(
              youtubeDraft, "louvor exemplo|interprete", "abc123xyz00", 180.0,
              "lyrics-youtube-v1", 0.90, out _) &&
          youtubeDraft.Status == SyncProfileStatus.Validated,
        "YouTube profile: operator approval validates the exact source-bound draft");
    await SyncProfileStore.SaveAsync(profileDirectory, youtubeDraft);
    var exactYouTubeProfile = await SyncProfileStore.FindBestExactSourceVideoAsync(
        profileDirectory, "louvor exemplo|interprete", "abc123xyz00", 180.0, "lyrics-youtube-v1");
    var wrongYouTubeProfile = await SyncProfileStore.FindBestExactSourceVideoAsync(
        profileDirectory, "louvor exemplo|interprete", "different-video", 180.0, "lyrics-youtube-v1");
    Check(exactYouTubeProfile?.ProfileId == youtubeDraft.ProfileId && wrongYouTubeProfile is null,
        "YouTube profile lookup never falls back to title, artist or similar arrangement");
    Check(ValidatedSyncProfileApplicator.TryCreatePhraseCuesForSourceVideo(
              exactYouTubeProfile, "louvor exemplo|interprete", "abc123xyz00", 180.0,
              "lyrics-youtube-v1", out var youtubePhraseCues) &&
          youtubePhraseCues.Count > 0 &&
          !ValidatedSyncProfileApplicator.TryCreatePhraseCuesForSourceVideo(
              exactYouTubeProfile, "louvor exemplo|interprete", "different-video", 180.0,
              "lyrics-youtube-v1", out _),
        "YouTube profile applicator accepts only the same validated source ID and duration");

    Check(SyncProfileStore.BuildCompositionKey("Água Viva!", "Banda Exemplo") == "agua viva|banda exemplo", "composition identity normalizes accents and punctuation");
}
finally
{
    if (Directory.Exists(profileDirectory)) Directory.Delete(profileDirectory, recursive: true);
}

var wordProjection = WordCueProjectionAdapter.ToPhraseCues(new[]
{
    new WordCue { StartSeconds = 1.00, EndSeconds = 1.20, Text = "A" },
    new WordCue { StartSeconds = 1.25, EndSeconds = 1.50, Text = "vida" },
    new WordCue { StartSeconds = 1.55, EndSeconds = 1.70, Text = "em" },
    new WordCue { StartSeconds = 1.75, EndSeconds = 1.88, Text = "Cristo" },
    new WordCue { StartSeconds = 1.90, EndSeconds = 2.00, Text = "é" },
    new WordCue { StartSeconds = 2.10, EndSeconds = 2.30, Text = "nova." },
    new WordCue { StartSeconds = 4.00, EndSeconds = 4.25, Text = "Santo" },
    new WordCue { StartSeconds = 4.30, EndSeconds = 4.42, Text = "é" },
    new WordCue { StartSeconds = 4.50, EndSeconds = 4.80, Text = "Deus." }
}, maxWordsPerCue: 3, maxGapSeconds: 1.1);
Check(wordProjection.Count == 3 &&
      wordProjection.Select(cue => cue.Text).SequenceEqual(new[] { "A vida em", "Cristo é nova.", "Santo é Deus." }),
    "word-level profile cues convert to legacy projection phrases without inventing timestamps");
Check(Math.Abs(wordProjection[0].Seconds - 1.0) < 1e-9 &&
      Math.Abs(wordProjection[2].Seconds - 4.0) < 1e-9,
    "legacy phrase cues start at the first actual word timestamp");
var normalized = CueTimeline.Normalize(new[]
{
    new LyricCue { Seconds = 12, Text = "segunda" },
    new LyricCue { Seconds = 3, Text = "primeira" },
    new LyricCue { Seconds = 7, Text = "meio" }
});
Check(normalized.Select(c => c.Seconds).SequenceEqual(new[] { 3d, 7d, 12d }), "ordenação cronológica");
Check(CueTimeline.FindActiveIndex(normalized, 0, 1.5) == -1, "antes da primeira frase");
Check(CueTimeline.FindActiveIndex(normalized, 1.5, 1.5) == 0, "antecipação de 1,5 segundo");
Check(CueTimeline.FindActiveIndex(normalized, 5.5, 1.5) == 1, "troca para frase seguinte");
Check(CueTimeline.FindActiveIndex(normalized, 20, 1.5) == 2, "depois da última frase");
Check(CueTimeline.FindActiveIndex(normalized, 5.5, 1.5) == 1, "seek para trás recalcula frase sem estado residual");
Check(CueTimeline.FindActiveIndex(normalized, double.NaN, 1.5) == -1, "tempo inválido não projeta frase");

var tenLines = Enumerable.Range(1, 10)
    .Select(index => new LyricCue { Seconds = index * 2, Text = "linha " + index })
    .ToList();
Check(CueTimeline.BuildProjectionBlock(tenLines, 0, 4) == string.Join(Environment.NewLine, new[] { "linha 1", "linha 2", "linha 3", "linha 4" }), "primeiro bloco mostra quatro linhas");
Check(CueTimeline.BuildProjectionBlock(tenLines, 3, 4) == string.Join(Environment.NewLine, new[] { "linha 1", "linha 2", "linha 3", "linha 4" }), "mantém o mesmo bloco até a quarta linha");
Check(CueTimeline.BuildProjectionBlock(tenLines, 4, 4) == string.Join(Environment.NewLine, new[] { "linha 5", "linha 6", "linha 7", "linha 8" }), "troca para as quatro linhas seguintes");
Check(CueTimeline.BuildProjectionBlock(tenLines, 8, 4) == string.Join(Environment.NewLine, new[] { "linha 9", "linha 10" }), "último bloco aceita menos linhas restantes");
Check(CueTimeline.BuildProjectionBlock(tenLines, 2, 2) == string.Join(Environment.NewLine, new[] { "linha 3", "linha 4" }), "duas linhas formam blocos consecutivos");
Check(CueTimeline.BuildProjectionBlock(tenLines, 0, 1) == "linha 1", "uma linha por bloco");
Check(CueTimeline.BuildProjectionBlock(tenLines, 0, 20) == string.Join(Environment.NewLine, tenLines.Select(cue => cue.Text)), "limite máximo de dez linhas");
Check(CueTimeline.BuildProjectionBlock(tenLines, -1, 4) == string.Empty, "sem frase ativa mantém projeção vazia");
var multiLine = new[]
{
    new LyricCue { Seconds = 1, Text = "primeira\nsegunda" },
    new LyricCue { Seconds = 2, Text = "terceira" },
    new LyricCue { Seconds = 3, Text = "quarta" },
    new LyricCue { Seconds = 4, Text = "quinta" }
};
Check(CueTimeline.BuildProjectionBlock(multiLine, 1, 3) == string.Join(Environment.NewLine, new[] { "primeira", "segunda", "terceira" }), "bloco conta linhas visuais em frases multilinha");

var expectedLiveLyrics = new[]
{
    "No vigésimo ano do mês de Quisleu",
    "Eu, Neemias, estando em Susã",
    "E os muros, comecei a levantar",
    "E os meus planos comecei a detalhar"
};
var liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "No vigésimo ano do mês de Quisleu", out var liveConfidence);
Check(liveMatch == 0 && liveConfidence >= 0.78, "reconhece frase completa com acentos");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 1,
    "Eu Neemias estando em Susa", out liveConfidence);
Check(liveMatch == 1 && liveConfidence >= 0.78, "reconhece frase sem acentos");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 1,
    "No vigesimo ano do mes de Quisleu", out liveConfidence);
Check(liveMatch == -1, "não volta para frase anterior já reconhecida");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "Eu Neemias estando em Susa", out liveConfidence);
Check(liveMatch == 1, "aceita a próxima frase quando a transcrição avança uma linha");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "E os muros comecei a levantar", out liveConfidence);
Check(liveMatch == 2, "aceita transcrição agrupada que corresponde a até duas linhas adiante");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "uma conversa qualquer sem relação", out liveConfidence);
Check(liveMatch == -1, "rejeita transcrição sem correspondência");


Check(BibleReferenceParser.TryParse("João 3:16") == "João 3:16", "referência numérica João 3:16");
Check(BibleReferenceParser.TryParse("João capítulo três, versículo dezesseis") == "João 3:16", "referência falada por extenso");
Check(BibleReferenceParser.TryParse("João capítulo 3 versículo 16") == "João 3:16", "referência falada com números");
Check(BibleReferenceParser.TryParse("João capítulo 3 versículo dezesseis") == "João 3:16", "capítulo numérico e versículo falado");
Check(BibleReferenceParser.TryParse("primeiro Samuel capítulo dois versículo quatro") == "1 Samuel 2:4", "livro com ordinal falado");
Check(BibleReferenceParser.TryParse("Salmos vinte e três") == "Salmos 23", "capítulo com número composto");
Check(BibleReferenceParser.TryParse("uma conversa sem referência") is null, "rejeita fala sem livro bíblico");
Check(BibleReferenceParser.TryParse("João 0:16") is null, "rejeita capítulo inválido");

// Recuperação quando o reconhecimento perde frases e planejamento dos tempos salvos.
var longLyrics = new[]
{
    "Grandes coisas fez o Senhor por nós", "Estamos alegres com a sua bondade",
    "Meu coração canta louvores ao Rei", "Rios de paz inundam a minha alma",
    "Sobre a rocha firmei os meus passos", "Nenhuma sombra pode me separar",
    "Aleluia aleluia ao Cordeiro de Deus", "Em toda a terra ressoa seu nome"
};
liveMatch = LiveLyricsMatcher.FindNextLine(longLyrics, 0, "Sobre a rocha firmei os meus passos", out liveConfidence);
Check(liveMatch == -1, "janela normal não salta para uma frase distante");
liveMatch = LiveLyricsMatcher.FindNextLine(longLyrics, 0, "Sobre a rocha firmei os meus passos", out liveConfidence, 0.78, 12);
Check(liveMatch == 4 && liveConfidence >= 0.85, "janela ampliada recupera frase distante com alta confiança");
liveMatch = LiveLyricsMatcher.FindNextLine(longLyrics, 0, "conversa sem relação nenhuma", out liveConfidence, 0.78, 12);
Check(liveMatch == -1, "janela ampliada ainda rejeita ruído");

var planSingle = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 0, null, 12.5);
Check(planSingle.Count == 1 && planSingle[0].Text == longLyrics[0] && Math.Abs(planSingle[0].Seconds - 12.5) < 1e-9,
    "primeira frase reconhecida gera uma marca no tempo reconhecido");

var planSkip = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 1, 3, 10.0, 20.0);
Check(planSkip.Count == 3 && planSkip[0].Text == longLyrics[1] && planSkip[1].Text == longLyrics[2] && planSkip[2].Text == longLyrics[3],
    "frases puladas continuam na letra sincronizada, em ordem");
Check(planSkip[0].Seconds > 10.0 && planSkip[0].Seconds < planSkip[1].Seconds && planSkip[1].Seconds < planSkip[2].Seconds && Math.Abs(planSkip[2].Seconds - 20.0) < 1e-9,
    "tempos das frases puladas ficam entre a marca anterior e a reconhecida");

var planBehind = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 1, 1, 30.0, 5.0);
Check(planBehind.Count == 1 && planBehind[0].Seconds > 30.0, "tempo nunca recua em relação à última marca");

var planMidSong = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 5, null, 80.0);
Check(planMidSong.Count == 1 && planMidSong[0].Text == longLyrics[5],
    "música iniciada no meio não inventa tempos para frases não ouvidas");

var planLeading = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 2, null, 8.0);
Check(planLeading.Count == 3 && planLeading[0].Seconds >= 0 && planLeading[0].Seconds < planLeading[1].Seconds && planLeading[1].Seconds < planLeading[2].Seconds,
    "poucas frases iniciais perdidas recebem tempos estimados antes da reconhecida");

Check(AutoSyncPlanner.CreateCuesForMatch(longLyrics, 3, 1, null, 5.0).Count == 0, "índice anterior ao esperado não gera marcas");
Check(AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 99, null, 5.0).Count == 0, "índice inexistente não gera marcas");

// Referências bíblicas digitadas na Central Bíblica.
Check(BibleReferenceParser.TryParse("Jo 3:16") == "João 3:16", "Jo (sem acento) é a abreviação de João, não de Jó");
Check(BibleReferenceParser.TryParse("Jó 1:1") == "Jó 1:1", "Jó com acento continua sendo o livro de Jó");
Check(BibleReferenceParser.TryParse("1 jo 3:16") == "1 João 3:16", "1 Jo com espaço é 1 João");
Check(BibleReferenceParser.TryParse("1 João 4:8") == "1 João 4:8", "1 João não é confundido com João");
Check(BibleReferenceParser.TryParse("primeiro joão 4:8") == "1 João 4:8", "primeiro João falado");
Check(BibleReferenceParser.TryParse("1Co 13:4-7") == "1 Coríntios 13:4-7", "intervalo de versículos com abreviação");
Check(BibleReferenceParser.TryParse("João 3:16 ao 18") == "João 3:16-18", "intervalo falado com 'ao'");
Check(BibleReferenceParser.TryParse("Sl 23") == "Salmos 23", "abreviação Sl");
Check(BibleReferenceParser.TryParse("Cânticos 2") == "Cantares 2", "Cânticos é Cantares");
Check(BibleReferenceParser.TryParse("abram na bíblia em joão capítulo 3 versículo 16") == "João 3:16", "frase falada com palavras antes do livro");
Check(BibleReferenceParser.TryParse("Obadias 2") is null, "capítulo inexistente no livro é recusado");
Check(BibleReferenceParser.TryParse("Salmos 151") is null, "Salmos tem 150 capítulos");
var bookOnly = BibleReferenceParser.TryParseReference("Gênesis", allowBookOnly: true);
Check(bookOnly is not null && bookOnly.Chapter == 1 && bookOnly.VerseStart is null, "livro sem capítulo abre o capítulo 1");
Check(BibleReferenceParser.TryParseReference("Gênesis") is null, "sem permissão, livro sem capítulo não é referência");
Check(BibleReferenceParser.Books.Count == 66 && BibleReferenceParser.Books.Sum(b => b.Chapters) == 1189, "66 livros e 1189 capítulos");

// Referências bíblicas ditas ao microfone (números por extenso).
Check(VoiceBibleReferenceParser.TryParse("João três dezesseis")?.ToString() == "João 3:16", "voz: João três dezesseis");
Check(VoiceBibleReferenceParser.TryParse("Abra em Salmos vinte e três")?.ToString() == "Salmos 23", "voz: Salmos vinte e três (só capítulo)");
Check(VoiceBibleReferenceParser.TryParse("Romanos oito vinte e oito")?.ToString() == "Romanos 8:28", "voz: Romanos oito vinte e oito");
Check(VoiceBibleReferenceParser.TryParse("Gênesis um um")?.ToString() == "Gênesis 1:1", "voz: Gênesis um um");
Check(VoiceBibleReferenceParser.TryParse("1 Coríntios 13 versículo 4 ao 7")?.ToString() == "1 Coríntios 13:4-7", "voz: intervalo com versículo");
Check(VoiceBibleReferenceParser.TryParse("João 3:16.")?.ToString() == "João 3:16", "voz: texto já em dígitos com ponto final");
Check(VoiceBibleReferenceParser.TryParse("Salmos cento e dezenove cento e cinco")?.ToString() == "Salmos 119:105", "voz: cento e dezenove / cento e cinco");
Check(VoiceBibleReferenceParser.TryParse("Obrigado por assistir") is null, "voz: frase sem livro é recusada");
Check(VoiceBibleReferenceParser.TryParse("   ") is null, "voz: silêncio é recusado");
Check(VoiceBibleReferenceParser.ConvertNumberWords("vinte e um") == "21", "números por extenso: vinte e um");

// Marcação manual por toque (uma marca por estrofe).
var stanzas = TapSyncPlanner.SplitStanzas("a1\na2\n\nb1\nb2\nb3\n\n\nc1");
Check(stanzas.Count == 3 && stanzas[0].Count == 2 && stanzas[1].Count == 3 && stanzas[2].Count == 1, "estrofes separadas por linha em branco");
var noBlank = TapSyncPlanner.SplitStanzas(string.Join("\n", Enumerable.Range(1, 9).Select(i => "linha " + i)));
Check(noBlank.Count == 3 && noBlank[0].Count == 4 && noBlank[2].Count == 1, "sem linha em branco: grupos de 4 linhas");
Check(TapSyncPlanner.SplitStanzas("  \n ").Count == 0, "letra vazia não gera estrofes");

var tapCues = TapSyncPlanner.BuildCues(stanzas, new[] { 10d, 20d, 40d });
Check(tapCues.Count == 6, "uma frase por linha da letra");
Check(tapCues[0].Seconds == 10d && tapCues[2].Seconds == 20d && tapCues[5].Seconds == 40d, "primeira linha de cada estrofe usa o instante do toque");
Check(tapCues.Zip(tapCues.Skip(1), (x, y) => y.Seconds > x.Seconds).All(ok => ok), "tempos estritamente crescentes");
Check(tapCues[1].Seconds > 10d && tapCues[1].Seconds < 20d, "linha interna fica entre dois toques");
var partialTap = TapSyncPlanner.BuildCues(stanzas, new[] { 5d, 15d });
Check(partialTap.Count == 5 && partialTap[^1].Text == "b3", "estrofes sem toque ficam de fora");
Check(TapSyncPlanner.LinesBefore(stanzas, 2) == 5, "linhas antes da estrofe 3");
Check(CueTimeline.BuildProjectionBlock(tapCues, TapSyncPlanner.LinesBefore(stanzas, 1), 4) == string.Join(Environment.NewLine, new[] { "a1", "a2", "b1", "b2" }), "projeção da estrofe usa o bloco rolante já existente");

// Pedidos por WhatsApp (pessoa, grupo, exportação e cópia do WhatsApp Web).
var android = "19/11/2026 20:15 - Maria: Conjunto: Jovens\n1. Santo - https://youtu.be/abcdefghijk\n19/11/2026 20:16 - Joao: Grande é o Senhor https://www.youtube.com/watch?v=12345678901\n19/11/2026 20:17 - Ana: oi pessoal";
var chat = SongRequestStore.MessagesToJson(android);
Check(chat.Count == 2, "grupo: só mensagens com link viram pedido");
Check(chat[0].Contains("Jovens") && chat[1].Contains("Joao"), "grupo: 'Conjunto:' vale; sem ele o remetente vira o grupo");
var ios = "[19/11/2026 20:15:10] Pedro: 1. Aleluia - https://youtu.be/abcdefghijk";
Check(SongRequestStore.MessagesToJson(ios).Count == 1, "grupo: formato do iPhone");
var web = "[20:15, 19/11/2026] Lia: Hosana https://youtu.be/abcdefghijk";
Check(SongRequestStore.MessagesToJson(web).Count == 1, "grupo: formato do WhatsApp Web");
Check(SongRequestStore.LooksLikeRequest(web) && SongRequestStore.LooksLikeRequest("Conjunto: X\nhttps://youtu.be/abcdefghijk"), "área de transferência: reconhece pedido");
Check(!SongRequestStore.LooksLikeRequest("https://youtu.be/abcdefghijk") && !SongRequestStore.LooksLikeRequest("bom dia"), "área de transferência: link solto é ignorado");
var token = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("{\"grupo\":\"\",\"itens\":[{\"nome\":\"A\",\"link\":\"https://youtu.be/abcdefghijk\"}]}"));
Check(SongRequestStore.MessagesToJson("[19/11/2026 20:15:10] Rui: 🎵 Pedido\n#LYRA:" + token)[0].Contains("Rui"), "formulário: remetente preenche o grupo vazio");
Check(WhatsAppSettings.NormalizeGroupLink("veja https://chat.whatsapp.com/AbCdEfGhIjKlMn?x=1") == "https://chat.whatsapp.com/AbCdEfGhIjKlMn" && WhatsAppSettings.NormalizeGroupLink("https://exemplo.com/x") == "", "link de convite do grupo");

// Prévia de letra da próxima música.
Check(LyricsPreviewService.CleanTitle("Eliã Oliveira - Reconstrução (Clipe Oficial) [HD]") == "Eliã Oliveira - Reconstrução", "prévia: título limpo");
Check(LyricsPreviewService.BuildQueries("Reconstrução - Eliã Oliveira (Ao Vivo)").SequenceEqual(new[] { "Reconstrução - Eliã Oliveira", "Reconstrução", "Eliã Oliveira" }), "prévia: consultas com cada parte do título");
Check(LyricsPreviewService.Normalize("Reconstrução!") == "reconstrucao", "prévia: normalização sem acentos");
Check(LyricsPreviewService.LrcTextLines("[00:12.30] Primeira linha\n[00:20.00][00:40.00]Refrão\n[00:50.00]").SequenceEqual(new[] { "Primeira linha", "Refrão" }), "prévia: tira tempos do .lrc");
var catalog = System.Text.Json.JsonDocument.Parse("""
[{"trackName":"Deus","artistName":"Outro","plainLyrics":"x\ny\nz\nw"},
 {"trackName":"Reconstrução","artistName":"Eliã Oliveira","plainLyrics":"texto\nsem tempos\na\nb"},
 {"trackName":"Reconstrução","artistName":"Eliã Oliveira","syncedLyrics":"[00:10.00] Nada mais\n[00:15.00] Resta"}]
""").RootElement.EnumerateArray().Select(e => e.Clone()).ToList();
var picked = LyricsPreviewService.Pick(catalog, "Reconstrução - Eliã Oliveira (Clipe Oficial)", "Eliã Oliveira");
Check(picked.Availability == LyricsAvailability.Synced && picked.ArtistMatches && picked.Preview.StartsWith("Nada mais"), "prévia: prefere letra sincronizada e mostra as primeiras linhas");
Check(LyricsPreviewService.Pick(catalog, "Deus é fiel - Banda", "Canal").Availability == LyricsAvailability.NotFound, "prévia: nome curto dentro de outro título não conta");
Check(LyricsPreviewService.Pick(new System.Text.Json.JsonElement[0], "Qualquer", "x").Availability == LyricsAvailability.NotFound, "prévia: sem resultados = não encontrada");

var lrcCues = LyricsPreviewService.ParseLrc("[ti:x]\n[00:12.30] A\n[01:05.5][02:00.0] B\n[03:00.00]");
Check(lrcCues.Count == 3 && lrcCues[0].Text == "A" && Math.Abs(lrcCues[1].Seconds - 65.5) < 0.001 && lrcCues[2].Seconds == 120, "prévia: .lrc vira frases com tempo (várias marcas por linha)");
Check(picked.Cues.Count == 2 && picked.PlainText == "Nada mais\nResta", "prévia: escolha guarda frases e texto completo para confirmar");
var byNames = LyricsPreviewService.Pick(catalog, "Reconstrução - Eliã Oliveira", "Eliã Oliveira");
Check(byNames.Availability == LyricsAvailability.Synced && byNames.ArtistMatches, "prévia: busca por música e autor digitados");

// Pedidos pela internet (Cloudflare).
Check(WhatsAppSettings.NormalizeCloudUrl("x.workers.dev/pedido?a=1") == "https://x.workers.dev", "nuvem: endereço sem caminho");
Check(WhatsAppSettings.NormalizeCloudUrl("http://x.workers.dev") == "" && WhatsAppSettings.NormalizeCloudUrl("https://x\"y.dev") == "", "nuvem: só https e nome simples");
Check(WhatsAppSettings.NewToken().Length == 24, "nuvem: senha gerada");
var cloudCfg = new WhatsAppSettings { CloudUrl = "https://x.workers.dev", CloudToken = "SEGREDOSEGREDO1234", Number = "5582999999999" };
var cloudForm = OfflineRequestForm.Build(cloudCfg, cloudCfg.SendUrl);
Check(cloudForm.Contains("method=\"post\" action=\"https://x.workers.dev/enviar\"") && cloudForm.Contains("SEND='https://x.workers.dev/enviar'"), "nuvem: formulário envia ao serviço, com e sem JavaScript");
Check(!cloudForm.Contains("SEGREDO"), "nuvem: a senha nunca vai no formulário");
Check(OfflineRequestForm.Build(cloudCfg).Contains("method=\"get\""), "formulário sem nuvem continua indo ao WhatsApp");
var workerCode = CloudWorker.Build(cloudCfg);
Check(workerCode.Contains("env.PEDIDOS") && workerCode.Contains("ADMIN_TOKEN") && workerCode.Contains("const PAGE = \"") && !workerCode.Contains("SEGREDO"), "nuvem: código do serviço traz a página e não traz a senha");

var numbered = SongRequestStore.MessagesToJson("Conjunto: J\n1. 10.000 Razões - https://youtu.be/abcdefghijk\n2) Santo https://youtu.be/bbbbbbbbbbb\n- 40 dias https://youtu.be/ccccccccccc");
Check(numbered.Count == 1 && numbered[0].Contains("10.000 Raz") && numbered[0].Contains("\"Santo\"") && numbered[0].Contains("40 dias"), "pedido: tira só a numeração da lista, não números que fazem parte do nome");

// Intérprete e título da música a partir do título/canal do vídeo; limpeza de letra copiada.
var nameA = TrackTitleParser.Parse("Eliã Oliveira - Reconstrução (Clipe Oficial)", "Eliã Oliveira");
Check(nameA.Track == "Reconstrução" && nameA.Artist == "Eliã Oliveira" && nameA.Confident, "nomes: intérprete = canal");
var nameB = TrackTitleParser.Parse("Fernandinho - Santo (Ao Vivo)", "Som Gospel Playback");
Check(nameB.Track == "Santo" && nameB.Artist == "Fernandinho" && !nameB.Confident && nameB.PartA == "Fernandinho", "nomes: canal de playback não vira intérprete; ordem a confirmar");
var nameC = TrackTitleParser.Parse("Santo - Fernandinho", "Canal X", new[] { "Fernandinho" });
Check(nameC.Track == "Santo" && nameC.Artist == "Fernandinho" && nameC.Confident, "nomes: intérprete conhecido resolve a ordem invertida");
var nameD = TrackTitleParser.Parse("Grande é o Senhor (Legendado)", "Adhemar de Campos - Topic");
Check(nameD.Track == "Grande é o Senhor" && nameD.Artist == "Adhemar de Campos", "nomes: título único + canal Topic");
Check(TrackTitleParser.LooksUncorrected("Fernandinho - Santo (Ao Vivo)", "x") && !TrackTitleParser.LooksUncorrected("Rei dos Reis", "Aline - Rei dos Reis"), "nomes: só corrige o que ainda é o título inteiro");
Check(LyricsTextCleaner.Clean("[Refrão]\nC G Am\nSanto, santo\n\n\nSenhor (2x)\nCompositor: X\n© 2020").Replace("\r", "") == "Santo, santo\n\nSenhor", "letra: tira rótulos, cifras, créditos e marcas de repetição");
Check(!LyricsTextCleaner.LooksLikeLyrics("https://youtu.be/abcdefghijk") && LyricsTextCleaner.LooksLikeLyrics("Santo, santo, santo\nSenhor Deus todo-poderoso\nA terra e o céu cheios estão\nDa tua glória, Senhor"), "letra: link não parece letra");

// Rascunho de tempos, nomes com "tom abaixo"/feat. e busca tolerante por nomes.
var estimated = TapSyncPlanner.EstimateStarts(new List<List<string>>
{
    new() { new string('a', 40), new string('b', 40) },
    new() { new string('c', 40), new string('d', 40) },
    new() { new string('e', 80), new string('f', 80) }
}, 240);
Check(estimated.Count == 3 && Math.Abs(estimated[0] - 14.4) < 1e-9 && estimated[0] < estimated[1] && estimated[1] < estimated[2] && estimated[2] < 228, "estimativa: 1ª estrofe após 6% e estrofes crescentes dentro da música");
Check(TapSyncPlanner.EstimateStarts(new List<List<string>> { new() { "x" } }, 200, 30)[0] == 30, "estimativa: usa o instante informado como começo da 1ª estrofe");
Check(TrackTitleParser.Parse("Santo - Um Tom Abaixo", "Fernandinho").Track == "Santo" && TrackTitleParser.Parse("Santo - Dois Tons Acima", "Fernandinho").Track == "Santo", "nomes: tira \"um tom abaixo\" e \"dois tons acima\"");
Check(TrackTitleParser.Parse("Fernandinho - Santo feat. Aline Barros (Ao Vivo)", "Fernandinho").Track == "Santo", "nomes: feat. sai do título da música");
Check(TrackTitleParser.Parse("Rei dos Reis", "Hinos Cantados TV").Artist == "", "nomes: canal de hinos não vira intérprete");
var catalogItems = System.Text.Json.JsonDocument.Parse("[{\"trackName\":\"Reconstrução - Ao Vivo\",\"artistName\":\"Eliã Oliveira\",\"syncedLyrics\":\"[00:10.00] a\\n[00:20.00] b\"},{\"trackName\":\"Deus é fiel\",\"artistName\":\"Banda\",\"plainLyrics\":\"x\\ny\"}]")
    .RootElement.EnumerateArray().Select(e => e.Clone()).ToList();
Check(LyricsPreviewService.PickByNames(catalogItems, "Reconstrução", "Eliã Oliveira").Availability == LyricsAvailability.Synced, "busca por nomes: aceita sufixo \"Ao Vivo\" do catálogo");
Check(LyricsPreviewService.PickByNames(catalogItems, "Eliã Oliveira", "Reconstrução").Availability == LyricsAvailability.Synced, "busca por nomes: campos trocados também acham");
var shortName = LyricsPreviewService.PickByNames(catalogItems, "Deus", "");
Check(shortName.Availability == LyricsAvailability.NotFound && shortName.CatalogResults == 2, "busca por nomes: \"Deus\" não casa com \"Deus é fiel\" e informa os resultados");

// Texto da letra pelo Vagalume.
const string lyricsBody = "Estátuas e cofres\ne paredes pintadas\nNinguém sabe o que aconteceu\nÉ só uma criança\nque quer ser feliz e não sabe\nde onde vem a dor";
var vagalumeOk = VagalumeLyricsService.Parse("{\"type\":\"exact\",\"art\":{\"name\":\"Legião Urbana\"},\"mus\":[{\"name\":\"Pais e Filhos\",\"text\":" + System.Text.Json.JsonSerializer.Serialize(lyricsBody) + "}]}", "Pais e Filhos");
Check(vagalumeOk.Found && vagalumeOk.Artist == "Legião Urbana" && vagalumeOk.Text.Contains("Estátuas e cofres"), "vagalume: resposta exata vira texto limpo");
Check(!VagalumeLyricsService.Parse("{\"type\":\"notfound\"}", "Santo").Found && VagalumeLyricsService.Parse("{\"type\":\"song_notfound\"}", "Santo").Message.Contains("não tem"), "vagalume: música inexistente");
Check(!VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Outra Coisa\",\"text\":" + System.Text.Json.JsonSerializer.Serialize(lyricsBody) + "}]}", "Pais e Filhos").Found, "vagalume: música aproximada com outro nome é recusada");
Check(VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Pais e Filhos - Ao Vivo\",\"text\":" + System.Text.Json.JsonSerializer.Serialize(lyricsBody) + "}]}", "Pais e Filhos").Found, "vagalume: aceita o mesmo nome com sufixo");
Check(!VagalumeLyricsService.Parse("não é json", "x").Found && !VagalumeLyricsService.Parse("{\"type\":\"exact\",\"mus\":[{\"name\":\"X\",\"text\":\"curto\"}]}", "X").Found, "vagalume: resposta inválida ou texto curto");
Check(LyricsSourceSettings.SafeKey("abc-123_DEF ;'\"") == "abc-123_DEF", "vagalume: chave só com letras, números, - e _");



var modelProbePath = Path.Combine(Path.GetTempPath(), "LyravoxenWhisperModelProbe-" + Guid.NewGuid().ToString("N") + ".bin");
try
{
    await using (var modelProbe = new FileStream(modelProbePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        modelProbe.SetLength(WhisperModelManager.ExpectedBytes);
    Check(WhisperModelManager.IsInstalled(modelProbePath),
        "gerenciador Whisper: aceita somente o tamanho oficial do modelo");
    Check(Math.Abs(WhisperModelManager.CalculatePercent(WhisperModelManager.ExpectedBytes / 2) - 50) < 0.01 &&
          WhisperModelManager.CalculatePercent(0) == 0 &&
          WhisperModelManager.CalculatePercent(WhisperModelManager.ExpectedBytes * 2) == 100,
          "gerenciador Whisper: calcula progresso limitado entre 0 e 100 por cento");
    var integrityRejected = false;
    try
    {
        await WhisperModelManager.EnsureInstalledAsync(modelProbePath);
    }
    catch (InvalidDataException)
    {
        integrityRejected = true;
    }
    var quarantinedModels = Directory.GetFiles(
        Path.GetTempPath(), Path.GetFileName(modelProbePath) + ".corrupt.*");
    Check(integrityRejected && !File.Exists(modelProbePath) && quarantinedModels.Length == 1,
        "gerenciador Whisper: isola modelo com tamanho correto mas SHA-256 inválido sem reutilizá-lo");
    foreach (var quarantined in quarantinedModels) File.Delete(quarantined);
}
finally
{
    if (File.Exists(modelProbePath)) File.Delete(modelProbePath);
}

var capturedAudioHash = "";
var capturedArrangementFeatures = "";
var snapshotVideoId = "snapshot-audio-" + Guid.NewGuid().ToString("N");
var snapshotCoordinator = new AiPreparationCoordinator(1, (id, library) =>
{
    var snapshotVideo = library.SelectMany(folder => folder.Videos)
        .FirstOrDefault(video => video.VideoId == snapshotVideoId);
    capturedAudioHash = snapshotVideo?.ArrangementHash ?? "";
    capturedArrangementFeatures = snapshotVideo?.ArrangementFeatures ?? "";
    return Task.FromResult(new LyricsPreview { Availability = LyricsAvailability.NotFound });
});
await snapshotCoordinator.PrepareLyricsAsync(snapshotVideoId, new[]
{
    new LibraryFolder
    {
        Videos = new List<LibraryVideo>
        {
            new()
            {
                VideoId = snapshotVideoId,
                AudioContentHash = "sha256:persisted-audio-fingerprint",
                ArrangementHash = "chroma-v1:snapshot",
                ArrangementFeatures = "chroma-features-v1:snapshot"
            }
        }
    }
});
Check(capturedAudioHash == "chroma-v1:snapshot" &&
      capturedArrangementFeatures == "chroma-features-v1:snapshot",
    "coordinator: preserva hash e features de arranjo ao criar snapshot da biblioteca");

var fingerprintCacheProbe = Path.Combine(Path.GetTempPath(), "LyravoxenFingerprintCache-" + Guid.NewGuid().ToString("N") + ".wav");
try
{
    await File.WriteAllTextAsync(fingerprintCacheProbe, "original-audio");
    var originalInfo = new FileInfo(fingerprintCacheProbe);
    Check(LocalAudioFingerprintService.IsCacheValid(
        fingerprintCacheProbe, "sha256:v2:cached", originalInfo.Length, originalInfo.LastWriteTimeUtc.Ticks),
        "fingerprint local: reutiliza cache quando arquivo não mudou");
    await File.WriteAllTextAsync(fingerprintCacheProbe, "modified-audio-content");
    Check(!LocalAudioFingerprintService.IsCacheValid(
        fingerprintCacheProbe, "sha256:v2:cached", originalInfo.Length, originalInfo.LastWriteTimeUtc.Ticks),
        "fingerprint local: invalida cache quando arquivo muda");
    Check(!LocalAudioFingerprintService.IsCacheValid(
        fingerprintCacheProbe, "sha256:legacy", originalInfo.Length, originalInfo.LastWriteTimeUtc.Ticks),
        "fingerprint local: invalida hashes legados após atualização do algoritmo");
}
finally
{
    if (File.Exists(fingerprintCacheProbe)) File.Delete(fingerprintCacheProbe);
}

var fingerprintRoot = Path.Combine(Path.GetTempPath(), "LyravoxenAudioFingerprintTests", Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(fingerprintRoot);
try
{
    static void WriteTestTone(string path, double frequency, double gain)
    {
        var format = new NAudio.Wave.WaveFormat(16000, 16, 1);
        using var writer = new NAudio.Wave.WaveFileWriter(path, format);
        var samples = new byte[16000 * 2 * 2];
        for (var i = 0; i < 32000; i++)
        {
            var value = (short)Math.Clamp((int)Math.Round(Math.Sin(2 * Math.PI * frequency * i / 16000) * gain * short.MaxValue), short.MinValue, short.MaxValue);
            System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(samples.AsSpan(i * 2, 2), value);
        }
        writer.Write(samples, 0, samples.Length);
        writer.Flush();
    }

    static void WriteTestChordProgression(string path, double[][] chords, int secondsPerChord = 6)
    {
        const int sampleRate = 16000;
        var samples = new byte[sampleRate * secondsPerChord * chords.Length * 2];
        using var writer = new NAudio.Wave.WaveFileWriter(path, new NAudio.Wave.WaveFormat(sampleRate, 16, 1));
        var totalFrames = sampleRate * secondsPerChord * chords.Length;
        for (var i = 0; i < totalFrames; i++)
        {
            var chordIndex = Math.Min(chords.Length - 1, i / (sampleRate * secondsPerChord));
            var signal = chords[chordIndex].Sum(frequency =>
                Math.Sin(2 * Math.PI * frequency * i / sampleRate)) / Math.Max(1, chords[chordIndex].Length);
            var value = (short)Math.Clamp((int)Math.Round(signal * 0.55 * short.MaxValue),
                short.MinValue, short.MaxValue);
            System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(samples.AsSpan(i * 2, 2), value);
        }
        writer.Write(samples, 0, samples.Length);
        writer.Flush();
    }

    static void WriteTestChordProgressionVariable(string path, double[][] chords, int[] secondsPerChord)
    {
        const int sampleRate = 16000;
        if (chords.Length != secondsPerChord.Length) throw new ArgumentException("Chord durations must match the progression.");
        var totalFrames = sampleRate * secondsPerChord.Sum();
        var samples = new byte[totalFrames * 2];
        using var writer = new NAudio.Wave.WaveFileWriter(path, new NAudio.Wave.WaveFormat(sampleRate, 16, 1));
        var frameOffset = 0;
        for (var chordIndex = 0; chordIndex < chords.Length; chordIndex++)
        {
            var chordFrames = sampleRate * secondsPerChord[chordIndex];
            for (var localFrame = 0; localFrame < chordFrames; localFrame++)
            {
                var frame = frameOffset + localFrame;
                var signal = chords[chordIndex].Sum(frequency =>
                    Math.Sin(2 * Math.PI * frequency * frame / sampleRate)) / Math.Max(1, chords[chordIndex].Length);
                var value = (short)Math.Clamp((int)Math.Round(signal * 0.55 * short.MaxValue),
                    short.MinValue, short.MaxValue);
                System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(samples.AsSpan(frame * 2, 2), value);
            }
            frameOffset += chordFrames;
        }
        writer.Write(samples, 0, samples.Length);
        writer.Flush();
    }

    static void WriteTestChord(string path, double[] frequencies)
    {
        var format = new NAudio.Wave.WaveFormat(16000, 16, 1);
        using var writer = new NAudio.Wave.WaveFileWriter(path, format);
        var samples = new byte[16000 * 2 * 2];
        for (var i = 0; i < 32000; i++)
        {
            var signal = frequencies.Sum(frequency => Math.Sin(2 * Math.PI * frequency * i / 16000)) /
                         Math.Max(1, frequencies.Length);
            var value = (short)Math.Clamp((int)Math.Round(signal * 0.55 * short.MaxValue),
                short.MinValue, short.MaxValue);
            System.Buffers.Binary.BinaryPrimitives.WriteInt16LittleEndian(samples.AsSpan(i * 2, 2), value);
        }
        writer.Write(samples, 0, samples.Length);
        writer.Flush();
    }

    var toneA = Path.Combine(fingerprintRoot, "tone-a.wav");
    var toneB = Path.Combine(fingerprintRoot, "tone-b.wav");
    var toneDifferent = Path.Combine(fingerprintRoot, "tone-different.wav");
    WriteTestTone(toneA, 440, 0.55);
    WriteTestTone(toneB, 440, 0.9);
    WriteTestTone(toneDifferent, 523.25, 0.55);
    var chordCMajor = Path.Combine(fingerprintRoot, "chord-c-major.wav");
    var chordGMajor = Path.Combine(fingerprintRoot, "chord-g-major.wav");
    var chordCMinor = Path.Combine(fingerprintRoot, "chord-c-minor.wav");
    WriteTestChord(chordCMajor, new[] { 261.63, 329.63, 392.00 });
    WriteTestChord(chordGMajor, new[] { 196.00, 246.94, 293.66 });
    WriteTestChord(chordCMinor, new[] { 261.63, 311.13, 392.00 });
    var chromaCMajor = await LocalAudioFingerprintService.CreateAsync(chordCMajor);
    var chromaGMajor = await LocalAudioFingerprintService.CreateAsync(chordGMajor);
    var chromaCMinor = await LocalAudioFingerprintService.CreateAsync(chordCMinor);
    var progressionCToF = Path.Combine(fingerprintRoot, "progression-c-f.wav");
    var progressionGToC = Path.Combine(fingerprintRoot, "progression-g-c.wav");
    var progressionFToC = Path.Combine(fingerprintRoot, "progression-f-c.wav");
    var progressionCToFSlow = Path.Combine(fingerprintRoot, "progression-c-f-slow.wav");
    var progressionCToFTempoShift = Path.Combine(fingerprintRoot, "progression-c-f-tempo-shift.wav");
    var progressionCToFGAm = Path.Combine(fingerprintRoot, "progression-c-f-g-am.wav");
    var progressionCToFAmCut = Path.Combine(fingerprintRoot, "progression-c-f-am-cut.wav");
    WriteTestChordProgression(progressionCToF, new[]
    {
        new[] { 261.63, 329.63, 392.00 }, new[] { 349.23, 440.00, 523.25 }
    });
    WriteTestChordProgression(progressionGToC, new[]
    {
        new[] { 392.00, 493.88, 587.33 }, new[] { 261.63, 329.63, 392.00 }
    });
    WriteTestChordProgression(progressionFToC, new[]
    {
        new[] { 349.23, 440.00, 523.25 }, new[] { 261.63, 329.63, 392.00 }
    });
    WriteTestChordProgression(progressionCToFSlow, new[]
    {
        new[] { 261.63, 329.63, 392.00 }, new[] { 349.23, 440.00, 523.25 }
    }, secondsPerChord: 7);
    WriteTestChordProgressionVariable(progressionCToFTempoShift, new[]
    {
        new[] { 261.63, 329.63, 392.00 }, new[] { 349.23, 440.00, 523.25 }
    }, new[] { 3, 9 });
    WriteTestChordProgressionVariable(progressionCToFGAm, new[]
    {
        new[] { 261.63, 329.63, 392.00 }, new[] { 349.23, 440.00, 523.25 },
        new[] { 392.00, 493.88, 587.33 }, new[] { 440.00, 523.25, 659.25 }
    }, new[] { 6, 6, 6, 6 });
    WriteTestChordProgressionVariable(progressionCToFAmCut, new[]
    {
        new[] { 261.63, 329.63, 392.00 }, new[] { 349.23, 440.00, 523.25 },
        new[] { 440.00, 523.25, 659.25 }
    }, new[] { 6, 6, 6 });
    var sequenceOriginal = await LocalAudioFingerprintService.CreateAsync(progressionCToF);
    var sequenceTransposed = await LocalAudioFingerprintService.CreateAsync(progressionGToC);
    var sequenceReversed = await LocalAudioFingerprintService.CreateAsync(progressionFToC);
    var sequenceSlower = await LocalAudioFingerprintService.CreateAsync(progressionCToFSlow);
    var sequenceTempoShifted = await LocalAudioFingerprintService.CreateAsync(progressionCToFTempoShift);
    var sequenceWithSection = await LocalAudioFingerprintService.CreateAsync(progressionCToFGAm);
    var sequenceWithSectionCut = await LocalAudioFingerprintService.CreateAsync(progressionCToFAmCut);
    Check(sequenceOriginal.ArrangementHash == sequenceTransposed.ArrangementHash,
        "fingerprint temporal: mantém assinatura ao transpor progressão harmônica");
    Check(sequenceOriginal.ArrangementHash != sequenceReversed.ArrangementHash,
        "fingerprint temporal: distingue ordem diferente de acordes");
    Check(sequenceOriginal.ArrangementHash == sequenceSlower.ArrangementHash,
        "fingerprint temporal: tolera mudança uniforme de andamento/duração");
    Check(LocalAudioFingerprintService.CompareArrangementFeatures(
              sequenceOriginal.ArrangementFeatures, sequenceTransposed.ArrangementFeatures) >= 0.82,
        "fingerprint DTW: reconhece progressão transposta como candidata de mesmo arranjo");
    Check(LocalAudioFingerprintService.CompareArrangementFeatures(
              sequenceOriginal.ArrangementFeatures, sequenceTempoShifted.ArrangementFeatures) >= 0.82,
        "fingerprint DTW: tolera mudança local de andamento entre seções");
    Check(LocalAudioFingerprintService.CompareArrangementFeatures(
              sequenceOriginal.ArrangementFeatures, sequenceReversed.ArrangementFeatures) < 0.75,
        "fingerprint DTW: rejeita ordem harmônica invertida como candidato forte");
    Check(LocalAudioFingerprintService.CompareArrangementFeatures(
              sequenceWithSection.ArrangementFeatures, sequenceWithSectionCut.ArrangementFeatures) >= 0.75,
        "fingerprint DTW: mantém candidato quando uma seção intermediária é removida");
    Check(!string.IsNullOrWhiteSpace(chromaCMajor.ArrangementHash) &&
          chromaCMajor.ArrangementHash == chromaGMajor.ArrangementHash,
          "fingerprint de arranjo: reconhece perfil harmônico equivalente transposto");
    Check(chromaCMajor.ArrangementHash != chromaCMinor.ArrangementHash,
          "fingerprint de arranjo: diferencia distribuição harmônica maior e menor");
    var silentTone = Path.Combine(fingerprintRoot, "silent.wav");
    WriteTestTone(silentTone, 0, 0.55);
    var temporarySpoolsBefore = Directory.GetFiles(
        Path.GetTempPath(), "lyravoxen-fingerprint-*.tmp").Length;
    var silentAudioRejected = false;
    try
    {
        await LocalAudioFingerprintService.CreateAsync(silentTone);
    }
    catch (InvalidDataException)
    {
        silentAudioRejected = true;
    }
    var temporarySpoolsAfter = Directory.GetFiles(
        Path.GetTempPath(), "lyravoxen-fingerprint-*.tmp").Length;
    Check(silentAudioRejected && temporarySpoolsAfter == temporarySpoolsBefore,
        "fingerprint local: rejeita áudio silencioso e limpa o arquivo temporário");

    var fpA = await LocalAudioFingerprintService.CreateAsync(toneA, "Teste", "Artista");
    var fpB = await LocalAudioFingerprintService.CreateAsync(toneB, "Teste", "Artista");
    var fpDifferent = await LocalAudioFingerprintService.CreateAsync(toneDifferent);
    Check(fpA.AudioContentHash.StartsWith("sha256:") &&
          fpA.AudioContentHash == fpB.AudioContentHash,
          "fingerprint local: normaliza ganho e identifica o mesmo conteúdo");
    Check(fpA.AudioContentHash != fpDifferent.AudioContentHash,
          "fingerprint local: áudio diferente gera identidade diferente");
    Check(fpA.DurationSeconds > 1.9 && fpA.DurationSeconds < 2.1,
          "fingerprint local: preserva duração aproximada");
    var fingerprintLibraryVideo = new LibraryVideo
    {
        IsOffline = true, LocalPath = progressionCToF, TrackName = "Teste", Artist = "Artista"
    };
    var ensuredHash = await LocalAudioFingerprintService.EnsureFingerprintAsync(fingerprintLibraryVideo);
    Check(ensuredHash == sequenceOriginal.AudioContentHash &&
          fingerprintLibraryVideo.AudioContentHashFileLength == new FileInfo(progressionCToF).Length &&
          fingerprintLibraryVideo.AudioContentHashLastWriteUtcTicks == new FileInfo(progressionCToF).LastWriteTimeUtc.Ticks &&
          !string.IsNullOrWhiteSpace(fingerprintLibraryVideo.ArrangementHash) &&
          fingerprintLibraryVideo.ArrangementFeatures.StartsWith("chroma-features-v1:", StringComparison.Ordinal),
          "fingerprint local: grava hash e metadados no registro da biblioteca");

    var localProfileDirectory = Path.Combine(fingerprintRoot, "local-profiles");
    Directory.CreateDirectory(localProfileDirectory);
    fingerprintLibraryVideo.FullLyrics = "Letra local de teste";
    var localValidatedProfile = new SyncProfile
    {
        ProfileId = Guid.NewGuid().ToString("N"),
        CompositionKey = SyncProfileStore.BuildCompositionKey("Teste", "Artista", ""),
        ArrangementFingerprint = ensuredHash,
        ArrangementSignature = fingerprintLibraryVideo.ArrangementFeatures,
        LyricsRevision = SyncProfileStore.ComputeLyricsRevision(fingerprintLibraryVideo.FullLyrics),
        Status = SyncProfileStatus.Validated,
        Confidence = 0.97,
        Words = new List<WordCue> { new() { StartSeconds = 0.2, EndSeconds = 0.6, Text = "Letra" } }
    };
    await SyncProfileStore.SaveAsync(localProfileDirectory, localValidatedProfile);
    var transposedCandidateProfile = new SyncProfile
    {
        ProfileId = Guid.NewGuid().ToString("N"),
        CompositionKey = localValidatedProfile.CompositionKey,
        ArrangementFingerprint = "sha256:different-exact-recording",
        ArrangementSignature = sequenceTransposed.ArrangementFeatures,
        LyricsRevision = localValidatedProfile.LyricsRevision,
        Status = SyncProfileStatus.NeedsReview,
        Confidence = 0.91,
        Words = new List<WordCue> { new() { StartSeconds = 0.3, EndSeconds = 0.7, Text = "Letra" } }
    };
    await SyncProfileStore.SaveAsync(localProfileDirectory, transposedCandidateProfile);
    var localCoordinator = new AiPreparationCoordinator(1);
    var localPreparation = await localCoordinator.PrepareLocalAudioAsync(
        fingerprintLibraryVideo, AiPreparationPriority.CurrentPlayback, localProfileDirectory);
    Check(localPreparation.AudioFingerprint == ensuredHash &&
          localPreparation.ExactValidatedProfile?.ProfileId == localValidatedProfile.ProfileId &&
          localPreparation.ArrangementCandidates.Any(profile => profile.ProfileId == transposedCandidateProfile.ProfileId) &&
          localCoordinator.StatusFeed.Snapshot().Single().Stage == AiPreparationStage.Ready,
          "coordenador compartilhado: prepara áudio local e recupera perfil Validated exato");
}
finally
{
    if (Directory.Exists(fingerprintRoot)) Directory.Delete(fingerprintRoot, recursive: true);
}

var statusFeed = new AiPreparationStatusFeed();
var statusEvents = new List<AiPreparationStatus>();
statusFeed.Changed += (_, args) => statusEvents.Add(args.Status);
var queuedStatus = new AiPreparationStatus(
    "1:status-video", "status-video", AiPreparationMode.Hybrid,
    AiPreparationPriority.NextTrack, AiPreparationStage.Queued, DateTime.UtcNow);
var readyStatus = queuedStatus with { Stage = AiPreparationStage.Ready, UpdatedAtUtc = DateTime.UtcNow.AddSeconds(1) };
statusFeed.Publish(queuedStatus);
statusFeed.Publish(readyStatus);
Check(statusEvents.Count == 2 && statusEvents[0].Stage == AiPreparationStage.Queued &&
      statusEvents[1].Stage == AiPreparationStage.Ready,
      "status feed: publica transições ordenadas");
Check(statusFeed.Snapshot().Count == 1 && statusFeed.Snapshot()[0].Stage == AiPreparationStage.Ready,
      "status feed: snapshot mantém o último estado");
statusFeed.Remove("1:status-video");
Check(statusFeed.Snapshot().Count == 0, "status feed: remove estado concluído");

var wordAlignment = WordCueAligner.AlignLine("Santo, Senhor!", new[]
{
    new WordCue { StartSeconds = 1.1, EndSeconds = 1.4, Text = "Santo," },
    new WordCue { StartSeconds = 1.5, EndSeconds = 1.9, Text = "Senhor!" }
});
Check(wordAlignment.Confidence == 1 && wordAlignment.Cues.Count == 2 &&
      wordAlignment.Cues[1].StartSeconds == 1.5 && wordAlignment.Cues[1].Text == "Senhor",
      "alinhador de palavras: preserva tempos dos tokens e normaliza pontuação");
var fuzzyWordAlignment = WordCueAligner.AlignLine("Aleluia", new[]
{
    new WordCue { StartSeconds = 2.1, EndSeconds = 2.8, Text = "Aleluiah" }
});
Check(fuzzyWordAlignment.MatchedWordCount == 1 &&
      Math.Abs(fuzzyWordAlignment.Confidence - 0.875) < 1e-9 &&
      fuzzyWordAlignment.Cues[0].StartSeconds == 2.1,
      "alinhador de palavras: aceita erro pequeno de reconhecimento sem alterar o tempo do áudio");
Check(Math.Abs(fuzzyWordAlignment.Cues[0].Confidence - 0.875) < 1e-9 &&
      wordAlignment.Cues.All(word => word.Confidence == 1),
      "alinhador de palavras: registra confiança individual de cada palavra");
var unsafeFuzzyWordAlignment = WordCueAligner.AlignLine("Santo", new[]
{
    new WordCue { StartSeconds = 2.1, EndSeconds = 2.8, Text = "Santa" }
});
Check(unsafeFuzzyWordAlignment.MatchedWordCount == 0,
      "alinhador de palavras: rejeita semelhança fonética ambígua");

var playbackWords = new List<WordCue>
{
    new() { StartSeconds = 1.0, EndSeconds = 1.5, Text = "Santo" },
    new() { StartSeconds = 1.5, EndSeconds = 2.0, Text = "Senhor" }
};
Check(WordCuePlaybackClock.FindActiveWord(playbackWords, 1.2)?.Text == "Santo" &&
      WordCuePlaybackClock.FindActiveWord(playbackWords, 1.5)?.Text == "Senhor" &&
      WordCuePlaybackClock.FindActiveWord(playbackWords, 2.0) is null &&
      WordCuePlaybackClock.FindActiveWord(playbackWords, 1.2)?.Text == "Santo",
      "relógio de palavras: limites, pausa e seek para trás usam tempo absoluto");

var partialWordAlignment = WordCueAligner.AlignLine("Santo, poderoso Senhor!", new[]
{
    new WordCue { StartSeconds = 1.1, EndSeconds = 1.4, Text = "Santo" },
    new WordCue { StartSeconds = 1.5, EndSeconds = 1.9, Text = "Senhor" }
});
Check(partialWordAlignment.MatchedWordCount == 2 && partialWordAlignment.ExpectedWordCount == 3 &&
      Math.Abs(partialWordAlignment.Confidence - 2d / 3d) < 1e-9,
      "alinhador de palavras: mantém confiança parcial sem inventar tempo ausente");

var validatedProfile = new SyncProfile
{
    CompositionKey = "louvor exemplo|interprete",
    ArrangementFingerprint = "audio-hash-001",
    LyricsRevision = "lyrics-v3",
    Status = SyncProfileStatus.Validated,
    Confidence = 0.98,
    Words = new List<WordCue>
    {
        new() { StartSeconds = 1.0, EndSeconds = 1.3, Text = "Santo" },
        new() { StartSeconds = 1.4, EndSeconds = 1.8, Text = "Senhor." }
    }
};
var safeApply = ValidatedSyncProfileApplicator.TryCreatePhraseCues(
    validatedProfile, "Louvor Exemplo|Intérprete", "audio-hash-001", "lyrics-v3", out var appliedCues);
Check(safeApply && appliedCues.Count == 1 && appliedCues[0].Text == "Santo Senhor.",
    "perfil validado: aplica somente com composição, arranjo e revisão exatos");
Check(!ValidatedSyncProfileApplicator.TryCreatePhraseCues(
    validatedProfile, "Louvor Exemplo|Intérprete", "audio-hash-002", "lyrics-v3", out _),
    "perfil validado: rejeita fingerprint de outro arranjo");
var transposedValidatedCandidate = new SyncProfile
{
    CompositionKey = validatedProfile.CompositionKey,
    ArrangementFingerprint = "audio-hash-002",
    ArrangementSignature = "chroma-v1:similar-transposed-profile",
    LyricsRevision = validatedProfile.LyricsRevision,
    Status = SyncProfileStatus.Validated,
    Confidence = 0.98,
    Words = validatedProfile.Words.Select(word => new WordCue
    {
        StartSeconds = word.StartSeconds, EndSeconds = word.EndSeconds,
        Text = word.Text, Confidence = word.Confidence
    }).ToList()
};
Check(!ValidatedSyncProfileApplicator.TryCreatePhraseCues(
    transposedValidatedCandidate, "Louvor Exemplo|Intérprete", "audio-hash-001", "lyrics-v3", out _),
    "perfil validado: assinatura harmônica semelhante nunca substitui o fingerprint exato");
var overlappingValidatedProfile = new SyncProfile
{
    CompositionKey = validatedProfile.CompositionKey,
    ArrangementFingerprint = "audio-hash-001",
    LyricsRevision = "lyrics-v3",
    Status = SyncProfileStatus.Validated,
    Confidence = 0.98,
    Words = new List<WordCue>
    {
        new() { StartSeconds = 1.0, EndSeconds = 1.8, Text = "Santo", Confidence = 1.0 },
        new() { StartSeconds = 1.2, EndSeconds = 2.0, Text = "Senhor", Confidence = 1.0 }
    }
};
Check(!ValidatedSyncProfileApplicator.TryCreatePhraseCues(
    overlappingValidatedProfile, "Louvor Exemplo|Intérprete", "audio-hash-001", "lyrics-v3", out _),
    "perfil validado: rejeita palavras com sobreposição temporal excessiva");
var profileWithInvalidWord = new SyncProfile
{
    CompositionKey = validatedProfile.CompositionKey,
    ArrangementFingerprint = "audio-hash-001",
    LyricsRevision = "lyrics-v3",
    Status = SyncProfileStatus.Validated,
    Confidence = 0.98,
    Words = new List<WordCue>
    {
        new() { StartSeconds = 1.0, EndSeconds = 1.4, Text = "Santo", Confidence = 1.0 },
        new() { StartSeconds = 1.5, EndSeconds = 1.5, Text = "Senhor", Confidence = 1.0 }
    }
};
Check(!ValidatedSyncProfileApplicator.TryCreatePhraseCues(
    profileWithInvalidWord, "Louvor Exemplo|Intérprete", "audio-hash-001", "lyrics-v3", out _),
    "perfil validado: não descarta silenciosamente palavra com tempo inválido");
Check(!ValidatedSyncProfileApplicator.TryCreatePhraseCues(
    validatedProfile, "Louvor Exemplo|Intérprete", "audio-hash-001", "lyrics-v4", out _),
    "perfil validado: rejeita revisão diferente da letra");
validatedProfile.Status = SyncProfileStatus.NeedsReview;
Check(!ValidatedSyncProfileApplicator.TryCreatePhraseCues(
    validatedProfile, "Louvor Exemplo|Intérprete", "audio-hash-001", "lyrics-v3", out _),
    "perfil validado: rejeita perfil que exige revisão");
validatedProfile.Status = SyncProfileStatus.Validated;
validatedProfile.Confidence = 0.89;
Check(!ValidatedSyncProfileApplicator.TryCreatePhraseCues(
    validatedProfile, "Louvor Exemplo|Intérprete", "audio-hash-001", "lyrics-v3", out _),
    "perfil validado: rejeita confiança abaixo do limite seguro");
var lowWordValidatedProfile = new SyncProfile
{
    CompositionKey = "Louvor Exemplo|Intérprete",
    ArrangementFingerprint = "audio-hash-001",
    LyricsRevision = "lyrics-v3",
    Status = SyncProfileStatus.Validated,
    Confidence = 0.98,
    Words = new List<WordCue>
    {
        new() { StartSeconds = 1.0, EndSeconds = 1.3, Text = "Santo", Confidence = 0.70 }
    }
};
Check(!ValidatedSyncProfileApplicator.TryCreatePhraseCues(
    lowWordValidatedProfile, "Louvor Exemplo|Intérprete", "audio-hash-001", "lyrics-v3", out _),
    "perfil validado: rejeita confiança individual baixa de uma palavra");

Check(SyncProfileStore.ComputeLyricsRevision("linha 1\r\nlinha 2") ==
      SyncProfileStore.ComputeLyricsRevision("linha 1\nlinha 2"),
      "revisão da letra: normaliza finais de linha");
Check(SyncProfileStore.ComputeLyricsRevision("linha 1\nlinha 2") !=
      SyncProfileStore.ComputeLyricsRevision("linha 1\nlinha 3"),
      "revisão da letra: mudança textual altera hash");

var overrideCacheRoot = Path.Combine(Path.GetTempPath(), "LyravoxenCacheOverride", Guid.NewGuid().ToString("N"));
try
{
    var overrideCache = new PreparationResultCache(overrideCacheRoot, "override-engine");
    await overrideCache.SaveAsync("override-video", AiPreparationMode.Hybrid,
        new LyricsPreview
        {
            Availability = LyricsAvailability.Synced,
            GuessTrack = "Letra antiga do cache",
            PlainText = "Versão antiga"
        }, "hybrid-lookup");
    var overrideCoordinator = new AiPreparationCoordinator(1, cache: overrideCache);
    var overrideResult = await overrideCoordinator.PrepareLyricsAsync("override-video", new[]
    {
        new LibraryFolder
        {
            Videos = new List<LibraryVideo>
            {
                new()
                {
                    VideoId = "override-video", IsOffline = true, Title = "Louvor atualizado",
                    TrackName = "Louvor atualizado", FullLyrics = "Nova letra salva na biblioteca"
                }
            }
        }
    }, mode: AiPreparationMode.Hybrid);
    Check(overrideResult.Availability == LyricsAvailability.Library &&
          overrideResult.PlainText == "Nova letra salva na biblioteca",
          "cache de preparação: letra atual da biblioteca tem prioridade sobre resultado antigo");
}
finally
{
    if (Directory.Exists(overrideCacheRoot)) Directory.Delete(overrideCacheRoot, recursive: true);
}

var lifecycleCacheRoot = Path.Combine(Path.GetTempPath(), "LyravoxenLifecycleCache", Guid.NewGuid().ToString("N"));
try
{
    var lifecycleCache = new PreparationResultCache(lifecycleCacheRoot, "lifecycle-engine");
    var lifecycleStages = new System.Collections.Concurrent.ConcurrentQueue<AiPreparationStage>();
    var lifecycleCoordinator = new AiPreparationCoordinator(
        1,
        (videoId, _) => Task.FromResult(new LyricsPreview
        {
            Availability = LyricsAvailability.PlainOnly,
            PlainText = "Letra para revisão"
        }),
        cache: lifecycleCache);
    lifecycleCoordinator.StatusChanged += (_, args) => lifecycleStages.Enqueue(args.Status.Stage);
    var lifecycleResult = await lifecycleCoordinator.PrepareLyricsAsync(
        "lifecycle-video", noLibrary, mode: AiPreparationMode.Hybrid);
    Check(lifecycleResult.Availability == LyricsAvailability.PlainOnly &&
          lifecycleStages.Contains(AiPreparationStage.Identifying) &&
          lifecycleStages.Contains(AiPreparationStage.LookingUpProfile) &&
          lifecycleStages.Contains(AiPreparationStage.FindingLyrics) &&
          lifecycleStages.Contains(AiPreparationStage.Saving) &&
          lifecycleStages.Contains(AiPreparationStage.NeedsReview),
          "coordenador: publica etapas reais de identificação, perfil, letra, cache e revisão");
}
finally
{
    if (Directory.Exists(lifecycleCacheRoot)) Directory.Delete(lifecycleCacheRoot, recursive: true);
}

var externalStatusCoordinator = new AiPreparationCoordinator(1);
var externalStatuses = new System.Collections.Concurrent.ConcurrentQueue<AiPreparationStatus>();
externalStatusCoordinator.StatusChanged += (_, args) => externalStatuses.Enqueue(args.Status);
externalStatusCoordinator.PublishStatus("live-status-video", AiPreparationMode.Hybrid,
    AiPreparationStage.Aligning, "Alinhando palavras");
externalStatusCoordinator.PublishStatus("live-status-video", AiPreparationMode.Hybrid,
    AiPreparationStage.SavingProfile, "Salvando rascunho");
Check(externalStatuses.Count == 2 &&
      externalStatuses.Last().Stage == AiPreparationStage.SavingProfile &&
      externalStatusCoordinator.StatusFeed.Snapshot().Single().Stage == AiPreparationStage.SavingProfile,
      "status ao vivo: publica alinhamento e salvamento do perfil NeedsReview");

var cacheRoot = Path.Combine(Path.GetTempPath(), "LyravoxenPrepCacheTests", Guid.NewGuid().ToString("N"));
try
{
    var cache = new PreparationResultCache(cacheRoot, "test-engine/1", TimeSpan.FromHours(1));
    var cacheResult = new LyricsPreview
    {
        Availability = LyricsAvailability.Synced,
        GuessTrack = "Canção de teste",
        GuessArtist = "Artista",
        PlainText = "Primeira linha\nSegunda linha",
        Preview = "Primeira linha",
        Cues = new List<LyricCue> { new() { Seconds = 12.5, Text = "Primeira linha" } },
        ArtistMatches = true,
        MatchScore = 7.07,
        MatchMargin = 10,
        CandidateCount = 1
    };
    await cache.SaveAsync("abcdefghijk", AiPreparationMode.Hybrid, cacheResult, "catalog:test");
    var cacheHit = await cache.TryGetAsync("abcdefghijk", AiPreparationMode.Hybrid);
    Check(cacheHit?.Availability == LyricsAvailability.Synced &&
          cacheHit.GuessTrack == "Canção de teste" && cacheHit.GuessArtist == "Artista" &&
          cacheHit.Cues.Count == 1 && cacheHit.Cues[0].Seconds == 12.5 &&
          cacheHit.MatchScore == 7.07 && cacheHit.MatchMargin == 10 && cacheHit.CandidateCount == 1,
          "cache persistente: restaura texto e tempos");

    var cachePath = Path.Combine(cacheRoot, PreparationResultCache.BuildKey(
        "abcdefghijk", AiPreparationMode.Hybrid, "test-engine/1") + ".prep.json");
    await File.WriteAllTextAsync(cachePath, "{broken-json");
    Check(await cache.TryGetAsync("abcdefghijk", AiPreparationMode.Hybrid) is null,
          "cache persistente: ignora arquivo JSON danificado sem interromper a reprodução");

    var expiredCache = new PreparationResultCache(cacheRoot, "expired-engine", TimeSpan.Zero);
    await expiredCache.SaveAsync("expired-video", AiPreparationMode.Hybrid, cacheResult, "test");
    Check(await expiredCache.TryGetAsync("expired-video", AiPreparationMode.Hybrid) is null,
          "cache persistente: rejeita entrada expirada");

    Check(await cache.TryGetAsync("abcdefghijk", AiPreparationMode.Offline) is null,
          "cache persistente: modo Offline não reutiliza resultado Híbrido");
    var otherEngine = new PreparationResultCache(cacheRoot, "test-engine/2");
    Check(await otherEngine.TryGetAsync("abcdefghijk", AiPreparationMode.Hybrid) is null,
          "cache persistente: versão do mecanismo invalida entrada anterior");
    Check(PreparationResultCache.BuildKey("abcdefghijk", AiPreparationMode.Offline, "v1") !=
          PreparationResultCache.BuildKey("abcdefghijk", AiPreparationMode.Online, "v1"),
          "cache persistente: modos têm chaves isoladas");
}
finally
{
    if (Directory.Exists(cacheRoot)) Directory.Delete(cacheRoot, recursive: true);
}



var evaluatorTestRoot = Path.Combine(Path.GetTempPath(), "LyravoxenWhisperXEval", Guid.NewGuid().ToString("N"));
try
{
    Directory.CreateDirectory(evaluatorTestRoot);
    var evaluatorScript = Path.Combine(AppContext.BaseDirectory, "tools", "whisperx-aligner", "evaluate_alignment.py");
    var evaluatorFixture = Path.Combine(evaluatorTestRoot, "sample.json");
    var evaluatorPayload = """
    {
      "tolerance_ms": 150,
      "reference": [
        { "word": "glória", "start": 1.2, "end": 1.55 },
        { "word": "a", "start": 1.6, "end": 1.7 },
        { "word": "Deus", "start": 1.8, "end": 2.2 }
      ],
      "predicted": [
        { "word": "Gloria", "start": 1.26, "end": 1.62 },
        { "word": "Deus", "start": 1.9, "end": 2.25 }
      ],
      "resources": { "cpu_percent": 40, "ram_mb": 700, "elapsed_seconds": 12 }
    }
    """;
    await File.WriteAllTextAsync(evaluatorFixture, evaluatorPayload);
    var evaluatorStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    evaluatorStart.ArgumentList.Add(evaluatorScript);
    evaluatorStart.ArgumentList.Add(evaluatorFixture);
    using var evaluatorProcess = Process.Start(evaluatorStart);
    if (evaluatorProcess is null)
        throw new InvalidOperationException("Não foi possível iniciar o avaliador de sincronismo.");
    var evaluatorOutputTask = evaluatorProcess.StandardOutput.ReadToEndAsync();
    var evaluatorErrorTask = evaluatorProcess.StandardError.ReadToEndAsync();
    await evaluatorProcess.WaitForExitAsync();
    var evaluatorOutput = await evaluatorOutputTask;
    var evaluatorError = await evaluatorErrorTask;
    Check(evaluatorProcess.ExitCode == 0 &&
          evaluatorOutput.Contains("\"matched_words\": 2", StringComparison.Ordinal) &&
          evaluatorOutput.Contains("\"omitted_reference_words\": 1", StringComparison.Ordinal) &&
          evaluatorOutput.Contains("\"unmatched_predicted_words\": 0", StringComparison.Ordinal) &&
          evaluatorOutput.Contains("\"median_absolute_error_ms\": 70.0", StringComparison.Ordinal) &&
          evaluatorOutput.Contains("signed_midpoint_drift_ms_per_minute", StringComparison.Ordinal),
          "WhisperX evaluator CLI: deterministic synthetic fixture metrics; " + evaluatorError);

    foreach (var badTolerance in new[] { "-1", "NaN", "Infinity" })
    {
        var badPayloadPath = Path.Combine(evaluatorTestRoot, "bad-" + badTolerance + ".json");
        await File.WriteAllTextAsync(badPayloadPath,
            evaluatorPayload.Replace("\"tolerance_ms\": 150", "\"tolerance_ms\": " + badTolerance, StringComparison.Ordinal));
        var badStart = new ProcessStartInfo
        {
            FileName = "python",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        badStart.ArgumentList.Add(evaluatorScript);
        badStart.ArgumentList.Add(badPayloadPath);
        using var badProcess = Process.Start(badStart);
        if (badProcess is null)
            throw new InvalidOperationException("Não foi possível testar tolerância inválida.");
        await badProcess.WaitForExitAsync();
        Check(badProcess.ExitCode == 2, "WhisperX evaluator CLI: rejects invalid tolerance " + badTolerance);
    }
}
finally
{
    if (Directory.Exists(evaluatorTestRoot))
        Directory.Delete(evaluatorTestRoot, recursive: true);
}

var evaluationRoot = Path.Combine(Path.GetTempPath(), "LyravoxenWhisperXEvaluation", Guid.NewGuid().ToString("N"));
try
{
    Directory.CreateDirectory(evaluationRoot);
    var pythonScript = Path.Combine(AppContext.BaseDirectory, "tools", "whisperx-aligner", "evaluate_alignment.py");
    var fixturePath = Path.Combine(evaluationRoot, "synthetic.json");
    var payload = """
    {
      "tolerance_ms": 150,
      "reference": [
        { "word": "glória", "start": 1.2, "end": 1.55 },
        { "word": "a", "start": 1.6, "end": 1.7 },
        { "word": "Deus", "start": 1.8, "end": 2.2 }
      ],
      "predicted": [
        { "word": "Gloria", "start": 1.26, "end": 1.62 },
        { "word": "Deus", "start": 1.9, "end": 2.25 }
      ],
      "resources": { "cpu_percent": 40, "ram_mb": 700, "elapsed_seconds": 12 }
    }
    """;
    await File.WriteAllTextAsync(fixturePath, payload);
    var evaluator = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    evaluator.ArgumentList.Add(pythonScript);
    evaluator.ArgumentList.Add(fixturePath);
    using var evaluatorProcess = Process.Start(evaluator);
    if (evaluatorProcess is null)
        throw new InvalidOperationException("Não foi possível iniciar o avaliador WhisperX.");
    var evaluatorStdoutTask = evaluatorProcess.StandardOutput.ReadToEndAsync();
    var evaluatorStderrTask = evaluatorProcess.StandardError.ReadToEndAsync();
    await evaluatorProcess.WaitForExitAsync();
    var evaluatorStdout = await evaluatorStdoutTask;
    var evaluatorStderr = await evaluatorStderrTask;
    Check(evaluatorProcess.ExitCode == 0 &&
          evaluatorStdout.Contains("\"matched_words\": 2", StringComparison.Ordinal) &&
          evaluatorStdout.Contains("\"omitted_reference_words\": 1", StringComparison.Ordinal) &&
          evaluatorStdout.Contains("\"unmatched_predicted_words\": 0", StringComparison.Ordinal) &&
          evaluatorStdout.Contains("\"median_absolute_error_ms\": 70.0", StringComparison.Ordinal),
          "WhisperX evaluation tool: synthetic deterministic metrics and CLI exit succeed; " + evaluatorStderr);

    foreach (var badTolerance in new[] { "-1", "NaN", "Infinity" })
    {
        var badFixture = Path.Combine(evaluationRoot, "invalid-" + badTolerance + ".json");
        await File.WriteAllTextAsync(badFixture,
            payload.Replace("\"tolerance_ms\": 150", "\"tolerance_ms\": " + badTolerance, StringComparison.Ordinal));
        var badStart = new ProcessStartInfo
        {
            FileName = "python",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        badStart.ArgumentList.Add(pythonScript);
        badStart.ArgumentList.Add(badFixture);
        using var badProcess = Process.Start(badStart);
        if (badProcess is null)
            throw new InvalidOperationException("Não foi possível iniciar o teste de tolerância inválida.");
        await badProcess.WaitForExitAsync();
        Check(badProcess.ExitCode == 2, "WhisperX evaluator rejects invalid tolerance " + badTolerance);
    }
    foreach (var malformedPayload in new[]
    {
        "{ \"reference\": [null], \"predicted\": [] }",
        "[]",
        "{ \"reference\": [{ \"word\": \"amém\", \"start\": \"not-a-number\", \"end\": 1.0 }], \"predicted\": [] }",
        "{ \"reference\": [{ \"word\": 42, \"start\": 1.0, \"end\": 1.4 }], \"predicted\": [] }",
        "{ \"reference\": [{ \"word\": \"amém\", \"start\": 1.0, \"end\": 1.4 }], \"predicted\": [], \"resources\": { \"ram_mb\": -1 } }"
    })
    {
        var malformedFixture = Path.Combine(evaluationRoot, "malformed-" + Guid.NewGuid().ToString("N") + ".json");
        await File.WriteAllTextAsync(malformedFixture, malformedPayload);
        var malformedStart = new ProcessStartInfo
        {
            FileName = "python",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        malformedStart.ArgumentList.Add(pythonScript);
        malformedStart.ArgumentList.Add(malformedFixture);
        using var malformedProcess = Process.Start(malformedStart);
        if (malformedProcess is null)
            throw new InvalidOperationException("Não foi possível iniciar o teste de JSON malformado.");
        await malformedProcess.WaitForExitAsync();
        Check(malformedProcess.ExitCode == 2,
            "WhisperX evaluator rejects malformed JSON structure");
    }


    var repeatedFixture = Path.Combine(evaluationRoot, "repeated-chorus.json");
    var repeatedPayload = """
    {
      "tolerance_ms": 150,
      "reference": [
        { "word": "amém", "start": 1.0, "end": 1.4, "section_id": "chorus", "occurrence_id": "chorus_01", "layer": "lead" },
        { "word": "amém", "start": 5.0, "end": 5.4, "section_id": "chorus", "occurrence_id": "chorus_02", "layer": "lead" }
      ],
      "predicted": [
        { "word": "amém", "start": 5.1, "end": 5.5, "section_id": "chorus", "occurrence_id": "chorus_02", "layer": "lead" },
        { "word": "amém", "start": 5.15, "end": 5.45, "section_id": "chorus", "occurrence_id": "chorus_02", "layer": "backing_1" }
      ],
      "resources": { "cpu_percent": 25, "ram_mb": 512, "elapsed_seconds": 4 }
    }
    """;
    await File.WriteAllTextAsync(repeatedFixture, repeatedPayload);
    var repeatedStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    repeatedStart.ArgumentList.Add(pythonScript);
    repeatedStart.ArgumentList.Add(repeatedFixture);
    using var repeatedProcess = Process.Start(repeatedStart);
    if (repeatedProcess is null)
        throw new InvalidOperationException("Não foi possível iniciar o teste de refrão repetido.");
    var repeatedOutputTask = repeatedProcess.StandardOutput.ReadToEndAsync();
    var repeatedErrorTask = repeatedProcess.StandardError.ReadToEndAsync();
    await repeatedProcess.WaitForExitAsync();
    var repeatedOutput = await repeatedOutputTask;
    var repeatedError = await repeatedErrorTask;
    Check(repeatedProcess.ExitCode == 0 &&
          repeatedOutput.Contains("\"matched_words\": 1", StringComparison.Ordinal) &&
          repeatedOutput.Contains("\"omitted_reference_words\": 1", StringComparison.Ordinal) &&
          repeatedOutput.Contains("\"unmatched_predicted_words\": 1", StringComparison.Ordinal) &&
          repeatedOutput.Contains("\"group_count\": 3", StringComparison.Ordinal) &&
          repeatedOutput.Contains("\"occurrence_id\": \"chorus_02\"", StringComparison.Ordinal) &&
          repeatedOutput.Contains("\"median_absolute_error_ms\": 100.0", StringComparison.Ordinal),
          "WhisperX evaluator keeps repeated chorus occurrences isolated; " + repeatedError);


    var manifestTestRoot = Path.Combine(Path.GetTempPath(), "lyravoxen-manifest-tests-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(manifestTestRoot);
    try
    {
        var manifestModelDir = Path.Combine(manifestTestRoot, "WhisperXModels");
        Directory.CreateDirectory(manifestModelDir);
        var manifestPath = Path.Combine(manifestTestRoot, "manifest.json");
        var validManifest = new
        {
            status = "verified_offline",
            offline = true,
            language = "pt",
            device = "cpu",
            alignment_model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
            model_directory = manifestModelDir
        };
        await File.WriteAllTextAsync(manifestPath, JsonSerializer.Serialize(validManifest));
        Check(WhisperXSetupService.IsValidOfflineManifest(manifestPath, manifestModelDir),
            "WhisperX manifest accepts exact verified offline Portuguese CPU model");

        var invalidManifests = new[]
        {
            new { status = "verified_offline", offline = false, language = "pt", device = "cpu", alignment_model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese", model_directory = manifestModelDir },
            new { status = "verified_offline", offline = true, language = "en", device = "cpu", alignment_model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese", model_directory = manifestModelDir },
            new { status = "verified_offline", offline = true, language = "pt", device = "cuda", alignment_model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese", model_directory = manifestModelDir },
            new { status = "verified_offline", offline = true, language = "pt", device = "cpu", alignment_model = "wrong/model", model_directory = manifestModelDir },
            new { status = "verified_offline", offline = true, language = "pt", device = "cpu", alignment_model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese", model_directory = Path.Combine(manifestTestRoot, "other-model") }
        };
        foreach (var invalid in invalidManifests)
        {
            await File.WriteAllTextAsync(manifestPath, JsonSerializer.Serialize(invalid));
            Check(!WhisperXSetupService.IsValidOfflineManifest(manifestPath, manifestModelDir),
                "WhisperX manifest rejects incorrect offline/model identity fields");
        }
        await File.WriteAllTextAsync(manifestPath, "{ malformed json");
        Check(!WhisperXSetupService.IsValidOfflineManifest(manifestPath, manifestModelDir),
            "WhisperX manifest rejects malformed JSON");
        Check(!WhisperXSetupService.IsValidOfflineManifest(
            Path.Combine(manifestTestRoot, "missing.json"), manifestModelDir),
            "WhisperX manifest rejects missing file");
    }
    finally
    {
        if (Directory.Exists(manifestTestRoot))
            Directory.Delete(manifestTestRoot, recursive: true);
    }

    var setupServiceSource = Path.Combine(
        Directory.GetCurrentDirectory(),
        "src", "Lyravoxen.Desktop", "Services", "WhisperXSetupService.cs");
    if (!File.Exists(setupServiceSource))
    {
        var candidate = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..",
            "src", "Lyravoxen.Desktop", "Services", "WhisperXSetupService.cs"));
        if (File.Exists(candidate)) setupServiceSource = candidate;
    }
    Check(File.Exists(setupServiceSource), "WhisperX setup service source exists for readiness-gate contract test");
    if (File.Exists(setupServiceSource))
    {
        var setupSource = await File.ReadAllTextAsync(setupServiceSource);
        Check(setupSource.Contains("verified_offline", StringComparison.Ordinal) &&
              setupSource.Contains("jonatasgrosman/wav2vec2-large-xlsr-53-portuguese", StringComparison.Ordinal) &&
              setupSource.Contains("HasSamePath", StringComparison.Ordinal) &&
              setupSource.Contains("HasBoolean(json, \"offline\", true)", StringComparison.Ordinal) &&
              setupSource.Contains("if (!IsPrepared)", StringComparison.Ordinal) &&
              setupSource.Contains("before writing enabled=true", StringComparison.Ordinal),
              "WhisperX readiness gate requires verified offline Portuguese CPU model and exact cache directory");
    }

    var modelVerifier = Path.Combine(AppContext.BaseDirectory, "tools", "whisperx-aligner", "verify_model.py");
    var setupScript = Path.Combine(AppContext.BaseDirectory, "tools", "whisperx-aligner", "prepare_whisperx_pt.ps1");
    Check(File.Exists(modelVerifier), "WhisperX Portuguese model verifier is copied to test output");
    Check(File.Exists(setupScript), "WhisperX Windows setup script is copied to test output");
    if (File.Exists(setupScript))
    {
        var setupScriptText = await File.ReadAllTextAsync(setupScript);
        Check(setupScriptText.Contains("pip check", StringComparison.Ordinal) &&
              setupScriptText.Contains("import torch, whisperx, psutil", StringComparison.Ordinal) &&
              setupScriptText.Contains("torch.version.cuda is None", StringComparison.Ordinal),
              "WhisperX bootstrap repairs dependency state and verifies CPU-only imports before model preparation");
    }
    var helpStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    helpStart.ArgumentList.Add(modelVerifier);
    helpStart.ArgumentList.Add("--help");
    using var helpProcess = Process.Start(helpStart);
    if (helpProcess is null)
        throw new InvalidOperationException("Não foi possível iniciar o verificador do modelo WhisperX.");
    var helpOutputTask = helpProcess.StandardOutput.ReadToEndAsync();
    var helpErrorTask = helpProcess.StandardError.ReadToEndAsync();
    await helpProcess.WaitForExitAsync();
    var helpOutput = await helpOutputTask;
    var helpError = await helpErrorTask;
    Check(helpProcess.ExitCode == 0 &&
          helpOutput.Contains("--offline", StringComparison.Ordinal) &&
          helpOutput.Contains("--model-dir", StringComparison.Ordinal) &&
          helpOutput.Contains("--manifest-output", StringComparison.Ordinal) &&
          helpOutput.Contains("--hash-model-files", StringComparison.Ordinal),
          "WhisperX model verifier CLI exposes offline and model-directory options; " + helpError);

    var alignWorker = Path.Combine(AppContext.BaseDirectory, "tools", "whisperx-aligner", "align.py");
    var evaluatorWorker = Path.Combine(AppContext.BaseDirectory, "tools", "whisperx-aligner", "evaluate_alignment.py");
    var converterScript = Path.Combine(AppContext.BaseDirectory, "tools", "whisperx-aligner", "annotations_to_json.py");
    var batchRunner = Path.Combine(AppContext.BaseDirectory, "tools", "whisperx-aligner", "run_validation_batch.py");
    var syntaxStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    syntaxStart.ArgumentList.Add("-c");
    syntaxStart.ArgumentList.Add("import ast,pathlib,sys; [ast.parse(pathlib.Path(p).read_text(encoding='utf-8'), filename=p) for p in sys.argv[1:]]");
    syntaxStart.ArgumentList.Add(alignWorker);
    syntaxStart.ArgumentList.Add(modelVerifier);
    syntaxStart.ArgumentList.Add(evaluatorWorker);
    syntaxStart.ArgumentList.Add(converterScript);
    syntaxStart.ArgumentList.Add(batchRunner);
    using var syntaxProcess = Process.Start(syntaxStart);
    if (syntaxProcess is null)
        throw new InvalidOperationException("Não foi possível validar a sintaxe dos scripts Python.");
    var syntaxErrorTask = syntaxProcess.StandardError.ReadToEndAsync();
    await syntaxProcess.WaitForExitAsync();
    var syntaxError = await syntaxErrorTask;
    Check(syntaxProcess.ExitCode == 0, "WhisperX Python worker and tools pass AST syntax validation; " + syntaxError);
    Check(File.Exists(converterScript), "WhisperX CSV annotation converter is copied to test output");
    Check(File.Exists(batchRunner), "WhisperX batch validation runner is copied to test output");

    var batchHelpStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    batchHelpStart.ArgumentList.Add(batchRunner);
    batchHelpStart.ArgumentList.Add("--help");
    using var batchHelpProcess = Process.Start(batchHelpStart);
    if (batchHelpProcess is null)
        throw new InvalidOperationException("Não foi possível iniciar a ajuda do runner em lote.");
    var batchHelpOutputTask = batchHelpProcess.StandardOutput.ReadToEndAsync();
    var batchHelpErrorTask = batchHelpProcess.StandardError.ReadToEndAsync();
    await batchHelpProcess.WaitForExitAsync();
    var batchHelpOutput = await batchHelpOutputTask;
    var batchHelpError = await batchHelpErrorTask;
    Check(batchHelpProcess.ExitCode == 0 &&
          batchHelpOutput.Contains("--runs-per-case", StringComparison.Ordinal) &&
          batchHelpOutput.Contains("--model-dir", StringComparison.Ordinal),
          "WhisperX batch runner CLI exposes repeat and model options; " + batchHelpError);

    var batchGuardStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    batchGuardStart.ArgumentList.Add("-c");
    batchGuardStart.ArgumentList.Add(string.Join(Environment.NewLine, new[]
    {
        "import json, importlib.util, pathlib, sys, tempfile, textwrap, time",
        "script = pathlib.Path(sys.argv[1])",
        "spec = importlib.util.spec_from_file_location('batch_runner', script)",
        "module = importlib.util.module_from_spec(spec)",
        "spec.loader.exec_module(module)",
        "root = pathlib.Path(tempfile.mkdtemp())",
        "(root / 'audio.wav').write_bytes(b'audio')",
        "assert module.resolve_manifest_file(root, 'audio.wav', 'audio').is_file()",
        "for candidate in ('../outside.wav', str(root.parent / 'absolute.wav')):",
        "    try:",
        "        module.resolve_manifest_file(root, candidate, 'audio')",
        "    except ValueError:",
        "        pass",
        "    else:",
        "        raise AssertionError('manifest path escape was accepted')",
        "seen = {}",
        "module.register_unique_audio_hash(seen, 'same-hash', 'case_01')",
        "try:",
        "    module.register_unique_audio_hash(seen, 'same-hash', 'case_02')",
        "except ValueError:",
        "    pass",
        "else:",
        "    raise AssertionError('duplicate audio content was accepted')",
        "valid = {'status':'ok','protocol_version':1,'engine':'whisperx','language_code':'pt','alignment_model':'jonatasgrosman/wav2vec2-large-xlsr-53-portuguese','duration_seconds':3.0,'resources':{'cpu_percent':12.0,'ram_mb':128.0,'elapsed_seconds':0.5},'words':[{'word':'Aleluia','start':0.5,'end':0.9},{'word':'Senhor','start':1.0,'end':1.4}]}",
        "assert len(module.validate_worker_response(valid, 'case', 1)[1]) == 2",
        "for invalid in ({**valid,'duration_seconds':float('nan')},{**valid,'words':[{**valid['words'][0],'end':4.0},valid['words'][1]]},{**valid,'alignment_model':'unexpected'},{**valid,'words':[{**valid['words'][0],'score':1.2},valid['words'][1]]}):",
        "    try:",
        "        module.validate_worker_response(invalid, 'case', 1)",
        "    except ValueError:",
        "        pass",
        "    else:",
        "        raise AssertionError('invalid worker response was accepted')",
        "assert module.lcs_pairs([{'word':'!!!'}],[{'word':'???'}]) == []",
        "sampler_script = root / 'sampler_child.py'",
        "sampler_script.write_text('import json,sys,time\\nsys.stdin.read()\\nprint(json.dumps({\"probe\":\"ok\"}), flush=True)\\ntime.sleep(0.8)\\n', encoding='utf-8')",
        "from unittest.mock import patch",
        "class FakeProbe:",
        "    def children(self, recursive=True): return []",
        "    def memory_info(self):",
        "        class Info: rss = 3 * 1024 * 1024",
        "        return Info()",
        "    def cpu_times(self):",
        "        class Times: user = 0.2; system = 0.1",
        "        return Times()",
        "class FakePsutil:",
        "    class Error(Exception): pass",
        "    Process = lambda self, pid: FakeProbe()",
        "with patch.dict(sys.modules, {'psutil': FakePsutil()}):",
        "    sampled, telemetry = module.run_worker([sys.executable, str(sampler_script)], {'check':True}, 5, 0.05)",
        "assert sampled.returncode == 0 and json.loads(sampled.stdout)['probe'] == 'ok'",
        "assert telemetry['sampling_method'] == 'periodic_process_tree'",
        "assert telemetry['peak_ram_mb'] == 3.0 and telemetry['peak_metrics_status'] == 'measured'",
        "assert telemetry['elapsed_seconds'] >= 0.6",
        "print('batch resource sampling contract passed')",
        "from unittest.mock import patch as fallback_patch",
        "real_import = __import__",
        "def import_without_psutil(name, *args, **kwargs):",
        "    if name == 'psutil': raise ImportError('psutil unavailable for contract test')",
        "    return real_import(name, *args, **kwargs)",
        "with fallback_patch('builtins.__import__', side_effect=import_without_psutil):",
        "    fallback_result, fallback_metrics = module.run_worker([sys.executable, str(sampler_script)], {}, 5, 0.05)",
        "assert fallback_result.returncode == 0",
        "assert fallback_metrics['peak_metrics_status'] == 'not_measured'",
        "assert fallback_metrics['cpu_metrics_status'] == 'not_measured'",
        "assert fallback_metrics['peak_ram_mb'] is None and fallback_metrics['cpu_percent_sampled'] is None",
        "assert fallback_metrics['sampling_method'] == 'unavailable'",
        "class VanishingChild:",
        "    def memory_info(self): raise FakePsutil.Error('child exited between enumeration and sampling')",
        "    def cpu_times(self): raise FakePsutil.Error('child exited between enumeration and sampling')",
        "class PartialProbe(FakeProbe):",
        "    def children(self, recursive=True): return [VanishingChild()]",
        "class PartialPsutil:",
        "    Error = FakePsutil.Error",
        "    Process = lambda self, pid: PartialProbe()",
        "with fallback_patch.dict(sys.modules, {'psutil': PartialPsutil()}):",
        "    partial_result, partial_metrics = module.run_worker([sys.executable, str(sampler_script)], {}, 5, 0.05)",
        "assert partial_result.returncode == 0 and partial_metrics['peak_metrics_status'] == 'measured'",
        "assert partial_metrics['sampling_error_count'] > 0 and 'child exited' in partial_metrics['sampling_error']",
        "assert partial_metrics['peak_ram_mb'] == 3.0 and partial_metrics['cpu_metrics_status'] == 'measured'",
        "print('partial process-tree sampling contract passed')",
        "print('missing psutil fallback contract passed')",
        "grandchild_script = root / 'grandchild.py'",
        "grandchild_script.write_text('import time\\ntime.sleep(30)\\n', encoding='utf-8')",
        "child_pid_file = root / 'grandchild.pid'",
        "pid_child_script = root / 'pid_grandchild.py'",
        "pid_child_script.write_text('import os,sys,time\\nfrom pathlib import Path\\nPath(sys.argv[1]).write_text(str(os.getpid()))\\ntime.sleep(30)\\n', encoding='utf-8')",
        "orphan_parent_script = root / 'orphan_parent.py'",
        "orphan_parent_script.write_text('import subprocess,sys\\nsubprocess.Popen([sys.executable, sys.argv[1], sys.argv[2]])\\n', encoding='utf-8')",
        "orphan_result, orphan_metrics = module.run_worker([sys.executable, str(orphan_parent_script), str(pid_child_script), str(child_pid_file)], {}, 3, 0.05)",
        "assert orphan_result.returncode == 0 and child_pid_file.exists(), 'parent did not exit after spawning child'",
        "orphan_pid = int(child_pid_file.read_text(encoding='utf-8'))",
        "time.sleep(0.15)",
        "if sys.platform == 'win32':",
        "    probe = __import__('subprocess').run(['tasklist','/FI','PID eq ' + str(orphan_pid),'/FO','CSV','/NH'], capture_output=True, text=True, timeout=2)",
        "    assert str(orphan_pid) not in probe.stdout, 'orphan child remains after parent exited'",
        "else:",
        "    import os",
        "    try: os.kill(orphan_pid, 0)",
        "    except ProcessLookupError: pass",
        "    else: raise AssertionError('orphan child remains after parent exited')",
        "print('normal parent exit process-tree cleanup contract passed')",
        "timeout_script = root / 'timeout_parent.py'",
        "timeout_script.write_text('import subprocess,sys,time\\nsubprocess.Popen([sys.executable, sys.argv[1]])\\ntime.sleep(30)\\n', encoding='utf-8')",
        "timeout_started = time.perf_counter()",
        "try:",
        "    module.run_worker([sys.executable, str(timeout_script), str(grandchild_script)], {}, 0.35, 0.05)",
        "except __import__('subprocess').TimeoutExpired:",
        "    pass",
        "else:",
        "    raise AssertionError('worker timeout did not raise TimeoutExpired')",
        "assert time.perf_counter() - timeout_started < 5.0, 'timeout cleanup waited too long for inherited stdout/stderr'",
        "print('timeout process-tree cleanup contract passed')",
        "early_close_script = root / 'early_close.py'",
        "early_close_script.write_text('import subprocess,sys,time\\nsubprocess.Popen([sys.executable, sys.argv[1]])\\nsys.stdin.close()\\ntime.sleep(30)\\n', encoding='utf-8')",
        "early_close_started = time.perf_counter()",
        "try:",
        "    module.run_worker([sys.executable, str(early_close_script), str(grandchild_script)], {'payload':'x'}, 0.35, 0.05)",
        "except __import__('subprocess').TimeoutExpired:",
        "    pass",
        "else:",
        "    raise AssertionError('early-closed worker did not time out')",
        "assert time.perf_counter() - early_close_started < 5.0, 'early stdin close leaked inherited stream handles'",
        "print('worker early stdin closure cleanup contract passed')",
        "print('batch input/output guards passed')"
      
    }));
    batchGuardStart.ArgumentList.Add(batchRunner);
    using var batchGuardProcess = Process.Start(batchGuardStart);
    if (batchGuardProcess is null)
        throw new InvalidOperationException("Não foi possível validar as proteções do runner em lote.");
    var batchGuardOutputTask = batchGuardProcess.StandardOutput.ReadToEndAsync();
    var batchGuardErrorTask = batchGuardProcess.StandardError.ReadToEndAsync();
    await batchGuardProcess.WaitForExitAsync();
    var batchGuardOutput = await batchGuardOutputTask;
    var batchGuardError = await batchGuardErrorTask;
    Check(batchGuardProcess.ExitCode == 0 &&
          batchGuardOutput.Contains("batch input/output guards passed", StringComparison.Ordinal),
        "WhisperX batch runner rejects path traversal, duplicate audio, malformed worker output and empty-token matches; " + batchGuardError);

    var pythonPathStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    pythonPathStart.ArgumentList.Add("-c");
    pythonPathStart.ArgumentList.Add("import sys; print(sys.executable)");
    using var pythonPathProcess = Process.Start(pythonPathStart);
    if (pythonPathProcess is null)
        throw new InvalidOperationException("Não foi possível resolver o executável Python do runner.");
    var pythonPathOutputTask = pythonPathProcess.StandardOutput.ReadToEndAsync();
    await pythonPathProcess.WaitForExitAsync();
    var pythonExecutable = (await pythonPathOutputTask).Trim();
    var batchModelDir = Path.Combine(evaluationRoot, "batch-model");
    var batchManifest = Path.Combine(evaluationRoot, "manifest.json");
    var environmentManifest = Path.Combine(evaluationRoot, "environment-manifest.json");
    var fakeWorker = Path.Combine(evaluationRoot, "fake_worker.py");
    var batchOutputDir = Path.Combine(evaluationRoot, "batch-results");
    Directory.CreateDirectory(batchModelDir);
    var batchCases = new[]
    {
        new { id = "fixture_01", audio = "authorized-fixture-01.wav", lyrics_file = "authorized-fixture-01.txt" },
        new { id = "fixture_02", audio = "authorized-fixture-02.wav", lyrics_file = "authorized-fixture-02.txt" },
        new { id = "fixture_03", audio = "authorized-fixture-03.wav", lyrics_file = "authorized-fixture-03.txt" }
    };
    for (var caseIndex = 1; caseIndex <= 3; caseIndex++)
    {
        await File.WriteAllBytesAsync(
            Path.Combine(evaluationRoot, $"authorized-fixture-0{caseIndex}.wav"),
            new byte[] { 1, 2, 3, 4, (byte)caseIndex });
        await File.WriteAllTextAsync(
            Path.Combine(evaluationRoot, $"authorized-fixture-0{caseIndex}.txt"),
            "Aleluia Senhor");
    }
    await File.WriteAllTextAsync(batchManifest, JsonSerializer.Serialize(new { cases = batchCases }));
    await File.WriteAllTextAsync(environmentManifest, JsonSerializer.Serialize(new
    {
        status = "verified_offline",
        offline = true,
        language = "pt",
        device = "cpu",
        model_directory = batchModelDir,
        alignment_model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese"
    }));
    await File.WriteAllTextAsync(fakeWorker, """
    import json,sys
    request=json.load(sys.stdin)
    print(json.dumps({
      "protocol_version": 1,
      "status": "ok",
      "engine": "whisperx",
      "language_code": "pt",
      "alignment_model": "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
      "duration_seconds": 3.0,
      "resources": {"cpu_percent": 12.0, "ram_mb": 128.0, "elapsed_seconds": 0.5},
      "words": [{"word": "Aleluia", "start": 0.5, "end": 0.9}, {"word": "Senhor", "start": 1.0, "end": 1.4}]
    }))
    """);
    var batchRunStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    batchRunStart.ArgumentList.Add(batchRunner);
    batchRunStart.ArgumentList.Add("--manifest");
    batchRunStart.ArgumentList.Add(batchManifest);
    batchRunStart.ArgumentList.Add("--python");
    batchRunStart.ArgumentList.Add(pythonExecutable);
    batchRunStart.ArgumentList.Add("--model-dir");
    batchRunStart.ArgumentList.Add(batchModelDir);
    batchRunStart.ArgumentList.Add("--environment-manifest");
    batchRunStart.ArgumentList.Add(environmentManifest);
    batchRunStart.ArgumentList.Add("--worker");
    batchRunStart.ArgumentList.Add(fakeWorker);
    batchRunStart.ArgumentList.Add("--output-dir");
    batchRunStart.ArgumentList.Add(batchOutputDir);
    batchRunStart.ArgumentList.Add("--runs-per-case");
    batchRunStart.ArgumentList.Add("2");
    batchRunStart.ArgumentList.Add("--timeout-seconds");
    batchRunStart.ArgumentList.Add("60");
    using var batchRunProcess = Process.Start(batchRunStart);
    if (batchRunProcess is null)
        throw new InvalidOperationException("Não foi possível executar o runner em lote.");
    var batchRunOutputTask = batchRunProcess.StandardOutput.ReadToEndAsync();
    var batchRunErrorTask = batchRunProcess.StandardError.ReadToEndAsync();
    await batchRunProcess.WaitForExitAsync();
    var batchRunOutput = await batchRunOutputTask;
    var batchRunError = await batchRunErrorTask;
    var batchSummaryPath = Path.Combine(batchOutputDir, "batch_summary.json");
    Check(batchRunProcess.ExitCode == 0 &&
          File.Exists(batchSummaryPath) &&
          File.Exists(Path.Combine(batchOutputDir, "fixture_01", "run_01", "predicted_words.csv")) &&
          File.Exists(Path.Combine(batchOutputDir, "fixture_01", "run_02", "predicted_words.csv")) &&
          File.Exists(Path.Combine(batchOutputDir, "fixture_03", "run_02", "predicted_words.csv")) &&
          batchRunOutput.Contains("\"case_count\": 3", StringComparison.Ordinal) &&
          batchRunOutput.Contains("jonatasgrosman/wav2vec2-large-xlsr-53-portuguese", StringComparison.Ordinal) &&
          batchRunOutput.Contains("audio_sha256", StringComparison.Ordinal) &&
          batchRunOutput.Contains("lyrics_sha256", StringComparison.Ordinal) &&
          batchRunOutput.Contains("\"stable_word_sequence\": true", StringComparison.Ordinal) &&
          batchRunOutput.Contains("\"median_ms\": 0.0", StringComparison.Ordinal),
          "WhisperX batch runner repeats a local case and records SHA-256/CSV outputs; " + batchRunError);

    var referenceCsv = Path.Combine(evaluationRoot, "reference.csv");
    var predictedCsv = Path.Combine(evaluationRoot, "predicted.csv");
    var convertedJson = Path.Combine(evaluationRoot, "converted.json");
    await File.WriteAllTextAsync(referenceCsv,
        "word,start,end,section_id,occurrence_id,layer\n" +
        "amém,1.0,1.4,chorus,chorus_01,lead\n" +
        "amém,5.0,5.4,chorus,chorus_02,lead\n");
    await File.WriteAllTextAsync(predictedCsv,
        "word,start,end,section_id,occurrence_id,layer\n" +
        "amém,5.1,5.5,chorus,chorus_02,lead\n" +
        "amém,5.15,5.45,chorus,chorus_02,backing_1\n");
    var converterStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    converterStart.ArgumentList.Add(converterScript);
    converterStart.ArgumentList.Add(referenceCsv);
    converterStart.ArgumentList.Add(predictedCsv);
    converterStart.ArgumentList.Add("--output");
    converterStart.ArgumentList.Add(convertedJson);
    converterStart.ArgumentList.Add("--cpu-percent");
    converterStart.ArgumentList.Add("25");
    converterStart.ArgumentList.Add("--ram-mb");
    converterStart.ArgumentList.Add("512");
    converterStart.ArgumentList.Add("--elapsed-seconds");
    converterStart.ArgumentList.Add("4");
    using var converterProcess = Process.Start(converterStart);
    if (converterProcess is null)
        throw new InvalidOperationException("Não foi possível iniciar o conversor de anotações CSV.");
    var converterErrorTask = converterProcess.StandardError.ReadToEndAsync();
    await converterProcess.WaitForExitAsync();
    var converterError = await converterErrorTask;
    Check(converterProcess.ExitCode == 0 && File.Exists(convertedJson),
        "WhisperX CSV converter creates evaluator JSON with manual identity fields; " + converterError);

    var convertedEvaluationStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    convertedEvaluationStart.ArgumentList.Add(pythonScript);
    convertedEvaluationStart.ArgumentList.Add(convertedJson);
    convertedEvaluationStart.ArgumentList.Add("--require-identities");
    using var convertedEvaluationProcess = Process.Start(convertedEvaluationStart);
    if (convertedEvaluationProcess is null)
        throw new InvalidOperationException("Não foi possível avaliar o JSON convertido.");
    var convertedOutputTask = convertedEvaluationProcess.StandardOutput.ReadToEndAsync();
    var convertedErrorTask = convertedEvaluationProcess.StandardError.ReadToEndAsync();
    await convertedEvaluationProcess.WaitForExitAsync();
    var convertedOutput = await convertedOutputTask;
    var convertedError = await convertedErrorTask;
    Check(convertedEvaluationProcess.ExitCode == 0 &&
          convertedOutput.Contains("\"matched_words\": 1", StringComparison.Ordinal) &&
          convertedOutput.Contains("\"omitted_reference_words\": 1", StringComparison.Ordinal) &&
          convertedOutput.Contains("\"unmatched_predicted_words\": 1", StringComparison.Ordinal) &&
          convertedOutput.Contains("\"group_count\": 3", StringComparison.Ordinal),
        "WhisperX CSV-to-evaluator pipeline isolates chorus occurrences and backing vocals; " + convertedError);

    var incompleteIdentityFixture = Path.Combine(evaluationRoot, "incomplete-identities.json");
    await File.WriteAllTextAsync(incompleteIdentityFixture, """
    {
      "reference": [{ "word": "amém", "start": 1.0, "end": 1.4, "section_id": "chorus", "layer": "lead" }],
      "predicted": [{ "word": "amém", "start": 1.0, "end": 1.4, "section_id": "chorus", "occurrence_id": "chorus_01", "layer": "lead" }]
    }
    """);
    var strictIdentityStart = new ProcessStartInfo
    {
        FileName = "python",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    strictIdentityStart.ArgumentList.Add(pythonScript);
    strictIdentityStart.ArgumentList.Add(incompleteIdentityFixture);
    strictIdentityStart.ArgumentList.Add("--require-identities");
    using var strictIdentityProcess = Process.Start(strictIdentityStart);
    if (strictIdentityProcess is null)
        throw new InvalidOperationException("Não foi possível iniciar o teste de identidade obrigatória.");
    var strictIdentityOutputTask = strictIdentityProcess.StandardOutput.ReadToEndAsync();
    var strictIdentityErrorTask = strictIdentityProcess.StandardError.ReadToEndAsync();
    await strictIdentityProcess.WaitForExitAsync();
    var strictIdentityOutput = await strictIdentityOutputTask;
    var strictIdentityError = await strictIdentityErrorTask;
    Check(strictIdentityProcess.ExitCode == 2 &&
          strictIdentityOutput.Length == 0 &&
          strictIdentityError.Contains("occurrence_id", StringComparison.Ordinal),
        "WhisperX strict evaluator rejects missing occurrence/layer identity instead of cross-matching repeated sections");

}
finally
{
    if (Directory.Exists(evaluationRoot))
        Directory.Delete(evaluationRoot, recursive: true);
}

Console.WriteLine("Todos os testes da linha do tempo, projeção, referências bíblicas, voz, cache de preparação e marcação por toque passaram.");