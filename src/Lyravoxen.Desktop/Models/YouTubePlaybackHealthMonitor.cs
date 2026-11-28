namespace Lyravoxen.Models;

/// <summary>
/// Detects a YouTube player that remains in buffering or stops advancing while playback is intended.
/// This does not use network reachability as a proxy for actual media progress.
/// </summary>
public sealed class YouTubePlaybackHealthMonitor
{
    private DateTime? _lastProgressUtc;
    private DateTime? _bufferingSinceUtc;
    private double? _lastPositionSeconds;
    private bool _playbackActive;

    public void Observe(int playerState, double currentSeconds, DateTime observedAtUtc)
    {
        if (playerState is 0 or 2 or -1 or 5)
        {
            Reset();
            return;
        }
        if (playerState is not (1 or 3)) return;

        _playbackActive = true;
        if (playerState == 3) _bufferingSinceUtc ??= observedAtUtc;
        else _bufferingSinceUtc = null;

        if (!double.IsFinite(currentSeconds) || currentSeconds < 0) return;
        var movedForward = _lastPositionSeconds.HasValue && currentSeconds >= _lastPositionSeconds.Value + 0.15;
        var movedBackwardBySeek = _lastPositionSeconds.HasValue && currentSeconds < _lastPositionSeconds.Value - 0.5;
        if (!_lastPositionSeconds.HasValue || movedForward || movedBackwardBySeek)
        {
            _lastPositionSeconds = currentSeconds;
            _lastProgressUtc = observedAtUtc;
        }
    }

    public bool IsStalled(DateTime nowUtc)
    {
        if (!_playbackActive) return false;
        if (_bufferingSinceUtc.HasValue && nowUtc - _bufferingSinceUtc.Value >= TimeSpan.FromSeconds(7))
            return true;
        return _lastProgressUtc.HasValue && nowUtc - _lastProgressUtc.Value >= TimeSpan.FromSeconds(12);
    }

    public void Reset()
    {
        _lastProgressUtc = null;
        _bufferingSinceUtc = null;
        _lastPositionSeconds = null;
        _playbackActive = false;
    }
}
