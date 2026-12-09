using Lyravoxen.Models;
using Lyravoxen.Services;

public static class VocalPlaybackWordOnsetMapperTests
{
    public static void Run()
    {
        var vocalHash = new string('a', 64);
        var playbackHash = new string('b', 64);
        var vocalIdentity = new VocalToInstrumentalRecordingIdentity(
            "vocal-reference", VocalToInstrumentalRecordingRole.VocalReference,
            vocalHash, 10, "authorized-vocal-source", "manifest-v1");
        var playbackIdentity = new VocalToInstrumentalRecordingIdentity(
            "instrumental-playback", VocalToInstrumentalRecordingRole.InstrumentalPlayback,
            playbackHash, 6, "authorized-playback-source", "manifest-v1");
        MusicalAnchor VocalAnchor(string id, double time) =>
            new(id, time, "verse", "verse-1", "lead", "bar-downbeat");
        MusicalAnchor PlaybackAnchor(string id, double time) =>
            new(id, time, "verse", "verse-1", "lead", "bar-downbeat");
        var map = new VocalToInstrumentalMapBundle(
            1, vocalIdentity, playbackIdentity,
            new[]
            {
                new AnchorCorrespondence(VocalAnchor("v0", 0), PlaybackAnchor("p0", 0), "manual-reviewed", "evidence-1"),
                new AnchorCorrespondence(VocalAnchor("v1", 8), PlaybackAnchor("p1", 4), "manual-reviewed", "evidence-1")
            },
            new[]
            {
                new VocalToInstrumentalMapSegment(0, 9, 0, 4.5, "verse", "verse-1", "lead", true, null)
            },
            "evidence-1");

        var vocalFrames = Enumerable.Range(0, 5)
            .Select(index => new ArrangementSubsequenceMatcher.ChromaFrame(index * 2d, new double[12]))
            .ToArray();
        var playbackFrames = Enumerable.Range(0, 5)
            .Select(index => new ArrangementSubsequenceMatcher.ChromaFrame(index * 1d, new double[12]))
            .ToArray();
        var vocalSequence = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
            vocalIdentity.RecordingId, vocalHash, vocalFrames);
        var playbackSequence = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
            playbackIdentity.RecordingId, playbackHash, playbackFrames);
        var path = Enumerable.Range(0, 5)
            .Select(index => new ArrangementSubsequenceMatcher.PathPoint(index, index))
            .ToArray();
        var match = new ArrangementSubsequenceMatcher.Result(
            ArrangementSubsequenceMatcher.MatchStatus.Matched, "fixture-match",
            0.99, 0.2, 0, 0, 4, path);
        var alignment = new SingingAlignmentBenchmarkContract.CandidateResult(
            1, "music-ctc-fixture", vocalIdentity.RecordingId, vocalHash, 10,
            false, true, false,
            new[]
            {
                new SingingAlignmentBenchmarkContract.WordOnset("gloria", 2, 0.9, 0.85),
                new SingingAlignmentBenchmarkContract.WordOnset("senhor", 6, 0.88, 0.81)
            });

        Check(VocalToInstrumentalMapValidator.Validate(map).IsValid,
            "14D aceita mapa occurrence-aware com âncoras revisadas");
        var result = VocalPlaybackWordOnsetMapper.Map(
            alignment, match, map, vocalSequence, playbackSequence);
        Check(result.Success && result.CandidateOnly && !result.PublishedToScheduler,
            "14D produz somente candidatos e não publica cues");
        Check(result.Words.Count == 2 &&
              Math.Abs(result.Words[0].PlaybackStartSeconds - 1) < 1e-9 &&
              Math.Abs(result.Words[1].PlaybackStartSeconds - 3) < 1e-9,
            "14D interpola onsets no relógio instrumental em vez de copiar timestamps vocais");
        Check(result.Words[0].LexicalConfidence == 0.9 &&
              result.Words[0].AcousticConfidence == 0.85,
            "14D preserva confiança lexical e acústica em campos separados");

        var wrongProvenance = VocalPlaybackWordOnsetMapper.Map(
            alignment, match, map, vocalSequence with { AudioSha256 = playbackHash }, playbackSequence);
        Check(!wrongProvenance.Success && wrongProvenance.ReasonCode == "vocal_recording_provenance_mismatch",
            "14D rejeita identidade/hash da referência vocal incompatíveis");
        var outsidePath = alignment with
        {
            Words = new[] { new SingingAlignmentBenchmarkContract.WordOnset("aleluia", 9) }
        };
        var outsideResult = VocalPlaybackWordOnsetMapper.Map(
            outsidePath, match, map, vocalSequence, playbackSequence);
        Check(!outsideResult.Success && outsideResult.ReasonCode == "word_onset_outside_matched_vocal_path",
            "14D abstém quando onset vocal está fora do trecho musical correspondente");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
