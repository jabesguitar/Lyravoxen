using System.IO;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;

namespace Lyravoxen;

public partial class MainWindow
{
    private readonly string? _youTubeLabDirectory = Environment.GetEnvironmentVariable("LYRAVOXEN_YOUTUBE_LAB_DIR");
    private DateTime _youTubeLabLastSample = DateTime.MinValue;
    private int _youTubeLabSampleCount;
    private static bool IsYouTubeLabVideo(string? id) => id is "M0phH2a8iFw" or "FQMVePi6vjw" or "4VhaVaBa__s" or "M7lc1UVf-VE";
    private bool IsYouTubeLabAutoplayRequested(string url) =>
        !string.IsNullOrWhiteSpace(_youTubeLabDirectory) &&
        Environment.GetEnvironmentVariable("LYRAVOXEN_YOUTUBE_LAB_AUTOPLAY") == "1" &&
        IsYouTubeLabVideo(YouTubeLink.TryGetVideoId(url));
    // Explicit diagnostic only. No media capture, text export or extra network request.
    // Time samples are collected only after the existing session/video ID checks.
    private void ObserveYouTubeLab(string kind, double seconds, int state, int? error = null)
    {
        if (string.IsNullOrWhiteSpace(_youTubeLabDirectory) || _youTubeLabSampleCount >= 1200 ||
            _currentVideo is null || _currentVideo.IsOffline || _pendingOnlineResume) return;
        var id = _currentVideo.VideoId;
        if (!IsYouTubeLabVideo(id)) return;
        var now = DateTime.UtcNow;
        if (kind == "time" && now - _youTubeLabLastSample < TimeSpan.FromSeconds(1)) return;
        try
        {
            if (kind == "time") _youTubeLabLastSample = now;
            var preview = ProjectionPreviewText?.Text ?? "";
            var cue = _lastAutomaticCue >= 0 && _lastAutomaticCue < _cues.Count
                ? _cues[_lastAutomaticCue] : null;
            var projectionObserved = kind == "projection" && state == 1 && _playerReady &&
                !_manualProjectionMode && !_automaticLyricsActive && !CurrentRecordingLyricsHeld &&
                cue is not null && Lyravoxen.Models.CueTimeline.IsAutomaticProjectionEligible(cue) &&
                !string.IsNullOrWhiteSpace(_currentProjectedLyric) && double.IsFinite(seconds);
            var row = new { utc = now, videoId = id, kind, seconds, state, error,
                duration = double.IsFinite(_playerDurationSeconds) ? _playerDurationSeconds : 0,
                ready = _playerReady, cueCount = _cues.Count, activeCue = _lastAutomaticCue,
                projectionObserved, cueStartSeconds = projectionObserved ? (double?)cue!.Seconds : null,
                configuredLeadSeconds = ProjectionLeadSeconds,
                previewLength = preview.Length, previewHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(preview))) };
            Directory.CreateDirectory(_youTubeLabDirectory);
            File.AppendAllText(Path.Combine(_youTubeLabDirectory, "player-samples.jsonl"), JsonSerializer.Serialize(row) + Environment.NewLine);
            _youTubeLabSampleCount++;
        }
        catch { /* Diagnostics must not interrupt playback. */ }
    }
}
