using System.Text;
using Lyravoxen.Models;

namespace Lyravoxen.Integration;

/// <summary>One Holyrics Quick Presentation slide per word, with a mapping from cue index to slide index.</summary>
public sealed record HolyricsWordSlideSequence(
    IReadOnlyList<string> Slides,
    IReadOnlyList<int> WordToSlideIndex);

/// <summary>
/// Builds full-phrase slides with one active word highlighted. Holyrics v2.23+ supports
/// QuickPresentation slides and StyledText; this adapter does not estimate timestamps.
/// </summary>
public static class HolyricsWordSlideBuilder
{
    public static HolyricsWordSlideSequence Build(
        IEnumerable<WordCue>? source,
        int maxWordsPerPhrase = 6,
        double maxGapSeconds = 1.1)
    {
        if (maxWordsPerPhrase is < 1 or > 20)
            throw new ArgumentOutOfRangeException(nameof(maxWordsPerPhrase));
        if (!double.IsFinite(maxGapSeconds) || maxGapSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(maxGapSeconds));

        var words = (source ?? Array.Empty<WordCue>()).ToList();
        if (words.Count is < 2 or > 1200 ||
            words.Any(word => word is null || !word.IsValid))
            return Empty();
        for (var i = 1; i < words.Count; i++)
            if (words[i].StartSeconds < words[i - 1].StartSeconds ||
                words[i].StartSeconds < words[i - 1].EndSeconds - 0.08)
                return Empty();

        var slides = new List<string>(words.Count);
        var mapping = new List<int>(words.Count);
        var phrase = new List<WordCue>();

        void FlushPhrase()
        {
            if (phrase.Count == 0) return;
            for (var activeIndex = 0; activeIndex < phrase.Count; activeIndex++)
            {
                mapping.Add(slides.Count);
                slides.Add(BuildStyledSlide(phrase, activeIndex));
            }
            phrase.Clear();
        }

        foreach (var word in words)
        {
            var gap = phrase.Count == 0 ? 0 : word.StartSeconds - phrase[^1].EndSeconds;
            if (phrase.Count > 0 && (gap > maxGapSeconds || phrase.Count >= maxWordsPerPhrase))
                FlushPhrase();

            phrase.Add(word);
            var trimmed = word.Text.Trim();
            if (trimmed.EndsWith('.') || trimmed.EndsWith('!') ||
                trimmed.EndsWith('?') || trimmed.EndsWith(';') ||
                trimmed.EndsWith(':'))
                FlushPhrase();
        }
        FlushPhrase();

        return slides.Count == words.Count
            ? new HolyricsWordSlideSequence(slides, mapping)
            : Empty();
    }

    private static string BuildStyledSlide(IReadOnlyList<WordCue> phrase, int activeIndex)
    {
        var text = new StringBuilder("<styled><color:FFFFFF>");
        for (var i = 0; i < phrase.Count; i++)
        {
            if (i > 0) text.Append(' ');
            var word = Escape(phrase[i].Text.Trim());
            if (i == activeIndex)
                text.Append("<color:00FFFF><b>").Append(word).Append("</b></color>");
            else
                text.Append(word);
        }
        text.Append("</color></styled>");
        return text.ToString();
    }

    private static string Escape(string value) =>
        value.Replace("&", "&amp;", StringComparison.Ordinal)
             .Replace("<", "&lt;", StringComparison.Ordinal)
             .Replace(">", "&gt;", StringComparison.Ordinal);

    private static HolyricsWordSlideSequence Empty() =>
        new(Array.Empty<string>(), Array.Empty<int>());
}
