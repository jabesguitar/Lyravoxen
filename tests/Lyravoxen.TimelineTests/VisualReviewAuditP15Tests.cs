using System.Globalization;
using System.Text.Json;
using Lyravoxen;

// V438-P15: audit of the real VisualReview receipts and regression for two generic, conservative
// comparison cleanups in Field438:
//   1. generic player-chrome lines (bare clock, "Mais vídeos" shelf label, bare www address) are
//      dropped from a multi-line card when the remaining text still has at least four words;
//   2. closed parenthetical annotations ("(2x)", "(4x)", backing ad-libs) are ignored for comparison
//      when the text outside the parentheses still has content.
// Synthetic lyrics below are generic. Real receipts and cached lyrics are only read, never written.
static class VisualReviewAuditP15Tests
{
    static readonly string[] Lines =
    {
        "Quando a noite chega devagar",
        "A luz da casa fica acesa",
        "O caminho segue ate o mar",
        "E a cancao termina em paz",
        "Guardarei cada palavra no peito",
        "E seguirei firme pela estrada"
    };

    public static void Run(Action<bool, string> check)
    {
        ChromeLines(check);
        Parentheticals(check);
        NegativeControls(check);
        var root = FindRoot();
        if (root == null)
        {
            check(false, "V438-P15 raiz do projeto encontrada para ler as fixtures");
            return;
        }
        RealPraSempre(check, root);
        AuditRealReceipts(check);
    }

    static void ChromeLines(Action<bool, string> check)
    {
        var clean = new[]
        {
            "Quando a noite chega devagar\nA luz da casa fica acesa",
            "O caminho segue ate o mar\nE a cancao termina em paz"
        };
        var chrome = new[]
        {
            "Quando a noite chega devagar\nA luz da casa fica acesa\n1:22/5:53 .\nMais vídeos",
            "|\nO caminho segue ate o mar\nE a cancao termina em paz\nwww.exemplo.blogspot.com"
        };
        var mClean = Field438.MatchCards(Lines, clean, null, null, .85, out var cClean);
        var mChrome = Field438.MatchCards(Lines, chrome, null, null, .85, out var cChrome);
        var dChrome = Field438.DiagnoseCards(Lines, chrome, null, null, .85);
        Console.WriteLine($"V438-P15 Teste 1 limpo: matches={mClean.Length} covered={cClean} | com chrome: matches={mChrome.Length} covered={cChrome} {dChrome.Format()}");
        check(mClean.Length == 2 && cClean == 4, "V438-P15 Teste 1 cartões limpos associam 2 cartões e 4 linhas");
        check(mChrome.Length == 2 && cChrome == 4 && Same(mChrome, dChrome),
            "V438-P15 Teste 1 relógio, 'Mais vídeos' e endereço www no cartão não impedem a associação");
        check(dChrome.Cards.Where(x => x.Outcome == "matched").Select(x => x.FirstLine).SequenceEqual(new[] { 0, 2 }),
            "V438-P15 Teste 1 cartões com chrome associam nas linhas 0 e 2");

        // Single-line chrome card and chrome-only card are not turned into lyric matches.
        var onlyChrome = new[] { "Mais vídeos", "0:01 / 4:28", "www.exemplo.blogspot.com" };
        var mOnly = Field438.MatchCards(Lines, onlyChrome, null, null, .85, out var cOnly);
        check(mOnly.Length == 0 && cOnly == 0, "V438-P15 Teste 1 cartões só de chrome continuam com 0 associações");
    }

    static void Parentheticals(Action<bool, string> check)
    {
        var cards = new[]
        {
            "Quando a noite chega devagar (sabe o que acontece?)\nA luz da casa fica acesa",
            "O caminho segue ate o mar\nE a cancao termina em paz (2x)"
        };
        var m = Field438.MatchCards(Lines, cards, null, null, .85, out var c);
        var d = Field438.DiagnoseCards(Lines, cards, null, null, .85);
        Console.WriteLine($"V438-P15 Teste 2 ad-lib no cartão: matches={m.Length} covered={c} {d.Format()}");
        check(m.Length == 2 && c == 4 && Same(m, d),
            "V438-P15 Teste 2 ad-lib e '(2x)' entre parênteses no cartão não impedem a associação");

        var linesWithAdlib = new[]
        {
            "Quando a noite chega devagar",
            "A luz da casa fica acesa (fica acesa)",
            "O caminho segue ate o mar",
            "E a cancao termina em paz",
            "(Guardarei cada palavra no peito)",
            "E seguirei firme pela estrada"
        };
        var plainCards = new[]
        {
            "Quando a noite chega devagar\nA luz da casa fica acesa",
            "O caminho segue ate o mar\nE a cancao termina em paz"
        };
        var m2 = Field438.MatchCards(linesWithAdlib, plainCards, null, null, .85, out var c2);
        var d2 = Field438.DiagnoseCards(linesWithAdlib, plainCards, null, null, .85);
        Console.WriteLine($"V438-P15 Teste 2 ad-lib na letra: matches={m2.Length} covered={c2} {d2.Format()}");
        check(!d2.InputRejected && m2.Length == 2 && c2 == 4,
            "V438-P15 Teste 2 ad-lib entre parênteses na letra não impede a associação e linha só entre parênteses não rejeita a entrada");

        // A card that is entirely parenthetical keeps its previous classification (splash metadata).
        var splash = new[] { "(PLAYBACK OFICIAL COM LETRA)", "Guardarei cada palavra no peito\nE seguirei firme pela estrada" };
        var ds = Field438.DiagnoseCards(Lines, splash, null, null, .85);
        check(!ds.InputRejected && ds.Cards[0].Outcome == "metadata" && ds.Cards[1].Outcome == "matched",
            "V438-P15 Teste 2 cartão totalmente entre parênteses continua metadata e não é esvaziado");
    }

    static void NegativeControls(Action<bool, string> check)
    {
        var unrelatedLines = new[]
        {
            "Barquinho pequeno navega no rio",
            "A maré sobe devagar na areia",
            "Gaivotas cruzam o céu azul",
            "O farol antigo pisca na noite"
        };
        var unrelatedCards = new[]
        {
            "Montanha alta coberta de neve (2x)\nMais vídeos",
            "O trem distante apita no vale\n1:22/5:53",
            "Janela fechada contra o frio (sabe o que acontece?)"
        };
        var um = Field438.MatchCards(unrelatedLines, unrelatedCards, null, null, .85, out var uc);
        var umt = Field438.MatchCards(unrelatedLines, unrelatedCards, null, null, .85, new[] { 10.0, 22.0, 46.0 }, out var uct);
        check(um.Length == 0 && uc == 0 && umt.Length == 0 && uct == 0,
            "V438-P15 Teste 3 letra de outra música com chrome e parênteses continua com 0 associações");

        var scrambledLines = new[]
        {
            "Primeira frase desta letra clara",
            "Segunda frase continua a história",
            "Terceira frase muda o caminho",
            "Quarta frase encerra o passeio"
        };
        var scrambledCards = new[]
        {
            "clara letra desta frase Primeira (2x)\nMais vídeos",
            "história a continua frase Segunda\n0:10/3:00",
            "caminho o muda frase Terceira"
        };
        var sm = Field438.MatchCards(scrambledLines, scrambledCards, null, null, .85, out var sc);
        check(sm.Length == 0 && sc == 0, "V438-P15 Teste 3 cartões embaralhados continuam com 0 associações");

        var wrongOrder = new[]
        {
            "Guardarei cada palavra no peito\nE seguirei firme pela estrada\nMais vídeos",
            "Quando a noite chega devagar\nA luz da casa fica acesa (2x)"
        };
        var wm = Field438.MatchCards(Lines, wrongOrder, null, null, .85, out var wc);
        Console.WriteLine($"V438-P15 Teste 3 cartões fora de ordem: matches={wm.Length} covered={wc}");
        check(wm.Length <= 1, "V438-P15 Teste 3 cartões fora de ordem não ganham associação extra");
    }

    static void RealPraSempre(Action<bool, string> check, string root)
    {
        var dir = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p4");
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "BRWscNJ8SSo.json")));
        var receipt = doc.RootElement;
        var cardEls = receipt.GetProperty("cards").EnumerateArray().ToArray();
        var cards = cardEls.Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
        var times = cardEls.Select(c => c.GetProperty("start").GetDouble()).ToArray();
        var projection = receipt.GetProperty("projection_authority").GetBoolean();
        var prepName = "e62d233305ff55f9672e74b965a1cc66bde29409203fcba3d8290c4e5545515f.prep.json";
        var lines = Field438PreparationCacheShadow.SplitLines(
            JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, prepName))).RootElement.GetProperty("PlainText").GetString());
        var m0 = Field438.MatchCards(lines, cards, null, null, .85, out var c0);
        var d0 = Field438.DiagnoseCards(lines, cards, null, null, .85);
        var m1 = Field438.MatchCards(lines, cards, null, null, .85, times, out var c1);
        var d1 = Field438.DiagnoseCards(lines, cards, null, null, .85, times);
        Console.WriteLine($"V438-P15 Teste 4 BRWscNJ8SSo sem tempos: matches={m0.Length} covered={c0} {d0.Format()}");
        Console.WriteLine($"V438-P15 Teste 4 BRWscNJ8SSo com tempos: matches={m1.Length} covered={c1} {d1.Format()}");
        check(projection == false, "V438-P15 Teste 4 recibo real BRWscNJ8SSo continua projection_authority=false");
        check(Same(m0, d0) && Same(m1, d1), "V438-P15 Teste 4 diagnóstico espelha MatchCards");
        check(d0.Matched >= 6 && c0 >= 25 && d1.Matched >= 7 && c1 >= 29 && d1.AmbiguousRepeat <= 1,
            "V438-P15 Teste 4 BRWscNJ8SSo mantém >= 6/25 sem tempos e >= 7/29/1 com tempos");
        var wrongLines = d1.Cards.Where(x => x.Outcome == "matched" && x.Card is 7 or 9 or 11 && x.FirstLine is not (13 or 17 or 25 or 53)).Count();
        check(wrongLines == 0 && d1.Cards[10].Outcome == "ambiguous_repeat",
            "V438-P15 Teste 4 BRWscNJ8SSo sem associação errada e cartão 10 continua ambíguo");
    }

    // Read-only audit of every real receipt against the exact-VideoId PreparationCache entry.
    static void AuditRealReceipts(Action<bool, string> check)
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var vr = Path.Combine(local, "Lyravoxen", "VisualReview");
        var pc = Path.Combine(local, "Lyravoxen", "PreparationCache");
        if (!Directory.Exists(vr))
        {
            Console.WriteLine("V438-P15 auditoria: pasta VisualReview ausente; auditoria real pulada");
            return;
        }
        var files = Directory.GetFiles(vr, "*.json").OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Console.WriteLine($"V438-P15 auditoria: recibos JSON={files.Length}");
        var allSafe = true;
        foreach (var file in files)
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            var receipt = doc.RootElement;
            var vid = receipt.GetProperty("binding").GetProperty("recording").GetString() ?? "";
            var els = receipt.GetProperty("cards").EnumerateArray().ToArray();
            var cards = els.Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
            var times = els.Select(c => c.GetProperty("start").GetDouble()).ToArray();
            var projection = receipt.TryGetProperty("projection_authority", out var pa) && pa.GetBoolean();
            if (projection) allSafe = false;
            var shadow = Field438PreparationCacheShadow.Diagnose(pc, vid, cards, null, null, .85, null);
            var shadowT = Field438PreparationCacheShadow.Diagnose(pc, vid, cards, null, null, .85, times);
            string Fmt(Field438PreparationCacheShadow.CacheShadowResult s) =>
                !s.Found || s.Diagnosis == null
                    ? "cache=ausente"
                    : $"cache=ok linhas={s.LineCount} matched={s.Diagnosis.Matched} covered={s.Covered} amb={s.Diagnosis.AmbiguousRepeat} meta={s.Diagnosis.Metadata} below={s.Diagnosis.BelowConfidence} short={s.Diagnosis.ShortCard} repeat_obs={s.Diagnosis.RepeatObservation} max={s.Diagnosis.MaxScore.ToString("0.000", CultureInfo.InvariantCulture)}";
            Console.WriteLine($"V438-P15 auditoria {vid}: cartões={cards.Length} projection_authority={projection} | sem tempos: {Fmt(shadow)} | com tempos: {Fmt(shadowT)}");
            if (shadow.Found && shadow.Diagnosis != null)
                foreach (var row in shadow.Diagnosis.Cards)
                    Console.WriteLine($"    cartão {row.Card}: {row.Outcome} score={row.MaxScore.ToString("0.000", CultureInfo.InvariantCulture)} linha={row.FirstLine} n={row.LineCount}");
        }
        check(allSafe, "V438-P15 auditoria todos os recibos reais continuam projection_authority=false");
    }

    static bool Same(Field438.CardMatch[] matches, Field438.CardDiagnosisSummary diag)
    {
        var rows = diag.Cards.Where(x => x.Outcome == "matched").ToArray();
        return rows.Length == matches.Length;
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

