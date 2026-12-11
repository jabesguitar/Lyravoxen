using Lyravoxen.Services;

public static class TempoWarpedChromaSubsequenceMatcherTests
{
    public static void Run()
    {
        var reference = Encode(new[] { 1,4,7,2,9,5,11,3 }, 4);
        var playback = Encode(new[] { 0,6,10,1,4,7,2,9,5,11,3,8 }, 2, 1.15);
        var options = new TempoWarpedChromaSubsequenceMatcher.Options(
            MinimumScore: 0.98, MinimumMargin: 0.04, MinimumPathFrames: 8, MaximumLocalWarpRatio: 2.5);
        var match = TempoWarpedChromaSubsequenceMatcher.Match(reference, playback, options);
        Check(match.Status == TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched &&
              match.Path.Count >= reference.Length && match.PlaybackStartSeconds.HasValue,
            "14B.2-H localiza subsequência com compressão temporal e intro/outro");

        var transposed = Encode(new[] { 0,6,10,1,4,7,2,9,5,11,3,8 }, 2, 1.0, pitchShift: 5);
        var transposedMatch = TempoWarpedChromaSubsequenceMatcher.Match(reference, transposed, options);
        Check(transposedMatch.Status == TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched &&
              transposedMatch.GlobalPitchShift != 0,
            "14B.2 mantém uma transposição tonal global consistente");

        var repeated = Encode(new[] { 1,4,7,2,9,5,11,3,6,0,1,4,7,2,9,5,11,3 }, 4);
        var ambiguous = TempoWarpedChromaSubsequenceMatcher.Match(
            Encode(new[] { 1,4,7,2,9,5,11,3 }, 4), repeated,
            new TempoWarpedChromaSubsequenceMatcher.Options(
                MinimumScore: 0.98, MinimumMargin: 0.10, MinimumPathFrames: 8));
        Check((ambiguous.Status is TempoWarpedChromaSubsequenceMatcher.MatchStatus.Ambiguous or
              TempoWarpedChromaSubsequenceMatcher.MatchStatus.Abstain) && !ambiguous.IsCandidate,
            "14B.2 abstém diante de ocorrências repetidas sem distinção inequívoca");

        var noisy = Encode(new[] { 6,0,1,4,7,2,9,5,11,3,8 }, 4, 0.93, addNoise: true);
        var noisyMatch = TempoWarpedChromaSubsequenceMatcher.Match(
            Encode(new[] { 1,4,7,2,9,5,11,3 }, 4), noisy,
            new TempoWarpedChromaSubsequenceMatcher.Options(
                MinimumScore: 0.94, MinimumMargin: 0.04, MinimumPathFrames: 8));
        Check(noisyMatch.Status == TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched,
            "14B.2-H tolera contaminação cromática leve");

        var localShift = Encode(new[] { 6,0,1,4,7,2,9,5,11,3,8 }, 4,
            localShiftStart: 4, localPitchShift: 3);
        var localShiftMatch = TempoWarpedChromaSubsequenceMatcher.Match(
            Encode(new[] { 1,4,7,2,9,5,11,3 }, 4), localShift,
            new TempoWarpedChromaSubsequenceMatcher.Options(
                MinimumScore: 0.90, MinimumMargin: 0.04, MinimumPathFrames: 8));
        Check(localShiftMatch.Status != TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched,
            "14B.2-H rejeita mudança tonal local como se fosse transposição global");

        var silent = Encode(new[] { 6,0,1,4,7,2,9,5,11,3,8 }, 4, silenceAtFrame: 12);
        var silentResult = TempoWarpedChromaSubsequenceMatcher.Match(reference, silent);
        Check(silentResult.Status == TempoWarpedChromaSubsequenceMatcher.MatchStatus.Abstain &&
              silentResult.ReasonCode.Contains("low_energy_frame", StringComparison.Ordinal),
            "14B.2-H abstém diante de lacuna silenciosa na evidência");

        var temporalReference = reference.Select(frame =>
            new TemporalChromaFrame(frame.TimeSeconds, frame.TimeSeconds + 0.25, frame.Values)).ToArray();
        var temporalPlayback = playback.Select(frame =>
            new TemporalChromaFrame(frame.TimeSeconds, frame.TimeSeconds + 0.25, frame.Values)).ToArray();
        var temporalMatch = TempoWarpedChromaSubsequenceMatcher.MatchTemporal(
            temporalReference, temporalPlayback, options);
        Check(temporalMatch.Status == TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched,
            "14B.2 consome frames temporais extraídos sem mudar o contrato de cues");

        var invalid = reference.Select((frame,index) => index == 0
            ? frame with { Values = Enumerable.Repeat(double.NaN, 12).ToArray() } : frame).ToArray();
        Check(TempoWarpedChromaSubsequenceMatcher.Match(invalid, playback).ReasonCode
              .Contains("value_invalid", StringComparison.Ordinal),
            "14B.2 rejeita cromas não finitos");
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var cancellationObserved = false;
        try { TempoWarpedChromaSubsequenceMatcher.Match(reference, playback, options, cancelled.Token); }
        catch (OperationCanceledException) { cancellationObserved = true; }
        Check(cancellationObserved, "14B.2 respeita cancelamento durante alinhamento");
    }

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] Encode(
        int[] sequence, int framesPerChord, double timeScale = 1d, int pitchShift = 0,
        bool addNoise = false, int localShiftStart = -1, int localPitchShift = 0, int silenceAtFrame = -1)
    {
        var frames = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        var time = 0d;
        for (var frame = 0; frame < sequence.Length * framesPerChord; frame++)
        {
            var chord = frame / framesPerChord;
            var values = new double[12];
            if (frame != silenceAtFrame)
            {
                if (addNoise)
                    for (var pitch = 0; pitch < 12; pitch++)
                        values[pitch] = 0.0125d + ((pitch * 17 + frame * 13) % 7) * 0.0005d;
                var local = chord >= localShiftStart && localShiftStart >= 0 ? localPitchShift : pitchShift;
                values[(sequence[chord] + local) % 12] += 1d;
            }
            if (frame > 0) time += timeScale * (0.35d + (frame % 5) * 0.025d);
            frames.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(time, values));
        }
        return frames.ToArray();
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("Falha: " + name);
        Console.WriteLine("OK: " + name);
    }
}
