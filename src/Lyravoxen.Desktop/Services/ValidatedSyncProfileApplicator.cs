using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Converts a saved profile to legacy projection cues only after all identity and validation gates pass.
/// It does not mutate the profile or the active player.
/// </summary>
public static class ValidatedSyncProfileApplicator
{
    public static bool TryCreatePhraseCuesForSourceVideo(
        SyncProfile? profile,
        string compositionKey,
        string sourceVideoId,
        double sourceDurationSeconds,
        string lyricsRevision,
        out IReadOnlyList<LyricCue> phraseCues,
        double minimumConfidence = 0.90)
    {
        phraseCues = Array.Empty<LyricCue>();
        if (profile is null || !SyncProfileStore.IsExactValidatedSourceVideoProfile(
                profile, compositionKey, sourceVideoId, sourceDurationSeconds, lyricsRevision, minimumConfidence))
            return false;
        var words = profile.Words.OrderBy(word => word.StartSeconds).ToList();
        var cues = WordCueProjectionAdapter.ToPhraseCues(words);
        if (cues.Count == 0) return false;
        phraseCues = cues;
        return true;
    }

    public static bool TryCreatePhraseCues(
        SyncProfile? profile,
        string compositionKey,
        string arrangementFingerprint,
        string lyricsRevision,
        out IReadOnlyList<LyricCue> phraseCues,
        double minimumConfidence = 0.90)
    {
        phraseCues = Array.Empty<LyricCue>();
        if (profile is null ||
            profile.Status != SyncProfileStatus.Validated ||
            !double.IsFinite(profile.Confidence) ||
            profile.Confidence < minimumConfidence || profile.Confidence > 1 ||
            !double.IsFinite(minimumConfidence) || minimumConfidence < 0 || minimumConfidence > 1 ||
            string.IsNullOrWhiteSpace(arrangementFingerprint) ||
            string.IsNullOrWhiteSpace(lyricsRevision))
            return false;

        var expectedComposition = SyncProfileStore.BuildCompositionKey(compositionKey, "");
        var actualComposition = SyncProfileStore.BuildCompositionKey(profile.CompositionKey, "");
        if (expectedComposition.Length == 0 ||
            !string.Equals(expectedComposition, actualComposition, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(profile.ArrangementFingerprint, arrangementFingerprint, StringComparison.Ordinal) ||
            !string.Equals(profile.LyricsRevision, lyricsRevision, StringComparison.Ordinal))
            return false;

        var sourceWords = profile.Words ?? new List<WordCue>();
        if (profile.ExpectedWordCount > 0 &&
            sourceWords.Count < Math.Ceiling(profile.ExpectedWordCount * 0.90))
            return false;
        if (sourceWords.Count == 0 || sourceWords.Any(word => word is null || !word.IsValid))
            return false;
        var words = sourceWords.OrderBy(word => word.StartSeconds).ToList();
        if (words.Any(word => word.Confidence < 0.82) ||
            !WordCueTimelineValidator.IsValid(words)) return false;

        var cues = WordCueProjectionAdapter.ToPhraseCues(words);
        if (cues.Count == 0) return false;
        phraseCues = cues;
        return true;
    }
}