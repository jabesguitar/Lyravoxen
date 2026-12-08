using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record ComfyUiImageJobResult(bool Accepted, string PromptId, string Message);

public sealed record ComfyUiLocalStatus(bool Available, string Message, string PythonVersion,
    string TorchVersion, string DeviceName, long? VramTotalBytes, long? VramFreeBytes,
    bool WanNodesAvailable);

/// <summary>Inspects only the local ComfyUI API bound to loopback; it never runs arbitrary workflows or nodes.</summary>
public static class ComfyUiLocalService
{
    private static readonly HttpClient Http = new()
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
                    hasWan = nodes.RootElement.EnumerateObject().Any(property =>
                        property.Name.Contains("Wan", StringComparison.OrdinalIgnoreCase) ||
                        property.Name.Contains("HunyuanVideo", StringComparison.OrdinalIgnoreCase));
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

    public static async Task<ComfyUiImageJobResult> QueueImageGenerationAsync(
        string prompt, string checkpoint, int width = 1024, int height = 1024,
        int steps = 24, double cfg = 7, long? seed = null, string negativePrompt = "",
        CancellationToken token = default)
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
        var payload = new { prompt = workflow, client_id = "lyravoxen-ai-studio" };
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
