using Lyravoxen.Services;

internal static class ChromaSubsequenceAlignerTests
{
    public static void Run()
    {
        var reference = Enumerable.Range(0, 12).Select(i => Frame(i, Pattern(i))).ToArray();
        var playback = Enumerable.Range(0, 24)
            .Select(i => Frame(i, i >= 6 && i < 18 ? Pattern(i - 6) : Distractor(i))).ToArray();

        var match = ChromaSubsequenceAligner.Align(reference, playback, 0.75, 0.05, 6);
        Check(match.IsComparable && match.Best?.PlaybackStartIndex == 6 &&
              match.Best.PlaybackEndIndex == 17 && match.Best.PlaybackStartSeconds == 1.5 &&
              match.Best.PlaybackEndSeconds == 4.45 && match.NeedsReview,
            "14.3B localiza a subsequência com intro/outro diferentes e devolve timestamps reais");
        Check(match.Best!.Similarity > 0.99 && match.Best.Coverage == 1,
            "14.3B exige similaridade e cobertura completas no fixture determinístico");

        var transposed = playback.Select(f => f with { Values = Rotate(f.Values, 4) }).ToArray();
        var transposedMatch = ChromaSubsequenceAligner.Align(reference, transposed, 0.75, 0.05, 6);
        Check(transposedMatch.IsComparable && transposedMatch.Best?.PlaybackStartIndex == 6 &&
              transposedMatch.Best.TranspositionSemitones == 8,
            "14.3B identifica rotação global de pitch-class sem perder posição temporal");

        var duplicateTail = playback.Skip(6).Take(12).Select((frame, index) =>
        {
            var start = playback[^1].StartSeconds + 0.25 + index * 0.25;
            return frame with { StartSeconds = start, EndSeconds = start + 0.20 };
        }).ToArray();
        var duplicate = playback.Concat(duplicateTail).ToArray();
        var ambiguous = ChromaSubsequenceAligner.Align(reference, duplicate, 0.75, 0.10, 6);
        Check(!ambiguous.IsComparable && ambiguous.ReasonCode == "subsequence_candidates_too_close",
            "14.3B abstém quando duas ocorrências temporais distintas igualmente fortes disputam top-1");

        var silence = Enumerable.Range(0, 14).Select(_ => Frame(0, new double[12])).ToArray();
        Check(!ChromaSubsequenceAligner.Align(reference, silence, 0.5, 0.05, 6).IsComparable,
            "14.3B não promove silêncio");

        var badVector = new[] { new TemporalChromaFrame(0, 0.2, new double[11]) };
        Check(!ChromaSubsequenceAligner.Align(badVector, playback).IsComparable,
            "14.3B rejeita vetores cromáticos com dimensão inválida");

        var incompatibleHop = playback.Select(f => f with
        {
            StartSeconds = f.StartSeconds * 1.25,
            EndSeconds = f.EndSeconds * 1.25
        }).ToArray();
        Check(!ChromaSubsequenceAligner.Align(reference, incompatibleHop).IsComparable,
            "14.3B rejeita cadências de janela incompatíveis em vez de fingir alinhamento");
    }

    private static TemporalChromaFrame Frame(int i, double[] v) =>
        new(i * 0.25, i * 0.25 + 0.20, v);

    private static double[] Pattern(int i)
    {
        var values = new double[12];
        values[i % 12] = 0.9;
        values[(i * 5 + 3) % 12] = 0.3;
        return Normalize(values);
    }

    private static double[] Distractor(int i)
    {
        var values = new double[12];
        values[(i * 7 + 2) % 12] = 1;
        values[(i * 3 + 9) % 12] = 0.2;
        return Normalize(values);
    }

    private static double[] Rotate(IReadOnlyList<double> values, int shift) =>
        Enumerable.Range(0, 12).Select(i => values[(i + shift) % 12]).ToArray();

    private static double[] Normalize(double[] values)
    {
        var norm = Math.Sqrt(values.Sum(x => x * x));
        return values.Select(x => x / norm).ToArray();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}