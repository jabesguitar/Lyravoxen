using System.Text.Json;
using Lyravoxen;

// V438-P4: read-only shadow bridge from PreparationCache (exact VideoId only).
// Fixtures are verbatim read-only copies of the real VisualReview receipt and the real
// PreparationCache entry. No song, artist or VideoId is special-cased in production code.
static class Field438ShadowP4Tests
{
    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P4 localiza a cópia de trabalho");
        if (root == null) return;

        var helper = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "Field438PreparationCacheShadow.cs"));
        var vocal = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.Vocal390.cs"));
        check(!helper.Contains("BRWscNJ8SSo") && !helper.Contains("k6x4xk2XtsY") && !helper.Contains("Fernandinho"),
            "V438-P4 ponte sombra não contém música, artista ou VideoId fixo");
        check(!helper.Contains("File.Write") && !helper.Contains("File.Delete") && !helper.Contains("File.Move"),
            "V438-P4 ponte sombra é somente leitura");

        // Test 4: V412 log keeps voz=false and projection_authority=false.
        check(vocal.Contains("voz=false {shadow412.Format()} projection_authority=false{shadowCandidate412}{shadowCache412}"),
            "V438-P4 log V412 continua voz=false e projection_authority=false");
        check(vocal.Contains("if(plain.Length<2 && cards.Length>0){"),
            "V438-P4 ponte sombra só roda quando o texto canônico está vazio e há cartões");
        check(vocal.Contains("var draft=ScreenDraft412(plain,cards,duration,v.TrackName,v.Artist,.85,out var covered,out var total);"),
            "V438-P4 rascunho visual continua usando somente o texto canônico");

        var dir = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p4");
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "BRWscNJ8SSo.json")));
        var receipt = doc.RootElement;
        var cards = receipt.GetProperty("cards").EnumerateArray().Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
        var recording = receipt.GetProperty("binding").GetProperty("recording").GetString();
        check(cards.Length == 12, "V438-P4 recibo real tem 12 cartões OCR");
        check(receipt.GetProperty("projection_authority").GetBoolean() == false,
            "V438-P4 recibo real mantém projection_authority=false");
        check(recording == "BRWscNJ8SSo", "V438-P4 recibo real pertence ao VideoId do fixture");

        // Cache folder with only the real same-VideoId prep file.
        var cache = Path.Combine(Path.GetTempPath(), "lyravoxen-v438-p4-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(cache);
        try
        {
            var prepName = "e62d233305ff55f9672e74b965a1cc66bde29409203fcba3d8290c4e5545515f.prep.json";
            File.Copy(Path.Combine(dir, prepName), Path.Combine(cache, prepName));
            File.WriteAllText(Path.Combine(cache, "malformed.prep.json"), "{ isto nao e json");
            var before = Directory.GetFiles(cache).ToDictionary(f => f, f => File.GetLastWriteTimeUtc(f) + "|" + new FileInfo(f).Length);

            // Test 1: real cards + real same-VideoId cache.
            var r1 = Field438PreparationCacheShadow.Diagnose(cache, recording, cards, null, null);
            Console.WriteLine("V438-P4 BRWscNJ8SSo: " + r1.Format() +
                $" arquivos={r1.FilesScanned} exatos={r1.ExactVideoIdEntries} malformados={r1.MalformedIgnored} linhas_distintas={r1.DistinctLines}");
            if (r1.Diagnosis != null)
                foreach (var row in r1.Diagnosis.Cards)
                    Console.WriteLine($"  cartão {row.Card}: {row.Outcome} score={row.MaxScore:0.000} linha={row.FirstLine} n={row.LineCount}");
            check(r1.Found && r1.VideoId == recording, "V438-P4 Teste 1 encontra a entrada de cache com VideoId exato");
            check(r1.MalformedIgnored == 1, "V438-P4 arquivo de cache malformado é ignorado com segurança");
            check(r1.Diagnosis != null && !r1.Diagnosis.InputRejected, "V438-P4 Teste 1 diagnóstico não rejeita a entrada");
            var starts = r1.MatchedRows.Select(m => m.FirstLine).ToArray();
            var mono = starts.Zip(starts.Skip(1), (a, b) => b >= a).All(x => x);
            Console.WriteLine("V438-P4 ordem das linhas associadas: " + string.Join(",", starts) + " monotônica=" + mono);
            check(mono, "V438-P4 Teste 1 linhas associadas seguem ordem monotônica");
            check(r1.Format().StartsWith("sombra_cache=ok "), "V438-P4 Teste 1 resumo começa com sombra_cache=ok");

            var after = Directory.GetFiles(cache).ToDictionary(f => f, f => File.GetLastWriteTimeUtc(f) + "|" + new FileInfo(f).Length);
            check(before.Count == after.Count && before.All(kv => after.TryGetValue(kv.Key, out var v) && v == kv.Value),
                "V438-P4 leitura do cache não altera nenhum arquivo");

            // Test 2: exact VideoId enforcement.
            foreach (var other in new[] { "k6x4xk2XtsY", "brwscnj8sso", "BRWscNJ8SSoX", "" })
            {
                var r2 = Field438PreparationCacheShadow.Diagnose(cache, other, cards, null, null);
                Console.WriteLine($"V438-P4 VideoId diferente '{other}': " + r2.Format() + $" exatos={r2.ExactVideoIdEntries}");
                check(!r2.Found && r2.Format() == "sombra_cache=ausente" && r2.ExactVideoIdEntries == 0,
                    "V438-P4 Teste 2 VideoId diferente ou com caixa diferente é rejeitado: '" + other + "'");
            }
        }
        finally
        {
            try { Directory.Delete(cache, true); } catch { }
        }

        // Test 3: negative control, unrelated lyrics.
        var unrelated = File.ReadAllText(Path.Combine(dir, "k6x4xk2XtsY.lyrics.txt"))
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var neg = Field438.DiagnoseCards(unrelated, cards, null, null, .85);
        Field438.MatchCards(unrelated, cards, null, null, .85, out var negCovered);
        Console.WriteLine("V438-P4 controle negativo (letra de outra música): " + neg.Format() + " covered=" + negCovered);
        foreach (var row in neg.Cards)
            Console.WriteLine($"  cartão {row.Card}: {row.Outcome} score={row.MaxScore:0.000}");
        check(neg.Matched == 0 && negCovered == 0, "V438-P4 Teste 3 letra de outra música produz 0 associações");
    }

    static string? FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "src", "Lyravoxen.Desktop", "MainWindow.Vocal390.cs")) &&
                Directory.Exists(Path.Combine(dir.FullName, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p4")))
                return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }
}
