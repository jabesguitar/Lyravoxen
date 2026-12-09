using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly AiPreparationCoordinator _aiPreparation = new(
        workerCount: HardwareCapabilityService.GetRecommendedAiWorkerCount(HardwareCapabilityService.GetLocalProfile()));
    private AiPreparationMode _aiPreparationMode = AiPreparationMode.Hybrid;
    private System.Windows.Controls.ComboBox? _aiPreparationModeSelector;
    private TextBlock? _aiPreparationStatusText;
    private string _lastValidatedSourceProbeKey = "";
    private string _lastAiPreparationMessage = "IA em modo híbrido: prioriza a biblioteca e usa a rede quando necessário.";

    private void InitializeAiPreparationIntegration()
    {
        _aiPreparationMode = AiPreparationModeStore.Load();
        _aiPreparation.StatusChanged += AiPreparation_StatusChanged;
    }

    private void AttachAiPreparationControls(System.Windows.Controls.ComboBox selector, TextBlock status)
    {
        _aiPreparationModeSelector = selector;
        _aiPreparationStatusText = status;
        selector.SelectedIndex = _aiPreparationMode switch
        {
            AiPreparationMode.Offline => 0,
            AiPreparationMode.Online => 2,
            _ => 1
        };
        selector.SelectionChanged += AiPreparationMode_Changed;
        status.Text = _lastAiPreparationMessage;
    }

    private void AiPreparationMode_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_aiPreparationModeSelector is null) return;
        _aiPreparationMode = _aiPreparationModeSelector.SelectedIndex switch
        {
            0 => AiPreparationMode.Offline,
            2 => AiPreparationMode.Online,
            _ => AiPreparationMode.Hybrid
        };
        try
        {
            AiPreparationModeStore.Save(_aiPreparationMode);
            _lastAiPreparationMessage = _aiPreparationMode switch
            {
                AiPreparationMode.Offline => "Modo OFFLINE: somente biblioteca, cache e perfis locais; nenhuma busca externa será iniciada.",
                AiPreparationMode.Online => "Modo ONLINE: descoberta externa permitida; perfis locais validados continuam tendo prioridade.",
                _ => "Modo HÍBRIDO: biblioteca e cache primeiro; consulta online quando necessário."
            };
            PublishAiPreparationMessage(_lastAiPreparationMessage);
        }
        catch (Exception ex)
        {
            AppLog.Error("Não foi possível salvar o modo de preparação IA.", ex);
            PublishAiPreparationMessage("Não foi possível salvar o modo da IA: " + ex.Message);
        }
    }

    private void AiPreparation_StatusChanged(object? sender, AiPreparationStatusChangedEventArgs e)
    {
        if (!Dispatcher.CheckAccess())
        {
            _ = Dispatcher.BeginInvoke(new Action(() => AiPreparation_StatusChanged(sender, e)));
            return;
        }

        var status = e.Status;
        // O feed atual mede descoberta/preparação de letras, não validação acústica final.
        // Publica o estado real no celular, mas nunca libera projeção a partir de Lyrics Ready.
        var remoteStage = status.Stage switch
        {
            AiPreparationStage.Received or AiPreparationStage.Queued => "queued",
            AiPreparationStage.Identifying => "identifying",
            AiPreparationStage.LookingUpProfile => "looking_up_profile",
            AiPreparationStage.FindingLyrics => "finding_lyrics",
            AiPreparationStage.Aligning => "aligning",
            AiPreparationStage.Saving => "saving",
            AiPreparationStage.SavingProfile or AiPreparationStage.NeedsReview => "needs_review",
            AiPreparationStage.Failed => "failed",
            AiPreparationStage.Cancelled => "cancelled",
            AiPreparationStage.Ready => "awaiting_validation",
            _ => "preparing"
        };
        var remoteCode = status.Stage == AiPreparationStage.Ready
            ? "lyrics_ready_requires_validated_sync_profile"
            : "preparation_" + status.Stage.ToString().ToLowerInvariant();
        var isCurrentLocalAudio = _currentVideo is not null &&
            !string.IsNullOrWhiteSpace(_currentVideo.LocalPath) &&
            string.Equals(status.VideoId, GetCurrentAiPreparationIdentity(), StringComparison.OrdinalIgnoreCase);
        var isCurrentRemoteSession =
            (status.Priority == AiPreparationPriority.CurrentPlayback &&
             string.Equals(status.VideoId, GetCurrentAiPreparationIdentity(), StringComparison.OrdinalIgnoreCase)) ||
            isCurrentLocalAudio;
        if (isCurrentRemoteSession)
        {
            PublishRemoteAiSyncStatus(new RemoteAiSyncStatusSnapshot(
                status.VideoId, status.JobKey, remoteStage, 0, 0, remoteCode, false));
        }
        if (status.Mode != _aiPreparationMode && !isCurrentLocalAudio) return;

        var stage = status.Stage switch
        {
            AiPreparationStage.Received => "Recebida",
            AiPreparationStage.Queued => "Na fila inteligente",
            AiPreparationStage.Identifying => "Identificando música",
            AiPreparationStage.LookingUpProfile => "Consultando perfis locais",
            AiPreparationStage.FindingLyrics => "Procurando letra",
            AiPreparationStage.Aligning => "Sincronizando palavras",
            AiPreparationStage.Saving => "Salvando preparação",
            AiPreparationStage.SavingProfile => "Salvando perfil para revisão",
            AiPreparationStage.Ready => "Preparação disponível",
            AiPreparationStage.NeedsReview => "Precisa de revisão",
            AiPreparationStage.Failed => "Falha na preparação",
            AiPreparationStage.Cancelled => "Cancelada",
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
        PublishAiPreparationMessage(message);

        if (status.Priority == AiPreparationPriority.CurrentPlayback &&
            string.Equals(status.VideoId, GetCurrentAiPreparationIdentity(), StringComparison.OrdinalIgnoreCase))
        {
            LinkLyricsStatusText.Text = message;
            UrlLyricsHintText.Text = message;
        }

        if (status.Priority == AiPreparationPriority.NextTrack &&
            string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), status.VideoId, StringComparison.OrdinalIgnoreCase))
            NextLyricsText.Text = message;

        if (status.Priority == AiPreparationPriority.Request)
            RefreshRequestsWindow();
    }

    private void PublishAiPreparationMessage(string message)
    {
        _lastAiPreparationMessage = message;
        if (_aiPreparationStatusText is not null)
            _aiPreparationStatusText.Text = message;
        if (LyricsEditorStatus is not null)
            LyricsEditorStatus.Text = message;
    }

    private Task<LyricsPreview> PrepareAiLyricsAsync(
        string videoId, AiPreparationPriority priority, bool force = false,
        CancellationToken cancellationToken = default)
    {
        var snapshot = _library.ToList();
        if (_currentVideo is { } current &&
            string.Equals(current.VideoId, videoId, StringComparison.Ordinal) &&
            !snapshot.SelectMany(folder => folder.Videos).Any(video => video.VideoId == videoId))
        {
            snapshot.Add(new LibraryFolder
            {
                Name = "Sessão atual",
                Videos = new List<LibraryVideo> { current }
            });
        }
        return _aiPreparation.PrepareLyricsAsync(
            videoId, snapshot, priority, _aiPreparationMode, force, cancellationToken);
    }

    private string GetCurrentAiPreparationIdentity()
    {
        if (_currentVideo is null) return "";
        if (!string.IsNullOrWhiteSpace(_currentVideo.VideoId)) return _currentVideo.VideoId;
        if (!string.IsNullOrWhiteSpace(_currentVideo.LocalPath))
            return "local:" + Path.GetFullPath(_currentVideo.LocalPath);
        return string.IsNullOrWhiteSpace(_currentVideo.AudioContentHash)
            ? "" : "local:" + _currentVideo.AudioContentHash;
    }

    private async Task<bool> TryApplyValidatedYouTubeProfileAsync(
        string videoId, string lyricsText, int requestToken)
    {
        if (_currentVideo is null || _currentVideo.VideoId != videoId ||
            string.IsNullOrWhiteSpace(lyricsText) || _cues.Count > 0 ||
            !double.IsFinite(_playerDurationSeconds) || _playerDurationSeconds <= 0)
            return false;

        var sourceVideoId = YouTubeLink.TryGetVideoId(_currentVideo.Url);
        if (!string.Equals(sourceVideoId, videoId, StringComparison.Ordinal))
        {
            var typedSourceId = YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text);
            sourceVideoId = string.Equals(typedSourceId, videoId, StringComparison.Ordinal)
                ? typedSourceId : null;
        }
        if (sourceVideoId is null) return false;

        var compositionKey = SyncProfileStore.BuildCompositionKey(
            MusicTrackBox.Text, MusicArtistBox.Text, _currentVideo.Composer);
        var lyricsRevision = SyncProfileStore.ComputeLyricsRevision(lyricsText);
        if (compositionKey.Length == 0 || lyricsRevision.Length == 0) return false;

        var profile = await SyncProfileStore.FindBestExactSourceVideoAsync(
            SyncProfileStore.DefaultDirectory, compositionKey, sourceVideoId,
            _playerDurationSeconds, lyricsRevision);
        if (requestToken != _linkCheckToken || _currentVideo?.VideoId != videoId ||
            _cues.Count > 0 || profile is null)
            return false;
        if (!ValidatedSyncProfileApplicator.TryCreatePhraseCuesForSourceVideo(
                profile, compositionKey, sourceVideoId, _playerDurationSeconds,
                lyricsRevision, out var exactCues))
            return false;

        _currentVideo.FullLyrics = lyricsText;
        ManualLyricsBox.Text = lyricsText;
        SaveLibrary();
        _activeWordCues = profile.Words.OrderBy(word => word.StartSeconds).ToList();
        _cues.Clear();
        _cues.AddRange(exactCues);
        CueList.ItemsSource = null;
        CueList.ItemsSource = _cues;
        _lastAutomaticCue = -1;
        PersistCurrentCues();
        await EnsureHolyricsWordSlidesAsync();
        PublishRemoteAiSyncStatus(new RemoteAiSyncStatusSnapshot(
            videoId, lyricsRevision, "ready", 100, 100, "validated_exact_source_video", true));
        UseCatalogLyricsButton.Visibility = Visibility.Collapsed;

        const string applied = "Perfil IA Validated exato recuperado pelo mesmo vídeo, duração e revisão da letra. Sincronização preservada.";
        LinkLyricsStatusText.Text = applied;
        UrlLyricsHintText.Text = applied;
        StatusText.Text = applied;
        PublishAiPreparationMessage(applied);
        AppLog.Info("[IA source ID] Perfil Validated exato aplicado ao vídeo " + sourceVideoId);
        return true;
    }

    private async Task TryApplyCurrentValidatedProfileWhenDurationKnownAsync()
    {
        var video = _currentVideo;
        if (video is null || _cues.Count > 0 || !double.IsFinite(_playerDurationSeconds) || _playerDurationSeconds <= 0)
            return;
        var lyrics = string.IsNullOrWhiteSpace(video.FullLyrics) ? ManualLyricsBox.Text : video.FullLyrics;
        if (string.IsNullOrWhiteSpace(lyrics)) return;
        var videoId = video.VideoId;
        var sourceVideoId = YouTubeLink.TryGetVideoId(video.Url);
        if (!string.Equals(sourceVideoId, videoId, StringComparison.Ordinal))
            sourceVideoId = YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text);
        if (sourceVideoId is null || !string.Equals(sourceVideoId, videoId, StringComparison.Ordinal)) return;
        var revision = SyncProfileStore.ComputeLyricsRevision(lyrics);
        var probeKey = _linkCheckToken.ToString(CultureInfo.InvariantCulture) + "|" + sourceVideoId + "|" +
            Math.Round(_playerDurationSeconds, 1).ToString("0.0", CultureInfo.InvariantCulture) + "|" + revision;
        if (string.Equals(probeKey, _lastValidatedSourceProbeKey, StringComparison.Ordinal)) return;
        _lastValidatedSourceProbeKey = probeKey;
        try { await TryApplyValidatedYouTubeProfileAsync(videoId, lyrics, _linkCheckToken); }
        catch (Exception ex) { AppLog.Error("[IA source ID] Falha ao revalidar perfil após receber a duração do vídeo.", ex); }
    }

    private async Task PrepareLocalAudioProfileAsync(LibraryVideo video)
    {
        try
        {
            var previousAudioHash = video.AudioContentHash;
            var previousArrangementHash = video.ArrangementHash;
            var previousArrangementFeatures = video.ArrangementFeatures;
            var preparation = await _aiPreparation.PrepareLocalAudioAsync(
                video, AiPreparationPriority.CurrentPlayback);
            if (!string.Equals(previousAudioHash, video.AudioContentHash, StringComparison.Ordinal) ||
                !string.Equals(previousArrangementHash, video.ArrangementHash, StringComparison.Ordinal) ||
                !string.Equals(previousArrangementFeatures, video.ArrangementFeatures, StringComparison.Ordinal))
                SaveLibrary();

            if (!ReferenceEquals(_currentVideo, video)) return;
            var profile = preparation.ExactValidatedProfile;
            if (profile is not null &&
                ValidatedSyncProfileApplicator.TryCreatePhraseCues(
                    profile, preparation.CompositionKey, preparation.AudioFingerprint,
                    preparation.LyricsRevision, out var exactCues))
            {
                // Perfil exato pode enriquecer a projeção palavra a palavra sem substituir tempos já salvos.
                _activeWordCues = profile.Words
                    .Where(word => word is not null && word.IsValid)
                    .OrderBy(word => word.StartSeconds)
                    .ToList();
                await EnsureHolyricsWordSlidesAsync();
                PublishRemoteAiSyncStatus(new RemoteAiSyncStatusSnapshot(
                    preparation.AudioFingerprint, preparation.LyricsRevision,
                    "ready", 100, 100, "validated_exact_local_audio_profile", true));

                if (_cues.Count == 0 && (video.Cues?.Count ?? 0) == 0)
                {
                    _cues.AddRange(exactCues);
                    CueList.ItemsSource = null;
                    CueList.ItemsSource = _cues;
                    PersistCurrentCues();
                    if (_isLocalAudioPlaying) ProcessAudioCue();
                    PublishAiPreparationMessage("IA OFFLINE: perfil Validated exato aplicado à gravação; " +
                        profile.Words.Count + " palavras convertidas em " + exactCues.Count + " blocos.");
                    AppLog.Info("[IA local] Perfil Validated exato aplicado ao áudio local " + preparation.AudioFingerprint);
                }
                else
                {
                    PublishAiPreparationMessage("IA OFFLINE: perfil Validated exato encontrado. Os tempos de frase existentes foram preservados; a projeção por palavra foi habilitada.");
                    AppLog.Info("[IA local] Perfil Validated exato encontrado; tempos de frase preservados para " + preparation.AudioFingerprint);
                }
                return;
            }

            if (preparation.ArrangementCandidates.Count > 0)
                PublishAiPreparationMessage("IA OFFLINE: encontrados " + preparation.ArrangementCandidates.Count +
                    " perfil(is) de arranjo semelhante. Nenhum foi aplicado sem revisão e identidade exata.");
            else
                PublishAiPreparationMessage("IA OFFLINE: " + preparation.Candidates.Count +
                    " perfil(is) candidato(s); nenhum corresponde exatamente ao áudio e à letra atuais.");
        }
        catch (Exception ex)
        {
            AppLog.Error("[IA local] Falha ao consultar perfis da gravação.", ex);
            PublishAiPreparationMessage("IA OFFLINE: não foi possível consultar os perfis locais desta gravação.");
        }
    }
    private bool TryAutoApplyLiveLyrics(
        string videoId, LibraryVideo targetVideo, string manualLyricsSnapshot, LyricsPreview preview)
    {
        if (!LyricsPreviewService.IsSafeAutomaticMatch(preview, videoId) ||
            !ReferenceEquals(_currentVideo, targetVideo) ||
            !string.Equals(targetVideo.VideoId, videoId, StringComparison.Ordinal) ||
            !string.IsNullOrWhiteSpace(manualLyricsSnapshot) ||
            !string.IsNullOrWhiteSpace(ManualLyricsBox.Text) ||
            !string.IsNullOrWhiteSpace(targetVideo.FullLyrics) ||
            (targetVideo.Cues?.Count ?? 0) > 0 || _cues.Count > 0 ||
            _lyricsEditorHasUnsavedChanges)
            return false;

        var saved = SaveAutomaticLyricsPreview(videoId, targetVideo.Url ?? "", preview, targetVideo);
        if (saved is null) return false;
        ManualLyricsBox.Text = saved.FullLyrics;
        _cues.Clear();
        _cues.AddRange(CueTimeline.Normalize(saved.Cues));
        CueList.ItemsSource = null;
        CueList.ItemsSource = _cues;
        _lastAutomaticCue = -1;
        ResetLyricsEditorDraftFromCurrentVideo();
        ReloadLyricsCardsFromCurrentVideo();
        UpdateLyricsEditorAvailability();
        UpdateSavedLyricsToggleForCurrentVideo();
        SyncLyricsProjectionModeControl();
        return true;
    }

    private LibraryVideo? SaveAutomaticLyricsPreview(
        string videoId, string url, LyricsPreview preview, LibraryVideo? targetVideo = null)
    {
        if (!LyricsPreviewService.IsSafeAutomaticMatch(preview, videoId) ||
            string.IsNullOrWhiteSpace(preview.PlainText) || preview.Cues.Count < 2)
            return null;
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
        if (string.IsNullOrWhiteSpace(video.TrackName))
        {
            var trackName = ReferenceEquals(video, _currentVideo) && !string.IsNullOrWhiteSpace(MusicTrackBox.Text)
                ? MusicTrackBox.Text.Trim() : preview.FoundTrack;
            if (!string.IsNullOrWhiteSpace(trackName)) video.TrackName = trackName;
        }
        if (string.IsNullOrWhiteSpace(video.Artist))
        {
            var artistName = ReferenceEquals(video, _currentVideo) && !string.IsNullOrWhiteSpace(MusicArtistBox.Text)
                ? MusicArtistBox.Text.Trim() : preview.FoundArtist;
            if (!string.IsNullOrWhiteSpace(artistName)) video.Artist = artistName;
        }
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

    private static string SavedProfileNote(LyricsPreview preview) =>
        preview.SavedProfileCandidates.Count == 0
            ? ""
            : "\n\n🧠 Existem " + preview.SavedProfileCandidates.Count +
              " perfil(is) local(is) desta composição. A gravação/arranjo precisa ser confirmado antes de aplicar os tempos.";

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

}
