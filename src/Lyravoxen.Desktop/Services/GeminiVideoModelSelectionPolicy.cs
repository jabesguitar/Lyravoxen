namespace Lyravoxen.Services;

/// <summary>Chooses a current multimodal Gemini model for video analysis, preferring stable video-capable Flash models.</summary>
internal static class GeminiVideoModelSelectionPolicy
{
    private static readonly string[] PreferredModels =
    {
        "gemini-3.8-flash", "gemini-3.7-flash", "gemini-3.6-flash",
        "gemini-3.5-flash", "gemini-2.5-flash"
    };

    public static string? Select(IEnumerable<string> availableGenerateContentModels)
    {
        var available = new HashSet<string>(availableGenerateContentModels.Where(IsSafeModelId), StringComparer.OrdinalIgnoreCase);
        foreach (var preferred in PreferredModels)
            if (available.Contains(preferred)) return preferred;
        return available.OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(name => name.Contains("flash", StringComparison.OrdinalIgnoreCase) &&
                !name.Contains("image", StringComparison.OrdinalIgnoreCase) &&
                !name.Contains("live", StringComparison.OrdinalIgnoreCase) &&
                !name.Contains("tts", StringComparison.OrdinalIgnoreCase) &&
                !name.Contains("transcribe", StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsSafeModelId(string? value) => !string.IsNullOrWhiteSpace(value) &&
        value.Length <= 128 && value.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_' or '.');
}
