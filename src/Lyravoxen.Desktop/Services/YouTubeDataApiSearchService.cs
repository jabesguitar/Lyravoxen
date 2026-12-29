using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

internal sealed record YouTubeVideoSearchCandidate(
    string VideoId, string Url, string Title, string ChannelTitle, string Description);

internal readonly record struct YouTubeSearchQuotaSnapshot(DateOnly UtcDate, int Used);

internal static class YouTubeSearchQuotaPolicy
{
    public const int DailyLimit = 20;

    public static YouTubeSearchQuotaSnapshot Consume(DateOnly todayUtc, DateOnly storedDate,
        int storedUsed, int dailyLimit = DailyLimit)
    {
        if (dailyLimit < 1 || storedUsed < 0)
            throw new ArgumentOutOfRangeException(nameof(storedUsed));
        var used = storedDate == todayUtc ? storedUsed : 0;
        if (used >= dailyLimit)
            throw new InvalidOperationException("Limite local de 20 buscas do YouTube atingido hoje (UTC).");
        return new YouTubeSearchQuotaSnapshot(todayUtc, used + 1);
    }
}

internal static class YouTubeSungReferencePolicy
{
    private static readonly string[] ExcludedTerms =
    {
        "karaoke", "instrumental", "playback", "backingtrack", "novocals",
        "minusone", "semvoz", "semvocal", "karaokeversion", "instrumentalversion"
    };

    public static bool IsEligible(string title, string channelTitle, string description,
        string track, string? artist)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(track))
            return false;
        var normalizedTitle = Normalize(title);
        var normalizedTrack = Normalize(track);
        if (normalizedTrack.Length < 3 || !normalizedTitle.Contains(normalizedTrack, StringComparison.Ordinal))
            return false;
        var combined = Normalize(title + " " + channelTitle + " " + description);
        if (ExcludedTerms.Any(term => combined.Contains(term, StringComparison.Ordinal)))
            return false;
        var normalizedArtist = Normalize(artist);
        return normalizedArtist.Length == 0 ||
            combined.Contains(normalizedArtist, StringComparison.Ordinal);
    }

    private static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var chars = decomposed.Where(ch =>
            CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark).ToArray();
        return new string(chars).ToLowerInvariant().Where(char.IsLetterOrDigit)
            .Aggregate(new System.Text.StringBuilder(), (builder, ch) => builder.Append(ch)).ToString();
    }
}

internal sealed class YouTubeDataApiSearchService
{
    private static readonly HttpClient SharedHttp = new() { Timeout = TimeSpan.FromSeconds(20) };
    private static readonly SemaphoreSlim QuotaGate = new(1, 1);
    private readonly string _quotaFile;
    private readonly HttpClient _http;

    public YouTubeDataApiSearchService(string quotaFile, HttpClient? httpClient = null)
    {
        if (string.IsNullOrWhiteSpace(quotaFile))
            throw new ArgumentException("Arquivo local de cota obrigatório.", nameof(quotaFile));
        _quotaFile = quotaFile;
        _http = httpClient ?? SharedHttp;
    }

    public async Task<string> TestConnectionAsync(string apiKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Trim().Length < 10 || apiKey.Length > 256)
            throw new ArgumentException("Informe uma chave válida da YouTube Data API v3.", nameof(apiKey));

        // videos.list costs one quota unit and verifies the API/key without consuming
        // the application's separate 20-search daily allowance.
        var url = "https://www.googleapis.com/youtube/v3/videos?part=id&id=dQw4w9WgXcQ&key=" +
            Uri.EscapeDataString(apiKey.Trim());
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        using var response = await _http.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var detail = "O Google não forneceu detalhes adicionais.";
            try
            {
                using var errorJson = JsonDocument.Parse(body);
                if (errorJson.RootElement.TryGetProperty("error", out var error) &&
                    error.TryGetProperty("message", out var message))
                    detail = message.GetString() ?? detail;
            }
            catch (JsonException) { }
            throw new InvalidOperationException("YouTube Data API v3 recusou a chave (HTTP " +
                (int)response.StatusCode + "): " + detail);
        }

        using var json = JsonDocument.Parse(body);
        if (!json.RootElement.TryGetProperty("items", out var items) ||
            items.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("A API respondeu, mas não retornou a lista esperada de vídeos.");
        return "Conexão YouTube confirmada. A chave foi aceita pela YouTube Data API v3.";
    }

    // Searches share one process-wide gate, even across short-lived service instances.
    private static readonly SemaphoreSlim SearchGate389 = new(1,1);
    private static DateTimeOffset Resume389 = DateTimeOffset.MinValue;
    public async Task<IReadOnlyList<YouTubeVideoSearchCandidate>> SearchSungReferencesAsync(
        string track, string? artist, string apiKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(track) || track.Length > 200 ||
            (artist?.Length ?? 0) > 200 || string.IsNullOrWhiteSpace(apiKey) ||
            apiKey.Trim().Length < 10 || apiKey.Length > 256)
            throw new ArgumentException("Informe título, intérprete válido e uma chave da YouTube Data API.");
        await SearchGate389.WaitAsync(cancellationToken);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if(DateTimeOffset.UtcNow < Resume389)
                return Array.Empty<YouTubeVideoSearchCandidate>();
            return await SearchCore389(track,artist,apiKey,cancellationToken);
        }
        finally { SearchGate389.Release(); }
    }

    private async Task<IReadOnlyList<YouTubeVideoSearchCandidate>> SearchCore389(
        string track, string? artist, string apiKey, CancellationToken cancellationToken)
    {
        await ConsumeQuotaAsync(cancellationToken);

        var searchText = string.IsNullOrWhiteSpace(artist)
            ? "\"" + track.Trim() + "\" -karaoke -instrumental -playback -\"backing track\""
            : "\"" + track.Trim() + "\" \"" + artist.Trim() + "\" -karaoke -instrumental -playback -\"backing track\"";
        var url = "https://www.googleapis.com/youtube/v3/search?part=snippet&type=video&videoEmbeddable=true" +
            "&maxResults=10&order=relevance&safeSearch=moderate&regionCode=BR&relevanceLanguage=pt&q=" + Uri.EscapeDataString(searchText) +
            "&key=" + Uri.EscapeDataString(apiKey.Trim());
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        using var response = await _http.SendAsync(request, cancellationToken);
        if ((int)response.StatusCode == 429)
        {
            var now = DateTimeOffset.UtcNow;
            var retry = response.Headers.RetryAfter;
            var wait = retry?.Delta ?? ((retry?.Date ?? now.AddMinutes(5)) - now);
            if(wait < TimeSpan.FromSeconds(60)) wait=TimeSpan.FromSeconds(60);
            Resume389 = wait >= DateTimeOffset.MaxValue-now ? DateTimeOffset.MaxValue : now+wait;
            // Empty result intentionally resumes FindSungReferenceAsync at its catalogue path.
            return Array.Empty<YouTubeVideoSearchCandidate>();
        }
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("A pesquisa oficial do YouTube falhou (HTTP " +
                (int)response.StatusCode + "). Confira a chave e a ativação da YouTube Data API v3.");
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        if (!json.RootElement.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("A resposta da YouTube Data API não contém a lista de vídeos.");
        var results = new List<YouTubeVideoSearchCandidate>();
        foreach (var item in items.EnumerateArray())
        {
            if (!item.TryGetProperty("id", out var idNode) ||
                !idNode.TryGetProperty("videoId", out var videoNode)) continue;
            var videoId = videoNode.GetString();
            if (string.IsNullOrWhiteSpace(videoId) || videoId.Length > 64 ||
                !videoId.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_')) continue;
            if (!item.TryGetProperty("snippet", out var snippet)) continue;
            var title = ReadString(snippet, "title");
            var channel = ReadString(snippet, "channelTitle");
            var description = ReadString(snippet, "description");
            if (!YouTubeSungReferencePolicy.IsEligible(title, channel, description, track, artist))
                continue;
            results.Add(new YouTubeVideoSearchCandidate(videoId,
                "https://www.youtube.com/watch?v=" + videoId, title, channel, description));
        }
        return results;
    }

    private async Task ConsumeQuotaAsync(CancellationToken cancellationToken)
    {
        await QuotaGate.WaitAsync(cancellationToken);
        try
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var storedDate = DateOnly.MinValue;
            var storedUsed = 0;
            if (File.Exists(_quotaFile))
            {
                try
                {
                    using var state = JsonDocument.Parse(
                        await File.ReadAllTextAsync(_quotaFile, cancellationToken));
                    if (state.RootElement.ValueKind != JsonValueKind.Object ||
                        !state.RootElement.TryGetProperty("UtcDate", out var dateNode) ||
                        dateNode.ValueKind != JsonValueKind.String ||
                        !DateOnly.TryParseExact(dateNode.GetString(), "yyyy-MM-dd",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out storedDate) ||
                        !state.RootElement.TryGetProperty("Used", out var usedNode) ||
                        !usedNode.TryGetInt32(out storedUsed) || storedUsed < 0)
                        throw new InvalidDataException("O registro local da cota YouTube está inválido; busca bloqueada por segurança.");
                }
                catch (JsonException)
                {
                    throw new InvalidDataException("O registro local da cota YouTube está corrompido; busca bloqueada por segurança.");
                }
            }
            var next = YouTubeSearchQuotaPolicy.Consume(today, storedDate, storedUsed);
            var directory = Path.GetDirectoryName(_quotaFile);
            if (string.IsNullOrWhiteSpace(directory))
                throw new InvalidOperationException("Diretório do contador diário inválido.");
            Directory.CreateDirectory(directory);
            var temp = _quotaFile + ".tmp";
            await File.WriteAllTextAsync(temp, JsonSerializer.Serialize(new { UtcDate = next.UtcDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Used = next.Used }), cancellationToken);
            File.Move(temp, _quotaFile, true);
        }
        finally { QuotaGate.Release(); }
    }

    private static string ReadString(JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? "" : "";
}
