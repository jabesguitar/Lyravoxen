"""Selective recovery of the historical decoder seek verification; no player rewrite."""
from pathlib import Path
import sys

root=Path(sys.argv[1])
path=root/"MainWindow.MediaFailover.cs"
source=path.read_text(encoding="utf-8-sig")
start="    private void LocalAudioPlayer_MediaOpened(object sender, RoutedEventArgs e)"
end="    private void CompletePreparedLocalNextAfterOpen()"
assert source.count(start)==1 and source.count(end)==1
before, tail=source.split(start,1)
old, after=tail.split(end,1)
assert old.count("_lastKnownPlaybackSeconds = target;")==1
replacement='''    private async void LocalAudioPlayer_MediaOpened(object sender, RoutedEventArgs e)
    {
        if (!_pendingLocalSeek) return;
        // Guard against an event completing after a manual selection or a new seek.
        var openedVideo = _currentVideo;
        var openedPath = openedVideo?.LocalPath;
        var requested = _pendingLocalPlaybackStartSeconds;
        bool StillCurrent() => _pendingLocalSeek && ReferenceEquals(_currentVideo, openedVideo) &&
            string.Equals(_currentVideo?.LocalPath, openedPath, StringComparison.OrdinalIgnoreCase) &&
            Math.Abs(_pendingLocalPlaybackStartSeconds-requested)<0.001;
        try
        {
            var target = requested;
            if (LocalAudioPlayer.NaturalDuration.HasTimeSpan)
            {
                var duration = LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds;
                if (duration > 0) target = Math.Clamp(target, 0, Math.Max(0, duration - 0.1));
            }
            // Some decoders ignore a seek issued before their playback clock starts.
            LocalAudioPlayer.Pause();
            LocalAudioPlayer.Play();
            LocalAudioPlayer.Position = TimeSpan.FromSeconds(target);
            await Task.Delay(140);
            if (!StillCurrent()) return;
            var actual = Math.Max(0, LocalAudioPlayer.Position.TotalSeconds);
            if (Math.Abs(actual-target)>1.25)
            {
                LocalAudioPlayer.Pause();
                LocalAudioPlayer.Position = TimeSpan.FromSeconds(target);
                LocalAudioPlayer.Play();
                await Task.Delay(160);
                if (!StillCurrent()) return;
                actual = Math.Max(0, LocalAudioPlayer.Position.TotalSeconds);
            }
            if (!StillCurrent()) return;
            var aligned = double.IsFinite(actual) && Math.Abs(actual-target)<=1.25;
            _lastKnownPlaybackSeconds = actual;
            _pendingLocalSeek = false;
            _isLocalAudioPlaying = true;
            _playbackEnded = false;
            _audioTimer.Start();
            _lastAutomaticCue = -1;
            UpdateOfflinePlaybackPosition();
            if (_cues.Count>0 && !_manualDraftProjectionActive && !_manualProjectionMode && !_automaticLyricsActive && !CurrentRecordingLyricsHeld)
            {
                var cueIndex = FindActiveCue(actual);
                _lastAutomaticCue = cueIndex;
                if (cueIndex>=0) PublishCueBlock(cueIndex);
            }
            PersistCurrentPlaybackPosition(actual, force: true);
            AppLog.Info($"Failover decoder seek: requested={target:0.###}s actual={actual:0.###}s aligned={aligned} volume={LocalAudioPlayer.Volume:0.00} mute={LocalAudioPlayer.IsMuted} cues={_cues.Count}");
            StatusText.Text = aligned
                ? $"Cópia offline retomada em {TimeSpan.FromSeconds(actual):mm\\\\:ss}. Música e letra alinhadas."
                : $"Áudio offline abriu em {TimeSpan.FromSeconds(actual):mm\\\\:ss}; seek solicitado {TimeSpan.FromSeconds(target):mm\\\\:ss} ainda divergente.";
            if (_currentVideo is { IsOffline: true } localVideo && !CurrentRecordingLyricsHeld &&
                LocalAudioPlayer.NaturalDuration.HasTimeSpan)
                _ = PrepareLocalAudioProfileAsync(localVideo);
            CompletePreparedLocalNextAfterOpen();
        }
        catch (Exception ex)
        {
            if (!StillCurrent()) return;
            _pendingLocalSeek = false;
            _isLocalAudioPlaying = false;
            _audioTimer.Stop();
            ClearPendingPreparedLocalNext();
            PlayNextButton.IsEnabled = _nextOfflineVideo is not null || !string.IsNullOrWhiteSpace(_nextVideoUrl);
            AppLog.Error("Falha ao verificar seek efetivo do decoder local", ex);
            StatusText.Text = "Falha ao confirmar posição do áudio local: " + ex.Message;
        }
    }

'''
output=before+replacement+end+after
assert "await Task.Delay(140);" in output and "await Task.Delay(160);" in output
assert "PersistCurrentPlaybackPosition(actual, force: true)" in output
path.write_text(output,encoding="utf-8")
print("P0 actual decoder seek verified, with current recording guards")
