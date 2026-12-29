using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using Lyravoxen;
using Lyravoxen.Services;

// V438-P16: legacy VideoId audit (read-only source check), bounded multi-entry shadow history
// across Pedidos, Próxima Música and Ao Vivo, plain-Portuguese operator hints for real blocks,
// and a real loopback HTTP check of /api?c=cascadeshadow. All VideoIds below are synthetic.
static class EarlyPrepAndLegacyAuditP16Tests
{
    private const string PedidoA = "p16PedidoVideoA";
    private const string PedidoB = "p16PedidoVideoB";
    private const string PedidoC = "p16PedidoVideoC";
    private const string NextSong = "p16ProximaVideoD";
    private const string LiveSong = "p16AoVivoVideoE";
    private const string CaseLower = "p16casevideo";
    private const string CaseUpper = "P16CASEVIDEO";

    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P16 localiza a cópia de trabalho");
        if (root == null) return;
        LegacyAudit(check, root);
        HistoryAcrossEntries(check);
        CaseSensitiveIsolation(check);
        BoundedHistory(check);
        OperatorHints(check);
        HttpLoopback(check);
        SyncCascadeShadowTracker.ResetForTests();
    }

    private static void LegacyAudit(Action<bool, string> check, string root)
    {
        var ids = new[] { "M0phH2a8iFw", "4zIwbXuygkY", "BRWscNJ8SSo", "k6x4xk2XtsY", "7tC_Au7901I",
            "LQTGoAQFgwI", "VBeW9KIuwjs", "bykZGja5ugk", "RytlJWSwdio", "DdRkpUyrqcA" };
        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        var shadowFiles = Directory.GetFiles(Path.Combine(desktop, "Services"), "SyncCascade*.cs")
            .Concat(new[] { Path.Combine(desktop, "Services", "RemoteShadowCascadeStatus.cs") })
            .Concat(Directory.GetFiles(desktop, "Field438*.cs", SearchOption.TopDirectoryOnly))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        check(shadowFiles.Length >= 3, "V438-P16 Teste 1 arquivos sombra/Field438 localizados (" + shadowFiles.Length + ")");
        var dirty = shadowFiles.Where(f => { var t = File.ReadAllText(f); return ids.Any(id => t.Contains(id, StringComparison.Ordinal)); })
            .Select(Path.GetFileName).ToArray();
        check(dirty.Length == 0, "V438-P16 Teste 1 zero VideoId fixo nos arquivos sombra e Field438" + (dirty.Length == 0 ? "" : ": " + string.Join(",", dirty)));

        var legacy = new[] { "M0phH2a8iFw", "4zIwbXuygkY" };
        var srcHits = Directory.GetFiles(Path.Combine(root, "src"), "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar) &&
                        !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar))
            .Where(f => { var t = File.ReadAllText(f); return legacy.Any(id => t.Contains(id, StringComparison.Ordinal)); })
            .Select(f => Path.GetRelativePath(root, f)).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        foreach (var f in srcHits) Console.WriteLine("V438-P16 auditoria legado src: " + f);
        check(srcHits.All(f => !f.Contains("SyncCascade", StringComparison.Ordinal) && !f.Contains("RemoteShadowCascadeStatus", StringComparison.Ordinal) &&
                               !Path.GetFileName(f).StartsWith("Field438", StringComparison.Ordinal)),
            "V438-P16 Teste 1 nenhum arquivo legado com VideoId fixo está no caminho sombra da cascata");
    }

    private static string TempCache()
    {
        var dir = Path.Combine(Path.GetTempPath(), "lyravoxen-p16-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static void HistoryAcrossEntries(Action<bool, string> check)
    {
        var cache = TempCache();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, LiveSong, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, PedidoA, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, PedidoB, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, PedidoC, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, NextSong, null, cache);

            var history = SyncCascadeShadowTracker.ReadOnlyRecentHistory();
            var ids = history.Select(h => h.VideoId).ToArray();
            check(new[] { LiveSong, PedidoA, PedidoB, PedidoC, NextSong }.All(id => ids.Contains(id, StringComparer.Ordinal)),
                "V438-P16 Teste 2 histórico guarda os 3 pedidos, a próxima música e o Ao Vivo");
            check(history.Any(h => h.VideoId == LiveSong && h.EntryPoint == SyncCascadeShadowTracker.EntryAoVivoYouTube) &&
                  history.Count(h => h.EntryPoint == SyncCascadeShadowTracker.EntryPedidos) == 3 &&
                  history.Any(h => h.VideoId == NextSong && h.EntryPoint == SyncCascadeShadowTracker.EntryProximaMusica),
                "V438-P16 Teste 2 cada item do histórico mantém a sua entrada de origem");
            check(history.All(h => !h.ProjectionAuthority && !h.VoiceAuthority),
                "V438-P16 Teste 2 histórico mantém projection_authority=false e voz=false");

            using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
            var r = doc.RootElement;
            var entries = r.GetProperty("entries").EnumerateArray().ToDictionary(x => x.GetProperty("entryPoint").GetString()!, x => x);
            check(entries["pedidos"].GetProperty("videoId").GetString() == PedidoC,
                "V438-P16 Teste 2 linha de Pedidos continua mostrando o último pedido (compatível)");
            var recent = r.GetProperty("recentHistory").EnumerateArray().ToArray();
            check(recent.Any(h => h.GetProperty("videoId").GetString() == PedidoA) &&
                  recent.Any(h => h.GetProperty("videoId").GetString() == PedidoB) &&
                  recent.Any(h => h.GetProperty("videoId").GetString() == LiveSong),
                "V438-P16 Teste 2 cascadeshadow expõe recentHistory com pedidos anteriores e o Ao Vivo");
            check(recent.All(h => !h.GetProperty("projectionAuthority").GetBoolean() && !h.GetProperty("voiceAuthority").GetBoolean()),
                "V438-P16 Teste 2 recentHistory é somente sombra (projectionAuthority=false, voiceAuthority=false)");
            check(r.GetProperty("recentHistoryLimit").GetInt32() == 6, "V438-P16 Teste 2 limite do histórico é 6 vídeos");
            var summary = r.GetProperty("summary").GetString() ?? "";
            check(summary.Contains("Histórico recente") && summary.Contains(PedidoA) && summary.Contains(LiveSong) && summary.Contains("somente leitura"),
                "V438-P16 Teste 2 resumo mostrado no painel do Controle Remoto inclui o histórico recente");
            check(r.GetProperty("latest").GetProperty("videoId").GetString() == NextSong,
                "V438-P16 Teste 2 latest continua sendo a avaliação mais recente");
        }
        finally { try { Directory.Delete(cache, true); } catch { } }
    }

    private static void CaseSensitiveIsolation(Action<bool, string> check)
    {
        var cache = TempCache();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, CaseLower, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, CaseUpper, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, CaseLower, null, cache);
            var history = SyncCascadeShadowTracker.ReadOnlyRecentHistory();
            check(history.Count(h => h.VideoId == CaseLower) == 2 && history.Count(h => h.VideoId == CaseUpper) == 1,
                "V438-P16 Teste 3 VideoIds que diferem só por maiúsculas/minúsculas ficam separados");
            check(history.Where(h => h.VideoId == CaseUpper).All(h => h.EntryPoint == SyncCascadeShadowTracker.EntryPedidos),
                "V438-P16 Teste 3 o mesmo VideoId em outra entrada não troca o VideoId");
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, CaseLower, null, cache);
            history = SyncCascadeShadowTracker.ReadOnlyRecentHistory();
            check(history.Count(h => h.EntryPoint == SyncCascadeShadowTracker.EntryPedidos && h.VideoId == CaseLower) == 1,
                "V438-P16 Teste 3 reavaliar o mesmo vídeo na mesma entrada não duplica o histórico");
        }
        finally { try { Directory.Delete(cache, true); } catch { } }
    }

    private static void BoundedHistory(Action<bool, string> check)
    {
        var cache = TempCache();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            for (var i = 0; i < 9; i++)
                SyncCascadeShadowTracker.EvaluateShadow(i % 2 == 0 ? SyncCascadeShadowTracker.EntryPedidos : SyncCascadeShadowTracker.EntryProximaMusica,
                    "p16LimiteVideo" + i, null, cache);
            var history = SyncCascadeShadowTracker.ReadOnlyRecentHistory();
            var distinct = history.Select(h => h.VideoId).Distinct(StringComparer.Ordinal).ToArray();
            check(distinct.Length == 6 && distinct.Contains("p16LimiteVideo8") && !distinct.Contains("p16LimiteVideo0") && !distinct.Contains("p16LimiteVideo2"),
                "V438-P16 Teste 4 histórico limitado aos 6 VideoIds mais recentes");
        }
        finally { try { Directory.Delete(cache, true); } catch { } }
    }

    private static void OperatorHints(Action<bool, string> check)
    {
        var cache = TempCache();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, "p16CotaVideo", null, cache, null, null, true);
            using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
            {
                var p = doc.RootElement.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == "pedidos");
                var hint = p.GetProperty("operatorHint").GetString() ?? "";
                check(p.GetProperty("blocks").EnumerateArray().Any(b => b.GetString() == "text_budget_exhausted") &&
                      hint.Contains("Cota diária local de texto esgotada") && hint.Contains("virada do dia"),
                    "V438-P16 Teste 5 text_budget_exhausted gera orientação em português sobre a cota diária");
                check((doc.RootElement.GetProperty("summary").GetString() ?? "").Contains("O que fazer"),
                    "V438-P16 Teste 5 resumo do painel mostra a linha O que fazer");
            }

            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, "p16VisualVideo", null, cache, null, true, null);
            using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
            {
                var p = doc.RootElement.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == "proxima_musica");
                var hint = p.GetProperty("operatorHint").GetString() ?? "";
                check(p.GetProperty("blocks").EnumerateArray().Any(b => b.GetString() == "visual_opt_out") &&
                      hint.Contains("Leitura visual pausada") && hint.Contains("recording-lyrics-holds"),
                    "V438-P16 Teste 5 visual_opt_out gera orientação em português sobre a leitura visual");
            }

            SyncCascadeShadowTracker.ResetForTests();
            var lyric = "Linha um da letra sintetica\nLinha dois da letra sintetica\nLinha tres da letra sintetica";
            var mismatch = new SyncCascadeRegistration("p16QuarentenaVideo", "p16QuarentenaVideo", false, 2, lyric, null);
            var snap = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, "p16QuarentenaVideo", null, cache, mismatch);
            using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
            {
                var p = doc.RootElement.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == "ao_vivo_youtube");
                var hint = p.GetProperty("operatorHint").GetString() ?? "";
                check(snap.Scenario == nameof(SyncCascadeScenario.RegisteredLyricMismatch) && hint.Contains("quarentena") && hint.Contains("projeção errada"),
                    "V438-P16 Teste 5 letra de outro artista (ArtistMatches=false) gera orientação de quarentena");
            }

            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, "p16SemLetraVideo", null, cache);
            using (var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson()))
            {
                var r = doc.RootElement;
                var p = r.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == "pedidos");
                var hint = p.GetProperty("operatorHint").GetString() ?? "";
                check(!p.GetProperty("cacheFound").GetBoolean() && hint.Contains("Não há letra salva para este vídeo"),
                    "V438-P16 Teste 5 vídeo sem letra no cache gera orientação de cadastrar a letra");
                check(r.GetProperty("readOnly").GetBoolean() && !r.GetProperty("projectionAuthority").GetBoolean() && !r.GetProperty("voiceAuthority").GetBoolean(),
                    "V438-P16 Teste 5 payload continua somente leitura, projectionAuthority=false, voiceAuthority=false");
                foreach (var field in new[] { "readOnly", "shadowMode", "mode", "hasEvaluation", "latest", "entries", "summary", "projectionAuthority", "voiceAuthority" })
                    check(r.TryGetProperty(field, out _), "V438-P16 Teste 5 campo antigo preservado: " + field);
            }
        }
        finally { try { Directory.Delete(cache, true); } catch { } }
    }

    private static void HttpLoopback(Action<bool, string> check)
    {
        var previousLoopback = Environment.GetEnvironmentVariable("LYRAVOXEN_REMOTE_LOOPBACK");
        Environment.SetEnvironmentVariable("LYRAVOXEN_REMOTE_LOOPBACK", "1");
        const string pin = "593024";
        RemoteControlServer? server = null;
        var cache = TempCache();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, LiveSong, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, PedidoA, null, cache, null, null, true);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, PedidoB, null, cache);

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
            check(noPin.StatusCode == HttpStatusCode.Unauthorized, "V438-P16 Teste 6 /api?c=cascadeshadow sem PIN continua 401");
            var wrong = http.GetAsync(baseUrl + "/api?pin=000000&c=cascadeshadow").GetAwaiter().GetResult();
            check(wrong.StatusCode == HttpStatusCode.Unauthorized, "V438-P16 Teste 6 /api?c=cascadeshadow com PIN errado continua 401");

            var api = http.GetAsync(baseUrl + "/api?pin=" + pin + "&c=cascadeshadow").GetAwaiter().GetResult();
            var body = api.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            check(api.StatusCode == HttpStatusCode.OK, "V438-P16 Teste 6 /api?c=cascadeshadow com PIN responde 200");
            using var outer = JsonDocument.Parse(body);
            using var inner = JsonDocument.Parse(outer.RootElement.GetProperty("status").GetString() ?? "{}");
            var s = inner.RootElement;
            var oldFields = new[] { "readOnly", "shadowMode", "mode", "hasEvaluation", "latest", "entries", "summary", "projectionAuthority", "voiceAuthority" };
            check(outer.RootElement.GetProperty("ok").GetBoolean() && oldFields.All(f => s.TryGetProperty(f, out _)),
                "V438-P16 Teste 6 resposta HTTP mantém todos os campos antigos");
            var recent = s.GetProperty("recentHistory").EnumerateArray().Select(h => h.GetProperty("videoId").GetString()).ToArray();
            check(recent.Contains(PedidoA) && recent.Contains(PedidoB) && recent.Contains(LiveSong),
                "V438-P16 Teste 6 resposta HTTP inclui recentHistory com Pedidos e Ao Vivo");
            check((s.GetProperty("operatorHint").GetString() ?? "").Contains("Cota diária local de texto esgotada"),
                "V438-P16 Teste 6 resposta HTTP inclui operatorHint da cota diária");
            check(!s.GetProperty("projectionAuthority").GetBoolean() && !s.GetProperty("voiceAuthority").GetBoolean(),
                "V438-P16 Teste 6 resposta HTTP mantém projectionAuthority=false e voiceAuthority=false");

            var home = http.GetAsync(baseUrl + "/").GetAwaiter().GetResult();
            var homeBody = home.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            check(home.StatusCode == HttpStatusCode.OK && homeBody.Contains("target.textContent=s.summary") &&
                  homeBody.Contains("histórico recente") && homeBody.Contains("O que fazer"),
                "V438-P16 Teste 6 página do Controle Remoto mantém o painel e a ajuda explica histórico e O que fazer");
        }
        catch (Exception ex)
        {
            check(false, "V438-P16 Teste 6 HTTP loopback falhou: " + ex.GetType().Name + " " + ex.Message);
        }
        finally
        {
            try { server?.Dispose(); } catch { }
            Environment.SetEnvironmentVariable("LYRAVOXEN_REMOTE_LOOPBACK", previousLoopback);
            try { Directory.Delete(cache, true); } catch { }
        }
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
