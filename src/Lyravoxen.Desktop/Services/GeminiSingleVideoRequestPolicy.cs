namespace Lyravoxen.Services;

/// <summary>Creates a Gemini video request containing exactly one supported YouTube source.</summary>
internal static class GeminiSingleVideoRequestPolicy
{
    public static object[] CreateParts(string videoUrl, string prompt)
    {
        if (!Uri.TryCreate(videoUrl, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
            !(uri.Host.Equals("youtube.com", StringComparison.OrdinalIgnoreCase) ||
              uri.Host.EndsWith(".youtube.com", StringComparison.OrdinalIgnoreCase) ||
              uri.Host.Equals("youtu.be", StringComparison.OrdinalIgnoreCase)) ||
            string.IsNullOrWhiteSpace(prompt) || prompt.Length > 40_000)
            throw new ArgumentException("É necessário um único URL HTTPS válido do YouTube e um prompt limitado.");
        return new object[]
        {
            new { file_data = new { file_uri = uri.AbsoluteUri } },
            new { text = prompt }
        };
    }
}
