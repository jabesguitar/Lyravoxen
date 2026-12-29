using System.Text.Json;

namespace Lyravoxen.Services;

/// <summary>Finds a complete JSON object with the requested array property inside model output.</summary>
internal static class GeminiResponseJsonParser
{
    internal static JsonDocument? TryParseObjectWithArrayProperty(string text, string propertyName)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(propertyName)) return null;

        for (var start = 0; start < text.Length; start++)
        {
            if (text[start] != '{') continue;

            var depth = 0;
            var inString = false;
            var escaped = false;
            for (var end = start; end < text.Length; end++)
            {
                var ch = text[end];
                if (inString)
                {
                    if (escaped) escaped = false;
                    else if (ch == '\\') escaped = true;
                    else if (ch == '"') inString = false;
                    continue;
                }

                if (ch == '"') { inString = true; continue; }
                if (ch == '{') depth++;
                else if (ch == '}' && --depth == 0)
                {
                    try
                    {
                        var candidate = JsonDocument.Parse(text[start..(end + 1)]);
                        if (candidate.RootElement.ValueKind == JsonValueKind.Object &&
                            candidate.RootElement.TryGetProperty(propertyName, out var value) &&
                            value.ValueKind == JsonValueKind.Array)
                            return candidate;
                        candidate.Dispose();
                    }
                    catch (JsonException) { }
                    break;
                }
            }
        }

        return null;
    }
}
