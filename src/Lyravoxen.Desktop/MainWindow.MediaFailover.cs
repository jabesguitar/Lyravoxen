using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using System.Windows;
using System.Windows.Threading;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly DispatcherTimer _mediaConnectivityTimer = new(DispatcherPriority.Background) { Interval = TimeSpan.FromSeconds(1) };
    private readonly YouTubePlaybackHealthMonitor _youtubePlaybackHealth = new();
    private bool _mediaConnectivityMonitorInitialized;
    private int _connectivityProbeInFlight;
    private int _consecutiveNetworkFailures;
    private bool _youtubePlaybackIntended;
    private bool _wasAutomaticallySwitchedToOffline;
    private bool _pendingOnlineResume;
    private bool _onlineResumeCompleting;
    private LibraryVideo? _pendingOnlineResumeVideo;
    private DateTime _retryOnlineAfterUtc;
    private int _onlineResumeRetryCount;
    private CancellationTokenSource? _onlineResumeTimeout;
    private bool _pendingLocalSeek;
    private double _pendingLocalPlaybackStartSeconds;
    private DateTime _lastPlaybackPositionSaveUtc = DateTime.MinValue;
    private double _lastPersistedPlaybackPositionSeconds = double.NaN;
    private LibraryVideo? _lastPersistedPlaybackVideo;
    private bool? _lastYoutubeProbeSucceeded;
    private DateTime _lastYoutubeProbeUtc = DateTime.MinValue;
    private double _lastYoutubeVolume = 1d;

    private void InitializeMediaConnectivityMonitor()
    {
        if (_mediaConnectivityMonitorInitialized) return;
        _mediaConnectivityMonitorInitialized = true;
        _mediaConnectivityTimer.Tick += MediaConnectivityTimer_Tick;
        _mediaConnectivityTimer.Start();
    }

    private void StopMediaConnectivityMonitor()
    {
        _mediaConnectivityTimer.Stop();
        CancelPendingOnlineResume();
    }

    private void ResetMediaFailoverState()
    {
        _youtubePlaybackIntended = false;
        _wasAutomaticallySwitchedToOffline = false;
        _consecutiveNetworkFailures = 0;
        _retryOnlineAfterUtc = DateTime.MinValue;
        _onlineResumeRetryCount = 0;
        _youtubePlaybackHealth.Reset();
        CancelPendingOnlineResume();
    }

    private void InvalidateYoutubeBridge()
    {
        _playerSessionId = "";
        _playerReady = false;
        _lastPlayerState = -1;
        _youtubePlaybackHealth.Reset();
    }

    private void StopYoutubeBridgeForLocalPlayback()
    {
        InvalidateYoutubeBridge();
        try
        {
            // Navigating away stops the old embedded document even if its JS is unresponsive.
            YoutubePlayer.CoreWebView2?.Navigate("about:blank");
        }
        catch (Exception ex) { AppLog.Error("Não foi possível fechar o documento do player online.", ex); }
    }

    private void SetPendingLocalPlaybackStart(double seconds)
    {
        _pendingLocalPlaybackStartSeconds = OfflineLibraryMatcher.ResolveResumePosition(seconds, 0);
        // Sempre aguarda MediaOpened; inclusive quando o ponto solicitado é 00:00.
        _pendingLocalSeek = true;
    }

    private void LocalAudioPlayer_MediaOpened(object sender, RoutedEventArgs e)
    {
        if (!_pendingLocalSeek) return;
        try
        {
            var target = _pendingLocalPlaybackStartSeconds;
            if (LocalAudioPlayer.NaturalDuration.HasTimeSpan)
            {
                var duration = LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds;
                if (duration > 0) target = Math.Clamp(target, 0, Math.Max(0, duration - 0.1));
            }

            LocalAudioPlayer.Pause();
            LocalAudioPlayer.Position = TimeSpan.FromSeconds(target);
            _lastKnownPlaybackSeconds = target;
            _pendingLocalSeek = false;
            _isLocalAudioPlaying = true;
            _playbackEnded = false;
            LocalAudioPlayer.Play();
            _audioTimer.Start();
            _lastAutomaticCue = -1;
            UpdateOfflinePlaybackPosition();

            if (_cues.Count > 0 && !_manualProjectionMode && !_automaticLyricsActive)
            {
                var cueIndex = FindActiveCue(target);
                _lastAutomaticCue = cueIndex;
                if (cueIndex >= 0) PublishCueBlock(cueIndex);
            }

            PersistCurrentPlaybackPosition(target, force: true);
            AppLog.Info($"Áudio local aberto e posicionado em {TimeSpan.FromSeconds(target):mm\\:ss}; cues={_cues.Count}; posição confirmada após MediaOpened.");
            StatusText.Text = target > 0.05
                ? $"Cópia offline retomada em {TimeSpan.FromSeconds(target):mm\\:ss}. Música e letra alinhadas."
                : "Reprodução offline iniciada do começo.";
            // The editor has restored the selected recording, and the real audio
            // duration is now available. Do not race the previous song's draft.
            if (_currentVideo is { IsOffline: true } openedVideo && !CurrentRecordingLyricsHeld &&
                LocalAudioPlayer.NaturalDuration.HasTimeSpan)
                _ = PrepareLocalAudioProfileAsync(openedVideo);
            CompletePreparedLocalNextAfterOpen();
        }
        catch (Exception ex)
        {
            _pendingLocalSeek = false;
            _isLocalAudioPlaying = false;
            _audioTimer.Stop();
            ClearPendingPreparedLocalNext();
            PlayNextButton.IsEnabled = _nextOfflineVideo is not null || !string.IsNullOrWhiteSpace(_nextVideoUrl);
            AppLog.Error("Falha ao posicionar o áudio local no segundo solicitado", ex);
            StatusText.Text = "O áudio abriu, mas não foi possível posicioná-lo no ponto solicitado: " + ex.Message;
        }
    }

    private void CompletePreparedLocalNextAfterOpen()
    {
        var prepared = _pendingPreparedLocalNext;
        var selectedOffline = _pendingPreparedLocalNextSelection;
        var selectedOnlineId = _pendingPreparedLocalNextVideoId;
        ClearPendingPreparedLocalNext();
        if (prepared is null || !ReferenceEquals(_currentVideo, prepared) ||
            !string.Equals(LocalAudioPlayer.Source?.LocalPath, prepared.LocalPath, StringComparison.OrdinalIgnoreCase)) return;
        if (selectedOffline is not null)
        {
            if (!ReferenceEquals(_nextOfflineVideo, selectedOffline)) return;
        }
        else if (selectedOnlineId is null || _nextOfflineVideo is not null ||
            !string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), selectedOnlineId, StringComparison.Ordinal) ||
            !string.Equals(YouTubeLink.TryGetVideoId(prepared.Url) ?? prepared.VideoId, selectedOnlineId, StringComparison.Ordinal)) return;
        ConsumeConfirmedNext();
    }

    private void ClearPendingPreparedLocalNext()
    {
        _pendingPreparedLocalNext = null;
        _pendingPreparedLocalNextSelection = null;
        _pendingPreparedLocalNextVideoId = null;
    }

    private void ClearPendingOnlineNext()
    {
        _pendingQueueVideoId = null;
        _pendingQueueOfflineSelection = null;
    }

    private void CompletePreparedOnlineNextAfterPlaying()
    {
        if (_pendingQueueVideoId is null ||
            !string.Equals(_currentVideo?.VideoId, _pendingQueueVideoId, StringComparison.Ordinal)) return;
        var completedVideoId = _pendingQueueVideoId;
        var selectedOffline = _pendingQueueOfflineSelection;
        ClearPendingOnlineNext();
        if (selectedOffline is not null)
        {
            if (!ReferenceEquals(_nextOfflineVideo, selectedOffline)) return;
        }
        else if (_nextOfflineVideo is not null ||
            !string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), completedVideoId, StringComparison.Ordinal)) return;
        ConsumeConfirmedNext();
    }

    private void ConsumeConfirmedNext()
    {
        var playedId = YouTubeLink.TryGetVideoId(_nextVideoUrl) ?? YouTubeLink.TryGetVideoId(_nextOfflineVideo?.Url);
        if (playedId is not null)
            RememberQueueItem((playedId, _nextOfflineVideo is { } offline ? LibraryLabel(offline) :
                _nextHint is { } hint && hint.VideoId == playedId ? hint.Label : ""));
        _nextOfflineVideo = null;
        _nextVideoUrl = null;
        _nextHint = null;
        PlayNextButton.IsEnabled = false;
        NextTrackText.Text = "Pesquise e prepare a próxima música.";
        RefreshNextLyricsPreview();
        PromoteQueue();
        SaveNextVideoPreference();
    }

    private void PersistCurrentPlaybackPosition(double seconds, bool force = false)
    {
        var video = _currentVideo;
        if (video is null || !double.IsFinite(seconds) || seconds < 0) return;
        var now = DateTime.UtcNow;
        if (!force && ReferenceEquals(_lastPersistedPlaybackVideo, video) &&
            now - _lastPlaybackPositionSaveUtc < TimeSpan.FromSeconds(4) &&
            double.IsFinite(_lastPersistedPlaybackPositionSeconds) &&
            Math.Abs(seconds - _lastPersistedPlaybackPositionSeconds) < 2.0)
            return;

        if (!OfflineLibraryMatcher.TryPersistPlaybackPosition(
                _library.SelectMany(folder => folder.Videos), video, seconds, DateTime.Now, SaveLibrary))
        {
            AppLog.Error("Não foi possível persistir o ponto de reprodução da biblioteca.");
            return; // keep previous durable position and retry on a later tick
        }
        _lastPersistedPlaybackVideo = video;
        _lastPlaybackPositionSaveUtc = now;
        _lastPersistedPlaybackPositionSeconds = seconds;
    }

    private OfflineLibraryMatch? FindOfflineBackupMatchForCurrentVideo() =>
        OfflineLibraryMatcher.FindMatchingBackup(
            _library.SelectMany(folder => folder.Videos), _currentVideo, DateTime.Now);

    private LibraryVideo? FindOfflineBackupForCurrentVideo() =>
        FindOfflineBackupMatchForCurrentVideo()?.Video;

    private void BindOfflineBackupToCurrentRecording(LibraryVideo backup, LibraryVideo source)
    {
        var changed = false;
        if (string.IsNullOrWhiteSpace(backup.VideoId) && !string.IsNullOrWhiteSpace(source.VideoId))
        {
            backup.VideoId = source.VideoId;
            changed = true;
        }
        if (string.IsNullOrWhiteSpace(backup.Url) && !string.IsNullOrWhiteSpace(source.Url))
        {
            backup.Url = source.Url;
            changed = true;
        }
        if (string.IsNullOrWhiteSpace(backup.Title) && !string.IsNullOrWhiteSpace(source.Title))
        {
            backup.Title = source.Title;
            changed = true;
        }
        if (string.IsNullOrWhiteSpace(backup.TrackName) && !string.IsNullOrWhiteSpace(source.TrackName))
        {
            backup.TrackName = source.TrackName;
            changed = true;
        }
        if (string.IsNullOrWhiteSpace(backup.Artist) && !string.IsNullOrWhiteSpace(source.Artist))
        {
            backup.Artist = source.Artist;
            changed = true;
        }
        if (string.IsNullOrWhiteSpace(backup.Composer) && !string.IsNullOrWhiteSpace(source.Composer))
        {
            backup.Composer = source.Composer;
            changed = true;
        }

        var sourceCues = source.Cues.Count > 0 ? source.Cues :
            (ReferenceEquals(source, _currentVideo) && _cues.Count > 0 ? _cues : new List<LyricCue>());
        if (backup.Cues.Count == 0 && sourceCues.Count > 0)
        {
            backup.Cues = sourceCues.Select(CloneLyricCue).ToList();
            changed = true;
        }
        if (string.IsNullOrWhiteSpace(backup.FullLyrics) && !string.IsNullOrWhiteSpace(source.FullLyrics))
        {
            backup.FullLyrics = source.FullLyrics;
            changed = true;
        }
        if (backup.Sections.Count == 0 && source.Sections.Count > 0)
        {
            backup.Sections = CloneLyricsSections(source.Sections);
            changed = true;
        }
        if (backup.ExecutionOrder.Count == 0 && source.ExecutionOrder.Count > 0)
        {
            backup.ExecutionOrder = CloneLyricsExecutionOrder(source.ExecutionOrder);
            changed = true;
        }
        if (backup.TimelineAdjustments.Count == 0 && source.TimelineAdjustments.Count > 0)
        {
            backup.TimelineAdjustments = CloneLyricsTimelineAdjustments(source.TimelineAdjustments);
            changed = true;
        }

        if (changed)
        {
            SaveLibrary();
            RefreshLibrarySongs();
            AppLog.Info($"Cópia offline vinculada à faixa {backup.TrackName} — {backup.Artist}; vídeo={backup.VideoId}; frases={backup.Cues.Count}.");
        }
    }

    private LibraryVideo CreateOfflinePlaybackCopy(LibraryVideo source, LibraryVideo backup)
    {
        var sourceCues = source.Cues.Count > 0
            ? source.Cues
            : (ReferenceEquals(source, _currentVideo) && _cues.Count > 0 ? _cues : backup.Cues);
        return new LibraryVideo
        {
            VideoId = string.IsNullOrWhiteSpace(source.VideoId) ? backup.VideoId : source.VideoId,
            Title = string.IsNullOrWhiteSpace(source.Title) ? backup.Title : source.Title,
            TrackName = string.IsNullOrWhiteSpace(source.TrackName) ? backup.TrackName : source.TrackName,
            Artist = string.IsNullOrWhiteSpace(source.Artist) ? backup.Artist : source.Artist,
            Composer = string.IsNullOrWhiteSpace(source.Composer) ? backup.Composer : source.Composer,
            Url = string.IsNullOrWhiteSpace(source.Url) ? backup.Url : source.Url,
            IsOffline = true, LocalPath = backup.LocalPath, Format = backup.Format,
            FullLyrics = string.IsNullOrWhiteSpace(source.FullLyrics) ? backup.FullLyrics : source.FullLyrics,
            Cues = sourceCues.Select(CloneLyricCue).ToList(),
            Sections = CloneLyricsSections(source.Sections.Count > 0 ? source.Sections : backup.Sections),
            ExecutionOrder = CloneLyricsExecutionOrder(source.ExecutionOrder.Count > 0 ? source.ExecutionOrder : backup.ExecutionOrder),
            TimelineAdjustments = CloneLyricsTimelineAdjustments(source.TimelineAdjustments.Count > 0 ? source.TimelineAdjustments : backup.TimelineAdjustments),
            SavedAt = source.SavedAt != default ? source.SavedAt : backup.SavedAt,
            OfflineExpiresAt = backup.OfflineExpiresAt,
            LastPlaybackPositionSeconds = source.LastPlaybackPositionSeconds > 0
                ? source.LastPlaybackPositionSeconds : backup.LastPlaybackPositionSeconds
        };
    }

    private static LibraryVideo CreateOnlinePlaybackCopy(LibraryVideo source) => new()
    {
        VideoId = source.VideoId, Title = source.Title, TrackName = source.TrackName, Artist = source.Artist,
        Composer = source.Composer, Url = source.Url, IsOffline = false, LocalPath = null, Format = null,
        FullLyrics = source.FullLyrics, Cues = source.Cues.Select(CloneLyricCue).ToList(),
        Sections = CloneLyricsSections(source.Sections), ExecutionOrder = CloneLyricsExecutionOrder(source.ExecutionOrder),
        TimelineAdjustments = CloneLyricsTimelineAdjustments(source.TimelineAdjustments), SavedAt = source.SavedAt,
        LastPlaybackPositionSeconds = source.LastPlaybackPositionSeconds
    };

    private async void MediaConnectivityTimer_Tick(object? sender, EventArgs e)
    {
        if (Interlocked.Exchange(ref _connectivityProbeInFlight, 1) != 0) return;
        try
        {
            var checkOnline = _youtubePlaybackIntended && !_isLocalAudioPlaying && !_pendingOnlineResume;
            var checkReturn = _wasAutomaticallySwitchedToOffline && _isLocalAudioPlaying;
            if (!checkOnline && !checkReturn) { _consecutiveNetworkFailures = 0; return; }
            if (checkOnline && DateTime.UtcNow < _retryOnlineAfterUtc) return;
            var probedVideo = _currentVideo;
            var probedSession = _playerSessionId;

            if (checkOnline && _youtubePlaybackHealth.IsStalled(DateTime.UtcNow))
            {
                AppLog.Error($"O player YouTube permaneceu em buffering ou sem avanço de tempo; posição={TimeSpan.FromSeconds(GetPlaybackSeconds()):mm\\:ss}. Tentando a reserva offline.");
                _consecutiveNetworkFailures = 0;
                await SwitchToOfflineAtCurrentPositionAsync();
                return;
            }

            // A sonda converte timeout/HTTP exceptions em false; perda de rede conta como falha,
            // em vez de cair silenciosamente no catch externo.
            var online = await IsYoutubeReachableAsync();
            // The probe may finish after a manual song change or player handoff.
            // A connectivity result is not permission to act on a newer session.
            if (!ReferenceEquals(_currentVideo, probedVideo) ||
                !string.Equals(_playerSessionId, probedSession, StringComparison.Ordinal) ||
                (checkOnline && (!_youtubePlaybackIntended || _isLocalAudioPlaying || _pendingOnlineResume)) ||
                (checkReturn && (!_wasAutomaticallySwitchedToOffline || !_isLocalAudioPlaying)))
                return;
            if (checkOnline)
            {
                if (online)
                {
                    _consecutiveNetworkFailures = 0;
                    return;
                }

                _consecutiveNetworkFailures++;
                AppLog.Info($"Sonda do YouTube falhou ({_consecutiveNetworkFailures}/2) durante reprodução em {TimeSpan.FromSeconds(GetPlaybackSeconds()):mm\\:ss}.");
                if (_consecutiveNetworkFailures >= 2)
                {
                    _consecutiveNetworkFailures = 0;
                    await SwitchToOfflineAtCurrentPositionAsync();
                }
            }
            else if (checkReturn && online && DateTime.UtcNow >= _retryOnlineAfterUtc)
            {
                await BeginOnlineResumeAsync();
            }
        }
        catch (Exception ex)
        {
            AppLog.Error("Falha interna no monitor de conexão da reprodução", ex);
        }
        finally { Volatile.Write(ref _connectivityProbeInFlight, 0); }
    }

    private async Task<bool> IsYoutubeReachableAsync()
    {
        try
        {
            var reachable = await CanReachYoutubeAsync();
            _lastYoutubeProbeSucceeded = reachable;
            _lastYoutubeProbeUtc = DateTime.UtcNow;
            return reachable;
        }
        catch (Exception ex)
        {
            _lastYoutubeProbeSucceeded = false;
            _lastYoutubeProbeUtc = DateTime.UtcNow;
            AppLog.Info("Sonda do YouTube terminou com erro de rede: " + ex.Message);
            return false;
        }
    }

    private async Task SwitchToOfflineAtCurrentPositionAsync()
    {
        if (!_youtubePlaybackIntended || _isLocalAudioPlaying || _currentVideo is null) return;

        var position = Math.Max(0, GetPlaybackSeconds());
        PersistCurrentPlaybackPosition(position, force: true);
        _lastYoutubeVolume = Math.Clamp(_lastYoutubeVolume, 0d, 1d);
        OfflineVolumeSlider.Value = _lastYoutubeVolume;
        var match = FindOfflineBackupMatchForCurrentVideo();
        if (match is null)
        {
            _retryOnlineAfterUtc = DateTime.UtcNow.AddSeconds(8);
            var title = string.IsNullOrWhiteSpace(_currentVideo.TrackName) ? _currentVideo.Title : _currentVideo.TrackName;
            var validFiles = _library.SelectMany(folder => folder.Videos).Count(item =>
                item.IsOffline && !string.IsNullOrWhiteSpace(item.LocalPath) && File.Exists(item.LocalPath) &&
                (!item.OfflineExpiresAt.HasValue || item.OfflineExpiresAt.Value > DateTime.Now));
            AppLog.Error($"Failover não iniciado: sem cópia offline válida/única para '{title}' — {_currentVideo.Artist}; posição={TimeSpan.FromSeconds(position):mm\\:ss}; arquivos locais válidos={validFiles}.");
            StatusText.Text = $"A internet caiu, mas não encontrei uma cópia offline válida e identificável para '{title}'. Confira se o título e o intérprete do arquivo na Biblioteca Offline correspondem à faixa atual.";
            return;
        }

        var backup = match.Video;
        var switchingVideo = _currentVideo;
        var switchingSession = _playerSessionId;
        BindOfflineBackupToCurrentRecording(backup, switchingVideo);
        var localVersion = CreateOfflinePlaybackCopy(switchingVideo, backup);
        try
        {
            if (YoutubePlayer.CoreWebView2 is not null)
                await YoutubePlayer.CoreWebView2.ExecuteScriptAsync("if(typeof player !== 'undefined' && player && typeof player.pauseVideo === 'function') player.pauseVideo();");
        }
        catch (Exception ex) { AppLog.Info("Player online já estava sem resposta ao pausar para failover: " + ex.Message); }

        // pauseVideo itself can clear playback intent, so validate the source and
        // session instead of treating the expected pause as a cancellation.
        if (!ReferenceEquals(_currentVideo, switchingVideo) ||
            !string.Equals(_playerSessionId, switchingSession, StringComparison.Ordinal) ||
            _isLocalAudioPlaying || _playbackEnded || _pendingOnlineResume)
            return;

        _wasAutomaticallySwitchedToOffline = true;
        AppLog.Info($"Failover YouTube -> offline: correspondência={(match.MatchedByVideoId ? "ID" : "título/intérprete único")}; faixa={localVersion.TrackName} — {localVersion.Artist}; ponto={TimeSpan.FromSeconds(position):mm\\:ss}; frases={localVersion.Cues.Count}; arquivo={localVersion.LocalPath}.");
        PlayLocalAudio(localVersion, position, preserveProjection: true);
        StatusText.Text = $"Conexão interrompida. Retomando música e letra em {TimeSpan.FromSeconds(position):mm\\:ss}.";
    }

    private async Task BeginOnlineResumeAsync()
    {
        if (!_wasAutomaticallySwitchedToOffline || !_isLocalAudioPlaying || _currentVideo is null ||
            _pendingOnlineResume || DateTime.UtcNow < _retryOnlineAfterUtc) return;
        var videoId = YouTubeLink.TryGetVideoId(_currentVideo.Url) ?? _currentVideo.VideoId;
        if (string.IsNullOrWhiteSpace(videoId)) return;
        var source = _currentVideo;
        var resumeSession = Guid.NewGuid().ToString("N");
        string? temporaryPage = null;
        bool StillCurrent() => _pendingOnlineResume && _isLocalAudioPlaying &&
            ReferenceEquals(_currentVideo, source) &&
            string.Equals(_playerSessionId, resumeSession, StringComparison.Ordinal);
        try
        {
            CaptureLyricsEditorDraftBeforeMediaTransition();
            _pendingOnlineResume = true;
            _onlineResumeCompleting = false;
            _pendingOnlineResumeVideo = CreateOnlinePlaybackCopy(source);
            var position = Math.Max(0, LocalAudioPlayer.Position.TotalSeconds);
            _playerSessionId = resumeSession;
            _playerReady = false;
            _lastPlayerState = -1;
            _playerDurationSeconds = 0;
            _lastKnownPlaybackSeconds = position;
            await YoutubePlayer.EnsureCoreWebView2Async();
            if (!StillCurrent()) return;
            Directory.CreateDirectory(_playerFolder);
            if (!_virtualHostMapped)
            {
                YoutubePlayer.CoreWebView2.SetVirtualHostNameToFolderMapping("lyravoxen.local", _playerFolder, CoreWebView2HostResourceAccessKind.Allow);
                _virtualHostMapped = true;
            }
            var resumeVolume = Math.Clamp(LocalAudioPlayer.Volume, 0d, 1d);
            var html = YouTubePlayerPage.Build(videoId, resumeSession, position, autoplay: true, startVolume: resumeVolume);
            // Write to a session-specific temporary file. A cancelled probe must
            // never overwrite the index belonging to a newer selected recording.
            temporaryPage = Path.Combine(_playerFolder, "resume-" + resumeSession + ".tmp");
            await File.WriteAllTextAsync(temporaryPage, html);
            if (!StillCurrent()) return;
            File.Move(temporaryPage, Path.Combine(_playerFolder, "index.html"), overwrite: true);
            YoutubePlayer.Visibility = Visibility.Visible;
            LocalAudioPlayer.Visibility = Visibility.Visible;
            LocalAudioPlayer.Opacity = 0;
            LocalAudioPlayer.IsHitTestVisible = false;
            YoutubePlayer.CoreWebView2.Navigate("https://lyravoxen.local/index.html");
            _onlineResumeTimeout?.Cancel();
            _onlineResumeTimeout?.Dispose();
            _onlineResumeTimeout = new CancellationTokenSource();
            _ = ObserveOnlineResumeTimeoutAsync(resumeSession, _onlineResumeTimeout.Token);
            StatusText.Text = $"Internet disponível. Preparando vídeo online em {TimeSpan.FromSeconds(position).ToString(@"mm\:ss")}; o áudio local continua até a confirmação.";
        }
        catch (Exception ex)
        {
            if (StillCurrent())
                HandleOnlineResumeFailure("Não foi possível preparar o player online: " + ex.Message, permanent: false);
            else
                AppLog.Error("Preparação online encerrada sem afetar a faixa atual.", ex);
        }
        finally
        {
            if (temporaryPage is not null)
            {
                try { File.Delete(temporaryPage); }
                catch (Exception ex) { AppLog.Error("Não foi possível limpar o arquivo temporário da retomada.", ex); }
            }
        }
    }

    private async Task ObserveOnlineResumeTimeoutAsync(string resumeSession, CancellationToken token)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(12), token);
            await Dispatcher.InvokeAsync(() =>
            {
                if (!token.IsCancellationRequested && _pendingOnlineResume &&
                    string.Equals(_playerSessionId, resumeSession, StringComparison.Ordinal))
                    HandleOnlineResumeFailure("O YouTube não confirmou a retomada em 12 segundos.", permanent: false);
            });
        }
        catch (OperationCanceledException) { }
    }

    private async Task CompleteOnlineResumeAsync()
    {
        if (!_pendingOnlineResume || _onlineResumeCompleting || _pendingOnlineResumeVideo is null) return;
        _onlineResumeCompleting = true;
        var resumeSession = _playerSessionId;
        var position = Math.Max(0, LocalAudioPlayer.Position.TotalSeconds);
        try
        {
            var confirmed = await ConfirmOnlinePlayerAtLocalPositionAsync();
            if (!_pendingOnlineResume || !string.Equals(resumeSession, _playerSessionId, StringComparison.Ordinal)) return;
            if (!confirmed)
            {
                HandleOnlineResumeFailure("O player carregou, mas não confirmou reprodução no segundo atual. O áudio offline foi mantido.", permanent: false);
                return;
            }
            position = Math.Max(0, LocalAudioPlayer.Position.TotalSeconds);
        }
        catch (Exception ex)
        {
            if (_pendingOnlineResume && string.Equals(resumeSession, _playerSessionId, StringComparison.Ordinal))
                HandleOnlineResumeFailure("Não foi possível confirmar o alinhamento do player online: " + ex.Message, permanent: false);
            return;
        }
        if (!_pendingOnlineResume || _pendingOnlineResumeVideo is null ||
            !string.Equals(resumeSession, _playerSessionId, StringComparison.Ordinal)) return;
        var onlineVersion = CreateOnlinePlaybackCopy(_pendingOnlineResumeVideo);
        _lastYoutubeVolume = Math.Clamp(LocalAudioPlayer.Volume, 0d, 1d);
        var preserveEditorDraft = _lyricsEditorHasUnsavedChanges && _lyricsEditorDraft is not null &&
            OfflineLibraryMatcher.AreSameRecording(_currentVideo, onlineVersion);
        if (preserveEditorDraft) CaptureLyricsEditorDraftBeforeMediaTransition();

        LocalAudioPlayer.Pause();
        _isLocalAudioPlaying = false;
        _audioTimer.Stop();
        _currentVideo = onlineVersion;
        if (preserveEditorDraft)
        {
            _lyricsTimelineDraftOwner = onlineVersion;
            _cues.Clear();
            _cues.AddRange(CueTimeline.Normalize(_lyricsEditorDraft!.Cues));
        }
        else
        {
            MusicTrackBox.Text = onlineVersion.TrackName;
            MusicArtistBox.Text = onlineVersion.Artist;
            ManualLyricsBox.Text = onlineVersion.FullLyrics ?? "";
            _cues.Clear();
            _cues.AddRange(CueTimeline.Normalize(onlineVersion.Cues));
        }
        if (CurrentRecordingLyricsHeld)
        {
            _cues.Clear();
            ClearHolyricsWordSlides();
            PublishProjectionOnly("");
            onlineVersion.SyncReviewMessage = RecordingLyricsHoldStore.ReviewMessage;
        }
        CueList.ItemsSource = null;
        CueList.ItemsSource = _cues;
        if (!preserveEditorDraft) ReloadLyricsCardsFromCurrentVideo();
        else UpdateLyricsSaveState();
        _pendingOnlineResume = false;
        _onlineResumeCompleting = false;
        _pendingOnlineResumeVideo = null;
        _onlineResumeTimeout?.Cancel();
        _onlineResumeTimeout?.Dispose();
        _onlineResumeTimeout = null;
        _wasAutomaticallySwitchedToOffline = false;
        _onlineResumeRetryCount = 0;
        _retryOnlineAfterUtc = DateTime.MinValue;
        _youtubePlaybackIntended = true;
        _lastPlayerState = 1;
        _lastKnownPlaybackSeconds = position;
        _lastAutomaticCue = FindActiveCue(position);
        LocalAudioPlayer.Opacity = 1;
        LocalAudioPlayer.IsHitTestVisible = true;
        LocalAudioPlayer.Visibility = Visibility.Collapsed;
        YoutubePlayer.Visibility = Visibility.Visible;
        OfflinePlaybackBar.Visibility = Visibility.Collapsed;
        if (_lastAutomaticCue >= 0) PublishCueBlock(_lastAutomaticCue);
        StatusText.Text = $"Internet restabelecida. Vídeo online retomado em {TimeSpan.FromSeconds(position).ToString(@"mm\:ss")}; sincronização preservada.";
    }

    private async Task<bool> ConfirmOnlinePlayerAtLocalPositionAsync()
    {
        if (YoutubePlayer.CoreWebView2 is null || _pendingOnlineResumeVideo is null) return false;
        var resumeSession = _playerSessionId;
        var expectedId = YouTubeLink.TryGetVideoId(_pendingOnlineResumeVideo.Url) ?? _pendingOnlineResumeVideo.VideoId;
        if (string.IsNullOrWhiteSpace(expectedId)) return false;
        var initial = Math.Max(0, LocalAudioPlayer.Position.TotalSeconds)
            .ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        var volumePercent = Math.Round(Math.Clamp(LocalAudioPlayer.Volume, 0d, 1d) * 100d)
            .ToString(System.Globalization.CultureInfo.InvariantCulture);
        await YoutubePlayer.CoreWebView2.ExecuteScriptAsync(
            "if(typeof player !== 'undefined' && player){" +
            "player.setVolume(" + volumePercent + ");player.seekTo(" + initial + ", true);player.playVideo();}");

        for (var attempt = 0; attempt < 8; attempt++)
        {
            await Task.Delay(250);
            if (!_pendingOnlineResume || YoutubePlayer.CoreWebView2 is null ||
                !string.Equals(resumeSession, _playerSessionId, StringComparison.Ordinal)) return false;

            var localSeconds = Math.Max(0, LocalAudioPlayer.Position.TotalSeconds);
            var script = "JSON.stringify({state:(typeof player !== 'undefined' && player)?player.getPlayerState():-1," +
                "seconds:(typeof player !== 'undefined' && player)?player.getCurrentTime():-1," +
                "videoUrl:(typeof reportedVideoUrl === 'function')?reportedVideoUrl():''})";
            var encoded = await YoutubePlayer.CoreWebView2.ExecuteScriptAsync(script);
            if (!_pendingOnlineResume || !string.Equals(resumeSession, _playerSessionId, StringComparison.Ordinal)) return false;
            using var outer = System.Text.Json.JsonDocument.Parse(encoded);
            var payload = outer.RootElement.ValueKind == System.Text.Json.JsonValueKind.String
                ? outer.RootElement.GetString()
                : encoded;
            if (string.IsNullOrWhiteSpace(payload)) continue;

            using var stateDoc = System.Text.Json.JsonDocument.Parse(payload);
            var root = stateDoc.RootElement;
            if (root.ValueKind != System.Text.Json.JsonValueKind.Object) continue;
            var state = root.TryGetProperty("state", out var stateNode) ? stateNode.GetInt32() : -1;
            var remoteSeconds = root.TryGetProperty("seconds", out var timeNode) ? timeNode.GetDouble() : -1;
            var reportedId = root.TryGetProperty("videoUrl", out var videoUrl) &&
                videoUrl.ValueKind == System.Text.Json.JsonValueKind.String
                ? YouTubeLink.TryGetVideoId(videoUrl.GetString()) : null;
            if (!string.IsNullOrEmpty(reportedId) && !string.Equals(expectedId, reportedId, StringComparison.Ordinal)) return false;
            if (string.Equals(expectedId, reportedId, StringComparison.Ordinal) && state == 1 && double.IsFinite(remoteSeconds) && remoteSeconds >= 0 &&
                Math.Abs(remoteSeconds - localSeconds) <= 1.5)
                return true;

            // YouTube can acknowledge playback before applying the seek. Re-align once,
            // using the latest local position, then require another real state/time confirmation.
            if (attempt == 4)
            {
                var latest = Math.Max(0, LocalAudioPlayer.Position.TotalSeconds)
                    .ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
                await YoutubePlayer.CoreWebView2.ExecuteScriptAsync(
                    "if(typeof player !== 'undefined' && player){" +
                    "player.setVolume(" + volumePercent + ");player.seekTo(" + latest + ", true);player.playVideo();}");
            }
        }
        return false;
    }

    private void HandleOnlineResumeFailure(string explanation, bool permanent)
    {
        StopYoutubeBridgeForLocalPlayback();
        _pendingOnlineResume = false;
        _onlineResumeCompleting = false;
        _pendingOnlineResumeVideo = null;
        _onlineResumeTimeout?.Cancel();
        _onlineResumeTimeout?.Dispose();
        _onlineResumeTimeout = null;
        YoutubePlayer.Visibility = Visibility.Collapsed;
        LocalAudioPlayer.Visibility = Visibility.Visible;
        LocalAudioPlayer.Opacity = 1;
        LocalAudioPlayer.IsHitTestVisible = true;
        _isLocalAudioPlaying = true;
        _audioTimer.Start();
        if (permanent)
        {
            _wasAutomaticallySwitchedToOffline = false;
            _youtubePlaybackIntended = false;
        }
        else
        {
            _wasAutomaticallySwitchedToOffline = true;
            _onlineResumeRetryCount = Math.Min(_onlineResumeRetryCount + 1, 4);
            var retryDelaySeconds = _onlineResumeRetryCount switch { 1 => 2, 2 => 4, 3 => 8, _ => 12 };
            _retryOnlineAfterUtc = DateTime.UtcNow.AddSeconds(retryDelaySeconds);
        }
        StatusText.Text = "A tentativa de voltar ao YouTube não concluiu (" + explanation + "). A cópia offline continua tocando.";
    }

    private void CancelPendingOnlineResume()
    {
        _pendingOnlineResume = false;
        _onlineResumeCompleting = false;
        _pendingOnlineResumeVideo = null;
        _onlineResumeTimeout?.Cancel();
        _onlineResumeTimeout?.Dispose();
        _onlineResumeTimeout = null;
        if (LocalAudioPlayer is not null)
        {
            LocalAudioPlayer.Opacity = 1;
            LocalAudioPlayer.IsHitTestVisible = true;
        }
    }
}
