using System.Text;
using System.Text.Json;
using Lyravoxen;
using Lyravoxen.Services;

// V438-P29: Pedidos -> Próxima Música -> Ao Vivo audit, Remote Control clarity (P26 quota
// distinction, Scenario 2 hint, P28 permanent-lyrics origin) and Help tab / remote help text.
// Synthetic fixtures only, in temporary folders. Read-only shadow: authorities stay false.
static class PedidosRemoteHelpP29Tests
{
    private const string Lyric =
        "Quando a noite chega devagar\nA luz da casa fica acesa\nGuardarei cada palavra no peito\nE seguirei firme pela estrada";

    public static void Run(Action<bool, string> check)
    {
        PermanentScenarioTwoHint(check);
        PeriodicRecheckKeepsHistory(check);
        HelpAndRemoteText(check);
        EarlyAoVivoHook(check);
        SyncCascadeShadowTracker.ResetForTests();
    }

    private static string TempRoot()
    {
        var dir = Path.Combine(Path.GetTempPath(), "lyravoxen-p29-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static JsonElement Entry(JsonDocument doc, string entryPoint) =>
        doc.RootElement.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == entryPoint);

    private static void PermanentScenarioTwoHint(Action<bool, string> check)
    {
        var root = TempRoot();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            const string id = "p29PermanenteSemTempos";
            var archive = Path.Combine(root, "Letras", "letras-permanentes.json");
            Directory.CreateDirectory(Path.GetDirectoryName(archive)!);
            var json = JsonSerializer.Serialize(new Dictionary<string, object>
            {
                ["youtube:" + id] = new { VideoId = id, FullLyrics = Lyric, Cues = Array.Empty<object>() }
            });
            File.WriteAllText(archive, json, new UTF8Encoding(false));
            var before = File.ReadAllBytes(archive);
            var missingCache = Path.Combine(root, "nao-existe", "PreparationCache");

            var s = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, id, null,
                missingCache, null, null, null, archive);
            using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
            var e = Entry(doc, "pedidos");
            var hint = e.GetProperty("operatorHint").GetString() ?? "";
            var summary = doc.RootElement.GetProperty("summary").GetString() ?? "";
            Console.WriteLine("V438-P29 permanente cenário 2: " + s.LogLine + " | dica=" + hint);
            check(s.LyricSource == PermanentLyricsShadowReader.SourcePermanentReadOnly &&
                  s.Scenario == nameof(SyncCascadeScenario.RegisteredIncompleteOrDriftedSync) && s.Blocks.Count == 0,
                "V438-P29 Teste 1 letra permanente sem tempos é Cenário 2 sem bloqueio");
            check(hint.Contains(RemoteShadowCascadeStatus.HintPermanentLyric, StringComparison.Ordinal) &&
                  hint.Contains("projeção manual (R1/R2)", StringComparison.Ordinal) &&
                  !hint.Contains(RemoteShadowCascadeStatus.HintNoLyric, StringComparison.Ordinal),
                "V438-P29 Teste 1 O que fazer informa a origem nas letras permanentes e mantém a orientação R1/R2 do Cenário 2");
            check(e.GetProperty("lyricSource").GetString() == PermanentLyricsShadowReader.SourcePermanentReadOnly,
                "V438-P29 Teste 1 cascadeshadow expõe lyricSource=letras_permanentes_somente_leitura");
            check(summary.Contains("letra lida das letras permanentes (somente leitura)", StringComparison.Ordinal),
                "V438-P29 Teste 1 resumo do painel ✨ IA mostra em português que a letra veio das letras permanentes");
            check(summary.Contains("O que fazer", StringComparison.Ordinal) && summary.Contains("projeção manual (R1/R2)", StringComparison.Ordinal),
                "V438-P29 Teste 1 resumo mostra O que fazer com a projeção manual R1/R2");

            // Case-swapped VideoId never reads the permanent lyric.
            var swap = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, id.ToUpperInvariant(), null,
                missingCache, null, null, null, archive);
            using var doc2 = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
            var e2 = Entry(doc2, "proxima_musica");
            check(swap.LyricSource == "nenhuma" &&
                  !(doc2.RootElement.GetProperty("summary").GetString() ?? "").Split('|').Any(part =>
                      part.Contains("Próxima Música", StringComparison.Ordinal) && part.Contains("letras permanentes", StringComparison.Ordinal)) &&
                  !(e2.GetProperty("operatorHint").GetString() ?? "").Contains("letras permanentes", StringComparison.Ordinal),
                "V438-P29 Teste 1 VideoId com maiúsculas trocadas não usa nem anuncia a letra permanente");

            // Preparation cache lyric keeps no permanent-origin label.
            check(RemoteShadowCascadeStatus.LyricSourceSummary(PermanentLyricsShadowReader.SourcePreparationCache) == "" &&
                  RemoteShadowCascadeStatus.LyricSourceSummary("nenhuma") == "",
                "V438-P29 Teste 1 letra do cache de preparação não recebe o rótulo de letras permanentes");

            check(!s.ProjectionAuthority && !s.VoiceAuthority &&
                  doc.RootElement.GetProperty("projectionAuthority").GetBoolean() == false &&
                  doc.RootElement.GetProperty("voiceAuthority").GetBoolean() == false,
                "V438-P29 Teste 1 projection_authority=false e voz=false preservados");
            check(before.AsSpan().SequenceEqual(File.ReadAllBytes(archive)),
                "V438-P29 Teste 1 arquivo de letras permanentes da fixture não foi alterado");
        }
        finally { SyncCascadeShadowTracker.ResetForTests(); try { Directory.Delete(root, true); } catch { } }
    }

    private static void PeriodicRecheckKeepsHistory(Action<bool, string> check)
    {
        var root = TempRoot();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            var cache = Path.Combine(root, "PreparationCache");
            Directory.CreateDirectory(cache);
            const string x = "p29MusicaCicloX";
            const string a = "p29PedidoOutroA";
            var pedidos = SyncCascadeShadowTracker.EntryPedidos;
            SyncCascadeShadowTracker.EvaluateShadow(pedidos, a, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(pedidos, x, null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, x, null, cache);
            var live = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, x, null, cache);

            // Phone on the live tab polls every 3 s and Pedidos rechecks every pending request.
            for (var i = 0; i < 3; i++)
            {
                SyncCascadeShadowTracker.EvaluateShadow(pedidos, a, null, cache);
                SyncCascadeShadowTracker.EvaluateShadow(pedidos, x, null, cache);
            }
            using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
            var rows = doc.RootElement.GetProperty("recentHistory").EnumerateArray().ToArray();
            var xr = rows.Where(h => h.GetProperty("videoId").GetString() == x).ToArray();
            check(xr.Length == 1 && xr[0].GetProperty("entryPoint").GetString() == "ao_vivo_youtube",
                "V438-P29 Teste 2 reverificação periódica de Pedidos não faz a música X voltar de Ao Vivo para Pedidos no histórico");
            check(rows.Select(h => h.GetProperty("videoId").GetString()).Distinct(StringComparer.Ordinal).Count() == rows.Length &&
                  rows.Any(h => h.GetProperty("videoId").GetString() == a),
                "V438-P29 Teste 2 histórico continua sem repetição e mantém o outro pedido A");
            var internalRows = SyncCascadeShadowTracker.ReadOnlyRecentHistory().Where(h => h.VideoId == x).ToArray();
            check(internalRows.Length >= 1 && internalRows[0].EntryPoint == SyncCascadeShadowTracker.EntryAoVivoYouTube,
                "V438-P29 Teste 2 histórico interno mantém Ao Vivo como a entrada mais recente da música X");

            // More than 6 pending requests rechecked repeatedly must not evict the live song... (bounded by distinct ids)
            check(rows.All(h => !h.GetProperty("projectionAuthority").GetBoolean() && !h.GetProperty("voiceAuthority").GetBoolean()) &&
                  !live.ProjectionAuthority && !live.VoiceAuthority,
                "V438-P29 Teste 2 projection_authority=false e voz=false preservados");

            // Case-sensitive: re-evaluating the upper-case variant does not touch the lower-case row.
            SyncCascadeShadowTracker.ResetForTests();
            SyncCascadeShadowTracker.EvaluateShadow(pedidos, "p29casevideo", null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, "P29CASEVIDEO", null, cache);
            SyncCascadeShadowTracker.EvaluateShadow(pedidos, "p29casevideo", null, cache);
            var ids = SyncCascadeShadowTracker.ReadOnlyRecentHistory().Select(h => h.VideoId + "@" + h.EntryPoint).ToArray();
            check(ids.Contains("p29casevideo@pedidos") && ids.Contains("P29CASEVIDEO@ao_vivo_youtube") && ids.Length == 2,
                "V438-P29 Teste 2 VideoIds que diferem só por maiúsculas continuam separados após reverificação");
        }
        finally { SyncCascadeShadowTracker.ResetForTests(); try { Directory.Delete(root, true); } catch { } }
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

    private static void HelpAndRemoteText(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P29 Teste 3 localiza a cópia de trabalho");
        if (root == null) return;
        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        var help = File.ReadAllText(Path.Combine(desktop, "MainWindow.Help.cs"));
        var remote = File.ReadAllText(Path.Combine(desktop, "Services", "RemoteControlServer.cs"));
        foreach (var (name, text) in new[] { ("Ajuda", help), ("Ajuda do Controle Remoto", remote) })
        {
            check(text.Contains("marcações de tempo estão incompletas ou fora do tempo, mesmo sem nenhum bloqueio", StringComparison.Ordinal) &&
                  text.Contains("manter a projeção manual (R1/R2)", StringComparison.Ordinal),
                "V438-P29 Teste 3 " + name + " explica a orientação do Cenário 2 sem bloqueio (projeção manual R1/R2)");
            check(text.Contains("registro de um dia anterior e a cota de hoje ainda tem saldo", StringComparison.Ordinal) &&
                  text.Contains("esgotada hoje", StringComparison.Ordinal) &&
                  text.Contains("21h00 no horário de Fortaleza", StringComparison.Ordinal),
                "V438-P29 Teste 3 " + name + " distingue cota esgotada hoje de registro de dia anterior");
            check(text.Contains("arquivo de letras permanentes", StringComparison.Ordinal) &&
                  text.Contains("letra lida das letras permanentes (somente leitura)", StringComparison.Ordinal) &&
                  text.Contains("maiúsculas e minúsculas", StringComparison.Ordinal),
                "V438-P29 Teste 3 " + name + " explica a leitura somente leitura das letras permanentes pelo código exato do vídeo");
            check(text.Contains("Pedidos", StringComparison.Ordinal) && text.Contains("Próxima Música", StringComparison.Ordinal) &&
                  text.Contains("Carregar YouTube no Ao Vivo", StringComparison.Ordinal) && text.Contains("R1/R2", StringComparison.Ordinal),
                "V438-P29 Teste 3 " + name + " mantém as 3 entradas e o aviso de R1/R2");
        }
        check(help.Contains("projection_authority=false", StringComparison.Ordinal),
            "V438-P29 Teste 3 Ajuda mantém projection_authority=false");
        check(remote.Contains("target.textContent=s.summary;", StringComparison.Ordinal) &&
              remote.Contains("s.projectionAuthority!==false||s.voiceAuthority!==false", StringComparison.Ordinal),
            "V438-P29 Teste 3 painel ✨ IA continua escrevendo o resumo como texto (sem HTML) e exige autoridades falsas");
    }

    private static void EarlyAoVivoHook(Action<bool, string> check)
    {
        var root = FindRoot();
        if (root == null) return;
        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        var xaml = File.ReadAllText(Path.Combine(desktop, "MainWindow.xaml.cs"));
        var start = xaml.IndexOf("private async void LoadYoutube_Click", StringComparison.Ordinal);
        var end = start < 0 ? -1 : xaml.IndexOf("private async Task<bool> LoadVideoAsync", start, StringComparison.Ordinal);
        var body = start >= 0 && end > start ? xaml.Substring(start, end - start) : "";
        var observe = body.IndexOf("SyncCascadeShadowTracker.ObserveShadow(Lyravoxen.Services.SyncCascadeShadowTracker.EntryAoVivoYouTube", StringComparison.Ordinal);
        var load = body.IndexOf("await LoadVideoAsync(", StringComparison.Ordinal);
        check(observe >= 0 && load >= 0 && observe < load &&
              body.Contains("YouTubeLink.TryGetVideoId(YoutubeUrlBox.Text)", StringComparison.Ordinal),
            "V438-P29 Teste 4 Carregar YouTube no Ao Vivo inicia o diagnóstico em sombra antes de carregar o player, com o VideoId exato");

        var files = Directory.GetFiles(desktop, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar) &&
                        !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar));
        var hooks = files.SelectMany(File.ReadAllLines)
            .Where(l => l.Contains("SyncCascadeShadowTracker.ObserveShadow(", StringComparison.Ordinal) &&
                        !l.Contains("internal static void ObserveShadow", StringComparison.Ordinal)).ToArray();
        check(hooks.Count(l => l.Contains("EntryPedidos", StringComparison.Ordinal)) == 1 &&
              hooks.Count(l => l.Contains("EntryProximaMusica", StringComparison.Ordinal)) == 2 &&
              hooks.Count(l => l.Contains("EntryAoVivoYouTube", StringComparison.Ordinal)) == 1,
            "V438-P29 Teste 4 continuam os pontos de sombra: Pedidos (1), Próxima Música (2) e Ao Vivo (1)");
        var requests = File.ReadAllText(Path.Combine(desktop, "MainWindow.Requests.cs"));
        check(requests.Contains("ImportMessageText(item.Text", StringComparison.Ordinal) &&
              requests.Contains("ScheduleRequestsRefreshAndPrecheck();", StringComparison.Ordinal) &&
              requests.Contains("PrecheckRequestLyrics();", StringComparison.Ordinal),
            "V438-P29 Teste 4 pedidos recebidos pela internet continuam passando pela verificação que registra a sombra de Pedidos");
    }
}
