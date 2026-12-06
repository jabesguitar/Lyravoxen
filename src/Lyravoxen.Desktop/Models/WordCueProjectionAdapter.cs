namespace Lyravoxen.Models;

/// <summary>
/// Converts validated word timestamps into legacy phrase-level cues for the existing projection engine.
/// This is a presentation adapter only; it does not estimate or invent word timings.
/// </summary>
public static class WordCueProjectionAdapter
{
    public static List<LyricCue> ToPhraseCues(
        IEnumerable<WordCue>? words,
        int maxWordsPerCue = 6,
        double maxGapSeconds = 1.1)
    {
        if (maxWordsPerCue is < 1 or > 20)
            throw new ArgumentOutOfRangeException(nameof(maxWordsPerCue));
        if (!double.IsFinite(maxGapSeconds) || maxGapSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(maxGapSeconds));

        var source = (words ?? Array.Empty<WordCue>()).ToList();
        if (source.Any(word => word is null || !word.IsValid))
            return new List<LyricCue>();

        var ordered = source.OrderBy(word => word.StartSeconds).ToList();
        for (var i = 1; i < ordered.Count; i++)
        {
            if (ordered[i].StartSeconds < ordered[i - 1].EndSeconds - 0.08)
                return new List<LyricCue>();
        }

        var result = new List<LyricCue>();
        var current = new List<WordCue>();

        void Flush()
        {
            if (current.Count == 0) return;
            result.Add(new LyricCue
            {
                Seconds = current[0].StartSeconds,
                Text = string.Join(" ", current.Select(word => word.Text.Trim()))
            });
            current.Clear();
        }

        foreach (var word in ordered)
        {
            var gap = current.Count == 0 ? 0 : word.StartSeconds - current[^1].EndSeconds;
            if (current.Count > 0 &&
                (gap > maxGapSeconds || current.Count >= maxWordsPerCue))
                Flush();

            current.Add(word);
            var trimmed = word.Text.Trim();
            if (trimmed.EndsWith('.') || trimmed.EndsWith('!') ||
                trimmed.EndsWith('?') || trimmed.EndsWith(';') ||
                trimmed.EndsWith(':'))
                Flush();
        }

        Flush();
        return result;
    }
}
