using System.IO;
using System.Net.Http;
using System.Text.Json;

namespace Lyravoxen.Services;

public enum VisualAiBackendState { NotInstalled, Incomplete, Ready, Unavailable }

public sealed record VisualAiRuntimeStatus(
    VisualAiBackendState State, string Message, string RuntimeRoot,
    string? PythonExecutable, string? EntryPoint, string? Version,
    bool ApiResponding, string ApiBaseAddress);

/// <summary>Read-only discovery for the optional visual runtime. Never touches WhisperX.</summary>
public static class VisualAiRuntimeService
{
    private const string PortableMarker = "lyravoxen.portable";
    private const string RuntimeFolderName = "visual-ai";
    private const string ManifestName = "lyravoxen-visual-ai-runtime.json";
    private const string ApiBase = "http://127.0.0.1:8188/";
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(2) };

    public static string DataRoot
    {
        get
        {
            var portable = Path.Combine(AppContext.BaseDirectory, "data", RuntimeFolderName);
            if (File.Exists(Path.Combine(AppContext.BaseDirectory, PortableMarker)) &&
                CanWriteDirectory(Path.GetDirectoryName(portable)!)) return portable;
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyravoxen", RuntimeFolderName);
        }
    }

    public static string ManifestPath => Path.Combine(DataRoot, ManifestName);

    public static async Task<VisualAiRuntimeStatus> InspectAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(ManifestPath))
                return new(VisualAiBackendState.NotInstalled, "Motor visual ainda não preparado. Use a preparação automática do Lyravoxen.", DataRoot, null, null, null, false, ApiBase);
            using var document = JsonDocument.Parse(await File.ReadAllTextAsync(ManifestPath, cancellationToken));
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !TryGetString(root, "schema", out var schema) || schema != "lyravoxen.visual-ai-runtime" ||
                !TryGetString(root, "runtime", out var runtime) || runtime != "comfyui-portable" ||
                !TryGetString(root, "version", out var version) ||
                !TryGetString(root, "python", out var pythonRelative) ||
                !TryGetString(root, "entryPoint", out var entryRelative))
                return new(VisualAiBackendState.Incomplete, "Manifesto inválido. Verifique ou repare o motor visual pelo Lyravoxen.", DataRoot, null, null, null, false, ApiBase);
            if (!ResolveInsideRoot(DataRoot, pythonRelative, out var python) ||
                !ResolveInsideRoot(DataRoot, entryRelative, out var entry) ||
                !File.Exists(python) || !File.Exists(entry))
                return new(VisualAiBackendState.Incomplete, "Arquivos do motor visual ausentes no diretório gerenciado.", DataRoot, python, entry, version, false, ApiBase);
            var responding = await IsApiRespondingAsync(cancellationToken);
            return responding
                ? new(VisualAiBackendState.Ready, $"Motor visual {version} instalado e API local respondendo.", DataRoot, python, entry, version, true, ApiBase)
                : new(VisualAiBackendState.Incomplete, $"Motor visual {version} instalado; servidor local não está iniciado.", DataRoot, python, entry, version, false, ApiBase);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        {
            return new(VisualAiBackendState.Unavailable, "Não foi possível verificar o motor visual: " + ex.Message, DataRoot, null, null, null, false, ApiBase);
        }
    }

    public static async Task<bool> IsApiRespondingAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await Http.GetAsync(new Uri(new Uri(ApiBase), "system_stats"), cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (OperationCanceledException) { throw; }
        catch (HttpRequestException) { return false; }
        catch (TaskCanceledException) { return false; }
    }

    private static bool TryGetString(JsonElement root, string name, out string value)
    {
        value = "";
        if (!root.TryGetProperty(name, out var element) || element.ValueKind != JsonValueKind.String) return false;
        value = element.GetString() ?? "";
        return !string.IsNullOrWhiteSpace(value);
    }

    private static bool ResolveInsideRoot(string root, string relative, out string path)
    {
        path = "";
        if (Path.IsPathRooted(relative)) return false;
        try
        {
            var prefix = Path.GetFullPath(root) + Path.DirectorySeparatorChar;
            path = Path.GetFullPath(Path.Combine(root, relative));
            return path.StartsWith(prefix, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }
        catch { return false; }
    }

    private static bool CanWriteDirectory(string directory)
    {
        try
        {
            Directory.CreateDirectory(directory);
            var probe = Path.Combine(directory, ".lyravoxen-visual-write-" + Guid.NewGuid().ToString("N"));
            File.WriteAllText(probe, "ok"); File.Delete(probe); return true;
        }
        catch { return false; }
    }
}
