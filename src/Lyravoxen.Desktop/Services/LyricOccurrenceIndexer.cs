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
        var insideBlankLineRun = false;

        foreach (Match match in Regex.Matches(lyrics, @"[\p{L}\p{N}]+"))
        {
            // When moving to a later line, count blank lines we crossed. This handles LF and
            // CRLF consistently; the current token line itself is never blank.
            while (lineIndex + 1 < lineStarts.Count && lineStarts[lineIndex + 1] <= match.Index)
            {
                var previousLineStart = lineStarts[lineIndex];
                var previousLineEnd = lineStarts[lineIndex + 1];
                var isBlankLine = string.IsNullOrWhiteSpace(lyrics.AsSpan(previousLineStart, previousLineEnd - previousLineStart));
                if (isBlankLine && !insideBlankLineRun)
                    stanzaIndex++;
                insideBlankLineRun = isBlankLine;
                lineIndex++;
            }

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
