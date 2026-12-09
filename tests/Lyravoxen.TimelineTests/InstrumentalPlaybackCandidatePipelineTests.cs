using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class InstrumentalPlaybackCandidatePipelineTests
{
    public static void Run()
    {
        RunInstrumentalFilePipeline();
        RunIndependentEvidenceGate();
        RunMatcherToEvidenceGate();
        RunFailClosedEvidenceCases();
    }

    private static void RunInstrumentalFilePipeline()
    {
        var path = Path.Combine(Path.GetTempPath(),
            "lyravoxen-14g3efg-" + Guid.NewGuid().ToString("N") + ".wav");
        const int rate = 22050;
        const int seconds = 8;
        var frames = rate * seconds;
        var bytes = frames * sizeof(short);

        using (var stream = File.Create(path))
        using (var writer = new BinaryWriter(stream))
        {
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + bytes);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(rate);
            writer.Write(rate * sizeof(short));
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(bytes);
            for (var index = 0; index < frames; index++)
            {
                var time = index / (double)rate;
                var sample = 0.3 * Math.Sin(2 * Math.PI * 220 * time) +
                             0.2 * Math.Sin(2 * Math.PI * 277.18 * time);
                writer.Write((short)Math.Clamp((int)(sample * short.MaxValue),
                    short.MinValue, short.MaxValue));
            }
        }

        try
        {
            var options = new TemporalChromaFeatureExtractor.Options(
                SampleRate: 11025, FftSize: 2048, HopSize: 512, MaximumFrames: 512);
            var result = InstrumentalPlaybackCandidatePipeline.Create(path, true, options);
            Check(result.Success && result.Status == "candidate_needs_review" &&
                  result.Identity is not null && result.Source is not null && result.Source.Kind == RecordingAudioSourceKind.InstrumentalStemFile && result.Source.SourceId == result.Identity.Provenance && result.Sequence is not null &&
                  result.Sequence.RecordingId == result.Identity.RecordingId &&
                  result.Sequence.AudioSha256 == result.Identity.AudioSha256,
                "14G.3E pipeline valida origem, identidade, hash e sequência cromática (WAV sintético)");
            Check(!InstrumentalPlaybackCandidatePipeline.Create(path, false, options).Success,
                "14G.3E bloqueia ausência de confirmação explícita");

            var sourceValidation = RecordingSourceProvenance.Validate(result.Source, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
            Check(sourceValidation.IsValid && sourceValidation.CanBeInstrumentalPlayback,
                "14G.10 propaga descriptor instrumental válido sem reconstruir proveniência");

            var source = InstrumentalSource();
            var missingMap = VocalInstrumentalEvidenceGate.Evaluate(
                null, source, null, result.Sequence, null);
            Check(!missingMap.IsCandidate && !missingMap.CanProject &&
                  missingMap.ReasonCode == "map_map_missing",
                "14G.3G abstém sem mapa validado e nunca projeta");

            var mix = VocalInstrumentalEvidenceGate.Evaluate(
                null, source with { Kind = RecordingAudioSourceKind.SystemPlaybackMix },
                null, result.Sequence, null);
            Check(!mix.IsCandidate && mix.ReasonCode.Contains("system_playback_mix"),
                "14G.3G rejeita loopback/mix");

            var unknown = VocalInstrumentalEvidenceGate.Evaluate(
                null, source with { Kind = RecordingAudioSourceKind.Unknown },
                null, result.Sequence, null);
            Check(!unknown.IsCandidate && unknown.ReasonCode.Contains("recording_source_unknown"),
                "14G.3G rejeita origem desconhecida");

            var changed = File.ReadAllBytes(path);
            changed[^1] ^= 1;
            File.WriteAllBytes(path, changed);
            var stale = PlaybackChromaFrameSequenceFactory.Create(path, result.Identity, options);
            Check(!stale.Success && stale.ReasonCode == "playback_audio_hash_mismatch",
                "14G.3F rejeita arquivo alterado após emissão da identidade");
        }
        finally
        {
            try { File.Delete(path); } catch { }
        }
    }

    // 14G.4: positive, end-to-end candidate association using two independently identified
    // recordings, an explicit instrumental source, a pre-existing map and a supplied path.
    private static void RunIndependentEvidenceGate()
    {
        var vocal = VocalRecording();
        var playback = PlaybackRecording();
        var vocalFrames = CreateFrames(Enumerable.Range(0, 8).Select(i => 40d + i).ToArray(),
            new[] { 1, 4, 7, 2, 9, 5, 11, 3 });
        var playbackFrames = CreateFrames(Enumerable.Range(0, 8).Select(i => 30d + i).ToArray(),
            new[] { 1, 4, 7, 2, 9, 5, 11, 3 });
        var vocalSequence = Sequence(vocal, vocalFrames);
        var playbackSequence = Sequence(playback, playbackFrames);
        var map = CreateMap(vocal, playback, new[]
        {
            new VocalToInstrumentalMapSegment(39, 49, 29, 39,
                "chorus", "chorus-01", "lead", true, null)
        });
        var match = new ArrangementSubsequenceMatcher.Result(
            ArrangementSubsequenceMatcher.MatchStatus.Matched,
            "synthetic_prevalidated_path", 0.95, 0.2, 0, 30, 37,
            Enumerable.Range(0, 8)
                .Select(index => new ArrangementSubsequenceMatcher.PathPoint(index, index))
                .ToArray());

        var result = VocalInstrumentalEvidenceGate.Evaluate(
            map, InstrumentalSource(), vocalSequence, playbackSequence, match, VocalSource());
        Check(VocalToInstrumentalMapValidator.Validate(map).IsValid &&
              result.IsCandidate && result.Status == "NeedsReview" &&
              result.ReasonCode == "independent_vocal_instrumental_evidence_candidate" &&
              result.Association?.IsAssociated == true &&
              result.Association.OccurrenceId == "chorus-01",
            "14G.4 associa duas gravações independentes por mapa/âncoras fornecidos e mantém NeedsReview");
        Check(!result.CanProject &&
              !result.Association!.GetType().GetProperties().Any(property =>
                  property.Name.Contains("Time", StringComparison.OrdinalIgnoreCase)),
            "14G.4 não autoriza projeção nem expõe timestamps transferidos");
    }

    // 14G.5: feed a real matcher result (not a hand-authored path) into the same evidence gate.
    private static void RunMatcherToEvidenceGate()
    {
        var vocal = VocalRecording();
        var playback = PlaybackRecording();
        var referencePitches = new[] { 1, 4, 7, 2, 9, 5, 11, 3 };
        var playbackPitches = new[] { 3, 8, 2, 5, 1, 4, 7, 2, 9, 5, 11, 3, 6, 0, 8, 10, 1, 7, 4 };
        var vocalFrames = CreateFrames(
            Enumerable.Range(0, referencePitches.Length).Select(i => 40d + i).ToArray(),
            referencePitches);
        var playbackFrames = CreateFrames(
            Enumerable.Range(0, playbackPitches.Length).Select(i => 26d + i).ToArray(),
            playbackPitches);
        var matcherResult = ArrangementSubsequenceMatcher.Match(
            vocalFrames, playbackFrames,
            new ArrangementSubsequenceMatcher.Options(
                MinimumScore: 0.98, MinimumMargin: 0.05, MinimumPathFrames: 8));
        Check(matcherResult.Status == ArrangementSubsequenceMatcher.MatchStatus.Matched &&
              matcherResult.Path.Count >= referencePitches.Length &&
              matcherResult.Path[0].ReferenceIndex == 0 &&
              matcherResult.Path[^1].ReferenceIndex == referencePitches.Length - 1 &&
              matcherResult.PlaybackStartSeconds == playbackFrames[4].TimeSeconds,
            "14G.5 matcher localiza a sequência de referência após intro diferente no playback");

        var map = CreateMap(vocal, playback, new[]
        {
            new VocalToInstrumentalMapSegment(39, 50, 29, 40,
                "chorus", "chorus-01", "lead", true, null)
        });
        var gate = VocalInstrumentalEvidenceGate.Evaluate(
            map, InstrumentalSource(), Sequence(vocal, vocalFrames),
            Sequence(playback, playbackFrames), matcherResult, VocalSource());
        Check(gate.IsCandidate && gate.Association?.IsAssociated == true &&
              gate.Association.ReferenceFrameIndices.Count >= referencePitches.Length &&
              gate.Association.PlaybackFrameIndices[0] == 4 &&
              gate.Association.OccurrenceId == "chorus-01" &&
              !gate.CanProject,
            "14G.5 path produzido pelo matcher atravessa o gate sem copiar timestamps nem liberar projeção");
    }

    // 14G.6: integrated negative cases must abstain on gaps, occurrence changes,
    // ambiguous matcher output and non-independent identities/hashes.
    private static void RunFailClosedEvidenceCases()
    {
        var vocal = VocalRecording();
        var playback = PlaybackRecording();
        var vocalTimes = Enumerable.Range(0, 8).Select(i => 40d + i).ToArray();
        var playbackTimes = Enumerable.Range(0, 8).Select(i => 30d + i).ToArray();
        var pitches = new[] { 1, 4, 7, 2, 9, 5, 11, 3 };
        var vocalSequence = Sequence(vocal, CreateFrames(vocalTimes, pitches));
        var playbackSequence = Sequence(playback, CreateFrames(playbackTimes, pitches));
        var path = Enumerable.Range(0, 8)
            .Select(index => new ArrangementSubsequenceMatcher.PathPoint(index, index)).ToArray();
        var matched = new ArrangementSubsequenceMatcher.Result(
            ArrangementSubsequenceMatcher.MatchStatus.Matched,
            "synthetic_prevalidated_path", 0.95, 0.2, 0, 30, 37, path);

        var sameId = VocalInstrumentalEvidenceGate.Evaluate(
            CreateMap(vocal, playback, new[] { MappedSegment(39, 49, 29, 39, "chorus-01") }),
            InstrumentalSource(), vocalSequence,
            playbackSequence with { RecordingId = vocal.RecordingId }, matched, VocalSource());
        Check(!sameId.IsCandidate && sameId.ReasonCode == "recording_ids_not_independent",
            "14G.6 abstém quando as duas sequências compartilham RecordingId");

        var sameHash = VocalInstrumentalEvidenceGate.Evaluate(
            CreateMap(vocal, playback, new[] { MappedSegment(39, 49, 29, 39, "chorus-01") }),
            InstrumentalSource(), vocalSequence,
            playbackSequence with { AudioSha256 = vocal.AudioSha256 }, matched, VocalSource());
        Check(!sameHash.IsCandidate && sameHash.ReasonCode == "recording_hashes_not_independent",
            "14G.6 abstém quando as duas sequências compartilham SHA-256");

        var mismatchedProvenance = VocalInstrumentalEvidenceGate.Evaluate(
            CreateMap(vocal, playback, new[] { MappedSegment(39, 49, 29, 39, "chorus-01") }),
            InstrumentalSource() with { SourceId = "different-instrumental-source" },
            vocalSequence, playbackSequence, matched, VocalSource());
        Check(!mismatchedProvenance.IsCandidate &&
              mismatchedProvenance.ReasonCode == "playback_source_provenance_mismatch" &&
              !mismatchedProvenance.CanProject,
            "14G.7 abstém quando o SourceId não corresponde à proveniência do playback no mapa");

        var ambiguous = VocalInstrumentalEvidenceGate.Evaluate(
            CreateMap(vocal, playback, new[] { MappedSegment(39, 49, 29, 39, "chorus-01") }),
            InstrumentalSource(), vocalSequence, playbackSequence,
            matched with
            {
                Status = ArrangementSubsequenceMatcher.MatchStatus.Ambiguous,
                ReasonCode = "competing_subsequence_margin_low",
                Path = Array.Empty<ArrangementSubsequenceMatcher.PathPoint>()
            }, VocalSource());
        Check(!ambiguous.IsCandidate && ambiguous.ReasonCode == "occurrence_match_not_confident",
            "14G.6 abstém diante de match ambíguo");

        var gapMap = CreateMap(vocal, playback, new[]
        {
            MappedSegment(39, 43, 29, 33, "chorus-01"),
            new VocalToInstrumentalMapSegment(43, 45, 33, 35,
                "chorus", "chorus-01", "lead", false, "unmatched musical fill"),
            MappedSegment(45, 49, 35, 39, "chorus-01")
        });
        var gap = VocalInstrumentalEvidenceGate.Evaluate(
            gapMap, InstrumentalSource(), vocalSequence, playbackSequence, matched, VocalSource());
        Check(!gap.IsCandidate &&
              gap.ReasonCode == "occurrence_path_crosses_gap_or_unmapped_segment" &&
              !gap.CanProject,
            "14G.6 abstém quando o path atravessa um segmento não mapeado");

        var occurrenceMap = CreateMap(vocal, playback, new[]
        {
            MappedSegment(39, 42, 29, 32, "chorus-01"),
            MappedSegment(43, 49, 33, 39, "chorus-02")
        }, new[]
        {
            AnchorPair("v1", 40, "p1", 30, "chorus-01"),
            AnchorPair("v2", 44, "p2", 34, "chorus-02")
        });
        var occurrenceVocal = Sequence(vocal, CreateFrames(
            new[] { 40d, 41d, 43d, 44d, 45d, 46d, 47d, 48d }, pitches));
        var occurrencePlayback = Sequence(playback, CreateFrames(
            new[] { 30d, 31d, 33d, 34d, 35d, 36d, 37d, 38d }, pitches));
        var crossing = VocalInstrumentalEvidenceGate.Evaluate(
            occurrenceMap, InstrumentalSource(), occurrenceVocal, occurrencePlayback, matched, VocalSource());
        Check(!crossing.IsCandidate &&
              crossing.ReasonCode == "occurrence_path_crosses_musical_occurrence",
            "14G.6 rejeita path que atravessa duas ocorrências musicais");

        var loopback = VocalInstrumentalEvidenceGate.Evaluate(
            CreateMap(vocal, playback, new[] { MappedSegment(39, 49, 29, 39, "chorus-01") }),
            InstrumentalSource() with { Kind = RecordingAudioSourceKind.SystemPlaybackMix },
            vocalSequence, playbackSequence, matched, VocalSource());
        Check(!loopback.IsCandidate && loopback.ReasonCode.Contains("system_playback_mix"),
            "14G.6 mantém loopback mix fora da evidência instrumental independente");
    }

    private static RecordingAudioSourceDescriptor InstrumentalSource() =>
        new(RecordingAudioSourceKind.InstrumentalStemFile,
            "synthetic-instrumental-source", "synthetic fixture only; independent instrumental stem", true);

    private static VocalToInstrumentalRecordingIdentity VocalRecording() =>
        new("synthetic-vocal-recording", VocalToInstrumentalRecordingRole.VocalReference,
            new string('a', 64), 180, "synthetic vocal reference", "synthetic-vocal-source");

    private static RecordingAudioSourceDescriptor VocalSource() =>
        new(RecordingAudioSourceKind.VocalReferenceStemFile,
            "synthetic-vocal-source", "synthetic fixture only; independent vocal reference stem", false);

    private static VocalToInstrumentalRecordingIdentity PlaybackRecording() =>
        new("synthetic-instrumental-recording", VocalToInstrumentalRecordingRole.InstrumentalPlayback,
            new string('b', 64), 172, "synthetic instrumental playback", "synthetic-instrumental-source");

    private static VocalToInstrumentalOccurrenceAssociator.FrameSequence Sequence(
        VocalToInstrumentalRecordingIdentity identity,
        IReadOnlyList<ArrangementSubsequenceMatcher.ChromaFrame> frames) =>
        new(identity.RecordingId, identity.AudioSha256, frames);

    private static ArrangementSubsequenceMatcher.ChromaFrame[] CreateFrames(
        IReadOnlyList<double> times,
        IReadOnlyList<int> pitchClasses) =>
        times.Select((time, index) =>
        {
            var values = new double[ArrangementSubsequenceMatcher.PitchClassCount];
            values[((pitchClasses[index] % 12) + 12) % 12] = 1d;
            return new ArrangementSubsequenceMatcher.ChromaFrame(time, values);
        }).ToArray();

    private static VocalToInstrumentalMapBundle CreateMap(
        VocalToInstrumentalRecordingIdentity vocal,
        VocalToInstrumentalRecordingIdentity playback,
        IReadOnlyList<VocalToInstrumentalMapSegment> segments,
        IReadOnlyList<AnchorCorrespondence>? anchors = null) =>
        new(1, vocal, playback,
            anchors ?? new[]
            {
                AnchorPair("v-anchor-1", 40, "p-anchor-1", 30, "chorus-01"),
                AnchorPair("v-anchor-2", 47, "p-anchor-2", 37, "chorus-01")
            },
            segments, "synthetic-evidence-set");

    private static VocalToInstrumentalMapSegment MappedSegment(
        double vocalStart, double vocalEnd, double playbackStart, double playbackEnd, string occurrence) =>
        new(vocalStart, vocalEnd, playbackStart, playbackEnd,
            "chorus", occurrence, "lead", true, null);

    private static AnchorCorrespondence AnchorPair(
        string vocalId, double vocalTime, string playbackId, double playbackTime, string occurrence) =>
        new(
            new MusicalAnchor(vocalId, vocalTime, "chorus", occurrence, "lead", "bar-downbeat"),
            new MusicalAnchor(playbackId, playbackTime, "chorus", occurrence, "lead", "bar-downbeat"),
            "manual-audited-anchor", "synthetic-evidence-set");

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        Console.WriteLine("PASS: " + message);
    }
}
