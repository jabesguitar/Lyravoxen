from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "src" / "Lyravoxen.Desktop"

def read(relative: str) -> str:
    path = ROOT / relative
    if not path.is_file():
        raise AssertionError(f"arquivo obrigatório ausente: {relative}")
    return path.read_text(encoding="utf-8")

def require(relative: str, *tokens: str) -> None:
    content = read(relative)
    missing = [token for token in tokens if token not in content]
    if missing:
        raise AssertionError(f"{relative}: faltam integrações: {', '.join(missing)}")

def require_order(relative: str, *tokens: str) -> None:
    content = read(relative)
    cursor = 0
    for token in tokens:
        position = content.find(token, cursor)
        if position < 0:
            raise AssertionError(f"{relative}: ordem incorreta ou trecho ausente: {token}")
        cursor = position + len(token)

# Núcleo do motor: as tecnologias permanecem presentes no layout novo.
for relative in [
    "Services/AiPreparationCoordinator.cs",
    "Services/AiPreparationMode.cs",
    "Services/AiPreparationModeStore.cs",
    "Services/AiPreparationStatusFeed.cs",
    "Services/PreparationResultCache.cs",
    "Services/LocalAudioFingerprintService.cs",
    "Services/LyricsPreviewService.cs",
    "Services/LiveAudioTranscriptionService.cs",
    "Services/LiveAudioSegmentQueue.cs",
    "Services/WhisperDiagnostics.cs",
    "Services/WhisperModelManager.cs",
    "Services/WhisperXForcedAlignmentClient.cs",
    "Services/WhisperXSetupService.cs",
    "Services/AiEngineUpdateCatalogService.cs",
    "Services/ComfyUiLocalService.cs",
    "Services/HardwareCapabilityService.cs",
    "Services/MVocalToolkitClient.cs",
    "Services/AiEngineUpdateCatalogService.cs",
    "Services/WordCueAligner.cs",
    "Services/WordCuePlaybackClock.cs",
    "Services/WordCueTimelineValidator.cs",
    "Services/SyncProfileStore.cs",
    "Services/ValidatedSyncProfileApplicator.cs",
    "Models/MusicFingerprint.cs",
    "Models/SyncProfile.cs",
    "Models/WordCue.cs",
    "Models/WordCueProjectionAdapter.cs",
    "Integration/HolyricsWordSlideBuilder.cs",
]:
    if not (SRC / relative).is_file():
        raise AssertionError(f"serviço/modelo do motor ausente: {relative}")

require("src/Lyravoxen.Desktop/Services/ComfyUiLocalService.cs",
        "QueueImageGenerationAsync", "QueueWanTextToVideoAsync",
        "GetCheckpointNamesAsync", "CheckWanModelsAsync", "PostAsJsonAsync")
require("src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs",
        "QueueImageGenerationAsync", "QueueWanTextToVideoAsync",
        "DownloadVerifiedAssetAsync", "ComfyUiLocalService.CheckAsync")

require("src/Lyravoxen.Desktop/Services/LiveAudioTranscriptionService.cs",
        "await foreach (var segment in _segments.ReadAllAsync())",
        "_segments.Complete()", "await _worker.ConfigureAwait(false)",
        "Todos os segmentos capturados foram processados.");
require("tests/Lyravoxen.TimelineTests/Program.cs",
        "encerramento drena todos os segmentos completos",
        "fila vazia concluída encerra sem bloquear");
require("src/Lyravoxen.Desktop/MainWindow.xaml.cs",
        "private bool _automaticLyricsStopping;",
        "Dispatcher.Invoke(new Action(() =>",
        "if (_automaticLyricsStopping) return");
require_order("src/Lyravoxen.Desktop/MainWindow.xaml.cs",
        "private async Task StopAutoRecognitionAsync(bool savePartial)",
        "await service.DisposeAsync();",
        "service.TranscriptReceived -= LiveRecognition_TranscriptReceived;",
        "_automaticLyricsActive = false;");
require("src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs",
        "GetCurrentAiPreparationIdentity",
        "var isCurrentLocalAudio",
        "if (status.Mode != _aiPreparationMode && !isCurrentLocalAudio) return;",
        "LyricsEditorStatus.Text = message",
        "RefreshRequestsWindow();");
require("src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs",
        "AiPreparationCoordinator", "AiPreparationModeStore.Load()",
        "AiPreparationModeStore.Save", "AiPreparationPriority.NextTrack",
        "AiPreparationPriority.Request", "PrepareAiLyricsAsync",
        "PrepareLocalAudioAsync", "TryApplyValidatedYouTubeProfileAsync",
        "TryAutoApplyLiveLyrics", "SaveAutomaticLyricsPreview",
        "LyricsPreviewService.IsSafeAutomaticMatch", "SavedProfileNote",
        "if (string.IsNullOrWhiteSpace(video.TrackName))",
        "if (string.IsNullOrWhiteSpace(video.Artist))",
        "PreparationStateText", "tempos de frase existentes foram preservados",
        "ValidatedSyncProfileApplicator.TryCreatePhraseCuesForSourceVideo",
        "ValidatedSyncProfileApplicator.TryCreatePhraseCues")
require("src/Lyravoxen.Desktop/MainWindow.xaml.cs",
        "InitializeLyricsEditor();\n        InitializeAiPreparationIntegration();")
# Offline preparation must wait for MediaOpened, after the actual recording is selected.
require_order("src/Lyravoxen.Desktop/MainWindow.MediaFailover.cs",
        "private void LocalAudioPlayer_MediaOpened(",
        "if (!_pendingLocalSeek) return;",
        "LocalAudioPlayer.Position = TimeSpan.FromSeconds(target);",
        "LocalAudioPlayer.Play();",
        "PersistCurrentPlaybackPosition(target, force: true);",
        "if (_currentVideo is { IsOffline: true } openedVideo && !CurrentRecordingLyricsHeld &&",
        "LocalAudioPlayer.NaturalDuration.HasTimeSpan)",
        "_ = PrepareLocalAudioProfileAsync(openedVideo);")
if "PrepareLocalAudioProfileAsync(" in read("src/Lyravoxen.Desktop/MainWindow.xaml.cs"):
    raise AssertionError("preparação offline não deve ser disparada antes de MediaOpened")
require("src/Lyravoxen.Desktop/MainWindow.LinkLyrics.cs",
        "PrepareAiLyricsAsync(videoId, AiPreparationPriority.Background)",
        "PrepareAiLyricsAsync(videoId, AiPreparationPriority.CurrentPlayback)",
        "SearchByNamesAsync(track, artist, _library, _aiPreparationMode)",
        "TryApplyValidatedYouTubeProfileAsync",
        "HasExactSourceIdentityForVideo(preview, videoId)",
        "Revisar candidata (NeedsReview)")
require("src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs",
        "PrepareAiLyricsAsync(videoId, AiPreparationPriority.NextTrack",
        "PrepareAiLyricsAsync(videoId, AiPreparationPriority.Request",
        "SearchByNamesAsync(track, artist, _library, _aiPreparationMode)",
        "LyricsPreviewService.IsSafeAutomaticMatch(preview, videoId)",
        "RequiresSyncReviewForVideo(preview, videoId)",
        "BuildSyncReviewMessage(preview, videoId)",
        "autoSync = exactSourceTimeline",
        "SaveAutomaticLyricsPreview(videoId")
require("src/Lyravoxen.Desktop/Services/LyricsPreviewService.cs",
        "SearchLocalByNames(", "AiPreparationMode mode",
        "LyricsAvailability.OfflineNotFound", "IsSafeAutomaticMatch(",
        "HasExactSourceIdentityForVideo", "RequiresSyncReviewForVideo")
require("src/Lyravoxen.Desktop/MainWindow.RemoteQueue.cs",
        "PreparationStateText(item.VideoId)")
require("src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs",
        "Offline — somente biblioteca e perfis locais",
        "Híbrido — local primeiro, internet se necessário",
        "Online — descoberta externa permitida",
        "AttachAiPreparationControls")
require("src/Lyravoxen.Desktop/MainWindow.AiSyncProfiles.cs",
        "sourceDurationSeconds > 0 && candidate.SourceDurationSeconds > 0");
require("src/Lyravoxen.Desktop/MainWindow.AiSyncProfiles.cs",
        "SaveAiSyncDraftProfileAsync", "ValidateAiSyncProfile_Click",
        "SyncProfileStatus.NeedsReview", "SyncProfileStatus.Validated",
        "ExpectedWordCount")
require("src/Lyravoxen.Desktop/MainWindow.HolyricsWordSlides.cs",
        "HolyricsWordSlideBuilder.Build", "QueueHolyricsWordSequenceAsync",
        "UpdateHolyricsWordSlide", "A projeção local é independente do Holyrics")
require("src/Lyravoxen.Desktop/Services/SyncProfileStore.cs",
        "MinimumWordCoverage = 0.90", "HasDraftWordCoverage")
require("src/Lyravoxen.Desktop/ProjectionWindow.xaml.cs",
        "ShowLyricWithWordHighlight", "HasWordHighlight")
require("src/Lyravoxen.Desktop/Integration/HolyricsClient.cs",
        "SupportsWordCueSlidesAsync", "ShowWordCueSequenceAsync", "GoToSlideAsync")
require("src/Lyravoxen.Desktop/MainWindow.xaml",
        'x:Name="LyricsEditorStatus"', 'x:Name="LyricsSaveStateText"',
        'x:Name="ValidateAiSyncProfileButton"', 'Click="OpenAiQuickPanel_Click"')

xaml_source = read("src/Lyravoxen.Desktop/MainWindow.xaml")
require("src/Lyravoxen.Desktop/MainWindow.xaml",
        'x:Name="AiWorkspaceTab"', 'x:Name="AiWorkspaceHost"')
if 'x:Name="NavAiButton"' in xaml_source:
    require("src/Lyravoxen.Desktop/MainWindow.xaml", 'x:Name="NavAiButton"')
    require("src/Lyravoxen.Desktop/MainWindow.xaml.cs",
            "private void NavigateAi_Click", "SetSidebarButtonState(NavAiButton, selected == 6)",
            "SetSidebarButtonState(NavHelpButton, selected == 5)")
elif 'TabStripPlacement="Left"' not in xaml_source:
    raise AssertionError("layout Principal deve manter a navegação lateral esquerda com a aba IA integrada")
require("src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs",
        "AiWorkspaceHost.Children.Add(root)", "WorkspaceTabs.SelectedItem = AiWorkspaceTab",
        "private bool _aiWorkspaceInitialized", "using Brush = System.Windows.Media.Brush;", "TryFindResource(\"Accent\")",
        "setupStatus.Visibility = Visibility.Visible", "setupBar.Visibility = Visibility.Visible")

ai_browser = read("src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs")
for token in ('searchScopeSelector.Items.Add("Música e letras")',
              'searchScopeSelector.Items.Add("Pesquisa geral")',
              'searchScopeSelector.SelectedIndex = 0',
              'var suffix = searchScopeSelector.SelectedIndex switch',
              'async Task NavigateAsync(string target)',
              'Uri.TryCreate(target.Trim(), UriKind.Absolute, out var uri)',
              'uri.Scheme == Uri.UriSchemeHttp',
              'uri.Scheme == Uri.UriSchemeHttps',
              'browser.CoreWebView2.GoBack()',
              'browser.CoreWebView2.GoForward()',
              'browser.CoreWebView2?.Reload()',
              'addressBar.KeyDown',
              'goButton.Click'):
    if token not in ai_browser:
        raise AssertionError(f"Assistente IA: falta integração de navegação/pesquisa: {token}")
legacy_ai_panel = read("src/Lyravoxen.Desktop/MainWindow.AiQuickPanel.cs")
for forbidden in ("private Window? _aiQuickPanel", "var panel = new Window", "new Window", "panel.Show();", "panel.Content = root;"):
    if forbidden in legacy_ai_panel:
        raise AssertionError(f"assistente IA ainda abre janela separada: {forbidden}")
require("src/Lyravoxen.Desktop/MainWindow.AiSyncProfiles.cs",
        "AlignmentScore", "Score CTC diagnóstico (não calibrado)", "sem score")
require("src/Lyravoxen.Desktop/MainWindow.Remote.cs",
        'case "aiopen":', "OpenAiQuickPanel_Click(this, new RoutedEventArgs())",
        "return \"Assistente IA aberto dentro do layout atual do Lyravoxen no computador.\";", "layout atual do Lyravoxen")
require("src/Lyravoxen.Desktop/Services/RemoteControlServer.cs",
        'id="p-ai"', 'id="remoteSyncState"', "act('syncstatus')",
        "function refreshRemoteSyncStatus()", "function renderRemoteSyncStatus(s)",
        "candidate_review", "Candidato pronto para revisão humana", "projeção bloqueada")

require("src/Lyravoxen.Desktop/Services/RemoteAiSyncStatusContract.cs",
        "candidate_review", "candidate_requires_human_review", "CanProject");
require("src/Lyravoxen.Desktop/MainWindow.Remote.cs",
        "PublishRemoteAiSyncStatus", "BuildRemoteAiSyncStatusJson", 'case "syncstatus":');
require("src/Lyravoxen.Desktop/Services/RemoteControlServer.cs",
        'id="remoteSyncState"', "function renderRemoteSyncStatus(s)",
        "candidate_review", "Candidato pronto para revisão humana",
        "projeção bloqueada", "act('syncstatus')");

print("OK: paridade estrutural do motor IA conectada ao layout atual.")
print("OK: modos Offline/Híbrido/Online, fila por prioridade, perfis exatos, revisão humana e projeção por palavra.")


# Continuidade do failover online/offline e controles remotos: o estado de reprodução é compartilhado.
require("src/Lyravoxen.Desktop/MainWindow.MediaFailover.cs",
        "_lastYoutubeVolume", "OfflineVolumeSlider.Value = _lastYoutubeVolume",
        "startVolume: resumeVolume", "player.setVolume(",
        "PersistCurrentPlaybackPosition(position, force: true)")
require("src/Lyravoxen.Desktop/MainWindow.xaml.cs",
        "root.TryGetProperty(\"volume\", out var volumeElement)",
        "_lastYoutubeVolume = Math.Clamp(volumePercent / 100d, 0d, 1d)",
        "LocalAudioPlayer.Volume = volume;",
        "player.setVolume(")
require("src/Lyravoxen.Desktop/YouTubePlayerPage.cs",
        "double startVolume = 1d", "player.getVolume()", "resumeVolume")
require("src/Lyravoxen.Desktop/MainWindow.Remote.cs",
        "LocalAudioPlayer.Position = TimeSpan.FromSeconds(target)",
        "PersistCurrentPlaybackPosition(target, force: true)",
        "Volume offline ", "Som offline ligado",
        "var adjustedOfflineVolume = Math.Clamp(LocalAudioPlayer.Volume + offlineStep / 100d, 0d, 1d)")
require("src/Lyravoxen.Desktop/MainWindow.Requests.cs",
        "_requestsScrollViewer", "ScrollToVerticalOffset(offset)",
        "FindVisualChildByRequestTag", "_requestsRefreshQueuedAgain",
        "DispatcherPriority.Loaded", "RebuildRequestsWindowContent")

# The verified iframe may still be a probe; never let it drive the live clock before handoff.
resume_main = read("src/Lyravoxen.Desktop/MainWindow.xaml.cs")
probe_start = resume_main.index('if (_pendingOnlineResume && type.GetString() is ("state" or "time"))')
probe_end = resume_main.index('if (type.GetString() == "state")', probe_start)
probe_body = resume_main[probe_start:probe_end]
assert 'CompleteOnlineResumeAsync()' in probe_body and 'HandleOnlineResumeFailure(' in probe_body and 'return;' in probe_body
assert 'PersistCurrentPlaybackPosition' not in probe_body and 'PublishCueBlock' not in probe_body and '_lastKnownPlaybackSeconds =' not in probe_body
assert resume_main.index('if (type.GetString() is "state" or "time")') < probe_start < resume_main.index('PersistCurrentPlaybackPosition(seconds);', probe_end)
require("src/Lyravoxen.Desktop/MainWindow.Remote.cs", "Áudio offline ativo; confirmando retorno ao YouTube.")


# Online-resume preparation may outlive a media transition: isolate its file and timer.
resume_source = read("src/Lyravoxen.Desktop/MainWindow.MediaFailover.cs")
resume_prepare = resume_source.split("private async Task BeginOnlineResumeAsync()", 1)[1].split("private async Task ObserveOnlineResumeTimeoutAsync(", 1)[0]
assert 'ReferenceEquals(_currentVideo, source)' in resume_prepare
assert 'string.Equals(_playerSessionId, resumeSession, StringComparison.Ordinal)' in resume_prepare
assert resume_prepare.count('if (!StillCurrent()) return;') == 2
assert resume_prepare.index('await YoutubePlayer.EnsureCoreWebView2Async();') < resume_prepare.index('if (!StillCurrent()) return;')
assert resume_prepare.index('await File.WriteAllTextAsync(temporaryPage, html);') < resume_prepare.rindex('if (!StillCurrent()) return;') < resume_prepare.index('File.Move(temporaryPage,') < resume_prepare.index('YoutubePlayer.CoreWebView2.Navigate(')
assert '"resume-" + resumeSession + ".tmp"' in resume_prepare
assert 'if (StillCurrent())' in resume_prepare and 'File.Delete(temporaryPage)' in resume_prepare
resume_timeout = resume_source.split("private async Task ObserveOnlineResumeTimeoutAsync(", 1)[1].split("private async Task CompleteOnlineResumeAsync()", 1)[0]
assert '!token.IsCancellationRequested && _pendingOnlineResume' in resume_timeout
assert 'string.Equals(_playerSessionId, resumeSession, StringComparison.Ordinal)' in resume_timeout

# Position save throttle is recording-specific and advances only after a successful transaction.
position_source = read("src/Lyravoxen.Desktop/MainWindow.MediaFailover.cs")
position_save = position_source.split("private void PersistCurrentPlaybackPosition(", 1)[1].split("private OfflineLibraryMatch?", 1)[0]
assert 'ReferenceEquals(_lastPersistedPlaybackVideo, video)' in position_save
assert 'if (!OfflineLibraryMatcher.TryPersistPlaybackPosition(' in position_save
assert position_save.index('if (!OfflineLibraryMatcher.TryPersistPlaybackPosition(') < position_save.index('_lastPersistedPlaybackVideo = video;')
assert 'return; // keep previous durable position' in position_save
assert 'LastPlaybackPositionSeconds = seconds' not in position_save

# A stale network probe or pause completion must not switch a different track offline.
failover_source = read("src/Lyravoxen.Desktop/MainWindow.MediaFailover.cs")
probe_timer = failover_source.split("private async void MediaConnectivityTimer_Tick", 1)[1].split("private async Task<bool> IsYoutubeReachableAsync", 1)[0]
assert probe_timer.index("var probedSession = _playerSessionId;") < probe_timer.index("var online = await IsYoutubeReachableAsync();") < probe_timer.index("!ReferenceEquals(_currentVideo, probedVideo)") < probe_timer.index("_consecutiveNetworkFailures++;")
assert "string.Equals(_playerSessionId, probedSession, StringComparison.Ordinal)" in probe_timer
switch_offline = failover_source.split("private async Task SwitchToOfflineAtCurrentPositionAsync()", 1)[1].split("private async Task BeginOnlineResumeAsync()", 1)[0]
assert switch_offline.index("var switchingSession = _playerSessionId;") < switch_offline.index("await YoutubePlayer.CoreWebView2.ExecuteScriptAsync(") < switch_offline.index("!ReferenceEquals(_currentVideo, switchingVideo)") < switch_offline.index("_wasAutomaticallySwitchedToOffline = true;") < switch_offline.index("PlayLocalAudio(localVersion, position, preserveProjection: true)")
assert "string.Equals(_playerSessionId, switchingSession, StringComparison.Ordinal)" in switch_offline
