using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Session-bound consumer for a stream of independently validated, contiguous lyric cues.
/// The acoustic backend must establish projection authorization before publishing each batch.
/// Candidate diagnostics alone are not authorization. The buffer never writes the catalogue.
/// All calls are serialized by the owning preparation/UI dispatcher.
/// </summary>
public sealed class ProgressiveProjectionBuffer
{
    public sealed record Batch(
        string SessionId, string PlaybackId, int Revision,
        AiSyncIncrementalSessionContract.SourceBinding Binding,
        int StartOrdinal, IReadOnlyList<LyricCue> Cues,
        double VerifiedThroughSeconds, bool IsFinal);

    public sealed record View(
        string Text, int ReadyCues, int TotalCues, double CoveragePercent,
        double BufferedSeconds, bool WaitingForEvidence, int MissedDeadlines, bool IsComplete);

    private readonly AiSyncIncrementalSessionContract.Session _identity;
    private readonly List<LyricCue> _cues = new();
    private readonly int _expectedCues;
    private readonly double _duration;
    private readonly double _lead;
    private double _verifiedThrough;
    private int _missedDeadlines;
    private bool _complete;
    private bool _cancelled;

    public ProgressiveProjectionBuffer(AiSyncIncrementalSessionContract.Session identity,
        int expectedCues, double durationSeconds, double leadSeconds = 1.0)
    {
        if (!AiSyncIncrementalSessionContract.ValidateBoundSession(identity).IsValid ||
            expectedCues is < 1 or > 100000 || !double.IsFinite(durationSeconds) ||
            durationSeconds <= 0 || !double.IsFinite(leadSeconds) || leadSeconds < 0 || leadSeconds > 10)
            throw new ArgumentException("Invalid progressive session");
        _identity = identity;
        _expectedCues = expectedCues;
        _duration = durationSeconds;
        _lead = leadSeconds;
    }

    public bool TryAppend(Batch batch, double playbackSeconds, bool projectionAuthorized, out string reason)
    {
        reason = "batch_rejected";
        if (_cancelled || _complete || !projectionAuthorized || batch is null ||
            !double.IsFinite(playbackSeconds) || playbackSeconds < 0 ||
            batch.SessionId != _identity.SessionId || batch.PlaybackId != _identity.PlaybackId ||
            batch.Revision != _identity.Revision || batch.Binding != _identity.Binding)
            return false;
        if (batch.Cues is null || batch.Cues.Count == 0 ||
            batch.StartOrdinal != _cues.Count ||
            batch.Cues.Count > _expectedCues - _cues.Count ||
            !double.IsFinite(batch.VerifiedThroughSeconds) ||
            batch.VerifiedThroughSeconds <= _verifiedThrough || batch.VerifiedThroughSeconds > _duration)
            return false;
        var endCount = _cues.Count + batch.Cues.Count;
        if (batch.IsFinal != (endCount == _expectedCues) ||
            (batch.IsFinal && batch.VerifiedThroughSeconds != _duration) ||
            (!batch.IsFinal && batch.VerifiedThroughSeconds >= _duration))
            return false;

        // Verify original order; do not sort invalid evidence into a seemingly valid timeline.
        var previous = _cues.Count == 0 ? -1d : _cues[^1].Seconds;
        foreach (var cue in batch.Cues)
        {
            if (!CueTimeline.IsAutomaticProjectionEligible(cue) || cue.NeedsReview ||
                cue.Seconds <= previous || cue.Seconds > batch.VerifiedThroughSeconds ||
                (_cues.Count > 0 && cue.Seconds <= _verifiedThrough))
                return false;
            previous = cue.Seconds;
        }

        // Clone the accepted data; source producer mutation cannot change already published cues.
        foreach (var cue in CueTimeline.Normalize(batch.Cues))
        {
            var deadline = Math.Max(0, cue.Seconds - _lead);
            if (playbackSeconds > deadline + 1e-6) _missedDeadlines++;
            _cues.Add(cue);
        }
        _verifiedThrough = batch.VerifiedThroughSeconds;
        _complete = batch.IsFinal;
        reason = "accepted";
        return true;
    }

    public View Read(double playbackSeconds, int lineCount)
    {
        if (!double.IsFinite(playbackSeconds) || playbackSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(playbackSeconds));
        var target = Math.Min(_duration, playbackSeconds + _lead);
        var waiting = _cancelled || !_complete && target > _verifiedThrough;
        var text = waiting ? "" : CueTimeline.BuildAutomaticProjectionBlock(
            _cues, CueTimeline.FindActiveIndex(_cues, playbackSeconds, _lead), lineCount);
        return new View(text, _cancelled ? 0 : _cues.Count, _expectedCues,
            _cancelled ? 0 : _cues.Count * 100d / _expectedCues,
            _cancelled ? 0 : Math.Max(0, _verifiedThrough - playbackSeconds),
            waiting, _missedDeadlines, _complete && !_cancelled);
    }

    public bool TryGetCompleteForPersistence(out IReadOnlyList<LyricCue> cues)
    {
        cues = _complete && !_cancelled ? CueTimeline.Normalize(_cues) : Array.Empty<LyricCue>();
        return _complete && !_cancelled;
    }

    public void Cancel()
    {
        _cancelled = true;
        _cues.Clear();
    }
}
