using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record WordCueAlignmentResult(
    IReadOnlyList<WordCue> Cues, int ExpectedWordCount, int MatchedWordCount)
{
    public double Confidence => ExpectedWordCount == 0 ? 0 : (double)MatchedWordCount / ExpectedWordCount;
}

/// <summary>
/// Aligns recognized Whisper token-timed words to the supplied lyric line in order.
/// This is an ASR-assisted draft aligner, not a forced aligner; callers must keep results NeedsReview.
/// </summary>
public static class WordCueAligner
{
    private static string NormalizeWord(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var withoutMarks = new string(decomposed.Where(character =>
            CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark).ToArray());
        return Regex.Replace(withoutMarks.ToLowerInvariant(), @"[^a-z0-9]+", "");
    }

    public static WordCueAlignmentResult AlignLine(string expectedLine, IEnumerable<WordCue>? recognizedWords)
    {
        var expected = Regex.Matches(expectedLine ?? "", @"[\p{L}\p{N}]+")
            .Select(match => match.Value).ToList();
        var observed = (recognizedWords ?? Array.Empty<WordCue>())
            .Where(word => word is not null && word.IsValid)
            .OrderBy(word => word.StartSeconds)
            .Select(word => (Cue: word, Normalized: NormalizeWord(word.Text)))
            .Where(item => item.Normalized.Length > 0)
            .ToList();

        if (expected.Count == 0 || observed.Count == 0)
            return new WordCueAlignmentResult(Array.Empty<WordCue>(), expected.Count, 0);

        var normalizedExpected = expected.Select(NormalizeWord).ToArray();
        var dp = new int[normalizedExpected.Length + 1, observed.Count + 1];
        for (var i = normalizedExpected.Length - 1; i >= 0; i--)
            for (var j = observed.Count - 1; j >= 0; j--)
                dp[i, j] = normalizedExpected[i] == observed[j].Normalized
                    ? 1 + dp[i + 1, j + 1]
                    : Math.Max(dp[i + 1, j], dp[i, j + 1]);

        var aligned = new List<WordCue>(dp[0, 0]);
        var expectedIndex = 0;
        var observedIndex = 0;
        while (expectedIndex < normalizedExpected.Length && observedIndex < observed.Count)
        {
            if (normalizedExpected[expectedIndex] == observed[observedIndex].Normalized)
            {
                var source = observed[observedIndex].Cue;
                aligned.Add(new WordCue
                {
                    StartSeconds = source.StartSeconds,
                    EndSeconds = source.EndSeconds,
                    Text = expected[expectedIndex]
                });
                expectedIndex++;
                observedIndex++;
            }
            else if (dp[expectedIndex + 1, observedIndex] >= dp[expectedIndex, observedIndex + 1])
                expectedIndex++;
            else
                observedIndex++;
        }

        return new WordCueAlignmentResult(aligned, expected.Count, aligned.Count);
    }
}