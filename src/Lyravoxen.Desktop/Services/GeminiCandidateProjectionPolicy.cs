namespace Lyravoxen.Services;

using Lyravoxen.Models;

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
}
