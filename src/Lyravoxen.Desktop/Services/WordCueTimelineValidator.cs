using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>Checks word timing order and prevents materially overlapping cues from being validated.</summary>
public static class WordCueTimelineValidator
{
    public const double MaximumOverlapSeconds = 0.08;

    public static bool IsValid(
        IReadOnlyList<WordCue>? cues,
        double maximumOverlapSeconds = MaximumOverlapSeconds)
    {
        if (cues is null || cues.Count == 0 ||
            !double.IsFinite(maximumOverlapSeconds) ||
            maximumOverlapSeconds < 0 || maximumOverlapSeconds > 0.5)
            return false;

        WordCue? previous = null;
        foreach (var cue in cues)
        {
            if (cue is null || !cue.IsValid) return false;
            if (previous is not null)
            {
                if (cue.StartSeconds < previous.StartSeconds ||
                    cue.StartSeconds < previous.EndSeconds - maximumOverlapSeconds)
                    return false;
            }
            previous = cue;
        }
        return true;
    }
}
