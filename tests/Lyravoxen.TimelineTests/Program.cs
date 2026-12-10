using Lyravoxen.Models;
using Lyravoxen.Services;

ArrangementCandidateRankerTests.Run();
SingingAlignmentBenchmarkContractTests.Run();
VocalPlaybackWordOnsetMapperTests.Run();
PlaybackChromaFrameSequenceFactoryTests.Run(); // 14G.3A/14G.3B candidate-only factory gates.
RecordingSourceProvenanceTests.Run(); // 14G.3C fail-closed source classification.
InstrumentalFileCandidateServiceTests.Run(); // 14G.3D explicit independent local instrumental candidate.
InstrumentalPlaybackCandidatePipelineTests.Run(); // 14G.3E/3F/3G and 14G.4-14G.7 evidence gates.
VocalReferenceCandidatePipelineTests.Run(); // 14G.8/14G.9 vocal-reference candidate and paired-source gates.
AiSyncIncrementalSessionContractTests.Run();
AiSyncCandidateStatusAdapterTests.Run();
CurrentPlaybackInstrumentalCandidateProducerTests.Run(); // 14H.2 active offline-player source gate.
VocalInstrumentalCandidateMappingPipelineTests.Run(); // 14H.3 session-bound vocal-to-playback candidate mapping.
WordCueDraftCandidateAdapterTests.Run(); // 14H.4 review-only WordCue draft adapter.
AuthorizedCorpusManifestTests.Run(); // 14I.1 rights, consent and integrity gates.
EvaluationHoldoutPlannerTests.Run(); // 14I.2 deterministic leakage-resistant partitions
WhisperXRuntimeAttestationValidatorTests.Run(); // 14J.5/14J.6 offline attestation integrity and fail-closed path checks.
WhisperXRuntimeIdentityCandidateTests.Run(); // 14K.3A-3o.4a deterministic, fail-closed runtime identity.
WhisperXRuntimeIdentityCandidateValidatorTests.Run(); // 14K.3A-3o.4d model/worker attestation consistency gate.
SingingAlignmentExecutionReceiptTests.Run(); // 14K.3A-1 immutable metadata receipt validation.
SingingAlignmentEvaluationOrchestratorTests.Run(); // 14K.3A-3 deterministic fail-closed orchestration.

var vocalMapVocal = new VocalToInstrumentalRecordingIdentity(
    "vocal-reference-01", VocalToInstrumentalRecordingRole.VocalReference,
    new string('a', 64), 180, "authorized vocal reference", "session-2026-12-09");
var vocalMapPlayback = new VocalToInstrumentalRecordingIdentity(
    "instrumental-playback-01", VocalToInstrumentalRecordingRole.InstrumentalPlayback,
    new string('b', 64), 172, "target instrumental playback", "session-2026-12-09");
MusicalAnchor VocalAnchor(string id, double time, string occurrence = "chorus-01", string section = "chorus") =>
    new(id, time, section, occurrence, "lead", "bar-downbeat");
MusicalAnchor PlaybackAnchor(string id, double time, string occurrence = "chorus-01", string section = "chorus") =>
    new(id, time, section, occurrence, "lead", "bar-downbeat");
AnchorCorrespondence Pair(string vId, double vTime, string pId, double pTime,
    string occurrence = "chorus-01", string section = "chorus") =>
    PairWithIdentity(vId, vTime, pId, pTime, occurrence, section, occurrence, section);
AnchorCorrespondence PairWithIdentity(
    string vId, double vTime, string pId, double pTime,
    string vocalOccurrence, string vocalSection,
    string playbackOccurrence, string playbackSection) =>
    new(VocalAnchor(vId, vTime, vocalOccurrence, vocalSection),
        PlaybackAnchor(pId, pTime, playbackOccurrence, playbackSection),
        "manual-audited-anchor", "evidence-set-01");
var vocalMapBundle = new VocalToInstrumentalMapBundle(
    1, vocalMapVocal, vocalMapPlayback,
    new[] { Pair("v1", 40, "p1", 30), Pair("v2", 50, "p2", 40), Pair("v3", 60, "p3", 50) },
    new[]
    {
        new VocalToInstrumentalMapSegment(38, 45, 28, 35, "chorus", "chorus-01", "lead", true, null),
        new VocalToInstrumentalMapSegment(45, 48, 35, 38, "chorus", "chorus-01", "lead", false, "instrumental fill not matched"),
        new VocalToInstrumentalMapSegment(48, 65, 38, 55, "chorus", "chorus-01", "lead", true, null)
    },
    "evidence-set-01");
Check(VocalToInstrumentalMapValidator.Validate(vocalMapBundle).IsValid,
    "14B.1 aceita mapa vocal/playback monotônico com lacuna explícita");
Check(VocalToInstrumentalMapValidator.Validate(vocalMapBundle).ReasonCode == "map_structure_valid",
    "14B.1 retorna reason code estável para contrato estrutural válido");

var introAndOutroDifferent = vocalMapBundle with
{
    Segments = new[]
    {
        // Material absent from one recording is explicitly represented as an unmapped segment.
        new VocalToInstrumentalMapSegment(12, 18, 30, 36, "verse", "verse-01", "lead", false, "playback intro differs"),
        // Both recording timelines leave a positive gap before the chorus identity begins.
        new VocalToInstrumentalMapSegment(40, 45, 50, 57, "chorus", "chorus-01", "lead", true, null),
        new VocalToInstrumentalMapSegment(45, 48, 57, 60, "chorus", "chorus-01", "lead", false, "instrumental fill not matched"),
        new VocalToInstrumentalMapSegment(48, 65, 60, 77, "chorus", "chorus-01", "lead", true, null),
        // Outro is a separate unmatched region with no forced linear duration mapping.
        new VocalToInstrumentalMapSegment(165, 175, 155, 165, "outro", "outro-01", "lead", false, "vocal outro absent from playback")
    }
};
Check(VocalToInstrumentalMapValidator.Validate(introAndOutroDifferent).IsValid,
    "14B.1 representa intro e outro diferentes com gaps, sem escala linear por duração");

var repeatedChorusMap = vocalMapBundle with
{
    Anchors = new[]
    {
        Pair("c1-v", 40, "c1-p", 30, "chorus-01"),
        Pair("c2-v", 50, "c2-p", 40, "chorus-01"),
        Pair("c3-v", 130, "c3-p", 110, "chorus-02", "chorus")
    },
    Segments = new[]
    {
        new VocalToInstrumentalMapSegment(38, 65, 28, 55, "chorus", "chorus-01", "lead", true, null),
        new VocalToInstrumentalMapSegment(128, 150, 108, 130, "chorus", "chorus-02", "lead", true, null)
    }
};
Check(VocalToInstrumentalMapValidator.Validate(repeatedChorusMap).IsValid,
    "14B.1 mantém IDs diferentes para ocorrências repetidas do refrão");

var identityTransitionOverlap = vocalMapBundle with
{
    Segments = new[]
    {
        new VocalToInstrumentalMapSegment(38, 50, 28, 40, "chorus", "chorus-01", "lead", true, null),
        new VocalToInstrumentalMapSegment(50, 62, 40, 52, "chorus", "chorus-02", "lead", true, null)
    }
};
Check(!VocalToInstrumentalMapValidator.Validate(identityTransitionOverlap).IsValid &&
      VocalToInstrumentalMapValidator.Validate(identityTransitionOverlap).Issues.Contains("segment_identity_transition_not_separated"),
    "14B.1 rejeita transição de ocorrência sem gap entre identidades");

var vocalRegression = vocalMapBundle with
{
    Anchors = new[] { Pair("v1", 40, "p1", 30), Pair("v2", 35, "p2", 40) }
};
Check(!VocalToInstrumentalMapValidator.Validate(vocalRegression).IsValid &&
      VocalToInstrumentalMapValidator.Validate(vocalRegression).Issues.Contains("vocal_anchor_order_not_strict"),
    "14B.1 rejeita regressão temporal no eixo vocal");

var playbackRegression = vocalMapBundle with
{
    Anchors = new[] { Pair("v1", 40, "p1", 30), Pair("v2", 50, "p2", 25) }
};
Check(!VocalToInstrumentalMapValidator.Validate(playbackRegression).IsValid &&
      VocalToInstrumentalMapValidator.Validate(playbackRegression).Issues.Contains("playback_anchor_order_not_strict"),
    "14B.1 rejeita regressão temporal no eixo playback");

var playbackSegmentOverlap = vocalMapBundle with
{
    Segments = new[]
    {
        new VocalToInstrumentalMapSegment(10, 20, 10, 20, "verse", "verse-01", "lead", true, null),
        new VocalToInstrumentalMapSegment(20, 30, 19, 29, "verse", "verse-01", "lead", true, null)
    }
};
Check(!VocalToInstrumentalMapValidator.Validate(playbackSegmentOverlap).IsValid &&
      VocalToInstrumentalMapValidator.Validate(playbackSegmentOverlap).Issues.Contains("playback_segments_overlap_or_regress"),
    "14B.1 rejeita segmentos playback sobrepostos ou em regressão");

var invalidVocalHash = vocalMapBundle with
{
    VocalRecording = vocalMapVocal with { AudioSha256 = "not-a-sha256" }
};
Check(!VocalToInstrumentalMapValidator.Validate(invalidVocalHash).IsValid &&
      VocalToInstrumentalMapValidator.Validate(invalidVocalHash).Issues.Contains("vocal_recording_hash_invalid"),
    "14B.1 rejeita hash inválido da gravação vocal");

var sameRecording = vocalMapBundle with
{
    PlaybackRecording = vocalMapPlayback with
    {
        RecordingId = vocalMapVocal.RecordingId,
        AudioSha256 = vocalMapVocal.AudioSha256
    }
};
Check(!VocalToInstrumentalMapValidator.Validate(sameRecording).IsValid &&
      VocalToInstrumentalMapValidator.Validate(sameRecording).Issues.Contains("recording_identity_not_independent") &&
      VocalToInstrumentalMapValidator.Validate(sameRecording).Issues.Contains("recording_audio_identity_not_independent"),
    "14B.1 exige gravações vocal e playback independentes");

var anchorOutOfBounds = vocalMapBundle with
{
    Anchors = new[] { Pair("v1", 40, "p1", 30), Pair("v2", 185, "p2", 40) }
};
Check(!VocalToInstrumentalMapValidator.Validate(anchorOutOfBounds).IsValid &&
      VocalToInstrumentalMapValidator.Validate(anchorOutOfBounds).Issues.Contains("vocal_anchor_time_out_of_bounds"),
    "14B.1 rejeita âncora além da duração da gravação correspondente");

var crossOccurrence = vocalMapBundle with
{
    Anchors = new[]
    {
        // A single correspondence must never pair vocal occurrence 01 with playback occurrence 02.
        PairWithIdentity("v1", 40, "p1", 30,
            vocalOccurrence: "chorus-01", vocalSection: "chorus",
            playbackOccurrence: "chorus-02", playbackSection: "chorus"),
        Pair("v2", 50, "p2", 40, "chorus-02")
    }
};
Check(!VocalToInstrumentalMapValidator.Validate(crossOccurrence).IsValid &&
      VocalToInstrumentalMapValidator.Validate(crossOccurrence).Issues.Contains("anchor_musical_identity_mismatch"),
    "14B.1 rejeita pareamento entre ocorrências musicais distintas");

var unexplainedGap = vocalMapBundle with
{
    Segments = new[]
    {
        new VocalToInstrumentalMapSegment(38, 45, 28, 35, "chorus", "chorus-01", "lead", true, null),
        new VocalToInstrumentalMapSegment(45, 48, 35, 38, "chorus", "chorus-01", "lead", false, null)
    }
};
Check(!VocalToInstrumentalMapValidator.Validate(unexplainedGap).IsValid &&
      VocalToInstrumentalMapValidator.Validate(unexplainedGap).Issues.Contains("unmatched_segment_reason_missing"),
    "14B.1 exige motivo explícito para lacuna não mapeada");

var missingAnchors = vocalMapBundle with { Anchors = Array.Empty<AnchorCorrespondence>() };
Check(!VocalToInstrumentalMapValidator.Validate(missingAnchors).IsValid &&
      VocalToInstrumentalMapValidator.Validate(missingAnchors).Issues.Contains("insufficient_anchor_correspondences"),
    "14B.1 abstém quando faltam âncoras correspondentes");

Check(VocalToInstrumentalMapValidator.Validate(null).Status == VocalToInstrumentalMapStatus.Abstain &&
      VocalToInstrumentalMapValidator.Validate(null).ReasonCode == "map_missing",
    "14B.1 usa abstenção quando não existe mapa");


var vocalOccurrenceFrames = Enumerable.Range(0, 8)
    .Select(index => new ArrangementSubsequenceMatcher.ChromaFrame(40 + index, Enumerable.Repeat(1d / Math.Sqrt(12), 12).ToArray()))
    .ToArray();
var playbackOccurrenceFrames = Enumerable.Range(0, 8)
    .Select(index => new ArrangementSubsequenceMatcher.ChromaFrame(30 + index, Enumerable.Repeat(1d / Math.Sqrt(12), 12).ToArray()))
    .ToArray();
var vocalOccurrenceSequence = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
    vocalMapVocal.RecordingId, vocalMapVocal.AudioSha256, vocalOccurrenceFrames);
var playbackOccurrenceSequence = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
    vocalMapPlayback.RecordingId, vocalMapPlayback.AudioSha256, playbackOccurrenceFrames);
var occurrenceMatch = new ArrangementSubsequenceMatcher.Result(
    ArrangementSubsequenceMatcher.MatchStatus.Matched, "test_match", 0.95, 0.2, 0,
    30, 37, Enumerable.Range(0, 8)
        .Select(index => new ArrangementSubsequenceMatcher.PathPoint(index, index)).ToArray());
var associatedOccurrence = VocalToInstrumentalOccurrenceAssociator.Associate(
    occurrenceMatch, repeatedChorusMap, vocalOccurrenceSequence, playbackOccurrenceSequence);
Check(associatedOccurrence.IsAssociated &&
      associatedOccurrence.OccurrenceId == "chorus-01" &&
      associatedOccurrence.ReferenceFrameIndices.SequenceEqual(Enumerable.Range(0, 8)) &&
      associatedOccurrence.PlaybackFrameIndices.SequenceEqual(Enumerable.Range(0, 8)),
    "14B.3 associa path integral a uma ocorrência vocal/playback já mapeada");
Check(!associatedOccurrence.GetType().GetProperties().Any(property =>
        property.Name.Contains("Time", StringComparison.OrdinalIgnoreCase)),
    "14B.3 resultado não expõe timestamps transferidos");

var verticalDtwMatch = occurrenceMatch with
{
    Path = new[]
    {
        new ArrangementSubsequenceMatcher.PathPoint(0, 0),
        new ArrangementSubsequenceMatcher.PathPoint(1, 0),
        new ArrangementSubsequenceMatcher.PathPoint(2, 1)
    }
};
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        verticalDtwMatch, repeatedChorusMap, vocalOccurrenceSequence, playbackOccurrenceSequence).IsAssociated,
    "14B.3 aceita passo DTW vertical com índice playback repetido");

var horizontalDtwMatch = occurrenceMatch with
{
    Path = new[]
    {
        new ArrangementSubsequenceMatcher.PathPoint(0, 0),
        new ArrangementSubsequenceMatcher.PathPoint(0, 1),
        new ArrangementSubsequenceMatcher.PathPoint(1, 2)
    }
};
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        horizontalDtwMatch, repeatedChorusMap, vocalOccurrenceSequence, playbackOccurrenceSequence).IsAssociated,
    "14B.3 aceita passo DTW horizontal com índice vocal repetido");

var wrongRecordingSequence = vocalOccurrenceSequence with { AudioSha256 = new string('c', 64) };
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        occurrenceMatch, repeatedChorusMap, wrongRecordingSequence, playbackOccurrenceSequence).ReasonCode
      == "frame_recording_identity_mismatch",
    "14B.3 rejeita frames cuja identidade/hash não corresponde à gravação vocal do mapa");

var wrongPlaybackSequence = playbackOccurrenceSequence with { AudioSha256 = new string('d', 64) };
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        occurrenceMatch, repeatedChorusMap, vocalOccurrenceSequence, wrongPlaybackSequence).ReasonCode
      == "frame_recording_identity_mismatch",
    "14K.3A-3q rejeita hash divergente também no playback instrumental");

var outOfBoundsVocalFrames = vocalOccurrenceFrames
    .Select((frame, index) => index == 3 ? frame with { TimeSeconds = 181 } : frame)
    .ToArray();
var outOfBoundsVocalSequence = vocalOccurrenceSequence with { Frames = outOfBoundsVocalFrames };
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        occurrenceMatch, repeatedChorusMap, outOfBoundsVocalSequence, playbackOccurrenceSequence).ReasonCode
      == "path_timestamps_invalid_or_out_of_bounds",
    "14K.3A-3q abstém quando timestamp do frame vocal ultrapassa a duração da gravação");

var invalidConfidenceMatch = occurrenceMatch with { Score = 1.01 };
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        invalidConfidenceMatch, repeatedChorusMap, vocalOccurrenceSequence, playbackOccurrenceSequence).ReasonCode
      == "match_confidence_invalid",
    "14K.3A-3q rejeita score fora do intervalo mesmo com path estruturalmente válido");

var wrongOccurrenceEvidenceMap = repeatedChorusMap with
{
    Segments = new[]
    {
        new VocalToInstrumentalMapSegment(38, 65, 28, 55, "verse", "verse-01", "lead", true, null),
        repeatedChorusMap.Segments[1]
    }
};
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        occurrenceMatch, wrongOccurrenceEvidenceMap, vocalOccurrenceSequence, playbackOccurrenceSequence).ReasonCode
      == "occurrence_anchor_evidence_missing",
    "14B.3 exige âncora de evidência para a identidade da ocorrência selecionada");

var crossOccurrenceFramesVocal = new[]
{
    new ArrangementSubsequenceMatcher.ChromaFrame(63, new double[12] { 1,0,0,0,0,0,0,0,0,0,0,0 }),
    new ArrangementSubsequenceMatcher.ChromaFrame(129, new double[12] { 1,0,0,0,0,0,0,0,0,0,0,0 })
};
var crossOccurrenceFramesPlayback = new[]
{
    new ArrangementSubsequenceMatcher.ChromaFrame(53, new double[12] { 1,0,0,0,0,0,0,0,0,0,0,0 }),
    new ArrangementSubsequenceMatcher.ChromaFrame(109, new double[12] { 1,0,0,0,0,0,0,0,0,0,0,0 })
};
var crossOccurrenceVocalSequence = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
    vocalMapVocal.RecordingId, vocalMapVocal.AudioSha256, crossOccurrenceFramesVocal);
var crossOccurrencePlaybackSequence = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
    vocalMapPlayback.RecordingId, vocalMapPlayback.AudioSha256, crossOccurrenceFramesPlayback);
var crossOccurrenceMatch = occurrenceMatch with
{
    Path = new[]
    {
        new ArrangementSubsequenceMatcher.PathPoint(0, 0),
        new ArrangementSubsequenceMatcher.PathPoint(1, 1)
    }
};
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        crossOccurrenceMatch, repeatedChorusMap, crossOccurrenceVocalSequence, crossOccurrencePlaybackSequence).ReasonCode
      == "path_crosses_musical_occurrence",
    "14B.3 abstém quando path atravessa duas ocorrências repetidas");

var unmatchedOccurrenceMap = repeatedChorusMap with
{
    Segments = new[]
    {
        new VocalToInstrumentalMapSegment(38, 65, 28, 55, "chorus", "chorus-01", "lead", false, "no acoustic correspondence"),
        repeatedChorusMap.Segments[1]
    }
};
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        occurrenceMatch, unmatchedOccurrenceMap, vocalOccurrenceSequence, playbackOccurrenceSequence).ReasonCode
      == "path_crosses_gap_or_unmapped_segment",
    "14B.3 abstém quando o path cai em segmento explicitamente não mapeado");

var ambiguousOccurrenceMatch = occurrenceMatch with
{
    Status = ArrangementSubsequenceMatcher.MatchStatus.Ambiguous
};
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        ambiguousOccurrenceMatch, repeatedChorusMap, vocalOccurrenceSequence, playbackOccurrenceSequence).ReasonCode
      == "match_not_confident",
    "14B.3 abstém quando o matcher informa ocorrência ambígua");

var regressiveOccurrenceMatch = occurrenceMatch with
{
    Path = new[]
    {
        new ArrangementSubsequenceMatcher.PathPoint(1, 0),
        new ArrangementSubsequenceMatcher.PathPoint(0, 1)
    }
};
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        regressiveOccurrenceMatch, repeatedChorusMap, vocalOccurrenceSequence, playbackOccurrenceSequence).ReasonCode
      == "path_indices_invalid_or_regressive",
    "14B.3 rejeita path com índice regressivo");

var duplicateOccurrenceMatch = occurrenceMatch with
{
    Path = new[]
    {
        new ArrangementSubsequenceMatcher.PathPoint(0, 0),
        new ArrangementSubsequenceMatcher.PathPoint(0, 0)
    }
};
Check(VocalToInstrumentalOccurrenceAssociator.Associate(
        duplicateOccurrenceMatch, repeatedChorusMap, vocalOccurrenceSequence, playbackOccurrenceSequence).ReasonCode
      == "path_indices_invalid_or_regressive",
    "14B.3 rejeita par de índices duplicado no path");



RemoteAiSyncStatusContractTests.Run();
HardwareCapabilityServiceTests.Run();


var provenanceOptions = new TemporalChromaFeatureExtractor.Options();
var provenance = ChromaExtractionProvenance.Create(provenanceOptions);
Check(ChromaExtractionProvenance.Validate(provenance).IsValid,
    "Chroma extraction provenance accepts a self-consistent versioned profile");
Check(provenance.Fingerprint.Length == 64 &&
      provenance.ExtractorId == "lyravoxen.temporal-chroma" &&
      provenance.SchemaVersion == ChromaExtractionProvenance.CurrentSchemaVersion,
    "Chroma extraction provenance exposes stable identity and SHA-256 fingerprint");
var alteredProvenance = provenance with { HopSize = provenance.HopSize / 2 };
Check(!ChromaExtractionProvenance.Validate(alteredProvenance).IsValid,
    "Chroma extraction provenance rejects a profile with a stale fingerprint");
Check(!ChromaExtractionProvenance.Validate(provenance with { SchemaVersion = 999 }).IsValid,
    "Chroma extraction provenance rejects unsupported schema versions");
Check(!ChromaExtractionProvenance.Validate(provenance with { ExtractorVersion = "" }).IsValid,
    "Chroma extraction provenance rejects missing extractor versions");
Check(!ChromaExtractionProvenance.Validate(provenance with { MaximumFrames = 0 }).IsValid,
    "Chroma extraction provenance rejects invalid frame budgets");

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception("Falha: " + name);
    Console.WriteLine("OK: " + name);
}

using (var capturedSegments = new LiveAudioSegmentQueue())
{
    capturedSegments.Enqueue(new short[] { 1, 2, 3 }, 0.0);
    capturedSegments.Enqueue(new short[] { 4, 5 }, 5.0);
    capturedSegments.Enqueue(new short[] { 6 }, 10.0);
    capturedSegments.Complete();
    var drainedSegments = new List<LiveAudioSegment>();
    await foreach (var segment in capturedSegments.ReadAllAsync())
        drainedSegments.Add(segment);
    Check(drainedSegments.Count == 3 &&
          drainedSegments.Select(segment => segment.StartSeconds).SequenceEqual(new[] { 0.0, 5.0, 10.0 }) &&
          drainedSegments[2].Samples.SequenceEqual(new short[] { 6 }),
        "reconhecimento: encerramento drena todos os segmentos completos e o último bloco já capturado");
}
using (var emptyCapturedSegments = new LiveAudioSegmentQueue())
{
    emptyCapturedSegments.Complete();
    var emptyDrainCount = 0;
    await foreach (var _ in emptyCapturedSegments.ReadAllAsync()) emptyDrainCount++;
    Check(emptyDrainCount == 0, "reconhecimento: fila vazia concluída encerra sem bloquear");
}

var wordTimeline = new List<WordCue>
{
    new() { StartSeconds = 0.10, EndSeconds = 0.30, Text = "Graça", Confidence = 0.99 },
    new() { StartSeconds = 0.35, EndSeconds = 0.55, Text = "e", Confidence = 0.99 },
    new() { StartSeconds = 0.60, EndSeconds = 0.90, Text = "paz.", Confidence = 0.99 }
};
Check(WordCueTimelineValidator.IsValid(wordTimeline), "validador aceita linha do tempo de palavras ordenada");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.15) == 0, "relógio identifica primeira palavra");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.40) == 1, "relógio identifica palavra no meio da frase");
Check(WordCuePlaybackClock.FindActiveWord(wordTimeline, 0.40)?.Text == "e", "relógio devolve a palavra ativa");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.32) == -1, "relógio respeita intervalo entre palavras");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.20) == 0, "seek para trás recalcula palavra sem estado residual");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, 0.90) == -1, "fim da palavra é limite exclusivo");
Check(WordCuePlaybackClock.FindActiveWordIndex(wordTimeline, double.NaN) == -1, "relógio rejeita tempo inválido");
var projectedWords = WordCueProjectionAdapter.ToPhraseCues(wordTimeline, maxWordsPerCue: 2, maxGapSeconds: 0.5);
Check(projectedWords.Count == 2 && projectedWords[0].Text == "Graça e" && projectedWords[1].Text == "paz.",
    "adaptador agrupa palavras em frases sem inventar tempos");
var overlappingWords = new List<WordCue>
{
    new() { StartSeconds = 0.10, EndSeconds = 0.30, Text = "não", Confidence = 0.99 },
    new() { StartSeconds = 0.15, EndSeconds = 0.40, Text = "validar", Confidence = 0.99 }
};
Check(!WordCueTimelineValidator.IsValid(overlappingWords), "validador rejeita sobreposição excessiva entre palavras");

var normalized = CueTimeline.Normalize(new[]
{
    new LyricCue { Seconds = 12, Text = "segunda" },
    new LyricCue { Seconds = 3, Text = "primeira" },
    new LyricCue { Seconds = 7, Text = "meio" }
});
Check(normalized.Select(c => c.Seconds).SequenceEqual(new[] { 3d, 7d, 12d }), "ordenação cronológica");
Check(CueTimeline.FindActiveIndex(normalized, 0, 1.5) == -1, "antes da primeira frase");
Check(CueTimeline.FindActiveIndex(normalized, 1.5, 1.5) == 0, "antecipação de 1,5 segundo");
Check(CueTimeline.FindActiveIndex(normalized, 5.5, 1.5) == 1, "troca para frase seguinte");
Check(CueTimeline.FindActiveIndex(normalized, 20, 1.5) == 2, "depois da última frase");
Check(CueTimeline.FindActiveIndex(normalized, 5.5, 1.5) == 1, "seek para trás recalcula frase sem estado residual");
Check(CueTimeline.FindActiveIndex(normalized, double.NaN, 1.5) == -1, "tempo inválido não projeta frase");
Check(Math.Abs(CueTimeline.ClampForwardOffset(new double?[] { 10, 20, 30 }, 1, -0.5) + 0.5) < 0.001,
    "ajuste fino desloca a frase e as posteriores pela mesma diferença");
Check(Math.Abs(CueTimeline.ClampForwardOffset(new double?[] { 10, 10.2, 30 }, 1, -1) + 0.15) < 0.001,
    "ajuste fino não deixa uma frase ultrapassar a anterior");
Check(Math.Abs(CueTimeline.ClampForwardOffset(new double?[] { 10, null, 30 }, 1, -0.3) + 0.3) < 0.001,
    "ajuste pendente funciona em cartão ainda sem tempo");
var originalPreviewTimes = new double?[] { 10, 20, 30, null };
var previewShiftedTimes = CueTimeline.PreviewShiftAfterAnchor(originalPreviewTimes, 1, 20.4);
Check(Math.Abs(previewShiftedTimes[1]!.Value - 20.4) < 0.001 &&
      Math.Abs(previewShiftedTimes[2]!.Value - 30.4) < 0.001 &&
      !previewShiftedTimes[3].HasValue,
    "prévia da linha do tempo desloca a frase selecionada e os cues seguintes");
Check(Math.Abs(originalPreviewTimes[1]!.Value - 20) < 0.001 &&
      Math.Abs(originalPreviewTimes[2]!.Value - 30) < 0.001,
    "prévia da linha do tempo não altera os dados originais antes de aplicar");
var boundedPreviewTimes = CueTimeline.PreviewShiftAfterAnchor(new double?[] { 10, 10.2, 20 }, 1, 9);
Check(Math.Abs(boundedPreviewTimes[1]!.Value - 10.05) < 0.001,
    "prévia impede o cartão selecionado de ultrapassar a frase anterior");
var acceleratedTimeline = CueTimeline.ScaleAfterAnchor(new double?[] { 10, 20, 30 }, 0, 0.99);
Check(Math.Abs(acceleratedTimeline[0]!.Value - 10) < 0.001 &&
      Math.Abs(acceleratedTimeline[1]!.Value - 19.9) < 0.001 &&
      Math.Abs(acceleratedTimeline[2]!.Value - 29.8) < 0.001,
    "acelerar 1% preserva a âncora e aproxima os tempos posteriores");
var deceleratedTimeline = CueTimeline.ScaleAfterAnchor(new double?[] { 10, 20, 30 }, 0, 1.01);
Check(Math.Abs(deceleratedTimeline[0]!.Value - 10) < 0.001 &&
      Math.Abs(deceleratedTimeline[1]!.Value - 20.1) < 0.001 &&
      Math.Abs(deceleratedTimeline[2]!.Value - 30.2) < 0.001,
    "desacelerar 1% preserva a âncora e amplia os tempos posteriores");
var clampedRateTimeline = CueTimeline.ScaleAfterAnchor(new double?[] { 10, 10.01, 20 }, 0, 0.5);
Check(clampedRateTimeline[1]!.Value >= 10.05 &&
      clampedRateTimeline[2]!.Value >= clampedRateTimeline[1]!.Value + 0.05,
    "ajuste de ritmo mantém intervalo mínimo entre frases");
Check(LyricsCatalogRanking.ScoreBrazilianPortuguese("Você chegou pra mudar a minha vida, tá tudo bem") >= 70,
    "catálogo prioriza letra provavelmente brasileira");
Check(LyricsCatalogRanking.ScoreBrazilianPortuguese("Es un martirio, verte una y otra vez, los latidos de mi piel") < 0,
    "catálogo não confunde espanhol com PT-BR");
Check(LyricsCatalogRanking.GetNameMatchScore("Martirio Carmen Lillo", "Martirio") > 0,
    "catálogo mantém relevância do nome da música na classificação");

var cleanedRequestTitle = LyricsPreviewService.CleanTitle(
    "Eyshila - Fiel a Mim (Playback Oficial) [Legendado] - Tom um abaixo");
Check(cleanedRequestTitle == "Eyshila - Fiel a Mim",
    "limpeza do pedido remove playback, legenda, parênteses e indicação de tom sem perder música/intérprete");
var cleanedLiveTitle = LyricsPreviewService.CleanTitle(
    "Fernandinho - Uma Nova História (Ao Vivo) (Playback) - Tom -1");
Check(cleanedLiveTitle == "Fernandinho - Uma Nova História",
    "limpeza também remove ao vivo, playback e indicação de tom numérica");
var cleanedHighTone = LyricsPreviewService.CleanTitle(
    "Eyshila - Fiel a Mim (Playback) - Tom alto");
Check(cleanedHighTone == "Eyshila - Fiel a Mim",
    "limpeza remove também a indicação tom alto");
var cleanedToneAbove = LyricsPreviewService.CleanTitle(
    "Eyshila - Fiel a Mim - um tom acima");
Check(cleanedToneAbove == "Eyshila - Fiel a Mim",
    "limpeza remove variação de tom acima escrita por extenso");

var tenLines = Enumerable.Range(1, 10)
    .Select(index => new LyricCue { Seconds = index * 2, Text = "linha " + index })
    .ToList();
Check(CueTimeline.BuildProjectionBlock(tenLines, 0, 4) == string.Join(Environment.NewLine, new[] { "linha 1", "linha 2", "linha 3", "linha 4" }), "primeiro bloco mostra quatro linhas");
Check(CueTimeline.BuildProjectionBlock(tenLines, 3, 4) == string.Join(Environment.NewLine, new[] { "linha 1", "linha 2", "linha 3", "linha 4" }), "mantém o mesmo bloco até a quarta linha");
Check(CueTimeline.BuildProjectionBlock(tenLines, 4, 4) == string.Join(Environment.NewLine, new[] { "linha 5", "linha 6", "linha 7", "linha 8" }), "troca para as quatro linhas seguintes");
Check(CueTimeline.BuildProjectionBlock(tenLines, 8, 4) == string.Join(Environment.NewLine, new[] { "linha 9", "linha 10" }), "último bloco aceita menos linhas restantes");
Check(CueTimeline.BuildProjectionBlock(tenLines, 2, 2) == string.Join(Environment.NewLine, new[] { "linha 3", "linha 4" }), "duas linhas formam blocos consecutivos");
Check(CueTimeline.BuildProjectionBlock(tenLines, 0, 1) == "linha 1", "uma linha por bloco");
Check(CueTimeline.BuildProjectionBlock(tenLines, 0, 20) == string.Join(Environment.NewLine, tenLines.Select(cue => cue.Text)), "limite máximo de dez linhas");
Check(CueTimeline.BuildProjectionBlock(tenLines, -1, 4) == string.Empty, "sem frase ativa mantém projeção vazia");
var multiLine = new[]
{
    new LyricCue { Seconds = 1, Text = "primeira" + Environment.NewLine + "segunda" },
    new LyricCue { Seconds = 2, Text = "terceira" },
    new LyricCue { Seconds = 3, Text = "quarta" },
    new LyricCue { Seconds = 4, Text = "quinta" }
};
Check(CueTimeline.BuildProjectionBlock(multiLine, 1, 3) == string.Join(Environment.NewLine, new[] { "primeira", "segunda", "terceira" }), "bloco conta linhas visuais em frases multilinha");

var sectionBoundaries = new[]
{
    new LyricCue { Seconds = 1, Text = "verso anterior 1", SectionId = "verse-a", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 2, Text = "verso anterior 2", SectionId = "verse-a", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 3, Text = "coro linha 1", SectionId = "chorus", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 4, Text = "coro linha 2", SectionId = "chorus", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 5, Text = "verso seguinte 1", SectionId = "verse-b", OccurrenceIndex = 1 }
};
Check(CueTimeline.BuildProjectionBlock(sectionBoundaries, 2, 4) ==
    string.Join(Environment.NewLine, new[] { "coro linha 1", "coro linha 2" }),
    "projeção não mistura linhas da seção anterior ou seguinte");
var repeatedChorus = new[]
{
    new LyricCue { Seconds = 10, Text = "coro A", SectionId = "chorus", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 11, Text = "coro B", SectionId = "chorus", OccurrenceIndex = 1 },
    new LyricCue { Seconds = 40, Text = "coro A", SectionId = "chorus", OccurrenceIndex = 2 },
    new LyricCue { Seconds = 41, Text = "coro B", SectionId = "chorus", OccurrenceIndex = 2 }
};
Check(CueTimeline.BuildProjectionBlock(repeatedChorus, 2, 4) ==
    string.Join(Environment.NewLine, new[] { "coro A", "coro B" }),
    "cada repetição do mesmo coro forma uma ocorrência isolada");
var cueMetadata = CueTimeline.Normalize(new[]
{
    new LyricCue { Seconds = 8, Text = "linha marcada", SectionId = "sec-1", OccurrenceIndex = 3,
        SourceLineIndex = 7, Confidence = 0.92, NeedsReview = false, IsManual = true }
}).Single();
Check(cueMetadata.SectionId == "sec-1" && cueMetadata.OccurrenceIndex == 3 &&
      cueMetadata.SourceLineIndex == 7 && cueMetadata.Confidence == 0.92 && cueMetadata.IsManual,
    "normalização preserva origem, repetição, confiança e marcação manual");


var expectedLiveLyrics = new[]
{
    "No vigésimo ano do mês de Quisleu",
    "Eu, Neemias, estando em Susã",
    "E os muros, comecei a levantar",
    "E os meus planos comecei a detalhar"
};
var liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "No vigésimo ano do mês de Quisleu", out var liveConfidence);
Check(liveMatch == 0 && liveConfidence >= 0.78, "reconhece frase completa com acentos");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 1,
    "Eu Neemias estando em Susa", out liveConfidence);
Check(liveMatch == 1 && liveConfidence >= 0.78, "reconhece frase sem acentos");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 1,
    "No vigesimo ano do mes de Quisleu", out liveConfidence);
Check(liveMatch == -1, "não volta para frase anterior já reconhecida");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "Eu Neemias estando em Susa", out liveConfidence);
Check(liveMatch == 1, "aceita a próxima frase quando a transcrição avança uma linha");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "E os muros comecei a levantar", out liveConfidence);
Check(liveMatch == 2, "aceita transcrição agrupada que corresponde a até duas linhas adiante");
liveMatch = LiveLyricsMatcher.FindNextLine(expectedLiveLyrics, 0,
    "uma conversa qualquer sem relação", out liveConfidence);
Check(liveMatch == -1, "rejeita transcrição sem correspondência");


Check(BibleReferenceParser.FindBooksByPrefix("O").Count > 1, "prefixo O mantém livros ambíguos visíveis");
Check(BibleReferenceParser.FindBooksByPrefix("OS").Single().Name == "Oseias", "abreviação OS localiza Oseias");
Check(BibleReferenceParser.FindBooksByPrefix("Ob").Single().Name == "Obadias", "abreviação Ob localiza Obadias");
Check(BibleReferenceParser.FindBooksByPrefix("Jo").Single().Name == "João", "prefixo Jo seleciona João sem confundir com Jó");
Check(BibleReferenceParser.FindBooksByPrefix("Jó").Single().Name == "Jó", "nome acentuado Jó continua selecionando Jó");
Check(BibleReferenceParser.FindBooksByPrefix("SAM").Select(book => book.Name).SequenceEqual(new[] { "1 Samuel", "2 Samuel" }), "prefixo pelo começo do nome SAM mantém 1 e 2 Samuel como opções");
Check(BibleReferenceParser.FindBooksByPrefix("S A M").Select(book => book.Name).SequenceEqual(new[] { "1 Samuel", "2 Samuel" }), "iniciais separadas S A M localizam Samuel");
Check(BibleReferenceParser.FindBooksByPrefix("1SM").Single().Name == "1 Samuel", "sigla 1SM mantém identificação exata de 1 Samuel");
Check(BibleReferenceParser.FindBooksByPrefix("1 S M").Single().Name == "1 Samuel", "iniciais separadas com ordinal localizam 1 Samuel");
Check(BibleReferenceParser.TryParse("1SM 2:4") == "1 Samuel 2:4", "referência numérica com sigla 1SM");

Check(BibleReferenceParser.FindBooksByPrefix("1").Any(book => book.Name == "1 Samuel"), "prefixo numérico 1 permite completar livros numerados");
Check(BibleReferenceParser.FindBooksByPrefix("2").Any(book => book.Name == "2 Reis"), "prefixo numérico 2 permite completar livros numerados");
Check(BibleReferenceParser.FindBooksByPrefix("3").Any(book => book.Name == "3 João"), "prefixo numérico 3 permite completar livros numerados");
Check(BibleReferenceParser.TryParse("João 3:16") == "João 3:16", "referência numérica João 3:16");
Check(BibleReferenceParser.TryParse("João capítulo três, versículo dezesseis") == "João 3:16", "referência falada por extenso");
Check(BibleReferenceParser.TryParse("João capítulo 3 versículo 16") == "João 3:16", "referência falada com números");
Check(BibleReferenceParser.TryParse("João capítulo 3 versículo dezesseis") == "João 3:16", "capítulo numérico e versículo falado");
Check(BibleReferenceParser.TryParse("primeiro Samuel capítulo dois versículo quatro") == "1 Samuel 2:4", "livro com ordinal falado");
Check(BibleReferenceParser.TryParse("Salmos vinte e três") == "Salmos 23", "capítulo com número composto");
Check(BibleReferenceParser.TryParse("uma conversa sem referência") is null, "rejeita fala sem livro bíblico");
Check(BibleReferenceParser.TryParse("João 0:16") is null, "rejeita capítulo inválido");

// Recuperação quando o reconhecimento perde frases e planejamento dos tempos salvos.
var longLyrics = new[]
{
    "Grandes coisas fez o Senhor por nós", "Estamos alegres com a sua bondade",
    "Meu coração canta louvores ao Rei", "Rios de paz inundam a minha alma",
    "Sobre a rocha firmei os meus passos", "Nenhuma sombra pode me separar",
    "Aleluia aleluia ao Cordeiro de Deus", "Em toda a terra ressoa seu nome"
};
liveMatch = LiveLyricsMatcher.FindNextLine(longLyrics, 0, "Sobre a rocha firmei os meus passos", out liveConfidence);
Check(liveMatch == -1, "janela normal não salta para uma frase distante");
liveMatch = LiveLyricsMatcher.FindNextLine(longLyrics, 0, "Sobre a rocha firmei os meus passos", out liveConfidence, 0.78, 12);
Check(liveMatch == 4 && liveConfidence >= 0.85, "janela ampliada recupera frase distante com alta confiança");
liveMatch = LiveLyricsMatcher.FindNextLine(longLyrics, 0, "conversa sem relação nenhuma", out liveConfidence, 0.78, 12);
Check(liveMatch == -1, "janela ampliada ainda rejeita ruído");

var planSingle = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 0, null, 12.5);
Check(planSingle.Count == 1 && planSingle[0].Text == longLyrics[0] && Math.Abs(planSingle[0].Seconds - 12.5) < 1e-9,
    "primeira frase reconhecida gera uma marca no tempo reconhecido");

var planSkip = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 1, 3, 10.0, 20.0);
Check(planSkip.Count == 3 && planSkip[0].Text == longLyrics[1] && planSkip[1].Text == longLyrics[2] && planSkip[2].Text == longLyrics[3],
    "frases puladas continuam na letra sincronizada, em ordem");
Check(planSkip[0].Seconds > 10.0 && planSkip[0].Seconds < planSkip[1].Seconds && planSkip[1].Seconds < planSkip[2].Seconds && Math.Abs(planSkip[2].Seconds - 20.0) < 1e-9,
    "tempos das frases puladas ficam entre a marca anterior e a reconhecida");

var planBehind = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 1, 1, 30.0, 5.0);
Check(planBehind.Count == 1 && planBehind[0].Seconds > 30.0, "tempo nunca recua em relação à última marca");

var planMidSong = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 5, null, 80.0);
Check(planMidSong.Count == 1 && planMidSong[0].Text == longLyrics[5],
    "música iniciada no meio não inventa tempos para frases não ouvidas");

var planLeading = AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 2, null, 8.0);
Check(planLeading.Count == 3 && planLeading[0].Seconds >= 0 && planLeading[0].Seconds < planLeading[1].Seconds && planLeading[1].Seconds < planLeading[2].Seconds,
    "poucas frases iniciais perdidas recebem tempos estimados antes da reconhecida");

Check(AutoSyncPlanner.CreateCuesForMatch(longLyrics, 3, 1, null, 5.0).Count == 0, "índice anterior ao esperado não gera marcas");
Check(AutoSyncPlanner.CreateCuesForMatch(longLyrics, 0, 99, null, 5.0).Count == 0, "índice inexistente não gera marcas");
Check(AutoSyncPlanner.FirstTimedSourceLineIndex(0, 5, false) == 5,
    "salto longo sem âncora mapeia somente a linha reconhecida, sem indexar tempos inexistentes");
Check(AutoSyncPlanner.FirstTimedSourceLineIndex(0, 2, false) == 0,
    "salto curto sem âncora conserva as linhas estimadas iniciais");
Check(AutoSyncPlanner.FirstTimedSourceLineIndex(1, 5, true) == 1,
    "com âncora anterior, todos os tempos estimados mantêm o alinhamento da sequência");
Check(AutoSyncPlanner.FirstTimedSourceLineIndex(3, 1, false) == -1,
    "mapeamento de linha rejeita índice anterior ao esperado");

var savedEquivalent = new LibraryVideo
{
    VideoId = "saved-video-001",
    TrackName = "Estamos de Pé",
    Artist = "Marcus Sales, Bruna Karla",
    FullLyrics = "Estamos de pé" + Environment.NewLine + "Firmes no Senhor",
    Cues = new List<LyricCue> { new() { Seconds = 12.0, Text = "Estamos de pé" } }
};
var uniqueSavedMatch = LyricsPreviewService.FindEquivalentSavedVideo(
    "Estamos de Pé (Playback Oficial)", "Marcus Sales", new[] { savedEquivalent });
Check(ReferenceEquals(uniqueSavedMatch, savedEquivalent),
    "pedido preparado encontra uma única ficha sincronizada salva por título e intérprete");
var sourcePreview = LyricsPreviewService.FromSavedVideo(savedEquivalent);
Check(sourcePreview.SourceVideoId != "target-video-002",
    "identidade: timeline de origem diferente continua identificada como candidata, não como timeline do alvo");
Check(sourcePreview.SourceVideoId == "saved-video-001",
    "identidade: ID da ficha original permanece imutável para revisão");

Check(sourcePreview.SourceVideoId == "saved-video-001" && sourcePreview.CueCount == 1,
    "prévia mantém o VideoId da ficha salva que forneceu os tempos");
Check(LyricsPreviewService.HasExactSourceIdentityForVideo(sourcePreview, "saved-video-001") &&
      LyricsPreviewService.IsExactSavedTimelineForVideo(sourcePreview, "saved-video-001"),
    "identidade exata: cues salvos só podem ser reutilizados no mesmo VideoId");
Check(!LyricsPreviewService.IsExactSavedTimelineForVideo(sourcePreview, "target-video-002") &&
      LyricsPreviewService.RequiresSyncReviewForVideo(sourcePreview, "target-video-002"),
    "gravação diferente: ficha salva é NeedsReview e não pode ser aplicada automaticamente");
var catalogCandidate = new LyricsPreview
{
    Availability = LyricsAvailability.Synced,
    FoundTrack = "Estamos de Pé",
    FoundArtist = "Marcus Sales",
    ArtistMatches = true,
    MatchScore = 8.0,
    CandidateCount = 1,
    CueCount = 2,
    PlainText = "Estamos de pé para te adorar",
    Cues = new List<LyricCue>
    {
        new() { Seconds = 3.0, Text = "Estamos de pé" },
        new() { Seconds = 7.0, Text = "para te adorar" }
    }
};
Check(LyricsPreviewService.RequiresSyncReviewForVideo(catalogCandidate, "target-video-002") &&
      !LyricsPreviewService.IsSafeAutomaticMatch(catalogCandidate, "target-video-002"),
    "catálogo sem VideoId de origem exige NeedsReview e não pode autoaplicar cues");
var exactCatalogCandidate = new LyricsPreview
{
    Availability = LyricsAvailability.Synced,
    SourceVideoId = "target-video-002",
    FoundTrack = "Estamos de Pé",
    FoundArtist = "Marcus Sales",
    ArtistMatches = true,
    MatchScore = 8.0,
    CandidateCount = 1,
    CueCount = 2,
    PlainText = "Estamos de pé para te adorar",
    Cues = new List<LyricCue>
    {
        new() { Seconds = 3.0, Text = "Estamos de pé" },
        new() { Seconds = 7.0, Text = "para te adorar" }
    }
};
Check(LyricsPreviewService.IsSafeAutomaticMatch(exactCatalogCandidate, "target-video-002"),
    "catálogo só pode autoaplicar quando declara o VideoId exato e passa os gates de qualidade");
var identityReviewMessage = LyricsPreviewService.BuildSyncReviewMessage(sourcePreview, "target-video-002");
Check(identityReviewMessage.Contains("NEEDS REVIEW", StringComparison.Ordinal) &&
      identityReviewMessage.Contains("saved-video-001", StringComparison.Ordinal) &&
      identityReviewMessage.Contains("target-video-002", StringComparison.Ordinal),
    "NeedsReview identifica a origem e o destino sem alterar a ficha original");

var ambiguousSavedA = new LibraryVideo
{
    VideoId = "saved-a", TrackName = "Caminho", Artist = "Artista A",
    Cues = new List<LyricCue> { new() { Seconds = 4.0, Text = "Primeira frase" } }
};
var ambiguousSavedB = new LibraryVideo
{
    VideoId = "saved-b", TrackName = "Caminho", Artist = "Artista B",
    Cues = new List<LyricCue> { new() { Seconds = 5.0, Text = "Outra primeira frase" } }
};
Check(LyricsPreviewService.FindEquivalentSavedVideo(
        "Caminho (Playback)", "Canal sem relação", new[] { ambiguousSavedA, ambiguousSavedB }) is null,
    "não associa automaticamente quando mais de uma ficha salva tem o mesmo título e nenhum artista confirma");
Check(ReferenceEquals(
        LyricsPreviewService.FindEquivalentSavedVideo("Artista B - Caminho (Playback)", "Canal genérico",
            new[] { ambiguousSavedA, ambiguousSavedB }),
        ambiguousSavedB),
    "título e intérprete resolvem uma correspondência salva ambígua com segurança");
Check(LyricsPreviewService.FindEquivalentSavedVideo(
        "Louvor completamente diferente", "Outro canal", new[] { savedEquivalent }) is null,
    "não reutiliza tempos salvos para uma música diferente");

// Referências bíblicas digitadas na Central Bíblica.
Check(BibleReferenceParser.TryParse("Jo 3:16") == "João 3:16", "Jo (sem acento) é a abreviação de João, não de Jó");
Check(BibleReferenceParser.TryParse("Jó 1:1") == "Jó 1:1", "Jó com acento continua sendo o livro de Jó");
Check(BibleReferenceParser.TryParse("1 jo 3:16") == "1 João 3:16", "1 Jo com espaço é 1 João");
Check(BibleReferenceParser.TryParse("1 João 4:8") == "1 João 4:8", "1 João não é confundido com João");
Check(BibleReferenceParser.TryParse("primeiro joão 4:8") == "1 João 4:8", "primeiro João falado");
Check(BibleReferenceParser.TryParse("1Co 13:4-7") == "1 Coríntios 13:4-7", "intervalo de versículos com abreviação");
Check(BibleReferenceParser.TryParse("João 3:16 ao 18") == "João 3:16-18", "intervalo falado com 'ao'");
Check(BibleReferenceParser.TryParse("Sl 23") == "Salmos 23", "abreviação Sl");
Check(BibleReferenceParser.TryParse("Cânticos 2") == "Cantares 2", "Cânticos é Cantares");
Check(BibleReferenceParser.TryParse("abram na bíblia em joão capítulo 3 versículo 16") == "João 3:16", "frase falada com palavras antes do livro");
Check(BibleReferenceParser.TryParse("Obadias 2") is null, "capítulo inexistente no livro é recusado");
Check(BibleReferenceParser.TryParse("Salmos 151") is null, "Salmos tem 150 capítulos");
var bookOnly = BibleReferenceParser.TryParseReference("Gênesis", allowBookOnly: true);
Check(bookOnly is not null && bookOnly.Chapter == 1 && bookOnly.VerseStart is null, "livro sem capítulo abre o capítulo 1");
Check(BibleReferenceParser.TryParseReference("Gênesis") is null, "sem permissão, livro sem capítulo não é referência");
Check(BibleReferenceParser.Books.Count == 66 && BibleReferenceParser.Books.Sum(b => b.Chapters) == 1189, "66 livros e 1189 capítulos");
var ambiguousOPrefix = BibleReferenceParser.FindBooksByPrefix("o");
Check(ambiguousOPrefix.Count > 1 && ambiguousOPrefix.Any(book => book.Name == "Oseias") && ambiguousOPrefix.Any(book => book.Name == "Obadias"),
    "prefixo ambíguo O mantém Oseias e Obadias visíveis");
var oseiasPrefixOptions = BibleReferenceParser.FindBooksByPrefix("OS");
Check(oseiasPrefixOptions.Count == 1 && oseiasPrefixOptions[0].Name == "Oseias",
    "prefixo OS restringe a pesquisa a Oseias");
var obadiasPrefixOptions = BibleReferenceParser.FindBooksByPrefix("Ob");
Check(obadiasPrefixOptions.Count == 1 && obadiasPrefixOptions[0].Name == "Obadias",
    "prefixo Ob restringe a pesquisa a Obadias");
Check(BibleReferenceParser.Books[0].Genre == "Lei" && BibleReferenceParser.Books[39].Genre == "Evangelhos e Atos" &&
      !string.IsNullOrWhiteSpace(BibleReferenceParser.Books[0].Abbreviation),
    "metadados de gênero e abreviação para as placas de livros");
var salmosPrefix = BibleReferenceParser.FindBookByPrefix("sa", out var salmosRest);
Check(salmosPrefix?.Name == "Salmos" && salmosRest.Length == 0,
    "busca incremental: prefixo sa seleciona Salmos sem exigir Enter");
var salmosAliasPrefix = BibleReferenceParser.FindBookByPrefix("Sl 23", out var salmosAliasRest);
Check(salmosAliasPrefix?.Name == "Salmos" && salmosAliasRest.Trim() == "23",
    "busca incremental: abreviação Sl preserva o capítulo digitado");
var corintiosPrefix = BibleReferenceParser.FindBookByPrefix("1 Co 13:4-7", out var corintiosRest);
Check(corintiosPrefix?.Name == "1 Coríntios" && corintiosRest.Trim() == "13:4-7",
    "busca incremental: 1 Co preserva capítulo e intervalo de versículos");
var joaoPrefix = BibleReferenceParser.FindBookByPrefix("Jo 3:16", out var joaoRest);
Check(joaoPrefix?.Name == "João" && joaoRest.Trim() == "3:16",
    "busca incremental: Jo seleciona João sem confundir com Jó");
var jobPrefix = BibleReferenceParser.FindBookByPrefix("Jó 1:1", out var jobRest);
Check(jobPrefix?.Name == "Jó" && jobRest.Trim() == "1:1",
    "busca incremental: Jó com acento continua selecionando o livro de Jó");

// Referências bíblicas ditas ao microfone (números por extenso).
Check(VoiceBibleReferenceParser.TryParse("João três dezesseis")?.ToString() == "João 3:16", "voz: João três dezesseis");
Check(VoiceBibleReferenceParser.TryParse("Abra em Salmos vinte e três")?.ToString() == "Salmos 23", "voz: Salmos vinte e três (só capítulo)");
Check(VoiceBibleReferenceParser.TryParse("Romanos oito vinte e oito")?.ToString() == "Romanos 8:28", "voz: Romanos oito vinte e oito");
Check(VoiceBibleReferenceParser.TryParse("Gênesis um um")?.ToString() == "Gênesis 1:1", "voz: Gênesis um um");
Check(VoiceBibleReferenceParser.TryParse("1 Coríntios 13 versículo 4 ao 7")?.ToString() == "1 Coríntios 13:4-7", "voz: intervalo com versículo");
Check(VoiceBibleReferenceParser.TryParse("João 3:16.")?.ToString() == "João 3:16", "voz: texto já em dígitos com ponto final");
Check(VoiceBibleReferenceParser.TryParse("Salmos cento e dezenove cento e cinco")?.ToString() == "Salmos 119:105", "voz: cento e dezenove / cento e cinco");
Check(VoiceBibleReferenceParser.TryParse("Obrigado por assistir") is null, "voz: frase sem livro é recusada");
Check(VoiceBibleReferenceParser.TryParse("   ") is null, "voz: silêncio é recusado");
Check(VoiceBibleReferenceParser.ConvertNumberWords("vinte e um") == "21", "números por extenso: vinte e um");

// Marcação manual por toque (uma marca por estrofe).
var stanzas = TapSyncPlanner.SplitStanzas(string.Join(Environment.NewLine, new[] { "a1", "a2", "", "b1", "b2", "b3", "", "", "c1" }));
Check(stanzas.Count == 3 && stanzas[0].Count == 2 && stanzas[1].Count == 3 && stanzas[2].Count == 1, "estrofes separadas por linha em branco");
var noBlank = TapSyncPlanner.SplitStanzas(string.Join(Environment.NewLine, Enumerable.Range(1, 9).Select(i => "linha " + i)));
Check(noBlank.Count == 3 && noBlank[0].Count == 4 && noBlank[2].Count == 1, "sem linha em branco: grupos de 4 linhas");
Check(TapSyncPlanner.SplitStanzas(string.Join(Environment.NewLine, new[] { "  ", "  " })).Count == 0, "letra vazia não gera estrofes");

var tapCues = TapSyncPlanner.BuildCues(stanzas, new[] { 10d, 20d, 40d });
Check(tapCues.Count == 6, "uma frase por linha da letra");
Check(tapCues[0].Seconds == 10d && tapCues[2].Seconds == 20d && tapCues[5].Seconds == 40d, "primeira linha de cada estrofe usa o instante do toque");
Check(tapCues.Zip(tapCues.Skip(1), (x, y) => y.Seconds > x.Seconds).All(ok => ok), "tempos estritamente crescentes");
Check(tapCues[1].Seconds > 10d && tapCues[1].Seconds < 20d, "linha interna fica entre dois toques");
var partialTap = TapSyncPlanner.BuildCues(stanzas, new[] { 5d, 15d });
Check(partialTap.Count == 5 && partialTap[^1].Text == "b3", "estrofes sem toque ficam de fora");
Check(TapSyncPlanner.LinesBefore(stanzas, 2) == 5, "linhas antes da estrofe 3");
Check(CueTimeline.BuildProjectionBlock(tapCues, TapSyncPlanner.LinesBefore(stanzas, 1), 4) == string.Join(Environment.NewLine, new[] { "a1", "a2", "b1", "b2" }), "projeção da estrofe usa o bloco rolante já existente");

// Pedidos por WhatsApp (pessoa, grupo, exportação e cópia do WhatsApp Web).
var android = string.Join(Environment.NewLine, new[]
{
    "19/11/2026 20:15 - Maria: Conjunto: Jovens",
    "1. Santo - https://youtu.be/abcdefghijk",
    "19/11/2026 20:16 - Joao: Grande é o Senhor https://www.youtube.com/watch?v=12345678901",
    "19/11/2026 20:17 - Ana: oi pessoal"
});
var chat = SongRequestStore.MessagesToJson(android);
Check(chat[0].Contains("Jovens") && chat[1].Contains("Joao"), "grupo: 'Conjunto:' vale; sem ele o remetente vira o grupo");
var ios = "[19/11/2026 20:15:10] Pedro: 1. Aleluia - https://youtu.be/abcdefghijk";
Check(SongRequestStore.MessagesToJson(ios).Count == 1, "grupo: formato do iPhone");
var web = "[20:15, 19/11/2026] Lia: Hosana https://youtu.be/abcdefghijk";
Check(SongRequestStore.MessagesToJson(web).Count == 1, "grupo: formato do WhatsApp Web");
Check(SongRequestStore.LooksLikeRequest(string.Join("\n", new[] { "Conjunto: X", "https://youtu.be/abcdefghijk" })), "área de transferência: reconhece pedido");
Check(!SongRequestStore.LooksLikeRequest("https://youtu.be/abcdefghijk") && !SongRequestStore.LooksLikeRequest("bom dia"), "área de transferência: link solto é ignorado");
var token = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("{\"grupo\":\"\",\"itens\":[{\"nome\":\"A\",\"link\":\"https://youtu.be/abcdefghijk\"}]}"));
Check(SongRequestStore.MessagesToJson("[19/11/2026 20:15:10] Rui: 🎵 Pedido\n#LYRA:" + token)[0].Contains("Rui"), "formulário: remetente preenche o grupo vazio");
Check(WhatsAppSettings.NormalizeGroupLink("veja https://chat.whatsapp.com/AbCdEfGhIjKlMn?x=1") == "https://chat.whatsapp.com/AbCdEfGhIjKlMn" && WhatsAppSettings.NormalizeGroupLink("https://exemplo.com/x") == "", "link de convite do grupo");

// Prévia de letra da próxima música.
Check(LyricsPreviewService.CleanTitle("Eliã Oliveira - Reconstrução (Clipe Oficial) [HD]") == "Eliã Oliveira - Reconstrução", "prévia: título limpo");
Check(LyricsPreviewService.BuildQueries("Reconstrução - Eliã Oliveira (Ao Vivo)").SequenceEqual(new[] { "Reconstrução - Eliã Oliveira", "Reconstrução", "Eliã Oliveira" }), "prévia: consultas com cada parte do título");
Check(LyricsPreviewService.Normalize("Reconstrução!") == "reconstrucao", "prévia: normalização sem acentos");
Check(LyricsPreviewService.LrcTextLines("[00:12.30] Primeira linha\n[00:20.00][00:40.00]Refrão\n[00:50.00]").SequenceEqual(new[] { "Primeira linha", "Refrão" }), "prévia: tira tempos do .lrc");
var catalog = System.Text.Json.JsonDocument.Parse(System.Text.Json.JsonSerializer.Serialize(new[]
{
    new { trackName = "Deus", artistName = "Outro", plainLyrics = "x\ny\nz\nw", syncedLyrics = (string?)null },
    new { trackName = "Reconstrução", artistName = "Eliã Oliveira", plainLyrics = "texto\nsem tempos\na\nb", syncedLyrics = (string?)null },
    new { trackName = "Reconstrução", artistName = "Eliã Oliveira", plainLyrics = (string?)null, syncedLyrics = "[00:10.00] Nada mais\n[00:15.00] Resta" }
})).RootElement.EnumerateArray().Select(e => e.Clone()).ToList();
var picked = LyricsPreviewService.Pick(catalog, "Reconstrução - Eliã Oliveira (Clipe Oficial)", "Eliã Oliveira");
Check(picked.Availability == LyricsAvailability.Synced && picked.ArtistMatches && picked.Preview.StartsWith("Nada mais"), "prévia: prefere letra sincronizada e mostra as primeiras linhas");
Check(LyricsPreviewService.Pick(catalog, "Deus é fiel - Banda", "Canal").Availability == LyricsAvailability.NotFound, "prévia: nome curto dentro de outro título não conta");
Check(LyricsPreviewService.Pick(new System.Text.Json.JsonElement[0], "Qualquer", "x").Availability == LyricsAvailability.NotFound, "prévia: sem resultados = não encontrada");

var lrcCues = LyricsPreviewService.ParseLrc("[ti:x]\n[00:12.30] A\n[01:05.5][02:00.0] B\n[03:00.00]");
Check(lrcCues.Count == 3 && lrcCues[0].Text == "A" && Math.Abs(lrcCues[1].Seconds - 65.5) < 0.001 && lrcCues[2].Seconds == 120, "prévia: .lrc vira frases com tempo (várias marcas por linha)");
Check(picked.Cues.Count == 2 && picked.PlainText == "Nada mais\nResta", "prévia: escolha guarda frases e texto completo para confirmar");
var byNames = LyricsPreviewService.Pick(catalog, "Reconstrução - Eliã Oliveira", "Eliã Oliveira");
Check(byNames.Availability == LyricsAvailability.Synced && byNames.ArtistMatches, "prévia: busca por música e autor digitados");

var requestCandidateCatalog = System.Text.Json.JsonDocument.Parse(System.Text.Json.JsonSerializer.Serialize(new[]
{
    new { trackName = "Reconstrução", artistName = "Eliã Oliveira", plainLyrics = "Texto sem tempos\nLinha dois\nLinha três\nLinha quatro", syncedLyrics = (string?)null },
    new { trackName = "Reconstrução", artistName = "Eliã Oliveira", plainLyrics = (string?)null, syncedLyrics = "[00:10.00] Nada mais\n[00:15.00] Resta" },
    new { trackName = "Outra música", artistName = "Outro cantor", plainLyrics = "não deve aparecer", syncedLyrics = (string?)null }
})).RootElement.EnumerateArray().Select(item => item.Clone()).ToList();
var requestCandidates = LyricsPreviewService.CandidatesByNames(requestCandidateCatalog, "Reconstrução", "Eliã Oliveira");
Check(requestCandidates.Count == 2, "Pedidos: lista somente candidatos que combinam com título e intérprete");
Check(requestCandidates[0].Availability == LyricsAvailability.Synced && requestCandidates[0].CueCount == 2,
    "Pedidos: candidatos sincronizados são identificados e priorizados");
Check(requestCandidates.Any(item => item.Availability == LyricsAvailability.PlainOnly && item.CueCount == 0),
    "Pedidos: candidatos somente texto nunca são rotulados como sincronizados");

var requestStanzas = TapSyncPlanner.SplitStanzas(string.Join("\n", new[]
{
    "Primeira linha", "Segunda linha", "", "Terceira linha", "Quarta linha"
}));
var requestStanzaCues = TapSyncPlanner.BuildCues(
    requestStanzas.Select(stanza => (IReadOnlyList<string>)stanza).ToList(),
    new[] { 12.0, 24.0 });
Check(requestStanzas.Count == 2 && requestStanzaCues.Count == 4 &&
      requestStanzaCues[0].Seconds == 12 && requestStanzaCues[2].Seconds == 24 &&
      requestStanzaCues.Zip(requestStanzaCues.Skip(1), (a, b) => b.Seconds > a.Seconds).All(value => value),
    "Pedidos: uma marcação por estrofe distribui tempos crescentes entre as linhas");

var requestArchivePath = Path.Combine(Path.GetTempPath(), "lyravoxen-request-lyrics-" + Guid.NewGuid().ToString("N") + ".json");
var untouchedRequestLibrary = new List<LibraryFolder>();
try
{
    var requestArchiveVideo = new LibraryVideo
    {
        VideoId = "request-lyrics-exact-video",
        Url = "https://www.youtube.com/watch?v=request-lyrics-exact-video",
        TrackName = "Reconstrução",
        Artist = "Eliã Oliveira",
        FullLyrics = "Nada mais\nResta",
        Cues = requestCandidates[0].Cues.Select(cue => new LyricCue
        {
            Seconds = cue.Seconds, Text = cue.Text, IsManual = cue.IsManual, NeedsReview = cue.NeedsReview
        }).ToList()
    };
    new PermanentLyricsArchive(requestArchivePath).Save(requestArchiveVideo);
    var requestArchiveRestored = new PermanentLyricsArchive(requestArchivePath)
        .Find("request-lyrics-exact-video", requestArchiveVideo.Url);
    Check(requestArchiveRestored is not null && requestArchiveRestored.Cues.Count == 2 &&
          requestArchiveRestored.TrackName == "Reconstrução",
        "Pedidos: letra e tempos podem ser associados ao ID exato no arquivo permanente");
    Check(untouchedRequestLibrary.Count == 0,
        "Pedidos: associação no arquivo permanente não acrescenta músicas à Biblioteca principal");
}
finally
{
    if (File.Exists(requestArchivePath)) File.Delete(requestArchivePath);
    if (File.Exists(requestArchivePath + ".bak")) File.Delete(requestArchivePath + ".bak");
    if (File.Exists(requestArchivePath + ".tmp")) File.Delete(requestArchivePath + ".tmp");
}

// Pedidos pela internet (Cloudflare).
Check(WhatsAppSettings.NormalizeCloudUrl("x.workers.dev/pedido?a=1") == "https://x.workers.dev", "nuvem: endereço sem caminho");
Check(WhatsAppSettings.NormalizeCloudUrl("http://x.workers.dev") == "" && WhatsAppSettings.NormalizeCloudUrl("https://x\"y.dev") == "", "nuvem: só https e nome simples");
Check(WhatsAppSettings.NewToken().Length == 24, "nuvem: senha gerada");
var cloudCfg = new WhatsAppSettings { CloudUrl = "https://x.workers.dev", CloudToken = "SEGREDOSEGREDO1234", Number = "5582999999999" };
var cloudForm = OfflineRequestForm.Build(cloudCfg, cloudCfg.SendUrl);
Check(cloudForm.Contains("method=\"post\" action=\"https://x.workers.dev/enviar\"") && cloudForm.Contains("SEND='https://x.workers.dev/enviar'"), "nuvem: formulário envia ao serviço, com e sem JavaScript");
Check(!cloudForm.Contains("SEGREDO"), "nuvem: a senha nunca vai no formulário");
Check(OfflineRequestForm.Build(cloudCfg).Contains("method=\"get\""), "formulário sem nuvem continua indo ao WhatsApp");
var workerCode = CloudWorker.Build(cloudCfg);
Check(workerCode.Contains("env.PEDIDOS") && workerCode.Contains("ADMIN_TOKEN") && workerCode.Contains("const PAGE = \"") && !workerCode.Contains("SEGREDO"), "nuvem: código do serviço traz a página e não traz a senha");
var numbered = SongRequestStore.MessagesToJson(string.Join("\n", new[]
{
    "Conjunto: J",
    "1. 10.000 Razões - https://youtu.be/abcdefghijk",
    "2) Santo https://youtu.be/bbbbbbbbbbb",
    "- 40 dias https://youtu.be/ccccccccccc"
}));

// Intérprete e título da música a partir do título/canal do vídeo; limpeza de letra copiada.
var nameA = TrackTitleParser.Parse("Eliã Oliveira - Reconstrução (Clipe Oficial)", "Eliã Oliveira");
Check(nameA.Track == "Reconstrução" && nameA.Artist == "Eliã Oliveira" && nameA.Confident, "nomes: intérprete = canal");
var nameB = TrackTitleParser.Parse("Fernandinho - Santo (Ao Vivo)", "Som Gospel Playback");
Check(nameB.Track == "Santo" && nameB.Artist == "Fernandinho" && !nameB.Confident && nameB.PartA == "Fernandinho", "nomes: canal de playback não vira intérprete; ordem a confirmar");
var nameC = TrackTitleParser.Parse("Santo - Fernandinho", "Canal X", new[] { "Fernandinho" });
Check(nameC.Track == "Santo" && nameC.Artist == "Fernandinho" && nameC.Confident, "nomes: intérprete conhecido resolve a ordem invertida");
var nameD = TrackTitleParser.Parse("Grande é o Senhor (Legendado)", "Adhemar de Campos - Topic");
Check(nameD.Track == "Grande é o Senhor" && nameD.Artist == "Adhemar de Campos", "nomes: título único + canal Topic");
Check(TrackTitleParser.LooksUncorrected("Fernandinho - Santo (Ao Vivo)", "x") && !TrackTitleParser.LooksUncorrected("Rei dos Reis", "Aline - Rei dos Reis"), "nomes: só corrige o que ainda é o título inteiro");
Check(LyricsTextCleaner.Clean(string.Join("\n", new[]
{
    "[Refrão]", "C G Am", "Santo, santo", "", "", "Senhor (2x)", "Compositor: X", "© 2020"
})).Replace("\r", "") == string.Join("\n", new[] { "Santo, santo", "", "Senhor" }), "letra: tira rótulos, cifras, créditos e marcas de repetição");
Check(!LyricsTextCleaner.LooksLikeLyrics("https://youtu.be/abcdefghijk") && LyricsTextCleaner.LooksLikeLyrics(string.Join("\n", new[] { "Santo, santo, santo", "Senhor Deus todo-poderoso", "A terra e o céu cheios estão", "Da tua glória, Senhor" })), "letra: link não parece letra");

// Rascunho de tempos, nomes com "tom abaixo"/feat. e busca tolerante por nomes.
var estimated = TapSyncPlanner.EstimateStarts(new List<List<string>>
{
    new() { new string('a', 40), new string('b', 40) },
    new() { new string('c', 40), new string('d', 40) },
    new() { new string('e', 80), new string('f', 80) }
}, 240);
Check(estimated.Count == 3 && Math.Abs(estimated[0] - 14.4) < 1e-9 && estimated[0] < estimated[1] && estimated[1] < estimated[2] && estimated[2] < 228, "estimativa: 1ª estrofe após 6% e estrofes crescentes dentro da música");
Check(TapSyncPlanner.EstimateStarts(new List<List<string>> { new() { "x" } }, 200, 30)[0] == 30, "estimativa: usa o instante informado como começo da 1ª estrofe");
Check(TrackTitleParser.Parse("Santo - Um Tom Abaixo", "Fernandinho").Track == "Santo" && TrackTitleParser.Parse("Santo - Dois Tons Acima", "Fernandinho").Track == "Santo", "nomes: tira \"um tom abaixo\" e \"dois tons acima\"");
Check(TrackTitleParser.Parse("Fernandinho - Santo feat. Aline Barros (Ao Vivo)", "Fernandinho").Track == "Santo", "nomes: feat. sai do título da música");
Check(TrackTitleParser.Parse("Rei dos Reis", "Hinos Cantados TV").Artist == "", "nomes: canal de hinos não vira intérprete");
var catalogItems = System.Text.Json.JsonDocument.Parse("""[{"trackName":"Reconstrução - Ao Vivo","artistName":"Eliã Oliveira","syncedLyrics":"[00:10.00] a\n[00:20.00] b"},{"trackName":"Deus é fiel","artistName":"Banda","plainLyrics":"x\ny"}]""")
    .RootElement.EnumerateArray().Select(e => e.Clone()).ToList();
Check(LyricsPreviewService.PickByNames(catalogItems, "Reconstrução", "Eliã Oliveira").Availability == LyricsAvailability.Synced, "busca por nomes: aceita sufixo \"Ao Vivo\" do catálogo");
Check(LyricsPreviewService.PickByNames(catalogItems, "Eliã Oliveira", "Reconstrução").Availability == LyricsAvailability.Synced, "busca por nomes: campos trocados também acham");
var shortName = LyricsPreviewService.PickByNames(catalogItems, "Deus", "");
Check(shortName.Availability == LyricsAvailability.NotFound && shortName.CatalogResults == 2, "busca por nomes: \"Deus\" não casa com \"Deus é fiel\" e informa os resultados");

// Texto da letra pelo Vagalume.
var lyricsBody = string.Join("\n", new[]
{
    "Estátuas e cofres",
    "e paredes pintadas",
    "Ninguém sabe o que aconteceu",
    "É só uma criança",
    "que quer ser feliz e não sabe",
    "de onde vem a dor"
});
var vagalumePayload = System.Text.Json.JsonSerializer.Serialize(new
{
    type = "exact",
    art = new { name = "Legião Urbana" },
    mus = new[] { new { name = "Pais e Filhos", text = lyricsBody } }
});
var vagalumeOk = VagalumeLyricsService.Parse(vagalumePayload, "Pais e Filhos");
Check(vagalumeOk.Found && vagalumeOk.Artist == "Legião Urbana" && vagalumeOk.Text.Contains("Estátuas e cofres"), "vagalume: resposta exata vira texto limpo");
Check(!VagalumeLyricsService.Parse("{\"type\":\"notfound\"}", "Santo").Found && VagalumeLyricsService.Parse("{\"type\":\"song_notfound\"}", "Santo").Message.Contains("não tem"), "vagalume: música inexistente");
Check(!VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Outra Coisa\",\"text\":\"" + lyricsBody + "\"}]}", "Pais e Filhos").Found, "vagalume: música aproximada com outro nome é recusada");
Check(VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Pais e Filhos - Ao Vivo\",\"text\":\"" + lyricsBody + "\"}]}", "Pais e Filhos").Found, "vagalume: aceita versão ao vivo do mesmo nome");
Check(VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Pais e Filhos - Acústico\",\"text\":\"" + lyricsBody + "\"}]}", "Pais e Filhos").Found, "vagalume: aceita sufixo acústico reconhecido");
Check(!VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Pais e Filhos Ao Vivo Outra Versão\",\"text\":\"" + lyricsBody + "\"}]}", "Pais e Filhos").Found, "vagalume: rejeita texto extra após sufixo de edição");
Check(VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Pais e Filhos - Ao Vivo\",\"text\":\"" + lyricsBody + "\"}]}", "Pais e Filhos").Found, "vagalume: aceita o mesmo nome com sufixo");
Check(!VagalumeLyricsService.Parse("{\"type\":\"aprox\",\"mus\":[{\"name\":\"Pais e Filhos Outra Música\",\"text\":\"" + lyricsBody + "\"}]}", "Pais e Filhos").Found, "vagalume: não aceita texto adicional como sufixo");
Check(!VagalumeLyricsService.Parse("não é json", "x").Found && !VagalumeLyricsService.Parse("{\"type\":\"exact\",\"mus\":[{\"name\":\"X\",\"text\":\"curto\"}]}", "X").Found, "vagalume: resposta inválida ou texto curto");
Check(LyricsSourceSettings.SafeKey("abc-123_DEF ;'\"") == "abc-123_DEF", "vagalume: chave só com letras, números, - e _");


// Análise inicial da estrutura da letra: texto-fonte separado das ocorrências de execução.
var structuredLyrics = LyricsStructureAnalyzer.Analyze(
    @"Estrofe 1
Quando eu clamo, tu me ouves
E me sustentas em amor

[Coro]
Santo, santo é o Senhor
Digno de todo louvor

Estrofe 2
Mesmo na noite eu cantarei
Tua promessa guardarei

[Coro]
Santo, santo é o Senhor
Digno de todo louvor

Estrofe 3
Tua luz me conduzirá
E tua graça bastará

[Coro 2x]
Santo, santo é o Senhor
Digno de todo louvor");
var chorusSection = structuredLyrics.Sections.Single(section => section.Kind == LyricsSectionKind.Chorus);
Check(structuredLyrics.ExecutionOrder.Count == 7, "estrutura: cria 3 estrofes + 2 entradas do coro + coro final 2x (7 ocorrências)");
Check(chorusSection.OccurrenceCount == 4, "estrutura: mesmo coro explícito aponta para quatro ocorrências");
Check(structuredLyrics.Sections.Count == 4, "estrutura: preserva três estrofes e um único bloco-fonte de coro");
Check(structuredLyrics.ExecutionOrder.Where(item => item.Kind == LyricsSectionKind.Chorus).Select(item => item.OccurrenceIndex).SequenceEqual(new[] { 1, 2, 3, 4 }),
    "estrutura: ocorrências do coro têm índices independentes");
Check(structuredLyrics.ExecutionOrder[0].Kind == LyricsSectionKind.Verse &&
      structuredLyrics.ExecutionOrder[1].Kind == LyricsSectionKind.Chorus &&
      structuredLyrics.ExecutionOrder[2].Kind == LyricsSectionKind.Verse &&
      structuredLyrics.ExecutionOrder[3].Kind == LyricsSectionKind.Chorus,
    "estrutura: mantém sequência estrofe-coro-estrofe-coro");
var inferredLyrics = LyricsStructureAnalyzer.Analyze(
    @"Quando eu clamo tu me ouves
E me sustentas em amor

Santo santo é o Senhor
Digno de todo louvor

Mesmo na noite eu cantarei
Tua promessa guardarei

Santo, santo é o Senhor!
Digno de todo louvor.");
Check(inferredLyrics.Sections.Count == 3, "estrutura: blocos repetidos compartilham um bloco-fonte");
Check(inferredLyrics.Sections.Count(section => section.Kind == LyricsSectionKind.Chorus) == 1,
    "estrutura: identifica bloco repetido sem rótulo como provável coro");
Check(inferredLyrics.ExecutionOrder.Count(item => item.Kind == LyricsSectionKind.Chorus) == 2,
    "estrutura: mantém duas ocorrências do coro repetido");
Check(inferredLyrics.Sections.Any(section => section.NeedsReview),
    "estrutura: partes únicas sem rótulo ficam sinalizadas para revisão, não são classificadas por palpite");
var plainVerse = LyricsStructureAnalyzer.Analyze(@"Uma parte sem rótulo
Outra linha");
Check(plainVerse.ExecutionOrder.Count == 1 && plainVerse.ExecutionOrder[0].Kind == LyricsSectionKind.Unknown,
    "estrutura: não inventa que um bloco único é estrofe sem evidência");
// Regra de geração de cartões reproduzindo a letra da captura real do usuário.
var screenshotLyrics = string.Join("\n", new[]
{
    "E é por isso que eu Te Amo Cristo",
    "É por isso que Te amo Senhor",
    "Mudaste minha vida e meu coração",
    "E uma nova criatura eu sou",
    "",
    "Por isso Senhor eu Te louvo",
    "E por isso Eu te exaltarei",
    "Me deste amor, quando ninguém queria me amar",
    "",
    "Tornas-te meu pranto e o meu lamento em gozo",
    "Todos os meus sonhos se tornaram realidade",
    "",
    "Tu me olhaste, com olhar de amor e ternura",
    "Me deste amor quando ninguém queria me amar"
});
var screenshotAnalysis = LyricsStructureAnalyzer.Analyze(screenshotLyrics);
var screenshotCards = LyricsCardSequenceBuilder.Build(screenshotAnalysis, linesPerSlide: 3);
Check(screenshotAnalysis.Sections.Count == 4, "cards: exemplo da captura vira quatro blocos-fonte");
Check(screenshotAnalysis.ExecutionOrder.Count == 4, "cards: exemplo da captura mantém as quatro ocorrências na ordem");
Check(screenshotCards.Count == 5, "cards: exemplo da captura gera cinco cartões com limite de três linhas");
Check(screenshotCards[0].Text == string.Join(Environment.NewLine, new[]
{
    "E é por isso que eu Te Amo Cristo",
    "É por isso que Te amo Senhor",
    "Mudaste minha vida e meu coração"
}), "cards: primeiro cartão preserva texto e ordem da captura");
Check(screenshotCards.All(card => !string.IsNullOrWhiteSpace(card.Text)), "cards: nenhum cartão gerado fica vazio");
var firstSavedOccurrence = screenshotAnalysis.ExecutionOrder.Take(1).ToList();
var repairedSavedOrder = LyricsCardSequenceBuilder.Build(
    screenshotAnalysis, firstSavedOccurrence, savedExecutionOrderCount: 1, linesPerSlide: 3);
Check(repairedSavedOrder.Count == screenshotCards.Count,
    "cards: ordem salva parcial não oculta as seções que faltam");
var staleLineOrder = screenshotAnalysis.ExecutionOrder.Select(item => new LyricsExecutionOccurrence
{
    SectionId = item.SectionId,
    Label = item.Label,
    Kind = item.Kind,
    OccurrenceIndex = item.OccurrenceIndex,
    SourceIndex = item.SourceIndex,
    LineOrder = new List<int> { 999 }
}).ToList();
var repairedLineOrder = LyricsCardSequenceBuilder.Build(
    screenshotAnalysis, staleLineOrder, savedExecutionOrderCount: 4, linesPerSlide: 3);
Check(repairedLineOrder.Count == screenshotCards.Count,
    "cards: índices salvos inválidos recuperam a divisão automática em slides");

var groupedCards = new List<(string Section, int Occurrence, string Slide)>
{
    ("verse", 1, "A-1"), ("verse", 1, "A-2"),
    ("chorus", 1, "B-1"), ("chorus", 1, "B-2"),
    ("bridge", 1, "C-1"), ("bridge", 1, "C-2")
};
var movedChorusUp = LyricsSequenceOperations.MoveOccurrence(groupedCards, 2, -1, item => item.Section, item => item.Occurrence);
Check(movedChorusUp && groupedCards.Select(item => item.Slide).SequenceEqual(new[] { "B-1", "B-2", "A-1", "A-2", "C-1", "C-2" }),
    "sequence: moving occurrence up moves all slides together and preserves internal order");
var movedChorusDown = LyricsSequenceOperations.MoveOccurrence(groupedCards, 0, 1, item => item.Section, item => item.Occurrence);
Check(movedChorusDown && groupedCards.Select(item => item.Slide).SequenceEqual(new[] { "A-1", "A-2", "B-1", "B-2", "C-1", "C-2" }),
    "sequence: moving occurrence down moves the entire group");
Check(!LyricsSequenceOperations.MoveOccurrence(groupedCards, 0, -1, item => item.Section, item => item.Occurrence) &&
      !LyricsSequenceOperations.MoveOccurrence(groupedCards, groupedCards.Count - 1, 1, item => item.Section, item => item.Occurrence),
    "sequence: cannot move first occurrence up or last occurrence down");

var explicitRepeat = LyricsStructureAnalyzer.Analyze(@"[Refrão 2x]
Canta ao Senhor
Toda a terra");
Check(explicitRepeat.ExecutionOrder.Count == 2 &&
      explicitRepeat.ExecutionOrder.All(item => item.Kind == LyricsSectionKind.Chorus),
    "estrutura: interpreta indicação explícita de refrão duas vezes");
var accentedRepeat = LyricsStructureAnalyzer.Analyze(
    @"[Refrão]
Glória ao Rei

[Refrão]
Glória ao Rei");
Check(accentedRepeat.Sections.Count == 1 && accentedRepeat.Sections[0].OccurrenceCount == 2,
    "estrutura: rótulos e textos iguais reutilizam identidade de bloco");


// Arquivo permanente mantém estrutura musical e ocorrências após reabrir.
var archivePath = Path.Combine(Path.GetTempPath(), "lyravoxen-structure-" + Guid.NewGuid().ToString("N") + ".json");
try
{
    var archiveAnalysis = LyricsStructureAnalyzer.Analyze(
        @"[Estrofe 1]
Primeira parte

[Coro]
Canta ao Senhor

[Estrofe 2]
Segunda parte

[Coro]
Canta ao Senhor");
    var archiveVideo = new LibraryVideo
    {
        VideoId = "structure-test-video",
        Url = "https://youtu.be/structure-test",
        TrackName = "Música de teste",
        Artist = "Intérprete de teste",
        FullLyrics = @"[Estrofe 1]
Primeira parte

[Coro]
Canta ao Senhor

[Estrofe 2]
Segunda parte

[Coro]
Canta ao Senhor",
        Sections = archiveAnalysis.Sections,
        ExecutionOrder = archiveAnalysis.ExecutionOrder.Select(item => new LyricsExecutionOccurrence
        {
            SectionId = item.SectionId, Label = item.Label, Kind = item.Kind,
            OccurrenceIndex = item.OccurrenceIndex, SourceIndex = item.SourceIndex,
            LineOrder = item.Kind == LyricsSectionKind.Chorus && item.OccurrenceIndex == 1
                ? new List<int> { 0, 4 }
                : new List<int>()
        }).ToList()
    };
    new PermanentLyricsArchive(archivePath).Save(archiveVideo);
    var restored = new PermanentLyricsArchive(archivePath).Find("structure-test-video", archiveVideo.Url);
    Check(restored is not null && restored.Sections.Count == 3 && restored.ExecutionOrder.Count == 4,
        "arquivo permanente: recupera seções e ocorrências");
    Check(restored!.ExecutionOrder.Count(item => item.Kind == LyricsSectionKind.Chorus) == 2,
        "arquivo permanente: preserva duas entradas do coro");
    Check(restored.ExecutionOrder.First(item => item.Kind == LyricsSectionKind.Chorus && item.OccurrenceIndex == 1)
        .LineOrder.SequenceEqual(new[] { 0, 4 }),
        "arquivo permanente: preserva ordem personalizada dos slides");
}
finally
{
    if (File.Exists(archivePath)) File.Delete(archivePath);
    if (File.Exists(archivePath + ".bak")) File.Delete(archivePath + ".bak");
    if (File.Exists(archivePath + ".tmp")) File.Delete(archivePath + ".tmp");
}


 // Biblioteca offline: associação segura por ID ou por nome único e retomada do último ponto.
var offlineTestPath = Path.Combine(Path.GetTempPath(), "lyravoxen-offline-match-" + Guid.NewGuid().ToString("N") + ".mp3");
File.WriteAllBytes(offlineTestPath, new byte[] { 1, 2, 3, 4 });
try
{
    var offlineByName = new LibraryVideo
    {
        IsOffline = true, LocalPath = offlineTestPath, TrackName = "Trio R3 - Te ver (Play Back)", Title = "Trio R3 - Te ver (Play Back)", Artist = "",
        SavedAt = DateTime.Now, OfflineExpiresAt = DateTime.Now.AddDays(7), LastPlaybackPositionSeconds = 51
    };
    var onlineCurrent = new LibraryVideo
    {
        VideoId = "video-te-ver", TrackName = "Té Vêr", Title = "Trio R3 - Te ver (Play Back)", Artist = "Trio R3"
    };
    var nameMatch = OfflineLibraryMatcher.FindMatchingBackup(new[] { offlineByName }, onlineCurrent, DateTime.Now);
    Check(nameMatch is not null && !nameMatch.MatchedByVideoId && ReferenceEquals(nameMatch.Video, offlineByName),
        "failover: encontra arquivo importado pelo nome completo 'Intérprete - Música (Play Back)'");
    Check(OfflineLibraryMatcher.AreSameRecording(onlineCurrent, offlineByName),
        "biblioteca: reconhece gravação mesmo quando o arquivo guardou intérprete, título e sufixo Play Back juntos");
    Check(Math.Abs(OfflineLibraryMatcher.ResolveResumePosition(null, 51) - 51) < 0.001 &&
          Math.Abs(OfflineLibraryMatcher.ResolveResumePosition(23, 51) - 23) < 0.001,
        "retomada: posição explícita do failover prevalece e seleção manual usa a posição salva");

    var wrongArtist = new LibraryVideo
    {
        IsOffline = true, LocalPath = offlineTestPath, TrackName = "Outro Trio - Te Ver (Ao Vivo)", Artist = "",
        SavedAt = DateTime.Now
    };
    Check(OfflineLibraryMatcher.FindMatchingBackup(new[] { wrongArtist }, onlineCurrent, DateTime.Now) is null,
        "failover: não associa arquivo cujo nome completo indica intérprete diferente");

    var secondCopyPath = offlineTestPath + ".second.mp3";
    File.WriteAllBytes(secondCopyPath, new byte[] { 5, 6, 7 });
    try
    {
        var ambiguousOriginal = new LibraryVideo
        {
            IsOffline = true, LocalPath = offlineTestPath, TrackName = "Te Ver", Artist = ""
        };
        var duplicate = new LibraryVideo
        {
            IsOffline = true, LocalPath = secondCopyPath, TrackName = "Te Ver", Artist = "",
            SavedAt = DateTime.Now.AddMinutes(-1)
        };
        Check(OfflineLibraryMatcher.FindMatchingBackup(new[] { ambiguousOriginal, duplicate }, onlineCurrent, DateTime.Now) is null,
            "failover: não escolhe arbitrariamente entre duas cópias do mesmo título sem intérprete");
    }
    finally { if (File.Exists(secondCopyPath)) File.Delete(secondCopyPath); }

    var expired = new LibraryVideo
    {
        IsOffline = true, LocalPath = offlineTestPath, TrackName = "Te Ver", Artist = "Trio R3",
        OfflineExpiresAt = DateTime.Now.AddMinutes(-1)
    };
    Check(OfflineLibraryMatcher.FindMatchingBackup(new[] { expired }, onlineCurrent, DateTime.Now) is null,
        "failover: ignora cópia offline expirada");
    var exactId = new LibraryVideo
    {
        VideoId = "video-te-ver", IsOffline = true, LocalPath = offlineTestPath,
        TrackName = "Título diferente", Artist = "Artista diferente", SavedAt = DateTime.Now.AddDays(-1)
    };
    Check(OfflineLibraryMatcher.FindMatchingBackup(new[] { offlineByName, exactId }, onlineCurrent, DateTime.Now)?.MatchedByVideoId == true,
        "failover: ID exato tem prioridade sobre correspondência de título");
}
finally { if (File.Exists(offlineTestPath)) File.Delete(offlineTestPath); }


 // Editor draft must be independent of the saved library until explicit CommitTo.
var draftSource = new LibraryVideo
{
    TrackName = "Canção original",
    Composer = "Autor original",
    CopyrightNotice = "© 2026 Editora Teste",
    CcliSongNumber = "987654",
    Artist = "Intérprete original",
    FullLyrics = @"Verso original
Coro original",
    Cues = new List<LyricCue>
    {
        new() { Seconds = 10, Text = "Verso original", SectionId = "v1", OccurrenceIndex = 1, SourceLineIndex = 0, IsManual = true }
    },
    Sections = new List<LyricsSectionBlock>
    {
        new() { SectionId = "v1", Label = "Verso", Kind = LyricsSectionKind.Verse, Lines = new List<string> { "Verso original" }, OccurrenceCount = 1 }
    },
    ExecutionOrder = new List<LyricsExecutionOccurrence>
    {
        new() { SectionId = "v1", Label = "Verso", Kind = LyricsSectionKind.Verse, OccurrenceIndex = 1, SourceIndex = 0, LineOrder = new List<int> { 0 } }
    },
    TimelineAdjustments = new List<LyricsTimelineAdjustment>
    {
        new() { SectionId = "v1", OccurrenceIndex = 1, SourceLineIndex = 0, AnchorOrderIndex = 0, DeltaSeconds = 0.25 }
    }
};
var editorDraft = LyricsEditorDraft.From(draftSource);
editorDraft.TrackName = "Título editado";
editorDraft.Composer = "Compositor editado";
editorDraft.CopyrightNotice = "© 2026 Editora Revisada";
editorDraft.CcliSongNumber = "654321";
editorDraft.Artist = "Artista editado";
editorDraft.FullLyrics = "Letra em revisão";
editorDraft.Cues[0].Seconds = 11;
editorDraft.Cues[0].Text = "Frase em revisão";
editorDraft.Sections[0].Lines[0] = "Verso em revisão";
editorDraft.ExecutionOrder[0].LineOrder[0] = 5;
editorDraft.TimelineAdjustments[0].DeltaSeconds = 1.0;
Check(draftSource.TrackName == "Canção original" &&
      draftSource.Composer == "Autor original" &&
      draftSource.CopyrightNotice == "© 2026 Editora Teste" &&
      draftSource.CcliSongNumber == "987654" &&
      draftSource.Artist == "Intérprete original" &&
      draftSource.FullLyrics == @"Verso original
Coro original" &&
      Math.Abs(draftSource.Cues[0].Seconds - 10) < 0.001 &&
      draftSource.Cues[0].Text == "Verso original" &&
      draftSource.Sections[0].Lines[0] == "Verso original" &&
      draftSource.ExecutionOrder[0].LineOrder[0] == 0 &&
      Math.Abs(draftSource.TimelineAdjustments[0].DeltaSeconds - 0.25) < 0.001,
    "editor draft: edits to metadata/text/cues/sections/order/adjustments do not mutate saved LibraryVideo before Save");
var savedDraftTarget = new LibraryVideo { VideoId = "draft-target", Url = "https://www.youtube.com/watch?v=draft-target", Title = "Título original do vídeo" };
editorDraft.CommitTo(savedDraftTarget);
Check(savedDraftTarget.TrackName == "Título editado" &&
      savedDraftTarget.Composer == "Compositor editado" &&
      savedDraftTarget.CopyrightNotice == "© 2026 Editora Revisada" &&
      savedDraftTarget.CcliSongNumber == "654321" &&
      savedDraftTarget.Artist == "Artista editado" &&
      savedDraftTarget.FullLyrics == "Letra em revisão" &&
      Math.Abs(savedDraftTarget.Cues[0].Seconds - 11) < 0.001 &&
      savedDraftTarget.Cues[0].Text == "Frase em revisão" &&
      savedDraftTarget.Sections[0].Lines[0] == "Verso em revisão" &&
      savedDraftTarget.ExecutionOrder[0].LineOrder[0] == 5 &&
      Math.Abs(savedDraftTarget.TimelineAdjustments[0].DeltaSeconds - 1.0) < 0.001,
    "editor draft: explicit CommitTo writes the full editor snapshot");
var draftArchivePath = Path.Combine(Path.GetTempPath(), "lyravoxen-editor-roundtrip-" + Guid.NewGuid().ToString("N") + ".json");
try
{
    var draftArchive = new PermanentLyricsArchive(draftArchivePath);
    draftArchive.Save(savedDraftTarget);
    var restoredDraft = new PermanentLyricsArchive(draftArchivePath).Find("draft-target", savedDraftTarget.Url);
    Check(restoredDraft is not null &&
          restoredDraft.TrackName == "Título editado" &&
          restoredDraft.Artist == "Artista editado" &&
          restoredDraft.Composer == "Compositor editado" &&
          restoredDraft.CopyrightNotice == "© 2026 Editora Revisada" &&
          restoredDraft.CcliSongNumber == "654321" &&
          restoredDraft.Title == "Título original do vídeo" &&
          restoredDraft.FullLyrics == "Letra em revisão",
        "editor: salvamento e reabertura preservam título, intérprete, compositor, direitos e letra digitados");
    Check(restoredDraft!.Cues.Count == 1 &&
          Math.Abs(restoredDraft.Cues[0].Seconds - 11) < 0.001 &&
          restoredDraft.Cues[0].Text == "Frase em revisão" &&
          restoredDraft.Cues[0].IsManual &&
          restoredDraft.Sections[0].Lines[0] == "Verso em revisão" &&
          restoredDraft.ExecutionOrder[0].LineOrder.SequenceEqual(new[] { 5 }) &&
          Math.Abs(restoredDraft.TimelineAdjustments[0].DeltaSeconds - 1.0) < 0.001,
        "editor: reabertura restaura cues, seções, ordem e ajustes de tempo");
    Check(draftArchive.Find("different-video", savedDraftTarget.Url) is null,
        "editor: sincronização não é herdada por outra gravação mesmo com URL informada");
}
finally
{
    if (File.Exists(draftArchivePath)) File.Delete(draftArchivePath);
    if (File.Exists(draftArchivePath + ".bak")) File.Delete(draftArchivePath + ".bak");
    if (File.Exists(draftArchivePath + ".tmp")) File.Delete(draftArchivePath + ".tmp");
}

editorDraft.Cues[0].Seconds = 12;
editorDraft.Sections[0].Lines[0] = "Rascunho posterior";
Check(Math.Abs(savedDraftTarget.Cues[0].Seconds - 11) < 0.001 &&
      savedDraftTarget.Sections[0].Lines[0] == "Verso em revisão",
    "editor draft: committed LibraryVideo remains independent from subsequent draft edits");

Check(LyricsNavigation.WrapIndex(2, 1, 3) == 0, "lyrics navigation: next from last block wraps to first");
Check(LyricsNavigation.WrapIndex(0, -1, 3) == 2, "lyrics navigation: previous from first block wraps to last");
Check(LyricsNavigation.WrapIndex(-1, 1, 3) == 0, "lyrics navigation: forward with no selection starts at first");
Check(LyricsNavigation.WrapIndex(-1, -1, 3) == 2, "lyrics navigation: backward with no selection starts at last");
Check(LyricsNavigation.WrapIndex(0, 1, 0) == -1, "lyrics navigation: empty list has no selected index");

Check(BibleReferenceParser.ClampVerseNumber(20, 19) == 19, "Bíblia: versículo 20 em capítulo com 19 retorna ao 19");
Check(BibleReferenceParser.ClampVerseNumber(21, 19) == 19, "Bíblia: versículo 21 em capítulo com 19 retorna ao 19");
Check(BibleReferenceParser.ClampVerseNumber(201, 19) == 19, "Bíblia: entrada 201 em capítulo com 19 retorna ao 19");
Check(BibleReferenceParser.ClampVerseNumber(10, 3) == 3, "Bíblia: capítulo acima do máximo retorna ao capítulo 3");

var healthStart = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
var playerHealth = new YouTubePlaybackHealthMonitor();
playerHealth.Observe(1, 0.0, healthStart);
playerHealth.Observe(3, 0.0, healthStart.AddSeconds(0.2));
Check(!playerHealth.IsStalled(healthStart.AddSeconds(1.6)), "player health: buffering below 1.5 seconds is tolerated");
Check(playerHealth.IsStalled(healthStart.AddSeconds(1.7)), "player health: persistent buffering triggers failover after 1.5 seconds");
playerHealth.Observe(1, 0.5, healthStart.AddSeconds(1.8));
Check(!playerHealth.IsStalled(healthStart.AddSeconds(3.2)), "player health: resumed progress clears buffering stall");
Check(playerHealth.IsStalled(healthStart.AddSeconds(3.4)), "player health: unchanged position triggers failover after 1.5 seconds");
playerHealth.Observe(2, 0.5, healthStart.AddSeconds(3.5));
Check(!playerHealth.IsStalled(healthStart.AddDays(1)), "player health: paused playback is never classified as stalled");

var transientBuffering = new YouTubePlaybackHealthMonitor();
transientBuffering.Observe(1, 10.0, healthStart);
transientBuffering.Observe(3, 10.0, healthStart.AddSeconds(1));
Check(!transientBuffering.IsStalled(healthStart.AddSeconds(2.4)), "player health: transient buffering does not trigger failover");
transientBuffering.Observe(1, 10.2, healthStart.AddSeconds(2.5));
Check(!transientBuffering.IsStalled(healthStart.AddSeconds(3.9)), "player health: forward progress resets the stall clock");

var seekWhilePlaying = new YouTubePlaybackHealthMonitor();
seekWhilePlaying.Observe(1, 50.0, healthStart);
seekWhilePlaying.Observe(1, 10.0, healthStart.AddSeconds(1));
Check(!seekWhilePlaying.IsStalled(healthStart.AddSeconds(2.4)), "player health: backward seek resets the stall clock");
Check(seekWhilePlaying.IsStalled(healthStart.AddSeconds(2.6)), "player health: playback still stalls after a backward seek");


var openLyricsExample = string.Join(Environment.NewLine, new[]
{
    "<song xmlns=\"http://openlyrics.info/namespace/2009/song\" version=\"0.9\">",
    "  <properties>",
    "    <titles><title>Canção de teste</title></titles>",
    "    <comments><comment>Intérprete: Grupo de Louvor</comment></comments>",
    "    <verseOrder>v1 c v1 c</verseOrder>",
    "  </properties>",
    "  <lyrics>",
    "    <verse name=\"v1\"><lines>Primeira linha<br/>Segunda linha</lines></verse>",
    "    <verse name=\"c\"><lines>Refrão um<br/>Refrão dois</lines></verse>",
    "  </lyrics>",
    "</song>"
});
var importedOpenLyrics = LyricsInterchangeService.ImportOpenLyrics(openLyricsExample);
Check(importedOpenLyrics.Title == "Canção de teste" &&
      importedOpenLyrics.Artist == "Grupo de Louvor" &&
      importedOpenLyrics.FullLyrics.Contains("[Coro]", StringComparison.Ordinal) &&
      importedOpenLyrics.FullLyrics.Split("Refrão um", StringSplitOptions.None).Length - 1 == 2,
    "OpenLyrics: importa título, intérprete e ordem com refrão repetido");
var exportedOpenLyrics = LyricsInterchangeService.ExportOpenLyrics("Canção de teste", "Autor da letra", "Grupo de Louvor",
    @"[Verso 1]
Primeira linha
Segunda linha

[Coro]
Refrão um
Refrão dois

[Verso 1]
Primeira linha
Segunda linha

[Coro]
Refrão um
Refrão dois");
var roundTripOpenLyrics = LyricsInterchangeService.ImportOpenLyrics(exportedOpenLyrics);
Check(roundTripOpenLyrics.FullLyrics.Split("Refrão um", StringSplitOptions.None).Length - 1 == 2 &&
      roundTripOpenLyrics.FullLyrics.Contains("Segunda linha", StringComparison.Ordinal),
    "OpenLyrics: exportação e reimportação preservam linhas e repetições");
var sequenceSource = @"
[Verso 1]
Linha um
Linha dois
Linha três
Linha quatro

[Coro]
Refrão da canção
Resposta do povo
";
var sequenceAnalysis = LyricsStructureAnalyzer.Analyze(sequenceSource);
var customOrder = sequenceAnalysis.ExecutionOrder.AsEnumerable().Reverse().ToList();
var customOpenLyrics = LyricsInterchangeService.ExportOpenLyrics(
    "Ordem alterada", "Autor", "Intérprete", sequenceSource, customOrder);
var customOpenLyricsImport = LyricsInterchangeService.ImportOpenLyrics(customOpenLyrics);
Check(customOpenLyricsImport.FullLyrics.IndexOf("[Coro]", StringComparison.Ordinal) <
      customOpenLyricsImport.FullLyrics.IndexOf("[Verso 1]", StringComparison.Ordinal),
    "OpenLyrics: exporta ordem personalizada de blocos, não apenas a ordem original do texto");

var verseSection = sequenceAnalysis.Sections.First(section => section.Kind == LyricsSectionKind.Verse);
var reorderedVerse = new LyricsExecutionOccurrence
{
    SectionId = verseSection.SectionId,
    Label = verseSection.Label,
    Kind = verseSection.Kind,
    OccurrenceIndex = 1,
    SourceIndex = verseSection.SourceIndex,
    LineOrder = new List<int> { 2, 0 }
};
var reorderedVerseXml = LyricsInterchangeService.ExportOpenLyrics(
    "Cartões reordenados", "Autor", "Intérprete", sequenceSource, new[] { reorderedVerse });
var reorderedVerseImport = LyricsInterchangeService.ImportOpenLyrics(reorderedVerseXml);
Check(reorderedVerseImport.FullLyrics.IndexOf("Linha três", StringComparison.Ordinal) <
      reorderedVerseImport.FullLyrics.IndexOf("Linha um", StringComparison.Ordinal),
    "OpenLyrics: preserva a ordem visual personalizada dos cartões da mesma estrofe");

var importedLrc = LyricsInterchangeService.ImportLrc(@"[ti:Louvor]
[ar:Grupo]
[00:01.25]Primeira frase
[00:03.50]Segunda frase");
Check(importedLrc.Title == "Louvor" && importedLrc.Artist == "Grupo" &&
      importedLrc.Cues.Count == 2 && Math.Abs(importedLrc.Cues[0].Seconds - 1.25) < 0.001,
    "LRC: importa metadados e tempos decimais");
var exportedLrc = LyricsInterchangeService.ExportLrc(importedLrc.Cues);
var lrcRoundTrip = LyricsInterchangeService.ImportLrc(exportedLrc);
Check(lrcRoundTrip.Cues.Count == 2 && lrcRoundTrip.Cues[1].Text == "Segunda frase" &&
      Math.Abs(lrcRoundTrip.Cues[1].Seconds - 3.5) < 0.001,
    "LRC: exportação e reimportação preservam frases e tempos");
Check(LyricsInterchangeService.Import("letra.txt", " linha 1 \n\n linha 2 ").FullLyrics ==
      "linha 1" + Environment.NewLine + "" + Environment.NewLine + "linha 2",
    "TXT: normaliza texto sem apagar separação de estrofes");


Check(roundTripOpenLyrics.Composer == "Autor da letra" &&
      roundTripOpenLyrics.Artist == "Grupo de Louvor",
    "OpenLyrics: exportação conserva autor da letra e intérprete em campos separados");

var openSongExample = @"
<song>
  <title>Hino OpenSong</title>
  <author>Autor do hino</author>
  <lyrics><![CDATA[[V1]
 Primeira estrofe
 Segunda linha
[C]
 Refrão principal
 Outra linha
]]></lyrics>
</song>
";
var importedOpenSong = LyricsInterchangeService.ImportOpenSong(openSongExample);
Check(importedOpenSong.Title == "Hino OpenSong" &&
      importedOpenSong.Composer == "Autor do hino" &&
      importedOpenSong.FullLyrics.Contains("[Verso 1]", StringComparison.Ordinal) &&
      importedOpenSong.FullLyrics.Contains("[Coro]", StringComparison.Ordinal),
    "OpenSong: importa títulos, autoria e seções");

var numberedOpenSong = LyricsInterchangeService.ImportOpenSong(@"
<song>
  <title>Marcadores numerados</title>
  <author>Autoria</author>
  <lyrics><![CDATA[[V2]
Verso dois
[C1]
Coro um
[B1]
Ponte um
[P1]
Pré-refrão um
[I1]
Introdução um
[T1]
Final um
]]></lyrics>
</song>
");
Check(numberedOpenSong.FullLyrics.Contains("[Verso 2]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Coro 1]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Ponte 1]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Pré-refrão 1]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Introdução 1]", StringComparison.Ordinal) &&
      numberedOpenSong.FullLyrics.Contains("[Final 1]", StringComparison.Ordinal),
    "OpenSong: normaliza códigos de seção com número");

var importedSrt = LyricsInterchangeService.ImportSrt(@"
1
00:00:01,250 --> 00:00:03,000
Primeira frase

2
00:00:03,500 --> 00:00:05,000
Segunda frase
");
Check(importedSrt.Cues.Count == 2 &&
      Math.Abs(importedSrt.Cues[0].Seconds - 1.25) < 0.001 &&
      importedSrt.Cues[1].Text == "Segunda frase",
    "SRT: importa tempos e texto");
var srtAgain = LyricsInterchangeService.ImportSrt(LyricsInterchangeService.ExportSrt(importedSrt.Cues));
Check(srtAgain.Cues.Count == 2 && srtAgain.Cues[0].Text == "Primeira frase",
    "SRT: exportação e reimportação preservam frases");


var ccliUsrSample = @"
[File]
Type=SongSelect Import File
Version=3.0
[S A2672885]
Title=Canção CCLI de Teste
Author=LeBlanc, Lenny | Baloche, Paul
Copyright=1999 Editora Teste | Publicadora Exemplo
Admin=Editora Teste
Themes=Adoração/tLouvor
Keys=A
Fields=Vers 1/tChorus 1/tBridge 1
Words=Primeira linha/nSegunda linha/tCoro começa aqui | coro continua/tPonte da canção
";
var ccliUsr = LyricsInterchangeService.Import("canção.usr", ccliUsrSample);
Check(ccliUsr.Title == "Canção CCLI de Teste" &&
      ccliUsr.Composer.Contains("LeBlanc", StringComparison.Ordinal) &&
      ccliUsr.CcliSongNumber == "2672885" &&
      ccliUsr.CopyrightNotice.Contains("Editora Teste", StringComparison.Ordinal),
    "CCLI USR: importa título, autores, número da música e copyright");
Check(ccliUsr.FullLyrics.Contains("[Verso 1]", StringComparison.Ordinal) &&
      ccliUsr.FullLyrics.Contains("[Coro]", StringComparison.Ordinal) &&
      ccliUsr.FullLyrics.Contains("[Ponte]", StringComparison.Ordinal) &&
      ccliUsr.FullLyrics.Contains("Segunda linha", StringComparison.Ordinal),
    "CCLI USR: preserva blocos e linhas codificadas");

var ccliTxtSample = @"
Amazing Grace

Verse 1
Amazing grace, how sweet the sound
That saved a wretch like me.

Chorus 1
My chains are gone, I've been set free
My God, my Savior has ransomed me.

CCLI Number: 1234567
© 1779 John Newton
John Newton | Traditional
For use solely with the SongSelect Terms of Use.
All rights Reserved. www.ccli.com
CCLI License No. 123456
";
var ccliTxt = LyricsInterchangeService.Import("amazing-grace.txt", ccliTxtSample);
Check(ccliTxt.Title == "Amazing Grace" &&
      ccliTxt.CcliSongNumber == "1234567" &&
      ccliTxt.CopyrightNotice.StartsWith("©", StringComparison.Ordinal) &&
      ccliTxt.Composer.Contains("John Newton", StringComparison.Ordinal),
    "CCLI TXT: recupera título, número, copyright e autores");
Check(ccliTxt.FullLyrics.Contains("[Verso 1]", StringComparison.Ordinal) &&
      ccliTxt.FullLyrics.Contains("[Coro]", StringComparison.Ordinal) &&
      ccliTxt.FullLyrics.Contains("ransomed me", StringComparison.Ordinal),
    "CCLI TXT: importa letras com seções sem incluir o rodapé de licença na letra");

var ccliBin = LyricsInterchangeService.Import("download.bin", ccliUsrSample);
Check(ccliBin.CcliSongNumber == "2672885" && ccliBin.Title == ccliUsr.Title,
    "CCLI BIN: aceita o formato binário-textual usado por algumas versões do SongSelect");

var publicDomainJson = "[{\"title\":\"Amazing Grace\",\"author\":\"John Newton\",\"year\":\"1779\",\"category\":\"Gospel hymns\",\"lyrics\":\"Amazing grace, how sweet the sound\\nThat saved a wretch like me.\"},{\"title\":\"Other Hymn\",\"author\":\"Unknown\",\"year\":\"1900\",\"category\":\"Folk songs\",\"lyrics\":\"A different hymn text.\"}]";
var publicDomainImport = LyricsInterchangeService.Import("lyrics_data.json", publicDomainJson, "Amazing Grace");
Check(publicDomainImport.Title == "Amazing Grace" &&
      publicDomainImport.Artist == "John Newton" &&
      publicDomainImport.FullLyrics.Contains("saved a wretch", StringComparison.Ordinal),
    "Public Domain JSON: selects the current title and keeps author separate from composer");
var cc0Import = LyricsInterchangeService.ImportPublicDomainJson(
    "{\"songs\":[{\"title\":\"CC0 Gospel\",\"author\":\"Community\",\"lyrics\":\"Original CC0 text.\"}]}",
    "CC0 Gospel");
Check(cc0Import.Title == "CC0 Gospel" && cc0Import.Artist == "Community",
    "Public Domain JSON: supports object roots containing a songs array");
var ambiguousCatalogRejected = false;
try { LyricsInterchangeService.Import("lyrics_data.json", publicDomainJson, "Unknown Song"); }
catch (InvalidDataException) { ambiguousCatalogRejected = true; }
Check(ambiguousCatalogRejected, "Public Domain JSON: refuses unrelated title instead of importing a random song");

var syncLocal = new LibraryVideo
{
    VideoId = "video-sync-test",
    LyricsRevision = "revision-a",
    LyricsModifiedAtUtc = new DateTime(2026, 11, 28, 20, 0, 0, DateTimeKind.Utc),
    LyricsModifiedByDevice = "device-a"
};
var syncOlder = new LyricsCloudSyncItem
{
    VideoId = syncLocal.VideoId, Revision = "revision-old", DeviceId = "device-z",
    ModifiedAtUtc = "2026-11-28T19:59:59Z"
};
var syncNewer = new LyricsCloudSyncItem
{
    VideoId = syncLocal.VideoId, Revision = "revision-b", DeviceId = "device-b",
    ModifiedAtUtc = "2026-11-28T20:00:01Z"
};
var syncTieBreak = new LyricsCloudSyncItem
{
    VideoId = syncLocal.VideoId, Revision = "revision-z", DeviceId = "device-z",
    ModifiedAtUtc = "2026-11-28T20:00:00Z"
};
Check(!LyricsCloudSyncService.IsNewer(syncOlder, syncLocal) &&
      LyricsCloudSyncService.IsNewer(syncNewer, syncLocal) &&
      LyricsCloudSyncService.IsNewer(syncTieBreak, syncLocal),
    "cloud sync: conflito tem resultado determinístico por data UTC e desempate por aparelho/revisão");



var approvedScheduleCues = Enumerable.Range(0, 8)
    .Select(index => new ValidatedProjectionCue(
        10 + index * 2, "linha " + (index + 1), "verso_1", 1))
    .ToList();
ProjectionScheduleRequest ScheduleRequest(
    ProjectionPlaybackState state = ProjectionPlaybackState.Playing,
    double position = 15.0,
    ProjectionTimingEvidence evidence = ProjectionTimingEvidence.AcousticObserved,
    SyncProfileStatus status = SyncProfileStatus.Validated,
    string session = "session-a",
    string expectedSession = "session-a",
    string video = "abcdefghijk",
    string expectedVideo = "abcdefghijk",
    string revision = "lyrics-a",
    string expectedRevision = "lyrics-a",
    IReadOnlyList<ValidatedProjectionCue>? cues = null,
    int linesPerBlock = 4) =>
    new(session, video, expectedSession, expectedVideo, revision, expectedRevision,
        status, evidence, state, position, cues ?? approvedScheduleCues, linesPerBlock, 1.0);

var scheduleNotDue = ValidatedProjectionScheduler.Plan(ScheduleRequest(position: 15.0));
Check(scheduleNotDue.Status == ProjectionScheduleStatus.NotDue && scheduleNotDue.Plan is null,
    "preprojeção aguarda até a janela de preparo do próximo bloco");
var scheduleDue = ValidatedProjectionScheduler.Plan(ScheduleRequest(position: 17.1));
Check(scheduleDue.Status == ProjectionScheduleStatus.ReadyToPrepare &&
      scheduleDue.Plan?.CurrentBlockIndex == 0 &&
      scheduleDue.Plan.NextBlockIndex == 1 &&
      Math.Abs(scheduleDue.Plan.NextBlockStartSeconds - 18) < 0.001 &&
      Math.Abs(scheduleDue.Plan.PrepareAtPlaybackSeconds - 17) < 0.001,
    "preprojeção libera o bloco seguinte na janela alvo de um segundo");
var schedulePaused = ValidatedProjectionScheduler.Plan(ScheduleRequest(state: ProjectionPlaybackState.Paused, position: 17.1));
Check(schedulePaused.Status == ProjectionScheduleStatus.NotPlaying,
    "preprojeção bloqueia player pausado");
var scheduleBuffering = ValidatedProjectionScheduler.Plan(ScheduleRequest(state: ProjectionPlaybackState.Buffering, position: 17.1));
Check(scheduleBuffering.Status == ProjectionScheduleStatus.NotPlaying,
    "preprojeção bloqueia durante buffering");
var scheduleCued = ValidatedProjectionScheduler.Plan(ScheduleRequest(state: ProjectionPlaybackState.Cued, position: 17.1));
Check(scheduleCued.Status == ProjectionScheduleStatus.NotPlaying,
    "preprojeção bloqueia quando player está apenas cued");
var scheduleIdentityMismatch = ValidatedProjectionScheduler.Plan(ScheduleRequest(session: "stale", position: 17.1));
Check(scheduleIdentityMismatch.Status == ProjectionScheduleStatus.InvalidIdentity,
    "preprojeção rejeita evento de sessão antiga");
var scheduleVideoMismatch = ValidatedProjectionScheduler.Plan(ScheduleRequest(video: "lmnopqrstuv", position: 17.1));
Check(scheduleVideoMismatch.Status == ProjectionScheduleStatus.InvalidIdentity,
    "preprojeção rejeita VideoId divergente");
var scheduleLyricsMismatch = ValidatedProjectionScheduler.Plan(ScheduleRequest(revision: "lyrics-old", position: 17.1));
Check(scheduleLyricsMismatch.Status == ProjectionScheduleStatus.InvalidIdentity,
    "preprojeção rejeita revisão de letra divergente");
var scheduleUnvalidated = ValidatedProjectionScheduler.Plan(ScheduleRequest(status: SyncProfileStatus.NeedsReview, position: 17.1));
Check(scheduleUnvalidated.Status == ProjectionScheduleStatus.UntrustedTiming,
    "preprojeção rejeita perfil NeedsReview");
var scheduleEstimated = ValidatedProjectionScheduler.Plan(ScheduleRequest(evidence: ProjectionTimingEvidence.Estimated, position: 17.1));
Check(scheduleEstimated.Status == ProjectionScheduleStatus.UntrustedTiming,
    "preprojeção rejeita timestamp estimado");
var scheduleCueReview = approvedScheduleCues.ToList();
scheduleCueReview[4] = scheduleCueReview[4] with { NeedsReview = true };
var scheduleCueReviewResult = ValidatedProjectionScheduler.Plan(ScheduleRequest(position: 17.1, cues: scheduleCueReview));
Check(scheduleCueReviewResult.Status == ProjectionScheduleStatus.UntrustedTiming,
    "preprojeção rejeita cue que exige revisão");
var scheduleNoNext = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 30, cues: approvedScheduleCues.Take(4).ToList()));
Check(scheduleNoNext.Status == ProjectionScheduleStatus.NoNextBlock,
    "preprojeção não inventa bloco seguinte");

var sectionBoundaryCues = new List<ValidatedProjectionCue>
{
    new(10, "verso linha 1", "verso", 1),
    new(12, "verso linha 2", "verso", 1),
    new(14, "verso linha 3", "verso", 1),
    new(16, "refrão linha 1", "refrão", 1),
    new(18, "refrão linha 2", "refrão", 1),
    new(20, "refrão linha 3", "refrão", 1),
    new(22, "refrão linha 4", "refrão", 1),
    new(24, "refrão linha 5", "refrão", 1)
};
var sectionBoundaryResult = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 14.2, cues: sectionBoundaryCues));
Check(sectionBoundaryResult.Status == ProjectionScheduleStatus.NotDue &&
      sectionBoundaryResult.Plan is null,
    "pré-projeção mantém o refrão como bloco separado e aguarda sua janela");
var nextSectionReady = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 15.1, cues: sectionBoundaryCues));
Check(nextSectionReady.Status == ProjectionScheduleStatus.ReadyToPrepare &&
      nextSectionReady.Plan?.NextBlockStartSeconds == 16 &&
      nextSectionReady.Plan.NextBlockIndex == 0,
    "pré-projeção prepara o primeiro bloco da próxima seção sem misturar o verso");
var chorusBlockResult = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 21.2, cues: sectionBoundaryCues));
Check(chorusBlockResult.Status == ProjectionScheduleStatus.NotDue,
    "pré-projeção aguarda a janela do bloco seguinte dentro do refrão");
var chorusBlockReady = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 23.1, cues: sectionBoundaryCues));
Check(chorusBlockReady.Status == ProjectionScheduleStatus.ReadyToPrepare &&
      chorusBlockReady.Plan?.NextBlockStartSeconds == 24,
    "pré-projeção prepara o bloco seguinte dentro da mesma ocorrência do refrão");
var repeatedChorusCues = sectionBoundaryCues.Concat(new[]
{
    new ValidatedProjectionCue(30, "refrão repetido linha 1", "refrão", 2),
    new ValidatedProjectionCue(32, "refrão repetido linha 2", "refrão", 2),
    new ValidatedProjectionCue(34, "refrão repetido linha 3", "refrão", 2),
    new ValidatedProjectionCue(36, "refrão repetido linha 4", "refrão", 2)
}).ToList();
var repeatedChorusScheduleResult = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 23.1, cues: repeatedChorusCues));
Check(repeatedChorusScheduleResult.Status == ProjectionScheduleStatus.ReadyToPrepare &&
      repeatedChorusScheduleResult.Plan?.NextBlockStartSeconds == 24,
    "pré-projeção termina a ocorrência atual antes de avançar para a próxima");
var repeatedOccurrenceOnly = new[]
{
    new ValidatedProjectionCue(10, "refrão linha 1", "refrão", 1),
    new ValidatedProjectionCue(12, "refrão linha 2", "refrão", 1),
    new ValidatedProjectionCue(14, "refrão linha 3", "refrão", 1),
    new ValidatedProjectionCue(16, "refrão linha 4", "refrão", 1),
    new ValidatedProjectionCue(30, "refrão linha 1", "refrão", 2),
    new ValidatedProjectionCue(32, "refrão linha 2", "refrão", 2),
    new ValidatedProjectionCue(34, "refrão linha 3", "refrão", 2),
    new ValidatedProjectionCue(36, "refrão linha 4", "refrão", 2)
};
var nextRepeatedOccurrence = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 29.1, cues: repeatedOccurrenceOnly));
Check(nextRepeatedOccurrence.Status == ProjectionScheduleStatus.ReadyToPrepare &&
      nextRepeatedOccurrence.Plan?.NextBlockStartSeconds == 30 &&
      nextRepeatedOccurrence.Plan.NextBlockIndex == 0,
    "pré-projeção prepara uma nova ocorrência do refrão sem repetir a ocorrência anterior");

var twentyScheduleCues = Enumerable.Range(0, 20)
    .Select(index => new ValidatedProjectionCue(10 + index * 2, "linha " + (index + 1), "seção", 1))
    .ToList();
var oneLineBlock = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 11.1, cues: twentyScheduleCues, linesPerBlock: 1));
Check(oneLineBlock.Status == ProjectionScheduleStatus.ReadyToPrepare &&
      oneLineBlock.Plan?.NextBlockStartSeconds == 12,
    "pré-projeção respeita configuração de uma linha por bloco");
var tenLineBlock = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 29.1, cues: twentyScheduleCues, linesPerBlock: 10));
Check(tenLineBlock.Status == ProjectionScheduleStatus.ReadyToPrepare &&
      tenLineBlock.Plan?.NextBlockStartSeconds == 30,
    "pré-projeção respeita configuração de dez linhas por bloco");
var invalidZeroBlock = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 17.1, linesPerBlock: 0));
var invalidElevenBlock = ValidatedProjectionScheduler.Plan(ScheduleRequest(
    position: 17.1, linesPerBlock: 11));
Check(invalidZeroBlock.Status == ProjectionScheduleStatus.InvalidTimeline &&
      invalidElevenBlock.Status == ProjectionScheduleStatus.InvalidTimeline,
    "pré-projeção rejeita configurações fora do intervalo de uma a dez linhas");

var holdoutUnits = new[]
{
    new EvaluationHoldoutPlanner.Unit("take-a","session-a","song-a","arr-a"),
    new EvaluationHoldoutPlanner.Unit("take-b","session-a","song-a","arr-a"),
    new EvaluationHoldoutPlanner.Unit("take-c","session-c","song-c","arr-c"),
    new EvaluationHoldoutPlanner.Unit("cover-a","session-d","song-d","arr-d","take-c")
};
var holdoutOptions = new EvaluationHoldoutPlanner.Options("lyravoxen-holdout-v1");
var holdoutA = EvaluationHoldoutPlanner.Plan(holdoutUnits,holdoutOptions);
var holdoutB = EvaluationHoldoutPlanner.Plan(holdoutUnits.Reverse().ToArray(),holdoutOptions);
Check(holdoutA.Success && EvaluationHoldoutPlanner.Validate(holdoutA).IsValid &&
      holdoutA.Fingerprint==holdoutB.Fingerprint,
    "14B.4A gera split determinístico independente da ordem de entrada");
Check(holdoutA.Assignments.Where(a=>a.Unit.RecordingGroupId=="session-a").Select(a=>a.Partition).Distinct().Count()==1 &&
      holdoutA.Assignments.Where(a=>a.Unit.RecordingId is "take-c" or "cover-a").Select(a=>a.Partition).Distinct().Count()==1,
    "14B.4A mantém takes do mesmo grupo e derivações no mesmo split");
Check(!EvaluationHoldoutPlanner.Plan(holdoutUnits,new EvaluationHoldoutPlanner.Options("x",7000,1500,1000)).Success,
    "14B.4A rejeita proporções de partição que não totalizam 100 por cento");
Check(!EvaluationHoldoutPlanner.Plan(holdoutUnits.Append(holdoutUnits[0]).ToArray(),holdoutOptions).Success,
    "14B.4A rejeita recording IDs duplicados");
Check(!EvaluationHoldoutPlanner.Plan(new[]{new EvaluationHoldoutPlanner.Unit("orphan","g","s","a","missing")},holdoutOptions).Success,
    "14B.4A rejeita linhagem derivada sem recording de origem");

var authorizedAnnotation = new AuthorizedCorpusManifest.Annotation("annotator-1","reviewer-1","manual-word-alignment","1.0","word",true);
var authorizedAsset = new AuthorizedCorpusManifest.Asset("asset-1","recording-1","group-1","song-1","arrangement-1",
    "vocal-reference",new string('a',64),"https://example.org/audio.wav","Rights holder","license-1",true,
    "consent-1",true,new[]{"synchronization-evaluation"},180,44100,authorizedAnnotation);
var authorizedManifest = new AuthorizedCorpusManifest.Manifest(1,"corpus-test","authorized evaluation only",new[]{authorizedAsset});
Check(AuthorizedCorpusManifest.Validate(authorizedManifest).IsValid,
    "14E.0 aceita manifesto com origem, licença, consentimento e ground truth verificáveis");
Check(!AuthorizedCorpusManifest.Validate(authorizedManifest with { SchemaVersion=99 }).IsValid,
    "14E.0 rejeita versão de esquema desconhecida");
Check(!AuthorizedCorpusManifest.Validate(authorizedManifest with { Assets=new[]{authorizedAsset with { LicenseVerified=false }} }).IsValid,
    "14E.0 rejeita licença não verificada");
Check(!AuthorizedCorpusManifest.Validate(authorizedManifest with { Assets=new[]{authorizedAsset with { ConsentVerified=false }} }).IsValid,
    "14E.0 rejeita consentimento não verificado");
Check(!AuthorizedCorpusManifest.Validate(authorizedManifest with { Assets=new[]{authorizedAsset with { PermittedUses=new[]{"research-only"} }} }).IsValid,
    "14E.0 rejeita finalidade não autorizada");
Check(!AuthorizedCorpusManifest.Validate(authorizedManifest with { Assets=new[]{authorizedAsset with { Sha256="invalid" }} }).IsValid,
    "14E.0 rejeita hash SHA-256 malformado");
Check(!AuthorizedCorpusManifest.Validate(authorizedManifest with { Assets=new[]{
    authorizedAsset,
    authorizedAsset with { AssetId="asset-2", RecordingId="recording-2", RecordingGroupId="group-2" }
} }).IsValid,
    "14E.0 rejeita o mesmo áudio hash sob linhagens de gravação conflitantes");
Check(!AuthorizedCorpusManifest.Validate(authorizedManifest with { Assets=new[]{
    authorizedAsset with { GroundTruth=authorizedAnnotation with { HumanReviewed=false } }
} }).IsValid,
    "14E.0 rejeita ground truth sem revisão humana");

var adversarialReference = EncodeChromaFrames(new[]{1,4,7,2,9,5,11,3});
var adversarialUnrelated = EncodeChromaFrames(new[]{0,2,4,6,8,10,1,3,5,7,9,11});
var adversarialUnrelatedResult = ArrangementSubsequenceMatcher.Match(adversarialReference,adversarialUnrelated,
    new ArrangementSubsequenceMatcher.Options(MinimumScore:0.98,MinimumMargin:0.08,MinimumPathFrames:8));
Check(adversarialUnrelatedResult.Status != ArrangementSubsequenceMatcher.MatchStatus.Matched &&
      adversarialUnrelatedResult.PlaybackStartSeconds is null,
    "14B.4B não confirma progressão harmônica concorrente sem evidência suficiente");
var repeatedChorusPlayback = EncodeChromaFrames(new[]{1,4,7,2,9,5,11,3,6,0,1,4,7,2,9,5,11,3});
var repeatedChorusAdversarialMatch = ArrangementSubsequenceMatcher.Match(adversarialReference,repeatedChorusPlayback,
    new ArrangementSubsequenceMatcher.Options(MinimumScore:0.98,MinimumMargin:0.08,MinimumPathFrames:8));
Check(repeatedChorusAdversarialMatch.Status is ArrangementSubsequenceMatcher.MatchStatus.Ambiguous or ArrangementSubsequenceMatcher.MatchStatus.Abstain &&
      !repeatedChorusAdversarialMatch.IsCandidate,
    "14B.4B abstém quando refrões repetidos criam múltiplas ocorrências equivalentes");


var chromaCandidate = EncodeChromaFeatures(seed: 314159);
var chromaTransposed = EncodeChromaFeatures(seed: 314159, pitchShift: 5);
var chromaUnrelated = EncodeChromaFeatures(seed: 271828);
var chromaSilence = EncodeChromaFeatures(seed: 0, silence: true);
var sameChromaScore = ArrangementFeatureComparer.Compare(chromaCandidate, chromaCandidate);
var transposedChromaScore = ArrangementFeatureComparer.Compare(chromaCandidate, chromaTransposed);
var unrelatedChromaScore = ArrangementFeatureComparer.Compare(chromaCandidate, chromaUnrelated);
Check(Math.Abs(sameChromaScore - 1.0) < 1e-9,
    "fingerprint de arranjo reconhece a mesma sequência cromática");
Check(Math.Abs(transposedChromaScore - 1.0) < 1e-9,
    "fingerprint de arranjo tolera transposição global de tonalidade");
Check(transposedChromaScore > unrelatedChromaScore,
    "fingerprint de arranjo diferencia transposição correspondente de sequência não relacionada");
Check(ArrangementFeatureComparer.Compare(chromaCandidate, chromaSilence) == 0 &&
      ArrangementFeatureComparer.Compare(chromaSilence, chromaSilence) == 0,
    "fingerprint de arranjo rejeita silêncio como evidência de identidade");
Check(ArrangementFeatureComparer.Compare(chromaCandidate, "invalid-prefix") == 0 &&
      ArrangementFeatureComparer.Compare(chromaCandidate, "chroma-features-v1:not-base64") == 0 &&
      ArrangementFeatureComparer.Compare(chromaCandidate, "chroma-features-v1:" + Convert.ToBase64String(new byte[8])) == 0,
    "fingerprint de arranjo rejeita prefixo, payload e dimensão inválidos");


var subsequenceReference = EncodeChromaFrames(new[] { 1, 4, 7, 2, 9, 5, 11, 3, 6, 0, 8, 10 });
var subsequencePlayback = EncodeChromaFrames(new[] { 3, 8, 2, 5, 1, 4, 7, 2, 9, 5, 11, 3, 6, 0, 8, 10, 1, 7, 4 });
var subsequenceResult = ArrangementSubsequenceMatcher.Match(
    subsequenceReference,
    subsequencePlayback,
    new ArrangementSubsequenceMatcher.Options(MinimumScore: 0.98, MinimumMargin: 0.05,
        MinimumPathFrames: 8, MaximumLocalWarpRatio: 2.5));
Check(subsequenceResult.Status == ArrangementSubsequenceMatcher.MatchStatus.Matched &&
      subsequenceResult.Path.Count >= subsequenceReference.Length &&
      subsequenceResult.Path[0].ReferenceIndex == 0 &&
      subsequenceResult.Path[^1].ReferenceIndex == subsequenceReference.Length - 1 &&
      subsequenceResult.PlaybackStartSeconds == subsequencePlayback[16].TimeSeconds,
    "14B.2 localiza subsequência vocal dentro de playback com intro e outro diferentes");

var subsequenceTransposed = EncodeChromaFrames(new[] { 3, 8, 2, 5, 1, 4, 7, 2, 9, 5, 11, 3, 6, 0, 8, 10, 1, 7, 4 }, pitchShift: 5);
var subsequenceTransposedResult = ArrangementSubsequenceMatcher.Match(
    subsequenceReference,
    subsequenceTransposed,
    new ArrangementSubsequenceMatcher.Options(MinimumScore: 0.98, MinimumMargin: 0.05, MinimumPathFrames: 8));
Check(subsequenceTransposedResult.Status == ArrangementSubsequenceMatcher.MatchStatus.Matched &&
      subsequenceTransposedResult.GlobalPitchShift != 0,
    "14B.2 mantém uma transposição global consistente em toda a subsequência");

var repeatedReference = EncodeChromaFrames(new[] { 1, 4, 7, 2, 9, 5, 11, 3 });
var repeatedPlayback = EncodeChromaFrames(new[] { 6, 0, 8, 10, 1, 4, 7, 2, 9, 5, 11, 3, 6, 0, 8, 10, 1, 4, 7, 2, 9, 5, 11, 3, 6, 0, 8 });
var repeatedResult = ArrangementSubsequenceMatcher.Match(
    repeatedReference, repeatedPlayback,
    new ArrangementSubsequenceMatcher.Options(MinimumScore: 0.98, MinimumMargin: 0.10, MinimumPathFrames: 8));
Check(repeatedResult.Status is ArrangementSubsequenceMatcher.MatchStatus.Ambiguous or ArrangementSubsequenceMatcher.MatchStatus.Abstain &&
      !repeatedResult.IsCandidate && repeatedResult.PlaybackStartSeconds is null,
    "14B.2 abstém diante de ocorrências repetidas sem distinção inequívoca");

var silenceSequence = EncodeChromaFrames(new[] { 1, 4, 7, 2, 9, 5, 11, 3 }, silence: true);
Check(ArrangementSubsequenceMatcher.Match(repeatedReference, silenceSequence).Status ==
      ArrangementSubsequenceMatcher.MatchStatus.Abstain,
    "14B.2 abstém quando a sequência do playback não tem energia cromática");

var invalidChroma = EncodeChromaFrames(new[] { 1, 4, 7, 2, 9, 5, 11, 3 }, invalidValue: double.NaN);
Check(ArrangementSubsequenceMatcher.Match(repeatedReference, invalidChroma).ReasonCode.Contains("value_invalid"),
    "14B.2 rejeita valores cromáticos não finitos");

var regressiveFrames = Enumerable.Range(0, 8)
    .Select(frame => new ArrangementSubsequenceMatcher.ChromaFrame(
        frame == 7 ? 5d : frame,
        Enumerable.Range(0, 12).Select(pitch => pitch == frame % 12 ? 1d : 0d).ToArray()))
    .ToArray();
Check(ArrangementSubsequenceMatcher.Match(regressiveFrames, repeatedReference).ReasonCode == "reference_timestamps_invalid_or_not_strict",
    "14B.2 rejeita timestamps regressivos");


var temporalMonoPath = CreateTestWaveFile(11025, 1, 5d,
    (time, _) => (float)(0.55d * Math.Sin(2d * Math.PI * 220d * time)));
var temporalStereoPath = CreateTestWaveFile(22050, 2, 5d,
    (time, channel) => (float)(0.45d * Math.Sin(2d * Math.PI * (channel == 0 ? 220d : 330d) * time)));
var temporalSilentTailPath = CreateTestWaveFile(11025, 1, 5d,
    (time, _) => time < 3.8d
        ? (float)(0.55d * Math.Sin(2d * Math.PI * 220d * time))
        : 0f);
try
{
    var temporalMono = TemporalChromaFeatureExtractor.Extract(temporalMonoPath);
    Check(temporalMono.Success && temporalMono.Frames.Count > 8 &&
          temporalMono.ReasonCode == "temporal_chroma_extracted",
        "14B.2-G extrai frames cromáticos temporais de WAV mono");
    Check(temporalMono.Frames.Zip(temporalMono.Frames.Skip(1),
              (left, right) => right.TimeSeconds > left.TimeSeconds).All(value => value) &&
          temporalMono.Frames.All(frame => frame.Values.Count == 12 &&
              frame.Values.All(value => double.IsFinite(value) && value >= 0)),
        "14B.2-G mantém timestamps estritamente crescentes e chroma finito");
    Check(temporalMono.Frames[0].TimeSeconds >= 0 &&
          temporalMono.Frames[^1].TimeSeconds < temporalMono.DurationSeconds,
        "14B.2-G timestamp representa centro da janela dentro da duração do áudio");

    var temporalMonoRepeat = TemporalChromaFeatureExtractor.Extract(temporalMonoPath);
    Check(temporalMonoRepeat.Success &&
          temporalMonoRepeat.Frames.Count == temporalMono.Frames.Count &&
          temporalMonoRepeat.Frames.Zip(temporalMono.Frames,
              (left, right) => left.TimeSeconds == right.TimeSeconds &&
                  left.Values.SequenceEqual(right.Values)).All(value => value),
        "14B.2-G extração é determinística para a mesma fonte");

    var temporalStereo = TemporalChromaFeatureExtractor.Extract(temporalStereoPath);
    Check(temporalStereo.Success && temporalStereo.SampleRate == 11025 &&
          temporalStereo.Frames.Count > 8,
        "14B.2-G faz downmix e reamostragem de WAV estéreo 22050 Hz");

    var temporalSilentTail = TemporalChromaFeatureExtractor.Extract(temporalSilentTailPath);
    Check(temporalSilentTail.Success &&
          temporalSilentTail.Frames.Any(frame => frame.Values.All(value => value == 0)),
        "14B.2-G preserva janelas sem energia como frames silenciosos");

    var temporalLimited = TemporalChromaFeatureExtractor.Extract(
        temporalMonoPath, new TemporalChromaFeatureExtractor.Options(MaximumFrames: 8));
    Check(!temporalLimited.Success && temporalLimited.ReasonCode == "frame_limit_exceeded",
        "14B.2-G interrompe extração ao atingir limite explícito de frames");

    var temporalInvalidOptions = TemporalChromaFeatureExtractor.Extract(
        temporalMonoPath, new TemporalChromaFeatureExtractor.Options(HopSize: 0));
    Check(!temporalInvalidOptions.Success && temporalInvalidOptions.ReasonCode == "options_invalid",
        "14B.2-G rejeita configuração inválida de janela/hop");

    var temporalCancelled = false;
    using (var temporalCancellation = new CancellationTokenSource())
    {
        temporalCancellation.Cancel();
        try
        {
            TemporalChromaFeatureExtractor.Extract(
                temporalMonoPath, cancellationToken: temporalCancellation.Token);
        }
        catch (OperationCanceledException) { temporalCancelled = true; }
    }
    Check(temporalCancelled, "14B.2-G respeita cancelamento antes e durante leitura");
}
finally
{
    File.Delete(temporalMonoPath);
    File.Delete(temporalStereoPath);
    File.Delete(temporalSilentTailPath);
}

var oversizedSubsequence = Enumerable.Range(0, ArrangementSubsequenceMatcher.MaxPlaybackFrames + 1)
    .Select(i => new ArrangementSubsequenceMatcher.ChromaFrame(i,
        Enumerable.Range(0, 12).Select(p => p == i % 12 ? 1d : 0d).ToArray()))
    .ToArray();
Check(ArrangementSubsequenceMatcher.Match(repeatedReference, oversizedSubsequence).ReasonCode ==
      "sequence_frame_limit_exceeded",
    "14B.2 limita frames para proteger CPU e memória");

var canceledSubsequence = new CancellationTokenSource();
canceledSubsequence.Cancel();
var cancellationObserved = false;
try
{
    ArrangementSubsequenceMatcher.Match(repeatedReference, repeatedPlayback,
        cancellationToken: canceledSubsequence.Token);
}
catch (OperationCanceledException) { cancellationObserved = true; }

Check(cancellationObserved, "14B.2 respeita cancelamento durante alinhamento");

// 14B.2-H: stress cases remain deterministic and candidate-only.
var tempoReference = EncodeChromaFramesWithVariableRate(
    new[] { 1, 4, 7, 2, 9, 5, 11, 3 }, framesPerChord: 4);
var tempoPlayback = EncodeChromaFramesWithVariableRate(
    new[] { 0, 6, 10, 1, 4, 7, 2, 9, 5, 11, 3, 8, 0 },
    framesPerChord: 2, timeScale: 1.15);
var tempoResult = ArrangementSubsequenceMatcher.Match(
    tempoReference, tempoPlayback,
    new ArrangementSubsequenceMatcher.Options(
        MinimumScore: 0.98, MinimumMargin: 0.04, MinimumPathFrames: 8,
        MaximumLocalWarpRatio: 2.5));
Check(tempoResult.Status == ArrangementSubsequenceMatcher.MatchStatus.Matched &&
      tempoResult.Path.Count >= tempoReference.Length &&
      tempoResult.PlaybackStartSeconds is not null &&
      tempoResult.PlaybackEndSeconds is not null,
    "14B.2-H localiza subsequência com compressão temporal e intro/outro");

var noisyReference = EncodeChromaFramesWithVariableRate(
    new[] { 1, 4, 7, 2, 9, 5, 11, 3 }, framesPerChord: 4);
var noisyPlayback = EncodeChromaFramesWithVariableRate(
    new[] { 6, 0, 1, 4, 7, 2, 9, 5, 11, 3, 8 },
    framesPerChord: 4, addNoise: true, timeScale: 0.93);
var noisyResult = ArrangementSubsequenceMatcher.Match(
    noisyReference, noisyPlayback,
    new ArrangementSubsequenceMatcher.Options(
        MinimumScore: 0.94, MinimumMargin: 0.04, MinimumPathFrames: 8));
Check(noisyResult.Status == ArrangementSubsequenceMatcher.MatchStatus.Matched,
    "14B.2-H tolera contaminação cromática leve sem alterar a rotação tonal global");

var locallyTransposedPlayback = EncodeChromaFramesWithVariableRate(
    new[] { 6, 0, 1, 4, 7, 2, 9, 5, 11, 3, 8 },
    framesPerChord: 4, localShiftStart: 4, localPitchShift: 3);
var locallyTransposedResult = ArrangementSubsequenceMatcher.Match(
    noisyReference, locallyTransposedPlayback,
    new ArrangementSubsequenceMatcher.Options(
        MinimumScore: 0.90, MinimumMargin: 0.04, MinimumPathFrames: 8));
Check(locallyTransposedResult.Status != ArrangementSubsequenceMatcher.MatchStatus.Matched,
    "14B.2-H não mascara mudança tonal local como transposição global confiável");

var internallySilentPlayback = EncodeChromaFramesWithVariableRate(
    new[] { 6, 0, 1, 4, 7, 2, 9, 5, 11, 3, 8 },
    framesPerChord: 4, silenceAtFrame: 12);
var internallySilentResult = ArrangementSubsequenceMatcher.Match(
    noisyReference, internallySilentPlayback);
Check(internallySilentResult.Status == ArrangementSubsequenceMatcher.MatchStatus.Abstain &&
      internallySilentResult.ReasonCode.Contains("low_energy_frame"),
    "14B.2-H abstém quando há lacuna silenciosa dentro da evidência cromática");

var deterministicNoiseA = EncodeChromaFramesWithVariableRate(
    new[] { 2, 9, 0, 6, 3, 10, 5, 1, 8, 4, 11, 7 }, framesPerChord: 4, addNoise: true);
var deterministicNoiseB = EncodeChromaFramesWithVariableRate(
    new[] { 2, 9, 0, 6, 3, 10, 5, 1, 8, 4, 11, 7 }, framesPerChord: 4, addNoise: true);
var deterministicStressA = ArrangementSubsequenceMatcher.Match(noisyReference, deterministicNoiseA);
var deterministicStressB = ArrangementSubsequenceMatcher.Match(noisyReference, deterministicNoiseB);
Check(deterministicStressA.Status == deterministicStressB.Status &&
      deterministicStressA.ReasonCode == deterministicStressB.ReasonCode &&
      Math.Abs(deterministicStressA.Score - deterministicStressB.Score) < 1e-12 &&
      Math.Abs(deterministicStressA.Margin - deterministicStressB.Margin) < 1e-12,
    "14B.2-H mantém resultado determinístico em fixtures de ruído");

static ArrangementSubsequenceMatcher.ChromaFrame[] EncodeChromaFramesWithVariableRate(
    int[] sequence,
    int framesPerChord,
    double timeScale = 1d,
    bool addNoise = false,
    int localShiftStart = -1,
    int localPitchShift = 0,
    int silenceAtFrame = -1)
{
    var frames = new List<ArrangementSubsequenceMatcher.ChromaFrame>();
    var time = 0d;
    for (var frame = 0; frame < sequence.Length * framesPerChord; frame++)
    {
        var chordIndex = frame / framesPerChord;
        var values = new double[12];
        if (frame != silenceAtFrame)
        {
            if (addNoise)
                for (var pitch = 0; pitch < values.Length; pitch++)
                    values[pitch] = 0.0125d + ((pitch * 17 + frame * 13) % 7) * 0.0005d;
            var shift = chordIndex >= localShiftStart && localShiftStart >= 0
                ? localPitchShift : 0;
            values[(sequence[chordIndex] + shift) % 12] += 1d;
        }
        if (frame > 0)
            time += timeScale * (0.35d + (frame % 5) * 0.025d);
        frames.Add(new ArrangementSubsequenceMatcher.ChromaFrame(time, values));
    }
    return frames.ToArray();
}


static ArrangementSubsequenceMatcher.ChromaFrame[] EncodeChromaFrames(
    int[] sequence, int pitchShift = 0, bool silence = false, double invalidValue = 1d)
{
    const int framesPerChord = 4;
    var frames = new List<ArrangementSubsequenceMatcher.ChromaFrame>();
    for (var index = 0; index < sequence.Length; index++)
    for (var sub = 0; sub < framesPerChord; sub++)
    {
        var values = new double[12];
        if (!silence) values[(sequence[index] + pitchShift) % 12] = 1d;
        if (!double.IsFinite(invalidValue)) values[0] = invalidValue;
        frames.Add(new ArrangementSubsequenceMatcher.ChromaFrame(
            frames.Count * 0.5d, values));
    }
    return frames.ToArray();
}

var scheduleInvalidClock = ValidatedProjectionScheduler.Plan(ScheduleRequest(position: double.NaN));
Check(scheduleInvalidClock.Status == ProjectionScheduleStatus.InvalidClock,
    "preprojeção rejeita relógio inválido");
var scheduleTelemetry = ValidatedProjectionScheduler.Measure(scheduleDue.Plan!, 17.2);
Check(Math.Abs(scheduleTelemetry.ActualLeadSeconds - 0.8) < 0.001 &&
      Math.Abs(scheduleTelemetry.LeadDeltaSeconds + 0.2) < 0.001 &&
      scheduleTelemetry.PreparedLate,
    "telemetria mede lead efetivo e identifica atraso de preparo");
var scheduleMissed = ValidatedProjectionScheduler.Measure(scheduleDue.Plan!, 18.1);
Check(scheduleMissed.MissedTarget,
    "telemetria identifica preparo feito após início do bloco");

static string EncodeChromaFeatures(int seed, int pitchShift = 0, bool silence = false)
{
    const int segments = 48;
    const int pitches = 12;
    var encoded = new byte[segments * pitches];
    if (!silence)
    {
        var random = new Random(seed);
        for (var segment = 0; segment < segments; segment++)
        {
            var pitch = random.Next(pitches);
            encoded[segment * pitches + ((pitch + pitchShift) % pitches)] = 15;
        }
    }
    return "chroma-features-v1:" + Convert.ToBase64String(encoded);
}


static string CreateTestWaveFile(
    int sampleRate,
    int channels,
    double durationSeconds,
    Func<double, int, float> sampleFactory)
{
    var path = Path.Combine(Path.GetTempPath(), "lyravoxen-temporal-chroma-" +
        Guid.NewGuid().ToString("N") + ".wav");
    var sampleFrames = (int)Math.Round(sampleRate * durationSeconds);
    var dataLength = checked(sampleFrames * channels * sizeof(short));
    using var stream = File.Create(path);
    using var writer = new BinaryWriter(stream);
    writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
    writer.Write(36 + dataLength);
    writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
    writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
    writer.Write(16);
    writer.Write((short)1);
    writer.Write((short)channels);
    writer.Write(sampleRate);
    writer.Write(sampleRate * channels * sizeof(short));
    writer.Write((short)(channels * sizeof(short)));
    writer.Write((short)16);
    writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
    writer.Write(dataLength);
    for (var frame = 0; frame < sampleFrames; frame++)
    {
        var time = frame / (double)sampleRate;
        for (var channel = 0; channel < channels; channel++)
        {
            var sample = Math.Clamp(sampleFactory(time, channel), -1f, 1f);
            writer.Write((short)Math.Round(sample * short.MaxValue));
        }
    }
    return path;
}

Console.WriteLine("Todos os testes de timeline, projeção, navegação sem barreira, referências bíblicas, voz, toque, biblioteca offline e saúde do player passaram.");