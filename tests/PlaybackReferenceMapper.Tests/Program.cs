using Lyravoxen.Services;

ChromaSubsequenceAlignerTests.Run();
PlaybackReferenceMapperTests.Run();
LocalAudioFingerprintServiceTests.Run();
PlaybackReferenceAlignmentTests.Run();

Console.WriteLine("OK: suíte de alinhamento cromático, mapa vocal→instrumental e extração WAV concluída.");


internal static class PlaybackReferenceAlignmentTests
{
    public static void Run()
    {
        var reference = Enumerable.Range(0, 8).Select(i => Frame(i, PatternA(i)))
            .Concat(Enumerable.Range(0, 8).Select(i => Frame(i + 12, PatternB(i))))
            .ToArray();
        var playback = BuildPlayback(duplicateVerse: false);

        var segments = new[]
        {
            new VocalReferenceSegment("verse", "verse-1", 0, 2),
            new VocalReferenceSegment("chorus", "chorus-1", 3, 5)
        };
        var result = PlaybackReferenceAlignmentService.AlignSegments(
            reference, playback, segments, minimumSimilarity: 0.78, minimumMargin: 0.10,
            minimumReferenceFrames: 6, minimumPlaybackGapSeconds: 0.05);
        Check(result.IsComparable && result.NeedsReview && result.Map?.NeedsReview == true &&
              result.Segments.Count == 2 && result.Segments.All(x => x.IsComparable),
            "14.3D alinha segmentos vocais ordenados ao playback e gera mapa apenas diagnóstico");
        Check(Math.Abs(result.Segments[0].PlaybackStartSeconds!.Value - 4.0) < 0.001 &&
              Math.Abs(result.Segments[1].PlaybackStartSeconds!.Value - 7.0) < 0.001,
            "14.3D encontra offsets independentes por seção no instrumental");
        Check(PlaybackReferenceMapper.TryMapPlaybackSeconds(result.Map, 4.0, out var mapped) &&
              Math.Abs(mapped - 8.0) < 0.01,
            "14.3D transfere tempo de referência para playback por âncoras segmentadas");

        var repeatedPlayback = BuildPlayback(duplicateVerse: true);
        var ambiguous = PlaybackReferenceAlignmentService.AlignSegments(
            reference, repeatedPlayback, segments, minimumSimilarity: 0.78, minimumMargin: 0.10,
            minimumReferenceFrames: 6);
        Check(!ambiguous.IsComparable && ambiguous.ReasonCode == "segment_alignment_abstained" &&
              ambiguous.Segments[0].ReasonCode == "subsequence_candidates_too_close",
            "14.3D abstém quando uma seção tem duas ocorrências igualmente fortes sem janela de busca");

        var constrainedSegments = new[]
        {
            new VocalReferenceSegment("verse", "verse-1", 0, 2, 3.9, 4.1),
            new VocalReferenceSegment("chorus", "chorus-1", 3, 5)
        };
        var constrained = PlaybackReferenceAlignmentService.AlignSegments(
            reference, repeatedPlayback, constrainedSegments, minimumSimilarity: 0.78,
            minimumMargin: 0.10, minimumReferenceFrames: 6);
        Check(constrained.IsComparable && constrained.Segments[0].PlaybackStartSeconds.HasValue &&
              Math.Abs(constrained.Segments[0].PlaybackStartSeconds.Value - 4.0) < 0.001,
            "14.3D janela explícita desambigua repetição e preserva sequência monotônica");

        var unordered = PlaybackReferenceAlignmentService.AlignSegments(reference, playback,
            new[] { segments[1], segments[0] });
        Check(!unordered.IsComparable && unordered.ReasonCode == "non_monotonic_reference_segments",
            "14.3D rejeita segmentos de referência fora de ordem");
    }

    private static TemporalChromaFrame Frame(int index, double[] values) =>
        new(index * 0.25, index * 0.25 + 0.20, values);

    private static TemporalChromaFrame[] BuildPlayback(bool duplicateVerse)
    {
        var frames = new List<TemporalChromaFrame>();
        for (var i = 0; i < 16; i++) frames.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) frames.Add(Frame(16 + i, PatternA(i)));
        for (var i = 24; i < 28; i++) frames.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) frames.Add(Frame(28 + i, PatternB(i)));
        for (var i = 36; i < 48; i++) frames.Add(Frame(i, Distractor(i)));
        if (duplicateVerse)
        {
            for (var i = 0; i < 8; i++) frames.Add(Frame(48 + i, PatternA(i)));
        }
        return frames.ToArray();
    }

    private static double[] PatternA(int i)
    {
        var values = new double[12];
        values[(i * 5 + 2) % 12] = 0.8;
        values[(i * 7 + 6) % 12] = 0.4;
        return Normalize(values);
    }

    private static double[] PatternB(int i)
    {
        var values = new double[12];
        values[(i * 4 + 1) % 12] = 0.75;
        values[(i * 9 + 8) % 12] = 0.5;
        return Normalize(values);
    }

    private static double[] Distractor(int i)
    {
        var values = new double[12];
        values[(i * 7 + 2) % 12] = 1;
        values[(i * 3 + 9) % 12] = 0.2;
        return Normalize(values);
    }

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
