using Lyravoxen.Services;

public static class WordCueDraftCandidateAdapterTests
{
    public static void Run()
    {
        var mapping = new VocalInstrumentalCandidateMappingPipeline.Result(
            true,
            "NeedsReview",
            "vocal_instrumental_word_onsets_candidate_shadow_only",
            "vocal-recording-01",
            "playback-recording-01",
            "verse",
            "verse-01",
            "lead",
            "evidence-set-01",
            CandidateOnly: true,
            PublishedToScheduler: false,
            new[]
            {
                new VocalPlaybackWordOnsetMapper.MappedWordOnset("gloria", 30.5, 0.98, 0.93),
                new VocalPlaybackWordOnsetMapper.MappedWordOnset("a", 32.5, 0.97, 0.91),
                new VocalPlaybackWordOnsetMapper.MappedWordOnset("deus", 34.5, 0.99, 0.95)
            });

        var result = WordCueDraftCandidateAdapter.Create(
            mapping, "youtube:track-01", "lyrics-revision-01", 4);
        Check(result.Success && result.Status == "NeedsReview" &&
              result.ReasonCode == "word_cue_draft_requires_human_review" &&
              result.TrackIdentity == "youtube:track-01" &&
              result.LyricsRevisionId == "lyrics-revision-01" &&
              result.SessionRevision == 4 &&
              result.VocalRecordingId == "vocal-recording-01" &&
              result.PlaybackRecordingId == "playback-recording-01" &&
              result.EvidenceSetId == "evidence-set-01" &&
              result.CandidateOnly && result.RequiresHumanReview &&
              !result.PublishedToScheduler && !result.CanProject &&
              result.Words.Count == 3,
            "14H.4 converte onsets candidate em drafts WordCue NeedsReview");

        Check(result.Words[0].Token == "gloria" &&
              Math.Abs(result.Words[0].StartSeconds - 30.5) < 0.001 &&
              result.Words[0].EndSeconds is null &&
              result.Words[0].LexicalConfidence == 0.98 &&
              result.Words[0].AcousticConfidence == 0.93 &&
              result.Words[0].SectionId == "verse" &&
              result.Words[0].OccurrenceId == "verse-01" &&
              result.Words[0].Layer == "lead",
            "14H.4 preserva token, onset, confidence e identidade musical sem inventar fim de palavra");

        Check(!WordCueDraftCandidateAdapter.Create(
                mapping with { Success = false, Status = "Abstain" },
                "youtube:track-01", "lyrics-revision-01", 4).Success &&
              !WordCueDraftCandidateAdapter.Create(
                mapping with { PublishedToScheduler = true },
                "youtube:track-01", "lyrics-revision-01", 4).Success &&
              !WordCueDraftCandidateAdapter.Create(
                mapping with { CandidateOnly = false },
                "youtube:track-01", "lyrics-revision-01", 4).Success,
            "14H.4 rejeita resultado falho, publicado ou fora de candidate-only");

        Check(WordCueDraftCandidateAdapter.Create(
                mapping with
                {
                    Words = new[]
                    {
                        new VocalPlaybackWordOnsetMapper.MappedWordOnset("", 30.5, 0.9, 0.9)
                    }
                },
                "youtube:track-01", "lyrics-revision-01", 4).ReasonCode ==
              "draft_word_onset_or_confidence_invalid",
            "14H.4 rejeita token vazio");
        Check(WordCueDraftCandidateAdapter.Create(
                mapping with
                {
                    Words = new[]
                    {
                        new VocalPlaybackWordOnsetMapper.MappedWordOnset("gloria", 30.5, 1.2, 0.9)
                    }
                },
                "youtube:track-01", "lyrics-revision-01", 4).ReasonCode ==
              "draft_word_onset_or_confidence_invalid",
            "14H.4 rejeita confidence fora do intervalo");
        Check(WordCueDraftCandidateAdapter.Create(
                mapping with
                {
                    Words = new[]
                    {
                        new VocalPlaybackWordOnsetMapper.MappedWordOnset("gloria", 30.5, 0.9, 0.9),
                        new VocalPlaybackWordOnsetMapper.MappedWordOnset("a", 30.4, 0.9, 0.9)
                    }
                },
                "youtube:track-01", "lyrics-revision-01", 4).ReasonCode ==
              "draft_word_onset_or_confidence_invalid",
            "14H.4 rejeita onsets regressivos");
        Check(WordCueDraftCandidateAdapter.Create(
                mapping with { Words = Array.Empty<VocalPlaybackWordOnsetMapper.MappedWordOnset>() },
                "youtube:track-01", "lyrics-revision-01", 4).ReasonCode ==
              "draft_word_onsets_missing",
            "14H.4 não cria draft sem onsets");

        Check(WordCueDraftCandidateAdapter.Create(
                mapping, "", "lyrics-revision-01", 4).ReasonCode ==
              "draft_track_lyrics_or_revision_missing" &&
              WordCueDraftCandidateAdapter.Create(
                mapping, "youtube:track-01", "", 4).ReasonCode ==
              "draft_track_lyrics_or_revision_missing" &&
              WordCueDraftCandidateAdapter.Create(
                mapping, "youtube:track-01", "lyrics-revision-01", 0).ReasonCode ==
              "draft_track_lyrics_or_revision_missing",
            "14H.4 exige identidade da faixa, revisão da letra e revisão de sessão");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
