using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>Clock for a specifically approved contiguous prefix. Does not authorize new candidates,
/// change playback, or extrapolate into unapproved intervals.</summary>
internal sealed class FastSyncProjectionPrefix
{
    internal sealed record Interval(LyricCue Cue, double End);
    private readonly LyricCue[] _cues;
    private readonly double _lastEnd;
    internal int Count => _cues.Length;
    private FastSyncProjectionPrefix(LyricCue[] cues, double lastEnd) { _cues = cues; _lastEnd = lastEnd; }

    internal static FastSyncProjectionPrefix? Create(IReadOnlyList<Interval> intervals, double duration, bool explicitlyApproved)
    {
        if (!explicitlyApproved || intervals.Count is < 1 or > 256 || !double.IsFinite(duration) || duration <= 0) return null;
        var end = 0d;
        var cues = new List<LyricCue>();
        foreach (var interval in intervals)
        {
            var cue = interval.Cue;
            if (cue is null || string.IsNullOrWhiteSpace(cue.Text) || string.IsNullOrWhiteSpace(cue.SectionId) ||
                cue.SourceLineIndex < 0 || !double.IsFinite(cue.Seconds) || !double.IsFinite(interval.End) ||
                cue.Seconds < end - .001 || cue.Seconds < 0 || interval.End <= cue.Seconds || interval.End > duration ||
                cue.NeedsReview || (cues.Count > 0 && cue.Seconds <= cues[^1].Seconds)) return null;
            cues.Add(new LyricCue { Seconds = cue.Seconds, Text = cue.Text, SectionId = cue.SectionId,
                OccurrenceIndex = cue.OccurrenceIndex, SourceLineIndex = cue.SourceLineIndex, IsManual = cue.IsManual,
                NeedsReview = false });
            end = interval.End;
        }
        return new FastSyncProjectionPrefix(cues.ToArray(), end);
    }

    internal string TextAt(double seconds, int lines)
    {
        if (!double.IsFinite(seconds) || seconds < 0 || seconds >= _lastEnd) return "";
        var index = CueTimeline.FindActiveIndex(_cues, seconds, 1d);
        return CueTimeline.BuildProjectionBlock(_cues, index, lines);
    }
}
