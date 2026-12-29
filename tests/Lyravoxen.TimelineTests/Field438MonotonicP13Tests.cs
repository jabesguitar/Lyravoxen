using System.Globalization;
using System.Text.Json;
using Lyravoxen;

// V438-P13: monotonic arc consistency (pass 2C) across consecutive ambiguous_repeat cards in Field438.
// Pass 2C runs after pass 2 and pass 2B, only when at least one confirmed anchor exists, and resolves a
// repeated card only when its surviving domain has exactly one distinct start. Synthetic lyrics are generic.
// Real receipts and cache text are verbatim read-only copies.
static class Field438MonotonicP13Tests
{
    // Test 1: Verse 1 (line 0) -> Chorus {5,15} -> Bridge {9,12} -> Chorus {5,15}
    static readonly string[] Lines1 =
    {
        "Verso primeiro conta a história agora",  // 0
        "Caminho longo segue pela estrada",       // 1
        "Janela aberta mostra o jardim",          // 2
        "Montanha distante cobre o horizonte",    // 3
        "Noite clara cobre toda a cidade",        // 4
        "Refrão igual cantado junto aqui",        // 5
        "Luz da manhã entra pela porta",          // 6
        "Rio tranquilo passa pela ponte",         // 7
        "Estrela brilha sobre o campo aberto",    // 8
        "Ponte nova atravessa o vale fundo",      // 9
        "Vento suave move as folhas verdes",      // 10
        "Sino antigo toca devagar",               // 11
        "Ponte nova atravessa o vale fundo",      // 12
        "Campo aberto recebe a chuva mansa",      // 13
        "Estrada longa segue até o porto",        // 14
        "Refrão igual cantado junto aqui",        // 15
        "Jardim florido espera a primavera"       // 16
    };
    static readonly string[] Cards1 =
    {
        "Verso primeiro conta a história agora",
        "Refrão igual cantado junto aqui",
        "Ponte nova atravessa o vale fundo",
        "Refrão igual cantado junto aqui"
    };

    // Test 2: Verse 1 -> Chorus {5,10,20} -> Bridge {15} -> Chorus {5,10,20}
    static readonly string[] Lines2 =
    {
        "Verso primeiro conta a história agora",  // 0
        "Caminho longo segue pela estrada",       // 1
        "Janela aberta mostra o jardim",          // 2
        "Montanha distante cobre o horizonte",    // 3
        "Noite clara cobre toda a cidade",        // 4
        "Refrão igual cantado junto aqui",        // 5
        "Luz da manhã entra pela porta",          // 6
        "Rio tranquilo passa pela ponte",         // 7
        "Estrela brilha sobre o campo aberto",    // 8
        "Vento suave move as folhas verdes",      // 9
        "Refrão igual cantado junto aqui",        // 10
        "Sino antigo toca devagar",               // 11
        "Campo aberto recebe a chuva mansa",      // 12
        "Estrada longa segue até o porto",        // 13
        "Jardim florido espera a primavera",      // 14
        "Ponte nova atravessa o vale fundo",      // 15
        "Pedra antiga marca o velho caminho",     // 16
        "Fonte pequena brota entre as pedras",    // 17
        "Nuvem branca passa sobre o lago",        // 18
        "Chuva fina molha toda a terra",          // 19
        "Refrão igual cantado junto aqui",        // 20
        "Barco distante volta para casa"          // 21
    };
    static readonly string[] Cards2 =
    {
        "Verso primeiro conta a história agora",
        "Refrão igual cantado junto aqui",
        "Ponte nova atravessa o vale fundo",
        "Refrão igual cantado junto aqui"
    };

    // Test 3: Verse 1 -> Bridge {15, 30} -> earlier-only Chorus {3, 5}
    static readonly string[] Lines3 =
    {
        "Verso primeiro conta a história agora",  // 0
        "Caminho longo segue pela estrada",       // 1
        "Janela aberta mostra o jardim",          // 2
        "Refrão igual cantado junto aqui",        // 3
        "Montanha distante cobre o horizonte",    // 4
        "Refrão igual cantado junto aqui",        // 5
        "Noite clara cobre toda a cidade",        // 6
        "Luz da manhã entra pela porta",          // 7
        "Rio tranquilo passa pela ponte",         // 8
        "Estrela brilha sobre o campo aberto",    // 9
        "Vento suave move as folhas verdes",      // 10
        "Sino antigo toca devagar",               // 11
        "Campo aberto recebe a chuva mansa",      // 12
        "Estrada longa segue até o porto",        // 13
        "Jardim florido espera a primavera",      // 14
        "Ponte nova atravessa o vale fundo",      // 15
        "Pedra antiga marca o velho caminho",     // 16
        "Fonte pequena brota entre as pedras",    // 17
        "Nuvem branca passa sobre o lago",        // 18
        "Chuva fina molha toda a terra",          // 19
        "Barco distante volta para casa",         // 20
        "Farol antigo pisca sobre o mar",         // 21
        "Areia branca brilha sob o sol",          // 22
        "Onda mansa chega devagar na praia",      // 23
        "Gaivota branca cruza o céu azul",        // 24
        "Porto calmo guarda os barcos velhos",    // 25
        "Rede estendida seca no varal",           // 26
        "Concha pequena dorme sob a areia",       // 27
        "Maré alta cobre toda a pedra",           // 28
        "Vela branca some no horizonte",          // 29
        "Ponte nova atravessa o vale fundo",      // 30
        "Trilha estreita sobe pela serra"         // 31
    };
    static readonly string[] Cards3 =
    {
        "Verso primeiro conta a história agora",
        "Ponte nova atravessa o vale fundo",
        "Refrão igual cantado junto aqui"
    };

    // Test 4: Chorus -> Bridge -> Chorus with no unique anchor anywhere.
    static readonly string[] Lines4 =
    {
        "Caminho longo segue pela estrada",       // 0
        "Refrão igual cantado junto aqui",        // 1
        "Janela aberta mostra o jardim",          // 2
        "Ponte nova atravessa o vale fundo",      // 3
        "Montanha distante cobre o horizonte",    // 4
        "Refrão igual cantado junto aqui",        // 5
        "Noite clara cobre toda a cidade",        // 6
        "Ponte nova atravessa o vale fundo",      // 7
        "Luz da manhã entra pela porta",          // 8
        "Refrão igual cantado junto aqui",        // 9
        "Rio tranquilo passa pela ponte"          // 10
    };
    static readonly string[] Cards4 =
    {
        "Refrão igual cantado junto aqui",
        "Ponte nova atravessa o vale fundo",
        "Refrão igual cantado junto aqui"
    };

    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P13 localiza a cópia de trabalho");
        if (root == null) return;

        var field = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "Field438.cs"));
        var helper = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "Field438PreparationCacheShadow.cs"));
        var vocal = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.Vocal390.cs"));
        var ids = new[] { "BRWscNJ8SSo", "k6x4xk2XtsY", "7tC_Au7901I", "M0phH2a8iFw", "bykZGja5ugk", "LQTGoAQFgwI", "Fernandinho", "Pra Sempre" };
        check(ids.All(x => !field.Contains(x)) && ids.All(x => !helper.Contains(x)),
            "V438-P13 Teste 6 Field438 e ponte sombra não contêm música, artista ou VideoId fixo");
        check(field.Contains("DisambiguateByMonotonicOrder(matches,rows,repeats,seen,expected.Length,ref covered)") &&
              field.IndexOf("DisambiguateByMonotonicOrder(matches,rows,repeats,seen,expected.Length,ref covered)", StringComparison.Ordinal) >
              field.IndexOf("DisambiguateByTime(matches,rows,repeats,seen,cardTimes,ref covered);", StringComparison.Ordinal),
            "V438-P13 passe 2C fica na avaliação compartilhada, depois dos passes 2 e 2B");
        check(field.Contains("TemporalMaxBestError=0.14") && field.Contains("TemporalMinMargin=0.12") &&
              vocal.Contains("Field438.DiagnoseCards(plain,cards.Select(c=>c.text).ToArray(),v.TrackName,v.Artist,.85,shadowTimes412);"),
            "V438-P13 mantém limites temporais 0,14/0,12 e minimumConfidence 0.85");
        check(vocal.Contains("voz=false {shadow412.Format()} projection_authority=false{shadowCandidate412}{shadowCache412}"),
            "V438-P13 log V412 continua voz=false e projection_authority=false");

        ChorusBridgeChorus(check);
        StillAmbiguous(check);
        ScrambledOrder(check);
        NoAnchor(check);
        RealPraSempre(check, root);
        Regressions(check, root);
    }

    static void ChorusBridgeChorus(Action<bool, string> check)
    {
        ShowOccurrences("V438-P13 Teste 1", Lines1, Cards1);
        var m = Field438.MatchCards(Lines1, Cards1, null, null, .85, out var covered);
        var d = Field438.DiagnoseCards(Lines1, Cards1, null, null, .85);
        Print("V438-P13 Teste 1 Refrão -> Ponte -> Refrão (sem tempos)", d, m.Length, covered);
        check(d.Cards[0].Outcome == "matched" && d.Cards[0].FirstLine == 0,
            "V438-P13 Teste 1 verso 1 é a âncora confirmada na linha 0");
        check(d.Cards[1].Outcome == "matched" && d.Cards[1].FirstLine == 5,
            "V438-P13 Teste 1 primeiro refrão resolvido na linha 5 pela ordem monotônica");
        check(d.Cards[3].Outcome == "matched" && d.Cards[3].FirstLine == 15,
            "V438-P13 Teste 1 segundo refrão resolvido na linha 15 pela ordem monotônica");
        check(d.Cards[2].Outcome == "ambiguous_repeat",
            "V438-P13 Teste 1 ponte continua ambiguous_repeat sem tempos (linhas 9 e 12 cabem entre 5 e 15)");
        check(m.Select(x => x.FirstLine).SequenceEqual(new[] { 0, 5, 15 }) && Same(m, d),
            "V438-P13 Teste 1 associações nas linhas 0,5,15 em ordem e diagnóstico espelha MatchCards");

        // With timestamps that put the bridge clearly near line 9, the follow-up pass 2B may resolve it.
        var times = new[] { 10.0, 40.0, 62.0, 95.0 };
        var mt = Field438.MatchCards(Lines1, Cards1, null, null, .85, times, out var ct);
        var dt = Field438.DiagnoseCards(Lines1, Cards1, null, null, .85, times);
        Print("V438-P13 Teste 1 com tempos 10/40/62/95 s", dt, mt.Length, ct);
        check(dt.Cards[1].FirstLine == 5 && dt.Cards[3].FirstLine == 15 && dt.Cards[1].Outcome == "matched" && dt.Cards[3].Outcome == "matched" && Same(mt, dt),
            "V438-P13 Teste 1 com tempos mantém os refrões nas linhas 5 e 15");
    }

    static void StillAmbiguous(Action<bool, string> check)
    {
        ShowOccurrences("V438-P13 Teste 2", Lines2, Cards2);
        var m = Field438.MatchCards(Lines2, Cards2, null, null, .85, out var covered);
        var d = Field438.DiagnoseCards(Lines2, Cards2, null, null, .85);
        Print("V438-P13 Teste 2 refrão com três ocorrências", d, m.Length, covered);
        check(d.Cards[1].Outcome == "ambiguous_repeat",
            "V438-P13 Teste 2 primeiro refrão ainda tem {5, 10} antes da ponte e continua ambiguous_repeat (sem chute)");
        check(d.Cards[3].Outcome == "matched" && d.Cards[3].FirstLine == 20,
            "V438-P13 Teste 2 segundo refrão só tem {20} depois da ponte e é resolvido na linha 20");
        check(Same(m, d) && m.All(x => x.FirstCard != 1),
            "V438-P13 Teste 2 diagnóstico espelha MatchCards e o primeiro refrão não é associado");
    }

    static void ScrambledOrder(Action<bool, string> check)
    {
        ShowOccurrences("V438-P13 Teste 3", Lines3, Cards3);
        var m = Field438.MatchCards(Lines3, Cards3, null, null, .85, out var covered);
        var d = Field438.DiagnoseCards(Lines3, Cards3, null, null, .85);
        Print("V438-P13 Teste 3 ordem impossível (ponte antes de refrão anterior)", d, m.Length, covered);
        check(d.Cards[0].Outcome == "matched" && d.Cards[0].FirstLine == 0,
            "V438-P13 Teste 3 verso 1 continua âncora na linha 0");
        check(d.Cards[1].Outcome != "matched" && d.Cards[2].Outcome != "matched" && m.Length == 1 && covered == 1,
            "V438-P13 Teste 3 domínio vazio aborta o trecho: nenhum cartão ambíguo é resolvido");
        check(Same(m, d), "V438-P13 Teste 3 diagnóstico espelha MatchCards");
    }

    static void NoAnchor(Action<bool, string> check)
    {
        ShowOccurrences("V438-P13 Teste 4", Lines4, Cards4);
        var m = Field438.MatchCards(Lines4, Cards4, null, null, .85, out var covered);
        var d = Field438.DiagnoseCards(Lines4, Cards4, null, null, .85);
        Print("V438-P13 Teste 4 Refrão -> Ponte -> Refrão sem nenhuma âncora", d, m.Length, covered);
        check(d.Matched == 0 && m.Length == 0 && covered == 0 && d.AmbiguousRepeat == 3,
            "V438-P13 Teste 4 sem âncora confirmada o passe 2C não resolve nada");
        var mt = Field438.MatchCards(Lines4, Cards4, null, null, .85, new[] { 10.0, 40.0, 80.0 }, out var ct);
        check(mt.Length == 0 && ct == 0, "V438-P13 Teste 4 sem âncora continua com 0 associações mesmo com tempos");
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
        var projection = receipt.GetProperty("projection_authority").GetBoolean();
        check(cards.Length == 12 && recording == "BRWscNJ8SSo" && projection == false,
            "V438-P13 Teste 5 recibo real tem 12 cartões, VideoId exato e projection_authority=false");
        var prepName = "e62d233305ff55f9672e74b965a1cc66bde29409203fcba3d8290c4e5545515f.prep.json";
        var lines = Field438PreparationCacheShadow.SplitLines(
            JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, prepName))).RootElement.GetProperty("PlainText").GetString());

        var m0 = Field438.MatchCards(lines, cards, null, null, .85, out var c0);
        var d0 = Field438.DiagnoseCards(lines, cards, null, null, .85);
        var m1 = Field438.MatchCards(lines, cards, null, null, .85, times, out var c1);
        var d1 = Field438.DiagnoseCards(lines, cards, null, null, .85, times);
        Print("V438-P13 Teste 5 BRWscNJ8SSo sem tempos (P13)", d0, m0.Length, c0);
        Print("V438-P13 Teste 5 BRWscNJ8SSo com tempos reais (P13)", d1, m1.Length, c1);
        Console.WriteLine($"V438-P13 Teste 5 antes (P12 com tempos): matched=5 covered=21 ambiguous=3 | depois (P13 com tempos): matched={d1.Matched} covered={c1} ambiguous={d1.AmbiguousRepeat} | P13 sem tempos: matched={d0.Matched} covered={c0} ambiguous={d0.AmbiguousRepeat}");
        for (var i = 0; i < cards.Length; i++)
            Console.WriteLine($"  tempo cartão {i}: start={times[i].ToString("0.00", CultureInfo.InvariantCulture)} s");
        foreach (var d in new[] { ("sem tempos", d0), ("com tempos", d1) })
        {
            var matched = d.Item2.Cards.Where(x => x.Outcome == "matched").ToArray();
            var mono = true;
            for (var i = 1; i < matched.Length; i++)
                if (matched[i].FirstLine < matched[i - 1].FirstLine + matched[i - 1].LineCount) mono = false;
            Console.WriteLine($"V438-P13 Teste 5 ordem {d.Item1}: " + string.Join(",", matched.Select(x => $"c{x.Card}:{x.FirstLine}+{x.LineCount}")) + " monotônica=" + mono);
            check(mono, $"V438-P13 Teste 5 linhas associadas seguem ordem monotônica sem sobreposição ({d.Item1})");
            foreach (var c in new[] { 7, 8, 9, 10, 11 })
            {
                var row = d.Item2.Cards[c];
                var prev = matched.Where(x => x.Card < c).LastOrDefault();
                var next = matched.Where(x => x.Card > c).FirstOrDefault();
                var prevEnd = prev == null ? "-" : (prev.FirstLine + prev.LineCount).ToString(CultureInfo.InvariantCulture);
                var nextStart = next == null ? "-" : next.FirstLine.ToString(CultureInfo.InvariantCulture);
                var occ = Occurrences(lines, cards[c], .85);
                var inWindow = occ.Where(o => (prev == null || o.start >= prev.FirstLine + prev.LineCount) && (next == null || o.start + o.count <= next.FirstLine))
                    .Select(o => o.start).Distinct().OrderBy(x => x).ToArray();
                Console.WriteLine($"  P13 {d.Item1} cartão {c}: {row.Outcome} linha={row.FirstLine} n={row.LineCount} score={row.MaxScore:0.000} janela=[{prevEnd},{nextStart}) ocorrências={string.Join("/", occ.Select(o => o.start).Distinct().OrderBy(x => x))} na_janela={string.Join("/", inWindow)}");
            }
        }
        check(Same(m0, d0) && Same(m1, d1), "V438-P13 Teste 5 diagnóstico espelha MatchCards sem e com tempos");
        check(d1.Matched >= 5 && c1 >= 21, "V438-P13 Teste 5 com tempos não perde as associações da P12 (matched>=5 covered>=21)");
        check(d1.Cards[7].Outcome == "matched" && d1.Cards[7].FirstLine == 13,
            "V438-P13 Teste 5 cartão 7 continua resolvido na linha 13");

        var cache = Path.Combine(Path.GetTempPath(), "lyravoxen-v438-p13-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(cache);
        try
        {
            File.Copy(Path.Combine(dir, prepName), Path.Combine(cache, prepName));
            var sa = Field438PreparationCacheShadow.Diagnose(cache, recording, cards, null, null, .85, times);
            Console.WriteLine("V438-P13 Teste 5 ponte sombra com tempos: " + sa.Format());
            check(sa.Found && sa.VideoId == recording && sa.Diagnosis != null && sa.Diagnosis.Matched == d1.Matched && sa.Covered == c1,
                "V438-P13 Teste 5 ponte sombra (VideoId exato) dá o mesmo resultado do Field438");
            var other = Field438PreparationCacheShadow.Diagnose(cache, "k6x4xk2XtsY", cards, null, null, .85, times);
            check(!other.Found, "V438-P13 Teste 5 VideoId diferente continua rejeitado");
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
            check(cards.Length == expectedCards, "V438-P13 Teste 6 " + id + " mantém a quantidade de cartões");
            var m0 = Field438.MatchCards(lines, cards, title, artist, .85, out var c0);
            var d0 = Field438.DiagnoseCards(lines, cards, title, artist, .85);
            var m1 = Field438.MatchCards(lines, cards, title, artist, .85, times, out var c1);
            var d1 = Field438.DiagnoseCards(lines, cards, title, artist, .85, times);
            Print($"V438-P13 Teste 6 {id} sem tempos", d0, m0.Length, c0);
            Print($"V438-P13 Teste 6 {id} com tempos", d1, m1.Length, c1);
            check(Same(m0, d0) && Same(m1, d1), "V438-P13 Teste 6 " + id + " diagnóstico espelha MatchCards");
            if (id == "7tC_Au7901I")
                check(m0.Length == 2 && c0 == 5 && m1.Length == 2 && c1 == 5, "V438-P13 Teste 6 7tC_Au7901I mantém 2 associações e 5 linhas");
            if (id == "k6x4xk2XtsY")
                check(m0.Length == 0 && m1.Length == 0 && Math.Abs(d1.MaxScore - 0.832) < 0.001,
                    "V438-P13 Teste 6 k6x4xk2XtsY continua com 0 associações e max_score 0,832");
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
        var umt = Field438.MatchCards(unrelatedLines, unrelatedCards, null, null, .85, new[] { 10.0, 22.0, 46.0 }, out var uct);
        check(um.Length == 0 && uc == 0 && umt.Length == 0 && uct == 0, "V438-P13 Teste 6 letra de outra música continua com 0 associações");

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
        check(sm.Length == 0 && sc == 0, "V438-P13 Teste 6 cartões embaralhados continuam com 0 associações");

        var repeatedOther = new[]
        {
            "Montanha alta coberta de neve",
            "O trem distante apita no vale",
            "Janela fechada contra o frio",
            "O trem distante apita no vale",
            "Estrada longa segue até o porto"
        };
        var rm = Field438.MatchCards(repeatedOther, Cards1, null, null, .85, out var rc);
        check(rm.Length == 0 && rc == 0, "V438-P13 Teste 6 letra alheia com frase repetida continua com 0 associações");
    }

    static void ShowOccurrences(string label, string[] lines, string[] cards)
    {
        for (var i = 0; i < cards.Length; i++)
        {
            var occ = Occurrences(lines, cards[i], .85);
            Console.WriteLine($"  {label} ocorrências cartão {i}: " + string.Join("/", occ.Select(o => $"{o.start}+{o.count}")));
        }
    }

    static string N(string? value)
    {
        var decomposed = (value ?? "").Normalize(System.Text.NormalizationForm.FormD);
        var plain = new string(decomposed.Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray());
        return System.Text.RegularExpressions.Regex.Replace(plain.ToUpperInvariant(), @"[^\p{L}\p{N}]+", " ").Trim();
    }

    static List<(int start, int count, double score)> Occurrences(string[] lines, string card, double minimum)
    {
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
            var d = Dist(a, b);
            if (d == 1 && max >= 5) return 0.20;
            if (d == 2 && max >= 7 && (double)d / max <= 0.30) return 0.40;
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
