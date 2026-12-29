using System.Text;
using System.Text.Json;
using Lyravoxen.Services;

// V438-P7: shadow cascade wired into Pedidos, Próxima Música and Carregar YouTube (Ao Vivo).
// Isolated temporary cache fixtures only. No song, artist or VideoId is special-cased in production code.
static class SyncCascadeEntryPointsP7Tests
{
    private const string VerifiedId = "p7GenericVerified";
    private const string IncompleteId = "p7GenericIncomplet";
    private const string MismatchId = "p7GenericMismatch1";
    private const string NoLyricId = "p7GenericNoLyric01";

    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P7 localiza a cópia de trabalho");
        if (root == null) return;

        WiringAndAuthority(check, root);
        ExactVideoIdAndResilience(check);
        EndToEndPerEntryPoint(check, root);
        GenericityGuard(check, root);
    }

    // ---------- Test 1 ----------
    private static void WiringAndAuthority(Action<bool, string> check, string root)
    {
        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        var next = File.ReadAllText(Path.Combine(desktop, "MainWindow.NextLyrics.cs"));
        var queue = File.ReadAllText(Path.Combine(desktop, "MainWindow.RemoteQueue.cs"));
        var main = File.ReadAllText(Path.Combine(desktop, "MainWindow.xaml.cs"));

        var pedidos = Body(next, "private void PrecheckRequestLyrics()");
        check(pedidos.Contains("SyncCascadeShadowTracker.ObserveShadow(Lyravoxen.Services.SyncCascadeShadowTracker.EntryPedidos, videoId"),
            "V438-P7 Teste 1 Pedidos (PrecheckRequestLyrics) chama o rastreador sombra");
        check(pedidos.IndexOf("TryGetVideoId(request.Url) is not { } videoId", StringComparison.Ordinal) <
              pedidos.IndexOf("EntryPedidos", StringComparison.Ordinal),
            "V438-P7 Teste 1 Pedidos usa o VideoId exato extraído do pedido");

        var prepare = Body(next, "private (bool Ok, string Message) PrepareNextForRemote(");
        check(prepare.Contains("SyncCascadeShadowTracker.ObserveShadow(Lyravoxen.Services.SyncCascadeShadowTracker.EntryProximaMusica, videoId"),
            "V438-P7 Teste 1 Próxima Música (PrepareNextForRemote) chama o rastreador sombra");
        var enqueue = Body(queue, "private (bool Ok, string Message) EnqueueNextOnline(");
        check(enqueue.Contains("SyncCascadeShadowTracker.ObserveShadow(Lyravoxen.Services.SyncCascadeShadowTracker.EntryProximaMusica, videoId"),
            "V438-P7 Teste 1 Próxima Música (EnqueueNextOnline, usado por PrepareNext_Click) chama o rastreador sombra");
        var click = Body(main, "private async void PrepareNext_Click(");
        check(click.Contains("EnqueueNextOnline(videoId"),
            "V438-P7 Teste 1 PrepareNext_Click continua passando por EnqueueNextOnline");

        var load = Body(main, "private async void LoadYoutube_Click(");
        check(load.Contains("SyncCascadeShadowTracker.ObserveShadow(Lyravoxen.Services.SyncCascadeShadowTracker.EntryAoVivoYouTube, YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text)"),
            "V438-P7 Teste 1 Carregar YouTube no Ao Vivo (LoadYoutube_Click) chama o rastreador sombra");

        var wired = new[] { pedidos, prepare, enqueue, load };
        check(wired.All(b => !b.Contains("await SyncCascadeShadowTracker") && !b.Contains("EvaluateShadow(")),
            "V438-P7 Teste 1 chamadas são em segundo plano (sem await, sem avaliação síncrona na UI)");
        check(wired.Sum(b => Count(b, "SyncCascadeShadowTracker.ObserveShadow")) == 4,
            "V438-P7 Teste 1 exatamente uma chamada sombra por ponto de entrada");

        var tracker = File.ReadAllText(Path.Combine(desktop, "Services", "SyncCascadeShadowTracker.cs"));
        check(Count(tracker, "public bool ProjectionAuthority => false;") == 1 && Count(tracker, "public bool VoiceAuthority => false;") == 1,
            "V438-P7 Teste 1 snapshot sombra tem autoridades de projeção e voz constantes falsas");
        check(!tracker.Contains("library.json") || tracker.Contains("never writes the cache or library.json"),
            "V438-P7 Teste 1 rastreador não referencia library.json fora do comentário");
        check(!tracker.Contains("File.Write") && !tracker.Contains("File.Create") && !tracker.Contains("File.Delete") &&
              !tracker.Contains("File.Move") && !tracker.Contains("Directory.Create"),
            "V438-P7 Teste 1 rastreador não escreve, cria nem apaga arquivos");

        var snap = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, VerifiedId, null,
            Path.Combine(Path.GetTempPath(), "p7-missing-" + Guid.NewGuid().ToString("N")));
        check(!snap.ProjectionAuthority && !snap.VoiceAuthority &&
              snap.LogLine.Contains("projection_authority=False") && snap.LogLine.Contains("voz=False"),
            "V438-P7 Teste 1 avaliação sombra nunca concede projeção nem voz");
    }

    // ---------- Test 2 ----------
    private static void ExactVideoIdAndResilience(Action<bool, string> check)
    {
        var temp = Path.Combine(Path.GetTempPath(), "lyravoxen-p7-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            var cache = Path.Combine(temp, "cache");
            Directory.CreateDirectory(cache);
            WriteEntry(cache, "a.prep.json", VerifiedId, artistMatches: true, lines: 4, timedCues: 4);
            var before = Snapshot(cache);

            var exact = SyncCascadeShadowTracker.EvaluateShadow("pedidos", VerifiedId, "t", cache);
            check(exact.CacheFound && exact.ExactVideoIdEntries == 1 && exact.VideoId == VerifiedId &&
                  exact.Scenario == nameof(SyncCascadeScenario.RegisteredVerifiedSync),
                "V438-P7 Teste 2 VideoId exato encontra a entrada do cache");

            var upper = VerifiedId.ToUpperInvariant();
            var cased = SyncCascadeShadowTracker.EvaluateShadow("pedidos", upper, "t", cache);
            check(!cased.CacheFound && cased.ExactVideoIdEntries == 0 && cased.VideoId == upper &&
                  cased.Scenario == nameof(SyncCascadeScenario.NoRegisteredLyric),
                "V438-P7 Teste 2 VideoId com caixa diferente não é aceito (sensível a maiúsculas) e é preservado");

            foreach (var empty in new string?[] { null, "", "   " })
            {
                var s = SyncCascadeShadowTracker.EvaluateShadow("proxima_musica", empty, null, cache);
                check(!s.CacheFound && !s.ProjectionAuthority && !s.VoiceAuthority && s.DiagnosticReason.Contains("video_id_missing"),
                    $"V438-P7 Teste 2 VideoId vazio/nulo ({empty ?? "null"}) gera snapshot seguro");
            }

            var missing = SyncCascadeShadowTracker.EvaluateShadow("ao_vivo_youtube", VerifiedId, null, Path.Combine(temp, "nao-existe"));
            check(!missing.CacheFound && missing.Scenario == nameof(SyncCascadeScenario.NoRegisteredLyric) && !missing.ProjectionAuthority,
                "V438-P7 Teste 2 pasta de cache ausente gera snapshot seguro");
            var nullDir = SyncCascadeShadowTracker.EvaluateShadow("ao_vivo_youtube", VerifiedId, null, null);
            check(!nullDir.ProjectionAuthority && !nullDir.VoiceAuthority, "V438-P7 Teste 2 pasta nula gera snapshot seguro");
            var badDir = SyncCascadeShadowTracker.EvaluateShadow("ao_vivo_youtube", VerifiedId, null, "\0invalido");
            check(!badDir.ProjectionAuthority, "V438-P7 Teste 2 caminho inválido não lança exceção");

            var corrupt = Path.Combine(temp, "corrupt");
            Directory.CreateDirectory(corrupt);
            File.WriteAllText(Path.Combine(corrupt, "broken.prep.json"), "{ this is not json ");
            File.WriteAllText(Path.Combine(corrupt, "empty.prep.json"), "");
            File.WriteAllText(Path.Combine(corrupt, "array.prep.json"), "[1,2,3]");
            var c = SyncCascadeShadowTracker.EvaluateShadow("pedidos", VerifiedId, null, corrupt);
            check(!c.CacheFound && !c.ProjectionAuthority && !c.VoiceAuthority,
                "V438-P7 Teste 2 JSON corrompido é ignorado sem exceção");
            WriteEntry(corrupt, "good.prep.json", VerifiedId, artistMatches: true, lines: 4, timedCues: 4);
            var c2 = SyncCascadeShadowTracker.EvaluateShadow("pedidos", VerifiedId, null, corrupt);
            check(c2.CacheFound && c2.Scenario == nameof(SyncCascadeScenario.RegisteredVerifiedSync),
                "V438-P7 Teste 2 entrada válida ao lado de JSON corrompido ainda é lida");

            // Optional cached payload with a different VideoId is quarantined, never trusted.
            var foreign = new SyncCascadeRegistration("outroVideoId000", null, true, 1, "linha um\nlinha dois",
                new[] { new SyncCascadeCue(1, false), new SyncCascadeCue(2, false) });
            var f = SyncCascadeShadowTracker.EvaluateShadow("pedidos", VerifiedId, null, null, foreign);
            check(f.Scenario == nameof(SyncCascadeScenario.RegisteredLyricMismatch) && !f.ProjectionAuthority,
                "V438-P7 Teste 2 payload de outro VideoId fica em quarentena");

            // Background observer never throws and updates the snapshot.
            SyncCascadeShadowTracker.ResetForTests();
            var logged = new List<string>();
            var threw = false;
            try
            {
                SyncCascadeShadowTracker.ObserveShadow("pedidos", VerifiedId, null, l => { lock (logged) logged.Add(l); }, cache);
                SyncCascadeShadowTracker.ObserveShadow("pedidos", VerifiedId, null, _ => throw new InvalidOperationException("log"), cache);
                SyncCascadeShadowTracker.ObserveShadow(null!, null, null, null, "\0invalido");
            }
            catch { threw = true; }
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (DateTime.UtcNow < deadline && (SyncCascadeShadowTracker.LatestFor("pedidos") is null || SyncCascadeShadowTracker.LatestFor("desconhecida") is null))
                Thread.Sleep(20);
            check(!threw && SyncCascadeShadowTracker.LatestFor("pedidos") is { ProjectionAuthority: false },
                "V438-P7 Teste 2 observador em segundo plano não lança e atualiza o snapshot");
            lock (logged) check(logged.Count >= 1 && logged[0].StartsWith("V438-P7 sombra cascata entrada=pedidos"),
                "V438-P7 Teste 2 observador entrega linha de log estruturada");

            check(before == Snapshot(cache), "V438-P7 Teste 2 arquivos do cache não foram alterados");
        }
        finally
        {
            try { Directory.Delete(temp, true); } catch { }
        }
    }

    // ---------- Test 3 ----------
    private static void EndToEndPerEntryPoint(Action<bool, string> check, string root)
    {
        var temp = Path.Combine(Path.GetTempPath(), "lyravoxen-p7-e2e-" + Guid.NewGuid().ToString("N"));
        var cache = Path.Combine(temp, "cache");
        Directory.CreateDirectory(cache);
        try
        {
            WriteEntry(cache, "v.prep.json", VerifiedId, artistMatches: true, lines: 6, timedCues: 6);
            WriteEntry(cache, "i.prep.json", IncompleteId, artistMatches: true, lines: 6, timedCues: 0);
            WriteEntry(cache, "m.prep.json", MismatchId, artistMatches: false, lines: 6, timedCues: 6);
            WriteEntry(cache, "n.prep.json", NoLyricId, artistMatches: true, lines: 0, timedCues: 0);
            // Real read-only copies from P6 (verbatim PreparationCache entries), copied into the isolated folder.
            var real = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p6");
            foreach (var file in Directory.GetFiles(real, "*.prep.json"))
                File.Copy(file, Path.Combine(cache, "real-" + Path.GetFileName(file)));
            var before = Snapshot(cache);

            SyncCascadeShadowTracker.ResetForTests();
            var cases = new (string Id, string Scenario)[]
            {
                (VerifiedId, nameof(SyncCascadeScenario.RegisteredVerifiedSync)),
                (IncompleteId, nameof(SyncCascadeScenario.RegisteredIncompleteOrDriftedSync)),
                (MismatchId, nameof(SyncCascadeScenario.RegisteredLyricMismatch)),
                (NoLyricId, nameof(SyncCascadeScenario.NoRegisteredLyric)),
            };
            foreach (var entry in SyncCascadeShadowTracker.KnownEntryPoints)
            {
                foreach (var (id, scenario) in cases)
                {
                    var s = SyncCascadeShadowTracker.EvaluateShadow(entry, id, "titulo", cache);
                    Console.WriteLine("V438-P7 Teste 3 " + s.LogLine);
                    check(s.EntryPoint == entry && s.VideoId == id && s.Scenario == scenario && !s.ProjectionAuthority && !s.VoiceAuthority,
                        $"V438-P7 Teste 3 {entry}/{scenario}: cenário correto, VideoId preservado, sem autoridade");
                    check(ReferenceEquals(SyncCascadeShadowTracker.LatestFor(entry), s),
                        $"V438-P7 Teste 3 {entry}/{scenario}: snapshot somente leitura da entrada atualizado");
                }
            }
            var view = SyncCascadeShadowTracker.ReadOnlySnapshotByEntryPoint();
            check(view.Count == 3 && SyncCascadeShadowTracker.KnownEntryPoints.All(e => view.ContainsKey(e) && view[e].VideoId == NoLyricId),
                "V438-P7 Teste 3 visão somente leitura por ponto de entrada (para V438-P8) tem as 3 entradas");
            check(SyncCascadeShadowTracker.Latest is { EntryPoint: "ao_vivo_youtube" },
                "V438-P7 Teste 3 último snapshot global corresponde à última avaliação");

            // Real fixtures: classification must match P6 and stay shadow-only.
            var realExpected = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var file in Directory.GetFiles(real, "*.prep.json"))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                var vid = doc.RootElement.GetProperty("VideoId").GetString()!;
                var reg = SyncCascadeV438.ReadRegistrationReadOnly(real, vid, out _, out _);
                realExpected[vid] = SyncCascadeV438.Evaluate(new SyncCascadeRequest(vid, reg)).Scenario.ToString();
            }
            foreach (var (vid, scenario) in realExpected)
            {
                var s = SyncCascadeShadowTracker.EvaluateShadow("ao_vivo_youtube", vid, null, cache);
                Console.WriteLine("V438-P7 Teste 3 real " + s.LogLine);
                check(s.CacheFound && s.Scenario == scenario && !s.ProjectionAuthority && !s.VoiceAuthority,
                    $"V438-P7 Teste 3 cache real {vid}: sombra igual à cascata P6 ({scenario})");
            }
            check(realExpected.Count > 0, "V438-P7 Teste 3 fixtures reais P6 disponíveis");
            check(before == Snapshot(cache), "V438-P7 Teste 3 cache isolado não foi alterado pela sombra");
        }
        finally
        {
            try { Directory.Delete(temp, true); } catch { }
        }
    }

    // ---------- Test 4 ----------
    private static void GenericityGuard(Action<bool, string> check, string root)
    {
        var forbidden = new[] { "BRWscNJ8SSo", "M0phH2a8iFw", "bykZGja5ugk", "7tC_Au7901I", "k6x4xk2XtsY",
            "Fernandinho", "Aline Barros", "Isaias Saad", "Feliz7Play", "Abdias", "Cicero", "Cícero" };
        foreach (var name in new[] { "SyncCascadeV438.cs", "SyncCascadeShadowTracker.cs" })
        {
            var source = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "Services", name));
            check(forbidden.All(f => !source.Contains(f, StringComparison.OrdinalIgnoreCase)),
                $"V438-P7 Teste 4 {name} não contém música, artista ou VideoId fixo");
        }
    }

    // ---------- helpers ----------
    private static string Body(string source, string signature)
    {
        var start = source.IndexOf(signature, StringComparison.Ordinal);
        if (start < 0) return "";
        var open = source.IndexOf('{', start);
        if (open < 0) return "";
        var depth = 0;
        for (var i = open; i < source.Length; i++)
        {
            if (source[i] == '{') depth++;
            else if (source[i] == '}' && --depth == 0) return source.Substring(open, i - open + 1);
        }
        return source.Substring(open);
    }

    private static int Count(string text, string needle)
    {
        var n = 0;
        for (var i = text.IndexOf(needle, StringComparison.Ordinal); i >= 0; i = text.IndexOf(needle, i + needle.Length, StringComparison.Ordinal)) n++;
        return n;
    }

    private static void WriteEntry(string dir, string file, string videoId, bool artistMatches, int lines, int timedCues)
    {
        var text = string.Join("\n", Enumerable.Range(1, lines).Select(i => "linha generica numero " + i));
        var cues = Enumerable.Range(1, timedCues).Select(i => new { Seconds = (double?)(i * 3.0), NeedsReview = false }).ToArray();
        var json = JsonSerializer.Serialize(new
        {
            SchemaVersion = 3,
            VideoId = videoId,
            SourceVideoId = "",
            CreatedAtUtc = "2026-12-01T00:00:00Z",
            Availability = timedCues > 0 ? 1 : 2,
            ArtistMatches = artistMatches,
            PlainText = text,
            Cues = cues
        });
        File.WriteAllText(Path.Combine(dir, file), json, new UTF8Encoding(false));
    }

    private static string Snapshot(string dir) =>
        string.Join("|", Directory.GetFiles(dir).OrderBy(f => f, StringComparer.Ordinal)
            .Select(f => Path.GetFileName(f) + ":" + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(f))) + ":" + File.GetLastWriteTimeUtc(f).Ticks));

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
