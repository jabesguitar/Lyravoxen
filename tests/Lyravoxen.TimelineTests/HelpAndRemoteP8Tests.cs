using System.Text;
using System.Text.Json;
using Lyravoxen.Services;

// V438-P8: read-only shadow cascade status in the Remote Control + Help tab / remote help updates.
// Static source checks and in-memory tracker fixtures only. No song, artist or VideoId is special-cased.
static class HelpAndRemoteP8Tests
{
    private const string VerifiedId = "p8GenericVerified";
    private const string MismatchId = "p8GenericMismatch1";
    private const string NextId = "p8GenericNextSong1";

    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P8 localiza a cópia de trabalho");
        if (root == null) return;

        ContractPayload(check);
        RemoteServerRendering(check, root);
        DesktopHelp(check, root);
        GenericityAndSafety(check, root);
    }

    // ---------- Test 1 ----------
    private static void ContractPayload(Action<bool, string> check)
    {
        SyncCascadeShadowTracker.ResetForTests();
        using var empty = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
        var e = empty.RootElement;
        check(e.GetProperty("readOnly").GetBoolean() && e.GetProperty("shadowMode").GetBoolean(),
            "V438-P8 Teste 1 estado vazio é somente leitura e em sombra");
        check(!e.GetProperty("hasEvaluation").GetBoolean() && e.GetProperty("latest").ValueKind == JsonValueKind.Null,
            "V438-P8 Teste 1 estado vazio (nenhuma avaliação sombra ainda) é seguro: latest nulo");
        check(!e.GetProperty("projectionAuthority").GetBoolean() && !e.GetProperty("voiceAuthority").GetBoolean(),
            "V438-P8 Teste 1 estado vazio mantém projectionAuthority=false e voiceAuthority=false");
        var emptyEntries = e.GetProperty("entries").EnumerateArray().ToArray();
        check(emptyEntries.Length == 3 && emptyEntries.All(x => !x.GetProperty("evaluated").GetBoolean() &&
                x.GetProperty("scenario").GetString() == "not_evaluated" && x.GetProperty("videoId").ValueKind == JsonValueKind.Null),
            "V438-P8 Teste 1 estado vazio lista as 3 entradas como ainda não avaliadas");
        check(emptyEntries.Select(x => x.GetProperty("entryPoint").GetString()).SequenceEqual(new[] { "pedidos", "proxima_musica", "ao_vivo_youtube" }),
            "V438-P8 Teste 1 entradas na ordem Pedidos, Próxima Música, Ao Vivo");
        check(e.GetProperty("summary").GetString()!.Contains("somente leitura"),
            "V438-P8 Teste 1 resumo do estado vazio informa somente leitura");

        var verified = new SyncCascadeRegistration(VerifiedId, VerifiedId, true, SyncCascadeV438.AvailabilitySynced,
            "linha um\nlinha dois\nlinha tres",
            new[] { new SyncCascadeCue(1, false), new SyncCascadeCue(2, false), new SyncCascadeCue(3, false) });
        var mismatch = new SyncCascadeRegistration(MismatchId, MismatchId, false, SyncCascadeV438.AvailabilitySynced,
            "linha um\nlinha dois", new[] { new SyncCascadeCue(1, false), new SyncCascadeCue(2, false) });
        var snapPedidos = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, VerifiedId, null, null, verified);
        var snapNext = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, NextId, null, null,
            new SyncCascadeRegistration(NextId, NextId, true, SyncCascadeV438.AvailabilitySynced, "linha um\nlinha dois",
                new[] { new SyncCascadeCue(1, false) }));
        var snapLive = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, MismatchId, null, null, mismatch);

        var json = RemoteShadowCascadeStatus.BuildJson();
        using var doc = JsonDocument.Parse(json);
        var r = doc.RootElement;
        foreach (var field in new[] { "readOnly", "shadowMode", "mode", "hasEvaluation", "latest", "entries", "summary", "projectionAuthority", "voiceAuthority" })
            check(r.TryGetProperty(field, out _), $"V438-P8 Teste 1 payload contém o campo {field}");
        check(r.GetProperty("hasEvaluation").GetBoolean(), "V438-P8 Teste 1 payload indica que houve avaliação");
        check(!r.GetProperty("projectionAuthority").GetBoolean() && !r.GetProperty("voiceAuthority").GetBoolean(),
            "V438-P8 Teste 1 payload mantém projectionAuthority=false e voiceAuthority=false");

        var entries = r.GetProperty("entries").EnumerateArray().ToDictionary(x => x.GetProperty("entryPoint").GetString()!, x => x);
        check(entries.Count == 3, "V438-P8 Teste 1 payload traz uma linha por ponto de entrada");

        var p = entries["pedidos"];
        check(p.GetProperty("videoId").GetString() == VerifiedId && p.GetProperty("videoId").GetString() == snapPedidos.VideoId,
            "V438-P8 Teste 1 Pedidos preserva o VideoId exato");
        check(p.GetProperty("scenario").GetString() == snapPedidos.Scenario && p.GetProperty("scenario").GetString() == "RegisteredVerifiedSync",
            "V438-P8 Teste 1 Pedidos expõe o cenário da cascata (letra verificada)");
        check(p.GetProperty("entryPoint").GetString() == "pedidos" && p.GetProperty("evaluated").GetBoolean(),
            "V438-P8 Teste 1 Pedidos expõe entryPoint");
        check(p.GetProperty("blocks").ValueKind == JsonValueKind.Array, "V438-P8 Teste 1 Pedidos expõe blocks");
        check(p.TryGetProperty("detectedSemitoneShift", out var shiftP) &&
              (snapPedidos.DetectedSemitoneShift.HasValue ? shiftP.GetInt32() == snapPedidos.DetectedSemitoneShift.Value : shiftP.ValueKind == JsonValueKind.Null),
            "V438-P8 Teste 1 Pedidos expõe detectedSemitoneShift igual ao snapshot");
        check(Math.Abs(p.GetProperty("confidenceScore").GetDouble() - snapPedidos.ConfidenceScore) < 1e-9 &&
              p.GetProperty("confidenceBand").GetString() == snapPedidos.ConfidenceBand &&
              p.GetProperty("diagnosticReason").GetString() == snapPedidos.DiagnosticReason,
            "V438-P8 Teste 1 Pedidos expõe confiança e motivo iguais ao snapshot sombra");

        var n = entries["proxima_musica"];
        check(n.GetProperty("videoId").GetString() == NextId && n.GetProperty("scenario").GetString() == snapNext.Scenario &&
              n.GetProperty("scenario").GetString() == "RegisteredIncompleteOrDriftedSync",
            "V438-P8 Teste 1 Próxima Música expõe VideoId exato e cenário de sincronização incompleta");

        var l = entries["ao_vivo_youtube"];
        check(l.GetProperty("videoId").GetString() == MismatchId && l.GetProperty("scenario").GetString() == "RegisteredLyricMismatch",
            "V438-P8 Teste 1 Ao Vivo expõe VideoId exato e letra incompatível em quarentena");
        check(entries.Values.All(x => !x.GetProperty("projectionAuthority").GetBoolean() && !x.GetProperty("voiceAuthority").GetBoolean()),
            "V438-P8 Teste 1 cada entrada mantém projectionAuthority=false e voiceAuthority=false");

        var latest = r.GetProperty("latest");
        check(latest.GetProperty("entryPoint").GetString() == "ao_vivo_youtube" && latest.GetProperty("videoId").GetString() == MismatchId,
            "V438-P8 Teste 1 latest é a avaliação sombra mais recente");

        // Exact VideoId is case-sensitive and never replaced.
        var summary = r.GetProperty("summary").GetString()!;
        check(summary.Contains(VerifiedId) && summary.Contains(NextId) && summary.Contains(MismatchId) && summary.Contains("somente leitura"),
            "V438-P8 Teste 1 resumo mostra os três vídeos e o rótulo somente leitura");

        // Semitone shift and blocks are surfaced when present.
        check(RemoteShadowCascadeStatus.BlockLabel("visual_opt_out").Contains("leitura visual") &&
              RemoteShadowCascadeStatus.BlockLabel("text_budget_exhausted").Contains("limite diário"),
            "V438-P8 Teste 1 bloqueios visual_opt_out e text_budget_exhausted têm rótulo em português");
        check(RemoteShadowCascadeStatus.ScenarioLabel("NoRegisteredLyric").Contains("sem letra") &&
              RemoteShadowCascadeStatus.EntryLabel("ao_vivo_youtube") == "Carregar YouTube no Ao Vivo",
            "V438-P8 Teste 1 rótulos de cenário e de entrada em português");
        SyncCascadeShadowTracker.ResetForTests();
    }

    // ---------- Test 2 ----------
    private static void RemoteServerRendering(Action<bool, string> check, string root)
    {
        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        var server = File.ReadAllText(Path.Combine(desktop, "Services", "RemoteControlServer.cs"));
        var remote = File.ReadAllText(Path.Combine(desktop, "MainWindow.Remote.cs"));

        check(server.Contains("id=\"remoteShadowCascadeState\"") && server.Contains("refreshRemoteShadowCascade()"),
            "V438-P8 Teste 2 Controle Remoto renderiza o selo somente leitura do diagnóstico em sombra");
        check(server.Contains("api('cascadeshadow')") && server.Contains("target.textContent=s.summary"),
            "V438-P8 Teste 2 selo consulta cascadeshadow e escreve texto (sem HTML injetado)");
        check(server.Contains("s.projectionAuthority!==false||s.voiceAuthority!==false"),
            "V438-P8 Teste 2 selo só aceita estado com projeção e voz desligadas");
        check(server.Contains("refreshRemoteSyncStatus();refreshRemoteStudioState();refreshRemoteShadowCascade();"),
            "V438-P8 Teste 2 aba IA atualiza também o diagnóstico em sombra");
        var badge = server.IndexOf("id=\"remoteShadowCascadeState\"", StringComparison.Ordinal);
        var ai = server.IndexOf("id=\"p-ai\"", StringComparison.Ordinal);
        var live = server.IndexOf("id=\"p-live\"", StringComparison.Ordinal);
        check(ai >= 0 && badge > ai && badge < live, "V438-P8 Teste 2 selo fica no cartão da aba IA");

        var helpStart = server.IndexOf("id=\"p-help\"", StringComparison.Ordinal);
        var helpEnd = server.IndexOf("id=\"p-bible\"", helpStart, StringComparison.Ordinal);
        var help = helpStart >= 0 && helpEnd > helpStart ? server[helpStart..helpEnd] : "";
        foreach (var phrase in new[] { "Diagnóstico em sombra", "Pedidos", "Próxima Música", "Carregar YouTube no Ao Vivo",
                     "Letra verificada", "Sincronização incompleta", "quarentena", "sem letra cadastrada", "12 semitons",
                     "refrão", "R1/R2", "Holyrics", "somente leitura", "leitura visual desligada", "limite diário" })
            check(help.Contains(phrase, StringComparison.OrdinalIgnoreCase), $"V438-P8 Teste 2 Ajuda do Controle Remoto explica: {phrase}");
        check(help.Contains("O rascunho é isolado pelo vídeo") && help.Contains("correspondência ambígua"),
            "V438-P8 Teste 2 Ajuda remota anterior foi preservada");

        foreach (var route in new[] { "if (path == \"/\")", "if (path == \"/pedido\")", "if (path == \"/pedido/enviar\")", "if (path == \"/api\")" })
            check(server.Contains(route), $"V438-P8 Teste 2 rota existente preservada: {route}");
        check(server.Contains("JsonSerializer.Serialize(new { ok = true, status })"),
            "V438-P8 Teste 2 formato da resposta /api ({ ok, status }) preservado");

        check(remote.Contains("case \"cascadeshadow\": return Lyravoxen.Services.RemoteShadowCascadeStatus.BuildJson();"),
            "V438-P8 Teste 2 comando remoto cascadeshadow devolve o payload somente leitura");
        check(remote.Contains("case \"syncstatus\": return BuildRemoteAiSyncStatusJson();"),
            "V438-P8 Teste 2 syncstatus continua igual");
        var cascadeCase = remote.Split('\n').First(x => x.Contains("case \"cascadeshadow\""));
        check(!cascadeCase.Contains("Click") && !cascadeCase.Contains("Project") && !cascadeCase.Contains("Play"),
            "V438-P8 Teste 2 cascadeshadow não aciona player, projeção nem botões");
    }

    // ---------- Test 3 ----------
    private static void DesktopHelp(Action<bool, string> check, string root)
    {
        var help = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.Help.cs"));
        var live = Section(help, "private static readonly HelpPage LiveHelp = new(");
        var ai = Section(help, "private static readonly HelpPage AiHelp = new(");
        var next = Section(help, "private static readonly HelpPage NextSongHelp = new(");
        foreach (var (name, text) in new[] { ("Ao vivo", live), ("IA", ai), ("Próxima música", next) })
        {
            check(text.Contains("Diagnóstico em sombra"), $"V438-P8 Teste 3 Ajuda {name} documenta o diagnóstico em sombra");
            foreach (var phrase in new[] { "Pedidos", "Próxima Música", "Carregar YouTube no Ao Vivo" })
                check(text.Contains(phrase), $"V438-P8 Teste 3 Ajuda {name} cita o ponto de entrada {phrase}");
            foreach (var phrase in new[] { "verificada", "incompleta", "quarentena", "sem letra" })
                check(text.Contains(phrase, StringComparison.OrdinalIgnoreCase), $"V438-P8 Teste 3 Ajuda {name} cita a situação: {phrase}");
            check(text.Contains("R1/R2") && text.Contains("manual"), $"V438-P8 Teste 3 Ajuda {name} explica que projeção manual e R1/R2 são preservados");
            check(text.Contains("Controle Remoto"), $"V438-P8 Teste 3 Ajuda {name} explica como ver pelo Controle Remoto");
            check(text.Contains("voz"), $"V438-P8 Teste 3 Ajuda {name} informa que a voz não é usada");
        }
        check(live.Contains("12 semitons") && ai.Contains("12 semitons"), "V438-P8 Teste 3 Ajuda explica o suporte a 12 semitons");
        check(live.Contains("refrão") && ai.Contains("refrões"), "V438-P8 Teste 3 Ajuda explica a proteção contra refrões repetidos ambíguos");
        check(ai.Contains("projection_authority=false"), "V438-P8 Teste 3 Ajuda IA informa projection_authority=false");
        check(help.Contains("private void InitializeHelp()") && help.Contains("private HelpPage GetHelpPage(object? tab)"),
            "V438-P8 Teste 3 estrutura da Ajuda (InitializeHelp/GetHelpPage) preservada");
    }

    // ---------- Test 4 ----------
    private static void GenericityAndSafety(Action<bool, string> check, string root)
    {
        var desktop = Path.Combine(root, "src", "Lyravoxen.Desktop");
        var forbidden = new[] { "BRWscNJ8SSo", "M0phH2a8iFw", "bykZGja5ugk", "7tC_Au7901I", "k6x4xk2XtsY",
            "Fernandinho", "Aline Barros", "Isaias Saad", "Feliz7Play", "Abdias", "Cicero", "Cícero" };
        foreach (var rel in new[] { "Services\\RemoteShadowCascadeStatus.cs", "Services\\RemoteControlServer.cs", "MainWindow.Help.cs", "MainWindow.Remote.cs" })
        {
            var source = File.ReadAllText(Path.Combine(desktop, rel.Replace("\\\\", "\\")));
            check(forbidden.All(f => !source.Contains(f, StringComparison.OrdinalIgnoreCase)),
                $"V438-P8 Teste 4 {rel} não contém música, artista ou VideoId fixo");
        }
        var contract = File.ReadAllText(Path.Combine(desktop, "Services", "RemoteShadowCascadeStatus.cs"));
        check(Count(contract, "public bool ProjectionAuthority => false;") == 2 && Count(contract, "public bool VoiceAuthority => false;") == 2,
            "V438-P8 Teste 4 contrato remoto tem projectionAuthority e voiceAuthority constantes falsas");
        check(!contract.Contains("File.") && !contract.Contains("Directory.") && !contract.Contains("library.json"),
            "V438-P8 Teste 4 contrato remoto não lê nem escreve arquivos");
        check(!contract.Contains("ProjectionAuthority = true") && !contract.Contains("VoiceAuthority = true"),
            "V438-P8 Teste 4 nenhuma autoridade forçada para verdadeiro");

        SyncCascadeShadowTracker.ResetForTests();
        var payload = RemoteShadowCascadeStatus.Build();
        check(!payload.ProjectionAuthority && !payload.VoiceAuthority && payload.Entries.All(x => !x.ProjectionAuthority && !x.VoiceAuthority),
            "V438-P8 Teste 4 payload vazio: projection_authority=false e voz=false");
        var cased = "p8CaseSensitive";
        SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, cased, null, null,
            new SyncCascadeRegistration(cased.ToUpperInvariant(), null, true, 1, "a\nb", new[] { new SyncCascadeCue(1, false) }));
        var after = RemoteShadowCascadeStatus.Build();
        var pedidos = after.Entries.Single(x => x.EntryPoint == "pedidos");
        check(pedidos.VideoId == cased && pedidos.Scenario != "RegisteredVerifiedSync",
            "V438-P8 Teste 4 VideoId exato (maiúsculas/minúsculas) preservado; cache de outro ID não vira letra verificada");
        check(!after.ProjectionAuthority && !after.VoiceAuthority && after.Latest is { ProjectionAuthority: false, VoiceAuthority: false },
            "V438-P8 Teste 4 payload avaliado: projection_authority=false e voz=false");
        SyncCascadeShadowTracker.ResetForTests();
    }

    // ---------- helpers ----------
    private static string Section(string source, string marker)
    {
        var start = source.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0) return "";
        var end = source.IndexOf("\n    });", start, StringComparison.Ordinal);
        return end < 0 ? source[start..] : source[start..end];
    }

    private static int Count(string source, string needle)
    {
        var count = 0;
        for (var i = source.IndexOf(needle, StringComparison.Ordinal); i >= 0; i = source.IndexOf(needle, i + needle.Length, StringComparison.Ordinal)) count++;
        return count;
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
