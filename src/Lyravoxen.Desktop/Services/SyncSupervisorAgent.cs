using System;

namespace Lyravoxen.Services;

public enum SyncAuthorityMode
{
    None = 0,
    HarmonyProvisional = 1,
    AudioTimed = 2,
    OcrVisual = 3
}

public sealed record SyncSupervisorDecision(
    bool Accepted,
    SyncAuthorityMode ActiveAuthority,
    string AgentName,
    double Confidence,
    string Reason);

/// <summary>
/// Lightweight cooperating-agents supervisor that arbitrates between Visual/OCR,
/// Text/Phonetic, Audio/Whisper, and Melody/Harmony agents with explicit authority
/// locking so sources never ping-pong mid-song.
/// </summary>
public sealed class SyncSupervisorAgent
{
    private readonly object _gate = new();
    private string _videoId = "";
    private SyncAuthorityMode _authority = SyncAuthorityMode.None;
    private double _authorityConfidence;
    private double _lastOcrTextSeenSeconds = double.NaN;

    public SyncAuthorityMode CurrentAuthority { get { lock (_gate) return _authority; } }
    public double LastOcrTextSeenSeconds { get { lock (_gate) return _lastOcrTextSeenSeconds; } }

    public void ResetForVideo(string? videoId)
    {
        lock (_gate)
        {
            _videoId = videoId ?? "";
            _authority = SyncAuthorityMode.None;
            _authorityConfidence = 0;
            _lastOcrTextSeenSeconds = double.NaN;
        }
    }

    public void RecordOcrVisibleText(string? videoId, double playbackSeconds)
    {
        if (!double.IsFinite(playbackSeconds) || playbackSeconds < 0) return;
        lock (_gate)
        {
            if (!string.IsNullOrEmpty(_videoId) && !string.IsNullOrEmpty(videoId) &&
                !string.Equals(_videoId, videoId, StringComparison.Ordinal))
                return;
            _lastOcrTextSeenSeconds = playbackSeconds;
        }
    }

    public bool HasRecentOcrText(double playbackSeconds, double windowSeconds = 14.0)
    {
        if (!double.IsFinite(playbackSeconds)) return false;
        lock (_gate)
        {
            return double.IsFinite(_lastOcrTextSeenSeconds) &&
                   playbackSeconds >= _lastOcrTextSeenSeconds &&
                   (playbackSeconds - _lastOcrTextSeenSeconds) < windowSeconds;
        }
    }

    public SyncSupervisorDecision EvaluateAuthority(
        string? videoId,
        SyncAuthorityMode requested,
        string agentName,
        double confidence,
        double playbackSeconds)
    {
        lock (_gate)
        {
            var vid = videoId ?? "";
            if (!string.Equals(_videoId, vid, StringComparison.Ordinal))
            {
                _videoId = vid;
                _authority = SyncAuthorityMode.None;
                _authorityConfidence = 0;
                _lastOcrTextSeenSeconds = double.NaN;
            }

            if (requested == SyncAuthorityMode.OcrVisual)
            {
                if (confidence < 0.56)
                    return Log(vid, false, _authority, agentName, confidence, "ocr_below_min_conf");
                if (double.IsFinite(playbackSeconds) && playbackSeconds >= 0)
                    _lastOcrTextSeenSeconds = playbackSeconds;
                if (_authority == SyncAuthorityMode.AudioTimed && _authorityConfidence >= 0.92 && confidence < 0.80)
                    return Log(vid, false, _authority, agentName, confidence, "verified_audio_kept");
                _authority = SyncAuthorityMode.OcrVisual;
                _authorityConfidence = Math.Max(_authorityConfidence, confidence);
                return Log(vid, true, _authority, agentName, confidence, "ocr_authority_locked");
            }

            if (requested == SyncAuthorityMode.HarmonyProvisional)
            {
                if (_authority == SyncAuthorityMode.OcrVisual)
                    return Log(vid, false, _authority, agentName, confidence, "blocked_by_active_ocr");
                if (_authority == SyncAuthorityMode.AudioTimed)
                    return Log(vid, false, _authority, agentName, confidence, "blocked_by_verified_audio");
                _authority = SyncAuthorityMode.HarmonyProvisional;
                _authorityConfidence = confidence;
                return Log(vid, true, _authority, agentName, confidence, "harmony_provisional_active");
            }

            if (requested == SyncAuthorityMode.AudioTimed)
            {
                if (_authority == SyncAuthorityMode.OcrVisual && HasRecentOcrText(playbackSeconds, 20.0))
                    return Log(vid, false, _authority, agentName, confidence, "ocr_still_active_no_mid_song_switch");
                _authority = SyncAuthorityMode.AudioTimed;
                _authorityConfidence = confidence;
                return Log(vid, true, _authority, agentName, confidence, "audio_timed_authority_locked");
            }

            return Log(vid, false, _authority, agentName, confidence, "noop");
        }
    }

    private static SyncSupervisorDecision Log(
        string videoId, bool accepted, SyncAuthorityMode active, string agent, double conf, string reason)
    {
        try
        {
            AppLog.Info($"[Supervisor] id={videoId} agente={agent} autoridade={active} aceito={accepted} conf={conf:F2} motivo={reason}");
        }
        catch { }
        return new SyncSupervisorDecision(accepted, active, agent, conf, reason);
    }
}
