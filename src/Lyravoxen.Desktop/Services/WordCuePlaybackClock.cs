using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>Stateless absolute-clock lookup; supports pause, forward seek and backward seek.</summary>
public static class WordCuePlaybackClock
{
    public static int FindActiveWordIndex(IReadOnlyList<WordCue>? cues, double playbackSeconds)
    {
        if (cues is null || cues.Count == 0 || !double.IsFinite(playbackSeconds) || playbackSeconds < 0)
            return -1;
        var low = 0;
        var high = cues.Count - 1;
        while (low <= high)
        {
            var middle = low + ((high - low) / 2);
            if (cues[middle].StartSeconds <= playbackSeconds) low = middle + 1;
            else high = middle - 1;
        }
        if (high < 0) return -1;
        var candidate = cues[high];
        return candidate.IsValid && playbackSeconds >= candidate.StartSeconds &&
               playbackSeconds < candidate.EndSeconds ? high : -1;
    }

    public static WordCue? FindActiveWord(IReadOnlyList<WordCue>? cues, double playbackSeconds)
    {
        var index = FindActiveWordIndex(cues, playbackSeconds);
        return index >= 0 ? cues![index] : null;
    }
}