using Lyravoxen.Services;

internal static class GlobalGuideAlignmentTests
{
    public static void Run()
    {
        var reference = new List<TemporalChromaFrame>();
        Add(reference, 12, U1); Add(reference, 12, A); Add(reference, 12, U2); Add(reference, 12, B); Add(reference, 12, U3);
        var playback = new List<TemporalChromaFrame>();
        Add(playback, 8, D); Add(playback, 12, U1); Add(playback, 12, A); Add(playback, 12, U2);
        Add(playback, 12, B); Add(playback, 12, U3); Add(playback, 8, D); Add(playback, 12, A);
        var segments = new[]
        {
            new VocalReferenceSegment("u1", "u1", 0, 3),
            new VocalReferenceSegment("verse", "verse-1", 3, 6),
            new VocalReferenceSegment("u2", "u2", 6, 9),
            new VocalReferenceSegment("chorus", "chorus-1", 9, 12),
            new VocalReferenceSegment("u3", "u3", 12, 15)
        };

        var windowless = PlaybackReferenceAlignmentService.AlignSegments(
            reference, playback, segments, minimumReferenceFrames: 6);
        Check(!windowless.IsComparable && windowless.ReasonCode == "segment_alignment_abstained" &&
              windowless.Segments.Any(s => s.ReasonCode == "subsequence_candidates_too_close"),
            "P23 sem janela continua abstendo quando o verso se repete (14.3D intacto)");

        var guided = PlaybackReferenceAlignmentService.AlignSegmentsWithGlobalGuide(
            reference, playback, segments, minimumReferenceFrames: 6);
        Check(guided.IsComparable && guided.NeedsReview && guided.Map?.NeedsReview == true &&
              guided.Segments.Count == 5 && guided.Segments.All(s => s.IsComparable),
            "P23 guia global desambigua a repetição e mapeia todas as seções");
        Check(Near(guided.Segments[1].PlaybackStartSeconds, 5.0) &&
              Near(guided.Segments[3].PlaybackStartSeconds, 11.0),
            "P23 guia global escolhe o verso que segue a ordem da música, não a repetição posterior");

        var other = new List<TemporalChromaFrame>();
        Add(other, 70, D);
        var different = PlaybackReferenceAlignmentService.AlignSegmentsWithGlobalGuide(
            reference, other, segments, minimumReferenceFrames: 6);
        Check(!different.IsComparable && different.Map is null &&
              different.ReasonCode == "global_guide_abstained",
            "P23 músicas diferentes abstêm no guia global antes de qualquer janela local");

        foreach (var shift in new[] { -2, 3 })
        {
            var transposed = playback.Select(f => f with { Values = Rotate(f.Values, shift) }).ToArray();
            var shifted = PlaybackReferenceAlignmentService.AlignSegmentsWithGlobalGuide(
                reference, transposed, segments, minimumReferenceFrames: 6);
            Check(shifted.IsComparable && shifted.Segments.Count == 5 &&
                  Near(shifted.Segments[1].PlaybackStartSeconds, 5.0) &&
                  Near(shifted.Segments[3].PlaybackStartSeconds, 11.0),
                "P23 playback transposto em " + shift + " semitons encontra o tom e mapeia as seções");
        }

        var callerWindow = segments.ToArray();
        callerWindow[1] = callerWindow[1] with
        {
            MinimumPlaybackStartSeconds = 18.9,
            MaximumPlaybackStartSeconds = 19.1
        };
        var kept = PlaybackReferenceAlignmentService.AlignSegmentsWithGlobalGuide(
            reference, playback, callerWindow, minimumReferenceFrames: 6);
        Check(kept.Segments.Count > 1 && Near(kept.Segments[1].PlaybackStartSeconds, 19.0),
            "P23 janela explícita do chamador é preservada e não é substituída pelo guia");

        var longReference = LongSong(48, 1, 80, 4);
        var compressedPlayback = LongSong(48, 0.375, 80, 4);
        var longSegments = new[]
        {
            new VocalReferenceSegment("intro", "intro-1", 0, 20),
            new VocalReferenceSegment("stanza", "stanza-1", 20, 32),
            new VocalReferenceSegment("outro", "outro-1", 32, 52)
        };
        var compressed = PlaybackReferenceAlignmentService.AlignSegmentsWithGlobalGuide(
            longReference, compressedPlayback, longSegments);
        Check(!compressed.IsComparable && compressed.Map is null &&
              compressed.ReasonCode == "occurrence_duration_ratio_out_of_range",
            "P23 estrofe comprimida (cerca de 0,375x) continua recusada por occurrence_duration_ratio_out_of_range");

        var sameLong = PlaybackReferenceAlignmentService.AlignSegmentsWithGlobalGuide(
            longReference, longReference, longSegments);
        Check(sameLong.IsComparable && sameLong.Segments.Count == 3 && sameLong.Segments.All(s => s.IsComparable),
            "P23 a mesma gravação longa continua mapeada com proporção de duração normal");
    }

    private static bool Near(double? actual, double expected) =>
        actual.HasValue && Math.Abs(actual.Value - expected) < 0.001;

    private static void Add(List<TemporalChromaFrame> list, int count, Func<int, double[]> pattern)
    {
        for (var i = 0; i < count; i++)
            list.Add(new TemporalChromaFrame(list.Count * 0.25, list.Count * 0.25 + 0.20, pattern(i)));
    }

    private static TemporalChromaFrame[] LongSong(int stanzaFrames, double speed, int intro, int hold)
    {
        var frames = new List<TemporalChromaFrame>();
        for (var i = 0; i < intro; i++)
            frames.Add(Frame(frames.Count, Motif(i / (double)hold, 1, 5, 0)));
        var compressed = (int)Math.Round(stanzaFrames * speed);
        for (var i = 0; i < compressed; i++)
        {
            var source = speed == 1 ? i : i * (stanzaFrames - 1) / (double)Math.Max(1, compressed - 1);
            frames.Add(Frame(frames.Count, Motif(source / hold, 3, 8, 2)));
        }
        for (var i = 0; i < intro; i++)
            frames.Add(Frame(frames.Count, Motif(i / (double)hold, 7, 2, 6)));
        return frames.ToArray();
    }

    private static TemporalChromaFrame Frame(int index, double[] values) =>
        new(index * 0.25, index * 0.25 + 0.20, values);

    private static double[] Motif(double i, int a, int b, int c)
    {
        var values = new double[12];
        var ia = (int)Math.Floor(i);
        values[(ia * a + c) % 12] = 0.9;
        values[(ia * b + c + 3) % 12] = 0.4;
        values[(ia * 5 + c + 7) % 12] = 0.2;
        return Normalize(values);
    }

    private static double[] U1(int i) => Motif(i, 1, 5, 0);
    private static double[] A(int i) => Motif(i, 5, 7, 2);
    private static double[] U2(int i) => Motif(i, 7, 3, 4);
    private static double[] B(int i) => Motif(i, 4, 9, 1);
    private static double[] U3(int i) => Motif(i, 11, 2, 6);
    private static double[] D(int i) => Motif(i, 3, 8, 9);

    private static double[] Rotate(IReadOnlyList<double> values, int shift)
    {
        var rotated = new double[12];
        for (var p = 0; p < 12; p++)
            rotated[((p + shift) % 12 + 12) % 12] = values[p];
        return rotated;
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
