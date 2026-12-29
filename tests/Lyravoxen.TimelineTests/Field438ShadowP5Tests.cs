using System.Text.Json;
using Lyravoxen;

// V438-P5: anchor-bounded disambiguation of repeated cards (pass 2 of Field438).
// Synthetic lyrics are generic. Real receipts and cache text are verbatim read-only copies.
// No song, artist or VideoId is special-cased in production code.
static class Field438ShadowP5Tests
{
    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P5 localiza a cópia de trabalho");
        if (root == null) return;

        var field = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "Field438.cs"));
        var vocal = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.Vocal390.cs"));
        check(!field.Contains("BRWscNJ8SSo") && !field.Contains("k6x4xk2XtsY") && !field.Contains("7tC_Au7901I") &&
              !field.Contains("Fernandinho"),
            "V438-P5 Field438 não contém música, artista ou VideoId fixo");
        check(field.Contains("DisambiguateByAnchors(matches,rows,repeats,seen,ref covered);"),
            "V438-P5 passe 2 fica dentro da avaliação compartilhada por MatchCards e DiagnoseCards");
        check(vocal.Contains("voz=false {shadow412.Format()} projection_authority=false{shadowCandidate412}{shadowCache412}"),
            "V438-P5 log V412 continua voz=false e projection_authority=false");
        check(vocal.Contains("var draft=ScreenDraft412(plain,cards,duration,v.TrackName,v.Artist,.85,out var covered,out var total);"),
            "V438-P5 rascunho visual continua usando somente o texto canônico");

        SandwichedUniqueChorus(check);
        TwoChorusesInSameWindow(check);
        OneSidedAnchors(check);
        NoAnchor(check);
        RealPraSempre(check, root);
        Regressions(check, root);
    }

    // Test 1: Verse 1 -> Chorus -> Verse 2, chorus written twice in the lyric but only once
    // between the two verses. The sandwiched chorus has exactly one fitting occurrence.
    static void SandwichedUniqueChorus(Action<bool, string> check)
    {
        var lines = new[]
        {
            "Verso primeiro conta a história",   // 0
            "Refrão igual cantado junto aqui",   // 1
            "Verso segundo muda o caminho",      // 2
            "Refrão igual cantado junto aqui",   // 3
            "Final diferente desta canção"       // 4
        };
        var cards = new[]
        {
            "Verso primeiro conta a história",
            "Refrão igual cantado junto aqui",
            "Verso segundo muda o caminho"
        };
        var matches = Field438.MatchCards(lines, cards, null, null, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, null, null, .85);
        Print("V438-P5 Teste 1 refrão único entre duas estrofes", diag, matches.Length, covered);
        check(diag.Cards[1].Outcome == "matched" && diag.Cards[1].FirstLine == 1 && diag.Cards[1].LineCount == 1,
            "V438-P5 Teste 1 refrão entre duas âncoras com uma única ocorrência na janela é resolvido na linha 1");
        check(matches.Length == 3 && covered == 3 && diag.AmbiguousRepeat == 0,
            "V438-P5 Teste 1 três cartões associados cobrindo 3 linhas");
        check(matches.Select(m => m.FirstLine).SequenceEqual(new[] { 0, 1, 2 }),
            "V438-P5 Teste 1 linhas associadas em ordem monotônica 0,1,2");
        check(Same(matches, diag), "V438-P5 Teste 1 diagnóstico espelha MatchCards");
    }

    // Test 2: the chorus is written twice between Verse 1 and Verse 2, only one chorus card
    // observed. Two occurrences fit the window, so it must stay ambiguous.
    static void TwoChorusesInSameWindow(Action<bool, string> check)
    {
        var lines = new[]
        {
            "Verso primeiro conta a história",   // 0
            "Refrão igual cantado junto aqui",   // 1
            "Refrão igual cantado junto aqui",   // 2
            "Verso segundo muda o caminho",      // 3
            "Final diferente desta canção"       // 4
        };
        var cards = new[]
        {
            "Verso primeiro conta a história",
            "Refrão igual cantado junto aqui",
            "Verso segundo muda o caminho"
        };
        var matches = Field438.MatchCards(lines, cards, null, null, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, null, null, .85);
        Print("V438-P5 Teste 2 dois refrões na mesma janela", diag, matches.Length, covered);
        check(diag.Cards[1].Outcome == "ambiguous_repeat" && diag.AmbiguousRepeat == 1,
            "V438-P5 Teste 2 duas ocorrências na janela continuam ambiguous_repeat sem chute");
        check(matches.All(m => m.FirstLine != 1 && m.FirstLine != 2) && matches.Length == 2,
            "V438-P5 Teste 2 nenhuma ocorrência do refrão é escolhida");
        check(Same(matches, diag), "V438-P5 Teste 2 diagnóstico espelha MatchCards");

        // Same window, two chorus cards observed in sequence (not identical OCR text runs are
        // separate cards only if text differs; identical consecutive cards are repeat_observation).
        // Here the observed cards are separated by nothing, so the second is a repeat observation.
        var cardsRepeat = new[]
        {
            "Verso primeiro conta a história",
            "Refrão igual cantado junto aqui",
            "Refrão igual cantado junto aqui",
            "Verso segundo muda o caminho"
        };
        var diagRepeat = Field438.DiagnoseCards(lines, cardsRepeat, null, null, .85);
        Print("V438-P5 Teste 2b refrão observado duas vezes seguidas", diagRepeat, -1, -1);
        check(diagRepeat.Cards[1].Outcome == "ambiguous_repeat" && diagRepeat.Cards[2].Outcome == "repeat_observation",
            "V438-P5 Teste 2b observação repetida de refrão ambíguo continua sem associação");
    }

    // Extra generic checks: trailing (anchor only before) and leading (anchor only after).
    static void OneSidedAnchors(Action<bool, string> check)
    {
        // Trailing: chorus before verse and once after it; card chorus comes after the verse.
        var trailingLines = new[]
        {
            "Refrão igual cantado junto aqui",   // 0
            "Verso primeiro conta a história",   // 1
            "Ponte curta entre as duas partes",  // 2
            "Refrão igual cantado junto aqui",   // 3
            "Final diferente desta canção"       // 4
        };
        var trailingCards = new[]
        {
            "Verso primeiro conta a história",
            "Ponte curta entre as duas partes",
            "Refrão igual cantado junto aqui"
        };
        var tm = Field438.MatchCards(trailingLines, trailingCards, null, null, .85, out var tc);
        var td = Field438.DiagnoseCards(trailingLines, trailingCards, null, null, .85);
        Print("V438-P5 extra refrão depois da última âncora (uma ocorrência depois)", td, tm.Length, tc);
        check(td.Cards[2].Outcome == "matched" && td.Cards[2].FirstLine == 3,
            "V438-P5 extra refrão depois da última âncora com uma única ocorrência posterior é resolvido na linha 3");
        check(Same(tm, td), "V438-P5 extra trailing diagnóstico espelha MatchCards");

        // Trailing with two occurrences after the last anchor: stays ambiguous.
        var trailingTwoLines = new[]
        {
            "Verso primeiro conta a história",   // 0
            "Refrão igual cantado junto aqui",   // 1
            "Ponte curta entre as duas partes",  // 2
            "Refrão igual cantado junto aqui",   // 3
            "Final diferente desta canção"       // 4
        };
        var trailingTwoCards = new[]
        {
            "Verso primeiro conta a história",
            "Refrão igual cantado junto aqui"
        };
        var t2d = Field438.DiagnoseCards(trailingTwoLines, trailingTwoCards, null, null, .85);
        Print("V438-P5 extra refrão depois da última âncora (duas ocorrências depois)", t2d, -1, -1);
        check(t2d.Cards[1].Outcome == "ambiguous_repeat",
            "V438-P5 extra duas ocorrências depois da última âncora continuam ambiguous_repeat");

        // Leading: chorus card before the first anchor, one occurrence before and one after.
        var leadingCards = new[]
        {
            "Refrão igual cantado junto aqui",
            "Verso primeiro conta a história",
            "Ponte curta entre as duas partes"
        };
        var lm = Field438.MatchCards(trailingLines, leadingCards, null, null, .85, out var lc);
        var ld = Field438.DiagnoseCards(trailingLines, leadingCards, null, null, .85);
        Print("V438-P5 extra refrão antes da primeira âncora (uma ocorrência antes)", ld, lm.Length, lc);
        check(ld.Cards[0].Outcome == "matched" && ld.Cards[0].FirstLine == 0,
            "V438-P5 extra refrão antes da primeira âncora com uma única ocorrência anterior é resolvido na linha 0");
        check(lm.Select(m => m.FirstLine).SequenceEqual(new[] { 0, 1, 2 }),
            "V438-P5 extra leading mantém ordem monotônica 0,1,2");
        check(Same(lm, ld), "V438-P5 extra leading diagnóstico espelha MatchCards");

        // Leading with two occurrences before the first anchor: stays ambiguous.
        var leadingTwoLines = new[]
        {
            "Refrão igual cantado junto aqui",   // 0
            "Ponte curta entre as duas partes",  // 1
            "Refrão igual cantado junto aqui",   // 2
            "Verso primeiro conta a história",   // 3
            "Final diferente desta canção"       // 4
        };
        var leadingTwoCards = new[]
        {
            "Refrão igual cantado junto aqui",
            "Verso primeiro conta a história"
        };
        var l2d = Field438.DiagnoseCards(leadingTwoLines, leadingTwoCards, null, null, .85);
        Print("V438-P5 extra refrão antes da primeira âncora (duas ocorrências antes)", l2d, -1, -1);
        check(l2d.Cards[0].Outcome == "ambiguous_repeat",
            "V438-P5 extra duas ocorrências antes da primeira âncora continuam ambiguous_repeat");
    }

    // No confirmed anchor at all: repeated cards are never resolved.
    static void NoAnchor(Action<bool, string> check)
    {
        var lines = new[]
        {
            "Refrão igual cantado junto aqui",
            "Ponte curta entre as duas partes",
            "Refrão igual cantado junto aqui",
            "Final diferente desta canção"
        };
        var cards = new[]
        {
            "Refrão igual cantado junto aqui",
            "Refrão igual cantado de novo aqui"
        };
        var m = Field438.MatchCards(lines, cards, null, null, .85, out var covered);
        var d = Field438.DiagnoseCards(lines, cards, null, null, .85);
        Print("V438-P5 extra sem nenhuma âncora", d, m.Length, covered);
        check(m.Length == 0 && d.Cards[0].Outcome == "ambiguous_repeat",
            "V438-P5 extra sem âncora confirmada o refrão repetido não é resolvido");
    }

    // Test 3: real BRWscNJ8SSo receipt (12 cards) + real same-VideoId PreparationCache text.
    static void RealPraSempre(Action<bool, string> check, string root)
    {
        var dir = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p4");
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "BRWscNJ8SSo.json")));
        var receipt = doc.RootElement;
        var cards = receipt.GetProperty("cards").EnumerateArray().Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
        var recording = receipt.GetProperty("binding").GetProperty("recording").GetString();
        check(cards.Length == 12 && recording == "BRWscNJ8SSo", "V438-P5 Teste 3 recibo real tem 12 cartões e VideoId exato");
        check(receipt.GetProperty("projection_authority").GetBoolean() == false &&
              receipt.GetProperty("timing_kind").GetString() == "visible_card_not_vocal_onset",
            "V438-P5 Teste 3 recibo real mantém projection_authority=false e sem onset vocal");

        var cache = Path.Combine(Path.GetTempPath(), "lyravoxen-v438-p5-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(cache);
        try
        {
            var prepName = "e62d233305ff55f9672e74b965a1cc66bde29409203fcba3d8290c4e5545515f.prep.json";
            File.Copy(Path.Combine(dir, prepName), Path.Combine(cache, prepName));
            var r = Field438PreparationCacheShadow.Diagnose(cache, recording, cards, null, null);
            Console.WriteLine("V438-P5 Teste 3 BRWscNJ8SSo depois: " + r.Format() + " (antes P4: matched=4 covered=17 ambiguous=4)");
            if (r.Diagnosis != null)
                foreach (var row in r.Diagnosis.Cards)
                    Console.WriteLine($"  cartão {row.Card}: {row.Outcome} score={row.MaxScore:0.000} linha={row.FirstLine} n={row.LineCount}");
            check(r.Found && r.VideoId == recording, "V438-P5 Teste 3 usa somente a entrada de cache com VideoId exato");
            check(r.Diagnosis != null && !r.Diagnosis.InputRejected, "V438-P5 Teste 3 diagnóstico não rejeita a entrada");
            if (r.Diagnosis == null) return;
            var matched = r.Diagnosis.Cards.Where(x => x.Outcome == "matched").ToArray();
            var mono = true;
            for (var i = 1; i < matched.Length; i++)
                if (matched[i].FirstLine < matched[i - 1].FirstLine + matched[i - 1].LineCount) mono = false;
            Console.WriteLine("V438-P5 Teste 3 ordem: " + string.Join(",", matched.Select(x => $"{x.FirstLine}+{x.LineCount}")) + " monotônica=" + mono);
            check(mono, "V438-P5 Teste 3 linhas associadas seguem ordem monotônica sem sobreposição");
            check(r.Diagnosis.Matched >= 4 && r.Covered >= 17,
                "V438-P5 Teste 3 não perde nenhuma das 4 associações / 17 linhas da P4");
            // Each still-ambiguous card must have 0 or 2+ fitting occurrences in its anchor window.
            var lines = Field438PreparationCacheShadow.SplitLines(
                JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, prepName))).RootElement.GetProperty("PlainText").GetString());
            foreach (var row in r.Diagnosis.Cards.Where(x => x.Outcome == "ambiguous_repeat"))
            {
                var prev = matched.Where(x => x.Card < row.Card).LastOrDefault();
                var next = matched.Where(x => x.Card > row.Card).FirstOrDefault();
                var prevEnd = prev == null ? (int?)null : prev.FirstLine + prev.LineCount;
                var nextStart = next == null ? (int?)null : next.FirstLine;
                var occ = Occurrences(lines, cards[row.Card], .85)
                    .Where(o => (prevEnd == null || o.start >= prevEnd) && (nextStart == null || o.start + o.count <= nextStart))
                    .Select(o => o.start).Distinct().ToArray();
                Console.WriteLine($"  ambíguo cartão {row.Card}: janela=[{prevEnd?.ToString() ?? "-"},{nextStart?.ToString() ?? "-"}) ocorrências_na_janela={occ.Length} inícios={string.Join("/", occ)}");
                check(occ.Length != 1, $"V438-P5 Teste 3 cartão ambíguo {row.Card} só continua ambíguo porque a janela não tem exatamente uma ocorrência");
            }
            foreach (var other in new[] { "k6x4xk2XtsY", "brwscnj8sso", "" })
            {
                var r2 = Field438PreparationCacheShadow.Diagnose(cache, other, cards, null, null);
                check(!r2.Found && r2.Format() == "sombra_cache=ausente",
                    "V438-P5 Teste 3 VideoId diferente continua rejeitado: '" + other + "'");
            }
        }
        finally
        {
            try { Directory.Delete(cache, true); } catch { }
        }
    }

    // Test 4: regressions on the P1/P2 real receipts and negative controls.
    static void Regressions(Action<bool, string> check, string root)
    {
        var dir = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p1");
        foreach (var (id, title, artist, expectedCards) in new[]
                 {
                     ("k6x4xk2XtsY", "Jeová Jireh", "Aline Barros", 8),
                     ("7tC_Au7901I", "Bondade de Deus", "Isaias Saad", 5)
                 })
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, id + ".json")));
            var receipt = doc.RootElement;
            var cards = receipt.GetProperty("cards").EnumerateArray().Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
            var lines = File.ReadAllText(Path.Combine(dir, id + ".lyrics.txt"))
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            check(cards.Length == expectedCards && receipt.GetProperty("binding").GetProperty("recording").GetString() == id &&
                  receipt.GetProperty("projection_authority").GetBoolean() == false,
                "V438-P5 Teste 4 " + id + " mantém cartões, VideoId exato e projection_authority=false");
            var m = Field438.MatchCards(lines, cards, title, artist, .85, out var covered);
            var d = Field438.DiagnoseCards(lines, cards, title, artist, .85);
            Print($"V438-P5 Teste 4 {id}", d, m.Length, covered);
            check(Same(m, d), "V438-P5 Teste 4 " + id + " diagnóstico espelha MatchCards");
            if (id == "k6x4xk2XtsY")
                check(m.Length == 0 && d.Cards[0].Outcome == "metadata",
                    "V438-P5 Teste 4 k6x4xk2XtsY continua sem associação forçada abaixo do limiar");
            if (id == "7tC_Au7901I")
                check(m.Length == 2 && covered == 5,
                    "V438-P5 Teste 4 7tC_Au7901I mantém 2 associações e 5 linhas");
        }

        var unrelatedLines = new[]
        {
            "Barquinho pequeno navega no rio",
            "A maré sobe devagar na areia",
            "Gaivotas cruzam o céu azul",
            "O farol antigo pisca na noite"
        };
        var unrelatedCards = new[]
        {
            "Montanha alta coberta de neve",
            "O trem distante apita no vale",
            "Janela fechada contra o frio"
        };
        var um = Field438.MatchCards(unrelatedLines, unrelatedCards, null, null, .85, out var uc);
        check(um.Length == 0 && uc == 0, "V438-P5 Teste 4 letra de outra música continua com 0 associações");

        var scrambledLines = new[]
        {
            "Primeira frase desta letra clara",
            "Segunda frase continua a história",
            "Terceira frase muda o caminho",
            "Quarta frase encerra o passeio"
        };
        var scrambledCards = new[]
        {
            "clara letra desta frase Primeira",
            "história a continua frase Segunda",
            "caminho o muda frase Terceira"
        };
        var sm = Field438.MatchCards(scrambledLines, scrambledCards, null, null, .85, out var sc);
        check(sm.Length == 0 && sc == 0, "V438-P5 Teste 4 cartões embaralhados continuam com 0 associações");

        // Negative control with a repeated chorus: unrelated lyric that repeats a phrase.
        var repeatedOther = new[]
        {
            "Montanha alta coberta de neve",
            "O trem distante apita no vale",
            "Janela fechada contra o frio",
            "O trem distante apita no vale",
            "Estrada longa segue até o porto"
        };
        var chorusCards = new[]
        {
            "Verso primeiro conta a história",
            "Refrão igual cantado junto aqui",
            "Verso segundo muda o caminho"
        };
        var rm = Field438.MatchCards(repeatedOther, chorusCards, null, null, .85, out var rc);
        check(rm.Length == 0 && rc == 0, "V438-P5 Teste 4 letra alheia com frase repetida continua com 0 associações");
    }

    // Independent re-implementation of the pass-1 candidate rule, used only to explain
    // why a real card stayed ambiguous.
    static List<(int start, int count, double score)> Occurrences(string[] lines, string card, double minimum)
    {
        static string N(string s)
        {
            var d = s.Normalize(System.Text.NormalizationForm.FormD);
            var p = new string(d.Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray());
            return System.Text.RegularExpressions.Regex.Replace(p.ToUpperInvariant(), @"[^\p{L}\p{N}]+", " ").Trim();
        }
        static string[] W(string s) => N(s).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        static int Dist(string a, string b)
        {
            var prev = Enumerable.Range(0, b.Length + 1).ToArray();
            for (var i = 1; i <= a.Length; i++)
            {
                var next = new int[b.Length + 1];
                next[0] = i;
                for (var j = 1; j <= b.Length; j++)
                    next[j] = Math.Min(Math.Min(next[j - 1] + 1, prev[j] + 1), prev[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
                prev = next;
            }
            return prev[b.Length];
        }
        static double Cost(string a, string b)
        {
            if (a == b) return 0;
            int max = Math.Max(a.Length, b.Length), min = Math.Min(a.Length, b.Length);
            if (min < 4) return 1;
            var dd = Dist(a, b);
            if (dd == 1 && max >= 5) return 0.20;
            if (dd == 2 && max >= 7 && (double)dd / max <= 0.30) return 0.40;
            return 1;
        }
        static double Sim(string[] a, string[] b)
        {
            if (a.Length == 0 || b.Length == 0) return 0;
            var prev = Enumerable.Range(0, b.Length + 1).Select(x => (double)x).ToArray();
            for (var i = 1; i <= a.Length; i++)
            {
                var next = new double[b.Length + 1];
                next[0] = i;
                for (var j = 1; j <= b.Length; j++)
                    next[j] = Math.Min(Math.Min(next[j - 1] + 1, prev[j] + 1), prev[j - 1] + Cost(a[i - 1], b[j - 1]));
                prev = next;
            }
            return 1.0 - prev[b.Length] / Math.Max(a.Length, b.Length);
        }
        var cw = W(card);
        var expected = lines.Select(N).ToArray();
        var all = new List<(int start, int count, double score)>();
        for (var s = 0; s < expected.Length; s++)
            for (var e = s + 1; e <= Math.Min(expected.Length, s + 12); e++)
            {
                var score = Sim(W(string.Join(" ", expected.Skip(s).Take(e - s))), cw);
                if (score >= minimum) all.Add((s, e - s, score));
            }
        if (all.Count == 0) return all;
        var best = all.Max(x => x.score);
        return all.Where(x => best - x.score <= .015).ToList();
    }

    static void Print(string label, Field438.CardDiagnosisSummary diag, int matches, int covered)
    {
        Console.WriteLine(label + ": " + diag.Format() + (matches >= 0 ? $" matches={matches} covered={covered}" : ""));
        foreach (var row in diag.Cards)
            Console.WriteLine($"  cartão {row.Card}: {row.Outcome} score={row.MaxScore:0.000} linha={row.FirstLine} n={row.LineCount}");
    }

    static bool Same(Field438.CardMatch[] matches, Field438.CardDiagnosisSummary diag)
    {
        var a = diag.Cards.Where(x => x.Outcome == "matched").Select(x => (x.Card, x.FirstLine, x.LineCount)).ToArray();
        var b = matches.Select(x => (x.FirstCard, x.FirstLine, x.LineCount)).ToArray();
        return a.SequenceEqual(b) && diag.Matched == matches.Length;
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
