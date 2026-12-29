using Lyravoxen;

// V438-P31: a later observation of an already matched slide that only adds one short trailing
// OCR line (at most two words) is recorded as repeat_observation of that match. The rule never
// creates a new match, never changes the 0.85 threshold, and never rewrites a card that matched
// on its own. Synthetic fixtures only.
static class OcrTrailingContinuationP31Tests
{
    private static readonly string[] Lines =
    {
        "Quando a noite chega devagar",
        "A luz da casa fica acesa",
        "Ansiedade preocupacoes",
        "Lutando forte contra os leoes",
        "Eu sei como e",
        "A esperanca se vai",
        "Guardarei cada palavra no peito",
        "E seguirei firme pela estrada"
    };

    public static void Run(Action<bool, string> check)
    {
        // 1. Continuation with a two-word trailing line, then a one-letter trailing line already
        // stripped by the existing cleaner, then the two-word trailing line again.
        var cards = new[]
        {
            "Ansiedade preocupacoes\nLutando forte contra os leoes",
            "Ansiedade preocupacoes\nLutando forte contra os leoes\ncomo e",
            "Ansiedade preocupacoes\nLutando forte contra os leoes\ne",
            "Ansiedade preocupacoes\nLutando forte contra os leoes\ncomo e",
            "Guardarei cada palavra no peito\nE seguirei firme pela estrada"
        };
        var diag = Field438.DiagnoseCards(Lines, cards, null, null, 0.85);
        var covered = 0;
        var matches = Field438.MatchCards(Lines, cards, null, null, 0.85, out covered);
        Console.WriteLine("V438-P31 Teste 1 " + diag.Format());
        foreach (var row in diag.Cards)
            Console.WriteLine($"   card {row.Card} {row.Outcome} max={row.MaxScore:0.000} first={row.FirstLine}");
        check(diag.Cards[0].Outcome == "matched" && diag.Cards[0].FirstLine == 2,
            "V438-P31 Teste 1 o cartao limpo continua associado as linhas certas");
        check(diag.Cards[1].Outcome == "repeat_observation" && diag.Cards[2].Outcome == "repeat_observation" && diag.Cards[3].Outcome == "repeat_observation",
            "V438-P31 Teste 1 as observacoes seguintes do mesmo slide com linha curta no fim viram repeticao");
        check(matches.Length >= 1 && matches[0].FirstCard == 0 && matches[0].LastCard == 3 && matches[0].FirstLine == 2 && matches[0].LineCount == 2,
            "V438-P31 Teste 1 a associacao original passa a cobrir os cartoes 0 a 3 sem mudar as linhas");
        check(diag.Cards[4].Outcome == "matched" && diag.Cards[4].FirstLine == 6,
            "V438-P31 Teste 1 o cartao seguinte de outra linha continua associado normalmente");

        // 2. A short trailing line on a card that is NOT the continuation of the previous match
        // does not create an association.
        var other = new[]
        {
            "Ansiedade preocupacoes\nLutando forte contra os leoes",
            "Guardarei cada palavra\nno peito azul\ncomo e"
        };
        var d2 = Field438.DiagnoseCards(Lines, other, null, null, 0.85);
        check(d2.Cards[0].Outcome == "matched" && d2.Cards[1].Outcome != "matched" && d2.Cards[1].Outcome != "repeat_observation",
            "V438-P31 Teste 2 linha curta no fim de um cartao diferente nao vira repeticao nem associacao");

        // 3. A card that matches on its own stays matched even if it has a short trailing artifact
        // and repeats an earlier lyric later in the song.
        var repeatLines = new[]
        {
            "Primeira frase longa da cancao",
            "Segunda frase longa da cancao",
            "E nao e por que sou forte ou fiz por merecer",
            "Mas e por causa da sua misericordia",
            "Trecho diferente no meio da musica",
            "Outro trecho diferente no meio",
            "E nao e por que sou forte ou fiz por merecer",
            "Mas e por causa da sua misericordia",
            "Final diferente da cancao aqui"
        };
        var repeatCards = new[]
        {
            "E nao e por que sou forte ou fiz por merecer\nMas e por causa da sua misericordia",
            "E nao e por que sou forte ou fiz por merecer\nMas e por causa da sua misericordia",
            "Trecho diferente no meio da musica\nOutro trecho diferente no meio",
            "E nao e por que sou forte ou fiz por merecer\nMas e por causa da sua misericordia\nUmia"
        };
        var d3 = Field438.DiagnoseCards(repeatLines, repeatCards, null, null, 0.85);
        Console.WriteLine("V438-P31 Teste 3 " + d3.Format());
        foreach (var row in d3.Cards)
            Console.WriteLine($"   card {row.Card} {row.Outcome} max={row.MaxScore:0.000} first={row.FirstLine}");
        check(d3.Cards[3].Outcome == "matched",
            "V438-P31 Teste 3 cartao que ja associa sozinho continua matched mesmo com artefato curto no fim");

        // 4. Threshold stays 0.85: a partial fragment below the threshold is not promoted.
        var frag = new[]
        {
            "Ansiedade preocupacoes\nLutando forte contra os leoes",
            "Sera qui lembra\nDo ja fez"
        };
        var d4 = Field438.DiagnoseCards(Lines, frag, null, null, 0.85);
        check(d4.Cards[1].Outcome == "below_confidence" && d4.Cards[1].MaxScore < 0.85,
            "V438-P31 Teste 4 fragmento abaixo de 0.85 continua abaixo da confianca");

        // 5. Different song text does not gain a match from the continuation rule.
        var foreign = new[]
        {
            "O universo chora o sol se apagou",
            "Ali estava morto o Salvador",
            "Seu corpo la na cruz seu sangue derramou"
        };
        var d5 = Field438.DiagnoseCards(foreign, cards, null, null, 0.85);
        var covered5 = 0;
        var m5 = Field438.MatchCards(foreign, cards, null, null, 0.85, out covered5);
        check(m5.Length == 0 && d5.Matched == 0,
            "V438-P31 Teste 5 letra de outra musica continua sem associacao");
    }
}
