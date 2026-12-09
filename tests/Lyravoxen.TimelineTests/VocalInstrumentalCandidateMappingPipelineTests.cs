using Lyravoxen.Models;
using Lyravoxen.Services;

public static class VocalInstrumentalCandidateMappingPipelineTests
{
    public static void Run()
    {
        const string vocalRecordingId = "vocal-reference-14h3";
        const string playbackRecordingId = "instrumental-playback-14h3";
        const string vocalSha = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        const string playbackSha = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
        const string vocalSourceId = "vocal-source-14h3";
        const string playbackSourceId = "playback-source-14h3";
        const string trackIdentity = "youtube:track-14h3";
        const string lyricsRevisionId = "lyrics-revision-14h3";
        const string cancellationGenerationId = "cancel-generation-14h3";

        var vocalSource = new RecordingAudioSourceDescriptor(
            RecordingAudioSourceKind.VocalReferenceStemFile,
            vocalSourceId,
            "explicitly selected vocal-only reference fixture",
            false);
        var playbackSource = new RecordingAudioSourceDescriptor(
            RecordingAudioSourceKind.InstrumentalStemFile,
            playbackSourceId,
            "explicitly confirmed instrumental-only offline playback fixture",
            true);

        var vocalIdentity = new VocalToInstrumentalRecordingIdentity(
            vocalRecordingId, VocalToInstrumentalRecordingRole.VocalReference,
            vocalSha, 60, "authorized vocal reference fixture", vocalSourceId);
        var playbackIdentity = new VocalToInstrumentalRecordingIdentity(
            playbackRecordingId, VocalToInstrumentalRecordingRole.InstrumentalPlayback,
            playbackSha, 60, "confirmed instrumental playback fixture", playbackSourceId);

        MusicalAnchor VocalAnchor(string id, double time) =>
            new(id, time, "verse", "verse-01", "lead", "barline");
        MusicalAnchor PlaybackAnchor(string id, double time) =>
            new(id, time, "verse", "verse-01", "lead", "barline");

        var map = new VocalToInstrumentalMapBundle(
            1,
            vocalIdentity,
            playbackIdentity,
            new[]
            {
                new AnchorCorrespondence(VocalAnchor("v-anchor-1", 40),
                    PlaybackAnchor("p-anchor-1", 30), "human-audited", "evidence-1"),
                new AnchorCorrespondence(VocalAnchor("v-anchor-2", 50),
                    PlaybackAnchor("p-anchor-2", 40), "human-audited", "evidence-2")
            },
            new[]
            {
                new VocalToInstrumentalMapSegment(
                    39, 49, 29, 39, "verse", "verse-01", "lead", true, null)
            },
            "evidence-set-14h3");

        var vocalFrames = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
            vocalRecordingId, vocalSha, BuildFrames(40));
        var playbackFrames = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
            playbackRecordingId, playbackSha, BuildFrames(30));

        var options = new TemporalChromaFeatureExtractor.Options(
            SampleRate: 11025, FftSize: 2048, HopSize: 512, MaximumFrames: 512);
        var vocalProfile = ChromaExtractionProvenance.Create(options);
        var playbackProfile = ChromaExtractionProvenance.Create(options);
        var vocalSequenceProvenanceId =
            VocalInstrumentalCandidateMappingPipeline.CreateSequenceProvenanceId(vocalFrames, vocalProfile);
        var playbackSequenceProvenanceId =
            VocalInstrumentalCandidateMappingPipeline.CreateSequenceProvenanceId(playbackFrames, playbackProfile);

        Check(vocalProfile.Fingerprint == playbackProfile.Fingerprint &&
              vocalSequenceProvenanceId.Length == 64 &&
              playbackSequenceProvenanceId.Length == 64 &&
              vocalSequenceProvenanceId != playbackSequenceProvenanceId,
            "14H.3 deriva proveniências de sequência distintas mesmo com o mesmo perfil de extração");

        var session = new AiSyncIncrementalSessionContract.Session(
            "session-14h3", "playback-session-14h3", 3,
            AiSyncIncrementalSessionContract.State.MappingPlayback, 1, 3)
        {
            Binding = new AiSyncIncrementalSessionContract.SourceBinding(
                vocalSourceId, playbackSourceId, trackIdentity, lyricsRevisionId,
                cancellationGenerationId, vocalSequenceProvenanceId, playbackSequenceProvenanceId)
        };

        var match = new ArrangementSubsequenceMatcher.Result(
            ArrangementSubsequenceMatcher.MatchStatus.Matched,
            "test_matched_occurrence", 0.96, 0.18, 0, 30, 37,
            Enumerable.Range(0, 8)
                .Select(index => new ArrangementSubsequenceMatcher.PathPoint(index, index))
                .ToArray());

        var alignment = new SingingAlignmentBenchmarkContract.CandidateResult(
            SingingAlignmentBenchmarkContract.CurrentSchemaVersion,
            "fixture-singing-aligner",
            vocalRecordingId,
            vocalSha,
            60,
            Abstained: false,
            CandidateOnly: true,
            PublishedToScheduler: false,
            new[]
            {
                new SingingAlignmentBenchmarkContract.WordOnset("gloria", 40.5, 0.98, 0.93),
                new SingingAlignmentBenchmarkContract.WordOnset("a", 42.5, 0.97, 0.91),
                new SingingAlignmentBenchmarkContract.WordOnset("deus", 44.5, 0.99, 0.95)
            });

        var result = VocalInstrumentalCandidateMappingPipeline.Create(
            session, 3, session.PlaybackId, trackIdentity, lyricsRevisionId,
            cancellationGenerationId, vocalSource, playbackSource,
            vocalProfile, playbackProfile, vocalFrames, playbackFrames,
            map, match, alignment);

        Check(result.Success && result.Status == "NeedsReview" &&
              result.ReasonCode == "vocal_instrumental_word_onsets_candidate_shadow_only" &&
              result.CandidateOnly && !result.PublishedToScheduler && !result.CanProject &&
              result.VocalRecordingId == vocalRecordingId &&
              result.PlaybackRecordingId == playbackRecordingId &&
              result.SectionId == "verse" && result.OccurrenceId == "verse-01" &&
              result.Words.Count == 3 &&
              Math.Abs(result.Words[0].PlaybackStartSeconds - 30.5) < 0.001 &&
              Math.Abs(result.Words[1].PlaybackStartSeconds - 32.5) < 0.001,
            "14H.3 liga gate, mapa, ocorrência e mapper em saída candidate/shadow sem scheduler");

        Check(!VocalInstrumentalCandidateMappingPipeline.Create(
                session with { Binding = session.Binding! with { TrackIdentity = "other-track" } },
                3, session.PlaybackId, trackIdentity, lyricsRevisionId,
                cancellationGenerationId, vocalSource, playbackSource,
                vocalProfile, playbackProfile, vocalFrames, playbackFrames,
                map, match, alignment).Success,
            "14H.3 rejeita identidade de faixa divergente da sessão");

        Check(!VocalInstrumentalCandidateMappingPipeline.Create(
                session, 3, session.PlaybackId, trackIdentity, lyricsRevisionId,
                cancellationGenerationId, vocalSource,
                playbackSource with { SourceId = "wrong-playback-source" },
                vocalProfile, playbackProfile, vocalFrames, playbackFrames,
                map, match, alignment).Success,
            "14H.3 rejeita descriptor playback cuja proveniência não corresponde ao mapa");

        var mismatchedProfile = ChromaExtractionProvenance.Create(
            options with { HopSize = options.HopSize / 2 });
        Check(VocalInstrumentalCandidateMappingPipeline.Create(
                session, 3, session.PlaybackId, trackIdentity, lyricsRevisionId,
                cancellationGenerationId, vocalSource, playbackSource,
                vocalProfile, mismatchedProfile, vocalFrames, playbackFrames,
                map, match, alignment).ReasonCode == "chroma_extraction_profile_mismatch",
            "14H.3 rejeita sequências geradas por configurações cromáticas incompatíveis");

        Check(!VocalInstrumentalCandidateMappingPipeline.Create(
                session with { Revision = 2 }, 3, session.PlaybackId,
                trackIdentity, lyricsRevisionId, cancellationGenerationId,
                vocalSource, playbackSource, vocalProfile, playbackProfile,
                vocalFrames, playbackFrames, map, match, alignment).Success,
            "14H.3 rejeita sessão com revisão obsoleta");

        var ambiguousMatch = match with
        {
            Status = ArrangementSubsequenceMatcher.MatchStatus.Ambiguous
        };
        Check(!VocalInstrumentalCandidateMappingPipeline.Create(
                session, 3, session.PlaybackId, trackIdentity, lyricsRevisionId,
                cancellationGenerationId, vocalSource, playbackSource,
                vocalProfile, playbackProfile, vocalFrames, playbackFrames,
                map, ambiguousMatch, alignment).Success,
            "14H.3 abstém diante de match musical ambíguo");

        var abstainedAlignment = alignment with
        {
            Abstained = true,
            Words = Array.Empty<SingingAlignmentBenchmarkContract.WordOnset>()
        };
        Check(!VocalInstrumentalCandidateMappingPipeline.Create(
                session, 3, session.PlaybackId, trackIdentity, lyricsRevisionId,
                cancellationGenerationId, vocalSource, playbackSource,
                vocalProfile, playbackProfile, vocalFrames, playbackFrames,
                map, match, abstainedAlignment).Success,
            "14H.3 abstém quando o alinhador vocal se absteve");

        var cancelledSession = session with
        {
            CurrentState = AiSyncIncrementalSessionContract.State.Cancelled
        };
        Check(!VocalInstrumentalCandidateMappingPipeline.Create(
                cancelledSession, 3, session.PlaybackId, trackIdentity, lyricsRevisionId,
                cancellationGenerationId, vocalSource, playbackSource,
                vocalProfile, playbackProfile, vocalFrames, playbackFrames,
                map, match, alignment).Success,
            "14H.3 bloqueia resultado para sessão cancelada");

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var cancellationObserved = false;
        try
        {
            VocalInstrumentalCandidateMappingPipeline.Create(
                session, 3, session.PlaybackId, trackIdentity, lyricsRevisionId,
                cancellationGenerationId, vocalSource, playbackSource,
                vocalProfile, playbackProfile, vocalFrames, playbackFrames,
                map, match, alignment, cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            cancellationObserved = true;
        }
        Check(cancellationObserved,
            "14H.3 respeita CancellationToken runtime e não serializa o token na sessão");
    }

    private static ArrangementSubsequenceMatcher.ChromaFrame[] BuildFrames(double start)
    {
        return Enumerable.Range(0, 8)
            .Select(index => new ArrangementSubsequenceMatcher.ChromaFrame(
                start + index,
                Enumerable.Range(0, ArrangementSubsequenceMatcher.PitchClassCount)
                    .Select(pitch => pitch == index % ArrangementSubsequenceMatcher.PitchClassCount ? 1d : 0.01d)
                    .ToArray()))
            .ToArray();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
