using Lyravoxen.Services;

internal static class ArrangementCandidateRankerTests
{
    public static void Run()
    {
        var first = Features(0);
        var second = Features(5);
        var unrelated = Features(11);
        var exact = ArrangementCandidateRanker.Rank(new[]
        {
            new ArrangementCandidate("reference", first),
            new ArrangementCandidate("same", first)
        }, minimumSimilarity: 0.70, minimumMargin: 0.05);
        Check(exact.Status == ArrangementMatchStatus.Ambiguous,
            "04.1b não declara identidade quando dois candidatos têm evidência igualmente forte");

        var unique = ArrangementCandidateRanker.Rank(new[]
        {
            new ArrangementCandidate("match", first),
            new ArrangementCandidate("negative", unrelated)
        }, minimumSimilarity: 0.70, minimumMargin: 0.05);
        Check(unique.Status == ArrangementMatchStatus.Matched &&
              unique.Best?.CandidateId == "match" &&
              unique.Margin >= 0.05,
            "04.1b ranqueia candidato único e exige margem mínima");

        var weak = ArrangementCandidateRanker.Rank(new[]
        {
            new ArrangementCandidate("silence", "chroma-features-v1:" + Convert.ToBase64String(new byte[576]))
        });
        Check(weak.Status == ArrangementMatchStatus.NoMatch && weak.Best is null,
            "04.1b silêncio não pode ser promovido como correspondência");

        var invalid = ArrangementCandidateRanker.Rank(new[]
        {
            new ArrangementCandidate("duplicate", first),
            new ArrangementCandidate("duplicate", unrelated)
        });
        Check(invalid.Status == ArrangementMatchStatus.InvalidInput,
            "04.1b rejeita identidade duplicada de candidato");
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
