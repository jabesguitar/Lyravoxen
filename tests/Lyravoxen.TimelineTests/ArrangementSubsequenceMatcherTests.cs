using Lyravoxen.Services;

internal static class ArrangementSubsequenceMatcherTests
{
    public static void Run()
    {
        var reference = Frames(24);
        var playback = new List<double[]>();
        playback.AddRange(Frames(6, seed: 911));
        foreach (var frame in reference)
        {
            playback.Add(Transpose(frame, 5));
            playback.Add(Transpose(frame, 5));
        }
        playback.AddRange(Frames(5, seed: 1221));

        var result = ArrangementSubsequenceMatcher.Match(reference, playback, minimumSimilarity: 0.95);
        Check(result.IsMatch && result.Similarity >= 0.95,
            "04.2 localiza trecho completo em playback maior com transposição");
        Check(result.StartPlaybackFrame >= 6 && result.EndPlaybackFrame < playback.Count - 5,
            "04.2 ignora introdução e final externos ao trecho correspondente");
        Check(result.FrameMap.Count == reference.Length &&
              result.FrameMap.Select(x => x.ReferenceFrame).SequenceEqual(Enumerable.Range(0, reference.Length)),
            "04.2 gera mapa monotônico cobrindo todos os frames da referência");

        var silence = Enumerable.Range(0, 32).Select(_ => new double[12]).ToArray();
        var rejected = ArrangementSubsequenceMatcher.Match(reference, silence);
        Check(!rejected.IsMatch && rejected.ReasonCode == "invalid_or_oversized_sequence",
            "04.2 rejeita playback silencioso");

        var shortReference = Frames(5);
        var tooShort = ArrangementSubsequenceMatcher.Match(shortReference, playback);
        Check(!tooShort.IsMatch, "04.2 rejeita referência curta demais para correspondência segura");
    }

    private static double[][] Frames(int count, int seed = 47)
    {
        var random = new Random(seed);
        var frames = new double[count][];
        for (var i = 0; i < count; i++)
        {
            var frame = new double[12];
            var root = (i * 5 + i / 3) % 12;
            frame[root] = 1;
            frame[(root + 4) % 12] = 0.6;
            frame[(root + 7 + (i % 3 == 0 ? 0 : 1)) % 12] = 0.3;
            // Tiny deterministic variation prevents identical frames while preserving the progression.
            frame[(root + random.Next(1, 12)) % 12] += 0.01;
            frames[i] = frame;
        }
        return frames;
    }

    private static double[] Transpose(double[] frame, int semitones)
    {
        var shifted = new double[12];
        for (var pitch = 0; pitch < 12; pitch++)
            shifted[(pitch + semitones) % 12] = frame[pitch];
        return shifted;
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
