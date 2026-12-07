using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

/// <summary>
/// Stable lexical occurrence identity for lyric tokens. This is text indexing only:
/// it does not infer audio timestamps, phonemes, sections, or acoustic confidence.
/// </summary>
public sealed record LyricWordOccurrence(
    int WordIndex,
    int OccurrenceNumber,
    string Text,
    string NormalizedText,
    int CharacterStart,
    int CharacterLength);

public static class LyricOccurrenceIndexer
{
    public static IReadOnlyList<LyricWordOccurrence> Index(string? lyrics)
    {
        if (string.IsNullOrEmpty(lyrics))
            return Array.Empty<LyricWordOccurrence>();

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var occurrences = new List<LyricWordOccurrence>();
        foreach (Match match in Regex.Matches(lyrics, @"[\p{L}\p{N}]+"))
        {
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
                match.Length));
        }

        return occurrences;
    }

    private static string Normalize(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var withoutMarks = new string(decomposed.Where(character =>
            CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark).ToArray());
        return Regex.Replace(withoutMarks.ToLowerInvariant(), @"[^a-z0-9]+", "");
    }
}
