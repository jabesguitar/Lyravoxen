using System.Text;
using Lyravoxen.Services;

if (args.Length == 2 && args[0] == "--public-pair")
{
    PublicPairDiagnostic.Run(args[1]);
    return;
}

if (args.Length == 2 && args[0] == "--gospel-real-pair")
{
    GospelRealPairDiagnostic.Run(args[1]);
    return;
}

if (args.Length == 2 && args[0] == "--gospel-ptbr-pair")
{
    GospelPtbrPairDiagnostic.Run(args[1]);
    return;
}

PublicPairDiagnostic.SelfTest();
GlobalChromaClockRegression.Run();
ChromaRotationArithmeticRegression.Run();
ChromaTests.Run();
MapperTests.Run();
AudioExtractionTests.Run();
PlaybackReferenceAlignmentTests.Run();
GlobalGuideAlignmentTests.Run();
GlobalGuideFallbackWiringTests.Run();
IncrementalVocalPlaybackSessionTests.Run();
VocalReferenceSegmentBuilderTests.Run();
IncrementalVocalPlaybackGuardRegressionTests.Run();
VocalReferenceSegmentBoundaryRegressionTests.Run();
PlaybackReferenceMapperBoundaryContractRegressionTests.Run();
AcousticAnchorEvidenceContractTests.Run();
Console.WriteLine("OK: suíte de alinhamento cromático, mapa vocal→instrumental e extração WAV concluída.");

internal static class ChromaTests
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
            "14.3B localiza sequência dentro do playback e mantém revisão");
        var overlapping = ChromaSubsequenceAligner.Align(reference, playback, 0.75, 0.25, 6);
        Check(overlapping.IsComparable && overlapping.Best?.PlaybackStartIndex == 6 &&
              overlapping.Margin >= 0.25 && (overlapping.RunnerUpSimilarity ?? 0) < 0.75,
            "14.3B agrupa janelas sobrepostas da mesma ocorrência");
        for (var semitoneShift = 0; semitoneShift < 12; semitoneShift++)
        {
            var transposed = ChromaSubsequenceAligner.Align(reference,
                playback.Select(f => f with { Values = Rotate(f.Values, semitoneShift) }).ToArray(), 0.75, 0.05, 6);
            var expectedSemitones = (12 - semitoneShift) % 12;
            Check(transposed.IsComparable && transposed.Best?.PlaybackStartIndex == 6 &&
                  transposed.Best.TranspositionSemitones == expectedSemitones,
                "T4 reconhece a transposição de " + semitoneShift + " semitons sem alterar a posição temporal");
        }
        var duplicateStart = playback[^1].StartSeconds + 0.25;
        var duplicateTail = playback.Skip(6).Take(12).Select((frame, index) =>
            frame with { StartSeconds = duplicateStart + index * 0.25, EndSeconds = duplicateStart + index * 0.25 + 0.20 });
        var ambiguous = ChromaSubsequenceAligner.Align(reference, playback.Concat(duplicateTail).ToArray(), 0.75, 0.10, 6);
        Check(!ambiguous.IsComparable && ambiguous.ReasonCode == "subsequence_candidates_too_close",
            "14.3B abstém quando duas ocorrências distintas igualmente fortes disputam top-1");
        var silence = Enumerable.Range(0, 14).Select(i => Frame(i, new double[12])).ToArray();
        Check(!ChromaSubsequenceAligner.Align(reference, silence, 0.5, 0.05, 6).IsComparable,
            "14.3B rejeita silêncio");
        var malformed = new[] { new TemporalChromaFrame(0, 0.2, new double[11]) };
        Check(!ChromaSubsequenceAligner.Align(malformed, playback).IsComparable,
            "14.3B rejeita dimensão inválida");
        var oversizedReference = Enumerable.Range(0,
            ChromaSubsequenceAligner.MaximumReferenceFrames + 1)
            .Select(i => Frame(i, Pattern(i))).ToArray();
        var oversizedReferenceResult = ChromaSubsequenceAligner.Align(
            oversizedReference, playback, 0.75, 0.05, 6);
        Check(!oversizedReferenceResult.IsComparable &&
              oversizedReferenceResult.ReasonCode == "reference_sequence_frame_limit_exceeded",
            "14M.4 legacy chroma matcher rejects oversized reference sequences before frame allocation");
        var oversizedPlayback = Enumerable.Range(0,
            ChromaSubsequenceAligner.MaximumPlaybackFrames + 1)
            .Select(i => Frame(i, Distractor(i))).ToArray();
        var oversizedPlaybackResult = ChromaSubsequenceAligner.Align(
            reference, oversizedPlayback, 0.75, 0.05, 6);
        Check(!oversizedPlaybackResult.IsComparable &&
              oversizedPlaybackResult.ReasonCode == "sequence_frame_limit_exceeded",
            "14M.4 legacy chroma matcher rejects oversized playback before enumeration");
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var cancellationObserved = false;
        try
        {
            ChromaSubsequenceAligner.Align(
                reference, playback, 0.75, 0.05, 6, 0, null, cancelled.Token);
        }
        catch (OperationCanceledException)
        {
            cancellationObserved = true;
        }
        Check(cancellationObserved,
            "14M.4 legacy chroma matcher propagates caller cancellation");

        var budgetReference = Enumerable.Range(0, ChromaSubsequenceAligner.MaximumReferenceFrames)
            .Select(i => Frame(i, Pattern(i))).ToArray();
        var broadPlayback = Enumerable.Range(0, 2000)
            .Select(i => Frame(i, Distractor(i))).ToArray();
        var broadWindow = ChromaSubsequenceAligner.Align(
            budgetReference, broadPlayback, 0.75, 0.05, 6);
        Check(!broadWindow.IsComparable &&
              broadWindow.ReasonCode == "similarity_operation_budget_exceeded",
            "14M.5 legacy chroma matcher abstains before scoring beyond its feature-operation budget");

        const int knownStart = 700;
        var boundedPlayback = Enumerable.Range(0, 2000)
            .Select(i => Frame(i, i >= knownStart && i < knownStart + budgetReference.Length
                ? Pattern(i - knownStart)
                : Distractor(i))).ToArray();
        var boundedWindow = ChromaSubsequenceAligner.Align(
            budgetReference, boundedPlayback, 0.75, 0.05, 6,
            knownStart * 0.25, knownStart * 0.25);
        Check(boundedWindow.IsComparable && boundedWindow.Best?.PlaybackStartIndex == knownStart,
            "14M.5 a narrow explicit search window stays within budget and preserves the exact match");

        var shortReference = Enumerable.Range(0, 6).Select(i => Frame(i, Pattern(i))).ToArray();
        var longPlayback = Enumerable.Range(0, ChromaSubsequenceAligner.MaximumPlaybackFrames)
            .Select(i => Frame(i, Distractor(i))).ToArray();
        var candidateBudget = ChromaSubsequenceAligner.Align(
            shortReference, longPlayback, 0.75, 0.05, 6);
        Check(!candidateBudget.IsComparable &&
              candidateBudget.ReasonCode == "subsequence_candidate_budget_exceeded",
            "14M.5 legacy chroma matcher enforces its candidate allocation budget before scoring");

        var separatePeaksPlayback = Enumerable.Range(0, 100)
            .Select(i => Frame(i, i >= 12 && i < 24 ? Pattern(i - 12) : Distractor(i)))
            .Concat(Enumerable.Range(100, 100)
                .Select(i => Frame(i, i >= 112 && i < 124 ? Pattern(i - 112) : Distractor(i))))
            .ToArray();
        var separatePeaks = ChromaSubsequenceAligner.Align(
            reference, separatePeaksPlayback, 0.75, 0.05, 6);
        Check(!separatePeaks.IsComparable &&
              separatePeaks.ReasonCode == "subsequence_candidates_too_close",
            "14M.6 legacy chroma matcher preserves ambiguity for separate repeated occurrences");

        var irregularDurationPlayback = Enumerable.Range(0, 90)
            .Select(i => new TemporalChromaFrame(
                i * 0.25,
                i * 0.25 + 0.2 + i * 0.02 + (i % 3) * 0.005,
                i >= 8 && i < 20 ? Pattern(i - 8) : Distractor(i)))
            .ToArray();
        AssertMatchesGreedyOracle(reference, irregularDurationPlayback,
            "14M.6 irregular frame durations");

        var prolongedOverlapPlayback = Enumerable.Range(0, 180)
            .Select(i => new TemporalChromaFrame(
                i * 0.25,
                i * 0.25 + 0.2 + i * 0.18,
                (i >= 12 && i < 24 ? Pattern(i - 12) :
                 i >= 96 && i < 108 ? Pattern(i - 96) : Distractor(i))))
            .ToArray();
        AssertMatchesGreedyOracle(reference, prolongedOverlapPlayback,
            "14M.6 prolonged temporal overlap");
    }

    private static TemporalChromaFrame Frame(int i, double[] v) => new(i * 0.25, i * 0.25 + 0.20, v);

    private static void AssertMatchesGreedyOracle(
        IReadOnlyList<TemporalChromaFrame> reference,
        IReadOnlyList<TemporalChromaFrame> playback,
        string scenario)
    {
        var ranked = new List<SubsequenceMatchCandidate>();
        var normalizedReference = reference.Select(NormalizeForOracle).ToArray();
        var normalizedPlayback = playback.Select(NormalizeForOracle).ToArray();
        for (var shift = 0; shift < 12; shift++)
        for (var start = 0; start <= playback.Count - reference.Count; start++)
        {
            var total = 0d;
            for (var i = 0; i < reference.Count; i++)
            {
                var left = normalizedReference[i];
                var right = normalizedPlayback[start + i];
                var dot = 0d;
                for (var pitch = 0; pitch < 12; pitch++)
                    dot += left[pitch] * right[(pitch + shift) % 12];
                total += Math.Clamp(dot, 0d, 1d);
            }

            ranked.Add(new SubsequenceMatchCandidate(
                0, reference.Count - 1, start, start + reference.Count - 1,
                total / reference.Count, 1d, shift,
                playback[start].StartSeconds,
                playback[start + reference.Count - 1].EndSeconds));
        }

        ranked = ranked.OrderByDescending(candidate => candidate.Similarity)
            .ThenByDescending(candidate => candidate.Coverage)
            .ThenBy(candidate => candidate.PlaybackStartIndex)
            .ThenBy(candidate => candidate.TranspositionSemitones)
            .ToList();
        var greedyPeaks = new List<SubsequenceMatchCandidate>();
        foreach (var candidate in ranked)
        {
            if (greedyPeaks.All(peak => OverlapRatio(candidate, peak) < 0.74))
                greedyPeaks.Add(candidate);
        }

        var expectedBest = greedyPeaks[0];
        var expectedRunnerUp = greedyPeaks.Skip(1).FirstOrDefault()?.Similarity ?? 0d;
        var expectedMargin = Math.Max(0d, expectedBest.Similarity - expectedRunnerUp);
        var actual = ChromaSubsequenceAligner.Align(reference, playback, 0, 0, 6);
        Check(actual.IsComparable &&
              actual.Best?.PlaybackStartIndex == expectedBest.PlaybackStartIndex &&
              actual.Best.TranspositionSemitones == expectedBest.TranspositionSemitones &&
              Math.Abs(actual.Best.Similarity - expectedBest.Similarity) < 1e-12 &&
              Math.Abs((actual.RunnerUpSimilarity ?? 0d) - expectedRunnerUp) < 1e-12 &&
              Math.Abs(actual.Margin - expectedMargin) < 1e-12,
            scenario + " matches the previous greedy best/runner-up/margin oracle");
    }

    private static double[] NormalizeForOracle(TemporalChromaFrame frame)
    {
        var norm = 0d;
        for (var pitch = 0; pitch < 12; pitch++)
            norm += frame.Values[pitch] * frame.Values[pitch];
        var inverseNorm = 1d / Math.Sqrt(norm);
        return frame.Values.Select(value => value * inverseNorm).ToArray();
    }

    private static double OverlapRatio(
        SubsequenceMatchCandidate left, SubsequenceMatchCandidate right)
    {
        var intersection = Math.Max(0d,
            Math.Min(left.PlaybackEndSeconds, right.PlaybackEndSeconds) -
            Math.Max(left.PlaybackStartSeconds, right.PlaybackStartSeconds));
        var shorterDuration = Math.Min(
            left.PlaybackEndSeconds - left.PlaybackStartSeconds,
            right.PlaybackEndSeconds - right.PlaybackStartSeconds);
        return shorterDuration <= 0 ? 0d : intersection / shorterDuration;
    }

    private static double[] Pattern(int i)
    {
        var values = new double[12]; values[i % 12] = 0.9; values[(i * 5 + 3) % 12] = 0.3; return Normalize(values);
    }
    private static double[] Distractor(int i)
    {
        var values = new double[12]; values[(i * 7 + 2) % 12] = 1; values[(i * 3 + 9) % 12] = 0.2; return Normalize(values);
    }
    private static double[] Rotate(IReadOnlyList<double> v, int shift) => Enumerable.Range(0, 12).Select(i => v[(i + shift) % 12]).ToArray();
    private static double[] Normalize(double[] values) { var n = Math.Sqrt(values.Sum(x => x * x)); return values.Select(x => x / n).ToArray(); }
    private static void Check(bool condition, string message) { if (!condition) throw new Exception("Falha: " + message); Console.WriteLine("OK: " + message); }
}

internal static class MapperTests
{
    public static void Run()
    {
        var map = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 5.7, "verse", "verse-1"),
            new PlaybackReferenceAnchor(10, 11.0, "chorus", "chorus-1"),
            new PlaybackReferenceAnchor(15, 16.3, "chorus", "chorus-1")
        });
        Check(map.IsComparable && map.NeedsReview && map.Anchors.Count == 4, "14.3A constrói mapa diagnóstico monotônico");
        Check(PlaybackReferenceMapper.TryMapPlaybackSeconds(map, 12.5, out var mapped) && Math.Abs(mapped - 13.65) < 0.001,
            "14.3C interpola tempo vocal para playback");
        Check(!PlaybackReferenceMapper.TryMapPlaybackSeconds(map, -0.1, out _) &&
              !PlaybackReferenceMapper.TryMapPlaybackSeconds(map, 15.1, out _), "14.3C proíbe extrapolação");
        var reentry = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 5.7, "verse", "verse-1"),
            new PlaybackReferenceAnchor(10, 11, "chorus", "chorus-1"),
            new PlaybackReferenceAnchor(15, 16.3, "verse", "verse-1")
        });
        Check(!reentry.IsComparable && reentry.ReasonCode == "occurrence_reappears_after_later_occurrence",
            "14.3A rejeita reentrada de identidade de ocorrência");
        var conflict = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "occurrence-1"),
            new PlaybackReferenceAnchor(5, 5.7, "chorus", "occurrence-1"),
            new PlaybackReferenceAnchor(10, 11, "bridge", "occurrence-2"),
            new PlaybackReferenceAnchor(15, 16.3, "bridge", "occurrence-2")
        });
        Check(!conflict.IsComparable && conflict.ReasonCode == "occurrence_section_identity_conflict",
            "14.3A rejeita identidade de seção contraditória");
        var backwards = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 5.7, "verse", "verse-1"),
            new PlaybackReferenceAnchor(10, 5.6, "chorus", "chorus-1"),
            new PlaybackReferenceAnchor(15, 16.3, "chorus", "chorus-1")
        });
        Check(!backwards.IsComparable && backwards.ReasonCode == "non_monotonic_or_discontinuous_path",
            "14.3A rejeita retrocesso no playback");
    }
    private static void Check(bool condition, string message) { if (!condition) throw new Exception("Falha: " + message); Console.WriteLine("OK: " + message); }
}

internal static class AudioExtractionTests
{
    public static void Run()
    {
        var audioPath = Path.Combine(Path.GetTempPath(), "lyravoxen-chroma-" + Guid.NewGuid().ToString("N") + ".wav");
        var silencePath = Path.Combine(Path.GetTempPath(), "lyravoxen-silence-" + Guid.NewGuid().ToString("N") + ".wav");
        var phaseInvertedPath = Path.Combine(Path.GetTempPath(), "lyravoxen-phase-inverted-" + Guid.NewGuid().ToString("N") + ".wav");
        var oddChannelPath = Path.Combine(Path.GetTempPath(), "lyravoxen-odd-channels-" + Guid.NewGuid().ToString("N") + ".wav");
        try
        {
            WritePcmWave(audioPath, false);
            var frames = LocalAudioFingerprintService.ExtractTemporalChromaFrames(audioPath, 0.25);
            Check(frames.Count >= 20, "14.3B decodifica WAV PCM e extrai frames temporais");
            Check(frames.All(f => f.Values.Count == 12 && f.Values.All(v => double.IsFinite(v) && v >= 0)) &&
                  frames.Zip(frames.Skip(1)).All(p => p.First.StartSeconds < p.Second.StartSeconds && p.First.EndSeconds < p.Second.EndSeconds),
                "14.3B preserva timestamps monotônicos e cromagramas válidos");
            Check(frames.Any(f => Math.Sqrt(f.Values.Sum(v => v * v)) > 0.9), "14.3B extrai cromagrama não nulo de sinal sintético");
            using var cancelledExtraction = new CancellationTokenSource();
            cancelledExtraction.Cancel();
            var cancellationPropagated = false;
            try
            {
                LocalAudioFingerprintService.ExtractTemporalChromaFrames(
                    audioPath, cancellationToken: cancelledExtraction.Token);
            }
            catch (OperationCanceledException) { cancellationPropagated = true; }
            Check(cancellationPropagated,
                "14F extrator temporal propaga cancelamento do chamador antes de decodificar");
            WritePcmWave(silencePath, true);
            var silent = LocalAudioFingerprintService.ExtractTemporalChromaFrames(silencePath, 0.25);
            Check(silent.Count >= 20 && silent.All(f => f.Values.All(v => v == 0)), "14.3B representa silêncio como vetor nulo");

            WritePcmWave(phaseInvertedPath, false, channels: 2, antiPhase: true);
            var phaseInverted = LocalAudioFingerprintService.ExtractTemporalChromaFrames(phaseInvertedPath, 0.25);
            Check(phaseInverted.Count >= 20 && phaseInverted.Any(frame => frame.Values.Sum(value => value) > 0.9),
                "14B.1 preserves chroma from stereo audio whose left/right waveforms are phase-inverted");

            WritePcmWave(oddChannelPath, false, channels: 3, antiPhase: true);
            var oddChannels = LocalAudioFingerprintService.ExtractTemporalChromaFrames(oddChannelPath, 0.25);
            Check(oddChannels.Count >= 20 && oddChannels.Zip(oddChannels.Skip(1))
                    .All(pair => pair.First.StartSeconds < pair.Second.StartSeconds && pair.First.EndSeconds < pair.Second.EndSeconds),
                "14B.1 preserves interleaved sample alignment for odd multichannel layouts");

            var frameLimitRejected = false;
            try
            {
                LocalAudioFingerprintService.ExtractTemporalChromaFrames(audioPath, 0.25, maximumFrames: 4);
            }
            catch (InvalidDataException) { frameLimitRejected = true; }
            Check(frameLimitRejected,
                "14B.1.2 enforces the temporal frame budget before allocating the first frame beyond the configured maximum");
        }
        finally
        {
            try { if (File.Exists(audioPath)) File.Delete(audioPath); } catch { }
            try { if (File.Exists(silencePath)) File.Delete(silencePath); } catch { }
            try { if (File.Exists(phaseInvertedPath)) File.Delete(phaseInvertedPath); } catch { }
            try { if (File.Exists(oddChannelPath)) File.Delete(oddChannelPath); } catch { }
        }
    }
    private static void WritePcmWave(string path, bool silence, int channels = 1, bool antiPhase = false)
    {
        const int rate = 22050, seconds = 6;
        const short bits = 16;
        var count = rate * seconds;
        var dataBytes = count * channels * bits / 8;
        var frequencies = new[] { 220d, 261.63d, 329.63d, 392d };
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + dataBytes);
        writer.Write(Encoding.ASCII.GetBytes("WAVE")); writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16); writer.Write((short)1); writer.Write((short)channels); writer.Write(rate);
        writer.Write(rate * channels * bits / 8); writer.Write((short)(channels * bits / 8)); writer.Write(bits);
        writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(dataBytes);
        for (var i = 0; i < count; i++)
        {
            var time = i / (double)rate;
            var frequency = frequencies[Math.Min(3, (int)(time / 1.5))];
            var sample = silence ? 0d : 0.45d * Math.Sin(2d * Math.PI * frequency * time);
            for (var channel = 0; channel < channels; channel++)
            {
                var channelSample = antiPhase && channel % 2 == 1 ? -sample : sample;
                writer.Write((short)Math.Clamp((int)Math.Round(channelSample * short.MaxValue),
                    short.MinValue, short.MaxValue));
            }
        }
    }
    private static void Check(bool condition, string message) { if (!condition) throw new Exception("Falha: " + message); Console.WriteLine("OK: " + message); }
}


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

        // A vocal phrase can have a short breath while the accompaniment continues.
        // This controlled test uses generated chroma, not human recordings.
        var restReference = Enumerable.Range(0, 12).Select(i =>
            new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(i * .25,
                i == 5 ? new double[12] : PatternA(i))).ToArray();
        var restPlayback = Enumerable.Range(0, 12).Select(i =>
            new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(i * .25, PatternA(i))).ToArray();
        var restOptions = new TempoWarpedChromaSubsequenceMatcher.Options(
            MinimumScore: .8, MinimumMargin: 0, MinimumPathFrames: 6,
            MinimumPlaybackStartSeconds: 0, MaximumPlaybackStartSeconds: 0,
            AllowBoundedReferenceRests: true);
        var withRest = TempoWarpedChromaSubsequenceMatcher.Match(restReference, restPlayback, restOptions);
        Check(withRest.IsCandidate && withRest.Score <= 11d / 12d + 1e-9 &&
              withRest.Path.Any(point => point.ReferenceIndex == 5),
            "bounded vocal breath retains clock and full cost, instead of abandoning entire phrase");
        Check(TempoWarpedChromaSubsequenceMatcher.Match(restReference, restPlayback,
                  restOptions with { AllowBoundedReferenceRests = false }).ReasonCode == "reference_low_energy_frame",
            "strict caller keeps previous no-silence behavior");
        var silentBoundary = restReference.Select((frame, i) =>
            i == 0 ? frame with { Values = new double[12] } : frame).ToArray();
        var sparseReference = restReference.Select((frame, i) =>
            i is >= 3 and <= 6 ? frame with { Values = new double[12] } : frame).ToArray();
        Check(!TempoWarpedChromaSubsequenceMatcher.Match(silentBoundary, restPlayback, restOptions).IsCandidate &&
              !TempoWarpedChromaSubsequenceMatcher.Match(sparseReference, restPlayback, restOptions).IsCandidate &&
              !TempoWarpedChromaSubsequenceMatcher.Match(restReference, restPlayback,
                  restOptions with { MinimumScore = .98 }).IsCandidate,
            "silent boundaries, sparse vocal evidence and strict score remain blocked");
        var wrappedRest = ChromaSubsequenceAligner.AlignTempoWarped(
            restReference.Select(f => new TemporalChromaFrame(f.TimeSeconds, f.TimeSeconds + .2, f.Values)).ToArray(),
            restPlayback.Select(f => new TemporalChromaFrame(f.TimeSeconds, f.TimeSeconds + .2, f.Values)).ToArray(),
            .8, 0, 6, 0, 0);
        Check(wrappedRest.IsComparable && wrappedRest.NeedsReview,
            "shared playback matcher enables bounded breath handling without production approval");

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
              Math.Abs(constrained.Segments[0].PlaybackStartSeconds.GetValueOrDefault() - 4.0) < 0.001,
            "14.3D janela explícita desambigua repetição e preserva sequência monotônica");

        var repeatedIdentity = PlaybackReferenceAlignmentService.AlignSegments(reference,
            new CountOnlyReadOnlyList<TemporalChromaFrame>(playback.Length),
            new[] { segments[0], segments[1] with { OccurrenceId = segments[0].OccurrenceId } });
        Check(!repeatedIdentity.IsComparable && repeatedIdentity.Segments.Count == 0 &&
              repeatedIdentity.ReasonCode == "duplicate_reference_occurrence_identity",
            "duplicate occurrence identities abstain before touching playback features");

        var unordered = PlaybackReferenceAlignmentService.AlignSegments(reference, playback,
            new[] { segments[1], segments[0] });
        Check(!unordered.IsComparable && unordered.ReasonCode == "non_monotonic_reference_segments",
            "14.3D rejeita segmentos de referência fora de ordem");

        var invalidReferenceSequences = new (TemporalChromaFrame[] Frames, string Label)[]
        {
            (new[]
            {
                new TemporalChromaFrame(0, 0.50, PatternA(0)),
                new TemporalChromaFrame(0, 0.65, PatternA(1)),
                new TemporalChromaFrame(0.50, 0.70, PatternA(2))
            }, "duplicate start timestamp"),
            (new[]
            {
                new TemporalChromaFrame(0, 0.50, PatternA(0)),
                new TemporalChromaFrame(0.25, 0.40, PatternA(1)),
                new TemporalChromaFrame(0.50, 0.70, PatternA(2))
            }, "decreasing end timestamp"),
            (new[]
            {
                new TemporalChromaFrame(double.NaN, 0.20, PatternA(0)),
                new TemporalChromaFrame(0.25, 0.45, PatternA(1)),
                new TemporalChromaFrame(0.50, 0.70, PatternA(2))
            }, "non-finite start timestamp"),
            (new TemporalChromaFrame[]
            {
                Frame(0, PatternA(0)),
                null!,
                Frame(2, PatternA(2))
            }, "null frame")
        };
        foreach (var invalidSequence in invalidReferenceSequences)
        {
            var invalidTimeline = PlaybackReferenceAlignmentService.AlignSegments(
                invalidSequence.Frames, playback, segments);
            Check(!invalidTimeline.IsComparable &&
                  invalidTimeline.ReasonCode == "invalid_reference_frame_sequence",
                $"14F.15 rejects invalid vocal frame timeline: {invalidSequence.Label}");
        }

        var oversizedSegments = new CountOnlyReadOnlyList<VocalReferenceSegment>(
            PlaybackReferenceAlignmentService.MaxReferenceSegments + 1);
        var oversizedSegmentsResult = PlaybackReferenceAlignmentService.AlignSegments(
            reference, playback, oversizedSegments);
        Check(!oversizedSegmentsResult.IsComparable &&
              oversizedSegmentsResult.ReasonCode == "reference_segment_count_out_of_range",
            "14F.11 rejects excessive segment count using Count without enumerating the segment list");

        using var sliceCancellation = new CancellationTokenSource();
        var cancellingReference = new CancellingReadOnlyList<TemporalChromaFrame>(
            reference, sliceCancellation, cancelAtIndex: 1);
        var sliceCancellationObserved = false;
        try
        {
            PlaybackReferenceAlignmentService.AlignSegments(
                cancellingReference, playback, segments, cancellationToken: sliceCancellation.Token);
        }
        catch (OperationCanceledException) { sliceCancellationObserved = true; }
        Check(sliceCancellationObserved && cancellingReference.ReadCount < cancellingReference.Count,
            "14F.11 observes cancellation while collecting a bounded vocal segment slice");

        var oversizedPlayback = new CountOnlyReadOnlyList<TemporalChromaFrame>(
            TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames + 1);
        var oversizedPlaybackResult = PlaybackReferenceAlignmentService.AlignSegments(
            reference, oversizedPlayback, segments);
        Check(!oversizedPlaybackResult.IsComparable &&
              oversizedPlaybackResult.ReasonCode == "sequence_frame_limit_exceeded",
            "14F.10 rejects oversized playback by Count without enumerating or indexing the sequence");

        var oversizedReferenceSequence = new CountOnlyReadOnlyList<TemporalChromaFrame>(
            TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames + 1);
        var oversizedReferenceSequenceResult = PlaybackReferenceAlignmentService.AlignSegments(
            oversizedReferenceSequence, playback, segments);
        Check(!oversizedReferenceSequenceResult.IsComparable &&
              oversizedReferenceSequenceResult.ReasonCode == "reference_sequence_frame_limit_exceeded",
            "14F.13 rejects oversized vocal reference sequences by Count without enumerating or indexing");

        var largeReferenceFrames = Enumerable.Range(0, 24000)
            .Select(i => Frame(i, i is >= 1000 and < 1006
                ? PatternA(i - 1000)
                : i is >= 10000 and < 10006
                    ? PatternB(i - 10000)
                    : Distractor(i)))
            .ToArray();
        var countedReferenceFrames = new CountingReadOnlyList<TemporalChromaFrame>(largeReferenceFrames);
        var distantSegments = new[]
        {
            new VocalReferenceSegment("verse", "verse-large", 250, 251.5),
            new VocalReferenceSegment("chorus", "chorus-large", 2500, 2501.5)
        };
        var indexedAlignment = PlaybackReferenceAlignmentService.AlignSegments(
            countedReferenceFrames, playback, distantSegments,
            minimumSimilarity: 0.78, minimumMargin: 0.10,
            minimumReferenceFrames: 6, maximumAnchorGapSeconds: 3000);
        var binarySearchReadBudget = largeReferenceFrames.Length +
            (4 * (int)Math.Ceiling(Math.Log2(largeReferenceFrames.Length + 1)) * distantSegments.Length) +
            (6 * distantSegments.Length) + 16;
        Check(indexedAlignment.Segments.Count == 2 &&
              indexedAlignment.Segments.All(x => x.IsComparable) &&
              countedReferenceFrames.ReadCount <= binarySearchReadBudget,
            "14F.14 bounds reference reads to one timeline validation plus logarithmic section lookups and bounded slices");

        var oversizedReference = Enumerable.Range(0,
            TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames + 1)
            .Select(i => Frame(i, PatternA(i))).ToArray();
        var oversizedReferenceSegments = new[]
        {
            new VocalReferenceSegment("verse", "verse-1", 0, 129),
            new VocalReferenceSegment("chorus", "chorus-1", 130, 132)
        };
        var oversizedReferenceResult = PlaybackReferenceAlignmentService.AlignSegments(
            oversizedReference, playback, oversizedReferenceSegments);
        Check(!oversizedReferenceResult.IsComparable &&
              oversizedReferenceResult.ReasonCode == "segment_alignment_abstained" &&
              oversizedReferenceResult.Segments.Single().ReasonCode == "reference_segment_frame_limit_exceeded",
            "14F.10 caps each vocal segment slice at 512 frames and abstains with a stable diagnostic");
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
            for (var i = 0; i < 8; i++) frames.Add(Frame(48 + i, PatternA(i)));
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

    private sealed class CountOnlyReadOnlyList<T>(int count) : IReadOnlyList<T>
    {
        public int Count { get; } = count;
        public T this[int index] => throw new InvalidOperationException("Sequence must not be indexed.");
        public IEnumerator<T> GetEnumerator() =>
            throw new InvalidOperationException("Sequence must not be enumerated.");
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class CountingReadOnlyList<T>(IReadOnlyList<T> items) : IReadOnlyList<T>
    {
        public int Count => items.Count;
        public int ReadCount { get; private set; }
        public T this[int index]
        {
            get
            {
                ReadCount++;
                return items[index];
            }
        }
        public IEnumerator<T> GetEnumerator()
        {
            for (var i = 0; i < Count; i++)
                yield return this[i];
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class CancellingReadOnlyList<T>(
        IReadOnlyList<T> items, CancellationTokenSource cancellation, int cancelAtIndex) : IReadOnlyList<T>
    {
        public int Count => items.Count;
        public int ReadCount { get; private set; }
        public T this[int index]
        {
            get
            {
                ReadCount++;
                if (index == cancelAtIndex) cancellation.Cancel();
                return items[index];
            }
        }
        public IEnumerator<T> GetEnumerator()
        {
            for (var i = 0; i < items.Count; i++)
                yield return this[i];
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}


// Valid PCM containers for tests with an injected, synthetic frame extractor.
// These bytes exercise physical file guards, not real musical alignment.
internal static class IncrementalPcmFixture
{
    public static byte[] Create(byte sample) =>
    [
        0x52, 0x49, 0x46, 0x46, 0x26, 0x00, 0x00, 0x00,
        0x57, 0x41, 0x56, 0x45, 0x66, 0x6D, 0x74, 0x20,
        0x10, 0x00, 0x00, 0x00, 0x01, 0x00, 0x01, 0x00,
        0x40, 0x1F, 0x00, 0x00, 0x40, 0x1F, 0x00, 0x00,
        0x01, 0x00, 0x08, 0x00, 0x64, 0x61, 0x74, 0x61,
        0x01, 0x00, 0x00, 0x00, sample, 0x00
    ];
}

internal static class IncrementalVocalPlaybackSessionTests
{
    public static void Run()
    {
        var vocal = Enumerable.Range(0, 8).Select(i => Frame(i, PatternA(i)))
            .Concat(Enumerable.Range(0, 8).Select(i => Frame(i + 12, PatternB(i))))
            .ToArray();
        var playback = BuildPlayback();
        var vocalProvenance = VocalPlaybackIncrementalSessionOrchestrator.ComputeSequenceProvenance(vocal);
        var playbackProvenance = VocalPlaybackIncrementalSessionOrchestrator.ComputeSequenceProvenance(playback);
        var vocalBytes = IncrementalPcmFixture.Create(0x40);
        var playbackBytes = IncrementalPcmFixture.Create(0xC0);
        var binding = new AiSyncIncrementalSessionContract.SourceBinding(
            "vocal-source", "playback-source", "track-14f1", "lyrics-rev-1", "cancel-gen-1",
            vocalProvenance, playbackProvenance)
        {
            VocalAudioSha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                vocalBytes)).ToLowerInvariant(),
            PlaybackAudioSha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                playbackBytes)).ToLowerInvariant()
        };
        var session = new AiSyncIncrementalSessionContract.Session(
            "session-14f1", "playback-14f1", 1, AiSyncIncrementalSessionContract.State.Queued, 0, 0)
        { Binding = binding };
        var segments = new[]
        {
            new VocalReferenceSegment("verse", "verse-1", 0, 2),
            new VocalReferenceSegment("chorus", "chorus-1", 3, 5)
        };
        var vocalPath = Path.Combine(Path.GetTempPath(), "lyravoxen-vocal-" + Guid.NewGuid().ToString("N") + ".wav");
        var playbackPath = Path.Combine(Path.GetTempPath(), "lyravoxen-playback-" + Guid.NewGuid().ToString("N") + ".wav");
        try
        {
            File.WriteAllBytes(vocalPath, vocalBytes);
            File.WriteAllBytes(playbackPath, playbackBytes);
            var orchestrator = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
            {
                token.ThrowIfCancellationRequested();
                IReadOnlyList<TemporalChromaFrame> extracted = path == vocalPath ? vocal : playback;
                return Task.FromResult(extracted);
            });
            var result = orchestrator.AlignAsync(session, 1, "playback-14f1", "track-14f1",
                "lyrics-rev-1", "cancel-gen-1", "vocal-source", "playback-source",
                vocalPath, playbackPath, segments).GetAwaiter().GetResult();
            Check(result.Session.CurrentState == AiSyncIncrementalSessionContract.State.Ready &&
                  result.IsComparable && result.NeedsReview && result.Map is { IsComparable: true, NeedsReview: true } &&
                  result.CandidateEvidence is { IsComparable: true, NeedsReview: true, Candidates.Count: >= 4 } &&
                  result.CandidateEvidence?.EvidenceArtifactSha256.Length == 64 &&
                  result.ReasonCode == "candidate_ready_requires_human_review",
                "14F.1 incremental orchestrator now emits the existing unsigned acoustic evidence artifact and keeps human review");

            var extractionCalls = 0;
            var boundedInputOrchestrator = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
            {
                extractionCalls++;
                return Task.FromResult<IReadOnlyList<TemporalChromaFrame>>(vocal);
            });
            var oversizedSegments = new CountOnlySegments(
                PlaybackReferenceAlignmentService.MaxReferenceSegments + 1);
            var rejectedSegments = boundedInputOrchestrator.AlignAsync(session, 1, "playback-14f1",
                "track-14f1", "lyrics-rev-1", "cancel-gen-1", "vocal-source", "playback-source",
                vocalPath, playbackPath, oversizedSegments).GetAwaiter().GetResult();
            Check(rejectedSegments.ReasonCode == "reference_segment_count_out_of_range" &&
                  rejectedSegments.Session.CurrentState == AiSyncIncrementalSessionContract.State.Queued &&
                  extractionCalls == 0,
                "14F.12 rejects oversized segment batches before hashing/decoding audio or enumerating the batch");

            var staleSession = session with { SessionId = "session-14f1-stale" };
            var stale = orchestrator.AlignAsync(staleSession, 2, "playback-14f1", "track-14f1",
                "lyrics-rev-1", "cancel-gen-1", "vocal-source", "playback-source",
                vocalPath, playbackPath, segments).GetAwaiter().GetResult();
            Check(stale.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
                  !stale.IsComparable && stale.ReasonCode == "candidate_binding_or_revision_stale",
                "14F.1 rejects stale result revisions without publishing a candidate");

            var mutationOrchestrator = new VocalPlaybackIncrementalSessionOrchestrator((path, token) =>
            {
                token.ThrowIfCancellationRequested();
                if (path == playbackPath) File.WriteAllBytes(playbackPath, IncrementalPcmFixture.Create(0x70));
                IReadOnlyList<TemporalChromaFrame> extracted = path == vocalPath ? vocal : playback;
                return Task.FromResult(extracted);
            });
            var mutated = mutationOrchestrator.AlignAsync(session, 1, "playback-14f1", "track-14f1",
                "lyrics-rev-1", "cancel-gen-1", "vocal-source", "playback-source",
                vocalPath, playbackPath, segments).GetAwaiter().GetResult();
            Check(mutated.Session.CurrentState == AiSyncIncrementalSessionContract.State.Abstained &&
                  !mutated.IsComparable && mutated.CandidateEvidence is null &&
                  mutated.ReasonCode == "audio_file_changed_during_extraction",
                "14F.1 abstains when either audio source changes while acoustic features are extracted");
        }
        finally
        {
            try { if (File.Exists(vocalPath)) File.Delete(vocalPath); } catch { }
            try { if (File.Exists(playbackPath)) File.Delete(playbackPath); } catch { }
        }
    }

    private static TemporalChromaFrame Frame(int index, double[] values) =>
        new(index * 0.25, index * 0.25 + 0.20, values);

    private static TemporalChromaFrame[] BuildPlayback()
    {
        var frames = new List<TemporalChromaFrame>();
        for (var i = 0; i < 16; i++) frames.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) frames.Add(Frame(16 + i, PatternA(i)));
        for (var i = 24; i < 28; i++) frames.Add(Frame(i, Distractor(i)));
        for (var i = 0; i < 8; i++) frames.Add(Frame(28 + i, PatternB(i)));
        for (var i = 36; i < 48; i++) frames.Add(Frame(i, Distractor(i)));
        return frames.ToArray();
    }

    private static double[] PatternA(int i)
    {
        var values = new double[12]; values[(i * 5 + 2) % 12] = 0.8;
        values[(i * 7 + 6) % 12] = 0.4; return Normalize(values);
    }

    private static double[] PatternB(int i)
    {
        var values = new double[12]; values[(i * 4 + 1) % 12] = 0.75;
        values[(i * 9 + 8) % 12] = 0.5; return Normalize(values);
    }

    private static double[] Distractor(int i)
    {
        var values = new double[12]; values[(i * 7 + 2) % 12] = 1;
        values[(i * 3 + 9) % 12] = 0.2; return Normalize(values);
    }

    private static double[] Normalize(double[] values)
    {
        var norm = Math.Sqrt(values.Sum(x => x * x));
        return values.Select(x => x / norm).ToArray();
    }

    private sealed class CountOnlySegments(int count) : IReadOnlyList<VocalReferenceSegment>
    {
        public int Count { get; } = count;
        public VocalReferenceSegment this[int index] =>
            throw new InvalidOperationException("Segment batch must not be indexed.");
        public IEnumerator<VocalReferenceSegment> GetEnumerator() =>
            throw new InvalidOperationException("Segment batch must not be enumerated.");
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}


internal static class VocalReferenceSegmentBuilderTests
{
    public static void Run()
    {
        var built = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(1, 1, 0.10, 0.35),
            new VocalPlaybackOccurrenceSpan(1, 1, 0.40, 0.65),
            new VocalPlaybackOccurrenceSpan(2, 2, 2.10, 2.40),
            new VocalPlaybackOccurrenceSpan(2, 2, 2.45, 2.80)
        });
        Check(built.IsValid && built.Segments.Count == 2 &&
              built.Segments[0].SectionId == "section-001" &&
              built.Segments[0].OccurrenceId == "section-001-stanza-001" &&
              Math.Abs(built.Segments[0].StartSeconds - 0.10) < 0.0001 &&
              Math.Abs(built.Segments[0].EndSeconds - 0.65) < 0.0001 &&
              built.Segments[1].SectionId == "section-002",
            "14F.2 groups word cues into ordered section/stanza vocal reference segments");

        var backing = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(1, 1, 0.10, 0.35, "backing"),
            new VocalPlaybackOccurrenceSpan(1, 1, 0.40, 0.65, "backing"),
            new VocalPlaybackOccurrenceSpan(2, 2, 2.10, 2.40, "backing"),
            new VocalPlaybackOccurrenceSpan(2, 2, 2.45, 2.80, "backing")
        });
        Check(backing.IsValid &&
              backing.Segments[0].SectionId == "section-001-layer-backing" &&
              backing.Segments[0].OccurrenceId == "section-001-layer-backing-stanza-001",
            "T4 keeps backing-vocal anchors in a distinct layer identity");

        var mixedLayers = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(1, 1, 0.10, 0.35, "lead"),
            new VocalPlaybackOccurrenceSpan(1, 1, 0.40, 0.65, "backing"),
            new VocalPlaybackOccurrenceSpan(2, 2, 2.10, 2.40, "lead"),
            new VocalPlaybackOccurrenceSpan(2, 2, 2.45, 2.80, "backing")
        });
        Check(!mixedLayers.IsValid &&
              mixedLayers.ReasonCode == "mixed_vocal_layers_require_separate_alignment",
            "T4 refuses to mix lead and backing anchors in a single alignment session");

        var invalidLayer = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(1, 1, 0.10, 0.35, "choir"),
            new VocalPlaybackOccurrenceSpan(1, 1, 0.40, 0.65, "choir"),
            new VocalPlaybackOccurrenceSpan(2, 2, 2.10, 2.40, "choir"),
            new VocalPlaybackOccurrenceSpan(2, 2, 2.45, 2.80, "choir")
        });
        Check(!invalidLayer.IsValid && invalidLayer.ReasonCode == "vocal_layer_invalid",
            "T4 rejects unknown vocal-layer identifiers");

        var insufficient = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(0, 0, 0.1, 0.5)
        });
        Check(!insufficient.IsValid && insufficient.ReasonCode == "insufficient_occurrence_segments" &&
              insufficient.Segments.Count == 0,
            "14F.2 refuses a single unsegmented lyric occurrence");

        var overlap = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(1, 1, 0.1, 1.2),
            new VocalPlaybackOccurrenceSpan(2, 2, 1.0, 2.0)
        });
        Check(!overlap.IsValid && overlap.ReasonCode == "occurrence_segments_overlap",
            "14F.2 rejects overlapping section/stanza boundaries");

        var invalid = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(1, 1, 0.4, 0.2),
            new VocalPlaybackOccurrenceSpan(2, 2, 1.0, 2.0)
        });
        Check(!invalid.IsValid && invalid.ReasonCode == "occurrence_span_invalid",
            "14F.2 rejects invalid temporal spans before acoustic alignment");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}

internal static class ChromaRotationArithmeticRegression
{
    public static void Run()
    {
        // Include zero, sparse, dense, and near-clamp-boundary vectors. Compare
        // exact IEEE bits, not a tolerance that could hide score/margin changes.
        var random = new Random(4133);
        for (var sample = 0; sample < 256; sample++)
        {
            var reference = new double[12];
            var playback = new double[12];
            for (var pitch = 0; pitch < 12; pitch++)
            {
                reference[pitch] = sample % 4 == 0 ? (pitch == sample % 12 ? 1d : 0d) : random.NextDouble();
                playback[pitch] = sample % 4 == 1 ? 0d : random.NextDouble();
            }
            foreach (var vector in new[] { reference, playback })
            {
                var norm = Math.Sqrt(vector.Sum(x => x * x));
                if (norm > 0)
                    for (var pitch = 0; pitch < 12; pitch++) vector[pitch] /= norm;
            }
            for (var shift = 0; shift < 12; shift++)
            {
                var dot = 0d;
                for (var pitch = 0; pitch < 12; pitch++)
                    dot += reference[pitch] * playback[(pitch + shift) % 12];
                var expected = 1d - Math.Clamp(dot, 0d, 1d);
                var actual = TempoWarpedChromaSubsequenceMatcher.CosineDistance(reference, playback, shift);
                if (BitConverter.DoubleToInt64Bits(expected) != BitConverter.DoubleToInt64Bits(actual))
                    throw new InvalidOperationException("Chroma rotation arithmetic changed.");
            }
        }
        Console.WriteLine("PASS: 3072 exact chroma rotation comparisons.");
    }
}
