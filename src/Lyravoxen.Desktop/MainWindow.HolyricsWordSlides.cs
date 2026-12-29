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
    private long _holyricsWordGeneration;

    private void ClearHolyricsWordSlides()
    {
        Interlocked.Increment(ref _holyricsWordGeneration);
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
        var generation = Interlocked.Read(ref _holyricsWordGeneration);
        var version = Interlocked.Increment(ref _holyricsUpdateVersion);
        lock (_holyricsQueueSync)
        {
            _holyricsSendQueue = _holyricsSendQueue.ContinueWith(async _ =>
            {
                if (version != Interlocked.Read(ref _holyricsUpdateVersion)) return;
                await SendHolyricsWordSlideAsync(slideIndex, generation);
            }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
            _ = ObserveHolyricsQueueAsync(_holyricsSendQueue);
        }
    }

    private async Task<bool> EnsureHolyricsWordSlidesAsync()
    {
        if (CurrentRecordingLyricsHeld || !_holyricsEnabled || _activeWordCues.Count < 2) return false;
        var videoId = _currentVideo?.VideoId ?? "";
        var target = _currentVideo;
        var words = _activeWordCues;
        var cueIdentity = string.Join("\n", words.Select(word =>
            word.StartSeconds.ToString("R", CultureInfo.InvariantCulture) + "|" +
            word.EndSeconds.ToString("R", CultureInfo.InvariantCulture) + "|" + word.Text));
        var cueKey = SyncProfileStore.ComputeLyricsRevision(videoId + "\n" + cueIdentity);
        if (_holyricsWordSlidesActive &&
            string.Equals(_holyricsWordSlidesVideoId, videoId, StringComparison.Ordinal) &&
            string.Equals(_holyricsWordSlidesCueKey, cueKey, StringComparison.Ordinal))
            return true;

        var generation = Interlocked.Increment(ref _holyricsWordGeneration);
        Interlocked.Increment(ref _holyricsUpdateVersion);
        _holyricsWordSlidesPreparing = false;
        _holyricsWordSlidesActive = false;
        _holyricsWordSlideSequence = null;
        _lastHolyricsWordSlideIndex = -1;
        bool StillCurrent() => generation == Interlocked.Read(ref _holyricsWordGeneration) &&
            !CurrentRecordingLyricsHeld && ReferenceEquals(_currentVideo, target) &&
            ReferenceEquals(_activeWordCues, words);

        try
        {
            if (!await _holyrics.SupportsWordCueSlidesAsync() || !StillCurrent()) return false;
            var sequence = HolyricsWordSlideBuilder.Build(words);
            if (sequence.Slides.Count < 2) return false;
            _holyricsWordSlidesPreparing = true;
            var delivered = await QueueHolyricsWordSequenceAsync(sequence.Slides);
            if (!StillCurrent() || !delivered)
            {
                if (generation == Interlocked.Read(ref _holyricsWordGeneration))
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
            if (!StillCurrent()) return false;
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

    private Task<bool> QueueHolyricsWordSequenceAsync(IReadOnlyList<string> slides)
    {
        var version = Interlocked.Increment(ref _holyricsUpdateVersion);
        lock (_holyricsQueueSync)
        {
            var delivery = _holyricsSendQueue.ContinueWith(async _ =>
            {
                if (version != Interlocked.Read(ref _holyricsUpdateVersion)) return false;
                await _holyrics.ShowWordCueSequenceAsync(slides, 0);
                return true;
            }, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
            _holyricsSendQueue = delivery;
            _ = ObserveHolyricsQueueAsync(_holyricsSendQueue);
            return delivery;
        }
    }

    private async Task SendHolyricsWordSlideAsync(int slideIndex, long generation)
    {
        try { await _holyrics.GoToSlideAsync(slideIndex); }
        catch (Exception ex)
        {
            AppLog.Error("[Holyrics word projection] A navegação por palavra falhou.", ex);
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (generation != Interlocked.Read(ref _holyricsWordGeneration)) return;
                ClearHolyricsWordSlides();
                StatusText.Text = "Falha na navegação por palavra do Holyrics; projeção por frase retomada.";
                if (!string.IsNullOrWhiteSpace(_currentProjectedLyric))
                    QueueHolyricsUpdate(_currentProjectedLyric);
            }));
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
