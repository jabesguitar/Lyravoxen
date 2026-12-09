using System.Text;

namespace Lyravoxen.Services;

public sealed record AsrTranscriptComparisonReport(
    bool IsComparable,
    bool ExactMatch,
    bool NeedsHumanReview,
    bool CanGenerateWordCues,
    int ReferenceWordCount,
    int TranscriptWordCount,
    int MatchedWordCount,
    int SubstitutionCount,
    int InsertionCount,
    int DeletionCount,
    double? WordErrorRate,
    double? CharacterErrorRate,
    double? LexicalPrecision,
    double? LexicalCoverage,
    IReadOnlyList<string> Issues);

/// <summary>
/// Compares an ASR text hypothesis with registered lyrics. This is lexical evidence only:
/// it does not infer timestamps, acoustic confidence, or create/promote WordCue values.
/// </summary>
public static class AsrTranscriptComparisonService
{
    private const int MaximumInputCharacters = 100_000;
    private const long MaximumWordMatrixCells = 4_000_000;
    private const long MaximumCharacterMatrixCells = 8_000_000;

    public static AsrTranscriptComparisonReport Compare(string? referenceLyrics, string? transcript)
    {
        if (string.IsNullOrWhiteSpace(referenceLyrics))
            return Ineligible("reference_lyrics_empty");
        if (referenceLyrics.Length > MaximumInputCharacters ||
            (transcript?.Length ?? 0) > MaximumInputCharacters)
            return Ineligible("input_character_limit_exceeded");

        // LyricOccurrenceIndexer normalizes accents/case and excludes recognized section headers,
        // while retaining every repeated occurrence (including repeated refrains).
        var reference = LyricOccurrenceIndexer.Index(referenceLyrics)
            .Select(word => word.NormalizedText).ToArray();
        var hypothesis = LyricOccurrenceIndexer.Index(transcript)
            .Select(word => word.NormalizedText).ToArray();

        if (reference.Length == 0)
            return Ineligible("reference_has_no_lyric_words");

        var wordCells = (long)(reference.Length + 1) * (hypothesis.Length + 1);
        if (wordCells > MaximumWordMatrixCells)
            return Ineligible("word_comparison_limit_exceeded", reference.Length, hypothesis.Length);

        var edits = CalculateWordEdits(reference, hypothesis);
        var referenceText = string.Join(' ', reference);
        var hypothesisText = string.Join(' ', hypothesis);
        double? characterErrorRate = null;
        var issues = new List<string>();

        var characterCells = (long)(referenceText.Length + 1) * (hypothesisText.Length + 1);
        if (characterCells <= MaximumCharacterMatrixCells)
        {
            var characterEdits = LevenshteinDistance(referenceText, hypothesisText);
            characterErrorRate = referenceText.Length == 0
                ? null
                : (double)characterEdits / referenceText.Length;
        }
        else
        {
            issues.Add("character_comparison_limit_exceeded");
        }

        if (hypothesis.Length == 0)
            issues.Add("transcription_empty_all_reference_words_omitted");

        var precisionDenominator = edits.Matched + edits.Insertions;
        var coverageDenominator = edits.Matched + edits.Deletions;
        var totalErrors = edits.Substitutions + edits.Insertions + edits.Deletions;

        return new AsrTranscriptComparisonReport(
            true,
            totalErrors == 0,
            true,
            false,
            reference.Length,
            hypothesis.Length,
            edits.Matched,
            edits.Substitutions,
            edits.Insertions,
            edits.Deletions,
            (double)totalErrors / reference.Length,
            characterErrorRate,
            precisionDenominator == 0 ? null : (double)edits.Matched / precisionDenominator,
            coverageDenominator == 0 ? null : (double)edits.Matched / coverageDenominator,
            issues);
    }

    private sealed record WordEditCounts(int Matched, int Substitutions, int Insertions, int Deletions);

    private static WordEditCounts CalculateWordEdits(
        IReadOnlyList<string> reference, IReadOnlyList<string> hypothesis)
    {
        var distance = new int[reference.Count + 1, hypothesis.Count + 1];
        for (var i = 0; i <= reference.Count; i++) distance[i, 0] = i;
        for (var j = 0; j <= hypothesis.Count; j++) distance[0, j] = j;

        for (var i = 1; i <= reference.Count; i++)
        for (var j = 1; j <= hypothesis.Count; j++)
        {
            var cost = string.Equals(reference[i - 1], hypothesis[j - 1], StringComparison.Ordinal) ? 0 : 1;
            distance[i, j] = Math.Min(distance[i - 1, j] + 1,
                Math.Min(distance[i, j - 1] + 1, distance[i - 1, j - 1] + cost));
        }

        var matched = 0;
        var substitutions = 0;
        var insertions = 0;
        var deletions = 0;
        var x = reference.Count;
        var y = hypothesis.Count;

        // Deterministic backtracking: exact match, substitution, insertion, then deletion.
        while (x > 0 || y > 0)
        {
            if (x > 0 && y > 0 &&
                string.Equals(reference[x - 1], hypothesis[y - 1], StringComparison.Ordinal) &&
                distance[x, y] == distance[x - 1, y - 1])
            {
                matched++;
                x--;
                y--;
            }
            else if (x > 0 && y > 0 && distance[x, y] == distance[x - 1, y - 1] + 1)
            {
                substitutions++;
                x--;
                y--;
            }
            else if (y > 0 && distance[x, y] == distance[x, y - 1] + 1)
            {
                insertions++;
                y--;
            }
            else if (x > 0 && distance[x, y] == distance[x - 1, y] + 1)
            {
                deletions++;
                x--;
            }
            else
            {
                throw new InvalidOperationException("Unable to backtrack ASR word edit distance.");
            }
        }

        return new WordEditCounts(matched, substitutions, insertions, deletions);
    }

    private static int LevenshteinDistance(string reference, string hypothesis)
    {
        // Rolling rows keep character-level memory bounded independently of text length.
        if (reference.Length > hypothesis.Length)
            (reference, hypothesis) = (hypothesis, reference);

        var previous = Enumerable.Range(0, reference.Length + 1).ToArray();
        var current = new int[reference.Length + 1];
        for (var j = 1; j <= hypothesis.Length; j++)
        {
            current[0] = j;
            for (var i = 1; i <= reference.Length; i++)
            {
                var cost = reference[i - 1] == hypothesis[j - 1] ? 0 : 1;
                current[i] = Math.Min(previous[i] + 1,
                    Math.Min(current[i - 1] + 1, previous[i - 1] + cost));
            }
            (previous, current) = (current, previous);
        }
        return previous[^1];
    }

    private static AsrTranscriptComparisonReport Ineligible(
        string reason, int referenceCount = 0, int transcriptCount = 0) =>
        new(false, false, true, false, referenceCount, transcriptCount, 0, 0, 0, 0,
            null, null, null, null, new[] { reason });
}
