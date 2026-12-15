using System;
using System.Linq;
using System.Threading;
using Lyravoxen.Services;

/// <summary>
/// Synthetic regressions for the diagnostic recognition-feature candidate.
/// No corpus, annotation, acoustic measurement or promotion is implied.
/// </summary>
internal static class MusicRecognitionCandidateTests
{
    private static readonly int[] ChorusPitches = { 2, 2, 5, 7, 5, 2, 9, 7, 5, 2 };
    private static readonly int[] AlternateChorusPitches = { 0, 6, 1, 7, 2, 8, 3, 9, 4, 10 };

    public static void Run()
    {
        BaselineExtraction();
        TranspositionInvariance();
        TempoScaleInvariance();
        GainInvariance();
        RepeatedSegmentDetection();
        OffGridRepeatedSegmentDetection();
        TranspositionConvention();
        SilenceDoesNotCreateOnsets();
        ExtremeWeightsStayFinite();
        NonMatchRejection();
        InvalidAndBoundaryInputs();
        CancellationAndBudget();
    }

    private static void BaselineExtraction()
    {
        var features = MusicRecognitionCandidateAnalyzer.ExtractFeatures(BuildSong());
        Check(features.IsComparable && features.ReasonCode == "features_extracted_diagnostic_only",
            "recognition candidate extracts rhythm, melody and structure from synthetic chroma");
        Check(features.Rhythm.OnsetCount >= 3 && features.Melody.DominantFrameCount >= 6 &&
              features.Structure.RepeatedSegments.Count > 0,
            "recognition candidate reports non-empty diagnostic descriptors");
        Check(features.Rhythm.IntervalHistogram.All(double.IsFinite) &&
              features.Melody.IntervalHistogram.All(double.IsFinite) &&
              features.Structure.RepetitionProfile.All(double.IsFinite),
            "recognition candidate descriptors contain only finite values");
    }

    private static void TranspositionInvariance()
    {
        var baseline = BuildSong();
        var transposed = baseline
            .Select(frame => frame with { Values = Rotate(frame.Values, 5) })
            .ToArray();
        var comparison = MusicRecognitionCandidateAnalyzer.Compare(baseline, transposed);
        Check(comparison.IsComparable && comparison.IsCandidate &&
              comparison.RhythmSimilarity > 0.95 && comparison.MelodicSimilarity > 0.95 &&
              comparison.StructureSimilarity > 0.95,
            "recognition candidate is invariant to a global 5-semitone transposition");
        Check(comparison.NeedsReview &&
              comparison.ReasonCode == "music_recognition_candidate_requires_acoustic_validation",
            "recognition candidate never presents transposition evidence as approval");
    }

    private static void TempoScaleInvariance()
    {
        var comparison = MusicRecognitionCandidateAnalyzer.Compare(BuildSong(), BuildSong(tempoScale: 1.30d));
        Check(comparison.IsComparable && comparison.IsCandidate && comparison.RhythmSimilarity > 0.95,
            "rhythm descriptor keeps tempo-ratio equality under a 1.30x time scale");
    }

    private static void GainInvariance()
    {
        var comparison = MusicRecognitionCandidateAnalyzer.Compare(BuildSong(), BuildSong(gain: 0.23d));
        Check(comparison.IsComparable && comparison.IsCandidate &&
              comparison.MelodicSimilarity > 0.95 && comparison.StructureSimilarity > 0.95,
            "CENS-style normalization keeps descriptors stable under uniform gain change");
    }

    private static void RepeatedSegmentDetection()
    {
        var features = MusicRecognitionCandidateAnalyzer.ExtractFeatures(
            BuildSong(secondOccurrenceTranspose: 3));
        Check(features.Structure.IsComparable,
            "self-similarity detects a repeated segment as a chorus proxy");
        var best = features.Structure.RepeatedSegments[0];
        Check(best.FirstStartIndex >= 8 && best.FirstStartIndex <= 10 &&
              best.SecondStartIndex >= 36 && best.SecondStartIndex <= 38,
            "repeated segment reports the two synthetic occurrences without shifting the timeline");
        Check(best.TranspositionSemitones == 3 && best.Similarity >= 0.72d,
            "repeated segment keeps the compensating pitch shift and conservative score");
        Check(best.FirstStartSeconds < best.FirstEndSeconds &&
              best.SecondStartSeconds < best.SecondEndSeconds &&
              best.FirstEndSeconds < best.SecondStartSeconds,
            "repeated segment boundaries stay ordered and non-overlapping");
    }

    private static void OffGridRepeatedSegmentDetection()
    {
        // With only eight structure starts on 64 frames, the uniform grid misses
        // the second occurrence at index 36. Onset-seeded sampling must keep it.
        var sparseOptions = new MusicRecognitionCandidateAnalyzer.Options(MaximumStructureStarts: 8);
        var features = MusicRecognitionCandidateAnalyzer.ExtractFeatures(
            BuildSong(secondOccurrenceTranspose: 3, chorusGain: 4.0d), sparseOptions);
        Check(features.Structure.IsComparable,
            "off-grid chorus is detected when onset-aligned starts seed the structure scan");
        var pairs = features.Structure.RepeatedSegments
            .Where(segment => segment.Similarity >= 0.72d)
            .ToArray();
        Check(pairs.Any(segment => segment.FirstStartIndex >= 8 && segment.FirstStartIndex <= 10 &&
                                   segment.SecondStartIndex >= 36 && segment.SecondStartIndex <= 38),
            "repeated segment survives a sampling phase that misses the second occurrence");
    }

    private static void TranspositionConvention()
    {
        Check(MusicRecognitionCandidateAnalyzer.NormalizeTranspositionSemitones(-3) == 9 &&
              MusicRecognitionCandidateAnalyzer.NormalizeTranspositionSemitones(15) == 3 &&
              MusicRecognitionCandidateAnalyzer.NormalizeTranspositionSemitones(3) == 3,
            "transposition convention is modulo 12 for negative and oversized shifts");

        var features = MusicRecognitionCandidateAnalyzer.ExtractFeatures(
            BuildSong(secondOccurrenceTranspose: -3));
        Check(features.Structure.IsComparable &&
              features.Structure.RepeatedSegments[0].TranspositionSemitones == 9,
            "downward chorus transposition is reported with the same documented convention");
    }

    private static void SilenceDoesNotCreateOnsets()
    {
        var frames = BuildSongWithSilentBlock();
        var onsets = MusicRecognitionCandidateAnalyzer.ExtractChromaOnsets(frames);
        var silentStart = frames[20].StartSeconds;
        var silentEnd = frames[39].EndSeconds;
        Check(onsets.IsComparable && !onsets.OnsetSeconds.Any(second => second >= silentStart && second <= silentEnd),
            "silence block does not produce false onsets");
        Check(onsets.Novelty.Skip(20).Take(21).All(value => value == 0d),
            "novelty is gated to zero while adjacent frames are silent");
    }

    private static void ExtremeWeightsStayFinite()
    {
        var extreme = new MusicRecognitionCandidateAnalyzer.Options(
            RhythmWeight: double.MaxValue,
            MelodyWeight: double.MaxValue,
            StructureWeight: double.MaxValue);
        var comparison = MusicRecognitionCandidateAnalyzer.Compare(BuildSong(), BuildSong(), extreme);
        Check(comparison.IsComparable && double.IsFinite(comparison.CombinedSimilarity) &&
              comparison.CombinedSimilarity >= 0d && comparison.CombinedSimilarity <= 1d,
            "overflowing weight sum is normalized instead of producing NaN");

        var invalid = new MusicRecognitionCandidateAnalyzer.Options(
            RhythmWeight: 0d, MelodyWeight: 0d, StructureWeight: 0d);
        var rejected = MusicRecognitionCandidateAnalyzer.Compare(BuildSong(), BuildSong(), invalid);
        Check(!rejected.IsComparable && rejected.ReasonCode == "options_invalid",
            "zero total weight fails closed");
    }

    private static void NonMatchRejection()
    {
        var comparison = MusicRecognitionCandidateAnalyzer.Compare(
            BuildSong(), BuildSong(alternateChorus: true));
        Check(comparison.IsComparable && !comparison.IsCandidate &&
              comparison.ReasonCode == "feature_similarity_below_threshold",
            "different repeated material is rejected instead of being labeled a cover");
    }

    private static void InvalidAndBoundaryInputs()
    {
        var missing = MusicRecognitionCandidateAnalyzer.ExtractFeatures(null);
        Check(!missing.IsComparable && missing.ReasonCode == "frames_missing",
            "null chroma input fails closed");
        var empty = MusicRecognitionCandidateAnalyzer.ExtractFeatures(Array.Empty<TemporalChromaFrame>());
        Check(!empty.IsComparable && empty.ReasonCode == "frames_empty",
            "empty chroma input fails closed");
        var single = MusicRecognitionCandidateAnalyzer.ExtractFeatures(BuildSong().Take(1).ToArray());
        Check(!single.IsComparable && single.ReasonCode == "rhythm_insufficient_onsets",
            "single-frame input fails closed before any descriptor is accepted");
        var malformed = BuildSong()
            .Select((frame, index) => index == 5
                ? new TemporalChromaFrame(frame.StartSeconds, frame.EndSeconds, new double[11])
                : frame)
            .ToArray();
        Check(!MusicRecognitionCandidateAnalyzer.ExtractFeatures(malformed).IsComparable,
            "wrong chroma dimension is rejected");
        var nonFinite = BuildSong()
            .Select((frame, index) => index == 5
                ? frame with { Values = RotatedWithNaN(frame.Values) }
                : frame)
            .ToArray();
        Check(!MusicRecognitionCandidateAnalyzer.ExtractFeatures(nonFinite).IsComparable,
            "non-finite chroma value is rejected");
        var negativeStart = BuildSong()
            .Select((frame, index) => index == 5
                ? new TemporalChromaFrame(-1d, frame.EndSeconds, frame.Values)
                : frame)
            .ToArray();
        Check(!MusicRecognitionCandidateAnalyzer.ExtractFeatures(negativeStart).IsComparable,
            "negative or non-monotonic timestamp is rejected");
    }

    private static void CancellationAndBudget()
    {
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var observed = false;
        try
        {
            MusicRecognitionCandidateAnalyzer.ExtractFeatures(BuildSong(), null, cancelled.Token);
        }
        catch (OperationCanceledException)
        {
            observed = true;
        }
        Check(observed, "recognition feature extraction propagates caller cancellation");

        var oversized = Enumerable.Range(0, MusicRecognitionCandidateAnalyzer.MaximumFeatureFrames + 1)
            .Select(index => new TemporalChromaFrame(index * 0.25d, index * 0.25d + 0.20d,
                ChromaVector(DistractorPitch(index, false))))
            .ToArray();
        var budget = MusicRecognitionCandidateAnalyzer.ExtractFeatures(oversized);
        Check(!budget.IsComparable && budget.ReasonCode == "frames_frame_limit_exceeded",
            "recognition feature extraction rejects oversized frame sequences before allocation");
    }

    private static TemporalChromaFrame[] BuildSong(
        int secondOccurrenceTranspose = 0,
        double tempoScale = 1.0d,
        double gain = 1.0d,
        bool alternateChorus = false,
        double chorusGain = 1.0d)
    {
        const int frameCount = 64;
        var chorus = alternateChorus ? AlternateChorusPitches : ChorusPitches;
        var frames = new TemporalChromaFrame[frameCount];
        for (var index = 0; index < frameCount; index++)
        {
            int pitch;
            var inChorus = false;
            if (index >= 8 && index < 8 + chorus.Length)
            {
                pitch = chorus[index - 8];
                inChorus = true;
            }
            else if (index >= 36 && index < 36 + chorus.Length)
            {
                pitch = NormalizedPitch(chorus[index - 36] + secondOccurrenceTranspose);
                inChorus = true;
            }
            else
                pitch = DistractorPitch(index, alternateChorus);

            var values = ChromaVector(pitch);
            var frameGain = gain * (inChorus ? chorusGain : 1.0d);
            if (frameGain != 1.0d)
                values = values.Select(value => value * frameGain).ToArray();
            var start = index * 0.25d * tempoScale;
            var end = start + 0.20d * tempoScale;
            frames[index] = new TemporalChromaFrame(start, end, values);
        }
        return frames;
    }

    private static TemporalChromaFrame[] BuildSongWithSilentBlock()
    {
        var frames = BuildSong();
        for (var index = 20; index < 40; index++)
            frames[index] = frames[index] with { Values = new double[12] };
        return frames;
    }

    private static int NormalizedPitch(int pitch) => ((pitch % 12) + 12) % 12;

    private static int DistractorPitch(int index, bool alternate)
    {
        var seed = alternate
            ? index * 61 + index * index * 17 + 11
            : index * 37 + index * index * 13 + 5;
        return ((seed % 97) + 97) % 97 % 12;
    }

    private static double[] ChromaVector(int pitch)
    {
        var values = new double[12];
        values[((pitch % 12) + 12) % 12] = 0.9d;
        values[((pitch + 5) % 12 + 12) % 12] = 0.3d;
        return Normalize(values);
    }

    private static double[] Rotate(IReadOnlyList<double> values, int semitones)
    {
        var shift = ((semitones % 12) + 12) % 12;
        return Enumerable.Range(0, 12).Select(index => values[(index + shift) % 12]).ToArray();
    }

    private static double[] RotatedWithNaN(IReadOnlyList<double> values)
    {
        var copy = values.ToArray();
        copy[3] = double.NaN;
        return copy;
    }

    private static double[] Normalize(double[] values)
    {
        var norm = Math.Sqrt(values.Sum(value => value * value));
        return values.Select(value => value / norm).ToArray();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
