using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

// 🔎 Prévia de letra: confere, ainda na espera, se a próxima música (e cada pedido) já tem letra,
// para o operador antecipar o cadastro/sincronização antes de a música entrar.
public partial class MainWindow
{
    private LyricsPreview? _nextLyrics;
    /// <summary>Vídeo a que _nextLyrics se refere (evita usar a letra de outra música).</summary>
    private string? _nextLyricsVideoId;
    private int _namesRev;



    private string GetLivePreparationIdentity()
    {
        if (_currentVideo is null) return "";
        if (!string.IsNullOrWhiteSpace(_currentVideo.VideoId)) return _currentVideo.VideoId;
        if (!string.IsNullOrWhiteSpace(_currentVideo.LocalPath)) return "local:" + Path.GetFullPath(_currentVideo.LocalPath);
        return string.IsNullOrWhiteSpace(_currentVideo.AudioContentHash) ? "" : "local:" + _currentVideo.AudioContentHash;
    }

    private void PublishLiveAiStatus(
        AiPreparationStage stage, string? message = null, AiPreparationMode? mode = null)
    {
        var identity = GetLivePreparationIdentity();
        if (identity.Length == 0) return;
        _aiPreparation.PublishStatus(identity, mode ?? _aiPreparationMode, stage, message,
            AiPreparationPriority.CurrentPlayback);
    }

    private void AiPreparation_StatusChanged(object? sender, AiPreparationStatusChangedEventArgs e)
    {
        if (!Dispatcher.CheckAccess())
        {
            _ = Dispatcher.BeginInvoke(new Action(() => AiPreparation_StatusChanged(sender, e)));
            return;
        }

        var status = e.Status;
        var stage = status.Stage switch
        {
            AiPreparationStage.Received => "Recebida",
            AiPreparationStage.Queued => "Na fila",
            AiPreparationStage.Identifying => "Identificando música",
            AiPreparationStage.LookingUpProfile => "Consultando perfis locais",
            AiPreparationStage.FindingLyrics => "Procurando letra",
            AiPreparationStage.Aligning => "Sincronizando palavras",
            AiPreparationStage.Saving => "Salvando preparação local",
            AiPreparationStage.SavingProfile => "Salvando perfil para revisão",
            AiPreparationStage.Ready => "Preparação disponível",
            AiPreparationStage.NeedsReview => "Precisa conferir",
            AiPreparationStage.Failed => "Falha na preparação",
            AiPreparationStage.Cancelled => "Preparação cancelada",
            _ => "Preparação em andamento"
        };
        var priority = status.Priority switch
        {
            AiPreparationPriority.CurrentPlayback => "música atual",
            AiPreparationPriority.NextTrack => "próxima música",
            AiPreparationPriority.Request => "pedido",
            _ => "biblioteca"
        };
        var message = "IA · " + stage + " · " + priority +
            (string.IsNullOrWhiteSpace(status.Message) ? "" : " — " + status.Message);
        AiPreparationStatusText.Text = message;

        if (string.Equals(_currentVideo?.VideoId, status.VideoId, StringComparison.OrdinalIgnoreCase))
            LiveAiPreparationStatusText.Text = message;
        if (string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), status.VideoId, StringComparison.OrdinalIgnoreCase) &&
            status.Priority == AiPreparationPriority.NextTrack)
            NextLyricsText.Text = message;

        if (status.Priority == AiPreparationPriority.Request)
            RefreshRequestsWindow();
    }

    private void AiPreparationMode_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_loadingAiPreparationMode) return;
        _aiPreparationMode = AiPreparationModeBox.SelectedIndex switch
        {
            0 => AiPreparationMode.Offline,
            2 => AiPreparationMode.Online,
            _ => AiPreparationMode.Hybrid
        };
        try
        {
            AiPreparationModeStore.Save(_aiPreparationMode);
            AiPreparationStatusText.Text = _aiPreparationMode switch
            {
                AiPreparationMode.Offline => "Modo OFFLINE: nenhuma consulta automática fará chamadas de rede.",
                AiPreparationMode.Online => "Modo ONLINE: a descoberta automática pode consultar fontes externas.",
                _ => "Modo HÍBRIDO: procura primeiro dados locais e usa fontes online quando necessário."
            };
        }
        catch (Exception ex)
        {
            AppLog.Error("Não foi possível salvar o modo da IA.", ex);
            StatusText.Text = "Não foi possível salvar o modo da IA: " + ex.Message;
        }
    }
    /// <summary>Nome/autor digitados no celular para a verificação atual.</summary>
    private (string VideoId, string Track, string Artist)? _nextTyped;
    /// <summary>Nome da próxima música quando vem de um pedido ou da biblioteca (para mostrar no celular).</summary>
    private (string VideoId, string Label)? _nextHint;
    private int _nextLyricsToken;
    private readonly HashSet<string> _lyricsQueued = new();

    /// <summary>Starts pre-play lyric discovery without waiting for it on the playback path.</summary>
    private async void QueueAiLyricsPreparation(string videoId, string source, AiPreparationPriority priority = AiPreparationPriority.Background)
    {
        var liveTarget = source.StartsWith("Ao Vivo", StringComparison.Ordinal) ? _currentVideo : null;
        var manualLyricsSnapshot = ManualLyricsBox.Text;
        try
        {
            AiPreparationStatusText.Text = source + ": identificando a música e procurando letra em segundo plano...";
            if (source.StartsWith("Ao Vivo", StringComparison.Ordinal))
                LiveAiPreparationStatusText.Text = "IA: identificando a música e procurando letra em segundo plano...";
            var preparationLibrary = _library.ToList();
            if (_currentVideo is { } current && current.VideoId == videoId &&
                !preparationLibrary.SelectMany(folder => folder.Videos).Any(video => video.VideoId == videoId))
            {
                preparationLibrary.Add(new LibraryFolder
                {
                    Name = "Sessão atual",
                    Videos = new List<LibraryVideo> { current }
                });
            }
            var result = await _aiPreparation.PrepareLyricsAsync(videoId, preparationLibrary, priority, _aiPreparationMode);
            if (liveTarget is not null && string.Equals(liveTarget.VideoId, videoId, StringComparison.Ordinal) &&
                TryAutoApplyLiveLyrics(videoId, liveTarget, manualLyricsSnapshot, result))
            {
                AiPreparationStatusText.Text = source + ": letra sincronizada aplicada automaticamente.";
                LiveAiPreparationStatusText.Text = "IA: letra sincronizada aplicada automaticamente (" +
                    result.FoundTrack + " — " + result.FoundArtist + ").";
                AppLog.Info("[IA preparação] Letra sincronizada aplicada automaticamente em Ao Vivo: " + videoId);
            }
            else
            {
                AiPreparationStatusText.Text = source + ": " + result.Headline + SavedProfileNote(result);
                if (source.StartsWith("Ao Vivo", StringComparison.Ordinal) &&
                    string.Equals(_currentVideo?.VideoId, videoId, StringComparison.Ordinal))
                    LiveAiPreparationStatusText.Text = "IA: " + result.Headline + SavedProfileNote(result);
                AppLog.Info("[IA preparação] " + source + " · " + videoId + " · " + result.Headline);
            }
        }
        catch (Exception ex)
        {
            AiPreparationStatusText.Text = source + ": não foi possível concluir a consulta de letra.";
            if (source.StartsWith("Ao Vivo", StringComparison.Ordinal))
                LiveAiPreparationStatusText.Text = "IA: consulta de letra indisponível no momento.";
            AppLog.Error("[IA preparação] Falha ao preparar letra de " + videoId, ex);
        }
    }


    private LibraryVideo? SaveAutomaticLyricsPreview(
        string videoId, string url, LyricsPreview preview, LibraryVideo? targetVideo = null)
    {
        if (!LyricsPreviewService.IsSafeAutomaticMatch(preview)) return null;
        var video = targetVideo ?? _library.SelectMany(folder => folder.Videos)
            .FirstOrDefault(item => !item.IsOffline && item.VideoId == videoId);
        if (video is not null &&
            (!string.IsNullOrWhiteSpace(video.FullLyrics) || (video.Cues?.Count ?? 0) > 0))
            return null;

        video ??= new LibraryVideo
        {
            VideoId = videoId,
            Url = url,
            Title = string.IsNullOrWhiteSpace(preview.VideoTitle) ? preview.FoundTrack : preview.VideoTitle
        };
        video.VideoId = videoId;
        if (string.IsNullOrWhiteSpace(video.Url)) video.Url = url;
        video.TrackName = preview.FoundTrack;
        video.Artist = preview.FoundArtist;
        video.FullLyrics = preview.PlainText;
        video.Cues = preview.Cues.Select(cue => new LyricCue { Seconds = cue.Seconds, Text = cue.Text }).ToList();
        video.SavedAt = DateTime.Now;

        var alreadyInLibrary = _library.SelectMany(folder => folder.Videos)
            .Any(item => ReferenceEquals(item, video) || (!item.IsOffline && item.VideoId == videoId));
        if (!alreadyInLibrary)
        {
            var folder = _library.FirstOrDefault(item =>
                string.Equals(item.Name, "Músicas sincronizadas", StringComparison.OrdinalIgnoreCase));
            if (folder is null)
            {
                folder = new LibraryFolder { Name = "Músicas sincronizadas" };
                _library.Add(folder);
                RefreshFolders(folder.Id);
            }
            folder.Videos.Add(video);
        }

        SaveLibrary();
        RefreshLibrarySongs();
        return video;
    }

    private bool TryAutoApplyLiveLyrics(
        string videoId, LibraryVideo targetVideo, string manualLyricsSnapshot, LyricsPreview preview)
    {
        if (!LyricsPreviewService.IsSafeAutomaticMatch(preview) ||
            !ReferenceEquals(_currentVideo, targetVideo) ||
            !string.Equals(targetVideo.VideoId, videoId, StringComparison.Ordinal) ||
            !string.IsNullOrWhiteSpace(manualLyricsSnapshot) ||
            !string.IsNullOrWhiteSpace(ManualLyricsBox.Text) ||
            !string.IsNullOrWhiteSpace(targetVideo.FullLyrics) ||
            (targetVideo.Cues?.Count ?? 0) > 0 || _cues.Count > 0)
            return false;

        var saved = SaveAutomaticLyricsPreview(videoId, targetVideo.Url ?? "", preview, targetVideo);
        if (saved is null) return false;
        ManualLyricsBox.Text = saved.FullLyrics;
        _cues.Clear();
        _cues.AddRange(saved.Cues);
        CueList.ItemsSource = null;
        CueList.ItemsSource = _cues;
        _lastAutomaticCue = -1;
        return true;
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
        System.Windows.MessageBox.Show(this, message, "Lyravoxen", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    /// <summary>Catálogo ou letra local de outra gravação, que o operador pode confirmar para a próxima.</summary>
    private bool IsLyricsCandidate(LyricsPreview preview)
    {
        if (preview.Availability is LyricsAvailability.Synced or LyricsAvailability.PlainOnly)
            return true;
        var targetVideoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        return preview.Availability == LyricsAvailability.Library &&
               targetVideoId is not null &&
               !string.IsNullOrWhiteSpace(preview.SourceVideoId) &&
               !string.Equals(preview.SourceVideoId, targetVideoId, StringComparison.OrdinalIgnoreCase);
    }

    private static string SavedProfileNote(LyricsPreview preview) =>
        preview.SavedProfileCandidates.Count == 0
            ? ""
            : "\n\n🧠 Existem " + preview.SavedProfileCandidates.Count +
              " perfil(is) local(is) desta composição. A gravação/arranjo precisa ser confirmado antes de aplicar os tempos.";

    /// <summary>Atualiza a prévia da letra da música preparada como próxima (limpa se não houver próxima).</summary>
    private async void RefreshNextLyricsPreview(bool force = false)
    {
        try
        {
            var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
            var token = ++_nextLyricsToken;
            _nextLyrics = null;
            _nextLyricsVideoId = null;
            if (videoId is null)
            {
                NextLyricsText.Text = "";
                return;
            }

            NextLyricsText.Text = "🔎 Verificando se esta música já tem letra…";
            AiPreparationStatusText.Text = "Próxima música: procurando letra em segundo plano...";
            var preview = await _aiPreparation.PrepareLyricsAsync(
                videoId, _library, AiPreparationPriority.NextTrack, _aiPreparationMode, force: force);
            if (token != _nextLyricsToken) return; // outra música foi preparada enquanto verificava
            _nextLyrics = preview;
            _nextLyricsVideoId = videoId;
            if (_nextTyped is null && LyricsPreviewService.IsSafeAutomaticMatch(preview))
            {
                ConfirmNextLyrics(refreshAfter: false);
                if (_nextLyrics?.Availability == LyricsAvailability.Library)
                {
                    NextLyricsText.Text = "🤖 Letra sincronizada selecionada e salva automaticamente.\\n" +
                        preview.FoundTrack + " — " + preview.FoundArtist +
                        "\\n" + preview.Cues.Count + " frases sincronizadas.";
                    AiPreparationStatusText.Text = "Próxima música: letra sincronizada preparada automaticamente.";
                    AppLog.Info("[IA preparação] Próxima música salva automaticamente: " + videoId);
                    return;
                }
            }
            AiPreparationStatusText.Text = "Próxima música: " + preview.Headline + SavedProfileNote(preview);
            NextLyricsText.Text = preview.Headline + SavedProfileNote(preview) +
                (string.IsNullOrWhiteSpace(preview.VideoTitle) ? "" : "\nVídeo: " + preview.VideoTitle) +
                (preview.Preview.Length > 0 ? "\n\nPrévia da letra:\n" + preview.Preview : "") +
                (IsLyricsCandidate(preview) ? "\n\n✅ Para usar esta letra, clique em Confirmar letra." : "");
        }
        catch (Exception ex)
        {
            AppLog.Error("Prévia da letra da próxima música falhou", ex);
            NextLyricsText.Text = "⚠ Não foi possível verificar a letra agora.";
            AiPreparationStatusText.Text = "Próxima música: consulta indisponível no momento.";
        }
    }

    private async void QueueLocalProfileDiscovery(LibraryVideo video)
    {
        var track = string.IsNullOrWhiteSpace(video.TrackName) ? video.Title : video.TrackName;
        var initialCompositionKey = SyncProfileStore.BuildCompositionKey(track, video.Artist, video.Composer);
        if (initialCompositionKey.Length == 0) return;

        try
        {
            _activeWordCues = Array.Empty<WordCue>();
            SyncProfileReviewText.Text = "Rascunhos novos precisam de revisão antes de serem reutilizados.";
            var previousAudioHash = video.AudioContentHash;
            var previousArrangementHash = video.ArrangementHash;
            var previousArrangementFeatures = video.ArrangementFeatures;
            var localPreparation = await _aiPreparation.PrepareLocalAudioAsync(
                video, AiPreparationPriority.CurrentPlayback);
            var audioHash = localPreparation.AudioFingerprint;
            if (!string.Equals(previousAudioHash, audioHash, StringComparison.Ordinal) ||
                !string.Equals(previousArrangementHash, video.ArrangementHash, StringComparison.Ordinal) ||
                !string.Equals(previousArrangementFeatures, video.ArrangementFeatures, StringComparison.Ordinal))
                SaveLibrary();

            var compositionKey = localPreparation.CompositionKey;
            var candidates = localPreparation.Candidates;
            var arrangementCandidates = localPreparation.ArrangementCandidates;
            var lyricsRevision = localPreparation.LyricsRevision;
            var exactValidated = localPreparation.ExactValidatedProfile;

            if (!ReferenceEquals(_currentVideo, video) &&
                (string.IsNullOrWhiteSpace(video.LocalPath) ||
                 !string.Equals(_currentVideo?.LocalPath, video.LocalPath, StringComparison.OrdinalIgnoreCase)))
                return;

            if (exactValidated is not null &&
                ValidatedSyncProfileApplicator.TryCreatePhraseCues(
                    exactValidated, compositionKey, audioHash, lyricsRevision, out var exactCues) &&
                _isLocalAudioPlaying && ReferenceEquals(_currentVideo, video) &&
                _cues.Count == 0 && (video.Cues?.Count ?? 0) == 0)
            {
                _activeWordCues = exactValidated!.Words
                    .Where(word => word is not null && word.IsValid)
                    .OrderBy(word => word.StartSeconds)
                    .ToList();
                await EnsureHolyricsWordSlidesAsync();
                _cues.AddRange(exactCues);
                CueList.ItemsSource = null;
                CueList.ItemsSource = _cues;
                _lastAutomaticCue = -1;
                ProcessAudioCue();
                PublishLiveAiStatus(AiPreparationStage.Ready, "Perfil Validated exato aplicado à gravação local.", AiPreparationMode.Offline);
                LiveAiPreparationStatusText.Text = "IA offline: perfil Validated exato aplicado à gravação local.";
                AiPreparationStatusText.Text = "Biblioteca offline: sincronização Validated recuperada e aplicada.";
                AppLog.Info("[IA fingerprint] Perfil Validated exato aplicado: " + video.LocalPath);
                return;
            }

            if (exactValidated is not null)
            {
                _activeWordCues = exactValidated.Words
                    .Where(word => word is not null && word.IsValid)
                    .OrderBy(word => word.StartSeconds)
                    .ToList();
                await EnsureHolyricsWordSlidesAsync();
                PublishLiveAiStatus(AiPreparationStage.Ready, "Perfil exato encontrado; tempos existentes preservados.", AiPreparationMode.Offline);
                LiveAiPreparationStatusText.Text = "IA offline: perfil Validated exato encontrado; sincronização já existente foi preservada.";
                AiPreparationStatusText.Text = "Biblioteca offline: perfil exato encontrado; letra/tempos atuais preservados.";
                return;
            }

            var arrangementCandidateMessage = arrangementCandidates.Count > 0
                ? arrangementCandidates.Count + " perfil(is) com assinatura harmônica semelhante, possivelmente em outro tom; revisão obrigatória."
                : "";
            PublishLiveAiStatus(AiPreparationStage.NeedsReview,
                arrangementCandidateMessage.Length > 0 ? arrangementCandidateMessage :
                candidates.Count == 0 ? "Fingerprint local calculado; nenhum perfil exato encontrado." :
                "Perfis candidatos encontrados, mas sem correspondência exata de gravação/letra.",
                AiPreparationMode.Offline);
            LiveAiPreparationStatusText.Text = arrangementCandidateMessage.Length > 0
                ? "IA offline: " + arrangementCandidateMessage
                : candidates.Count == 0
                    ? "IA offline: fingerprint calculado; nenhum perfil salvo desta composição e gravação."
                    : "IA offline: " + candidates.Count +
                      " perfil(is) candidato(s); nenhum corresponde exatamente à gravação e revisão da letra.";
            AiPreparationStatusText.Text = "Biblioteca offline: " + (arrangementCandidateMessage.Length > 0
                ? arrangementCandidateMessage
                : candidates.Count == 0
                    ? "nenhum perfil exato encontrado."
                    : candidates.Count + " perfil(is) candidato(s), aguardando correspondência exata.");
        }
        catch (Exception ex)
        {
            PublishLiveAiStatus(AiPreparationStage.Failed, "Falha na preparação do áudio local: " + ex.Message,
                AiPreparationMode.Offline);
            AppLog.Error("[IA offline] Falha ao procurar perfis para áudio local.", ex);
        }
    }

    private string PreparationStateText(string videoId)
    {
        var latest = _aiPreparation.StatusFeed.Snapshot().FirstOrDefault(item =>
            string.Equals(item.VideoId, videoId, StringComparison.OrdinalIgnoreCase) &&
            item.Mode == _aiPreparationMode);
        if (latest is not null)
        {
            var stage = latest.Stage switch
            {
                AiPreparationStage.Received => "Recebida",
                AiPreparationStage.Queued => "Na fila inteligente",
                AiPreparationStage.Identifying => "Identificando música",
                AiPreparationStage.LookingUpProfile => "Consultando perfis",
                AiPreparationStage.FindingLyrics => "Procurando letra",
                AiPreparationStage.Aligning => "Sincronizando",
                AiPreparationStage.Saving => "Salvando preparação",
                AiPreparationStage.SavingProfile => "Salvando perfil",
                AiPreparationStage.Ready => "Preparação disponível",
                AiPreparationStage.NeedsReview => "Precisa conferir",
                AiPreparationStage.Failed => "Falha na preparação",
                AiPreparationStage.Cancelled => "Cancelada",
                _ => "Preparando"
            };
            return "IA: " + stage;
        }

        if (!_aiPreparation.TryGetStatus(videoId, _aiPreparationMode, out var running, out var priority))
            return "🔎 Verificando se tem letra…";

        var label = priority switch
        {
            AiPreparationPriority.CurrentPlayback => "música atual",
            AiPreparationPriority.NextTrack => "próxima música",
            AiPreparationPriority.Request => "pedido",
            _ => "biblioteca"
        };
        return running
            ? "⏳ IA preparando agora (" + label + ")…"
            : "🕒 Na fila inteligente (" + label + ")…";
    }

    private string RequestLyricsLine(SongRequest request)
    {
        var videoId = YouTubeLink.TryGetVideoId(request.Url);
        if (videoId is null) return "Letra: não dá para verificar (o link não é de um vídeo do YouTube).";
        var cached = LyricsPreviewService.Cached(videoId);
        if (cached is null)
        {
            QueueLyricsCheck(videoId);
            return PreparationStateText(videoId);
        }
        return cached.Headline + (cached.Preview.Length > 0 ? "\n" + cached.Preview.Replace("\n", " / ") : "");
    }

    /// <summary>Verifica a letra de todos os pedidos da lista, um de cada vez (poupa o catálogo e a internet).</summary>
    private void PrecheckRequestLyrics()
    {
        foreach (var request in _requests.ToList())
            if (YouTubeLink.TryGetVideoId(request.Url) is { } videoId && LyricsPreviewService.Cached(videoId) is null)
                QueueLyricsCheck(videoId);
    }

    private async void QueueLyricsCheck(string videoId)
    {
        if (!_lyricsQueued.Add(videoId)) return;
        try
        {
            AiPreparationStatusText.Text = "Pedidos: adicionando consulta à fila inteligente (" + videoId + ")...";
            var result = await _aiPreparation.PrepareLyricsAsync(
                videoId, _library, AiPreparationPriority.Request, _aiPreparationMode);
            var requestStillQueued = _requests.FirstOrDefault(request =>
                YouTubeLink.TryGetVideoId(request.Url) == videoId);
            var autoSaved = requestStillQueued is not null &&
                SaveAutomaticLyricsPreview(videoId, requestStillQueued.Url, result) is not null;
            AiPreparationStatusText.Text = autoSaved
                ? "Pedidos: letra sincronizada identificada e salva automaticamente na biblioteca."
                : "Pedidos: " + result.Headline + SavedProfileNote(result);
        }
        catch (Exception ex)
        {
            AiPreparationStatusText.Text = "Pedidos: não foi possível consultar a letra.";
            AppLog.Error("Verificação de letra do pedido falhou", ex);
        }
        finally
        {
            _lyricsQueued.Remove(videoId);
            // O resultado (inclusive "erro", guardado por 2 minutos) já está no cache.
            RefreshRequestsWindow();
        }
    }

    // ----- Celular e computador: confirmar a letra, preparar músicas, estado ao vivo -----

    /// <summary>Aviso curto para quando se toca a próxima sem letra que role sozinha.</summary>
    private string NextLyricsWarning() => _nextLyrics switch
    {
        null => "",
        { Availability: LyricsAvailability.NotFound } => " (sem letra cadastrada: não vai projetar)",
        { Availability: LyricsAvailability.PlainOnly } => " (letra sem tempos: não roda sozinha)",
        { Availability: LyricsAvailability.Library, CueCount: 0 } => " (letra sem tempos: não roda sozinha)",
        _ => ""
    };

    /// <summary>Procura a letra da próxima pelo nome/autor digitados no celular (ou pelo título do vídeo, se vazios).</summary>
    private async Task<string> CheckNextLyricsFromRemoteAsync(string argument)
    {
        var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        if (videoId is null) return "Prepare uma próxima música antes (escolha um pedido ou busque na biblioteca).";
        var parts = (argument ?? "").Split('\n');
        var track = parts[0].Trim();
        var artist = parts.Length > 1 ? parts[1].Trim() : "";
        var token = ++_nextLyricsToken; // a verificação automática (título) que ainda estiver rodando passa a ser ignorada

        LyricsPreview preview;
        if (LyricsPreviewService.LibraryMatch(videoId, _library) is { } saved) preview = saved;
        else if (track.Length == 0) preview = await _aiPreparation.PrepareLyricsAsync(videoId, _library, AiPreparationPriority.NextTrack, _aiPreparationMode);
        else preview = await LyricsPreviewService.SearchByNamesAsync(
            track, artist, _library, _aiPreparationMode);

        if (YouTubeLink.TryGetVideoId(_nextVideoUrl) != videoId || token != _nextLyricsToken)
            return "A próxima música mudou durante a verificação. Verifique de novo.";

        _nextRejectedVideoId = null;
        _nextTyped = track.Length > 0 ? (videoId, track, artist) : null;
        _nextLyrics = preview;
        _nextLyricsVideoId = videoId;
        NextLyricsText.Text = preview.Headline + SavedProfileNote(preview) + (preview.Preview.Length > 0 ? "\n\nPrévia da letra:\n" + preview.Preview : "") +
                              (IsLyricsCandidate(preview) ? "\n\n✅ Para usar esta letra, clique em Confirmar letra." : "");

        var text = new System.Text.StringBuilder(preview.Headline + SavedProfileNote(preview));
        if (track.Length > 0) text.Append("\nProcurado: ").Append(track).Append(artist.Length > 0 ? " — " + artist : "");
        if (IsLyricsCandidate(preview)) text.Append("\n\nÉ esta? Toque em ✅ Confirmar letra.");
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
            var order = _aiPreparationMode == AiPreparationMode.Offline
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
    private string ConfirmNextLyrics(bool refreshAfter = true)
    {
        var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        if (videoId is null) return "Não há próxima música preparada.";
        if (_nextLyrics is null || _nextLyricsVideoId != videoId)
            return "Ainda verificando a letra. Espere alguns segundos e toque de novo.";
        var preview = _nextLyrics;
        if (preview.Availability == LyricsAvailability.Library &&
            (string.IsNullOrWhiteSpace(preview.SourceVideoId) ||
             string.Equals(preview.SourceVideoId, videoId, StringComparison.OrdinalIgnoreCase)))
            return "Esta música já tem letra salva. É só tocar.";
        if (!IsLyricsCandidate(preview) || string.IsNullOrWhiteSpace(preview.PlainText))
            return "Não há letra encontrada para confirmar. Digite música e autor e toque em Verificar.";

        var typedTrack = _nextTyped is { } typed && typed.VideoId == videoId ? typed.Track : "";
        var typedArtist = _nextTyped is { } typedBoth && typedBoth.VideoId == videoId ? typedBoth.Artist : "";
        var track = typedTrack.Length > 0 ? typedTrack : preview.FoundTrack;
        var artist = typedTrack.Length > 0 ? typedArtist : preview.FoundArtist;

        var folder = _library.FirstOrDefault(item => string.Equals(item.Name, "Músicas sincronizadas", StringComparison.OrdinalIgnoreCase));
        if (folder is null)
        {
            folder = new LibraryFolder { Name = "Músicas sincronizadas" };
            _library.Add(folder);
            RefreshFolders(folder.Id);
        }
        var video = _library.SelectMany(item => item.Videos).FirstOrDefault(item => !item.IsOffline && item.VideoId == videoId);
        if (video is null)
        {
            video = new LibraryVideo
            {
                VideoId = videoId,
                Url = _nextVideoUrl ?? "",
                Title = string.IsNullOrWhiteSpace(preview.VideoTitle) ? track : preview.VideoTitle
            };
            folder.Videos.Add(video);
        }
        video.TrackName = track;
        video.Artist = artist;
        video.FullLyrics = preview.PlainText;
        video.SavedAt = DateTime.Now;
        video.Cues = preview.Cues.Select(cue => new LyricCue { Seconds = cue.Seconds, Text = cue.Text }).ToList();
        SaveLibrary();
        RefreshLibrarySongs();
        _nextTyped = null;
        if (refreshAfter)
            RefreshNextLyricsPreview(force: true);
        else
        {
            _nextLyrics = LyricsPreviewService.LibraryMatch(videoId, _library);
            _nextLyricsVideoId = videoId;
        }
        AppLog.Info("Letra confirmada para " + videoId + ": " + track + " — " + artist + " (" + video.Cues.Count + " frases)");
        var summary = track + (artist.Length > 0 ? " — " + artist : "");
        StatusText.Text = "Letra confirmada: " + summary + ".";

        return video.Cues.Count > 0
            ? "✅ Letra confirmada e salva: " + summary + " (" + video.Cues.Count + " frases). Ao tocar a próxima, ela roda no telão."
            : "Letra salva só como texto (sem tempos). Ao tocar, ela não roda sozinha.";
    }

    /// <summary>Deixa uma música (pedido ou biblioteca) como próxima, sem janelas no computador.</summary>
    private (bool Ok, string Message) PrepareNextForRemote(string videoId, string label, bool replace)
    {
        label = (label ?? "").Trim();
        if (!string.IsNullOrWhiteSpace(_nextVideoUrl) && !replace)
            return (false, "Já existe uma próxima preparada. Escolha \"Trocar\" para substituí-la.");
        _nextVideoUrl = "https://www.youtube.com/watch?v=" + videoId;
        _nextHint = (videoId, label);
        _nextTyped = null;
        _nextRejectedVideoId = null;
        SaveNextVideoPreference();
        NextTrackText.Text = "Próxima faixa preparada (" + videoId + ")" + (label.Length > 0 ? ": " + label : "") +
                             ". A música atual continua tocando até você selecionar Tocar próxima.";
        PlayNextButton.IsEnabled = true;
        RefreshNextLyricsPreview();
        return (true, "Próxima preparada: " + (label.Length > 0 ? label : videoId) + ".");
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
                lyrics = video.Cues.Count > 0 ? "sync" : !string.IsNullOrWhiteSpace(video.FullLyrics) ? "text" : "none"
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
        var warning = video.Cues.Count == 0 ? " (sem letra com tempos: não vai projetar sozinha)" : "";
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
        var (ok, message) = PrepareNextForRemote(videoId, request.Name, replace: parts.Length > 1 && parts[1] == "1");
        if (ok) RemoveRequest(request);
        return message + (ok && !string.IsNullOrWhiteSpace(request.Group) ? " (pedido de " + request.Group + ")" : "");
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
            var preview = _nextLyricsVideoId == nextId ? _nextLyrics : null;
            var status = preview is null ? "checking" : preview.Availability switch
            {
                LyricsAvailability.Library => preview.CueCount > 0 ? "library" : "library-text",
                LyricsAvailability.Synced => "synced",
                LyricsAvailability.PlainOnly => "plain",
                LyricsAvailability.NotFound => "notfound",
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
                headline = preview?.Headline ?? "🔎 Verificando se tem letra…",
                preview = (preview?.Preview ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries),
                track = typedTrack.Length > 0 ? typedTrack : FirstFilled(preview?.FoundTrack, preview?.GuessTrack),
                artist = typedTrack.Length > 0 ? typedArtist : FirstFilled(preview?.FoundArtist, preview?.GuessArtist),
                canConfirm = preview is not null && IsLyricsCandidate(preview) && _nextRejectedVideoId != nextId,
                rejected = _nextRejectedVideoId == nextId,
                namesRev = _namesRev,
                warning = preview is null ? "" : NextLyricsWarning().Trim(' ', '(', ')')
            };
        }

        var requests = _requests.OrderBy(item => item.ReceivedAt).Take(8).Select(item =>
        {
            var id = YouTubeLink.TryGetVideoId(item.Url);
            var cached = id is null ? null : LyricsPreviewService.Cached(id);
            return new
            {
                id = item.Id,
                name = string.IsNullOrWhiteSpace(item.Name) ? "(sem nome)" : item.Name,
                group = item.Group,
                lyrics = id is null ? "Sem link de vídeo do YouTube" : cached?.Headline ?? "🔎 Verificando se tem letra…"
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
