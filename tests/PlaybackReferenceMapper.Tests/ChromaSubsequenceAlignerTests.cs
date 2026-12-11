using Lyravoxen.Services;

internal static class ChromaSubsequenceAlignerTests
{
    public static void Run()
    {
        var reference = Enumerable.Range(0, 12).Select(i => Frame(i, Pattern(i))).ToArray();
        var playback = Enumerable.Range(0, 24)
            .Select(i => Frame(i, i >= 6 && i < 18 ? Pattern(i - 6) : Distractor(i)))
            .ToArray();
        var match = ChromaSubsequenceAligner.Align(reference, playback, 0.75, 0.05, 6);
        Check(match.IsComparable && match.Best?.PlaybackStartIndex == 6 &&
              match.Best.PlaybackEndIndex == 17 && match.NeedsReview,
            "14.3B localiza sequência dentro do playback com intro/outro diferentes e mantém revisão");
        Check(match.Best!.Similarity > 0.99 && match.Best.Coverage == 1,
            "14.3B exige similaridade e cobertura completas no fixture determinístico");

        var overlapping = ChromaSubsequenceAligner.Align(reference, playback, 0.75, 0.25, 6);
        Check(overlapping.IsComparable && overlapping.Best?.PlaybackStartIndex == 6 &&
              overlapping.Margin >= 0.25 && (overlapping.RunnerUpSimilarity ?? 0) < 0.75,
            "14.3B agrupa janelas deslizantes sobrepostas da mesma ocorrência antes de medir ambiguidade");

        var shiftVariants = Enumerable.Range(0, 12)
            .SelectMany(shift => playback.Select(f => f with { Values = Rotate(f.Values, shift) }))
            .ToArray();
        var sameWindowRotationVariants = ChromaSubsequenceAligner.Align(reference, shiftVariants, 0.75, 0.25, 6);
        Check(sameWindowRotationVariants.IsComparable &&
              sameWindowRotationVariants.Best?.PlaybackStartIndex == 6 &&
              sameWindowRotationVariants.Margin >= 0.25,
            "14.3B agrupa rotações cromáticas concorrentes na mesma ocorrência temporal");

        var transposedPlayback = playback.Select(f => f with { Values = Rotate(f.Values, 4) }).ToArray();
        var transposed = ChromaSubsequenceAligner.Align(reference, transposedPlayback, 0.75, 0.05, 6);
        Check(transposed.IsComparable && transposed.Best?.PlaybackStartIndex == 6 &&
              transposed.Best.TranspositionSemitones == 8,
            "14.3B identifica rotação global de pitch-class e mantém a posição temporal");

        var duplicateStart = playback[^1].StartSeconds + 0.25;
        var duplicateTail = playback.Skip(6).Take(12).Select((frame, index) =>
            frame with
            {
                StartSeconds = duplicateStart + index * 0.25,
                EndSeconds = duplicateStart + index * 0.25 + 0.20
            });
        var ambiguousPlayback = playback.Concat(duplicateTail).ToArray();
        var ambiguous = ChromaSubsequenceAligner.Align(reference, ambiguousPlayback, 0.75, 0.10, 6);
        Check(!ambiguous.IsComparable && ambiguous.ReasonCode == "subsequence_candidates_too_close",
            "14.3B abstém quando duas ocorrências temporalmente distintas igualmente fortes disputam top-1");

        var silence = Enumerable.Range(0, 14).Select(i => Frame(i, new double[12])).ToArray();
        Check(!ChromaSubsequenceAligner.Align(reference, silence, 0.5, 0.05, 6).IsComparable,
            "14.3B não promove silêncio");

        var malformed = new[] { new TemporalChromaFrame(0, 0.2, new double[11]) };
        Check(!ChromaSubsequenceAligner.Align(malformed, playback).IsComparable,
            "14.3B rejeita dimensão inválida de vetor");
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

    private static double[] Rotate(IReadOnlyList<double> v, int shift) =>
        Enumerable.Range(0, 12).Select(i => v[(i + shift) % 12]).ToArray();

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
