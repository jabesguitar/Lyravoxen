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
              match.Path.Count >= reference.Length &&
              match.Path[0].ReferenceIndex == 0 &&
              match.Path[^1].ReferenceIndex == reference.Length - 1 &&
              match.Path.Zip(match.Path.Skip(1), (left, right) =>
                  right.ReferenceIndex == left.ReferenceIndex + 1 &&
                  right.PlaybackIndex >= left.PlaybackIndex).All(isOrdered => isOrdered) &&
              match.Path.All(point => point.PlaybackIndex >= 0 && point.PlaybackIndex < playback.Length) &&
              match.PlaybackStartSeconds.HasValue &&
              Math.Abs(match.PlaybackStartSeconds.Value -
                  playback[match.Path[0].PlaybackIndex].TimeSeconds) < 1e-9,
            "14B.2-H preserva cobertura, monotonicidade e timestamp do caminho reconstruído");

        var exactStart = match.PlaybackStartSeconds!.Value;
        var explicitWindow = options with { MinimumPlaybackStartSeconds = exactStart,
            MaximumPlaybackStartSeconds = exactStart, MinimumMargin = 0 };
        var exactUnpadded = TempoWarpedChromaSubsequenceMatcher.Match(reference, playback, explicitWindow);
        const int paddingFrames = 80;
        const double timeOffset = 100;
        var paddedPlayback = Enumerable.Range(0, paddingFrames)
            .Select(index => new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(index, new double[12]))
            .Concat(playback.Select(frame => frame with { TimeSeconds = frame.TimeSeconds + timeOffset }))
            .Concat(Enumerable.Range(0, 100).Select(index =>
                new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(
                    playback[^1].TimeSeconds + timeOffset + 1 + index, new double[12])))
            .ToArray();
        var exactPadded = TempoWarpedChromaSubsequenceMatcher.Match(reference, paddedPlayback,
            explicitWindow with { MinimumPlaybackStartSeconds = exactStart + timeOffset,
                MaximumPlaybackStartSeconds = exactStart + timeOffset });
        Check(exactUnpadded.IsCandidate && exactPadded.IsCandidate &&
              Math.Abs(exactUnpadded.Score - exactPadded.Score) < 1e-12 &&
              Math.Abs(exactUnpadded.Margin - exactPadded.Margin) < 1e-12 &&
              exactUnpadded.GlobalPitchShift == exactPadded.GlobalPitchShift &&
              exactUnpadded.Path.Count == exactPadded.Path.Count &&
              exactUnpadded.Path.Zip(exactPadded.Path, (left, right) =>
                  left.ReferenceIndex == right.ReferenceIndex &&
                  left.PlaybackIndex + paddingFrames == right.PlaybackIndex).All(equal => equal),
            "DTW skips unreachable padding while preserving absolute path and confidence");

        // Direct frame input must obey the same nonnegative clock as temporal input.
        var negativeReference = reference.Select(frame =>
            frame with { TimeSeconds = frame.TimeSeconds - 1d }).ToArray();
        var negativePlayback = playback.Select(frame =>
            frame with { TimeSeconds = frame.TimeSeconds - 1d }).ToArray();
        Check(TempoWarpedChromaSubsequenceMatcher.Match(negativeReference, playback, options).ReasonCode
                  == "reference_timestamps_invalid_or_not_strict" &&
              TempoWarpedChromaSubsequenceMatcher.Match(reference, negativePlayback, options).ReasonCode
                  == "playback_timestamps_invalid_or_not_strict",
            "Direct chroma matcher rejects negative reference and playback clocks");

        // A cancellation raised during normalization must stop reading frames immediately.
        using var referenceNormalizationCancellation = new CancellationTokenSource();
        var referenceCancels = new CancellingReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>(
            reference, referenceNormalizationCancellation, cancelAtIndex: 1);
        var referenceCancelled = false;
        try
        {
            TempoWarpedChromaSubsequenceMatcher.Match(referenceCancels, playback, options,
                referenceNormalizationCancellation.Token);
        }
        catch (OperationCanceledException) { referenceCancelled = true; }
        Check(referenceCancelled && referenceCancels.ReadCount == 2,
            "Direct chroma matcher stops reference normalization on cancellation");

        using var playbackNormalizationCancellation = new CancellationTokenSource();
        var playbackCancels = new CancellingReadOnlyList<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>(
            playback, playbackNormalizationCancellation, cancelAtIndex: 1);
        var playbackCancelled = false;
        try
        {
            TempoWarpedChromaSubsequenceMatcher.Match(reference, playbackCancels, options,
                playbackNormalizationCancellation.Token);
        }
        catch (OperationCanceledException) { playbackCancelled = true; }
        Check(playbackCancelled && playbackCancels.ReadCount == 2,
            "Direct chroma matcher stops playback normalization on cancellation");

        var budgetReference = Encode(new[] { 1,4,7,2 }, 1);
        var budgetPlayback = Encode(new[] { 0,1,4,7,2,9,5,11,3 }, 1);
        var belowAllocatedMatrixBudget = TempoWarpedChromaSubsequenceMatcher.Match(
            budgetReference, budgetPlayback,
            new TempoWarpedChromaSubsequenceMatcher.Options(
                MinimumScore: 0, MinimumMargin: 0, MinimumPathFrames: 2, MaximumCostCells: 49));
        var exactAllocatedMatrixBudget = TempoWarpedChromaSubsequenceMatcher.Match(
            budgetReference, budgetPlayback,
            new TempoWarpedChromaSubsequenceMatcher.Options(
                MinimumScore: 0, MinimumMargin: 0, MinimumPathFrames: 2, MaximumCostCells: 50));
        Check(belowAllocatedMatrixBudget.ReasonCode == "cost_budget_exceeded" &&
              exactAllocatedMatrixBudget.ReasonCode != "cost_budget_exceeded",
            "14B.2 rejects budgets below the full predecessor matrix and accepts the exact matrix size");

        var hugeWarpRatio = TempoWarpedChromaSubsequenceMatcher.Match(
            reference, playback, options with { MaximumLocalWarpRatio = double.MaxValue });
        var effectivelyUnboundedWarpRatio = TempoWarpedChromaSubsequenceMatcher.Match(
            reference, playback, options with { MaximumLocalWarpRatio = 1000 });
        Check(hugeWarpRatio.Status == effectivelyUnboundedWarpRatio.Status &&
              hugeWarpRatio.Path.Count == effectivelyUnboundedWarpRatio.Path.Count &&
              Math.Abs(hugeWarpRatio.Score - effectivelyUnboundedWarpRatio.Score) < 1e-12,
            "14B.2 caps huge finite warp ratios to the maximum physically possible DP path");

        var transposed = Encode(new[] { 0,6,10,1,4,7,2,9,5,11,3,8 }, 2, 1.0, pitchShift: 5);
        var transposedMatch = TempoWarpedChromaSubsequenceMatcher.Match(reference, transposed, options);
        Check(transposedMatch.Status == TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched &&
              transposedMatch.GlobalPitchShift != 0,
            "14B.2 mantém uma transposição tonal global consistente");

        // Operator stress matrix: signed shifts from two tones down to two up.
        for (var signedShift = -4; signedShift <= 4; signedShift++)
        {
            var shifted = Encode(new[] { 0,6,10,1,4,7,2,9,5,11,3,8 }, 2, 1.0,
                pitchShift: (signedShift + 12) % 12);
            var shiftedMatch = TempoWarpedChromaSubsequenceMatcher.Match(reference, shifted, options);
            Check(shiftedMatch.IsCandidate &&
                  shiftedMatch.GlobalPitchShift == (signedShift + 12) % 12,
                "Gospel stress: synthetic signed semitone shift " + signedShift);
        }

        // The earlier prefix competes for the same endpoint. The correct in-window
        // candidate has one imperfect frame and was discarded by post-filtering.
        var boundedReference = Encode(new[] { 1,9,7,5,5,10,1,8 }, 1);
        var boundedPlayback = Encode(new[] { 1,9,1,9,7,5,5,10,1,8 }, 1);
        var boundedStart = boundedPlayback[1].TimeSeconds;
        var bounded = TempoWarpedChromaSubsequenceMatcher.Match(boundedReference, boundedPlayback,
            options with { MinimumScore = 0.85, MinimumMargin = 0, MinimumPlaybackStartSeconds = boundedStart,
                MaximumPlaybackStartSeconds = boundedStart });
        Check(bounded.IsCandidate && bounded.PlaybackStartSeconds == boundedStart &&
              bounded.Score >= 0.85, "Gospel stress: in-window path survives competing earlier prefix");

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
        var silentResult = TempoWarpedChromaSubsequenceMatcher.Match(reference, silent, options);
        Check(!silentResult.IsCandidate,
            "14B.2-H rejects a candidate that requires crossing a silent frame at strict score");
        var silentIntro = Encode(new[] { 0,6,10,1,4,7,2,9,5,11,3,8 }, 2, silenceAtFrame: 0);
        var silentIntroResult = TempoWarpedChromaSubsequenceMatcher.Match(reference, silentIntro, options);
        Check(silentIntroResult.IsCandidate && silentIntroResult.Path.All(point => point.PlaybackIndex > 0),
            "Gospel stress: silence outside the matched occurrence does not reject the entire playback");
        var allSilent = silentIntro.Select(frame => frame with { Values = new double[12] }).ToArray();
        Check(TempoWarpedChromaSubsequenceMatcher.Match(reference, allSilent, options).ReasonCode == "playback_low_energy_frame",
            "Gospel stress: all-silent playback remains blocked");
        var silentReference = reference.Select((frame, index) => index == 0 ?
            frame with { Values = new double[12] } : frame).ToArray();
        Check(TempoWarpedChromaSubsequenceMatcher.Match(silentReference, playback, options).ReasonCode == "reference_low_energy_frame",
            "Gospel stress: silent reference evidence remains blocked");

        var unavailableStart = TempoWarpedChromaSubsequenceMatcher.Match(
            reference, playback, options with { MinimumPlaybackStartSeconds = 999, MaximumPlaybackStartSeconds = 1000 });
        Check(unavailableStart.ReasonCode == "no_valid_subsequence_path" && unavailableStart.Path.Count == 0,
            "DTW skips impossible search windows without changing abstention");
        var zeroOnly = TempoWarpedChromaSubsequenceMatcher.Match(
            reference, silentIntro, options with { MinimumPlaybackStartSeconds = 0, MaximumPlaybackStartSeconds = 0 });
        Check(zeroOnly.ReasonCode == "no_valid_subsequence_path" && zeroOnly.Path.Count == 0,
            "DTW skips windows containing only a silent start");
        var repeatedWindowStart = repeated[40].TimeSeconds;
        var oneOccurrence = TempoWarpedChromaSubsequenceMatcher.Match(
            reference, repeated, options with { MinimumPlaybackStartSeconds = repeatedWindowStart,
                MaximumPlaybackStartSeconds = repeatedWindowStart, MinimumMargin = 0 });
        Check(oneOccurrence.IsCandidate && oneOccurrence.PlaybackStartSeconds == repeatedWindowStart,
            "DTW preserves a permitted repeated occurrence with the exact start window");

        var temporalReference = reference.Select(frame =>
            new TemporalChromaFrame(frame.TimeSeconds, frame.TimeSeconds + 0.25, frame.Values)).ToArray();
        var temporalPlayback = playback.Select(frame =>
            new TemporalChromaFrame(frame.TimeSeconds, frame.TimeSeconds + 0.25, frame.Values)).ToArray();
        var temporalMatch = TempoWarpedChromaSubsequenceMatcher.MatchTemporal(
            temporalReference, temporalPlayback, options);
        Check(temporalMatch.Status == TempoWarpedChromaSubsequenceMatcher.MatchStatus.Matched,
            "14B.2 consome frames temporais extraídos sem mudar o contrato de cues");

        var oversizedTemporalReference = TempoWarpedChromaSubsequenceMatcher.MatchTemporal(
            new CountOnlyReadOnlyList<TemporalChromaFrame>(
                TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames + 1), temporalPlayback);
        var oversizedTemporalPlayback = TempoWarpedChromaSubsequenceMatcher.MatchTemporal(
            temporalReference, new CountOnlyReadOnlyList<TemporalChromaFrame>(
                TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames + 1));
        Check(oversizedTemporalReference.ReasonCode == "sequence_frame_limit_exceeded" &&
              oversizedTemporalPlayback.ReasonCode == "sequence_frame_limit_exceeded",
            "14B.2 rejects oversized temporal sequences before enumeration");

        using var temporalValidationCancellation = new CancellationTokenSource();
        var cancelDuringValidation = new CancellingReadOnlyList<TemporalChromaFrame>(
            temporalReference, temporalValidationCancellation, cancelAtIndex: 1);
        var temporalCancellationObserved = false;
        try
        {
            TempoWarpedChromaSubsequenceMatcher.MatchTemporal(
                cancelDuringValidation, temporalPlayback, options, temporalValidationCancellation.Token);
        }
        catch (OperationCanceledException) { temporalCancellationObserved = true; }
        Check(temporalCancellationObserved && cancelDuringValidation.ReadCount < cancelDuringValidation.Count,
            "14B.2 observes cancellation during temporal frame validation");

        var referenceOne = Encode(new[] { 1,4,7,2,9,5,11,3 }, 1);
        var referenceTwo = Encode(new[] { 0,6,10,1,8,2,5,9 }, 1);
        var sourceTemporal = ToTemporal(referenceOne, 0, 1.0)
            .Concat(ToTemporal(referenceTwo, 3.5, 1.0)).ToArray();
        var playbackTemporal = ToTemporal(Encode(new[] { 3,8 }, 1), 0, 1.0)
            .Concat(ToTemporal(Encode(new[] { 1,4,7,2,9,5,11,3 }, 2, 1.15), 1.0, 1.0))
            .Concat(ToTemporal(Encode(new[] { 0,6,10,1,8,2,5,9 }, 1, 0.85, pitchShift: 2), 8.5, 1.0))
            .Concat(ToTemporal(Encode(new[] { 5,6 }, 1), 12.5, 1.0))
            .OrderBy(frame => frame.StartSeconds).ToArray();
        var integrated = PlaybackReferenceAlignmentService.AlignSegments(
            sourceTemporal, playbackTemporal,
            new[]
            {
                new VocalReferenceSegment("verse", "verse-1", 0, 3.1),
                new VocalReferenceSegment("chorus", "chorus-1", 3.5, 6.8)
            },
            minimumSimilarity: 0.95, minimumMargin: 0.04, minimumReferenceFrames: 8);
        Check(integrated.IsComparable && integrated.NeedsReview && integrated.Map is not null &&
              integrated.Map.Anchors.Count >= 4 && integrated.Segments.Count == 2 &&
              integrated.Segments.All(segment => segment.IsComparable) &&
              integrated.Map.Anchors.Zip(integrated.Map.Anchors.Skip(1),
                  (left, right) => right.PlaybackSeconds > left.PlaybackSeconds).All(value => value),
            "14M.1 routes vocal-to-playback mapping through tempo-warped chroma while retaining review-only anchors");

        using var serviceCancelled = new CancellationTokenSource();
        serviceCancelled.Cancel();
        var serviceCancellationObserved = false;
        try
        {
            PlaybackReferenceAlignmentService.AlignSegments(
                sourceTemporal, playbackTemporal,
                new[] { new VocalReferenceSegment("verse", "verse-1", 0, 3.1) },
                minimumSimilarity: 0.95, minimumMargin: 0.04, minimumReferenceFrames: 8,
                cancellationToken: serviceCancelled.Token);
        }
        catch (OperationCanceledException)
        {
            serviceCancellationObserved = true;
        }
        Check(serviceCancellationObserved,
            "14M.2 propagates cancellation through the vocal-to-playback alignment service");

        var outsideWindow = TempoWarpedChromaSubsequenceMatcher.MatchTemporal(
            temporalReference, temporalPlayback,
            options with { MinimumPlaybackStartSeconds = 999, MaximumPlaybackStartSeconds = 1000 });
        Check(outsideWindow.Status == TempoWarpedChromaSubsequenceMatcher.MatchStatus.Abstain,
            "14M.1 tempo-warped matcher respects bounded playback search windows");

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

    private static TemporalChromaFrame[] ToTemporal(
        TempoWarpedChromaSubsequenceMatcher.ChromaFrame[] frames, double offset, double intervalScale)
    {
        return frames.Select(frame =>
        {
            var start = offset + frame.TimeSeconds * intervalScale;
            return new TemporalChromaFrame(start, start + 0.12 * intervalScale, frame.Values);
        }).ToArray();
    }

    private sealed class CountOnlyReadOnlyList<T>(int count) : IReadOnlyList<T>
    {
        public int Count => count;
        public T this[int index] => throw new InvalidOperationException("Oversized sequence must be rejected by Count.");
        public IEnumerator<T> GetEnumerator() =>
            throw new InvalidOperationException("Oversized sequence must be rejected before enumeration.");
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class CancellingReadOnlyList<T>(
        IReadOnlyList<T> items, CancellationTokenSource cancellation, int cancelAtIndex)
        : IReadOnlyList<T>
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
            for (var i = 0; i < Count; i++) yield return this[i];
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("Falha: " + name);
        Console.WriteLine("OK: " + name);
    }
}
