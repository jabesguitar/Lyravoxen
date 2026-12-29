using System.Text;
using System.Text.Json;
using Lyravoxen;

// V438-P1: shadow diagnostics and consecutive-repeat veto removal.
// Fixtures are verbatim copies of the real VisualReview receipts (26/12) and the
// same-VideoId preparation-cache text. Offline only; no projection authority.
static class Field438ShadowP1Tests
{
    public static void Run(Action<bool, string> check)
    {
        var root = FindRoot();
        check(root != null, "V438-P1 localiza a cópia de trabalho");
        if (root == null) return;

        var vocal = File.ReadAllText(Path.Combine(root, "src", "Lyravoxen.Desktop", "MainWindow.Vocal390.cs"));
        check(!vocal.Contains("plain.Zip(plain.Skip(1),(a,b)=>Norm(a)==Norm(b)).Any(x=>x)"),
            "V438-P1 ScreenDraft412 não veta mais a letra inteira por linhas consecutivas iguais");
        check(vocal.Contains("plain.Select(Norm).Distinct().Count()<2)return Array.Empty<VisibleCard>();"),
            "V438-P1 mantém a rejeição de letra sem ao menos duas linhas distintas");
        check(vocal.Contains("v.TrackName,v.Artist,.85,out var covered,out var total)"),
            "V438-P1 mantém minimumConfidence 0.85 no rascunho visual");
        check(vocal.Contains("voz=false {shadow412.Format()} projection_authority=false"),
            "V438-P1 log V412 continua voz=false e declara projection_authority=false");

        // Synthetic lyric with two consecutive identical lines.
        var repeated = new[]
        {
            "Oh Deus provedor da manhã",
            "O fogo não me queima agora",
            "Refrão igual cantado junto",
            "Refrão igual cantado junto",
            "Guardado por quem nunca perdeu batalhas",
            "Seu nome é Jeová Jireh hoje"
        };
        static string Norm(string x) => System.Text.RegularExpressions.Regex.Replace(x.Trim().Normalize(), @"\s+", " ").ToUpperInvariant();
        check(repeated.Zip(repeated.Skip(1), (a, b) => Norm(a) == Norm(b)).Any(x => x),
            "V438-P1 fixture sintética contém duas linhas consecutivas iguais");
        var cards = new[]
        {
            "O fogo não me queima agora",
            "Refrão igual cantado junto",
            "Guardado por quem nunca perdeu batalhas",
            "Seu nome é Jeová Jireh hoje"
        };
        var matches = Field438.MatchCards(repeated, cards, null, null, .85, out var covered);
        var diag = Field438.DiagnoseCards(repeated, cards, null, null, .85);
        Console.WriteLine("V438-P1 repetição sintética: " + diag.Format() + " matches=" + matches.Length + " covered=" + covered);
        foreach (var row in diag.Cards)
            Console.WriteLine($"  cartão {row.Card}: {row.Outcome} score={row.MaxScore:0.000} linha={row.FirstLine} n={row.LineCount}");
        check(matches.Length == diag.Matched && matches.Length >= 2,
            "V438-P1 letra com linhas consecutivas iguais chega ao MatchCards e associa cartões não ambíguos");
        check(diag.AmbiguousRepeat == 1 && diag.Cards[1].Outcome == "ambiguous_repeat",
            "V438-P1 cartão de refrão repetido fica ambíguo e não é chutado");
        check(matches.All(x => x.FirstLine != 2 && x.FirstLine != 3),
            "V438-P1 nenhuma ocorrência do refrão repetido é escolhida sem evidência");
        check(diag.Cards[0].Outcome == "matched" && diag.Cards[2].Outcome == "matched" && diag.Cards[3].Outcome == "matched",
            "V438-P1 cartões únicos antes e depois do refrão continuam associados em ordem");

        CheckReceipt(check, root, "k6x4xk2XtsY", 8, "Jeová Jireh", "Aline Barros", expectLines: 60);
        CheckReceipt(check, root, "7tC_Au7901I", 5, "Bondade de Deus", "Isaias Saad", expectLines: 60);
    }

    static void CheckReceipt(Action<bool, string> check, string root, string id, int expectedCards,
        string title, string artist, int expectLines)
    {
        var dir = Path.Combine(root, "tests", "Lyravoxen.TimelineTests", "fixtures-v438-p1");
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, id + ".json")));
        var receipt = doc.RootElement;
        check(receipt.GetProperty("binding").GetProperty("recording").GetString() == id,
            "V438-P1 " + id + " preserva o VideoId exato do recibo");
        check(!receipt.GetProperty("projection_authority").GetBoolean() &&
              receipt.GetProperty("timing_kind").GetString() == "visible_card_not_vocal_onset",
            "V438-P1 " + id + " recibo continua sem autoridade de projeção e sem onset vocal");
        var cards = receipt.GetProperty("cards").EnumerateArray().Select(c => c.GetProperty("text").GetString() ?? "").ToArray();
        check(cards.Length == expectedCards, "V438-P1 " + id + " tem " + expectedCards + " cartões OCR reais");
        var lines = File.ReadAllText(Path.Combine(dir, id + ".lyrics.txt"))
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        check(lines.Length == expectLines, "V438-P1 " + id + " texto candidato do mesmo VideoId tem " + expectLines + " linhas");

        var matches = Field438.MatchCards(lines, cards, title, artist, .85, out var covered);
        var diag = Field438.DiagnoseCards(lines, cards, title, artist, .85);
        var diagMatches = diag.Cards.Where(x => x.Outcome == "matched")
            .Select(x => (x.Card, x.FirstLine, x.LineCount)).ToArray();
        var realMatches = matches.Select(x => (x.FirstCard, x.FirstLine, x.LineCount)).ToArray();
        Console.WriteLine($"V438-P1 {id}: cartões={cards.Length} linhas={lines.Length} MatchCards={matches.Length} covered={covered} {diag.Format()}");
        foreach (var row in diag.Cards)
            Console.WriteLine($"  cartão {row.Card}: {row.Outcome} score={row.MaxScore:0.000} linha={row.FirstLine} n={row.LineCount} texto={cards[row.Card].Replace("\n", " / ")}");
        check(!diag.InputRejected && diag.Cards.Length == cards.Length,
            "V438-P1 " + id + " diagnóstico classifica todos os cartões");
        check(diagMatches.SequenceEqual(realMatches) && diag.Matched == matches.Length,
            "V438-P1 " + id + " diagnóstico sombra reproduz exatamente o MatchCards");
        check(diag.Matched + diag.BelowConfidence + diag.AmbiguousRepeat + diag.ShortCard + diag.Metadata + diag.RepeatObservation + diag.EmptyText == cards.Length,
            "V438-P1 " + id + " contagens do diagnóstico somam o total de cartões");

        if (id == "7tC_Au7901I")
        {
            var runtime = Field438.DiagnoseCards(Array.Empty<string>(), cards, title, artist, .85);
            Console.WriteLine("V438-P1 7tC_Au7901I condição real do log (linhas=0/0): " + runtime.Format());
            check(runtime.InputRejected, "V438-P1 7tC_Au7901I sem letra base o diagnóstico registra entrada rejeitada");
        }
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
