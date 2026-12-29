using System.Windows;
using System.Windows.Threading;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

// Ao colar/carregar um link: mostra logo se já há letra (biblioteca ou catálogo), separa intérprete e título da música
// e acelera o cadastro de músicas sem letra (colar e limpar, cadastro rápido + marcação por toque).
public partial class MainWindow
{
    private string _currentRawTitle = "";
    private string _currentRawChannel = "";
    private LyricsPreview? _currentCatalogLyrics;
    private string? _currentCatalogLyricsVideoId;
    private int _linkCheckToken;
    private string _urlHintFor = "";
    private DispatcherTimer? _urlHintTimer;
    private string _savedLyricsOptOutVideoId = "";
    private string _savedLyricsRestoredVideoId = "";
    private List<LyricCue> _savedLyricsBeforeOverride = new();
    private bool _savedLyricsToggleUpdating;
    private string _savedLyricsReviewVideoId = "";
    // Cues LRCLIB usados nesta reprodução, distintos de uma ficha salva pelo usuário.
    private string _catalogPlaybackVideoId = "";

    private bool SavedLyricsReviewModeActiveForCurrentVideo =>
        _currentVideo is not null &&
        (!string.IsNullOrWhiteSpace(_savedLyricsReviewVideoId) && string.Equals(_savedLyricsReviewVideoId, _currentVideo.VideoId, StringComparison.Ordinal));

    private bool SavedLyricsOptOutActiveForCurrentVideo =>
        CurrentRecordingLyricsHeld || (_currentVideo is not null &&
        (!string.IsNullOrWhiteSpace(_savedLyricsOptOutVideoId) && string.Equals(_savedLyricsOptOutVideoId, _currentVideo.VideoId, StringComparison.Ordinal)));

    private bool SavedLyricsRestoredActiveForCurrentVideo =>
        _currentVideo is not null &&
        (!string.IsNullOrWhiteSpace(_savedLyricsRestoredVideoId) && string.Equals(_savedLyricsRestoredVideoId, _currentVideo.VideoId, StringComparison.Ordinal)) &&
        _savedLyricsBeforeOverride.Count > 0;

    private void UpdateSavedLyricsToggleForCurrentVideo()
    {
        if (SavedLyricsEnabledBox is null) return;
        if (CurrentRecordingLyricsHeld)
        {
            _savedLyricsToggleUpdating = true;
            try
            {
                SavedLyricsEnabledBox.Visibility = Visibility.Collapsed;
                if (SavedLyricsReviewModeBox is not null) SavedLyricsReviewModeBox.Visibility = Visibility.Collapsed;
            }
            finally { _savedLyricsToggleUpdating = false; }
            return;
        }

        var optedOut = SavedLyricsOptOutActiveForCurrentVideo;
        var savedCount = optedOut || SavedLyricsRestoredActiveForCurrentVideo
            ? _savedLyricsBeforeOverride.Count
            : _cues.Count > 0 ? _cues.Count : _currentVideo?.Cues.Count ?? 0;
        var reviewMode = SavedLyricsReviewModeActiveForCurrentVideo;

        _savedLyricsToggleUpdating = true;
        try
        {
            SavedLyricsEnabledBox.Visibility = savedCount > 0 ? Visibility.Visible : Visibility.Collapsed;
            var catalogSync = _currentVideo is not null &&
                string.Equals(_catalogPlaybackVideoId, _currentVideo.VideoId, StringComparison.Ordinal);
            SavedLyricsEnabledBox.Content = catalogSync
                ? "Usar sincronização do catálogo"
                : "Usar sincronização salva";
            SavedLyricsEnabledBox.IsChecked = savedCount > 0 && !optedOut;
            SavedLyricsEnabledBox.IsEnabled = optedOut
                ? !_lyricsEditorHasUnsavedChanges
                : reviewMode && !_lyricsEditorHasUnsavedChanges;
            SavedLyricsEnabledBox.ToolTip = optedOut
                ? _lyricsEditorHasUnsavedChanges
                    ? "Há um rascunho não salvo. Salve ou descarte esse rascunho para reativar a sincronização salva."
                    : $"Marque para restaurar a sincronização anterior ({savedCount} frases). A ficha original não foi apagada."
                                : reviewMode
                    ? $"Conferência ativa ({savedCount} frases). Você pode suspender esta versão nesta reprodução."
                    : catalogSync
                        ? $"Sincronização reconhecida do catálogo ativa ({savedCount} frases). Marque Conferir / editar somente se precisar corrigir esta versão."
                        : $"Sincronização salva ativa ({savedCount} frases) e protegida. Marque Conferir / editar para liberar a edição.";
            if (SavedLyricsReviewModeBox is not null)
            {
                SavedLyricsReviewModeBox.Visibility = savedCount > 0 && !optedOut ? Visibility.Visible : Visibility.Collapsed;
                SavedLyricsReviewModeBox.IsChecked = reviewMode;
                SavedLyricsReviewModeBox.IsEnabled = savedCount > 0 && (!_lyricsEditorHasUnsavedChanges || reviewMode);
                SavedLyricsReviewModeBox.ToolTip = reviewMode
                    ? "Conferência ativa. Você pode editar em rascunho; o Ao Vivo continua usando os tempos salvos até clicar em Salvar cadastro."
                    : "Marque para liberar a edição e conferir esta letra. A sincronização atual continua ativa durante a revisão.";
            }
        }
        finally
        {
            _savedLyricsToggleUpdating = false;
        }
    }

    private void SavedLyricsReviewMode_Changed(object sender, RoutedEventArgs e)
    {
        if (_savedLyricsToggleUpdating || _currentVideo is null) return;
        var videoId = _currentVideo.VideoId;
        if (string.IsNullOrWhiteSpace(videoId)) return;

        if (SavedLyricsReviewModeBox.IsChecked == true)
        {
            _savedLyricsReviewVideoId = videoId;
            UpdateLyricsEditorAvailability();
            StatusText.Text = _catalogPlaybackVideoId == videoId
                ? "Conferência ativada. Você pode corrigir a sincronização reconhecida do catálogo em rascunho; o Ao Vivo continua usando os tempos atuais até Salvar cadastro."
                : "Conferência ativada. Você pode editar a letra em rascunho; a sincronização salva continua no Ao Vivo até Salvar cadastro.";
            return;
        }

        if (_lyricsEditorHasUnsavedChanges)
        {
            _savedLyricsToggleUpdating = true;
            try { SavedLyricsReviewModeBox.IsChecked = true; }
            finally { _savedLyricsToggleUpdating = false; }
            StatusText.Text = "Há alterações não salvas. Salve ou cancele o rascunho antes de fechar a conferência.";
            return;
        }

        _savedLyricsReviewVideoId = "";
        UpdateLyricsEditorAvailability();
        StatusText.Text = "Conferência encerrada. A sincronização salva voltou a ficar protegida para edição.";
    }

    private async void SavedLyricsEnabled_Changed(object sender, RoutedEventArgs e)
    {
        if (_savedLyricsToggleUpdating || _currentVideo is null || CurrentRecordingLyricsHeld) return;
        var videoId = _currentVideo.VideoId;
        if (string.IsNullOrWhiteSpace(videoId)) return;

        if (SavedLyricsEnabledBox.IsChecked != true)
        {
            if (_lyricsEditorHasUnsavedChanges)
            {
                UpdateSavedLyricsToggleForCurrentVideo();
                StatusText.Text = "Há um rascunho não salvo. Salve ou descarte-o antes de buscar outra sincronização.";
                return;
            }

            if (!SavedLyricsOptOutActiveForCurrentVideo)
            {
                var savedCues = _cues.Count > 0 ? _cues : _currentVideo.Cues;
                if (!HasUsableSavedCues(savedCues))
                {
                    UpdateSavedLyricsToggleForCurrentVideo();
                    return;
                }

                _savedLyricsBeforeOverride = savedCues.Select(CloneLyricCue).ToList();
                _savedLyricsOptOutVideoId = videoId;
                _savedLyricsRestoredVideoId = "";
                _savedLyricsReviewVideoId = "";
            }

            // Suspende somente os tempos usados pelo player. A ficha da Biblioteca/arquivo continua intacta.
            _currentCatalogLyrics = null;
            _currentCatalogLyricsVideoId = null;
            UseCatalogLyricsButton.Visibility = Visibility.Collapsed;
            _cues.Clear();
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            _lastAutomaticCue = -1;
            _manualCueIndex = -1;
            _manualProjectionMode = false;
            SyncLyricsProjectionModeControl();
            PublishProjectionOnly("");
            if (_holyricsEnabled && _holyrics.IsConfigured)
                _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseProjectionAsync());

            UpdateLyricsEditorAvailability();
            UpdateSavedLyricsToggleForCurrentVideo();
            LinkLyricsStatusText.Text = "⏸ Sincronização salva desmarcada nesta sessão. Procurando outra versão…";
            UrlLyricsHintText.Text = LinkLyricsStatusText.Text;
            StatusText.Text = "Letra salva suspensa somente nesta reprodução. A versão original continua preservada.";
            await CheckCurrentVideoLyricsAsync(videoId);
            return;
        }

        if (SavedLyricsOptOutActiveForCurrentVideo)
        {
            if (_lyricsEditorHasUnsavedChanges)
            {
                UpdateSavedLyricsToggleForCurrentVideo();
                StatusText.Text = "Salve ou descarte o rascunho antes de reativar a sincronização salva.";
                return;
            }

            var restoredCues = _savedLyricsBeforeOverride.Select(CloneLyricCue).ToList();
            if (restoredCues.Count == 0)
            {
                UpdateSavedLyricsToggleForCurrentVideo();
                return;
            }

            _savedLyricsOptOutVideoId = "";
            _savedLyricsRestoredVideoId = videoId;
            _savedLyricsReviewVideoId = "";
            _cues.Clear();
            _cues.AddRange(CueTimeline.Normalize(restoredCues));
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            _lastAutomaticCue = -1;
            _manualCueIndex = -1;
            UpdateLyricsEditorAvailability();
            UpdateSavedLyricsToggleForCurrentVideo();

            var activeCue = FindActiveCue(GetPlaybackSeconds());
            _lastAutomaticCue = activeCue;
            if (activeCue >= 0) PublishCueBlock(activeCue);
            else PublishProjectionOnly("");

            StatusText.Text = "Sincronização salva restaurada. A ficha original continua intacta.";
            await CheckCurrentVideoLyricsAsync(videoId);
        }
    }

    // ----- dica de letra enquanto o link é colado -----

    private void YoutubeUrlBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (_urlHintTimer is null)
        {
            _urlHintTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
            _urlHintTimer.Tick += async (_, _) =>
            {
                _urlHintTimer!.Stop();
                await UpdateUrlHintAsync();
            };
        }
        _urlHintTimer.Stop();
        _urlHintTimer.Start();
    }

    private async Task UpdateUrlHintAsync()
    {
        try
        {
            var videoId = YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text);
            if (videoId is null) { UrlLyricsHintText.Text = ""; _urlHintFor = ""; return; }
            if (videoId == _urlHintFor) return;
            _urlHintFor = videoId;
            UrlLyricsHintText.Text = "🔎 IA: verificando biblioteca, cache e catálogo…";
            var preview = await PrepareAiLyricsAsync(videoId, AiPreparationPriority.Background);
            if (YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text) != videoId) return;
            UrlLyricsHintText.Text = preview.Headline;
        }
        catch (Exception ex) { AppLog.Error("Dica de letra do link falhou", ex); UrlLyricsHintText.Text = ""; }
    }

    // ----- nomes: intérprete e título da música -----

    private IEnumerable<string> KnownArtists() =>
        _library.SelectMany(folder => folder.Videos).Select(video => video.Artist)
            .Concat(_history.Select(item => item.Artist))
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase);

    /// <summary>"Intérprete - Música" ou "Música - Intérprete"? Quando não há pistas, o catálogo decide.</summary>
    private async Task RefineNamesAsync(string videoId, ParsedTrack parsed)
    {
        try
        {
            var order = await LyricsPreviewService.ResolveOrderAsync(parsed.PartA, parsed.PartB);
            if (order is not null && _currentVideo?.VideoId == videoId &&
                MusicTrackBox.Text.Trim() == parsed.Track && MusicArtistBox.Text.Trim() == parsed.Artist) // o usuário ainda não mexeu
            {
                var track = order == true ? parsed.PartA : parsed.PartB;
                var artist = order == true ? parsed.PartB : parsed.PartA;
                if (track != parsed.Track || artist != parsed.Artist)
                {
                    MusicTrackBox.Text = track;
                    MusicArtistBox.Text = artist;
                    SetLyricsEditorDirty("Pesquisa refinou título/intérprete no rascunho. Salve no Cadastro de Letras para gravar.");
                }
            }
        }
        catch (Exception ex) { AppLog.Error("Correção dos nomes pelo catálogo falhou", ex); }
        await CheckCurrentVideoLyricsAsync(videoId);
    }

    private async void FixNames_Click(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null) { StatusText.Text = "Carregue primeiro um vídeo."; return; }
        var title = _currentRawTitle;
        var channel = _currentRawChannel;
        if (string.IsNullOrWhiteSpace(title))
        {
            // Vídeo da biblioteca/histórico: o título salvo é "Título — Canal".
            var saved = _currentVideo.Title ?? "";
            var cut = saved.LastIndexOf(" — ", StringComparison.Ordinal);
            title = cut > 0 ? saved[..cut] : saved;
            channel = cut > 0 ? saved[(cut + 3)..] : "";
        }
        var parsed = TrackTitleParser.Parse(title, channel, KnownArtists());
        MusicTrackBox.Text = parsed.Track;
        MusicArtistBox.Text = parsed.Artist;
        SetLyricsEditorDirty("Nomes corrigidos no rascunho. Clique em Salvar cadastro para gravar.");
        StatusText.Text = "Nomes corrigidos no rascunho: " + parsed.Artist + " — " + parsed.Track;
        if (!parsed.Confident) await RefineNamesAsync(_currentVideo.VideoId, parsed);
        else await CheckCurrentVideoLyricsAsync(_currentVideo.VideoId);
    }

    /// <summary>
    /// Adota uma letra LRCLIB sincronizada somente quando o catálogo confirmou título e intérprete.
    /// Os cues entram no mesmo motor temporal do Ao Vivo, sem gravar ou substituir a ficha original.
    /// </summary>
    private bool TryApplyCatalogSynchronizedLyrics(string videoId, LyricsPreview preview)
    {
        if (_currentVideo is null || _currentVideo.VideoId != videoId ||
            SavedLyricsOptOutActiveForCurrentVideo ||
            _currentVideo.Cues.Count > 0 || _cues.Count > 0 ||
            _lyricsEditorHasUnsavedChanges ||
            preview.Availability != LyricsAvailability.Synced ||
            !LyricsPreviewService.HasExactSourceIdentityForVideo(preview, videoId) ||
            !preview.ArtistMatches ||
            !LyricsPreviewService.IsSafeAutomaticMatch(preview, videoId) ||
            string.IsNullOrWhiteSpace(preview.FoundTrack) ||
            preview.Cues.Count < 2 ||
            preview.Cues.Any(cue => !CueTimeline.IsAutomaticProjectionEligible(cue)))
            return false;

        var cues = CueTimeline.Normalize(preview.Cues.Select(CloneLyricCue));
        if (cues.Count < 2 || !HasUsableSavedCues(cues)) return false;

        _currentVideo.Cues = cues.Select(CloneLyricCue).ToList();
        if (string.IsNullOrWhiteSpace(_currentVideo.FullLyrics))
            _currentVideo.FullLyrics = preview.PlainText;
        if (string.IsNullOrWhiteSpace(_currentVideo.TrackName))
            _currentVideo.TrackName = preview.FoundTrack;
        if (string.IsNullOrWhiteSpace(_currentVideo.Artist))
            _currentVideo.Artist = preview.FoundArtist;

        _catalogPlaybackVideoId = videoId;
        _cues.Clear();
        _cues.AddRange(cues);
        _lastAutomaticCue = -1;
        _manualCueIndex = -1;
        _currentCatalogLyrics = null;
        _currentCatalogLyricsVideoId = null;

        // O motor de cues recebe a letra antes da interface secundária; falha no editor
        // nunca pode impedir a projeção automática durante a reprodução.
        try
        {
            CueList.ItemsSource = null;
            CueList.ItemsSource = _cues;
            UseCatalogLyricsButton.Visibility = Visibility.Collapsed;
            var wasLoading = _lyricsEditorLoadingDraft;
            _lyricsEditorLoadingDraft = true;
            try
            {
                if (string.IsNullOrWhiteSpace(ManualLyricsBox.Text))
                    ManualLyricsBox.Text = _currentVideo.FullLyrics ?? "";
                if (string.IsNullOrWhiteSpace(MusicTrackBox.Text))
                    MusicTrackBox.Text = _currentVideo.TrackName;
                if (string.IsNullOrWhiteSpace(MusicArtistBox.Text))
                    MusicArtistBox.Text = _currentVideo.Artist;
            }
            finally { _lyricsEditorLoadingDraft = wasLoading; }

            ResetLyricsEditorDraftFromCurrentVideo();
            ReloadLyricsCardsFromCurrentVideo();
            UpdateSavedLyricsToggleForCurrentVideo();
            UpdateLyricsEditorAvailability();
            SyncLyricsProjectionModeControl();

            var activeCue = FindActiveCue(GetPlaybackSeconds());
            if (_playerReady && _lastPlayerState == 1 && activeCue >= 0)
            {
                _lastAutomaticCue = activeCue;
                PublishCueBlock(activeCue);
            }
            LyricsEditorStatus.Text = "Sincronização reconhecida do catálogo aplicada automaticamente. Confira em Conferir / editar; Salvar cadastro grava sua versão na Biblioteca.";
        }
        catch (Exception editorException)
        {
            AppLog.Error("A sincronização do catálogo foi carregada no motor de projeção, mas o painel de edição não pôde ser atualizado.", editorException);
        }

        AppLog.Info("Sincronização LRCLIB aplicada automaticamente ao Ao Vivo: " +
            videoId + " — " + preview.FoundTrack + " / " + preview.FoundArtist +
            " (" + cues.Count + " frases; sem alterar a ficha salva).");
        return true;
    }

    // ----- já tem letra? -----

    private async Task CheckCurrentVideoLyricsAsync(string videoId)
    {
        var token = ++_linkCheckToken;
        var manualLyricsSnapshot = ManualLyricsBox.Text;
        var targetVideo = _currentVideo;
        try
        {
            _currentCatalogLyrics = null;
            _currentCatalogLyricsVideoId = null;
            UseCatalogLyricsButton.Visibility = Visibility.Collapsed;
            if (_currentVideo is null || _currentVideo.VideoId != videoId) return;
            _urlHintFor = videoId;
            UpdateSavedLyricsToggleForCurrentVideo();
            if (CurrentRecordingLyricsHeld)
            {
                LinkLyricsStatusText.Text = UrlLyricsHintText.Text = RecordingLyricsHoldStore.ReviewMessage;
                if (_aiPreparationMode == AiPreparationMode.Offline || targetVideo is null ||
                    _lyricsEditorHasUnsavedChanges) return;
                var originalFingerprint = RecordingLyricsHoldStore.Fingerprint(targetVideo);
                LinkLyricsStatusText.Text = "Letra suspensa. Pesquisando alternativa para conferência…";
                var recovery = await LyricsPreviewService.SearchHeldRecoveryAsync(videoId, targetVideo);
                if (token != _linkCheckToken || !ReferenceEquals(_currentVideo, targetVideo) ||
                    !CurrentRecordingLyricsHeld || _lyricsEditorHasUnsavedChanges ||
                    RecordingLyricsHoldStore.Fingerprint(targetVideo) != originalFingerprint) return;
                if (KnownReferenceRecovery.For(videoId) is not null)
                    recovery = await RecoverKnownReferenceAsync(videoId, targetVideo, recovery)
                        ?? new LyricsPreview { Availability = LyricsAvailability.NotFound };
                if (token != _linkCheckToken || !ReferenceEquals(_currentVideo, targetVideo) ||
                    !CurrentRecordingLyricsHeld || _lyricsEditorHasUnsavedChanges ||
                    RecordingLyricsHoldStore.Fingerprint(targetVideo) != originalFingerprint) return;
                if (recovery.Availability == LyricsAvailability.PlainOnly && !string.IsNullOrWhiteSpace(recovery.PlainText))
                {
                    _currentCatalogLyrics = recovery;
                    _currentCatalogLyricsVideoId = videoId;
                    UseCatalogLyricsButton.Content = "Conferir letra alternativa (sem tempos)";
                    UseCatalogLyricsButton.Visibility = Visibility.Visible;
                    LinkLyricsStatusText.Text = UrlLyricsHintText.Text =
                        "Alternativa para revisão: " + recovery.FoundTrack + " — " + recovery.FoundArtist +
                        ". A projeção continua suspensa.";
                }
                else LinkLyricsStatusText.Text = UrlLyricsHintText.Text =
                    RecordingLyricsHoldStore.ReviewMessage + " Nenhuma alternativa confirmada.";
                return;
            }

            if (_cues.Count > 0)
            {
                var headline = _cues.Any(cue => !CueTimeline.IsAutomaticProjectionEligible(cue))
                    ? "Cadastro contém tempos provisórios; somente frases elegíveis serão projetadas automaticamente."
                    : "Letra sincronizada já cadastrada (" + _cues.Count + " frases). Conferência por referência exata quando disponível.";
                LinkLyricsStatusText.Text = headline;
                UrlLyricsHintText.Text = headline;
                return;
            }
            var targetFullLyrics = targetVideo?.FullLyrics;
            if (!string.IsNullOrWhiteSpace(targetFullLyrics))
            {
                var profileApplied = await TryApplyValidatedYouTubeProfileAsync(videoId, targetFullLyrics, token);
                if (token != _linkCheckToken ||
                    !ReferenceEquals(_currentVideo, targetVideo) ||
                    !string.Equals(_currentVideo?.VideoId, videoId, StringComparison.Ordinal))
                    return;
                if (profileApplied) return;
            }
            if (!SavedLyricsOptOutActiveForCurrentVideo && !string.IsNullOrWhiteSpace(_currentVideo.FullLyrics))
            {
                var headline = "🟡 Esta música tem a letra em texto, sem tempos. Use ⚡ Cadastro rápido (aba Cadastrar letra) para marcar por toque.";
                LinkLyricsStatusText.Text = headline;
                UrlLyricsHintText.Text = headline;
                return;
            }

            LinkLyricsStatusText.Text = "🔎 IA: procurando letra e perfil exato…";
            UrlLyricsHintText.Text = LinkLyricsStatusText.Text;
            var track = MusicTrackBox.Text.Trim();
            var artist = MusicArtistBox.Text.Trim();
            var preview = track.Length > 0
                ? await LyricsPreviewService.SearchByNamesAsync(track, artist, _library, _aiPreparationMode)
                : await PrepareAiLyricsAsync(videoId, AiPreparationPriority.CurrentPlayback);
            if (token != _linkCheckToken || _currentVideo?.VideoId != videoId) return;

            if (preview.Availability == LyricsAvailability.NotFound &&
                _aiPreparationMode != AiPreparationMode.Offline &&
                _lyricSources.VagalumeKey.Length > 0 &&
                MusicTrackBox.Text.Trim().Length > 0 && MusicArtistBox.Text.Trim().Length > 0)
            {
                LinkLyricsStatusText.Text = "🔎 Procurando o texto no Vagalume…";
                var vagalume = await FetchVagalumeTextAsync(MusicTrackBox.Text.Trim(), MusicArtistBox.Text.Trim());
                if (token != _linkCheckToken || _currentVideo?.VideoId != videoId) return;
                if (vagalume.Found)
                    preview = new LyricsPreview
                    {
                        Availability = LyricsAvailability.PlainOnly,
                        FoundTrack = vagalume.Track,
                        FoundArtist = vagalume.Artist,
                        Preview = LyricsPreviewService.FirstLines(vagalume.Text.Split('\n')),
                        PlainText = vagalume.Text
                    };
            }

            if (targetVideo is not null && KnownReferenceRecovery.For(videoId) is not null &&
                !LyricsPreviewService.IsSafeAutomaticMatch(preview, videoId) &&
                !_lyricsEditorHasUnsavedChanges && _cues.Count == 0 &&
                string.IsNullOrWhiteSpace(targetVideo.FullLyrics))
            {
                var beforeRecovery = RecordingLyricsHoldStore.Fingerprint(targetVideo);
                preview = await RecoverKnownReferenceAsync(videoId, targetVideo, preview)
                    ?? new LyricsPreview { Availability = LyricsAvailability.NotFound };
                if (token != _linkCheckToken || !ReferenceEquals(_currentVideo, targetVideo) ||
                    _lyricsEditorHasUnsavedChanges || _cues.Count != 0 || CurrentRecordingLyricsHeld ||
                    RecordingLyricsHoldStore.Fingerprint(targetVideo) != beforeRecovery) return;
            }

            if ((preview.Availability is LyricsAvailability.Synced or LyricsAvailability.PlainOnly or LyricsAvailability.Library) &&
                !string.IsNullOrWhiteSpace(preview.PlainText))
            {
                var profileApplied = await TryApplyValidatedYouTubeProfileAsync(videoId, preview.PlainText, token);
                if (token != _linkCheckToken ||
                    !ReferenceEquals(_currentVideo, targetVideo) ||
                    !string.Equals(_currentVideo?.VideoId, videoId, StringComparison.Ordinal))
                    return;
                if (profileApplied) return;
            }

            if (targetVideo is not null &&
                TryAutoApplyLiveLyrics(videoId, targetVideo, manualLyricsSnapshot, preview))
            {
                const string autoSaved = "IA: correspondência segura confirmada; letra e sincronização salvas na biblioteca.";
                LinkLyricsStatusText.Text = autoSaved;
                UrlLyricsHintText.Text = autoSaved;
                StatusText.Text = autoSaved;
                PublishAiPreparationMessage(autoSaved);
                return;
            }

            if (preview.Availability == LyricsAvailability.Synced &&
                TryApplyCatalogSynchronizedLyrics(videoId, preview))
            {
                var automaticHeadline = "✅ Sincronização do catálogo carregada automaticamente (" +
                    _cues.Count + " frases). A letra acompanhará o vídeo e será projetada no tempo certo.";
                LinkLyricsStatusText.Text = automaticHeadline;
                UrlLyricsHintText.Text = automaticHeadline;
                StatusText.Text = automaticHeadline + " Use Conferir / editar somente se esta for a versão errada.";
                return;
            }

            var found = preview.Availability is LyricsAvailability.Synced or LyricsAvailability.PlainOnly or LyricsAvailability.Library;
            var lines = preview.Preview.Length > 0 ? "\n" + string.Join(" / ", preview.Preview.Split('\n').Take(3)) : "";
            var requiresReview = LyricsPreviewService.RequiresSyncReviewForVideo(preview, videoId);
            var reviewMessage = requiresReview
                ? LyricsPreviewService.BuildSyncReviewMessage(preview, videoId)
                : "";
            LinkLyricsStatusText.Text = preview.Availability == LyricsAvailability.NotFound
                ? "❌ Não achei a letra no catálogo. Use ⚡ Cadastro rápido na aba Cadastrar letra."
                : (requiresReview ? reviewMessage : preview.Headline) + lines + SavedProfileNote(preview);
            UrlLyricsHintText.Text = requiresReview ? reviewMessage : preview.Headline;
            if (requiresReview) PublishAiPreparationMessage(reviewMessage);
            if (found && !SavedLyricsOptOutActiveForCurrentVideo &&
                string.IsNullOrWhiteSpace(MusicArtistBox.Text) && !string.IsNullOrWhiteSpace(preview.FoundArtist))
            {
                MusicArtistBox.Text = preview.FoundArtist;
                _currentVideo.Artist = preview.FoundArtist;
                UpdateCurrentHistoryMetadata();
                SaveCurrentVideoMetadata();
            }
            if (found)
            {
                _currentCatalogLyrics = preview;
                _currentCatalogLyricsVideoId = videoId;
                UseCatalogLyricsButton.Content = requiresReview
                    ? "⚠ Revisar candidata (NeedsReview)"
                    : preview.Availability switch
                    {
                        LyricsAvailability.Synced => "✅ Usar sincronização de identidade exata",
                        LyricsAvailability.Library => "📚 Usar letra salva na biblioteca",
                        _ => "📝 Usar o texto e marcar por toque"
                    };
                UseCatalogLyricsButton.Visibility = Visibility.Visible;
            }
        }
        catch (Exception ex)
        {
            if (token != _linkCheckToken ||
                !ReferenceEquals(_currentVideo, targetVideo) ||
                !string.Equals(_currentVideo?.VideoId, videoId, StringComparison.Ordinal))
                return;
            AppLog.Error("Verificação de letra do vídeo falhou", ex);
            LinkLyricsStatusText.Text = "⚠ Não foi possível verificar a letra agora.";
        }
    }

    private void UseCatalogLyrics_Click(object sender, RoutedEventArgs e)
    {
        if (_currentVideo is null || _currentCatalogLyrics is not { } found) return;
        if (!string.Equals(_currentCatalogLyricsVideoId, _currentVideo.VideoId, StringComparison.Ordinal))
        {
            _currentCatalogLyrics = null;
            _currentCatalogLyricsVideoId = null;
            UseCatalogLyricsButton.Visibility = Visibility.Collapsed;
            LinkLyricsStatusText.Text = "A candidata pertence a outra faixa e foi descartada. Verifique novamente a música atual.";
            UrlLyricsHintText.Text = LinkLyricsStatusText.Text;
            return;
        }
        UseCatalogLyricsButton.Visibility = Visibility.Collapsed;
        _currentCatalogLyrics = null;
        _currentCatalogLyricsVideoId = null;
        if (!StageLyricsCatalogResult(found.FoundTrack, found.FoundArtist, found.PlainText, found.Cues))
            return;
        var message = found.Cues.Count >= 2
            ? $"Sugestão sincronizada do catálogo preparada ({found.Cues.Count} frases). Ainda não está salva; confira e clique em Salvar cadastro."
            : "Texto importado para o Cadastro de Letras. Confira e marque antes de salvar.";
        LinkLyricsStatusText.Text = message;
        UrlLyricsHintText.Text = message;
        StatusText.Text = message;
    }

    // ----- cadastro rápido de letra -----

    /// <summary>Letra copiada (Ctrl+C) de um site, já limpa; null se o que está copiado não parece uma letra.</summary>
    private static string? ClipboardLyricsOrNull()
    {
        try
        {
            if (!System.Windows.Clipboard.ContainsText()) return null;
            var text = System.Windows.Clipboard.GetText();
            return LyricsTextCleaner.LooksLikeLyrics(text) ? LyricsTextCleaner.Clean(text) : null;
        }
        catch { return null; }
    }

    private void PasteCleanLyrics_Click(object sender, RoutedEventArgs e)
    {
        var text = ClipboardLyricsOrNull();
        if (text is null)
        {
            StatusText.Text = "Não há uma letra copiada. Copie a letra no site (Ctrl+C) e clique de novo.";
            return;
        }
        if (!string.IsNullOrWhiteSpace(ManualLyricsBox.Text) &&
            System.Windows.MessageBox.Show(this, "Substituir a letra que já está na caixa pela letra copiada?", "Colar e limpar letra",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        ManualLyricsBox.Text = text;
        var stanzas = TapSyncPlanner.SplitStanzas(text).Count;
        StatusText.Text = "Letra colada e limpa: " + text.Split('\n').Count(line => line.Trim().Length > 0) + " linhas em " + stanzas + " estrofes. Confira e use ⚡ Cadastro rápido.";
    }

    private async void QuickRegister_Click(object sender, RoutedEventArgs e)
    {
        try { await QuickRegisterAsync(); }
        catch (Exception ex)
        {
            AppLog.Error("Cadastro rápido falhou", ex);
            StatusText.Text = "Cadastro rápido: " + ex.Message;
        }
    }

    private async Task QuickRegisterAsync()
    {
        if (_currentVideo is null)
        {
            StatusText.Text = "Carregue primeiro a música (cole o link na aba Ao vivo).";
            WorkspaceTabs.SelectedIndex = 0;
            return;
        }

        if (string.IsNullOrWhiteSpace(ManualLyricsBox.Text))
        {
            string? text = null;
            if (_currentCatalogLyrics is { } found && !string.IsNullOrWhiteSpace(found.PlainText))
                text = LyricsTextCleaner.Clean(found.PlainText);
            text ??= ClipboardLyricsOrNull();
            if (text is null && _lyricSources.VagalumeKey.Length > 0 && MusicTrackBox.Text.Trim().Length > 0 && MusicArtistBox.Text.Trim().Length > 0)
            {
                StatusText.Text = "🔎 Buscando o texto da letra no Vagalume…";
                var vagalume = await FetchVagalumeTextAsync(MusicTrackBox.Text.Trim(), MusicArtistBox.Text.Trim());
                if (vagalume.Found) text = vagalume.Text;
            }
            if (text is null)
            {
                StatusText.Text = "Ainda sem letra: abri as fontes de pesquisa. Copie a letra (Ctrl+C) e clique de novo em ⚡ Cadastro rápido.";
                await OpenLyricsSourceSearchesAsync(MusicTrackBox.Text.Trim(), MusicArtistBox.Text.Trim());
                return;
            }
            ManualLyricsBox.Text = text;
        }

        WorkspaceTabs.SelectedItem = ManualSyncTab;
        EnsureLyricsEditorDraft();
        if (_lyricsEditorDraft is not null)
        {
            _lyricsEditorDraft.TrackName = MusicTrackBox.Text.Trim();
            _lyricsEditorDraft.Artist = MusicArtistBox.Text.Trim();
            _lyricsEditorDraft.FullLyrics = ManualLyricsBox.Text.Trim();
        }
        BuildLyricsCards_Click(this, new RoutedEventArgs());
        SetLyricsEditorDirty("Cadastro rápido preparado no rascunho. Clique em Salvar cadastro para gravar.");

        await RestartPlaybackFromStartAsync();
        for (var i = 0; i < 24 && !(_isLocalAudioPlaying || _lastPlayerState == 1); i++) await Task.Delay(250);
        TapStart_Click(this, new RoutedEventArgs());
    }

    private async Task RestartPlaybackFromStartAsync()
    {
        if (_isLocalAudioPlaying)
        {
            LocalAudioPlayer.Position = TimeSpan.Zero;
            return;
        }
        if (YoutubePlayer.CoreWebView2 is null) return;
        await YoutubePlayer.CoreWebView2.ExecuteScriptAsync(
            "(function(){if(typeof player==='undefined'||!player||typeof player.seekTo!=='function')return 'x';player.seekTo(0,true);player.playVideo();return 'ok';})()");
        _lastKnownPlaybackSeconds = 0;
    }

    // ----- corrigir os nomes de todas as músicas já salvas -----

    private static bool FixNamePair(string? savedTitle, string track, string artist, List<string> known, out string newTrack, out string newArtist)
    {
        newTrack = track;
        newArtist = artist;
        // O título salvo é "Título do vídeo — Canal".
        var title = savedTitle ?? "";
        var cut = title.LastIndexOf(" — ", StringComparison.Ordinal);
        var rawTitle = cut > 0 ? title[..cut] : title;
        var channel = cut > 0 ? title[(cut + 3)..] : "";

        if (TrackTitleParser.LooksUncorrected(track, rawTitle))
        {
            var parsed = TrackTitleParser.Parse(rawTitle, channel, known);
            var normalizedArtist = LyricsPreviewService.Normalize(artist);
            var artistUntouched = normalizedArtist.Length == 0 ||
                                  normalizedArtist == LyricsPreviewService.Normalize(channel) ||
                                  normalizedArtist == LyricsPreviewService.Normalize(TrackTitleParser.CleanChannel(channel));
            if (parsed.Track.Length == 0 || (!parsed.Confident && !artistUntouched)) return false; // não adivinha por cima do que foi digitado
            newTrack = parsed.Track;
            newArtist = parsed.Artist.Length > 0 ? parsed.Artist : artist;
        }
        else
        {
            newTrack = LyricsPreviewService.CleanTitle(track);
            newArtist = LyricsPreviewService.CleanTitle(artist);
            if (newTrack.Length == 0) newTrack = track;
        }
        return newTrack != track || newArtist != artist;
    }

    private void FixAllNames_Click(object sender, RoutedEventArgs e)
    {
        if (System.Windows.MessageBox.Show(this,
                "Corrigir o intérprete e o título de TODAS as músicas da biblioteca e do histórico?\n\n" +
                "O programa tira Playback, Legendado, Ao Vivo, \"um tom abaixo\" etc. e coloca cada nome no seu campo. " +
                "Nomes que você já digitou certinho são mantidos.",
                "Corrigir nomes", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        var known = KnownArtists().ToList();
        var changedLibrary = 0;
        foreach (var video in _library.SelectMany(folder => folder.Videos).Where(video => !video.IsOffline))
        {
            if (!FixNamePair(video.Title, video.TrackName, video.Artist, known, out var track, out var artist)) continue;
            video.TrackName = track;
            video.Artist = artist;
            changedLibrary++;
        }
        var changedHistory = 0;
        foreach (var item in _history)
        {
            if (!FixNamePair(item.Title, item.TrackName, item.Artist, known, out var track, out var artist)) continue;
            item.TrackName = track;
            item.Artist = artist;
            changedHistory++;
        }
        if (changedLibrary > 0) { SaveLibrary(); RefreshLibrarySongs(); }
        if (changedHistory > 0) { SaveHistory(); RefreshHistory(); }
        if (_currentVideo is not null)
        {
            MusicTrackBox.Text = _currentVideo.TrackName;
            MusicArtistBox.Text = _currentVideo.Artist;
        }
        StatusText.Text = "Nomes corrigidos: " + changedLibrary + " na biblioteca e " + changedHistory + " no histórico.";
    }
}
