using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly AiPreparationCoordinator _aiPreparation = new();
    private AiPreparationMode _aiPreparationMode = AiPreparationMode.Hybrid;
    private readonly HashSet<GeminiPreparationKey> _geminiPrefetchAttempts = new();
    private bool _geminiAutomaticUnavailable;
    private System.Windows.Controls.ComboBox? _aiPreparationModeSelector;
    private TextBlock? _aiPreparationStatusText;
    // V170: bounded gate.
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
        if (_aiPreparationMode == AiPreparationMode.Offline)
        {
            _aiPreparation.PlaybackAlignment.CancelAll(); StopGospelDiscovery();
            _geminiCurrentWork?.Cancel();
        }
        try
        {
            AiPreparationModeStore.Save(_aiPreparationMode);
            UpdatePreparationIndicator();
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
        if (RecordingLyricsHoldStore.Shared.IsHeld(status.VideoId)) return;
        var isCurrentLocalAudio = _currentVideo is not null &&
            !string.IsNullOrWhiteSpace(_currentVideo.LocalPath) &&
            string.Equals(status.VideoId, GetCurrentAiPreparationIdentity(), StringComparison.OrdinalIgnoreCase);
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
        if (status.Priority == AiPreparationPriority.CurrentPlayback || _geminiCurrentWork is null)
            PublishAiPreparationMessage(message);

        if (status.Priority == AiPreparationPriority.CurrentPlayback &&
            string.Equals(status.VideoId, GetCurrentAiPreparationIdentity(), StringComparison.Ordinal))
        {
            LinkLyricsStatusText.Text = message;
            UrlLyricsHintText.Text = message;
        }

        if (status.Priority == AiPreparationPriority.NextTrack &&
            string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), status.VideoId, StringComparison.Ordinal))
        {
            NextLyricsText.Visibility = Visibility.Visible;
            NextLyricsText.Text = message;
        }

        UpdatePreparationIndicator();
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

    // The existing IA control is a view of the preparation state, not of a specific provider.
    private void UpdatePreparationIndicator()
    {
        if (GeminiProgressText is null || GeminiProgressBar is null || GeminiLiveSyncButton is null) return;
        var liveId = _isLoadingVideo && !string.IsNullOrWhiteSpace(_geminiPreparationVideoId)
            ? _geminiPreparationVideoId : GetCurrentAiPreparationIdentity();
        var nextId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
        var status = _aiPreparation.StatusFeed.SelectIndicator(item =>
            !RecordingLyricsHoldStore.Shared.IsHeld(item.VideoId) &&
            (item.Mode == _aiPreparationMode ||
             (item.Mode == AiPreparationMode.Offline && _currentVideo is { LocalPath: not null } &&
              string.Equals(item.VideoId, liveId, StringComparison.Ordinal))) &&
            (item.Priority switch
            {
                AiPreparationPriority.CurrentPlayback => string.Equals(item.VideoId, liveId, StringComparison.Ordinal),
                AiPreparationPriority.NextTrack => string.Equals(item.VideoId, nextId, StringComparison.Ordinal),
                AiPreparationPriority.Request => _requests.Any(request =>
                    string.Equals(YouTubeLink.TryGetVideoId(request.Url), item.VideoId, StringComparison.Ordinal)),
                _ => false
            }));
        if (status is null)
        {
            GeminiProgressText.Visibility = Visibility.Collapsed;
            GeminiProgressBar.Visibility = Visibility.Hidden;
            GeminiLiveSyncButton.ToolTip = "IA musical · clique para abrir ações e configurações.";
            return;
        }
        var source = status.Priority switch
        {
            AiPreparationPriority.CurrentPlayback => "Ao Vivo",
            AiPreparationPriority.NextTrack => "Próxima Música",
            _ => "Pedidos (em segundo plano)"
        };
        var stage = status.Stage switch
        {
            AiPreparationStage.Received or AiPreparationStage.Queued => "Na fila",
            AiPreparationStage.Identifying => "Identificando música",
            AiPreparationStage.LookingUpProfile => "Consultando biblioteca",
            AiPreparationStage.FindingLyrics => "Procurando letra",
            AiPreparationStage.Aligning => "Alinhando música",
            AiPreparationStage.Saving or AiPreparationStage.SavingProfile => "Salvando preparação",
            AiPreparationStage.Ready => status.IsAlignment ? "Sincronização pronta" : "Preparação disponível",
            AiPreparationStage.NeedsReview => "Verificando / requer evidência",
            AiPreparationStage.Failed => "Preparação indisponível",
            AiPreparationStage.Cancelled => "Preparação cancelada",
            _ => "Preparando"
        };
        var label = "IA · " + source + " · " + stage;
        if (!string.Equals(GeminiProgressText.Text, label, StringComparison.Ordinal))
            GeminiProgressText.Text = label;
        GeminiProgressText.Visibility = Visibility.Visible;
        // Queued means waiting, not processing.
        GeminiProgressBar.Visibility = !status.IsTerminal &&
            status.Stage is not (AiPreparationStage.Received or AiPreparationStage.Queued)
            ? Visibility.Visible : Visibility.Hidden;
        var title = status.Priority switch
        {
            AiPreparationPriority.CurrentPlayback when
                string.Equals(_currentVideo?.VideoId, status.VideoId, StringComparison.Ordinal) => _currentVideo?.Title,
            AiPreparationPriority.NextTrack when _nextHint is { } hint &&
                string.Equals(hint.VideoId, status.VideoId, StringComparison.Ordinal) => hint.Label,
            AiPreparationPriority.Request => _requests.FirstOrDefault(request =>
                string.Equals(YouTubeLink.TryGetVideoId(request.Url), status.VideoId, StringComparison.Ordinal))?.Name,
            _ => null
        };
        GeminiLiveSyncButton.ToolTip = label + " — " +
            (string.IsNullOrWhiteSpace(title) ? status.VideoId : title) +
            (string.IsNullOrWhiteSpace(status.Message) ? "" : " — " + status.Message);
    }

    private async Task<LyricsPreview> PrepareAiLyricsAsync(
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
        var result = await _aiPreparation.PrepareLyricsAsync(
            videoId, snapshot, priority, _aiPreparationMode, force, cancellationToken);
        if (!cancellationToken.IsCancellationRequested)
            QueueAutomaticMusic(videoId,result,snapshot,priority);
        return result;
    }


    private static List<string> GeminiLyricLines(string lyrics) =>
        lyrics.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n')
            .Select(line => line.Trim()).Where(line => line.Length > 0).ToList();

    private bool IsGeminiPreparationRelevant(string videoId) =>
        string.Equals(_currentVideo?.VideoId, videoId, StringComparison.Ordinal) ||
        string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), videoId, StringComparison.Ordinal) ||
        _requests.Any(request => string.Equals(YouTubeLink.TryGetVideoId(request.Url), videoId, StringComparison.Ordinal));

    private bool CanRunGeminiPreparation(string videoId, bool automatic) =>
        !RecordingLyricsHoldStore.Shared.IsHeld(videoId) &&
        _aiPreparationMode != AiPreparationMode.Offline &&
        (!automatic || (_geminiAutoSyncEnabled && !_geminiAutomaticUnavailable)) &&
        IsGeminiPreparationRelevant(videoId);

    // Same alignment engine for Live, Next and Requests. Background work produces
    // only a candidate; it never writes the current video, cues or projection.
    private async Task<GeminiPlaybackCandidate?> BuildGeminiPlaybackCandidateAsync(
        string videoId, string url, string track, string artist, IReadOnlyList<string> lines,
        IReadOnlyList<LyricCue> independent, string apiKey, bool automatic,
        CancellationToken token, Action<string>? progress = null)
    {
        token.ThrowIfCancellationRequested();
        if (!CanRunGeminiPreparation(videoId, automatic) ||
            !string.Equals(YouTubeLink.TryGetVideoId(url), videoId, StringComparison.Ordinal)) return null;
        progress?.Invoke("Procurando referência vocal sincronizada.");
        var sung = await FindSungReferenceAsync(track, artist, videoId, token);
        token.ThrowIfCancellationRequested();
        if (!CanRunGeminiPreparation(videoId, automatic) || sung is null ||
            string.IsNullOrWhiteSpace(sung.VideoId) || string.IsNullOrWhiteSpace(sung.Url)) return null;

        try
        {
            progress?.Invoke("Comparando referência vocal e playback.");
            var model = await GeminiLyricsService.FindAvailableFlashModelAsync(apiKey, token);
            token.ThrowIfCancellationRequested();
            if (!CanRunGeminiPreparation(videoId, automatic)) return null;
            var service = new GeminiLyricsService(apiKey, model);
            var candidate = await service.AlignPlaybackAsync(videoId, url, sung.VideoId, sung.Url,
                track, artist, lines, independent, token);
            token.ThrowIfCancellationRequested();
            return CanRunGeminiPreparation(videoId, automatic) ? candidate : null;
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("HTTP 403", StringComparison.Ordinal) ||
            ex.Message.Contains("HTTP 429", StringComparison.Ordinal))
        {
            // Do not repeatedly consume unavailable/exhausted provider quota.
            _geminiAutomaticUnavailable = true;
            throw;
        }
    }

    private void QueueGeminiPreparation(string videoId, LyricsPreview preview, AiPreparationPriority priority)
    {
        // Shared prefetch for requests and next, even with cached text/partial cues
        // or the optional cloud alignment provider disabled.
        QueueAutomaticMusic(videoId,preview,_library,priority);
        QueueSavedTimelineAudit(videoId, preview, priority);
        _geminiAutomaticUnavailable = true;
        // Gemini removido: encaminha Próxima Música e Pedidos ativos para o motor local rápido (1 por vez).
        if (_aiPreparationMode != AiPreparationMode.Offline && !string.IsNullOrWhiteSpace(videoId))
        {
            var prioRank = priority == AiPreparationPriority.CurrentPlayback ? 0
                : priority == AiPreparationPriority.NextTrack ? 1 : 2;
            var isExpiredRequestOnly = priority == AiPreparationPriority.Request &&
                !_queue.Any(item => string.Equals(item.VideoId, videoId, StringComparison.Ordinal)) &&
                !_requests.Any(r =>
                    string.Equals(YouTubeLink.TryGetVideoId(r.Url), videoId, StringComparison.Ordinal) &&
                    FastLookaheadSyncService.IsEligibleForBackgroundRequestPreparation(r.ReceivedAt, DateTime.Today));
            if (!isExpiredRequestOnly)
            {
                var trackName = !string.IsNullOrWhiteSpace(preview.FoundTrack) ? preview.FoundTrack : preview.GuessTrack;
                var artistName = !string.IsNullOrWhiteSpace(preview.FoundArtist) ? preview.FoundArtist : preview.GuessArtist;
                if (!string.IsNullOrWhiteSpace(trackName))
                    EnqueueFastLookaheadP35(videoId, trackName, artistName ?? "", 0, prioRank);
            }
        }
        return;

        var exactLocal = preview.Availability == LyricsAvailability.Library &&
            LyricsPreviewService.HasExactSourceIdentityForVideo(preview, videoId);
        if (exactLocal && LyricsPreviewService.IsExactSavedTimelineForVideo(preview, videoId)) return;
        var track = string.IsNullOrWhiteSpace(preview.FoundTrack) ? preview.GuessTrack : preview.FoundTrack;
        var artist = string.IsNullOrWhiteSpace(preview.FoundArtist) ? preview.GuessArtist : preview.FoundArtist;
        if (string.IsNullOrWhiteSpace(track) || string.IsNullOrWhiteSpace(artist)) return;
        // No background API calls for title-only or ambiguous catalog matches.
        if (!exactLocal && (!preview.ArtistMatches ||
            string.IsNullOrWhiteSpace(preview.GuessTrack) || string.IsNullOrWhiteSpace(preview.GuessArtist) ||
            NormalizeMusicText(track) != NormalizeMusicText(preview.GuessTrack) ||
            NormalizeMusicText(artist) != NormalizeMusicText(preview.GuessArtist))) return;
        if (_library.SelectMany(folder => folder.Videos).Any(video =>
            string.Equals(video.VideoId, videoId, StringComparison.Ordinal) &&
            video.Cues.Count > 0 && video.Cues.All(CueTimeline.IsAutomaticProjectionEligible))) return;

        var lines = GeminiLyricLines(preview.PlainText);
        if (lines.Count is < 2 or > 120) return;
        var key = GeminiPreparationKey.Create(videoId, track, artist, lines, Array.Empty<LyricCue>());
        if (_geminiPrefetchAttempts.Contains(key))
        {
            _aiPreparation.PlaybackAlignment.Promote(key, (int)priority);
            return;
        }
        // Bounded speculative work using the user's existing opt-in/key; Live
        // and manual work remain available even after this session limit.
        if (_geminiPrefetchAttempts.Count >= 20) return;
        var apiKey = LoadGeminiApiKey();
        if (string.IsNullOrWhiteSpace(apiKey)) return;
        _geminiPrefetchAttempts.Add(key);
        _ = RunGeminiPrefetchAsync(key, track, artist, lines, apiKey, priority);
    }

    private async Task RunGeminiPrefetchAsync(GeminiPreparationKey key, string track, string artist,
        IReadOnlyList<string> lines, string apiKey, AiPreparationPriority priority)
    {
        var mode = _aiPreparationMode;
        try
        {
            _aiPreparation.PublishStatus(key.VideoId, mode, AiPreparationStage.Queued,
                "Preparação antecipada na fila.", priority, alignment: true);
            var candidate = await _aiPreparation.PlaybackAlignment.PrepareAsync(key, (int)priority, false,
                token =>
                {
                    _aiPreparation.PublishStatus(key.VideoId, mode, AiPreparationStage.Aligning,
                        "Preparando candidato de playback sem alterar a música atual.", priority, alignment: true);
                    return BuildGeminiPlaybackCandidateAsync(key.VideoId,
                        "https://www.youtube.com/watch?v=" + key.VideoId, track, artist, lines,
                        Array.Empty<LyricCue>(), apiKey, true, token);
                });
            // Never save results from work that is no longer relevant or authorized.
            if (!CanRunGeminiPreparation(key.VideoId, automatic: true))
            {
                _aiPreparation.PublishStatus(key.VideoId, mode, AiPreparationStage.Cancelled,
                    "Preparação interrompida.", priority, alignment: true);
                return;
            }
            if (candidate is null)
            {
                _aiPreparation.PublishStatus(key.VideoId, mode, AiPreparationStage.NeedsReview,
                    "Nenhuma referência vocal segura encontrada.", priority, alignment: true);
                return;
            }
            if (!string.Equals(candidate.PlaybackVideoId, key.VideoId, StringComparison.Ordinal))
                throw new InvalidOperationException("Identidade da preparação antecipada divergente.");
            // History is separate from the library, live timeline and projection.
            _aiPreparation.PublishStatus(key.VideoId, mode, AiPreparationStage.Saving,
                "Salvando candidato de playback para revisão.", priority, alignment: true);
            var prefetchHistorySaved = PersistGeminiCandidate(candidate);
            _aiPreparation.PublishStatus(key.VideoId, mode,
                prefetchHistorySaved ? AiPreparationStage.NeedsReview : AiPreparationStage.Failed,
                prefetchHistorySaved
                    ? "Candidato de playback salvo para revisão; a projeção atual não foi alterada."
                    : "Candidato preparado nesta sessão, mas não foi possível salvar o histórico.",
                priority, alignment: true);
        }
        catch (OperationCanceledException)
        {
            _aiPreparation.PublishStatus(key.VideoId, mode, AiPreparationStage.Cancelled,
                "Preparação interrompida.", priority, alignment: true);
        }
        catch (Exception)
        {
            // No raw provider messages or keys in a background status.
            AppLog.Info("Preparação antecipada Gemini indisponível; biblioteca e execução manual preservadas.");
            _aiPreparation.PublishStatus(key.VideoId, mode, AiPreparationStage.Failed,
                "Alinhamento antecipado indisponível; confira a referência e a cota.", priority, alignment: true);
        }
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
        string videoId, string lyricsText, int requestToken, string? visualSession = null, Func<bool>? current434 = null)
    {
        if (SavedLyricsOptOutActiveForCurrentVideo || _currentVideo is null || _currentVideo.VideoId != videoId ||
            string.IsNullOrWhiteSpace(lyricsText) ||
            !double.IsFinite(_playerDurationSeconds) || _playerDurationSeconds <= 0)
            return false;

        var targetVideo = _currentVideo;
        var sourceVideoId = YouTubeLink.TryGetVideoId(targetVideo.Url);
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

        var savedRevision = SavedTimelineAuditCoalescer<string>.RevisionKey(targetVideo);
        var expectedDuration = _playerDurationSeconds;
        var profile = await SyncProfileStore.FindBestExactSourceVideoAsync(
            SyncProfileStore.DefaultDirectory, compositionKey, sourceVideoId,
            expectedDuration, lyricsRevision);
        if (_playbackEnded || _isLocalAudioPlaying || _pendingLocalSeek || requestToken != _linkCheckToken || !ReferenceEquals(_currentVideo, targetVideo) ||
            targetVideo.VideoId != videoId || SavedLyricsOptOutActiveForCurrentVideo || profile is null ||
            (visualSession!=null && (_playerSessionId!=visualSession || !SurfaceAvailable389(targetVideo))) ||
            _lyricsEditorHasUnsavedChanges || _manualDraftProjectionActive ||
            CurrentRecordingLyricsHeld ||
            !string.Equals(savedRevision, SavedTimelineAuditCoalescer<string>.RevisionKey(targetVideo), StringComparison.Ordinal) ||
            !string.Equals(compositionKey, SyncProfileStore.BuildCompositionKey(MusicTrackBox.Text,
                MusicArtistBox.Text, targetVideo.Composer), StringComparison.Ordinal) ||
            !double.IsFinite(_playerDurationSeconds) || Math.Abs(_playerDurationSeconds - expectedDuration) > 0.05)
            return false;
        if (!ValidatedSyncProfileApplicator.TryCreatePhraseCuesForSourceVideo(
                profile, compositionKey, sourceVideoId, _playerDurationSeconds,
                lyricsRevision, out var exactCues))
            return false;

        var hadSavedCues = _cues.Count > 0;
        var initialCanonical = false;
        if (!hadSavedCues && targetVideo.Cues.Count == 0)
        {
            // Derive exact source-line boundaries when complete coverage exists.
            // Keep the existing legacy recovery route for older profiles.
            var initialSource = LyricsEditorDraft.CreatePreparationSnapshot(targetVideo);
            initialSource.TrackName = MusicTrackBox.Text.Trim();
            initialSource.Artist = MusicArtistBox.Text.Trim();
            initialSource.FullLyrics = lyricsText;
            if (SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(initialSource, profile,
                    expectedDuration, out var canonicalCues))
            {
                exactCues = canonicalCues;
                initialCanonical = true;
            }
        }
        if (current434 != null && (!initialCanonical || !current434())) return false;
        if (hadSavedCues)
        {
            if (!AuditSavedTimelineAgainstValidatedProfile(targetVideo, profile, expectedDuration))
                return true; // exact comparison handled; never replace the saved cues
        }
        else
        {
            var rollback = new LyricsSaveRollback(_library, targetVideo);
            var previousText = ManualLyricsBox.Text;
            var wasLoading = _lyricsEditorLoadingDraft;
            _lyricsEditorLoadingDraft = true;
            try { targetVideo.FullLyrics = lyricsText; ManualLyricsBox.Text = lyricsText; }
            finally { _lyricsEditorLoadingDraft = wasLoading; }
            _cues.AddRange(exactCues);
            var profilePersisted = TryPersistCurrentCues();
            if (!profilePersisted)
            {
                rollback.Restore(_library);
                _cues.Clear();
                _lyricsEditorLoadingDraft = true;
                try { ManualLyricsBox.Text = previousText; }
                finally { _lyricsEditorLoadingDraft = wasLoading; }
                RefreshCueList();
                PublishAiPreparationMessage("Perfil IA exato disponível, mas não foi possível salvar a sincronização na biblioteca; nenhum tempo foi aplicado.");
                return false;
            }
            ResetLyricsEditorDraftFromCurrentVideo();
            RefreshCueList();
            _lastAutomaticCue = -1;
        }
        ClearHolyricsWordSlides();
        var words = profile.Words.OrderBy(word => word.StartSeconds).ToList();
        _activeWordCues = words;
                BindAdaptiveProfile(words);
        await EnsureHolyricsWordSlidesAsync();
        if (requestToken != _linkCheckToken || !ReferenceEquals(_currentVideo, targetVideo) ||
            SavedLyricsOptOutActiveForCurrentVideo || !ReferenceEquals(_activeWordCues, words))
            return false;
        UseCatalogLyricsButton.Visibility = Visibility.Collapsed;

        var applied = hadSavedCues
            ? "Perfil IA Validated exato conferido; tempos salvos preservados e realce por palavra habilitado."
            : initialCanonical
                ? "Perfil IA Validated exato recuperado com cobertura integral e limites das frases da letra."
                : "Perfil IA Validated exato recuperado pelo mesmo vídeo, duração e revisão da letra. Sincronização preservada.";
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
        if (video is null || video.IsOffline || CurrentRecordingLyricsHeld || SavedLyricsOptOutActiveForCurrentVideo ||
            _lyricsEditorHasUnsavedChanges || _manualDraftProjectionActive || !double.IsFinite(_playerDurationSeconds) || _playerDurationSeconds <= 0)
            return;
        long now=Environment.TickCount64;
        if(_engineProbeTick!=long.MinValue && now-_engineProbeTick<1000)return;
        _engineProbeTick=now;
        var lyrics = string.IsNullOrWhiteSpace(video.FullLyrics) ? ManualLyricsBox.Text : video.FullLyrics;
        if (string.IsNullOrWhiteSpace(lyrics)) return;
        var videoId = video.VideoId;
        var sourceVideoId = YouTubeLink.TryGetVideoId(video.Url);
        if (!string.Equals(sourceVideoId, videoId, StringComparison.Ordinal))
            sourceVideoId = YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text);
        if (sourceVideoId is null || !string.Equals(sourceVideoId, videoId, StringComparison.Ordinal)) return;
        var revision = SyncProfileStore.ComputeLyricsRevision(lyrics);
        var probeKey = _linkCheckToken.ToString(CultureInfo.InvariantCulture) + "|" + sourceVideoId + "|" +
            Math.Round(_playerDurationSeconds, 1).ToString("0.0", CultureInfo.InvariantCulture) + "|" + revision + "|" +
            SavedTimelineAuditCoalescer<string>.RevisionKey(video) + "|" +
            SyncProfileStore.BuildCompositionKey(MusicTrackBox.Text, MusicArtistBox.Text, video.Composer);
        if (!_engineProbeGate.TryBegin(probeKey, Environment.TickCount64)) return;
        _engineProbeVideo=video;
        bool completed=false;
        try { completed=await TryApplyValidatedYouTubeProfileAsync(videoId, lyrics, _linkCheckToken); }
        catch (Exception ex) { AppLog.Error("[IA source ID] Falha ao revalidar perfil após receber a duração do vídeo.", ex); }
        finally { _engineProbeGate.Complete(probeKey,completed,Environment.TickCount64); }
    }

    private async Task PrepareLocalAudioProfileAsync(LibraryVideo video)
    {
        if (IsRecordingLyricsHeld(video) || !ReferenceEquals(_currentVideo, video) ||
            _lyricsEditorHasUnsavedChanges || SavedLyricsOptOutActiveForCurrentVideo) return;
        var mediaToken = _linkCheckToken;
        var originalFingerprint = RecordingLyricsHoldStore.Fingerprint(video);
        var originalRevision = video.LyricsRevision;
        var originalPath = video.LocalPath;
        bool SameLocalSelection() => mediaToken == _linkCheckToken &&
            ReferenceEquals(_currentVideo, video) && !IsRecordingLyricsHeld(video) &&
            !SavedLyricsOptOutActiveForCurrentVideo && !_lyricsEditorHasUnsavedChanges &&
            !_manualDraftProjectionActive && string.Equals(originalPath, video.LocalPath, StringComparison.OrdinalIgnoreCase);
        try
        {
            var previousAudioHash = video.AudioContentHash;
            var previousArrangementHash = video.ArrangementHash;
            var previousArrangementFeatures = video.ArrangementFeatures;
            var preparation = await _aiPreparation.PrepareLocalAudioAsync(
                video, AiPreparationPriority.CurrentPlayback);
            if (!SameLocalSelection() ||
                !string.Equals(originalRevision, video.LyricsRevision, StringComparison.Ordinal) ||
                !string.Equals(originalFingerprint, RecordingLyricsHoldStore.Fingerprint(video), StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(video.LocalPath) ||
                !LocalAudioFingerprintService.IsCacheValid(video.LocalPath, preparation.AudioFingerprint,
                    video.AudioContentHashFileLength, video.AudioContentHashLastWriteUtcTicks)) return;
            if (!string.Equals(previousAudioHash, video.AudioContentHash, StringComparison.Ordinal) ||
                !string.Equals(previousArrangementHash, video.ArrangementHash, StringComparison.Ordinal) ||
                !string.Equals(previousArrangementFeatures, video.ArrangementFeatures, StringComparison.Ordinal))
                SaveLibrary();

            if (!SameLocalSelection()) return;
            var profile = preparation.ExactValidatedProfile;
            if (profile is not null &&
                ValidatedSyncProfileApplicator.TryCreatePhraseCues(
                    profile, preparation.CompositionKey, preparation.AudioFingerprint,
                    preparation.LyricsRevision, out var exactCues))
            {
                // Existing timings must agree with the exact validated profile before
                // word projection may use a conflicting timeline.
                if (_cues.Count > 0)
                {
                    // Never use stale online duration for the local audio clock.
                    if (!LocalAudioPlayer.NaturalDuration.HasTimeSpan ||
                        !AuditSavedTimelineAgainstValidatedProfile(video, profile,
                            LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds))
                        return;
                }
                var needsSave = _cues.Count == 0 && (video.Cues?.Count ?? 0) == 0;
                if (_cues.Count == 0 && !needsSave) return;
                if (needsSave)
                {
                    _cues.AddRange(exactCues);
                    var localProfilePersisted = TryPersistCurrentCues();
                    if (!localProfilePersisted)
                    {
                        _cues.Clear();
                        RefreshCueList();
                        PublishAiPreparationMessage("IA OFFLINE: perfil exato disponível, mas não foi possível salvar a sincronização na biblioteca; nenhum tempo foi aplicado.");
                        return;
                    }
                    ResetLyricsEditorDraftFromCurrentVideo();
                    RefreshCueList();
                }
                // Start word projection only after phrase persistence, or a successful saved-cue audit.
                ClearHolyricsWordSlides();
                var words = profile.Words.Where(word => word is not null && word.IsValid)
                    .OrderBy(word => word.StartSeconds).ToList();
                _activeWordCues = words;
                BindAdaptiveProfile(words);
                await EnsureHolyricsWordSlidesAsync();
                if (!SameLocalSelection() || !ReferenceEquals(_activeWordCues, words)) return;
                if (_isLocalAudioPlaying && needsSave)
                {
                    _lastAutomaticCue = -1;
                    ProcessAudioCue();
                }
                PublishAiPreparationMessage(needsSave
                    ? "IA OFFLINE: perfil Validated exato aplicado à gravação; " +
                      profile.Words.Count + " palavras convertidas em " + exactCues.Count + " blocos."
                    : "IA OFFLINE: perfil Validated exato conferido; os tempos de frase existentes foram preservados e a projeção por palavra foi habilitada.");
                AppLog.Info("[IA local] Perfil Validated exato recuperado para " + preparation.AudioFingerprint);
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
            if (SameLocalSelection())
                PublishAiPreparationMessage("IA OFFLINE: não foi possível consultar os perfis locais desta gravação.");
        }
    }
    private bool TryAutoApplyLiveLyrics(
        string videoId, LibraryVideo targetVideo, string manualLyricsSnapshot, LyricsPreview preview)
    {
        if (CurrentRecordingLyricsHeld || !LyricsPreviewService.IsSafeAutomaticMatch(preview, videoId) ||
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
        var libraryVideo = _library.SelectMany(folder => folder.Videos)
            .FirstOrDefault(item => !item.IsOffline && item.VideoId == videoId);
        // Persist the actual library object, not a detached copy of the live track.
        var video = libraryVideo ?? targetVideo;
        if (video is not null &&
            (!string.IsNullOrWhiteSpace(video.FullLyrics) || (video.Cues?.Count ?? 0) > 0))
            return null;

        video ??= new LibraryVideo
        {
            VideoId = videoId,
            Url = url,
            Title = string.IsNullOrWhiteSpace(preview.VideoTitle) ? preview.FoundTrack : preview.VideoTitle
        };
        var previous = (video.VideoId, video.Url, video.TrackName, video.Artist, video.FullLyrics,
            video.Cues, video.SavedAt, video.LyricsRevision, video.LyricsModifiedAtUtc, video.LyricsModifiedByDevice);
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
        video.Cues = preview.Cues.Select(LyricsPreviewService.CopyCue).ToList();
        video.SavedAt = DateTime.Now;

        MarkLyricsRevision(video);
        LibraryFolder? addedTo = null;
        var createdFolder = false;
        if (libraryVideo is null)
        {
            addedTo = _library.FirstOrDefault(item =>
                string.Equals(item.Name, "Músicas sincronizadas", StringComparison.OrdinalIgnoreCase));
            if (addedTo is null)
            {
                addedTo = new LibraryFolder { Name = "Músicas sincronizadas" };
                _library.Add(addedTo);
                createdFolder = true;
            }
            addedTo.Videos.Add(video);
        }
        if (!SaveLibrary())
        {
            // Do not expose an unsaved mutation as a saved match or block later retries.
            (video.VideoId, video.Url, video.TrackName, video.Artist, video.FullLyrics,
                video.Cues, video.SavedAt, video.LyricsRevision, video.LyricsModifiedAtUtc,
                video.LyricsModifiedByDevice) = previous;
            if (addedTo is not null) addedTo.Videos.Remove(video);
            if (createdFolder && addedTo is not null) _library.Remove(addedTo);
            return null;
        }
        if (targetVideo is not null && !ReferenceEquals(targetVideo, video))
        {
            targetVideo.FullLyrics = video.FullLyrics;
            targetVideo.Cues = video.Cues.Select(LyricsPreviewService.CopyCue).ToList();
            targetVideo.SavedAt = video.SavedAt;
            targetVideo.LyricsRevision = video.LyricsRevision;
            targetVideo.LyricsModifiedAtUtc = video.LyricsModifiedAtUtc;
            targetVideo.LyricsModifiedByDevice = video.LyricsModifiedByDevice;
        }
        if (createdFolder && addedTo is not null) RefreshFolders(addedTo.Id);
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
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return RecordingLyricsHoldStore.ReviewMessage;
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
