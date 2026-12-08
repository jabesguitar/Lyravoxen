using System.Net.Http;
using System.Text.Json;

namespace Lyravoxen.Services;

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

    private static string GetString(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? "" : "";

    private static long? GetLong(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.TryGetInt64(out var number)
            ? number : null;
}
