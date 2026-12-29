using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Lyravoxen.Services;

// V438-P10: read-only matrix of the 12 real sample VideoIds through the shadow cascade
// up to the Remote Control payload, plus a real loopback HTTP smoke test of RemoteControlServer.
// Reads %LOCALAPPDATA%\Lyravoxen only; never writes there. Test-only VideoId references.
static class RealTwelveTracksMatrixP10Tests
{
    private static readonly string[] TwelveIds =
    {
        "M5q21KhcGNY", "DdRkpUyrqcA", "cEx9cDoWZDk", "yk3L-s6HePs", "M0phH2a8iFw", "4zIwbXuygkY",
        "BRWscNJ8SSo", "LQTGoAQFgwI", "RytlJWSwdio", "Xbk_3GgFEBs", "bykZGja5ugk", "i0xHILkhiQs"
    };

    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P10 localiza a cópia de trabalho");
        if (root == null) return;
        MatrixPartA(check);
        HttpPartB(check, root);
        NoHardcodedIds(check, root);
        SyncCascadeShadowTracker.ResetForTests();
    }

    private static void MatrixPartA(Action<bool, string> check)
    {
        var liveRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyravoxen");
        var cache = Path.Combine(liveRoot, "PreparationCache");
        check(Directory.Exists(cache), "V438-P10 Parte A cache local de preparação existe (somente leitura)");
        var before = Fingerprint(liveRoot);

        var entries = new[]
        {
            SyncCascadeShadowTracker.EntryPedidos,
            SyncCascadeShadowTracker.EntryProximaMusica,
            SyncCascadeShadowTracker.EntryAoVivoYouTube
        };
        var rows = new List<(string Id, bool Cache, string Scenario, string Blocks, bool Proj, bool Voice, string Reason)>();
        var exactAll = true;
        var safeAll = true;
        var threw = new List<string>();

        Console.WriteLine("V438-P10 MATRIZ 12 FAIXAS (somente leitura)");
        Console.WriteLine("VideoId | cacheFound | scenario | blocks | projectionAuthority | voiceAuthority");
        for (var i = 0; i < TwelveIds.Length; i++)
        {
            var id = TwelveIds[i];
            var entry = entries[i % entries.Length];
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowSnapshot snap;
            try
            {
                snap = SyncCascadeShadowTracker.EvaluateShadow(entry, id, null, cache);
            }
            catch (Exception ex)
            {
                threw.Add(id + ":" + ex.GetType().Name);
                continue;
            }
            using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
            var payload = doc.RootElement;
            var remote = payload.GetProperty("entries").EnumerateArray()
                .Single(e => e.GetProperty("entryPoint").GetString() == entry);
            var remoteId = remote.GetProperty("videoId").GetString();
            var scenario = remote.GetProperty("scenario").GetString() ?? "";
            var blocks = remote.GetProperty("blocks").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
            var proj = payload.GetProperty("projectionAuthority").GetBoolean() || remote.GetProperty("projectionAuthority").GetBoolean() || snap.ProjectionAuthority;
            var voice = payload.GetProperty("voiceAuthority").GetBoolean() || remote.GetProperty("voiceAuthority").GetBoolean() || snap.VoiceAuthority;
            var cacheFound = remote.GetProperty("cacheFound").GetBoolean();
            if (!string.Equals(remoteId, id, StringComparison.Ordinal) || !string.Equals(snap.VideoId, id, StringComparison.Ordinal)) exactAll = false;
            if (proj || voice) safeAll = false;
            rows.Add((id, cacheFound, scenario, blocks.Length == 0 ? "none" : string.Join(",", blocks), proj, voice, snap.DiagnosticReason));
            Console.WriteLine($"{id} | {cacheFound} | {scenario} | {(blocks.Length == 0 ? "none" : string.Join(",", blocks))} | {proj} | {voice}");
        }
        foreach (var r in rows)
            Console.WriteLine($"V438-P10 detalhe {r.Id}: motivo={r.Reason}");

        check(threw.Count == 0 && rows.Count == 12, "V438-P10 Parte A as 12 faixas foram avaliadas sem exceção");
        check(exactAll, "V438-P10 Parte A VideoId preservado exatamente (sensível a maiúsculas) nas 12 faixas");
        check(safeAll, "V438-P10 Parte A projectionAuthority=false e voiceAuthority=false nas 12 faixas");

        (string Id, bool Cache, string Scenario, string Blocks, bool Proj, bool Voice, string Reason)? Row(string id)
        {
            foreach (var r in rows) if (r.Id == id) return r;
            return null;
        }
        var opt = Row("M0phH2a8iFw");
        check(opt is { } o && o.Blocks.Split(',').Contains("visual_opt_out"),
            "V438-P10 Parte A M0phH2a8iFw mostra o bloqueio real visual_opt_out");
        var budget = Row("BRWscNJ8SSo");
        check(budget is { } b && b.Blocks.Split(',').Contains("text_budget_exhausted"),
            "V438-P10 Parte A BRWscNJ8SSo mostra o bloqueio real text_budget_exhausted");
        var mismatch = Row("bykZGja5ugk");
        check(mismatch is { } m && m.Scenario == nameof(SyncCascadeScenario.RegisteredLyricMismatch),
            "V438-P10 Parte A bykZGja5ugk fica em quarentena (RegisteredLyricMismatch)");

        var noCacheOk = true;
        var noCacheCount = 0;
        foreach (var r in rows)
        {
            if (r.Cache) continue;
            noCacheCount++;
            if (r.Scenario != nameof(SyncCascadeScenario.NoRegisteredLyric)) noCacheOk = false;
        }
        Console.WriteLine($"V438-P10 Parte A faixas sem cache local={noCacheCount} com cache={rows.Count - noCacheCount}");
        check(noCacheOk, "V438-P10 Parte A faixas sem cache local classificam como NoRegisteredLyric sem exceção");

        var after = Fingerprint(liveRoot);
        check(before == after, "V438-P10 Parte A leitura não alterou library.json, .bak, holds, discovery nem PreparationCache");
    }

    private static void HttpPartB(Action<bool, string> check, string root)
    {
        var previousLoopback = Environment.GetEnvironmentVariable("LYRAVOXEN_REMOTE_LOOPBACK");
        Environment.SetEnvironmentVariable("LYRAVOXEN_REMOTE_LOOPBACK", "1");
        const string pin = "482913";
        RemoteControlServer? server = null;
        try
        {
            var cache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyravoxen", "PreparationCache");
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, "M0phH2a8iFw", null, cache);

            int freePort;
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            freePort = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();

            server = new RemoteControlServer(pin);
            server.Handler = (command, argument) => Task.FromResult(
                command == RemoteShadowCascadeStatus.Command
                    ? RemoteShadowCascadeStatus.BuildJson()
                    : "comando de teste não tratado");
            server.Start(freePort);
            var port = server.Port;
            Console.WriteLine($"V438-P10 Parte B servidor real RemoteControlServer em http://127.0.0.1:{port}/ (somente loopback)");

            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            var baseUrl = $"http://127.0.0.1:{port}";

            var home = http.GetAsync(baseUrl + "/").GetAwaiter().GetResult();
            var homeBody = home.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            Console.WriteLine($"V438-P10 Parte B GET / -> {(int)home.StatusCode} bytes={homeBody.Length}");
            check(home.StatusCode == HttpStatusCode.OK, "V438-P10 Parte B GET / responde HTTP 200");
            check(homeBody.Contains("remoteShadowCascadeState") && homeBody.Contains("Atualizar diagnóstico em sombra"),
                "V438-P10 Parte B GET / contém o quadro remoteShadowCascadeState e o botão Atualizar diagnóstico em sombra");
            var helpIndex = homeBody.IndexOf("id=\"p-help\"", StringComparison.Ordinal);
            var helpSection = helpIndex >= 0 ? homeBody.IndexOf("Diagnóstico em sombra da preparação (somente leitura)", helpIndex, StringComparison.Ordinal) : -1;
            check(helpIndex >= 0 && helpSection > helpIndex,
                "V438-P10 Parte B GET / contém na ajuda (p-help) a seção Diagnóstico em sombra da preparação (somente leitura)");

            var pedido = http.GetAsync(baseUrl + "/pedido").GetAwaiter().GetResult();
            var pedidoBody = pedido.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            Console.WriteLine($"V438-P10 Parte B GET /pedido -> {(int)pedido.StatusCode} bytes={pedidoBody.Length}");
            check(pedido.StatusCode == HttpStatusCode.OK && pedidoBody.Contains("Pedido de músicas"),
                "V438-P10 Parte B GET /pedido responde HTTP 200 com a página de pedidos");

            var noPin = http.GetAsync(baseUrl + "/api?c=cascadeshadow").GetAwaiter().GetResult();
            check(noPin.StatusCode == HttpStatusCode.Unauthorized, "V438-P10 Parte B /api sem PIN continua recusado (401)");

            var api = http.GetAsync(baseUrl + "/api?pin=" + pin + "&c=cascadeshadow").GetAwaiter().GetResult();
            var apiBody = api.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            Console.WriteLine($"V438-P10 Parte B GET /api?c=cascadeshadow -> {(int)api.StatusCode} corpo={apiBody}");
            check(api.StatusCode == HttpStatusCode.OK, "V438-P10 Parte B GET /api cascadeshadow responde HTTP 200");
            var okJson = false;
            try
            {
                using var outer = JsonDocument.Parse(apiBody);
                var ok = outer.RootElement.GetProperty("ok").GetBoolean();
                using var inner = JsonDocument.Parse(outer.RootElement.GetProperty("status").GetString() ?? "{}");
                var s = inner.RootElement;
                var pedidos = s.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == "pedidos");
                okJson = ok && s.GetProperty("readOnly").GetBoolean() && s.GetProperty("shadowMode").GetBoolean() &&
                         !s.GetProperty("projectionAuthority").GetBoolean() && !s.GetProperty("voiceAuthority").GetBoolean() &&
                         pedidos.GetProperty("videoId").GetString() == "M0phH2a8iFw";
                Console.WriteLine("V438-P10 Parte B resumo remoto: " + (s.GetProperty("summary").GetString() ?? ""));
            }
            catch (Exception ex)
            {
                Console.WriteLine("V438-P10 Parte B JSON inválido: " + ex.Message);
            }
            check(okJson, "V438-P10 Parte B cascadeshadow devolve JSON válido ok=true, readOnly=true, shadowMode=true, projectionAuthority=false, voiceAuthority=false");
        }
        catch (Exception ex)
        {
            check(false, "V438-P10 Parte B teste HTTP real falhou: " + ex.GetType().Name + " " + ex.Message);
        }
        finally
        {
            try { server?.Dispose(); } catch { }
            Environment.SetEnvironmentVariable("LYRAVOXEN_REMOTE_LOOPBACK", previousLoopback);
        }

        var remote = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.Remote.cs"));
        check(remote.Contains("case \"cascadeshadow\": return Lyravoxen.Services.RemoteShadowCascadeStatus.BuildJson();"),
            "V438-P10 Parte B o app real responde cascadeshadow com o mesmo RemoteShadowCascadeStatus.BuildJson usado no teste HTTP");
    }

    private static void NoHardcodedIds(Action<bool, string> check, string root)
    {
        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        // The V438 cascade files added/changed by P6-P9 must stay generic.
        var cascadeFiles = new[]
        {
            "Services\\SyncCascadeV438.cs",
            "Services\\SyncCascadeShadowTracker.cs",
            "Services\\RemoteShadowCascadeStatus.cs",
            "Services\\RemoteControlServer.cs",
            "Field438.cs",
            "Field438PreparationCacheShadow.cs"
        };
        var hits = new List<string>();
        foreach (var rel in cascadeFiles)
        {
            var file = Path.Combine(desktop, rel);
            if (!File.Exists(file)) { hits.Add(rel + ":ausente"); continue; }
            var text = File.ReadAllText(file);
            foreach (var id in TwelveIds)
                if (text.Contains(id, StringComparison.Ordinal)) hits.Add(rel + ":" + id);
        }
        check(hits.Count == 0, "V438-P10 arquivos da cascata V438 (P6-P9) não contêm VideoId fixo das 12 faixas" + (hits.Count == 0 ? "" : " (" + string.Join(",", hits) + ")"));

        // Informational: pre-existing references elsewhere in src (already present in the original app438).
        var preexisting = new List<string>();
        foreach (var file in Directory.EnumerateFiles(desktop, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Contains("\\bin\\", StringComparison.OrdinalIgnoreCase) || file.Contains("\\obj\\", StringComparison.OrdinalIgnoreCase)) continue;
            var text = File.ReadAllText(file);
            foreach (var id in TwelveIds)
                if (text.Contains(id, StringComparison.Ordinal)) preexisting.Add(Path.GetFileName(file) + ":" + id);
        }
        Console.WriteLine("V438-P10 referências pré-existentes (já no app438 original, fora da cascata V438): " + (preexisting.Count == 0 ? "nenhuma" : string.Join(", ", preexisting.Distinct())));
    }

    private static string Fingerprint(string liveRoot)
    {
        var parts = new List<string>();
        void AddFile(string path)
        {
            if (!File.Exists(path)) { parts.Add(path + ":absent"); return; }
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            parts.Add(path + ":" + Convert.ToHexString(SHA256.HashData(stream)));
        }
        AddFile(Path.Combine(liveRoot, "library.json"));
        AddFile(Path.Combine(liveRoot, "library.json.bak"));
        AddFile(Path.Combine(liveRoot, "recording-lyrics-holds.json"));
        AddFile(Path.Combine(liveRoot, "Discovery", "discovery.sqlite"));
        var cache = Path.Combine(liveRoot, "PreparationCache");
        if (Directory.Exists(cache))
            foreach (var f in Directory.GetFiles(cache).OrderBy(x => x, StringComparer.Ordinal))
            {
                var info = new FileInfo(f);
                parts.Add(f + ":" + info.Length + ":" + info.LastWriteTimeUtc.Ticks);
            }
        return string.Join("\n", parts);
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
