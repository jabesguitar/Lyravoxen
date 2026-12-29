
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Lyravoxen.Services;

// V438-P26: operator-hint polish found by the V438-P25 real-cache audit.
// (1) text_budget_exhausted stays surfaced, but the hint distinguishes today's live UTC quota
//     being exhausted (or unknown) from a record of an earlier day when today still has balance.
// (2) Scenario 2 (saved lyric, incomplete or drifted timing) with no block gets a plain-Portuguese hint.
// All VideoIds are synthetic; every database is a temporary fixture. Never touches real app data.
static class OperatorHintPolishP26Tests
{
    private const string TodayHintStart = "Cota diária local de texto esgotada hoje";

    public static void Run(Action<bool, string> check)
    {
        BudgetTodayExhaustedOrUnknown(check);
        BudgetEarlierDayTodayHasBalance(check);
        ScenarioTwoWithoutBlock(check);
        SyncCascadeShadowTracker.ResetForTests();
    }

    private static string TempRoot()
    {
        var dir = Path.Combine(Path.GetTempPath(), "lyravoxen-p26-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(dir, "PreparationCache"));
        return dir;
    }

    private static void WriteOldBudgetLog(string root, string videoId)
    {
        var logs = Path.Combine(root, "logs");
        Directory.CreateDirectory(logs);
        File.WriteAllText(Path.Combine(logs, "preparo-anterior.log"),
            "2026-12-20T10:00:00Z preparo video=" + videoId + " estado=text_budget_exhausted\n", new UTF8Encoding(false));
    }

    private static void BudgetTodayExhaustedOrUnknown(Action<bool, string> check)
    {
        // A: caller live flag (same construction as the P16/P21 tests), no sqlite.
        var rootA = TempRoot();
        // B: earlier-day log, no sqlite -> today's state unknown -> keep "esgotada hoje".
        var rootB = TempRoot();
        // C: earlier-day log, today's UTC rows at 20/20 for every text source -> exhausted today.
        var rootC = TempRoot();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            var a = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, "p26CotaAoVivo", null,
                Path.Combine(rootA, "PreparationCache"), null, null, true);
            var hintA = HintOf("pedidos");
            check(a.Blocks.Contains("text_budget_exhausted") && a.TextBudgetExhaustedTodayUtc == true &&
                  hintA.StartsWith(TodayHintStart, StringComparison.Ordinal) && hintA.Contains("00h00 UTC") &&
                  hintA.Contains("21h00") && hintA.Contains("Fortaleza") && !hintA.Contains("dia anterior"),
                "V438-P26 Teste 1 cota informada como esgotada ao vivo mantém a orientação P21 (esgotada hoje, 00h00 UTC, 21h00, Fortaleza)");

            SyncCascadeShadowTracker.ResetForTests();
            WriteOldBudgetLog(rootB, "p26CotaSemBanco");
            var b = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, "p26CotaSemBanco", null,
                Path.Combine(rootB, "PreparationCache"));
            var hintB = HintOf("proxima_musica");
            check(b.Blocks.Contains("text_budget_exhausted") && b.TextBudgetExhaustedTodayUtc == null &&
                  hintB.StartsWith(TodayHintStart, StringComparison.Ordinal) && hintB.Contains("21h00"),
                "V438-P26 Teste 1 registro antigo sem discovery.sqlite (estado de hoje desconhecido) mantém a orientação P21");

            SyncCascadeShadowTracker.ResetForTests();
            WriteOldBudgetLog(rootC, "p26CotaHojeCheia");
            var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var yesterday = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");
            CreateUsageDb(Path.Combine(rootC, "Discovery", "discovery.sqlite"), new[]
            {
                (yesterday, "lrclib", 20), (yesterday, "apple_search", 20), (yesterday, "hymnary_csv", 20),
                (today, "lrclib", 20), (today, "apple_search", 20), (today, "hymnary_csv", 20), (today, "youtube_oembed", 3)
            });
            var c = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, "p26CotaHojeCheia", null,
                Path.Combine(rootC, "PreparationCache"));
            var hintC = HintOf("ao_vivo_youtube");
            check(c.Blocks.Contains("text_budget_exhausted") && c.TextBudgetExhaustedTodayUtc == true &&
                  hintC.StartsWith(TodayHintStart, StringComparison.Ordinal) && hintC.Contains("00h00 UTC") && hintC.Contains("Fortaleza"),
                "V438-P26 Teste 1 cota de hoje realmente esgotada (20/20 nas fontes de texto) mantém a orientação P21");
        }
        finally
        {
            foreach (var d in new[] { rootA, rootB, rootC }) { try { Directory.Delete(d, true); } catch { } }
        }
    }

    private static void BudgetEarlierDayTodayHasBalance(Action<bool, string> check)
    {
        var root = TempRoot();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            const string id = "p26CotaDiaAnterior";
            WriteOldBudgetLog(root, id);
            var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var yesterday = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");
            var db = Path.Combine(root, "Discovery", "discovery.sqlite");
            CreateUsageDb(db, new[]
            {
                (yesterday, "lrclib", 20), (yesterday, "apple_search", 20), (yesterday, "hymnary_csv", 20),
                (today, "lrclib", 0), (today, "apple_search", 0), (today, "hymnary_csv", 0)
            });
            var before = File.ReadAllBytes(db);
            var beforeWrite = File.GetLastWriteTimeUtc(db);

            var s = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, id, null,
                Path.Combine(root, "PreparationCache"));
            using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
            var r = doc.RootElement;
            var entry = r.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == "pedidos");
            var hint = entry.GetProperty("operatorHint").GetString() ?? "";
            check(s.Blocks.Contains("text_budget_exhausted") &&
                  entry.GetProperty("blocks").EnumerateArray().Any(x => x.GetString() == "text_budget_exhausted"),
                "V438-P26 Teste 2 bloqueio text_budget_exhausted continua aparecendo (compatível com P9/P10)");
            check(s.TextBudgetExhaustedTodayUtc == false,
                "V438-P26 Teste 2 leitura somente leitura mostra saldo na cota UTC de hoje (ontem 20/20, hoje 0/20)");
            check(hint.Contains("dia anterior") && hint.Contains("ainda tem saldo") && hint.Contains("00h00 UTC") &&
                  hint.Contains("21h00") && hint.Contains("Fortaleza") && hint.Contains("tentar preparar") &&
                  !hint.Contains("esgotada hoje"),
                "V438-P26 Teste 2 orientação diferencia registro de dia anterior e informa que a cota de hoje tem saldo");
            check((r.GetProperty("operatorHint").GetString() ?? "").Contains("dia anterior") &&
                  (r.GetProperty("summary").GetString() ?? "").Contains("O que fazer"),
                "V438-P26 Teste 2 painel do Controle Remoto mostra a nova orientação em O que fazer");
            check(File.ReadAllBytes(db).SequenceEqual(before) && File.GetLastWriteTimeUtc(db) == beforeWrite &&
                  !File.Exists(db + "-journal") && !File.Exists(db + "-wal"),
                "V438-P26 Teste 2 discovery.sqlite permanece byte a byte igual (leitura estritamente somente leitura)");
            check(!s.ProjectionAuthority && !s.VoiceAuthority && !r.GetProperty("projectionAuthority").GetBoolean() &&
                  !r.GetProperty("voiceAuthority").GetBoolean(),
                "V438-P26 Teste 2 projection_authority=false e voz=false preservados");

            // Direct reader: a UTC day with no rows at all (right after the reset) also means balance.
            check(SyncCascadeShadowTracker.ReadTodayTextQuotaExhaustedUtc(Path.Combine(root, "PreparationCache"), DateTime.UtcNow.AddDays(1)) == false,
                "V438-P26 Teste 2 dia UTC sem nenhuma linha de uso conta como cota com saldo");
            check(SyncCascadeShadowTracker.ReadTodayTextQuotaExhaustedUtc(Path.Combine(root, "PreparationCache"), DateTime.UtcNow.AddDays(-1)) == true,
                "V438-P26 Teste 2 dia UTC com todas as fontes de texto em 20/20 conta como cota esgotada");
        }
        finally { try { Directory.Delete(root, true); } catch { } }
    }

    private static void ScenarioTwoWithoutBlock(Action<bool, string> check)
    {
        var root = TempRoot();
        try
        {
            SyncCascadeShadowTracker.ResetForTests();
            const string id = "p26CenarioDoisVideo";
            var incomplete = new SyncCascadeRegistration(id, id, true, 2,
                "linha um da letra sintetica\nlinha dois da letra sintetica\nlinha tres da letra sintetica\nlinha quatro da letra sintetica",
                Array.Empty<SyncCascadeCue>());
            var s = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryProximaMusica, id, null,
                Path.Combine(root, "PreparationCache"), incomplete);
            using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
            var r = doc.RootElement;
            var entry = r.GetProperty("entries").EnumerateArray().Single(e => e.GetProperty("entryPoint").GetString() == "proxima_musica");
            var hint = entry.GetProperty("operatorHint").GetString() ?? "";
            check(s.Scenario == nameof(SyncCascadeScenario.RegisteredIncompleteOrDriftedSync) && s.Blocks.Count == 0 && s.CacheFound,
                "V438-P26 Teste 3 letra salva sem marcações de tempo é Cenário 2 sem bloqueio");
            check(hint.Length > 0 && hint.Contains("Letra salva encontrada") && hint.Contains("marcações de tempo incompletas") &&
                  hint.Contains("projeção manual (R1/R2)") && hint.Contains("em sombra"),
                "V438-P26 Teste 3 Cenário 2 sem bloqueio recebe orientação em português (projeção manual R1/R2, diagnóstico em sombra)");
            check((r.GetProperty("summary").GetString() ?? "").Contains("O que fazer") &&
                  (r.GetProperty("operatorHint").GetString() ?? "").Contains("projeção manual (R1/R2)"),
                "V438-P26 Teste 3 resumo do Controle Remoto mostra O que fazer para o Cenário 2");
            check(!s.ProjectionAuthority && !s.VoiceAuthority && !entry.GetProperty("projectionAuthority").GetBoolean() &&
                  !entry.GetProperty("voiceAuthority").GetBoolean(),
                "V438-P26 Teste 3 projection_authority=false e voz=false preservados");

            // Scenario 2 with a block keeps the block guidance (no scenario-2 text appended).
            var blocked = RemoteShadowCascadeStatus.OperatorHintFor(nameof(SyncCascadeScenario.RegisteredIncompleteOrDriftedSync),
                new[] { "visual_opt_out" }, "visual_opt_out", true, false);
            check(blocked.Contains("Leitura visual pausada") && !blocked.Contains("Letra salva encontrada"),
                "V438-P26 Teste 3 Cenário 2 com bloqueio mantém a orientação do bloqueio");
            // Scenario 1 keeps an empty hint.
            check(RemoteShadowCascadeStatus.OperatorHintFor(nameof(SyncCascadeScenario.RegisteredVerifiedSync),
                    Array.Empty<string>(), "ok", true, false) == "",
                "V438-P26 Teste 3 letra verificada continua sem orientação extra");
        }
        finally { try { Directory.Delete(root, true); } catch { } }
    }

    private static string HintOf(string entryPoint)
    {
        using var doc = JsonDocument.Parse(RemoteShadowCascadeStatus.BuildJson());
        return doc.RootElement.GetProperty("entries").EnumerateArray()
            .Single(e => e.GetProperty("entryPoint").GetString() == entryPoint)
            .GetProperty("operatorHint").GetString() ?? "";
    }

    // Creates a temporary SQLite fixture with the discovery usage table.
    private static void CreateUsageDb(string path, (string Day, string Provider, int N)[] rows)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        IntPtr db;
        if (Fixture.sqlite3_open(Z(path), out db) != 0) throw new InvalidOperationException("sqlite open");
        try
        {
            Exec(db, "create table usage(day text,provider text,n integer,primary key(day,provider))");
            foreach (var row in rows)
                Exec(db, "insert into usage values('" + row.Day + "','" + row.Provider + "'," + row.N + ")");
        }
        finally { Fixture.sqlite3_close_v2(db); }
    }

    private static void Exec(IntPtr db, string sql)
    {
        if (Fixture.sqlite3_exec(db, Z(sql), IntPtr.Zero, IntPtr.Zero, out _) != 0)
            throw new InvalidOperationException("sqlite exec");
    }

    private static byte[] Z(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        var zero = new byte[bytes.Length + 1];
        Array.Copy(bytes, zero, bytes.Length);
        return zero;
    }

    private static class Fixture
    {
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int sqlite3_open(byte[] filename, out IntPtr db);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int sqlite3_exec(IntPtr db, byte[] sql, IntPtr callback, IntPtr arg, out IntPtr err);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int sqlite3_close_v2(IntPtr db);
    }
}
