using System.Globalization;
using Lyravoxen.Integration;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private IReadOnlyList<WordCue> _activeWordCues = Array.Empty<WordCue>();
    private HolyricsWordSlideSequence? _holyricsWordSlideSequence;
    private bool _holyricsWordSlidesPreparing;
    private bool _holyricsWordSlidesActive;
    private string _holyricsWordSlidesVideoId = "";
    private string _holyricsWordSlidesCueKey = "";
    private int _lastHolyricsWordSlideIndex = -1;

    private void ClearHolyricsWordSlides()
    {
        _holyricsWordSlidesPreparing = false;
        _holyricsWordSlidesActive = false;
        _holyricsWordSlideSequence = null;
        _holyricsWordSlidesVideoId = "";
        _holyricsWordSlidesCueKey = "";
        _lastHolyricsWordSlideIndex = -1;
        _activeWordCues = Array.Empty<WordCue>();
        Interlocked.Increment(ref _holyricsUpdateVersion);
        if (_projection?.HasWordHighlight == true)
            _projection.ShowLyric(_currentProjectedLyric);
    }

    private void QueueHolyricsWordSlide(int wordIndex)
    {
        if (CurrentRecordingLyricsHeld || !_holyricsEnabled || !_holyricsWordSlidesActive || _holyricsWordSlideSequence is null ||
            wordIndex < 0 || wordIndex >= _holyricsWordSlideSequence.WordToSlideIndex.Count)
            return;
        var slideIndex = _holyricsWordSlideSequence.WordToSlideIndex[wordIndex];
        if (slideIndex == _lastHolyricsWordSlideIndex) return;
        _lastHolyricsWordSlideIndex = slideIndex;
        var version = Interlocked.Increment(ref _holyricsUpdateVersion);
        lock (_holyricsQueueSync)
        {
            _holyricsSendQueue = _holyricsSendQueue.ContinueWith(async _ =>
            {
                if (version != Interlocked.Read(ref _holyricsUpdateVersion)) return;
                await SendHolyricsWordSlideAsync(slideIndex);
            }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
            _ = ObserveHolyricsQueueAsync(_holyricsSendQueue);
        }
    }

    private async Task<bool> EnsureHolyricsWordSlidesAsync()
    {
        if (CurrentRecordingLyricsHeld || !_holyricsEnabled || _activeWordCues.Count < 2) return false;
        var videoId = _currentVideo?.VideoId ?? "";
        var target = _currentVideo;
        var cueIdentity = string.Join("\n", _activeWordCues.Select(word =>
            word.StartSeconds.ToString("R", CultureInfo.InvariantCulture) + "|" +
            word.EndSeconds.ToString("R", CultureInfo.InvariantCulture) + "|" + word.Text));
        var cueKey = SyncProfileStore.ComputeLyricsRevision(videoId + "\n" + cueIdentity);
        if (_holyricsWordSlidesActive &&
            string.Equals(_holyricsWordSlidesVideoId, videoId, StringComparison.Ordinal) &&
            string.Equals(_holyricsWordSlidesCueKey, cueKey, StringComparison.Ordinal))
            return true;

        try
        {
            if (!await _holyrics.SupportsWordCueSlidesAsync()) return false;
            if (CurrentRecordingLyricsHeld || !ReferenceEquals(_currentVideo, target)) return false;
            var sequence = HolyricsWordSlideBuilder.Build(_activeWordCues);
            if (sequence.Slides.Count < 2) return false;
            _holyricsWordSlidesPreparing = true;
            await QueueHolyricsWordSequenceAsync(sequence.Slides);
            if (CurrentRecordingLyricsHeld || !ReferenceEquals(_currentVideo, target))
            {
                _holyricsWordSlidesPreparing = false;
                return false;
            }
            _holyricsWordSlideSequence = sequence;
            _holyricsWordSlidesVideoId = videoId;
            _holyricsWordSlidesCueKey = cueKey;
            _holyricsWordSlidesActive = true;
            _lastHolyricsWordSlideIndex = -1;
            _holyricsWordSlidesPreparing = false;
            UpdateHolyricsWordSlide(_lastKnownPlaybackSeconds);
            return true;
        }
        catch (Exception ex)
        {
            _holyricsWordSlidesPreparing = false;
            _holyricsWordSlidesActive = false;
            _holyricsWordSlideSequence = null;
            _holyricsWordSlidesVideoId = "";
            _holyricsWordSlidesCueKey = "";
            _lastHolyricsWordSlideIndex = -1;
            AppLog.Error("[Holyrics word projection] Não foi possível iniciar a sequência por palavra; mantendo projeção por frase.", ex);
            Dispatcher.BeginInvoke(new Action(() =>
                StatusText.Text = "Holyrics sem suporte à sequência por palavra; mantendo projeção por frase."));
            if (!string.IsNullOrWhiteSpace(_currentProjectedLyric))
                QueueHolyricsUpdate(_currentProjectedLyric);
            return false;
        }
    }

    private Task QueueHolyricsWordSequenceAsync(IReadOnlyList<string> slides)
    {
        var version = Interlocked.Increment(ref _holyricsUpdateVersion);
        lock (_holyricsQueueSync)
        {
            _holyricsSendQueue = _holyricsSendQueue.ContinueWith(async _ =>
            {
                if (version != Interlocked.Read(ref _holyricsUpdateVersion)) return;
                await _holyrics.ShowWordCueSequenceAsync(slides, 0);
            }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
            _ = ObserveHolyricsQueueAsync(_holyricsSendQueue);
            return _holyricsSendQueue;
        }
    }

    private async Task SendHolyricsWordSlideAsync(int slideIndex)
    {
        try { await _holyrics.GoToSlideAsync(slideIndex); }
        catch (Exception ex)
        {
            _holyricsWordSlidesPreparing = false;
            _holyricsWordSlidesActive = false;
            _holyricsWordSlideSequence = null;
            _holyricsWordSlidesVideoId = "";
            _holyricsWordSlidesCueKey = "";
            _lastHolyricsWordSlideIndex = -1;
            AppLog.Error("[Holyrics word projection] A navegação por palavra falhou; projeção por frase será retomada.", ex);
            Dispatcher.BeginInvoke(new Action(() =>
                StatusText.Text = "Falha na navegação por palavra do Holyrics; projeção por frase retomada."));
            if (!string.IsNullOrWhiteSpace(_currentProjectedLyric))
                QueueHolyricsUpdate(_currentProjectedLyric);
        }
    }

    private void UpdateHolyricsWordSlide(double seconds)
    {
        // A projeção local é independente do Holyrics; somente o envio da sequência remota é opcional.
        if (CurrentRecordingLyricsHeld || _manualProjectionMode || !double.IsFinite(seconds) || _activeWordCues.Count == 0) return;
        var currentCueIndex = FindActiveCue(seconds);
        if (currentCueIndex >= 0 && !CueTimeline.IsAutomaticProjectionEligible(_cues[currentCueIndex])) return;
        var wordIndex = WordCuePlaybackClock.FindActiveWordIndex(_activeWordCues, seconds);
        if (wordIndex >= 0)
        {
            var word = _activeWordCues[wordIndex];
            if (_holyricsWordSlidesActive) QueueHolyricsWordSlide(wordIndex);
            var cueIndex = FindActiveCue(seconds);
            if (cueIndex >= 0 && _projection is not null)
                _projection.ShowLyricWithWordHighlight(_currentProjectedLyric, word.Text, _cues[cueIndex].Text);
            return;
        }
        if (_projection?.HasWordHighlight == true)
            _projection.ShowLyric(_currentProjectedLyric);
    }
}
