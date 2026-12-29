using System.Collections.ObjectModel;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Immutable observation returned by an alternate lyric engine.
/// These values are diagnostics only and never replace the original result.
/// </summary>
public sealed record LyricEngineCandidateResult(
    string EngineId,
    string EngineVersion,
    IReadOnlyList<WordCue> Cues,
    string? Error = null,
    bool TimedOut = false);

/// <summary>
/// Immutable diagnostic for one candidate engine. A failed candidate is retained as data.
/// </summary>
public sealed record LyricEngineObservation(
    string EngineId,
    string EngineVersion,
    bool IsUsable,
    int WordCount,
    int MatchedWordCount,
    int MissingWordCount,
    int ExtraWordCount,
    bool HasLexicalDivergence,
    bool HasTimingDivergence,
    string? Failure,
    bool TimedOut);

/// <summary>
/// Shadow-mode output. EffectiveCues always refers to the original timeline.
/// Human review is mandatory; this contract intentionally has no promote/apply operation.
/// </summary>
public sealed record LyricEngineShadowReport(
    string OriginalEngineId,
    string OriginalEngineVersion,
    IReadOnlyList<WordCue> EffectiveCues,
    IReadOnlyList<LyricEngineObservation> Observations,
    bool NeedsReview,
    IReadOnlyList<string> ReviewReasons);

/// <summary>
/// Runs deterministic comparisons over already-produced candidate outputs.
/// It does not start processes, download models, modify cues, or estimate acoustic confidence.
/// </summary>
public static class LyricEngineShadowRouter
{
    public static LyricEngineShadowReport Evaluate(
        string originalEngineId,
        string originalEngineVersion,
        IReadOnlyList<WordCue> originalCues,
        IEnumerable<LyricEngineCandidateResult>? candidates,
        double timingDivergenceThresholdMilliseconds = 120)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(originalEngineId);
        ArgumentException.ThrowIfNullOrWhiteSpace(originalEngineVersion);
        ArgumentNullException.ThrowIfNull(originalCues);

        if (!double.IsFinite(timingDivergenceThresholdMilliseconds) ||
            timingDivergenceThresholdMilliseconds < 0 ||
            timingDivergenceThresholdMilliseconds > 60_000)
            throw new ArgumentOutOfRangeException(nameof(timingDivergenceThresholdMilliseconds));

        // Copy the original references and values into a detached read-only snapshot.
        var originalSnapshot = Array.AsReadOnly(originalCues.Select(CloneCue).ToArray());
        var reasons = new List<string>();
        var observations = new List<LyricEngineObservation>();
        var originalIsValid = originalSnapshot.Count > 0 && WordCueTimelineValidator.IsValid(originalSnapshot);

        if (!originalIsValid)
            reasons.Add("Original timeline is empty or invalid; human review is required.");

        var candidateList = (candidates ?? Array.Empty<LyricEngineCandidateResult>()).ToArray();
        if (candidateList.Length == 0)
            reasons.Add("No alternate engine result was provided.");

        foreach (var candidate in candidateList)
        {
            if (candidate is null)
            {
                reasons.Add("A null candidate result was provided.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(candidate.EngineId) ||
                string.IsNullOrWhiteSpace(candidate.EngineVersion))
            {
                observations.Add(new LyricEngineObservation(
                    candidate.EngineId ?? string.Empty,
                    candidate.EngineVersion ?? string.Empty,
                    false, candidate.Cues?.Count ?? 0, 0, originalSnapshot.Count,
                    candidate.Cues?.Count ?? 0, true, false,
                    "Candidate engine identity/version is missing.", candidate.TimedOut));
                reasons.Add("A candidate has incomplete engine identity.");
                continue;
            }

            if (!originalIsValid)
            {
                observations.Add(new LyricEngineObservation(
                    candidate.EngineId, candidate.EngineVersion, false,
                    candidate.Cues?.Count ?? 0, 0, originalSnapshot.Count,
                    candidate.Cues?.Count ?? 0, true, false,
                    "Original timeline is invalid; candidate comparison was skipped.", candidate.TimedOut));
                continue;
            }

            if (candidate.TimedOut)
            {
                observations.Add(new LyricEngineObservation(
                    candidate.EngineId, candidate.EngineVersion, false,
                    candidate.Cues?.Count ?? 0, 0, originalSnapshot.Count,
                    candidate.Cues?.Count ?? 0, true, false,
                    candidate.Error ?? "Candidate timed out.", true));
                reasons.Add($"Engine '{candidate.EngineId}' timed out.");
                continue;
            }

            if (!string.IsNullOrWhiteSpace(candidate.Error))
            {
                observations.Add(new LyricEngineObservation(
                    candidate.EngineId, candidate.EngineVersion, false,
                    candidate.Cues?.Count ?? 0, 0, originalSnapshot.Count,
                    candidate.Cues?.Count ?? 0, true, false,
                    candidate.Error, false));
                reasons.Add($"Engine '{candidate.EngineId}' failed: {candidate.Error}");
                continue;
            }

            if (candidate.Cues is null || candidate.Cues.Count == 0 ||
                !WordCueTimelineValidator.IsValid(candidate.Cues))
            {
                observations.Add(new LyricEngineObservation(
                    candidate.EngineId, candidate.EngineVersion, false,
                    candidate.Cues?.Count ?? 0, 0, originalSnapshot.Count,
                    candidate.Cues?.Count ?? 0, true, false,
                    "Candidate timeline is empty or invalid.", false));
                reasons.Add($"Engine '{candidate.EngineId}' returned an invalid timeline.");
                continue;
            }

            // The underlying LCS comparator uses O(n*m) memory; bound work before invoking it.
            if ((long)originalSnapshot.Count * candidate.Cues.Count > 4_000_000L)
            {
                observations.Add(new LyricEngineObservation(
                    candidate.EngineId, candidate.EngineVersion, false,
                    candidate.Cues.Count, 0, originalSnapshot.Count,
                    candidate.Cues.Count, true, false,
                    "Combined timeline size exceeds the safe comparison allocation limit.", false));
                reasons.Add($"Engine '{candidate.EngineId}' exceeded the safe comparison size limit.");
                continue;
            }

            var comparison = VocalAlignmentComparisonService.Compare(originalSnapshot, candidate.Cues);
            if (!comparison.IsComparable)
            {
                observations.Add(new LyricEngineObservation(
                    candidate.EngineId, candidate.EngineVersion, false,
                    candidate.Cues.Count, 0, originalSnapshot.Count,
                    candidate.Cues.Count, true, false,
                    string.Join(" ", comparison.Issues), false));
                reasons.Add($"Engine '{candidate.EngineId}' produced a non-comparable result.");
                continue;
            }

            var timingDelta = comparison.MaximumBoundaryDeltaMilliseconds ?? 0;
            var lexicalDivergence = comparison.MissingFromVocalCount > 0 ||
                                    comparison.ExtraInVocalCount > 0;
            var timingDivergence = timingDelta > timingDivergenceThresholdMilliseconds;

            observations.Add(new LyricEngineObservation(
                candidate.EngineId,
                candidate.EngineVersion,
                true,
                candidate.Cues.Count,
                comparison.MatchedWordCount,
                comparison.MissingFromVocalCount,
                comparison.ExtraInVocalCount,
                lexicalDivergence,
                timingDivergence,
                null,
                false));

            if (lexicalDivergence)
                reasons.Add($"Engine '{candidate.EngineId}' has lexical omissions or extras.");
            if (timingDivergence)
                reasons.Add($"Engine '{candidate.EngineId}' exceeds the configured timing-difference threshold.");
        }

        // Conservative policy: all results remain reviewable, including unanimous agreement.
        // Agreement is not evidence of correctness and cannot authorize automatic promotion.
        if (observations.Count == 0)
            reasons.Add("No usable alternate engine observation is available.");

        return new LyricEngineShadowReport(
            originalEngineId,
            originalEngineVersion,
            originalSnapshot,
            new ReadOnlyCollection<LyricEngineObservation>(observations),
            true,
            new ReadOnlyCollection<string>(reasons.Distinct(StringComparer.Ordinal).ToArray()));
    }

    private static WordCue CloneCue(WordCue cue)
    {
        ArgumentNullException.ThrowIfNull(cue);
        return new WordCue
        {
            StartSeconds = cue.StartSeconds,
            EndSeconds = cue.EndSeconds,
            Text = cue.Text,
            Confidence = cue.Confidence,
            AlignmentScore = cue.AlignmentScore,
            SectionId = cue.SectionId,
            OccurrenceId = cue.OccurrenceId,
            Layer = cue.Layer
        };
    }
}
