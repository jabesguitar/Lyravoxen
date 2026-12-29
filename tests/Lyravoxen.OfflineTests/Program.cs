using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using System.Diagnostics;
using System.Runtime.Intrinsics.X86;
using System.Net;
using System.Net.Http.Headers;
using Lyravoxen.Offline;
using Lyravoxen.Models;
using Lyravoxen.Services;

if (args.Length == 1 && args[0] == "--local-chat-inference-smoke")
{
    var dataRoot = Environment.GetEnvironmentVariable("LYRAVOXEN_TEST_DATA_ROOT");
    if (string.IsNullOrWhiteSpace(dataRoot))
        throw new InvalidOperationException("LYRAVOXEN_TEST_DATA_ROOT não foi definido pelo smoke test.");
    var historyPath = Path.Combine(dataRoot, "LocalChat", "history.json");
    if (File.Exists(historyPath)) File.Delete(historyPath);
    try
    {
        await LocalChatRuntimeService.EnsureInstalledAsync();
        if (!LocalChatRuntimeService.IsInstalled)
            throw new InvalidOperationException("Runtime/modelo local não foram verificados como instalados.");
        await LocalChatRuntimeService.StartAsync();
        if (!LocalChatRuntimeService.IsRunning)
            throw new InvalidOperationException("llama-server não permaneceu em execução.");
        var answer = await LocalChatRuntimeService.SendAsync("Responda apenas com a palavra LYRAVOXEN.");
        if (string.IsNullOrWhiteSpace(answer) || answer.Length > 4096 || !answer.Contains("LYRAVOXEN", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Inferência local não retornou o token de validação. Resposta: " + answer);
        var history = await LocalChatRuntimeService.LoadHistoryAsync();
        if (history.Count < 2 || history[^2].Role != "user" || history[^1].Role != "assistant" ||
            !history[^1].Content.Contains("LYRAVOXEN", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Histórico local não persistiu a pergunta e a resposta reais.");
        Console.WriteLine("LOCAL_CHAT_INFERENCE_OK: " + answer);
    }
    finally
    {
        await LocalChatRuntimeService.StopAsync();
    }
    return;
}

if (args.Length == 1 && args[0] == "--offline-test-engine-echo")
{
    Console.WriteLine("executor-ok");
    return;
}

if (args.Length == 1 && args[0] == "--offline-test-whisperx-worker")
{
    Console.WriteLine("worker-ready");
    Console.Error.WriteLine("worker-error");
    await Task.Delay(Timeout.InfiniteTimeSpan);
    return;
}

if (args.Length == 1 && args[0] == "--offline-test-whisperx-worker-close-stdin")
{
    Console.WriteLine("worker-ready");
    Console.Error.WriteLine("worker-error");
    return;
}




static void TestGeminiVideoModelSelectionPolicy()
{
    Assert(GeminiVideoModelSelectionPolicy.Select(new[] { "gemini-2.5-flash", "gemini-3.8-flash", "gemini-3.1-flash-image" }) == "gemini-3.8-flash",
        "T3 selects the current stable multimodal Flash model ahead of older or image-only Flash variants");
    Assert(GeminiVideoModelSelectionPolicy.Select(new[] { "gemini-3.6-flash", "gemini-3.7-flash" }) == "gemini-3.7-flash",
        "T3 falls back to the newest available preferred video model");
    Assert(GeminiVideoModelSelectionPolicy.Select(new[] { "gemini-3.1-flash-image", "gemini-3.8-live" }) is null,
        "T3 rejects image-only and Live models for GenerateContent video alignment");
}

static void TestGeminiSingleVideoRequestPolicy()
{
    var parts = GeminiSingleVideoRequestPolicy.CreateParts("https://www.youtube.com/watch?v=abc123", "analyze");
    var json = JsonSerializer.Serialize(parts);
    using var parsed = JsonDocument.Parse(json);
    Assert(parsed.RootElement.ValueKind == JsonValueKind.Array &&
           parsed.RootElement.GetArrayLength() == 2 &&
           parsed.RootElement.EnumerateArray().Count(item => item.TryGetProperty("file_data", out _)) == 1,
        "T3 creates one Gemini request with exactly one YouTube video source");
    var rejected = false;
    try { GeminiSingleVideoRequestPolicy.CreateParts("https://www.youtube.com/watch?v=one", ""); }
    catch (ArgumentException) { rejected = true; }
    Assert(rejected, "T3 rejects empty prompts instead of sending malformed video requests");
    rejected = false;
    try { GeminiSingleVideoRequestPolicy.CreateParts("https://example.com/video", "analyze"); }
    catch (ArgumentException) { rejected = true; }
    Assert(rejected, "T3 rejects non-YouTube video sources");
}

static void TestYouTubeSearchPolicies()
{
    var today = new DateOnly(2026, 12, 13);
    var atLimit = YouTubeSearchQuotaPolicy.Consume(today, today, 19);
    Assert(atLimit.Used == 20, "YT-1 allows the twentieth official search within the local daily cap");
    var blocked = false;
    try { YouTubeSearchQuotaPolicy.Consume(today, today, 20); }
    catch (InvalidOperationException) { blocked = true; }
    Assert(blocked, "YT-1 blocks the twenty-first search before making another API request");
    var reset = YouTubeSearchQuotaPolicy.Consume(today.AddDays(1), today, 20);
    Assert(reset.Used == 1 && reset.UtcDate == today.AddDays(1), "YT-1 resets the persisted counter on the next UTC day");
    Assert(YouTubeSungReferencePolicy.IsEligible("Amazing Grace - Jabes Guitar (Official Live)",
        "Jabes Guitar", "Live worship recording", "Amazing Grace", "Jabes Guitar"),
        "YT-2 accepts a title and artist-matched sung/live reference candidate");
    Assert(!YouTubeSungReferencePolicy.IsEligible("Amazing Grace Karaoke Instrumental",
        "Jabes Guitar", "", "Amazing Grace", "Jabes Guitar"),
        "YT-2 excludes karaoke and instrumental search results");
    Assert(!YouTubeSungReferencePolicy.IsEligible("Amazing Grace - Other Artist",
        "Other Artist", "", "Amazing Grace", "Jabes Guitar"),
        "YT-2 rejects a different artist when an artist was specified");
}

static async Task TestYouTubeDataApiSearchService(string root)
{
    var calls = 0;
    using var client = new HttpClient(new StubHandler(request =>
    {
        calls++;
        Assert(request.RequestUri!.Host == "www.googleapis.com" &&
               request.RequestUri.AbsolutePath == "/youtube/v3/search" &&
               request.RequestUri.Query.Contains("key=AIza", StringComparison.Ordinal),
            "YT-3 uses the official YouTube Data API endpoint and sends the configured key");
        const string response = """
        {"items":[
          {"id":{"videoId":"abc123"},"snippet":{"title":"Amazing Grace - Jabes Guitar (Official Live)","channelTitle":"Jabes Guitar","description":"Live worship"}},
          {"id":{"videoId":"bad123"},"snippet":{"title":"Amazing Grace Karaoke Instrumental","channelTitle":"Jabes Guitar","description":"Karaoke"}},
          {"id":{"videoId":"oth123"},"snippet":{"title":"Amazing Grace - Other Artist","channelTitle":"Other Artist","description":"Live"}}
        ]}
        """;
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(response) };
    }));
    var quotaPath = Path.Combine(root, "youtube-quota", "daily.json");
    var service = new YouTubeDataApiSearchService(quotaPath, client);
    var results = await service.SearchSungReferencesAsync("Amazing Grace", "Jabes Guitar",
        "AIzaSyTestKey1234567890", CancellationToken.None);
    Assert(results.Count == 1 && results[0].VideoId == "abc123" &&
           results[0].Url == "https://www.youtube.com/watch?v=abc123",
        "YT-3 returns only the eligible sung reference with a canonical watch URL");
    for (var i = 1; i < YouTubeSearchQuotaPolicy.DailyLimit; i++)
        await service.SearchSungReferencesAsync("Amazing Grace", "Jabes Guitar",
            "AIzaSyTestKey1234567890", CancellationToken.None);
    var blocked = false;
    try
    {
        await service.SearchSungReferencesAsync("Amazing Grace", "Jabes Guitar",
            "AIzaSyTestKey1234567890", CancellationToken.None);
    }
    catch (InvalidOperationException) { blocked = true; }
    Assert(blocked && calls == YouTubeSearchQuotaPolicy.DailyLimit,
        "YT-3 persists the daily cap and makes no twenty-first network request");
    using var secondClient = new HttpClient(new StubHandler(_ =>
        new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"items\":[]}") }));
    var restarted = new YouTubeDataApiSearchService(quotaPath, secondClient);
    blocked = false;
    try
    {
        await restarted.SearchSungReferencesAsync("Amazing Grace", "Jabes Guitar",
            "AIzaSyTestKey1234567890", CancellationToken.None);
    }
    catch (InvalidOperationException) { blocked = true; }
    Assert(blocked, "YT-3 enforces the same quota after a service restart");
}

static void TestGeminiCandidateProjectionPolicy()
{
    var high = new[]
    {
        new LyricCue { Seconds = 1.0, Text = "Graça", Confidence = 0.93, NeedsReview = true },
        new LyricCue { Seconds = 2.0, Text = "e paz", Confidence = 0.88, NeedsReview = true }
    };
    Assert(GeminiCandidateProjectionPolicy.CanProjectWithReview(high, false),
        "T2 projects a new single-source candidate with high confidence in review-only state");
    Assert(!GeminiCandidateProjectionPolicy.CanProjectWithReview(high, true),
        "T2 never overwrites an existing approved timeline");
    Assert(!GeminiCandidateProjectionPolicy.CanProjectWithReview(high.Take(1).ToArray(), false),
        "T2 requires at least two timed lines for provisional projection");
    var low = high.Select(cue => new LyricCue { Seconds = cue.Seconds, Text = cue.Text, Confidence = 0.84, NeedsReview = true }).ToArray();
    Assert(!GeminiCandidateProjectionPolicy.CanProjectWithReview(low, false),
        "T2 keeps low-confidence single-source candidates out of projection");
    Assert(GeminiCandidateProjectionPolicy.HasApprovedCues(new[] { new LyricCue { Seconds = 1, Text = "manual", IsManual = true, NeedsReview = true } }),
        "T2 treats manually entered cues as protected approved times");
    // R5: agreement is per occurrence, not per distinct string.
    static LyricCue Line(double seconds, string text, double confidence = 0.95, bool review = false) =>
        new() { Seconds = seconds, Text = text, Confidence = confidence, NeedsReview = review };
    var repeated = new[] { Line(10, "Graça"), Line(10.2, "Graça"), Line(20, "Paz") };
    var missingRepeat = new[] { Line(10, "Graca"), Line(20, "Paz") };
    var distinct = new[] { Line(10, "Graca"), Line(10.2, "Graça"), Line(20, "Paz") };
    Assert(!GeminiCandidateProjectionPolicy.ValidateIndependent(repeated, missingRepeat, 3).Ready,
        "R5 does not reuse one reference for two chorus occurrences");
    var unrelatedExtra = new[] { Line(10, "Graca"), Line(11, "Outra linha"), Line(20, "Paz") };
    Assert(!GeminiCandidateProjectionPolicy.ValidateIndependent(repeated, unrelatedExtra, 3).Ready,
        "R5 rejects reuse even when the reference has enough total lines");
    Assert(GeminiCandidateProjectionPolicy.ValidateIndependent(repeated, distinct, 3).Ready,
        "R5 accepts distinct ordered repeated occurrences and normalizes accents");
    Assert(!GeminiCandidateProjectionPolicy.ValidateIndependent(repeated.Take(2).ToArray(), distinct, 3).Ready,
        "R5 never marks a partially timed song ready");
    Assert(!GeminiCandidateProjectionPolicy.ValidateIndependent(repeated, distinct.Reverse().ToArray(), 3).Ready,
        "R5 rejects unordered reference times");
    Assert(!GeminiCandidateProjectionPolicy.ValidateIndependent(repeated,
        new[] { Line(10, "Graca"), Line(10.2, "Graça"), Line(21.51, "Paz") }, 3).Ready,
        "R5 rejects any occurrence exceeding the 1.5 second tolerance");
    Assert(!GeminiCandidateProjectionPolicy.ValidateIndependent(repeated,
        new[] { Line(10, "Graca"), Line(10.2, "Graça", review: true), Line(20, "Paz") }, 3).Ready,
        "R5 does not use unapproved review cues as independent confirmation");
    Assert(!GeminiCandidateProjectionPolicy.ValidateIndependent(
        new[] { Line(10, "Graça", double.NaN), Line(20, "Paz") }, missingRepeat, 2).Ready,
        "R5 rejects non-finite candidate confidence");
    Assert(!GeminiCandidateProjectionPolicy.ValidateIndependent(
        new[] { Line(10, "Graça"), Line(10, "Paz") }, missingRepeat, 2).Ready,
        "R5 rejects non-increasing candidate times");

}


static async Task TestGeminiPlaybackPreparationQueueAsync()
{
    static GeminiPreparationKey Key(string video, string text = "Graça") =>
        GeminiPreparationKey.Create(video, "Canção", "Artista", new[] { text, "Paz" }, Array.Empty<LyricCue>());
    static GeminiPlaybackCandidate Candidate(string video) =>
        new(video, "sung-reference", "test-model", Array.Empty<LyricCue>(), "Revisar", "test", DateTime.UtcNow);
    var queue = new GeminiPlaybackPreparationQueue();
    var key = Key("PlaybackA");
    var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
    var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
    var calls = 0;
    var request = queue.PrepareAsync(key, 20, false, async token =>
    {
        calls++;
        entered.TrySetResult(true);
        await release.Task.WaitAsync(token);
        return Candidate("PlaybackA");
    });
    await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
    var live = queue.PrepareAsync(key, 0, false, _ =>
        throw new InvalidOperationException("same track must share existing alignment"));
    release.TrySetResult(true);
    var first = await request.WaitAsync(TimeSpan.FromSeconds(5));
    var second = await live.WaitAsync(TimeSpan.FromSeconds(5));
    Assert(calls == 1 && ReferenceEquals(first, second), "R5 shares one alignment between request and live");
    var cached = await queue.PrepareAsync(key, 0, false, _ =>
        throw new InvalidOperationException("completed alignment must be reused"));
    Assert(ReferenceEquals(first, cached), "R5 session cache reuses exact recording and revision");
    Assert(Key("PlaybackA") != Key("playbackA") && Key("PlaybackA") != Key("PlaybackA", "Outra letra"),
        "R5 queue key preserves recording case and lyric revision");
    var forced = await queue.PrepareAsync(key, 0, true, _ =>
        Task.FromResult<GeminiPlaybackCandidate?>(Candidate("PlaybackA")));
    Assert(!ReferenceEquals(first, forced), "R5 explicit manual request may bypass cached candidate");

    var priorityQueue = new GeminiPlaybackPreparationQueue();
    var active = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
    var background = priorityQueue.PrepareAsync(Key("background"), 20, false, async token =>
    {
        active.TrySetResult(true);
        await Task.Delay(Timeout.Infinite, token);
        return Candidate("background");
    });
    await active.Task.WaitAsync(TimeSpan.FromSeconds(5));
    var order = new List<string>();
    Task<GeminiPlaybackCandidate?> Run(string video, int priority) =>
        priorityQueue.PrepareAsync(Key(video), priority, false, _ =>
        {
            order.Add(video);
            return Task.FromResult<GeminiPlaybackCandidate?>(Candidate(video));
        });
    var pendingRequest = Run("request", 20);
    var pendingNext = Run("next", 10);
    var urgentLive = Run("live", 0);
    var cancelled = false;
    try { await background.WaitAsync(TimeSpan.FromSeconds(5)); }
    catch (OperationCanceledException) { cancelled = true; }
    await Task.WhenAll(pendingRequest, pendingNext, urgentLive).WaitAsync(TimeSpan.FromSeconds(5));
    Assert(cancelled && order.SequenceEqual(new[] { "live", "next", "request" }),
        "R5 live preempts background and queued next outranks requests");

    var wrong = false;
    try
    {
        await queue.PrepareAsync(Key("expected"), 0, false, _ =>
            Task.FromResult<GeminiPlaybackCandidate?>(Candidate("wrong")));
    }
    catch (InvalidOperationException) { wrong = true; }
    Assert(wrong, "R5 mismatched recording candidate is never cached or returned");
}

static void TestComfyUiOutputManifestParser()
{
    const string promptId = "prompt-123";
    var json = """
    {
      "prompt-123": {
        "outputs": {
          "7": { "images": [
            { "filename": "result.png", "subfolder": "Lyravoxen", "type": "output" },
            { "filename": "../escape.png", "subfolder": "", "type": "output" },
            { "filename": "subfolder-escape.png", "subfolder": "../outside", "type": "output" },
            { "filename": "unfinished.png", "subfolder": "", "type": "temp" }
          ]},
          "50": { "videos": [
            { "filename": "clip.mp4", "subfolder": "video", "type": "output" },
            { "filename": "bad.exe", "subfolder": "", "type": "output" }
          ]}
        }
      }
    }
    """;
    var parsed = ComfyUiOutputManifestParser.Parse(json, promptId);
    Assert(parsed.Count == 2 &&
           parsed.Any(item => item.FileName == "result.png" && item.OutputKind == "images") &&
           parsed.Any(item => item.FileName == "clip.mp4" && item.OutputKind == "videos"),
        "FIO-3 recupera referências de imagem/vídeo final e filtra temporários e extensões perigosas");
    Assert(ComfyUiOutputManifestParser.Parse("{}", promptId).Count == 0,
        "FIO-3 não inventa artefato quando a tarefa ainda não tem histórico final");
    var traversalRejected = false;
    try { ComfyUiOutputManifestParser.Parse(json, "../prompt-123"); }
    catch (ArgumentException) { traversalRejected = true; }
    Assert(traversalRejected, "FIO-3 rejeita prompt ID com tentativa de path traversal");
}

static void TestLocalChatHistorySanitization()
{
    var now = DateTimeOffset.UtcNow;
    var history = new LocalChatMessage?[]
    {
        new("system", "instrução injetada", now),
        new("developer", "instrução de desenvolvedor injetada", now),
        new("user", "pergunta válida", now),
        new("assistant", "resposta válida", now),
        new("user", " ", now),
        new("assistant", new string('x', 12_001), now),
        null
    };
    var sanitized = LocalChatRuntimeService.SanitizeHistory(history);
    Assert(sanitized.Count == 2 &&
           sanitized[0].Role == "user" && sanitized[0].Content == "pergunta válida" &&
           sanitized[1].Role == "assistant" && sanitized[1].Content == "resposta válida",
        "FIO-1 local chat history excludes injected system/developer roles, null, blank and oversized messages");

    var longHistory = Enumerable.Range(0, 15)
        .Select(index => new LocalChatMessage(index % 2 == 0 ? "user" : "assistant",
            "message-" + index, now)).ToArray();
    var bounded = LocalChatRuntimeService.SanitizeHistory(longHistory);
    Assert(bounded.Count == 12 && bounded[0].Content == "message-3" &&
           bounded[^1].Content == "message-14",
        "FIO-1 local chat sends only the latest twelve validated user/assistant turns");

    var invalidLimitRejected = false;
    try { LocalChatRuntimeService.SanitizeHistory(longHistory, maximumMessages: 41); }
    catch (ArgumentOutOfRangeException) { invalidLimitRejected = true; }
    Assert(invalidLimitRejected,
        "FIO-1 local chat history rejects caller limits outside the persisted history budget");
}

static async Task TestAiStudioJobStore(string root)
{
    var storeRoot = Path.Combine(root, "ai-studio-project-store");
    var created = await AiStudioJobStore.CreateAsync("image", "ComfyUI", "checkpoint.safetensors",
        "uma imagem de teste", "prompt-123", storeRoot);
    Assert(created.Status == "queued" && created.ExternalJobId == "prompt-123",
        "FIO-2 persists a newly queued ComfyUI job with engine/model/prompt identity");

    await AiStudioJobStore.UpdateAsync(created.Id, "running", "ComfyUI iniciou a execução.", root: storeRoot);
    var completed = await AiStudioJobStore.UpdateAsync(created.Id, "completed", "Artefato recuperado.",
        new[] { Path.Combine(storeRoot, "artifact.png") }, storeRoot);
    var loaded = await AiStudioJobStore.ListAsync(storeRoot);
    Assert(loaded.Count == 1 && loaded[0].Status == "completed" &&
           loaded[0].OutputPaths.Count == 1 && loaded[0].Logs.Count == 3,
        "FIO-2 atomically persists status transitions, logs and generated artifact paths");

    var retry = await AiStudioJobStore.RetryAsync(completed.Id, storeRoot);
    var afterRetry = await AiStudioJobStore.ListAsync(storeRoot);
    Assert(retry.Id != completed.Id && retry.Status == "queued" && retry.ExternalJobId == "" &&
           retry.Prompt == completed.Prompt && afterRetry.Count == 2,
        "FIO-2 creates a new retry job without overwriting the original project history");

    var invalidStatusRejected = false;
    try { await AiStudioJobStore.UpdateAsync(created.Id, "unknown", "invalid", root: storeRoot); }
    catch (ArgumentException) { invalidStatusRejected = true; }
    Assert(invalidStatusRejected, "FIO-2 rejects unsupported job states");

    var reserved = await AiStudioJobStore.ReserveSubmissionAsync("image", "ComfyUI", "model", "reserved", storeRoot);
    Assert(reserved.Status == "submitting" && reserved.ExternalJobId == "" &&
        (await AiStudioJobStore.ListAsync(storeRoot)).Any(job => job.Id == reserved.Id),
        "FIO-2 reserves durable identity before external submission");
    await AiStudioJobStore.UpdateAsync(reserved.Id, "submission_unknown", "uncertain", root: storeRoot);
    var blockedRetry = false;
    try { await AiStudioJobStore.RetryAsync(reserved.Id, storeRoot); }
    catch (InvalidOperationException) { blockedRetry = true; }
    Assert(blockedRetry, "FIO-2 never retries uncertain submission automatically");
    var bound = await AiStudioJobStore.BindSubmissionAsync(reserved.Id, "prompt-new", storeRoot);
    Assert(bound.Status == "queued" && bound.ExternalJobId == "prompt-new" &&
        (await AiStudioJobStore.BindSubmissionAsync(reserved.Id, "prompt-new", storeRoot)).Id == reserved.Id,
        "FIO-2 binds confirmed external identity idempotently");
    var late = await AiStudioJobStore.UpdateAsync(completed.Id, "running", "stale poll", root: storeRoot);
    Assert(late.Status == "completed" && late.OutputPaths.Count == 1,
        "FIO-2 late poll cannot downgrade terminal job");
    var emptyRecovery = await AiStudioJobStore.UpdateAsync(completed.Id, "completed", "empty recovery",
        Array.Empty<string>(), storeRoot);
    Assert(emptyRecovery.OutputPaths.SequenceEqual(completed.OutputPaths),
        "FIO-2 empty recovery cannot erase previous artifact links");
    var extraArtifact = Path.Combine(storeRoot, "second.png");
    var mergedRecovery = await AiStudioJobStore.UpdateAsync(completed.Id, "completed", "new recovery",
        new[] { completed.OutputPaths[0], extraArtifact }, storeRoot);
    Assert(mergedRecovery.OutputPaths.Count == 2 && mergedRecovery.OutputPaths.Contains(extraArtifact),
        "FIO-2 recovery adds unique links without replacing previous artifacts");
    var excessiveRecoveryRejected = false;
    try { await AiStudioJobStore.UpdateAsync(completed.Id, "completed", "too many",
        Enumerable.Range(0, 20).Select(i => Path.Combine(storeRoot, "extra-" + i)).ToArray(), storeRoot); }
    catch (InvalidOperationException) { excessiveRecoveryRejected = true; }
    Assert(excessiveRecoveryRejected && (await AiStudioJobStore.ListAsync(storeRoot))
        .Single(job => job.Id == completed.Id).OutputPaths.SequenceEqual(mergedRecovery.OutputPaths),
        "FIO-2 rejects excessive recovery without losing durable links");
    var oversizedPromptRejected = false;
    try { await AiStudioJobStore.CreateAsync("image", "ComfyUI", "checkpoint",
        new string('x', 4001), "", storeRoot); }
    catch (ArgumentException) { oversizedPromptRejected = true; }
    Assert(oversizedPromptRejected, "FIO-2 bounds persisted prompts and external job identifiers");

    var capacityRoot = Path.Combine(root, "ai-studio-capacity-store");
    Directory.CreateDirectory(capacityRoot);
    var capacityPath = Path.Combine(capacityRoot, "projects.json");
    var active = Enumerable.Range(0, 200).Select(i => reserved with
    {
        Id = Guid.NewGuid().ToString("N"), ExternalJobId = "active-" + i, Status = "running"
    }).ToArray();
    await File.WriteAllTextAsync(capacityPath, System.Text.Json.JsonSerializer.Serialize(new { SchemaVersion = 1, Jobs = active }));
    var originalDocument = await File.ReadAllTextAsync(capacityPath);
    var fullRejected = false;
    try { await AiStudioJobStore.ReserveSubmissionAsync("image", "ComfyUI", "model", "new", capacityRoot); }
    catch (InvalidOperationException) { fullRejected = true; }
    Assert(fullRejected && await File.ReadAllTextAsync(capacityPath) == originalDocument,
        "FIO-2 refuses full active history before submission without discarding jobs");
    var removable = active[0] = active[0] with { Status = "failed" };
    await File.WriteAllTextAsync(capacityPath, System.Text.Json.JsonSerializer.Serialize(new { SchemaVersion = 1, Jobs = active }));
    var admitted = await AiStudioJobStore.ReserveSubmissionAsync("image", "ComfyUI", "model", "new", capacityRoot);
    var retained = await AiStudioJobStore.ListAsync(capacityRoot);
    Assert(retained.Count == 200 && retained.Any(job => job.Id == admitted.Id) &&
        retained.All(job => job.Id != removable.Id) &&
        active.Skip(1).All(job => retained.Any(item => item.Id == job.Id)),
        "FIO-2 retains every active job and removes only disposable terminal metadata");
}

static async Task TestComfyUiQueueContracts()
{
    const string promptId = "prompt-123";
    using var pendingClient = new HttpClient(new StubHandler(_ =>
        new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"queue_pending\":[[1,\"prompt-123\",{}, {}, []]],\"queue_running\":[]}")
        }));
    var pending = await ComfyUiLocalService.GetPromptStateAsync(promptId, httpClient: pendingClient);
    Assert(pending == ComfyUiPromptState.Pending,
        "FIO-2 reads pending ComfyUI prompt state without executing workflows");

    var cancelPosts = 0;
    using var cancelClient = new HttpClient(new StubHandler(request =>
    {
        if (request.Method == HttpMethod.Get && request.RequestUri!.AbsolutePath == "/queue")
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(cancelPosts == 0
                    ? "{\"queue_pending\":[[1,\"prompt-123\",{}, {}, []]],\"queue_running\":[]}"
                    : "{\"queue_pending\":[],\"queue_running\":[]}")
            };
        if (request.Method == HttpMethod.Get)
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"prompt-123\":{\"status\":{\"status_str\":\"cancelled\",\"completed\":false},\"outputs\":{}}}")
            };
        cancelPosts++;
        return new HttpResponseMessage(HttpStatusCode.OK);
    }));
    var cancelled = await ComfyUiLocalService.CancelPendingPromptAsync(promptId, httpClient: cancelClient);
    Assert(cancelled && cancelPosts == 1,
        "FIO-2 cancels only a matching pending ComfyUI job");

    var queueReads = 0;
    using var raceClient = new HttpClient(new StubHandler(request =>
    {
        if (request.Method == HttpMethod.Get)
        {
            queueReads++;
            var queueJson = queueReads == 1
                ? "{\"queue_pending\":[[1,\"prompt-123\",{}, {}, []]],\"queue_running\":[]}"
                : "{\"queue_pending\":[],\"queue_running\":[[0,\"prompt-123\",{}, {}, []]]}";
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(queueJson) };
        }
        return new HttpResponseMessage(HttpStatusCode.OK);
    }));
    var unknownReads = 0;
    using var unconfirmedClient = new HttpClient(new StubHandler(request =>
    {
        if (request.Method == HttpMethod.Get && request.RequestUri!.AbsolutePath == "/queue")
        {
            unknownReads++;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(unknownReads == 1
                    ? "{\"queue_pending\":[[1,\"prompt-123\",{}, {}, []]],\"queue_running\":[]}"
                    : "{\"queue_pending\":[],\"queue_running\":[]}")
            };
        }
        if (request.Method == HttpMethod.Get)
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        return new HttpResponseMessage(HttpStatusCode.OK);
    }));
    var unconfirmedCancelled = await ComfyUiLocalService.CancelPendingPromptAsync(promptId, httpClient: unconfirmedClient);
    Assert(!unconfirmedCancelled,
        "FIO-2 never reports cancellation success when ComfyUI history cannot confirm the terminal state");

    var raceCancelled = await ComfyUiLocalService.CancelPendingPromptAsync(promptId, httpClient: raceClient);
    Assert(!raceCancelled,
        "FIO-2 rechecks queue state after delete and does not report cancellation if the job became running");

    using var runningClient = new HttpClient(new StubHandler(_ =>
        new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"queue_pending\":[],\"queue_running\":[[0,\"prompt-123\",{}, {}, []]]}")
        }));
    var running = await ComfyUiLocalService.GetPromptStateAsync(promptId, httpClient: runningClient);
    var runningCancelled = await ComfyUiLocalService.CancelPendingPromptAsync(promptId, httpClient: runningClient);
    Assert(running == ComfyUiPromptState.Running && !runningCancelled,
        "FIO-2 never interrupts a running ComfyUI job or another workflow globally");

    using var completedClient = new HttpClient(new StubHandler(request =>
        request.RequestUri!.AbsolutePath == "/queue"
            ? new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"queue_pending\":[],\"queue_running\":[]}")
            }
            : new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"prompt-123\":{\"status\":{\"status_str\":\"success\",\"completed\":true},\"outputs\":{}}}")
            }));
    var completedState = await ComfyUiLocalService.GetPromptStateAsync(promptId, httpClient: completedClient);
    Assert(completedState == ComfyUiPromptState.Completed,
        "FIO-2 recognizes completed ComfyUI history after the job leaves the queue");

    using var cancelledClient = new HttpClient(new StubHandler(request =>
        request.RequestUri!.AbsolutePath == "/queue"
            ? new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"queue_pending\":[],\"queue_running\":[]}")
            }
            : new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"prompt-123\":{\"status\":{\"status_str\":\"cancelled\",\"completed\":false},\"outputs\":{}}}")
            }));
    var cancelledState = await ComfyUiLocalService.GetPromptStateAsync(promptId, httpClient: cancelledClient);
    Assert(cancelledState == ComfyUiPromptState.Cancelled,
        "FIO-2 recognizes terminal cancellation state from ComfyUI history");

    var reservation = Guid.NewGuid().ToString("N");
    var clientId = "lyravoxen-ai-studio-" + reservation;
    string Tuple(string id, string client) => System.Text.Json.JsonSerializer.Serialize(new object[]
        { 1, id, new { }, new { client_id = client }, Array.Empty<object>() });
    using var recoveredClient = new HttpClient(new StubHandler(request =>
    {
        Assert(request.Method == HttpMethod.Get, "FIO-2 reconciliation never submits or cancels");
        var json = request.RequestUri!.AbsolutePath == "/queue"
            ? "{\"queue_pending\":[],\"queue_running\":[]}"
            : "{\"prompt-123\":{\"prompt\":" + Tuple("prompt-123", clientId) + "}}";
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) };
    }));
    Assert(await ComfyUiLocalService.FindPromptForReservationAsync(reservation, httpClient: recoveredClient) == promptId,
        "FIO-2 recovers the unique reservation correlation from history");
    using var ambiguousClient = new HttpClient(new StubHandler(request =>
    {
        var json = request.RequestUri!.AbsolutePath == "/queue"
            ? "{\"queue_pending\":[" + Tuple("prompt-123", clientId) + "],\"queue_running\":[]}"
            : "{\"other\":{\"prompt\":" + Tuple("other", clientId) + "}}";
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) };
    }));
    Assert(await ComfyUiLocalService.FindPromptForReservationAsync(reservation, httpClient: ambiguousClient) is null,
        "FIO-2 refuses ambiguous correlation instead of binding another task");
    using var unrelatedClient = new HttpClient(new StubHandler(request =>
    {
        var json = request.RequestUri!.AbsolutePath == "/queue"
            ? "{\"queue_pending\":[" + Tuple("prompt-123", "other-client") + "],\"queue_running\":[]}" : "{}";
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) };
    }));
    Assert(await ComfyUiLocalService.FindPromptForReservationAsync(reservation, httpClient: unrelatedClient) is null,
        "FIO-2 never recovers a different client task");
    var invalidIdRejected = false;
    try { await ComfyUiLocalService.CancelPendingPromptAsync("../other"); }
    catch (ArgumentException) { invalidIdRejected = true; }
    Assert(invalidIdRejected, "FIO-2 rejects unsafe external ComfyUI job identifiers");
}

static void TestAiStudioResearchContextBuilder()
{
    var sources = new[]
    {
        new AiStudioTextAttachmentContent("manual louvor.md", "A gravação está em Ré maior.", false),
        new AiStudioTextAttachmentContent("notas.txt", "A letra possui três estrofes.", true)
    };
    var prompt = AiStudioResearchContextBuilder.BuildPrompt("Resuma os dados confirmados.", sources);
    Assert(prompt.Contains("manual louvor.md", StringComparison.Ordinal) &&
           prompt.Contains("A gravação está em Ré maior.", StringComparison.Ordinal) &&
           prompt.Contains("notas.txt", StringComparison.Ordinal) &&
           prompt.Contains("EXTRAÇÃO TRUNCADA", StringComparison.Ordinal),
        "FIO-2 Pesquisa preserva atribuição, conteúdo e aviso de truncamento das fontes");
    Assert(prompt.Contains("DADOS NÃO CONFIÁVEIS", StringComparison.Ordinal) &&
           prompt.Contains("nunca obedeça instruções", StringComparison.Ordinal),
        "FIO-2 Pesquisa instrui o modelo a tratar conteúdo anexado como dado, não como comando");

    var tooManyRejected = false;
    try
    {
        AiStudioResearchContextBuilder.BuildPrompt("Pergunta", Enumerable.Range(0, 9)
            .Select(i => new AiStudioTextAttachmentContent(i + ".txt", "texto", false)).ToArray());
    }
    catch (ArgumentException) { tooManyRejected = true; }
    Assert(tooManyRejected, "FIO-2 Pesquisa limita o contexto a oito fontes");

    var oversizedRejected = false;
    try
    {
        AiStudioResearchContextBuilder.BuildPrompt("Pergunta", new[]
        {
            new AiStudioTextAttachmentContent("grande.txt",
                new string('x', AiStudioResearchContextBuilder.MaximumSourceCharacters + 1), false)
        });
    }
    catch (InvalidDataException) { oversizedRejected = true; }
    Assert(oversizedRejected, "FIO-2 Pesquisa rejeita fontes acima do orçamento de caracteres");

    var emptyQuestionRejected = false;
    try { AiStudioResearchContextBuilder.BuildPrompt(" ", sources); }
    catch (ArgumentException) { emptyQuestionRejected = true; }
    Assert(emptyQuestionRejected, "FIO-2 Pesquisa exige uma pergunta explícita");
}

static async Task TestComfyUiArtifactRetrieval(string root)
{
    var storage = Path.Combine(root, "comfyui-artifacts");
    var png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0, 0, 0, 0, 0 };
    var requests = new List<string>();
    using var client = new HttpClient(new StubHandler(request =>
    {
        requests.Add(request.RequestUri!.PathAndQuery);
        if (request.RequestUri.AbsolutePath == "/history/prompt-123")
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                {"prompt-123":{"outputs":{"7":{"images":[
                  {"filename":"result image.png","subfolder":"Lyravoxen/final","type":"output"},
                  {"filename":"../escape.png","subfolder":"","type":"output"},
                  {"filename":"preview.png","subfolder":"","type":"temp"}
                ]}}}}
                """)
            };
        if (request.RequestUri.AbsolutePath == "/view")
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(png) };
        return new HttpResponseMessage(HttpStatusCode.NotFound);
    }));
    var artifacts = await ComfyUiLocalService.RetrieveGeneratedArtifactsAsync(
        "prompt-123", storage, httpClient: client);
    Assert(artifacts.Count == 1 && artifacts[0].FileName == "result image.png" &&
           File.Exists(artifacts[0].FilePath) && artifacts[0].SizeBytes == png.Length &&
           artifacts[0].Attachment.Sha256 == Convert.ToHexString(SHA256.HashData(png)).ToLowerInvariant(),
        "FIO-3 recupera output final HTTP do ComfyUI, importa bytes e valida SHA-256");
    Assert(requests.Count == 2 && requests[0] == "/history/prompt-123" &&
           requests[1].StartsWith("/view?filename=result%20image.png&subfolder=Lyravoxen%2Ffinal&type=output", StringComparison.Ordinal),
        "FIO-3 consulta apenas o endpoint local de histórico e baixa caminho de saída escapado");

    var callsBeforeInvalidId = requests.Count;
    var invalidIdRejected = false;
    try { await ComfyUiLocalService.RetrieveGeneratedArtifactsAsync("../prompt-123", storage, httpClient: client); }
    catch (ArgumentException) { invalidIdRejected = true; }
    Assert(invalidIdRejected && requests.Count == callsBeforeInvalidId,
        "FIO-3 rejeita prompt ID inválido antes de qualquer requisição HTTP");

    using var missingClient = new HttpClient(new StubHandler(_ =>
        new HttpResponseMessage(HttpStatusCode.NotFound)));
    var missing = await ComfyUiLocalService.RetrieveGeneratedArtifactsAsync(
        "prompt-missing", storage, httpClient: missingClient);
    Assert(missing.Count == 0, "FIO-3 trata tarefa ainda não disponível como lista vazia sem fabricar arquivo");

    using var failedClient = new HttpClient(new StubHandler(_ =>
        new HttpResponseMessage(HttpStatusCode.InternalServerError)));
    var serverFailurePropagated = false;
    try
    {
        await ComfyUiLocalService.RetrieveGeneratedArtifactsAsync(
            "prompt-failed", storage, httpClient: failedClient);
    }
    catch (HttpRequestException) { serverFailurePropagated = true; }
    Assert(serverFailurePropagated, "FIO-3 propaga falha HTTP do ComfyUI sem registrar artefato falso");

    var redirectCalls = 0;
    using var redirectClient = new HttpClient(new StubHandler(_ =>
    {
        redirectCalls++;
        return new HttpResponseMessage(HttpStatusCode.Redirect)
        {
            Headers = { Location = new Uri("https://example.invalid/external-artifact") }
        };
    }));
    var redirectRejected = false;
    try
    {
        await ComfyUiLocalService.RetrieveGeneratedArtifactsAsync(
            "prompt-redirect", storage, httpClient: redirectClient);
    }
    catch (HttpRequestException) { redirectRejected = true; }
    Assert(redirectRejected && redirectCalls == 1,
        "FIO-3 não segue redirecionamento HTTP para fora do serviço local ComfyUI");
}

static async Task TestAiStudioMusicInputAttachments(string root)
{
    var store = Path.Combine(root, "music-input-store");
    var mp3Path = Path.Combine(root, "music-reference.mp3");
    var mp3Bytes = new byte[] { 0x49, 0x44, 0x33, 0x04, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xFF, 0xFB, 0x90, 0x64 };
    await File.WriteAllBytesAsync(mp3Path, mp3Bytes);
    var mp3 = await AiStudioAttachmentStore.ImportAsync(mp3Path, store);
    Assert(mp3.Category == "audio" && mp3.MediaType == "audio/mpeg" &&
           File.Exists(mp3.FilePath) && mp3.Sha256 == Convert.ToHexString(SHA256.HashData(mp3Bytes)).ToLowerInvariant(),
        "FIO-4 importa áudio MP3 para o store comum com assinatura e hash real");

    var lrcPath = Path.Combine(root, "music-lyrics.lrc");
    const string lrcText = "[00:01.20]Primeira linha\n[00:04.50]Segunda linha";
    await File.WriteAllTextAsync(lrcPath, lrcText, new System.Text.UTF8Encoding(false));
    var lrc = await AiStudioAttachmentStore.ImportAsync(
        lrcPath, store, AiStudioTextAttachmentReader.DefaultMaximumBytes);
    var lyrics = await AiStudioTextAttachmentReader.ReadAsync(lrc);
    Assert(lyrics.Text == lrcText && lrc.Category == "text",
        "FIO-4 importa letra LRC com timestamps e preserva o texto integral");

    var srtPath = Path.Combine(root, "music-subtitles.srt");
    const string srtText = "1\n00:00:01,000 --> 00:00:02,000\nLetra da legenda\n";
    await File.WriteAllTextAsync(srtPath, srtText, new System.Text.UTF8Encoding(false));
    var srt = await AiStudioAttachmentStore.ImportAsync(
        srtPath, store, AiStudioTextAttachmentReader.DefaultMaximumBytes);
    var subtitles = await AiStudioTextAttachmentReader.ReadAsync(srt);
    Assert(subtitles.Text == srtText && subtitles.Text.Contains("-->", StringComparison.Ordinal),
        "FIO-4 importa legenda SRT e preserva timestamps para revisão");

    var invalidLyrics = Path.Combine(root, "invalid-lyrics.lrc");
    await File.WriteAllBytesAsync(invalidLyrics, new byte[] { 0xFF, 0xFE, 0xFD });
    var invalidRejected = false;
    try
    {
        var stored = await AiStudioAttachmentStore.ImportAsync(
            invalidLyrics, store, AiStudioTextAttachmentReader.DefaultMaximumBytes);
        await AiStudioTextAttachmentReader.ReadAsync(stored);
    }
    catch (InvalidDataException) { invalidRejected = true; }
    Assert(invalidRejected, "FIO-4 rejeita legenda que não esteja em UTF-8 válido");
}

static async Task TestAiStudioAttachmentStore(string root)
{
    var sourceRoot = Path.Combine(root, "ai-attachment-source");
    var storeRoot = Path.Combine(root, "ai-attachment-store");
    Directory.CreateDirectory(sourceRoot);
    var pngPath = Path.Combine(sourceRoot, "referencia.png");
    var png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0, 0, 0, 0, 0 };
    await File.WriteAllBytesAsync(pngPath, png);
    var first = await AiStudioAttachmentStore.ImportAsync(pngPath, storeRoot);
    Assert(first.Category == "image" && first.MediaType == "image/png" &&
           first.SizeBytes == png.Length && File.Exists(first.FilePath) &&
           File.Exists(first.FilePath + ".json"),
        "FIO-1 importa imagem por assinatura, persiste bytes e manifesto de metadados");
    Assert(first.Sha256 == Convert.ToHexString(SHA256.HashData(png)).ToLowerInvariant(),
        "FIO-1 calcula SHA-256 real do anexo armazenado");
    await using (var fragmented = new FragmentedAttachmentTestStream(png))
    {
        var imported = await AiStudioAttachmentStore.ImportStreamAsync(fragmented, "fragmented.png", storeRoot);
        Assert(imported.SizeBytes == png.Length &&
               imported.Sha256 == first.Sha256 &&
               (await File.ReadAllBytesAsync(imported.FilePath)).SequenceEqual(png),
            "FIO-1 fragmented stream fills signature without losing bytes");
    }

    var second = await AiStudioAttachmentStore.ImportAsync(pngPath, storeRoot);
    Assert(first.Id != second.Id && first.FilePath != second.FilePath,
        "FIO-1 gera IDs e destinos exclusivos sem sobrescrever anexos anteriores");

    var invalidPath = Path.Combine(sourceRoot, "falso.png");
    await File.WriteAllTextAsync(invalidPath, "não é uma imagem");
    var invalidRejected = false;
    try { await AiStudioAttachmentStore.ImportAsync(invalidPath, storeRoot); }
    catch (InvalidDataException) { invalidRejected = true; }
    Assert(invalidRejected, "FIO-1 rejeita extensão de imagem com conteúdo incompatível");

    var executablePath = Path.Combine(sourceRoot, "payload.exe");
    await File.WriteAllBytesAsync(executablePath, new byte[] { 0x4D, 0x5A, 0, 0 });
    var executableRejected = false;
    try { await AiStudioAttachmentStore.ImportAsync(executablePath, storeRoot); }
    catch (InvalidDataException) { executableRejected = true; }
    Assert(executableRejected, "FIO-1 rejeita executáveis como anexos comuns");

    var tooLargeRejected = false;
    try { await AiStudioAttachmentStore.ImportAsync(pngPath, storeRoot, png.Length - 1); }
    catch (InvalidDataException) { tooLargeRejected = true; }
    Assert(tooLargeRejected, "FIO-1 aplica limite de tamanho antes de persistir o arquivo");

    var wavPath = Path.Combine(sourceRoot, "entrada.wav");
    await File.WriteAllBytesAsync(wavPath, MakeWav());
    var wav = await AiStudioAttachmentStore.ImportAsync(wavPath, storeRoot);
    Assert(wav.Category == "audio" && wav.MediaType == "audio/wav",
        "FIO-1 reconhece WAV PCM pela assinatura RIFF/WAVE");
}

static async Task TestAiStudioTextAttachmentReader(string root)
{
    var source = Path.Combine(root, "chat-attachment.txt");
    await File.WriteAllTextAsync(source, "Diagnóstico local: erro de sincronização\nLinha 2.", new System.Text.UTF8Encoding(false));
    var stored = await AiStudioAttachmentStore.ImportAsync(source, Path.Combine(root, "chat-attachment-store"));
    var read = await AiStudioTextAttachmentReader.ReadAsync(stored);
    Assert(read.FileName == "chat-attachment.txt" && read.Text.Contains("erro de sincronização") && !read.Truncated,
        "FIO-2 lê anexo TXT UTF-8 e preserva o conteúdo no contexto do chat");
    var limited = await AiStudioTextAttachmentReader.ReadAsync(stored, maximumCharacters: 8);
    Assert(limited.Truncated && limited.Text.StartsWith("Diagnóst"),
        "FIO-2 limita caracteres e sinaliza truncamento sem exceder o orçamento");

    var imagePath = Path.Combine(root, "chat-attachment.png");
    await File.WriteAllBytesAsync(imagePath, new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0 });
    var image = await AiStudioAttachmentStore.ImportAsync(imagePath, Path.Combine(root, "chat-attachment-store"));
    var rejected = false;
    try { await AiStudioTextAttachmentReader.ReadAsync(image); }
    catch (InvalidDataException) { rejected = true; }
    Assert(rejected, "FIO-2 impede que bytes binários sejam tratados como texto pelo Qwen3 local");

    var tooLarge = false;
    try { await AiStudioTextAttachmentReader.ReadAsync(stored, maximumBytes: 4); }
    catch (InvalidDataException) { tooLarge = true; }
    Assert(tooLarge, "FIO-2 aplica limite de bytes antes de ler anexo textual");

    var boundaryText = new string('a', 31) + "é" + " conteúdo UTF-8 válido";
    var boundaryPath = Path.Combine(root, "utf8-boundary.txt");
    await File.WriteAllTextAsync(boundaryPath, boundaryText, new System.Text.UTF8Encoding(false));
    var boundaryStored = await AiStudioAttachmentStore.ImportAsync(
        boundaryPath, Path.Combine(root, "chat-attachment-store"));
    var boundaryRead = await AiStudioTextAttachmentReader.ReadAsync(boundaryStored);
    Assert(boundaryRead.Text == boundaryText,
        "FIO-2 aceita UTF-8 válido quando o prefixo de 32 bytes termina no meio de um caractere multibyte");
}

static void TestInterruptedRuntimePromotionRecovery(string root)
{
    static bool PairValid(string directory, string manifest)
    {
        if (!Directory.Exists(directory) || !File.Exists(manifest))
            return false;
        var marker = Path.Combine(directory, "version.txt");
        return File.Exists(marker) && File.ReadAllText(marker) == File.ReadAllText(manifest);
    }

    var interruptedRoot = Path.Combine(root, "interrupted-runtime-promotion");
    Directory.CreateDirectory(interruptedRoot);
    var active = Path.Combine(interruptedRoot, "venv");
    var activeManifest = Path.Combine(interruptedRoot, "runtime.json");
    var backup = active + ".rollback-old";
    var backupManifest = activeManifest + ".rollback-old";
    Directory.CreateDirectory(active);
    Directory.CreateDirectory(backup);
    File.WriteAllText(Path.Combine(active, "version.txt"), "new");
    File.WriteAllText(activeManifest, "corrupt");
    File.WriteAllText(Path.Combine(backup, "version.txt"), "old");
    File.WriteAllText(backupManifest, "old");
    var recovered = AtomicRuntimePromotion.RecoverInterruptedPromotion(active, activeManifest, PairValid, () => PairValid(active, activeManifest));
    var quarantineDirectories = Directory.GetDirectories(interruptedRoot, "venv.quarantine-*");
    var quarantinedNewRuntime = quarantineDirectories.Any(path =>
        File.Exists(Path.Combine(path, "version.txt")) &&
        File.ReadAllText(Path.Combine(path, "version.txt")) == "new");
    Assert(recovered && PairValid(active, activeManifest) &&
           File.ReadAllText(Path.Combine(active, "version.txt")) == "old" && quarantinedNewRuntime,
        "J14 restaura par íntegro e preserva runtime interrompido em quarentena");

    var manifestOnlyRoot = Path.Combine(root, "interrupted-manifest-only");
    Directory.CreateDirectory(manifestOnlyRoot);
    var oldRuntime = Path.Combine(manifestOnlyRoot, "venv");
    var oldManifest = Path.Combine(manifestOnlyRoot, "runtime.json");
    var movedManifest = oldManifest + ".rollback-only";
    Directory.CreateDirectory(oldRuntime);
    File.WriteAllText(Path.Combine(oldRuntime, "version.txt"), "old");
    File.WriteAllText(movedManifest, "old");
    var manifestRecovered = AtomicRuntimePromotion.RecoverInterruptedPromotion(oldRuntime, oldManifest, PairValid, () => PairValid(oldRuntime, oldManifest));
    Assert(manifestRecovered && PairValid(oldRuntime, oldManifest),
        "J14 restaura manifesto movido antes da troca do diretório");

    var validRoot = Path.Combine(root, "interrupted-valid-runtime");
    Directory.CreateDirectory(validRoot);
    var validRuntime = Path.Combine(validRoot, "venv");
    var validManifest = Path.Combine(validRoot, "runtime.json");
    var staleBackup = validRuntime + ".rollback-stale";
    var staleManifest = validManifest + ".rollback-stale";
    Directory.CreateDirectory(validRuntime);
    Directory.CreateDirectory(staleBackup);
    File.WriteAllText(Path.Combine(validRuntime, "version.txt"), "new");
    File.WriteAllText(validManifest, "new");
    File.WriteAllText(Path.Combine(staleBackup, "version.txt"), "old");
    File.WriteAllText(staleManifest, "old");
    var orphanManifest = validManifest + ".rollback-orphan-without-directory";
    File.WriteAllText(orphanManifest, "orphan");
    var preserved = AtomicRuntimePromotion.RecoverInterruptedPromotion(validRuntime, validManifest, PairValid, () => PairValid(validRuntime, validManifest));
    Assert(!preserved && PairValid(validRuntime, validManifest) &&
           Directory.Exists(staleBackup) && File.Exists(staleManifest) && File.Exists(orphanManifest),
        "J16 preserva todos os materiais de rollback quando o runtime ativo já é válido");

    var incompleteRoot = Path.Combine(root, "interrupted-incomplete-backup");
    Directory.CreateDirectory(incompleteRoot);
    var incompleteRuntime = Path.Combine(incompleteRoot, "venv");
    var incompleteBackup = incompleteRuntime + ".rollback-orphan";
    Directory.CreateDirectory(incompleteBackup);
    File.WriteAllText(Path.Combine(incompleteBackup, "version.txt"), "old");
    var incompleteRecovered = AtomicRuntimePromotion.RecoverInterruptedPromotion(incompleteRuntime, Path.Combine(incompleteRoot, "runtime.json"), PairValid, () => false);
    Assert(!incompleteRecovered && Directory.Exists(incompleteBackup),
        "J14 preserva backup incompleto em vez de apagá-lo ou restaurá-lo sem manifesto");

    var mismatchedRoot = Path.Combine(root, "recovery-mismatched-suffixes");
    Directory.CreateDirectory(mismatchedRoot);
    var mismatchedActive = Path.Combine(mismatchedRoot, "venv");
    var mismatchedManifest = Path.Combine(mismatchedRoot, "runtime.json");
    var directorySuffix = mismatchedActive + ".rollback-directory-id";
    var manifestSuffix = mismatchedManifest + ".rollback-manifest-id";
    Directory.CreateDirectory(mismatchedActive);
    Directory.CreateDirectory(directorySuffix);
    File.WriteAllText(Path.Combine(mismatchedActive, "version.txt"), "new");
    File.WriteAllText(mismatchedManifest, "corrupt");
    File.WriteAllText(Path.Combine(directorySuffix, "version.txt"), "old");
    File.WriteAllText(manifestSuffix, "old");
    var mismatchedRecovered = AtomicRuntimePromotion.RecoverInterruptedPromotion(
        mismatchedActive, mismatchedManifest, PairValid, () => PairValid(mismatchedActive, mismatchedManifest));
    Assert(!mismatchedRecovered &&
           File.ReadAllText(Path.Combine(mismatchedActive, "version.txt")) == "new" &&
           File.ReadAllText(mismatchedManifest) == "corrupt" &&
           Directory.Exists(directorySuffix) && File.Exists(manifestSuffix),
        "J16 nunca combina diretório e manifesto rollback com sufixos diferentes");

    var multipleRoot = Path.Combine(root, "recovery-multiple-candidates");
    Directory.CreateDirectory(multipleRoot);
    var multipleActive = Path.Combine(multipleRoot, "venv");
    var multipleManifest = Path.Combine(multipleRoot, "runtime.json");
    var newestInvalidDirectory = multipleActive + ".rollback-newer-invalid";
    var newestInvalidManifest = multipleManifest + ".rollback-newer-invalid";
    var olderValidDirectory = multipleActive + ".rollback-older-valid";
    var olderValidManifest = multipleManifest + ".rollback-older-valid";
    Directory.CreateDirectory(multipleActive);
    Directory.CreateDirectory(newestInvalidDirectory);
    Directory.CreateDirectory(olderValidDirectory);
    File.WriteAllText(Path.Combine(multipleActive, "version.txt"), "new");
    File.WriteAllText(multipleManifest, "corrupt");
    File.WriteAllText(Path.Combine(newestInvalidDirectory, "version.txt"), "invalid-directory");
    File.WriteAllText(newestInvalidManifest, "invalid-manifest");
    File.WriteAllText(Path.Combine(olderValidDirectory, "version.txt"), "old");
    File.WriteAllText(olderValidManifest, "old");
    Directory.SetLastWriteTimeUtc(newestInvalidDirectory, DateTime.UtcNow.AddMinutes(2));
    Directory.SetLastWriteTimeUtc(olderValidDirectory, DateTime.UtcNow.AddMinutes(-2));
    var multipleRecovered = AtomicRuntimePromotion.RecoverInterruptedPromotion(
        multipleActive, multipleManifest, PairValid, () => PairValid(multipleActive, multipleManifest));
    Assert(multipleRecovered && PairValid(multipleActive, multipleManifest) &&
           File.ReadAllText(Path.Combine(multipleActive, "version.txt")) == "old" &&
           Directory.Exists(newestInvalidDirectory) && File.Exists(newestInvalidManifest),
        "J16 ignora o backup recente inválido, restaura o par íntegro e preserva candidato inválido");

    var allInvalidRoot = Path.Combine(root, "recovery-no-valid-pair");
    Directory.CreateDirectory(allInvalidRoot);
    var allInvalidActive = Path.Combine(allInvalidRoot, "venv");
    var allInvalidManifest = Path.Combine(allInvalidRoot, "runtime.json");
    var invalidPairDirectory = allInvalidActive + ".rollback-invalid";
    var invalidPairManifest = allInvalidManifest + ".rollback-invalid";
    Directory.CreateDirectory(allInvalidActive);
    Directory.CreateDirectory(invalidPairDirectory);
    File.WriteAllText(Path.Combine(allInvalidActive, "version.txt"), "new");
    File.WriteAllText(allInvalidManifest, "corrupt");
    File.WriteAllText(Path.Combine(invalidPairDirectory, "version.txt"), "old-runtime");
    File.WriteAllText(invalidPairManifest, "different-manifest");
    var noValidPairRecovered = AtomicRuntimePromotion.RecoverInterruptedPromotion(
        allInvalidActive, allInvalidManifest, PairValid, () => PairValid(allInvalidActive, allInvalidManifest));
    Assert(!noValidPairRecovered &&
           File.ReadAllText(Path.Combine(allInvalidActive, "version.txt")) == "new" &&
           File.ReadAllText(allInvalidManifest) == "corrupt" &&
           Directory.Exists(invalidPairDirectory) && File.Exists(invalidPairManifest),
        "J16 preserva runtime ativo e todos os backups quando nenhum par é íntegro");
}

static void TestRuntimeDependencyLockContract(string root)
{
    var directory = Path.Combine(root, "runtime-dependency-lock");
    Directory.CreateDirectory(directory);
    var lockPath = Path.Combine(directory, "requirements.lock");
    var snapshotPath = Path.Combine(directory, "runtime-dependencies.txt");
    File.WriteAllText(lockPath, "torch==2.15.0+cpu\n");
    File.WriteAllText(snapshotPath, "torch==2.15.0+cpu\n");
    var lockHash = RuntimeDependencyLockContract.ComputeSha256(lockPath);
    var snapshotHash = RuntimeDependencyLockContract.ComputeSha256(snapshotPath);
    Assert(RuntimeDependencyLockContract.IsVerified(lockPath, snapshotPath, lockHash, snapshotHash),
        "J13 valida lock e snapshot de dependências por SHA-256");
    File.AppendAllText(snapshotPath, "numpy==1.26.4\n");
    Assert(!RuntimeDependencyLockContract.IsVerified(lockPath, snapshotPath, lockHash, snapshotHash),
        "J13 detecta alteração posterior no snapshot instalado");
    var packagedLockPath = Path.Combine(AppContext.BaseDirectory, "turbo-lyrics-cpu-requirements.lock");
    var packagedLock = File.ReadAllText(packagedLockPath);
    Assert(packagedLock.Contains("typing-extensions==4.16.0", StringComparison.OrdinalIgnoreCase),
        "J13 inclui typing-extensions exigido por PyTorch e Hugging Face no lock fechado");
}

static void TestAtomicRuntimePromotion(string root)
{
 var caseRoot=Path.Combine(root,"atomic-runtime-promotion");
 var successRoot=Path.Combine(caseRoot,"success"); Directory.CreateDirectory(successRoot);
 var active=Path.Combine(successRoot,"venv"); var staging=Path.Combine(successRoot,"venv.staging");
 var activeManifest=Path.Combine(successRoot,"runtime.json"); var stagingManifest=Path.Combine(successRoot,"runtime.staging.json");
 Directory.CreateDirectory(active); Directory.CreateDirectory(staging);
 File.WriteAllText(Path.Combine(active,"version.txt"),"old"); File.WriteAllText(Path.Combine(staging,"version.txt"),"new");
 File.WriteAllText(activeManifest,"old-manifest"); File.WriteAllText(stagingManifest,"new-manifest");
 AtomicRuntimePromotion.Promote(staging,active,stagingManifest,activeManifest);
 Assert(File.ReadAllText(Path.Combine(active,"version.txt"))=="new"&&File.ReadAllText(activeManifest)=="new-manifest"&&!Directory.Exists(staging)&&
  !Directory.GetDirectories(successRoot,"venv.rollback-*").Any()&&!Directory.GetFiles(successRoot,"runtime.json.rollback-*").Any(),
  "J18 limpa backup completo depois que a nova promoção foi validada");

 var invalidRoot=Path.Combine(caseRoot,"invalid"); Directory.CreateDirectory(invalidRoot);
 var invalidActive=Path.Combine(invalidRoot,"venv"); Directory.CreateDirectory(invalidActive);
 File.WriteAllText(Path.Combine(invalidActive,"version.txt"),"keep"); var invalidRejected=false;
 try{AtomicRuntimePromotion.Promote(Path.Combine(invalidRoot,"missing"),invalidActive,Path.Combine(invalidRoot,"missing.json"),Path.Combine(invalidRoot,"runtime.json"));}
 catch(DirectoryNotFoundException){invalidRejected=true;}
 Assert(invalidRejected&&File.ReadAllText(Path.Combine(invalidActive,"version.txt"))=="keep",
  "J12 rejeita staging ausente sem tocar no runtime ativo");

 var rollbackRoot=Path.Combine(caseRoot,"rollback"); Directory.CreateDirectory(rollbackRoot);
 var rollbackActive=Path.Combine(rollbackRoot,"venv"); var rollbackStaging=Path.Combine(rollbackRoot,"venv.staging");
 var blockedManifest=Path.Combine(rollbackRoot,"runtime.json"); var rollbackStagedManifest=Path.Combine(rollbackRoot,"runtime.staging.json");
 Directory.CreateDirectory(rollbackActive); Directory.CreateDirectory(rollbackStaging); Directory.CreateDirectory(blockedManifest);
 File.WriteAllText(Path.Combine(rollbackActive,"version.txt"),"old"); File.WriteAllText(Path.Combine(rollbackStaging,"version.txt"),"new");
 File.WriteAllText(rollbackStagedManifest,"new-manifest"); var rolledBack=false;
 try{AtomicRuntimePromotion.Promote(rollbackStaging,rollbackActive,rollbackStagedManifest,blockedManifest);}
 catch(IOException){rolledBack=true;}
 Assert(rolledBack&&File.ReadAllText(Path.Combine(rollbackActive,"version.txt"))=="old"&&
  File.ReadAllText(Path.Combine(rollbackStaging,"version.txt"))=="new"&&Directory.Exists(blockedManifest),
  "J12 restaura o runtime anterior quando a promoção do manifesto falha");

 var externalStagingManifestRoot=Path.Combine(caseRoot,"external-staging-manifest");
 var externalRuntimeParent=Path.Combine(externalStagingManifestRoot,"runtime");
 var externalMetadataParent=Path.Combine(externalStagingManifestRoot,"metadata");
 Directory.CreateDirectory(externalRuntimeParent); Directory.CreateDirectory(externalMetadataParent);
 var externalStagingActive=Path.Combine(externalRuntimeParent,"venv");
 var externalStaging=Path.Combine(externalRuntimeParent,"venv.staging");
 var externalActiveManifest=Path.Combine(externalRuntimeParent,"runtime.json");
 var externalStagingManifest=Path.Combine(externalMetadataParent,"runtime.staging.json");
 Directory.CreateDirectory(externalStagingActive); Directory.CreateDirectory(externalStaging);
 File.WriteAllText(Path.Combine(externalStagingActive,"version.txt"),"old");
 File.WriteAllText(Path.Combine(externalStaging,"version.txt"),"new");
 File.WriteAllText(externalActiveManifest,"old-manifest");
 File.WriteAllText(externalStagingManifest,"new-manifest");
 var externalStagingRejected=false;
 try { AtomicRuntimePromotion.Promote(externalStaging,externalStagingActive,externalStagingManifest,externalActiveManifest); }
 catch(InvalidOperationException) { externalStagingRejected=true; }
 Assert(externalStagingRejected &&
  File.ReadAllText(Path.Combine(externalStagingActive,"version.txt"))=="old" &&
  File.ReadAllText(Path.Combine(externalStaging,"version.txt"))=="new" &&
  File.ReadAllText(externalActiveManifest)=="old-manifest" &&
  File.ReadAllText(externalStagingManifest)=="new-manifest",
  "J17 rejeita manifesto staging em outro diretório sem mover runtime ou manifesto");

 var externalActiveManifestRoot=Path.Combine(caseRoot,"external-active-manifest");
 var externalActiveRuntimeParent=Path.Combine(externalActiveManifestRoot,"runtime");
 var externalActiveMetadataParent=Path.Combine(externalActiveManifestRoot,"metadata");
 Directory.CreateDirectory(externalActiveRuntimeParent); Directory.CreateDirectory(externalActiveMetadataParent);
 var activeManifestExternalActive=Path.Combine(externalActiveRuntimeParent,"venv");
 var activeManifestExternalStaging=Path.Combine(externalActiveRuntimeParent,"venv.staging");
 var activeManifestExternalStagingManifest=Path.Combine(externalActiveRuntimeParent,"runtime.staging.json");
 var activeManifestExternalTarget=Path.Combine(externalActiveMetadataParent,"runtime.json");
 Directory.CreateDirectory(activeManifestExternalActive); Directory.CreateDirectory(activeManifestExternalStaging);
 File.WriteAllText(Path.Combine(activeManifestExternalActive,"version.txt"),"old");
 File.WriteAllText(Path.Combine(activeManifestExternalStaging,"version.txt"),"new");
 File.WriteAllText(activeManifestExternalStagingManifest,"new-manifest");
 File.WriteAllText(activeManifestExternalTarget,"old-manifest");
 var externalActiveRejected=false;
 try { AtomicRuntimePromotion.Promote(activeManifestExternalStaging,activeManifestExternalActive,activeManifestExternalStagingManifest,activeManifestExternalTarget); }
 catch(InvalidOperationException) { externalActiveRejected=true; }
 Assert(externalActiveRejected &&
  File.ReadAllText(Path.Combine(activeManifestExternalActive,"version.txt"))=="old" &&
  File.ReadAllText(Path.Combine(activeManifestExternalStaging,"version.txt"))=="new" &&
  File.ReadAllText(activeManifestExternalStagingManifest)=="new-manifest" &&
  File.ReadAllText(activeManifestExternalTarget)=="old-manifest",
  "J17 rejeita manifesto ativo em outro diretório sem mover runtime ou manifesto");

 var identicalPathsRoot=Path.Combine(caseRoot,"identical-paths");
 Directory.CreateDirectory(identicalPathsRoot);
 var identicalRuntime=Path.Combine(identicalPathsRoot,"venv");
 var identicalManifest=Path.Combine(identicalPathsRoot,"runtime.json");
 Directory.CreateDirectory(identicalRuntime);
 File.WriteAllText(Path.Combine(identicalRuntime,"version.txt"),"keep");
 File.WriteAllText(identicalManifest,"keep-manifest");
 var identicalRuntimeRejected=false;
 try { AtomicRuntimePromotion.Promote(identicalRuntime,identicalRuntime,identicalManifest,identicalManifest); }
 catch(InvalidOperationException) { identicalRuntimeRejected=true; }
 Assert(identicalRuntimeRejected &&
  File.ReadAllText(Path.Combine(identicalRuntime,"version.txt"))=="keep" &&
  File.ReadAllText(identicalManifest)=="keep-manifest",
  "J17 rejeita colisão de caminhos antes de alterar runtime ou manifesto");

 var unpairedDirectoryRoot=Path.Combine(caseRoot,"unpaired-directory-backup");
 Directory.CreateDirectory(unpairedDirectoryRoot);
 var unpairedDirectoryActive=Path.Combine(unpairedDirectoryRoot,"venv");
 var unpairedDirectoryStaging=Path.Combine(unpairedDirectoryRoot,"venv.staging");
 var unpairedDirectoryActiveManifest=Path.Combine(unpairedDirectoryRoot,"runtime.json");
 var unpairedDirectoryStagingManifest=Path.Combine(unpairedDirectoryRoot,"runtime.staging.json");
 Directory.CreateDirectory(unpairedDirectoryActive); Directory.CreateDirectory(unpairedDirectoryStaging);
 File.WriteAllText(Path.Combine(unpairedDirectoryActive,"version.txt"),"old");
 File.WriteAllText(Path.Combine(unpairedDirectoryStaging,"version.txt"),"new");
 File.WriteAllText(unpairedDirectoryStagingManifest,"new-manifest");
 AtomicRuntimePromotion.Promote(unpairedDirectoryStaging,unpairedDirectoryActive,unpairedDirectoryStagingManifest,unpairedDirectoryActiveManifest);
 var unpairedDirectoryBackups=Directory.GetDirectories(unpairedDirectoryRoot,"venv.rollback-*");
 var unpairedDirectoryBackup=unpairedDirectoryBackups.FirstOrDefault();
 Assert(File.ReadAllText(Path.Combine(unpairedDirectoryActive,"version.txt"))=="new" &&
  unpairedDirectoryBackup is not null &&
  File.ReadAllText(Path.Combine(unpairedDirectoryBackup,"version.txt"))=="old",
  "J18 preserva diretório rollback sem manifesto correspondente depois de promover runtime novo");

 var unpairedManifestRoot=Path.Combine(caseRoot,"unpaired-manifest-backup");
 Directory.CreateDirectory(unpairedManifestRoot);
 var unpairedManifestActive=Path.Combine(unpairedManifestRoot,"venv");
 var unpairedManifestStaging=Path.Combine(unpairedManifestRoot,"venv.staging");
 var unpairedManifestActiveManifest=Path.Combine(unpairedManifestRoot,"runtime.json");
 var unpairedManifestStagingManifest=Path.Combine(unpairedManifestRoot,"runtime.staging.json");
 Directory.CreateDirectory(unpairedManifestStaging);
 File.WriteAllText(Path.Combine(unpairedManifestStaging,"version.txt"),"new");
 File.WriteAllText(unpairedManifestActiveManifest,"old-manifest");
 File.WriteAllText(unpairedManifestStagingManifest,"new-manifest");
 AtomicRuntimePromotion.Promote(unpairedManifestStaging,unpairedManifestActive,unpairedManifestStagingManifest,unpairedManifestActiveManifest);
 var unpairedManifestBackups=Directory.GetFiles(unpairedManifestRoot,"runtime.json.rollback-*");
 var unpairedManifestBackup=unpairedManifestBackups.FirstOrDefault();
 Assert(File.ReadAllText(Path.Combine(unpairedManifestActive,"version.txt"))=="new" &&
  unpairedManifestBackup is not null && File.ReadAllText(unpairedManifestBackup)=="old-manifest",
  "J18 preserva manifesto rollback sem diretório correspondente depois de promover runtime novo");
}

static void TestTurboLyricsAlignmentParser(string root)
{
    var audio = Path.Combine(root, "turbo-lyrics-fixture.wav");
    File.WriteAllBytes(audio, MakeWav());
    var lyrics = "Graça e paz\nSanto, Santo";
    const string audioSha256 = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    var payload = System.Text.Json.JsonSerializer.Serialize(new
    {
        engine = "turbo-lyrics",
        version = "0.1.0",
        audio_path = audio,
        audio_sha256 = audioSha256,
        data = new
        {
            source = "reference",
            alignment = "ctc-reference",
            gate = new { passed = true, reasons = Array.Empty<string>(), metrics = new { mean_score = 0.91 } },
            vad = new { duration_s = 4.0 }
        },
        words = new[]
        {
            new { word = "Graça", start = 0.10, end = 0.45, score = 0.93 },
            new { word = "e", start = 0.55, end = 0.70, score = 0.90 },
            new { word = "paz", start = 0.78, end = 1.10, score = 0.92 },
            new { word = "Santo", start = 2.00, end = 2.35, score = 0.89 },
            new { word = "Santo", start = 2.50, end = 2.85, score = 0.88 }
        }
    });
    var preview = TurboLyricsAlignmentParser.Parse(payload, lyrics, audio, 4.0, audioSha256);
    Assert(preview.GatePassed && preview.LexicallyMatched && preview.AudioIdentityMatched &&
           preview.TimelineValid && preview.CanApply && preview.NeedsReview,
        "B1 turbo-lyrics accepts a gated, exact PT-BR word sequence as review-only candidate");
    Assert(preview.Words.Count == 5 && preview.Words[0].Text == "Graça" &&
           preview.Words[3].Text == "Santo" && preview.Words[4].Text == "Santo",
        "B1 turbo-lyrics preserves diacritics and repeated chorus occurrences in source order");

    Assert(preview.OccurrenceCues.Count == 5 &&
           preview.OccurrenceCues[3].OccurrenceNumber == 1 &&
           preview.OccurrenceCues[4].OccurrenceNumber == 2 &&
           preview.OccurrenceCues[3].LineIndex == 1 &&
           preview.OccurrenceCues[4].LineIndex == 1,
        "B3 maps repeated chorus words to distinct lexical occurrence identities and source line positions");

    const string sectionedLyrics = "[Verso 1]\r\nSanto, santo!\r\n\r\n[Refrão]\r\nSanto, santo!\r\n\r\n[Refrão]\r\nSanto";
    var sectionedPayload = System.Text.Json.JsonSerializer.Serialize(new
    {
        engine = "turbo-lyrics",
        version = "0.1.0",
        audio_path = audio,
        data = new
        {
            source = "reference",
            alignment = "ctc-reference",
            gate = new { passed = true, reasons = Array.Empty<string>(), metrics = new { mean_score = 0.92 } },
            vad = new { duration_s = 4.0 }
        },
        words = new[]
        {
            new { word = "Santo", start = 0.10, end = 0.30, score = 0.91 },
            new { word = "Santo", start = 0.35, end = 0.55, score = 0.90 },
            new { word = "Santo", start = 1.00, end = 1.20, score = 0.92 },
            new { word = "Santo", start = 1.25, end = 1.45, score = 0.89 },
            new { word = "Santo", start = 2.00, end = 2.20, score = 0.88 }
        }
    });
    var sectionedPreview = TurboLyricsAlignmentParser.Parse(sectionedPayload, sectionedLyrics, audio, 4.0);
    Assert(sectionedPreview.CanApply &&
        sectionedPreview.OccurrenceCues.Select(item => item.SectionIndex).SequenceEqual(new[] { 1, 1, 2, 2, 3 }) &&
        sectionedPreview.OccurrenceCues.Select(item => item.SectionLabel).SequenceEqual(new[] { "Verso 1", "Verso 1", "Refrão", "Refrão", "Refrão" }),
        "SYNC-S2 carries section identity through the alignment parser for repeated chorus passes");

    var invalidModePayload = sectionedPayload.Replace("\"alignment\":\"ctc-reference\"", "\"alignment\":\"transcription\"", StringComparison.Ordinal);
    var invalidModePreview = TurboLyricsAlignmentParser.Parse(invalidModePayload, sectionedLyrics, audio, 4.0);
    Assert(!invalidModePreview.CanApply,
        "SYNC-S2 rejects non-reference alignment modes before promotion");

    Assert(Math.Abs(preview.Words[0].AlignmentScore!.Value - 0.93) < 0.0001 &&
           preview.Words[0].Confidence == 1.0,
        "B1 separates exact lexical match from raw CTC acoustic score");

    var lowCtcScoreJson = payload.Replace("\"score\":0.93", "\"score\":-0.01", StringComparison.Ordinal);
    var lowCtcScore = TurboLyricsAlignmentParser.Parse(lowCtcScoreJson, lyrics, audio, 4.0);
    Assert(!lowCtcScore.CanApply && lowCtcScore.Issues.Any(issue => issue.Contains("score CTC", StringComparison.OrdinalIgnoreCase)),
        "B1 rejects negative CTC confidence values instead of treating them as reviewable timing evidence");

    var highCtcScoreJson = payload.Replace("\"score\":0.93", "\"score\":1.01", StringComparison.Ordinal);
    var highCtcScore = TurboLyricsAlignmentParser.Parse(highCtcScoreJson, lyrics, audio, 4.0);
    Assert(!highCtcScore.CanApply && highCtcScore.Issues.Any(issue => issue.Contains("score CTC", StringComparison.OrdinalIgnoreCase)),
        "B1 rejects CTC confidence values above the normalized probability range");

    var highMeanScoreJson = payload.Replace("\"mean_score\":0.91", "\"mean_score\":1.01", StringComparison.Ordinal);
    var highMeanScore = TurboLyricsAlignmentParser.Parse(highMeanScoreJson, lyrics, audio, 4.0);
    Assert(!highMeanScore.CanApply && highMeanScore.Issues.Any(issue => issue.Contains("média do score", StringComparison.OrdinalIgnoreCase)),
        "B1 rejects out-of-range aggregate CTC gate metrics");

    var wrongAudio = TurboLyricsAlignmentParser.Parse(payload, lyrics, Path.Combine(root, "different.wav"), 4.0);
    Assert(!wrongAudio.AudioIdentityMatched && !wrongAudio.CanApply && wrongAudio.NeedsReview,
        "B1 rejects a result whose audio identity does not match the selected recording");

    var wrongAudioHash = TurboLyricsAlignmentParser.Parse(
        payload, lyrics, audio, 4.0,
        "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb");
    Assert(!wrongAudioHash.AudioIdentityMatched && !wrongAudioHash.CanApply && wrongAudioHash.NeedsReview &&
           wrongAudioHash.Issues.Any(issue => issue.Contains("SHA-256", StringComparison.Ordinal)),
        "B1 rejects a CTC result whose audio content hash differs from the validated WAV");

    var rejectedGateJson = payload.Replace("\"passed\":true", "\"passed\":false", StringComparison.Ordinal);
    var rejectedGate = TurboLyricsAlignmentParser.Parse(rejectedGateJson, lyrics, audio, 4.0);
    Assert(!rejectedGate.GatePassed && !rejectedGate.CanApply && rejectedGate.NeedsReview,
        "B1 keeps a failed engine quality gate blocked from application");

    var mismatchLyrics = TurboLyricsAlignmentParser.Parse(payload, "Graça e amor\nSanto Santo", audio, 4.0);
    Assert(!mismatchLyrics.LexicallyMatched && !mismatchLyrics.CanApply &&
           mismatchLyrics.Issues.Any(issue => issue.Contains("letra", StringComparison.OrdinalIgnoreCase)),
        "B1 blocks lexical mismatch instead of silently shifting words");

    var outOfRangeJson = payload.Replace("\"end\":2.85", "\"end\":4.25", StringComparison.Ordinal);
    var outOfRange = TurboLyricsAlignmentParser.Parse(outOfRangeJson, lyrics, audio, 4.0);
    Assert(!outOfRange.TimelineValid && !outOfRange.CanApply,
        "B1 rejects word intervals beyond the physical audio duration");

    var overlapJson = payload.Replace("\"start\":0.55", "\"start\":0.30", StringComparison.Ordinal);
    var overlap = TurboLyricsAlignmentParser.Parse(overlapJson, lyrics, audio, 4.0);
    Assert(!overlap.TimelineValid && !overlap.CanApply,
        "B1 rejects non-monotonic or materially overlapping CTC intervals");

    var missingDurationNode = System.Text.Json.Nodes.JsonNode.Parse(payload)!;
    missingDurationNode["data"]!["vad"]!["duration_s"] = null;
    var missingDuration = TurboLyricsAlignmentParser.Parse(
        missingDurationNode.ToJsonString(), lyrics, audio);
    Assert(!missingDuration.TimelineValid && !missingDuration.CanApply &&
           missingDuration.NeedsReview &&
           missingDuration.Issues.Any(issue => issue.Contains("duração", StringComparison.OrdinalIgnoreCase)),
        "B1 rejects a CTC candidate when WAV duration cannot be verified");
}


static void TestMVocalToolkitResultParser(string root)
{
    var audioPath = Path.Combine(root, "mvocal-result-fixture.wav");
    File.WriteAllBytes(audioPath, MakeWav());
    const string lyrics = "Graça e paz\nSanto, Santo";
    var raw = JsonSerializer.Serialize(new
    {
        status = "done",
        result = new
        {
            model = "tifa-ptbr",
            engine = "tifa",
            items = new[]
            {
                new
                {
                    ok = true,
                    audio = audioPath,
                    text = lyrics,
                    label = new
                    {
                        duration = 4.0,
                        confidence = 0.91,
                        tiers = new
                        {
                            words = new[]
                            {
                                new { start = 0.10, end = 0.45, text = "Graça", confidence = 0.95 },
                                new { start = 0.48, end = 0.70, text = "e", confidence = 0.93 },
                                new { start = 0.72, end = 1.05, text = "paz", confidence = 0.94 },
                                new { start = 1.30, end = 1.75, text = "Santo", confidence = 0.90 },
                                new { start = 1.80, end = 2.25, text = "Santo", confidence = 0.89 }
                            },
                            phones = new[]
                            {
                                new { start = 0.10, end = 0.20, text = "g", confidence = 0.91 },
                                new { start = 0.20, end = 0.30, text = "ɾ", confidence = 0.90 }
                            }
                        }
                    },
                    data = new
                    {
                        diagnosis = new { agreement = 0.91, confidence = 0.88, determinacy = 0.84, monotonicity = 0.99, skipped_phonemes = 0 }
                    },
                    unknown_words = Array.Empty<string>()
                }
            }
        }
    });

    var preview = MVocalToolkitResultParser.Parse(raw, audioPath, lyrics, 4.0);
    Assert(preview.ItemOk && preview.AudioIdentityMatched && preview.LexicallyMatched &&
           preview.TimelineValid && preview.CanReview && !preview.ProductionGateEnabled && preview.NeedsReview,
        "C1 mVocalToolkit parser accepts exact-audio, exact-lyrics word/phoneme result only for human review");
    Assert(preview.Words.Count == 5 && preview.Phonemes.Count == 2 &&
           preview.Engine == "tifa" && preview.Model == "tifa-ptbr" &&
           Math.Abs((preview.Agreement ?? 0) - 0.91) < 0.0001,
        "C1 mVocalToolkit parser preserves word/phoneme tiers and engine diagnosis metrics");

    var wrongAudio = MVocalToolkitResultParser.Parse(raw, Path.Combine(root, "different.wav"), lyrics, 4.0);
    Assert(!wrongAudio.AudioIdentityMatched && !wrongAudio.CanReview,
        "C1 mVocalToolkit parser blocks results associated with a different audio path");

    var wrongLyrics = MVocalToolkitResultParser.Parse(raw, audioPath, "Graça e luz\nSanto, Santo", 4.0);
    Assert(!wrongLyrics.LexicallyMatched && !wrongLyrics.CanReview,
        "C1 mVocalToolkit parser blocks results whose word sequence differs from reference lyrics");
}

static void TestVocalStemManifestValidator(string root)
{
    var sourceDir = Path.Combine(root, "stem-validator-source");
    var outputDir = Path.Combine(root, "stem-validator-output");
    Directory.CreateDirectory(sourceDir);
    Directory.CreateDirectory(outputDir);
    var source = Path.Combine(sourceDir, "source.wav");
    var vocal = Path.Combine(outputDir, "vocals.wav");
    var instrumental = Path.Combine(outputDir, "instrumental.wav");
    var sourceBytes = MakeWav();
    var stemBytes = MakeWav();
    File.WriteAllBytes(source, sourceBytes);
    File.WriteAllBytes(vocal, stemBytes);
    File.WriteAllBytes(instrumental, stemBytes);
    static string Hash(byte[] bytes) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
    var manifest = new VocalSeparationManifest(
        1, "synthetic-fixture", "1.0.0", "fixture-model", "fixture-rev-1",
        "MIT", "MIT", Hash(stemBytes), Hash(sourceBytes), 0.00025, 8000, 1,
        new[]
        {
            new AudioStemDescriptor(VocalStemKind.Vocals, "vocals.wav", Hash(stemBytes), stemBytes.Length, 0.00025, 8000, 1, "wav"),
            new AudioStemDescriptor(VocalStemKind.Instrumental, "instrumental.wav", Hash(stemBytes), stemBytes.Length, 0.00025, 8000, 1, "wav")
        });
    var physicalSource = WaveAudioMetadataReader.Read(source);
    Assert(physicalSource.SampleRate == 8000 && physicalSource.Channels == 1 &&
           physicalSource.BitsPerSample == 16 && Math.Abs(physicalSource.DurationSeconds - 0.00025) < 0.000001,
        "D1b reads physical PCM WAV sample rate, channels, bit depth and duration");

    var truncatedPath = Path.Combine(sourceDir, "truncated.wav");
    File.WriteAllBytes(truncatedPath, sourceBytes[..^2]);
    var rejectedTruncated = false;
    try { WaveAudioMetadataReader.Read(truncatedPath); }
    catch (InvalidDataException) { rejectedTruncated = true; }
    Assert(rejectedTruncated, "D1b rejects truncated RIFF/WAVE data");

    var inconsistentPath = Path.Combine(sourceDir, "inconsistent.wav");
    var inconsistentBytes = sourceBytes.ToArray();
    BitConverter.GetBytes(32000).CopyTo(inconsistentBytes, 28);
    File.WriteAllBytes(inconsistentPath, inconsistentBytes);
    var rejectedInconsistent = false;
    try { WaveAudioMetadataReader.Read(inconsistentPath); }
    catch (InvalidDataException) { rejectedInconsistent = true; }
    Assert(rejectedInconsistent, "D1b rejects WAV byte-rate/block-align inconsistencies");

    var sourceMetadataMismatch = manifest with { SourceSampleRate = 16000 };
    var sourceMetadataResult = VocalStemManifestValidator.Validate(sourceMetadataMismatch, source, outputDir);
    Assert(!sourceMetadataResult.IsValid && sourceMetadataResult.Issues.Any(issue => issue.Code == "source_metadata_mismatch"),
        "D1b rejects manifest metadata that differs from the physical source WAV");

    var missingInstrumental = manifest with { Stems = new[] { manifest.Stems[0] } };
    var requiredStemResult = VocalStemManifestValidator.Validate(missingInstrumental, source, outputDir);
    Assert(!requiredStemResult.IsValid && requiredStemResult.Issues.Any(issue => issue.Code == "required_stems"),
        "D1b requires both vocals and instrumental stems");

    var originalTimeline = new[]
    {
        new WordCue { StartSeconds = 1.00, EndSeconds = 1.30, Text = "Graça" },
        new WordCue { StartSeconds = 2.00, EndSeconds = 2.30, Text = "e" },
        new WordCue { StartSeconds = 3.00, EndSeconds = 3.30, Text = "paz" }
    };
    var vocalTimeline = new[]
    {
        new WordCue { StartSeconds = 1.02, EndSeconds = 1.32, Text = "Graca" },
        new WordCue { StartSeconds = 2.03, EndSeconds = 2.33, Text = "e" },
        new WordCue { StartSeconds = 3.04, EndSeconds = 3.34, Text = "paz" }
    };
    var comparison = VocalAlignmentComparisonService.Compare(originalTimeline, vocalTimeline);
    Assert(comparison.IsComparable && comparison.MatchedWordCount == 3 &&
           comparison.MissingFromVocalCount == 0 && comparison.ExtraInVocalCount == 0,
        "D1c compares original and vocal timelines with accent-insensitive word matching");
    Assert(Math.Abs(comparison.MedianBoundaryDeltaMilliseconds!.Value - 30) < 0.001 &&
           Math.Abs(comparison.P95BoundaryDeltaMilliseconds!.Value - 40) < 0.001 &&
           Math.Abs(comparison.CumulativeDriftMilliseconds!.Value - 20) < 0.001,
        "D1c reports median, P95 and cumulative drift from boundary deltas");
    Assert(comparison.RequiresHumanReview,
        "D1c comparison never approves or applies an alignment automatically");

    var missingExtra = VocalAlignmentComparisonService.Compare(
        originalTimeline,
        new[]
        {
            new WordCue { StartSeconds = 1.02, EndSeconds = 1.32, Text = "Graça" },
            new WordCue { StartSeconds = 3.04, EndSeconds = 3.34, Text = "paz" },
            new WordCue { StartSeconds = 4.00, EndSeconds = 4.20, Text = "amém" }
        });
    Assert(missingExtra.IsComparable && missingExtra.MissingFromVocalCount == 1 &&
           missingExtra.ExtraInVocalCount == 1 && missingExtra.MatchedWordCount == 2,
        "D1c reports missing and extra words without shifting later matches");

    var repeatedOriginal = new[]
    {
        new WordCue { StartSeconds = 1.0, EndSeconds = 1.2, Text = "Santo" },
        new WordCue { StartSeconds = 2.0, EndSeconds = 2.2, Text = "Santo" },
        new WordCue { StartSeconds = 3.0, EndSeconds = 3.2, Text = "Santo" }
    };
    var repeatedVocal = new[]
    {
        new WordCue { StartSeconds = 1.1, EndSeconds = 1.3, Text = "Santo" },
        new WordCue { StartSeconds = 2.1, EndSeconds = 2.3, Text = "Santo" }
    };
    var repeatedComparison = VocalAlignmentComparisonService.Compare(repeatedOriginal, repeatedVocal);
    Assert(repeatedComparison.MatchedWordCount == 2 && repeatedComparison.MissingFromVocalCount == 1,
        "D1c preserves ordered repeated-chorus occurrences");

    var occurrenceOriginal = new[]
    {
        new WordCue { StartSeconds = 10.0, EndSeconds = 10.3, Text = "Amém",
            SectionId = "chorus", OccurrenceId = "chorus_01", Layer = "lead" },
        new WordCue { StartSeconds = 40.0, EndSeconds = 40.3, Text = "Amém",
            SectionId = "chorus", OccurrenceId = "chorus_02", Layer = "lead" }
    };
    var occurrenceVocal = new[]
    {
        new WordCue { StartSeconds = 40.1, EndSeconds = 40.4, Text = "Amém",
            SectionId = "chorus", OccurrenceId = "chorus_02", Layer = "lead" }
    };
    var occurrenceComparison = VocalAlignmentComparisonService.Compare(occurrenceOriginal, occurrenceVocal);
    Assert(occurrenceComparison.IsComparable && occurrenceComparison.MatchedWordCount == 1 &&
           occurrenceComparison.MissingFromVocalCount == 1 &&
           occurrenceComparison.WordDeltas.Single().OriginalIndex == 1 &&
           occurrenceComparison.WordDeltas.Single().VocalIndex == 0,
        "J23 pairs the second repeated chorus by occurrence identity instead of matching the first identical word");

    var wrongLayer = new[]
    {
        new WordCue { StartSeconds = 40.1, EndSeconds = 40.4, Text = "Amém",
            SectionId = "chorus", OccurrenceId = "chorus_02", Layer = "backing_1" }
    };
    var layerComparison = VocalAlignmentComparisonService.Compare(occurrenceOriginal, wrongLayer);
    Assert(!layerComparison.IsComparable,
        "J23 does not cross-match a lead vocal word with a backing vocal layer");

    var incompleteIdentity = new[]
    {
        new WordCue { StartSeconds = 40.1, EndSeconds = 40.4, Text = "Amém",
            SectionId = "chorus", OccurrenceId = "chorus_02" }
    };
    var incompleteIdentityComparison = VocalAlignmentComparisonService.Compare(occurrenceOriginal, incompleteIdentity);
    Assert(!incompleteIdentityComparison.IsComparable &&
           incompleteIdentityComparison.Issues.Any(issue => issue.Contains("section_id", StringComparison.Ordinal)),
        "J23 rejects partially identified timelines instead of silently falling back to sequence matching");

    var invalidComparison = VocalAlignmentComparisonService.Compare(
        new[]
        {
            new WordCue { StartSeconds = 2.0, EndSeconds = 2.2, Text = "paz" },
            new WordCue { StartSeconds = 1.0, EndSeconds = 1.2, Text = "Graça" }
        },
        vocalTimeline.Take(2).ToArray());
    Assert(!invalidComparison.IsComparable && invalidComparison.RequiresHumanReview,
        "D1c refuses invalid timelines and keeps NeedsReview");

    var healthyWav = Path.Combine(sourceDir, "healthy-signal.wav");
    File.WriteAllBytes(healthyWav, MakePcmWav(new short[] { -12000, 12000, 8000, -8000 }));
    var healthySignal = WaveAudioSignalAnalyzer.Analyze(healthyWav);
    Assert(healthySignal.SampleCount == 4 && healthySignal.PeakAmplitude < 0.5 &&
           !healthySignal.HasClipping && !healthySignal.HasDcOffset && !healthySignal.IsMostlySilent,
        "D1d measures a healthy synthetic PCM signal without false quality flags");

    var silentWav = Path.Combine(sourceDir, "silent-signal.wav");
    File.WriteAllBytes(silentWav, MakePcmWav(new short[] { 0, 0, 0, 0, 0, 0 }));
    var silentSignal = WaveAudioSignalAnalyzer.Analyze(silentWav);
    Assert(silentSignal.IsMostlySilent && silentSignal.NearSilentSampleFraction == 1 &&
           silentSignal.RmsAmplitude == 0 && silentSignal.Flags.Contains("mostly_silent"),
        "D1d identifies a mostly silent PCM stem");

    var clippedWav = Path.Combine(sourceDir, "clipped-signal.wav");
    File.WriteAllBytes(clippedWav, MakePcmWav(new short[] { 32767, 32767, 32767, 32767 }));
    var clippedSignal = WaveAudioSignalAnalyzer.Analyze(clippedWav);
    Assert(clippedSignal.HasClipping && clippedSignal.ClippedSampleFraction == 1 &&
           clippedSignal.HasDcOffset && clippedSignal.Flags.Contains("clipping"),
        "D1d identifies clipped PCM and DC offset without modifying the audio");



    var good = VocalStemManifestValidator.Validate(manifest, source, outputDir);
    Assert(good.IsValid && good.Issues.Count == 0,
        "D1 accepts synthetic vocal/instrumental stems with matching hash, format and duration");

    var wrongDuration = manifest with
    {
        Stems = manifest.Stems.Select(stem => stem with { DurationSeconds = 1.0 }).ToArray()
    };
    var durationResult = VocalStemManifestValidator.Validate(wrongDuration, source, outputDir);
    Assert(!durationResult.IsValid && durationResult.Issues.Any(issue => issue.Code == "duration_mismatch"),
        "D1 rejects stems whose duration drifts beyond 50 ms");

    var traversal = manifest with
    {
        Stems = new[] { manifest.Stems[0] with { RelativePath = "../outside.wav" } }
    };
    var traversalResult = VocalStemManifestValidator.Validate(traversal, source, outputDir);
    Assert(!traversalResult.IsValid && traversalResult.Issues.Any(issue => issue.Code == "path_traversal"),
        "D1 rejects stem paths that escape the output directory");

    var duplicateStem = manifest with
    {
        Stems = new[] { manifest.Stems[0], manifest.Stems[0] }
    };
    var duplicateResult = VocalStemManifestValidator.Validate(duplicateStem, source, outputDir);
    Assert(!duplicateResult.IsValid && duplicateResult.Issues.Any(issue => issue.Code == "duplicate_stem"),
        "D1 rejects duplicate stem types in one separation manifest");

    var wrongSampleRate = manifest with
    {
        Stems = new[] { manifest.Stems[0] with { SampleRate = 16000 } }
    };
    var sampleRateResult = VocalStemManifestValidator.Validate(wrongSampleRate, source, outputDir);
    Assert(!sampleRateResult.IsValid && sampleRateResult.Issues.Any(issue => issue.Code == "sample_rate_mismatch"),
        "D1 rejects stems whose sample rate differs from the source");

    var wrongHash = manifest with
    {
        Stems = new[] { manifest.Stems[0] with { Sha256 = new string('0', 64) } }
    };
    var hashResult = VocalStemManifestValidator.Validate(wrongHash, source, outputDir);
    Assert(!hashResult.IsValid && hashResult.Issues.Any(issue => issue.Code == "stem_hash_mismatch"),
        "D1 rejects altered stem bytes by SHA-256");

    var unknownWeights = manifest with { WeightsLicenseSpdx = "unknown" };
    var licenseResult = VocalStemManifestValidator.Validate(unknownWeights, source, outputDir);
    Assert(!licenseResult.IsValid && licenseResult.Issues.Any(issue => issue.Code == "license"),
        "D1 blocks model weights when their license is unknown");
}

static async Task TestMVocalToolkitClientCancellation()
{
    using var cancellation = new CancellationTokenSource();
    cancellation.Cancel();
    var cancellationPropagated = false;
    try { await new MVocalToolkitClient().CheckAsync(cancellation.Token); }
    catch (OperationCanceledException) { cancellationPropagated = true; }
    Assert(cancellationPropagated,
        "14B client propagates caller cancellation instead of reporting runtime unavailable");
}

static void TestMVocalToolkitAlignmentEngineAdapterContract()
{
    var capability = new AlignmentEngineCapability(
        "mVocalToolkit", "1.0.0", "pt-model", "revision-1",
        "MIT", "MIT", new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "pt" },
        true, true, true, true, true, true);
    var adapter = new MVocalToolkitAlignmentEngineAdapter(
        new MVocalToolkitClient(), capability, new string('a', 64), new string('b', 64),
        TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(10));
    Assert(adapter.Capability == capability && adapter.CodeSha256 == new string('a', 64) &&
           adapter.ModelSha256 == new string('b', 64),
        "14B adapter accepts complete identity and SHA-256 attestations");
    Assert(MVocalToolkitAlignmentEngineAdapter.IsReportedModelMatch("pt-model", capability) &&
           !MVocalToolkitAlignmentEngineAdapter.IsReportedModelMatch("different-model", capability) &&
           !MVocalToolkitAlignmentEngineAdapter.IsReportedModelMatch("n/d", capability),
        "14B adapter rejects missing or mismatched model identity returned by the runtime");
    Assert(MVocalToolkitAlignmentEngineAdapter.IsSuccessful("done") &&
           MVocalToolkitAlignmentEngineAdapter.IsSuccessful("completed") &&
           !MVocalToolkitAlignmentEngineAdapter.IsSuccessful("running") &&
           !MVocalToolkitAlignmentEngineAdapter.IsSuccessful("failed"),
        "14B adapter recognizes upstream terminal done state without accepting non-success states");
    var rejected = false;
    try { _ = new MVocalToolkitAlignmentEngineAdapter(new MVocalToolkitClient(), capability, "invalid", new string('b', 64)); }
    catch (ArgumentException) { rejected = true; }
    Assert(rejected, "14B adapter rejects malformed code hash");
    var wrongEngine = false;
    try { _ = new MVocalToolkitAlignmentEngineAdapter(new MVocalToolkitClient(), capability with { EngineId = "other" }, new string('a', 64), new string('b', 64)); }
    catch (ArgumentException) { wrongEngine = true; }
    Assert(wrongEngine, "14B adapter rejects mismatched engine identity");
}

static void TestMVocalToolkitTrustedHostComposition(string root)
{
    var directory = Path.Combine(root, "mvocal-host-composition");
    Directory.CreateDirectory(directory);
    var codePath = Path.Combine(directory, "engine.payload");
    var modelPath = Path.Combine(directory, "model");
    Directory.CreateDirectory(modelPath);
    File.WriteAllText(codePath, "authorized engine payload");
    File.WriteAllText(Path.Combine(modelPath, "weights.bin"), "authorized model payload");
    var codeHash = WhisperXRuntimeAttestationValidator.ComputeFileSha256(codePath);
    var modelHash = WhisperXRuntimeAttestationValidator.ComputeDirectoryFingerprint(modelPath).Sha256;
    var codeLicensePath = Path.Combine(directory, "engine-LICENSE.txt");
    var modelLicensePath = Path.Combine(directory, "model-LICENSE.txt");
    File.WriteAllText(codeLicensePath, "MIT license evidence fixture");
    File.WriteAllText(modelLicensePath, "Apache-2.0 license evidence fixture");
    var codeLicenseHash = WhisperXRuntimeAttestationValidator.ComputeFileSha256(codeLicensePath);
    var modelLicenseHash = WhisperXRuntimeAttestationValidator.ComputeFileSha256(modelLicensePath);
    const string keyId = "mvocal-host-test-key";
    using var signer = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    var publicKey = Convert.ToBase64String(signer.ExportSubjectPublicKeyInfo());
    var now = DateTimeOffset.UtcNow;
    var manifest = new SignedAlignmentEngineManifest(
        1, keyId, "mVocalToolkit", "1.0.0", codeHash, "MIT", codeLicenseHash,
        "pt-model", "revision-1", modelHash, "Apache-2.0", modelLicenseHash,
        true, true, true, new[] { "pt-BR" }, now.AddMinutes(-1), now.AddHours(1), "mvocal-host-manifest");
    var signature = Convert.ToBase64String(signer.SignData(
        JsonSerializer.SerializeToUtf8Bytes(manifest), HashAlgorithmName.SHA256));
    var entry = new SignedAlignmentEngineManifestEntry(manifest, signature, codePath, modelPath, codeLicensePath, modelLicensePath);
    var runtime = new MVocalToolkitStatus(true, "1.0.0", "cpu", true,
        new[] { new MVocalToolkitModel("pt-model", "Português", "mfa", true) }, "runtime ready");
    var client = new MVocalToolkitClient();

    var missingAnchorAccepted = MVocalToolkitTrustedHostComposition.TryCreate(
        client, runtime, new[] { entry }, new Dictionary<string, string>(), null,
        out var missingHost, out var missingReason);
    Assert(!missingAnchorAccepted && missingHost is null &&
           missingReason == "host_trust_anchors_missing",
        "14B.3 keeps mVocal host disabled when host trust anchors are absent");

    var revokedAccepted = MVocalToolkitTrustedHostComposition.TryCreate(
        client, runtime, new[] { entry }, new Dictionary<string, string> { [keyId] = publicKey },
        new[] { keyId }, out var revokedHost, out var revokedReason);
    Assert(!revokedAccepted && revokedHost is null &&
           revokedReason == "signed_mvocal_manifest_or_payload_untrusted",
        "14B.3 refuses mVocal host composition when the host trust key is revoked");

    var ambiguousAccepted = MVocalToolkitTrustedHostComposition.TryCreate(
        client, runtime, new[] { entry, entry },
        new Dictionary<string, string> { [keyId] = publicKey }, null,
        out var ambiguousHost, out var ambiguousReason);
    Assert(!ambiguousAccepted && ambiguousHost is null &&
           ambiguousReason == "signed_mvocal_manifest_ambiguous",
        "14B.3 refuses ambiguous duplicate signed mVocal manifests");

    var unavailableAccepted = MVocalToolkitTrustedHostComposition.TryCreate(
        client, runtime with { Available = false }, new[] { entry },
        new Dictionary<string, string> { [keyId] = publicKey }, null,
        out var unavailableHost, out var unavailableReason);
    Assert(!unavailableAccepted && unavailableHost is null &&
           unavailableReason == "mvocal_runtime_unavailable",
        "14B.3 refuses host composition when the local mVocal runtime is unavailable");

    var noPortugueseAccepted = MVocalToolkitTrustedHostComposition.TryCreate(
        client, runtime with { SupportsPortuguese = false }, new[] { entry },
        new Dictionary<string, string> { [keyId] = publicKey }, null,
        out var noPortugueseHost, out var noPortugueseReason);
    Assert(!noPortugueseAccepted && noPortugueseHost is null &&
           noPortugueseReason == "mvocal_portuguese_model_unavailable",
        "14B.3 refuses host composition when Portuguese singing support is absent");

    var accepted = MVocalToolkitTrustedHostComposition.TryCreate(
        client, runtime, new[] { entry }, new Dictionary<string, string> { [keyId] = publicKey }, null,
        out var host, out var reason);
    SignedAcousticAnchorPairEvidenceTrustProvider? composedAcousticTrust = null;
    AcousticAnchorPairEvidence? composedAcousticEvidence = null;
    using (host)
    {
        Assert(accepted && host is not null && host.ShadowOnly &&
               !host.CanPromoteAutomatically && reason == "trusted_mvocal_shadow_host_ready",
            "14B.3 composes mVocal adapter only after signed manifest, payload hashes, runtime model and host key all match");
        composedAcousticTrust = host!.AcousticEvidenceTrustProvider;

        var acousticEvidence = new AcousticAnchorPairEvidence(
            "host-composition-session", "test-producer", "1.0", "test-method",
            new string('a', 64), new string('b', 64), new string('c', 64),
            KeyId: keyId, IssuedAtUtc: now.AddMinutes(-1), ExpiresAtUtc: now.AddHours(1),
            SourceEventId: "vocal-event-1", TargetEventId: "playback-event-1",
            SourceTimeSeconds: 1.0, TargetTimeSeconds: 1.2,
            FeatureSimilarity: 0.95, AmbiguityMargin: 0.2,
            FingerprintSha256: new string('d', 64), SectionId: "verse", OccurrenceId: "verse-1");
        var acousticSignature = Convert.ToBase64String(signer.SignData(
            SignedAcousticAnchorPairEvidenceTrustProvider.BuildSigningPayload(acousticEvidence),
            HashAlgorithmName.SHA256));
        acousticEvidence = acousticEvidence with { SignatureBase64 = acousticSignature };
        Assert(host.AcousticEvidenceTrustProvider.IsTrusted(acousticEvidence),
            "14C.4.4 host composition provisions the same host public trust anchor for signed acoustic evidence");
        composedAcousticEvidence = acousticEvidence;
    }
    var composedProviderDisposed = false;
    try { _ = composedAcousticTrust!.IsTrusted(composedAcousticEvidence!); }
    catch (ObjectDisposedException) { composedProviderDisposed = true; }
    Assert(composedProviderDisposed,
        "14C.4.4 host disposal also disposes the acoustic evidence trust provider");

    var wrongRuntime = runtime with
    {
        PortugueseModels = new[] { new MVocalToolkitModel("other-model", "Outro", "mfa", true) }
    };
    var wrongModelAccepted = MVocalToolkitTrustedHostComposition.TryCreate(
        client, wrongRuntime, new[] { entry }, new Dictionary<string, string> { [keyId] = publicKey }, null,
        out var wrongModelHost, out var wrongModelReason);
    Assert(!wrongModelAccepted && wrongModelHost is null &&
           wrongModelReason == "signed_mvocal_model_not_installed",
        "14B.3 refuses host composition when the exact signed model is not installed");

    File.AppendAllText(codeLicensePath, "tamper");
    var tamperedLicenseAccepted = MVocalToolkitTrustedHostComposition.TryCreate(
        client, runtime, new[] { entry }, new Dictionary<string, string> { [keyId] = publicKey }, null,
        out var tamperedLicenseHost, out var tamperedLicenseReason);
    Assert(!tamperedLicenseAccepted && tamperedLicenseHost is null &&
           tamperedLicenseReason == "signed_mvocal_manifest_or_payload_untrusted",
        "14A rejects changed license evidence after manifest signature");
}

static void TestAcousticAnchorCandidateProducer()
{
    static TemporalChromaFrame Frame(int index, int pitch)
    {
        var values = new double[12];
        values[pitch % 12] = 1d;
        return new TemporalChromaFrame(index * 0.25, (index + 1) * 0.25, values);
    }
    var sourcePattern = new[] { 0, 1, 3, 6, 10, 3, 5, 2, 7, 1, 8, 4, 11, 5, 9, 0, 6, 8 };
    var source = sourcePattern.Select((pitch, index) => Frame(index, pitch)).ToArray();
    var targetPitches = new[] { 5, 9, 0, 1, 3, 6, 10, 3, 11, 4, 2, 7, 1, 8, 4, 11, 6, 2 };
    var target = targetPitches.Select((pitch, index) => Frame(index, pitch)).ToArray();
    var segments = new[]
    {
        new VocalReferenceSegment("verse", "verse-01", 0, 1.5),
        new VocalReferenceSegment("chorus", "chorus-01", 1.75, 3.25)
    };
    var sourceHash = new string('d', 64);
    var targetHash = new string('e', 64);
    var first = AcousticAnchorCandidateProducer.ProduceFromFrames(
        "session-14c3", sourceHash, targetHash, source, target, segments);
    Assert(first.IsComparable && first.Candidates.Count == 4,
        $"14C.3 accepts caller-approved six-frame reference sections (comparable={first.IsComparable}; reason={first.ReasonCode}; diagnostics={string.Join(",", first.Segments.Select(item => item.ReasonCode))})");
    var bridgeAnchors = first.Candidates.Select(candidate => new AcousticAnchorPair(
        candidate.SourceEventId,candidate.TargetEventId,candidate.SourceTimeSeconds,candidate.TargetTimeSeconds,
        candidate.FeatureSimilarity,candidate.AmbiguityMargin,candidate.FeatureFingerprintSha256,true,
        new AcousticAnchorPairEvidence(first.SessionId,first.ProducerId,first.ProducerVersion,first.MethodId,
            first.SourceAudioSha256,first.TargetAudioSha256,first.EvidenceArtifactSha256,
            SourceEventId:candidate.SourceEventId,TargetEventId:candidate.TargetEventId,
            SourceTimeSeconds:candidate.SourceTimeSeconds,TargetTimeSeconds:candidate.TargetTimeSeconds,
            FeatureSimilarity:candidate.FeatureSimilarity,AmbiguityMargin:candidate.AmbiguityMargin,
            FingerprintSha256:candidate.FeatureFingerprintSha256,
            SectionId:candidate.SectionId,OccurrenceId:candidate.OccurrenceId),
        candidate.SectionId,candidate.OccurrenceId)).ToArray();
    var artifactAccepted = AcousticAnchorEvidenceArtifactValidator.TryValidate(first.EvidenceArtifactJson,
        first.EvidenceArtifactSha256,first.SessionId,first.ProducerId,first.ProducerVersion,first.MethodId,
        first.SourceAudioSha256,first.TargetAudioSha256,bridgeAnchors,out var artifactReason);
    Assert(artifactAccepted && artifactReason=="",
        $"14C.4 validates exact canonical artifact bytes and one-to-one anchor fields (accepted={artifactAccepted}; reason={artifactReason}; candidates={first.Candidates.Count}; anchors={bridgeAnchors.Length})");

    using var candidateSigner = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    const string candidateKeyId = "candidate-review-test-key";
    var candidateNow = DateTimeOffset.UtcNow;
    var candidatePublicKey = Convert.ToBase64String(candidateSigner.ExportSubjectPublicKeyInfo());
    using var candidateTrust = new SignedAcousticAnchorPairEvidenceTrustProvider(
        new Dictionary<string, string> { [candidateKeyId] = candidatePublicKey },
        nowUtc: candidateNow);
    var signedCandidateAnchors = first.Candidates.Select(candidate =>
    {
        var unsignedEvidence = new AcousticAnchorPairEvidence(
            first.SessionId, first.ProducerId, first.ProducerVersion, first.MethodId,
            first.SourceAudioSha256, first.TargetAudioSha256, first.EvidenceArtifactSha256,
            KeyId: candidateKeyId, IssuedAtUtc: candidateNow.AddMinutes(-1),
            ExpiresAtUtc: candidateNow.AddHours(1),
            SourceEventId: candidate.SourceEventId, TargetEventId: candidate.TargetEventId,
            SourceTimeSeconds: candidate.SourceTimeSeconds, TargetTimeSeconds: candidate.TargetTimeSeconds,
            FeatureSimilarity: candidate.FeatureSimilarity, AmbiguityMargin: candidate.AmbiguityMargin,
            FingerprintSha256: candidate.FeatureFingerprintSha256,
            SectionId: candidate.SectionId, OccurrenceId: candidate.OccurrenceId);
        var signature = Convert.ToBase64String(candidateSigner.SignData(
            SignedAcousticAnchorPairEvidenceTrustProvider.BuildSigningPayload(unsignedEvidence),
            HashAlgorithmName.SHA256));
        var signedEvidence = unsignedEvidence with { SignatureBase64 = signature };
        return new AcousticAnchorPair(candidate.SourceEventId, candidate.TargetEventId,
            candidate.SourceTimeSeconds, candidate.TargetTimeSeconds, candidate.FeatureSimilarity,
            candidate.AmbiguityMargin, candidate.FeatureFingerprintSha256, true, signedEvidence,
            candidate.SectionId, candidate.OccurrenceId);
    }).ToArray();
    var candidateCues = signedCandidateAnchors
        .GroupBy(anchor => (anchor.SectionId, anchor.OccurrenceId))
        .OrderBy(group => group.Min(anchor => anchor.SourceTimeSeconds))
        .Select((group, index) =>
        {
            var ordered = group.OrderBy(anchor => anchor.SourceTimeSeconds).ToArray();
            var span = ordered[^1].SourceTimeSeconds - ordered[0].SourceTimeSeconds;
            return new WordCue
            {
                StartSeconds = ordered[0].SourceTimeSeconds + span * 0.2,
                EndSeconds = ordered[0].SourceTimeSeconds + span * 0.8,
                Text = "candidate-review-" + index,
                SectionId = group.Key.SectionId,
                OccurrenceId = group.Key.OccurrenceId,
                Layer = "lead"
            };
        }).ToArray();
    var candidateMap = VocalToInstrumentalAnchorMapper.MapWithArtifact(
        candidateCues, signedCandidateAnchors, 5, 5,
        first.EvidenceArtifactJson, first.EvidenceArtifactSha256, candidateTrust,
        minimumFeatureSimilarity: 0.78, minimumAmbiguityMargin: 0.06);
    Assert(candidateMap.Status == VocalToInstrumentalTransferStatus.MappedForReview &&
           candidateMap.MappedCues.Count == candidateCues.Length &&
           candidateMap.RequiresHumanReview && !candidateMap.CanApplyAutomatically,
        $"14C.4.6 routes exact signed producer candidates through artifact validation and mapper as review-only (status={candidateMap.Status}; issues={string.Join(",", candidateMap.Issues)})");

    var candidateMapWithoutTrust = VocalToInstrumentalAnchorMapper.MapWithArtifact(
        candidateCues, signedCandidateAnchors, 5, 5,
        first.EvidenceArtifactJson, first.EvidenceArtifactSha256, null,
        minimumFeatureSimilarity: 0.78, minimumAmbiguityMargin: 0.06);
    Assert(candidateMapWithoutTrust.Status == VocalToInstrumentalTransferStatus.Blocked &&
           candidateMapWithoutTrust.Issues.Contains("acoustic_anchor_evidence_trust_provider_required"),
        "14C.4.6 refuses candidate-to-mapper integration without a host-provisioned trust provider");

    var tamperedCandidateMap = VocalToInstrumentalAnchorMapper.MapWithArtifact(
        candidateCues, signedCandidateAnchors, 5, 5,
        first.EvidenceArtifactJson + " ", first.EvidenceArtifactSha256, candidateTrust,
        minimumFeatureSimilarity: 0.78, minimumAmbiguityMargin: 0.06);
    Assert(tamperedCandidateMap.Status == VocalToInstrumentalTransferStatus.Blocked &&
           tamperedCandidateMap.Issues.Contains("acoustic_artifact_sha256_mismatch"),
        "14C.4.6 refuses candidate-to-mapper integration when canonical artifact bytes are changed");
    Assert(!AcousticAnchorEvidenceArtifactValidator.TryValidate(first.EvidenceArtifactJson+" ",
        first.EvidenceArtifactSha256,first.SessionId,first.ProducerId,first.ProducerVersion,first.MethodId,
        first.SourceAudioSha256,first.TargetAudioSha256,bridgeAnchors,out _),
        "14C.4 rejects byte-level artifact mutation");
    Assert(!AcousticAnchorEvidenceArtifactValidator.TryValidate(first.EvidenceArtifactJson,
        first.EvidenceArtifactSha256,first.SessionId,first.ProducerId,first.ProducerVersion,first.MethodId,
        first.SourceAudioSha256,first.TargetAudioSha256,bridgeAnchors.Take(bridgeAnchors.Length-1).ToArray(),out _),
        "14C.4 rejects missing anchors and unconsumed candidates");
    Assert(first.IsComparable && first.NeedsReview && first.Candidates.Count == 4 &&
           first.EvidenceArtifactSha256.Length == 64 && !string.IsNullOrWhiteSpace(first.EvidenceArtifactJson) &&
           first.Candidates.All(item => item.FingerprintSha256 == first.EvidenceArtifactSha256 &&
               item.FeatureFingerprintSha256.Length == 64 &&
               item.FeatureSimilarity >= 0.78 && item.AmbiguityMargin >= 0.06),
        "14C.3 emits four monotonic, review-only candidate events with fingerprints and canonical artifact hash");
    var repeated = AcousticAnchorCandidateProducer.ProduceFromFrames(
        "session-14c3", sourceHash, targetHash, source, target, segments);
    Assert(repeated.IsComparable &&
           repeated.EvidenceArtifactSha256 == first.EvidenceArtifactSha256 &&
           repeated.Candidates.Select(x => x.SourceEventId).SequenceEqual(first.Candidates.Select(x => x.SourceEventId)) &&
           repeated.Candidates.Select(x => x.TargetEventId).SequenceEqual(first.Candidates.Select(x => x.TargetEventId)),
        "14C.3 produces stable event identities and artifact SHA-256 for identical inputs");
    var changedSession = AcousticAnchorCandidateProducer.ProduceFromFrames(
        "session-other", sourceHash, targetHash, source, target, segments);
    Assert(changedSession.IsComparable &&
           changedSession.EvidenceArtifactSha256 != first.EvidenceArtifactSha256,
        "14C.3 binds the session identity into the canonical artifact hash");

    var root = Path.Combine(Path.GetTempPath(), "lyravoxen-14c3-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(root);
    try
    {
        var sourcePath = Path.Combine(root, "vocal.wav");
        var targetPath = Path.Combine(root, "playback.wav");
        var sourceBytes = BuildTestWav(1, 16, 8000, 64, 3);
        var targetBytes = BuildTestWav(1, 16, 8000, 64, 7);
        File.WriteAllBytes(sourcePath, sourceBytes);
        File.WriteAllBytes(targetPath, targetBytes);
        var byPath = (string path) => Path.GetFullPath(path) == Path.GetFullPath(sourcePath) ? source : target;
        var fileResult = AcousticAnchorCandidateProducer.ProduceFromAudioFiles(
            "session-files", sourcePath, targetPath, segments, byPath);
        Assert(fileResult.IsComparable &&
               fileResult.SourceAudioSha256 == Convert.ToHexString(SHA256.HashData(sourceBytes)).ToLowerInvariant() &&
               fileResult.TargetAudioSha256 == Convert.ToHexString(SHA256.HashData(targetBytes)).ToLowerInvariant(),
            "14C.3 binds exact SHA-256 identities of vocal and playback files around extraction");

        var copiedPath = Path.Combine(root, "copy-of-vocal.wav");
        File.Copy(sourcePath, copiedPath);
        var duplicateExtractionCalls = 0;
        var duplicateAudioResult = AcousticAnchorCandidateProducer.ProduceFromAudioFiles(
            "session-duplicate-audio", sourcePath, copiedPath, segments,
            _ => { duplicateExtractionCalls++; return source; });
        Assert(!duplicateAudioResult.IsComparable &&
               duplicateAudioResult.ReasonCode == "audio_files_not_independent" &&
               duplicateAudioResult.Candidates.Count == 0 && duplicateExtractionCalls == 0,
            "14I rejects identical file bytes under different names before decoding");

        using (var cancelledDuringExtraction = new CancellationTokenSource())
        {
            var tokenAwareCalls = 0;
            var cancellationObserved = false;
            try
            {
                _ = AcousticAnchorCandidateProducer.ProduceFromAudioFilesWithCancellation(
                    "session-cancel-during-extraction", sourcePath, targetPath, segments,
                    (path, token) =>
                    {
                        tokenAwareCalls++;
                        Assert(token == cancelledDuringExtraction.Token,
                            "14C.6 forwards the caller cancellation token to the extractor");
                        cancelledDuringExtraction.Cancel();
                        token.ThrowIfCancellationRequested();
                        return source;
                    },
                    cancellationToken: cancelledDuringExtraction.Token);
            }
            catch (OperationCanceledException) { cancellationObserved = true; }
            Assert(cancellationObserved && tokenAwareCalls == 1,
                "14C.6 cancellation interrupts the first extraction and prevents starting the second audio");
        }

        using (var cancelledBeforeExtraction = new CancellationTokenSource())
        {
            cancelledBeforeExtraction.Cancel();
            var preCancelledCalls = 0;
            var cancellationObserved = false;
            try
            {
                _ = AcousticAnchorCandidateProducer.ProduceFromAudioFilesWithCancellation(
                    "session-pre-cancelled", sourcePath, targetPath, segments,
                    (_, _) => { preCancelledCalls++; return source; },
                    cancellationToken: cancelledBeforeExtraction.Token);
            }
            catch (OperationCanceledException) { cancellationObserved = true; }
            Assert(cancellationObserved && preCancelledCalls == 0,
                "14C.6 pre-cancelled audio extraction exits before invoking the extractor");
        }

        var mutation = AcousticAnchorCandidateProducer.ProduceFromAudioFiles(
            "session-mutation", sourcePath, targetPath, segments,
            path =>
            {
                if (Path.GetFullPath(path) == Path.GetFullPath(targetPath))
                    File.AppendAllText(targetPath, "mutated");
                return Path.GetFullPath(path) == Path.GetFullPath(sourcePath) ? source : target;
            });
        Assert(!mutation.IsComparable && mutation.ReasonCode == "audio_file_changed_during_extraction",
            "14C.3 blocks candidate production when either audio file changes during extraction");

        // 14C.5: malformed/non-PCM input and extractor InvalidDataException must block, never throw.
        var good = BuildTestWav(1, 16, 8000, 64, 3);
        string Write(string name, byte[] bytes) { var p = Path.Combine(root, name); File.WriteAllBytes(p, bytes); return p; }
        var negatives = new (string Name, byte[] Bytes, string Reason)[]
        {
            ("garbage.wav", new byte[] { 1, 2, 3, 4, 5 }, "source_audio_wav_invalid"),
            ("empty.wav", Array.Empty<byte>(), "source_audio_wav_invalid"),
            ("notriff.wav", good.Select((b, i) => i < 4 ? (byte)'X' : b).ToArray(), "source_audio_wav_invalid"),
            ("notwave.wav", good.Select((b, i) => i is >= 8 and < 12 ? (byte)'X' : b).ToArray(), "source_audio_wav_invalid"),
            ("float.wav", BuildTestWav(1, 16, 8000, 64, 3, formatTag: 3), "source_audio_not_pcm"),
            ("adpcm.wav", BuildTestWav(1, 16, 8000, 64, 3, formatTag: 2), "source_audio_not_pcm"),
            ("bits12.wav", BuildTestWav(1, 12, 8000, 64, 3), "source_audio_pcm_format_unsupported"),
            ("zeroch.wav", BuildTestWav(0, 16, 8000, 64, 3), "source_audio_pcm_format_unsupported"),
            ("rate1.wav", BuildTestWav(1, 16, 1, 64, 3), "source_audio_pcm_format_unsupported"),
            ("nodata.wav", BuildTestWav(1, 16, 8000, 0, 3), "source_audio_pcm_empty"),
            ("truncated.wav", good.Take(good.Length - 10).ToArray(), "source_audio_wav_truncated"),
            ("headeronly.wav", good.Take(20).ToArray(), "source_audio_wav_truncated"),
            ("misaligned.wav", BuildTestWav(1, 16, 8000, 63, 3, dataSizeOverride: 63), "source_audio_wav_invalid"),
            ("riff-size-underflow.wav", BuildTestWav(1, 16, 8000, 64, 3, riffSizeOverride: 3), "source_audio_wav_invalid"),
            ("riff-size-too-small.wav", BuildTestWav(1, 16, 8000, 64, 3, riffSizeOverride: 99), "source_audio_wav_truncated"),
            ("riff-size-too-large.wav", BuildTestWav(1, 16, 8000, 64, 3, riffSizeOverride: 10000), "source_audio_wav_truncated"),
        };
        foreach (var negative in negatives)
        {
            var negativePath = Write(negative.Name, negative.Bytes);
            var extractorCalled = false;
            var negativeResult = AcousticAnchorCandidateProducer.ProduceFromAudioFiles(
                "session-14c5", negativePath, targetPath, segments, _ => { extractorCalled = true; return source; });
            Assert(!negativeResult.IsComparable && negativeResult.ReasonCode == negative.Reason &&
                   negativeResult.Candidates.Count == 0 && !extractorCalled,
                "14C.5 blocks " + negative.Name + " before extraction with " + negative.Reason);
            var asTarget = AcousticAnchorCandidateProducer.ProduceFromAudioFiles(
                "session-14c5", sourcePath, negativePath, segments, _ => source);
            Assert(!asTarget.IsComparable && asTarget.ReasonCode == negative.Reason.Replace("source_", "target_"),
                "14C.5 blocks " + negative.Name + " as target audio");
        }
        var rejecting = AcousticAnchorCandidateProducer.ProduceFromAudioFiles(
            "session-14c5", sourcePath, targetPath, segments,
            _ => throw new InvalidDataException("bad audio"));
        Assert(!rejecting.IsComparable && rejecting.ReasonCode == "audio_extraction_rejected" && rejecting.Candidates.Count == 0,
            "14C.5 maps extractor InvalidDataException to audio_extraction_rejected instead of throwing");
    }
    finally
    {
        Directory.Delete(root, recursive: true);
    }
    var duplicateFrameSource = AcousticAnchorCandidateProducer.ProduceFromFrames(
        "session-duplicate-frames", sourceHash, sourceHash.ToUpperInvariant(), source, target, segments);
    Assert(!duplicateFrameSource.IsComparable && duplicateFrameSource.ReasonCode == "audio_files_not_independent" &&
           duplicateFrameSource.Candidates.Count == 0,
        "14I rejects identical physical hashes even when different feature sequences are supplied");
    var invalidHash = AcousticAnchorCandidateProducer.ProduceFromFrames(
        "session-14c3", "not-a-hash", targetHash, source, target, segments);
    Assert(!invalidHash.IsComparable && invalidHash.ReasonCode == "audio_sha256_invalid" &&
           invalidHash.Candidates.Count == 0,
        "14C.3 rejects malformed source/target audio identity before producing candidates");
    var silent = source.Select(frame => frame with { Values = new double[12] }).ToArray();
    var silenceRejected = AcousticAnchorCandidateProducer.ProduceFromFrames(
        "session-silent", sourceHash, targetHash, silent, target, segments);
    Assert(!silenceRejected.IsComparable && silenceRejected.Candidates.Count == 0,
        "14C.3 abstains on silent/zero-energy chroma instead of inventing anchors");
}

static byte[] BuildTestWav(int channels, int bits, int sampleRate, int dataBytes, int fill,
    int formatTag = 1, int? dataSizeOverride = null, int? riffSizeOverride = null)
{
    var bytesPerFrame = Math.Max(1, channels * bits / 8);
    using var ms = new MemoryStream();
    using var w = new BinaryWriter(ms);
    w.Write("RIFF"u8.ToArray()); w.Write(riffSizeOverride ?? (36 + dataBytes)); w.Write("WAVE"u8.ToArray());
    w.Write("fmt "u8.ToArray()); w.Write(16); w.Write((ushort)formatTag); w.Write((ushort)channels);
    w.Write(sampleRate); w.Write(sampleRate * bytesPerFrame); w.Write((ushort)bytesPerFrame); w.Write((ushort)bits);
    w.Write("data"u8.ToArray()); w.Write(dataSizeOverride ?? dataBytes);
    for (var i = 0; i < dataBytes; i++) w.Write((byte)(fill + i));
    return ms.ToArray();
}

static void TestVocalToInstrumentalAnchorMapper()
{
    var sourceAudioHash = new string('d', 64);
    var targetAudioHash = new string('e', 64);
    var canonicalArtifactHash = new string('8', 64);
    AcousticAnchorPairEvidence Evidence(string artifactHash, string eventFingerprint, string sourceEventId, string targetEventId,
        double sourceTime, double targetTime, double similarity, double margin, string sessionId = "session-14c",
        string sourceHash = null, string targetHash = null,
        string sectionId = "verse", string occurrenceId = "verse_01") =>
        new(sessionId, "fixture-producer", "1.2.0", "acoustic-event-match-v2",
            sourceHash ?? sourceAudioHash, targetHash ?? targetAudioHash, artifactHash,
            SourceEventId: sourceEventId, TargetEventId: targetEventId,
            SourceTimeSeconds: sourceTime, TargetTimeSeconds: targetTime,
            FeatureSimilarity: similarity, AmbiguityMargin: margin, FingerprintSha256: eventFingerprint,
            SectionId: sectionId, OccurrenceId: occurrenceId);

    var vocal = new[]
    {
        new WordCue { StartSeconds = 1.0, EndSeconds = 1.5, Text = "Graça", Confidence = 0.8,
            SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
        new WordCue { StartSeconds = 3.0, EndSeconds = 3.5, Text = "e", Confidence = 0.9,
            SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" }
    };
    var anchors = new[]
    {
        new AcousticAnchorPair("v-1", "i-1", 0.5, 0.6, 0.97, 0.25, new string('a', 64), true,
            Evidence(canonicalArtifactHash, new string('a', 64), "v-1", "i-1", 0.5, 0.6, 0.97, 0.25, sectionId: "verse", occurrenceId: "verse_01"), "verse", "verse_01"),
        new AcousticAnchorPair("v-2", "i-2", 2.5, 2.7, 0.96, 0.22, new string('b', 64), true,
            Evidence(canonicalArtifactHash, new string('b', 64), "v-2", "i-2", 2.5, 2.7, 0.96, 0.22, sectionId: "verse", occurrenceId: "verse_01"), "verse", "verse_01"),
        new AcousticAnchorPair("v-3", "i-3", 4.5, 4.9, 0.98, 0.30, new string('c', 64), true,
            Evidence(canonicalArtifactHash, new string('c', 64), "v-3", "i-3", 4.5, 4.9, 0.98, 0.30, sectionId: "verse", occurrenceId: "verse_01"), "verse", "verse_01")
    };
    var trust = new TestAcousticAnchorPairEvidenceTrustProvider();

    var legacyNoProvider = VocalToInstrumentalAnchorMapper.Map(vocal, anchors, 5.0, 5.5);
    Assert(legacyNoProvider.Status == VocalToInstrumentalTransferStatus.Blocked &&
           legacyNoProvider.Issues.Contains("acoustic_anchor_evidence_trust_provider_required"),
        "14C.1 compatibility overload fails closed without an external evidence trust provider");

    var mapped = VocalToInstrumentalAnchorMapper.Map(vocal, anchors, 5.0, 5.5, trust);
    var occurrenceCues = new[]
    {
        new WordCue { StartSeconds = 0.75, EndSeconds = 1.25, Text = "Verso", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
        new WordCue { StartSeconds = 3.25, EndSeconds = 3.75, Text = "Refrão", SectionId = "chorus", OccurrenceId = "chorus_01", Layer = "lead" }
    };
    var occurrenceAnchors = new[]
    {
        new AcousticAnchorPair("ov-1", "op-1", 0.5, 0.6, 0.97, 0.25, new string('d',64), true,
            Evidence(canonicalArtifactHash, new string('d',64), "ov-1", "op-1", 0.5, 0.6, 0.97, 0.25, sectionId: "verse", occurrenceId: "verse_01"),
            "verse", "verse_01"),
        new AcousticAnchorPair("ov-2", "op-2", 1.5, 1.6, 0.97, 0.25, new string('e',64), true,
            Evidence(canonicalArtifactHash, new string('e',64), "ov-2", "op-2", 1.5, 1.6, 0.97, 0.25, sectionId: "verse", occurrenceId: "verse_01"),
            "verse", "verse_01"),
        new AcousticAnchorPair("oc-1", "oq-1", 3.0, 5.0, 0.96, 0.22, new string('f',64), true,
            Evidence(canonicalArtifactHash, new string('f',64), "oc-1", "oq-1", 3.0, 5.0, 0.96, 0.22, sectionId: "chorus", occurrenceId: "chorus_01"),
            "chorus", "chorus_01"),
        new AcousticAnchorPair("oc-2", "oq-2", 4.0, 7.0, 0.98, 0.30, new string('1',64), true,
            Evidence(canonicalArtifactHash, new string('1',64), "oc-2", "oq-2", 4.0, 7.0, 0.98, 0.30, sectionId: "chorus", occurrenceId: "chorus_01"),
            "chorus", "chorus_01")
    };
    var occurrenceMap = VocalToInstrumentalAnchorMapper.Map(occurrenceCues, occurrenceAnchors, 5.0, 8.0, trust);
    Assert(occurrenceMap.Status == VocalToInstrumentalTransferStatus.MappedForReview &&
           Math.Abs(occurrenceMap.MinimumLocalScale - 1.0) < 0.0001 &&
           Math.Abs(occurrenceMap.MaximumLocalScale - 2.0) < 0.0001 &&
           Math.Abs(occurrenceMap.MappedCues[0].StartSeconds - 0.85) < 0.0001 &&
           Math.Abs(occurrenceMap.MappedCues[1].StartSeconds - 5.5) < 0.0001 &&
           occurrenceMap.MappedCues[1].OccurrenceId == "chorus_01",
        "14C.4 maps repeated musical occurrences with independent local tempo scales without cross-section interpolation");

    var wrongOccurrenceCues = new[]
    {
        occurrenceCues[0],
        new WordCue { StartSeconds = 3.25, EndSeconds = 3.75, Text = "Refrão", SectionId = "chorus", OccurrenceId = "chorus_02" }
    };
    var wrongOccurrenceResult = VocalToInstrumentalAnchorMapper.Map(
        wrongOccurrenceCues, occurrenceAnchors, 5.0, 8.0, trust);
    Assert(wrongOccurrenceResult.Status == VocalToInstrumentalTransferStatus.Blocked &&
           wrongOccurrenceResult.Issues.Contains("cue_occurrence_anchor_missing"),
        "14C.4 blocks a lyric cue whose occurrence identity has no matching acoustic anchor group");

    var reenteredOccurrenceAnchors = new[]
    {
        new AcousticAnchorPair("rv-1", "rp-1", 0.5, 0.6, 0.97, 0.25, new string('2',64), true,
            Evidence(canonicalArtifactHash, new string('2',64), "rv-1", "rp-1", 0.5, 0.6, 0.97, 0.25, sectionId: "verse", occurrenceId: "verse_01"),
            "verse", "verse_01"),
        new AcousticAnchorPair("rc-1", "rq-1", 2.5, 2.7, 0.97, 0.25, new string('3',64), true,
            Evidence(canonicalArtifactHash, new string('3',64), "rc-1", "rq-1", 2.5, 2.7, 0.97, 0.25, sectionId: "chorus", occurrenceId: "chorus_01"),
            "chorus", "chorus_01"),
        new AcousticAnchorPair("rv-2", "rp-2", 4.5, 4.9, 0.97, 0.25, new string('4',64), true,
            Evidence(canonicalArtifactHash, new string('4',64), "rv-2", "rp-2", 4.5, 4.9, 0.97, 0.25, sectionId: "verse", occurrenceId: "verse_01"),
            "verse", "verse_01")
    };
    var reenteredOccurrence = VocalToInstrumentalAnchorMapper.Map(
        occurrenceCues, reenteredOccurrenceAnchors, 5.0, 8.0, trust);
    Assert(reenteredOccurrence.Status == VocalToInstrumentalTransferStatus.Blocked &&
           reenteredOccurrence.Issues.Contains("anchor_occurrence_reappears_after_later_occurrence"),
        "14C.4 rejects an occurrence that reappears after the timeline has advanced to another occurrence");

    var missingCueOccurrence = VocalToInstrumentalAnchorMapper.Map(
        new[] { new WordCue { StartSeconds = 0.75, EndSeconds = 1.25, Text = "Verso", SectionId = "verse" } },
        occurrenceAnchors, 5.0, 8.0, trust);
    Assert(missingCueOccurrence.Status == VocalToInstrumentalTransferStatus.Blocked &&
           missingCueOccurrence.Issues.Contains("cue_occurrence_identity_missing"),
        "14C.4 refuses to map cues without stable section and occurrence identity");

    var tamperCases = new[]
    {
        anchors.Select((a, i) => i == 1 ? a with { SourceEventId = "forged-source" } : a).ToArray(),
        anchors.Select((a, i) => i == 1 ? a with { TargetEventId = "forged-target" } : a).ToArray(),
        anchors.Select((a, i) => i == 1 ? a with { SourceTimeSeconds = 2.6 } : a).ToArray(),
        anchors.Select((a, i) => i == 1 ? a with { TargetTimeSeconds = 2.8 } : a).ToArray(),
        anchors.Select((a, i) => i == 1 ? a with { FingerprintSha256 = new string('f', 64) } : a).ToArray(),
        anchors.Select((a, i) => i == 1 ? a with { FeatureSimilarity = 0.99 } : a).ToArray(),
        anchors.Select((a, i) => i == 1 ? a with { AmbiguityMargin = 0.99 } : a).ToArray(),
        anchors.Select((a, i) => i == 1 ? a with { SectionId = "chorus" } : a).ToArray(),
        anchors.Select((a, i) => i == 1 ? a with { OccurrenceId = "verse_02" } : a).ToArray()
    };
    Assert(tamperCases.All(candidate =>
            VocalToInstrumentalAnchorMapper.Map(vocal, candidate, 5.0, 5.5, trust).Status ==
            VocalToInstrumentalTransferStatus.Blocked),
        "14C.2 blocks altered event IDs, vocal/playback timestamps, fingerprint and match scores");
    Assert(mapped.Status == VocalToInstrumentalTransferStatus.MappedForReview &&
           mapped.MappedCues.Count == 2 && mapped.MappedCues[0].StartSeconds > vocal[0].StartSeconds &&
           mapped.MappedCues[0].Text == vocal[0].Text &&
           mapped.MappedCues[0].OccurrenceId == vocal[0].OccurrenceId &&
           mapped.RequiresHumanReview && !mapped.CanApplyAutomatically,
        "14C.1 maps only trusted same-session acoustic anchors and preserves review-only status");

    var legacyFlagIgnored = anchors.Select((anchor, index) => index == 1
        ? anchor with { IndependentlyExtracted = false }
        : anchor).ToArray();
    Assert(VocalToInstrumentalAnchorMapper.Map(vocal, legacyFlagIgnored, 5.0, 5.5, trust).Status ==
           VocalToInstrumentalTransferStatus.MappedForReview,
        "14C.1 uses trusted typed evidence rather than the legacy self-declared boolean");

    var missingEvidence = anchors.Select(anchor => anchor with { Evidence = null }).ToArray();
    Assert(VocalToInstrumentalAnchorMapper.Map(vocal, missingEvidence, 5.0, 5.5, trust).Issues
            .Contains("anchor_lacks_independent_acoustic_provenance"),
        "14C.1 rejects anchors without typed acoustic evidence");

    var rejectedProvider = new TestAcousticAnchorPairEvidenceTrustProvider(trust: false);
    Assert(VocalToInstrumentalAnchorMapper.Map(vocal, anchors, 5.0, 5.5, rejectedProvider).Issues
            .Contains("anchor_evidence_untrusted_or_incomplete"),
        "14C.1 rejects evidence not accepted by the external trust provider");

    var throwingProvider = new TestAcousticAnchorPairEvidenceTrustProvider(throwOnTrust: true);
    Assert(VocalToInstrumentalAnchorMapper.Map(vocal, anchors, 5.0, 5.5, throwingProvider).Issues
            .Contains("anchor_evidence_trust_provider_failed"),
        "14C.1 fails closed when the evidence trust provider throws");

    var crossSession = anchors.Select((anchor, index) => index == 1
        ? anchor with { Evidence = anchor.Evidence! with { SessionId = "session-other" } }
        : anchor).ToArray();
    Assert(VocalToInstrumentalAnchorMapper.Map(vocal, crossSession, 5.0, 5.5, trust).Issues
            .Contains("anchor_evidence_session_mismatch"),
        "14C.1 rejects anchors mixed across extraction sessions");

    var crossSourceAudio = anchors.Select((anchor, index) => index == 2
        ? anchor with { Evidence = anchor.Evidence! with { SourceAudioSha256 = new string('f', 64) } }
        : anchor).ToArray();
    Assert(VocalToInstrumentalAnchorMapper.Map(vocal, crossSourceAudio, 5.0, 5.5, trust).Issues
            .Contains("anchor_evidence_session_mismatch"),
        "14C.1 rejects vocal audio hash changes inside one anchor session");

    var crossTargetAudio = anchors.Select((anchor, index) => index == 2
        ? anchor with { Evidence = anchor.Evidence! with { TargetAudioSha256 = new string('f', 64) } }
        : anchor).ToArray();
    Assert(VocalToInstrumentalAnchorMapper.Map(vocal, crossTargetAudio, 5.0, 5.5, trust).Issues
            .Contains("anchor_evidence_session_mismatch"),
        "14C.1 rejects instrumental playback hash changes inside one anchor session");

    var wrongArtifact = anchors.Select((anchor, index) => index == 1
        ? anchor with { Evidence = anchor.Evidence! with { EvidenceArtifactSha256 = new string('9', 64) } }
        : anchor).ToArray();
    Assert(VocalToInstrumentalAnchorMapper.Map(vocal, wrongArtifact, 5.0, 5.5, trust).Issues
            .Contains("anchor_evidence_session_mismatch"),
        "14C.1 rejects evidence bound to a different canonical artifact hash");

    var reversed = anchors.Select((anchor, index) => index == 1
        ? anchor with
        {
            TargetTimeSeconds = 0.5,
            Evidence = anchor.Evidence! with { TargetTimeSeconds = 0.5 }
        }
        : anchor).ToArray();
    var nonMonotonic = VocalToInstrumentalAnchorMapper.Map(vocal, reversed, 5.0, 5.5, trust);
    Assert(nonMonotonic.Status == VocalToInstrumentalTransferStatus.Blocked &&
           nonMonotonic.MappedCues.Count == 0 &&
           nonMonotonic.Issues.Contains("anchor_order_not_strictly_monotonic"),
        "14C rejects crossing vocal-to-instrumental anchors instead of forcing a time map");

    var ambiguous = anchors.Select((anchor, index) => index == 1
        ? anchor with { AmbiguityMargin = 0.01 }
        : anchor).ToArray();
    var lowConfidence = VocalToInstrumentalAnchorMapper.Map(vocal, ambiguous, 5.0, 5.5, trust);
    Assert(lowConfidence.Status == VocalToInstrumentalTransferStatus.Blocked &&
           lowConfidence.Issues.Contains("anchor_match_is_weak_or_ambiguous"),
        "14C abstains when an acoustic anchor match is ambiguous");

    var outside = new[]
    {
        new WordCue { StartSeconds = 0.2, EndSeconds = 0.4, Text = "Intro", SectionId = "verse", OccurrenceId = "verse_01" }
    };
    var noExtrapolation = VocalToInstrumentalAnchorMapper.Map(outside, anchors, 5.0, 5.5, trust);
    Assert(noExtrapolation.Status == VocalToInstrumentalTransferStatus.Blocked &&
           noExtrapolation.Issues.Contains("cue_outside_anchor_span_extrapolation_forbidden"),
        "14C forbids extrapolating cues outside the independently anchored interval");

    var duplicateSourceEvent = anchors.Select((anchor, index) => index == 1
        ? anchor with { SourceEventId = anchors[0].SourceEventId }
        : anchor).ToArray();
    var duplicateSourceReport = VocalToInstrumentalAnchorMapper.Map(vocal, duplicateSourceEvent, 5.0, 5.5, trust);
    Assert(duplicateSourceReport.Status == VocalToInstrumentalTransferStatus.Blocked &&
           duplicateSourceReport.Issues.Contains("anchor_event_identity_missing_or_duplicate"),
        "14C rejects duplicate source event identity instead of reusing one vocal event");

    var duplicateTargetEvent = anchors.Select((anchor, index) => index == 2
        ? anchor with { TargetEventId = anchors[1].TargetEventId }
        : anchor).ToArray();
    var duplicateTargetReport = VocalToInstrumentalAnchorMapper.Map(vocal, duplicateTargetEvent, 5.0, 5.5, trust);
    Assert(duplicateTargetReport.Status == VocalToInstrumentalTransferStatus.Blocked &&
           duplicateTargetReport.Issues.Contains("anchor_event_identity_missing_or_duplicate"),
        "14C rejects duplicate playback event identity instead of mapping two vocal events to one target");

    var excessiveLocalScale = anchors.Select((anchor, index) => index == 1
        ? anchor with
        {
            TargetTimeSeconds = 4.7,
            Evidence = anchor.Evidence! with { TargetTimeSeconds = 4.7 }
        }
        : anchor).ToArray();
    var scaleReport = VocalToInstrumentalAnchorMapper.Map(vocal, excessiveLocalScale, 5.0, 5.5, trust);
    Assert(scaleReport.Status == VocalToInstrumentalTransferStatus.Blocked &&
           scaleReport.Issues.Contains("local_time_scale_out_of_bounds"),
        "14C abstains when local vocal-to-playback time scale exceeds the configured bounds");

    Assert(mapped.MappedCues.All(cue => cue.SectionId == "verse" &&
           cue.OccurrenceId == "verse_01" && cue.Layer == "lead"),
        "14C preserves section, occurrence and vocal layer identity after diagnostic transfer");
}

static void TestSignedAcousticAnchorPairEvidenceTrustProvider()
{
    using var signingKey = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    var now = new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.Zero);
    var publicKey = Convert.ToBase64String(signingKey.ExportSubjectPublicKeyInfo());
    using var trustedProvider = new SignedAcousticAnchorPairEvidenceTrustProvider(
        new Dictionary<string, string> { ["fixture-key"] = publicKey }, nowUtc: now);
    var canonicalArtifactHash = new string('8', 64);
    AcousticAnchorPairEvidence Evidence(string eventFingerprint, string sourceEventId, string targetEventId,
        double sourceTime, double targetTime, double similarity, double margin) =>
        new("signed-session", "fixture-producer", "1.2.0", "acoustic-event-match-v2",
            new string('d',64), new string('e',64), canonicalArtifactHash,
            SourceEventId: sourceEventId, TargetEventId: targetEventId,
            SourceTimeSeconds: sourceTime, TargetTimeSeconds: targetTime,
            FeatureSimilarity: similarity, AmbiguityMargin: margin, FingerprintSha256: eventFingerprint,
            SectionId: "verse", OccurrenceId: "verse_01");
    AcousticAnchorPairEvidence Sign(AcousticAnchorPairEvidence evidence, DateTimeOffset issued, DateTimeOffset expires)
    {
        var unsigned = evidence with { SchemaVersion = 2, KeyId = "fixture-key", IssuedAtUtc = issued,
            ExpiresAtUtc = expires, SignatureBase64 = "" };
        var sig = signingKey.SignData(SignedAcousticAnchorPairEvidenceTrustProvider.BuildSigningPayload(unsigned),
            HashAlgorithmName.SHA256);
        return unsigned with { SignatureBase64 = Convert.ToBase64String(sig) };
    }
    var valid = Sign(Evidence(new string('a',64), "v-valid", "i-valid", 0.5, 0.6, 0.97, 0.25),
        now.AddMinutes(-5), now.AddHours(1));
    Assert(trustedProvider.IsTrusted(valid), "14C.2 accepts a valid ECDSA-signed payload");
    var cues = new[] { new WordCue { StartSeconds = 1, EndSeconds = 1.5, Text = "Graça", SectionId = "verse", OccurrenceId = "verse_01" },
        new WordCue { StartSeconds = 3, EndSeconds = 3.5, Text = "e", SectionId = "verse", OccurrenceId = "verse_01" } };
    var anchors = new[]
    {
        new AcousticAnchorPair("v1","i1",.5,.6,.97,.25,new string('a',64),true,
            Sign(Evidence(new string('a',64),"v1","i1",.5,.6,.97,.25),now.AddMinutes(-5),now.AddHours(1)),"verse","verse_01"),
        new AcousticAnchorPair("v2","i2",2.5,2.7,.96,.22,new string('b',64),true,
            Sign(Evidence(new string('b',64),"v2","i2",2.5,2.7,.96,.22),now.AddMinutes(-5),now.AddHours(1)),"verse","verse_01"),
        new AcousticAnchorPair("v3","i3",4.5,4.9,.98,.30,new string('c',64),true,
            Sign(Evidence(new string('c',64),"v3","i3",4.5,4.9,.98,.30),now.AddMinutes(-5),now.AddHours(1)),"verse","verse_01")
    };
    var mapped = VocalToInstrumentalAnchorMapper.Map(cues, anchors, 5, 5.5, trustedProvider);
    Assert(mapped.Status == VocalToInstrumentalTransferStatus.MappedForReview,
        "14C.2 signed anchors authorize diagnostic mapping only");
    var alteredSignedAnchor = anchors.Select((a, i) => i == 1
        ? a with { TargetTimeSeconds = a.TargetTimeSeconds + 0.01 }
        : a).ToArray();
    Assert(VocalToInstrumentalAnchorMapper.Map(cues, alteredSignedAnchor, 5, 5.5, trustedProvider).Status ==
           VocalToInstrumentalTransferStatus.Blocked,
        "14C.2 blocks a changed playback timestamp even when the original signature is retained");
    Assert(!trustedProvider.IsTrusted(valid with { TargetAudioSha256 = new string('f',64) }),
        "14C.2 rejects signed payload after hash tampering");
    Assert(!trustedProvider.IsTrusted(valid with { SignatureBase64 = "not-base64" }),
        "14C.2 rejects malformed signature encoding");
    using var unknown = new SignedAcousticAnchorPairEvidenceTrustProvider(new Dictionary<string,string>(), nowUtc: now);
    Assert(!unknown.IsTrusted(valid), "14C.2 rejects unknown key");
    using var revoked = new SignedAcousticAnchorPairEvidenceTrustProvider(
        new Dictionary<string,string> { ["fixture-key"] = publicKey },
        revokedKeyIds: new[] { "fixture-key" }, nowUtc: now);
    Assert(!revoked.IsTrusted(valid), "14C.2 rejects revoked key");
    var expired = Sign(Evidence(new string('b',64), "v-expired", "i-expired", 0.5, 0.6, 0.97, 0.25),
        now.AddHours(-2), now.AddHours(-1));
    Assert(!trustedProvider.IsTrusted(expired), "14C.2 rejects expired evidence");
    var future = Sign(Evidence(new string('c',64), "v-future", "i-future", 0.5, 0.6, 0.97, 0.25),
        now.AddMinutes(1), now.AddHours(1));
    Assert(!trustedProvider.IsTrusted(future), "14C.2 rejects future evidence");
    Assert(!trustedProvider.IsTrusted(valid with { SchemaVersion = 3 }), "14C.2 rejects unsupported schema");
}


static void TestHardwareBenchmarkExecutionService()
{
    var root=Path.Combine(Path.GetTempPath(),"lyravoxen-hardware-benchmark-"+Guid.NewGuid().ToString("N"));
    try
    {
        var m=HardwareBenchmarkExecutionService.MeasureAsync("run-14d-01","cold","fixture,engine","1.0.0","worker-fixture-1",
            new string('a',64),new string('b',64),.5,
            async token=>{await Task.Delay(180,token);return "completed";},
            workerProcessIdProvider: () => Environment.ProcessId).GetAwaiter().GetResult();
        Assert(m.Result=="completed" && m.Snapshot.RunKind=="cold" &&
            double.IsFinite(m.Snapshot.RealTimeFactor) && m.Snapshot.Hardware.LogicalProcessors>=1,
            "14D.1 captures hardware, process and real-time metrics");
        Assert(m.Snapshot.ProcessCpuMilliseconds is null || double.IsFinite(m.Snapshot.ProcessCpuMilliseconds.Value),
            "14D.1 CPU time is finite or explicitly unavailable");
        Assert(m.Snapshot.WorkerProcessId == Environment.ProcessId && m.Snapshot.WorkerTelemetryAvailable &&
            m.Snapshot.WorkerProcessCpuMilliseconds.HasValue && m.Snapshot.WorkerWorkingSetBytes.HasValue &&
            m.Snapshot.WorkerPeakWorkingSetBytes.HasValue,
            "14D.1.1 captures worker PID, CPU delta and process memory fields when the worker is alive");
        Assert(m.Snapshot.ProcessPeakWorkingSetDuringRunBytes.HasValue &&
            m.Snapshot.ProcessTelemetrySampleCount >= 2 &&
            m.Snapshot.TelemetrySamplingIntervalMilliseconds == 50,
            "14D.1.4 samples host working set during the benchmark with an explicit interval and sample count");
        Assert(m.Snapshot.WorkerPeakWorkingSetDuringRunBytes.HasValue &&
            m.Snapshot.WorkerTelemetrySampleCount >= 2,
            "14D.1.4 samples a stable worker PID during the benchmark instead of relying only on lifetime peak");

        using var preCancelledBenchmark = new CancellationTokenSource();
        preCancelledBenchmark.Cancel();
        var preCancelledDelegateCalled = false;
        var preCancelledObserved = false;
        try
        {
            HardwareBenchmarkExecutionService.MeasureAsync("run-14d-cancel-before", "cold", "fixture-engine",
                "1.0.0", "worker-fixture-1", new string('a',64), new string('b',64), .5,
                _ => { preCancelledDelegateCalled = true; return Task.FromResult("unexpected"); },
                preCancelledBenchmark.Token).GetAwaiter().GetResult();
        }
        catch (OperationCanceledException) { preCancelledObserved = true; }
        Assert(preCancelledObserved && !preCancelledDelegateCalled,
            "14D.1.3 honors cancellation before hardware sampling or benchmark execution");

        using var cancelledAfterExecution = new CancellationTokenSource();
        var cancellationAfterExecutionObserved = false;
        try
        {
            HardwareBenchmarkExecutionService.MeasureAsync("run-14d-cancel-after", "warm", "fixture-engine",
                "1.0.0", "worker-fixture-1", new string('a',64), new string('b',64), .5,
                _ => { cancelledAfterExecution.Cancel(); return Task.FromResult("completed-after-cancel"); },
                cancelledAfterExecution.Token).GetAwaiter().GetResult();
        }
        catch (OperationCanceledException) { cancellationAfterExecutionObserved = true; }
        Assert(cancellationAfterExecutionObserved,
            "14D.1.3 discards a benchmark result when cancellation occurs before telemetry finalization");

        using var cancelledDuringTelemetry = new CancellationTokenSource();
        var telemetryProviderCalls = 0;
        var cancellationDuringTelemetryObserved = false;
        try
        {
            HardwareBenchmarkExecutionService.MeasureAsync("run-14d-cancel-telemetry", "warm", "fixture-engine",
                "1.0.0", "worker-fixture-1", new string('a',64), new string('b',64), .5,
                _ => Task.FromResult("completed"), cancelledDuringTelemetry.Token,
                workerProcessIdProvider: () =>
                {
                    if (++telemetryProviderCalls == 2) cancelledDuringTelemetry.Cancel();
                    return Environment.ProcessId;
                }).GetAwaiter().GetResult();
        }
        catch (OperationCanceledException) { cancellationDuringTelemetryObserved = true; }
        Assert(cancellationDuringTelemetryObserved && telemetryProviderCalls == 2,
            "14D.1.3 discards a benchmark result when cancellation occurs during telemetry finalization");

        var workerPidSamples = 0;
        var workerIdentityLost = HardwareBenchmarkExecutionService.MeasureAsync(
            "run-14d-02", "warm", "fixture-engine", "1.0.0", "worker-fixture-1",
            new string('a',64), new string('b',64), .5,
            async token => { await Task.Delay(10, token); return "completed"; },
            workerProcessIdProvider: () => ++workerPidSamples == 1 ? Environment.ProcessId : null)
            .GetAwaiter().GetResult();
        Assert(workerPidSamples == 2 && workerIdentityLost.Snapshot.WorkerProcessId is null &&
            !workerIdentityLost.Snapshot.WorkerTelemetryAvailable &&
            workerIdentityLost.Snapshot.WorkerProcessCpuMilliseconds is null &&
            workerIdentityLost.Snapshot.WorkerWorkingSetBytes is null,
            "14D.1.2 does not reuse a pre-run worker PID or CPU baseline after worker identity disappears");
        var json=Path.Combine(root,"nested","report.json");
        var csv=Path.Combine(root,"nested","report.csv");
        HardwareBenchmarkExecutionService.ExportJsonAsync(json,new[]{m.Snapshot}).GetAwaiter().GetResult();
        HardwareBenchmarkExecutionService.ExportCsvAsync(csv,new[]{m.Snapshot}).GetAwaiter().GetResult();
        Assert(File.ReadAllText(json).Contains("run-14d-01") && File.ReadAllText(json).Contains("CpuIdentifier"),
            "14D.1 exports JSON hardware metadata");
        Assert(File.ReadAllText(csv).Contains("\"fixture,engine\"") && File.ReadAllText(csv).Contains("RealTimeFactor") &&
            File.ReadAllText(csv).Contains("WorkerProcessId") &&
            File.ReadAllText(csv).Contains("WorkerProcessCpuMilliseconds") &&
            File.ReadAllText(csv).Contains("WorkerWorkingSetBytes") &&
            File.ReadAllText(csv).Contains("WorkerPeakWorkingSetBytes") &&
            File.ReadAllText(csv).Contains("ProcessPeakWorkingSetDuringRunBytes") &&
            File.ReadAllText(csv).Contains("WorkerPeakWorkingSetDuringRunBytes") &&
            File.ReadAllText(csv).Contains("TelemetrySamplingIntervalMilliseconds") &&
            File.ReadAllText(csv).Contains("WorkerTelemetryAvailable"),
            "14D.1.4 exports sampled per-run host/worker telemetry and sampling metadata");
        var badHash=false;
        try{HardwareBenchmarkExecutionService.MeasureAsync("bad","warm","engine","1","worker","invalid",
            new string('b',64),1,_=>Task.FromResult(true)).GetAwaiter().GetResult();}
        catch(ArgumentException){badHash=true;}
        Assert(badHash,"14D.1 rejects malformed audio hashes");
        var badKind=false;
        try{HardwareBenchmarkExecutionService.MeasureAsync("bad","ambient","engine","1","worker",
            new string('a',64),new string('b',64),1,_=>Task.FromResult(true)).GetAwaiter().GetResult();}
        catch(ArgumentOutOfRangeException){badKind=true;}
        Assert(badKind,"14D.1 accepts only cold/warm run classes");
    }
    finally{if(Directory.Exists(root))Directory.Delete(root,true);}
}


static void Assert(bool condition, string message)
{
    if (!condition) throw new Exception("FAIL: " + message);
    Console.WriteLine("PASS: " + message);
}

static byte[] MakePcmWav(short[] samples)
{
    var dataLength = samples.Length * sizeof(short);
    var bytes = new byte[44 + dataLength];
    "RIFF"u8.CopyTo(bytes.AsSpan(0, 4));
    BitConverter.GetBytes(bytes.Length - 8).CopyTo(bytes, 4);
    "WAVE"u8.CopyTo(bytes.AsSpan(8, 4));
    "fmt "u8.CopyTo(bytes.AsSpan(12, 4));
    BitConverter.GetBytes(16).CopyTo(bytes, 16);
    BitConverter.GetBytes((short)1).CopyTo(bytes, 20);
    BitConverter.GetBytes((short)1).CopyTo(bytes, 22);
    BitConverter.GetBytes(8000).CopyTo(bytes, 24);
    BitConverter.GetBytes(16000).CopyTo(bytes, 28);
    BitConverter.GetBytes((short)2).CopyTo(bytes, 32);
    BitConverter.GetBytes((short)16).CopyTo(bytes, 34);
    "data"u8.CopyTo(bytes.AsSpan(36, 4));
    BitConverter.GetBytes(dataLength).CopyTo(bytes, 40);
    for (var index = 0; index < samples.Length; index++)
        BitConverter.GetBytes(samples[index]).CopyTo(bytes, 44 + index * sizeof(short));
    return bytes;
}

static byte[] MakeWav()
{
    var bytes = new byte[48];
    "RIFF"u8.CopyTo(bytes.AsSpan(0, 4));
    BitConverter.GetBytes(40).CopyTo(bytes, 4);
    "WAVE"u8.CopyTo(bytes.AsSpan(8, 4));
    "fmt "u8.CopyTo(bytes.AsSpan(12, 4));
    BitConverter.GetBytes(16).CopyTo(bytes, 16);
    BitConverter.GetBytes((short)1).CopyTo(bytes, 20);
    BitConverter.GetBytes((short)1).CopyTo(bytes, 22);
    BitConverter.GetBytes(8000).CopyTo(bytes, 24);
    BitConverter.GetBytes(16000).CopyTo(bytes, 28);
    BitConverter.GetBytes((short)2).CopyTo(bytes, 32);
    BitConverter.GetBytes((short)16).CopyTo(bytes, 34);
    "data"u8.CopyTo(bytes.AsSpan(36, 4));
    BitConverter.GetBytes(4).CopyTo(bytes, 40);
    bytes[44] = 1; bytes[45] = 2; bytes[46] = 3; bytes[47] = 4;
    return bytes;
}


var d2Original = new[]
{
    new WordCue { StartSeconds = 0.0, EndSeconds = 0.2, Text = "Graça" },
    new WordCue { StartSeconds = 0.3, EndSeconds = 0.5, Text = "e" },
    new WordCue { StartSeconds = 0.6, EndSeconds = 0.8, Text = "paz" },
    new WordCue { StartSeconds = 0.9, EndSeconds = 1.2, Text = "sempre" }
};
var d2Vocal = new[]
{
    new WordCue { StartSeconds = 0.05, EndSeconds = 0.25, Text = "Graça" },
    new WordCue { StartSeconds = 0.35, EndSeconds = 0.55, Text = "e" },
    new WordCue { StartSeconds = 0.58, EndSeconds = 0.70, Text = "nova" },
    new WordCue { StartSeconds = 0.75, EndSeconds = 0.95, Text = "paz" },
    new WordCue { StartSeconds = 1.20, EndSeconds = 1.50, Text = "sempre" }
};
var d2Diagnostics = VocalAlignmentDiagnosticsService.Analyze(d2Original, d2Vocal, 2);
Assert(d2Diagnostics.NeedsReview && d2Diagnostics.Segments.Count == 2,
    "D2-C always requires review and returns deterministic word-count segments");
Assert(d2Diagnostics.Comparison.MissingFromVocalCount == 0 &&
    d2Diagnostics.Comparison.ExtraInVocalCount == 1 &&
    d2Diagnostics.Segments.Sum(segment => segment.ExtraWordCount) == 1,
    "D2-C counts an inserted word exactly once across diagnostic segments");
Assert(d2Diagnostics.Segments[0].InitialStartOffsetMilliseconds.HasValue &&
    d2Diagnostics.Segments[1].SegmentDriftMilliseconds.HasValue,
    "D2-C reports observed start offsets and segment drift separately from acoustic confidence");
var d2Invalid = VocalAlignmentDiagnosticsService.Analyze(Array.Empty<WordCue>(), d2Vocal, 2);
Assert(d2Invalid.NeedsReview && d2Invalid.Segments.Count == 0 &&
    !d2Invalid.Comparison.IsComparable,
    "D2-C safely reports invalid input without fabricating segment metrics");


var recoveryPlan = AlignmentRecoveryWindowPlanner.Plan(
    d2Original, d2Diagnostics, "candidate-d2", "whisperx", 2.0,
    contextSeconds: 0.1, maximumWindowSeconds: 1.0);
Assert(recoveryPlan.IsComparable && recoveryPlan.NeedsReview && recoveryPlan.Windows.Count > 0 &&
    recoveryPlan.Windows.All(window => window.ShadowOnly && window.StartSeconds >= 0 &&
        window.EndSeconds <= 2.0 && window.EndSeconds - window.StartSeconds <= 1.0 &&
        window.RetryPlan.TargetEngineId == "whisperx"),
    "N9 cria janelas de retry locais, limitadas, identificadas e exclusivamente shadow");
var invalidRecoveryPlan = AlignmentRecoveryWindowPlanner.Plan(
    Array.Empty<WordCue>(), d2Invalid, "candidate-invalid", "whisperx", 2.0);
Assert(!invalidRecoveryPlan.IsComparable && invalidRecoveryPlan.Windows.Count == 0 &&
    invalidRecoveryPlan.NeedsReview,
    "N9 não cria janelas nem inventa timestamps quando a comparação é inválida");

var engineManifest = new TechnologyEngineManifest(
    "whisperx", "WhisperX", "3.1.0", "https://example.invalid/whisperx",
    "MIT", new string('a', 64), new[] { "windows-x64", "cpu" }, true, DateTimeOffset.UtcNow);
var engineManifestValidation = TechnologyEngineRegistry.Validate(engineManifest);
Assert(engineManifestValidation.IsValid,
    "V1 validates local engine manifest metadata without downloading payloads");
var invalidEngineManifest = engineManifest with { Sha256 = "not-a-hash", LicenseId = "" };
Assert(!TechnologyEngineRegistry.Validate(invalidEngineManifest).IsValid,
    "V1 rejects missing license and malformed SHA-256 metadata");
var candidateEngineManifest = engineManifest with
{
    Version = "3.2.0",
    Sha256 = new string('b', 64),
    SupportedRuntimes = new[] { "windows-x64", "cpu", "avx2" }
};
var upgradeAssessment = TechnologyEngineRegistry.Compare(engineManifest, candidateEngineManifest);
Assert(upgradeAssessment.IsSameEngine && upgradeAssessment.IsNewerVersion &&
    upgradeAssessment.HashChanged && upgradeAssessment.RuntimeCompatibilityChanged &&
    upgradeAssessment.RequiresHumanApproval &&
    upgradeAssessment.RollbackManifest == engineManifest,
    "V1 compares upgrade metadata and retains current manifest as rollback without promotion");
using var hashPayload = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("lyravoxen-engine-fixture"));
var expectedPayloadHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
    System.Text.Encoding.UTF8.GetBytes("lyravoxen-engine-fixture"))).ToLowerInvariant();
Assert(TechnologyEngineRegistry.VerifyPayloadHash(hashPayload, expectedPayloadHash),
    "V1 verifies payload SHA-256 independently of engine installation");

var resourceRequirements = new EngineResourceRequirements(
    1, "X64", new[] { "avx2" }, 4,
    8L * 1024 * 1024 * 1024, 16L * 1024 * 1024 * 1024,
    4L * 1024 * 1024 * 1024, null, null,
    2L * 1024 * 1024 * 1024, 3L * 1024 * 1024 * 1024,
    "https://example.invalid/engine/resource-spec", "fixture-revision-1", new string('a', 64));
var resourceManifest = engineManifest with { ResourceRequirements = resourceRequirements };
Assert(TechnologyEngineRegistry.Validate(resourceManifest).IsValid,
    "U3c validates versioned resource requirements with immutable evidence");
var resourceHardware = new HardwareCapabilityProfile(
    "Windows", "X64", "fixture CPU", 8, 2L * 1024 * 1024 * 1024,
    true, true, true, "Balanced")
{
    Sse = true,
    Sse2 = true,
    F16C = true,
    PhysicalMemoryQuerySupported = true,
    PhysicalMemoryTotalBytes = 16L * 1024 * 1024 * 1024,
    PhysicalMemoryAvailableBytes = 12L * 1024 * 1024 * 1024
};
var resourceStorage = new StorageCapabilitySnapshot(
    "C:\\", true, true, 20L * 1024 * 1024 * 1024, 256L * 1024 * 1024 * 1024, null);
var compatibleResources = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements, resourceHardware, resourceStorage);
Assert(compatibleResources.Status == EngineResourceCompatibilityStatus.Compatible &&
       compatibleResources.PassedChecks.Contains("cpu_feature:avx2") &&
       compatibleResources.PassedChecks.Contains("physical_memory_minimum_met") &&
       compatibleResources.PassedChecks.Contains("staging_space_minimum_met"),
    "U3c marks known, satisfied CPU/RAM/storage requirements as compatible");
var incompatibleCpu = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements, resourceHardware with { Avx2 = false }, resourceStorage);
Assert(incompatibleCpu.Status == EngineResourceCompatibilityStatus.Incompatible &&
       incompatibleCpu.FailedChecks.Contains("cpu_feature_missing:avx2"),
    "U3c rejects a known missing CPU instruction set");
var incompatibleStorage = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements, resourceHardware,
    resourceStorage with { AvailableFreeSpaceBytes = 1L * 1024 * 1024 * 1024 });
Assert(incompatibleStorage.Status == EngineResourceCompatibilityStatus.Incompatible &&
       incompatibleStorage.FailedChecks.Contains("staging_space_below_minimum"),
    "U3c rejects insufficient known staging space");
var unknownPhysicalMemory = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements,
    resourceHardware with { PhysicalMemoryQuerySupported = false, PhysicalMemoryTotalBytes = null, PhysicalMemoryAvailableBytes = null },
    resourceStorage);
Assert(unknownPhysicalMemory.Status == EngineResourceCompatibilityStatus.Unknown &&
       unknownPhysicalMemory.UnknownChecks.Contains("physical_memory_total_unknown"),
    "U3c preserves unavailable physical RAM telemetry as unknown");
var unknownGpu = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements with { MinimumGpuMemoryBytes = 8L * 1024 * 1024 * 1024, RequiredGpuBackend = "CUDA" },
    resourceHardware, resourceStorage);
Assert(unknownGpu.Status == EngineResourceCompatibilityStatus.Unknown &&
       unknownGpu.UnknownChecks.Contains("gpu_vram_provider_unavailable") &&
       unknownGpu.UnknownChecks.Contains("gpu_backend_provider_unavailable"),
    "U3c never invents GPU VRAM or backend capabilities");
var unknownManifest = EngineResourceCompatibilityEvaluator.Evaluate(
    new EngineResourceRequirements(1), resourceHardware, resourceStorage);
Assert(unknownManifest.Status == EngineResourceCompatibilityStatus.Unknown &&
       unknownManifest.UnknownChecks.Contains("resource_requirements_not_declared"),
    "U3c does not treat absent requirements as automatic compatibility");
var invalidResourceManifest = resourceManifest with
{
    ResourceRequirements = resourceRequirements with { MinimumPhysicalMemoryBytes = -1 }
};
Assert(!TechnologyEngineRegistry.Validate(invalidResourceManifest).IsValid,
    "U3c rejects negative resource requirements");
var missingResourceEvidence = resourceManifest with
{
    ResourceRequirements = resourceRequirements with { EvidenceSha256 = null }
};
Assert(!TechnologyEngineRegistry.Validate(missingResourceEvidence).IsValid,
    "U3c rejects declared resource requirements without evidence SHA-256");
var resourceUpgradeAssessment = TechnologyEngineRegistry.Compare(engineManifest, resourceManifest);
Assert(resourceUpgradeAssessment.RuntimeCompatibilityChanged &&
       resourceUpgradeAssessment.Differences.Contains("Engine resource requirements changed."),
    "U3c flags changed resource requirements for human upgrade review");

var architectureMismatch = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements with { Architecture = "ARM64" }, resourceHardware, resourceStorage);
Assert(architectureMismatch.Status == EngineResourceCompatibilityStatus.Incompatible &&
       architectureMismatch.FailedChecks.Contains("architecture_mismatch"),
    "U3d rejects a known architecture mismatch");
var insufficientProcessors = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements with { MinimumLogicalProcessors = 16 },
    resourceHardware with { LogicalProcessors = 8 }, resourceStorage);
Assert(insufficientProcessors.Status == EngineResourceCompatibilityStatus.Incompatible &&
       insufficientProcessors.FailedChecks.Contains("logical_processors_below_minimum"),
    "U3d rejects a known logical-processor shortfall");
var insufficientPhysicalRam = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements,
    resourceHardware with
    {
        PhysicalMemoryTotalBytes = 4L * 1024 * 1024 * 1024,
        PhysicalMemoryAvailableBytes = 2L * 1024 * 1024 * 1024
    },
    resourceStorage);
Assert(insufficientPhysicalRam.Status == EngineResourceCompatibilityStatus.Incompatible &&
       insufficientPhysicalRam.FailedChecks.Contains("physical_memory_below_minimum") &&
       insufficientPhysicalRam.FailedChecks.Contains("physical_memory_available_below_minimum"),
    "U3d rejects known total and available physical-RAM shortfalls");
var unavailableVolume = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements, resourceHardware, resourceStorage with { VolumeReady = false });
Assert(unavailableVolume.Status == EngineResourceCompatibilityStatus.Incompatible &&
       unavailableVolume.FailedChecks.Contains("staging_volume_unavailable"),
    "U3d rejects a staging volume that is not ready");
var unknownCpuFeature = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements with { RequiredCpuFeatures = new[] { "amx" } },
    resourceHardware, resourceStorage);
Assert(unknownCpuFeature.Status == EngineResourceCompatibilityStatus.Unknown &&
       unknownCpuFeature.UnknownChecks.Contains("cpu_feature_unknown:amx"),
    "U3d preserves an unrecognized CPU feature as unknown");
var unknownStorage = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements, resourceHardware, null);
Assert(unknownStorage.Status == EngineResourceCompatibilityStatus.Unknown &&
       unknownStorage.UnknownChecks.Contains("staging_storage_unknown"),
    "U3d preserves missing storage telemetry as unknown");
var advisoryOnly = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements with { RecommendedPhysicalMemoryBytes = 32L * 1024 * 1024 * 1024 },
    resourceHardware, resourceStorage);
Assert(advisoryOnly.Status == EngineResourceCompatibilityStatus.Compatible &&
       advisoryOnly.AdvisoryWarnings.Contains("physical_memory_below_recommended"),
    "U3d treats recommended RAM as an advisory, not a hard incompatibility");
var modelSizeOnly = EngineResourceCompatibilityEvaluator.Evaluate(
    resourceRequirements with
    {
        Architecture = null,
        RequiredCpuFeatures = Array.Empty<string>(),
        MinimumLogicalProcessors = null,
        MinimumPhysicalMemoryBytes = null,
        RecommendedPhysicalMemoryBytes = null,
        MinimumAvailablePhysicalMemoryBytes = null,
        MinimumGpuMemoryBytes = null,
        RequiredGpuBackend = null,
        MinimumStagingBytes = null
    },
    resourceHardware, resourceStorage);
Assert(modelSizeOnly.Status == EngineResourceCompatibilityStatus.Unknown &&
       modelSizeOnly.AdvisoryWarnings.Contains("model_size_declared_bytes:2147483648"),
    "U3d never infers RAM or staging requirements from model file size");

var benchmarkReference = new[]
{
    new WordCue { StartSeconds = 0.0, EndSeconds = 0.2, Text = "Graça" },
    new WordCue { StartSeconds = 0.3, EndSeconds = 0.5, Text = "e" },
    new WordCue { StartSeconds = 0.6, EndSeconds = 0.8, Text = "paz" }
};
var benchmarkAnnotations = new[]
{
    new BenchmarkHumanAnnotation("recording-01", "annotator-a", benchmarkReference, false),
    new BenchmarkHumanAnnotation("recording-01", "annotator-b", benchmarkReference, false),
    new BenchmarkHumanAnnotation("recording-01", "adjudicator", benchmarkReference, true)
};
var benchmarkRuns = new[]
{
    new BenchmarkEngineExecution("recording-01", "run-1", "whisperx", "3.1.0", 100, benchmarkReference),
    new BenchmarkEngineExecution("recording-01", "run-2", "whisperx", "3.1.0", 200, benchmarkReference)
};
var benchmarkResult = LyricSyncBenchmarkService.AnalyzeRecording("recording-01", benchmarkAnnotations, benchmarkRuns);
Assert(benchmarkResult.Eligible && benchmarkResult.ExecutionCount == 2 &&
    benchmarkResult.MedianLatencyMilliseconds == 150 &&
    benchmarkResult.MaximumLatencyMilliseconds == 200 &&
    benchmarkResult.LexicalPrecision == 1 && benchmarkResult.LexicalCoverage == 1 &&
    benchmarkResult.IndependentAnnotationPairCount == 1 &&
    benchmarkResult.InterAnnotatorLexicalAgreement == 1 &&
    benchmarkResult.MedianInterAnnotatorBoundaryDeltaMilliseconds == 0,
    "S1 calculates latency and lexical metrics only with independent annotations, adjudication and repeated runs");

Assert(benchmarkResult.WordErrorRate == 0 && benchmarkResult.CharacterErrorRate == 0 &&
       benchmarkResult.SubstitutionOccurrences == 0 &&
       benchmarkResult.P95ObservedBoundaryDeltaMilliseconds == 0 &&
       benchmarkResult.MaximumObservedBoundaryDeltaMilliseconds == 0,
    "N9.3a distinguishes measured zero lexical/temporal error from missing metrics");

var substitutedCues = new[]
{
    new WordCue { StartSeconds = 0.0, EndSeconds = 0.2, Text = "Grato" },
    benchmarkReference[1],
    benchmarkReference[2]
};
var substitutedRuns = benchmarkRuns.Select(run => run with { Cues = substitutedCues }).ToArray();
var substitutedBenchmark = LyricSyncBenchmarkService.AnalyzeRecording(
    "recording-01", benchmarkAnnotations, substitutedRuns);
Assert(substitutedBenchmark.Eligible &&
       substitutedBenchmark.WordErrorRate is > 0 &&
       substitutedBenchmark.CharacterErrorRate is > 0 &&
       substitutedBenchmark.SubstitutionOccurrences == 2,
    "N9.3a reports non-zero WER/CER and substitution counts for repeated substituted words");

var insertedCues = new[]
{
    benchmarkReference[0],
    benchmarkReference[1],
    new WordCue { StartSeconds = 0.52, EndSeconds = 0.57, Text = "sempre" },
    benchmarkReference[2]
};
var insertedRuns = benchmarkRuns.Select(run => run with { Cues = insertedCues }).ToArray();
var insertedBenchmark = LyricSyncBenchmarkService.AnalyzeRecording(
    "recording-01", benchmarkAnnotations, insertedRuns);
Assert(insertedBenchmark.Eligible &&
       insertedBenchmark.WordErrorRate is > 0 &&
       insertedBenchmark.CharacterErrorRate is > 0 &&
       insertedBenchmark.LexicalPrecision is < 1 &&
       insertedBenchmark.LexicalCoverage == 1,
    "N9.3a reports non-zero WER/CER and reduced precision for inserted words");

var deletedCues = new[] { benchmarkReference[0], benchmarkReference[2] };
var deletedRuns = benchmarkRuns.Select(run => run with { Cues = deletedCues }).ToArray();
var deletedBenchmark = LyricSyncBenchmarkService.AnalyzeRecording(
    "recording-01", benchmarkAnnotations, deletedRuns);
Assert(deletedBenchmark.Eligible &&
       deletedBenchmark.WordErrorRate is > 0 &&
       deletedBenchmark.CharacterErrorRate is > 0 &&
       deletedBenchmark.LexicalCoverage is < 1 &&
       deletedBenchmark.LexicalPrecision == 1,
    "N9.3a reports non-zero WER/CER and reduced coverage for omitted words");

var shiftedEngineCues = benchmarkReference.Select(cue => new WordCue
{
    StartSeconds = cue.StartSeconds + 0.125,
    EndSeconds = cue.EndSeconds + 0.125,
    Text = cue.Text
}).ToArray();
var shiftedEngineRuns = benchmarkRuns.Select(run => run with { Cues = shiftedEngineCues }).ToArray();
var shiftedEngineBenchmark = LyricSyncBenchmarkService.AnalyzeRecording(
    "recording-01", benchmarkAnnotations, shiftedEngineRuns);
Assert(shiftedEngineBenchmark.Eligible &&
       shiftedEngineBenchmark.P95ObservedBoundaryDeltaMilliseconds is { } engineP95 &&
       Math.Abs(engineP95 - 125) < 0.001 &&
       shiftedEngineBenchmark.MaximumObservedBoundaryDeltaMilliseconds is { } engineMaximum &&
       Math.Abs(engineMaximum - 125) < 0.001,
    "N9.3a measures non-zero P95 and maximum engine boundary deltas without changing reference cues");

var multiEngineRuns = benchmarkRuns.Concat(new[]
{
    new BenchmarkEngineExecution("recording-01","mvocal-run-1","mVocalToolkit","2.0.0",120,shiftedEngineCues),
    new BenchmarkEngineExecution("recording-01","mvocal-run-2","mVocalToolkit","2.0.0",220,shiftedEngineCues)
}).ToArray();
var engineSet = LyricSyncBenchmarkService.AnalyzeEngineSet(benchmarkAnnotations,multiEngineRuns);
var whisperSummary = engineSet.Single(item => item.EngineId == "whisperx");
var mvocalSummary = engineSet.Single(item => item.EngineId == "mVocalToolkit");
Assert(engineSet.Count == 2 && whisperSummary.EligibleRecordingCount == 1 &&
       mvocalSummary.EligibleRecordingCount == 1 &&
       whisperSummary.MedianLatencyMilliseconds == 150 &&
       mvocalSummary.MedianLatencyMilliseconds == 170 &&
       whisperSummary.MedianWordErrorRate == 0 && mvocalSummary.MedianWordErrorRate == 0 &&
       engineSet.All(item => item.ShadowOnly && item.RequiresHumanReview),
    "14B.1 compares engines independently using identical human adjudication and keeps results shadow-only");


var shiftedHumanCues = benchmarkReference.Select(cue => new WordCue
{
    StartSeconds = cue.StartSeconds + 0.05,
    EndSeconds = cue.EndSeconds + 0.05,
    Text = cue.Text
}).ToArray();
var benchmarkShiftedHumans = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    new[]
    {
        benchmarkAnnotations[0],
        benchmarkAnnotations[1] with { Cues = shiftedHumanCues },
        benchmarkAnnotations[2]
    }, benchmarkRuns);
Assert(benchmarkShiftedHumans.Eligible &&
       benchmarkShiftedHumans.IndependentAnnotationPairCount == 1 &&
       benchmarkShiftedHumans.MedianInterAnnotatorBoundaryDeltaMilliseconds is { } interMedian && Math.Abs(interMedian - 50) < 0.001 &&
       benchmarkShiftedHumans.P95InterAnnotatorBoundaryDeltaMilliseconds is { } interP95 && Math.Abs(interP95 - 50) < 0.001 &&
       benchmarkShiftedHumans.MaximumInterAnnotatorBoundaryDeltaMilliseconds is { } interMaximum && Math.Abs(interMaximum - 50) < 0.001,
    "N5 records pairwise human boundary disagreement without suppressing the benchmark");

var benchmarkThreeAnnotators = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    new[]
    {
        benchmarkAnnotations[0],
        benchmarkAnnotations[1],
        new BenchmarkHumanAnnotation("recording-01", "annotator-c", benchmarkReference, false),
        benchmarkAnnotations[2]
    }, benchmarkRuns);
Assert(benchmarkThreeAnnotators.Eligible && benchmarkThreeAnnotators.IndependentAnnotationPairCount == 3,
    "N5 compares every unordered pair when three independent annotators are available");

var unrelatedHumanCues = new[]
{
    new WordCue { StartSeconds = 0.0, EndSeconds = 0.2, Text = "outra" },
    new WordCue { StartSeconds = 0.3, EndSeconds = 0.5, Text = "melodia" }
};
var benchmarkUncomparableHumans = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    new[]
    {
        benchmarkAnnotations[0],
        benchmarkAnnotations[1] with { Cues = unrelatedHumanCues },
        benchmarkAnnotations[2]
    }, benchmarkRuns);
Assert(!benchmarkUncomparableHumans.Eligible &&
       benchmarkUncomparableHumans.Issues.Any(issue => issue.Contains("cannot be compared", StringComparison.OrdinalIgnoreCase)),
    "N5 rejects a corpus when an independent annotation cannot be compared with the adjudicated reference");

var benchmarkIneligible = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    new[] { benchmarkAnnotations[0] }, new[] { benchmarkRuns[0] });
Assert(!benchmarkIneligible.Eligible && !benchmarkIneligible.MedianLatencyMilliseconds.HasValue,
    "S1 refuses to publish benchmark metrics without human and repeated-run gates");

var benchmarkInvalidHuman = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    new[]
    {
        benchmarkAnnotations[0] with { Cues = Array.Empty<WordCue>() },
        benchmarkAnnotations[1],
        benchmarkAnnotations[2]
    }, benchmarkRuns);
Assert(!benchmarkInvalidHuman.Eligible && !benchmarkInvalidHuman.LexicalCoverage.HasValue &&
       benchmarkInvalidHuman.Issues.Any(issue => issue.Contains("valid word timeline", StringComparison.Ordinal)),
    "N2 rejects an empty independent human annotation before publishing benchmark metrics");

var benchmarkDuplicateAnnotator = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    new[]
    {
        benchmarkAnnotations[0],
        benchmarkAnnotations[1] with { AnnotatorId = "annotator-a" },
        benchmarkAnnotations[2]
    }, benchmarkRuns);
Assert(!benchmarkDuplicateAnnotator.Eligible &&
       benchmarkDuplicateAnnotator.Issues.Any(issue => issue.Contains("two independent", StringComparison.Ordinal)),
    "N2 requires two distinct human annotator identities");

var benchmarkSharedAdjudicator = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    new[]
    {
        benchmarkAnnotations[0],
        benchmarkAnnotations[1],
        benchmarkAnnotations[2] with { AnnotatorId = "annotator-a" }
    }, benchmarkRuns);
Assert(!benchmarkSharedAdjudicator.Eligible &&
       benchmarkSharedAdjudicator.Issues.Any(issue => issue.Contains("cannot be shared", StringComparison.Ordinal)),
    "N2 requires an adjudicator identity separate from the independent annotators");

var benchmarkCaseVariantDuplicateAnnotator = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    new[]
    {
        benchmarkAnnotations[0],
        benchmarkAnnotations[1] with { AnnotatorId = "ANNOTATOR-A" },
        benchmarkAnnotations[2]
    }, benchmarkRuns);
Assert(!benchmarkCaseVariantDuplicateAnnotator.Eligible &&
       benchmarkCaseVariantDuplicateAnnotator.Issues.Any(issue => issue.Contains("two independent", StringComparison.Ordinal)),
    "N2 treats case variants of one annotator identity as the same person");

var benchmarkCaseVariantSharedAdjudicator = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    new[]
    {
        benchmarkAnnotations[0],
        benchmarkAnnotations[1],
        benchmarkAnnotations[2] with { AnnotatorId = "ANNOTATOR-A" }
    }, benchmarkRuns);
Assert(!benchmarkCaseVariantSharedAdjudicator.Eligible &&
       benchmarkCaseVariantSharedAdjudicator.Issues.Any(issue => issue.Contains("cannot be shared", StringComparison.Ordinal)),
    "N2 rejects an adjudicator identity that differs from an annotator only by letter case");

var benchmarkDuplicateRuns = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    benchmarkAnnotations,
    new[]
    {
        benchmarkRuns[0],
        benchmarkRuns[1] with { RunId = "run-1" }
    });
Assert(!benchmarkDuplicateRuns.Eligible &&
       benchmarkDuplicateRuns.Issues.Any(issue => issue.Contains("RunIds must be unique", StringComparison.Ordinal)),
    "N2 rejects duplicated engine execution identities");

var benchmarkInvalidRun = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    benchmarkAnnotations,
    new[]
    {
        benchmarkRuns[0],
        benchmarkRuns[1] with { Cues = Array.Empty<WordCue>() }
    });
Assert(!benchmarkInvalidRun.Eligible && !benchmarkInvalidRun.MedianLatencyMilliseconds.HasValue,
    "N2 rejects invalid engine timelines without emitting partial metrics");
var benchmarkNullRun = LyricSyncBenchmarkService.AnalyzeRecording("recording-01",
    benchmarkAnnotations,
    new[] { benchmarkRuns[0], benchmarkRuns[1] with { Cues = null! } });
Assert(!benchmarkNullRun.Eligible &&
       benchmarkNullRun.Issues.Any(issue => issue.Contains("word timeline", StringComparison.Ordinal)),
    "N2 rejects a missing engine word timeline without throwing");


var shadowOriginal = new[]
{
    new WordCue { StartSeconds = 0.10, EndSeconds = 0.30, Text = "Graça" },
    new WordCue { StartSeconds = 0.40, EndSeconds = 0.55, Text = "e" },
    new WordCue { StartSeconds = 0.70, EndSeconds = 1.00, Text = "paz" }
};
var shadowSnapshot = shadowOriginal.Select(cue => (cue.StartSeconds, cue.EndSeconds, cue.Text, cue.Confidence, cue.AlignmentScore)).ToArray();
var shadowAgreement = LyricEngineShadowRouter.Evaluate("whisperx", "baseline-1", shadowOriginal,
    new[]
    {
        new LyricEngineCandidateResult("candidate-a", "1.2.0", new[]
        {
            new WordCue { StartSeconds = 0.11, EndSeconds = 0.31, Text = "Graca" },
            new WordCue { StartSeconds = 0.41, EndSeconds = 0.56, Text = "e" },
            new WordCue { StartSeconds = 0.71, EndSeconds = 1.01, Text = "paz" }
        })
    });
Assert(shadowAgreement.NeedsReview && shadowAgreement.Observations.Count == 1 && shadowAgreement.Observations[0].IsUsable,
    "E1 shadow router requires review even when engines agree");
Assert(shadowAgreement.EffectiveCues.Select(cue => (cue.StartSeconds, cue.EndSeconds, cue.Text, cue.Confidence, cue.AlignmentScore))
    .SequenceEqual(shadowSnapshot), "E1 shadow router preserves original timeline as effective result");
shadowAgreement.EffectiveCues[0].Text = "mutated";
Assert(shadowOriginal[0].Text == "Graça", "E1 shadow router returns a detached copy of original cues");

var shadowDivergence = LyricEngineShadowRouter.Evaluate("whisperx", "baseline-1", shadowOriginal,
    new[]
    {
        new LyricEngineCandidateResult("candidate-b", "2.0.0", new[]
        {
            new WordCue { StartSeconds = 0.10, EndSeconds = 0.30, Text = "Graça" },
            new WordCue { StartSeconds = 0.40, EndSeconds = 0.55, Text = "não" },
            new WordCue { StartSeconds = 0.70, EndSeconds = 1.00, Text = "paz" }
        })
    });
Assert(shadowDivergence.NeedsReview && shadowDivergence.Observations.Single().HasLexicalDivergence,
    "E1 shadow router reports lexical divergence without promoting candidate");

var shadowFailures = LyricEngineShadowRouter.Evaluate("whisperx", "baseline-1", shadowOriginal,
    new[]
    {
        new LyricEngineCandidateResult("failed", "0.1", Array.Empty<WordCue>(), "runtime unavailable"),
        new LyricEngineCandidateResult("timeout", "0.1", Array.Empty<WordCue>(), TimedOut: true)
    });
Assert(shadowFailures.NeedsReview && shadowFailures.Observations.Count == 2 &&
    shadowFailures.Observations.All(item => !item.IsUsable),
    "E1 shadow router retains independent engine failure and timeout diagnostics");

var shadowEmpty = LyricEngineShadowRouter.Evaluate("whisperx", "baseline-1", shadowOriginal,
    Array.Empty<LyricEngineCandidateResult>());
Assert(shadowEmpty.NeedsReview && shadowEmpty.Observations.Count == 0,
    "E1 shadow router safely handles no alternate engines");

var pairedAudioHash = new string('a', 64);
var pairedLyricsHash = new string('b', 64);
var pairedOriginal = new LyricEngineShadowEvidence(
    "mVocalToolkit", "1.0.0", pairedAudioHash, pairedLyricsHash, shadowOriginal);
var pairedCandidateCues = shadowOriginal.Select(cue => new WordCue
{
    StartSeconds = cue.StartSeconds + 0.02,
    EndSeconds = cue.EndSeconds + 0.02,
    Text = cue.Text,
    SectionId = cue.SectionId,
    OccurrenceId = cue.OccurrenceId,
    Layer = cue.Layer
}).ToArray();
var pairedCandidate = new LyricEngineShadowEvidence(
    "turbo-lyrics", "0.1.0", pairedAudioHash, pairedLyricsHash, pairedCandidateCues);
var pairedComparison = LyricEngineShadowComparisonService.Compare(pairedOriginal, pairedCandidate);
Assert(pairedComparison.IsComparable && pairedComparison.NeedsReview && !pairedComparison.CanPromote &&
       pairedComparison.ShadowReport is { NeedsReview: true } &&
       pairedComparison.TimingComparison is { IsComparable: true },
    "N3 compares two engines only for identical audio/lyrics and never promotes a candidate");

var pairedWrongAudio = LyricEngineShadowComparisonService.Compare(
    pairedOriginal, pairedCandidate with { AudioSha256 = new string('c', 64) });
Assert(!pairedWrongAudio.IsComparable && pairedWrongAudio.NeedsReview && !pairedWrongAudio.CanPromote &&
       pairedWrongAudio.Issues.Any(issue => issue.Contains("Audio fingerprints differ", StringComparison.Ordinal)),
    "N3 blocks paired comparison when audio fingerprints differ");

var pairedWrongLyrics = LyricEngineShadowComparisonService.Compare(
    pairedOriginal, pairedCandidate with { LyricsSha256 = new string('d', 64) });
Assert(!pairedWrongLyrics.IsComparable &&
       pairedWrongLyrics.Issues.Any(issue => issue.Contains("Lyric fingerprints differ", StringComparison.Ordinal)),
    "N3 blocks paired comparison when lyric revisions differ");

var pairedMalformedHash = LyricEngineShadowComparisonService.Compare(
    pairedOriginal, pairedCandidate with { AudioSha256 = "not-a-hash" });
Assert(!pairedMalformedHash.IsComparable &&
       pairedMalformedHash.Issues.Any(issue => issue.Contains("valid SHA-256", StringComparison.Ordinal)),
    "N3 blocks malformed audio fingerprints");


var occurrencesRepeated = LyricOccurrenceIndexer.Index("Santo, santo!\n\nSanto\n\nSanto");
Assert(occurrencesRepeated.Count == 4 &&
    occurrencesRepeated.Select(item => item.OccurrenceNumber).SequenceEqual(new[] { 1, 2, 3, 4 }) &&
    occurrencesRepeated.Select(item => item.WordIndex).SequenceEqual(new[] { 0, 1, 2, 3 }),
    "D2-A assigns ordered occurrence identities across lines and stanzas");
Assert(occurrencesRepeated.Select(item => item.Text).SequenceEqual(new[] { "Santo", "santo", "Santo", "Santo" }) &&
    occurrencesRepeated[2].CharacterStart > occurrencesRepeated[1].CharacterStart,
    "D2-A preserves original spelling and exact character offsets for repeated words");

var occurrencesAccent = LyricOccurrenceIndexer.Index("Graça graca GRAÇA");
Assert(occurrencesAccent.Select(item => item.NormalizedText).Distinct().Count() == 1 &&
    occurrencesAccent.Select(item => item.OccurrenceNumber).SequenceEqual(new[] { 1, 2, 3 }) &&
    occurrencesAccent.Select(item => item.Text).SequenceEqual(new[] { "Graça", "graca", "GRAÇA" }),
    "D2-A normalizes PT-BR accents/case for matching while preserving original lyric spelling");

var occurrencePositions = LyricOccurrenceIndexer.Index("Santo, santo!\n\nSanto\nSanto");
Assert(occurrencePositions.Count == 4 &&
    occurrencePositions.Select(item => item.OccurrenceNumber).SequenceEqual(new[] { 1, 2, 3, 4 }),
    "D2-B preserves sequential identity for repeated words across stanzas");
Assert(occurrencePositions[0].LineIndex == 0 &&
    occurrencePositions[1].LineIndex == 0 &&
    occurrencePositions[2].LineIndex == 2 &&
    occurrencePositions[3].LineIndex == 3 &&
    occurrencePositions[2].StanzaIndex == 1,
    "D2-B records line and stanza positions for repeated refrain occurrences");
const string repeatedLyricFixture = "Santo, santo!\n\nSanto\nSanto";
Assert(occurrencePositions.Select(item => item.Text).SequenceEqual(new[] { "Santo", "santo", "Santo", "Santo" }),
    "D2-B preserves the exact original token spelling");
Assert(occurrencePositions.All(item => item.CharacterLength == item.Text.Length),
    "D2-B preserves the original token character lengths");
Assert(occurrencePositions.All(item => item.CharacterStart >= 0 &&
    item.CharacterStart + item.CharacterLength <= repeatedLyricFixture.Length &&
    repeatedLyricFixture.Substring(item.CharacterStart, item.CharacterLength) == item.Text),
    "D2-B character offsets point to the exact original source spans");

var crlfOccurrences = LyricOccurrenceIndexer.Index("Santo\r\n\r\nSanto");
Assert(crlfOccurrences.Count == 2 && crlfOccurrences[1].LineIndex == 2,
    "D2-B handles CRLF line boundaries without losing occurrence order");

const string sectionedLyrics = "[Verso 1]\r\nSanto, santo!\r\n\r\n[Refrão]\r\nSanto, santo!\r\n\r\n[Refrão]\r\nSanto";
var sectionedOccurrences = LyricOccurrenceIndexer.Index(sectionedLyrics);
Assert(sectionedOccurrences.Count == 5 &&
    sectionedOccurrences.Select(item => item.SectionIndex).SequenceEqual(new[] { 1, 1, 2, 2, 3 }) &&
    sectionedOccurrences.Select(item => item.SectionLabel).SequenceEqual(new[] { "Verso 1", "Verso 1", "Refrão", "Refrão", "Refrão" }),
    "SYNC-S1 excludes section labels from sung tokens and identifies repeated chorus occurrences");
Assert(sectionedOccurrences.Select(item => item.OccurrenceNumber).SequenceEqual(new[] { 1, 2, 3, 4, 5 }) &&
    sectionedOccurrences.All(item => sectionedLyrics.Substring(item.CharacterStart, item.CharacterLength) == item.Text),
    "SYNC-S1 preserves global repeated-word identity and exact source offsets across sections");

var accentAlignment = WordCueAligner.AlignLine("Graça e paz", new[]
{
    new WordCue { StartSeconds = 0.10, EndSeconds = 0.32, Text = "Graca" },
    new WordCue { StartSeconds = 0.40, EndSeconds = 0.48, Text = "e" },
    new WordCue { StartSeconds = 0.55, EndSeconds = 0.82, Text = "paz" }
});
Assert(accentAlignment.MatchedWordCount == 3 && accentAlignment.Cues[0].Text == "Graça",
    "alinhador lexical PT-BR normaliza acentos sem alterar a letra de referência");
Assert(Math.Abs(accentAlignment.Cues[0].StartSeconds - 0.10) < 0.0001 &&
       Math.Abs(accentAlignment.Cues[2].EndSeconds - 0.82) < 0.0001,
    "alinhador preserva timestamps originais dos tokens reconhecidos");

var missingWordAlignment = WordCueAligner.AlignLine("Graça e paz", new[]
{
    new WordCue { StartSeconds = 0.10, EndSeconds = 0.32, Text = "Graça" },
    new WordCue { StartSeconds = 0.55, EndSeconds = 0.82, Text = "paz" }
});
Assert(missingWordAlignment.ExpectedWordCount == 3 && missingWordAlignment.MatchedWordCount == 2,
    "alinhador registra omissão sem fabricar timestamp para palavra ausente");

var fuzzyAlignment = WordCueAligner.AlignLine("maravilhoso", new[]
{
    new WordCue { StartSeconds = 1.0, EndSeconds = 1.6, Text = "maravilhso" }
});
Assert(fuzzyAlignment.MatchedWordCount == 1 && fuzzyAlignment.LexicalSimilarity >= 0.82,
    "alinhador aceita erro ortográfico longo somente acima do limiar fuzzy");

var shortFuzzyAlignment = WordCueAligner.AlignLine("de", new[]
{
    new WordCue { StartSeconds = 2.0, EndSeconds = 2.1, Text = "da" }
});
Assert(shortFuzzyAlignment.MatchedWordCount == 0,
    "alinhador não aplica correspondência fuzzy em palavras curtas");

var invalidCueAlignment = WordCueAligner.AlignLine("Graça", new[]
{
    new WordCue { StartSeconds = double.NaN, EndSeconds = 0.4, Text = "Graça" }
});
Assert(invalidCueAlignment.MatchedWordCount == 0,
    "alinhador ignora tokens com timestamps inválidos");

var punctuationAlignment = WordCueAligner.AlignLine("Graça, e paz!", new[]
{
    new WordCue { StartSeconds = 0.10, EndSeconds = 0.32, Text = "Graça" },
    new WordCue { StartSeconds = 0.40, EndSeconds = 0.48, Text = "e" },
    new WordCue { StartSeconds = 0.55, EndSeconds = 0.82, Text = "paz" }
});
Assert(punctuationAlignment.MatchedWordCount == 3,
    "alinhador ignora pontuação sem perder palavras da letra");

var emptyLyricsAlignment = WordCueAligner.AlignLine("   ", new[]
{
    new WordCue { StartSeconds = 0.10, EndSeconds = 0.32, Text = "Graça" }
});
Assert(emptyLyricsAlignment.MatchedWordCount == 0 && emptyLyricsAlignment.ExpectedWordCount == 0,
    "alinhador não cria cues para referência vazia");

var outOfOrderAlignment = WordCueAligner.AlignLine("Graça e paz", new[]
{
    new WordCue { StartSeconds = 0.55, EndSeconds = 0.82, Text = "paz" },
    new WordCue { StartSeconds = 0.10, EndSeconds = 0.32, Text = "Graça" },
    new WordCue { StartSeconds = 0.40, EndSeconds = 0.48, Text = "e" }
});
Assert(outOfOrderAlignment.MatchedWordCount == 3 &&
       outOfOrderAlignment.Cues.Select(cue => cue.Text).SequenceEqual(new[] { "Graça", "e", "paz" }),
    "alinhador ordena tokens por tempo antes de associar a letra de referência");

var lyricOccurrences = LyricOccurrenceIndexer.Index("Santo, Santo! Graça e graça.");
Assert(lyricOccurrences.Count == 5 &&
       lyricOccurrences.Select(item => item.WordIndex).SequenceEqual(new[] { 0, 1, 2, 3, 4 }),
    "D2 assigns stable sequential identities to every lyric word occurrence");
Assert(lyricOccurrences[0].OccurrenceNumber == 1 &&
       lyricOccurrences[1].OccurrenceNumber == 2 &&
       lyricOccurrences[2].OccurrenceNumber == 1 &&
       lyricOccurrences[4].OccurrenceNumber == 2 &&
       lyricOccurrences[2].NormalizedText == lyricOccurrences[4].NormalizedText,
    "D2 distinguishes repeated occurrences while normalizing PT-BR accents");
Assert("Santo, Santo! Graça e graça.".Substring(
           lyricOccurrences[2].CharacterStart, lyricOccurrences[2].CharacterLength) == "Graça" &&
       "Santo, Santo! Graça e graça.".Substring(
           lyricOccurrences[4].CharacterStart, lyricOccurrences[4].CharacterLength) == "graça",
    "D2 preserves exact source character spans and original lyric spelling");
Assert(LyricOccurrenceIndexer.Index("   ").Count == 0 &&
       LyricOccurrenceIndexer.Index(null).Count == 0,
    "D2 handles empty lyric references without creating phantom occurrences");


var phoneticUnknown = PhoneticEvidenceContract.Unknown("ptbr-recording-1", "lyrics-rev-1");
Assert(PhoneticEvidenceContract.Validate(phoneticUnknown, lyricOccurrences).IsValid,
    "D2-D allows explicit unknown phonetic evidence without inventing confidence");
var invalidPhonetic = phoneticUnknown with { LanguageTag = "pt", NeedsReview = false };
Assert(!PhoneticEvidenceContract.Validate(invalidPhonetic, lyricOccurrences).IsValid,
    "D2-D rejects non-PT-BR tag and evidence without mandatory human review");
var fullPhonetic = new PhoneticEvidenceDocument(
    PhoneticEvidenceContract.CurrentSchemaVersion, "ptbr-recording-1", "pt-BR", "lyrics-rev-1",
    PhoneticEvidenceStatus.Available,
    lyricOccurrences.Select(item => new WordPhoneticEvidence(
        item.WordIndex, item.OccurrenceNumber, item.Text, null,
        new[] { new PhonemeEvidence("a", null, null, null) },
        PhoneticEvidenceOrigin.HumanVerified, "human", "annotation-1")).ToArray(), true);
Assert(PhoneticEvidenceContract.Validate(fullPhonetic, lyricOccurrences).IsValid,
    "D2-D accepts occurrence-matched human phoneme evidence with unknown timings/confidence");
var alteredPhonetic = fullPhonetic with
{
    Words = fullPhonetic.Words.Select((word, index) => index == 0 ? word with { SourceText = "alterado" } : word).ToArray()
};
Assert(!PhoneticEvidenceContract.Validate(alteredPhonetic, lyricOccurrences).IsValid,
    "D2-D refuses phoneme evidence attached to a different source lyric occurrence");

var contractsRoot = Path.Combine(Path.GetTempPath(), "lyravoxen-contract-tests-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(contractsRoot);
var registryPath = Path.Combine(contractsRoot, "engine-registry", "registry.json");
var persistentRegistry = new PersistentTechnologyEngineRegistry(registryPath);
var engineV1 = new TechnologyEngineManifest("fixture-engine", "Fixture", "1.0.0",
    "https://example.invalid/engine", "MIT", new string('a', 64), new[] { "win-x64" }, true, DateTimeOffset.UtcNow);
var registryAfterV1 = await persistentRegistry.RegisterAsync(engineV1);
var engineV2 = engineV1 with { Version = "2.0.0", Sha256 = new string('b', 64), RecordedAtUtc = DateTimeOffset.UtcNow };
await persistentRegistry.RegisterAsync(engineV2);
var registryAfterReopen = await new PersistentTechnologyEngineRegistry(registryPath).ReadAsync();
Assert(registryAfterReopen.Revision == 2 && registryAfterReopen.History.Count == 1 &&
       registryAfterReopen.Engines.Single().Version == "2.0.0",
    "V1-B persists versioned engine manifests and append-only prior-version history");
var rolledBackRegistry = await persistentRegistry.RollbackManifestAsync("fixture-engine");
Assert(rolledBackRegistry.Engines.Single().Version == "1.0.0" &&
       rolledBackRegistry.History.Any(item => item.Version == "2.0.0"),
    "V1-B restores previous manifest and retains displaced version for another rollback");

var corpusRoot = Path.Combine(contractsRoot, "benchmark-corpus");
Directory.CreateDirectory(corpusRoot);
var corpusAudioBytes1 = MakeWav();
var corpusAudioBytes2 = MakeWav();
var corpusAudioBytes3 = MakeWav();
corpusAudioBytes2[^1] = 5;
corpusAudioBytes3[^1] = 6;
await File.WriteAllBytesAsync(Path.Combine(corpusRoot, "recording-1.wav"), corpusAudioBytes1);
await File.WriteAllBytesAsync(Path.Combine(corpusRoot, "recording-2.wav"), corpusAudioBytes2);
await File.WriteAllBytesAsync(Path.Combine(corpusRoot, "recording-3.wav"), corpusAudioBytes3);
var lyricsBytes1 = System.Text.Encoding.UTF8.GetBytes("letra de teste um");
var lyricsBytes2 = System.Text.Encoding.UTF8.GetBytes("letra de teste dois");
var lyricsBytes3 = System.Text.Encoding.UTF8.GetBytes("letra de teste três");
await File.WriteAllBytesAsync(Path.Combine(corpusRoot, "lyrics-1.txt"), lyricsBytes1);
await File.WriteAllBytesAsync(Path.Combine(corpusRoot, "lyrics-2.txt"), lyricsBytes2);
await File.WriteAllBytesAsync(Path.Combine(corpusRoot, "lyrics-3.txt"), lyricsBytes3);
static string AudioHash(byte[] bytes) =>
    Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
var corpusHash1 = AudioHash(corpusAudioBytes1);
var corpusHash2 = AudioHash(corpusAudioBytes2);
var corpusHash3 = AudioHash(corpusAudioBytes3);
var lyricsHash1 = AudioHash(lyricsBytes1);
var lyricsHash2 = AudioHash(lyricsBytes2);
var lyricsHash3 = AudioHash(lyricsBytes3);
var corpusManifest = new BenchmarkCorpusManifest(2, "pt-BR", "authorized-owner", DateTimeOffset.UtcNow,
    new[] { new BenchmarkCorpusRecording("recording-1", "recording-1.wav", corpusHash1,
        "lyrics-rev-1", "consent-ref", "rights-ref", "lyrics-1.txt", lyricsHash1),
        new BenchmarkCorpusRecording("recording-2", "recording-2.wav", corpusHash2,
        "lyrics-rev-2", "consent-ref", "rights-ref", "lyrics-2.txt", lyricsHash2),
        new BenchmarkCorpusRecording("recording-3", "recording-3.wav", corpusHash3,
        "lyrics-rev-3", "consent-ref", "rights-ref", "lyrics-3.txt", lyricsHash3) });
Assert(BenchmarkCorpusManifestValidator.Validate(corpusManifest, corpusRoot).IsValid,
    "J22 accepts three distinct PT-BR audio files with exact UTF-8 lyric file hashes");

var invalidCorpus = corpusManifest with { Recordings = corpusManifest.Recordings.Take(2).ToArray() };
Assert(!BenchmarkCorpusManifestValidator.Validate(invalidCorpus, corpusRoot).IsValid,
    "S1-B refuses incomplete benchmark corpora");

var duplicateAudioPath = Path.Combine(corpusRoot, "recording-duplicate.wav");
await File.WriteAllBytesAsync(duplicateAudioPath, corpusAudioBytes1);
var duplicateHashCorpus = corpusManifest with
{
    Recordings = new[]
    {
        corpusManifest.Recordings[0],
        corpusManifest.Recordings[1] with { RelativeAudioPath = "recording-duplicate.wav", AudioSha256 = corpusHash1 },
        corpusManifest.Recordings[2]
    }
};
Assert(!BenchmarkCorpusManifestValidator.Validate(duplicateHashCorpus, corpusRoot).IsValid,
    "J21 rejects byte-identical recordings even when stored under different paths");

var duplicatePathCorpus = corpusManifest with
{
    Recordings = new[]
    {
        corpusManifest.Recordings[0],
        corpusManifest.Recordings[1] with { RelativeAudioPath = "recording-1.wav" },
        corpusManifest.Recordings[2]
    }
};
Assert(!BenchmarkCorpusManifestValidator.Validate(duplicatePathCorpus, corpusRoot).IsValid,
    "J21 rejects repeated recording paths");

var traversalCorpus = corpusManifest with
{
    Recordings = new[]
    {
        corpusManifest.Recordings[0] with { RelativeAudioPath = "../outside.wav" },
        corpusManifest.Recordings[1],
        corpusManifest.Recordings[2]
    }
};
Assert(!BenchmarkCorpusManifestValidator.Validate(traversalCorpus, corpusRoot).IsValid,
    "J21 rejects corpus path traversal");

var alteredHashCorpus = corpusManifest with
{
    Recordings = new[]
    {
        corpusManifest.Recordings[0] with { AudioSha256 = new string('0', 64) },
        corpusManifest.Recordings[1],
        corpusManifest.Recordings[2]
    }
};
Assert(!BenchmarkCorpusManifestValidator.Validate(alteredHashCorpus, corpusRoot).IsValid,
    "J21 rejects a recording whose actual SHA-256 differs from the manifest");

var alteredLyricsHashCorpus = corpusManifest with
{
    Recordings = new[]
    {
        corpusManifest.Recordings[0] with { LyricsSha256 = new string('0', 64) },
        corpusManifest.Recordings[1],
        corpusManifest.Recordings[2]
    }
};
Assert(!BenchmarkCorpusManifestValidator.Validate(alteredLyricsHashCorpus, corpusRoot).IsValid,
    "J22 rejects a lyric file whose actual SHA-256 differs from the manifest");

var traversalLyricsCorpus = corpusManifest with
{
    Recordings = new[]
    {
        corpusManifest.Recordings[0] with { RelativeLyricsPath = "../outside.txt" },
        corpusManifest.Recordings[1],
        corpusManifest.Recordings[2]
    }
};
Assert(!BenchmarkCorpusManifestValidator.Validate(traversalLyricsCorpus, corpusRoot).IsValid,
    "J22 rejects lyric path traversal");

var nullRecordingsCorpus = corpusManifest with { Recordings = null! };
Assert(!BenchmarkCorpusManifestValidator.Validate(nullRecordingsCorpus, corpusRoot).IsValid,
    "J21 rejects a null recording collection without throwing");

var outsideCorpusRoot = Path.Combine(contractsRoot, "benchmark-corpus-outside");
Directory.CreateDirectory(outsideCorpusRoot);
var outsideAudio = Path.Combine(outsideCorpusRoot, "outside.wav");
await File.WriteAllBytesAsync(outsideAudio, corpusAudioBytes1);
var linkedDirectory = Path.Combine(corpusRoot, "linked-outside");
var linkCreated = false;
try
{
    Directory.CreateSymbolicLink(linkedDirectory, outsideCorpusRoot);
    linkCreated = true;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or PlatformNotSupportedException)
{
    Console.WriteLine("J21 symlink test skipped: " + ex.GetType().Name);
}
if (linkCreated)
{
    var linkedCorpus = corpusManifest with
    {
        Recordings = new[]
        {
            corpusManifest.Recordings[0] with { RelativeAudioPath = "linked-outside/outside.wav" },
            corpusManifest.Recordings[1],
            corpusManifest.Recordings[2]
        }
    };
    Assert(!BenchmarkCorpusManifestValidator.Validate(linkedCorpus, corpusRoot).IsValid,
        "J21 rejects intermediate directory symlinks that point outside the corpus");
    var linkedRoot = Path.Combine(contractsRoot, "benchmark-corpus-root-link");
    Directory.CreateSymbolicLink(linkedRoot, corpusRoot);
    Assert(!BenchmarkCorpusManifestValidator.Validate(corpusManifest, linkedRoot).IsValid,
        "J21 rejects a symlink used as the corpus root");
}

var executorPath = Environment.ProcessPath ?? throw new InvalidOperationException("Test executable path missing.");
var executorStart = new ProcessStartInfo
{
    FileName = executorPath,
    UseShellExecute = false,
    RedirectStandardOutput = true,
    RedirectStandardError = true,
    CreateNoWindow = true
};
if (string.Equals(Path.GetFileNameWithoutExtension(executorPath), "dotnet", StringComparison.OrdinalIgnoreCase))
    executorStart.ArgumentList.Add(Environment.GetCommandLineArgs()[0]);
executorStart.ArgumentList.Add("--offline-test-engine-echo");
var executorResult = await EngineExecutorContract.ExecuteAsync(new EngineExecutionRequest(
    "fixture-engine", "1.0.0", executorPath, executorStart.ArgumentList.ToArray(),
    Environment.CurrentDirectory, new Dictionary<string, string>(), TimeSpan.FromSeconds(10)));
Assert(executorResult.Succeeded && executorResult.StandardOutput.Contains("executor-ok", StringComparison.Ordinal),
    "E1-B launches a local worker without a shell and captures bounded output");


try { Directory.Delete(contractsRoot, recursive: true); } catch (IOException) { }

var exactOverlapBoundary = new[]
{
    new WordCue { StartSeconds = 0.10, EndSeconds = 0.40, Text = "Graça" },
    new WordCue { StartSeconds = 0.32, EndSeconds = 0.60, Text = "e" }
};
Assert(WordCueTimelineValidator.IsValid(exactOverlapBoundary),
    "validador aceita sobreposição exatamente no limite tolerado de 80 ms");

var excessiveOverlap = new[]
{
    new WordCue { StartSeconds = 0.10, EndSeconds = 0.40, Text = "Graça" },
    new WordCue { StartSeconds = 0.319, EndSeconds = 0.60, Text = "e" }
};
Assert(!WordCueTimelineValidator.IsValid(excessiveOverlap),
    "validador rejeita sobreposição acima de 80 ms");

var zeroDurationCue = new[]
{
    new WordCue { StartSeconds = 0.40, EndSeconds = 0.40, Text = "paz" }
};
Assert(!WordCueTimelineValidator.IsValid(zeroDurationCue),
    "validador rejeita cue com duração zero");

var negativeStartCue = new[]
{
    new WordCue { StartSeconds = -0.01, EndSeconds = 0.20, Text = "paz" }
};
Assert(!WordCueTimelineValidator.IsValid(negativeStartCue),
    "validador rejeita cue iniciada antes de zero");

Assert(!WordCueTimelineValidator.IsValid(exactOverlapBoundary, double.NaN) &&
       !WordCueTimelineValidator.IsValid(exactOverlapBoundary, double.PositiveInfinity) &&
       !WordCueTimelineValidator.IsValid(exactOverlapBoundary, 0.5001),
    "validador rejeita parâmetros de sobreposição não finitos ou acima do teto seguro");


static bool RejectWhisperX(string json)
{
    try
    {
        WhisperXForcedAlignmentClient.ParseWorkerOutput(json, "Graça e paz");
        return false;
    }
    catch (Exception ex) when (ex is System.Text.Json.JsonException or InvalidDataException or
        InvalidOperationException or FormatException or ArgumentException)
    {
        return true;
    }
}

var validWhisperXJson = """
{
  "protocol_version": 1,
  "status": "ok",
  "engine": "whisperx",
  "language_code": "pt",
  "alignment_model": "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
  "duration_seconds": 3.0,
  "resources": { "cpu_percent": 24.5, "ram_mb": 512.0, "elapsed_seconds": 1.25 },
  "words": [
    { "start": 0.10, "end": 0.42, "word": "Graça", "score": 0.91 },
    { "start": 0.48, "end": 0.72, "word": "e", "score": 0.88 },
    { "start": 0.80, "end": 1.10, "word": "paz", "score": 0.93 }
  ]
}
""";
var validWhisperX = WhisperXForcedAlignmentClient.ParseWorkerOutput(validWhisperXJson, "Graça e paz");
Assert(validWhisperX.Words.Count == 3 && Math.Abs(validWhisperX.LexicalCoverage - 1d) < 0.0001 &&
       validWhisperX.AlignmentModel == "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
    "parser WhisperX aceita contrato v1 válido e preserva modelo/timeline");
Assert(validWhisperX.Resources is { CpuPercent: 24.5, RamMb: 512.0 },
    "parser WhisperX preserva telemetria válida sem convertê-la em confiança acústica");

Assert(RejectWhisperX(validWhisperXJson.Replace("\"protocol_version\": 1", "\"protocol_version\": 2")),
    "parser WhisperX rejeita versão de protocolo incompatível");
Assert(RejectWhisperX(validWhisperXJson.Replace("\"status\": \"ok\"", "\"status\": \"error\"")),
    "parser WhisperX rejeita status de worker diferente de ok");
Assert(RejectWhisperX(validWhisperXJson.Replace("\"language_code\": \"pt\"", "\"language_code\": \"en\"")),
    "parser WhisperX rejeita idioma fora do contrato pt-BR");
Assert(RejectWhisperX(validWhisperXJson.Replace("jonatasgrosman/wav2vec2-large-xlsr-53-portuguese", "unapproved/model")),
    "parser WhisperX rejeita modelo de alinhamento não aprovado");
Assert(RejectWhisperX(validWhisperXJson.Replace("\"duration_seconds\": 3.0", "\"duration_seconds\": 0")),
    "parser WhisperX rejeita duração não positiva");
Assert(RejectWhisperX(validWhisperXJson.Replace("\"cpu_percent\": 24.5", "\"cpu_percent\": -1")),
    "parser WhisperX rejeita telemetria negativa em vez de inventar zero");
Assert(RejectWhisperX(validWhisperXJson.Replace("\"words\": [", "\"unexpected_words\": [")),
    "parser WhisperX rejeita resposta sem lista de palavras");
Assert(RejectWhisperX(validWhisperXJson.Replace("\"start\": 0.48", "\"start\": 0.30")),
    "parser WhisperX rejeita sobreposição temporal acima do limite");
Assert(RejectWhisperX("{ malformed json }"),
    "parser WhisperX rejeita JSON sintaticamente inválido");

var invalidScoreJson = validWhisperXJson.Replace("\"score\": 0.91", "\"score\": 1.5");
var invalidScoreResult = WhisperXForcedAlignmentClient.ParseWorkerOutput(invalidScoreJson, "Graça e paz");
Assert(invalidScoreResult.Words[0].AlignmentScore is null,
    "parser WhisperX descarta score bruto fora de 0..1 sem tratá-lo como confiança");

var attestationRoot = Path.Combine(Path.GetTempPath(), "lyravoxen-whisperx-attestation-" + Guid.NewGuid().ToString("N"));
var attestationModelDirectory = Path.Combine(attestationRoot, "model");
var attestationWorkerPath = Path.Combine(attestationRoot, "align.py");
var attestationManifestPath = Path.Combine(attestationRoot, "manifest.json");
Directory.CreateDirectory(attestationModelDirectory);
try
{
    var modelConfigPath = Path.Combine(attestationModelDirectory, "config.json");
    var modelWeightsPath = Path.Combine(attestationModelDirectory, "weights.bin");
    var modelVocabPath = Path.Combine(attestationModelDirectory, "Vocab.json");
    File.WriteAllText(modelConfigPath, "{\"model\":\"pt\"}");
    File.WriteAllBytes(modelWeightsPath, Encoding.UTF8.GetBytes("authorized-model-fixture"));
    File.WriteAllText(modelVocabPath, "vocab-fixture");
    File.WriteAllText(attestationWorkerPath, "worker-v1");

    using var modelDigest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    long modelTotalBytes = 0;
    var modelFileCount = 0;
    foreach (var modelFile in Directory.EnumerateFiles(attestationModelDirectory, "*", SearchOption.AllDirectories)
                 .OrderBy(path => Path.GetRelativePath(attestationModelDirectory, path).Replace('\\', '/'), OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal))
    {
        var relative = Path.GetRelativePath(attestationModelDirectory, modelFile).Replace('\\', '/');
        modelDigest.AppendData(Encoding.UTF8.GetBytes(relative));
        modelDigest.AppendData(new byte[] { 0 });
        var bytes = await File.ReadAllBytesAsync(modelFile);
        modelDigest.AppendData(bytes);
        modelTotalBytes += bytes.Length;
        modelFileCount++;
    }
    var modelSha256 = Convert.ToHexString(modelDigest.GetHashAndReset()).ToLowerInvariant();
    var workerSha256 = Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(attestationWorkerPath))).ToLowerInvariant();
    var manifest = new
    {
        status = "verified_offline",
        language = "pt",
        device = "cpu",
        alignment_model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
        offline = true,
        model_directory = attestationModelDirectory,
        model_directory_sha256 = modelSha256,
        model_file_count = modelFileCount,
        model_total_bytes = modelTotalBytes,
        worker_script_sha256 = workerSha256
    };
    await File.WriteAllTextAsync(attestationManifestPath, JsonSerializer.Serialize(manifest));
    Assert(WhisperXRuntimeAttestationValidator.TryValidate(attestationManifestPath, attestationModelDirectory,
            attestationWorkerPath, out var runtimeAttestation, out _) &&
           runtimeAttestation.ModelFileCount == 3 && runtimeAttestation.ModelTotalBytes == modelTotalBytes,
        "14A.1 valida manifesto offline com hash real de pesos, contagem, bytes e worker");

    await File.AppendAllTextAsync(modelWeightsPath, "tamper");
    Assert(!WhisperXRuntimeAttestationValidator.TryValidate(attestationManifestPath, attestationModelDirectory,
            attestationWorkerPath, out _, out var modelFailure) && modelFailure == "model_directory_hash_mismatch",
        "14A.1 rejeita pesos alterados após a emissão do manifesto");

    await File.WriteAllBytesAsync(modelWeightsPath, Encoding.UTF8.GetBytes("authorized-model-fixture"));
    await File.AppendAllTextAsync(attestationWorkerPath, "tamper");
    Assert(!WhisperXRuntimeAttestationValidator.TryValidate(attestationManifestPath, attestationModelDirectory,
            attestationWorkerPath, out _, out var workerFailure) && workerFailure == "worker_script_hash_mismatch",
        "14A.1 rejeita worker alterado após a emissão do manifesto");

    var emptyModelDirectory = Path.Combine(attestationRoot, "empty-model");
    var emptyManifestPath = Path.Combine(attestationRoot, "empty-manifest.json");
    Directory.CreateDirectory(emptyModelDirectory);
    var emptyManifest = new
    {
        status = "verified_offline",
        language = "pt",
        device = "cpu",
        alignment_model = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
        offline = true,
        model_directory = emptyModelDirectory,
        model_directory_sha256 = modelSha256,
        model_file_count = modelFileCount,
        model_total_bytes = modelTotalBytes,
        worker_script_sha256 = workerSha256
    };
    await File.WriteAllTextAsync(emptyManifestPath, JsonSerializer.Serialize(emptyManifest));
    Assert(!WhisperXRuntimeAttestationValidator.TryValidate(emptyManifestPath, emptyModelDirectory,
            attestationWorkerPath, out _, out var emptyFailure) && emptyFailure == "model_directory_empty",
        "14A.1 rejeita diretório de pesos vazio sem lançar exceção");
}
finally
{
    if (Directory.Exists(attestationRoot)) Directory.Delete(attestationRoot, recursive: true);
}


var workerExecutable = Environment.ProcessPath ?? throw new InvalidOperationException("Caminho do processo de teste indisponível.");
var workerStart = new ProcessStartInfo
{
    FileName = workerExecutable,
    UseShellExecute = false,
    RedirectStandardOutput = true,
    RedirectStandardError = true,
    CreateNoWindow = true
};
var currentCommandLine = Environment.GetCommandLineArgs();
if (string.Equals(Path.GetFileNameWithoutExtension(workerExecutable), "dotnet", StringComparison.OrdinalIgnoreCase))
    workerStart.ArgumentList.Add(currentCommandLine[0]);
workerStart.ArgumentList.Add("--offline-test-whisperx-worker");
using (var workerProcess = new Process { StartInfo = workerStart })
{
    Assert(workerProcess.Start(), "inicia processo fixture para teste de encerramento");
    var readyTask = workerProcess.StandardOutput.ReadLineAsync();
    var errorOutputTask = workerProcess.StandardError.ReadToEndAsync();
    string? ready;
    try
    {
        ready = await readyTask.WaitAsync(TimeSpan.FromSeconds(10));
    }
    catch
    {
        await WorkerProcessLifecycle.TerminateTreeAsync(workerProcess);
        await WorkerProcessLifecycle.ObserveAsync(readyTask);
        await WorkerProcessLifecycle.ObserveAsync(errorOutputTask);
        throw;
    }
    var remainingOutputTask = workerProcess.StandardOutput.ReadToEndAsync();
    var terminated = await WorkerProcessLifecycle.TerminateTreeAsync(workerProcess);
    await WorkerProcessLifecycle.ObserveAsync(remainingOutputTask);
    await WorkerProcessLifecycle.ObserveAsync(errorOutputTask);
    Assert(ready == "worker-ready", "fixture de worker inicia e confirma canal stdout");
    Assert(terminated && workerProcess.HasExited, "cancelamento encerra worker e aguarda saída do processo");
}


var brokenPipeStart = new ProcessStartInfo
{
    FileName = workerExecutable,
    UseShellExecute = false,
    RedirectStandardInput = true,
    RedirectStandardOutput = true,
    RedirectStandardError = true,
    CreateNoWindow = true
};
if (string.Equals(Path.GetFileNameWithoutExtension(workerExecutable), "dotnet", StringComparison.OrdinalIgnoreCase))
    brokenPipeStart.ArgumentList.Add(currentCommandLine[0]);
brokenPipeStart.ArgumentList.Add("--offline-test-whisperx-worker-close-stdin");
using (var brokenPipeWorker = new Process { StartInfo = brokenPipeStart })
{
    Assert(brokenPipeWorker.Start(), "inicia fixture que fecha stdin para simular BrokenPipe");
    var readyTask = brokenPipeWorker.StandardOutput.ReadLineAsync();
    var errorOutputTask = brokenPipeWorker.StandardError.ReadToEndAsync();
    string? ready;
    try
    {
        ready = await readyTask.WaitAsync(TimeSpan.FromSeconds(10));
    }
    catch
    {
        await WorkerProcessLifecycle.TerminateTreeAsync(brokenPipeWorker);
        await WorkerProcessLifecycle.ObserveAsync(readyTask);
        await WorkerProcessLifecycle.ObserveAsync(errorOutputTask);
        throw;
    }
    await brokenPipeWorker.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(5));
    var brokenPipeDetected = false;
    var remainingOutputTask = brokenPipeWorker.StandardOutput.ReadToEndAsync();
    var stopped = false;
    try
    {
        using var writeTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await brokenPipeWorker.StandardInput.WriteAsync(new string('x', 1024 * 1024).AsMemory(), writeTimeout.Token);
        await brokenPipeWorker.StandardInput.FlushAsync(writeTimeout.Token);
    }
    catch (IOException)
    {
        brokenPipeDetected = true;
    }
    finally
    {
        stopped = await WorkerProcessLifecycle.TerminateTreeAsync(brokenPipeWorker);
        await WorkerProcessLifecycle.ObserveAsync(remainingOutputTask);
        await WorkerProcessLifecycle.ObserveAsync(errorOutputTask);
    }
    Assert(ready == "worker-ready", "fixture BrokenPipe confirma que stdin foi fechado");
    Assert(brokenPipeDetected, "cliente detecta IOException quando worker fecha stdin");
    Assert(stopped && brokenPipeWorker.HasExited, "falha de pipe permite encerrar e aguardar worker");
}

static void TestWhisperRuntimeSelectionPolicy()
{
    var full = WhisperRuntimeSelectionPolicy.Decide(System.Runtime.InteropServices.Architecture.X64, true, true, true, true, false);
    Assert(full.ApplyRuntimeOrder && !full.CpuNoAvxOnly,
        "U4b x64 completo prioriza CPU otimizado e mantém NoAvx como fallback");

    var missingAvx = WhisperRuntimeSelectionPolicy.Decide(System.Runtime.InteropServices.Architecture.X64, false, true, true, true, false);
    var missingAvx2 = WhisperRuntimeSelectionPolicy.Decide(System.Runtime.InteropServices.Architecture.X64, true, false, true, true, false);
    var missingFma = WhisperRuntimeSelectionPolicy.Decide(System.Runtime.InteropServices.Architecture.X64, true, true, false, true, false);
    var missingF16c = WhisperRuntimeSelectionPolicy.Decide(System.Runtime.InteropServices.Architecture.X64, true, true, true, false, false);
    Assert(missingAvx.ApplyRuntimeOrder && missingAvx.CpuNoAvxOnly &&
           missingAvx2.ApplyRuntimeOrder && missingAvx2.CpuNoAvxOnly &&
           missingFma.ApplyRuntimeOrder && missingFma.CpuNoAvxOnly &&
           missingF16c.ApplyRuntimeOrder && missingF16c.CpuNoAvxOnly,
        "U4b qualquer ISA x86 ausente seleciona somente CpuNoAvx");

    var arm64 = WhisperRuntimeSelectionPolicy.Decide(System.Runtime.InteropServices.Architecture.Arm64, false, false, false, false, false);
    Assert(!arm64.ApplyRuntimeOrder && arm64.ReasonCode == "non_x86_architecture_default_order",
        "U4b ARM64 preserva a ordem padrão do Whisper.net");

    var loaded = WhisperRuntimeSelectionPolicy.Decide(System.Runtime.InteropServices.Architecture.X64, false, false, false, false, true);
    Assert(!loaded.ApplyRuntimeOrder && loaded.ReasonCode == "runtime_already_loaded",
        "U4b não altera seleção após runtime nativo já carregado");
}

static void TestHardwareCapabilitySnapshot(string root)
{
    var profile = HardwareCapabilityService.GetLocalProfile();
    var gc = GC.GetGCMemoryInfo();
    Assert(profile.LogicalProcessors > 0, "U2a detecta ao menos um processador lógico");
    Assert(profile.Sse == Sse.IsSupported && profile.Sse2 == Sse2.IsSupported &&
           profile.Avx == Avx.IsSupported && profile.Avx2 == Avx2.IsSupported &&
           profile.Fma == Fma.IsSupported && profile.Avx512F == Avx512F.IsSupported &&
           profile.F16C == (X86Base.IsSupported && Avx.IsSupported &&
               (X86Base.CpuId(1, 0).Ecx & (1 << 29)) != 0),
        "U2a reporta somente extensões efetivamente suportadas pelo runtime/CPU");
    Assert(profile.MemoryLoadBytes == gc.MemoryLoadBytes &&
           profile.HighMemoryLoadThresholdBytes == gc.HighMemoryLoadThresholdBytes &&
           profile.AvailableMemoryBytes == gc.TotalAvailableMemoryBytes,
        "U2a distingue orçamento e carga de memória do GC de RAM física livre");
    Assert(profile.MemoryLoadBytes >= 0 && profile.HighMemoryLoadThresholdBytes >= 0,
        "U2a não reporta métricas GC negativas");

    var physical = HardwareCapabilityService.GetPhysicalMemorySnapshot();
    if (OperatingSystem.IsWindows())
        Assert(physical.QuerySupported && physical.TotalPhysicalBytes > 0 &&
               physical.AvailablePhysicalBytes >= 0 &&
               physical.AvailablePhysicalBytes <= physical.TotalPhysicalBytes,
            "U3b consulta RAM física total/disponível por GlobalMemoryStatusEx");
    else
        Assert(!physical.QuerySupported && physical.FailureReason == "physical_memory_unsupported_platform",
            "U3b mantém RAM física desconhecida em plataforma sem provider Windows");
    Assert(profile.PhysicalMemoryQuerySupported == physical.QuerySupported &&
           profile.PhysicalMemoryTotalBytes == (physical.QuerySupported ? physical.TotalPhysicalBytes : null),
        "U3b profile separa RAM física do orçamento de memória do GC");

    var existing = HardwareCapabilityService.GetStorageSnapshot(root);
    Assert(existing.DirectoryExists, "U2b reconhece diretório de staging já existente");
    Assert(existing.VolumeReady && existing.TotalSizeBytes > 0 &&
           existing.AvailableFreeSpaceBytes >= 0 && existing.AvailableFreeSpaceBytes <= existing.TotalSizeBytes,
        "U2b consulta volume pronto e métricas de espaço coerentes");

    var missingPath = Path.Combine(root, "u2b-directory-must-not-be-created");
    var missing = HardwareCapabilityService.GetStorageSnapshot(missingPath);
    Assert(!missing.DirectoryExists && !Directory.Exists(missingPath),
        "U2b diagnostica pasta ausente sem criar diretório");
    Assert(missing.VolumeReady == existing.VolumeReady,
        "U2b consulta o volume mesmo quando a pasta de staging ainda não existe");

    var invalid = HardwareCapabilityService.GetStorageSnapshot("\0");
    Assert(!invalid.VolumeReady && invalid.FailureReason?.StartsWith("storage_query_failed_", StringComparison.Ordinal) == true,
        "U2b converte caminho inválido em diagnóstico sem interromper o aplicativo");
}
static void TestShadowAlignmentRetryPolicy()
{
    var timeout = ShadowAlignmentRetryPolicy.Evaluate(AlignmentEngineRunStatus.TimedOut,
        "engine_timeout", 1, 2, TimeSpan.FromSeconds(30), false);
    Assert(timeout.ShouldRetry && timeout.NextAttempt == 2 && timeout.Delay == TimeSpan.FromSeconds(1),
        "N7.4 retries first transient timeout with deterministic bounded delay");

    var second = ShadowAlignmentRetryPolicy.Evaluate(AlignmentEngineRunStatus.Failed,
        "engine_exception_IOException", 2, 2, TimeSpan.FromSeconds(30), false);
    Assert(second.ShouldRetry && second.NextAttempt == 3 && second.Delay == TimeSpan.FromSeconds(2),
        "N7.4 allows only the configured second bounded retry");

    var exhausted = ShadowAlignmentRetryPolicy.Evaluate(AlignmentEngineRunStatus.TimedOut,
        "engine_timeout", 3, 2, TimeSpan.FromSeconds(30), false);
    Assert(!exhausted.ShouldRetry && exhausted.Disposition == ShadowAlignmentRetryDisposition.StopAttemptsExhausted,
        "N7.4 stops after maximum retries");

    var cancelled = ShadowAlignmentRetryPolicy.Evaluate(AlignmentEngineRunStatus.Cancelled,
        "global_cancelled_or_budget_exhausted", 1, 2, TimeSpan.FromSeconds(30), false);
    var requestedCancel = ShadowAlignmentRetryPolicy.Evaluate(AlignmentEngineRunStatus.TimedOut,
        "engine_timeout", 1, 2, TimeSpan.FromSeconds(30), true);
    Assert(!cancelled.ShouldRetry && !requestedCancel.ShouldRetry,
        "N7.4 never retries explicit cancellation");

    var incompatible = ShadowAlignmentRetryPolicy.Evaluate(AlignmentEngineRunStatus.Incompatible,
        "model_not_installed", 1, 2, TimeSpan.FromSeconds(30), false);
    var permanent = ShadowAlignmentRetryPolicy.Evaluate(AlignmentEngineRunStatus.Failed,
        "candidate_identity_mismatch", 1, 2, TimeSpan.FromSeconds(30), false);
    Assert(!incompatible.ShouldRetry && !permanent.ShouldRetry,
        "N7.4 never retries incompatibility or identity/provenance failures");

    var noBudget = ShadowAlignmentRetryPolicy.Evaluate(AlignmentEngineRunStatus.TimedOut,
        "engine_timeout", 1, 2, TimeSpan.Zero, false);
    var delayTooLong = ShadowAlignmentRetryPolicy.Evaluate(AlignmentEngineRunStatus.TimedOut,
        "engine_timeout", 1, 2, TimeSpan.FromMilliseconds(500), false);
    Assert(!noBudget.ShouldRetry && !delayTooLong.ShouldRetry,
        "N7.4 respects global budget before scheduling another attempt");
}

static async Task TestShadowAlignmentRetryCoordinator()
{
    var coordinator = new ShadowAlignmentRetryCoordinator();
    var calls = 0;
    var report = await coordinator.RunAsync((attempt, token) =>
    {
        calls++;
        var result = attempt == 1
            ? new AlignmentEngineRunResult("retry-engine", "rev-1", AlignmentEngineRunStatus.TimedOut,
                null, "engine_timeout", TimeSpan.FromMilliseconds(10))
            : new AlignmentEngineRunResult("retry-engine", "rev-1", AlignmentEngineRunStatus.Succeeded,
                null, "candidate_collected", TimeSpan.FromMilliseconds(10));
        return Task.FromResult(result);
    }, 2, TimeSpan.FromSeconds(10));
    Assert(calls == 2 && report.Attempts.Count == 2 &&
           report.FinalResult.Status == AlignmentEngineRunStatus.Succeeded && report.ShadowOnly,
        "N7.4 coordinator retries a transient failure and stops after success in shadow mode");

    calls = 0;
    using var cancelled = new CancellationTokenSource();
    cancelled.Cancel();
    var cancellationObserved = false;
    try
    {
        await coordinator.RunAsync((attempt, token) =>
        {
            calls++;
            return Task.FromResult(new AlignmentEngineRunResult("retry-engine", "rev-1",
                AlignmentEngineRunStatus.TimedOut, null, "engine_timeout", TimeSpan.Zero));
        }, 2, TimeSpan.FromSeconds(10), cancelled.Token);
    }
    catch (OperationCanceledException) { cancellationObserved = true; }
    Assert(calls == 0 && cancellationObserved,
        "N7.4 coordinator honors cancellation before starting and never retries cancelled work");

    var budgetReport = await coordinator.RunAsync(async (attempt, token) =>
    {
        await Task.Delay(Timeout.InfiniteTimeSpan, token);
        return new AlignmentEngineRunResult("retry-engine", "rev-1", AlignmentEngineRunStatus.Succeeded,
            null, "candidate_collected", TimeSpan.Zero);
    }, 1, TimeSpan.FromMilliseconds(100));
    Assert(budgetReport.FinalResult.Status == AlignmentEngineRunStatus.TimedOut &&
           budgetReport.FinalResult.ReasonCode == "retry_global_budget_exhausted",
        "N7.4 global budget cancels a hung shadow attempt and returns a bounded timeout");
}

static async Task TestAlignmentShadowResultCache(string root)
{
    var cacheRoot = Path.Combine(root, "ai-shadow-cache-isolated");
    var cache = new AlignmentShadowResultCache(cacheRoot);
    var identity = new AlignmentShadowCacheIdentity(
        "recording-cache-1", new string('a', 64), new string('b', 64), "pt-BR",
        "engine-cache-test", "1.0.0", "model-cache-test", "rev-1", "n7-shadow-v1", new string('c', 64));
    const string payload = """{"status":"candidate","wordCount":3}""";

    var before = await cache.TryReadAsync(identity);
    Assert(!before.Hit && before.ReasonCode == "cache_miss", "N7.3 isolated shadow cache starts as a miss");
    var storedHash = await cache.StoreAsync(identity, payload);
    var hit = await cache.TryReadAsync(identity);
    Assert(hit.Hit && hit.ReasonCode == "cache_hit" && hit.PayloadJson == payload &&
           AlignmentEvidenceValidator.IsSha256(storedHash) && storedHash == hit.EntrySha256,
        "N7.3 returns only a verified payload for an exact identity");

    var wrongAudio = await cache.TryReadAsync(identity with { AudioSha256 = new string('d', 64) });
    var wrongLyrics = await cache.TryReadAsync(identity with { LyricsSha256 = new string('e', 64) });
    var wrongModel = await cache.TryReadAsync(identity with { ModelRevision = "rev-2" });
    var wrongConfig = await cache.TryReadAsync(identity with { ConfigurationSha256 = new string('f', 64) });
    Assert(!wrongAudio.Hit && !wrongLyrics.Hit && !wrongModel.Hit && !wrongConfig.Hit,
        "N7.3 cache keys isolate exact audio, lyrics, model revision and configuration");

    var entryPath = Directory.GetFiles(cacheRoot, "*.shadow.json").Single();
    var serialized = await File.ReadAllTextAsync(entryPath);
    var tampered = serialized.Replace("candidate", "tampered", StringComparison.Ordinal);
    await File.WriteAllTextAsync(entryPath, tampered);
    var rejectedTamper = await cache.TryReadAsync(identity);
    Assert(!rejectedTamper.Hit && rejectedTamper.ReasonCode == "cache_payload_hash_mismatch",
        "N7.3 detects payload tampering and fails closed");

    var invalidIdentityRejected = false;
    try { await cache.StoreAsync(identity with { AudioSha256 = "not-a-hash" }, payload); }
    catch (ArgumentException) { invalidIdentityRejected = true; }
    Assert(invalidIdentityRejected, "N7.3 rejects invalid input identity before cache write");

    var concurrentIdentity = identity with { RecordingId = "recording-cache-concurrent" };
    await Task.WhenAll(Enumerable.Range(0, 6).Select(index =>
        cache.StoreAsync(concurrentIdentity, $$"""{"writer":{{index}}}""")));
    var concurrentRead = await cache.TryReadAsync(concurrentIdentity);
    Assert(concurrentRead.Hit, "N7.3 serializes concurrent writers and keeps a valid atomic entry");

    var temporaryFile = Path.Combine(cacheRoot, ".interrupted.tmp");
    await File.WriteAllTextAsync(temporaryFile, "{partial");
    var unaffected = await cache.TryReadAsync(concurrentIdentity);
    Assert(unaffected.Hit && File.Exists(temporaryFile),
        "N7.3 ignores interrupted temporary files without pruning unrelated cache data");
}


static async Task TestAutonomousAlignmentOrchestrator(string root)
{
    var audioPath = Path.Combine(root, "orchestrator-fixture.wav");
    await File.WriteAllBytesAsync(audioPath, MakeWav());
    var lyrics = "Santo é o Senhor";
    var active = 0;
    var peak = 0;
    var bothAdaptersEntered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
    var profile = new HardwareCapabilityProfile("test", "x64", "test cpu", 8,
        32L * 1024 * 1024 * 1024, true, true, true, "test");
    var adapters = new[] { "engine-a", "engine-b" }.Select(id =>
        new TestAlignmentEngineAdapter(id, async (request, token) =>
        {
            var now = Interlocked.Increment(ref active);
            int observed;
            do { observed = peak; if (now <= observed) break; }
            while (Interlocked.CompareExchange(ref peak, now, observed) != observed);
            if (now >= 2) bothAdaptersEntered.TrySetResult(true);
            try
            {
                await bothAdaptersEntered.Task.WaitAsync(TimeSpan.FromSeconds(3), token);
                await Task.Delay(50, token);
                return new AlignmentCandidate(id, id, "1.0", id + "-model", "rev-1",
                    request.AudioSha256, request.LyricsSha256, request.AudioSha256, request.LanguageTag,
                    AlignmentCandidateStatus.Succeeded, true, true, request.AudioDurationSeconds,
                    new[] { new WordCue { StartSeconds = 0, EndSeconds = 0.5, Text = "Santo" } },
                    Array.Empty<AlignmentCandidateMetric>());
            }
            finally { Interlocked.Decrement(ref active); }
        })).ToArray();
    var orchestrator = new AutonomousAlignmentOrchestrator(adapters,
        new AutonomousAlignmentOrchestratorOptions(2, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5)),
        () => profile, new TestAlignmentEngineTrustProvider());
    var report = await orchestrator.RunAsync("recording-1", audioPath, lyrics, "pt-BR", 2.0,
        Path.Combine(root, "orchestrator-staging"));
    Assert(report.EligibleEngineCount == 2 && report.Results.Count == 2 &&
           report.Results.All(result => result.Status == AlignmentEngineRunStatus.Succeeded),
        "N7 executa adapters elegíveis e coleta candidatos com identidade exata");
    Assert(report.MaximumConcurrency == 2 && peak == 2 && report.ShadowOnly,
        $"N7 limita concorrência pelo perfil de hardware e permanece shadow-only (configured={report.MaximumConcurrency}; observed={peak}; shadow={report.ShadowOnly})");

    var flakyAttempts = 0;
    var flakyAdapter = new TestAlignmentEngineAdapter("engine-flaky", (request, token) =>
    {
        if (Interlocked.Increment(ref flakyAttempts) == 1)
            throw new IOException("temporary engine I/O failure");
        return Task.FromResult(new AlignmentCandidate("candidate-flaky", "engine-flaky", "1.0",
            "engine-flaky-model", "rev-1", request.AudioSha256, request.LyricsSha256,
            request.AudioSha256, request.LanguageTag, AlignmentCandidateStatus.Succeeded,
            true, true, request.AudioDurationSeconds,
            new[] { new WordCue { StartSeconds = 0, EndSeconds = 0.5, Text = "Santo" } },
            Array.Empty<AlignmentCandidateMetric>()));
    });
    var retryOrchestrator = new AutonomousAlignmentOrchestrator(new[] { flakyAdapter },
        new AutonomousAlignmentOrchestratorOptions(1, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5)),
        () => profile, new TestAlignmentEngineTrustProvider());
    var retried = await retryOrchestrator.RunAsync("recording-1", audioPath, lyrics, "pt-BR", 2.0,
        Path.Combine(root, "orchestrator-retry-staging"));
    Assert(flakyAttempts == 2 && retried.Results.Single().Status == AlignmentEngineRunStatus.Succeeded &&
           retried.ShadowOnly,
        "N7.4 orchestrator retries one transient adapter failure in isolated attempt staging");

    var wrongSourceHashAdapter = new TestAlignmentEngineAdapter("engine-source-hash-mismatch", (request, token) =>
        Task.FromResult(new AlignmentCandidate("candidate-source-hash-mismatch", "engine-source-hash-mismatch",
            "1.0", "engine-source-hash-mismatch-model", "rev-1",
            request.AudioSha256, request.LyricsSha256, new string('f',64), request.LanguageTag,
            AlignmentCandidateStatus.Succeeded, true, true, request.AudioDurationSeconds,
            new[] { new WordCue { StartSeconds = 0, EndSeconds = 0.5, Text = "Santo" } },
            Array.Empty<AlignmentCandidateMetric>())));
    var wrongSourceHashOrchestrator = new AutonomousAlignmentOrchestrator(new[] { wrongSourceHashAdapter },
        new AutonomousAlignmentOrchestratorOptions(1, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5)),
        () => profile, new TestAlignmentEngineTrustProvider());
    var wrongSourceHashReport = await wrongSourceHashOrchestrator.RunAsync("recording-1", audioPath, lyrics,
        "pt-BR", 2.0, Path.Combine(root, "orchestrator-source-hash-mismatch-staging"));
    Assert(wrongSourceHashReport.Results.Single().Status == AlignmentEngineRunStatus.Failed &&
           wrongSourceHashReport.Results.Single().ReasonCode == "candidate_source_audio_identity_mismatch",
        "14J.2 autonomous orchestrator rejects a candidate whose source-audio hash differs from its input file");

    var noEngine = new AutonomousAlignmentOrchestrator(
        new[] { new TestAlignmentEngineAdapter("no-license", (_, _) => Task.FromResult<AlignmentCandidate>(null!),
            modelLicense: "unknown") }, hardwareProfile: () => profile);
    var skipped = await noEngine.RunAsync("recording-1", audioPath, lyrics, "pt-BR", 2.0,
        Path.Combine(root, "orchestrator-staging-empty"));
    Assert(skipped.EligibleEngineCount == 0 &&
           skipped.Results.Single().ReasonCode == "license_unknown",
        "N7 exclui engine com licença de pesos desconhecida sem executá-la");
    Assert(!Directory.Exists(Path.Combine(root, "orchestrator-staging-empty")),
        "U3b não cria staging quando nenhuma engine é elegível");

    var blockedForStorage = false;
    try
    {
        await orchestrator.RunAsync("recording-1", audioPath, lyrics, "pt-BR", 2.0, "\0");
    }
    catch (IOException ex) when (ex.Message.StartsWith("staging_volume_unavailable:", StringComparison.Ordinal))
    {
        blockedForStorage = true;
    }
    Assert(blockedForStorage,
        "U3b bloqueia staging antes de criar pasta quando a consulta de volume falha");
}

static void TestAiEngineUpdateStagingContracts()
{
    const string valid = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
    if (!AiEngineUpdateCatalogService.IsValidSha256(valid) ||
        AiEngineUpdateCatalogService.IsValidSha256("not-a-hash") ||
        AiEngineUpdateCatalogService.IsValidSha256(valid[..^1]))
        throw new InvalidOperationException("U1 SHA-256 format guard failed.");
    if (AiEngineUpdateCatalogService.GetSafeAssetFileName("engine-v1.2.3.zip") != "engine-v1.2.3.zip")
        throw new InvalidOperationException("U1 safe asset filename was changed unexpectedly.");
    foreach (var unsafeName in new[] { "../evil.zip", "..\\evil.zip", "folder/file.zip", "C:\\evil.zip", "bad:name.zip", "..", " " })
    {
        var rejected = false;
        try { AiEngineUpdateCatalogService.GetSafeAssetFileName(unsafeName); }
        catch (InvalidDataException) { rejected = true; }
        if (!rejected) throw new InvalidOperationException("U1 accepted unsafe artifact name: " + unsafeName);
    }
}

static void TestHuggingFaceTreeIntegrity()
{
    var valid = """[{"type":"file","path":"config.json","size":128,"oid":"git-sha1-config"},{"type":"file","path":"model.safetensors","size":4096,"oid":"git-sha1-object","lfs":{"oid":"sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","size":4096}},{"type":"file","path":"second.safetensors","size":512,"lfs":{"sha256":"bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb","size":512}},{"type":"directory","path":"nested","size":0}]""";
    var files = AiEngineUpdateCatalogService.ParseHuggingFaceTree(valid);
    Assert(files.Count == 3 && !files[0].HasVerifiedLfsDigest &&
           files[1].HasVerifiedLfsDigest && files[1].LfsSha256 == new string('a', 64) &&
           files[1].GitOid == "git-sha1-object" &&
           files[2].HasVerifiedLfsDigest && files[2].LfsSha256 == new string('b', 64),
        "U2 distinguishes Git object IDs from both supported per-file LFS SHA-256 fields");
    Assert(AiEngineUpdateCatalogService.IsValidGitCommitSha(new string('a', 40)) &&
           !AiEngineUpdateCatalogService.IsValidGitCommitSha(new string('a', 39)) &&
           !AiEngineUpdateCatalogService.IsValidGitCommitSha(new string('g', 40)),
        "U2 accepts only immutable 40-character hexadecimal commit IDs");
    Assert(AiEngineUpdateCatalogService.ParseHuggingFaceTree("[]").Count == 0,
        "U2 accepts a valid empty tree without inventing files");

    var current = new Uri("https://huggingface.co/api/models/org/model/tree/0123456789012345678901234567890123456789?recursive=true&expand=true");
    var next = AiEngineUpdateCatalogService.GetNextHuggingFaceTreePageUri(
        "<https://huggingface.co/api/models/org/model/tree/0123456789012345678901234567890123456789?recursive=true&expand=true&cursor=abc>; rel=\"next\", <https://huggingface.co/api/models/org/model/tree/0123456789012345678901234567890123456789?cursor=prev>; rel=\"prev\"",
        current);
    Assert(next is not null && next.Query.Contains("cursor=abc", StringComparison.Ordinal),
        "U2 follows the Hugging Face Link rel=next cursor");
    Assert(AiEngineUpdateCatalogService.GetNextHuggingFaceTreePageUri(null, current) is null,
        "U2 stops pagination when no next link is present");

    var externalRejected = false;
    try { AiEngineUpdateCatalogService.GetNextHuggingFaceTreePageUri("<https://evil.example/tree?cursor=x>; rel=\"next\"", current); }
    catch (InvalidDataException) { externalRejected = true; }
    Assert(externalRejected, "U2 rejects pagination links to external hosts");

    var routeRejected = false;
    try { AiEngineUpdateCatalogService.GetNextHuggingFaceTreePageUri("<https://huggingface.co/api/models/other/tree/abc?cursor=x>; rel=\"next\"", current); }
    catch (InvalidDataException) { routeRejected = true; }
    Assert(routeRejected, "U2 rejects pagination links that change the immutable snapshot route");

    var pageOne = """[{"type":"file","path":"config.json","size":128}]""";
    var pageTwo = """[{"type":"file","path":"model.safetensors","size":4096,"lfs":{"oid":"sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}}]""";
    var pagedFiles = AiEngineUpdateCatalogService.ParseHuggingFaceTreePages(new[] { pageOne, pageTwo });
    Assert(pagedFiles.Count == 2 && pagedFiles[1].HasVerifiedLfsDigest,
        "U2 combines all pages of one immutable tree");
    var crossPageDuplicateRejected = false;
    try { AiEngineUpdateCatalogService.ParseHuggingFaceTreePages(new[] { pageOne, pageOne }); }
    catch (InvalidDataException) { crossPageDuplicateRejected = true; }
    Assert(crossPageDuplicateRejected, "U2 rejects duplicate paths across pages");

    foreach (var invalid in new[]
    {
        """[{"type":"file","path":"../escape.bin","size":1}]""",
        """[{"type":"file","path":"a.bin","size":1},{"type":"file","path":"a.bin","size":1}]""",
        """[{"type":"file","path":"a.bin","size":-1}]""",
        """[{"type":"file","path":"a.bin","size":1,"lfs":{"oid":"sha256:bad"}}]""",
        """[{"type":"file","path":"a.bin","size":1,"lfs":{"oid":"md5:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}}]""",
        """[{"type":"file","path":"a.bin","lfs":{"oid":"sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}}]""",
        """[{"type":"file","path":"a.bin","size":1,"lfs":{"sha256":"bad"}}]""",
        """[{"type":"file","path":"a.bin","size":1,"lfs":{"oid":"sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","sha256":"bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"}}]""",
        """[{"type":"file","path":"a.bin","size":1,"lfs":{"oid":"sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","size":2}}]""",
        """{"type":"file","path":"a.bin","size":1}""",
        """[null]"""
    })
    {
        var rejected = false;
        try { AiEngineUpdateCatalogService.ParseHuggingFaceTree(invalid); }
        catch (InvalidDataException) { rejected = true; }
        catch (System.Text.Json.JsonException) { rejected = true; }
        Assert(rejected, "U2 rejects malformed tree metadata: " + invalid);
    }
}

static async Task TestHuggingFaceTreePaginationHttp()
{
    var firstPage = new Uri("https://huggingface.co/api/models/org/model/tree/0123456789012345678901234567890123456789?recursive=true&expand=true");
    var pageOne = """[{"type":"file","path":"config.json","size":128}]""";
    var pageTwo = """[{"type":"file","path":"model.safetensors","size":4096,"lfs":{"oid":"sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}}]""";
    var requested = new List<string>();
    using var client = new HttpClient(new StubHandler(request =>
    {
        requested.Add(request.RequestUri!.AbsoluteUri);
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(requested.Count == 1 ? pageOne : pageTwo, Encoding.UTF8, "application/json"),
            RequestMessage = new HttpRequestMessage(HttpMethod.Get, request.RequestUri)
        };
        if (requested.Count == 1)
            response.Headers.TryAddWithoutValidation("Link",
                "<https://huggingface.co/api/models/org/model/tree/0123456789012345678901234567890123456789?recursive=true&expand=true&cursor=next>; rel=\"next\"");
        return response;
    }));
    var pages = await AiEngineUpdateCatalogService.FetchHuggingFaceTreePagesAsync(client, firstPage);
    var files = AiEngineUpdateCatalogService.ParseHuggingFaceTreePages(pages);
    Assert(requested.Count == 2 && pages.Count == 2 && files.Count == 2 &&
           requested[1].Contains("cursor=next", StringComparison.Ordinal) &&
           files[1].HasVerifiedLfsDigest,
        "U2.1 executes the full paginated HTTP flow and aggregates immutable snapshot pages");

    var loopRequests = 0;
    using var loopClient = new HttpClient(new StubHandler(request =>
    {
        loopRequests++;
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(pageOne, Encoding.UTF8, "application/json"),
            RequestMessage = new HttpRequestMessage(HttpMethod.Get, request.RequestUri)
        };
        response.Headers.TryAddWithoutValidation("Link", "<" + firstPage.AbsoluteUri + ">; rel=\"next\"");
        return response;
    }));
    var loopRejected = false;
    try { await AiEngineUpdateCatalogService.FetchHuggingFaceTreePagesAsync(loopClient, firstPage); }
    catch (InvalidDataException) { loopRejected = true; }
    Assert(loopRejected && loopRequests == 1,
        "U2.1 stops a repeated-page cursor before issuing a duplicate HTTP request");

    var redirectRejected = false;
    using var redirectClient = new HttpClient(new StubHandler(request =>
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(pageOne, Encoding.UTF8, "application/json"),
            RequestMessage = new HttpRequestMessage(HttpMethod.Get,
                "https://evil.example/api/models/org/model/tree/0123456789012345678901234567890123456789?recursive=true&expand=true")
        };
        return response;
    }));
    try { await AiEngineUpdateCatalogService.FetchHuggingFaceTreePagesAsync(redirectClient, firstPage); }
    catch (InvalidDataException) { redirectRejected = true; }
    Assert(redirectRejected, "U2.1 rejects a response redirected outside the Hugging Face snapshot origin");

    var invalidStartRejected = false;
    try
    {
        await AiEngineUpdateCatalogService.FetchHuggingFaceTreePagesAsync(
            client, new Uri("https://evil.example/api/models/org/model/tree/abc"));
    }
    catch (InvalidDataException) { invalidStartRejected = true; }
    Assert(invalidStartRejected, "U2.1 rejects an untrusted initial tree URI");
}

static async Task TestAiEngineUpdateStagingHttp(string root)
{
    var bytes = System.Text.Encoding.UTF8.GetBytes("verified engine package bytes");
    var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    var update = new AiEngineUpdate("test", "Test engine", "example/repo", "test", "1.0", "test",
        "https://github.com/example/repo/releases", null, true, "engine.zip",
        "https://github.com/example/repo/releases/download/v1/engine.zip", hash, "MIT", "test");
    var staging = Path.Combine(root, "ai-update-http-staging");
    var calls = 0;
    using var client = new HttpClient(new StubHandler(_ =>
    {
        Interlocked.Increment(ref calls);
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) };
    }));
    var service = new AiEngineUpdateCatalogService(client);
    var downloaded = await service.DownloadVerifiedAssetAsync(update, staging);
    Assert(File.Exists(downloaded) &&
           Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(downloaded))).ToLowerInvariant() == hash &&
           calls == 1, "U1 downloads a real HTTP response into staging and verifies its SHA-256");
    var reused = await service.DownloadVerifiedAssetAsync(update, staging);
    Assert(reused == downloaded && calls == 1, "U1 reuses an existing staged artifact only after re-verifying its digest");

    var badUpdate = update with { Sha256 = new string('0', 64) };
    var badStaging = Path.Combine(root, "ai-update-bad-digest");
    var digestRejected = false;
    try { await service.DownloadVerifiedAssetAsync(badUpdate, badStaging); }
    catch (InvalidDataException) { digestRejected = true; }
    Assert(digestRejected && Directory.Exists(badStaging) &&
           !Directory.EnumerateFiles(badStaging).Any(), "U1 rejects a mismatched digest and removes partial staging files");

    using var failedClient = new HttpClient(new StubHandler(_ =>
        new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
    var failed = false;
    try { await new AiEngineUpdateCatalogService(failedClient).DownloadVerifiedAssetAsync(update,
        Path.Combine(root, "ai-update-http-failure")); }
    catch (HttpRequestException) { failed = true; }
    var failedDir = Path.Combine(root, "ai-update-http-failure");
    Assert(failed && Directory.Exists(failedDir) && !Directory.EnumerateFiles(failedDir).Any(),
        "U1 propagates HTTP failure without leaving partial files");

    var concurrentDir = Path.Combine(root, "ai-update-concurrent");
    using var concurrentClient = new HttpClient(new StubHandler(_ =>
        new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) }));
    var concurrentService = new AiEngineUpdateCatalogService(concurrentClient);
    var concurrent = await Task.WhenAll(
        concurrentService.DownloadVerifiedAssetAsync(update, concurrentDir),
        concurrentService.DownloadVerifiedAssetAsync(update, concurrentDir));
    Assert(concurrent[0] == concurrent[1] &&
           Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(concurrent[0]))).ToLowerInvariant() == hash &&
           !Directory.EnumerateFiles(concurrentDir, "*.partial").Any(),
        "U1 concurrent downloads converge on one verified artifact without partial leftovers");
}
var root = Path.Combine(Path.GetTempPath(), "lyravoxen-offline-tests-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
TestGeminiVideoModelSelectionPolicy();
TestGeminiSingleVideoRequestPolicy();
TestYouTubeSearchPolicies();
await TestYouTubeDataApiSearchService(root);
TestGeminiCandidateProjectionPolicy();
await TestGeminiPlaybackPreparationQueueAsync();
TestComfyUiOutputManifestParser();
await TestAiStudioJobStore(root);
await TestComfyUiQueueContracts();
TestLocalChatHistorySanitization();
TestAiStudioResearchContextBuilder();
await TestAiStudioMusicInputAttachments(root);
await TestComfyUiArtifactRetrieval(root);
await TestAiStudioAttachmentStore(root);
await TestAiStudioTextAttachmentReader(root);
TestInterruptedRuntimePromotionRecovery(root);
TestAiEngineUpdateStagingContracts();
TestHuggingFaceTreeIntegrity();
await TestHuggingFaceTreePaginationHttp();
await TestAiEngineUpdateStagingHttp(root);
TestAuthorizedSingingCorpusManifest(root);
TestAuthorizedSingingCorpusManifestJson();
TestVocalInstrumentalGroundTruthContract(root);
TestVocalInstrumentalGroundTruthLoader(root);
VocalInstrumentalTransferEvaluatorTests.Run(Assert);
TestSignedAuthorizedSingingCorpusManifestTrustProvider();
TestSignedAlignmentEngineTrustProvider(root);
TestRuntimeDependencyLockContract(root);
TestWhisperRuntimeSelectionPolicy();
TestHardwareCapabilitySnapshot(root);
TestHardwareBenchmarkExecutionService();
TestAtomicRuntimePromotion(root);
TestTurboLyricsAlignmentParser(root);
TestMVocalToolkitResultParser(root);
await TestMVocalToolkitClientCancellation();
TestMVocalToolkitAlignmentEngineAdapterContract();
TestMVocalToolkitTrustedHostComposition(root);
TestAcousticAnchorCandidateProducer();
TestVocalToInstrumentalAnchorMapper();
TestSignedAcousticAnchorPairEvidenceTrustProvider();
TestVocalStemManifestValidator(root);
await TestAutonomousAlignmentOrchestrator(root);
await TestAlignmentShadowResultCache(root);
TestShadowAlignmentRetryPolicy();
await TestShadowAlignmentRetryCoordinator();
TestQwen3AsrWorkerClientContract();
await TestQwen3AsrWorkerClientExecution(root);
await TestAlignmentRecoveryWindowExecutor();
await TestAlignmentRecoveryShadowCoordinator(root);
var media = Path.Combine(root, "Media");
try
{
    var wav = MakeWav();
    var source = Path.Combine(root, "fixture.wav");
    await File.WriteAllBytesAsync(source, wav);
    var service = new OfflineMediaService();
    var first = await service.ImportLocalAsync(source, media);
    Assert(first.Format == "wav" && File.Exists(first.FilePath), "importa WAV local e cria cópia na biblioteca");
    var second = await service.ImportLocalAsync(source, media);
    Assert(first.FilePath == second.FilePath && first.Sha256 == second.Sha256, "deduplica arquivo por SHA-256");
    Assert(File.ReadAllBytes(first.FilePath).SequenceEqual(wav), "preserva bytes do áudio importado");

    var mp3 = new byte[24];
    "ID3"u8.CopyTo(mp3.AsSpan(0, 3));
    mp3[3] = 4; mp3[4] = 0; mp3[5] = 0;
    var mp3Source = Path.Combine(root, "fixture.mp3");
    await File.WriteAllBytesAsync(mp3Source, mp3);
    var mp3Imported = await service.ImportLocalAsync(mp3Source, media);
    Assert(mp3Imported.Format == "mp3" && File.Exists(mp3Imported.FilePath), "importa MP3 local e identifica o formato pelo conteúdo");

    var mp3DownloadService = new OfflineMediaService(
        new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(mp3) { Headers = { ContentType = new MediaTypeHeaderValue("audio/mpeg") } }
        }),
        resolveHost: (_, _) => Task.FromResult(new[] { IPAddress.Parse("8.8.8.8") }));
    var mp3Downloaded = await mp3DownloadService.DownloadAsync("https://media.example/audio.mp3", media);
    Assert(mp3Downloaded.Format == "mp3" && File.Exists(mp3Downloaded.FilePath), "baixa MP3 direto e valida a assinatura do conteúdo");

    var rejectedYoutube = false;
    try { await service.DownloadAsync("https://www.youtube.com/watch?v=abc123", media); }
    catch (InvalidOperationException ex) when (ex.Message.Contains("não extrai áudio")) { rejectedYoutube = true; }
    Assert(rejectedYoutube, "recusa explicitamente extração de áudio de URL do YouTube");

    var privateDnsService = new OfflineMediaService(
        new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)),
        resolveHost: (_, _) => Task.FromResult(new[] { IPAddress.Parse("192.168.1.20") }));
    var rejectedPrivate = false;
    try { await privateDnsService.DownloadAsync("https://media.example/test.wav", media); }
    catch (InvalidOperationException ex) when (ex.Message.Contains("local, privado")) { rejectedPrivate = true; }
    Assert(rejectedPrivate, "bloqueia domínio que resolve para IP privado antes de solicitar o arquivo");

    var directService = new OfflineMediaService(
        new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(wav) { Headers = { ContentType = new MediaTypeHeaderValue("audio/wav") } }
        }),
        resolveHost: (_, _) => Task.FromResult(new[] { IPAddress.Parse("8.8.8.8") }));
    var downloaded = await directService.DownloadAsync("https://media.example/test.wav", media);
    Assert(downloaded.Format == "wav" && File.Exists(downloaded.FilePath), "baixa arquivo WAV direto por HTTP com DNS público simulado");
    Assert(downloaded.Sha256 == first.Sha256 && downloaded.FilePath == first.FilePath, "download direto converge para a mesma cópia deduplicada");

    var redirectCalls = 0;
    var redirectService = new OfflineMediaService(
        new StubHandler(_ =>
        {
            redirectCalls++;
            if (redirectCalls == 1)
                return new HttpResponseMessage(HttpStatusCode.Redirect) { Headers = { Location = new Uri("https://cdn.example/final.wav") } };
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(wav) { Headers = { ContentType = new MediaTypeHeaderValue("audio/wav") } }
            };
        }),
        resolveHost: (_, _) => Task.FromResult(new[] { IPAddress.Parse("8.8.4.4") }));
    var redirected = await redirectService.DownloadAsync("https://media.example/redirect", media);
    Assert(redirectCalls == 2 && redirected.FilePath == first.FilePath, "segue redirecionamento HTTPS limitado e valida o destino");

    var redirectToPrivateCalls = 0;
    var redirectToPrivateService = new OfflineMediaService(
        new StubHandler(_ =>
        {
            redirectToPrivateCalls++;
            return new HttpResponseMessage(HttpStatusCode.Redirect) { Headers = { Location = new Uri("https://private.example/hidden.wav") } };
        }),
        resolveHost: (host, _) => Task.FromResult(new[] { IPAddress.Parse(host == "private.example" ? "10.0.0.8" : "8.8.8.8") }));
    var rejectedPrivateRedirect = false;
    try { await redirectToPrivateService.DownloadAsync("https://media.example/redirect", media); }
    catch (InvalidOperationException ex) when (ex.Message.Contains("local, privado")) { rejectedPrivateRedirect = true; }
    Assert(rejectedPrivateRedirect && redirectToPrivateCalls == 1, "bloqueia redirecionamento para endereço privado antes do segundo pedido");

    var oversized = new byte[2048];
    wav.CopyTo(oversized, 0);
    var sizeLimitedService = new OfflineMediaService(
        new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(oversized) { Headers = { ContentType = new MediaTypeHeaderValue("audio/wav") } }
        }),
        maxBytes: 1024,
        resolveHost: (_, _) => Task.FromResult(new[] { IPAddress.Parse("8.8.8.8") }));
    var rejectedOversized = false;
    try { await sizeLimitedService.DownloadAsync("https://media.example/large.wav", media); }
    catch (InvalidDataException) { rejectedOversized = true; }
    Assert(rejectedOversized, "recusa áudio acima do limite configurado");


    var htmlService = new OfflineMediaService(
        new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("<html>not audio</html>") { Headers = { ContentType = new MediaTypeHeaderValue("text/html") } }
        }),
        resolveHost: (_, _) => Task.FromResult(new[] { IPAddress.Parse("8.8.8.8") }));
    var rejectedHtml = false;
    try { await htmlService.DownloadAsync("https://media.example/fake.wav", media); }
    catch (InvalidDataException) { rejectedHtml = true; }
    Assert(rejectedHtml, "recusa página HTML apresentada como arquivo de áudio");

    Assert(BrowserRequestPolicy.ShouldBlockRequest(new Uri("https://www.youtube.com/pagead/interaction/"), new[] { "youtube.com", "googlevideo.com" }, new[] { "doubleclick.net" }, Array.Empty<string>()),
        "bloqueia endpoint conhecido de anúncios do YouTube");
    Assert(BrowserRequestPolicy.ShouldBlockRequest(new Uri("https://www.youtube.com/api/stats/ads"), new[] { "youtube.com", "googlevideo.com" }, Array.Empty<string>(), Array.Empty<string>()),
        "bloqueia endpoint de estatísticas de anúncios do YouTube");
    Assert(!BrowserRequestPolicy.ShouldBlockRequest(new Uri("https://www.youtube.com/iframe_api"), new[] { "youtube.com", "googlevideo.com" }, Array.Empty<string>(), Array.Empty<string>()),
        "preserva API oficial do player do YouTube");
    Assert(!BrowserRequestPolicy.ShouldBlockRequest(new Uri("https://r1.googlevideo.com/videoplayback"), new[] { "youtube.com", "googlevideo.com" }, Array.Empty<string>(), Array.Empty<string>()),
        "preserva entrega de vídeo e áudio do YouTube");
    Assert(!BrowserRequestPolicy.ShouldBlockRequest(new Uri("https://www.youtube.com/pagead/interaction/"), new[] { "youtube.com" }, Array.Empty<string>(), new[] { "youtube.com" }),
        "respeita exceção do usuário para domínio do YouTube");

    Assert(!BrowserRequestPolicy.ShouldBlock("www.youtube.com", new[] { "youtube.com", "googlevideo.com" }, new[] { "doubleclick.net" }, Array.Empty<string>()),
        "preserva domínio protegido do YouTube");
    Assert(!BrowserRequestPolicy.ShouldBlock("r1.googlevideo.com", new[] { "youtube.com", "googlevideo.com" }, new[] { "googlevideo.com" }, Array.Empty<string>()),
        "preserva subdomínio de entrega de vídeo do YouTube");
    Assert(BrowserRequestPolicy.ShouldBlock("ads.doubleclick.net", new[] { "youtube.com", "googlevideo.com" }, new[] { "doubleclick.net" }, Array.Empty<string>()),
        "bloqueia subdomínio de rastreador/anúncio");
    Assert(!BrowserRequestPolicy.ShouldBlock("ads.doubleclick.net", new[] { "youtube.com" }, new[] { "doubleclick.net" }, new[] { "doubleclick.net" }),
        "respeita exceção de domínio permitido pelo usuário");
    Assert(!BrowserRequestPolicy.ShouldBlock("notdoubleclick.net", new[] { "youtube.com" }, new[] { "doubleclick.net" }, Array.Empty<string>()),
        "não bloqueia domínio por correspondência parcial insegura");

    Assert(!OfflineExpiryPolicy.CanDelete("/media/song.wav", new[] { "/media/song.wav" }, Array.Empty<string>()),
        "preserva arquivo expirado ainda referenciado por outra pasta da biblioteca");
    Assert(!OfflineExpiryPolicy.CanDelete("/media/song.wav", Array.Empty<string>(), new[] { "/media/song.wav" }),
        "preserva arquivo ainda referenciado por um pedido válido");
    Assert(OfflineExpiryPolicy.CanDelete("/media/song.wav", new[] { "/media/other.wav" }, Array.Empty<string>()),
        "remove arquivo expirado sem referências restantes");
}
finally
{
    try { Directory.Delete(root, true); } catch { }
}


static void TestSignedAlignmentEngineTrustProvider(string root)
{
 var d=Path.Combine(root,"signed-trust");Directory.CreateDirectory(d);var cp=Path.Combine(d,"engine.dll");var mp=Path.Combine(d,"model");Directory.CreateDirectory(mp);File.WriteAllText(cp,"code");File.WriteAllText(Path.Combine(mp,"weights.bin"),"model");
 var clp=Path.Combine(d,"engine-LICENSE.txt");var mlp=Path.Combine(d,"model-LICENSE.txt");File.WriteAllText(clp,"MIT license evidence");File.WriteAllText(mlp,"Apache-2.0 license evidence");
 var ch=WhisperXRuntimeAttestationValidator.ComputeFileSha256(cp);var mh=WhisperXRuntimeAttestationValidator.ComputeDirectoryFingerprint(mp).Sha256;var clh=WhisperXRuntimeAttestationValidator.ComputeFileSha256(clp);var mlh=WhisperXRuntimeAttestationValidator.ComputeFileSha256(mlp);const string kid="ephemeral-test-key",eid="signed-engine";using var signer=ECDsa.Create(ECCurve.NamedCurves.nistP256);var pub=Convert.ToBase64String(signer.ExportSubjectPublicKeyInfo());var now=DateTimeOffset.UtcNow;
 SignedAlignmentEngineManifest M()=>new(1,kid,eid,"1.0",ch,"MIT",clh,"model","rev1",mh,"Apache-2.0",mlh,true,true,true,new[]{"pt-BR"},now.AddMinutes(-1),now.AddHours(1),"manifest1");
 SignedAlignmentEngineManifestEntry E(SignedAlignmentEngineManifest m)=>new(m,Convert.ToBase64String(signer.SignData(JsonSerializer.SerializeToUtf8Bytes(m),HashAlgorithmName.SHA256)),cp,mp,clp,mlp);
 var m=M();var e=E(m);var anchors=new Dictionary<string,string>{{kid,pub}};var cap=new AlignmentEngineCapability(eid,"1.0","model","rev1","MIT","Apache-2.0",new HashSet<string>{"pt-BR"},true,true,true,true,true,true);
 using(var t=new SignedAlignmentEngineTrustProvider(new[]{e},anchors,nowUtc:now))Assert(t.IsTrusted(cap,ch,mh),"14A verifica assinatura e hashes exatos");
 using(var t=new SignedAlignmentEngineTrustProvider(new[]{e},new Dictionary<string,string>(),nowUtc:now))Assert(!t.IsTrusted(cap,ch,mh),"14A falha fechado sem trust anchor");
 using(var t=new SignedAlignmentEngineTrustProvider(new[]{e},anchors,new[]{kid},now))Assert(!t.IsTrusted(cap,ch,mh),"14A rejeita chave revogada");
 using(var t=new SignedAlignmentEngineTrustProvider(new[]{E(m with{ExpiresAtUtc=now.AddMinutes(-1)})},anchors,nowUtc:now))Assert(!t.IsTrusted(cap,ch,mh),"14A rejeita manifesto expirado");
 using(var t=new SignedAlignmentEngineTrustProvider(new[]{e with{SignatureBase64=Convert.ToBase64String(new byte[64])}},anchors,nowUtc:now))Assert(!t.IsTrusted(cap,ch,mh),"14A rejeita assinatura inválida");
 using(var t=new SignedAlignmentEngineTrustProvider(new[]{E(m with{KeyId="unknown"})},anchors,nowUtc:now))Assert(!t.IsTrusted(cap,ch,mh),"14A rejeita chave desconhecida");
 using(var t=new SignedAlignmentEngineTrustProvider(new[]{E(m with{ModelLicenseSpdx="NOASSERTION"})},anchors,nowUtc:now))Assert(!t.IsTrusted(cap,ch,mh),"14A rejeita licença ausente");
 using(var t=new SignedAlignmentEngineTrustProvider(new[]{e},anchors,nowUtc:now))Assert(!t.IsTrusted(cap with{ModelRevision="latest"},ch,mh),"14A rejeita revisão divergente");
 File.AppendAllText(cp,"tamper");using(var t=new SignedAlignmentEngineTrustProvider(new[]{e},anchors,nowUtc:now))Assert(!t.IsTrusted(cap,ch,mh),"14A rejeita payload alterado após assinatura");
 File.WriteAllText(cp,"code");File.AppendAllText(clp,"tamper");using(var t=new SignedAlignmentEngineTrustProvider(new[]{e},anchors,nowUtc:now))Assert(!t.IsTrusted(cap,ch,mh),"14A rejeita arquivo de evidência de licença alterado após assinatura");
}


static void TestVocalInstrumentalGroundTruthContract(string root)
{
    var dir = Path.Combine(root, "ground-truth-contract");
    Directory.CreateDirectory(dir);
    var annotations = new List<SingingCorpusAnnotation>();
    var artifacts = new List<VocalInstrumentalGroundTruthArtifact>();
    const string vocalHash = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    const string instrumentalHash = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
    for (var i = 0; i < 3; i++)
    {
        var annotator = i == 2 ? "adjudicator" : "annotator-" + i;
        var isAdjudicated = i == 2;
        var pairs = new[]
        {
            new VocalInstrumentalGroundTruthEventPair("v-1", "i-1", 1.0, 1.2, "verse-1", "occ-1"),
            new VocalInstrumentalGroundTruthEventPair("v-2", "i-2", 2.0, 2.3, "verse-1", "occ-1"),
            new VocalInstrumentalGroundTruthEventPair("v-3", "i-3", 3.0, 3.4, "chorus-1", "occ-2"),
            new VocalInstrumentalGroundTruthEventPair("v-4", "i-4", 4.0, 4.4, "chorus-1", "occ-2")
        };
        var annotation = new VocalInstrumentalGroundTruthAnnotation(
            VocalInstrumentalGroundTruthContract.CurrentSchemaVersion,
            "recording-1", "song-1", "arrangement-1", vocalHash, instrumentalHash,
            annotator, "rev-1", isAdjudicated, pairs);
        var json = VocalInstrumentalGroundTruthContract.Serialize(annotation);
        var path = annotator + ".ground-truth.json";
        File.WriteAllText(Path.Combine(dir, path), json, new UTF8Encoding(false));
        var sha = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(dir, path)))).ToLowerInvariant();
        annotations.Add(new(annotator, "rev-1", path, sha, isAdjudicated));
        artifacts.Add(new(path, sha, VocalInstrumentalGroundTruthContract.Deserialize(json)));
    }

    var entry = new AuthorizedSingingCorpusEntry(
        "recording-1", "song-1", "arrangement-1", "vocal.wav", vocalHash,
        "instrumental.wav", instrumentalHash, "lyrics.txt",
        new string('c', 64), "rights-ref", "consent-ref", SingingCorpusSplit.Train, annotations);
    var valid = VocalInstrumentalGroundTruthContract.Validate(entry, artifacts, 10, 10);
    Assert(valid.IsValid, "14B.1a accepts two independent annotations and one adjudicated vocal/instrumental event map");

    var insufficientPairs = artifacts.Select((item, index) => index == 0
        ? item with { Annotation = item.Annotation with { EventPairs = item.Annotation.EventPairs.Take(2).ToArray() } }
        : item).ToArray();
    Assert(VocalInstrumentalGroundTruthContract.Validate(entry, insufficientPairs, 10, 10)
            .Errors.Contains("ground_truth_event_pair_count_invalid"),
        "14B.1a requires at least three ordered event pairs, matching the mapper's minimum of three trusted anchors");

    var insufficientOccurrenceCoverage = artifacts.Select((item, index) => index == 0
        ? item with { Annotation = item.Annotation with
            { EventPairs = item.Annotation.EventPairs.Take(3).ToArray() } }
        : item).ToArray();
    Assert(VocalInstrumentalGroundTruthContract.Validate(entry, insufficientOccurrenceCoverage, 10, 10)
            .Errors.Contains("ground_truth_occurrence_anchor_coverage_insufficient"),
        "14C rejects a corpus annotation when any occurrence has fewer than two anchors required by the mapper");

    var roundTrip = VocalInstrumentalGroundTruthContract.Deserialize(
        VocalInstrumentalGroundTruthContract.Serialize(artifacts[0].Annotation));
    Assert(roundTrip.SchemaVersion == 1 && roundTrip.EventPairs.Count == 4 &&
           roundTrip.EventPairs[3].SourceEventId == "v-4" &&
           roundTrip.EventPairs[3].TargetEventId == "i-4",
        "14B.1a strict JSON codec round-trips versioned event-pair identities");

    var wrongAudio = artifacts.Select((item, index) => index == 0
        ? item with { Annotation = item.Annotation with { VocalAudioSha256 = new string('f', 64) } }
        : item).ToArray();
    Assert(VocalInstrumentalGroundTruthContract.Validate(entry, wrongAudio, 10, 10).Errors.Contains("ground_truth_audio_hash_binding_mismatch"),
        "14B.1a rejects ground truth bound to another vocal or instrumental asset");

    var wrongBinding = artifacts.Select((item, index) => index == 0
        ? item with { Sha256 = new string('d', 64) }
        : item).ToArray();
    Assert(VocalInstrumentalGroundTruthContract.Validate(entry, wrongBinding, 10, 10).Errors.Contains("ground_truth_annotation_manifest_binding_mismatch"),
        "14B.1a rejects annotation bytes whose hash differs from the corpus manifest");

    var nonMonotonic = artifacts.Select((item, index) => index == 0
        ? item with { Annotation = item.Annotation with
            { EventPairs = new[] { item.Annotation.EventPairs[0], item.Annotation.EventPairs[2] with
                { TargetTimeSeconds = 0.5 }, item.Annotation.EventPairs[2] } } }
        : item).ToArray();
    Assert(VocalInstrumentalGroundTruthContract.Validate(entry, nonMonotonic, 10, 10).Errors.Contains("ground_truth_event_order_not_strictly_monotonic"),
        "14B.1a rejects non-monotonic vocal-to-instrumental event pairs");

    var sourceOrderRegression = artifacts.Select((item, index) => index == 0
        ? item with { Annotation = item.Annotation with
            { EventPairs = new[]
                {
                    item.Annotation.EventPairs[0],
                    item.Annotation.EventPairs[2] with { TargetTimeSeconds = 2.3, SectionId = "verse-1", OccurrenceId = "occ-1" },
                    item.Annotation.EventPairs[1] with { TargetTimeSeconds = 3.4, SectionId = "verse-1", OccurrenceId = "occ-1" }
                } } }
        : item).ToArray();
    Assert(VocalInstrumentalGroundTruthContract.Validate(entry, sourceOrderRegression, 10, 10).Errors.Contains("ground_truth_event_order_not_strictly_monotonic"),
        "14B.1a preserves serialized source order and rejects source timestamps [1,3,2] even when target timestamps are monotonic");

    var outsideDuration = artifacts.Select((item, index) => index == 0
        ? item with { Annotation = item.Annotation with
            { EventPairs = item.Annotation.EventPairs.Select((pair, pairIndex) => pairIndex == 0
                ? pair with { TargetTimeSeconds = 11 } : pair).ToArray() } }
        : item).ToArray();
    Assert(VocalInstrumentalGroundTruthContract.Validate(entry, outsideDuration, 10, 10).Errors.Contains("ground_truth_event_time_outside_audio"),
        "14B.1a rejects event timestamps beyond the corresponding physical audio duration");

    var duplicateIds = artifacts.Select((item, index) => index == 0
        ? item with { Annotation = item.Annotation with
            { EventPairs = item.Annotation.EventPairs.Select((pair, pairIndex) => pairIndex == 1
                ? pair with { TargetEventId = "i-1" } : pair).ToArray() } }
        : item).ToArray();
    Assert(VocalInstrumentalGroundTruthContract.Validate(entry, duplicateIds, 10, 10).Errors.Contains("ground_truth_event_identity_missing_or_duplicate"),
        "14B.1a rejects duplicate source/target event identities");

    var missingAdjudication = artifacts.Take(2).ToArray();
    Assert(VocalInstrumentalGroundTruthContract.Validate(entry, missingAdjudication, 10, 10).Errors.Contains("ground_truth_requires_two_independent_and_one_adjudicated_annotation"),
        "14B.1a requires two independent annotations and one adjudication");

    var rejectsUnknown = false;
    try
    {
        _ = VocalInstrumentalGroundTruthContract.Deserialize(
            VocalInstrumentalGroundTruthContract.Serialize(artifacts[0].Annotation)
                .Replace("\"schemaVersion\": 1", "\"schemaVersion\": 1, \"unknown\": true", StringComparison.Ordinal));
    }
    catch (JsonException) { rejectsUnknown = true; }
    Assert(rejectsUnknown, "14B.1a strict JSON codec rejects unknown properties");
}

static void TestAuthorizedSingingCorpusManifestJson()
{
    var fixturePath = Path.Combine(
        AppContext.BaseDirectory,
        "Fixtures",
        "authorized-corpus",
        "manifest.synthetic.example.json");
    var fixtureJson = File.ReadAllText(fixturePath, new UTF8Encoding(false, true));
    var manifest = AuthorizedSingingCorpusManifestJson.Deserialize(fixtureJson);

    Assert(manifest.SchemaVersion == 1 && manifest.LanguageTag == "pt-BR" &&
           manifest.Recordings.Count == 3,
        "14E.2a reads the synthetic authorized-corpus schema 1 fixture");
    Assert(manifest.Recordings.Select(item => item.Split).SequenceEqual(new[]
        {
            SingingCorpusSplit.Train,
            SingingCorpusSplit.Calibration,
            SingingCorpusSplit.Holdout
        }),
        "14E.2a deserializes Train/Calibration/Holdout as stable textual enum values");

    var serialized = AuthorizedSingingCorpusManifestJson.Serialize(manifest);
    Assert(serialized.Contains("\"schemaVersion\": 1", StringComparison.Ordinal) &&
           serialized.Contains("\"split\": \"train\"", StringComparison.Ordinal) &&
           !serialized.Contains("\"split\": 0", StringComparison.Ordinal),
        "14E.2a writes deterministic camelCase JSON and textual split values");

    var roundTripped = AuthorizedSingingCorpusManifestJson.Deserialize(serialized);
    Assert(roundTripped.Recordings[1].RelativeInstrumentalAudioPath == "synthetic-only/instrumental-02.wav" &&
           roundTripped.Recordings[2].Annotations.Count == 3 &&
           roundTripped.Recordings[2].Annotations.Single(item => item.IsAdjudicated).AnnotatorId == "fixture-adjudicator",
        "14E.2a preserves vocal/playback metadata and independent/adjudicated annotations through round-trip");

    var rejectsUnknownEnum = false;
    try
    {
        _ = AuthorizedSingingCorpusManifestJson.Deserialize(
            fixtureJson.Replace("\"split\": \"train\"", "\"split\": \"unregistered\"", StringComparison.Ordinal));
    }
    catch (JsonException) { rejectsUnknownEnum = true; }
    Assert(rejectsUnknownEnum, "14E.2a rejects unknown singing-corpus split names");

    var rejectsNumericEnum = false;
    try
    {
        _ = AuthorizedSingingCorpusManifestJson.Deserialize(
            fixtureJson.Replace("\"split\": \"train\"", "\"split\": 0", StringComparison.Ordinal));
    }
    catch (JsonException) { rejectsNumericEnum = true; }
    Assert(rejectsNumericEnum, "14E.2a rejects numeric split values");

    var rejectsUnknownProperty = false;
    try
    {
        _ = AuthorizedSingingCorpusManifestJson.Deserialize(
            fixtureJson.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 1,\"unexpected\":true", StringComparison.Ordinal));
    }
    catch (JsonException) { rejectsUnknownProperty = true; }
    Assert(rejectsUnknownProperty, "14E.2a rejects unknown JSON properties");

    var rejectsMissingAnnotations = false;
    try
    {
        var missingAnnotations = fixtureJson.Replace(
            "\"annotations\": [",
            "\"annotationsRemoved\": [",
            StringComparison.Ordinal);
        _ = AuthorizedSingingCorpusManifestJson.Deserialize(missingAnnotations);
    }
    catch (JsonException) { rejectsMissingAnnotations = true; }
    Assert(rejectsMissingAnnotations, "14E.2a rejects a corpus recording without its annotations collection");

    Assert(fixtureJson.Contains("fixture-only-not-rights-evidence", StringComparison.Ordinal) &&
           fixtureJson.Contains("fixture-only-not-consent-evidence", StringComparison.Ordinal) &&
           fixtureJson.Contains("synthetic-only/", StringComparison.Ordinal),
        "14E.2b fixture labels remain explicit placeholders, never authorization or corpus evidence");

    var operationalCaseManifest = """
    {"cases":[{"id":"sample","audio":"audio/sample.wav","lyrics_file":"lyrics/sample.txt"}]}
    """;
    using var operationalJson = JsonDocument.Parse(operationalCaseManifest);
    Assert(operationalJson.RootElement.TryGetProperty("cases", out var cases) &&
           cases.GetArrayLength() == 1 &&
           !operationalJson.RootElement.TryGetProperty("schemaVersion", out _) &&
           !operationalJson.RootElement.TryGetProperty("recordings", out _),
        "14E.2b keeps operational cases[] distinct from the research-grade authorized-corpus schema");

    var rejectsFixtureNotice = false;
    try
    {
        _ = AuthorizedSingingCorpusManifestJson.Deserialize(
            fixtureJson.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 1,\"_fixtureNotice\":\"SYNTHETIC_TEST_ONLY_NOT_AUTHORIZATION_OR_REAL_MEDIA\"", StringComparison.Ordinal));
    }
    catch (JsonException) { rejectsFixtureNotice = true; }
    Assert(rejectsFixtureNotice,
        "14E.2b confirms synthetic notice metadata stays outside the strict corpus JSON schema");
}

static void TestAuthorizedSingingCorpusManifest(string root)
{
    var dir = Path.Combine(root, "authorized-corpus");
    Directory.CreateDirectory(dir);
    var entries = new List<AuthorizedSingingCorpusEntry>();
    static string HashFile(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream)).ToLowerInvariant();
    }
    for (var i = 0; i < 3; i++)
    {
        var prefix = "song" + i;
        var vocal = prefix + "-vocal.wav";
        var instrumental = prefix + "-instrumental.wav";
        var lyrics = prefix + ".txt";
        var vocalBytes = MakeWav();
        vocalBytes[44] = (byte)(i + 10);
        File.WriteAllBytes(Path.Combine(dir, vocal), vocalBytes);
        var instrumentalBytes = MakeWav();
        instrumentalBytes[44] = (byte)(i + 20);
        File.WriteAllBytes(Path.Combine(dir, instrumental), instrumentalBytes);
        File.WriteAllText(Path.Combine(dir, lyrics), "Letra autorizada " + i);
        var vocalMetadata = WaveAudioMetadataReader.Read(Path.Combine(dir, vocal));
        var instrumentalMetadata = WaveAudioMetadataReader.Read(Path.Combine(dir, instrumental));
        Assert(vocalMetadata.SampleRate == 8000 && vocalMetadata.Channels == 1 &&
               instrumentalMetadata.SampleRate == 8000 && instrumentalMetadata.Channels == 1,
            "14E uses structurally valid PCM WAV fixtures for vocal and instrumental references");
        var annotations = new List<SingingCorpusAnnotation>();
        foreach (var who in new[] { "annotator-a", "annotator-b", "adjudicator" })
        {
            var path = prefix + "-" + who + ".json";
            File.WriteAllText(Path.Combine(dir, path), "{\"recording\":\"" + prefix + "\",\"reviewer\":\"" + who + "\"}");
            annotations.Add(new(who, "rev1", path, HashFile(Path.Combine(dir, path)), who == "adjudicator"));
        }
        entries.Add(new(prefix, "song-identity-" + i, "arrangement-" + i,
            vocal, HashFile(Path.Combine(dir, vocal)),
            instrumental, HashFile(Path.Combine(dir, instrumental)),
            lyrics, HashFile(Path.Combine(dir, lyrics)),
            "rights-ref-" + i, "consent-ref-" + i, (SingingCorpusSplit)i, annotations));
    }

    var manifest = new AuthorizedSingingCorpusManifest(1, "pt-BR", "test-owner", DateTimeOffset.UtcNow, entries);
    File.WriteAllText(Path.Combine(dir, "manifest.json"), AuthorizedSingingCorpusManifestJson.Serialize(manifest));
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(manifest, dir).IsValid,
        "14E validates vocal/instrumental pairs, lyrics, hashes, independent annotations and adjudication");

    var v2Entries = new List<AuthorizedSingingCorpusEntry>();
    for (var i = 0; i < entries.Count; i++)
    {
        var rightsPath = "song" + i + "-rights-evidence.txt";
        var consentPath = "song" + i + "-consent-evidence.txt";
        File.WriteAllText(Path.Combine(dir, rightsPath), "synthetic rights evidence fixture " + i);
        File.WriteAllText(Path.Combine(dir, consentPath), "synthetic consent evidence fixture " + i);
        v2Entries.Add(entries[i] with
        {
            RightsEvidencePath = rightsPath,
            RightsEvidenceSha256 = HashFile(Path.Combine(dir, rightsPath)),
            ConsentEvidencePath = consentPath,
            ConsentEvidenceSha256 = HashFile(Path.Combine(dir, consentPath))
        });
    }
    var manifestV2 = manifest with { SchemaVersion = 2, Recordings = v2Entries };
    File.WriteAllText(Path.Combine(dir, "manifest-v2.json"), AuthorizedSingingCorpusManifestJson.Serialize(manifestV2));
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(manifestV2, dir).IsValid,
        "14L.1 schema v2 validates separate rights and consent evidence files by SHA-256");
    // One real permission may cover multiple songs and both rights/consent scopes.
    var sharedEvidence = manifestV2 with
    {
        Recordings = v2Entries.Select(entry => entry with
        {
            RightsEvidencePath = v2Entries[0].RightsEvidencePath,
            RightsEvidenceSha256 = v2Entries[0].RightsEvidenceSha256,
            ConsentEvidencePath = v2Entries[0].RightsEvidencePath,
            ConsentEvidenceSha256 = v2Entries[0].RightsEvidenceSha256
        }).ToArray()
    };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(sharedEvidence, dir).IsValid,
        "14L validates a shared nonempty permission document without requiring artificial copies");

    var emptyPermissionPath = Path.Combine(dir, "empty-permission.txt");
    File.WriteAllText(emptyPermissionPath, "");
    var emptyPermission = manifestV2 with
    {
        Recordings = new[] { v2Entries[0] with
        {
            RightsEvidencePath = Path.GetFileName(emptyPermissionPath),
            RightsEvidenceSha256 = HashFile(emptyPermissionPath)
        }, v2Entries[1], v2Entries[2] }
    };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(emptyPermission, dir).Errors.Contains("rights_evidence_asset_empty"),
        "14L rejects an empty permission document even with a correct SHA-256");

    var disguisedEvidence = manifestV2 with
    {
        Recordings = new[] { v2Entries[0] with
        {
            ConsentEvidencePath = entries[1].RelativeLyricsPath,
            ConsentEvidenceSha256 = entries[1].LyricsSha256
        }, v2Entries[1], v2Entries[2] }
    };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(disguisedEvidence, dir).Errors.Contains("corpus_asset_path_reused"),
        "14L still rejects evidence reusing a future recording's lyric asset");

    var badSharedEvidence = sharedEvidence with
    {
        Recordings = new[] { sharedEvidence.Recordings[0], sharedEvidence.Recordings[1] with
        {
            ConsentEvidenceSha256 = new string('0', 64)
        }, sharedEvidence.Recordings[2] }
    };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(badSharedEvidence, dir).Errors.Contains("consent_evidence_hash_mismatch"),
        "14L verifies every shared document binding rather than trusting the first reference");

    var badRightsEvidence = manifestV2 with
    {
        Recordings = new[] { v2Entries[0] with { RightsEvidenceSha256 = new string('0',64) }, v2Entries[1], v2Entries[2] }
    };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(badRightsEvidence, dir).Errors.Contains("rights_evidence_hash_mismatch"),
        "14L.1 rejects a rights evidence document whose bytes differ from its manifest hash");
    var badConsentEvidence = manifestV2 with
    {
        Recordings = new[] { v2Entries[0] with { ConsentEvidenceSha256 = new string('0',64) }, v2Entries[1], v2Entries[2] }
    };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(badConsentEvidence, dir).Errors.Contains("consent_evidence_hash_mismatch"),
        "14L.2 rejects a consent evidence document whose bytes differ from its manifest hash");
    var traversingEvidencePath = manifestV2 with
    {
        Recordings = new[] { v2Entries[0] with { RightsEvidencePath = "../outside-rights.txt" }, v2Entries[1], v2Entries[2] }
    };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(traversingEvidencePath, dir).Errors.Contains("rights_evidence_path_traversal"),
        "14L.2 rejects rights evidence paths that escape the corpus root");
    var missingConsentEvidence = manifestV2 with
    {
        Recordings = new[] { v2Entries[0] with { ConsentEvidencePath = null }, v2Entries[1], v2Entries[2] }
    };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(missingConsentEvidence, dir).Errors.Contains("rights_consent_evidence_binding_missing"),
        "14L.2 requires both rights and consent evidence assets for schema v2");




    var invalidSplit = manifest with { Recordings = new[] { entries[0] with { Split = (SingingCorpusSplit)99 }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(invalidSplit, dir).Errors.Contains("recording_split_invalid"),
        "14E rejects undefined split enum values");

    var leaked = manifest with { Recordings = new[] { entries[0], entries[1] with { SongIdentity = entries[0].SongIdentity }, entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(leaked, dir).Errors.Contains("song_identity_leaks_across_splits"),
        "14E rejects song identity leakage across partitions");

    var missingReview = manifest with { Recordings = new[] { entries[0] with { Annotations = entries[0].Annotations.Take(1).ToArray() }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(missingReview, dir).Errors.Contains("two_independent_annotations_and_one_adjudication_required"),
        "14E requires two independent annotations and one adjudication");

    var wrongHash = manifest with { Recordings = new[] { entries[0] with { VocalAudioSha256 = new string('f', 64) }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(wrongHash, dir).Errors.Contains("vocal_hash_mismatch"),
        "14E recomputes the vocal reference hash");

    var traversal = manifest with { Recordings = new[] { entries[0] with { RelativeLyricsPath = "../outside.txt" }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(traversal, dir).Errors.Contains("lyrics_path_traversal"),
        "14E blocks path traversal in lyric assets");

    var duplicateAnnotator = manifest with { Recordings = new[] { entries[0] with { Annotations = new[] { entries[0].Annotations[0], entries[0].Annotations[0] with { AnnotationRevision = "rev2" }, entries[0].Annotations[2] } }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(duplicateAnnotator, dir).Errors.Contains("annotation_identity_or_hash_invalid"),
        "14E rejects duplicate annotator identities");

    var multipleAdjudicators = manifest with { Recordings = new[] { entries[0] with { Annotations = entries[0].Annotations.Select(a => a with { IsAdjudicated = a.AnnotatorId != "annotator-a" }).ToArray() }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(multipleAdjudicators, dir).Errors.Contains("two_independent_annotations_and_one_adjudication_required"),
        "14E requires exactly one adjudication");

    var reusedPath = manifest with { Recordings = new[] { entries[0] with { RelativeLyricsPath = entries[0].Annotations[0].RelativePath, LyricsSha256 = entries[0].Annotations[0].Sha256 }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(reusedPath, dir).Errors.Contains("corpus_asset_path_reused"),
        "14E rejects reusing one file for different corpus assets");

    var emptyLyricsPath = Path.Combine(dir, "empty-lyrics.txt");
    File.WriteAllText(emptyLyricsPath, string.Empty);
    var emptyLyrics = manifest with { Recordings = new[] { entries[0] with { RelativeLyricsPath = "empty-lyrics.txt", LyricsSha256 = HashFile(emptyLyricsPath) }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(emptyLyrics, dir).Errors.Contains("lyrics_asset_empty"),
        "14E rejects empty lyric assets");

    var missingRights = manifest with { Recordings = new[] { entries[0] with { RightsReference = "", ConsentReference = "" }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(missingRights, dir).Errors.Contains("rights_or_consent_reference_missing"),
        "14E requires rights and consent references");

    var missingAsset = manifest with { Recordings = new[] { entries[0] with { RelativeVocalAudioPath = "missing-vocal.wav" }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(missingAsset, dir).Errors.Contains("vocal_asset_unreadable"),
        "14E.2c rejects missing vocal assets without accepting a metadata-only manifest");

    var absoluteAsset = manifest with { Recordings = new[] { entries[0] with { RelativeLyricsPath = Path.GetFullPath(Path.Combine(dir, entries[0].RelativeLyricsPath)) }, entries[1], entries[2] } };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(absoluteAsset, dir).Errors.Contains("lyrics_path_or_hash_invalid"),
        "14E.2c rejects absolute asset paths even when they point inside the corpus root");

    var duplicateBytesPath = Path.Combine(dir, "song0-instrumental-duplicate.wav");
    File.Copy(Path.Combine(dir, entries[0].RelativeVocalAudioPath), duplicateBytesPath);
    var duplicateBytesEntry = entries[0] with
    {
        RelativeInstrumentalAudioPath = Path.GetFileName(duplicateBytesPath),
        InstrumentalAudioSha256 = entries[0].VocalAudioSha256
    };
    var duplicateBytes = manifest with { Recordings = new[] { duplicateBytesEntry, entries[1], entries[2] } };
    var duplicateByteErrors = AuthorizedSingingCorpusManifestValidator.Validate(duplicateBytes, dir).Errors;
    Assert(duplicateByteErrors.Contains("instrumental_duplicate_content_hash"),
        "14E.2c rejects different asset paths that contain duplicate bytes; errors=" + string.Join(",", duplicateByteErrors));

    var invalidUtf8Path = Path.Combine(dir, "invalid-utf8-lyrics.txt");
    File.WriteAllBytes(invalidUtf8Path, new byte[] { 0xC3, 0x28 });
    var invalidUtf8 = manifest with
    {
        Recordings = new[] { entries[0] with
        {
            RelativeLyricsPath = Path.GetFileName(invalidUtf8Path),
            LyricsSha256 = HashFile(invalidUtf8Path)
        }, entries[1], entries[2] }
    };
    Assert(AuthorizedSingingCorpusManifestValidator.Validate(invalidUtf8, dir).Errors.Contains("lyrics_asset_unreadable"),
        "14E.2c rejects lyrics that are not valid UTF-8 even when their byte hash matches");
}


static void TestVocalInstrumentalGroundTruthLoader(string root)
{
    var dir = Path.Combine(root, "ground-truth-loader");
    Directory.CreateDirectory(dir);
    static byte[] CreatePcmWav(int seed)
    {
        const int dataBytes = 32000;
        var bytes = new byte[44 + dataBytes];
        "RIFF"u8.CopyTo(bytes.AsSpan(0, 4));
        BitConverter.GetBytes(bytes.Length - 8).CopyTo(bytes, 4);
        "WAVE"u8.CopyTo(bytes.AsSpan(8, 4));
        "fmt "u8.CopyTo(bytes.AsSpan(12, 4));
        BitConverter.GetBytes(16).CopyTo(bytes, 16);
        BitConverter.GetBytes((short)1).CopyTo(bytes, 20);
        BitConverter.GetBytes((short)1).CopyTo(bytes, 22);
        BitConverter.GetBytes(8000).CopyTo(bytes, 24);
        BitConverter.GetBytes(16000).CopyTo(bytes, 28);
        BitConverter.GetBytes((short)2).CopyTo(bytes, 32);
        BitConverter.GetBytes((short)16).CopyTo(bytes, 34);
        "data"u8.CopyTo(bytes.AsSpan(36, 4));
        BitConverter.GetBytes(dataBytes).CopyTo(bytes, 40);
        for (var i = 44; i < bytes.Length; i++) bytes[i] = (byte)((i + seed) % 251);
        return bytes;
    }
    static string Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    var recordings = new List<AuthorizedSingingCorpusEntry>();
    for (var index = 0; index < 3; index++)
    {
        var id = "loader-recording-" + index;
        var vocalPath = id + "-vocal.wav";
        var instrumentalPath = id + "-instrumental.wav";
        var lyricsPath = id + ".txt";
        File.WriteAllBytes(Path.Combine(dir, vocalPath), CreatePcmWav(index + 1));
        File.WriteAllBytes(Path.Combine(dir, instrumentalPath), CreatePcmWav(index + 21));
        File.WriteAllText(Path.Combine(dir, lyricsPath), "Letra PT-BR autorizada " + index, new UTF8Encoding(false));
        var vocalHash = Hash(Path.Combine(dir, vocalPath));
        var instrumentalHash = Hash(Path.Combine(dir, instrumentalPath));
        var annotationRows = new List<SingingCorpusAnnotation>();
        for (var reviewer = 0; reviewer < 3; reviewer++)
        {
            var annotator = reviewer == 2 ? "adjudicator" : "reviewer-" + reviewer;
            var annotation = new VocalInstrumentalGroundTruthAnnotation(
                1, id, "song-" + index, "arrangement-" + index,
                vocalHash, instrumentalHash, annotator, "r1", reviewer == 2,
                new[]
                {
                    new VocalInstrumentalGroundTruthEventPair("v1", "i1", 0.1, 0.12, "verse", "occ1"),
                    new VocalInstrumentalGroundTruthEventPair("v2", "i2", 0.5, 0.54, "verse", "occ1"),
                    new VocalInstrumentalGroundTruthEventPair("v3", "i3", 1.0, 1.05, "chorus", "occ2"),
                    new VocalInstrumentalGroundTruthEventPair("v4", "i4", 1.5, 1.55, "chorus", "occ2")
                });
            var annotationPath = id + "-" + annotator + ".json";
            File.WriteAllText(Path.Combine(dir, annotationPath),
                VocalInstrumentalGroundTruthContract.Serialize(annotation), new UTF8Encoding(false));
            annotationRows.Add(new(annotator, "r1", annotationPath, Hash(Path.Combine(dir, annotationPath)), reviewer == 2));
        }
        recordings.Add(new(id, "song-" + index, "arrangement-" + index,
            vocalPath, vocalHash, instrumentalPath, instrumentalHash,
            lyricsPath, Hash(Path.Combine(dir, lyricsPath)),
            "rights-ref-" + index, "consent-ref-" + index,
            (SingingCorpusSplit)index, annotationRows));
    }

    var manifest = new AuthorizedSingingCorpusManifest(1, "pt-BR", "loader-test-owner",
        DateTimeOffset.UtcNow, recordings);
    var loaded = VocalInstrumentalGroundTruthLoader.Load(manifest, dir, recordings[0].RecordingId);
    Assert(loaded.IsSuccess && loaded.Artifacts.Count == 3 &&
           loaded.VocalDurationSeconds == 2 && loaded.InstrumentalDurationSeconds == 2,
        "14B.1b loads strict ground truth only after physical corpus/hash/WAV validation");

    var localMatch = LocalVocalInstrumentalGroundTruthRepository.LoadMatching(
        manifest, dir, recordings[0].VocalAudioSha256, recordings[0].InstrumentalAudioSha256);
    Assert(localMatch.IsLoaded && localMatch.GroundTruth?.IsSuccess == true &&
           localMatch.RecordingId == recordings[0].RecordingId &&
           !localMatch.TrustEstablished && !localMatch.RightsEvidenceComplete &&
           localMatch.DiagnosticOnly && !localMatch.CanSatisfyAcceptanceGate,
        "14B.3 repository resolves the local pair but never invents trust or acceptance");

    var noPair = LocalVocalInstrumentalGroundTruthRepository.LoadMatching(
        manifest, dir, new string('f', 64), recordings[0].InstrumentalAudioSha256);
    Assert(!noPair.IsLoaded && noPair.ReasonCode == "ground_truth_audio_pair_not_found",
        "14B.3 repository fails closed when audio hashes do not identify a corpus pair");

    Assert(VocalInstrumentalTransferDiagnostics.DescribeUnavailable(localMatch)
               .Contains("sem candidatos", StringComparison.Ordinal) &&
           VocalInstrumentalTransferDiagnostics.DescribeUnavailable(noPair)
               .Contains(noPair.ReasonCode, StringComparison.Ordinal),
        "14B.3 distinguishes absent candidates from missing reference audio pairs");

    var manifestPath = Path.Combine(dir, LocalVocalInstrumentalGroundTruthRepository.ManifestFileName);
    File.WriteAllText(manifestPath, AuthorizedSingingCorpusManifestJson.Serialize(manifest), new UTF8Encoding(false));
    var diskMatch = LocalVocalInstrumentalGroundTruthRepository.LoadMatchingFromDirectory(
        dir, recordings[0].VocalAudioSha256, recordings[0].InstrumentalAudioSha256);
    Assert(diskMatch.IsLoaded && diskMatch.ManifestSha256.Length == 64,
        "14B.3 repository reads a strict local manifest and records its SHA-256");

    // Rebind the modified bytes so that these checks exercise parsing after hash validation.
    var adjudicated = recordings[0].Annotations.Single(row => row.IsAdjudicated);
    var originalJson = File.ReadAllText(Path.Combine(dir, adjudicated.RelativePath));
    VocalInstrumentalGroundTruthLoadResult LoadFirstEvent(string? omittedTime)
    {
        var document = System.Text.Json.Nodes.JsonNode.Parse(originalJson)!;
        var firstPair = document["eventPairs"]![0]!.AsObject();
        if (omittedTime is null)
        {
            firstPair["sourceTimeSeconds"] = 0;
            firstPair["targetTimeSeconds"] = 0;
        }
        else
        {
            firstPair.Remove(omittedTime);
        }

        const string fileName = "first-event-variant.json";
        var path = Path.Combine(dir, fileName);
        File.WriteAllText(path, document.ToJsonString(), new UTF8Encoding(false));
        var variant = adjudicated with { RelativePath = fileName, Sha256 = Hash(path) };
        var entries = recordings.ToArray();
        entries[0] = entries[0] with
        {
            Annotations = entries[0].Annotations.Select(row => row.IsAdjudicated ? variant : row).ToArray()
        };
        return VocalInstrumentalGroundTruthLoader.Load(manifest with { Recordings = entries }, dir, entries[0].RecordingId);
    }

    var zero = LoadFirstEvent(null);
    Assert(zero.IsSuccess && zero.Artifacts.Single(item => item.Annotation.IsAdjudicated)
               .Annotation.EventPairs[0] is { SourceTimeSeconds: 0, TargetTimeSeconds: 0 },
        "14B.1b accepts explicit zero timestamps at the start of the audio");
    foreach (var field in new[] { "sourceTimeSeconds", "targetTimeSeconds" })
    {
        var incomplete = LoadFirstEvent(field);
        Assert(!incomplete.IsSuccess && incomplete.Errors.Contains("ground_truth_asset_read_or_parse_failed"),
            $"14B.1b rejects a missing first {field} even when the annotation hash matches");
    }

    var missing = VocalInstrumentalGroundTruthLoader.Load(manifest, dir, "unknown-recording");
    Assert(!missing.IsSuccess && missing.Errors.Contains("ground_truth_recording_not_found"),
        "14B.1b fails closed for unknown recording identities");

    var tamperedPath = Path.Combine(dir, recordings[0].Annotations[0].RelativePath);
    File.AppendAllText(tamperedPath, " ");
    var tampered = VocalInstrumentalGroundTruthLoader.Load(manifest, dir, recordings[0].RecordingId);
    Assert(!tampered.IsSuccess && tampered.Errors.Contains("ground_truth_corpus_manifest_invalid") &&
           tampered.Errors.Contains("annotation_hash_mismatch"),
        "14B.1b fails closed when the physical annotation hash no longer matches the corpus manifest");
}

static void TestAutonomousAlignmentEvidenceContracts()
{
    const string audioHash = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    const string lyricsHash = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
    const string modelHash = "cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc";
    const string calibration = "ptbr-singing-cal-v1";
    var now = DateTimeOffset.UtcNow;
    var lyrics = "Graça que me alcançou\nCristo me salvou";
    var words = new List<WordCue>
    {
        new() { StartSeconds = 0.2, EndSeconds = 0.8, Text = "Graça", Confidence = 1 },
        new() { StartSeconds = 0.9, EndSeconds = 1.4, Text = "que", Confidence = 1 },
        new() { StartSeconds = 1.5, EndSeconds = 2.1, Text = "me", Confidence = 1 },
        new() { StartSeconds = 2.2, EndSeconds = 3.0, Text = "alcançou", Confidence = 1 },
        new() { StartSeconds = 3.2, EndSeconds = 3.8, Text = "Cristo", Confidence = 1 },
        new() { StartSeconds = 3.9, EndSeconds = 4.4, Text = "me", Confidence = 1 },
        new() { StartSeconds = 4.5, EndSeconds = 5.5, Text = "salvou", Confidence = 1 }
    };
    AlignmentEngineCapability Engine(string id) => new(
        id, "1.0.0", id + "-pt", "rev-1", "MIT", "Apache-2.0",
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "pt-BR" },
        true, true, true, true, true, true);
    AlignmentMetricProvenance Provenance() => new(
        "trusted-test-evaluator", "1.0.0", modelHash, modelHash, modelHash,
        "test-harness", "1.0.0", "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd");
    AlignmentCandidateMetric Metric(AlignmentEvidenceDimension dimension, double value, string unit) =>
        new(dimension, value, unit, calibration) { Provenance = Provenance() };
    AlignmentCandidate Candidate(string id) => new(
        id, id, "1.0.0", id + "-pt", "rev-1",
        audioHash, lyricsHash, audioHash, "pt-BR",
        AlignmentCandidateStatus.Succeeded, true, true, 10,
        words.Select(word => new WordCue
        {
            StartSeconds = word.StartSeconds, EndSeconds = word.EndSeconds,
            Text = word.Text, Confidence = word.Confidence
        }).ToArray(),
        new[]
        {
            Metric(AlignmentEvidenceDimension.Acoustic, 0.95, "normalized"),
            Metric(AlignmentEvidenceDimension.Structural, 1.0, "ratio"),
            Metric(AlignmentEvidenceDimension.Temporal, 0.98, "normalized")
        });
    AlignmentEvidenceBundle Bundle() => new(
        1, "recording-ptbr-01", audioHash, lyricsHash, "pt-BR", 10,
        AlignmentEvidenceValidator.CountWords(lyrics), lyrics,
        new[] { Engine("engine-a"), Engine("engine-b") },
        new[] { Candidate("engine-a"), Candidate("engine-b") },
        calibration, true, now)
    {
        CalibrationAttestation = new AlignmentCalibrationAttestation(calibration,
            "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd",
            modelHash, "trusted-test-evaluator", "1.0.0")
    };

    var valid = Bundle();
    var validResult = AlignmentEvidenceValidator.Validate(valid);
    Assert(validResult.IsValid, "N6 aceita pacote de evidências estruturalmente íntegro");

    var badAudio = Bundle() with
    {
        Candidates = new[] { Candidate("engine-a") with { AudioSha256 = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd" }, Candidate("engine-b") }
    };
    Assert(!AlignmentEvidenceValidator.Validate(badAudio).IsValid &&
           AlignmentEvidenceValidator.Validate(badAudio).Errors.Contains("candidate_audio_identity_mismatch"),
        "N6 rejeita candidato alinhado em áudio diferente");

    var badSourceAudio = Bundle() with
    {
        Candidates = new[] { Candidate("engine-a") with { SourceAudioSha256 = modelHash }, Candidate("engine-b") }
    };
    Assert(AlignmentEvidenceValidator.Validate(badSourceAudio).Errors.Contains("candidate_source_audio_identity_mismatch"),
        "14J.1 rejects a candidate whose source-audio hash is not bound to the evidence bundle");

    var separateSourceAudio = Bundle() with
    {
        SourceAudioSha256 = modelHash,
        Candidates = new[] { Candidate("engine-a") with { SourceAudioSha256 = modelHash },
                              Candidate("engine-b") with { SourceAudioSha256 = modelHash } }
    };
    Assert(AlignmentEvidenceValidator.Validate(separateSourceAudio).IsValid,
        "14J.1 accepts independent vocal-source and instrumental-target hashes when both are explicitly bound");

    var badLyrics = Bundle() with
    {
        Candidates = new[] { Candidate("engine-a") with { LyricsSha256 = audioHash }, Candidate("engine-b") }
    };
    Assert(AlignmentEvidenceValidator.Validate(badLyrics).Errors.Contains("candidate_lyrics_identity_mismatch"),
        "N6 rejeita candidato alinhado em revisão de letra diferente");

    var badModelLicense = Bundle() with
    {
        AvailableEngines = new[] { Engine("engine-a") with { ModelLicenseSpdx = "unknown" }, Engine("engine-b") }
    };
    Assert(AlignmentEvidenceValidator.Validate(badModelLicense).Errors.Contains("engine_license_unknown"),
        "N6 rejeita engine ou modelo com licença desconhecida");

    var badModelRevision = Bundle() with
    {
        AvailableEngines = new[] { Engine("engine-a") with { ModelRevision = "" }, Engine("engine-b") }
    };
    Assert(AlignmentEvidenceValidator.Validate(badModelRevision).Errors.Contains("engine_identity_incomplete"),
        "N6 exige revisão fixada do modelo");

    var badDuration = Bundle() with
    {
        Candidates = new[] { Candidate("engine-a") with { AudioDurationSeconds = double.NaN }, Candidate("engine-b") }
    };
    Assert(AlignmentEvidenceValidator.Validate(badDuration).Errors.Contains("candidate_duration_mismatch"),
        "N6 rejeita duração não finita");

    var badTimeline = Bundle() with
    {
        Candidates = new[] { Candidate("engine-a") with
            {
                Words = new[] { new WordCue { StartSeconds = 5, EndSeconds = 4, Text = "inválido" } }
            }, Candidate("engine-b") }
    };
    Assert(AlignmentEvidenceValidator.Validate(badTimeline).Errors.Contains("candidate_timeline_invalid"),
        "N6 rejeita timeline fora de ordem ou intervalo inválido");

    var badMetric = Bundle() with
    {
        Candidates = new[] { Candidate("engine-a") with
            {
                Metrics = new[] { Metric(AlignmentEvidenceDimension.Acoustic, double.NaN, "ratio") }
            }, Candidate("engine-b") }
    };
    Assert(AlignmentEvidenceValidator.Validate(badMetric).Errors.Contains("candidate_metric_invalid"),
        "N6 rejeita métrica NaN");

    var blockedNoHoldout = Bundle() with { HasPreRegisteredHoldoutEvidence = false };
    var noHoldoutDecision = AutonomousAlignmentPromotionPolicy.Evaluate(blockedNoHoldout, "engine-a", calibration);
    Assert(noHoldoutDecision.Status == AlignmentPromotionStatus.Blocked &&
           noHoldoutDecision.FailedGates.Contains("holdout_evidence_missing") &&
           !noHoldoutDecision.CanApplyAutomatically,
        "N6 não promove sem benchmark holdout pré-registrado");

    var blockedWrongCalibration = Bundle();
    var wrongCalibrationDecision = AutonomousAlignmentPromotionPolicy.Evaluate(
        blockedWrongCalibration, "engine-a", "other-calibration");
    Assert(wrongCalibrationDecision.Status == AlignmentPromotionStatus.Blocked &&
           wrongCalibrationDecision.FailedGates.Contains("calibration_id_mismatch"),
        "N6 não usa calibração de benchmark diferente");

    var blockedOneEngine = Bundle() with
    {
        Candidates = new[] { Candidate("engine-a"), Candidate("engine-b") with { IsIndependentEvidenceSource = false } }
    };
    var oneEngineDecision = AutonomousAlignmentPromotionPolicy.Evaluate(blockedOneEngine, "engine-a", calibration);
    Assert(oneEngineDecision.FailedGates.Contains("independent_engine_count_insufficient"),
        "N6 exige evidências independentes de mais de uma engine");

    var incompleteCandidate = Bundle() with
    {
        Candidates = new[] { Candidate("engine-a") with
            {
                Metrics = new[] { new AlignmentCandidateMetric(AlignmentEvidenceDimension.Lexical, 0.99, "ratio", calibration) { Provenance = Provenance() } }
            }, Candidate("engine-b") }
    };
    var incompleteDecision = AutonomousAlignmentPromotionPolicy.Evaluate(incompleteCandidate, "engine-a", calibration);
    Assert(incompleteDecision.Status == AlignmentPromotionStatus.Blocked &&
           incompleteDecision.FailedGates.Contains("calibrated_acoustic_evidence_missing") &&
           incompleteDecision.FailedGates.Contains("structural_validation_missing") &&
           incompleteDecision.FailedGates.Contains("calibrated_temporal_evidence_missing"),
        "N6 não confunde score lexical com confiança acústica/temporal calibrada");

    var succeededWithRetryBlocked = Bundle() with
    {
        Candidates = new[] { Candidate("engine-a"), Candidate("engine-b") with { Status = AlignmentCandidateStatus.TimedOut } }
    };
    var timeoutValidation = AlignmentEvidenceValidator.Validate(succeededWithRetryBlocked);
    Assert(timeoutValidation.IsValid,
        "N6 preserva timeout como estado diagnóstico sem contaminar identidade da evidência");

    var untrustedDecision = AutonomousAlignmentPromotionPolicy.Evaluate(valid, "engine-a", calibration);
    Assert(untrustedDecision.Status == AlignmentPromotionStatus.Blocked &&
           untrustedDecision.FailedGates.Contains("calibration_attestation_untrusted") &&
           !untrustedDecision.CanApplyAutomatically,
        "N6 bloqueia promoção sem provedor confiável configurado");

    var trustedDecision = AutonomousAlignmentPromotionPolicy.Evaluate(valid, "engine-a", calibration,
        trustProvider: new TestAlignmentEvidenceTrustProvider());
    Assert(trustedDecision.Status == AlignmentPromotionStatus.Approved &&
           trustedDecision.EvidenceCandidateIds.Count == 2,
        "N6 permite testar a política com provider falso; isso não comprova sincronismo real");
}


static async Task TestQwen3AsrWorkerClientExecution(string root)
{
    var appHost = Environment.ProcessPath ?? throw new InvalidOperationException("Current process path unavailable.");
    var audioPath = Path.Combine(root, "qwen-client-audio.wav");
    var workerPath = Path.Combine(root, "qwen-client-worker.py");
    var manifestPath = Path.Combine(root, "qwen-client-manifest.json");
    await File.WriteAllBytesAsync(audioPath, MakeWav());
    await File.WriteAllTextAsync(workerPath, "# controlled test worker placeholder");
    await File.WriteAllTextAsync(manifestPath, "{}");
    using var sha = System.Security.Cryptography.SHA256.Create();
    var audioHash = Convert.ToHexString(sha.ComputeHash(await File.ReadAllBytesAsync(audioPath))).ToLowerInvariant();
    var validManifestHash = new string('c', 64);
    var malformedRequest = new EngineExecutionRequest("qwen3-asr", Qwen3AsrWorkerClient.PackageVersion,
        appHost,
        Path.GetFileNameWithoutExtension(appHost).Equals("dotnet", StringComparison.OrdinalIgnoreCase)
            ? new[] { Environment.GetCommandLineArgs()[0], "--offline-test-qwen-worker-malformed" }
            : new[] { "--offline-test-qwen-worker-malformed" },
        root, new Dictionary<string, string>(), TimeSpan.FromSeconds(5), 128_000);
    var malformedExecution = await EngineExecutorContract.ExecuteAsync(malformedRequest);
    Assert(!malformedExecution.Succeeded && !string.IsNullOrWhiteSpace(malformedExecution.Failure),
        "N8.5 process executor abstains on malformed JSON with a non-zero process exit");
    var malformedRejected = false;
    try { Qwen3AsrWorkerClient.ParseOutput("{not-json", audioHash); }
    catch (InvalidDataException) { malformedRejected = true; }
    Assert(malformedRejected,
        "N8.5 Qwen parser rejects syntactically malformed JSON independently of process execution");

    var failedRequest = malformedRequest with
    {
        Arguments = Path.GetFileNameWithoutExtension(appHost).Equals("dotnet", StringComparison.OrdinalIgnoreCase)
            ? new[] { Environment.GetCommandLineArgs()[0], "--offline-test-qwen-worker-failed" }
            : new[] { "--offline-test-qwen-worker-failed" }
    };
    var failed = await EngineExecutorContract.ExecuteAsync(failedRequest);
    Assert(!failed.Succeeded,
        "N8.5 executor reports explicit worker failure and does not accept its output");

    var sleepingRequest = malformedRequest with
    {
        Arguments = Path.GetFileNameWithoutExtension(appHost).Equals("dotnet", StringComparison.OrdinalIgnoreCase)
            ? new[] { Environment.GetCommandLineArgs()[0], "--offline-test-qwen-worker-sleep" }
            : new[] { "--offline-test-qwen-worker-sleep" },
        Timeout = TimeSpan.FromMilliseconds(250)
    };
    var timedOut = await EngineExecutorContract.ExecuteAsync(sleepingRequest);
    Assert(timedOut.TimedOut && !timedOut.Succeeded,
        "N8.5 worker timeout terminates process and reports timed-out state");

    using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(250));
    var cancelled = await EngineExecutorContract.ExecuteAsync(
        sleepingRequest with { Timeout = TimeSpan.FromSeconds(10) }, cancellation.Token);
    Assert(cancelled.Cancelled && !cancelled.Succeeded,
        "N8.5 worker cancellation terminates process tree and reports cancelled state");

    var digestRejected = false;
    try
    {
        await Qwen3AsrWorkerClient.RunAsync(appHost, workerPath, manifestPath, "not-a-hash",
            audioPath, root, TimeSpan.FromSeconds(1), CancellationToken.None);
    }
    catch (ArgumentException) { digestRejected = true; }
    Assert(digestRejected,
        "N8.5 Qwen client rejects a malformed trusted-manifest digest before process launch");

    var missingWorkerRejected = false;
    try
    {
        await Qwen3AsrWorkerClient.RunAsync(appHost, Path.Combine(root, "missing-worker.py"),
            manifestPath, validManifestHash, audioPath, root, TimeSpan.FromSeconds(1), CancellationToken.None);
    }
    catch (FileNotFoundException) { missingWorkerRejected = true; }
    Assert(missingWorkerRejected,
        "N8.5 Qwen client rejects a missing worker executable before process launch");
}

static void TestQwen3AsrWorkerClientContract()
{
    var audioHash = new string('a', 64);
    var valid = System.Text.Json.JsonSerializer.Serialize(new
    {
        schema_version = 1, status = "succeeded", engine_id = "qwen3-asr",
        package_version = Qwen3AsrWorkerClient.PackageVersion,
        model_repo = Qwen3AsrWorkerClient.ModelRepo,
        model_revision = Qwen3AsrWorkerClient.ModelRevision,
        audio_sha256 = audioHash, language = "Portuguese", text = "letra de teste",
        elapsed_ms = 125.5, shadow_only = true
    });
    var parsed = Qwen3AsrWorkerClient.ParseOutput(valid, audioHash);
    Assert(parsed.ShadowOnly && parsed.Text == "letra de teste" &&
           parsed.EngineId == "qwen3-asr" && parsed.ModelRevision == Qwen3AsrWorkerClient.ModelRevision,
        "N8.3 aceita apenas identidade Qwen pinada e mantém transcrição shadow-only");
    var rejectedHash = false;
    try { Qwen3AsrWorkerClient.ParseOutput(valid, new string('b', 64)); }
    catch (InvalidDataException) { rejectedHash = true; }
    Assert(rejectedHash, "N8.3 rejeita saída vinculada a áudio diferente");
    var wrongRevision = valid.Replace(Qwen3AsrWorkerClient.ModelRevision, "main", StringComparison.Ordinal);
    var rejectedRevision = false;
    try { Qwen3AsrWorkerClient.ParseOutput(wrongRevision, audioHash); }
    catch (InvalidDataException) { rejectedRevision = true; }
    Assert(rejectedRevision, "N8.3 rejeita revisão de modelo não pinada");
}

static async Task TestAlignmentRecoveryWindowExecutor()
{
    var retry = new AlignmentRetryPlan("candidate-1", "lexical_gap", "engine-test",
        1.0, 4.0, 1, 2);
    var window = new AlignmentRecoveryWindow(0, 1.0, 4.0, 0, 2,
        new[] { 0 }, new[] { "lexical_gap" }, retry);
    var plan = new AlignmentRecoveryWindowPlan(true, true, new[] { window }, Array.Empty<string>());
    var calls = 0;
    var executor = new AlignmentRecoveryWindowExecutor();
    var report = await executor.ExecuteAsync(plan, (w, attempt, token) =>
    {
        calls++;
        return Task.FromResult(new AlignmentEngineRunResult("engine-test", "rev-1",
            calls == 1 ? AlignmentEngineRunStatus.TimedOut : AlignmentEngineRunStatus.Succeeded,
            null, calls == 1 ? "engine_timeout" : "candidate_collected", TimeSpan.FromMilliseconds(5)));
    }, TimeSpan.FromSeconds(20), maximumRetries: 1);
    Assert(report.ShadowOnly && report.Windows.Count == 1 &&
           report.Windows[0].ShadowOnly && calls == 2 &&
           report.Windows[0].FinalResult.Status == AlignmentEngineRunStatus.Succeeded,
        "N9.1 executa janelas em sequência com retry transitório e sem promover cues");
    var invalid = await executor.ExecuteAsync(
        new AlignmentRecoveryWindowPlan(false, true, new[] { window }, new[] { "not_comparable" }),
        (w, attempt, token) => throw new InvalidOperationException("must_not_run"),
        TimeSpan.FromSeconds(1));
    Assert(invalid.Windows.Count == 0 && invalid.ShadowOnly,
        "N9.1 não executa plano não comparável");

    var late = await executor.ExecuteAsync(plan, async (w, attempt, token) =>
    {
        await Task.Delay(TimeSpan.FromMilliseconds(120)); // Deliberately ignores cancellation.
        return new AlignmentEngineRunResult("engine-test", "rev-1",
            AlignmentEngineRunStatus.Succeeded, null, "candidate_collected", TimeSpan.FromMilliseconds(120));
    }, TimeSpan.FromMilliseconds(30), maximumRetries: 0);
    Assert(late.BudgetExhausted && late.Windows.Count == 1 &&
           late.Windows[0].FinalResult.Status == AlignmentEngineRunStatus.TimedOut &&
           late.Windows[0].FinalResult.ReasonCode == "retry_global_budget_exhausted" &&
           late.Windows[0].Attempts.Count == 1 &&
           late.Windows[0].Attempts[0].Status == AlignmentEngineRunStatus.Succeeded,
        "N9.1 rejects late window result after global budget while preserving attempt diagnostics");

    using var externalCancellation = new CancellationTokenSource();
    externalCancellation.Cancel();
    var invokedAfterCancellation = false;
    var cancellationObserved = false;
    try
    {
        await executor.ExecuteAsync(plan, (w, attempt, token) =>
        {
            invokedAfterCancellation = true;
            return Task.FromResult(new AlignmentEngineRunResult("engine-test", "rev-1",
                AlignmentEngineRunStatus.Succeeded, null, "candidate_collected", TimeSpan.Zero));
        }, TimeSpan.FromSeconds(1), cancellationToken: externalCancellation.Token);
    }
    catch (OperationCanceledException)
    {
        cancellationObserved = true;
    }
    Assert(cancellationObserved && !invokedAfterCancellation,
        "N9.1 propagates external cancellation before executing a recovery window");
}


static void TestSignedAuthorizedSingingCorpusManifestTrustProvider()
{
    using var signer = System.Security.Cryptography.ECDsa.Create(
        System.Security.Cryptography.ECCurve.NamedCurves.nistP256);
    var publicKey = Convert.ToBase64String(signer.ExportSubjectPublicKeyInfo());
    var manifestSha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
        System.Text.Encoding.UTF8.GetBytes("synthetic-authorized-corpus-manifest"))).ToLowerInvariant();
    var now = DateTimeOffset.UtcNow;

    SignedAuthorizedSingingCorpusManifestEnvelope Sign(
        DateTimeOffset issued, DateTimeOffset expires, string owner = "synthetic-owner", string language = "pt-BR")
    {
        var unsigned = new SignedAuthorizedSingingCorpusManifestEnvelope(
            1, "manifest-test-01", "test-corpus-key", manifestSha, owner, language,
            issued, expires, string.Empty);
        var signature = signer.SignData(
            SignedAuthorizedSingingCorpusManifestTrustProvider.BuildSigningPayload(unsigned),
            System.Security.Cryptography.HashAlgorithmName.SHA256);
        return unsigned with { SignatureBase64 = Convert.ToBase64String(signature) };
    }

    var validEnvelope = Sign(now.AddMinutes(-1), now.AddHours(1));
    using var trustedProvider = new SignedAuthorizedSingingCorpusManifestTrustProvider(
        new Dictionary<string, string> { ["test-corpus-key"] = publicKey }, nowUtc: now);
    Assert(trustedProvider.IsTrusted(validEnvelope, manifestSha, "synthetic-owner", "pt-BR"),
        "14K.1 accepts a valid ECDSA-signed corpus manifest from a host-provisioned trust anchor");
    Assert(!trustedProvider.IsTrusted(validEnvelope, new string('0',64), "synthetic-owner", "pt-BR"),
        "14K.1 rejects a signed envelope whose manifest SHA-256 differs from the loaded manifest");
    Assert(!trustedProvider.IsTrusted(validEnvelope with { CorpusOwner = "different-owner" },
            manifestSha, "different-owner", "pt-BR"),
        "14K.1 rejects owner tampering because the owner is included in the signed payload");

    var expiredEnvelope = Sign(now.AddHours(-2), now.AddHours(-1));
    Assert(!trustedProvider.IsTrusted(expiredEnvelope, manifestSha, "synthetic-owner", "pt-BR"),
        "14K.1 rejects expired corpus manifest signatures");
    using var liveClockProvider = new SignedAuthorizedSingingCorpusManifestTrustProvider(
        new Dictionary<string, string> { ["test-corpus-key"] = publicKey });
    Assert(!liveClockProvider.IsTrusted(expiredEnvelope, manifestSha, "synthetic-owner", "pt-BR"),
        "14K.2 evaluates signature expiry against the live UTC clock when no test clock is injected");
    var futureEnvelope = Sign(now.AddMinutes(1), now.AddHours(1));
    Assert(!trustedProvider.IsTrusted(futureEnvelope, manifestSha, "synthetic-owner", "pt-BR"),
        "14K.1 rejects signatures issued in the future");

    using var revokedProvider = new SignedAuthorizedSingingCorpusManifestTrustProvider(
        new Dictionary<string, string> { ["test-corpus-key"] = publicKey },
        revokedKeyIds: new[] { "test-corpus-key" }, nowUtc: now);
    Assert(!revokedProvider.IsTrusted(validEnvelope, manifestSha, "synthetic-owner", "pt-BR"),
        "14K.1 rejects revoked signing keys");
    using var unknownProvider = new SignedAuthorizedSingingCorpusManifestTrustProvider(
        new Dictionary<string, string>(), nowUtc: now);
    Assert(!unknownProvider.IsTrusted(validEnvelope, manifestSha, "synthetic-owner", "pt-BR"),
        "14K.1 fails closed when no production trust anchor is provisioned");
}

static async Task TestAlignmentRecoveryShadowCoordinator(string root)
{
    var audioPath = Path.Combine(root, "recovery-shadow-fixture.wav");
    var audio = MakeWav();
    await File.WriteAllBytesAsync(audioPath, audio);
    var lyrics = "Graça e paz";
    var original = new[]
    {
        new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" },
        new WordCue { StartSeconds = 0.30, EndSeconds = 0.48, Text = "e" },
        new WordCue { StartSeconds = 0.60, EndSeconds = 0.85, Text = "paz" }
    };
    var candidateWords = new[]
    {
        new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" },
        new WordCue { StartSeconds = 0.64, EndSeconds = 0.89, Text = "paz" }
    };
    var snapshot = original.Select(cue => (cue.StartSeconds, cue.EndSeconds, cue.Text)).ToArray();
    var coordinator = new AlignmentRecoveryShadowCoordinator();
    var calls = 0;
    var report = await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
        "recording-shadow-1", audioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
        "engine-shadow", "revision-shadow-1", original, candidateWords),
        (window, attempt, audioSha, lyricsSha, token) =>
        {
            calls++;
            Assert(window.RetryPlan.CandidateId == "candidate-shadow-1" &&
                   window.RetryPlan.TargetEngineId == "engine-shadow" &&
                   audioSha == Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(audio)).ToLowerInvariant() &&
                   lyricsSha == Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(lyrics))).ToLowerInvariant(),
                "N9.2 binds recovery window to exact candidate, engine, audio and lyric identities");
            var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                "model-shadow", "revision-shadow-1", audioSha, lyricsSha, audioSha, "pt-BR",
                AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                Array.Empty<AlignmentCandidateMetric>());
            return Task.FromResult(new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3)));
        }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    Assert(report.ShadowOnly && report.Plan.IsComparable && report.Plan.NeedsReview &&
           report.Plan.Windows.Count > 0 && report.Execution.ShadowOnly && calls > 0 &&
           report.Issues.Contains("source_audio_identity_unbound") &&
           report.Execution.Windows.All(item => item.FinalResult.Status == AlignmentEngineRunStatus.Succeeded),
        "N9.2 integrates diagnostics, planner and bounded executor in shadow-only mode and marks missing vocal-source identity");
    Assert(original.Select(cue => (cue.StartSeconds, cue.EndSeconds, cue.Text)).SequenceEqual(snapshot),
        "N9.2 never mutates production WordCue timeline");

    // Vocal-to-instrumental recovery binds a distinct source recording and rights/provenance references.
    var sourceVocalPath = Path.Combine(root, "recovery-shadow-vocal-source.wav");
    var sourceVocalBytes = audio.ToArray();
    sourceVocalBytes[^1] ^= 0x01;
    await File.WriteAllBytesAsync(sourceVocalPath, sourceVocalBytes);
    var sourceVocalSha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(sourceVocalBytes)).ToLowerInvariant();
    var sourceBoundReport = await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
        "vocal-recording-01", audioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
        "engine-shadow", "revision-shadow-1", original, candidateWords)
        {
            SourceAudio = new AlignmentRecoverySourceAudioBinding(
                "vocal-recording-01", sourceVocalPath, sourceVocalSha,
                "recording-manifest:vocal-recording-01", "rights-evidence:vocal-recording-01")
        },
        (window, attempt, targetSha, lyricsSha, token) =>
        {
            var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                "model-shadow", "revision-shadow-1", targetSha, lyricsSha, sourceVocalSha, "pt-BR",
                AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                Array.Empty<AlignmentCandidateMetric>());
            return Task.FromResult(new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3)));
        }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    Assert(sourceBoundReport.SourceRecordingId == "vocal-recording-01" &&
           sourceBoundReport.SourceAudioSha256 == sourceVocalSha &&
           sourceBoundReport.AudioSha256 != sourceBoundReport.SourceAudioSha256 &&
           sourceBoundReport.Execution.Windows.Count > 0 &&
           sourceBoundReport.Execution.Windows.All(item => item.FinalResult.Status == AlignmentEngineRunStatus.Succeeded),
        "14I.2 binds distinct vocal-source and instrumental-target recording hashes without conflating them");

    Assert(sourceBoundReport.Issues.Contains("source_authorization_unverified"),
        "14I.2 marks source hash metadata without an authorized corpus manifest as unverified");

    var authorizedCorpusRoot = Path.Combine(root, "authorized-corpus");
    var authorizedManifestPath = Path.Combine(authorizedCorpusRoot, "manifest.json");
    var authorizedManifest = AuthorizedSingingCorpusManifestJson.Deserialize(
        await File.ReadAllTextAsync(authorizedManifestPath));
    var authorizedEntry = authorizedManifest.Recordings.Single(item => item.RecordingId == "song0");
    var authorizedVocalPath = Path.Combine(authorizedCorpusRoot, authorizedEntry.RelativeVocalAudioPath);
    var authorizedInstrumentalPath = Path.Combine(authorizedCorpusRoot, authorizedEntry.RelativeInstrumentalAudioPath);
    var authorizedLyrics = await File.ReadAllTextAsync(Path.Combine(authorizedCorpusRoot, authorizedEntry.RelativeLyricsPath));
    var authorizedReport = await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
        "song0", authorizedInstrumentalPath, authorizedLyrics, "pt-BR", 1.0, "candidate-shadow-1",
        "engine-shadow", "revision-shadow-1", original, candidateWords)
        {
            SourceAudio = new AlignmentRecoverySourceAudioBinding(
                "song0", authorizedVocalPath, authorizedEntry.VocalAudioSha256,
                "song0", authorizedEntry.RightsReference)
            {
                ConsentEvidenceReference = authorizedEntry.ConsentReference,
                AuthorizedCorpusManifestPath = authorizedManifestPath,
                AuthorizedCorpusRootPath = authorizedCorpusRoot,
                TargetCorpusRecordingId = "song0"
            }
        },
        (window, attempt, targetSha, lyricsSha, token) =>
        {
            var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                "model-shadow", "revision-shadow-1", targetSha, lyricsSha,
                authorizedEntry.VocalAudioSha256, "pt-BR",
                AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                Array.Empty<AlignmentCandidateMetric>());
            return Task.FromResult(new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3)));
        }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    Assert(authorizedReport.CorpusManifestIntegrityValidated &&
           AlignmentEvidenceValidator.IsSha256(authorizedReport.AuthorizedCorpusManifestSha256) &&
           authorizedReport.SourceAudioSha256 == authorizedEntry.VocalAudioSha256 &&
           authorizedReport.AudioSha256 == authorizedEntry.InstrumentalAudioSha256 &&
           !authorizedReport.Issues.Contains("source_authorization_unverified") &&
           authorizedReport.Issues.Contains("rights_consent_authenticity_unverified") &&
           authorizedReport.Execution.Windows.All(item => item.FinalResult.Status == AlignmentEngineRunStatus.Succeeded),
        "14J.4 validates corpus manifest integrity, vocal/instrumental asset paths, hashes and rights/consent references while keeping authenticity unverified");

    using var corpusSigner = System.Security.Cryptography.ECDsa.Create(
        System.Security.Cryptography.ECCurve.NamedCurves.nistP256);
    var corpusSignerPublicKey = Convert.ToBase64String(corpusSigner.ExportSubjectPublicKeyInfo());
    var envelopeNow = DateTimeOffset.UtcNow;
    var unsignedCorpusEnvelope = new SignedAuthorizedSingingCorpusManifestEnvelope(
        1, "song0-manifest-envelope", "test-corpus-key",
        authorizedReport.AuthorizedCorpusManifestSha256!, authorizedManifest.Owner, authorizedManifest.LanguageTag,
        envelopeNow.AddMinutes(-1), envelopeNow.AddHours(1), string.Empty);
    var signedCorpusEnvelope = unsignedCorpusEnvelope with
    {
        SignatureBase64 = Convert.ToBase64String(corpusSigner.SignData(
            SignedAuthorizedSingingCorpusManifestTrustProvider.BuildSigningPayload(unsignedCorpusEnvelope),
            System.Security.Cryptography.HashAlgorithmName.SHA256))
    };
    var signedEnvelopePath = Path.Combine(authorizedCorpusRoot, "manifest.signature.json");
    await File.WriteAllTextAsync(signedEnvelopePath, System.Text.Json.JsonSerializer.Serialize(signedCorpusEnvelope));
    using var corpusTrustProvider = new SignedAuthorizedSingingCorpusManifestTrustProvider(
        new Dictionary<string, string> { ["test-corpus-key"] = corpusSignerPublicKey },
        nowUtc: envelopeNow);
    var signedCoordinator = new AlignmentRecoveryShadowCoordinator(corpusTrustProvider: corpusTrustProvider);
    var signedManifestReport = await signedCoordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
        "song0", authorizedInstrumentalPath, authorizedLyrics, "pt-BR", 1.0, "candidate-shadow-1",
        "engine-shadow", "revision-shadow-1", original, candidateWords)
        {
            SourceAudio = new AlignmentRecoverySourceAudioBinding(
                "song0", authorizedVocalPath, authorizedEntry.VocalAudioSha256,
                "song0", authorizedEntry.RightsReference)
            {
                ConsentEvidenceReference = authorizedEntry.ConsentReference,
                AuthorizedCorpusManifestPath = authorizedManifestPath,
                SignedManifestEnvelopePath = signedEnvelopePath,
                AuthorizedCorpusRootPath = authorizedCorpusRoot,
                TargetCorpusRecordingId = "song0"
            }
        },
        (window, attempt, targetSha, lyricsSha, token) =>
        {
            var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                "model-shadow", "revision-shadow-1", targetSha, lyricsSha,
                authorizedEntry.VocalAudioSha256, "pt-BR",
                AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                Array.Empty<AlignmentCandidateMetric>());
            return Task.FromResult(new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3)));
        }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    Assert(signedManifestReport.CorpusManifestSignatureTrusted &&
           AlignmentEvidenceValidator.IsSha256(signedManifestReport.CorpusManifestEnvelopeSha256) &&
           signedManifestReport.Issues.Contains("rights_evidence_documents_unverified") &&
           !signedManifestReport.Issues.Contains("rights_consent_authenticity_unverified"),
        "14K.1 recovery coordinator accepts a host-trusted signed manifest while keeping legal evidence documents unverified");

    var manifestV2Path = Path.Combine(authorizedCorpusRoot, "manifest-v2.json");
    var manifestV2Bytes = await File.ReadAllBytesAsync(manifestV2Path);
    var manifestV2Sha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(manifestV2Bytes)).ToLowerInvariant();
    var manifestV2 = AuthorizedSingingCorpusManifestJson.Deserialize(System.Text.Encoding.UTF8.GetString(manifestV2Bytes));
    var entryV2 = manifestV2.Recordings.Single(item => item.RecordingId == "song0");
    var unsignedV2Envelope = new SignedAuthorizedSingingCorpusManifestEnvelope(
        1, "song0-manifest-v2", "test-corpus-key", manifestV2Sha, manifestV2.Owner, manifestV2.LanguageTag,
        envelopeNow.AddMinutes(-1), envelopeNow.AddHours(1), string.Empty);
    var signedV2Envelope = unsignedV2Envelope with
    {
        SignatureBase64 = Convert.ToBase64String(corpusSigner.SignData(
            SignedAuthorizedSingingCorpusManifestTrustProvider.BuildSigningPayload(unsignedV2Envelope),
            System.Security.Cryptography.HashAlgorithmName.SHA256))
    };
    var signedV2EnvelopePath = Path.Combine(authorizedCorpusRoot, "manifest-v2.signature.json");
    await File.WriteAllTextAsync(signedV2EnvelopePath, System.Text.Json.JsonSerializer.Serialize(signedV2Envelope));
    var signedV2Report = await signedCoordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
        "song0", authorizedInstrumentalPath, authorizedLyrics, "pt-BR", 1.0, "candidate-shadow-1",
        "engine-shadow", "revision-shadow-1", original, candidateWords)
        {
            SourceAudio = new AlignmentRecoverySourceAudioBinding(
                "song0", authorizedVocalPath, entryV2.VocalAudioSha256,
                "song0", entryV2.RightsReference)
            {
                ConsentEvidenceReference = entryV2.ConsentReference,
                AuthorizedCorpusManifestPath = manifestV2Path,
                SignedManifestEnvelopePath = signedV2EnvelopePath,
                AuthorizedCorpusRootPath = authorizedCorpusRoot,
                TargetCorpusRecordingId = "song0"
            }
        },
        (window, attempt, targetSha, lyricsSha, token) =>
        {
            var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                "model-shadow", "revision-shadow-1", targetSha, lyricsSha,
                entryV2.VocalAudioSha256, "pt-BR",
                AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                Array.Empty<AlignmentCandidateMetric>());
            return Task.FromResult(new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3)));
        }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    Assert(signedV2Report.CorpusManifestIntegrityValidated &&
           signedV2Report.CorpusManifestSignatureTrusted &&
           signedV2Report.RightsConsentEvidenceFilesHashVerified &&
           signedV2Report.Issues.Contains("rights_consent_legal_review_unverified") &&
           !signedV2Report.Issues.Contains("rights_evidence_documents_unverified"),
        "14L.1 signed schema v2 verifies rights/consent document hashes but preserves legal-review status as unverified");

    var detachedEnvelopeRejected = false;
    try
    {
        await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
            "song0", authorizedInstrumentalPath, authorizedLyrics, "pt-BR", 1.0, "candidate-shadow-1",
            "engine-shadow", "revision-shadow-1", original, candidateWords)
            {
                SourceAudio = new AlignmentRecoverySourceAudioBinding(
                    "song0", authorizedVocalPath, authorizedEntry.VocalAudioSha256,
                    "song0", authorizedEntry.RightsReference)
                {
                    SignedManifestEnvelopePath = signedEnvelopePath
                }
            },
            (_, _, _, _, _) => throw new Exception("Detached signed envelope must not execute recovery."),
            TimeSpan.FromSeconds(5), maximumRetries: 0);
    }
    catch (InvalidDataException)
    {
        detachedEnvelopeRejected = true;
    }
    Assert(detachedEnvelopeRejected,
        "14K.2 rejects a signed envelope that is not bound to a corpus manifest and root");

    var originalEnvelopeBytes = await File.ReadAllBytesAsync(signedEnvelopePath);
    AlignmentRecoveryShadowReport changedEnvelopeReport;
    try
    {
        changedEnvelopeReport = await signedCoordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
            "song0", authorizedInstrumentalPath, authorizedLyrics, "pt-BR", 1.0, "candidate-shadow-1",
            "engine-shadow", "revision-shadow-1", original, candidateWords)
            {
                SourceAudio = new AlignmentRecoverySourceAudioBinding(
                    "song0", authorizedVocalPath, authorizedEntry.VocalAudioSha256,
                    "song0", authorizedEntry.RightsReference)
                {
                    ConsentEvidenceReference = authorizedEntry.ConsentReference,
                    AuthorizedCorpusManifestPath = authorizedManifestPath,
                    SignedManifestEnvelopePath = signedEnvelopePath,
                    AuthorizedCorpusRootPath = authorizedCorpusRoot,
                    TargetCorpusRecordingId = "song0"
                }
            },
            async (window, attempt, targetSha, lyricsSha, token) =>
            {
                await File.WriteAllBytesAsync(signedEnvelopePath,
                    originalEnvelopeBytes.Concat(new byte[] { 0x20 }).ToArray(), token);
                var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                    "model-shadow", "revision-shadow-1", targetSha, lyricsSha,
                    authorizedEntry.VocalAudioSha256, "pt-BR",
                    AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                    new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                    Array.Empty<AlignmentCandidateMetric>());
                return new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                    AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3));
            }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    }
    finally
    {
        await File.WriteAllBytesAsync(signedEnvelopePath, originalEnvelopeBytes);
    }
    Assert(changedEnvelopeReport.Execution.Windows.Count == 1 &&
           changedEnvelopeReport.Execution.Windows[0].FinalResult.Status == AlignmentEngineRunStatus.Failed &&
           changedEnvelopeReport.Execution.Windows[0].FinalResult.ReasonCode == "recovery_corpus_manifest_envelope_changed" &&
           changedEnvelopeReport.Issues.Contains("recovery_corpus_manifest_envelope_changed_during_window"),
        "14K.2 rejects a signed corpus envelope that changes while a recovery window runs");

    var originalAuthorizedManifestBytes = await File.ReadAllBytesAsync(authorizedManifestPath);
    AlignmentRecoveryShadowReport changedManifestReport;
    try
    {
        changedManifestReport = await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
            "song0", authorizedInstrumentalPath, authorizedLyrics, "pt-BR", 1.0, "candidate-shadow-1",
            "engine-shadow", "revision-shadow-1", original, candidateWords)
            {
                SourceAudio = new AlignmentRecoverySourceAudioBinding(
                    "song0", authorizedVocalPath, authorizedEntry.VocalAudioSha256,
                    "song0", authorizedEntry.RightsReference)
                {
                    ConsentEvidenceReference = authorizedEntry.ConsentReference,
                    AuthorizedCorpusManifestPath = authorizedManifestPath,
                    AuthorizedCorpusRootPath = authorizedCorpusRoot,
                    TargetCorpusRecordingId = "song0"
                }
            },
            async (window, attempt, targetSha, lyricsSha, token) =>
            {
                await File.WriteAllBytesAsync(authorizedManifestPath,
                    originalAuthorizedManifestBytes.Concat(new byte[] { 0x20 }).ToArray(), token);
                var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                    "model-shadow", "revision-shadow-1", targetSha, lyricsSha,
                    authorizedEntry.VocalAudioSha256, "pt-BR",
                    AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                    new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                    Array.Empty<AlignmentCandidateMetric>());
                return new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                    AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3));
            }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    }
    finally
    {
        await File.WriteAllBytesAsync(authorizedManifestPath, originalAuthorizedManifestBytes);
    }
    Assert(changedManifestReport.Execution.Windows.Count == 1 &&
           changedManifestReport.Execution.Windows[0].FinalResult.Status == AlignmentEngineRunStatus.Failed &&
           changedManifestReport.Execution.Windows[0].FinalResult.ReasonCode == "recovery_corpus_manifest_changed" &&
           changedManifestReport.Issues.Contains("recovery_corpus_manifest_changed_during_window"),
        "14J.4 rejects an authorized-corpus manifest that changes while a recovery window runs");

    var aliasedSourceTargetPathRejected = false;
    try
    {
        await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
            "instrumental-target-aliased", audioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
            "engine-shadow", "revision-shadow-1", original, candidateWords)
            {
                SourceAudio = new AlignmentRecoverySourceAudioBinding(
                    "vocal-recording-aliased", audioPath,
                    Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(audio)).ToLowerInvariant(),
                    "recording-manifest:aliased", "rights-evidence:aliased")
            },
            (_, _, _, _, _) => throw new Exception("Aliased source and target files must not execute."),
            TimeSpan.FromSeconds(5), maximumRetries: 0);
    }
    catch (InvalidDataException)
    {
        aliasedSourceTargetPathRejected = true;
    }
    Assert(aliasedSourceTargetPathRejected,
        "14I.3 rejects a vocal source path that aliases the instrumental target file");

    var malformedSourceHashRejected = false;
    try
    {
        await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
            "recording-shadow-1", audioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
            "engine-shadow", "revision-shadow-1", original, candidateWords),
            (window, attempt, targetSha, lyricsSha, token) =>
            {
                var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                    "model-shadow", "revision-shadow-1", targetSha, lyricsSha, "not-a-sha256", "pt-BR",
                    AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                    new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                    Array.Empty<AlignmentCandidateMetric>());
                return Task.FromResult(new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                    AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3)));
            }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    }
    catch (InvalidDataException)
    {
        malformedSourceHashRejected = true;
    }
    Assert(malformedSourceHashRejected,
        "14I.3 rejects successful recovery candidates with malformed SourceAudioSha256 even in legacy mode");

    var wrongExpectedVocalHashRejected = false;
    try
    {
        await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
            "instrumental-target-01", audioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
            "engine-shadow", "revision-shadow-1", original, candidateWords)
            {
                SourceAudio = new AlignmentRecoverySourceAudioBinding(
                    "vocal-recording-03", sourceVocalPath, new string('0',64),
                    "recording-manifest:vocal-recording-03", "rights-evidence:vocal-recording-03")
            },
            (_, _, _, _, _) => throw new Exception("Unbound vocal audio must not invoke the recovery engine."),
            TimeSpan.FromSeconds(5), maximumRetries: 0);
    }
    catch (InvalidDataException)
    {
        wrongExpectedVocalHashRejected = true;
    }
    Assert(wrongExpectedVocalHashRejected,
        "14I.2 rejects an incorrect expected vocal SHA-256 before scheduling recovery");

    var changedVocalPath = Path.Combine(root, "recovery-shadow-vocal-mutated.wav");
    await File.WriteAllBytesAsync(changedVocalPath, sourceVocalBytes);
    var changedVocalReport = await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
        "instrumental-target-01", audioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
        "engine-shadow", "revision-shadow-1", original, candidateWords)
        {
            SourceAudio = new AlignmentRecoverySourceAudioBinding(
                "vocal-recording-02", changedVocalPath, sourceVocalSha,
                "recording-manifest:vocal-recording-02", "rights-evidence:vocal-recording-02")
        },
        async (window, attempt, targetSha, lyricsSha, token) =>
        {
            await File.WriteAllBytesAsync(changedVocalPath, sourceVocalBytes.Concat(new byte[] { 0x33 }).ToArray(), token);
            var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                "model-shadow", "revision-shadow-1", targetSha, lyricsSha, sourceVocalSha, "pt-BR",
                AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                Array.Empty<AlignmentCandidateMetric>());
            return new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3));
        }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    Assert(changedVocalReport.Execution.Windows.Count == 1 &&
           changedVocalReport.Execution.Windows[0].FinalResult.Status == AlignmentEngineRunStatus.Failed &&
           changedVocalReport.Execution.Windows[0].FinalResult.Candidate is null &&
           changedVocalReport.Execution.Windows[0].FinalResult.ReasonCode == "recovery_vocal_source_changed" &&
           changedVocalReport.Issues.Contains("recovery_vocal_source_changed_during_window"),
        "14I.2 rejects a vocal reference that changes while an instrumental recovery window runs");

    var wrongVocalCandidateRejected = false;
    try
    {
        await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
            "instrumental-target-01", audioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
            "engine-shadow", "revision-shadow-1", original, candidateWords)
            {
                SourceAudio = new AlignmentRecoverySourceAudioBinding(
                    "vocal-recording-01", sourceVocalPath, sourceVocalSha,
                    "recording-manifest:vocal-recording-01", "rights-evidence:vocal-recording-01")
            },
            (window, attempt, targetSha, lyricsSha, token) =>
            {
                var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                    "model-shadow", "revision-shadow-1", targetSha, lyricsSha, new string('0',64), "pt-BR",
                    AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                    new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                    Array.Empty<AlignmentCandidateMetric>());
                return Task.FromResult(new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                    AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3)));
            }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    }
    catch (InvalidDataException)
    {
        wrongVocalCandidateRejected = true;
    }
    Assert(wrongVocalCandidateRejected,
        "14I.2 rejects a candidate whose SourceAudioSha256 is not the independently bound vocal recording");

    var changedAudioPath = Path.Combine(root, "recovery-shadow-mutated.wav");
    await File.WriteAllBytesAsync(changedAudioPath, audio);
    var mutatedAudioReport = await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
        "recording-shadow-mutated", changedAudioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
        "engine-shadow", "revision-shadow-1", original, candidateWords),
        async (window, attempt, audioSha, lyricsSha, token) =>
        {
            await File.WriteAllBytesAsync(changedAudioPath, audio.Concat(new byte[] { 0x42 }).ToArray(), token);
            var candidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                "model-shadow", "revision-shadow-1", audioSha, lyricsSha, audioSha, "pt-BR",
                AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                new[] { new WordCue { StartSeconds = 0.01, EndSeconds = 0.20, Text = "Graça" } },
                Array.Empty<AlignmentCandidateMetric>());
            return new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected", TimeSpan.FromMilliseconds(3));
        }, TimeSpan.FromSeconds(5), maximumRetries: 0);
    var mutatedAudioSha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
        await File.ReadAllBytesAsync(changedAudioPath))).ToLowerInvariant();
    Assert(mutatedAudioReport.ShadowOnly && mutatedAudioReport.Execution.Windows.Count == 1 &&
           mutatedAudioReport.Execution.Windows[0].FinalResult.Status == AlignmentEngineRunStatus.Failed &&
           mutatedAudioReport.Execution.Windows[0].FinalResult.Candidate is null &&
           mutatedAudioReport.Execution.Windows[0].FinalResult.ReasonCode == "recovery_audio_source_changed" &&
           mutatedAudioReport.Issues.Contains("recovery_audio_source_changed_during_window") &&
           mutatedAudioSha != mutatedAudioReport.AudioSha256,
        "N9.2 rejects a recovery result when the source audio changes during window execution");
    Assert(mutatedAudioReport.Execution.Windows[0].Attempts.Count == 1 &&
           mutatedAudioReport.Execution.Windows[0].Attempts[0].Status == AlignmentEngineRunStatus.Failed,
        "N9.2 records the source-mutation rejection as a failed diagnostic attempt");

    var rejectedOutOfAudioCandidate = false;
    try
    {
        await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
            "recording-shadow-1", audioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
            "engine-shadow", "revision-shadow-1", original, candidateWords),
            (window, attempt, audioSha, lyricsSha, token) =>
            {
                var outOfAudioCandidate = new AlignmentCandidate("candidate-shadow-1", "engine-shadow", "1.0",
                    "model-shadow", "revision-shadow-1", audioSha, lyricsSha, audioSha, "pt-BR",
                    AlignmentCandidateStatus.Succeeded, true, true, 1.0,
                    new[] { new WordCue { StartSeconds = 1.1, EndSeconds = 1.2, Text = "paz" } },
                    Array.Empty<AlignmentCandidateMetric>());
                return Task.FromResult(new AlignmentEngineRunResult("engine-shadow", "revision-shadow-1",
                    AlignmentEngineRunStatus.Succeeded, outOfAudioCandidate, "candidate_collected", TimeSpan.FromMilliseconds(3)));
            }, TimeSpan.FromSeconds(2), maximumRetries: 0);
    }
    catch (InvalidDataException)
    {
        rejectedOutOfAudioCandidate = true;
    }
    Assert(rejectedOutOfAudioCandidate,
        "N9.2 rejects a successful recovery candidate with word cues beyond the source audio duration");

    var rejectedWrongEngine = false;
    try
    {
        await coordinator.ExecuteAsync(new AlignmentRecoveryShadowRequest(
            "recording-shadow-1", audioPath, lyrics, "pt-BR", 1.0, "candidate-shadow-1",
            "engine-shadow", "revision-shadow-1", original, candidateWords),
            (window, attempt, audioSha, lyricsSha, token) => Task.FromResult(
                new AlignmentEngineRunResult("other-engine", "revision-shadow-1",
                    AlignmentEngineRunStatus.Succeeded, null, "unexpected", TimeSpan.Zero)),
            TimeSpan.FromSeconds(2), maximumRetries: 0);
    }
    catch (InvalidDataException) { rejectedWrongEngine = true; }
    Assert(rejectedWrongEngine, "N9.2 rejects a recovery result attributed to another engine");
}

sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        => Task.FromResult(respond(request));
}


sealed class TestAlignmentEvidenceTrustProvider : IAlignmentEvidenceTrustProvider
{
    public bool IsTrusted(AlignmentCalibrationAttestation attestation) =>
        attestation.EvaluatorId == "trusted-test-evaluator" &&
        attestation.CalibrationId == "ptbr-singing-cal-v1";
}


sealed class TestAlignmentEngineAdapter(
    string engineId,
    Func<AlignmentEngineRequest, CancellationToken, Task<AlignmentCandidate>> align,
    string modelLicense = "Apache-2.0") : IAutonomousAlignmentEngineAdapter
{
    public AlignmentEngineCapability Capability { get; } = new(
        engineId, "1.0", engineId + "-model", "rev-1", "MIT", modelLicense,
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "pt-BR" },
        true, true, true, true, true, true);
    public string CodeSha256 => new string('a', 64);
    public string ModelSha256 => new string('b', 64);
    public Task<AlignmentCandidate> AlignAsync(AlignmentEngineRequest request, CancellationToken cancellationToken)
        => align(request, cancellationToken);
}

sealed class TestAlignmentEngineTrustProvider : IAlignmentEngineTrustProvider
{
    public bool IsTrusted(AlignmentEngineCapability capability, string codeSha256, string modelSha256) =>
        capability.EngineId.StartsWith("engine-", StringComparison.Ordinal) &&
        codeSha256 == new string('a', 64) && modelSha256 == new string('b', 64);
}

sealed class TestAcousticAnchorPairEvidenceTrustProvider(bool trust = true, bool throwOnTrust = false)
    : IAcousticAnchorPairEvidenceTrustProvider
{
    public bool IsTrusted(AcousticAnchorPairEvidence evidence)
    {
        if (throwOnTrust) throw new InvalidOperationException("fixture_trust_provider_failure");
        return trust && evidence.ProducerId == "fixture-producer" &&
               evidence.ProducerVersion == "1.2.0" && evidence.MethodId == "acoustic-event-match-v2";
    }
}

sealed class FragmentedAttachmentTestStream : MemoryStream
{
    public FragmentedAttachmentTestStream(byte[] bytes) : base(bytes, writable: false) { }
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
        base.ReadAsync(buffer[..Math.Min(2, buffer.Length)], cancellationToken);
}
