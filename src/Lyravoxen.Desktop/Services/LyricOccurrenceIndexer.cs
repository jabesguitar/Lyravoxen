using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

/// <summary>
/// Stable lexical occurrence identity for lyric tokens, including source line/stanza/section positions.
/// Section headers such as [Verso 1] and [Refrão] are metadata, not sung lyric tokens.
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
    string? SectionLabel = null,
    string SectionId = "",
    string OccurrenceId = "");

public static class LyricOccurrenceIndexer
{
    private static readonly Regex KnownSectionPattern =
        new(@"^(?:verso|estrofe|refrao|coro|ponte|bridge|prerefrao|intro|introducao|outro|final|solo|interludio|instrumental|coda)\d*$",
            RegexOptions.Compiled);

    public static IReadOnlyList<LyricWordOccurrence> Index(string? lyrics)
    {
        if (string.IsNullOrEmpty(lyrics))
            return Array.Empty<LyricWordOccurrence>();

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var occurrences = new List<LyricWordOccurrence>();
        var lineStarts = GetLineStarts(lyrics);
        var lineIsSectionHeader = new bool[lineStarts.Count];
        var lineSectionIndexes = new int[lineStarts.Count];
        var lineSectionLabels = new string?[lineStarts.Count];
        var lineSectionIds = new string[lineStarts.Count];
        var lineOccurrenceIds = new string[lineStarts.Count];
        var sectionOccurrenceCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        var activeSectionIndex = 0;
        string? activeSectionLabel = null;
        var activeSectionId = "section";
        var activeOccurrenceId = "section_01";

        for (var index = 0; index < lineStarts.Count; index++)
        {
            var start = lineStarts[index];
            var end = index + 1 < lineStarts.Count ? lineStarts[index + 1] - 1 : lyrics.Length;
            if (end > start && lyrics[end - 1] == '\r') end--;
            var line = lyrics.Substring(start, Math.Max(0, end - start));
            if (TryGetSectionLabel(line, out var label))
            {
                activeSectionIndex++;
                activeSectionLabel = label;
                activeSectionId = Normalize(label);
                if (activeSectionId.Length == 0) activeSectionId = "section";
                sectionOccurrenceCounts.TryGetValue(activeSectionId, out var previousSectionOccurrence);
                var sectionOccurrenceNumber = previousSectionOccurrence + 1;
                sectionOccurrenceCounts[activeSectionId] = sectionOccurrenceNumber;
                activeOccurrenceId = $"{activeSectionId}_{sectionOccurrenceNumber:D2}";
                lineIsSectionHeader[index] = true;
            }
            lineSectionIndexes[index] = activeSectionIndex;
            lineSectionLabels[index] = activeSectionLabel;
            lineSectionIds[index] = activeSectionId;
            lineOccurrenceIds[index] = activeOccurrenceId;
        }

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
                var isBlankLine = lyrics.AsSpan(previousLineStart, previousLineEnd - previousLineStart).Trim().IsEmpty;
                if (isBlankLine && !insideBlankLineRun)
                    stanzaIndex++;
                insideBlankLineRun = isBlankLine;
                lineIndex++;
            }

            if (lineIsSectionHeader[lineIndex])
                continue;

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
                stanzaIndex,
                lineSectionIndexes[lineIndex],
                lineSectionLabels[lineIndex],
                lineSectionIds[lineIndex],
                lineOccurrenceIds[lineIndex]));
        }

        return occurrences;
    }

    private static bool TryGetSectionLabel(string line, out string label)
    {
        label = "";
        var trimmed = line.Trim();
        if (trimmed.Length < 3 || trimmed[0] != '[' || trimmed[^1] != ']')
            return false;

        var candidate = trimmed[1..^1].Trim();
        if (candidate.Length == 0 || candidate.Length > 48)
            return false;

        var normalized = Normalize(candidate);
        if (!KnownSectionPattern.IsMatch(normalized))
            return false;

        label = candidate;
        return true;
    }

    private static List<int> GetLineStarts(string lyrics)
    {
        var starts = new List<int> { 0 };
        for (var index = 0; index < lyrics.Length; index++)
        {
            if (lyrics[index] == '\n')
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
