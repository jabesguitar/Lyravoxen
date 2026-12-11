using System.Security.Cryptography;
using Lyravoxen.Models;
using Lyravoxen.Services;

ChromaSubsequenceAlignerTests.Run();
PlaybackReferenceMapperTests.Run();
LocalAudioFingerprintServiceTests.Run();
PlaybackReferenceAlignmentTests.Run();
VocalPlaybackShadowPreviewServiceTests.Run();
VocalPlaybackWordMappingTests.Run();
TurboOperationSessionGuardTests.Run();
VocalToInstrumentalAnchorMapperTests.Run();
SignedAcousticAnchorPairEvidenceTrustProviderTests.Run();
await HardwareBenchmarkExecutionServiceTests.RunAsync();

Console.WriteLine("OK: suíte de alinhamento cromático, mapa vocal→instrumental e extração WAV concluída.");


internal static class PlaybackReferenceAlignmentTests
{
    public static void Run()
    {
        var reference = Enumerable.Range(0, 8).Select(i => Frame(i, PatternA(i)))
            .Concat(Enumerable.Range(0, 8).Select(i => Frame(i + 12, PatternB(i))))
            .ToArray();
        var playback = BuildPlayback(duplicateVerse: false);

        var segments = new[]
        {
            new VocalReferenceSegment("verse", "verse-1", 0, 2),
            new VocalReferenceSegment("chorus", "chorus-1", 3, 5)
        };
        var result = PlaybackReferenceAlignmentService.AlignSegments(
            reference, playback, segments, minimumSimilarity: 0.78, minimumMargin: 0.10,
            minimumReferenceFrames: 6, minimumPlaybackGapSeconds: 0.05);
        Check(result.IsComparable && result.NeedsReview && result.Map?.NeedsReview == true &&
              result.Segments.Count == 2 && result.Segments.All(x => x.IsComparable),
            "14.3D alinha segmentos vocais ordenados ao playback e gera mapa apenas diagnóstico");
        Check(Math.Abs(result.Segments[0].PlaybackStartSeconds!.Value - 4.0) < 0.001 &&
              Math.Abs(result.Segments[1].PlaybackStartSeconds!.Value - 7.0) < 0.001,
            "14.3D encontra offsets independentes por seção no instrumental");
        Check(PlaybackReferenceMapper.TryMapPlaybackSeconds(result.Map, 4.0, out var mapped) &&
              Math.Abs(mapped - 8.0) < 0.01,
            "14.3D transfere tempo de referência para playback por âncoras segmentadas");

        var repeatedPlayback = BuildPlayback(duplicateVerse: true);
        var ambiguous = PlaybackReferenceAlignmentService.AlignSegments(
            reference, repeatedPlayback, segments, minimumSimilarity: 0.78, minimumMargin: 0.10,
            minimumReferenceFrames: 6);
        Check(!ambiguous.IsComparable && ambiguous.ReasonCode == "segment_alignment_abstained" &&
              ambiguous.Segments[0].ReasonCode == "subsequence_candidates_too_close",
            "14.3D abstém quando uma seção tem duas ocorrências igualmente fortes sem janela de busca");

        var constrainedSegments = new[]
        {
            new VocalReferenceSegment("verse", "verse-1", 0, 2, 3.9, 4.1),
            new VocalReferenceSegment("chorus", "chorus-1", 3, 5)
        };
        var constrained = PlaybackReferenceAlignmentService.AlignSegments(
            reference, repeatedPlayback, constrainedSegments, minimumSimilarity: 0.78,
            minimumMargin: 0.10, minimumReferenceFrames: 6);
        Check(constrained.IsComparable && constrained.Segments[0].PlaybackStartSeconds.HasValue &&
              Math.Abs(constrained.Segments[0].PlaybackStartSeconds.Value - 4.0) < 0.001,
            "14.3D janela explícita desambigua repetição e preserva sequência monotônica");

        var unordered = PlaybackReferenceAlignmentService.AlignSegments(reference, playback,
            new[] { segments[1], segments[0] });
        Check(!unordered.IsComparable && unordered.ReasonCode == "non_monotonic_reference_segments",
            "14.3D rejeita segmentos de referência fora de ordem");
    }

    private static TemporalChromaFrame Frame(int index, double[] values) =>
        new(index * 0.25, index * 0.25 + 0.20, values);

    private static TemporalChromaFrame[] BuildPlayback(bool duplicateVerse)
    {
        var frames = new List<TemporalChromaFrame>();
        for (var i = 0; i < 16; i++) frames.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) frames.Add(Frame(16 + i, PatternA(i)));
        for (var i = 24; i < 28; i++) frames.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) frames.Add(Frame(28 + i, PatternB(i)));
        for (var i = 36; i < 48; i++) frames.Add(Frame(i, Distractor(i)));
        if (duplicateVerse)
        {
            for (var i = 0; i < 8; i++) frames.Add(Frame(48 + i, PatternA(i)));
        }
        return frames.ToArray();
    }

    private static double[] PatternA(int i)
    {
        var values = new double[12];
        values[(i * 5 + 2) % 12] = 0.8;
        values[(i * 7 + 6) % 12] = 0.4;
        return Normalize(values);
    }

    private static double[] PatternB(int i)
    {
        var values = new double[12];
        values[(i * 4 + 1) % 12] = 0.75;
        values[(i * 9 + 8) % 12] = 0.5;
        return Normalize(values);
    }

    private static double[] Distractor(int i)
    {
        var values = new double[12];
        values[(i * 7 + 2) % 12] = 1;
        values[(i * 3 + 9) % 12] = 0.2;
        return Normalize(values);
    }

    private static double[] Normalize(double[] values)
    {
        var norm = Math.Sqrt(values.Sum(x => x * x));
        return values.Select(x => x / norm).ToArray();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}


internal static class VocalToInstrumentalAnchorMapperTests
{
    public static void Run()
    {
        var sourceHash = new string('d', 64);
        var targetHash = new string('e', 64);
        AcousticAnchorPairEvidence Evidence(string artifact, string session = "session-14c",
            string? source = null, string? target = null) =>
            new(session, "fixture-producer", "1.2.0", "acoustic-event-match-v2",
                source ?? sourceHash, target ?? targetHash, artifact);
        var cues = new[]
        {
            new WordCue { StartSeconds = 1, EndSeconds = 1.5, Text = "Graça",
                SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 3, EndSeconds = 3.5, Text = "e",
                SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" }
        };
        var anchors = new[]
        {
            new AcousticAnchorPair("v-1", "i-1", .5, .6, .97, .25, new string('a',64), true, Evidence(new string('a',64))),
            new AcousticAnchorPair("v-2", "i-2", 2.5, 2.7, .96, .22, new string('b',64), true, Evidence(new string('b',64))),
            new AcousticAnchorPair("v-3", "i-3", 4.5, 4.9, .98, .30, new string('c',64), true, Evidence(new string('c',64)))
        };
        var trusted = new TestAcousticAnchorPairEvidenceTrustProvider();
        var legacy = VocalToInstrumentalAnchorMapper.Map(cues, anchors, 5, 5.5);
        Check(legacy.Status == VocalToInstrumentalTransferStatus.Blocked &&
              legacy.Issues.Contains("acoustic_anchor_evidence_trust_provider_required"),
            "14C.1 legacy overload blocks without trust provider");
        var mapped = VocalToInstrumentalAnchorMapper.Map(cues, anchors, 5, 5.5, trusted);
        Check(mapped.Status == VocalToInstrumentalTransferStatus.MappedForReview &&
              mapped.MappedCues.Count == 2 && mapped.RequiresHumanReview && !mapped.CanApplyAutomatically,
            "14C.1 trusted same-session evidence maps only for review");
        Check(mapped.MappedCues.All(c => c.SectionId == "verse" && c.OccurrenceId == "verse_01" && c.Layer == "lead"),
            "14C.1 preserves section, occurrence and layer identity");
        var falseLegacyFlag = anchors.Select((a,i) => i == 1 ? a with { IndependentlyExtracted = false } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, falseLegacyFlag, 5, 5.5, trusted).Status ==
              VocalToInstrumentalTransferStatus.MappedForReview,
            "14C.1 ignores legacy self-declared boolean when typed evidence is trusted");
        var noEvidence = anchors.Select(a => a with { Evidence = null }).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, noEvidence, 5, 5.5, trusted).Issues
                .Contains("anchor_lacks_independent_acoustic_provenance"),
            "14C.1 rejects missing typed evidence");
        Check(VocalToInstrumentalAnchorMapper.Map(cues, anchors, 5, 5.5,
                new TestAcousticAnchorPairEvidenceTrustProvider(false)).Issues
                .Contains("anchor_evidence_untrusted_or_incomplete"),
            "14C.1 rejects provider-denied evidence");
        Check(VocalToInstrumentalAnchorMapper.Map(cues, anchors, 5, 5.5,
                new TestAcousticAnchorPairEvidenceTrustProvider(throwOnTrust: true)).Issues
                .Contains("anchor_evidence_trust_provider_failed"),
            "14C.1 fails closed when provider throws");
        var mixedSession = anchors.Select((a,i) => i == 1
            ? a with { Evidence = a.Evidence! with { SessionId = "session-other" } } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, mixedSession, 5, 5.5, trusted).Issues
                .Contains("anchor_evidence_session_mismatch"),
            "14C.1 rejects mixed sessions");
        var mixedVocal = anchors.Select((a,i) => i == 2
            ? a with { Evidence = a.Evidence! with { SourceAudioSha256 = new string('f',64) } } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, mixedVocal, 5, 5.5, trusted).Issues
                .Contains("anchor_evidence_session_mismatch"),
            "14C.1 rejects vocal audio hash mismatch");
        var mixedPlayback = anchors.Select((a,i) => i == 2
            ? a with { Evidence = a.Evidence! with { TargetAudioSha256 = new string('f',64) } } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, mixedPlayback, 5, 5.5, trusted).Issues
                .Contains("anchor_evidence_session_mismatch"),
            "14C.1 rejects playback audio hash mismatch");
        var badArtifact = anchors.Select((a,i) => i == 1
            ? a with { Evidence = a.Evidence! with { EvidenceArtifactSha256 = new string('9',64) } } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, badArtifact, 5, 5.5, trusted).Issues
                .Contains("anchor_lacks_independent_acoustic_provenance"),
            "14C.1 binds fingerprint to evidence artifact hash");
        var reversed = anchors.Select((a,i) => i == 1 ? a with { TargetTimeSeconds = .5 } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, reversed, 5, 5.5, trusted).Issues
                .Contains("anchor_order_not_strictly_monotonic"),
            "14C rejects non-monotonic anchor pairs");
        var duplicateSource = anchors.Select((a,i) => i == 1 ? a with { SourceEventId = anchors[0].SourceEventId } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, duplicateSource, 5, 5.5, trusted).Issues
                .Contains("anchor_event_identity_missing_or_duplicate"),
            "14C rejects duplicate vocal event identity");
        var duplicateTarget = anchors.Select((a,i) => i == 2 ? a with { TargetEventId = anchors[1].TargetEventId } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, duplicateTarget, 5, 5.5, trusted).Issues
                .Contains("anchor_event_identity_missing_or_duplicate"),
            "14C rejects duplicate playback event identity");
        var ambiguous = anchors.Select((a,i) => i == 1 ? a with { AmbiguityMargin = .01 } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, ambiguous, 5, 5.5, trusted).Issues
                .Contains("anchor_match_is_weak_or_ambiguous"),
            "14C abstains on ambiguous anchors");
        var outOfSpan = new[] { new WordCue { StartSeconds = .2, EndSeconds = .4, Text = "Intro" } };
        Check(VocalToInstrumentalAnchorMapper.Map(outOfSpan, anchors, 5, 5.5, trusted).Issues
                .Contains("cue_outside_anchor_span_extrapolation_forbidden"),
            "14C prohibits extrapolation");
        var excessiveScale = anchors.Select((a,i) => i == 1 ? a with { TargetTimeSeconds = 4.7 } : a).ToArray();
        Check(VocalToInstrumentalAnchorMapper.Map(cues, excessiveScale, 5, 5.5, trusted).Issues
                .Contains("local_time_scale_out_of_bounds"),
            "14C rejects local scale outside bounds");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}

internal sealed class TestAcousticAnchorPairEvidenceTrustProvider(bool trust = true, bool throwOnTrust = false)
    : IAcousticAnchorPairEvidenceTrustProvider
{
    public bool IsTrusted(AcousticAnchorPairEvidence evidence)
    {
        if (throwOnTrust) throw new InvalidOperationException("fixture_trust_provider_failure");
        return trust && evidence.ProducerId == "fixture-producer" &&
               evidence.ProducerVersion == "1.2.0" && evidence.MethodId == "acoustic-event-match-v2";
    }
}


internal static class SignedAcousticAnchorPairEvidenceTrustProviderTests
{
    public static void Run()
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var now = new DateTimeOffset(2026,12,10,12,0,0,TimeSpan.Zero);
        var publicKey = Convert.ToBase64String(key.ExportSubjectPublicKeyInfo());
        using var trusted = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string,string> { ["fixture-key"] = publicKey }, nowUtc: now);
        AcousticAnchorPairEvidence Evidence(string artifact) =>
            new("signed-session","fixture-producer","1.2.0","acoustic-event-match-v2",
                new string('d',64),new string('e',64),artifact);
        AcousticAnchorPairEvidence Sign(AcousticAnchorPairEvidence evidence, DateTimeOffset issued, DateTimeOffset expires)
        {
            var unsigned = evidence with { SchemaVersion=1, KeyId="fixture-key", IssuedAtUtc=issued,
                ExpiresAtUtc=expires, SignatureBase64="" };
            var signature = key.SignData(SignedAcousticAnchorPairEvidenceTrustProvider.BuildSigningPayload(unsigned),
                HashAlgorithmName.SHA256);
            return unsigned with { SignatureBase64=Convert.ToBase64String(signature) };
        }
        var valid = Sign(Evidence(new string('a',64)),now.AddMinutes(-5),now.AddHours(1));
        Check(trusted.IsTrusted(valid),"14C.2 accepts valid ECDSA signature");
        var cues = new[] { new WordCue { StartSeconds=1, EndSeconds=1.5, Text="Graça" },
            new WordCue { StartSeconds=3, EndSeconds=3.5, Text="e" } };
        var anchors = new[]
        {
            new AcousticAnchorPair("v1","i1",.5,.6,.97,.25,new string('a',64),true,
                Sign(Evidence(new string('a',64)),now.AddMinutes(-5),now.AddHours(1))),
            new AcousticAnchorPair("v2","i2",2.5,2.7,.96,.22,new string('b',64),true,
                Sign(Evidence(new string('b',64)),now.AddMinutes(-5),now.AddHours(1))),
            new AcousticAnchorPair("v3","i3",4.5,4.9,.98,.30,new string('c',64),true,
                Sign(Evidence(new string('c',64)),now.AddMinutes(-5),now.AddHours(1)))
        };
        Check(VocalToInstrumentalAnchorMapper.Map(cues,anchors,5,5.5,trusted).Status ==
              VocalToInstrumentalTransferStatus.MappedForReview,"14C.2 signed evidence maps only for review");
        Check(!trusted.IsTrusted(valid with { TargetAudioSha256=new string('f',64) }),"14C.2 rejects tampered payload");
        Check(!trusted.IsTrusted(valid with { SignatureBase64="not-base64" }),"14C.2 rejects malformed signature");
        using var unknown = new SignedAcousticAnchorPairEvidenceTrustProvider(new Dictionary<string,string>(),nowUtc:now);
        Check(!unknown.IsTrusted(valid),"14C.2 rejects unknown key");
        using var revoked = new SignedAcousticAnchorPairEvidenceTrustProvider(
            new Dictionary<string,string> { ["fixture-key"]=publicKey },new[]{"fixture-key"},now);
        Check(!revoked.IsTrusted(valid),"14C.2 rejects revoked key");
        Check(!trusted.IsTrusted(Sign(Evidence(new string('b',64)),now.AddHours(-2),now.AddHours(-1))),
            "14C.2 rejects expired evidence");
        Check(!trusted.IsTrusted(Sign(Evidence(new string('c',64)),now.AddMinutes(1),now.AddHours(1))),
            "14C.2 rejects future evidence");
        Check(!trusted.IsTrusted(valid with { SchemaVersion=2 }),"14C.2 rejects unsupported schema");
    }
    private static void Check(bool condition,string message)
    {
        if(!condition) throw new Exception("Falha: "+message);
        Console.WriteLine("OK: "+message);
    }
}


internal static class HardwareBenchmarkExecutionServiceTests
{
    public static async Task RunAsync()
    {
        var root=Path.Combine(Path.GetTempPath(),"lyravoxen-hardware-benchmark-"+Guid.NewGuid().ToString("N"));
        try
        {
            var m=await HardwareBenchmarkExecutionService.MeasureAsync("run-14d-01","cold","fixture,engine","1.0.0","worker-fixture-1",
                new string('a',64),new string('b',64),.5,async token=>{await Task.Delay(20,token);return "completed";});
            Check(m.Result=="completed" && m.Snapshot.RunKind=="cold" &&
                double.IsFinite(m.Snapshot.RealTimeFactor) && m.Snapshot.Hardware.LogicalProcessors>=1,
                "14D.1 captures hardware, process and real-time metrics");
            var json=Path.Combine(root,"nested","report.json"); var csv=Path.Combine(root,"nested","report.csv");
            await HardwareBenchmarkExecutionService.ExportJsonAsync(json,new[]{m.Snapshot});
            await HardwareBenchmarkExecutionService.ExportCsvAsync(csv,new[]{m.Snapshot});
            Check(File.ReadAllText(json).Contains("run-14d-01") && File.ReadAllText(json).Contains("CpuIdentifier"),
                "14D.1 exports JSON hardware metadata");
            Check(File.ReadAllText(csv).Contains("\"fixture,engine\"") && File.ReadAllText(csv).Contains("RealTimeFactor"),
                "14D.1 exports CSV benchmark columns");
            var badHash=false;
            try{await HardwareBenchmarkExecutionService.MeasureAsync("bad","warm","engine","1","worker","invalid",
                new string('b',64),1,_=>Task.FromResult(true));}
            catch(ArgumentException){badHash=true;}
            Check(badHash,"14D.1 rejects malformed audio hashes");
            var badKind=false;
            try{await HardwareBenchmarkExecutionService.MeasureAsync("bad","ambient","engine","1","worker",
                new string('a',64),new string('b',64),1,_=>Task.FromResult(true));}
            catch(ArgumentOutOfRangeException){badKind=true;}
            Check(badKind,"14D.1 accepts only cold/warm run classes");
        }
        finally{if(Directory.Exists(root))Directory.Delete(root,true);}
    }
    private static void Check(bool ok,string message)
    {
        if(!ok)throw new Exception("Falha: "+message);
        Console.WriteLine("OK: "+message);
    }
}


internal static class VocalPlaybackShadowPreviewServiceTests
{
    public static void Run()
    {
        var cues = new[]
        {
            new VocalPlaybackOccurrence(1, 0, 0.0, 0.4, "Verso"),
            new VocalPlaybackOccurrence(1, 0, 0.5, 0.8, "Verso"),
            new VocalPlaybackOccurrence(2, 0, 3.0, 3.4, "Refrão"),
            new VocalPlaybackOccurrence(2, 0, 3.5, 3.9, "Refrão")
        };
        var segments = VocalPlaybackShadowPreviewService.BuildSegments(cues);
        Check(segments.Count == 2 && segments[0].OccurrenceId != segments[1].OccurrenceId &&
              segments[0].SectionId.Contains("verso", StringComparison.Ordinal) &&
              Math.Abs(segments[0].StartSeconds) < 0.0001 &&
              Math.Abs(segments[0].EndSeconds - 0.8) < 0.0001 &&
              Math.Abs(segments[1].StartSeconds - 3.0) < 0.0001 &&
              Math.Abs(segments[1].EndSeconds - 3.9) < 0.0001,
            "14F-C1 agrupa palavras por seção/ocorrência em spans ordenados e estáveis");
        var invalid = VocalPlaybackShadowPreviewService.BuildSegments(new[]
        {
            cues[0], cues[1] with { StartSeconds = 0.3, EndSeconds = 0.7 }
        });
        Check(invalid.Count == 0,
            "14F-C1 rejeita sobreposição temporal dentro de uma ocorrência vocal");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}


internal static class VocalPlaybackWordMappingTests
{
    public static void Run()
    {
        var anchors = new[]
        {
            new PlaybackReferenceAnchor(1, 2, "verse", "verse-1"),
            new PlaybackReferenceAnchor(3, 4, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 7, "chorus", "chorus-1"),
            new PlaybackReferenceAnchor(7, 9, "chorus", "chorus-1")
        };
        var map = PlaybackReferenceMapper.Build(anchors);
        var words = new[]
        {
            new VocalPlaybackWordCue(0, "Graça", 2, 2.4),
            new VocalPlaybackWordCue(1, "e", 2.5, 2.8),
            new VocalPlaybackWordCue(2, "paz", 5.5, 5.9)
        };
        var mapped = VocalPlaybackShadowPreviewService.MapWordsForReview(map, words);
        Check(mapped.IsComparable && mapped.NeedsReview && mapped.Words.Count == 3 &&
              Math.Abs(mapped.Words[0].PlaybackStartSeconds - 3.0) < 0.0001 &&
              Math.Abs(mapped.Words[0].PlaybackEndSeconds - 3.4) < 0.0001 &&
              Math.Abs(mapped.Words[2].PlaybackStartSeconds - 7.5) < 0.0001,
            "14F-C2 transfere tempos de palavras por interpolação entre âncoras, somente para revisão");

        var outside = VocalPlaybackShadowPreviewService.MapWordsForReview(map,
            new[] { new VocalPlaybackWordCue(0, "Intro", 0.2, 0.5) });
        Check(!outside.IsComparable && outside.ReasonCode == "word_outside_reference_anchors",
            "14F-C2 abstém sem extrapolar palavras fora das âncoras");

        var overlap = VocalPlaybackShadowPreviewService.MapWordsForReview(map,
            new[] { words[0], words[1] with { StartSeconds = 2.3, EndSeconds = 2.8 } });
        Check(!overlap.IsComparable && overlap.ReasonCode == "overlapping_vocal_words",
            "14F-C2 rejeita intervalos vocais sobrepostos");

        var unordered = VocalPlaybackShadowPreviewService.MapWordsForReview(map,
            new[] { words[1], words[0] });
        Check(!unordered.IsComparable && unordered.ReasonCode == "invalid_or_unordered_vocal_word",
            "14F-C2 rejeita índices de palavras fora de ordem");

        var invalidMap = map with { NeedsReview = false };
        Check(!VocalPlaybackShadowPreviewService.MapWordsForReview(invalidMap, words).IsComparable,
            "14F-C2 exige mapa diagnóstico válido e marcado para revisão");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}


internal static class TurboOperationSessionGuardTests
{
    public static void Run()
    {
        var guard = new TurboOperationSessionGuard();
        Check(guard.TryBegin(out var first), "14F-C3 inicia uma sessão de operação");
        Check(!guard.TryBegin(out _), "14F-C3 rejeita operação concorrente");
        Check(guard.IsCurrent(first), "14F-C3 reconhece a sessão ativa");
        Check(guard.End(first), "14F-C3 encerra somente a sessão proprietária");
        Check(!guard.IsCurrent(first), "14F-C3 invalida a sessão encerrada");
        Check(guard.TryBegin(out var second), "14F-C3 permite nova sessão após encerramento");
        guard.Invalidate();
        Check(!guard.IsCurrent(second) && !guard.End(second), "14F-C3 descarta resultado de sessão invalidada");
    }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}


internal static class PlaybackReferenceMapperTests
{
    public static void Run()
    {
        var stable = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(1, 2, "verse", "v1"),
            new PlaybackReferenceAnchor(3, 4, "verse", "v1"),
            new PlaybackReferenceAnchor(5, 6, "chorus", "c1"),
            new PlaybackReferenceAnchor(7, 8, "chorus", "c1")
        });
        Check(stable.IsComparable && stable.NeedsReview && Math.Abs(stable.MedianOffsetMilliseconds!.Value-1000)<0.001 && stable.DriftMillisecondsPerMinute.HasValue && Math.Abs(stable.DriftMillisecondsPerMinute.Value)<0.001 && Math.Abs(stable.P95ResidualMilliseconds!.Value)<0.001 && Math.Abs(stable.MaximumResidualMilliseconds!.Value)<0.001, "14.3D-B1 mede offset estável, P95, máximo e drift nulo sem autorizar aplicação");
        var drifting = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(1, 2.0, "verse", "v1"),
            new PlaybackReferenceAnchor(3, 4.1, "verse", "v1"),
            new PlaybackReferenceAnchor(5, 6.2, "chorus", "c1"),
            new PlaybackReferenceAnchor(7, 8.3, "chorus", "c1")
        });
        Check(drifting.IsComparable && drifting.DriftMillisecondsPerMinute.HasValue && Math.Abs(drifting.DriftMillisecondsPerMinute.Value-3000)<0.01 && drifting.MaximumResidualMilliseconds>0, "14.3D-B1 quantifica deriva linear acumulada em ms/min e resíduos por âncora");
        var nonMonotonic = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(1, 2, "verse", "v1"), new PlaybackReferenceAnchor(3, 4, "verse", "v1"),
            new PlaybackReferenceAnchor(5, 3.9, "chorus", "c1"), new PlaybackReferenceAnchor(7, 8, "chorus", "c1")
        });
        Check(!nonMonotonic.IsComparable && nonMonotonic.ReasonCode=="non_monotonic_or_discontinuous_path", "14.3D-B1 rejeita caminho playback não monotônico");
        var gap = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(1, 2, "verse", "v1"), new PlaybackReferenceAnchor(3, 4, "verse", "v1"),
            new PlaybackReferenceAnchor(30, 31, "chorus", "c1"), new PlaybackReferenceAnchor(32, 33, "chorus", "c1")
        });
        Check(!gap.IsComparable && gap.ReasonCode=="non_monotonic_or_discontinuous_path", "14.3D-B1 abstém diante de lacuna excessiva entre âncoras");
    }
    private static void Check(bool condition,string message) { if(!condition) throw new Exception("Falha: "+message); Console.WriteLine("OK: "+message); }
}
