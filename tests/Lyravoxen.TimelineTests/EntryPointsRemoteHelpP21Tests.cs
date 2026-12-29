using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using Lyravoxen;
using Lyravoxen.Services;

// V438-P21: end-to-end audit of Pedidos -> Próxima Música -> Carregar YouTube no Ao Vivo,
// the Remote Control ✨ IA shadow panel and the Help tab. All VideoIds below are synthetic.
static class EntryPointsRemoteHelpP21Tests
{
    private const string SongX = "p21CicloVideoX";
    private const string SongA = "p21PedidoVideoA";
    private const string SongB = "p21ProximaVideoB";
    private const string SongC = "p21AoVivoVideoC";
    private const string CaseLower = "p21casevideo";
    private const string CaseUpper = "P21CASEVIDEO";

    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P21 localiza a cópia de trabalho");
        if (root == null) return;
        HooksAudit(check, root);
        Lifecycle(check);
        LateOlderEvaluation(check);
        QuotaHint(check);
        HttpLoopback(check);
        HelpAudit(check, root);
        SyncCascadeShadowTracker.ResetForTests();
    }

    private static string TempCache()
    {
        var dir = Path.Combine(Path.GetTempPath(), "lyravoxen-p21-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static string Desktop(string root) => Path.Combine(root, "src", "Lyravoxen.Desktop");

    private static void HooksAudit(Action<bool, string> check, string root)
    {
        var desktop = Desktop(root);
        var files = Directory.GetFiles(desktop, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar) &&
                        !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar))
            .ToArray();
        var hooks = files.SelectMany(f => File.ReadAllLines(f).Select((line, i) => (File: Path.GetFileName(f), Line: line.Trim())))
            .Where(x => x.Line.Contains("SyncCascadeShadowTracker.ObserveShadow(", StringComparison.Ordinal) &&
                        !x.Line.Contains("internal static void ObserveShadow", StringComparison.Ordinal))
            .ToArray();
        check(hooks.Any(h => h.File == "MainWindow.NextLyrics.cs" && h.Line.Contains("EntryPedidos", StringComparison.Ordinal)),
            "V438-P21 Teste 1 Pedidos registra a sombra (MainWindow.NextLyrics.cs)");
        check(hooks.Count(h => h.Line.Contains("EntryProximaMusica", StringComparison.Ordinal)) >= 2,
            "V438-P21 Teste 1 Próxima Música registra a sombra (preparar próxima e fila do Controle Remoto)");
        check(hooks.Any(h => h.File == "MainWindow.xaml.cs" && h.Line.Contains("EntryAoVivoYouTube", StringComparison.Ordinal) &&
                             h.Line.Contains("YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text)", StringComparison.Ordinal)),
            "V438-P21 Teste 1 Carregar YouTube no Ao Vivo registra a sombra com o VideoId exato do link");
        check(hooks.All(h => !h.Line.Contains("ToLower", StringComparison.Ordinal) && !h.Line.Contains("ToUpper", StringComparison.Ordinal)),
            "V438-P21 Teste 1 nenhum ponto de entrada altera maiúsculas/minúsculas do VideoId");

        var tracker = File.ReadAllText(Path.Combine(desktop, "Services", "SyncCascadeShadowTracker.cs"));
        var observe = tracker.Substring(tracker.IndexOf("internal static void ObserveShadow", StringComparison.Ordinal));
        observe = observe.Substring(0, observe.IndexOf("internal static SyncCascadeShadowSnapshot EvaluateShadow", StringComparison.Ordinal));
        var catches = observe.Split("catch").Length - 1;
        check(catches >= 3 && !observe.Contains("throw;", StringComparison.Ordinal),
            "V438-P21 Teste 1 ObserveShadow engole qualquer falha (nunca quebra player, Pedidos ou Próxima Música)");

        var ids = new[] { "M0phH2a8iFw", "4zIwbXuygkY", "BRWscNJ8SSo", "bykZGja5ugk", "RytlJWSwdio", "Xbk_3GgFEBs", "i0xHILkhiQs" };
        var shadow = new[] { "Services\\SyncCascadeShadowTracker.cs", "Services\\RemoteShadowCascadeStatus.cs" }
            .Select(f => Path.Combine(desktop, f)).ToArray();
        check(shadow.All(f => { var t = File.ReadAllText(f); return ids.All(id => !t.Contains(id, StringComparison.Ordinal)); }),
            "V438-P21 Teste 1 nenhum VideoId fixo nos arquivos sombra");
    }

    private static JsonElement History(JsonDocument doc) => doc.RootElement.GetProperty("recentHistory");

    private static void Lifecycle(Action<bool, string> check)
    {
        var cache = TempCache();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            // Pedidos: song X arrives together with other requests.
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, SongA, "Pedido A", cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, SongX, "Musica X", cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, CaseLower, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, CaseUpper, null, cache);
            using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
            {
                var rows = History(doc).EnumerateArray().ToArray();
                check(rows.Count(h => h.GetProperty("videoId").GetString() == SongX) == 1 &&
                      rows.Single(h => h.GetProperty("videoId").GetString() == SongX).GetProperty("entryPoint").GetString() == "pedidos",
                    "V438-P21 Teste 2 etapa Pedidos: música X aparece uma vez, como Pedidos");
            }

            // Próxima Música: X is prepared as next, plus another next song.
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, SongX, "Musica X", cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, SongB, "Proxima B", cache);
            using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
            {
                var rows = History(doc).EnumerateArray().ToArray();
                var x = rows.Where(h => h.GetProperty("videoId").GetString() == SongX).ToArray();
                check(x.Length == 1 && x[0].GetProperty("entryPoint").GetString() == "proxima_musica",
                    "V438-P21 Teste 2 etapa Próxima Música: música X continua uma única linha, atualizada para Próxima Música");
                check(rows.Any(h => h.GetProperty("videoId").GetString() == SongA),
                    "V438-P21 Teste 2 etapa Próxima Música: pedido anterior A continua no histórico");
            }

            // Ao Vivo: X is loaded, plus another live song.
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, SongX, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, SongC, null, cache);
            using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
            {
                var r = doc.RootElement;
                var rows = History(doc).EnumerateArray().ToArray();
                var ids = rows.Select(h => h.GetProperty("videoId").GetString()!).ToArray();
                var x = rows.Where(h => h.GetProperty("videoId").GetString() == SongX).ToArray();
                check(x.Length == 1 && x[0].GetProperty("entryPoint").GetString() == "ao_vivo_youtube" &&
                      x[0].GetProperty("entryLabel").GetString() == "Carregar YouTube no Ao Vivo",
                    "V438-P21 Teste 2 etapa Ao Vivo: música X continua uma única linha, atualizada para Carregar YouTube no Ao Vivo");
                check(new[] { SongA, SongB, SongC, CaseLower, CaseUpper }.All(id => ids.Contains(id, StringComparer.Ordinal)),
                    "V438-P21 Teste 2 ciclo completo não perde as outras músicas distintas (A, B, C e variantes de caixa)");
                check(ids.Distinct(StringComparer.Ordinal).Count() == ids.Length,
                    "V438-P21 Teste 2 histórico do Controle Remoto sem VideoId repetido");
                check(ids.Contains(CaseLower, StringComparer.Ordinal) && ids.Contains(CaseUpper, StringComparer.Ordinal) &&
                      rows.Where(h => h.GetProperty("videoId").GetString() == CaseUpper).All(h => h.GetProperty("entryPoint").GetString() == "pedidos"),
                    "V438-P21 Teste 2 VideoId exato e sensível a maiúsculas/minúsculas (não mistura músicas)");
                check(rows.All(h => !h.GetProperty("projectionAuthority").GetBoolean() && !h.GetProperty("voiceAuthority").GetBoolean()) &&
                      !r.GetProperty("projectionAuthority").GetBoolean() && !r.GetProperty("voiceAuthority").GetBoolean(),
                    "V438-P21 Teste 2 ciclo mantém projectionAuthority=false e voiceAuthority=false");
                var summary = r.GetProperty("summary").GetString() ?? "";
                check(summary.Split(SongX).Length - 1 <= 2 && summary.Contains("Histórico recente"),
                    "V438-P21 Teste 2 resumo do painel não repete a música X em várias linhas do histórico");
            }

            // Bounded to 6 distinct VideoIds.
            for (var i = 0; i < 7; i++)
                SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, "p21LimiteVideo" + i, null, cache);
            using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
            {
                var ids = History(doc).EnumerateArray().Select(h => h.GetProperty("videoId").GetString()!).ToArray();
                check(ids.Length == 6 && ids.Distinct(StringComparer.Ordinal).Count() == 6 && ids.Contains("p21LimiteVideo6") &&
                      !ids.Contains(SongX) && !ids.Contains(SongA),
                    "V438-P21 Teste 2 histórico do Controle Remoto limitado a 6 vídeos diferentes, os mais recentes");
            }
        }
        finally { try { Directory.Delete(cache, true); } catch { } }
    }

    private static void LateOlderEvaluation(Action<bool, string> check)
    {
        var history = new List<SyncCascadeShadowSnapshot>();
        SyncCascadeShadowSnapshot Make(string entry, string id, int minute) =>
            new(entry, id, null, nameof(SyncCascadeScenario.NoRegisteredLyric), "Rejected", 0d, null, Array.Empty<string>(),
                "teste", false, 0, 0, new DateTime(2026, 12, 27, 12, minute, 0, DateTimeKind.Utc));
        // Simulate an older Pedidos evaluation of X finishing after X already reached Ao Vivo:
        // the tracker now orders by evaluation sequence, so the newer Ao Vivo row comes first.
        var cache = TempCache();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, SongX, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, SongX, null, cache);
            var stored = SyncCascadeShadowTracker.ReadOnlyRecentHistory().Where(h => h.VideoId == SongX).ToArray();
            check(stored.Length >= 1 && stored[0].EntryPoint == SyncCascadeShadowTracker.EntryAoVivoYouTube,
                "V438-P21 Teste 3 histórico interno lista primeiro a avaliação mais recente da música X");
        }
        finally { try { Directory.Delete(cache, true); } catch { } }

        history.Add(Make(SyncCascadeShadowTracker.EntryAoVivoYouTube, SongX, 5));
        history.Add(Make(SyncCascadeShadowTracker.EntryPedidos, SongA, 4));
        history.Add(Make(SyncCascadeShadowTracker.EntryPedidos, SongX, 1));
        history.Add(Make(SyncCascadeShadowTracker.EntryProximaMusica, SongX, 3));
        var collapsed = RemoteShadowCascadeStatus.CollapseHistoryByVideo(history);
        check(collapsed.Count == 2 && collapsed[0].VideoId == SongX && collapsed[0].EntryPoint == SyncCascadeShadowTracker.EntryAoVivoYouTube &&
              collapsed[1].VideoId == SongA,
            "V438-P21 Teste 3 uma linha por VideoId, com a entrada mais recente, sem perder outra música");
    }

    private static void QuotaHint(Action<bool, string> check)
    {
        var cache = TempCache();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, "p21CotaVideo", null, cache, null, null, true);
            using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
            var r = doc.RootElement;
            var hint = r.GetProperty("operatorHint").GetString() ?? "";
            var entryHint = r.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == "pedidos")
                .GetProperty("operatorHint").GetString() ?? "";
            foreach (var h in new[] { hint, entryHint })
            {
                check(h.Contains("Cota diária local de texto esgotada") && h.Contains("00h00 UTC") && h.Contains("21h00") && h.Contains("Fortaleza"),
                    "V438-P21 Teste 4 orientação da cota diária informa a renovação às 00h00 UTC (21h00 em Fortaleza)");
                check(h.Contains("letra já salva") && h.Contains("cole a letra manualmente"),
                    "V438-P21 Teste 4 orientação da cota diária sugere letra salva ou colar a letra manualmente");
            }
            check((r.GetProperty("summary").GetString() ?? "").Contains("21h00"),
                "V438-P21 Teste 4 resumo do painel mostra o horário de renovação da cota");
        }
        finally { try { Directory.Delete(cache, true); } catch { } }
    }

    private static void HttpLoopback(Action<bool, string> check)
    {
        var previousLoopback = Environment.GetEnvironmentVariable("LYRAVOXEN_REMOTE_LOOPBACK");
        Environment.SetEnvironmentVariable("LYRAVOXEN_REMOTE_LOOPBACK", "1");
        const string pin = "482615";
        RemoteControlServer? server = null;
        var cache = TempCache();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, SongX, "<img src=x onerror=alert(1)>", cache, null, null, true);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, SongX, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, SongX, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, SongA, null, cache, null, null, true);

            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            var freePort = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();
            server = new RemoteControlServer(pin);
            server.Handler = (command, argument) => Task.FromResult(
                command == RemoteShadowCascadeStatus.Command ? RemoteShadowCascadeStatus.BuildJson() : "comando de teste não tratado");
            server.Start(freePort);
            var baseUrl = "http://127.0.0.1:" + server.Port;
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };

            var noPin = http.GetAsync(baseUrl + "/api?c=cascadeshadow").GetAwaiter().GetResult();
            check(noPin.StatusCode == HttpStatusCode.Unauthorized, "V438-P21 Teste 5 /api?c=cascadeshadow sem PIN responde 401");

            var api = http.GetAsync(baseUrl + "/api?pin=" + pin + "&c=cascadeshadow").GetAwaiter().GetResult();
            var body = api.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            check(api.StatusCode == HttpStatusCode.OK, "V438-P21 Teste 5 /api?c=cascadeshadow com PIN responde 200");
            using var outer = JsonDocument.Parse(body);
            using var inner = JsonDocument.Parse(outer.RootElement.GetProperty("status").GetString() ?? "{}");
            var s = inner.RootElement;
            check(outer.RootElement.GetProperty("ok").GetBoolean() && s.GetProperty("readOnly").GetBoolean() &&
                  !s.GetProperty("projectionAuthority").GetBoolean() && !s.GetProperty("voiceAuthority").GetBoolean(),
                "V438-P21 Teste 5 JSON válido, somente leitura, projectionAuthority=false e voiceAuthority=false");
            var hint = s.GetProperty("operatorHint").GetString() ?? "";
            check(hint.Contains("00h00 UTC") && hint.Contains("21h00") && hint.Contains("Fortaleza"),
                "V438-P21 Teste 5 resposta HTTP traz operatorHint com o horário de renovação da cota");
            var ids = s.GetProperty("recentHistory").EnumerateArray().Select(h => h.GetProperty("videoId").GetString()).ToArray();
            check(ids.Count(id => id == SongX) == 1 && ids.Contains(SongA) && s.GetProperty("recentHistoryLimit").GetInt32() == 6,
                "V438-P21 Teste 5 resposta HTTP traz recentHistory com a música X uma única vez e o pedido A");
            check(s.GetProperty("recentHistory").EnumerateArray().Single(h => h.GetProperty("videoId").GetString() == SongX)
                    .GetProperty("entryPoint").GetString() == "ao_vivo_youtube",
                "V438-P21 Teste 5 linha da música X mostra a entrada mais recente (Ao Vivo)");

            var home = http.GetAsync(baseUrl + "/").GetAwaiter().GetResult();
            var html = home.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            check(home.StatusCode == HttpStatusCode.OK && html.Contains("id=\"remoteShadowCascadeState\"") && html.Contains("refreshRemoteShadowCascade()"),
                "V438-P21 Teste 5 página do Controle Remoto mantém o painel de diagnóstico em sombra da aba ✨ IA");
            var fn = html.Substring(html.IndexOf("async function refreshRemoteShadowCascade()", StringComparison.Ordinal));
            fn = fn.Substring(0, fn.IndexOf("async function act(", StringComparison.Ordinal));
            check(fn.Contains("target.textContent=s.summary") && !fn.Contains("innerHTML") && !fn.Contains("insertAdjacentHTML"),
                "V438-P21 Teste 5 painel ✨ IA escreve o diagnóstico com textContent (sem innerHTML, sem XSS)");
            check(fn.Contains("s.projectionAuthority!==false||s.voiceAuthority!==false"),
                "V438-P21 Teste 5 painel ✨ IA só mostra o diagnóstico quando projectionAuthority=false e voiceAuthority=false");
            check(html.Contains("projection_authority=false, voz=false"),
                "V438-P21 Teste 5 painel ✨ IA informa claramente projection_authority=false e voz=false");
            check(!html.Contains("<img src=x onerror", StringComparison.Ordinal),
                "V438-P21 Teste 5 título de música não é embutido no HTML do Controle Remoto");
            check(html.Contains("00h00 UTC") && html.Contains("21h00 no horário de Fortaleza"),
                "V438-P21 Teste 5 Ajuda do Controle Remoto informa a renovação da cota às 21h00 em Fortaleza");
        }
        catch (Exception ex)
        {
            check(false, "V438-P21 Teste 5 HTTP loopback falhou: " + ex.GetType().Name + " " + ex.Message);
        }
        finally
        {
            try { server?.Dispose(); } catch { }
            Environment.SetEnvironmentVariable("LYRAVOXEN_REMOTE_LOOPBACK", previousLoopback);
            try { Directory.Delete(cache, true); } catch { }
        }
    }

    private static void HelpAudit(Action<bool, string> check, string root)
    {
        var help = File.ReadAllText(Path.Combine(Desktop(root), "MainWindow.Help.cs"));
        check(help.Contains("Pedidos") && help.Contains("Próxima Música") && help.Contains("Carregar YouTube no Ao Vivo"),
            "V438-P21 Teste 6 Ajuda documenta as 3 entradas");
        check(help.Contains("letra verificada", StringComparison.OrdinalIgnoreCase) &&
              help.Contains("sincronização incompleta", StringComparison.OrdinalIgnoreCase) &&
              help.Contains("quarentena", StringComparison.OrdinalIgnoreCase) &&
              help.Contains("sem letra", StringComparison.OrdinalIgnoreCase),
            "V438-P21 Teste 6 Ajuda documenta as 4 situações do diagnóstico");
        check(help.Contains("✨ IA") && help.Contains("histórico recente") && help.Contains("até 6 vídeos diferentes"),
            "V438-P21 Teste 6 Ajuda documenta o histórico de 6 vídeos da aba ✨ IA do Controle Remoto");
        check(help.Contains("Cada música aparece uma única vez nesse histórico"),
            "V438-P21 Teste 6 Ajuda explica que cada música aparece uma única vez no histórico");
        check(help.Contains("00h00 UTC") && help.Contains("21h00 no horário de Fortaleza") && help.Contains("cole a letra manualmente"),
            "V438-P21 Teste 6 Ajuda informa a renovação da cota diária (00h00 UTC / 21h00 em Fortaleza) e a alternativa manual");
        check(help.Contains("R1/R2") && help.Contains("voz"),
            "V438-P21 Teste 6 Ajuda mantém o aviso de sombra (sem voz, R1/R2 preservados)");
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
