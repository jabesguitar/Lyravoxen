using System.Text.Json;
using Lyravoxen;

// V438-P2: generic OCR tolerance, splash metadata, and shadow-only conflict telemetry.
// No song, artist or VideoId is special-cased inside Field438.
static class Field438ShadowP2Tests
{
    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P2 localiza a cópia de trabalho");
        if (root == null) return;

        var field = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "Field438.cs"));
        var vocal = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.Vocal390.cs"));
        var live = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.LiveVisual.cs"));
        check(!field.Contains("k6x4xk2XtsY") && !field.Contains("7tC_Au7901I"),
            "V438-P2 Field438 não contém VideoId de fixture");
        check(vocal.Contains("minimumConfidence,out var covered,out var total)") || vocal.Contains("v.TrackName,v.Artist,.85,out var covered,out var total)"),
            "V438-P2 mantém o limiar 0.85 do rascunho visual");
        check(vocal.Contains("voz=false {shadow412.Format()} projection_authority=false{shadowCandidate412}"),
            "V438-P2 log V412 continua voz=false e projection_authority=false");
        check(vocal.Contains("sombra_candidato=conflito_nao_resolvido"),
            "V438-P2 conflito de texto não resolvido é só registrado em sombra");
        check(vocal.Contains("var draft=ScreenDraft412(plain,cards,duration,v.TrackName,v.Artist,.85,out var covered,out var total);"),
            "V438-P2 rascunho visual continua usando somente o texto canônico");
        check(live.Contains("!_lyricsEditorHasUnsavedChanges"),
            "V438-P2 mantém editor_unsaved porque a captura ao vivo também altera ofertas de revisão");

        ClippedLetter(check);
        OneWordTypo(check);
        TrailingWatermark(check);
        SplashMetadata(check);
        RepeatedChorus(check);
        UnrelatedLyrics(check);
        ScrambledCards(check);
        CheckReceipt(check, root, "k6x4xk2XtsY", 8, "Jeová Jireh", "Aline Barros");
        CheckReceipt(check, root, "7tC_Au7901I", 5, "Bondade de Deus", "Isaias Saad");
    }

    static void ClippedLetter(Action<bool, string> check)
    {
        var lines = new[]
        {
            "Caminho aberto pela manhã clara",
            "Guardado por quem venceu a noite",
            "Seguimos juntos até o amanhecer",
            "Cantamos alto a esperança viva"
        };
        var cards = new[]
        {
            "uardado por quem venceu a noite",
            "Seguimos juntos até o amanhecer"
        };
        var matches = Field438.MatchCards(lines, cards, null, null, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, null, null, .85);
        Console.WriteLine("V438-P2 letra inicial cortada: " + diag.Format() + " matches=" + matches.Length + " covered=" + covered);
        foreach (var row in diag.Cards)
            Console.WriteLine($"  cartão {row.Card}: {row.Outcome} score={row.MaxScore:0.000} linha={row.FirstLine}");
        check(diag.Cards[0].Outcome == "matched" && matches.Length >= 1 && matches[0].FirstLine == 1,
            "V438-P2 palavra com primeira letra cortada ainda associa a linha correta");
        check(Same(matches, diag), "V438-P2 diagnóstico da letra cortada espelha MatchCards");
    }

    static void OneWordTypo(Action<bool, string> check)
    {
        var lines = new[]
        {
            "A cidade dorme sob a chuva fina",
            "O vento forte atravessa a janela",
            "Guardado pela promessa antiga",
            "Voltamos para casa em silêncio"
        };
        var cards = new[]
        {
            "O vento forte atravessa a janels",
            "Guardado pela promessa antiga"
        };
        var matches = Field438.MatchCards(lines, cards, null, null, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, null, null, .85);
        Console.WriteLine("V438-P2 erro de uma palavra: " + diag.Format() + " matches=" + matches.Length + " covered=" + covered);
        check(diag.Cards[0].Outcome == "matched" && diag.Cards[1].Outcome == "matched" && matches.Length == 2,
            "V438-P2 um erro de OCR em uma palavra longa ainda associa o cartão");
        check(Same(matches, diag), "V438-P2 diagnóstico do erro de uma palavra espelha MatchCards");
    }

    static void TrailingWatermark(Action<bool, string> check)
    {
        var lines = new[]
        {
            "Primeira linha bem marcada aqui",
            "Segunda linha segue o mesmo rumo",
            "Terceira linha fecha este trecho",
            "Quarta linha termina a estrofe"
        };
        var cards = new[]
        {
            "Segunda linha segue o mesmo rumo\nEl",
            "Terceira linha fecha este trecho\nEI"
        };
        var matches = Field438.MatchCards(lines, cards, null, null, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, null, null, .85);
        Console.WriteLine("V438-P2 marca de borda final: " + diag.Format() + " matches=" + matches.Length + " covered=" + covered);
        check(matches.Length == 2 && diag.Matched == 2,
            "V438-P2 linha final isolada de duas letras não impede a associação");
        check(Same(matches, diag), "V438-P2 diagnóstico da marca de borda espelha MatchCards");
    }

    static void SplashMetadata(Action<bool, string> check)
    {
        var lines = new[]
        {
            "Abre a porta e deixa entrar",
            "A luz da manhã sobre o caminho",
            "Seguimos firmes sem olhar atrás",
            "O canto novo começa agora"
        };
        var cards = new[]
        {
            "(PLAYBACK OFICIAL COM LETRA)",
            "A luz da manhã sobre o caminho",
            "Seguimos firmes sem olhar atrás"
        };
        var matches = Field438.MatchCards(lines, cards, "Outra faixa", "Outro nome", .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, "Outra faixa", "Outro nome", .85);
        Console.WriteLine("V438-P2 cartão de abertura: " + diag.Format() + " matches=" + matches.Length);
        check(diag.Cards[0].Outcome == "metadata",
            "V438-P2 cartão genérico de playback legendado é classificado como metadata");
        check(diag.Cards[1].Outcome == "matched" && diag.Cards[2].Outcome == "matched",
            "V438-P2 cartões de letra depois da abertura continuam associados");
        check(Same(matches, diag), "V438-P2 diagnóstico da abertura espelha MatchCards");
    }

    static void RepeatedChorus(Action<bool, string> check)
    {
        var lines = new[]
        {
            "Verso inicial bem diferente agora",
            "Refrão igual cantado junto aqui",
            "Ponte curta entre as duas partes",
            "Refrão igual cantado junto aqui",
            "Final diferente desta canção"
        };
        var cards = new[]
        {
            "Verso inicial bem diferente agora",
            "Refrão igual cantado junto aqui",
            "Final diferente desta canção"
        };
        var matches = Field438.MatchCards(lines, cards, null, null, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, null, null, .85);
        Console.WriteLine("V438-P2 refrão repetido: " + diag.Format() + " matches=" + matches.Length + " covered=" + covered);
        check(diag.Cards[1].Outcome == "ambiguous_repeat",
            "V438-P2 refrão repetido continua ambiguous_repeat sem chute");
        check(matches.All(x => x.FirstLine != 1 && x.FirstLine != 3),
            "V438-P2 nenhuma ocorrência do refrão repetido é escolhida");
        check(Same(matches, diag), "V438-P2 diagnóstico do refrão espelha MatchCards");
    }

    static void UnrelatedLyrics(Action<bool, string> check)
    {
        var lines = new[]
        {
            "Barquinho pequeno navega no rio",
            "A maré sobe devagar na areia",
            "Gaivotas cruzam o céu azul",
            "O farol antigo pisca na noite"
        };
        var cards = new[]
        {
            "Montanha alta coberta de neve",
            "O trem distante apita no vale",
            "Janela fechada contra o frio"
        };
        var matches = Field438.MatchCards(lines, cards, null, null, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, null, null, .85);
        Console.WriteLine("V438-P2 letra não relacionada: " + diag.Format() + " matches=" + matches.Length + " covered=" + covered);
        check(matches.Length == 0 && diag.Matched == 0 && covered == 0,
            "V438-P2 letra de outra música não gera associação falsa");
        check(Same(matches, diag), "V438-P2 diagnóstico negativo espelha MatchCards");
    }

    static void ScrambledCards(Action<bool, string> check)
    {
        var lines = new[]
        {
            "Primeira frase desta letra clara",
            "Segunda frase continua a história",
            "Terceira frase muda o caminho",
            "Quarta frase encerra o passeio"
        };
        var cards = new[]
        {
            "clara letra desta frase Primeira",
            "história a continua frase Segunda",
            "caminho o muda frase Terceira"
        };
        var matches = Field438.MatchCards(lines, cards, null, null, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, null, null, .85);
        Console.WriteLine("V438-P2 cartões embaralhados: " + diag.Format() + " matches=" + matches.Length + " covered=" + covered);
        foreach (var row in diag.Cards)
            Console.WriteLine($"  cartão {row.Card}: {row.Outcome} score={row.MaxScore:0.000}");
        check(matches.Length == 0 && diag.Matched == 0,
            "V438-P2 cartões com palavras embaralhadas não geram associação");
        check(Same(matches, diag), "V438-P2 diagnóstico embaralhado espelha MatchCards");
    }

    static void CheckReceipt(Action<bool, string> check, string root, string id, int expectedCards, string title, string artist)
    {
        var dir = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p1");
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, id + ".json")));
        var receipt = doc.RootElement;
        check(receipt.GetProperty("binding").GetProperty("recording").GetString() == id,
            "V438-P2 " + id + " preserva o VideoId exato");
        check(!receipt.GetProperty("projection_authority").GetBoolean() &&
              receipt.GetProperty("timing_kind").GetString() == "visible_card_not_vocal_onset",
            "V438-P2 " + id + " continua projection_authority=false e sem onset vocal");
        var cards = receipt.GetProperty("cards").EnumerateArray().Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
        var lines = File.ReadAllText(Path.Combine(dir, id + ".lyrics.txt"))
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        check(cards.Length == expectedCards && lines.Length == 60,
            "V438-P2 " + id + " mantém " + expectedCards + " cartões e 60 linhas");
        var matches = Field438.MatchCards(lines, cards, title, artist, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, title, artist, .85);
        Console.WriteLine($"V438-P2 {id}: cartões={cards.Length} linhas={lines.Length} MatchCards={matches.Length} covered={covered} {diag.Format()}");
        foreach (var row in diag.Cards)
            Console.WriteLine($"  cartão {row.Card}: {row.Outcome} score={row.MaxScore:0.000} linha={row.FirstLine} n={row.LineCount}");
        check(Same(matches, diag), "V438-P2 " + id + " diagnóstico sombra reproduz MatchCards");
        var ordered = true;
        var last = -1;
        foreach (var match in matches)
        {
            if (match.FirstLine < last) ordered = false;
            last = match.FirstLine + match.LineCount;
        }
        check(ordered, "V438-P2 " + id + " mantém ordem monotônica das linhas");
        if (id == "k6x4xk2XtsY")
        {
            check(diag.Cards[0].Outcome == "metadata",
                "V438-P2 k6x4xk2XtsY cartão de playback é metadata");
            check(matches.Length == 0,
                "V438-P2 k6x4xk2XtsY não força associação abaixo do limiar nem em refrão ambíguo");
        }
        if (id == "7tC_Au7901I")
        {
            check(matches.Length == 2 && covered == 5,
                "V438-P2 7tC_Au7901I com texto candidato mantém 2 associações e 5 linhas");
            var empty = Field438.DiagnoseCards(Array.Empty<string>(), cards, title, artist, .85);
            check(empty.InputRejected, "V438-P2 7tC_Au7901I sem letra base continua entrada rejeitada");
        }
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
                Directory.Exists(Path.Combine(dir.FullName, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p1")))
                return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }
}
