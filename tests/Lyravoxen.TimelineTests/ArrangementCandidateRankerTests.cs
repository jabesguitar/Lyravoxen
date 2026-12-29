using Lyravoxen.Services;

// The unrelated fixture must not be a uniform transposition; the comparer is transposition-invariant.
internal static class ArrangementCandidateRankerTests
{
    public static void Run()
    {
        var reference = Features(0);
        var unrelated = UnrelatedFeatures();

        var loneCandidate = ArrangementCandidateRanker.Rank(reference, new[]
        {
            new ArrangementCandidate("only-candidate", reference)
        }, minimumSimilarity: 0.70, minimumMargin: 0.05);
        Check(loneCandidate.Status == ArrangementMatchStatus.Ambiguous &&
              loneCandidate.Best is null &&
              loneCandidate.RunnerUpSimilarity is null &&
              loneCandidate.Margin == 0d &&
              loneCandidate.ReasonCode == "insufficient_candidates_to_establish_margin",
            "04.1b abstém quando há apenas um candidato e não existe runner-up para calcular margem");
        var ambiguous = ArrangementCandidateRanker.Rank(reference, new[]
        {
            new ArrangementCandidate("candidate-a", reference),
            new ArrangementCandidate("candidate-b", reference)
        }, minimumSimilarity: 0.70, minimumMargin: 0.05);
        Check(ambiguous.Status == ArrangementMatchStatus.Ambiguous && ambiguous.Best is null,
            "04.1b não declara identidade quando os dois melhores candidatos têm evidência igualmente forte");

        var unique = ArrangementCandidateRanker.Rank(reference, new[]
        {
            new ArrangementCandidate("match", reference),
            new ArrangementCandidate("negative", unrelated)
        }, minimumSimilarity: 0.70, minimumMargin: 0.05);
        Check(unique.Status == ArrangementMatchStatus.Matched &&
              unique.Best?.CandidateId == "match" && unique.Margin >= 0.05,
            "04.1b ranqueia candidato único e exige margem mínima");

        var shiftedReference = Features(5);
        var transposed = ArrangementCandidateRanker.Rank(reference, new[]
        {
            new ArrangementCandidate("transposed", shiftedReference),
            new ArrangementCandidate("unrelated", unrelated)
        }, minimumSimilarity: 0.70, minimumMargin: 0.05);
        Check(transposed.Status == ArrangementMatchStatus.Matched &&
              transposed.Best?.CandidateId == "transposed" &&
              transposed.Best.Similarity >= 0.99,
            "04.1b reconhece transposição global como arranjo relacionado sem confundir negativo difícil");

        var reordered = ArrangementCandidateRanker.Rank(reference, new[]
        {
            new ArrangementCandidate("z-match", reference),
            new ArrangementCandidate("a-match", reference),
            new ArrangementCandidate("negative", unrelated)
        }, minimumSimilarity: 0.70, minimumMargin: 0.05);
        Check(reordered.Status == ArrangementMatchStatus.Ambiguous &&
              reordered.Best is null &&
              reordered.Ranked.Take(2).Select(item => item.CandidateId)
                  .SequenceEqual(new[] { "a-match", "z-match" }),
            "04.1b ordena empates deterministicamente e abstém quando top-1/top-2 empatam");

        var invalidThreshold = ArrangementCandidateRanker.Rank(reference,
            new[] { new ArrangementCandidate("one", reference) }, minimumSimilarity: double.NaN);
        Check(invalidThreshold.Status == ArrangementMatchStatus.InvalidInput,
            "04.1b rejeita limiar não finito");

        var malformed = ArrangementCandidateRanker.Rank(reference,
            new[] { new ArrangementCandidate("malformed", "chroma-features-v1:not-base64") });
        Check(malformed.Status == ArrangementMatchStatus.NoMatch && malformed.Best is null,
            "04.1b conteúdo de features malformado nunca é promovido");

        var weakSingle = ArrangementCandidateRanker.Rank(reference,
            new[] { new ArrangementCandidate("weak-single", unrelated) });
        Check(weakSingle.Status == ArrangementMatchStatus.NoMatch && weakSingle.Best is null,
            "04.1b candidato único abaixo do limiar é NoMatch, não Ambiguous");

        var silence = "chroma-features-v1:" + Convert.ToBase64String(new byte[576]);
        var weak = ArrangementCandidateRanker.Rank(reference,
            new[] { new ArrangementCandidate("silence", silence) });
        Check(weak.Status == ArrangementMatchStatus.NoMatch && weak.Best is null,
            "04.1b silêncio não pode ser promovido como correspondência");

        var invalid = ArrangementCandidateRanker.Rank(reference, new[]
        {
            new ArrangementCandidate("duplicate", reference),
            new ArrangementCandidate("duplicate", UnrelatedFeatures())
        });
        Check(invalid.Status == ArrangementMatchStatus.InvalidInput,
            "04.1b rejeita identidade duplicada de candidato");
    }

    private static string UnrelatedFeatures()
    {
        // Deterministic non-transposition negative: vary pitch classes and intervals per segment.
        var random = new Random(731);
        var bytes = new byte[48 * 12];
        for (var segment = 0; segment < 48; segment++)
        {
            var first = random.Next(12);
            var interval = random.Next(1, 12);
            bytes[segment * 12 + first] = 15;
            bytes[segment * 12 + ((first + interval) % 12)] = 5;
        }
        return "chroma-features-v1:" + Convert.ToBase64String(bytes);
    }

    private static string Features(int shift)
    {
        var bytes = new byte[48 * 12];
        for (var segment = 0; segment < 48; segment++)
        {
            var pitch = (segment * 5 + segment / 4 + shift) % 12;
            bytes[segment * 12 + pitch] = 15;
            bytes[segment * 12 + ((pitch + 4) % 12)] = 5;
        }
        return "chroma-features-v1:" + Convert.ToBase64String(bytes);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
