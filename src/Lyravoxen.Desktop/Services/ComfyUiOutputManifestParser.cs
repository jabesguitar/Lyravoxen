using System.IO;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record ComfyUiOutputReference(string NodeId, string OutputKind, string FileName, string Subfolder, string Type);

/// <summary>Parses only completed, safe output references from ComfyUI history responses.</summary>
public static class ComfyUiOutputManifestParser
{
    private static readonly HashSet<string> OutputKinds = new(StringComparer.Ordinal)
        { "images", "videos", "gifs", "audio", "files" };

    public static IReadOnlyList<ComfyUiOutputReference> Parse(string historyJson, string promptId)
    {
        if (string.IsNullOrWhiteSpace(promptId) || promptId.Length > 128 ||
            promptId.Any(ch => !(char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_')))
            throw new ArgumentException("Identificador de tarefa ComfyUI inválido.", nameof(promptId));

        using var document = JsonDocument.Parse(historyJson);
        if (document.RootElement.ValueKind != JsonValueKind.Object ||
            !document.RootElement.TryGetProperty(promptId, out var job) ||
            job.ValueKind != JsonValueKind.Object ||
            !job.TryGetProperty("outputs", out var outputs) ||
            outputs.ValueKind != JsonValueKind.Object)
            return Array.Empty<ComfyUiOutputReference>();

        var results = new List<ComfyUiOutputReference>();
        foreach (var node in outputs.EnumerateObject())
        {
            if (node.Value.ValueKind != JsonValueKind.Object) continue;
            foreach (var output in node.Value.EnumerateObject())
            {
                if (!OutputKinds.Contains(output.Name) || output.Value.ValueKind != JsonValueKind.Array) continue;
                foreach (var item in output.Value.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Object) continue;
                    var fileName = GetString(item, "filename");
                    var subfolder = GetString(item, "subfolder");
                    var type = GetString(item, "type");
                    if (!IsSafeFileName(fileName) || !IsSafeSubfolder(subfolder) ||
                        !string.Equals(type, "output", StringComparison.OrdinalIgnoreCase) ||
                        !AiStudioAttachmentStore.IsSupportedExtension(fileName))
                        continue;
                    results.Add(new ComfyUiOutputReference(node.Name, output.Name, fileName, subfolder, "output"));
                }
            }
        }

        return results
            .DistinctBy(item => item.FileName + "|" + item.Subfolder + "|" + item.Type, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static string GetString(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? "" : "";

    private static bool IsSafeFileName(string value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= 240 &&
        value is not "." and not ".." &&
        Path.GetFileName(value) == value &&
        !value.Contains('/') && !value.Contains('\\') && !value.Contains(':') &&
        !value.Any(char.IsControl);

    private static bool IsSafeSubfolder(string value)
    {
        if (string.IsNullOrEmpty(value)) return true;
        if (value.Length > 512 || value.StartsWith('/') || value.Contains('\\') || value.Contains(':') || value.Any(char.IsControl))
            return false;
        return value.Split('/').All(segment => segment.Length > 0 && segment is not "." and not "..");
    }
}
