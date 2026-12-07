using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

/// <summary>
/// Stable lexical occurrence identity for lyric tokens, including source line/stanza positions.
/// This is text indexing only: it does not infer audio timestamps, phonemes, or acoustic confidence.
/// </summary>
public sealed record LyricWordOccurrence(
    int WordIndex,
    int OccurrenceNumber,
    string Text,
    string NormalizedText,
    int CharacterStart,
    int CharacterLength,
    int LineIndex = 0,
    int StanzaIndex = 0,
    int SectionIndex = 0,
    string? SectionLabel = null);

public static class LyricOccurrenceIndexer
{
    public static IReadOnlyList<LyricWordOccurrence> Index(string? lyrics)
    {
        if (string.IsNullOrEmpty(lyrics))
            return Array.Empty<LyricWordOccurrence>();

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var occurrences = new List<LyricWordOccurrence>();
        var lineStarts = GetLineStarts(lyrics);
        var lineIndex = 0;
        var stanzaIndex = 0;

        foreach (Match match in Regex.Matches(lyrics, @"[\p{L}\p{N}]+"))
        {
            while (lineIndex + 1 < lineStarts.Count && lineStarts[lineIndex + 1] <= match.Index)
                lineIndex++;

            var lineStart = lineStarts[lineIndex];
            var lineEnd = lineIndex + 1 < lineStarts.Count ? lineStarts[lineIndex + 1] : lyrics.Length;
            var lineText = lyrics.AsSpan(lineStart, lineEnd - lineStart);
            if (string.IsNullOrWhiteSpace(lineText))
                stanzaIndex++;

            var normalized = Normalize(match.Value);
            if (normalized.Length == 0)
                continue;

            counts.TryGetValue(normalized, out var previous);
            var occurrenceNumber = previous + 1;
            counts[normalized] = occurrenceNumber;
            occurrences.Add(new LyricWordOccurrence(
                occurrences.Count,
                occurrenceNumber,
                match.Value,
                normalized,
                match.Index,
                match.Length,
                lineIndex,
                stanzaIndex));
        }

        return occurrences;
    }

    private static List<int> GetLineStarts(string lyrics)
    {
        var starts = new List<int> { 0 };
        for (var index = 0; index < lyrics.Length; index++)
        {
            if (lyrics[index] == '\\n')
                starts.Add(index + 1);
        }
        return starts;
    }

    private static string Normalize(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var withoutMarks = new string(decomposed.Where(character =>
            CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark).ToArray());
        return Regex.Replace(withoutMarks.ToLowerInvariant(), @"[^a-z0-9]+", "");
    }
}
