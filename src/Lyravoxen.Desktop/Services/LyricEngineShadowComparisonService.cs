using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record LyricEngineShadowEvidence(
    string EngineId,
    string EngineVersion,
    string AudioSha256,
    string LyricsSha256,
    IReadOnlyList<WordCue> Cues);

public sealed record LyricEngineShadowComparisonReport(
    bool IsComparable,
    bool NeedsReview,
    bool CanPromote,
    VocalAlignmentComparisonReport? TimingComparison,
    LyricEngineShadowReport? ShadowReport,
    IReadOnlyList<string> Issues);

/// <summary>
/// Compares two engine outputs only when both were produced from the exact same audio bytes
/// and exact same lyric revision. This diagnostic contract can never promote a candidate.
/// </summary>
public static class LyricEngineShadowComparisonService
{
    public static LyricEngineShadowComparisonReport Compare(
        LyricEngineShadowEvidence original,
        LyricEngineShadowEvidence candidate,
        double timingDivergenceThresholdMilliseconds = 120)
    {
        ArgumentNullException.ThrowIfNull(original);
        ArgumentNullException.ThrowIfNull(candidate);
        var issues = new List<string>();

        if (string.IsNullOrWhiteSpace(original.EngineId) ||
            string.IsNullOrWhiteSpace(original.EngineVersion) ||
            string.IsNullOrWhiteSpace(candidate.EngineId) ||
            string.IsNullOrWhiteSpace(candidate.EngineVersion))
            issues.Add("Both engine identities and versions are required.");
        if (string.Equals(original.EngineId, candidate.EngineId, StringComparison.OrdinalIgnoreCase))
            issues.Add("A paired comparison requires two distinct engine identities.");
        if (!IsSha256(original.AudioSha256) || !IsSha256(candidate.AudioSha256))
            issues.Add("Both audio identities must be valid SHA-256 fingerprints.");
        else if (!string.Equals(original.AudioSha256, candidate.AudioSha256, StringComparison.OrdinalIgnoreCase))
            issues.Add("Audio fingerprints differ; engine outputs cannot be compared.");
        if (!IsSha256(original.LyricsSha256) || !IsSha256(candidate.LyricsSha256))
            issues.Add("Both lyric identities must be valid SHA-256 fingerprints.");
        else if (!string.Equals(original.LyricsSha256, candidate.LyricsSha256, StringComparison.OrdinalIgnoreCase))
            issues.Add("Lyric fingerprints differ; engine outputs cannot be compared.");
        if (original.Cues is null || original.Cues.Count == 0 || !WordCueTimelineValidator.IsValid(original.Cues))
            issues.Add("Original engine timeline is empty or invalid.");
        if (candidate.Cues is null || candidate.Cues.Count == 0 || !WordCueTimelineValidator.IsValid(candidate.Cues))
            issues.Add("Candidate engine timeline is empty or invalid.");
        if (!double.IsFinite(timingDivergenceThresholdMilliseconds) ||
            timingDivergenceThresholdMilliseconds < 0 ||
            timingDivergenceThresholdMilliseconds > 60_000)
            throw new ArgumentOutOfRangeException(nameof(timingDivergenceThresholdMilliseconds));

        if (issues.Count > 0)
            return new LyricEngineShadowComparisonReport(false, true, false, null, null, issues);

        var timing = VocalAlignmentComparisonService.Compare(original.Cues!, candidate.Cues!);
        if (!timing.IsComparable)
        {
            issues.AddRange(timing.Issues);
            return new LyricEngineShadowComparisonReport(false, true, false, timing, null, issues);
        }

        var shadow = LyricEngineShadowRouter.Evaluate(
            original.EngineId,
            original.EngineVersion,
            original.Cues,
            new[]
            {
                new LyricEngineCandidateResult(candidate.EngineId, candidate.EngineVersion, candidate.Cues!)
            },
            timingDivergenceThresholdMilliseconds);
        issues.AddRange(shadow.ReviewReasons);
        issues.Add("Paired engine agreement is diagnostic only; human review remains mandatory.");
        return new LyricEngineShadowComparisonReport(true, true, false, timing, shadow,
            issues.Distinct(StringComparer.Ordinal).ToArray());
    }

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);
}
