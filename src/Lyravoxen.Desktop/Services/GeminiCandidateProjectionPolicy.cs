namespace Lyravoxen.Services;

using Lyravoxen.Models;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>Projection gate for Gemini's single-source candidates. A review candidate may be shown, never promoted as approved.</summary>
internal static class GeminiCandidateProjectionPolicy
{
    public const double HighConfidenceThreshold = 0.85;
    public const int MinimumTimedLines = 2;

    public static bool CanProjectWithReview(
        IReadOnlyList<LyricCue> candidate,
        bool hasApprovedExistingCues)
    {
        if (hasApprovedExistingCues || candidate is null || candidate.Count < MinimumTimedLines)
            return false;
        return candidate.All(cue => cue is not null && double.IsFinite(cue.Seconds) && cue.Seconds >= 0 &&
            !string.IsNullOrWhiteSpace(cue.Text) && cue.Confidence is double confidence &&
            double.IsFinite(confidence) && confidence >= HighConfidenceThreshold);
    }

    public static bool HasApprovedCues(IEnumerable<LyricCue>? cues) =>
        cues?.Any(cue => cue is not null && (!cue.NeedsReview || cue.IsManual)) == true;

    // Compare ordered line occurrences one-to-one. The earliest feasible reference
    // match leaves the largest remaining suffix; a reference can never be reused.
    // Approval requires every expected line, not just a high-scoring subset.
    internal static (bool Ready, string Reason) ValidateIndependent(
        IReadOnlyList<LyricCue>? candidate, IReadOnlyList<LyricCue>? independent, int expectedLineCount)
    {
        const double tolerance = 1.5;
        if (expectedLineCount is < MinimumTimedLines or > 120 ||
            candidate is null || candidate.Count != expectedLineCount)
            return (false, "Nem todas as linhas da letra receberam tempo.");
        if (!IsOrderedTimeline(candidate) ||
            candidate.Any(cue => cue.Confidence is not double confidence ||
                !double.IsFinite(confidence) || confidence < 0.75 || confidence > 1))
            return (false, "Candidato com tempos, texto ou confiança inválidos.");
        if (independent is null || independent.Count < candidate.Count ||
            !IsOrderedTimeline(independent))
            return (false, "Falta uma segunda fonte temporizada independente e ordenada.");
        var referenceIndex = 0;
        foreach (var line in candidate)
        {
            var text = Normalize(line.Text);
            var matched = false;
            while (referenceIndex < independent.Count)
            {
                var source = independent[referenceIndex];
                if (source.Seconds > line.Seconds + tolerance)
                    break;
                referenceIndex++;
                if (source.NeedsReview || Math.Abs(source.Seconds - line.Seconds) > tolerance ||
                    !string.Equals(Normalize(source.Text), text, StringComparison.Ordinal))
                    continue;
                matched = true;
                break;
            }
            if (!matched)
                return (false, "Falta confirmação de uma ocorrência distinta, na ordem, até 1,5 s.");
        }
        return (true, "Todas as linhas concordaram com ocorrências distintas e ordenadas, até 1,5 s.");
    }

    private static bool IsOrderedTimeline(IReadOnlyList<LyricCue> cues)
    {
        var previous = -1d;
        foreach (var cue in cues)
        {
            if (cue is null || !double.IsFinite(cue.Seconds) || cue.Seconds < 0 ||
                cue.Seconds <= previous || string.IsNullOrWhiteSpace(cue.Text) ||
                Normalize(cue.Text).Length == 0)
                return false;
            previous = cue.Seconds;
        }
        return true;
    }

    internal static string Normalize(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();
        foreach (var ch in normalized)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                builder.Append(char.ToLowerInvariant(ch));
        return Regex.Replace(builder.ToString(), @"[^a-z0-9]+", "");
    }
}
