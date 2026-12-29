#!/usr/bin/env python3
"""Source-contract tests for the user-controlled Gemini auto-sync setting."""
from pathlib import Path
root = Path(__file__).resolve().parents[1]
main = (root / "src/Lyravoxen.Desktop/MainWindow.xaml.cs").read_text(encoding="utf-8")
help_text = (root / "src/Lyravoxen.Desktop/MainWindow.Help.cs").read_text(encoding="utf-8")
workflow = (root / ".github/workflows/windows-build.yml").read_text(encoding="utf-8")

def require(ok, message):
    if not ok:
        raise SystemExit("FAIL: " + message)

require("private bool _geminiAutoSyncEnabled = true;" in main,
        "legacy behavior must remain enabled by default")
require("preferences.GeminiAutoSyncEnabled ?? true" in main,
        "missing legacy preference must preserve prior automatic behavior")
require("public bool? GeminiAutoSyncEnabled { get; set; } = true;" in main,
        "the setting must be persisted in the existing preferences document")
require("SaveGeminiAutoSyncPreference(true);" in main and
        "SaveGeminiAutoSyncPreference(false);" in main,
        "both enabled and disabled states must be saved")
require("shouldAutoRunGemini && _geminiAutoSyncEnabled" in main,
        "automatic Gemini execution must honor the user's toggle")
require("autoSync.Unchecked" in main and "SaveGeminiAutoSyncPreference(false);" in main,
        "turning off auto-sync must persist the preference without disabling manual execution")
require("IA · Sincronizar playback continua disponível" in main,
        "manual sync must remain available when auto-sync is disabled")
require("Sincronizar automaticamente no Ao Vivo" in help_text,
        "the setting must be documented in Help")
require("python tests/gemini_auto_sync_toggle_contract_tests.py" in workflow,
        "the contract test must run in CI")
# R5: the entire preparation path belongs to the same guarded operation.
handler = main.split("private async void GeminiLiveSync_Click(", 1)[1].split(
    "private bool PersistGeminiCandidate(", 1)[0]
require(handler.index("try") < handler.index("await LyricsPreviewService.ResolveVideoMetadataAsync"),
        "metadata failures must be handled by the same async event try/catch")
require(handler.index("try") < handler.index("await PrepareAiLyricsAsync") <
        handler.index("await _aiPreparation.PlaybackAlignment.PrepareAsync") < handler.index("catch (OperationCanceledException)"),
        "all pre-alignment awaits must be guarded")
require("ReferenceEquals(_geminiCurrentWork, work)" in handler and
        "ReferenceEquals(_currentVideo, video)" in handler and
        "!token.IsCancellationRequested" in handler,
        "current request must be identified by operation, song, and cancellation")
require(handler.count("if (!IsCurrentWork()) return;") >= 3 and
        "if (!OwnsCurrentWork()) return;" in handler,
        "obsolete operations must stop after awaits; quota errors still reach the owning operation")
require(handler.index("if (!IsCurrentWork() || video.VideoId != candidate.PlaybackVideoId) return;") <
        handler.index("PersistGeminiCandidate(candidate)"),
        "obsolete results must not be persisted or projected")
require("finally" in handler and "work.Dispose();" in handler,
        "the active operation must release its own cancellation source")
require("string.Equals(_currentVideo?.VideoId, videoId, StringComparison.Ordinal)" in
        main.split("// Start Gemini automatically", 1)[1].split("return true;", 1)[0],
        "queued automatic dispatch must recheck the song at execution time")
integration = (root / "src/Lyravoxen.Desktop/MainWindow.AiPreparationIntegration.cs").read_text(encoding="utf-8")
next_lyrics = (root / "src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs").read_text(encoding="utf-8")
require("QueueGeminiPreparation(videoId, preview, AiPreparationPriority.NextTrack)" in next_lyrics and
        "QueueGeminiPreparation(videoId, preview, AiPreparationPriority.Request)" in next_lyrics,
        "Next and Requests submit real alignment preparation, not only lyric discovery")
require("PlaybackAlignment.PrepareAsync" in integration and "PlaybackAlignment.PrepareAsync" in handler,
        "all entry points reuse one alignment stage")
background = integration.split("private async Task RunGeminiPrefetchAsync(", 1)[1].split(
    "private string GetCurrentAiPreparationIdentity(", 1)[0]
require("_cues." not in background and "SaveLibrary()" not in background and
        "TryPersistCurrentCues()" not in background and "PublishCueBlock" not in background and
        "AiPreparationStage.Ready" not in background,
        "background alignment does not mutate the live timeline or library or mark it ready")
require(background.index("if (!CanRunGeminiPreparation(key.VideoId, automatic: true))") <
        background.index("string.Equals(candidate.PlaybackVideoId, key.VideoId, StringComparison.Ordinal)") <
        background.index("var prefetchHistorySaved = PersistGeminiCandidate(candidate);") and
        "prefetchHistorySaved ? AiPreparationStage.NeedsReview : AiPreparationStage.Failed" in background,
        "relevant exact-recording prefetch candidates are archived, never automatically approved")
history = main.split("private bool PersistGeminiCandidate(", 1)[1].split("private async Task OpenLyricsSourceSearchesAsync(", 1)[0]
require("item.CreatedUtc == candidate.CreatedUtc" in history and
        "string.Equals(item.SungVideoId, candidate.SungVideoId, StringComparison.Ordinal)" in history and
        "string.Equals(item.Model, candidate.Model, StringComparison.Ordinal)" in history and
        history.index("if (revisions.Any(") < history.index("revisions.Add(candidate);"),
        "the shared history does not append the same reused preparation twice")
require("_aiPreparationMode != AiPreparationMode.Offline" in integration and
        "PlaybackAlignment.CancelAll()" in integration and "PlaybackAlignment.CancelBackground()" in main,
        "offline mode and disabling automatic work guard the shared queue")
require("YouTubeSungReferencePolicy.IsEligible" in main and
        "onlineCandidates.FirstOrDefault" in main,
        "reference selection excludes instrumental and same-recording candidates")
require("if (_geminiCurrentWorkAutomatic) _geminiCurrentWork?.Cancel();" in main,
        "turning off automatic preparation cancels automatic live work, not manual work")
require("YouTubeLink.TryGetVideoId(url), videoId, StringComparison.Ordinal" in integration,
        "remote alignment must use the exact recording URL")
require("StatusFeed.SelectIndicator" in integration and "status.IsTerminal" in integration,
        "IA indicator derives visibility from typed shared preparation status")
require('message.Contains("Gemini"' not in integration,
        "IA progress must not depend on the provider name")
require("alignment: true" in handler and "Report(AiPreparationStage.Aligning" in handler and
        "AiPreparationStage.Cancelled" in background,
        "alignment phases and cancellation must be visible for live and background work")
# Persistence and completion must reflect durable results, not only in-memory cues.
require("var historySaved = PersistGeminiCandidate(candidate);" in handler and
        "var librarySaved = TryPersistCurrentCues();" in handler and
        handler.index("if (!historySaved || !librarySaved)") <
        handler.index('StatusText.Text = canProjectForReview'),
        "live alignment cannot report Ready when either persistence operation fails")
require('var canProjectForReview = !automatic && candidate.State != "Pronta"' in handler,
        "unvalidated candidates are not automatically projected; manual review remains possible")
persistence = main.split("private bool TryPersistCurrentCues()", 1)[1].split("private void LoadLibrary()", 1)[0]
require("MarkLyricsRevision(_currentVideo)" in persistence and
        "folder.Videos.Add(new LibraryVideo" in persistence and
        "var libraryPersisted = SaveLibrary();" in persistence and
        "if (!libraryPersisted)" in persistence and
        "rollback.Restore(_library);" in persistence and
        persistence.index("var libraryPersisted = SaveLibrary();") <
        persistence.index("rollback.Restore(_library);") <
        persistence.index("return false;", persistence.index("rollback.Restore(_library);")) <
        persistence.index("UpdateCurrentHistoryMetadata();") <
        persistence.index("ArchiveCurrentLyrics();") <
        persistence.index("return true;"),
        "live alignment persists missing library tracks, rolls back failed writes and returns real save success")
require("foreach (var saved in savedItems)" in persistence and
        "var saved = SaveLibrary();" not in persistence and
        "foreach (var libraryPersisted " not in persistence,
        "CS0136 regression #4047: the save result must not shadow the existing loop variable")
auto_save = integration.split("private LibraryVideo? SaveAutomaticLyricsPreview(", 1)[1].split("private static string SavedProfileNote", 1)[0]
require("var video = libraryVideo ?? targetVideo;" in auto_save and
        "if (!SaveLibrary())" in auto_save and " = previous;" in auto_save and
        "MarkLyricsRevision(video);" in auto_save and
        auto_save.index("if (!SaveLibrary())") < auto_save.index("return video;"),
        "automatic preview uses the stored recording, rolls back on failure and records revision")
coordinator = (root / "src/Lyravoxen.Desktop/Services/AiPreparationCoordinator.cs").read_text(encoding="utf-8")
require("((result.Availability is LyricsAvailability.Synced or LyricsAvailability.Library) && result.Cues.Count == 0)" in coordinator,
        "fresh discovery with no timing cues cannot report Ready")
# Exact validated profiles also share the durable save and stale-track guards.
exact_online = integration.split("private async Task<bool> TryApplyValidatedYouTubeProfileAsync(", 1)[1].split("private async Task TryApplyCurrentValidatedProfileWhenDurationKnownAsync()", 1)[0]
require(exact_online.count("!ReferenceEquals(_currentVideo, targetVideo)") == 2 and
        "var profilePersisted = TryPersistCurrentCues();" in exact_online and
        "rollback.Restore(_library);" in exact_online and
        exact_online.index("var profilePersisted = TryPersistCurrentCues();") <
        exact_online.index("if (!profilePersisted)") <
        exact_online.index("_activeWordCues = words;") <
        exact_online.index("await EnsureHolyricsWordSlidesAsync();") <
        exact_online.rindex("!ReferenceEquals(_currentVideo, targetVideo)") <
        exact_online.index("UseCatalogLyricsButton.Visibility"),
        "validated online profile requires durable phrases or preserved audit before word projection")
exact_local = integration.split("private async Task PrepareLocalAudioProfileAsync(", 1)[1].split("private bool TryAutoApplyLiveLyrics(", 1)[0]
require("LocalAudioFingerprintService.IsCacheValid" in exact_local and
        "RecordingLyricsHoldStore.Fingerprint(video)" in exact_local and
        exact_local.index("if (!SameLocalSelection()") <
        exact_local.index("_cues.AddRange(exactCues)") <
        exact_local.index("var localProfilePersisted = TryPersistCurrentCues();") <
        exact_local.index("if (!localProfilePersisted)") <
        exact_local.index("_activeWordCues = words;") <
        exact_local.index("await EnsureHolyricsWordSlidesAsync();") <
        exact_local.rindex("if (!SameLocalSelection()") and
        "ReferenceEquals(_activeWordCues, words)" in exact_local,
        "validated local profile rechecks exact file and revision, persists before word projection and rejects stale completion")
require("não foi possível salvar a sincronização na biblioteca" in exact_online and
        "não foi possível salvar a sincronização na biblioteca" in exact_local and
        "nenhum tempo foi aplicado" in exact_online and "nenhum tempo foi aplicado" in exact_local,
        "failed durable save cannot advertise profile as applied")
# A saved-timeline audit needs the actual local duration, and must not inspect the previous editor draft.
local_open = main.split("private void PlayLocalAudio(", 1)[1].split("private bool _offlinePositionSeeking;", 1)[0]
media_open = (root / "src/Lyravoxen.Desktop/MainWindow.MediaFailover.cs").read_text(encoding="utf-8").split("private void LocalAudioPlayer_MediaOpened(", 1)[1].split("private void PersistCurrentPlaybackPosition(", 1)[0]
require("PrepareLocalAudioProfileAsync(" not in local_open and
        "MusicComposerBox.Text = video.Composer;" in local_open and
        "LocalAudioPlayer.NaturalDuration.HasTimeSpan" in media_open and
        media_open.index("LocalAudioPlayer.Play();") < media_open.index("PrepareLocalAudioProfileAsync(openedVideo)"),
        "offline profile starts after actual audio open, correct composer and editor restoration")
print("gemini_auto_sync_toggle_contract_tests: PASS")
