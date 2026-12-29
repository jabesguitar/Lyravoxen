using System.Globalization;
using System.Text.Json;
using Lyravoxen;

// V438-P12: conservative temporal disambiguation (pass 2B) of repeated cards in Field438.
// Pass 2B runs only when visible-card start times are supplied, only after pass 2, and only for
// cards still ambiguous_repeat that are bounded by confirmed anchors on both sides.
// Synthetic lyrics are generic. Real receipts and cache text are verbatim read-only copies.
static class Field438TemporalP12Tests
{
    static readonly string[] Lines =
    {
        "Verso primeiro conta a história agora",  // 0
        "Caminho longo segue pela estrada",       // 1
        "Janela aberta mostra o jardim",          // 2
        "Montanha distante cobre o horizonte",    // 3
        "Refrão igual cantado junto aqui",        // 4
        "Luz da manhã entra pela porta",          // 5
        "Rio tranquilo passa pela ponte",         // 6
        "Noite clara cobre toda a cidade",        // 7
        "Refrão igual cantado junto aqui",        // 8
        "Estrela brilha sobre o campo aberto",    // 9
        "Vento suave move as folhas verdes",      // 10
        "Sino antigo toca devagar",               // 11
        "Verso segundo muda o caminho agora",     // 12
        "Refrão igual cantado junto aqui",        // 13
        "Campo aberto recebe a chuva mansa",      // 14
        "Refrão igual cantado junto aqui"         // 15
    };
    static readonly string[] Cards =
    {
        "Verso primeiro conta a história agora",
        "Refrão igual cantado junto aqui",
        "Verso segundo muda o caminho agora"
    };

    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P12 localiza a cópia de trabalho");
        if (root == null) return;

        var field = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "Field438.cs"));
        var helper = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "Field438PreparationCacheShadow.cs"));
        var vocal = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.Vocal390.cs"));
        check(!field.Contains("BRWscNJ8SSo") && !field.Contains("k6x4xk2XtsY") && !field.Contains("7tC_Au7901I") &&
              !field.Contains("Fernandinho") && !field.Contains("Pra Sempre") &&
              !helper.Contains("BRWscNJ8SSo") && !helper.Contains("Fernandinho"),
            "V438-P12 Field438 e ponte sombra não contêm música, artista ou VideoId fixo");
        check(field.Contains("DisambiguateByAnchors(matches,rows,repeats,seen,ref covered);") &&
              field.Contains("DisambiguateByTime(matches,rows,repeats,seen,cardTimes,ref covered);"),
            "V438-P12 passe 2B fica dentro da avaliação compartilhada, depois do passe 2");
        check(field.Contains("TemporalMinWindowSeconds=6.0") && field.Contains("TemporalMaxBestError=0.14") &&
              field.Contains("TemporalMinMargin=0.12"),
            "V438-P12 limites conservadores: janela >= 6 s, erro <= 0,14, margem >= 0,12");
        check(vocal.Contains("var draft=ScreenDraft412(plain,cards,duration,v.TrackName,v.Artist,.85,out var covered,out var total);") &&
              vocal.Contains("Field438.MatchCards(plain,cards.Select(c=>c.text).ToArray(),title,artist,minimumConfidence,out covered);"),
            "V438-P12 rascunho visual continua só com texto (sem passe temporal) e minimumConfidence 0.85");
        check(vocal.Contains("voz=false {shadow412.Format()} projection_authority=false{shadowCandidate412}{shadowCache412}"),
            "V438-P12 log V412 continua voz=false e projection_authority=false");
        check(vocal.Contains("shadowTimes412") && !helper.Contains("File.Write"),
            "V438-P12 tempos dos cartões chegam só ao diagnóstico em sombra, ponte continua somente leitura");

        ClearFit(check);
        Midway(check);
        BadTimes(check);
        RealPraSempre(check, root);
        Regressions(check, root);
    }

    static void ClearFit(Action<bool, string> check)
    {
        var times = new[] { 10.0, 22.0, 46.0 };
        var before = Field438.DiagnoseCards(Lines, Cards, null, null, .85);
        var m = Field438.MatchCards(Lines, Cards, null, null, .85, times, out var covered);
        var d = Field438.DiagnoseCards(Lines, Cards, null, null, .85, times);
        Print("V438-P12 Teste 1 sem tempos (P5)", before, -1, -1);
        Print("V438-P12 Teste 1 refrão em t=22 s entre âncoras t=10 s e t=46 s", d, m.Length, covered);
        Explain(Lines, Cards, times, 1);
        check(before.Cards[1].Outcome == "ambiguous_repeat",
            "V438-P12 Teste 1 sem tempos o refrão continua ambiguous_repeat (comportamento P5)");
        check(d.Cards[1].Outcome == "matched" && d.Cards[1].FirstLine == 4 && d.Cards[1].LineCount == 1,
            "V438-P12 Teste 1 refrão observado perto da linha 4 é resolvido na linha 4");
        check(m.Length == 3 && covered == 3 && m.Select(x => x.FirstLine).SequenceEqual(new[] { 0, 4, 12 }),
            "V438-P12 Teste 1 três cartões associados nas linhas 0,4,12 em ordem");
        check(Same(m, d), "V438-P12 Teste 1 diagnóstico espelha MatchCards");
    }

    static void Midway(Action<bool, string> check)
    {
        var times = new[] { 10.0, 28.0, 46.0 };
        var m = Field438.MatchCards(Lines, Cards, null, null, .85, times, out var covered);
        var d = Field438.DiagnoseCards(Lines, Cards, null, null, .85, times);
        Print("V438-P12 Teste 2 refrão no meio (t=28 s)", d, m.Length, covered);
        Explain(Lines, Cards, times, 1);
        check(d.Cards[1].Outcome == "ambiguous_repeat" && d.AmbiguousRepeat == 1,
            "V438-P12 Teste 2 refrão no meio do tempo continua ambiguous_repeat (sem chute)");
        check(m.Length == 2 && covered == 2 && Same(m, d),
            "V438-P12 Teste 2 só as duas estrofes ficam associadas");
    }

    static void BadTimes(Action<bool, string> check)
    {
        var cases = new (string label, double[]? times)[]
        {
            ("sem tempos (null)", null),
            ("tempos zerados", new[] { 0.0, 0.0, 0.0 }),
            ("âncora anterior zerada", new[] { 0.0, 22.0, 46.0 }),
            ("tempos iguais", new[] { 22.0, 22.0, 22.0 }),
            ("não monotônico (refrão antes da âncora)", new[] { 30.0, 22.0, 46.0 }),
            ("não monotônico (próxima âncora antes)", new[] { 10.0, 22.0, 20.0 }),
            ("janela curta < 6 s", new[] { 10.0, 11.0, 14.0 }),
            ("tempo não finito", new[] { 10.0, double.NaN, 46.0 }),
            ("tempo negativo", new[] { -10.0, 22.0, 46.0 }),
            ("quantidade de tempos diferente", new[] { 10.0, 22.0 }),
        };
        foreach (var (label, times) in cases)
        {
            var m = Field438.MatchCards(Lines, Cards, null, null, .85, times, out var covered);
            var d = Field438.DiagnoseCards(Lines, Cards, null, null, .85, times);
            Console.WriteLine($"V438-P12 Teste 3 {label}: " + d.Format());
            check(d.Cards[1].Outcome == "ambiguous_repeat" && m.Length == 2 && covered == 2 && Same(m, d),
                "V438-P12 Teste 3 " + label + " mantém o refrão ambiguous_repeat");
        }

        // One-sided: repeated chorus after the last anchor has no next anchor, so it stays ambiguous
        // even with clear times.
        var tailCards = new[]
        {
            "Verso primeiro conta a história agora",
            "Verso segundo muda o caminho agora",
            "Refrão igual cantado junto aqui"
        };
        var tailTimes = new[] { 10.0, 46.0, 60.0 };
        var td = Field438.DiagnoseCards(Lines, tailCards, null, null, .85, tailTimes);
        Print("V438-P12 Teste 3 refrão depois da última âncora", td, -1, -1);
        check(td.Cards[2].Outcome == "ambiguous_repeat",
            "V438-P12 Teste 3 refrão sem âncora seguinte continua ambiguous_repeat");
    }

    static void RealPraSempre(Action<bool, string> check, string root)
    {
        var dir = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p4");
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "BRWscNJ8SSo.json")));
        var receipt = doc.RootElement;
        var cardEls = receipt.GetProperty("cards").EnumerateArray().ToArray();
        var cards = cardEls.Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
        var times = cardEls.Select(c => c.GetProperty("start").GetDouble()).ToArray();
        var recording = receipt.GetProperty("binding").GetProperty("recording").GetString();
        check(cards.Length == 12 && recording == "BRWscNJ8SSo" &&
              receipt.GetProperty("projection_authority").GetBoolean() == false,
            "V438-P12 Teste 4 recibo real tem 12 cartões, VideoId exato e projection_authority=false");
        var prepName = "e62d233305ff55f9672e74b965a1cc66bde29409203fcba3d8290c4e5545515f.prep.json";
        var lines = Field438PreparationCacheShadow.SplitLines(
            JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, prepName))).RootElement.GetProperty("PlainText").GetString());

        var mb = Field438.MatchCards(lines, cards, null, null, .85, out var cb);
        var before = Field438.DiagnoseCards(lines, cards, null, null, .85);
        var ma = Field438.MatchCards(lines, cards, null, null, .85, times, out var ca);
        var after = Field438.DiagnoseCards(lines, cards, null, null, .85, times);
        Print("V438-P12 Teste 4 BRWscNJ8SSo antes (P5, sem tempos)", before, mb.Length, cb);
        Print("V438-P12 Teste 4 BRWscNJ8SSo depois (P12, com tempos reais)", after, ma.Length, ca);
        for (var i = 0; i < cards.Length; i++)
            Console.WriteLine($"  tempo cartão {i}: start={times[i].ToString("0.00", CultureInfo.InvariantCulture)} s");
        foreach (var row in before.Cards.Where(x => x.Outcome == "ambiguous_repeat"))
            ExplainReal(lines, cards, times, before, row.Card);

        // V438-P13: sem tempos o passe 2C agora resolve os cartões 9 e 11 (antes P5/P12: matched=4 covered=17 ambiguous=4).
        check(before.Matched == 6 && cb == 25 && before.AmbiguousRepeat == 2,
            "V438-P12 Teste 4 antes (sem tempos, agora com P13) dá matched=6 covered=25 ambiguous=2");
        check(Same(mb, before) && Same(ma, after), "V438-P12 Teste 4 diagnóstico espelha MatchCards antes e depois");
        check(after.Matched >= before.Matched && ca >= cb,
            "V438-P12 Teste 4 passe temporal não perde associações da P5");
        var matched = after.Cards.Where(x => x.Outcome == "matched").ToArray();
        var mono = true;
        for (var i = 1; i < matched.Length; i++)
            if (matched[i].FirstLine < matched[i - 1].FirstLine + matched[i - 1].LineCount) mono = false;
        Console.WriteLine("V438-P12 Teste 4 ordem depois: " + string.Join(",", matched.Select(x => $"{x.Card}:{x.FirstLine}+{x.LineCount}")) + " monotônica=" + mono);
        check(mono, "V438-P12 Teste 4 linhas associadas seguem ordem monotônica sem sobreposição");
        foreach (var row in before.Cards.Where(x => x.Outcome == "matched"))
            check(after.Cards[row.Card].Outcome == "matched" && after.Cards[row.Card].FirstLine == row.FirstLine,
                $"V438-P12 Teste 4 cartão {row.Card} já associado na P5 continua na mesma linha");
        check(after.Cards[7].Outcome == "matched" && after.Cards[7].FirstLine == 13 && after.Cards[7].LineCount == 4,
            "V438-P12 Teste 4 cartão 7 (refrão em t=104,81 s) é resolvido na linha 13 pelo tempo");
        // V438-P13: com tempos os cartões 9 e 11 passam a ser resolvidos pela ordem monotônica; o cartão 10 continua ambíguo
        // (antes P12: matched=5 covered=21 ambiguous=3).
        check(after.Cards[9].Outcome == "matched" && after.Cards[9].FirstLine == 25 && after.Cards[11].Outcome == "matched" && after.Cards[11].FirstLine == 53 &&
              after.Cards[10].Outcome == "ambiguous_repeat" && after.AmbiguousRepeat == 1 && after.Matched == 7 && ca == 29,
            "V438-P12 Teste 4 com P13: cartões 9 e 11 resolvidos (linhas 25 e 53), cartão 10 continua ambiguous_repeat; depois matched=7 covered=29 ambiguous=1");

        // Same comparison through the read-only cache bridge (exact VideoId).
        var cache = Path.Combine(Path.GetTempPath(), "lyravoxen-v438-p12-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(cache);
        try
        {
            File.Copy(Path.Combine(dir, prepName), Path.Combine(cache, prepName));
            var sb = Field438PreparationCacheShadow.Diagnose(cache, recording, cards, null, null);
            var sa = Field438PreparationCacheShadow.Diagnose(cache, recording, cards, null, null, .85, times);
            Console.WriteLine("V438-P12 Teste 4 ponte sombra antes: " + sb.Format());
            Console.WriteLine("V438-P12 Teste 4 ponte sombra depois: " + sa.Format());
            // V438-P13: sem tempos o passe 2C agora resolve mais cartões (antes P5/P12: matched=4 covered=17).
            check(sb.Diagnosis != null && sb.Diagnosis.Matched == 6 && sb.Covered == 25,
                "V438-P12 Teste 4 ponte sombra sem tempos (agora com P13) dá matched=6 covered=25");
            check(sa.Found && sa.VideoId == recording && sa.Diagnosis != null && sa.Diagnosis.Matched == after.Matched && sa.Covered == ca,
                "V438-P12 Teste 4 ponte sombra com tempos dá o mesmo resultado do Field438 com tempos");
            var other = Field438PreparationCacheShadow.Diagnose(cache, "k6x4xk2XtsY", cards, null, null, .85, times);
            check(!other.Found, "V438-P12 Teste 4 VideoId diferente continua rejeitado mesmo com tempos");
        }
        finally
        {
            try { Directory.Delete(cache, true); } catch { }
        }
    }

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
            var els = doc.RootElement.GetProperty("cards").EnumerateArray().ToArray();
            var cards = els.Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
            var times = els.Select(c => c.GetProperty("start").GetDouble()).ToArray();
            var lines = File.ReadAllText(Path.Combine(dir, id + ".lyrics.txt"))
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            check(cards.Length == expectedCards, "V438-P12 Teste 5 " + id + " mantém a quantidade de cartões");
            var m0 = Field438.MatchCards(lines, cards, title, artist, .85, out var c0);
            var m1 = Field438.MatchCards(lines, cards, title, artist, .85, times, out var c1);
            var d1 = Field438.DiagnoseCards(lines, cards, title, artist, .85, times);
            Print($"V438-P12 Teste 5 {id} com tempos", d1, m1.Length, c1);
            check(m0.Length == m1.Length && c0 == c1 && Same(m1, d1),
                "V438-P12 Teste 5 " + id + " com tempos mantém o mesmo resultado da P5");
            if (id == "7tC_Au7901I")
                check(m1.Length == 2 && c1 == 5, "V438-P12 Teste 5 7tC_Au7901I mantém 2 associações e 5 linhas");
            if (id == "k6x4xk2XtsY")
                check(m1.Length == 0 && Math.Abs(d1.MaxScore - 0.832) < 0.001,
                    "V438-P12 Teste 5 k6x4xk2XtsY continua com 0 associações e max_score 0,832");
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
        var um = Field438.MatchCards(unrelatedLines, unrelatedCards, null, null, .85, new[] { 10.0, 22.0, 46.0 }, out var uc);
        check(um.Length == 0 && uc == 0, "V438-P12 Teste 5 letra de outra música com tempos continua com 0 associações");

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
        var sm = Field438.MatchCards(scrambledLines, scrambledCards, null, null, .85, new[] { 10.0, 22.0, 46.0 }, out var sc);
        check(sm.Length == 0 && sc == 0, "V438-P12 Teste 5 cartões embaralhados com tempos continuam com 0 associações");

        var repeatedOther = new[]
        {
            "Montanha alta coberta de neve",
            "O trem distante apita no vale",
            "Janela fechada contra o frio",
            "O trem distante apita no vale",
            "Estrada longa segue até o porto"
        };
        var rm = Field438.MatchCards(repeatedOther, Cards, null, null, .85, new[] { 10.0, 22.0, 46.0 }, out var rc);
        check(rm.Length == 0 && rc == 0, "V438-P12 Teste 5 letra alheia com frase repetida e tempos continua com 0 associações");
    }

    static void Explain(string[] lines, string[] cards, double[] times, int card)
    {
        var d = Field438.DiagnoseCards(lines, cards, null, null, .85);
        ExplainReal(lines, cards, times, d, card);
    }

    static void ExplainReal(string[] lines, string[] cards, double[] times, Field438.CardDiagnosisSummary before, int card)
    {
        var inv = CultureInfo.InvariantCulture;
        var matched = before.Cards.Where(x => x.Outcome == "matched").ToArray();
        var prev = matched.Where(x => x.Card < card).LastOrDefault();
        var next = matched.Where(x => x.Card > card).FirstOrDefault();
        if (prev == null || next == null)
        {
            Console.WriteLine($"  explicação cartão {card}: t={times[card].ToString("0.00", inv)} s sem âncora " +
                (prev == null ? "anterior" : "seguinte") + " -> passe 2B não se aplica, continua " + before.Cards[card].Outcome);
            return;
        }
        int prevEnd = prev.FirstLine + prev.LineCount, nextStart = next.FirstLine;
        double prevCenter = prev.FirstLine + prev.LineCount * 0.5, nextCenter = next.FirstLine + next.LineCount * 0.5;
        double pt = times[prev.Card], ct = times[card], nt = times[next.Card];
        double tf = (ct - pt) / (nt - pt);
        var occ = Occurrences(lines, cards[card], .85)
            .Where(o => o.start >= prevEnd && o.start + o.count <= nextStart)
            .GroupBy(o => o.start).Select(g => g.OrderByDescending(o => o.count).First())
            .Select(o =>
            {
                double lf = (o.start + o.count * 0.5 - prevCenter) / (nextCenter - prevCenter);
                return (o.start, o.count, lf, err: Math.Abs(tf - lf));
            }).OrderBy(x => x.err).ToArray();
        var margin = occ.Length >= 2 ? occ[1].err - occ[0].err : double.NaN;
        Console.WriteLine($"  explicação cartão {card}: t={ct.ToString("0.00", inv)} s âncoras cartão {prev.Card} (t={pt.ToString("0.00", inv)} s, linhas {prev.FirstLine}+{prev.LineCount}) e cartão {next.Card} (t={nt.ToString("0.00", inv)} s, linhas {next.FirstLine}+{next.LineCount}) " +
            $"janela_s={(nt - pt).ToString("0.00", inv)} timeFrac={tf.ToString("0.000", inv)} janela_linhas=[{prevEnd},{nextStart})");
        foreach (var o in occ)
            Console.WriteLine($"    ocorrência linha {o.start}+{o.count}: lineFrac={o.lf.ToString("0.000", inv)} erro={o.err.ToString("0.000", inv)}");
        Console.WriteLine($"    melhor_erro={(occ.Length > 0 ? occ[0].err.ToString("0.000", inv) : "-")} margem={margin.ToString("0.000", inv)} resultado_depois={Field438.DiagnoseCards(lines, cards, null, null, .85, times).Cards[card].Outcome}");
    }

    static List<(int start, int count, double score)> Occurrences(string[] lines, string card, double minimum)
    {
        static string N(string s)
        {
            var dec = s.Normalize(System.Text.NormalizationForm.FormD);
            var plain = new string(dec.Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray());
            return System.Text.RegularExpressions.Regex.Replace(plain.ToUpperInvariant(), @"[^\p{L}\p{N}]+", " ").Trim();
        }
        static string[] W(string s) => N(s).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        static int Dist(string a, string b)
        {
            var prev = Enumerable.Range(0, b.Length + 1).ToArray();
            var next = new int[b.Length + 1];
            for (var i = 1; i <= a.Length; i++)
            {
                next[0] = i;
                for (var j = 1; j <= b.Length; j++)
                    next[j] = Math.Min(Math.Min(next[j - 1] + 1, prev[j] + 1), prev[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
                (prev, next) = (next, prev);
            }
            return prev[b.Length];
        }
        static double Cost(string a, string b)
        {
            if (a == b) return 0;
            var max = Math.Max(a.Length, b.Length);
            var min = Math.Min(a.Length, b.Length);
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
            var next = new double[b.Length + 1];
            for (var i = 1; i <= a.Length; i++)
            {
                next[0] = i;
                for (var j = 1; j <= b.Length; j++)
                    next[j] = Math.Min(Math.Min(next[j - 1] + 1, prev[j] + 1), prev[j - 1] + Cost(a[i - 1], b[j - 1]));
                (prev, next) = (next, prev);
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
