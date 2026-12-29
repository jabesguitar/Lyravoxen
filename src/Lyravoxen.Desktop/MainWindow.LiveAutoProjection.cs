using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly LiveAutoProjectionState _autoProjStateP35 = new();
    private readonly Dictionary<int, (double Seconds, string Text)> _learnedOcrCuesP35 = new();
    private CancellationTokenSource? _bgAudioSyncCtsP35;
    private string _bgAudioSyncVideoIdP35 = "";
    private double _videoStartedPlaySecondsP35 = double.NaN;
    private bool _ocrSeenForCurrentVideoP35;
    private string _learnedOcrCuesVideoIdP35 = "";
    private string _learnedOcrPlainP35 = "";
    private string _lastCleanOcrFallbackNormP35 = "";
    private string _priorityLyricsVideoIdP35 = "";
    private string _priorityLyricsTextP35 = "";
    private volatile bool _priorityLyricsPendingP35;
    private readonly HashSet<string> _sessionExplicitHoldIdsP35 = new(StringComparer.Ordinal);
    private bool _autoProjectionPublishBypassHoldP35;
    private readonly SemaphoreSlim _fastLookaheadGateP35 = new(1, 1);
    private readonly object _fastLookaheadQueueLockP35 = new();
    private readonly List<(string VideoId, string Track, string Artist, double Duration, int Priority)> _fastLookaheadQueueP35 = new();
    private readonly HashSet<string> _fastLookaheadQueuedIdsP35 = new(StringComparer.Ordinal);
    private bool _fastLookaheadWorkerRunningP35;
    private CancellationTokenSource? _fastLookaheadLowerPrioCtsP35;
    private volatile bool _liveAudioSyncActiveP35;
    private double _lastOcrPlaybackSecondsP35 = double.NaN;
    private double _lastOcrVisibleTextSecondsP35 = double.NaN;
    private readonly SyncSupervisorAgent _syncSupervisorP35 = new();
    private string _manualOverrideReasonP35 = "";
    private DateTimeOffset _manualOverrideAtUtcP35 = DateTimeOffset.MinValue;
    private int _pendingBackwardOcrPageP35 = -1;
    private int _clearedGapForCueIndexP35 = -1;
    private int _lastTrackedTimedCueIndexP35 = -2;
    private bool _isProvisionalHarmonicP35;
    private bool _cuesAllowOcrReanchorP35;
    private readonly Dictionary<string, int> _ocrLinePersistenceCountP35 = new(StringComparer.Ordinal);
    private string _ocrPersistenceVideoIdP35 = "";
    private double _lastLineChangeSecondsP35 = double.NaN;
    private bool _endOfSongClearedP35;

    internal string GetAutoProjectionRemoteStatusP35() => _autoProjStateP35.BuildStatusLine();

    internal string ToggleAutoProjectionForRemoteP35()
    {
        var next = !AutoProjectionEnabledP35;
        if (AutoProjectionEnabledBox is not null)
            AutoProjectionEnabledBox.IsChecked = next;
        _autoProjStateP35.SetEnabled(next);
        if (next && !_manualProjectionMode) _autoProjStateP35.ResumeAuto();
        UpdateEngineStatusPanel();
        AppLog.Info($"V438-P35 Auto-projeção IA alterada pelo Controle Remoto: {(next ? "ON" : "OFF")}");
        return next ? "Auto-projeção IA LIGADA." : "Auto-projeção IA DESLIGADA.";
    }

    internal void StartFastLookaheadForCurrentVideoP35(bool forceRestart = false)
    {
        if (_currentVideo is not { } video || string.IsNullOrWhiteSpace(video.VideoId)) return;
        if (!forceRestart && _bgAudioSyncVideoIdP35 == video.VideoId && _bgAudioSyncCtsP35 is not null) return;
        StartBackgroundAudioSyncP35(video);
    }

    internal void EnqueueFastLookaheadP35(string videoId, string rawTrack, string rawArtist, double duration, int priority)
    {
        if (string.IsNullOrWhiteSpace(videoId) || _aiPreparationMode == AiPreparationMode.Offline) return;
        if (AutoLearnedLibraryStore.Shared.TryGet(videoId) is { Cues.Count: >= 4 }) return;
        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return;

        lock (_fastLookaheadQueueLockP35)
        {
            if (_fastLookaheadQueuedIdsP35.Contains(videoId)) return;
            if (_fastLookaheadQueueP35.Count >= 12) return;
            _fastLookaheadQueuedIdsP35.Add(videoId);
            _fastLookaheadQueueP35.Add((videoId, rawTrack ?? "", rawArtist ?? "", duration, priority));
            _fastLookaheadQueueP35.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            if (_fastLookaheadWorkerRunningP35) return;
            _fastLookaheadWorkerRunningP35 = true;
        }

        _ = Task.Run(DrainFastLookaheadQueueP35Async);
    }

    private async Task DrainFastLookaheadQueueP35Async()
    {
        while (true)
        {
            // Yield immediately whenever the live playing song is running its own sync.
            while (_liveAudioSyncActiveP35)
                await Task.Delay(250);

            (string VideoId, string Track, string Artist, double Duration, int Priority) item;
            lock (_fastLookaheadQueueLockP35)
            {
                if (_fastLookaheadQueueP35.Count == 0)
                {
                    _fastLookaheadWorkerRunningP35 = false;
                    return;
                }
                item = _fastLookaheadQueueP35[0];
                _fastLookaheadQueueP35.RemoveAt(0);
            }

            if (_aiPreparationMode == AiPreparationMode.Offline) continue;
            if (AutoLearnedLibraryStore.Shared.TryGet(item.VideoId) is { Cues.Count: >= 4 }) continue;

            using var cts = new CancellationTokenSource();
            _fastLookaheadLowerPrioCtsP35 = cts;
            try
            {
                await RunBackgroundAudioSyncP35Async(item.VideoId, item.Track, item.Artist, item.Duration, cts.Token);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                AppLog.Info($"V438-P35 fila rápida em segundo plano ({item.VideoId}): {ex.Message}");
            }
            finally
            {
                if (ReferenceEquals(_fastLookaheadLowerPrioCtsP35, cts))
                    _fastLookaheadLowerPrioCtsP35 = null;
            }
        }
    }

    private string? TryFindLocalOfflineMediaPathP35(string videoId)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return null;
        try
        {
            var probe = new LibraryVideo { VideoId = videoId, IsOffline = false };
            var allVideos = _library.SelectMany(f => f.Videos).ToList();
            var match = OfflineLibraryMatcher.FindMatchingBackup(allVideos, probe, DateTime.Now);
            if (match is not null && match.MatchedByVideoId &&
                !string.IsNullOrWhiteSpace(match.Video.LocalPath) && File.Exists(match.Video.LocalPath))
                return match.Video.LocalPath;
        }
        catch { }
        return null;
    }

    // Fix 3: a persisted review hold / visual_opt_out saved in an earlier session must not silence
    // live auto-projection while Auto-projeção IA is ON. An explicit opt-out made in this session
    // (saved-lyrics toggle or the hold button) and manual R1/R2 keep full priority.
    private bool ExplicitSessionLyricsOptOutP35 =>
        _currentVideo is { } v &&
        ((!string.IsNullOrWhiteSpace(_savedLyricsOptOutVideoId) &&
          string.Equals(_savedLyricsOptOutVideoId, v.VideoId, StringComparison.Ordinal)) ||
         _sessionExplicitHoldIdsP35.Contains(v.VideoId));

    private bool AutoProjectionBypassesStaleHoldP35 =>
        AutoProjectionEnabledP35 && !_manualProjectionMode && !ExplicitSessionLyricsOptOutP35;

    private bool LiveAutoProjectionBlockedByHoldP35 =>
        ExplicitSessionLyricsOptOutP35 ||
        ((CurrentRecordingLyricsHeld || SavedLyricsOptOutActiveForCurrentVideo) && !AutoProjectionBypassesStaleHoldP35);

    internal bool LiveSurfaceOptOutBlocksVisualP35 =>
        SavedLyricsOptOutActiveForCurrentVideo && !AutoProjectionBypassesStaleHoldP35;

    internal bool LiveHeldBlocksVisualObservationP35 =>
        CurrentRecordingLyricsHeld && !AutoProjectionBypassesStaleHoldP35;

    internal bool EffectiveLyricsHoldBlocksProjectionP35 =>
        CurrentRecordingLyricsHeld && !AutoProjectionBypassesStaleHoldP35;

    private void NoteSessionExplicitHoldP35(string id, bool held)
    {
        if (string.IsNullOrWhiteSpace(id)) return;
        if (held) _sessionExplicitHoldIdsP35.Add(id);
        else _sessionExplicitHoldIdsP35.Remove(id);
    }

    private string[] PlainLinesForAutoProjectionP35(LibraryVideo video)
    {
        var lines = Untimed390(video);
        if (lines.Length >= 2) return lines;
        string? plain = null;
        if (!string.IsNullOrWhiteSpace(video.FullLyrics)) plain = video.FullLyrics;
        else if (_priorityLyricsVideoIdP35 == video.VideoId && !string.IsNullOrWhiteSpace(_priorityLyricsTextP35))
            plain = _priorityLyricsTextP35;
        else if (_automaticMusic.TryGetValue(video.VideoId, out var prepared) && prepared.Result.Text is { } candidate)
            plain = candidate.PlainText;
        if (string.IsNullOrWhiteSpace(plain)) return lines;
        return plain.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n')
            .Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
    }

    private bool AutoProjectionEnabledP35 =>
        AutoProjectionEnabledBox?.IsChecked == true && _autoProjStateP35.Enabled;

    private void AutoProjectionEnabled_Changed(object sender, RoutedEventArgs e)
    {
        var enabled = AutoProjectionEnabledBox?.IsChecked == true;
        _autoProjStateP35.SetEnabled(enabled);
        if (!IsLoaded) return;
        AppLog.Info($"V438-P35 Auto-projeção IA={(enabled ? "ON" : "OFF")}");
        if (enabled && !_manualProjectionMode)
        {
            _autoProjStateP35.ResumeAuto();
            if (_cues.Count > 0) RefreshCurrentProjectionBlock();
        }
        UpdateEngineStatusPanel();
    }

    private void NotifyManualControlOverrideP35(string reason)
    {
        _manualOverrideReasonP35 = reason ?? "";
        _manualOverrideAtUtcP35 = DateTimeOffset.UtcNow;
        if (!_autoProjStateP35.ManualOverrideActive)
        {
            _autoProjStateP35.NotifyManualOverride();
            AppLog.Info($"V438-P35 controle manual assumiu prioridade ({reason})");
        }
        UpdateEngineStatusPanel();
    }

    private void ResumeAutoProjectionP35()
    {
        _autoProjStateP35.ResumeAuto();
        UpdateEngineStatusPanel();
    }

    private void ResetLiveAutoProjectionForVideoP35(LibraryVideo? video)
    {
        FlushLearnedOcrCuesP35();
        CancelBackgroundAudioSyncP35();
        _learnedOcrCuesP35.Clear();
        _learnedOcrCuesVideoIdP35 = "";
        _learnedOcrPlainP35 = "";
        _lastCleanOcrFallbackNormP35 = "";
        _ocrSeenForCurrentVideoP35 = false;
        _videoStartedPlaySecondsP35 = double.NaN;
        _lastOcrPlaybackSecondsP35 = double.NaN;
        _lastOcrVisibleTextSecondsP35 = double.NaN;
        _syncSupervisorP35.ResetForVideo(video.VideoId);
        OnOcrFrameTextObserved415 = () => Dispatcher.BeginInvoke(new Action(() => NotifyOcrFrameSawTextP35(_currentVideo?.VideoId)));
        _pendingBackwardOcrPageP35 = -1;
        _clearedGapForCueIndexP35 = -1;
        _lastTrackedTimedCueIndexP35 = -2;
        _isProvisionalHarmonicP35 = false;
        _autoProjStateP35.ResetForVideo(video?.VideoId);
        if (_priorityLyricsVideoIdP35 != (video?.VideoId ?? ""))
        {
            _priorityLyricsVideoIdP35 = "";
            _priorityLyricsTextP35 = "";
        }
        _priorityLyricsPendingP35 = false;

        if (video is not null && !LiveAutoProjectionBlockedByHoldP35)
            HydrateFromAutoLearnedP35(video);

        // Fix 1: look up the current song's clean lyric immediately, off the UI thread,
        // without waiting for the serialized background discovery / Pedidos queue.
        if (video is not null && AutoProjectionEnabledP35 && !LiveAutoProjectionBlockedByHoldP35)
            StartPriorityLyricLookupP35(video);

        UpdateEngineStatusPanel();
    }

    private void HydrateFromAutoLearnedP35(LibraryVideo video)
    {
        if (string.IsNullOrWhiteSpace(video.VideoId)) return;
        var learned = AutoLearnedLibraryStore.Shared.TryGet(video.VideoId);
        if (learned is null) return;

        bool changed = false;
        if (string.IsNullOrWhiteSpace(video.FullLyrics) && !string.IsNullOrWhiteSpace(learned.FullLyrics))
        {
            video.FullLyrics = learned.FullLyrics;
            changed = true;
        }
        // Never hydrate cues that are not contained in this entry's own lyric text
        // (protects against a sidecar entry written for another song).
        bool learnedCuesBelongHere = !string.IsNullOrWhiteSpace(learned.FullLyrics) &&
            learned.Cues.All(c => string.IsNullOrWhiteSpace(c.Text) ||
                LiveAutoProjectionEngine.NormalizeAsciiUpper(learned.FullLyrics)
                    .Contains(LiveAutoProjectionEngine.NormalizeAsciiUpper(c.Text.Split('\n')[0]), StringComparison.Ordinal));
        if (video.Cues.Count == 0 && learned.Cues.Count > 0 && learnedCuesBelongHere)
        {
            video.Cues = learned.Cues.Select(c => new LyricCue
            {
                Seconds = c.Seconds,
                Text = c.Text,
                NeedsReview = false,
                IsManual = c.IsManual
            }).ToList();
            if (ReferenceEquals(_currentVideo, video) && _cues.Count == 0)
            {
                int fullLineCount = PlainLinesForAutoProjectionP35(video).Length;
                bool partialAutoLearned = fullLineCount >= 8 && video.Cues.Count < Math.Max(6, (int)(fullLineCount * 0.50));
                _isProvisionalHarmonicP35 = partialAutoLearned;
                _cuesAllowOcrReanchorP35 = partialAutoLearned;
                _cues.Clear();
                _cues.AddRange(video.Cues);
                RefreshCueList();
                _lastAutomaticCue = -1;
                if (partialAutoLearned)
                    AppLog.Info($"V438-P35 cofre parcial detectado id={video.VideoId}: cues={video.Cues.Count}/{fullLineCount} linhas -> liberado para preparo completo");
            }
            changed = true;
        }
        if (changed)
        {
            _autoProjStateP35.SetBackgroundSyncStage($"Auto-projeção IA: carregada do cofre aprendido ({video.Cues.Count} frases)");
            AppLog.Info($"V438-P35 cofre library-auto-learned.json hidratou {video.VideoId}: cues={video.Cues.Count} lyricsChars={video.FullLyrics?.Length ?? 0}");
        }
    }

    private void OnPlaybackEndedP35()
    {
        _clearedGapForCueIndexP35 = -1;
        _lastTrackedTimedCueIndexP35 = -2;
        _isProvisionalHarmonicP35 = false;
        _cuesAllowOcrReanchorP35 = false;
        _ocrLinePersistenceCountP35.Clear();
        _ocrPersistenceVideoIdP35 = "";
        _lastLineChangeSecondsP35 = double.NaN;
        _endOfSongClearedP35 = false;
        _pendingBackwardOcrPageP35 = -1;
        _autoProjStateP35.OnPlaybackEnded();
        UpdateEngineStatusPanel();
    }

    private void OnPlaybackResumedOrStartedP35()
    {
        if (!AutoProjectionEnabledP35 || !_autoProjStateP35.CanAutoProject || _manualProjectionMode) return;
        if (ProjectionPreviewText is not null &&
            string.Equals(ProjectionPreviewText.Text, "Música encerrada. Projeção musical inativa.", StringComparison.Ordinal))
        {
            ProjectionPreviewText.Text = "Aguardando a próxima frase...";
        }
        if (_cues.Count > 0 && _lastAutomaticCue < 0)
        {
            var idx = FindActiveCue(GetPlaybackSeconds());
            if (idx >= 0)
            {
                _lastAutomaticCue = idx;
                PublishAutoProjectionCueBlockP35(idx);
            }
        }
        UpdateEngineStatusPanel();
    }

    private void ScheduleStartupMotorUpdateCheckP35()
    {
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(15));
                var result = await UpdateCheckService.CheckMotorStatusAsync(CancellationToken.None);
                AppLog.Info($"V438-P35 verificação inicial do motor: {result.SummaryLine}");
                if (result.YtDlpUpdateAvailable)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (string.IsNullOrWhiteSpace(_autoProjStateP35.BackgroundSyncStage))
                        {
                            _autoProjStateP35.SetBackgroundSyncStage(result.SummaryLine);
                            UpdateEngineStatusPanel();
                        }
                    }));
                }
            }
            catch { /* non-blocking startup check */ }
        });
    }

    private async void MotorUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (MotorUpdateButton is not null) MotorUpdateButton.IsEnabled = false;
        try
        {
            StatusText.Text = "Verificando atualizações do motor e das ferramentas locais...";
            var check = await UpdateCheckService.CheckMotorStatusAsync(CancellationToken.None);
            var ytInfo = check.YtDlpUpdateAvailable
                ? $"{check.YtDlpCurrentVersion} -> {check.YtDlpLatestVersion} (atualização disponível)"
                : $"{check.YtDlpCurrentVersion}" + (string.IsNullOrWhiteSpace(check.YtDlpLatestVersion) ? " (sem consulta online)" : " (atualizado)");
            var msg =
                $"Compilação do Lyravoxen: {check.CurrentBuildDate}\n" +
                $"yt-dlp: {ytInfo}\n" +
                $"Whisper NoAVX (x64): {(check.WhisperNoAvxReady ? "OK" : "ausente")}\n" +
                $"ffmpeg: {(check.FfmpegReady ? "OK" : "ausente")}\n" +
                $"Tesseract OCR: {(check.TesseractReady ? "OK" : "ausente")}";

            if (check.YtDlpUpdateAvailable)
            {
                var answer = System.Windows.MessageBox.Show(
                    this,
                    msg + "\n\nDeseja atualizar o yt-dlp agora?",
                    "Atualizar motor",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);
                if (answer == MessageBoxResult.Yes)
                {
                    StatusText.Text = "Atualizando yt-dlp...";
                    var (ok, output) = await UpdateCheckService.TryUpdateYtDlpAsync(CancellationToken.None);
                    StatusText.Text = ok ? "yt-dlp atualizado com sucesso." : "Falha ao atualizar o yt-dlp.";
                    System.Windows.MessageBox.Show(
                        this,
                        (ok ? "Atualização concluída:\n\n" : "Não foi possível atualizar:\n\n") + output,
                        "Atualizar motor",
                        MessageBoxButton.OK,
                        ok ? MessageBoxImage.Information : MessageBoxImage.Warning);
                }
                else
                {
                    StatusText.Text = check.SummaryLine;
                }
            }
            else
            {
                StatusText.Text = check.SummaryLine;
                System.Windows.MessageBox.Show(this, msg, "Atualizar motor", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = "Não foi possível verificar atualizações do motor: " + ex.Message;
        }
        finally
        {
            if (MotorUpdateButton is not null) MotorUpdateButton.IsEnabled = true;
        }
    }

    private void OnLiveVisualCardsObservedP35(LibraryVideo video, VisibleCard[] cards)
    {
        if (!AutoProjectionEnabledP35 || !_autoProjStateP35.CanAutoProject) return;
        if (!ReferenceEquals(_currentVideo, video) || LiveAutoProjectionBlockedByHoldP35) return;
        if (_manualProjectionMode || _manualDraftProjectionActive || _playbackEnded) return;
        if (cards is null || cards.Length == 0) return;

        _ocrSeenForCurrentVideoP35 = true;
        // When confirmed manual/auto-learned timed cues are already loaded, do not let live OCR jump over them;
        // provisional harmonic / OCR-reanchored cues remain open to continuous live OCR re-anchoring.
        if (_cues.Count >= 4 && !_isProvisionalHarmonicP35 && !_cuesAllowOcrReanchorP35) return;

        var latest = cards[^1];
        var playbackSeconds = GetPlaybackSeconds();
        if (!string.IsNullOrWhiteSpace(latest.text) && double.IsFinite(playbackSeconds))
        {
            _lastOcrVisibleTextSecondsP35 = playbackSeconds;
            _syncSupervisorP35.RecordOcrVisibleText(video.VideoId, playbackSeconds);
        }
        var plainLines = PlainLinesForAutoProjectionP35(video);

        // Case A: match OCR card against clean full lyric lines (tolerating dropped & glued OCR words).
        if (plainLines.Length >= 2)
        {
            bool rewound = double.IsFinite(_lastOcrPlaybackSecondsP35) && playbackSeconds < _lastOcrPlaybackSecondsP35 - 6.0;
            if (rewound) _pendingBackwardOcrPageP35 = -1;

            if (_ocrPersistenceVideoIdP35 != video.VideoId)
            {
                _ocrPersistenceVideoIdP35 = video.VideoId;
                _ocrLinePersistenceCountP35.Clear();
            }
            var rawCardLines = (latest.text ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            var seenInBatch = new HashSet<string>(StringComparer.Ordinal);
            foreach (var rl in rawCardLines)
            {
                var normLine = LiveAutoProjectionEngine.NormalizeAsciiUpper(rl);
                if (normLine.Length >= 4 && seenInBatch.Add(normLine))
                    _ocrLinePersistenceCountP35[normLine] = _ocrLinePersistenceCountP35.TryGetValue(normLine, out var cnt) ? cnt + 1 : 1;
            }
            var filteredOcrText = LiveAutoProjectionEngine.FilterPersistentStaticLines(
                latest.text, _ocrLinePersistenceCountP35, video.TrackName ?? video.Title, video.Artist, minPersistentBatches: 3);
            var ocrForMatch = !string.IsNullOrWhiteSpace(filteredOcrText) ? filteredOcrText : latest.text;

            var match = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
                plainLines,
                ocrForMatch,
                Math.Max(0, _autoProjStateP35.CurrentBlockIndex),
                _maxProjectionLines,
                enforceMonotonicForward: !rewound);
            if (match is not null)
            {
                int linesPerPage = Math.Clamp(_maxProjectionLines, 1, 10);
                int currentPageStart = _autoProjStateP35.CurrentBlockIndex >= 0
                    ? (_autoProjStateP35.CurrentBlockIndex / linesPerPage) * linesPerPage
                    : -1;
                int candPageStart = (match.StartLine / linesPerPage) * linesPerPage;
                if (!rewound && currentPageStart >= 0 && candPageStart < currentPageStart)
                {
                    if (match.Confidence < 0.96 || _pendingBackwardOcrPageP35 != candPageStart)
                    {
                        _pendingBackwardOcrPageP35 = candPageStart;
                        return;
                    }
                }
                _pendingBackwardOcrPageP35 = -1;
                _lastOcrPlaybackSecondsP35 = playbackSeconds;
                _syncSupervisorP35.EvaluateAuthority(video.VideoId, SyncAuthorityMode.OcrVisual, "OCR", match.Confidence, playbackSeconds);
                if ((_isProvisionalHarmonicP35 || _cuesAllowOcrReanchorP35) && _cues.Count >= 2 && match.StartLine < _cues.Count)
                {
                    bool firstTakeover = _isProvisionalHarmonicP35;
                    _isProvisionalHarmonicP35 = false;
                    _cuesAllowOcrReanchorP35 = true;
                    LiveAutoProjectionEngine.ReanchorCuesToOcrHit(_cues, match.StartLine, playbackSeconds, _playerDurationSeconds);
                    _currentVideo.Cues = _cues.ToList();
                    _lastAutomaticCue = match.StartLine;
                    _lastLineChangeSecondsP35 = playbackSeconds;
                    RefreshCueList();
                    if (firstTakeover)
                        AppLog.Info($"V438-P35 OCR ao vivo ancorou Harmonia/Estrutura (sem apagar cues) id={video.VideoId} linha={match.StartLine + 1}/{_cues.Count} t={playbackSeconds:F1}s");
                }

                var decision = _autoProjStateP35.OnMatchedBlock(
                    match.StartLine, plainLines.Length, match.CleanBlockText, match.NextBlockText, playbackSeconds, "ocr_matched",
                    refreshActivityOnSameText: true);

                // Record learned cue timestamp for progressive & end-of-song sidecar persistence.
                if (!_learnedOcrCuesP35.ContainsKey(match.StartLine) && double.IsFinite(latest.start) && latest.start >= 0)
                {
                    _learnedOcrCuesVideoIdP35 = video.VideoId;
                    _learnedOcrPlainP35 = string.Join("\n", plainLines);
                    _learnedOcrCuesP35[match.StartLine] = (latest.start, match.CleanBlockText);
                    if (_learnedOcrCuesP35.Count >= 4 && _learnedOcrCuesP35.Count % 4 == 0)
                        SaveLearnedOcrCuesSnapshotP35(video, plainLines);
                }

                if (decision.ShouldProject)
                {
                    PublishAutoProjectionLyricP35(decision.Text);
                    if (NextProjectionPreviewText is not null)
                        NextProjectionPreviewText.Text = "Próxima: " + decision.NextText;
                    StatusText.Text = $"Auto-projeção IA (OCR + letra limpa): linha {match.StartLine + 1}/{plainLines.Length}.";
                    AppLog.Info($"V438-P35 OCR->Letra projetada id={video.VideoId} linha={match.StartLine + 1}/{plainLines.Length} conf={match.Confidence:F2} dist={match.DistinctiveWordsMatched}");
                }
                UpdateEngineStatusPanel();
                return;
            }
        }

        // Case B: when no catalog lyric & no timed cues exist yet, allow ONLY strictly cleaned,
        // multi-frame stable karaoke text (rejecting watermarks, clocks, titles, and noisy fragments).
        if (plainLines.Length < 2 && !_priorityLyricsPendingP35 && _cues.Count == 0)
        {
            var cleanFallback = LiveAutoProjectionEngine.TryCleanOcrFallback(
                latest.text, video.TrackName ?? video.Title, video.Artist);
            if (!string.IsNullOrWhiteSpace(cleanFallback))
            {
                var normFb = LiveAutoProjectionEngine.NormalizeAsciiUpper(cleanFallback);
                bool stable = (!latest.isUnconfirmedSnapshot && cards.Length >= 2) ||
                    string.Equals(_lastCleanOcrFallbackNormP35, normFb, StringComparison.Ordinal);
                _lastCleanOcrFallbackNormP35 = normFb;
                if (stable)
                {
                    var fbDecision = _autoProjStateP35.OnFallbackOcr(cleanFallback, playbackSeconds);
                    if (fbDecision.ShouldProject)
                    {
                        PublishAutoProjectionLyricP35(fbDecision.Text);
                        if (NextProjectionPreviewText is not null) NextProjectionPreviewText.Text = "Próxima: —";
                        StatusText.Text = "Auto-projeção IA (legenda limpa da tela).";
                        AppLog.Info($"V438-P35 OCR limpo (sem catálogo) projetado id={video.VideoId} chars={fbDecision.Text.Length}");
                    }
                    UpdateEngineStatusPanel();
                    return;
                }
            }
            _autoProjStateP35.SetBackgroundSyncStage("Auto-projeção IA: aguardando letra limpa da tela");
            UpdateEngineStatusPanel();
        }
    }

    internal void NotifyOcrFrameSawTextP35(string? videoId)
    {
        if (_currentVideo is null || (!string.IsNullOrEmpty(videoId) && _currentVideo.VideoId != videoId)) return;
        var sec = GetPlaybackSeconds();
        if (double.IsFinite(sec) && sec >= 0)
        {
            _lastOcrVisibleTextSecondsP35 = sec;
            _syncSupervisorP35.RecordOcrVisibleText(_currentVideo.VideoId, sec);
        }
    }

    private void TickLiveAutoProjectionP35(int state, double seconds)
    {
        if (state != 1 || _currentVideo is not { } video) return;
        if (AutoProjectionEnabledP35 && _autoProjStateP35.ManualOverrideActive && string.Equals(_manualOverrideReasonP35, "exit_projection", StringComparison.Ordinal) && (DateTimeOffset.UtcNow - _manualOverrideAtUtcP35) >= TimeSpan.FromSeconds(15))
        {
            _manualOverrideReasonP35 = "";
            _autoProjStateP35.ResumeAuto();
            AppLog.Info($"V438-P35 auto-projeção retomada automaticamente após pausa temporária (exit_projection) id={video.VideoId}");
            UpdateEngineStatusPanel();
        }
        if (!AutoProjectionEnabledP35 || !_autoProjStateP35.CanAutoProject) return;
        if (LiveAutoProjectionBlockedByHoldP35 || _manualProjectionMode || _playbackEnded) return;

        if (!double.IsFinite(_videoStartedPlaySecondsP35))
            _videoStartedPlaySecondsP35 = seconds;

        // Track lyric activity when timed cues advance normally, and auto-clear during long (>= 12s) instrumental intervals.
        if (_cues.Count > 0 && _lastAutomaticCue >= 0 && _lastAutomaticCue < _cues.Count)
        {
            var activeCue = _cues[_lastAutomaticCue];
            bool cueChanged = _lastAutomaticCue != _lastTrackedTimedCueIndexP35;
            if (cueChanged)
            {
                _lastTrackedTimedCueIndexP35 = _lastAutomaticCue;
                _clearedGapForCueIndexP35 = -1;
                _lastLineChangeSecondsP35 = seconds;
                _endOfSongClearedP35 = false;
            }
            if (activeCue is not null && !string.IsNullOrWhiteSpace(activeCue.Text))
            {
                var nextText = _lastAutomaticCue + 1 < _cues.Count ? _cues[_lastAutomaticCue + 1].Text : "—";
                _autoProjStateP35.OnMatchedBlock(
                    _lastAutomaticCue, _cues.Count, activeCue.Text, nextText, seconds, "audio_ref",
                    refreshActivityOnSameText: cueChanged);
            }

            bool hasRecentOcr = _syncSupervisorP35.HasRecentOcrText(seconds, 12.0) ||
                (double.IsFinite(_lastOcrVisibleTextSecondsP35) && seconds - _lastOcrVisibleTextSecondsP35 < 12.0);

            bool hasNextTimedCue = _lastAutomaticCue + 1 < _cues.Count;
            if (hasNextTimedCue && _clearedGapForCueIndexP35 != _lastAutomaticCue && !hasRecentOcr)
            {
                double curStart = _cues[_lastAutomaticCue].Seconds;
                double nextStart = _cues[_lastAutomaticCue + 1].Seconds;
                if (nextStart - curStart >= 16.0 && seconds - curStart >= 8.0 && nextStart - seconds >= 5.0)
                {
                    _clearedGapForCueIndexP35 = _lastAutomaticCue;
                    PublishProjectionOnly("");
                    if (ProjectionPreviewText is not null)
                        ProjectionPreviewText.Text = "Intervalo instrumental (telão limpo automaticamente)...";
                    ClearHolyricsWordSlides();
                    if (_holyricsEnabled && _holyrics.IsConfigured)
                        _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseQuickAsync());
                    AppLog.Info($"V438-P35 intervalo instrumental (cues): telão limpo automaticamente id={video.VideoId} t={seconds:F1}s");
                    UpdateEngineStatusPanel();
                }
            }
        }
        else if (_cues.Count == 0 && WorkspaceTabs.SelectedItem != BibleWorkspaceTab && !_syncSupervisorP35.HasRecentOcrText(seconds, 14.0) && (!double.IsFinite(_lastOcrVisibleTextSecondsP35) || seconds - _lastOcrVisibleTextSecondsP35 >= 14.0) && _autoProjStateP35.EvaluateInstrumentalGap(seconds, 14.0, false, double.NaN))
        {
            // Live OCR mode: clear projection if >= 10s elapsed without any valid OCR lyric card while playing.
            PublishProjectionOnly("");
            if (ProjectionPreviewText is not null)
                ProjectionPreviewText.Text = "Intervalo instrumental (telão limpo automaticamente)...";
            ClearHolyricsWordSlides();
            if (_holyricsEnabled && _holyrics.IsConfigured)
                _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseQuickAsync());
            AppLog.Info($"V438-P35 intervalo instrumental (OCR): telão limpo automaticamente id={video.VideoId} t={seconds:F1}s");
            UpdateEngineStatusPanel();
        }

        // Generic end-of-song auto-clear so the last block never stays stuck during outro/fade-out.
        if (!_endOfSongClearedP35 && !string.IsNullOrWhiteSpace(_currentProjectedLyric) && _playerDurationSeconds > 20.0)
        {
            double sinceLastChange = double.IsFinite(_lastLineChangeSecondsP35) ? Math.Max(0, seconds - _lastLineChangeSecondsP35) : 0;
            bool recentOcrShort = _syncSupervisorP35.HasRecentOcrText(seconds, 4.0) ||
                (double.IsFinite(_lastOcrVisibleTextSecondsP35) && seconds - _lastOcrVisibleTextSecondsP35 < 4.0);
            int curLine = _cues.Count > 0 ? _lastAutomaticCue : _autoProjStateP35.CurrentBlockIndex;
            int totLines = _cues.Count > 0 ? _cues.Count : _autoProjStateP35.TotalBlocks;
            if (LiveAutoProjectionEngine.ShouldClearForEndOfSong(
                seconds, _playerDurationSeconds, curLine, totLines, _maxProjectionLines, sinceLastChange, recentOcrShort))
            {
                _endOfSongClearedP35 = true;
                PublishProjectionOnly("");
                if (ProjectionPreviewText is not null)
                    ProjectionPreviewText.Text = "Fim da música (telão limpo automaticamente).";
                ClearHolyricsWordSlides();
                if (_holyricsEnabled && _holyrics.IsConfigured)
                    _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseQuickAsync());
                AppLog.Info($"V438-P35 fim da música: telão limpo automaticamente id={video.VideoId} t={seconds:F1}s/{_playerDurationSeconds:F1}s");
                UpdateEngineStatusPanel();
            }
        }

        // Trigger background audio-reference sync for static-cover / untimed / provisional playbacks.
        if ((_cues.Count == 0 || _isProvisionalHarmonicP35) &&
            !_priorityLyricsPendingP35 &&
            _bgAudioSyncVideoIdP35 != video.VideoId &&
            !string.IsNullOrWhiteSpace(video.VideoId) &&
            !video.IsOffline &&
            _aiPreparationMode != AiPreparationMode.Offline)
        {
            bool waitedEnoughForOcr = (seconds - _videoStartedPlaySecondsP35 >= 6.0) || !_ocrSeenForCurrentVideoP35;
            if (waitedEnoughForOcr && seconds >= 2.0)
                StartBackgroundAudioSyncP35(video);
        }
    }

    private void PublishAutoProjectionCueBlockP35(int idx)
    {
        bool bypass = CurrentRecordingLyricsHeld && AutoProjectionBypassesStaleHoldP35;
        _autoProjectionPublishBypassHoldP35 = bypass;
        try { PublishCueBlock(idx); }
        finally { _autoProjectionPublishBypassHoldP35 = false; }
    }

    private void PublishAutoProjectionLyricP35(string text)
    {
        bool bypass = LiveHeldBlocksVisualObservationP35 == false && CurrentRecordingLyricsHeld && AutoProjectionBypassesStaleHoldP35;
        _autoProjectionPublishBypassHoldP35 = bypass;
        try { PublishLyric(text); }
        finally { _autoProjectionPublishBypassHoldP35 = false; }
    }

    internal bool AutoProjectionHoldBypassActiveForPublishP35 =>
        AutoProjectionBypassesStaleHoldP35;

    /// <summary>Background Pedidos checks wait (bounded) while the current song still has no lyric.</summary>
    internal async Task WaitForCurrentSongLyricPriorityP35Async()
    {
        var start = Environment.TickCount64;
        while (_priorityLyricsPendingP35 && Environment.TickCount64 - start < 20000)
            await Task.Delay(250);
    }

    private void StartPriorityLyricLookupP35(LibraryVideo video)
    {
        var videoId = video.VideoId;
        if (string.IsNullOrWhiteSpace(videoId) || video.IsOffline) return;
        if (_aiPreparationMode == AiPreparationMode.Offline) return;
        if (_priorityLyricsVideoIdP35 == videoId && (_priorityLyricsPendingP35 || !string.IsNullOrWhiteSpace(_priorityLyricsTextP35))) return;
        if (PlainLinesForAutoProjectionP35(video).Length >= 2) return;

        _priorityLyricsVideoIdP35 = videoId;
        _priorityLyricsTextP35 = "";
        _priorityLyricsPendingP35 = true;
        var rawTrack = !string.IsNullOrWhiteSpace(video.TrackName) ? video.TrackName : video.Title;
        var rawArtist = video.Artist ?? "";
        _autoProjStateP35.SetBackgroundSyncStage("Auto-projeção IA: buscando letra da música atual (prioridade)");
        AppLog.Info($"V438-P35 busca prioritária de letra iniciada id={videoId}");

        _ = Task.Run(async () =>
        {
            var sw = Stopwatch.StartNew();
            string? plain = null;
            double candidateDur = _playerDurationSeconds;
            List<LyricCue> earlyProvisionalCues = new();
            string earlySource = "estrutura";
            try
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(18));
                var oEmbed = await FastLookaheadSyncService.FetchYouTubeOEmbedAsync(videoId, timeout.Token);
                var (effTrack, effArtist) = FastLookaheadSyncService.ResolveEffectiveTitleAndArtist(rawTrack, rawArtist, oEmbed);
                var spec = FastLookaheadSyncService.CleanTrackAndArtistForSearch(effTrack, effArtist);
                var (bestTimed, bestPlain) = await FastLookaheadSyncService.SearchBestLrcLibAsync(spec, _playerDurationSeconds, timeout.Token);
                plain = bestTimed?.PlainLyrics ?? bestPlain?.PlainLyrics;
                if (candidateDur <= 10)
                    candidateDur = bestTimed?.DurationSeconds > 10 ? bestTimed.DurationSeconds
                        : (bestPlain?.DurationSeconds > 10 ? bestPlain.DurationSeconds : 0);
                if (string.IsNullOrWhiteSpace(plain) && !string.IsNullOrWhiteSpace(spec.PrimaryTrack))
                {
                    var search = await LyricsPreviewService.SearchCandidatesAsync(spec.PrimaryTrack, spec.PrimaryArtist);
                    if (search.Ok || search.Candidates.Count > 0)
                    {
                        bool requireArtist = !spec.UploaderLooksLikePlaybackChannel && !string.IsNullOrWhiteSpace(spec.PrimaryArtist);
                        plain = search.Candidates
                            .Where(c => !string.IsNullOrWhiteSpace(c.PlainText) && (c.ArtistMatches || (!requireArtist && c.MatchScore >= 0.75)))
                            .OrderByDescending(c => c.ArtistMatches)
                            .ThenByDescending(c => c.MatchScore)
                            .FirstOrDefault()?.PlainText;
                    }
                }
                if (string.IsNullOrWhiteSpace(plain) && !string.IsNullOrWhiteSpace(spec.PrimaryTrack))
                {
                    var letras = await FastLookaheadSyncService.SearchBestLetrasMusBrPlainAsync(spec, timeout.Token);
                    if (letras is not null) plain = letras.PlainLyrics;
                }
                if (!string.IsNullOrWhiteSpace(plain))
                {
                    var earlyLines = plain!.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).Where(l => l.Length >= 2 && !l.StartsWith("[")).ToArray();
                    if (earlyLines.Length >= 4)
                    {
                        var cachedWav = FastLookaheadSyncService.GetCachedAudioWavPath(videoId, 16000);
                        bool hasCachedWav = File.Exists(cachedWav);
                        double durForEarly = candidateDur > 10 ? candidateDur : (_playerDurationSeconds > 10 ? _playerDurationSeconds : 240.0);
                        earlySource = hasCachedWav ? "melodia-cache" : "estrutura-provisoria";
                        earlyProvisionalCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyStructure(
                            hasCachedWav ? cachedWav : "", earlyLines, durForEarly, timeout.Token);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Info($"V438-P35 busca prioritária de letra falhou id={videoId}: {ex.Message}");
            }

            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (_currentVideo?.VideoId != videoId) { _priorityLyricsPendingP35 = false; return; }
                _priorityLyricsPendingP35 = false;
                if (!string.IsNullOrWhiteSpace(plain))
                {
                    _priorityLyricsTextP35 = plain!;
                    if (string.IsNullOrWhiteSpace(_currentVideo.FullLyrics) && !ExplicitSessionLyricsOptOutP35)
                        _currentVideo.FullLyrics = plain!;
                    var count = PlainLinesForAutoProjectionP35(_currentVideo).Length;
                    _autoProjStateP35.SetBackgroundSyncStage($"Auto-projeção IA: letra limpa encontrada ({count} linhas); projetando provisório");
                    AppLog.Info($"V438-P35 busca prioritária de letra concluída id={videoId} linhas={count} ms={sw.ElapsedMilliseconds}");

                    if (_cues.Count == 0 && earlyProvisionalCues.Count >= 4 && !LiveAutoProjectionBlockedByHoldP35)
                    {
                        var sup = _syncSupervisorP35.EvaluateAuthority(videoId, SyncAuthorityMode.HarmonyProvisional, "Harmonia", 0.60, GetPlaybackSeconds());
                        if (sup.Accepted)
                        {
                            _isProvisionalHarmonicP35 = true;
                            _cuesAllowOcrReanchorP35 = true;
                            _endOfSongClearedP35 = false;
                            _currentVideo.Cues = earlyProvisionalCues;
                            _cues.Clear();
                            _cues.AddRange(earlyProvisionalCues);
                            RefreshCueList();
                            _lastAutomaticCue = -1;
                            AppLog.Info($"V438-P35 projeção provisória imediata ({earlySource}) id={videoId} cues={earlyProvisionalCues.Count} ms={sw.ElapsedMilliseconds}");
                            if (AutoProjectionEnabledP35 && !_manualProjectionMode && !_playbackEnded)
                            {
                                var nowSec = GetPlaybackSeconds();
                                var idx = FindActiveCue(nowSec);
                                if (idx < 0 && _cues.Count > 0 && nowSec >= Math.Max(0, _cues[0].Seconds - 1.5))
                                    idx = 0;
                                if (idx >= 0)
                                {
                                    _lastAutomaticCue = idx;
                                    _lastLineChangeSecondsP35 = nowSec;
                                    PublishAutoProjectionCueBlockP35(idx);
                                    TickLiveAutoProjectionP35(1, nowSec);
                                }
                            }
                        }
                    }
                }
                else
                {
                    AppLog.Info($"V438-P35 busca prioritária de letra sem resultado id={videoId} ms={sw.ElapsedMilliseconds}");
                }
                UpdateEngineStatusPanel();
            }));
        });
    }

    private void CancelBackgroundAudioSyncP35()
    {
        try { _fastLookaheadLowerPrioCtsP35?.Cancel(); } catch { }
        try { _bgAudioSyncCtsP35?.Cancel(); } catch { }
        try { _bgAudioSyncCtsP35?.Dispose(); } catch { }
        _bgAudioSyncCtsP35 = null;
        _bgAudioSyncVideoIdP35 = "";
        _liveAudioSyncActiveP35 = false;
    }

    private void StartBackgroundAudioSyncP35(LibraryVideo video)
    {
        // Preempt any background Pedidos queue prep IMMEDIATELY for the live playing song.
        CancelBackgroundAudioSyncP35();
        _liveAudioSyncActiveP35 = true;
        _bgAudioSyncVideoIdP35 = video.VideoId;
        var cts = new CancellationTokenSource();
        _bgAudioSyncCtsP35 = cts;
        var videoId = video.VideoId;
        var track = !string.IsNullOrWhiteSpace(video.TrackName) ? video.TrackName : video.Title;
        var artist = video.Artist ?? "";
        var expectedDuration = _playerDurationSeconds;

        _autoProjStateP35.SetBackgroundSyncStage("Buscando letra e tempos em segundo plano...");
        UpdateEngineStatusPanel();

        _ = Task.Run(async () =>
        {
            try
            {
                await RunBackgroundAudioSyncP35Async(videoId, track, artist, expectedDuration, cts.Token);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                AppLog.Info($"V438-P35 preparo automático em segundo plano ({videoId}): {ex.Message}");
            }
            finally
            {
                if (ReferenceEquals(_bgAudioSyncCtsP35, cts))
                    _liveAudioSyncActiveP35 = false;
            }
        }, cts.Token);
    }

    private async Task RunBackgroundAudioSyncP35Async(
        string videoId, string rawTrack, string rawArtist, double playbackDuration, CancellationToken ct)
    {
        // Strict 1-song-at-a-time gate so 4-core PCs stay light and responsive.
        await _fastLookaheadGateP35.WaitAsync(ct);
        try
        {
            var sw = Stopwatch.StartNew();
            var ytDlp = FastLookaheadSyncService.ResolveYtDlpPath();
            var ffmpeg = FastLookaheadSyncService.ResolveFfmpegPath();

            var oEmbed = await FastLookaheadSyncService.FetchYouTubeOEmbedAsync(videoId, ct);
            var (effectiveTitle, effectiveArtist) = FastLookaheadSyncService.ResolveEffectiveTitleAndArtist(rawTrack, rawArtist, oEmbed);
            string effectiveDescription = "";

            if ((string.IsNullOrWhiteSpace(effectiveTitle) || playbackDuration <= 0) && !string.IsNullOrWhiteSpace(ytDlp))
            {
                var meta = await FastLookaheadSyncService.FetchVideoMetadataQuickAsync(ytDlp, videoId, ct);
                if (meta is not null)
                {
                    if (string.IsNullOrWhiteSpace(effectiveTitle)) effectiveTitle = meta.Title;
                    if (string.IsNullOrWhiteSpace(effectiveArtist)) effectiveArtist = meta.Uploader;
                    if (playbackDuration <= 0 && meta.DurationSeconds > 0) playbackDuration = meta.DurationSeconds;
                    effectiveDescription = meta.Description;
                }
            }

            var spec = FastLookaheadSyncService.CleanTrackAndArtistForSearch(effectiveTitle, effectiveArtist, effectiveDescription);
            if (string.IsNullOrWhiteSpace(spec.PrimaryTrack)) return;

            AppLog.Info($"V438-P35 preparo rápido iniciado id={videoId} track='{spec.PrimaryTrack}' artist='{spec.PrimaryArtist}' dur={playbackDuration:F1}s");

            var (bestTimed, bestPlain) = await FastLookaheadSyncService.SearchBestLrcLibAsync(spec, playbackDuration, ct);
            ct.ThrowIfCancellationRequested();

            var chosenPlain = bestTimed?.PlainLyrics ?? bestPlain?.PlainLyrics ?? "";
            if (bestTimed is null && string.IsNullOrWhiteSpace(chosenPlain))
            {
                // LRCLIB sem correspondência verificada: busca genérica de letra simples no Letras.mus.br.
                var letras = await FastLookaheadSyncService.SearchBestLetrasMusBrPlainAsync(spec, ct);
                ct.ThrowIfCancellationRequested();
                if (letras is not null && !string.IsNullOrWhiteSpace(letras.PlainLyrics))
                {
                    chosenPlain = letras.PlainLyrics;
                    AppLog.Info($"V438-P35 letra simples obtida no Letras.mus.br id={videoId} match={letras.TrackName}/{letras.ArtistName} chars={chosenPlain.Length}");
                }
            }
            if (!string.IsNullOrWhiteSpace(chosenPlain))
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (_currentVideo?.VideoId == videoId && string.IsNullOrWhiteSpace(_currentVideo.FullLyrics) && !ExplicitSessionLyricsOptOutP35)
                    {
                        _currentVideo.FullLyrics = chosenPlain;
                        AppLog.Info($"V438-P35 letra limpa hidratada id={videoId} chars={chosenPlain.Length}");
                    }
                }));
            }

            List<LyricCue>? promotedCues = null;
            string sourceLabel = "lrclib_timed";

            if (bestTimed is null && string.IsNullOrWhiteSpace(chosenPlain))
            {
                {
                    var (ytCues, ytDetail) = await FastLookaheadSyncService.RunYouTubeCaptionsFallbackAsync(ytDlp ?? "", videoId, ct);
                    if (ytCues.Count >= 4)
                    {
                        promotedCues = ytCues;
                        sourceLabel = "yt_captions";
                        chosenPlain = string.Join("\n", ytCues.Select(c => c.Text));
                        AppLog.Info($"V438-P35 legendas YouTube obtidas id={videoId} {ytDetail}");
                    }
                }

                if (promotedCues is null)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (_currentVideo?.VideoId == videoId)
                        {
                            _autoProjStateP35.SetBackgroundSyncStage("Auto-projeção IA: aguardando letra (nenhum catálogo encontrado)");
                            UpdateEngineStatusPanel();
                        }
                    }));
                    return;
                }
            }

            var rawCues = bestTimed?.TimedCues
                .Where(c => c is not null && !string.IsNullOrWhiteSpace(c.Text) && double.IsFinite(c.Seconds) && c.Seconds >= 0)
                .OrderBy(c => c.Seconds)
                .ToList() ?? new List<LyricCue>();

            // Step 1.5: Project provisional structure/melody cues IMMEDIATELY before slow Step 2 audio downloads
            // so live projection never waits 20-30s for 12-semitone vocal-reference alignment.
            if (!string.IsNullOrWhiteSpace(chosenPlain))
            {
                var preStep2Lines = chosenPlain.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).Where(l => l.Length >= 2 && !l.StartsWith("[")).ToArray();
                if (preStep2Lines.Length >= 4)
                {
                    var cached16 = FastLookaheadSyncService.GetCachedAudioWavPath(videoId, 16000);
                    bool hasCached16 = File.Exists(cached16);
                    double durPre = playbackDuration > 10 ? playbackDuration : 240.0;
                    var preCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyStructure(
                        hasCached16 ? cached16 : "", preStep2Lines, durPre, ct);
                    if (preCues.Count >= 4)
                    {
                        var prePlain = chosenPlain;
                        var preSrc = hasCached16 ? "melodia-cache" : "estrutura-pre-step2";
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            if (_currentVideo?.VideoId != videoId || LiveAutoProjectionBlockedByHoldP35) return;
                            if (_cues.Count > 0 && !_isProvisionalHarmonicP35) return;
                            if (_cues.Count >= preCues.Count && !hasCached16) return;
                            var sup = _syncSupervisorP35.EvaluateAuthority(videoId, SyncAuthorityMode.HarmonyProvisional, "Harmonia", 0.62, GetPlaybackSeconds());
                            if (!sup.Accepted) return;
                            _isProvisionalHarmonicP35 = true;
                            _cuesAllowOcrReanchorP35 = true;
                            _endOfSongClearedP35 = false;
                            _currentVideo.FullLyrics = prePlain;
                            _currentVideo.Cues = preCues;
                            _cues.Clear();
                            _cues.AddRange(preCues);
                            RefreshCueList();
                            _lastAutomaticCue = -1;
                            AppLog.Info($"V438-P35 projeção provisória pré-Step2 ({preSrc}) id={videoId} cues={preCues.Count} ms={sw.ElapsedMilliseconds}");
                            if (AutoProjectionEnabledP35 && !_manualProjectionMode && !_playbackEnded)
                            {
                                var nowSec = GetPlaybackSeconds();
                                var idx = FindActiveCue(nowSec);
                                if (idx < 0 && _cues.Count > 0 && nowSec >= Math.Max(0, _cues[0].Seconds - 1.5))
                                    idx = 0;
                                if (idx >= 0)
                                {
                                    _lastAutomaticCue = idx;
                                    _lastLineChangeSecondsP35 = nowSec;
                                    PublishAutoProjectionCueBlockP35(idx);
                                    TickLiveAutoProjectionP35(1, nowSec);
                                }
                            }
                            UpdateEngineStatusPanel();
                        }));
                    }
                }
            }

            // Step 2: 12-semitone audio alignment (reusing local offline audio before calling yt-dlp).
            if (rawCues.Count >= 4 && !string.IsNullOrWhiteSpace(ytDlp) && !string.IsNullOrWhiteSpace(ffmpeg))
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (_currentVideo?.VideoId == videoId)
                    {
                        _autoProjStateP35.SetBackgroundSyncStage("Alinhando áudio em segundo plano (12 semitons)...");
                        UpdateEngineStatusPanel();
                    }
                }));

                var localOfflinePath = TryFindLocalOfflineMediaPathP35(videoId);
                promotedCues = await TryAlignPlaybackAgainstVocalReferenceP35Async(
                    videoId, spec, rawCues, ytDlp, ffmpeg, localOfflinePath, ct);
                if (promotedCues is { Count: >= 4 })
                    sourceLabel = "audio_ref_12st";
            }

            // Step 3: Fast Visual Frame-OCR Lookahead fallback when audio alignment did not produce cues
            // and we have clean canonical lyrics (runs in-process Native438 Tesseract-5 at BelowNormal).
            var plainLines = chosenPlain.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n')
                .Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();

            // Step 3 (Fast Live Flow): Download playback audio ONCE (~5-8s), project IMMEDIATELY via
            // Harmonic/Energy structure (~0.3s) so Holyrics is never blank, then refine in background
            // via fast_frame_ocr (3-frame static-cover early abort) and Whisper+12st (reusing pbWav).
            if (promotedCues is null && plainLines.Length >= 4)
            {
                var localOfflinePath = TryFindLocalOfflineMediaPathP35(videoId);
                var pbTempDir = Path.Combine(Path.GetTempPath(), "lyravoxen-p35-pb-" + videoId + "-" + Guid.NewGuid().ToString("N")[..8]);
                List<LyricCue>? provisionalHarmonicCues = null;
                try
                {
                    string? pbWav = null;
                    Task<string?>? pbWavTask = null;
                    if (!string.IsNullOrWhiteSpace(ffmpeg))
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            if (_currentVideo?.VideoId == videoId)
                            {
                                _autoProjStateP35.SetBackgroundSyncStage("Baixando áudio da faixa para sincronismo rápido...");
                                UpdateEngineStatusPanel();
                            }
                        }));
                        pbWavTask = FastLookaheadSyncService.DownloadOrExtractPlaybackWavAsync(
                            ytDlp ?? "", ffmpeg, videoId, localOfflinePath, pbTempDir, ct, sampleRate: 16000);
                        // Wait up to 8s for real WAV download (instant on cache hit). If it takes longer,
                        // start projecting provisional cues at ~8s so the first verse is NEVER missed,
                        // then hot-swap cleanly to real WAV harmonic cues as soon as download completes.
                        var finished = await Task.WhenAny(pbWavTask, Task.Delay(TimeSpan.FromSeconds(2), ct));
                        if (finished == pbWavTask)
                            pbWav = await pbWavTask;
                    }

                    if (playbackDuration <= 0 && _playerDurationSeconds > 10)
                        playbackDuration = _playerDurationSeconds;

                    // NEVER fabricate envelope_only cues when both WAV and real song duration are missing!
                    if (pbWav is null && playbackDuration <= 0)
                    {
                        for (int waitStep = 0; waitStep < 15 && playbackDuration <= 0; waitStep++)
                        {
                            await Task.Delay(350, ct);
                            if (pbWavTask is { IsCompleted: true })
                            {
                                pbWav = await pbWavTask;
                                break;
                            }
                            if (_currentVideo?.VideoId == videoId && _playerDurationSeconds > 10)
                                playbackDuration = _playerDurationSeconds;
                        }
                    }

                    void ApplyEarlyHarmonicCues(List<LyricCue> harmCues, string stageLabel, bool allowReplaceProvisional)
                    {
                        var earlyPlain = chosenPlain;
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            if (_currentVideo?.VideoId != videoId || LiveAutoProjectionBlockedByHoldP35) return;
                            if (_cues.Count > 0 && !(allowReplaceProvisional && _isProvisionalHarmonicP35)) return;
                            var sup = _syncSupervisorP35.EvaluateAuthority(videoId, SyncAuthorityMode.HarmonyProvisional, "Harmonia", 0.65, GetPlaybackSeconds());
                            if (!sup.Accepted) return;
                            _isProvisionalHarmonicP35 = true;
                            _cuesAllowOcrReanchorP35 = true;
                            _endOfSongClearedP35 = false;
                            _currentVideo.FullLyrics = earlyPlain;
                            _currentVideo.Cues = harmCues;
                            _cues.Clear();
                            _cues.AddRange(harmCues);
                            RefreshCueList();
                            _lastAutomaticCue = -1;
                            _autoProjStateP35.SetBackgroundSyncStage($"{stageLabel}: {harmCues.Count} frases");
                            if (AutoProjectionBypassesStaleHoldP35)
                                _currentVideo.SyncReviewMessage = "";
                            if (AutoProjectionEnabledP35 && !_manualProjectionMode && !_playbackEnded)
                            {
                                var nowSec = GetPlaybackSeconds();
                                var idx = FindActiveCue(nowSec);
                                if (idx < 0 && _cues.Count > 0 && nowSec >= Math.Max(0, _cues[0].Seconds - 1.5))
                                    idx = 0;
                                if (idx >= 0)
                                {
                                    _lastAutomaticCue = idx;
                                    _lastLineChangeSecondsP35 = nowSec;
                                    PublishAutoProjectionCueBlockP35(idx);
                                    TickLiveAutoProjectionP35(1, nowSec);
                                }
                                else if (_cues.Count > 0)
                                {
                                    if (ProjectionPreviewText is not null) ProjectionPreviewText.Text = "Aguardando a próxima frase...";
                                    if (NextProjectionPreviewText is not null) NextProjectionPreviewText.Text = "Próxima: " + _cues[0].Text;
                                }
                                StatusText.Text = $"{stageLabel}: {harmCues.Count} frases.";
                            }
                            UpdateEngineStatusPanel();
                        }));
                    }

                    var earlyHarmCues = (pbWav is not null || playbackDuration > 10)
                        ? FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyStructure(pbWav ?? "", plainLines, playbackDuration, ct)
                        : new List<LyricCue>();
                    if (earlyHarmCues.Count >= 4)
                    {
                        provisionalHarmonicCues = earlyHarmCues;
                        AppLog.Info($"V438-P35 projeção antecipada Harmonia/Estrutura pronta id={videoId} wav={(pbWav is not null ? "ok" : "envelope_only")} cues={earlyHarmCues.Count} s={sw.Elapsed.TotalSeconds:F1}");
                        ApplyEarlyHarmonicCues(earlyHarmCues, "Auto-projeção IA ativa (Harmonia/Estrutura — refinando...)", allowReplaceProvisional: false);
                    }

                    // If pbWav was still downloading past 8s, await it now and hot-swap to REAL WAV harmonic cues!
                    if (pbWav is null && pbWavTask is not null)
                    {
                        pbWav = await pbWavTask;
                        if (pbWav is not null)
                        {
                            var realWavHarmCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyStructure(pbWav, plainLines, playbackDuration, ct);
                            if (realWavHarmCues.Count >= 4)
                            {
                                provisionalHarmonicCues = realWavHarmCues;
                                AppLog.Info($"V438-P35 atualização Harmonia/Áudio real pronta id={videoId} cues={realWavHarmCues.Count} s={sw.Elapsed.TotalSeconds:F1}");
                                ApplyEarlyHarmonicCues(realWavHarmCues, "Auto-projeção IA ativa (Áudio real — refinando...)", allowReplaceProvisional: true);
                            }
                        }
                    }

                    // Background refinement A: Fast Frame-OCR (with 15s download cap + 3-frame static-cover early abort).
                    if (promotedCues is null && !_ocrSeenForCurrentVideoP35 && !string.IsNullOrWhiteSpace(ytDlp) && !string.IsNullOrWhiteSpace(ffmpeg))
                    {
                        var tessFolder = Path.Combine(AppContext.BaseDirectory, "ai", "acoustic-shadow", "ocr");
                        if (File.Exists(Path.Combine(tessFolder, "libtesseract-5.dll")))
                        {
                            var ocrCues = await FastLookaheadSyncService.RunFastFrameOcrLookaheadAsync(
                                ytDlp, ffmpeg, videoId, plainLines,
                                (png, token) => FastLookaheadSyncService.ExtractTextFromTesseractTsv(Native438.Recognize(tessFolder, png, token)),
                                sampleStepSeconds: 2.5,
                                ct,
                                durationSeconds: playbackDuration);
                            if (ocrCues.Count >= 4)
                            {
                                promotedCues = ocrCues;
                                sourceLabel = "fast_frame_ocr";
                            }
                        }
                    }

                    // Background refinement B: Native Whisper.net (CpuNoAvx, 2 threads) + 12-semitone chroma, REUSING pbWav!
                    if (promotedCues is null &&
                        LiveAudioTranscriptionService.IsModelInstalled &&
                        !string.IsNullOrWhiteSpace(ytDlp) && !string.IsNullOrWhiteSpace(ffmpeg))
                    {
                        try
                        {
                            using var whisperTimeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
                            whisperTimeout.CancelAfter(TimeSpan.FromSeconds(85));
                            var (whisperCues, whisperDetail) = await FastLookaheadSyncService.RunVocalWhisperAndChromaAlignmentAsync(
                                ytDlp, ffmpeg, videoId, spec, plainLines, localOfflinePath,
                                (wavPath, token) => TranscribeWavWithNativeWhisperP35Async(wavPath, plainLines, token),
                                whisperTimeout.Token,
                                existingPlaybackWavPath: pbWav);
                            if (whisperCues.Count >= 4)
                            {
                                promotedCues = whisperCues;
                                sourceLabel = "vocal_whisper_12st";
                                AppLog.Info($"V438-P35 alinhamento vocal Whisper+12st id={videoId} {whisperDetail}");
                            }
                        }
                        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                        {
                            AppLog.Info($"V438-P35 alinhamento vocal Whisper+12st atingiu limite de 85s id={videoId}; mantendo estrutura harmônica");
                        }
                    }

                    if (promotedCues is null && provisionalHarmonicCues is { Count: >= 4 })
                    {
                        promotedCues = provisionalHarmonicCues;
                        sourceLabel = "harmonic_structure";
                    }
                }
                finally
                {
                    try { if (Directory.Exists(pbTempDir)) Directory.Delete(pbTempDir, true); } catch { }
                }
            }

            // Step 4: Fallback to LRCLIB timed cues when timeline fits cleanly inside playback duration.
            if (promotedCues is null && rawCues.Count >= 4)
            {
                double lastCueSec = rawCues[^1].Seconds;
                bool durationCompatible = playbackDuration <= 0 ||
                    (lastCueSec <= playbackDuration + 8.0 && Math.Abs(playbackDuration - lastCueSec) <= Math.Max(45.0, playbackDuration * 0.28));
                if (durationCompatible)
                {
                    promotedCues = rawCues.Select(c => new LyricCue
                    {
                        Seconds = Math.Max(0, Math.Round(c.Seconds, 3)),
                        Text = c.Text.Trim(),
                        NeedsReview = false,
                        IsManual = false
                    }).ToList();
                    sourceLabel = "lrclib_timed";
                }
            }

            if (promotedCues is null || promotedCues.Count < 4) return;
            ct.ThrowIfCancellationRequested();

            var fullLyricsText = !string.IsNullOrWhiteSpace(chosenPlain)
                ? chosenPlain
                : string.Join("\n", promotedCues.Select(c => c.Text));

            // NEVER persist provisional harmonic_structure timings as final learned cues!
            if (!string.Equals(sourceLabel, "harmonic_structure", StringComparison.Ordinal))
            {
                AutoLearnedLibraryStore.Shared.Save(new AutoLearnedEntry
                {
                    VideoId = videoId,
                    TrackName = spec.PrimaryTrack,
                    Artist = spec.PrimaryArtist,
                    Source = sourceLabel,
                    FullLyrics = fullLyricsText,
                    DurationSeconds = playbackDuration,
                    Cues = promotedCues
                });
            }

            AppLog.Info($"V438-P35 preparo rápido concluído id={videoId} origem={sourceLabel} cues={promotedCues.Count} s={sw.Elapsed.TotalSeconds:F1}");

            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (_currentVideo?.VideoId != videoId || LiveAutoProjectionBlockedByHoldP35) return;
                if (_cues.Count > 0 && !_isProvisionalHarmonicP35) return;

                var label = sourceLabel == "audio_ref_12st" ? "Áudio 12 tons"
                    : sourceLabel == "fast_frame_ocr" ? "OCR rápido"
                    : sourceLabel == "vocal_whisper_12st" ? "Voz Whisper + 12 tons"
                    : sourceLabel == "harmonic_structure" ? "Harmonia/Estrutura"
                    : sourceLabel == "yt_captions" ? "Legendas YouTube"
                    : "LRCLIB";

                if (_isProvisionalHarmonicP35 && sourceLabel == "harmonic_structure")
                {
                    _autoProjStateP35.SetBackgroundSyncStage($"Auto-projeção ativa ({label}): {promotedCues.Count} frases sincronizadas");
                    StatusText.Text = $"Auto-projeção IA ativa ({label}): {promotedCues.Count} frases sincronizadas.";
                    UpdateEngineStatusPanel();
                    return;
                }

                bool wasProvisional = _isProvisionalHarmonicP35;
                _isProvisionalHarmonicP35 = sourceLabel == "harmonic_structure";
                _currentVideo.FullLyrics = fullLyricsText;
                _currentVideo.Cues = promotedCues;
                _cues.Clear();
                _cues.AddRange(promotedCues);
                RefreshCueList();
                _lastAutomaticCue = -1;
                _autoProjStateP35.SetBackgroundSyncStage($"Auto-projeção ativa ({label}): {promotedCues.Count} frases sincronizadas");
                AppLog.Info($"V438-P35 cues {(wasProvisional ? "refinadas ao vivo (hot-swap)" : "promovidas ao vivo")} id={videoId} origem={sourceLabel} total={promotedCues.Count}");

                if (AutoProjectionBypassesStaleHoldP35)
                    _currentVideo.SyncReviewMessage = "";
                if (AutoProjectionEnabledP35 && !_manualProjectionMode && !_playbackEnded)
                {
                    var idx = FindActiveCue(GetPlaybackSeconds());
                    if (idx >= 0)
                    {
                        _lastAutomaticCue = idx;
                        PublishAutoProjectionCueBlockP35(idx);
                    }
                    else if (_cues.Count > 0)
                    {
                        if (ProjectionPreviewText is not null) ProjectionPreviewText.Text = "Aguardando a próxima frase...";
                        if (NextProjectionPreviewText is not null) NextProjectionPreviewText.Text = "Próxima: " + _cues[0].Text;
                    }
                    StatusText.Text = $"Auto-projeção IA ativa ({label}): {promotedCues.Count} frases sincronizadas.";
                }
                UpdateEngineStatusPanel();
            }));
        }
        finally
        {
            _fastLookaheadGateP35.Release();
        }
    }

    private static async Task<IReadOnlyList<FastLookaheadSyncService.WhisperTranscriptSegment>> TranscribeWavWithNativeWhisperP35Async(
        string wavPath, string[] cleanPlainLines, CancellationToken ct)
    {
        var segments = new List<FastLookaheadSyncService.WhisperTranscriptSegment>();
        if (!File.Exists(wavPath) || !LiveAudioTranscriptionService.IsModelInstalled)
            return segments;

        var prompt = string.Join(" ", cleanPlainLines.Take(16));
        if (prompt.Length > 400) prompt = prompt[..400];

        using var factory = WhisperDiagnostics.CreateFactory(LiveAudioTranscriptionService.ModelPath);
        var builder = factory.CreateBuilder()
            .WithLanguage("pt")
            .WithThreads(2)
            .WithTemperature(0f);
        if (!string.IsNullOrWhiteSpace(prompt))
            builder.WithPrompt(prompt);

        await using var processor = builder.Build();
        await using var stream = File.OpenRead(wavPath);
        try
        {
            await foreach (var seg in processor.ProcessAsync(stream, ct))
            {
                var text = seg.Text?.Trim();
                if (string.IsNullOrWhiteSpace(text)) continue;
                segments.Add(new FastLookaheadSyncService.WhisperTranscriptSegment(
                    seg.Start.TotalSeconds, seg.End.TotalSeconds, text));
            }
        }
        catch (OperationCanceledException) when (segments.Count >= 4)
        {
            AppLog.Info($"V438-P35 Whisper parcial aproveitado antes do timeout: segmentos={segments.Count}");
        }
        return segments;
    }

    private static async Task<List<LyricCue>?> TryAlignPlaybackAgainstVocalReferenceP35Async(
        string videoId, CleanedSearchSpec spec, List<LyricCue> refCues,
        string ytDlpPath, string ffmpegPath, string? localOfflinePath, CancellationToken ct)
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "lyravoxen-p35-align-" + videoId + "-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(tempDir);
        try
        {
            string? pbWav = null;
            if (!string.IsNullOrWhiteSpace(localOfflinePath) && File.Exists(localOfflinePath))
            {
                var localWav = Path.Combine(tempDir, "playback_local.wav");
                if (await FastLookaheadSyncService.ExtractLocalAudioToWavAsync(ffmpegPath, localOfflinePath, localWav, ct))
                    pbWav = localWav;
            }
            pbWav ??= await FastLookaheadSyncService.DownloadAudioToWavAsync(
                ytDlpPath, ffmpegPath, $"https://www.youtube.com/watch?v={videoId}", Path.Combine(tempDir, "pb"), ct);
            if (pbWav is null || !File.Exists(pbWav)) return null;

            string? refWav = null;
            foreach (var vq in spec.VocalReferenceQueries.Take(1))
            {
                refWav = await FastLookaheadSyncService.DownloadAudioToWavAsync(
                    ytDlpPath, ffmpegPath, $"ytsearch1:{vq}", Path.Combine(tempDir, "ref_" + Guid.NewGuid().ToString("N")[..4]), ct);
                if (refWav is not null && File.Exists(refWav)) break;
            }
            if (refWav is null || !File.Exists(refWav)) return null;

            var refFrames = LocalAudioFingerprintService.ExtractTemporalChromaFrames(refWav, 0.25, cancellationToken: ct);
            var pbFrames = LocalAudioFingerprintService.ExtractTemporalChromaFrames(pbWav, 0.25, cancellationToken: ct);
            if (refFrames.Count < 20 || pbFrames.Count < 20) return null;

            var segments = new List<VocalReferenceSegment>();
            for (int i = 0; i < refCues.Count; i++)
            {
                double start = refCues[i].Seconds;
                double end = i + 1 < refCues.Count ? Math.Max(start + 1.5, refCues[i + 1].Seconds) : start + 4.0;
                segments.Add(new VocalReferenceSegment($"s{i}", $"o{i}", start, Math.Min(end, start + 10.0)));
            }

            var aligned = PlaybackReferenceAlignmentService.AlignSegments(
                refFrames, pbFrames, segments, minimumSimilarity: 0.65, minimumMargin: 0.03, cancellationToken: ct);

            if (!aligned.IsComparable || aligned.Map is null) return null;

            var mapped = new List<LyricCue>(refCues.Count);
            for (int i = 0; i < refCues.Count; i++)
            {
                if (!PlaybackReferenceMapper.TryMapPlaybackSeconds(aligned.Map, refCues[i].Seconds, out var mappedSec) ||
                    !double.IsFinite(mappedSec) || mappedSec < 0) continue;
                mapped.Add(new LyricCue
                {
                    Seconds = Math.Max(0, Math.Round(mappedSec, 3)),
                    Text = refCues[i].Text.Trim(),
                    NeedsReview = false,
                    IsManual = false
                });
            }
            return mapped.Count >= 4 ? mapped : null;
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            AppLog.Info($"V438-P35 alinhamento acústico em segundo plano ignorado ({videoId}): {ex.Message}");
            return null;
        }
        finally
        {
            try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
        }
    }

    private void SaveLearnedOcrCuesSnapshotP35(LibraryVideo video, string[] plainLines)
    {
        if (string.IsNullOrWhiteSpace(video.VideoId) || _learnedOcrCuesP35.Count < 3) return;
        var cues = _learnedOcrCuesP35
            .OrderBy(kv => kv.Value.Seconds)
            .Select(kv => new LyricCue
            {
                Seconds = Math.Max(0, Math.Round(kv.Value.Seconds, 3)),
                Text = kv.Value.Text,
                NeedsReview = false,
                IsManual = false
            })
            .ToList();
        AutoLearnedLibraryStore.Shared.Save(new AutoLearnedEntry
        {
            VideoId = video.VideoId,
            TrackName = video.TrackName ?? video.Title ?? "",
            Artist = video.Artist ?? "",
            Source = "ocr_live",
            FullLyrics = string.Join("\n", plainLines),
            DurationSeconds = _playerDurationSeconds,
            Cues = cues
        });
        AppLog.Info($"V438-P35 cofre library-auto-learned.json salvo (OCR ao vivo) id={video.VideoId} cues={cues.Count}");
    }

    private void FlushLearnedOcrCuesP35()
    {
        // Save under the video that produced the cues, never under a newly loaded song.
        if (_learnedOcrCuesP35.Count < 3 || string.IsNullOrWhiteSpace(_learnedOcrCuesVideoIdP35)) return;
        var owner = _currentVideo is { } cv && cv.VideoId == _learnedOcrCuesVideoIdP35 ? cv : null;
        var plain = !string.IsNullOrWhiteSpace(_learnedOcrPlainP35)
            ? _learnedOcrPlainP35.Split('\n')
            : owner is not null ? PlainLinesForAutoProjectionP35(owner) : Array.Empty<string>();
        if (plain.Length < 2) return;
        SaveLearnedOcrCuesSnapshotP35(new LibraryVideo
        {
            VideoId = _learnedOcrCuesVideoIdP35,
            TrackName = owner?.TrackName ?? "",
            Artist = owner?.Artist ?? ""
        }, plain);
    }
}
