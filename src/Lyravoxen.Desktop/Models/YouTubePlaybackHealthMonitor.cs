namespace Lyravoxen.Models;

/// <summary>
/// Detects persistent YouTube buffering or a playback clock that stopped advancing.
/// The monitor consumes player events; network probes remain a secondary signal.
/// </summary>
public sealed class YouTubePlaybackHealthMonitor
{
    private static readonly TimeSpan BufferingThreshold = TimeSpan.FromSeconds(1.5);
    private static readonly TimeSpan NoProgressThreshold = TimeSpan.FromSeconds(1.5);
    private static readonly TimeSpan MinimumProgress = TimeSpan.FromSeconds(0.15);
    private static readonly TimeSpan BackwardSeekThreshold = TimeSpan.FromSeconds(0.5);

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
        var movedForward = _lastPositionSeconds.HasValue &&
            currentSeconds >= _lastPositionSeconds.Value + MinimumProgress.TotalSeconds;
        var movedBackwardBySeek = _lastPositionSeconds.HasValue &&
            currentSeconds < _lastPositionSeconds.Value - BackwardSeekThreshold.TotalSeconds;
        if (!_lastPositionSeconds.HasValue || movedForward || movedBackwardBySeek)
        {
            _lastPositionSeconds = currentSeconds;
            _lastProgressUtc = observedAtUtc;
        }
    }

    public bool IsStalled(DateTime nowUtc)
    {
        if (!_playbackActive) return false;
        if (_bufferingSinceUtc.HasValue && nowUtc - _bufferingSinceUtc.Value >= BufferingThreshold)
            return true;
        return _lastProgressUtc.HasValue && nowUtc - _lastProgressUtc.Value >= NoProgressThreshold;
    }

    public void Reset()
    {
        _lastProgressUtc = null;
        _bufferingSinceUtc = null;
        _lastPositionSeconds = null;
        _playbackActive = false;
    }
}
