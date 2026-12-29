using System.Text.Json;
using Lyravoxen.Services;

// V438-P6: shadow cascade foundation (4 scenarios + ArrangementCandidateRanker + 12-semitone chroma).
// Synthetic chroma and lyrics are generic. Real PreparationCache entries are verbatim read-only
// copies under fixtures-v438-p6. No song, artist or VideoId is special-cased in production code.
static class SyncCascadeP6Tests
{
    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P6 localiza a cópia de trabalho");
        if (root == null) return;

        TranspositionProof(check);
        FourScenarios(check);
        RankerIntegration(check);
        RealPreparationCache(check, root);
        GenericityGuard(check, root);
    }

    // ---------- Test 1 ----------
    private static void TranspositionProof(Action<bool, string> check)
    {
        var reference = Song(0);
        foreach (var signed in new[] { 0, -2, 2, -5, 4 })
        {
            var playback = Pad(Song(signed));
            var ev = SyncCascadeV438.EvaluateChroma(reference, playback);
            var assessment = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1",
                Verified("genericVideo1"), ReferenceChroma: reference, PlaybackChroma: playback));
            Console.WriteLine($"V438-P6 Teste 1 shift_aplicado={signed}: status={ev.Status} reason={ev.ReasonCode} " +
                $"global={ev.GlobalPitchShift?.ToString() ?? "n/a"} signed={ev.DetectedSemitoneShift?.ToString() ?? "n/a"} " +
                $"score={ev.Score:0.000} margin={ev.Margin:0.000} band={assessment.ConfidenceBand} cenario={assessment.Scenario}");
            check(ev.Status == "Matched" && ev.DetectedSemitoneShift == signed,
                $"V438-P6 Teste 1 alinhador real recupera exatamente o deslocamento {signed} semitons");
            check(ev.GlobalPitchShift == ((signed % 12) + 12) % 12,
                $"V438-P6 Teste 1 GlobalPitchShift 0..11 corresponde ao deslocamento com sinal {signed}");
            check(assessment.ConfidenceBand == SyncCascadeConfidenceBand.High && assessment.DetectedSemitoneShift == signed &&
                  !assessment.ProjectionAuthority && !assessment.VoiceAuthority,
                $"V438-P6 Teste 1 deslocamento {signed}: confiança alta, sombra sem autoridade");
        }
        check(SyncCascadeV438.ToSignedSemitones(10) == -2 && SyncCascadeV438.ToSignedSemitones(2) == 2 &&
              SyncCascadeV438.ToSignedSemitones(7) == -5 && SyncCascadeV438.ToSignedSemitones(6) == -6 &&
              SyncCascadeV438.ToSignedSemitones(5) == 5,
            "V438-P6 Teste 1 mapeamento 0..11 para semitons com sinal -6..+5");

        var unrelated = Pad(Unrelated());
        var neg = SyncCascadeV438.EvaluateChroma(reference, unrelated);
        var negAssessment = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1",
            Verified("genericVideo1"), ReferenceChroma: reference, PlaybackChroma: unrelated));
        Console.WriteLine($"V438-P6 Teste 1 controle negativo (croma sem relação): status={neg.Status} reason={neg.ReasonCode} " +
            $"score={neg.Score:0.000} shift={neg.DetectedSemitoneShift?.ToString() ?? "n/a"} cenario={negAssessment.Scenario} " +
            $"band={negAssessment.ConfidenceBand} reason={negAssessment.DiagnosticReason}");
        check(neg.Status != "Matched" && neg.DetectedSemitoneShift == null,
            "V438-P6 Teste 1 croma sem relação não recebe deslocamento");
        check(negAssessment.Scenario == SyncCascadeScenario.RegisteredLyricMismatch && negAssessment.Quarantined &&
              (negAssessment.ConfidenceBand == SyncCascadeConfidenceBand.Rejected || negAssessment.ConfidenceBand == SyncCascadeConfidenceBand.Low) &&
              !negAssessment.ProjectionAuthority,
            "V438-P6 Teste 1 croma rejeitado coloca a letra registrada em quarentena (nunca forçado)");
    }

    // ---------- Test 2 ----------
    private static SyncCascadeRegistration Verified(string id) => new(id, "", true, 1, "linha um\nlinha dois\nlinha tres\nlinha quatro",
        new[] { new SyncCascadeCue(1, false), new SyncCascadeCue(2, false), new SyncCascadeCue(3, false), new SyncCascadeCue(4, false) });

    private static void FourScenarios(Action<bool, string> check)
    {
        var s1 = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", Verified("genericVideo1")));
        Console.WriteLine("V438-P6 Teste 2 cenário 1: " + s1.Format());
        check(s1.Scenario == SyncCascadeScenario.RegisteredVerifiedSync && s1.ExactVideoIdPreserved && !s1.Quarantined &&
              s1.Plan.SequenceEqual(new[] { "reuse_registered_sync_without_reprocessing" }) && !s1.ProjectionAuthority && !s1.VoiceAuthority,
            "V438-P6 Teste 2 cenário 1: VideoId exato + sync verificada => RegisteredVerifiedSync");

        var noCues = new SyncCascadeRegistration("genericVideo1", "", true, 2, "linha um\nlinha dois\nlinha tres\nlinha quatro", Array.Empty<SyncCascadeCue>());
        var s2a = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", noCues));
        var partial = new SyncCascadeRegistration("genericVideo1", "", true, 1, "a1\na2\na3\na4\na5\na6\na7\na8\na9\na10",
            new[] { new SyncCascadeCue(1, false), new SyncCascadeCue(2, false), new SyncCascadeCue(3, false) });
        var s2b = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", partial));
        var drift = new SyncCascadeRegistration("genericVideo1", "", true, 1, "linha um\nlinha dois\nlinha tres\nlinha quatro",
            new[] { new SyncCascadeCue(1, false), new SyncCascadeCue(5, false), new SyncCascadeCue(3, false), new SyncCascadeCue(9, false) });
        var s2c = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", drift));
        Console.WriteLine("V438-P6 Teste 2 cenário 2 (sem tempos): " + s2a.Format());
        Console.WriteLine("V438-P6 Teste 2 cenário 2 (cobertura baixa): " + s2b.Format());
        Console.WriteLine("V438-P6 Teste 2 cenário 2 (fora de ordem): " + s2c.Format());
        check(s2a.Scenario == SyncCascadeScenario.RegisteredIncompleteOrDriftedSync && s2a.DiagnosticReason.StartsWith("sync_missing_no_timed_cues") &&
              s2a.Plan.Contains("sung_equivalent_chroma_12_semitones") && !s2a.ProjectionAuthority,
            "V438-P6 Teste 2 cenário 2: letra sem tempos => RegisteredIncompleteOrDriftedSync");
        check(s2b.Scenario == SyncCascadeScenario.RegisteredIncompleteOrDriftedSync && s2b.DiagnosticReason.StartsWith("sync_incomplete_low_coverage"),
            "V438-P6 Teste 2 cenário 2: cobertura baixa => RegisteredIncompleteOrDriftedSync");
        check(s2c.Scenario == SyncCascadeScenario.RegisteredIncompleteOrDriftedSync && s2c.DiagnosticReason.StartsWith("sync_drifted_non_monotonic_cues"),
            "V438-P6 Teste 2 cenário 2: tempos fora de ordem => RegisteredIncompleteOrDriftedSync");

        var artistFalse = Verified("genericVideo1") with { ArtistMatches = false };
        var s3a = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", artistFalse));
        var s3b = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", Verified("genericVideo2")));
        var s3c = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", Verified("genericvideo1")));
        var s3d = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", Verified("genericVideo1") with { SourceVideoId = "otherSource9" }));
        Console.WriteLine("V438-P6 Teste 2 cenário 3 (ArtistMatches=false): " + s3a.Format());
        Console.WriteLine("V438-P6 Teste 2 cenário 3 (VideoId diferente): " + s3b.Format());
        Console.WriteLine("V438-P6 Teste 2 cenário 3 (difere só em maiúsculas): " + s3c.Format());
        Console.WriteLine("V438-P6 Teste 2 cenário 3 (SourceVideoId divergente): " + s3d.Format());
        check(s3a.Scenario == SyncCascadeScenario.RegisteredLyricMismatch && s3a.Quarantined &&
              s3a.DiagnosticReason.StartsWith("artist_matches_false") && s3a.ConfidenceBand == SyncCascadeConfidenceBand.Rejected &&
              !s3a.ProjectionAuthority && !s3a.VoiceAuthority,
            "V438-P6 Teste 2 cenário 3: ArtistMatches=false => RegisteredLyricMismatch em quarentena");
        check(s3b.Scenario == SyncCascadeScenario.RegisteredLyricMismatch && s3b.Quarantined && !s3b.ExactVideoIdPreserved &&
              s3b.DiagnosticReason.StartsWith("registered_video_id_mismatch") && !s3b.ProjectionAuthority,
            "V438-P6 Teste 2 cenário 3: VideoId divergente => RegisteredLyricMismatch em quarentena");
        check(s3c.Scenario == SyncCascadeScenario.RegisteredLyricMismatch && !s3c.ExactVideoIdPreserved,
            "V438-P6 Teste 2 cenário 3: VideoId comparado com diferenciação de maiúsculas");
        check(s3d.Scenario == SyncCascadeScenario.RegisteredLyricMismatch && s3d.Quarantined && s3d.DiagnosticReason.StartsWith("source_video_id_divergent"),
            "V438-P6 Teste 2 cenário 3: SourceVideoId divergente => RegisteredLyricMismatch");

        var s4a = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", null));
        var s4b = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", null, VisualOptOut: true, TextBudgetExhausted: true));
        Console.WriteLine("V438-P6 Teste 2 cenário 4: " + s4a.Format() + " plano=" + string.Join(">", s4a.Plan));
        Console.WriteLine("V438-P6 Teste 2 cenário 4 com bloqueios: " + s4b.Format() + " plano=" + string.Join(">", s4b.Plan));
        check(s4a.Scenario == SyncCascadeScenario.NoRegisteredLyric &&
              s4a.Plan.SequenceEqual(SyncCascadeV438.EarlyPreparationCascade) && !s4a.ProjectionAuthority && !s4a.VoiceAuthority,
            "V438-P6 Teste 2 cenário 4: sem letra => NoRegisteredLyric com cascata de preparação antecipada");
        check(s4b.Scenario == SyncCascadeScenario.NoRegisteredLyric &&
              s4b.SurfacedBlocks.SequenceEqual(new[] { "visual_opt_out", "text_budget_exhausted" }) &&
              s4b.DiagnosticReason.Contains("visual_opt_out") && s4b.DiagnosticReason.Contains("text_budget_exhausted") &&
              s4b.Plan.Contains("visual_ocr_blocked_visual_opt_out") && !s4b.ProjectionAuthority,
            "V438-P6 Teste 2 cenário 4: visual_opt_out e text_budget_exhausted aparecem no motivo sem serem contornados");
    }

    // ---------- Test 3 ----------
    private static void RankerIntegration(Action<bool, string> check)
    {
        var reference = Features(0);
        var candidates = new[]
        {
            new ArrangementCandidate("original", Features(0)),
            new ArrangementCandidate("cover", Cover()),
            new ArrangementCandidate("transposed_playback", Features(5)),
            new ArrangementCandidate("wrong_song", UnrelatedFeatures())
        };
        var tie = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", Verified("genericVideo1"),
            ReferenceArrangementFeatures: reference, ArrangementCandidates: candidates));
        var ranked = tie.ArrangementRanking?.Ranked ?? Array.Empty<ArrangementCandidateScore>();
        Console.WriteLine($"V438-P6 Teste 3 (original + cover + playback transposto + música errada): invocado={tie.ArrangementRankerInvoked} " +
            $"status={tie.ArrangementRanking?.Status} reason={tie.ArrangementRanking?.ReasonCode} ordem=" +
            string.Join(", ", ranked.Select(r => $"{r.CandidateId}={r.Similarity:0.000}")));
        check(tie.ArrangementRankerInvoked && tie.ArrangementRanking != null, "V438-P6 Teste 3 SyncCascadeV438 chama ArrangementCandidateRanker");
        check(ranked.Count == 4 && ranked[^1].CandidateId == "wrong_song" && ranked[^1].Similarity < 0.72,
            "V438-P6 Teste 3 música errada fica em último e abaixo do limiar");
        check(tie.ArrangementRanking?.Status == ArrangementMatchStatus.Ambiguous && tie.ArrangementRanking.Best is null &&
              ranked.Take(2).Select(r => r.CandidateId).OrderBy(x => x, StringComparer.Ordinal).SequenceEqual(new[] { "original", "transposed_playback" }),
            "V438-P6 Teste 3 original e playback transposto empatam: ranker abstém em vez de chutar");

        var distinct = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", Verified("genericVideo1"),
            ReferenceArrangementFeatures: reference,
            ArrangementCandidates: candidates.Where(c => c.CandidateId != "original").ToArray()));
        var ranked2 = distinct.ArrangementRanking?.Ranked ?? Array.Empty<ArrangementCandidateScore>();
        Console.WriteLine($"V438-P6 Teste 3 (cover + playback transposto + música errada): status={distinct.ArrangementRanking?.Status} " +
            $"melhor={distinct.ArrangementRanking?.Best?.CandidateId ?? "nenhum"} margem={distinct.ArrangementRanking?.Margin:0.000} ordem=" +
            string.Join(", ", ranked2.Select(r => $"{r.CandidateId}={r.Similarity:0.000}")));
        check(distinct.ArrangementRankerInvoked && distinct.ArrangementRanking?.Status == ArrangementMatchStatus.Matched &&
              distinct.ArrangementRanking.Best?.CandidateId == "transposed_playback" && !distinct.ProjectionAuthority,
            "V438-P6 Teste 3 escolhe o candidato válido mais forte (playback transposto) e rejeita os incompatíveis");
        check(tie.Scenario == SyncCascadeScenario.RegisteredVerifiedSync && distinct.Scenario == SyncCascadeScenario.RegisteredVerifiedSync,
            "V438-P6 Teste 3 ranking é só dica de descoberta e não muda o cenário nem autoriza projeção");
    }

    // ---------- Test 4 ----------
    private static void RealPreparationCache(Action<bool, string> check, string root)
    {
        var dir = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p6");
        check(Directory.Exists(dir), "V438-P6 Teste 4 fixtures reais somente leitura presentes");
        // Observed read-only in local logs / hold store (not stored inside .prep.json):
        // visual_opt_out: V389 heartbeat for the held recording; text_budget_exhausted: cooperative preparation log.
        var observed = new Dictionary<string, (bool OptOut, bool Budget)>(StringComparer.Ordinal)
        {
            ["BRWscNJ8SSo"] = (false, true),
            ["M0phH2a8iFw"] = (true, false),
            ["bykZGja5ugk"] = (false, true),
            ["7tC_Au7901I"] = (false, true),
            ["k6x4xk2XtsY"] = (false, false)
        };
        var expected = new Dictionary<string, SyncCascadeScenario>(StringComparer.Ordinal)
        {
            ["BRWscNJ8SSo"] = SyncCascadeScenario.RegisteredIncompleteOrDriftedSync,
            ["M0phH2a8iFw"] = SyncCascadeScenario.RegisteredVerifiedSync,
            ["bykZGja5ugk"] = SyncCascadeScenario.RegisteredLyricMismatch,
            ["7tC_Au7901I"] = SyncCascadeScenario.RegisteredLyricMismatch,
            ["k6x4xk2XtsY"] = SyncCascadeScenario.RegisteredVerifiedSync
        };
        foreach (var id in observed.Keys)
        {
            var reg = SyncCascadeV438.ReadRegistrationReadOnly(dir, id, out var scanned, out var exact);
            var flags = observed[id];
            var a = SyncCascadeV438.Evaluate(new SyncCascadeRequest(id, reg, flags.OptOut, flags.Budget));
            Console.WriteLine($"V438-P6 Teste 4 {id}: arquivos={scanned} exatos={exact} artist={(reg?.ArtistMatches.ToString() ?? "n/a")} " +
                $"avail={(reg?.Availability.ToString() ?? "n/a")} " + a.Format() + " plano=" + string.Join(">", a.Plan));
            check(reg != null && exact >= 1, $"V438-P6 Teste 4 {id}: entrada real com VideoId exato encontrada");
            check(a.Scenario == expected[id], $"V438-P6 Teste 4 {id}: cenário {expected[id]}");
            check(!a.ProjectionAuthority && !a.VoiceAuthority, $"V438-P6 Teste 4 {id}: projection_authority=false e voz=false");
            if (flags.OptOut) check(a.SurfacedBlocks.Contains("visual_opt_out"), $"V438-P6 Teste 4 {id}: visual_opt_out aparece no diagnóstico");
            if (flags.Budget) check(a.SurfacedBlocks.Contains("text_budget_exhausted"), $"V438-P6 Teste 4 {id}: text_budget_exhausted aparece no diagnóstico");
        }
        var other = SyncCascadeV438.ReadRegistrationReadOnly(dir, "brwscnJ8SSo", out _, out var exactOther);
        var otherAssessment = SyncCascadeV438.Evaluate(new SyncCascadeRequest("brwscnJ8SSo", other));
        Console.WriteLine($"V438-P6 Teste 4 VideoId com caixa diferente 'brwscnJ8SSo': exatos={exactOther} " + otherAssessment.Format());
        check(other == null && exactOther == 0 && otherAssessment.Scenario == SyncCascadeScenario.NoRegisteredLyric,
            "V438-P6 Teste 4 VideoId com caixa diferente não recebe letra de outra entrada");

        var live = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyravoxen", "PreparationCache");
        if (Directory.Exists(live))
        {
            foreach (var id in observed.Keys)
            {
                var reg = SyncCascadeV438.ReadRegistrationReadOnly(live, id, out var scanned, out var exact);
                var flags = observed[id];
                var a = SyncCascadeV438.Evaluate(new SyncCascadeRequest(id, reg, flags.OptOut, flags.Budget));
                Console.WriteLine($"V438-P6 Teste 4 (cache real, leitura) {id}: arquivos={scanned} exatos={exact} " + a.Format());
                check(a.Scenario == expected[id] && !a.ProjectionAuthority, $"V438-P6 Teste 4 cache real {id}: mesmo cenário da fixture");
            }
        }
        else Console.WriteLine("V438-P6 Teste 4 cache real ausente; somente fixtures verificadas");
    }

    // ---------- Test 5 ----------
    private static void GenericityGuard(Action<bool, string> check, string root)
    {
        var source = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "Services", "SyncCascadeV438.cs"));
        var forbidden = new[] { "BRWscNJ8SSo", "M0phH2a8iFw", "bykZGja5ugk", "7tC_Au7901I", "k6x4xk2XtsY",
            "Fernandinho", "Aline Barros", "Isaias Saad", "Feliz7Play", "Abdias", "Cicero", "Cícero" };
        check(forbidden.All(f => !source.Contains(f, StringComparison.OrdinalIgnoreCase)),
            "V438-P6 Teste 5 SyncCascadeV438.cs não contém música, artista ou VideoId fixo");
        check(source.Contains("public bool ProjectionAuthority => false;") && source.Contains("public bool VoiceAuthority => false;"),
            "V438-P6 Teste 5 autoridades de projeção e voz são constantes falsas");
        check(source.Contains("ArrangementCandidateRanker.Rank(") && source.Contains("TempoWarpedChromaSubsequenceMatcher.Match("),
            "V438-P6 Teste 5 cascata usa o ranker e o alinhador de croma existentes");
        var all = new[]
        {
            SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", Verified("genericVideo1"))),
            SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", Verified("genericVideo1") with { ArtistMatches = false })),
            SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", null)),
            SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideo1", Verified("zzz"))),
            SyncCascadeV438.Evaluate(new SyncCascadeRequest(null, null))
        };
        check(all.All(a => !a.ProjectionAuthority && !a.VoiceAuthority),
            "V438-P6 Teste 5 todas as avaliações retornam ProjectionAuthority=false e VoiceAuthority=false");
        var vocal = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.Vocal390.cs"));
        check(vocal.Contains("voz=false") && vocal.Contains("projection_authority=false"),
            "V438-P6 Teste 5 log V412 continua voz=false e projection_authority=false");
    }

    // ---------- helpers ----------
    // Verse + chorus + verse + chorus, triads per chord, 3 frames per chord (48 frames).
    private static readonly int[] Progression = { 0, 5, 7, 0, 9, 5, 7, 4, 2, 7, 0, 5, 9, 4, 7, 0 };

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] Song(int shift)
    {
        var frames = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        var t = 0d;
        foreach (var chord in Progression)
            for (var k = 0; k < 3; k++)
            {
                var v = new double[12];
                var root = ((chord + shift) % 12 + 12) % 12;
                var minor = chord == 9 || chord == 2 || chord == 4;
                v[root] = 1.0;
                v[(root + (minor ? 3 : 4)) % 12] = 0.7;
                v[(root + 7) % 12] = 0.8;
                frames.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(t, v));
                t += 0.25;
            }
        return frames.ToArray();
    }

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] Unrelated()
    {
        var random = new Random(4242);
        var frames = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        var t = 0d;
        for (var i = 0; i < 48; i++)
        {
            var v = new double[12];
            var a = random.Next(12);
            v[a] = 1.0;
            v[(a + random.Next(1, 12)) % 12] = 0.6;
            v[(a + random.Next(1, 12)) % 12] = 0.4;
            frames.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(t, v));
            t += 0.25;
        }
        return frames.ToArray();
    }

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] Pad(TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] inner)
    {
        var frames = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        var t = 0d;
        void Add(double[] v) { frames.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(t, v)); t += 0.25; }
        double[] Lead(int p) { var v = new double[12]; v[p] = 0.5; v[(p + 6) % 12] = 0.3; return v; }
        for (var i = 0; i < 6; i++) Add(Lead((i * 5 + 1) % 12));
        foreach (var f in inner) Add(f.Values.ToArray());
        for (var i = 0; i < 6; i++) Add(Lead((i * 7 + 3) % 12));
        return frames.ToArray();
    }

    private static string Features(int shift)
    {
        var bytes = new byte[48 * 12];
        for (var segment = 0; segment < 48; segment++)
        {
            var pitch = (segment * 5 + segment / 4 + shift) % 12;
            bytes[segment * 12 + pitch] = 15;
            bytes[segment * 12 + ((pitch + 4) % 12)] = 5;
        }
        return "chroma-features-v1:" + Convert.ToBase64String(bytes);
    }

    private static string Cover()
    {
        // Same contour as the reference for most segments, with several altered segments.
        var bytes = new byte[48 * 12];
        for (var segment = 0; segment < 48; segment++)
        {
            var pitch = (segment * 5 + segment / 4) % 12;
            if (segment % 6 == 3) pitch = (pitch + 5) % 12;
            bytes[segment * 12 + pitch] = 15;
            bytes[segment * 12 + ((pitch + 4) % 12)] = 5;
        }
        return "chroma-features-v1:" + Convert.ToBase64String(bytes);
    }

    private static string UnrelatedFeatures()
    {
        var random = new Random(731);
        var bytes = new byte[48 * 12];
        for (var segment = 0; segment < 48; segment++)
        {
            var first = random.Next(12);
            var interval = random.Next(1, 12);
            bytes[segment * 12 + first] = 15;
            bytes[segment * 12 + ((first + interval) % 12)] = 5;
        }
        return "chroma-features-v1:" + Convert.ToBase64String(bytes);
    }

    private static string? FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "src", "Lyravoxen.Desktop", "Services", "SyncCascadeV438.cs")) &&
                Directory.Exists(Path.Combine(dir.FullName, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p6")))
                return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }
}
