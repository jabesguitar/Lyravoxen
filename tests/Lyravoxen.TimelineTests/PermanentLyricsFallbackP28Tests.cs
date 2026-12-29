using System.Text;
using System.Text.Json;
using Lyravoxen;
using Lyravoxen.Services;

// V438-P28: read-only fallback to the permanent lyrics archive (Letras/letras-permanentes.json)
// when the PreparationCache has no usable lyric for the exact VideoId. Exact ordinal,
// case-sensitive VideoId only. Synthetic fixtures live in temporary folders; the real-data
// check only reads %LOCALAPPDATA%\Lyravoxen and the configured permanent archive.
static class PermanentLyricsFallbackP28Tests
{
    private const string Id = "p28VideoExato";
    private const string Lyric =
        "Quando a noite chega devagar\nA luz da casa fica acesa\nGuardarei cada palavra no peito\nE seguirei firme pela estrada\nO vento leva embora o medo\nE a manha volta a cantar";
    private static readonly string[] Cards =
    {
        "Quando a noite chega devagar\nA luz da casa fica acesa",
        "Guardarei cada palavra no peito\nE seguirei firme pela estrada",
        "O vento leva embora o medo\nE a manha volta a cantar"
    };

    public static void Run(Action<bool, string> check)
    {
        var root = Path.Combine(Path.GetTempPath(), "lyravoxen-p28-" + Guid.NewGuid().ToString("N"));
        var cache = Path.Combine(root, "PreparationCache");
        Directory.CreateDirectory(cache);
        var archive = Path.Combine(root, "Letras", "letras-permanentes.json");
        Directory.CreateDirectory(Path.GetDirectoryName(archive)!);
        try
        {
            WriteArchive(archive, new Dictionary<string, object>
            {
                ["youtube:" + Id] = new { VideoId = Id, Title = "sintetica", Artist = "sintetico", FullLyrics = Lyric, Cues = Array.Empty<object>() },
                ["youtube:p28OutroVideo"] = new { VideoId = "p28OutroVideo", Title = "sintetica", Artist = "sintetico", FullLyrics = "Outra letra qualquer aqui\nCom duas linhas diferentes", Cues = Array.Empty<object>() }
            });
            var before = File.ReadAllBytes(archive);
            var beforeStamp = File.GetLastWriteTimeUtc(archive);

            // 1. Exact VideoId, PreparationCache absent -> permanent lyric loaded, Field438 matches cards.
            var missingCache = Path.Combine(root, "nao-existe", "PreparationCache");
            var exact = PermanentLyricsShadowReader.TryReadExact(archive, Id);
            var r1 = Field438PreparationCacheShadow.Diagnose(missingCache, Id, Cards, null, null, .85, null, archive);
            Console.WriteLine($"V438-P28 Teste 1 exato: linhas={exact?.LineCount} {r1.Format()} fonte={r1.LyricSource}");
            check(exact != null && exact.LineCount == 6 && string.Equals(exact.VideoId, Id, StringComparison.Ordinal),
                "V438-P28 Teste 1 VideoId exato carrega as 6 linhas da letra permanente");
            check(r1.Found && r1.LyricSource == PermanentLyricsShadowReader.SourcePermanentReadOnly && r1.LineCount == 6 &&
                  r1.Diagnosis != null && r1.Diagnosis.Matched >= 3 && r1.Format().Contains("sombra_letra_permanente=somente_leitura", StringComparison.Ordinal),
                "V438-P28 Teste 1 sem PreparationCache a letra permanente do VideoId exato permite ao Field438 associar os cartões");

            // Cache exists but has no entry for this VideoId: same fallback.
            var r1b = Field438PreparationCacheShadow.Diagnose(cache, Id, Cards, null, null, .85, null, archive);
            check(r1b.Found && r1b.LyricSource == PermanentLyricsShadowReader.SourcePermanentReadOnly && r1b.Diagnosis?.Matched >= 3,
                "V438-P28 Teste 1 cache existente sem entrada deste VideoId também usa a letra permanente exata");

            // 2. Case-swapped VideoId refused.
            var swapped = Id.ToUpperInvariant() == Id ? Id.ToLowerInvariant() : SwapCase(Id);
            var c2 = PermanentLyricsShadowReader.TryReadExact(archive, swapped);
            var r2 = Field438PreparationCacheShadow.Diagnose(missingCache, swapped, Cards, null, null, .85, null, archive);
            check(c2 == null && !r2.Found && r2.LineCount == 0 && r2.Format() == "sombra_cache=ausente",
                $"V438-P28 Teste 2 VideoId com maiúsculas trocadas ({swapped}) é recusado (0 linhas)");

            // 3. Different VideoId refused.
            var c3 = PermanentLyricsShadowReader.TryReadExact(archive, "p28VideoDiferente");
            var r3 = Field438PreparationCacheShadow.Diagnose(missingCache, "p28VideoDiferente", Cards, null, null, .85, null, archive);
            check(c3 == null && !r3.Found && r3.LineCount == 0,
                "V438-P28 Teste 3 VideoId diferente é recusado (0 linhas), sem casar por título ou artista");

            // Key says one id but record VideoId says another: record identity wins, refused.
            var tricky = Path.Combine(root, "Letras", "chave-enganosa.json");
            WriteArchive(tricky, new Dictionary<string, object>
            {
                ["youtube:p28ChavePedida"] = new { VideoId = "p28OutroDono", FullLyrics = Lyric, Cues = Array.Empty<object>() }
            });
            check(PermanentLyricsShadowReader.TryReadExact(tricky, "p28ChavePedida") == null,
                "V438-P28 Teste 3 chave do arquivo não vale se o VideoId gravado na ficha for outro");

            // 4. Missing or corrupt permanent file degrades gracefully.
            var threw = false;
            PermanentLyricsShadowReader.PermanentLyric? miss = null, corrupt = null;
            Field438PreparationCacheShadow.CacheShadowResult? rm = null, rc = null;
            var corruptPath = Path.Combine(root, "Letras", "corrompido.json");
            File.WriteAllText(corruptPath, "{ isto nao e json", new UTF8Encoding(false));
            var missingPath = Path.Combine(root, "Letras", "nao-existe.json");
            try
            {
                miss = PermanentLyricsShadowReader.TryReadExact(missingPath, Id);
                rm = Field438PreparationCacheShadow.Diagnose(missingCache, Id, Cards, null, null, .85, null, missingPath);
                corrupt = PermanentLyricsShadowReader.TryReadExact(corruptPath, Id);
                rc = Field438PreparationCacheShadow.Diagnose(missingCache, Id, Cards, null, null, .85, null, corruptPath);
                SyncCascadeShadowTracker.EvaluateShadow("pedidos", Id, null, missingCache, null, null, null, corruptPath);
            }
            catch { threw = true; }
            check(!threw && miss == null && corrupt == null && rm is { Found: false } && rc is { Found: false },
                "V438-P28 Teste 4 arquivo permanente ausente ou corrompido degrada sem exceção");

            // PreparationCache with a usable lyric keeps priority; permanent is not consulted.
            var prep = JsonSerializer.Serialize(new { VideoId = Id, PlainText = Lyric, CreatedAtUtc = "2026-12-20T00:00:00Z" });
            File.WriteAllText(Path.Combine(cache, "p28.prep.json"), prep, new UTF8Encoding(false));
            var r4 = Field438PreparationCacheShadow.Diagnose(cache, Id, Cards, null, null, .85, null, archive);
            check(r4.Found && r4.LyricSource == PermanentLyricsShadowReader.SourcePreparationCache && r4.Format().StartsWith("sombra_cache=ok", StringComparison.Ordinal),
                "V438-P28 Teste 4 cache com letra utilizável continua tendo prioridade sobre a letra permanente");

            // Shadow cascade: no cache -> permanent lyric, source surfaced, cache reported absent.
            SyncCascadeShadowTracker.ResetForTests();
            var s1 = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, Id, null, missingCache, null, null, null, archive);
            var remote = RemoteShadowCascadeStatus.BuildJson();
            var remoteText = JsonSerializer.Deserialize<JsonElement>(remote).GetProperty("operatorHint").GetString() ?? "";
            Console.WriteLine("V438-P28 cascata: " + s1.LogLine);
            check(s1.LyricSource == PermanentLyricsShadowReader.SourcePermanentReadOnly && !s1.CacheFound &&
                  s1.Scenario != nameof(SyncCascadeScenario.NoRegisteredLyric) &&
                  s1.DiagnosticReason.Contains("letra_das_letras_permanentes_somente_leitura", StringComparison.Ordinal) &&
                  s1.LogLine.Contains("fonte_letra=letras_permanentes_somente_leitura", StringComparison.Ordinal),
                "V438-P28 cascata sombra usa a letra permanente exata e informa a origem somente leitura");
            check(remoteText.Contains(RemoteShadowCascadeStatus.HintPermanentLyric, StringComparison.Ordinal) &&
                  !remoteText.Contains(RemoteShadowCascadeStatus.HintNoLyric, StringComparison.Ordinal),
                "V438-P28 Controle Remoto explica que a letra veio das letras permanentes (somente leitura)");
            var s2 = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, swapped, null, missingCache, null, null, null, archive);
            check(s2.LyricSource == "nenhuma" && s2.Scenario == nameof(SyncCascadeScenario.NoRegisteredLyric),
                "V438-P28 cascata sombra recusa VideoId com maiúsculas trocadas");
            var s3 = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryPedidos, Id, null, cache, null, null, null, archive);
            check(s3.LyricSource == PermanentLyricsShadowReader.SourcePreparationCache && s3.CacheFound,
                "V438-P28 cascata sombra mantém a letra do PreparationCache quando ela existe");

            // 5. Authorities stay false; archive untouched.
            check(!s1.ProjectionAuthority && !s1.VoiceAuthority && !s2.ProjectionAuthority && !s2.VoiceAuthority &&
                  remote.Contains("\"projectionAuthority\":false", StringComparison.Ordinal) &&
                  remote.Contains("\"voiceAuthority\":false", StringComparison.Ordinal),
                "V438-P28 Teste 5 projection_authority=false e voz=false preservados");
            check(before.AsSpan().SequenceEqual(File.ReadAllBytes(archive)) && File.GetLastWriteTimeUtc(archive) == beforeStamp &&
                  !File.Exists(archive + ".bak"),
                "V438-P28 Teste 5 arquivo de letras permanentes não foi alterado nem ganhou .bak");

            RealData(check);
        }
        finally
        {
            SyncCascadeShadowTracker.ResetForTests();
            try { Directory.Delete(root, true); } catch { }
        }
    }

    private static void RealData(Action<bool, string> check)
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var vr = Path.Combine(local, "Lyravoxen", "VisualReview");
        var pc = Path.Combine(local, "Lyravoxen", "PreparationCache");
        var receiptPath = Path.Combine(vr, "VBeW9KIuwjs.json");
        if (!File.Exists(receiptPath))
        {
            Console.WriteLine("V438-P28 dados reais: recibo VBeW9KIuwjs ausente; verificação real pulada");
            return;
        }
        var realRoot = Path.Combine(local, "Lyravoxen", "Biblioteca Offline");
        try { var st = Path.Combine(local, "Lyravoxen", "offline-storage.json"); if (File.Exists(st)) { using var sd = JsonDocument.Parse(File.ReadAllText(st)); if (sd.RootElement.TryGetProperty("rootFolder", out var rf) && !string.IsNullOrWhiteSpace(rf.GetString())) realRoot = rf.GetString()!; } } catch { }
        var archive = Path.Combine(realRoot, "Letras", "letras-permanentes.json");
        Console.WriteLine("V438-P28 dados reais: arquivo permanente = " + archive);
        using var doc = JsonDocument.Parse(File.ReadAllText(receiptPath));
        var els = doc.RootElement.GetProperty("cards").EnumerateArray().ToArray();
        var cards = els.Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
        var times = els.Select(c => c.GetProperty("start").GetDouble()).ToArray();
        var projection = doc.RootElement.TryGetProperty("projection_authority", out var pa) && pa.GetBoolean();

        var cacheOnly = Field438PreparationCacheShadow.Diagnose(pc, "VBeW9KIuwjs", cards, null, null);
        var withPerm = Field438PreparationCacheShadow.Diagnose(pc, "VBeW9KIuwjs", cards, null, null, .85, null, archive);
        var withPermT = Field438PreparationCacheShadow.Diagnose(pc, "VBeW9KIuwjs", cards, null, null, .85, times, archive);
        var swapped = Field438PreparationCacheShadow.Diagnose(pc, "VBeW9KIuwjS", cards, null, null, .85, times, archive);
        var other = Field438PreparationCacheShadow.Diagnose(pc, "1LD8ODnWzDg", cards, null, null, .85, times, archive);
        string F(Field438PreparationCacheShadow.CacheShadowResult s) => s.Format() + " fonte=" + s.LyricSource;
        Console.WriteLine($"V438-P28 real VBeW9KIuwjs: cartões={cards.Length} projection_authority={projection} | só cache: {cacheOnly.Format()}");
        Console.WriteLine($"V438-P28 real VBeW9KIuwjs com permanente (sem tempos): {F(withPerm)}");
        Console.WriteLine($"V438-P28 real VBeW9KIuwjs com permanente (com tempos): {F(withPermT)}");
        if (withPermT.Diagnosis != null)
            foreach (var row in withPermT.Diagnosis.Cards)
                Console.WriteLine($"    cartão {row.Card}: {row.Outcome} score={row.MaxScore.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture)} linha={row.FirstLine} n={row.LineCount}");
        Console.WriteLine($"V438-P28 real sonda VBeW9KIuwjS: {F(swapped)} leitor={(PermanentLyricsShadowReader.TryReadExact(archive, "VBeW9KIuwjS") == null ? 0 : -1)} linhas");
        Console.WriteLine($"V438-P28 real sonda 1LD8ODnWzDg (cartões de VBeW9KIuwjs): {F(other)} leitor={(PermanentLyricsShadowReader.TryReadExact(archive, "1LD8ODnWzDg") == null ? 0 : -1)} linhas");

        check(!projection && !cacheOnly.Found && withPerm.Found && withPerm.LyricSource == PermanentLyricsShadowReader.SourcePermanentReadOnly &&
              withPermT.Diagnosis != null && withPermT.Diagnosis.Matched >= 4 && withPermT.Covered >= 7,
            "V438-P28 real VBeW9KIuwjs: sem cache, a letra permanente exata associa pelo menos 4 cartões reais de OCR");
        check(!swapped.Found && swapped.LineCount == 0 && PermanentLyricsShadowReader.TryReadExact(archive, "VBeW9KIuwjS") == null,
            "V438-P28 real sonda VBeW9KIuwjS (maiúscula trocada) carrega 0 linhas");
        check(PermanentLyricsShadowReader.TryReadExact(archive, "1LD8ODnWzDg") == null,
            "V438-P28 real sonda 1LD8ODnWzDg não tem letra permanente (0 linhas)");

        SyncCascadeShadowTracker.ResetForTests();
        var snap = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, "VBeW9KIuwjs", null, pc, null, null, null, archive);
        var snapSwap = SyncCascadeShadowTracker.EvaluateShadow(SyncCascadeShadowTracker.EntryAoVivoYouTube, "VBeW9KIuwjS", null, pc, null, null, null, archive);
        Console.WriteLine("V438-P28 real cascata VBeW9KIuwjs: " + snap.LogLine);
        Console.WriteLine("V438-P28 real cascata VBeW9KIuwjS: " + snapSwap.LogLine);
        check(snap.LyricSource == PermanentLyricsShadowReader.SourcePermanentReadOnly && !snap.ProjectionAuthority && !snap.VoiceAuthority &&
              snapSwap.LyricSource == "nenhuma",
            "V438-P28 real cascata sombra usa a letra permanente só para o VideoId exato, com autoridades falsas");
        SyncCascadeShadowTracker.ResetForTests();
    }

    private static string SwapCase(string s) => new(s.Select(c => char.IsUpper(c) ? char.ToLowerInvariant(c) : char.ToUpperInvariant(c)).ToArray());

    private static void WriteArchive(string path, Dictionary<string, object> items) =>
        File.WriteAllText(path, JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }), new UTF8Encoding(false));
}
