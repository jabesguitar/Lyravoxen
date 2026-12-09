namespace Lyravoxen.Services;

/// <summary>
/// Converts candidate playback onsets into review-only WordCue draft data.
/// The current singing alignment contract provides starts but not reliable ends, so
/// EndSeconds remains null rather than inventing word durations.
/// </summary>
public static class WordCueDraftCandidateAdapter
{
    public sealed record DraftWord(
        string Token,
        double StartSeconds,
        double? EndSeconds,
        double? LexicalConfidence,
        double? AcousticConfidence,
        string SectionId,
        string OccurrenceId,
        string Layer);

    public sealed record Result(
        bool Success,
        string Status,
        string ReasonCode,
        string TrackIdentity,
        string LyricsRevisionId,
        int SessionRevision,
        string VocalRecordingId,
        string PlaybackRecordingId,
        string EvidenceSetId,
        bool CandidateOnly,
        bool RequiresHumanReview,
        bool PublishedToScheduler,
        IReadOnlyList<DraftWord> Words)
    {
        public bool CanProject => false;
    }

    public static Result Create(
        VocalInstrumentalCandidateMappingPipeline.Result? mapping,
        string? trackIdentity,
        string? lyricsRevisionId,
        int sessionRevision)
    {
        if (mapping is null || !mapping.Success ||
            !string.Equals(mapping.Status, "NeedsReview", StringComparison.Ordinal) ||
            !mapping.CandidateOnly || mapping.PublishedToScheduler || mapping.CanProject)
            return Failure("mapping_not_reviewable_candidate");
        if (string.IsNullOrWhiteSpace(trackIdentity) ||
            string.IsNullOrWhiteSpace(lyricsRevisionId) || sessionRevision < 1)
            return Failure("draft_track_lyrics_or_revision_missing");
        if (string.IsNullOrWhiteSpace(mapping.VocalRecordingId) ||
            string.IsNullOrWhiteSpace(mapping.PlaybackRecordingId) ||
            string.Equals(mapping.VocalRecordingId, mapping.PlaybackRecordingId, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(mapping.EvidenceSetId) ||
            string.IsNullOrWhiteSpace(mapping.SectionId) ||
            string.IsNullOrWhiteSpace(mapping.OccurrenceId) ||
            string.IsNullOrWhiteSpace(mapping.Layer))
            return Failure("draft_mapping_identity_invalid");
        if (mapping.Words is null || mapping.Words.Count == 0)
            return Failure("draft_word_onsets_missing");

        var words = new List<DraftWord>(mapping.Words.Count);
        var previousOnset = double.NegativeInfinity;
        foreach (var word in mapping.Words)
        {
            if (word is null || string.IsNullOrWhiteSpace(word.Token) ||
                !double.IsFinite(word.PlaybackStartSeconds) ||
                word.PlaybackStartSeconds < 0 ||
                word.PlaybackStartSeconds <= previousOnset ||
                !ConfidenceValid(word.LexicalConfidence) ||
                !ConfidenceValid(word.AcousticConfidence))
                return Failure("draft_word_onset_or_confidence_invalid");

            words.Add(new DraftWord(
                word.Token,
                word.PlaybackStartSeconds,
                EndSeconds: null,
                word.LexicalConfidence,
                word.AcousticConfidence,
                mapping.SectionId,
                mapping.OccurrenceId,
                mapping.Layer));
            previousOnset = word.PlaybackStartSeconds;
        }

        return new Result(
            true,
            "NeedsReview",
            "word_cue_draft_requires_human_review",
            trackIdentity,
            lyricsRevisionId,
            sessionRevision,
            mapping.VocalRecordingId,
            mapping.PlaybackRecordingId,
            mapping.EvidenceSetId,
            CandidateOnly: true,
            RequiresHumanReview: true,
            PublishedToScheduler: false,
            words.AsReadOnly());
    }

    private static bool ConfidenceValid(double? value) =>
        value is null || (double.IsFinite(value.Value) && value.Value is >= 0 and <= 1);

    private static Result Failure(string reasonCode) =>
        new(false, "Abstain", reasonCode, "", "", 0, "", "", "",
            CandidateOnly: true,
            RequiresHumanReview: true,
            PublishedToScheduler: false,
            Array.Empty<DraftWord>());
}
