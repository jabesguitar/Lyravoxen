using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record WordCueAlignmentResult(
    IReadOnlyList<WordCue> Cues, int ExpectedWordCount, int MatchedWordCount, double AlignmentScore)
{
    /// <summary>Similaridade lexical média; não estima confiança acústica nem precisão dos timestamps.</summary>
    public double LexicalSimilarity => ExpectedWordCount == 0 ? 0 : AlignmentScore / ExpectedWordCount;
    public double Confidence => LexicalSimilarity; // Compatibilidade com consumidores existentes.
}

/// <summary>
/// Aligns recognized Whisper token-timed words to supplied lyrics in order.
/// Exact and conservative near-spelling matches are supported. Scores measure text similarity only;
/// this remains an ASR-assisted draft, not a forced aligner or acoustic-confidence estimator.
/// </summary>
public static class WordCueAligner
{
    private const double MinimumFuzzySimilarity = 0.82;

    private static string NormalizeWord(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var withoutMarks = new string(decomposed.Where(character =>
            CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark).ToArray());
        return Regex.Replace(withoutMarks.ToLowerInvariant(), @"[^a-z0-9]+", "");
    }

    private static int EditDistance(string left, string right)
    {
        if (left.Length == 0) return right.Length;
        if (right.Length == 0) return left.Length;
        var previous = Enumerable.Range(0, right.Length + 1).ToArray();
        var current = new int[right.Length + 1];
        for (var i = 1; i <= left.Length; i++)
        {
            current[0] = i;
            for (var j = 1; j <= right.Length; j++)
            {
                var substitution = previous[j - 1] + (left[i - 1] == right[j - 1] ? 0 : 1);
                current[j] = Math.Min(substitution, Math.Min(previous[j] + 1, current[j - 1] + 1));
            }
            (previous, current) = (current, previous);
        }
        return previous[right.Length];
    }

    private static double MatchScore(string expected, string observed)
    {
        if (expected.Length == 0 || observed.Length == 0) return 0;
        if (expected == observed) return 1;
        if (Math.Min(expected.Length, observed.Length) < 4) return 0;
        var similarity = 1d - (double)EditDistance(expected, observed) / Math.Max(expected.Length, observed.Length);
        return similarity >= MinimumFuzzySimilarity ? similarity : 0;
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
            return new WordCueAlignmentResult(Array.Empty<WordCue>(), expected.Count, 0, 0);

        var normalizedExpected = expected.Select(NormalizeWord).ToArray();
        var dp = new double[normalizedExpected.Length + 1, observed.Count + 1];
        for (var i = normalizedExpected.Length - 1; i >= 0; i--)
        {
            for (var j = observed.Count - 1; j >= 0; j--)
            {
                var match = MatchScore(normalizedExpected[i], observed[j].Normalized);
                dp[i, j] = Math.Max(match + dp[i + 1, j + 1],
                    Math.Max(dp[i + 1, j], dp[i, j + 1]));
            }
        }

        var aligned = new List<WordCue>();
        var expectedIndex = 0;
        var observedIndex = 0;
        var alignmentScore = 0d;
        while (expectedIndex < normalizedExpected.Length && observedIndex < observed.Count)
        {
            var match = MatchScore(normalizedExpected[expectedIndex], observed[observedIndex].Normalized);
            if (match > 0 &&
                Math.Abs(dp[expectedIndex, observedIndex] -
                    (match + dp[expectedIndex + 1, observedIndex + 1])) < 1e-9)
            {
                var source = observed[observedIndex].Cue;
                aligned.Add(new WordCue
                {
                    StartSeconds = source.StartSeconds,
                    EndSeconds = source.EndSeconds,
                    Text = expected[expectedIndex],
                    Confidence = match // lexical similarity, not acoustic confidence
                });
                alignmentScore += match;
                expectedIndex++;
                observedIndex++;
            }
            else if (dp[expectedIndex + 1, observedIndex] >= dp[expectedIndex, observedIndex + 1])
                expectedIndex++;
            else
                observedIndex++;
        }

        return new WordCueAlignmentResult(aligned, expected.Count, aligned.Count, alignmentScore);
    }
}