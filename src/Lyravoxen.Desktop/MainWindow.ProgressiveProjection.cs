using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private ProgressiveProjectionBuffer? _progressiveProjection;
    private LibraryVideo? _progressiveOwner;
    private AiSyncIncrementalSessionContract.SourceBinding? _progressiveBinding;
    private IReadOnlyList<LyricCue> _progressiveExpected = Array.Empty<LyricCue>();
    private int _progressiveToken;
    private double _progressiveDuration;
    private bool _progressivePersistAttempted;

    // Called only by a trusted producer after composition and canonical execution
    // order have been established. Existing approved cues always take precedence.
    private bool TryBeginProgressiveProjection(
        AiSyncIncrementalSessionContract.Session session,
        IReadOnlyList<LyricCue> canonicalExecution,
        double duration)
    {
        Dispatcher.VerifyAccess();
        if (_progressiveProjection is not null && ProgressiveOwnerCurrent()) return false;
        CancelProgressiveProjection();
        if (_currentVideo is not { } video || session.Binding is not { } binding ||
            !AiSyncIncrementalSessionContract.ValidateBoundSession(session).IsValid ||
            !double.IsFinite(duration) || duration <= 0 || Math.Abs(duration - ProgressiveClockDuration()) > 0.05 ||
            session.PlaybackId != GetCurrentAiPreparationIdentity() ||
            binding.TrackIdentity != SyncProfileStore.BuildCompositionKey(MusicTrackBox.Text, MusicArtistBox.Text, video.Composer) ||
            binding.LyricRevisionId != SyncProfileStore.ComputeLyricsRevision(video.FullLyrics) ||
            string.IsNullOrWhiteSpace(video.FullLyrics) ||
            canonicalExecution is null || canonicalExecution.Count == 0 ||
            canonicalExecution.Any(x => x is null || string.IsNullOrWhiteSpace(x.Text)) ||
            CurrentRecordingLyricsHeld || SavedLyricsOptOutActiveForCurrentVideo ||
            _lyricsEditorHasUnsavedChanges || _manualDraftProjectionActive || _manualProjectionMode ||
            _automaticLyricsActive || _cues.Count != 0 || (video.Cues?.Count ?? 0) != 0)
            return false;

        _progressiveProjection = new ProgressiveProjectionBuffer(session, canonicalExecution.Count, duration, ProjectionLeadSeconds);
        _progressiveOwner = video;
        _progressiveBinding = binding;
        _progressiveToken = _linkCheckToken;
        _progressiveDuration = duration;
        // The expected texts and occurrence identities are copied, never replaced by a worker batch.
        _progressiveExpected = canonicalExecution.Select(CloneLyricCue).ToArray();
        _progressivePersistAttempted = false;
        ClearHolyricsWordSlides();
        return true;
    }

    private double ProgressiveClockDuration() => _isLocalAudioPlaying
        ? (LocalAudioPlayer.NaturalDuration.HasTimeSpan ? LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds : -1)
        : (double.IsFinite(_playerDurationSeconds) ? _playerDurationSeconds : -1);

    private bool ProgressiveOwnerCurrent() =>
        _progressiveProjection is not null && _progressiveOwner is { } video &&
        ReferenceEquals(video, _currentVideo) && _progressiveToken == _linkCheckToken &&
        Math.Abs(_progressiveDuration - ProgressiveClockDuration()) <= 0.05 &&
        _progressiveBinding is { } binding &&
        binding.TrackIdentity == SyncProfileStore.BuildCompositionKey(MusicTrackBox.Text, MusicArtistBox.Text, video.Composer) &&
        binding.LyricRevisionId == SyncProfileStore.ComputeLyricsRevision(video.FullLyrics) &&
        !CurrentRecordingLyricsHeld && !SavedLyricsOptOutActiveForCurrentVideo &&
        !_lyricsEditorHasUnsavedChanges && !_manualDraftProjectionActive && !_manualProjectionMode &&
        !_automaticLyricsActive && _cues.Count == 0 && (video.Cues?.Count ?? 0) == 0;

    private void CancelProgressiveProjection()
    {
        _progressiveProjection?.Cancel();
        _progressiveProjection = null;
        _progressiveOwner = null;
        _progressiveBinding = null;
        _progressiveExpected = Array.Empty<LyricCue>();
        _progressivePersistAttempted = false;
        if (GeminiIndicatorLabel is not null) GeminiIndicatorLabel.Text = "IA";
    }

    private bool TryAcceptProgressiveBatch(ProgressiveProjectionBuffer.Batch batch,
        double playbackSeconds, bool projectionAuthorized)
    {
        Dispatcher.VerifyAccess();
        if (!ProgressiveOwnerCurrent() || batch is null || batch.Cues is null ||
            batch.StartOrdinal < 0 || batch.StartOrdinal > _progressiveExpected.Count ||
            batch.Cues.Count > _progressiveExpected.Count - batch.StartOrdinal) return false;
        for (int i = 0; i < batch.Cues.Count; i++)
        {
            var expected = _progressiveExpected[batch.StartOrdinal + i];
            var cue = batch.Cues[i];
            if (cue is null || cue.Text != expected.Text || cue.SectionId != expected.SectionId ||
                cue.OccurrenceIndex != expected.OccurrenceIndex || cue.SourceLineIndex != expected.SourceLineIndex)
                return false;
        }
        if (!_progressiveProjection!.TryAppend(batch, playbackSeconds, projectionAuthorized, out _))
            return false;
        TryRenderProgressiveProjection(playbackSeconds);
        // Complete, trusted cues use the existing transactional persistence path.
        // If saving fails the validated in-memory stream remains usable; it is not marked saved.
        if (!_progressivePersistAttempted && ProgressiveOwnerCurrent() &&
            _progressiveProjection.TryGetCompleteForPersistence(out var complete))
        {
            _progressivePersistAttempted = true;
            _cues.AddRange(complete.Select(CloneLyricCue));
            if (TryPersistCurrentCues())
            {
                CancelProgressiveProjection();
                if (GeminiIndicatorLabel is not null) GeminiIndicatorLabel.Text = "100%";
                if (GeminiProgressBar is not null) GeminiProgressBar.Visibility = System.Windows.Visibility.Hidden;
                ResetLyricsEditorDraftFromCurrentVideo();
                RefreshCueList();
                _lastAutomaticCue = -1;
                PublishAiPreparationMessage("Sincronismo progressivo completo e salvo na biblioteca.");
                RefreshCurrentProjectionBlock();
            }
            else
            {
                _cues.Clear();
                PublishAiPreparationMessage("Sincronismo preparado; falha ao salvar. A projeção em memória foi preservada.");
            }
        }
        return true;
    }

    // The live and local clocks share this method. The original player and
    // full saved-timeline path are unchanged when no progressive session exists.
    private bool TryRenderProgressiveProjection(double playbackSeconds)
    {
        if (_progressiveProjection is null) return false;
        if (!ProgressiveOwnerCurrent())
        {
            if (ReferenceEquals(_progressiveOwner, _currentVideo) && CurrentRecordingLyricsHeld)
                PublishProjectionOnly("");
            CancelProgressiveProjection();
            return false;
        }
        var view = _progressiveProjection.Read(Math.Max(0, playbackSeconds), _maxProjectionLines);
        if (!string.Equals(_currentProjectedLyric, view.Text, StringComparison.Ordinal))
        {
            if (string.IsNullOrWhiteSpace(view.Text))
            {
                PublishProjectionOnly("");
                ClearHolyricsWordSlides();
                if (_holyricsEnabled && _holyrics.IsConfigured)
                    _ = ObserveHolyricsQueueAsync(QueueHolyricsCloseQuickAsync());
            }
            else PublishLyric(view.Text);
        }
        if (NextProjectionPreviewText is not null)
            NextProjectionPreviewText.Text = $"IA: {view.ReadyCues}/{view.TotalCues} frases prontas · reserva {view.BufferedSeconds:F1}s";
        if (GeminiProgressBar is not null)
        {
            GeminiProgressBar.IsIndeterminate = !view.IsComplete;
            GeminiProgressBar.Visibility = view.IsComplete ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        }
        if (GeminiIndicatorLabel is not null)
            GeminiIndicatorLabel.Text = $"{view.CoveragePercent:F0}%";
        if (GeminiLiveSyncButton is not null)
            GeminiLiveSyncButton.ToolTip = $"Frases validadas: {view.ReadyCues}/{view.TotalCues}; reserva: {view.BufferedSeconds:F1}s; prazos perdidos: {view.MissedDeadlines}";
        return true;
    }
}
