using Lyravoxen.Services;

internal static class ArrangementSubsequenceMatcherTests
{
    public static void Run()
    {
        var reference = Features(0, 48);
        var candidate = Features(7, 8).Concat(reference).Concat(Features(3, 9)).ToArray();
        var match = ArrangementSubsequenceMatcher.Match(reference, candidate);
        Check(match.Status == ArrangementSubsequenceStatus.Matched &&
              match.CandidateStartIndex == 8 && match.CandidateEndIndexExclusive == 56 &&
              match.Similarity >= 0.99 && match.Coverage == 1,
            "04.3 localiza trecho comum mesmo com introdução e final diferentes");

        var repeated = Features(0, 8).Concat(reference).Concat(Features(5, 12))
            .Concat(reference).Concat(Features(9, 8)).ToArray();
        var ambiguous = ArrangementSubsequenceMatcher.Match(reference, repeated);
        Check(ambiguous.Status == ArrangementSubsequenceStatus.Ambiguous &&
              ambiguous.ReasonCode == "multiple_non_overlapping_windows_too_similar",
            "04.3 abstém quando o mesmo arranjo aparece em duas ocorrências separadas");

        var unrelated = Features(0, 48, randomize: true);
        var negative = ArrangementSubsequenceMatcher.Match(reference, unrelated);
        Check(negative.Status == ArrangementSubsequenceStatus.NoMatch,
            "04.3 rejeita negativo difícil sem trecho com similaridade suficiente");

        var silence = Enumerable.Range(0, 48).Select(_ => new double[12]).ToArray();
        Check(ArrangementSubsequenceMatcher.Match(reference, silence).Status ==
              ArrangementSubsequenceStatus.InvalidInput,
            "04.3 rejeita silêncio/feature nula antes do ranking");

        Check(ArrangementSubsequenceMatcher.Match(reference, candidate,
                  minimumCoverage: double.NaN).Status == ArrangementSubsequenceStatus.InvalidInput,
            "04.3 rejeita limite de cobertura não finito");
    }

    private static double[][] Features(int seed, int count, bool randomize = false)
    {
        var random = new Random(seed + 117);
        return Enumerable.Range(0, count).Select(index =>
        {
            var vector = new double[12];
            if (randomize)
            {
                vector[random.Next(12)] = 1;
                vector[random.Next(12)] += 0.3;
            }
            else
            {
                var pitch = (index * 5 + index / 4 + seed) % 12;
                vector[pitch] = 1;
                vector[(pitch + 4) % 12] = 0.35;
            }
            return vector;
        }).ToArray();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
