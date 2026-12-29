using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

internal enum LyricsAvailability { Library, Synced, PlainOnly, NotFound, OfflineNotFound, Error, Suspended }

/// <summary>Resultado da verificação "este vídeo já tem letra?" (sem abrir janelas, sem alterar nada).</summary>
internal sealed record LyricsPreview
{
    public LyricsAvailability Availability { get; init; }
    public string VideoTitle { get; init; } = "";
    public string VideoChannel { get; init; } = "";
    /// <summary>VideoId da ficha salva que forneceu a letra. Diferente do vídeo consultado quando há equivalência segura.</summary>
    public string SourceVideoId { get; init; } = "";
    /// <summary>Título da música e intérprete deduzidos do título/canal do vídeo (já sem "Playback", "Legendado"...).</summary>
    public string GuessTrack { get; init; } = "";
    public string GuessArtist { get; init; } = "";
    public string FoundTrack { get; init; } = "";
    public string FoundArtist { get; init; } = "";
    /// <summary>False quando a faixa do catálogo tem o nome certo mas o artista não aparece no título/canal: conferir a versão.</summary>
    public bool ArtistMatches { get; init; } = true;
    public int CueCount { get; init; }
    /// <summary>Quantos resultados o catálogo devolveu na busca (ajuda a entender um "não encontrada").</summary>
    public int CatalogResults { get; init; }
    /// <summary>Perfis salvos candidatos para revisão humana.</summary>
    public List<SyncProfile> SavedProfileCandidates { get; init; } = new();
    /// <summary>Confiança da correspondência textual; sinal auxiliar, nunca validação acústica.</summary>
    public double MatchScore { get; init; }
    public double MatchMargin { get; init; }
    public int CandidateCount { get; init; }
    /// <summary>Primeiras linhas da letra, para o operador conferir se é o mesmo louvor.</summary>
    public string Preview { get; init; } = "";
    /// <summary>Frases com tempo da letra do catálogo (vazio se só houver texto ou se veio da biblioteca).</summary>
    public List<LyricCue> Cues { get; init; } = new();
    /// <summary>Letra completa em texto, sem tempos.</summary>
    public string PlainText { get; init; } = "";
    public DateTime CreatedAt { get; init; } = DateTime.Now;

    public string Headline => Availability switch
    {
        LyricsAvailability.Suspended => RecordingLyricsHoldStore.ReviewMessage,
        LyricsAvailability.Library => "✅ Letra já cadastrada na sua biblioteca" +
            (CueCount > 0 ? " (" + CueCount + " frases sincronizadas)." : " (texto sem tempos)."),
        LyricsAvailability.Synced => (ArtistMatches ? "✅" : "🟡") + " Letra sincronizada no catálogo: " + FoundTrack +
            (string.IsNullOrWhiteSpace(FoundArtist) ? "" : " — " + FoundArtist) +
            (ArtistMatches ? "." : ". Confira se é a mesma versão."),
        LyricsAvailability.PlainOnly => "🟡 Letra só em texto (sem tempos) no catálogo: " + FoundTrack +
            (string.IsNullOrWhiteSpace(FoundArtist) ? "" : " — " + FoundArtist) +
            ". Dá para usar com a marcação por toque.",
        LyricsAvailability.NotFound => "❌ Letra não encontrada no catálogo" + (CatalogResults > 0 ? " (" + CatalogResults + " resultados, nenhum com esse nome)" : "") + ". Será preciso cadastrar.",
        LyricsAvailability.OfflineNotFound => "📴 Nenhuma letra encontrada na biblioteca local (modo offline).",
        _ => "⚠ Não foi possível verificar agora (sem internet?)."
    };
}

internal sealed record LyricsCandidateSearchResult(bool Ok, List<LyricsPreview> Candidates, string Message);
internal sealed record LyricsVideoMetadata(
    string VideoTitle, string VideoChannel, string Track, string Artist, bool Confident);

internal static class LyricsPreviewService
{
    private static readonly HttpClient Http = CreateHttp();
    private static readonly Dictionary<string, LyricsPreview> Cache = new();
    private static readonly Dictionary<string, (string Title, string AuthorName)> VideoMetadataCache = new(StringComparer.Ordinal);

    private static HttpClient CreateHttp()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Lyravoxen/1.0 (https://github.com/jabesguitar/Lyravoxen)");
        return client;
    }

    /// <summary>Resultados de erro valem 2 minutos e ausências locais 15 segundos, para permitir troca de modo.</summary>
    internal static LyricsPreview Suspended(string videoId) => new()
    {
        Availability = LyricsAvailability.Suspended,
        SourceVideoId = videoId
    };

    public static LyricsPreview? Cached(string videoId)
    {
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return Suspended(videoId);
        if (RecordingLyricsHoldStore.Shared.WasHeld(videoId)) return null;
        lock (Cache)
        {
            if (!Cache.TryGetValue(videoId, out var hit) ||
                RecordingLyricsHoldStore.Shared.WasHeld(hit.SourceVideoId)) return null;
            if (hit.Availability == LyricsAvailability.Error && DateTime.Now - hit.CreatedAt > TimeSpan.FromMinutes(2)) return null;
            if (hit.Availability == LyricsAvailability.OfflineNotFound && DateTime.Now - hit.CreatedAt > TimeSpan.FromSeconds(15)) return null;
            return hit;
        }
    }

    private static LyricsPreview Store(string videoId, LyricsPreview preview)
    {
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId) ||
            RecordingLyricsHoldStore.Shared.IsHeld(preview.SourceVideoId)) return Suspended(videoId);
        if (!RecordingLyricsHoldStore.Shared.WasHeld(videoId) &&
            !RecordingLyricsHoldStore.Shared.WasHeld(preview.SourceVideoId))
            lock (Cache) Cache[videoId] = preview;
        return preview;
    }

    /// <summary>
    /// Identifica título e intérprete pelo link do YouTube. Se duas partes do título não tiverem
    /// pista suficiente, consulta o catálogo gratuito para confirmar a ordem.
    /// Sem confirmação, Confident fica false e os campos existentes não devem ser sobrescritos.
    /// </summary>
    internal static (string Title,string Channel)? DiscoveryMetadata432(string id)
    {
        lock(VideoMetadataCache)
            if(VideoMetadataCache.TryGetValue(id,out var entry) &&
               !string.IsNullOrWhiteSpace(entry.Title) && entry.Title.Length<=512 && entry.AuthorName.Length<=512)
                return (entry.Title,entry.AuthorName);
        return null;
    }

    public static async Task<LyricsVideoMetadata?> ResolveVideoMetadataAsync(
        string videoId, IEnumerable<string>? knownArtists = null, bool resolveAmbiguousOrder = true)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return null;

        var knownArtistSnapshot = (knownArtists ?? Enumerable.Empty<string>()).ToArray();
        (string Title, string AuthorName) details;
        var foundInCache = false;
        lock (VideoMetadataCache)
            foundInCache = VideoMetadataCache.TryGetValue(videoId, out details);

        if (!foundInCache)
        {
            try
            {
                var endpoint = "https://www.youtube.com/oembed?url=" +
                    Uri.EscapeDataString("https://www.youtube.com/watch?v=" + videoId) + "&format=json";
                using var response = await Http.GetAsync(endpoint);
                if (!response.IsSuccessStatusCode) return null;
                using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                var title = json.RootElement.TryGetProperty("title", out var titleElement)
                    ? titleElement.GetString() ?? "" : "";
                var channel = json.RootElement.TryGetProperty("author_name", out var channelElement)
                    ? channelElement.GetString() ?? "" : "";
                if (string.IsNullOrWhiteSpace(title)) return null;
                details = (title, channel);
                lock (VideoMetadataCache) VideoMetadataCache[videoId] = details;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                return null;
            }
        }

        var parsed = TrackTitleParser.Parse(details.Title, details.AuthorName, knownArtistSnapshot);
        if (!parsed.Confident && resolveAmbiguousOrder)
        {
            var order = await ResolveOrderAsync(parsed.PartA, parsed.PartB);
            if (order == true) parsed = new ParsedTrack(parsed.PartA, parsed.PartB, true);
            else if (order == false) parsed = parsed with { Confident = true };
        }

        return new LyricsVideoMetadata(details.Title, details.AuthorName, parsed.Track, parsed.Artist, parsed.Confident);
    }

    // Read-only recovery: deliberately bypass the held recording's library/cache,
    // but never bypass its projection guard or write back a candidate.
    internal static async Task<LyricsPreview> SearchHeldRecoveryAsync(string videoId, LibraryVideo rejected)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return new LyricsPreview { Availability = LyricsAvailability.NotFound };
        try
        {
            var metadata = await ResolveVideoMetadataAsync(videoId, resolveAmbiguousOrder: false);
            if (metadata is null) return new LyricsPreview { Availability = LyricsAvailability.Error };
            var queries = BuildQueries(metadata.VideoTitle, metadata.VideoChannel);
            var items = new List<JsonElement>();
            foreach (var term in queries.Take(3))
            {
                var response = await SearchCandidateCatalogQueryAsync("q=" + Uri.EscapeDataString(term));
                items.AddRange(response.Items.Take(20));
                if (response.RateLimited) break;
            }
            return PickHeldRecovery(items, metadata.VideoTitle, metadata.VideoChannel, videoId, rejected);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return new LyricsPreview { Availability = LyricsAvailability.Error };
        }
    }

    internal static LyricsPreview PickHeldRecovery(IEnumerable<JsonElement> items, string title, string channel,
        string videoId, LibraryVideo rejected)
    {
        // Filter a demonstrated wrong association before ranking, not after the
        // wrong candidate has already displaced the correct composition.
        static string RejectedTextKey(string text) => Regex.Replace(text.Normalize(NormalizationForm.FormKC).ToLowerInvariant(), @"\s+", " ").Trim();
        var rejectedKey = RejectedTextKey(rejected.FullLyrics ?? "");
        var remaining = items.Where(item =>
        {
            if (item.ValueKind != JsonValueKind.Object) return false;
            string Str(string key) => item.TryGetProperty(key, out var e) && e.ValueKind == JsonValueKind.String ? e.GetString() ?? "" : "";
            var plain = Str("plainLyrics");
            var synced = Str("syncedLyrics");
            // A rejected text can be republished with another artist or LRC timestamps.
            // Exclude it before ranking, so it cannot hide a legitimate alternative.
            if (rejectedKey.Length > 0 &&
                (RejectedTextKey(plain) == rejectedKey ||
                 RejectedTextKey(string.Join("\n", LrcTextLines(synced))) == rejectedKey))
                return false;
            var candidate = new LibraryVideo { VideoId = videoId, TrackName = Str("trackName"), Artist = Str("artistName"),
                FullLyrics = plain + "\n" + synced };
            return !RecordingLyricsHoldStore.MatchesKnownRejectedComposition(candidate, videoId);
        }).ToList();
        var picked = Pick(remaining, title, channel);
        if (picked.Availability is not (LyricsAvailability.PlainOnly or LyricsAvailability.Synced) ||
            string.IsNullOrWhiteSpace(picked.PlainText))
            return picked;
        static string TextKey(string text) => Regex.Replace(text.Normalize(NormalizationForm.FormKC).ToLowerInvariant(), @"\s+", " ").Trim();
        if (!string.IsNullOrWhiteSpace(rejected.FullLyrics) && TextKey(picked.PlainText) == TextKey(rejected.FullLyrics))
            return new LyricsPreview { Availability = LyricsAvailability.NotFound, VideoTitle = title };
        return picked with { Availability = LyricsAvailability.PlainOnly, SourceVideoId = "", Cues = new List<LyricCue>(), CueCount = 0,
            MatchScore = 0, MatchMargin = 0, CandidateCount = 0 };
    }

    /// <summary>Chamar da thread da tela: a biblioteca é lida antes do primeiro await.</summary>
    public static LyricsPreview CheckLocal(string videoId, IEnumerable<LibraryFolder> library)
    {
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return Suspended(videoId);
        var current = LibraryMatch(videoId, library);
        if (current is not null) return Store(videoId, current);

        // A cached library preview is not a substitute for a current saved record.
        // Retain offline access to the existing catalog cache.
        if (Cached(videoId) is { Availability: LyricsAvailability.Synced or LyricsAvailability.PlainOnly or LyricsAvailability.NotFound or LyricsAvailability.OfflineNotFound } cached)
            return cached;

        return Store(videoId, new LyricsPreview { Availability = LyricsAvailability.OfflineNotFound });
    }

    /// <summary>Online-only catalog lookup. It intentionally bypasses local lyric matches and cache.</summary>
    public static async Task<LyricsPreview> CheckOnlineAsync(
        string videoId,
        IEnumerable<LibraryFolder> library)
    {
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return Suspended(videoId);
        var videos = library.SelectMany(folder => folder.Videos ?? new List<LibraryVideo>())
            .Where(video => !video.IsOffline)
            .ToList();

        string title, author;
        try
        {
            var endpoint = "https://www.youtube.com/oembed?url=" +
                           Uri.EscapeDataString("https://www.youtube.com/watch?v=" + videoId) + "&format=json";
            using var response = await Http.GetAsync(endpoint);
            if (!response.IsSuccessStatusCode)
                return Store(videoId, new LyricsPreview { Availability = LyricsAvailability.Error });
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            title = json.RootElement.TryGetProperty("title", out var t) ? t.GetString() ?? "" : "";
            author = json.RootElement.TryGetProperty("author_name", out var a) ? a.GetString() ?? "" : "";
            if(!string.IsNullOrWhiteSpace(title)) lock(VideoMetadataCache) VideoMetadataCache[videoId]=(title,author);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return Store(videoId, new LyricsPreview { Availability = LyricsAvailability.Error });
        }

        try
        {
            var items = await SearchCatalogAsync(BuildQueries(title, author));
            var guess = TrackTitleParser.Parse(title, author, videos.Select(video => video.Artist));
            if (!guess.Confident)
            {
                var order = DecideOrder(items, guess.PartA, guess.PartB);
                if (order == true) guess = new ParsedTrack(guess.PartA, guess.PartB, true);
                else if (order == false) guess = guess with { Confident = true };
            }

            return Store(videoId, Pick(items, title, author) with
            {
                VideoChannel = author,
                GuessTrack = guess.Track,
                GuessArtist = guess.Artist,
                CatalogResults = items.Count
            });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return Store(videoId, new LyricsPreview { Availability = LyricsAvailability.Error, VideoTitle = title, VideoChannel = author });
        }
    }

    /// <summary>Chamar da thread da tela: a biblioteca é lida antes do primeiro await.</summary>
    public static async Task<LyricsPreview> CheckAsync(string videoId, IEnumerable<LibraryFolder> library, bool force = false)
    {
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return Suspended(videoId);
        var videos = library.SelectMany(folder => folder.Videos).Where(video => !video.IsOffline).ToList();
        var byId = videos.FirstOrDefault(video => video.VideoId == videoId && HasLyrics(video));
        if (byId is not null) return Store(videoId, FromLibrary(byId, byId.Title));

        if (!force && Cached(videoId) is { } hit &&
            hit.Availability is not (LyricsAvailability.OfflineNotFound or LyricsAvailability.Library)) return hit;

        var metadata = await ResolveVideoMetadataAsync(videoId, videos.Select(video => video.Artist), resolveAmbiguousOrder: false);
        if (metadata is null)
            return Store(videoId, new LyricsPreview { Availability = LyricsAvailability.Error });
        var title = metadata.VideoTitle;
        var author = metadata.VideoChannel;

        // Uma ficha de outro VideoId nunca é fonte automática de letra/timeline.
        // Título/canal podem apontar para outra música, cover, medley ou versão; mantenha a
        // equivalência apenas como candidata de revisão e continue a busca sem importar seus cues.
        var sameSongCandidate = FindEquivalentSavedVideo(title, author, videos);
        if (sameSongCandidate is not null)
            AppLog.Info("Candidata de biblioteca não aplicada: gravação de origem " +
                sameSongCandidate.VideoId + " difere do destino " + videoId +
                "; exige validação de identidade acústica.");

        try
        {
            var items = await SearchCatalogAsync(BuildQueries(title, author));
            var guess = TrackTitleParser.Parse(title, author, videos.Select(video => video.Artist));
            if (!guess.Confident)
            {
                // "A - B" sem pistas: os resultados do catálogo mostram qual é a música e qual é o intérprete.
                var order = DecideOrder(items, guess.PartA, guess.PartB);
                if (order == true) guess = new ParsedTrack(guess.PartA, guess.PartB, true);
                else if (order == false) guess = guess with { Confident = true };
            }
            return Store(videoId, Pick(items, title, author) with
            {
                VideoChannel = author,
                GuessTrack = guess.Track,
                GuessArtist = guess.Artist,
                CatalogResults = items.Count
            });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return Store(videoId, new LyricsPreview { Availability = LyricsAvailability.Error, VideoTitle = title, VideoChannel = author });
        }
    }

    /// <summary>Consulta o catálogo (lrclib) em paralelo, uma consulta de texto livre (q=) por termo.</summary>
    private static Task<List<JsonElement>> SearchCatalogAsync(IEnumerable<string> terms) =>
        SearchCatalogQueriesAsync(terms.Select(term => "q=" + Uri.EscapeDataString(term)));

    /// <summary>Cada item é a query-string pronta ("q=..." ou "track_name=...&amp;artist_name=...").</summary>
    private static async Task<List<JsonElement>> SearchCatalogQueriesAsync(IEnumerable<string> queryStrings)
    {
        var tasks = queryStrings.Distinct(StringComparer.Ordinal).Select(async queryString =>
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://lrclib.net/api/search?" + queryString);
            using var response = await Http.SendAsync(request);
            if (!response.IsSuccessStatusCode) return new List<JsonElement>();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return json.RootElement.ValueKind == JsonValueKind.Array
                ? json.RootElement.EnumerateArray().Select(item => item.Clone()).ToList()
                : new List<JsonElement>();
        }).ToList();
        return (await Task.WhenAll(tasks)).SelectMany(list => list).ToList();
    }

    /// <summary>Letra já salva na biblioteca para este vídeo (ou null). Chamar da thread da tela.</summary>
    public static LyricsPreview? LibraryMatch(string videoId, IEnumerable<LibraryFolder> library)
    {
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return Suspended(videoId);
        var video = library.SelectMany(folder => folder.Videos)
            .FirstOrDefault(item => !item.IsOffline && item.VideoId == videoId && HasLyrics(item));
        return video is null ? null : FromLibrary(video, video.Title);
    }

    /// <summary>Procura a letra pelo nome da música e do intérprete digitados (tolera "Ao Vivo", ordem trocada e pequenas diferenças).</summary>

    public static LyricsPreview SearchLocalByNames(
        string track, string artist, IEnumerable<LibraryFolder> library)
    {
        ArgumentNullException.ThrowIfNull(library);
        var normalizedTrack = Normalize(track);
        var normalizedArtist = Normalize(artist);
        if (normalizedTrack.Length == 0)
            return new LyricsPreview { Availability = LyricsAvailability.OfflineNotFound };

        var match = library.SelectMany(folder => folder.Videos ?? new List<LibraryVideo>())
            .Where(video => !RecordingLyricsHoldStore.Shared.IsRecordBlocked(video) &&
                (!string.IsNullOrWhiteSpace(video.FullLyrics) || (video.Cues?.Count ?? 0) > 0))
            .Where(video =>
            {
                var savedTrack = Normalize(string.IsNullOrWhiteSpace(video.TrackName) ? video.Title : video.TrackName);
                var savedArtist = Normalize(video.Artist);
                return savedTrack.Contains(normalizedTrack, StringComparison.Ordinal) &&
                       (normalizedArtist.Length == 0 || savedArtist.Contains(normalizedArtist, StringComparison.Ordinal));
            })
            .OrderByDescending(video => video.Cues?.Count ?? 0)
            .FirstOrDefault();

        return match is null
            ? new LyricsPreview { Availability = LyricsAvailability.OfflineNotFound }
            : FromLibrary(match, match.Title);
    }

    internal static async Task<LyricsPreview> SearchByNamesAsync(
        string track, string artist, IEnumerable<LibraryFolder> library,
        AiPreparationMode mode,
        Func<string, string, Task<LyricsPreview>>? onlineLookup = null)
    {
        ArgumentNullException.ThrowIfNull(library);
        var snapshot = library.ToArray();
        if (mode is AiPreparationMode.Offline or AiPreparationMode.Hybrid)
        {
            var local = SearchLocalByNames(track, artist, snapshot);
            if (local.Availability == LyricsAvailability.Library || mode == AiPreparationMode.Offline)
                return local;
        }

        if (onlineLookup is not null)
            return await onlineLookup(track, artist).ConfigureAwait(false);
        return await SearchByNamesAsync(track, artist).ConfigureAwait(false);
    }

    public static async Task<LyricsPreview> SearchByNamesAsync(string track, string artist)
    {
        track = CleanTitle(track);
        artist = CleanTitle(artist);
        if (track.Length == 0) return new LyricsPreview { Availability = LyricsAvailability.NotFound };
        try
        {
            var queryStrings = new List<string>();
            if (artist.Length > 0)
            {
                queryStrings.Add("q=" + Uri.EscapeDataString(track + " " + artist));
                queryStrings.Add("track_name=" + Uri.EscapeDataString(track) + "&artist_name=" + Uri.EscapeDataString(artist));
            }
            queryStrings.Add("q=" + Uri.EscapeDataString(track));
            queryStrings.Add("track_name=" + Uri.EscapeDataString(track));
            return PickByNames(await SearchCatalogQueriesAsync(queryStrings), track, artist);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return new LyricsPreview { Availability = LyricsAvailability.Error };
        }
    }

    /// <summary>
    /// Busca várias versões para o operador escolher. Faz uma consulta por vez, identificando o cliente
    /// e respeitando uma pausa curta entre consultas para não sobrecarregar o LRCLIB.
    /// </summary>
    public static async Task<LyricsCandidateSearchResult> SearchCandidatesAsync(string track, string artist)
    {
        track = CleanTitle(track);
        artist = CleanTitle(artist);
        if (track.Length == 0)
            return new LyricsCandidateSearchResult(false, new List<LyricsPreview>(), "Informe o título da música.");

        var queries = new List<string>();
        if (artist.Length > 0)
        {
            queries.Add("q=" + Uri.EscapeDataString(track + " " + artist));
            queries.Add("track_name=" + Uri.EscapeDataString(track) + "&artist_name=" + Uri.EscapeDataString(artist));
        }
        queries.Add("q=" + Uri.EscapeDataString(track));
        queries.Add("track_name=" + Uri.EscapeDataString(track));

        try
        {
            var items = new List<JsonElement>();
            var uniqueQueries = queries.Distinct(StringComparer.Ordinal).Take(4).ToList();
            var rateLimited = false;
            for (var index = 0; index < uniqueQueries.Count; index++)
            {
                var response = await SearchCandidateCatalogQueryAsync(uniqueQueries[index]);
                items.AddRange(response.Items.Take(20));
                if (response.RateLimited) { rateLimited = true; break; }
                // Keep bounded results from every planned query, including title-only fallback.
                // Do not let an early broad query consume the entire candidate budget.
                if (index + 1 < uniqueQueries.Count) await Task.Delay(750);
            }

            var candidates = CandidatesByNames(items, track, artist);
            var message = rateLimited
                ? "O catálogo pediu uma pausa por limite de consultas. Confira os resultados já recebidos ou tente novamente mais tarde."
                : candidates.Count == 0
                    ? "Nenhuma versão compatível foi encontrada. Confira o nome ou cole a letra manualmente."
                    : candidates.Count + (candidates.Count == 1 ? " versão encontrada. Confira antes de usar." : " versões encontradas. Escolha a gravação correta.");
            return new LyricsCandidateSearchResult(!rateLimited, candidates, message);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            AppLog.Info("Busca de candidatos LRCLIB falhou: " + ex.Message);
            return new LyricsCandidateSearchResult(false, new List<LyricsPreview>(), "Não foi possível consultar o catálogo agora. Confira a internet ou cole a letra manualmente.");
        }
    }

    /// <summary>
    /// Executa uma única consulta e respeita Retry-After. Se o serviço mantiver o limite depois
    /// de uma tentativa, o painel mostra os resultados parciais em vez de insistir no catálogo.
    /// </summary>
    private static async Task<(List<JsonElement> Items, bool RateLimited)> SearchCandidateCatalogQueryAsync(string query)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://lrclib.net/api/search?" + query);
            using var response = await Http.SendAsync(request);
            if ((int)response.StatusCode == 429)
            {
                var retryDelay = response.Headers.RetryAfter?.Delta;
                if (!retryDelay.HasValue && response.Headers.RetryAfter?.Date is { } retryDate)
                    retryDelay = retryDate - DateTimeOffset.UtcNow;
                if (attempt == 1) return (new List<JsonElement>(), true);
                var delay = retryDelay.GetValueOrDefault(TimeSpan.FromSeconds(2));
                if (delay < TimeSpan.Zero) delay = TimeSpan.FromSeconds(2);
                await Task.Delay(delay + TimeSpan.FromMilliseconds(250));
                continue;
            }
            if (!response.IsSuccessStatusCode)
                return (new List<JsonElement>(), false);

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return (
                json.RootElement.ValueKind == JsonValueKind.Array
                    ? json.RootElement.EnumerateArray().Select(item => item.Clone()).ToList()
                    : new List<JsonElement>(),
                false);
        }

        return (new List<JsonElement>(), true);
    }

    /// <summary>
    /// Transforma resultados do LRCLIB em candidatos explícitos. Não escolhe automaticamente uma versão:
    /// a UI deve mostrar título, intérprete, estado e prévia antes de salvar.
    /// </summary>
    public static List<LyricsPreview> CandidatesByNames(IEnumerable<JsonElement> items, string track, string artist)
    {
        var list = items as IList<JsonElement> ?? items.ToList();
        var typedTrack = Normalize(CleanTitle(track));
        var typedArtist = Normalize(CleanTitle(artist));
        if (typedTrack.Length == 0) return new List<LyricsPreview>();

        var candidates = new List<(int Score, LyricsPreview Preview)>();
        foreach (var item in list)
        {
            string Str(string name) =>
                item.TryGetProperty(name, out var element) && element.ValueKind == JsonValueKind.String
                    ? element.GetString() ?? ""
                    : "";

            var foundTrack = Str("trackName");
            var foundArtist = Str("artistName");
            var normalizedTrack = Normalize(foundTrack);
            var normalizedArtist = Normalize(foundArtist);

            var trackScore = NameScore(typedTrack, normalizedTrack);
            var artistScore = typedArtist.Length == 0 ? 1 : NameScore(typedArtist, normalizedArtist);
            var swappedTrackScore = typedArtist.Length == 0 ? 0 : NameScore(typedArtist, normalizedTrack);
            var swappedArtistScore = NameScore(typedTrack, normalizedArtist);
            var typedForTrack = typedTrack;
            if (swappedTrackScore > trackScore && swappedTrackScore >= 3 && swappedArtistScore >= 1)
            {
                trackScore = swappedTrackScore;
                artistScore = swappedArtistScore;
                typedForTrack = typedArtist;
            }

            // Evita resultados vagos por nomes curtos ou que só compartilham uma palavra.
            if (trackScore < 3 || (typedForTrack.Length < 6 && trackScore < 4 && artistScore < 3))
                continue;

            if (typedArtist.Length > 0 && artistScore < 3) continue;
            var syncedText = Str("syncedLyrics");
            var plainText = Str("plainLyrics");
            var cues = string.IsNullOrWhiteSpace(syncedText) ? new List<LyricCue>() : ParseLrc(syncedText);
            var isSynced = cues.Count >= 2;
            var cleanText = isSynced
                ? string.Join("\n", LrcTextLines(syncedText)).Trim()
                : !string.IsNullOrWhiteSpace(plainText)
                    ? plainText.Replace("\r", "").Trim()
                    : string.Join("\n", LrcTextLines(syncedText)).Trim();

            if (cleanText.Length == 0) continue;

            var preview = new LyricsPreview
            {
                Availability = isSynced ? LyricsAvailability.Synced : LyricsAvailability.PlainOnly,
                FoundTrack = foundTrack,
                FoundArtist = foundArtist,
                ArtistMatches = typedArtist.Length == 0 || artistScore >= 2,
                CueCount = isSynced ? cues.Count : 0,
                Preview = FirstLines(cleanText.Replace("\r", "").Split('\n')),
                PlainText = cleanText,
                Cues = isSynced ? cues : new List<LyricCue>(),
                CatalogResults = list.Count
            };
            candidates.Add((trackScore * 2 + artistScore * 2, preview));
        }

        return candidates
            .OrderByDescending(item => item.Score)
            .ThenByDescending(item => CatalogueLocalePriority(item.Preview.PlainText))
            .ThenByDescending(item => item.Preview.Availability == LyricsAvailability.Synced)
            .ThenBy(item => item.Preview.PlainText, StringComparer.Ordinal)
            .Select(item => item.Preview)
            .GroupBy(item => Normalize(item.FoundTrack) + "|" + Normalize(item.FoundArtist) + "|" + Normalize(item.PlainText), StringComparer.Ordinal)
            .Select(group => group.First())
            .Take(12)
            .ToList();
    }

    // A locale preference only breaks comparable catalogue matches; it is not
    // composition or recording evidence, and never grants projection authority.
    private static int CatalogueLocalePriority(string text)
    {
        int latin=0, other=0;
        foreach (char c in text)
        {
            if (!char.IsLetter(c)) continue;
            if (c <= 0x024f || (c >= 0x1e00 && c <= 0x1eff)) latin++;
            else other++;
        }
        if (other > latin) return -2;
        var score=LyricsCatalogRanking.ScoreBrazilianPortuguese(text);
        return score < 0 ? -1 : score > 0 ? 1 : 0;
    }

    private static double WordOverlap(string a, string b)
    {
        var wa = a.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
        var wb = b.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
        if (wa.Count == 0 || wb.Count == 0) return 0;
        return (double)wa.Intersect(wb).Count() / Math.Min(wa.Count, wb.Count);
    }

    /// <summary>Quanto o nome encontrado combina com o digitado, de 0 a 4 (3 ou mais = é a mesma música).</summary>

    public static bool HasExactSourceIdentityForVideo(LyricsPreview? preview, string? targetVideoId) =>
        preview is not null &&
        !string.IsNullOrWhiteSpace(targetVideoId) &&
        !string.IsNullOrWhiteSpace(preview.SourceVideoId) &&
        string.Equals(preview.SourceVideoId, targetVideoId, StringComparison.Ordinal);

    public static bool IsExactSavedTimelineForVideo(LyricsPreview? preview, string? targetVideoId) =>
        preview is { Availability: LyricsAvailability.Library } &&
        preview.Cues.Count > 0 &&
        HasExactSourceIdentityForVideo(preview, targetVideoId) &&
        preview.Cues.All(CueTimeline.IsAutomaticProjectionEligible);

    /// <summary>Catalog or saved cues without the exact source VideoId are review candidates, never auto-applied.</summary>
    public static bool RequiresSyncReviewForVideo(LyricsPreview? preview, string? targetVideoId) =>
        preview is not null &&
        preview.Cues.Count > 0 &&
        (preview.Availability is LyricsAvailability.Library or LyricsAvailability.Synced) &&
        (!HasExactSourceIdentityForVideo(preview, targetVideoId) ||
         preview.Cues.Any(cue => !CueTimeline.IsAutomaticProjectionEligible(cue)));

    // Copying a candidate to another recording must never launder its
    // provenance into an approved/manual timeline for the target recording.
    internal static List<LyricCue> CopyCuesForSavedTarget(LyricsPreview preview, string targetVideoId)
    {
        // A mixed timeline from the exact same recording retains the trust
        // status of each cue; a cross-recording transfer never retains it.
        var canPreserveTrust =
            (preview.Availability == LyricsAvailability.Library &&
             HasExactSourceIdentityForVideo(preview, targetVideoId)) ||
            IsSafeAutomaticMatch(preview, targetVideoId);
        var cues = preview.Cues.Select(CopyCue).ToList();
        if (!canPreserveTrust)
        {
            foreach (var cue in cues)
            {
                cue.NeedsReview = true;
                cue.IsManual = false;
            }
        }
        return cues;
    }

    public static string BuildSyncReviewMessage(LyricsPreview preview, string? targetVideoId)
    {
        if (HasExactSourceIdentityForVideo(preview, targetVideoId) &&
            preview.Cues.Any(cue => !CueTimeline.IsAutomaticProjectionEligible(cue)))
            return "⚠ NEEDS REVIEW: esta gravação tem tempos provisórios. As frases pendentes não serão projetadas automaticamente; as válidas permanecem.";
        var sourceLabel = string.Join(" — ", new[] { preview.FoundTrack, preview.FoundArtist }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
        if (sourceLabel.Length == 0) sourceLabel = preview.VideoTitle ?? "";
        if (sourceLabel.Length == 0) sourceLabel = "gravação candidata";
        var sourceIdentity = string.IsNullOrWhiteSpace(preview.SourceVideoId)
            ? "a origem não informa um VideoId"
            : "o VideoId de origem é " + preview.SourceVideoId;
        var targetIdentity = string.IsNullOrWhiteSpace(targetVideoId)
            ? "o destino ainda não tem VideoId confirmado"
            : "o destino é " + targetVideoId;
        return "⚠ NEEDS REVIEW: a sincronização de " + sourceLabel + " não comprova a mesma gravação: " +
            sourceIdentity + " e " + targetIdentity +
            ". Nenhum cue será aplicado automaticamente. Compare a versão e confirme manualmente se os tempos correspondem.";
    }

    public static bool IsSafeAutomaticMatch(LyricsPreview preview, string? targetVideoId) =>
        !RecordingLyricsHoldStore.Shared.IsHeld(targetVideoId) &&
        !RecordingLyricsHoldStore.Shared.IsHeld(preview.SourceVideoId) &&
        preview.Availability == LyricsAvailability.Synced &&
        HasExactSourceIdentityForVideo(preview, targetVideoId) &&
        preview.ArtistMatches &&
        !IsMedleyCatalogCandidate(preview) &&
        (string.IsNullOrWhiteSpace(preview.GuessTrack) || NameMatch(preview.GuessTrack, preview.FoundTrack) == 4) &&
        double.IsFinite(preview.MatchScore) && preview.MatchScore >= 6.0 &&
        preview.CandidateCount > 0 &&
        (preview.CandidateCount == 1 ||
         (double.IsFinite(preview.MatchMargin) && preview.MatchMargin >= 1.0)) &&
        preview.Cues.Count >= 2 &&
        preview.Cues.All(cue => !cue.NeedsReview || cue.IsManual) &&
        preview.PlainText.Trim().Length >= 10;

    // Single-track catalog results cannot attest to every component of a medley.
    private static bool IsMedleyCatalogCandidate(LyricsPreview preview) =>
        Regex.IsMatch(preview.VideoTitle + " " + preview.GuessTrack + " " + preview.FoundTrack,
            @"\b(medley|pot[ -]?pourri|mash[ -]?up)\b|\s/\s", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static int NameMatch(string typed, string found) => NameScore(Normalize(CleanTitle(typed)), Normalize(found));

    /// <summary>0 a 4: quanto o nome encontrado combina com o digitado (4 = igual, 3 = um contém o outro, 1 = palavras em comum).</summary>
    private static int NameScore(string typed, string found)
    {
        if (typed.Length == 0 || found.Length == 0) return 0;
        if (typed == found) return 4;
        if (ContainsPhrase(found, typed) || ContainsPhrase(typed, found)) return 3;
        return WordOverlap(typed, found) >= 0.6 ? 1 : 0;
    }

    /// <summary>Escolhe a letra pelos nomes digitados: aceita a música com sufixos ("Reconstrução - Ao Vivo"), o intérprete
    /// parecido e até os dois campos trocados. Prefere letra sincronizada.</summary>
    public static LyricsPreview PickByNames(IEnumerable<JsonElement> items, string track, string artist)
    {
        var list = items as IList<JsonElement> ?? items.ToList();
        var typedTrack = Normalize(track);
        var typedArtist = Normalize(artist);
        var candidates = new List<(int Score, bool Synced, bool ArtistOk, string Track, string Artist, string Text, List<LyricCue> Cues)>();
        foreach (var item in list)
        {
            string Str(string name) => item.TryGetProperty(name, out var element) && element.ValueKind == JsonValueKind.String ? element.GetString() ?? "" : "";
            var foundTrack = Str("trackName");
            var foundArtist = Str("artistName");
            var normalizedTrack = Normalize(foundTrack);
            var normalizedArtist = Normalize(foundArtist);

            // Normal (música = campo da música) e trocado (o usuário pôs o intérprete no campo da música).
            var trackScore = NameScore(typedTrack, normalizedTrack);
            var artistScore = typedArtist.Length == 0 ? 1 : NameScore(typedArtist, normalizedArtist);
            var swappedTrackScore = typedArtist.Length == 0 ? 0 : NameScore(typedArtist, normalizedTrack);
            var swappedArtistScore = NameScore(typedTrack, normalizedArtist);
            var typedForTrack = typedTrack;
            if (swappedTrackScore > trackScore && swappedTrackScore >= 3 && swappedArtistScore >= 1)
            {
                trackScore = swappedTrackScore;
                artistScore = swappedArtistScore;
                typedForTrack = typedArtist;
            }
            // Nome curto ("Deus", "Santo") só vale se for igual ou se o intérprete combinar bem.
            if (trackScore < 3 || (typedForTrack.Length < 6 && trackScore < 4 && artistScore < 3)) continue;

            if (typedArtist.Length > 0 && artistScore < 3) continue;
            var syncedText = Str("syncedLyrics");
            var plain = Str("plainLyrics");
            var cues = string.IsNullOrWhiteSpace(syncedText) ? new List<LyricCue>() : ParseLrc(syncedText);
            var isSynced = cues.Count >= 2;
            var text = isSynced ? syncedText : (!string.IsNullOrWhiteSpace(plain) ? plain : "");
            if (string.IsNullOrWhiteSpace(text)) continue;
            candidates.Add((trackScore * 2 + artistScore * 2, isSynced, artistScore >= 2 || typedArtist.Length == 0, foundTrack, foundArtist, text, cues));
        }

        if (candidates.Count == 0)
            return new LyricsPreview { Availability = LyricsAvailability.NotFound, CatalogResults = list.Count };
        var pick = candidates.OrderByDescending(candidate => candidate.Score)
            .ThenByDescending(candidate => CatalogueLocalePriority(candidate.Synced ? string.Join("\n", LrcTextLines(candidate.Text)) : candidate.Text))
            .ThenByDescending(candidate => candidate.Synced).ThenBy(candidate => candidate.Text, StringComparer.Ordinal).First();
        var lines = pick.Synced ? LrcTextLines(pick.Text) : pick.Text.Replace("\r", "").Split('\n');
        return new LyricsPreview
        {
            Availability = pick.Synced ? LyricsAvailability.Synced : LyricsAvailability.PlainOnly,
            FoundTrack = pick.Track,
            FoundArtist = pick.Artist,
            ArtistMatches = pick.ArtistOk,
            Preview = FirstLines(lines),
            Cues = pick.Synced ? pick.Cues : new List<LyricCue>(),
            PlainText = string.Join("\n", lines).Trim(),
            CatalogResults = list.Count
        };
    }

    /// <summary>Para "A - B" sem pistas: o catálogo confirma se A é a música (true) ou se B é a música (false). null = não deu para decidir.</summary>
    public static async Task<bool?> ResolveOrderAsync(string partA, string partB)
    {
        try { return DecideOrder(await SearchCatalogAsync(new[] { partA + " " + partB }), partA, partB); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException) { return null; }
    }

    public static bool? DecideOrder(IEnumerable<JsonElement> items, string partA, string partB)
    {
        var a = Normalize(partA);
        var b = Normalize(partB);
        var aTrack = 0;
        var bTrack = 0;
        foreach (var item in items)
        {
            string Str(string name) => item.TryGetProperty(name, out var element) && element.ValueKind == JsonValueKind.String ? element.GetString() ?? "" : "";
            var track = Normalize(Str("trackName"));
            var artist = Normalize(Str("artistName"));
            bool Near(string x, string y) => x.Length >= 3 && y.Length >= 3 && (x == y || ContainsPhrase(x, y) || ContainsPhrase(y, x));
            if (track == a && Near(artist, b)) aTrack++;
            if (track == b && Near(artist, a)) bTrack++;
        }
        if (aTrack > 0 && bTrack == 0) return true;
        if (bTrack > 0 && aTrack == 0) return false;
        return null;
    }

    /// <summary>Converte uma letra .lrc ("[01:23.45] texto") em frases com tempo.</summary>
    public static List<LyricCue> ParseLrc(string? lrc)
    {
        var cues = new List<LyricCue>();
        foreach (var raw in (lrc ?? "").Replace("\r", "").Split('\n'))
        {
            var tags = Regex.Matches(raw, @"\[(\d{1,3}):(\d{1,2}(?:[.,]\d{1,3})?)\]");
            if (tags.Count == 0) continue;
            var text = Regex.Replace(raw, @"^(\s*\[\d[^\]]*\])+\s*", "").Trim();
            if (text.Length == 0) continue;
            foreach (Match tag in tags)
            {
                var seconds = int.Parse(tag.Groups[1].Value, CultureInfo.InvariantCulture) * 60 +
                              double.Parse(tag.Groups[2].Value.Replace(',', '.'), CultureInfo.InvariantCulture);
                cues.Add(new LyricCue { Seconds = seconds, Text = text });
            }
        }
        return cues.OrderBy(cue => cue.Seconds).ToList();
    }

    private static bool HasLyrics(LibraryVideo video) => !RecordingLyricsHoldStore.Shared.IsRecordBlocked(video) &&
        (video.Cues.Count > 0 || !string.IsNullOrWhiteSpace(video.FullLyrics));

    /// <summary>
    /// Finds one saved library entry whose track name occurs as a complete phrase in the
    /// YouTube title. When multiple entries share that track name, the channel/title must
    /// identify exactly one artist; otherwise no automatic match is made.
    /// </summary>
    public static LibraryVideo? FindEquivalentSavedVideo(
        string? videoTitle, string? videoChannel, IEnumerable<LibraryVideo> savedVideos)
    {
        var title = Normalize(CleanTitle(videoTitle));
        if (title.Length < 5) return null;

        var candidates = savedVideos
            .Where(video => !video.IsOffline && video.Cues.Count > 0 &&
                !RecordingLyricsHoldStore.Shared.IsRecordBlocked(video) &&
                Normalize(video.TrackName).Length >= 5 &&
                ContainsPhrase(title, Normalize(video.TrackName)))
            .GroupBy(video => video.VideoId, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToList();

        if (candidates.Count == 1) return candidates[0];
        if (candidates.Count == 0) return null;

        var channel = Normalize(TrackTitleParser.CleanChannel(videoChannel));
        var artistMatches = candidates.Where(video =>
        {
            var artist = Normalize(video.Artist);
            return artist.Length >= 3 &&
                (ContainsPhrase(title, artist) ||
                 (channel.Length >= 3 && (ContainsPhrase(channel, artist) || ContainsPhrase(artist, channel))));
        }).ToList();

        return artistMatches.Count == 1 ? artistMatches[0] : null;
    }

    public static LyricsPreview FromSavedVideo(LibraryVideo video, string? videoTitle = null) =>
        FromLibrary(video, string.IsNullOrWhiteSpace(videoTitle) ? video.Title : videoTitle);

    private static LyricsPreview FromLibrary(LibraryVideo video, string videoTitle)
    {
        if (RecordingLyricsHoldStore.Shared.IsRecordBlocked(video)) return Suspended(video.VideoId);
        var lines = video.Cues.Count > 0
            ? video.Cues.OrderBy(cue => cue.Seconds).Select(cue => cue.Text)
            : (video.FullLyrics ?? "").Replace("\r", "").Split('\n');
        return new LyricsPreview
        {
            Availability = LyricsAvailability.Library,
            VideoTitle = videoTitle,
            SourceVideoId = video.VideoId,
            FoundTrack = video.TrackName,
            FoundArtist = video.Artist,
            CueCount = video.Cues.Count,
            Preview = FirstLines(lines),
            PlainText = video.FullLyrics ?? "",
            Cues = video.Cues.Select(CopyCue).ToList()
        };
    }
    // Preserve the trust and occurrence metadata at all preparation boundaries.
    internal static LyricCue CopyCue(LyricCue cue) => new()
    {
        Seconds = cue.Seconds,
        Text = cue.Text,
        SectionId = cue.SectionId,
        OccurrenceIndex = cue.OccurrenceIndex,
        SourceLineIndex = cue.SourceLineIndex,
        Confidence = cue.Confidence,
        NeedsReview = cue.NeedsReview,
        IsManual = cue.IsManual
    };

    public static string FirstLines(IEnumerable<string> lines, int count = 5) =>
        string.Join("\n", lines.Select(line => line.Trim()).Where(line => line.Length > 0).Take(count));

    /// <summary>Tira os tempos "[01:23.45]" de uma letra .lrc e devolve só o texto das linhas.</summary>
    public static IEnumerable<string> LrcTextLines(string lrc) =>
        (lrc ?? "").Replace("\r", "").Split('\n')
            .Select(line => Regex.Replace(line, @"^(\s*\[[^\]]*\])+\s*", ""))
            .Where(line => line.Trim().Length > 0);

    /// <summary>Remove marcas comuns de título de vídeo ("Clipe Oficial", "(Ao Vivo)", "Playback", "Legendado", "[HD]", emojis...).</summary>
    public static string CleanTitle(string? title)
    {
        var text = Regex.Replace(title ?? "", @"[\(\[\{][^\)\]\}]*[\)\]\}]", " ");
        text = Regex.Replace(text, @"[\u2600-\u27BF\u266A\u266B]|[\uD83C-\uDBFF][\uDC00-\uDFFF]", " ");
        // "feat. Fulano" / "ft. Fulano" até o próximo separador.
        text = Regex.Replace(text, @"\s+(?:feat|ft|featuring)\.?\s+[^-–—|]+", " ", RegexOptions.IgnoreCase);
        text = Regex.Replace(text,
            @"\b(?:(?:clipe|v[ií]deo|[aá]udio|videoclipe)\s+oficial|official\s+(?:music\s+|lyric\s+)?(?:video|audio)|lyrics?\s+video|lyrics?|com\s+legendas?|com\s+letras?|legendad[oa]s?|legendas?|letras?|play\s?back|ao\s+vivo|live|karaok[eê]|instrumental|(?:(?:meio|um|uns|1|dois|2|tr[eê]s|3|quatro|4)\s+)?(?:tom|tons)\s+(?:abaixo|acima|alto|alta|baixo|baixa)|(?:tom|tons)\s+(?:(?:um|uma|meio|meia|1|2|3|4)\s+)?(?:abaixo|acima|alto|alta|baixo|baixa)|(?:tom|tons)\s*[+-]\s*\d+|tom\s*(?:de|em|:)\s*[A-G][#b]?m?|(?:full\s+)?hd|hq|4k|1080p|720p|oficial|official|visualizer)\b",
            " ", RegexOptions.IgnoreCase);
        return Regex.Replace(text, @"\s+", " ").Trim(' ', '-', '–', '—', '|', ':', '/', '"', '“', '”', '*');
    }

    /// <summary>Consultas ao catálogo: título limpo inteiro e, se houver "A - B", cada parte (a ordem artista/música varia).</summary>
    public static List<string> BuildQueries(string? title, string? author = null)
    {
        if (TrackTitleParser.TryParseHymn(title) is {} hymn)
            return new List<string> { hymn.Title, $"Harpa Cristã {hymn.Number} {hymn.Title}", $"Harpa {hymn.Number}" };
        var cleaned = CleanTitle(title);
        var queries = new List<string>();
        if (cleaned.Length > 0) queries.Add(cleaned);
        var parts = Regex.Split(cleaned, @"\s+[-–—|]\s+").Select(part => part.Trim()).Where(part => part.Length > 0).ToList();
        if (parts.Count >= 2) queries.AddRange(parts.Take(2));
        else if (!string.IsNullOrWhiteSpace(author))
        {
            var parsed = TrackTitleParser.Parse(title, author);
            if (parsed.Confident && !string.IsNullOrWhiteSpace(parsed.Track) &&
                Normalize(parsed.Track) != Normalize(cleaned))
                queries.Add(parsed.Track);
        }
        return queries.Distinct(StringComparer.OrdinalIgnoreCase).Take(3).ToList();
    }

    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var chars = value.Normalize(NormalizationForm.FormD)
            .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark).ToArray();
        return Regex.Replace(new string(chars).ToLowerInvariant(), @"[^a-z0-9]+", " ").Trim();
    }

    public static bool ContainsPhrase(string text, string phrase) =>
        text.Length > 0 && phrase.Length > 0 && (" " + text + " ").Contains(" " + phrase + " ", StringComparison.Ordinal);

    /// <summary>Escolhe, entre os resultados do catálogo (lrclib), a letra que combina com o título do vídeo.</summary>
    public static LyricsPreview Pick(IEnumerable<JsonElement> items, string title, string author)
    {
        var cleanedTitle = CleanTitle(title);
        var normalizedTitle = Normalize(cleanedTitle);
        var normalizedAuthor = Normalize(TrackTitleParser.CleanChannel(author));
        var titleParts = Regex.Split(cleanedTitle, @"\s+[-–—|]\s+").Select(Normalize).Where(part => part.Length > 0).ToList();

        var parsedIdentity = TrackTitleParser.Parse(title, author);
        var catalogue = items.Where(item => item.ValueKind == JsonValueKind.Object).ToList();
        if (!parsedIdentity.Confident && parsedIdentity.PartA.Length > 0 && parsedIdentity.PartB.Length > 0)
        {
            var order = DecideOrder(catalogue, parsedIdentity.PartA, parsedIdentity.PartB);
            if (order == true) parsedIdentity = new ParsedTrack(parsedIdentity.PartA, parsedIdentity.PartB, true);
            else if (order == false) parsedIdentity = parsedIdentity with { Confident = true };
        }
        var parsedTrack = parsedIdentity.Confident ? Normalize(parsedIdentity.Track) : "";
        var parsedArtist = parsedIdentity.Confident ? Normalize(parsedIdentity.Artist) : "";
        var best = new List<(double Score, bool Synced, bool ArtistOk, string Track, string Artist, string Text, List<LyricCue> Cues)>();
        foreach (var item in catalogue)
        {
            string Str(string name) => item.TryGetProperty(name, out var element) && element.ValueKind == JsonValueKind.String ? element.GetString() ?? "" : "";
            var foundTrack = Str("trackName");
            var foundArtist = Str("artistName");
            // Match the same trailing publication-year metadata that CleanTitle removes
            // from video titles. Retain the original catalogue title and all other qualifiers.
            var normalizedTrack = Normalize(Regex.Replace(foundTrack, @"\s+\((?:19|20)\d{2}\)\s*$", ""));
            var exact = titleParts.Contains(normalizedTrack) || normalizedTitle == normalizedTrack ||
                (parsedTrack.Length > 0 && parsedTrack == normalizedTrack);
            // Nome curto demais ("Deus") aparece em qualquer título: só vale se for a parte inteira do título.
            if (normalizedTrack.Length < 3 || !ContainsPhrase(normalizedTitle, normalizedTrack) || (normalizedTrack.Length < 6 && !exact)) continue;

            var normalizedArtist = Normalize(foundArtist);
            var artistOk = normalizedArtist.Length >= 3 &&
                           (ContainsPhrase(normalizedTitle, normalizedArtist) || ContainsPhrase(normalizedAuthor, normalizedArtist) ||
                            ContainsPhrase(normalizedArtist, normalizedAuthor) && normalizedAuthor.Length >= 3);
            // An exact composition title from a cover/uploader channel is a text candidate,
            // not proof of the performer or the recording. Never transfer its timeline.
            if (parsedTrack.Length > 0 && normalizedTrack != parsedTrack) continue;
            if (!exact) continue;
            if (parsedArtist.Length > 0) artistOk = normalizedArtist == parsedArtist;
            // A hymn book marker is not evidence of the recording's performer.
            if (TrackTitleParser.TryParseHymn(title) is not null) artistOk = false;
            var syncedText = Str("syncedLyrics");
            var plain = Str("plainLyrics");
            var cues = string.IsNullOrWhiteSpace(syncedText) ? new List<LyricCue>() : ParseLrc(syncedText);
            var isSynced = cues.Count >= 2;
            // A partial LRC may still contain useful text. Never infer timing from one cue.
            var text = isSynced ? syncedText : (!string.IsNullOrWhiteSpace(plain) ? plain :
                cues.Count == 1 ? cues[0].Text : "");
            if (string.IsNullOrWhiteSpace(text)) continue;
            var score = (exact ? 8 : 0) + (artistOk ? 3 : 0) + Math.Min(normalizedTrack.Length, 40) / 100d;
            best.Add((score, isSynced, artistOk, foundTrack, foundArtist, text, cues));
        }

        if (best.Count == 0) return new LyricsPreview { Availability = LyricsAvailability.NotFound, VideoTitle = title };
        // Identity comes before timing. A timed homonym or substring must not
        // displace a better composition/artist match that has only plain text.
        var ranked = best.OrderByDescending(candidate => candidate.Score)
            .ThenByDescending(candidate => CatalogueLocalePriority(candidate.Synced ? string.Join("\n", LrcTextLines(candidate.Text)) : candidate.Text))
            .ThenByDescending(candidate => candidate.Synced).ThenBy(candidate => candidate.Text, StringComparer.Ordinal).ToList();
        var pick = ranked[0];
        var lines = pick.Synced ? LrcTextLines(pick.Text) : pick.Text.Replace("\r", "").Split('\n');
        // Compare actual Unicode text, not the ASCII metadata normalizer.
        // Distinct non-Latin lyrics must never collapse into one candidate.
        static string TextKey(IEnumerable<string> parts) =>
            Regex.Replace(string.Join(" ", parts).Normalize(NormalizationForm.FormKC).ToLowerInvariant(), @"\s+", " ").Trim();
        var differentText = ranked.Skip(1).FirstOrDefault(candidate =>
            TextKey(candidate.Synced ? LrcTextLines(candidate.Text) : candidate.Text.Split('\n')) != TextKey(lines));
        bool ambiguous = differentText.Text is not null && pick.Score - differentText.Score < 1.0;
        if (ambiguous)
            return new LyricsPreview { Availability = LyricsAvailability.NotFound, VideoTitle = title, CatalogResults = best.Count };
        bool safeCandidateTiming = pick.Synced && pick.ArtistOk;
        return new LyricsPreview
        {
            Availability = safeCandidateTiming ? LyricsAvailability.Synced : LyricsAvailability.PlainOnly,
            VideoTitle = title,
            FoundTrack = pick.Track,
            FoundArtist = pick.Artist,
            ArtistMatches = pick.ArtistOk,
            Preview = FirstLines(lines),
            Cues = safeCandidateTiming ? pick.Cues : new List<LyricCue>(),
            CueCount = safeCandidateTiming ? pick.Cues.Count : 0,
            CatalogResults = best.Count,
            MatchScore = pick.Score,
            CandidateCount = ranked.Count,
            MatchMargin = differentText.Text is null ? pick.Score : pick.Score - differentText.Score,
            PlainText = string.Join("\n", pick.Synced ? LrcTextLines(pick.Text) : pick.Text.Replace("\r", "").Split('\n')).Trim()
        };
    }
}
