using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

// Isolates the production parser from setup/UI dependencies in this executable test harness.
internal static class WhisperXSetupService
{
    public static string SettingsPath => Path.Combine(Path.GetTempPath(), "lyravoxen-whisperx-contract-test.json");
    public static string DataRoot => Environment.GetEnvironmentVariable("LYRAVOXEN_TEST_DATA_ROOT")
        ?? Path.Combine(Path.GetTempPath(), "lyravoxen-local-chat-contract-test");
}

internal static class LyricsPreviewService
{
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var chars = value.Normalize(NormalizationForm.FormD)
            .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark).ToArray();
        return Regex.Replace(new string(chars).ToLowerInvariant(), @"[^a-z0-9]+", " ").Trim();
    }
}
