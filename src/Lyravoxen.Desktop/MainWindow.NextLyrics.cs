using System.Text.Json;
using System.Windows;
using Lyravoxen.Models;
using Lyravoxen.Services;

using System.IO;
namespace Lyravoxen;

// 🔎 Prévia de letra: confere, ainda na espera, se a próxima música (e cada pedido) já tem letra,
// para o operador antecipar o cadastro/sincronização antes de a música entrar.
public partial class MainWindow
{
    private LyricsPreview? _nextLyrics;
    /// <summary>Vídeo a que _nextLyrics se refere (evita usar a letra de outra música).</summary>
    private string? _nextLyricsVideoId;
    private int _namesRev;
    /// <summary>Nome/autor digitados no celular para a verificação atual.</summary>
    private (string VideoId, string Track, string Artist)? _nextTyped;
    /// <summary>Nome da próxima música quando vem de um pedido ou da biblioteca (para mostrar no celular).</summary>
    private (string VideoId, string Label)? _nextHint;
    private int _nextLyricsToken;
    private string? _nextLyricsLookupVideoId;
    private Task<LyricsPreview?>? _nextLyricsLookupTask;
    private readonly HashSet<string> _lyricsQueued = new();
    private readonly SemaphoreSlim _lyricsGate = new(1, 1);
    private readonly Dictionary<string, (string Key, DateTime At, LyricsPreview? Text)> _requestTextFallbacks
        = new(StringComparer.Ordinal);

    private (string Track, string Artist, string Key)? RequestTextHint(string videoId)
    {
        var known = KnownArtists().ToArray();
        var hints = _requests.Where(r => YouTubeLink.TryGetVideoId(r.Url) == videoId).Select(r =>
        {
            var p = TrackTitleParser.Parse(r.Name, r.Artist, known);
            return p.Confident && LyricsPreviewService.Normalize(p.Track).Length >= 3 &&
                LyricsPreviewService.Normalize(p.Artist).Length >= 3
                ? (Track: p.Track, Artist: p.Artist, Key: LyricsPreviewService.Normalize(p.Track) + "|" + LyricsPreviewService.Normalize(p.Artist))
                : (Track: "", Artist: "", Key: "");
        }).Where(p => p.Key.Length > 0).GroupBy(p => p.Key, StringComparer.Ordinal)
            .Select(g => g.First()).Take(2).ToArray();
        return hints.Length == 1 ? hints[0] : null;
    }

    private bool ShouldTryRequestTextFallback(string videoId, LyricsPreview primary)
    {
        if (_aiPreparationMode == AiPreparationMode.Offline ||
            primary.Availability is not (LyricsAvailability.Error or LyricsAvailability.NotFound) ||
            RequestTextHint(videoId) is not { } hint) return false;
        return !_requestTextFallbacks.TryGetValue(videoId, out var previous) ||
            previous.Key != hint.Key || DateTime.UtcNow - previous.At >= TimeSpan.FromMinutes(2);
    }

    private async Task TryPrepareRequestTextFallbackAsync(string videoId, LyricsPreview primary)
    {
        if (!ShouldTryRequestTextFallback(videoId, primary) || RequestTextHint(videoId) is not { } hint) return;
        var mode = _aiPreparationMode;
        _requestTextFallbacks[videoId] = (hint.Key, DateTime.UtcNow, null);
        var text = await LyricsPreviewService.PrepareRequestTextFallbackAsync(videoId, hint.Track, hint.Artist, mode, primary);
        // The dispatcher resumes here. A removed/replaced request or changed
        // identity/mode cannot receive stale results.
        if (RequestTextHint(videoId)?.Key != hint.Key || _aiPreparationMode != mode ||
            RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return;
        _requestTextFallbacks[videoId] = (hint.Key, DateTime.UtcNow, text);
    }

    // Retain only the unambiguous text lookup identity when a request moves
    // into Próxima Música. This is session-local; never carries timing authority.
    private readonly Dictionary<string, (string Track, string Artist, string Key, DateTime At)> _nextRequestTextHints = new(StringComparer.Ordinal);

    private void RememberNextRequestTextHint(string videoId)
    {
        if (RequestTextHint(videoId) is not { } hint) return;
        if (_nextRequestTextHints.TryGetValue(videoId, out var previous) &&
            previous.Key != hint.Key)
        {
            // A conflicting identity cannot be used as a fallback in this session.
            _nextRequestTextHints[videoId] = ("", "", "", DateTime.UtcNow);
            return;
        }
        if (_nextRequestTextHints.Count >= 64 && !_nextRequestTextHints.ContainsKey(videoId))
            _nextRequestTextHints.Remove(_nextRequestTextHints.OrderBy(x => x.Value.At).First().Key);
        _nextRequestTextHints[videoId] = (hint.Track, hint.Artist, hint.Key, DateTime.UtcNow);
    }

    private async Task<LyricsPreview> SupplementNextRequestTextAsync(string videoId, int token, LyricsPreview primary)
    {
        if (_aiPreparationMode == AiPreparationMode.Offline ||
            primary.Availability is not (LyricsAvailability.Error or LyricsAvailability.NotFound) ||
            _nextTyped is not null || RecordingLyricsHoldStore.Shared.IsHeld(videoId) ||
            !_nextRequestTextHints.TryGetValue(videoId, out var hint) || hint.Key.Length == 0 ||
            DateTime.UtcNow - hint.At > TimeSpan.FromHours(2)) return primary;
        var mode = _aiPreparationMode;
        LyricsPreview? text;
        if (_requestTextFallbacks.TryGetValue(videoId, out var cached) &&
            cached.Key == hint.Key && DateTime.UtcNow - cached.At < TimeSpan.FromMinutes(2) &&
            cached.Text is not null)
            text = cached.Text;
        else
            text = await LyricsPreviewService.PrepareRequestTextFallbackAsync(videoId, hint.Track, hint.Artist, mode, primary);
        if (token != _nextLyricsToken || YouTubeLink.TryGetVideoId(_nextVideoUrl) != videoId ||
            _aiPreparationMode != mode || _nextTyped is not null ||
            RecordingLyricsHoldStore.Shared.IsHeld(videoId) ||
            !_nextRequestTextHints.TryGetValue(videoId, out var current) || current.Key != hint.Key)
            return primary;
        return text is { Availability: LyricsAvailability.PlainOnly, CueCount: 0, SourceVideoId.Length: 0 } &&
            text.Cues.Count == 0 && !LyricsPreviewService.IsSafeAutomaticMatch(text, videoId) ? text : primary;
    }

    private void InitializeNextLyrics() => Loaded += (_, _) =>
    {
        RefreshNextLyricsPreview();
        PrecheckRequestLyrics();
    };

    private void VerifyNextLyrics_Click(object sender, RoutedEventArgs e) => RefreshNextLyricsPreview(force: true);

    private void ConfirmNextLyrics_Click(object sender, RoutedEventArgs e)
    {
        var message = ConfirmNextLyrics();
        StatusText.Text = message;
        if (message.StartsWith("✅", StringComparison.Ordinal) || message.StartsWith("Letra salva", StringComparison.Ordinal))
        {
            NextLyricsText.Text = "";
            NextLyricsText.Visibility = Visibility.Collapsed;
        }
    }

    /// <summary>Letra do catálogo ainda não salva, que o operador pode confirmar.</summary>
    private static bool IsLyricsCandidate(LyricsPreview preview) =>
        preview.Availability is LyricsAvailability.Synced or LyricsAvailability.PlainOnly;

    /// <summary>Atualiza a prévia da próxima. A tarefa é guardada para que Tocar próxima
    /// aguarde a verificação já iniciada, sem duplicar consultas nem perguntar ao operador.</summary>
    private void RefreshNextLyricsPreview(bool force = false)
    {
        var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        var token = ++_nextLyricsToken;
        _nextLyrics = null;
        _nextLyricsVideoId = null;
        _nextLyricsLookupVideoId = videoId;
        if (videoId is null)
        {
            _nextLyricsLookupTask = null;
            NextLyricsText.Text = "";
            return;
        }

        NextLyricsText.Visibility = Visibility.Visible;
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId))
        {
            _nextLyrics = LyricsPreviewService.Suspended(videoId);
            _nextLyricsVideoId = videoId;
            _nextLyricsLookupTask = null;
            NextLyricsText.Text = RecordingLyricsHoldStore.ReviewMessage;
            return;
        }
        NextLyricsText.Text = "🔎 Verificando se esta música já tem letra…";
        _nextLyricsLookupTask = RefreshNextLyricsPreviewAsync(videoId, token, force);
    }

    private async Task<LyricsPreview?> RefreshNextLyricsPreviewAsync(string videoId, int token, bool force)
    {
        try
        {
            var typed = _nextTyped is { } selected && selected.VideoId == videoId ? selected : ((string VideoId, string Track, string Artist)?)null;
            var preview = typed is { Track.Length: > 0 }
                ? await LyricsPreviewService.SearchByNamesAsync(typed.Value.Track, typed.Value.Artist, _library, _aiPreparationMode)
                : await PrepareAiLyricsAsync(videoId, AiPreparationPriority.NextTrack, force);
            preview = await SupplementNextRequestTextAsync(videoId, token, preview);
            if (token != _nextLyricsToken ||
                !string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), videoId, StringComparison.Ordinal)) return null;
            if (RecordingLyricsHoldStore.Shared.IsHeld(videoId))
                preview = LyricsPreviewService.Suspended(videoId);
            _nextLyrics = preview;
            _nextLyricsVideoId = videoId;
            QueueGeminiPreparation(videoId, preview, AiPreparationPriority.NextTrack);
            if (_nextTyped is null && LyricsPreviewService.IsSafeAutomaticMatch(preview, videoId))
            {
                var automaticallySaved = SaveAutomaticLyricsPreview(videoId, _nextVideoUrl ?? "", preview);
                if (automaticallySaved is not null)
                {
                    _nextLyrics = LyricsPreviewService.FromSavedVideo(automaticallySaved);
                    NextLyricsText.Text = "🤖 Letra sincronizada selecionada e salva automaticamente.\n" +
                        automaticallySaved.TrackName + " — " + automaticallySaved.Artist +
                        "\n" + automaticallySaved.Cues.Count + " frases sincronizadas.";
                    PublishAiPreparationMessage("Próxima música: correspondência segura salva automaticamente na biblioteca.");
                    AppLog.Info("[IA preparação] Próxima música salva automaticamente: " + videoId);
                    return _nextLyrics;
                }
            }
            var automaticCatalogSync = LyricsPreviewService.IsSafeAutomaticMatch(preview, videoId);
            var identityReview = LyricsPreviewService.RequiresSyncReviewForVideo(preview, videoId)
                ? "\n\n" + LyricsPreviewService.BuildSyncReviewMessage(preview, videoId)
                : "";
            NextLyricsText.Text = preview.Headline + SavedProfileNote(preview) + identityReview +
                (string.IsNullOrWhiteSpace(preview.VideoTitle) ? "" : "\nVídeo: " + preview.VideoTitle) +
                (preview.Preview.Length > 0 ? "\n\nPrévia da letra:\n" + preview.Preview : "") +
                (automaticCatalogSync
                    ? "\n\nSincronização com identidade exata: será carregada automaticamente ao tocar."
                    : IsLyricsCandidate(preview) && identityReview.Length == 0
                        ? "\n\nConfira a versão e clique em Confirmar letra para salvar."
                        : "");
            return preview;
        }
        catch (Exception ex)
        {
            AppLog.Error("Prévia da letra da próxima música falhou", ex);
            if (token == _nextLyricsToken)
                NextLyricsText.Text = "⚠ Não foi possível verificar a letra agora.";
            return null;
        }
    }

    /// <summary>Obtém a verificação da faixa preparada. Só resultados da biblioteca com tempos salvos
    /// poderão alimentar a reprodução automaticamente; sugestões externas continuam exigindo conferência.</summary>
    private async Task<LyricsPreview?> GetPreparedLyricsPreviewForPlaybackAsync(string videoId)
    {
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return LyricsPreviewService.Suspended(videoId);
        if (_nextLyricsVideoId == videoId && _nextLyrics is not null) return _nextLyrics;
        var token = _nextLyricsToken;
        if (_nextLyricsLookupVideoId == videoId && _nextLyricsLookupTask is not null)
        {
            var pending = await _nextLyricsLookupTask;
            if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return LyricsPreviewService.Suspended(videoId);
            if (token != _nextLyricsToken)
                return _nextLyricsVideoId == videoId ? _nextLyrics : null;
            if (pending is not null) return pending;
        }
        if (LyricsPreviewService.Cached(videoId) is { } cached) return cached;
        var typed = _nextTyped is { } selected && selected.VideoId == videoId ? selected : ((string VideoId, string Track, string Artist)?)null;
        var preview = typed is { Track.Length: > 0 }
            ? await LyricsPreviewService.SearchByNamesAsync(typed.Value.Track, typed.Value.Artist, _library, _aiPreparationMode)
            : await PrepareAiLyricsAsync(videoId, AiPreparationPriority.NextTrack);
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return LyricsPreviewService.Suspended(videoId);
        if (token != _nextLyricsToken)
            return _nextLyricsVideoId == videoId ? _nextLyrics : null;
        if (YouTubeLink.TryGetVideoId(_nextVideoUrl) == videoId)
        {
            _nextLyrics = preview;
            _nextLyricsVideoId = videoId;
        }
        return preview;
    }

    private string RequestLyricsLine(SongRequest request, bool queueIfMissing = true)
    {
        var videoId = YouTubeLink.TryGetVideoId(request.Url);
        if (videoId is null) return "Letra: não dá para verificar (o link não é de um vídeo do YouTube).";
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return RecordingLyricsHoldStore.ReviewMessage;

        var archived = _permanentLyrics?.Find(videoId, request.Url);
        var librarySaved = LyricsPreviewService.LibraryMatch(videoId, _library);

        if (librarySaved is { CueCount: > 0 })
            return librarySaved.Headline + (librarySaved.Preview.Length > 0 ? "\n" + librarySaved.Preview.Replace("\n", " / ") : "");
        if (archived is { Cues.Count: > 0 })
        {
            var preview = LyricsPreviewService.FromSavedVideo(archived);
            return preview.Headline + " · arquivo permanente" +
                (preview.Preview.Length > 0 ? "\n" + preview.Preview.Replace("\n", " / ") : "");
        }
        if (librarySaved is not null)
            return librarySaved.Headline + (librarySaved.Preview.Length > 0 ? "\n" + librarySaved.Preview.Replace("\n", " / ") : "");
        if (archived is not null && !string.IsNullOrWhiteSpace(archived.FullLyrics))
        {
            var preview = LyricsPreviewService.FromSavedVideo(archived);
            return preview.Headline + " · arquivo permanente" +
                (preview.Preview.Length > 0 ? "\n" + preview.Preview.Replace("\n", " / ") : "");
        }
        if (librarySaved is not null)
            return librarySaved.Headline + (librarySaved.Preview.Length > 0 ? "\n" + librarySaved.Preview.Replace("\n", " / ") : "");

        var cached = LyricsPreviewService.Cached(videoId);
        if (cached is null)
        {
            if (queueIfMissing) QueueLyricsCheck(videoId);
            return "🔎 Verificando se tem letra…";
        }
        if (cached.Availability is LyricsAvailability.Error or LyricsAvailability.NotFound)
        {
            if (_aiPreparationMode != AiPreparationMode.Offline &&
                RequestTextHint(videoId) is { } hint &&
                _requestTextFallbacks.TryGetValue(videoId, out var alternate) &&
                alternate.Key == hint.Key && DateTime.UtcNow - alternate.At < TimeSpan.FromMinutes(2) &&
                alternate.Text is { } text)
                return "🟡 Texto candidato pelo título/intérprete do pedido; gravação não confirmada, sem sincronismo." +
                    (text.Preview.Length > 0 ? "\n" + text.Preview.Replace("\n", " / ") : "");
            if (queueIfMissing && ShouldTryRequestTextFallback(videoId, cached)) QueueLyricsCheck(videoId);
        }
        if (LyricsPreviewService.RequiresSyncReviewForVideo(cached, videoId))
            return LyricsPreviewService.BuildSyncReviewMessage(cached, videoId);
        return cached.Headline + (cached.Preview.Length > 0 ? "\n" + cached.Preview.Replace("\n", " / ") : "");
    }

    /// <summary>Verifica os pedidos ainda sem letra local/permanente, um de cada vez para poupar o catálogo e a internet.</summary>
    private void PrecheckRequestLyrics()
    {
        foreach (var request in _requests.OrderBy(r => r.ReceivedAt).ToList())
        {
            StartRequestPreparation(request);
        }
    }

    private void StartRequestPreparation(SongRequest request)
    {
            if (!string.IsNullOrWhiteSpace(request.OfflineLocalPath) && File.Exists(request.OfflineLocalPath) &&
                (!request.OfflineExpiresAt.HasValue || request.OfflineExpiresAt.Value > DateTime.Now))
            {
                var offline = _library.SelectMany(f => f.Videos).FirstOrDefault(v => v.IsOffline &&
                    string.Equals(v.LocalPath, request.OfflineLocalPath, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(v.VideoId, request.OfflineVideoId, StringComparison.Ordinal));
                if (offline is not null) QueueOfflineRequestPreparation(request, offline);
            }
            if (YouTubeLink.TryGetVideoId(request.Url) is not { } videoId) return;
            QueueRequestMetadataResolution(request);
            if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return;
            var archived = _permanentLyrics?.Find(videoId, request.Url);
            if (archived is not null &&
                (!string.IsNullOrWhiteSpace(archived.FullLyrics) || archived.Cues.Count > 0))
            {
                QueueGeminiPreparation(videoId, LyricsPreviewService.FromSavedVideo(archived), AiPreparationPriority.Request);
                return;
            }
            if (LyricsPreviewService.LibraryMatch(videoId, _library) is { } saved)
            {
                QueueGeminiPreparation(videoId, saved, AiPreparationPriority.Request);
                return;
            }
            if (LyricsPreviewService.Cached(videoId) is { } cached)
            {
                if (ShouldTryRequestTextFallback(videoId, cached)) QueueLyricsCheck(videoId);
                else QueueGeminiPreparation(videoId, cached, AiPreparationPriority.Request);
            }
            else QueueLyricsCheck(videoId);
    }

    private readonly HashSet<string> _requestMetadataInFlight = new(StringComparer.Ordinal);
    private readonly SemaphoreSlim _requestMetadataGate = new(2, 2);

    private void QueueRequestMetadataResolution(SongRequest request)
    {
        if (request.MetadataChecked || YouTubeLink.TryGetVideoId(request.Url) is not { } videoId)
            return;
        if (!_requestMetadataInFlight.Add(request.Id)) return;
        _ = ResolveRequestMetadataAsync(request.Id, videoId);
    }

    private async Task ResolveRequestMetadataAsync(string requestId, string videoId)
    {
        var metadataGateAcquired = false;
        try
        {
            await _requestMetadataGate.WaitAsync();
            metadataGateAcquired = true;
            var metadata = await LyricsPreviewService.ResolveVideoMetadataAsync(videoId, KnownArtists());
            if (metadata is null) return; // Falha transitória: pode tentar novamente na próxima atualização.
            await Dispatcher.InvokeAsync(() =>
            {
                var request = _requests.FirstOrDefault(item => item.Id == requestId);
                if (request is null || YouTubeLink.TryGetVideoId(request.Url) != videoId)
                    return;

                request.MetadataChecked = true;
                request.MetadataVideoTitle = metadata.VideoTitle;
                request.MetadataResolved = metadata.Confident &&
                    !string.IsNullOrWhiteSpace(metadata.Track);

                if (request.MetadataResolved)
                {
                    if (string.IsNullOrWhiteSpace(request.SubmittedName))
                        request.SubmittedName = request.Name;
                    request.Name = metadata.Track.Trim();
                    request.Artist = metadata.Artist.Trim();

                    if (_requestLyricsWorkspaces.TryGetValue(request.Id, out var workspace))
                    {
                        if (!workspace.IsTrackManuallyEdited) workspace.Track = request.Name;
                        if (!workspace.IsArtistManuallyEdited) workspace.Artist = request.Artist;
                    }
                    SongRequestStore.Save(_requests);
                    AppLog.Info("Metadados de pedido identificados pelo link: " + request.Name +
                        (request.Artist.Length > 0 ? " — " + request.Artist : "") + " (pedido " + request.Id + ").");
                }

                RefreshRequestsWindow();
            });
        }
        catch (Exception ex)
        {
            AppLog.Error("Identificação de título/intérprete do pedido falhou", ex);
        }
        finally
        {
            if (metadataGateAcquired) _requestMetadataGate.Release();
            _requestMetadataInFlight.Remove(requestId);
        }
    }

    private async void QueueLyricsCheck(string videoId)
    {
        if (!_lyricsQueued.Add(videoId)) return;
        try
        {
            await _lyricsGate.WaitAsync();
            try
            {
                var preview = await PrepareAiLyricsAsync(videoId, AiPreparationPriority.Request);
                await TryPrepareRequestTextFallbackAsync(videoId, preview);
                QueueGeminiPreparation(videoId, preview, AiPreparationPriority.Request);
            }
            finally { _lyricsGate.Release(); }
        }
        catch (Exception ex) { AppLog.Error("Verificação de letra do pedido falhou", ex); }
        finally { _lyricsQueued.Remove(videoId); }
        RefreshRequestsWindow();
    }

    // ----- Celular e computador: confirmar a letra, preparar músicas, estado ao vivo -----

    /// <summary>Aviso curto para quando se toca a próxima sem letra que role sozinha.</summary>
    private string NextLyricsWarning()
    {
        if (LyricsPreviewService.RequiresSyncReviewForVideo(_nextLyrics, _nextLyricsVideoId))
            return " (" + LyricsPreviewService.BuildSyncReviewMessage(_nextLyrics!, _nextLyricsVideoId) + ")";
        return _nextLyrics switch
        {
            null => "",
            { Availability: LyricsAvailability.NotFound } => " (sem letra cadastrada: não vai projetar)",
            { Availability: LyricsAvailability.PlainOnly } => " (letra sem tempos: não roda sozinha)",
            { Availability: LyricsAvailability.Synced, ArtistMatches: false } => " (sincronização encontrada; intérprete/versão precisa de conferência)",
            { Availability: LyricsAvailability.Library, CueCount: 0 } => " (letra sem tempos: não roda sozinha)",
            _ => ""
        };
    }

    /// <summary>Procura a letra da próxima pelo nome/autor digitados no celular (ou pelo título do vídeo, se vazios).</summary>
    private async Task<string> CheckNextLyricsFromRemoteAsync(string argument)
    {
        var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        if (videoId is null) return "Prepare uma próxima música antes (escolha um pedido ou busque na biblioteca).";
        var parts = (argument ?? "").Split('\n');
        var track = parts[0].Trim();
        var artist = parts.Length > 1 ? parts[1].Trim() : "";
        var token = ++_nextLyricsToken; // a verificação automática (título) que ainda estiver rodando passa a ser ignorada
        _nextLyrics = null;
        _nextLyricsVideoId = null;
        _nextLyricsLookupTask = null;
        _nextLyricsLookupVideoId = null;
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId))
        {
            _nextLyrics = LyricsPreviewService.Suspended(videoId);
            _nextLyricsVideoId = videoId;
            NextLyricsText.Text = RecordingLyricsHoldStore.ReviewMessage;
            return RecordingLyricsHoldStore.ReviewMessage;
        }
        LyricsPreview preview;
        if (LyricsPreviewService.LibraryMatch(videoId, _library) is { } saved) preview = saved;
        else if (track.Length == 0) preview = await PrepareAiLyricsAsync(videoId, AiPreparationPriority.NextTrack, force: true);
        else preview = await LyricsPreviewService.SearchByNamesAsync(track, artist, _library, _aiPreparationMode);

        if (YouTubeLink.TryGetVideoId(_nextVideoUrl) != videoId || token != _nextLyricsToken)
            return "A próxima música mudou durante a verificação. Verifique de novo.";

        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId))
            preview = LyricsPreviewService.Suspended(videoId);
        _nextRejectedVideoId = null;
        _nextTyped = track.Length > 0 ? (videoId, track, artist) : null;
        _nextLyrics = preview;
        _nextLyricsVideoId = videoId;
        var automaticCatalogSync = LyricsPreviewService.IsSafeAutomaticMatch(preview, videoId);
        var identityReview = LyricsPreviewService.RequiresSyncReviewForVideo(preview, videoId)
            ? LyricsPreviewService.BuildSyncReviewMessage(preview, videoId)
            : "";
        NextLyricsText.Text = preview.Headline +
                              (identityReview.Length > 0 ? "\n\n" + identityReview : "") +
                              (preview.Preview.Length > 0 ? "\n\nPrévia da letra:\n" + preview.Preview : "") +
                              (automaticCatalogSync
                                  ? "\n\n✅ Será carregada automaticamente ao tocar."
                                  : IsLyricsCandidate(preview) && identityReview.Length == 0
                                      ? "\n\nÉ esta? Toque em ✅ Confirmar letra."
                                      : "");

        var text = new System.Text.StringBuilder(preview.Headline);
        if (identityReview.Length > 0) text.Append("\n\n").Append(identityReview);
        if (track.Length > 0) text.Append("\nProcurado: ").Append(track).Append(artist.Length > 0 ? " — " + artist : "");
        if (automaticCatalogSync) text.Append("\n\nSincronização pronta: ao tocar, o vídeo e a letra acompanham-se automaticamente.");
        else if (IsLyricsCandidate(preview)) text.Append("\n\nÉ esta? Toque em ✅ Confirmar letra.");
        else if (preview.Availability == LyricsAvailability.NotFound) text.Append("\n\nTente outro nome ou autor. Sem letra, a música toca sem projeção.");
        return text.ToString();
    }

    /// <summary>Refaz intérprete/título da próxima a partir do título do vídeo (mesma regra do computador) e manda para o celular.</summary>
    private async Task<string> FixNextNamesForRemoteAsync()
    {
        var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        if (videoId is null) return "Prepare uma próxima música antes.";
        var preview = _nextLyricsVideoId == videoId ? _nextLyrics : null;
        var title = !string.IsNullOrWhiteSpace(preview?.VideoTitle) ? preview!.VideoTitle : _nextHint is { } hint && hint.VideoId == videoId ? hint.Label : "";
        if (title.Length == 0) return "Ainda não tenho o título do vídeo. Espere a verificação e tente de novo.";
        var parsed = TrackTitleParser.Parse(title, preview?.VideoChannel, KnownArtists());
        var track = parsed.Track;
        var artist = parsed.Artist;
        if (!parsed.Confident)
        {
            bool? order = _aiPreparationMode == AiPreparationMode.Offline
                ? null
                : await LyricsPreviewService.ResolveOrderAsync(parsed.PartA, parsed.PartB);
            if (order == true) { track = parsed.PartA; artist = parsed.PartB; }
        }
        if (YouTubeLink.TryGetVideoId(_nextVideoUrl) != videoId) return "A próxima música mudou. Tente de novo.";
        _nextTyped = (videoId, track, artist);
        _namesRev++;
        return "Nomes corrigidos: " + (artist.Length > 0 ? artist + " — " : "") + track + ". Toque em Verificar para procurar a letra.";
    }

    /// <summary>Guarda na biblioteca a letra encontrada para a próxima música; ao tocar, o carregamento já usa essas frases.</summary>
    private string ConfirmNextLyrics()
    {
        var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        if (videoId is null) return "Não há próxima música preparada.";
        if (RecordingLyricsHoldStore.Shared.WasHeld(videoId))
            return "Esta gravação possui histórico de suspensão. Edite e confira a ficha pelo Cadastro de Letras no computador.";
        if (_nextLyrics is null || _nextLyricsVideoId != videoId)
            return "Ainda verificando a letra. Espere alguns segundos e toque de novo.";
        var preview = _nextLyrics;
        if (RecordingLyricsHoldStore.Shared.WasHeld(preview.SourceVideoId))
            return "A candidata possui origem com histórico de suspensão; pesquise outra candidata.";
        var requiresReview = LyricsPreviewService.RequiresSyncReviewForVideo(preview, videoId);
        if (preview.Availability == LyricsAvailability.Library && !requiresReview)
            return "Esta música já tem letra salva. É só tocar.";
        if ((!IsLyricsCandidate(preview) && !requiresReview) ||
            (string.IsNullOrWhiteSpace(preview.PlainText) && preview.Cues.Count == 0))
            return "Não há letra encontrada para confirmar. Digite música e autor e toque em Verificar.";
        if (requiresReview &&
            System.Windows.MessageBox.Show(this,
                LyricsPreviewService.BuildSyncReviewMessage(preview, videoId) +
                "\n\nSe confirmar, será criada uma ficha separada para este vídeo. A ficha original e perfis Validated não serão alterados.",
                "Revisão de sincronização", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return "Revisão cancelada. A ficha original permanece intacta.";

        if (!string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), videoId, StringComparison.Ordinal) ||
            !ReferenceEquals(_nextLyrics, preview) || RecordingLyricsHoldStore.Shared.WasHeld(videoId) ||
            RecordingLyricsHoldStore.Shared.WasHeld(preview.SourceVideoId))
            return "A próxima música ou a conferência da candidata mudou. Verifique novamente.";

        var typedTrack = _nextTyped is { } typed && typed.VideoId == videoId ? typed.Track : "";
        var typedArtist = _nextTyped is { } typedBoth && typedBoth.VideoId == videoId ? typedBoth.Artist : "";
        var track = typedTrack.Length > 0 ? typedTrack : preview.FoundTrack;
        var artist = typedTrack.Length > 0 ? typedArtist : preview.FoundArtist;

        var video = _library.SelectMany(item => item.Videos).FirstOrDefault(item => !item.IsOffline && item.VideoId == videoId);
        if (_library.SelectMany(item => item.Videos).Any(item => !item.IsOffline &&
            string.Equals(item.VideoId, videoId, StringComparison.Ordinal) && item.Cues.Count > 0))
            return "A ficha já possui tempos salvos; use o Cadastro de Letras para corrigir somente as partes necessárias.";
        var newRecord = video is null;
        video ??= new LibraryVideo
        {
            VideoId = videoId,
            Url = _nextVideoUrl ?? "",
            Title = string.IsNullOrWhiteSpace(preview.VideoTitle) ? track : preview.VideoTitle
        };
        var rollback = new LyricsSaveRollback(_library, video);
        string? addedFolderId = null;
        if (newRecord)
        {
            var folder = _library.FirstOrDefault(item => string.Equals(item.Name, "Músicas sincronizadas", StringComparison.OrdinalIgnoreCase));
            if (folder is null)
            {
                folder = new LibraryFolder { Name = "Músicas sincronizadas" };
                _library.Add(folder);
                addedFolderId = folder.Id;
            }
            folder.Videos.Add(video);
        }
        video.TrackName = track;
        video.Artist = artist;
        video.FullLyrics = string.IsNullOrWhiteSpace(preview.PlainText)
            ? string.Join(Environment.NewLine, preview.Cues.Select(cue => cue.Text))
            : preview.PlainText;
        video.SavedAt = DateTime.Now;
        video.Cues = LyricsPreviewService.CopyCuesForSavedTarget(preview, videoId);
        MarkLyricsRevision(video);
        if (!SaveLibrary())
        {
            rollback.Restore(_library);
            return "Não foi possível gravar a letra da próxima música. A ficha original foi preservada; confira a biblioteca e tente novamente.";
        }
        if (addedFolderId is not null) RefreshFolders(addedFolderId);
        else RefreshLibrarySongs();
        _nextTyped = null;
        RefreshNextLyricsPreview(force: true);
        AppLog.Info("Letra confirmada para " + videoId + ": " + track + " — " + artist + " (" + video.Cues.Count + " frases)");
        var summary = track + (artist.Length > 0 ? " — " + artist : "");
        StatusText.Text = "Letra confirmada: " + summary + ".";

        if (video.Cues.Any(cue => !CueTimeline.IsAutomaticProjectionEligible(cue)))
            return "Letra candidata salva separadamente para revisão. Tempos provisórios não serão projetados automaticamente.";
        return video.Cues.Count > 0
            ? "✅ Letra confirmada e salva: " + summary + " (" + video.Cues.Count + " frases). Ao tocar a próxima, ela roda no telão."
            : "Letra salva só como texto (sem tempos). Ao tocar, ela não roda sozinha.";
    }

    /// <summary>Deixa uma música (pedido ou biblioteca) como próxima, sem janelas no computador.</summary>
    private (bool Ok, string Message) PrepareNextForRemote(string videoId, string label, bool replace, int previousPosition = 0)
    {
        label = (label ?? "").Trim();
        var previousId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        if (previousId == videoId && _nextOfflineVideo is null)
            return SaveNextVideoPreference() ? (true, "Esta música já está preparada.") : (false, "Não foi possível salvar a fila.");
        if (HasPreparedNext && !replace)
            return (false, "Já existe uma próxima preparada. Use a fila para guardar outra.");
        if (HasPreparedNext && (NextSelectionBusy || _nextOfflineVideo is not null))
            return (false, "A próxima faixa em abertura ou offline foi preservada. Adicione à fila.");
        var existing = _queue.FindIndex(item => item.VideoId == videoId);
        if (previousId is not null && existing < 0 && _queue.Count >= NextQueueCapacity)
            return (false, "Fila cheia; a próxima faixa foi preservada.");
        var priorQueue = _queue.ToArray();
        var priorUrl = _nextVideoUrl;
        var priorOffline = _nextOfflineVideo;
        var priorHint = _nextHint;
        if (existing >= 0) _queue.RemoveAt(existing);
        if (previousId is not null)
        {
            var previousLabel = _nextHint is { } hint && hint.VideoId == previousId ? hint.Label : "";
            _queue.Insert(Math.Clamp(previousPosition, 0, _queue.Count), (previousId, previousLabel));
        }
        _nextVideoUrl = "https://www.youtube.com/watch?v=" + videoId;
        _nextOfflineVideo = null;
        _nextHint = (videoId, label);
        // Keep the prior head, queue and lyric preview intact if disk persistence fails.
        if (!SaveNextVideoPreference())
        {
            _queue.Clear();
            _queue.AddRange(priorQueue);
            _nextVideoUrl = priorUrl;
            _nextOfflineVideo = priorOffline;
            _nextHint = priorHint;
            RefreshNextQueueButton();
            return (false, "Não foi possível salvar a nova ordem; a seleção anterior foi preservada.");
        }
        _nextTyped = null;
        _nextRejectedVideoId = null;
        ++_nextLyricsToken;
        _nextLyrics = null;
        _nextLyricsVideoId = null;
        _nextLyricsLookupTask = null;
        _nextLyricsLookupVideoId = null;
        NextTrackText.Text = "Próxima faixa preparada (" + videoId + ")" + (label.Length > 0 ? ": " + label : "") +
                             ". A música atual continua tocando até você selecionar Tocar próxima.";
        PlayNextButton.IsEnabled = true;

        var immediate = RecordingLyricsHoldStore.Shared.IsHeld(videoId)
            ? LyricsPreviewService.Suspended(videoId)
            : LyricsPreviewService.LibraryMatch(videoId, _library);
        if (immediate is null && _permanentLyrics?.Find(videoId, _nextVideoUrl) is { } archived &&
            (!string.IsNullOrWhiteSpace(archived.FullLyrics) || archived.Cues.Count > 0))
            immediate = LyricsPreviewService.FromSavedVideo(archived);

        if (immediate is not null)
        {
            _nextLyrics = immediate;
            _nextLyricsVideoId = videoId;
            QueueSavedTimelineAudit(videoId, immediate, AiPreparationPriority.NextTrack);
            NextLyricsText.Visibility = Visibility.Visible;
            NextLyricsText.Text = immediate.Headline +
                (immediate.Preview.Length > 0 ? "\n\nPrévia da letra:\n" + immediate.Preview : "") +
                (LyricsPreviewService.RequiresSyncReviewForVideo(immediate, videoId)
                    ? "\n\n" + LyricsPreviewService.BuildSyncReviewMessage(immediate, videoId)
                    : immediate.CueCount > 0 ? "\n\nSincronização salva preservada; conferência antecipada quando houver referência." : "");
        }
        else
        {
            RefreshNextLyricsPreview();
        }

        var preparedStatus = "Próxima preparada: " + (label.Length > 0 ? label : videoId) +
            (immediate is { CueCount: > 0 }
                ? LyricsPreviewService.RequiresSyncReviewForVideo(immediate, videoId)
                    ? ". Cadastro com tempos pendentes de revisão."
                    : ". Letra sincronizada salva preservada."
                : ".");
        return (true, preparedStatus);
    }

    private string LibraryLabel(LibraryVideo video)
    {
        var name = string.IsNullOrWhiteSpace(video.TrackName) ? video.Title : video.TrackName;
        return string.IsNullOrWhiteSpace(video.Artist) ? name : name + " — " + video.Artist;
    }

    private string LibrarySearchJson(string query)
    {
        var words = LyricsPreviewService.Normalize(query).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var found = _library.SelectMany(folder => folder.Videos)
            .Where(video => !video.IsOffline && !string.IsNullOrWhiteSpace(video.VideoId))
            .GroupBy(video => video.VideoId)
            .Select(group => group.First())
            .Where(video =>
            {
                var haystack = LyricsPreviewService.Normalize(video.TrackName + " " + video.Artist + " " + video.Title);
                return words.All(word => haystack.Contains(word, StringComparison.Ordinal));
            })
            .OrderBy(video => LibraryLabel(video), StringComparer.CurrentCultureIgnoreCase)
            .Take(8)
            .Select(video => new
            {
                id = video.VideoId,
                title = LibraryLabel(video),
                lyrics = IsRecordingLyricsHeld(video) ? "none" :
                    video.Cues.Count > 0 ? "sync" : !string.IsNullOrWhiteSpace(video.FullLyrics) ? "text" : "none"
            });
        return JsonSerializer.Serialize(found);
    }

    /// <summary>Música da biblioteca como próxima ("next") ou tocando já ("play").</summary>
    private string LibraryPickForRemote(string argument)
    {
        var parts = (argument ?? "").Split('|');
        var videoId = parts[0].Trim();
        var play = parts.Length > 1 && parts[1] == "play";
        var video = _library.SelectMany(folder => folder.Videos).FirstOrDefault(item => !item.IsOffline && item.VideoId == videoId);
        if (video is null) return "Música não encontrada na biblioteca.";
        var (ok, message) = PrepareNextForRemote(videoId, LibraryLabel(video), replace: true);
        if (!ok || !play) return message;
        var warning = IsRecordingLyricsHeld(video) ? " (letra suspensa para conferência)" :
            video.Cues.Count == 0 ? " (sem letra com tempos: não vai projetar sozinha)" : "";
        PlayNextPrepared_Click(this, new RoutedEventArgs());
        return "Tocando: " + LibraryLabel(video) + warning;
    }

    /// <summary>Pedido escolhido no celular ("id|1" troca a próxima já preparada, "id|0" só se não houver).</summary>
    private string RequestPickForRemote(string argument)
    {
        var parts = (argument ?? "").Split('|');
        var request = _requests.FirstOrDefault(item => item.Id == parts[0]);
        if (request is null) return "Esse pedido não está mais na lista.";
        var videoId = YouTubeLink.TryGetVideoId(request.Url);
        if (videoId is null) return "Esse pedido não tem link de vídeo do YouTube.";
        var (ok, message) = parts.Length > 1 && parts[1] == "1"
            ? PrepareNextForRemote(videoId, request.Name, replace: true)
            : EnqueueNextOnline(videoId, request.Name);
        if (ok)
        {
            if (YouTubeLink.TryGetVideoId(_nextVideoUrl) == videoId)
                ApplySavedRequestLyricsPreviewForRemote(request, videoId);
            RemoveRequest(request);
        }
        return message + (ok && !string.IsNullOrWhiteSpace(request.Group) ? " (pedido de " + request.Group + ")" : "");
    }

    /// <summary>
    /// Ao preparar um pedido pelo celular, entrega uma sincronização salva inequívoca
    /// à próxima faixa imediatamente. Não grava nem modifica a ficha de origem.
    /// </summary>
    private void ApplySavedRequestLyricsPreviewForRemote(SongRequest request, string videoId)
    {
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return;
        var preview = LyricsPreviewService.LibraryMatch(videoId, _library);
        var exactArchive = _permanentLyrics?.Find(videoId, request.Url);
        if (preview is null && exactArchive is { Cues.Count: > 0 })
            preview = LyricsPreviewService.FromSavedVideo(exactArchive, request.Name);
        if (preview is null && !string.IsNullOrWhiteSpace(request.Name) &&
            !string.IsNullOrWhiteSpace(request.Artist))
        {
            var savedVideos = _library.SelectMany(folder => folder.Videos)
                .Where(video => !video.IsOffline && video.Cues.Count > 0)
                .ToList();
            var equivalent = LyricsPreviewService.FindEquivalentSavedVideo(
                request.Name, request.Artist, savedVideos)
                ?? _permanentLyrics?.FindEquivalentSavedVideo(request.Name, request.Artist);
            if (equivalent is { Cues.Count: > 0 })
                preview = LyricsPreviewService.FromSavedVideo(equivalent, request.Name);
        }

        if (preview is not { Availability: LyricsAvailability.Library, CueCount: > 0 })
            return;

        _nextLyricsToken++;
        _nextLyrics = preview;
        _nextLyricsVideoId = videoId;
        _nextLyricsLookupVideoId = videoId;
        _nextLyricsLookupTask = null;
        var requiresReview = LyricsPreviewService.RequiresSyncReviewForVideo(preview, videoId);
        NextLyricsText.Text = preview.Headline +
            (requiresReview
                ? "\n\n" + LyricsPreviewService.BuildSyncReviewMessage(preview, videoId)
                : "\n\n✅ Sincronização salva de identidade exata pronta. Será projetada automaticamente ao tocar.");
        NextLyricsText.Visibility = Visibility.Visible;
        AppLog.Info("Controle remoto: pedido " + request.Id +
            (requiresReview ? " preparado com candidata NeedsReview (origem " + preview.SourceVideoId + ")." :
                " preparado com sincronização salva exata (" + preview.CueCount + " frases)."));
    }

    private static string FirstFilled(params string?[] values) => values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? "";

    /// <summary>Tudo o que a aba Ao vivo do celular mostra: o que está no telão, a próxima música com prévia da letra, pedidos.</summary>
    private string BuildLiveJson()
    {
        PrecheckRequestLyrics();

        var playing = _isLocalAudioPlaying || _lastPlayerState == 1;
        var paused = !_isLocalAudioPlaying && _lastPlayerState == 2;
        var hasSong = _currentVideo is not null && (playing || paused);
        var nowTitle = hasSong ? LibraryLabel(_currentVideo!) : "";
        var nextLine = hasSong ? (NextProjectionPreviewText?.Text ?? "").Replace("Próxima:", "").Trim(' ', '—') : "";

        object? next = null;
        var nextId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        if (nextId is not null)
        {
            var preview = RecordingLyricsHoldStore.Shared.IsHeld(nextId) ? LyricsPreviewService.Suspended(nextId) :
                _nextLyricsVideoId == nextId ? _nextLyrics : null;
            var needsReview = preview is not null &&
                LyricsPreviewService.RequiresSyncReviewForVideo(preview, nextId);
            var exactSourceTimeline = preview is not null && preview.Cues.Count > 0 && !needsReview &&
                LyricsPreviewService.HasExactSourceIdentityForVideo(preview, nextId);
            var status = preview is null ? "checking" : needsReview ? "needsreview" : preview.Availability switch
            {
                LyricsAvailability.Library => preview.CueCount > 0 ? "library" : "library-text",
                LyricsAvailability.Synced => "synced",
                LyricsAvailability.PlainOnly => "plain",
                LyricsAvailability.NotFound => "notfound",
                LyricsAvailability.Suspended => "needsreview",
                _ => "error"
            };
            var hint = _nextHint is { } h && h.VideoId == nextId ? h.Label : "";
            var typedTrack = _nextTyped is { } typed && typed.VideoId == nextId ? typed.Track : "";
            var typedArtist = _nextTyped is { } typedBoth && typedBoth.VideoId == nextId ? typedBoth.Artist : "";
            next = new
            {
                videoId = nextId,
                title = hint.Length > 0 ? hint : !string.IsNullOrWhiteSpace(preview?.VideoTitle) ? preview!.VideoTitle : "Próxima música",
                status,
                headline = needsReview
                    ? LyricsPreviewService.BuildSyncReviewMessage(preview!, nextId)
                    : preview?.Headline ?? "🔎 Verificando se tem letra…",
                preview = (preview?.Preview ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries),
                track = typedTrack.Length > 0 ? typedTrack : FirstFilled(preview?.FoundTrack, preview?.GuessTrack),
                artist = typedTrack.Length > 0 ? typedArtist : FirstFilled(preview?.FoundArtist, preview?.GuessArtist),
                autoSync = exactSourceTimeline,
                canConfirm = preview is not null && !needsReview && !exactSourceTimeline &&
                    IsLyricsCandidate(preview) &&
                    !(preview.Availability == LyricsAvailability.Library && preview.CueCount > 0) &&
                    _nextRejectedVideoId != nextId,
                rejected = _nextRejectedVideoId == nextId,
                namesRev = _namesRev,
                warning = preview is null ? "" : NextLyricsWarning().Trim(' ', '(', ')')
            };
        }

        var requests = _requests.OrderBy(item => item.ReceivedAt).Take(8).Select(item =>
        {
            var id = YouTubeLink.TryGetVideoId(item.Url);
            var cached = id is null ? null : LyricsPreviewService.Cached(id);
            var saved = id is null ? null : LyricsPreviewService.LibraryMatch(id, _library);
            var archived = id is null ? null : _permanentLyrics?.Find(id, item.Url);
            var savedPreview = saved ?? (archived is { Cues.Count: > 0 }
                ? LyricsPreviewService.FromSavedVideo(archived, item.Url)
                : null);
            var savedNeedsReview = LyricsPreviewService.RequiresSyncReviewForVideo(savedPreview, id);
            var cachedNeedsReview = LyricsPreviewService.RequiresSyncReviewForVideo(cached, id);
            var savedExact = savedPreview is not null && savedPreview.Cues.Count > 0 && !savedNeedsReview &&
                LyricsPreviewService.HasExactSourceIdentityForVideo(savedPreview, id);
            var cachedExact = cached is not null && cached.Cues.Count > 0 && !cachedNeedsReview &&
                LyricsPreviewService.HasExactSourceIdentityForVideo(cached, id);
            var requestLyrics = id is null
                ? "Sem link de vídeo do YouTube"
                : savedNeedsReview
                    ? LyricsPreviewService.BuildSyncReviewMessage(savedPreview!, id)
                    : savedPreview?.Headline ?? (cachedNeedsReview
                        ? LyricsPreviewService.BuildSyncReviewMessage(cached!, id)
                        : cached?.Headline ?? "🔎 Verificando se tem letra…");
            return new
            {
                id = item.Id,
                name = string.IsNullOrWhiteSpace(item.Name) ? "(sem nome)" : item.Name,
                group = item.Group,
                lyrics = requestLyrics,
                synchronized = savedExact || cachedExact,
                offline = !string.IsNullOrWhiteSpace(item.OfflineLocalPath) &&
                    File.Exists(item.OfflineLocalPath) &&
                    (!item.OfflineExpiresAt.HasValue || item.OfflineExpiresAt.Value > DateTime.Now)
            };
        }).ToList();

        return JsonSerializer.Serialize(new
        {
            now = new
            {
                title = nowTitle,
                state = hasSong ? (paused ? "pausada" : "tocando") : "parada",
                line = hasSong ? _currentProjectedLyric ?? "" : "",
                next = nextLine,
                manual = hasSong && _manualProjectionMode,
                cues = _cues.Count,
                hasCues = _cues.Count > 0,
                hasText = !string.IsNullOrWhiteSpace(ManualLyricsBox.Text)
            },
            next,
            requestCount = _requests.Count,
            requests,
            tap = BuildTapState(),
            recent = BuildRecentSaved(),
            queue = BuildQueueJson(),
            autoAdvance = _autoAdvance,
            canFetchText = _lyricSources.VagalumeKey.Length > 0
        });
    }
}
