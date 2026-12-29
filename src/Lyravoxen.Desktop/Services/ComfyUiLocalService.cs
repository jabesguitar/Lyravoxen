using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace Lyravoxen.Services;

public enum ComfyUiPromptState { Pending, Running, Completed, Failed, Cancelled, Unknown }

public sealed record ComfyUiImageJobResult(bool Accepted, string PromptId, string Message);
public sealed record ComfyUiGeneratedArtifact(AiStudioAttachment Attachment, string NodeId, string OutputKind)
{
    public string FileName => Attachment.OriginalFileName;
    public string FilePath => Attachment.FilePath;
    public long SizeBytes => Attachment.SizeBytes;
}
public sealed record ComfyUiWanModelStatus(bool Available, string Message, string UnetName, string ClipName, string VaeName);

public sealed record ComfyUiLocalStatus(bool Available, string Message, string PythonVersion,
    string TorchVersion, string DeviceName, long? VramTotalBytes, long? VramFreeBytes,
    bool WanNodesAvailable);

/// <summary>Inspects only the local ComfyUI API bound to loopback; it never runs arbitrary workflows or nodes.</summary>
public static class ComfyUiLocalService
{
    private static readonly HttpClient Http = new(new HttpClientHandler
    {
        AllowAutoRedirect = false
    })
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    public static async Task<ComfyUiLocalStatus> CheckAsync(bool requireWanNodes = false, CancellationToken token = default)
    {
        var baseUri = new Uri("http://127.0.0.1:8188/");
        try
        {
            using var response = await Http.GetAsync(new Uri(baseUri, "system_stats"), token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                return new ComfyUiLocalStatus(false, "ComfyUI respondeu HTTP " + (int)response.StatusCode + ".", "", "", "", null, null, false);
            using var stats = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token).ConfigureAwait(false));
            var root = stats.RootElement;
            var system = root.TryGetProperty("system", out var systemElement) ? systemElement : default;
            var python = GetString(system, "python_version");
            var torch = GetString(system, "pytorch_version");
            var deviceName = "CPU";
            long? total = null, free = null;
            if (root.TryGetProperty("devices", out var devices) && devices.ValueKind == JsonValueKind.Array && devices.GetArrayLength() > 0)
            {
                var device = devices[0];
                deviceName = GetString(device, "name") ?? "Acelerador detectado";
                total = GetLong(device, "vram_total");
                free = GetLong(device, "vram_free");
            }

            var hasWan = false;
            if (requireWanNodes)
            {
                using var nodeResponse = await Http.GetAsync(new Uri(baseUri, "object_info"), token).ConfigureAwait(false);
                if (nodeResponse.IsSuccessStatusCode)
                {
                    using var nodes = JsonDocument.Parse(await nodeResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false));
                    var nodeNames = nodes.RootElement.EnumerateObject().Select(property => property.Name).ToHashSet(StringComparer.Ordinal);
                    hasWan = nodeNames.Contains("EmptyHunyuanLatentVideo") &&
                        nodeNames.Contains("CreateVideo") && nodeNames.Contains("SaveVideo") &&
                        nodeNames.Contains("UNETLoader") && nodeNames.Contains("ModelSamplingSD3");
                }
            }

            var message = requireWanNodes && !hasWan
                ? "ComfyUI está ativo, mas não foram encontrados nós Wan/HunyuanVideo. Nenhum workflow foi executado."
                : "ComfyUI local ativo. O diagnóstico não iniciou geração nem executou workflows.";
            return new ComfyUiLocalStatus(true, message, python, torch, deviceName, total, free, hasWan);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException)
        {
            return new ComfyUiLocalStatus(false,
                "ComfyUI não respondeu em 127.0.0.1:8188. Inicie o serviço local e tente novamente. " + ex.Message,
                "", "", "", null, null, false);
        }
    }

    public static async Task<IReadOnlyList<string>> GetCheckpointNamesAsync(CancellationToken token = default)
    {
        using var response = await Http.GetAsync("http://127.0.0.1:8188/object_info/CheckpointLoaderSimple", token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token).ConfigureAwait(false));
        if (!doc.RootElement.TryGetProperty("CheckpointLoaderSimple", out var node) ||
            !node.TryGetProperty("input", out var input) ||
            !input.TryGetProperty("required", out var required) ||
            !required.TryGetProperty("ckpt_name", out var checkpoint) ||
            checkpoint.ValueKind != JsonValueKind.Array || checkpoint.GetArrayLength() == 0 ||
            checkpoint[0].ValueKind != JsonValueKind.Array)
            return Array.Empty<string>();
        return checkpoint[0].EnumerateArray()
            .Where(value => value.ValueKind == JsonValueKind.String)
            .Select(value => value.GetString() ?? "")
            .Where(value => value.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public static async Task<ComfyUiWanModelStatus> CheckWanModelsAsync(CancellationToken token = default)
    {
        try
        {
            var unets = await GetNodeOptionsAsync("UNETLoader", "unet_name", token).ConfigureAwait(false);
            var clips = await GetNodeOptionsAsync("CLIPLoader", "clip_name", token).ConfigureAwait(false);
            var vaes = await GetNodeOptionsAsync("VAELoader", "vae_name", token).ConfigureAwait(false);
            const string unet = "wan2.1_t2v_1.3B_fp16.safetensors";
            const string clip = "umt5_xxl_fp8_e4m3fn_scaled.safetensors";
            const string vae = "wan_2.1_vae.safetensors";
            var hasUnet = unets.Contains(unet, StringComparer.OrdinalIgnoreCase);
            var hasClip = clips.Contains(clip, StringComparer.OrdinalIgnoreCase);
            var hasVae = vaes.Contains(vae, StringComparer.OrdinalIgnoreCase);
            var available = hasUnet && hasClip && hasVae;
            return new ComfyUiWanModelStatus(available,
                available ? "Modelos Wan 2.1 1.3B encontrados." : "Faltam modelos Wan: " +
                    string.Join(", ", new[] { hasUnet ? null : unet, hasClip ? null : clip, hasVae ? null : vae }.Where(x => x is not null)),
                hasUnet ? unet : "", hasClip ? clip : "", hasVae ? vae : "");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException)
        {
            return new ComfyUiWanModelStatus(false, "Não foi possível consultar os modelos Wan: " + ex.Message, "", "", "");
        }
    }

    public static async Task<IReadOnlyList<ComfyUiGeneratedArtifact>> RetrieveGeneratedArtifactsAsync(
        string promptId, string storageRoot, CancellationToken token = default, HttpClient? httpClient = null)
    {
        if (string.IsNullOrWhiteSpace(promptId) || promptId.Length > 128 ||
            promptId.Any(ch => !(char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_')))
            throw new ArgumentException("Identificador de tarefa ComfyUI inválido.", nameof(promptId));
        var client = httpClient ?? Http;
        var historyUrl = "http://127.0.0.1:8188/history/" + Uri.EscapeDataString(promptId);
        using var historyResponse = await client.GetAsync(historyUrl, token).ConfigureAwait(false);
        if (historyResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
            return Array.Empty<ComfyUiGeneratedArtifact>();
        historyResponse.EnsureSuccessStatusCode();
        var historyJson = await historyResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false);
        var outputs = ComfyUiOutputManifestParser.Parse(historyJson, promptId);
        var artifacts = new List<ComfyUiGeneratedArtifact>();

        foreach (var output in outputs)
        {
            token.ThrowIfCancellationRequested();
            var query = "filename=" + Uri.EscapeDataString(output.FileName) +
                "&subfolder=" + Uri.EscapeDataString(output.Subfolder) +
                "&type=output";
            using var fileResponse = await client.GetAsync(
                "http://127.0.0.1:8188/view?" + query,
                HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
            fileResponse.EnsureSuccessStatusCode();
            if (fileResponse.Content.Headers.ContentLength is long length &&
                (length <= 0 || length > AiStudioAttachmentStore.DefaultMaximumFileBytes))
                throw new InvalidDataException("O artefato retornado pelo ComfyUI está vazio ou excede o limite permitido.");
            await using var stream = await fileResponse.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
            var attachment = await AiStudioAttachmentStore.ImportStreamAsync(
                stream, output.FileName, storageRoot, AiStudioAttachmentStore.DefaultMaximumFileBytes, token)
                .ConfigureAwait(false);
            artifacts.Add(new ComfyUiGeneratedArtifact(attachment, output.NodeId, output.OutputKind));
        }

        return artifacts;
    }

    public static async Task<ComfyUiImageJobResult> QueueWanTextToVideoAsync(
        string prompt, int width = 832, int height = 480, int frames = 33,
        int steps = 30, double cfg = 6, long? seed = null, string negativePrompt = "",
        CancellationToken token = default, string? reservationId = null)
    {
        prompt = (prompt ?? "").Trim();
        if (prompt.Length < 12 || prompt.Length > 4000)
            throw new ArgumentException("Descreva o vídeo com pelo menos 12 caracteres e no máximo 4.000.", nameof(prompt));
        width = Math.Clamp(width, 480, 1280) / 16 * 16;
        height = Math.Clamp(height, 320, 720) / 16 * 16;
        frames = Math.Clamp(frames, 9, 81);
        frames = ((frames - 1) / 4 * 4) + 1;
        steps = Math.Clamp(steps, 12, 50);
        cfg = Math.Clamp(cfg, 1, 12);

        var unets = await GetNodeOptionsAsync("UNETLoader", "unet_name", token).ConfigureAwait(false);
        var clips = await GetNodeOptionsAsync("CLIPLoader", "clip_name", token).ConfigureAwait(false);
        var vaes = await GetNodeOptionsAsync("VAELoader", "vae_name", token).ConfigureAwait(false);
        var requiredNodes = await GetNodeNamesAsync(token).ConfigureAwait(false);
        foreach (var node in new[] { "CLIPLoader", "VAELoader", "UNETLoader", "EmptyHunyuanLatentVideo",
                     "CLIPTextEncode", "ModelSamplingSD3", "KSampler", "VAEDecode", "CreateVideo", "SaveVideo" })
            if (!requiredNodes.Contains(node, StringComparer.Ordinal))
                throw new InvalidOperationException("O ComfyUI não possui o nó necessário: " + node + ". Atualize o ComfyUI antes de gerar vídeos.");

        const string unet = "wan2.1_t2v_1.3B_fp16.safetensors";
        const string clip = "umt5_xxl_fp8_e4m3fn_scaled.safetensors";
        const string vae = "wan_2.1_vae.safetensors";
        if (!unets.Contains(unet, StringComparer.OrdinalIgnoreCase) ||
            !clips.Contains(clip, StringComparer.OrdinalIgnoreCase) ||
            !vaes.Contains(vae, StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException("Modelos Wan 2.1 1.3B não encontrados. Instale os três arquivos oficiais (UNET, text encoder UMT5 e VAE) nas pastas do ComfyUI e verifique novamente.");

        var workflow = new Dictionary<string, object>
        {
            ["38"] = new { class_type = "CLIPLoader", inputs = new { clip_name = clip, type = "wan", device = "default" } },
            ["39"] = new { class_type = "VAELoader", inputs = new { vae_name = vae } },
            ["37"] = new { class_type = "UNETLoader", inputs = new { unet_name = unet, weight_dtype = "default" } },
            ["6"] = new { class_type = "CLIPTextEncode", inputs = new { text = prompt, clip = new object[] { "38", 0 } } },
            ["7"] = new { class_type = "CLIPTextEncode", inputs = new { text = negativePrompt ?? "", clip = new object[] { "38", 0 } } },
            ["40"] = new { class_type = "EmptyHunyuanLatentVideo", inputs = new { width, height, length = frames, batch_size = 1 } },
            ["48"] = new { class_type = "ModelSamplingSD3", inputs = new { model = new object[] { "37", 0 }, shift = 8 } },
            ["3"] = new { class_type = "KSampler", inputs = new { seed = seed ?? Random.Shared.NextInt64(1, long.MaxValue), steps, cfg, sampler_name = "uni_pc", scheduler = "simple", denoise = 1.0, model = new object[] { "48", 0 }, positive = new object[] { "6", 0 }, negative = new object[] { "7", 0 }, latent_image = new object[] { "40", 0 } } },
            ["8"] = new { class_type = "VAEDecode", inputs = new { samples = new object[] { "3", 0 }, vae = new object[] { "39", 0 } } },
            ["49"] = new { class_type = "CreateVideo", inputs = new { images = new object[] { "8", 0 }, fps = 16 } },
            ["50"] = new { class_type = "SaveVideo", inputs = new { video = new object[] { "49", 0 }, filename_prefix = "video/Lyravoxen", format = "auto", codec = "auto" } }
        };
        using var response = await Http.PostAsJsonAsync("http://127.0.0.1:8188/prompt",
            new { prompt = workflow, client_id = BuildClientId(reservationId) }, token).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("ComfyUI recusou o workflow Wan: HTTP " + (int)response.StatusCode + " " + body);
        using var doc = JsonDocument.Parse(body);
        var promptId = GetString(doc.RootElement, "prompt_id");
        if (string.IsNullOrWhiteSpace(promptId))
            throw new InvalidDataException("ComfyUI não devolveu um prompt_id válido para o vídeo.");
        return new ComfyUiImageJobResult(true, promptId, "Vídeo Wan 2.1 enviado à fila local do ComfyUI.");
    }

    private static async Task<IReadOnlyList<string>> GetNodeOptionsAsync(string nodeName, string inputName, CancellationToken token)
    {
        using var response = await Http.GetAsync("http://127.0.0.1:8188/object_info/" + Uri.EscapeDataString(nodeName), token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token).ConfigureAwait(false));
        if (!doc.RootElement.TryGetProperty(nodeName, out var node) ||
            !node.TryGetProperty("input", out var input) ||
            !input.TryGetProperty("required", out var required) ||
            !required.TryGetProperty(inputName, out var options) ||
            options.ValueKind != JsonValueKind.Array || options.GetArrayLength() == 0 ||
            options[0].ValueKind != JsonValueKind.Array)
            return Array.Empty<string>();
        return options[0].EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String)
            .Select(x => x.GetString() ?? "").Where(x => x.Length > 0).ToArray();
    }

    private static async Task<IReadOnlyList<string>> GetNodeNamesAsync(CancellationToken token)
    {
        using var response = await Http.GetAsync("http://127.0.0.1:8188/object_info", token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token).ConfigureAwait(false));
        return doc.RootElement.EnumerateObject().Select(property => property.Name).ToArray();
    }

    private static string BuildClientId(string? reservationId)
    {
        if (reservationId is null) return "lyravoxen-ai-studio";
        if (!Guid.TryParseExact(reservationId, "N", out _))
            throw new ArgumentException("Reserva local inválida.", nameof(reservationId));
        return "lyravoxen-ai-studio-" + reservationId;
    }

    // Read-only reconciliation. ComfyUI stores client_id in the queue/history
    // tuple extra_data (index 3). Never guess using a prompt string or resubmit.
    // History retention is bounded, so absence is not proof that it never ran.
    public static async Task<string?> FindPromptForReservationAsync(string reservationId,
        CancellationToken token = default, HttpClient? httpClient = null)
    {
        var clientId = BuildClientId(reservationId);
        var client = httpClient ?? Http;
        var matches = new HashSet<string>(StringComparer.Ordinal);
        using var queue = await ReadBoundedJsonAsync(client, "http://127.0.0.1:8188/queue", token).ConfigureAwait(false);
        if (queue.RootElement.ValueKind != JsonValueKind.Object) return null;
        foreach (var name in new[] { "queue_pending", "queue_running" })
        {
            if (!queue.RootElement.TryGetProperty(name, out var items) || items.ValueKind != JsonValueKind.Array)
                return null;
            foreach (var item in items.EnumerateArray())
                AddMatch(item, null);
        }
        using var history = await ReadBoundedJsonAsync(client, "http://127.0.0.1:8188/history?max_items=200", token).ConfigureAwait(false);
        if (history.RootElement.ValueKind != JsonValueKind.Object) return null;
        foreach (var item in history.RootElement.EnumerateObject())
            if (item.Value.ValueKind == JsonValueKind.Object && item.Value.TryGetProperty("prompt", out var tuple))
                AddMatch(tuple, item.Name);
        return matches.Count == 1 ? matches.Single() : null;

        void AddMatch(JsonElement tuple, string? historyId)
        {
            if (tuple.ValueKind != JsonValueKind.Array || tuple.GetArrayLength() < 4 ||
                tuple[1].ValueKind != JsonValueKind.String || tuple[3].ValueKind != JsonValueKind.Object ||
                !string.Equals(GetString(tuple[3], "client_id"), clientId, StringComparison.Ordinal))
                return;
            var id = tuple[1].GetString() ?? "";
            if (historyId is not null && !string.Equals(historyId, id, StringComparison.Ordinal)) return;
            try { ValidatePromptId(id); }
            catch (ArgumentException) { return; }
            matches.Add(id);
        }
    }

    private static async Task<JsonDocument> ReadBoundedJsonAsync(HttpClient client, string url, CancellationToken token)
    {
        const int maximumBytes = 8 * 1024 * 1024;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));
        var boundedToken = timeout.Token;
        using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, boundedToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength > maximumBytes)
            throw new InvalidDataException("Resposta de histórico acima do limite.");
        await using var stream = await response.Content.ReadAsStreamAsync(boundedToken).ConfigureAwait(false);
        using var buffer = new MemoryStream();
        var chunk = new byte[32 * 1024];
        while (true)
        {
            var read = await stream.ReadAsync(chunk.AsMemory(), boundedToken).ConfigureAwait(false);
            if (read == 0) break;
            if (buffer.Length + read > maximumBytes) throw new InvalidDataException("Resposta de histórico acima do limite.");
            buffer.Write(chunk, 0, read);
        }
        return JsonDocument.Parse(buffer.ToArray());
    }

    public static async Task<ComfyUiPromptState> GetPromptStateAsync(
        string promptId, CancellationToken token = default, HttpClient? httpClient = null)
    {
        ValidatePromptId(promptId);
        var client = httpClient ?? Http;
        using var queueResponse = await client.GetAsync("http://127.0.0.1:8188/queue", token).ConfigureAwait(false);
        queueResponse.EnsureSuccessStatusCode();
        using var queue = JsonDocument.Parse(await queueResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false));
        if (ContainsPrompt(queue.RootElement, "queue_pending", promptId)) return ComfyUiPromptState.Pending;
        if (ContainsPrompt(queue.RootElement, "queue_running", promptId)) return ComfyUiPromptState.Running;

        using var historyResponse = await client.GetAsync(
            "http://127.0.0.1:8188/history/" + Uri.EscapeDataString(promptId), token).ConfigureAwait(false);
        if (historyResponse.StatusCode == System.Net.HttpStatusCode.NotFound) return ComfyUiPromptState.Unknown;
        historyResponse.EnsureSuccessStatusCode();
        var historyJson = await historyResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false);
        using var history = JsonDocument.Parse(historyJson);
        if (!history.RootElement.TryGetProperty(promptId, out var job) || job.ValueKind != JsonValueKind.Object)
            return ComfyUiPromptState.Unknown;
        if (job.TryGetProperty("status", out var status) && status.ValueKind == JsonValueKind.Object)
        {
            var statusText = GetString(status, "status_str");
            if (string.Equals(statusText, "error", StringComparison.OrdinalIgnoreCase))
                return ComfyUiPromptState.Failed;
            if (string.Equals(statusText, "cancelled", StringComparison.OrdinalIgnoreCase))
                return ComfyUiPromptState.Cancelled;
            if (status.TryGetProperty("completed", out var completed) && completed.ValueKind == JsonValueKind.True)
                return ComfyUiPromptState.Completed;
        }
        return ComfyUiOutputManifestParser.Parse(historyJson, promptId).Count > 0
            ? ComfyUiPromptState.Completed : ComfyUiPromptState.Unknown;
    }

    /// <summary>Cancels only a queued job. Running jobs are never interrupted globally.</summary>
    public static async Task<bool> CancelPendingPromptAsync(
        string promptId, CancellationToken token = default, HttpClient? httpClient = null)
    {
        ValidatePromptId(promptId);
        var client = httpClient ?? Http;
        using var queueResponse = await client.GetAsync("http://127.0.0.1:8188/queue", token).ConfigureAwait(false);
        queueResponse.EnsureSuccessStatusCode();
        using var queue = JsonDocument.Parse(await queueResponse.Content.ReadAsStringAsync(token).ConfigureAwait(false));
        if (ContainsPrompt(queue.RootElement, "queue_running", promptId) ||
            !ContainsPrompt(queue.RootElement, "queue_pending", promptId))
            return false;

        using var cancelResponse = await client.PostAsJsonAsync("http://127.0.0.1:8188/queue",
            new { delete = new[] { promptId } }, token).ConfigureAwait(false);
        cancelResponse.EnsureSuccessStatusCode();
        // Recheck after deletion: the prompt may have become running between the snapshot and POST.
        var finalState = await GetPromptStateAsync(promptId, token, client).ConfigureAwait(false);
        return finalState == ComfyUiPromptState.Cancelled;
    }

    private static bool ContainsPrompt(JsonElement root, string queueName, string promptId)
    {
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty(queueName, out var items) || items.ValueKind != JsonValueKind.Array)
            return false;
        foreach (var item in items.EnumerateArray())
            if (item.ValueKind == JsonValueKind.Array && item.GetArrayLength() > 1 &&
                item[1].ValueKind == JsonValueKind.String &&
                string.Equals(item[1].GetString(), promptId, StringComparison.Ordinal))
                return true;
        return false;
    }

    private static void ValidatePromptId(string promptId)
    {
        if (string.IsNullOrWhiteSpace(promptId) || promptId.Length > 128 ||
            promptId.Any(ch => !(char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_')))
            throw new ArgumentException("Identificador de tarefa ComfyUI inválido.", nameof(promptId));
    }

    public static async Task<ComfyUiImageJobResult> QueueImageGenerationAsync(
        string prompt, string checkpoint, int width = 1024, int height = 1024,
        int steps = 24, double cfg = 7, long? seed = null, string negativePrompt = "",
        CancellationToken token = default, string? reservationId = null)
    {
        prompt = (prompt ?? "").Trim();
        checkpoint = (checkpoint ?? "").Trim();
        if (prompt.Length < 8 || prompt.Length > 4000)
            throw new ArgumentException("Descreva a imagem com pelo menos 8 caracteres e no máximo 4.000.", nameof(prompt));
        if (checkpoint.Length == 0)
            throw new ArgumentException("Selecione um checkpoint instalado no ComfyUI.", nameof(checkpoint));
        width = Math.Clamp(width, 512, 1536) / 64 * 64;
        height = Math.Clamp(height, 512, 1536) / 64 * 64;
        steps = Math.Clamp(steps, 8, 60);
        cfg = Math.Clamp(cfg, 1, 14);
        var checkpoints = await GetCheckpointNamesAsync(token).ConfigureAwait(false);
        if (!checkpoints.Contains(checkpoint, StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException("O checkpoint selecionado não está mais disponível no ComfyUI.");

        var workflow = new Dictionary<string, object>
        {
            ["1"] = new { class_type = "CheckpointLoaderSimple", inputs = new { ckpt_name = checkpoint } },
            ["2"] = new { class_type = "CLIPTextEncode", inputs = new { text = prompt, clip = new object[] { "1", 1 } } },
            ["3"] = new { class_type = "CLIPTextEncode", inputs = new { text = negativePrompt ?? "", clip = new object[] { "1", 1 } } },
            ["4"] = new { class_type = "EmptyLatentImage", inputs = new { width, height, batch_size = 1 } },
            ["5"] = new { class_type = "KSampler", inputs = new { seed = seed ?? Random.Shared.NextInt64(1, long.MaxValue), steps, cfg, sampler_name = "euler", scheduler = "normal", denoise = 1.0, model = new object[] { "1", 0 }, positive = new object[] { "2", 0 }, negative = new object[] { "3", 0 }, latent_image = new object[] { "4", 0 } } },
            ["6"] = new { class_type = "VAEDecode", inputs = new { samples = new object[] { "5", 0 }, vae = new object[] { "1", 2 } } },
            ["7"] = new { class_type = "SaveImage", inputs = new { filename_prefix = "Lyravoxen/EstudioIA", images = new object[] { "6", 0 } } }
        };
        var payload = new { prompt = workflow, client_id = BuildClientId(reservationId) };
        using var response = await Http.PostAsJsonAsync("http://127.0.0.1:8188/prompt", payload, token).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("ComfyUI recusou o workflow: HTTP " + (int)response.StatusCode + " " + body);
        using var doc = JsonDocument.Parse(body);
        var promptId = GetString(doc.RootElement, "prompt_id");
        if (string.IsNullOrWhiteSpace(promptId))
            throw new InvalidDataException("ComfyUI não devolveu um prompt_id válido.");
        return new ComfyUiImageJobResult(true, promptId, "Geração enviada à fila do ComfyUI.");
    }

    private static string GetString(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? "" : "";

    private static long? GetLong(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.TryGetInt64(out var number)
            ? number : null;
}
