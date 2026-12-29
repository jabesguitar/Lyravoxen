using System.Text.Json;
using Lyravoxen.Services;

// V438-P9: propagate real preparation blocks and real 12-semitone chroma evidence
// from SyncCascadeShadowTracker to the Remote Control cascadeshadow payload.
static class ShadowPropagationP9Tests
{
    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P9 localiza a cópia de trabalho");
        if (root == null) return;
        RealBlocksToRemote(check, root);
        SemitoneEvidenceToRemote(check);
        NegativeControlAndSafety(check, root);
        SyncCascadeShadowTracker.ResetForTests();
    }

    private static void RealBlocksToRemote(Action<bool, string> check, string root)
    {
        var live = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyravoxen", "PreparationCache");
        var fixtures = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p6");
        var cache = Directory.Exists(live) ? live : fixtures;
        check(Directory.Exists(cache), "V438-P9 Teste 1 cache de preparação somente leitura disponível");

        SyncCascadeShadowTracker.ResetForTests();
        var opt = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, "M0phH2a8iFw", null, cache);
        var budget = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, "BRWscNJ8SSo", null, cache);
        var mismatch = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, "bykZGja5ugk", null, cache);
        Console.WriteLine("V438-P9 Teste 1 M0phH2a8iFw: " + opt.LogLine);
        Console.WriteLine("V438-P9 Teste 1 BRWscNJ8SSo: " + budget.LogLine);
        Console.WriteLine("V438-P9 Teste 1 bykZGja5ugk: " + mismatch.LogLine);

        using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
        var payload = doc.RootElement;
        var summary = payload.GetProperty("summary").GetString() ?? "";
        Console.WriteLine("V438-P9 Teste 1 summary: " + summary);

        var pedidos = Entry(payload, "pedidos");
        var proxima = Entry(payload, "proxima_musica");
        var aoVivo = Entry(payload, "ao_vivo_youtube");

        check(pedidos.GetProperty("videoId").GetString() == "M0phH2a8iFw" &&
              pedidos.GetProperty("scenario").GetString() == nameof(SyncCascadeScenario.RegisteredVerifiedSync) &&
              Blocks(pedidos).Contains("visual_opt_out"),
            "V438-P9 Teste 1 M0phH2a8iFw chega ao remoto com VideoId exato, cenário verificado e visual_opt_out");
        check(proxima.GetProperty("videoId").GetString() == "BRWscNJ8SSo" &&
              proxima.GetProperty("scenario").GetString() == nameof(SyncCascadeScenario.RegisteredIncompleteOrDriftedSync) &&
              Blocks(proxima).Contains("text_budget_exhausted"),
            "V438-P9 Teste 1 BRWscNJ8SSo chega ao remoto com sincronização incompleta e text_budget_exhausted");
        check(aoVivo.GetProperty("videoId").GetString() == "bykZGja5ugk" &&
              aoVivo.GetProperty("scenario").GetString() == nameof(SyncCascadeScenario.RegisteredLyricMismatch) &&
              Blocks(aoVivo).Contains("text_budget_exhausted"),
            "V438-P9 Teste 1 bykZGja5ugk chega ao remoto em quarentena com text_budget_exhausted");
        check(summary.Contains("visual_opt_out") && summary.Contains("limite diário de busca atingido"),
            "V438-P9 Teste 1 resumo em português mostra visual_opt_out e o limite diário de busca");
        check(!payload.GetProperty("projectionAuthority").GetBoolean() && !payload.GetProperty("voiceAuthority").GetBoolean() &&
              !pedidos.GetProperty("projectionAuthority").GetBoolean() && !pedidos.GetProperty("voiceAuthority").GetBoolean(),
            "V438-P9 Teste 1 projectionAuthority=false e voiceAuthority=false no JSON remoto");

        var cased = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, "m0phH2a8iFw", null, cache);
        check(cased.VideoId == "m0phH2a8iFw" && !cased.Blocks.Contains("visual_opt_out") && cased.Scenario == nameof(SyncCascadeScenario.NoRegisteredLyric),
            "V438-P9 Teste 1 VideoId com caixa diferente não herda letra nem bloqueio da entrada exata");
    }

    private static void SemitoneEvidenceToRemote(Action<bool, string> check)
    {
        SyncCascadeShadowTracker.ResetForTests();
        const string id = "p9GenericToneSong";
        SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, id, null, null,
            new SyncCascadeRegistration(id, null, true, 1, "linha um\nlinha dois", new[] { new SyncCascadeCue(1, false), new SyncCascadeCue(2, false) }));

        var down = SyncCascadeV438.EvaluateChroma(Song(0), Pad(Song(-2)));
        var up = SyncCascadeV438.EvaluateChroma(Song(0), Pad(Song(2)));
        Console.WriteLine($"V438-P9 Teste 2 matcher -2: status={down.Status} signed={down.DetectedSemitoneShift} score={down.Score:0.000}");
        Console.WriteLine($"V438-P9 Teste 2 matcher +2: status={up.Status} signed={up.DetectedSemitoneShift} score={up.Score:0.000}");
        check(down.Status == "Matched" && down.DetectedSemitoneShift == -2, "V438-P9 Teste 2 matcher real recupera -2 semitons");
        check(up.Status == "Matched" && up.DetectedSemitoneShift == 2, "V438-P9 Teste 2 matcher real recupera +2 semitons");

        var recordedDown = SyncCascadeShadowTracker.RecordAudioAlignmentShadow(
            SyncCascadeShadowTracker.EntryAoVivoYouTube, id, down.DetectedSemitoneShift, down.Score, down.Status == "Matched");
        using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
        {
            var live = Entry(doc.RootElement, "ao_vivo_youtube");
            var summary = doc.RootElement.GetProperty("summary").GetString() ?? "";
            Console.WriteLine("V438-P9 Teste 2 summary -2: " + summary);
            check(recordedDown && live.GetProperty("detectedSemitoneShift").GetInt32() == -2 &&
                  live.GetProperty("videoId").GetString() == id,
                "V438-P9 Teste 2 remoto expõe detectedSemitoneShift=-2 para o VideoId exato");
            check(summary.Contains("tom: -2 semitons (1 tom abaixo)"),
                "V438-P9 Teste 2 resumo diz tom: -2 semitons (1 tom abaixo)");
            check(Math.Abs(live.GetProperty("confidenceScore").GetDouble() - down.Score) < 0.0001,
                "V438-P9 Teste 2 confidenceScore remoto recebe a pontuação real do alinhamento");
        }

        var recordedUp = SyncCascadeShadowTracker.RecordAudioAlignmentShadow(
            SyncCascadeShadowTracker.EntryAoVivoYouTube, id, up.DetectedSemitoneShift, up.Score, up.Status == "Matched");
        using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
        {
            var live = Entry(doc.RootElement, "ao_vivo_youtube");
            var summary = doc.RootElement.GetProperty("summary").GetString() ?? "";
            Console.WriteLine("V438-P9 Teste 2 summary +2: " + summary);
            check(recordedUp && live.GetProperty("detectedSemitoneShift").GetInt32() == 2,
                "V438-P9 Teste 2 remoto expõe detectedSemitoneShift=+2");
            check(summary.Contains("tom: +2 semitons (1 tom acima)"),
                "V438-P9 Teste 2 resumo diz tom: +2 semitons (1 tom acima)");
        }

        var wrongCase = SyncCascadeShadowTracker.RecordAudioAlignmentShadow(
            SyncCascadeShadowTracker.EntryAoVivoYouTube, id.ToUpperInvariant(), -5, 0.99, true);
        var wrongId = SyncCascadeShadowTracker.RecordAudioAlignmentShadow(
            SyncCascadeShadowTracker.EntryAoVivoYouTube, "p9OtherVideoId", -5, 0.99, true);
        var after = SyncCascadeShadowTracker.LatestFor(SyncCascadeShadowTracker.EntryAoVivoYouTube);
        check(!wrongCase && !wrongId && after?.DetectedSemitoneShift == 2 && after.VideoId == id,
            "V438-P9 Teste 2 VideoId diferente ou com outra caixa não sobrescreve o tom registrado");
    }

    private static void NegativeControlAndSafety(Action<bool, string> check, string root)
    {
        SyncCascadeShadowTracker.ResetForTests();
        const string id = "p9GenericNegative";
        SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, id, null, null,
            new SyncCascadeRegistration(id, null, true, 1, "linha um\nlinha dois", new[] { new SyncCascadeCue(1, false), new SyncCascadeCue(2, false) }));
        var unrelated = SyncCascadeV438.EvaluateChroma(Song(0), Unrelated());
        Console.WriteLine($"V438-P9 Teste 3 controle negativo: status={unrelated.Status} signed={unrelated.DetectedSemitoneShift?.ToString() ?? "n/a"} score={unrelated.Score:0.000}");
        var recorded = SyncCascadeShadowTracker.RecordAudioAlignmentShadow(
            SyncCascadeShadowTracker.EntryPedidos, id, unrelated.DetectedSemitoneShift, unrelated.Score, unrelated.Status == "Matched");
        var snap = SyncCascadeShadowTracker.LatestFor(SyncCascadeShadowTracker.EntryPedidos);
        check(unrelated.Status != "Matched" && unrelated.DetectedSemitoneShift == null && !recorded && snap?.DetectedSemitoneShift == null,
            "V438-P9 Teste 3 áudio não relacionado não grava tom falso");

        using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
        var payload = doc.RootElement;
        check(!payload.GetProperty("projectionAuthority").GetBoolean() && !payload.GetProperty("voiceAuthority").GetBoolean(),
            "V438-P9 Teste 3 projectionAuthority e voiceAuthority permanecem false");
        check(RemoteShadowCascadeStatus.SemitoneSummary(0) == "tom original (0 semitons)",
            "V438-P9 Teste 3 tom original aparece como 0 semitons");

        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        var forbidden = new[] { "BRWscNJ8SSo", "M0phH2a8iFw", "bykZGja5ugk", "7tC_Au7901I", "k6x4xk2XtsY",
            "Fernandinho", "Aline Barros", "Isaias Saad", "Feliz7Play", "Abdias", "Cicero", "Cícero" };
        foreach (var rel in new[] {
            "Services\\SyncCascadeShadowTracker.cs",
            "Services\\RemoteShadowCascadeStatus.cs",
            "Services\\SyncCascadeV438.cs",
            "MainWindow.AiStudioWorkspace.cs" })
        {
            var source = File.ReadAllText(Path.Combine(desktop, rel));
            check(forbidden.All(f => !source.Contains(f, StringComparison.OrdinalIgnoreCase)),
                "V438-P9 Teste 3 " + rel + " não contém música, artista ou VideoId fixo");
        }
        var studio = File.ReadAllText(Path.Combine(desktop, "MainWindow.AiStudioWorkspace.cs"));
        check(studio.Contains("RecordAudioAlignmentShadowFromTemporalFrames"),
            "V438-P9 Teste 3 alinhamento do Studio registra a evidência de tom em sombra");
    }

    private static JsonElement Entry(JsonElement payload, string entryPoint) =>
        payload.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == entryPoint);

    private static string[] Blocks(JsonElement entry) =>
        entry.GetProperty("blocks").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();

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

    private static string? FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "src", "Lyravoxen.Desktop", "Services", "SyncCascadeShadowTracker.cs")))
                return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }
}
