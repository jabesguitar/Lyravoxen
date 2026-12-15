using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Lyravoxen.Services;

/// <summary>
/// Onset times and half-wave novelty derived from timestamped chroma frames.
/// Diagnostic only: no word cue, timeline entry or projection is produced.
/// </summary>
public sealed record ChromaOnsetFeature(
    IReadOnlyList<double> OnsetSeconds,
    IReadOnlyList<double> Novelty,
    double Threshold,
    string ReasonCode)
{
    public bool IsComparable => OnsetSeconds.Count > 0 && Novelty.Count > 0;
}

/// <summary>
/// Tempo-ratio histogram of intervals between detected onsets. Dividing each
/// interval by the median interval makes the descriptor invariant to a global
/// tempo scale, while preserving local rhythmic change.
/// </summary>
public sealed record RhythmicFeature(
    IReadOnlyList<double> IntervalHistogram,
    double MedianIntervalSeconds,
    int OnsetCount,
    int MinimumOnsetCount,
    string ReasonCode)
{
    public bool IsComparable =>
        OnsetCount >= MinimumOnsetCount &&
        IntervalHistogram.Count == MusicRecognitionCandidateAnalyzer.RhythmBinCount &&
        double.IsFinite(MedianIntervalSeconds) && MedianIntervalSeconds > 0;
}

/// <summary>
/// Pitch-class interval histogram from the dominant chroma bin of each frame.
/// Pitch classes are mod 12, so a global transposition leaves the histogram intact.
/// </summary>
public sealed record MelodicIntervalFeature(
    IReadOnlyList<double> IntervalHistogram,
    int DominantFrameCount,
    int MinimumDominantFrames,
    string ReasonCode)
{
    public bool IsComparable =>
        DominantFrameCount >= MinimumDominantFrames &&
        IntervalHistogram.Count == MusicRecognitionCandidateAnalyzer.MelodicBinCount;
}

/// <summary>
/// Repeated-segment proxy. TranspositionSemitones is in [0, 11] and follows
/// NormalizeTranspositionSemitones: bin (p + N) mod 12 of the second segment
/// matches bin p of the first, so -3 is reported as 9.
/// </summary>
public sealed record RepeatedSegmentCandidate(
    int FirstStartIndex,
    int FirstEndIndex,
    int SecondStartIndex,
    int SecondEndIndex,
    double Similarity,
    int TranspositionSemitones,
    double FirstStartSeconds,
    double FirstEndSeconds,
    double SecondStartSeconds,
    double SecondEndSeconds);

/// <summary>
/// Transposition-invariant melodic signature of a repeated segment. It is a
/// proxy for a repeated chorus; no lyric or section label is inferred.
/// </summary>
public sealed record RepeatedSegmentSignature(
    int StartIndex,
    double Similarity,
    IReadOnlyList<double> IntervalHistogram);

/// <summary>
/// Self-similarity repetition evidence. The profile records how strong the
/// repeats are; signatures record what the repeated material is.
/// </summary>
public sealed record StructureFeature(
    IReadOnlyList<RepeatedSegmentCandidate> RepeatedSegments,
    IReadOnlyList<RepeatedSegmentSignature> Signatures,
    IReadOnlyList<double> RepetitionProfile,
    double BestSimilarity,
    int MinimumSegmentFrames,
    string ReasonCode)
{
    public bool IsComparable =>
        RepeatedSegments.Count > 0 &&
        Signatures.Count > 0 &&
        RepetitionProfile.Count == MusicRecognitionCandidateAnalyzer.StructureProfileBinCount;
}

public sealed record MusicFeatureSet(
    RhythmicFeature Rhythm,
    MelodicIntervalFeature Melody,
    StructureFeature Structure,
    string ReasonCode)
{
    public bool IsComparable => Rhythm.IsComparable && Melody.IsComparable && Structure.IsComparable;
}

/// <summary>
/// Diagnostic comparison of two feature sets. IsCandidate never authorizes
/// projection, cues, trust or a cover-song verdict; acoustic validation and
/// human review remain mandatory.
/// </summary>
public sealed record MusicRecognitionComparison(
    bool IsComparable,
    bool NeedsReview,
    bool IsCandidate,
    double RhythmSimilarity,
    double MelodicSimilarity,
    double StructureSimilarity,
    double CombinedSimilarity,
    string ReasonCode);

/// <summary>
/// Candidate-only recognition features inspired by free Sync Toolbox and
/// cover-song-identification research. Reuses the repository's existing
/// TemporalChromaFrame contract and never replaces the active alignment motor.
/// </summary>
public static class MusicRecognitionCandidateAnalyzer
{
    public const int PitchClassCount = 12;
    public const int RhythmBinCount = 16;
    public const int MelodicBinCount = 12;
    public const int StructureProfileBinCount = 8;
    public const int MaximumFeatureFrames = 6000;
    public const int DefaultMaximumStructureStarts = 160;
    public const long MaximumStructureComparisonCells = 20_000_000;

    private const double EnergyFloor = 1e-9;
    private const double BinBoundaryEpsilon = 1e-9;
    private const double SilentEnergyFraction = 0.02d;
    private const int MaximumStructureRefinementCandidates = 32;
    private const int MaximumStructureRefinementWindow = 4;
    private static readonly double[] CensQuantizationSteps = { 0.40d, 0.20d, 0.10d, 0.05d };

    public sealed record Options(
        int MinimumOnsetCount = 3,
        int MinimumDominantFrames = 6,
        int RepeatedSegmentFrames = 8,
        int MaximumRepeatedSegments = 8,
        int MaximumStructureStarts = DefaultMaximumStructureStarts,
        double DominantRelativeMargin = 0.10,
        double MinimumOnsetNovelty = 0.10,
        double OnsetNoveltyFraction = 0.18,
        double MinimumRepetitionSimilarity = 0.72,
        double MinimumRhythmSimilarity = 0.70,
        double MinimumMelodicSimilarity = 0.70,
        double MinimumStructureSimilarity = 0.58,
        double MinimumCombinedSimilarity = 0.68,
        double RhythmWeight = 0.35,
        double MelodyWeight = 0.35,
        double StructureWeight = 0.30);

    private sealed record OnsetExtraction(
        double[] OnsetSeconds,
        double[] Novelty,
        int[] OnsetIndices,
        double Threshold);

    private sealed record ScoredRepeat(int First, int Second, double Score, int Shift);

    public static MusicFeatureSet ExtractFeatures(
        IReadOnlyList<TemporalChromaFrame>? frames,
        CancellationToken cancellationToken = default) =>
        ExtractFeatures(frames, null, cancellationToken);

    public static MusicFeatureSet ExtractFeatures(
        IReadOnlyList<TemporalChromaFrame>? frames,
        Options? options,
        CancellationToken cancellationToken = default)
    {
        options ??= new Options();
        cancellationToken.ThrowIfCancellationRequested();
        if (!ValidOptions(options)) return EmptyFeatures("options_invalid", options);
        if (frames is null) return EmptyFeatures("frames_missing", options);
        if (frames.Count == 0) return EmptyFeatures("frames_empty", options);
        if (frames.Count > MaximumFeatureFrames) return EmptyFeatures("frames_frame_limit_exceeded", options);
        if (!ValidFrames(frames, cancellationToken)) return EmptyFeatures("frames_invalid", options);

        var censFrames = ToCensFrames(frames, cancellationToken);
        var onsets = ExtractOnsets(frames, censFrames, options);
        var rhythm = BuildRhythm(onsets.OnsetSeconds, options);

        var dominantPitches = DominantPitches(frames, 0, frames.Count, options, cancellationToken);
        var melody = BuildMelody(dominantPitches, options);
        var structure = BuildStructure(frames, censFrames, dominantPitches, onsets, options, cancellationToken);

        var reason = !rhythm.IsComparable ? rhythm.ReasonCode
            : !melody.IsComparable ? melody.ReasonCode
            : !structure.IsComparable ? structure.ReasonCode
            : "features_extracted_diagnostic_only";
        return new MusicFeatureSet(rhythm, melody, structure, reason);
    }

    public static MusicRecognitionComparison Compare(
        MusicFeatureSet? left,
        MusicFeatureSet? right,
        Options? options = null)
    {
        options ??= new Options();
        if (!ValidOptions(options)) return EmptyComparison("options_invalid");
        if (left is null || right is null) return EmptyComparison("feature_set_missing");
        if (!left.IsComparable || !right.IsComparable)
            return EmptyComparison("feature_set_not_comparable");

        var rhythm = Cosine(left.Rhythm.IntervalHistogram, right.Rhythm.IntervalHistogram);
        var melody = Cosine(left.Melody.IntervalHistogram, right.Melody.IntervalHistogram);
        var repetition = Cosine(left.Structure.RepetitionProfile, right.Structure.RepetitionProfile);
        var signature = BestSignatureSimilarity(left.Structure.Signatures, right.Structure.Signatures);
        var structure = Math.Clamp(0.35d * repetition + 0.65d * signature, 0d, 1d);

        // Normalize by the largest weight before summing: raw weights may be large
        // finite doubles whose sum overflows to infinity and poisons the ratio.
        if (!TryNormalizedWeights(options, out var rhythmWeight, out var melodyWeight, out var structureWeight))
            return EmptyComparison("options_invalid");
        var combined = (rhythmWeight * rhythm +
                        melodyWeight * melody +
                        structureWeight * structure) /
                       (rhythmWeight + melodyWeight + structureWeight);

        var candidate = rhythm >= options.MinimumRhythmSimilarity &&
                        melody >= options.MinimumMelodicSimilarity &&
                        structure >= options.MinimumStructureSimilarity &&
                        combined >= options.MinimumCombinedSimilarity;
        return new MusicRecognitionComparison(
            true,
            true,
            candidate,
            rhythm,
            melody,
            structure,
            combined,
            candidate
                ? "music_recognition_candidate_requires_acoustic_validation"
                : "feature_similarity_below_threshold");
    }

    public static MusicRecognitionComparison Compare(
        IReadOnlyList<TemporalChromaFrame>? left,
        IReadOnlyList<TemporalChromaFrame>? right,
        Options? options = null,
        CancellationToken cancellationToken = default)
    {
        var leftFeatures = ExtractFeatures(left, options, cancellationToken);
        var rightFeatures = ExtractFeatures(right, options, cancellationToken);
        return Compare(leftFeatures, rightFeatures, options);
    }

    /// <summary>
    /// Transposition convention: a reported value of N in [0, 11] means that the
    /// second segment's pitch class at bin (p + N) mod 12 matches the first
    /// segment's pitch class at bin p. Negative and oversized inputs are reduced
    /// modulo 12 so the same convention holds for downward transpositions.
    /// </summary>
    public static int NormalizeTranspositionSemitones(int semitones) =>
        ((semitones % PitchClassCount) + PitchClassCount) % PitchClassCount;

    /// <summary>
    /// Diagnostic onset view over timestamped chroma. Frames at or below 2% of
    /// the peak energy are treated as silence and cannot create onsets.
    /// </summary>
    public static ChromaOnsetFeature ExtractChromaOnsets(
        IReadOnlyList<TemporalChromaFrame>? frames,
        Options? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new Options();
        cancellationToken.ThrowIfCancellationRequested();
        if (!ValidOptions(options)) return EmptyOnsets("options_invalid");
        if (frames is null) return EmptyOnsets("frames_missing");
        if (frames.Count == 0) return EmptyOnsets("frames_empty");
        if (frames.Count > MaximumFeatureFrames) return EmptyOnsets("frames_frame_limit_exceeded");
        if (!ValidFrames(frames, cancellationToken)) return EmptyOnsets("frames_invalid");

        var censFrames = ToCensFrames(frames, cancellationToken);
        var extracted = ExtractOnsets(frames, censFrames, options);
        return new ChromaOnsetFeature(extracted.OnsetSeconds, extracted.Novelty, extracted.Threshold,
            extracted.OnsetIndices.Length > 0 ? "onsets_extracted_diagnostic_only" : "onsets_insufficient");
    }

    private static ChromaOnsetFeature EmptyOnsets(string reason) =>
        new(Array.Empty<double>(), Array.Empty<double>(), 0d, reason);

    private static bool TryNormalizedWeights(
        Options options,
        out double rhythmWeight,
        out double melodyWeight,
        out double structureWeight)
    {
        var scale = Math.Max(options.RhythmWeight,
            Math.Max(options.MelodyWeight, options.StructureWeight));
        rhythmWeight = 0d;
        melodyWeight = 0d;
        structureWeight = 0d;
        if (!double.IsFinite(scale) || scale <= 0d) return false;
        rhythmWeight = options.RhythmWeight / scale;
        melodyWeight = options.MelodyWeight / scale;
        structureWeight = options.StructureWeight / scale;
        var sum = rhythmWeight + melodyWeight + structureWeight;
        return double.IsFinite(sum) && sum > 0d;
    }

    private static bool ValidOptions(Options options)
    {
        return options.MinimumOnsetCount >= 3 && options.MinimumOnsetCount <= 512 &&
               options.MinimumDominantFrames >= 3 && options.MinimumDominantFrames <= MaximumFeatureFrames &&
               options.RepeatedSegmentFrames >= 3 && options.RepeatedSegmentFrames <= 128 &&
               options.MaximumRepeatedSegments >= 1 && options.MaximumRepeatedSegments <= 32 &&
               options.MaximumStructureStarts >= 2 && options.MaximumStructureStarts <= DefaultMaximumStructureStarts &&
               IsUnit(options.DominantRelativeMargin) && options.DominantRelativeMargin <= 0.5d &&
               IsUnit(options.MinimumOnsetNovelty) &&
               IsUnit(options.OnsetNoveltyFraction) &&
               IsUnit(options.MinimumRepetitionSimilarity) &&
               IsUnit(options.MinimumRhythmSimilarity) &&
               IsUnit(options.MinimumMelodicSimilarity) &&
               IsUnit(options.MinimumStructureSimilarity) &&
               IsUnit(options.MinimumCombinedSimilarity) &&
               double.IsFinite(options.RhythmWeight) && options.RhythmWeight >= 0 &&
               double.IsFinite(options.MelodyWeight) && options.MelodyWeight >= 0 &&
               double.IsFinite(options.StructureWeight) && options.StructureWeight >= 0 &&
               TryNormalizedWeights(options, out _, out _, out _);
    }

    private static bool IsUnit(double value) => double.IsFinite(value) && value is >= 0 and <= 1;

    private static bool ValidFrames(
        IReadOnlyList<TemporalChromaFrame> frames,
        CancellationToken cancellationToken)
    {
        var previousStart = double.NegativeInfinity;
        var previousEnd = double.NegativeInfinity;
        for (var i = 0; i < frames.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = frames[i];
            if (frame is null || !double.IsFinite(frame.StartSeconds) ||
                !double.IsFinite(frame.EndSeconds) || frame.StartSeconds < 0 ||
                frame.EndSeconds <= frame.StartSeconds || frame.StartSeconds <= previousStart ||
                frame.EndSeconds <= previousEnd || frame.Values is null ||
                frame.Values.Count != PitchClassCount ||
                frame.Values.Any(value => !double.IsFinite(value) || value < 0))
                return false;
            previousStart = frame.StartSeconds;
            previousEnd = frame.EndSeconds;
        }
        return true;
    }

    /// <summary>
    /// Lightweight CENS-style preparation: aggregate into 12 pitch classes,
    /// L1-normalize, quantize, smooth and L2-normalize. This is a local
    /// diagnostic approximation, not a byte-for-byte Sync Toolbox port.
    /// </summary>
    private static TemporalChromaFrame[] ToCensFrames(
        IReadOnlyList<TemporalChromaFrame> frames,
        CancellationToken cancellationToken)
    {
        var count = frames.Count;
        var quantized = new double[count][];
        for (var i = 0; i < count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var values = frames[i].Values;
            var row = new double[PitchClassCount];
            var sum = 0d;
            for (var pitch = 0; pitch < PitchClassCount; pitch++) sum += values[pitch];
            if (sum > EnergyFloor && double.IsFinite(sum))
            {
                for (var pitch = 0; pitch < PitchClassCount; pitch++)
                {
                    var normalized = values[pitch] / sum;
                    foreach (var step in CensQuantizationSteps)
                    {
                        if (normalized < step) continue;
                        row[pitch] = step;
                        break;
                    }
                }
            }
            quantized[i] = row;
        }

        var smoothed = new double[count][];
        for (var i = 0; i < count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var row = new double[PitchClassCount];
            var from = Math.Max(0, i - 1);
            var to = Math.Min(count - 1, i + 1);
            var window = to - from + 1;
            for (var pitch = 0; pitch < PitchClassCount; pitch++)
            {
                var total = 0d;
                for (var j = from; j <= to; j++) total += quantized[j][pitch];
                row[pitch] = total / window;
            }
            NormalizeL2(row);
            smoothed[i] = row;
        }

        var result = new TemporalChromaFrame[count];
        for (var i = 0; i < count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            result[i] = new TemporalChromaFrame(frames[i].StartSeconds, frames[i].EndSeconds, smoothed[i]);
        }
        return result;
    }

    private static OnsetExtraction ExtractOnsets(
        IReadOnlyList<TemporalChromaFrame> rawFrames,
        IReadOnlyList<TemporalChromaFrame> censFrames,
        Options options)
    {
        var novelty = new double[censFrames.Count];
        var energies = new double[rawFrames.Count];
        var maxEnergy = 0d;
        for (var i = 0; i < rawFrames.Count; i++)
        {
            energies[i] = L2Norm(rawFrames[i].Values);
            maxEnergy = Math.Max(maxEnergy, energies[i]);
        }
        if (maxEnergy <= EnergyFloor)
            return new OnsetExtraction(Array.Empty<double>(), novelty, Array.Empty<int>(), 0);
        var silentFloor = maxEnergy * SilentEnergyFraction;

        for (var i = 1; i < censFrames.Count; i++)
        {
            // Gating on both sides prevents CENS quantization of near-silence
            // from being counted as a musical attack during silent stretches.
            if (energies[i - 1] <= silentFloor || energies[i] <= silentFloor)
            {
                novelty[i] = 0d;
                continue;
            }
            var spectralChange = 1d - Dot(censFrames[i - 1].Values, censFrames[i].Values);
            var energyRise = Math.Max(0d, energies[i] - energies[i - 1]) / maxEnergy;
            novelty[i] = Math.Clamp(0.75d * spectralChange + 0.25d * energyRise, 0d, 1d);
        }
        var peakNovelty = novelty.Max();
        if (peakNovelty <= EnergyFloor)
            return new OnsetExtraction(Array.Empty<double>(), novelty, Array.Empty<int>(), 0);

        var threshold = Math.Max(options.MinimumOnsetNovelty, peakNovelty * options.OnsetNoveltyFraction);
        var onsets = new List<double>();
        var onsetIndices = new List<int>();
        for (var i = 1; i < novelty.Length - 1; i++)
        {
            // Equal-height neighboring changes are kept as separate onsets. Requiring
            // a strict fall on one side would silently drop consecutive note changes.
            if (novelty[i] >= threshold && novelty[i] >= novelty[i - 1] && novelty[i] >= novelty[i + 1])
            {
                onsets.Add(censFrames[i].StartSeconds);
                onsetIndices.Add(i);
            }
        }
        return new OnsetExtraction(onsets.ToArray(), novelty, onsetIndices.ToArray(), threshold);
    }

    private static RhythmicFeature BuildRhythm(double[] onsetSeconds, Options options)
    {
        if (onsetSeconds.Length < options.MinimumOnsetCount)
            return EmptyRhythm("rhythm_insufficient_onsets", options);
        var intervals = new List<double>();
        for (var i = 1; i < onsetSeconds.Length; i++)
        {
            var interval = onsetSeconds[i] - onsetSeconds[i - 1];
            if (double.IsFinite(interval) && interval > 0) intervals.Add(interval);
        }
        if (intervals.Count < 2) return EmptyRhythm("rhythm_insufficient_intervals", options);

        var sorted = intervals.OrderBy(x => x).ToArray();
        var middle = sorted.Length / 2;
        var median = sorted.Length % 2 == 0
            ? (sorted[middle - 1] + sorted[middle]) / 2d
            : sorted[middle];
        if (!double.IsFinite(median) || median <= 0) return EmptyRhythm("rhythm_invalid_median", options);

        var histogram = new double[RhythmBinCount];
        foreach (var interval in intervals)
        {
            var logRatio = Math.Clamp(Math.Log2(interval / median), -1d, 1d);
            // A globally scaled tempo can put an exact bin boundary a few ULPs
            // below its integer value; snap it before flooring so the same
            // ratio never lands in a neighbouring bin because of rounding.
            var bin = (int)Math.Floor((logRatio + 1d) / 2d * RhythmBinCount + BinBoundaryEpsilon);
            histogram[Math.Clamp(bin, 0, RhythmBinCount - 1)] += 1d;
        }
        NormalizeL2(histogram);
        return new RhythmicFeature(histogram, median, onsetSeconds.Length,
            options.MinimumOnsetCount, "rhythm_feature_diagnostic_only");
    }

    private static int[] DominantPitches(
        IReadOnlyList<TemporalChromaFrame> frames,
        int start,
        int length,
        Options options,
        CancellationToken cancellationToken)
    {
        var result = new int[length];
        for (var k = 0; k < length; k++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var values = frames[start + k].Values;
            var norm = L2Norm(values);
            if (norm <= EnergyFloor)
            {
                result[k] = -1;
                continue;
            }
            var max = -1d;
            var maxIndex = -1;
            var second = -1d;
            for (var pitch = 0; pitch < PitchClassCount; pitch++)
            {
                var value = values[pitch];
                if (value > max)
                {
                    second = max;
                    max = value;
                    maxIndex = pitch;
                }
                else if (value > second)
                {
                    second = value;
                }
            }
            result[k] = maxIndex >= 0 && max - second >= max * options.DominantRelativeMargin
                ? maxIndex
                : -1;
        }
        return result;
    }

    private static MelodicIntervalFeature BuildMelody(int[] dominantPitches, Options options)
    {
        var histogram = IntervalHistogram(dominantPitches, 0, dominantPitches.Length, out var transitions);
        if (transitions < options.MinimumDominantFrames)
            return new MelodicIntervalFeature(Array.Empty<double>(), transitions,
                options.MinimumDominantFrames, "melody_insufficient_dominant_transitions");
        return new MelodicIntervalFeature(histogram, transitions,
            options.MinimumDominantFrames, "melodic_interval_feature_diagnostic_only");
    }

    private static StructureFeature BuildStructure(
        IReadOnlyList<TemporalChromaFrame> rawFrames,
        IReadOnlyList<TemporalChromaFrame> censFrames,
        int[] dominantPitches,
        OnsetExtraction onsets,
        Options options,
        CancellationToken cancellationToken)
    {
        var segment = options.RepeatedSegmentFrames;
        var totalStarts = censFrames.Count - segment + 1;
        if (totalStarts < 2) return EmptyStructure("structure_insufficient_frames", options);

        // Onset-aligned starts are seeded before the uniform grid: a chorus that
        // begins off the grid must not disappear because of the sampling phase.
        var starts = BuildStructureStarts(totalStarts, onsets, options.MaximumStructureStarts);
        if (starts.Count < 2) return EmptyStructure("structure_insufficient_starts", options);

        var pairCount = (long)starts.Count * (starts.Count - 1) / 2;
        var cellsPerPair = (long)PitchClassCount * segment * PitchClassCount;
        var refinementCandidates = Math.Min(MaximumStructureRefinementCandidates,
            options.MaximumRepeatedSegments * 4);
        var refinementWindow = Math.Min(MaximumStructureRefinementWindow, Math.Max(1, segment / 2));
        var refinementPairs = (long)refinementCandidates *
            (2 * refinementWindow + 1) * (2 * refinementWindow + 1);
        var comparisonCells = (pairCount + refinementPairs) * cellsPerPair;
        if (comparisonCells > MaximumStructureComparisonCells)
            return EmptyStructure("structure_budget_exceeded", options);

        var repeats = new List<ScoredRepeat>();
        for (var firstIndex = 0; firstIndex < starts.Count - 1; firstIndex++)
        {
            var first = starts[firstIndex];
            for (var secondIndex = firstIndex + 1; secondIndex < starts.Count; secondIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var scored = ScoreSegmentPair(censFrames, first, starts[secondIndex], segment, options);
                if (scored is not null) repeats.Add(scored);
            }
        }
        if (repeats.Count == 0) return EmptyStructure("no_repeated_segment_candidate", options);

        repeats = RefineRepeats(repeats, censFrames, segment, options,
            refinementCandidates, refinementWindow, cancellationToken);

        var suppression = Math.Max(1, segment / 4);
        var selected = new List<ScoredRepeat>();
        foreach (var candidate in repeats
                     .OrderByDescending(x => x.Score)
                     .ThenBy(x => x.First)
                     .ThenBy(x => x.Second))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (selected.Count >= options.MaximumRepeatedSegments) break;
            var duplicate = selected.Any(existing =>
                Math.Abs(existing.First - candidate.First) <= suppression &&
                Math.Abs(existing.Second - candidate.Second) <= suppression);
            if (!duplicate) selected.Add(candidate);
        }
        if (selected.Count == 0) return EmptyStructure("no_distinct_repeated_segment", options);

        var candidates = selected.Select(candidate => new RepeatedSegmentCandidate(
            candidate.First,
            candidate.First + segment - 1,
            candidate.Second,
            candidate.Second + segment - 1,
            candidate.Score,
            candidate.Shift,
            rawFrames[candidate.First].StartSeconds,
            rawFrames[candidate.First + segment - 1].EndSeconds,
            rawFrames[candidate.Second].StartSeconds,
            rawFrames[candidate.Second + segment - 1].EndSeconds)).ToArray();

        var signatures = selected.Select(candidate =>
        {
            var histogram = IntervalHistogram(dominantPitches, candidate.First, segment, out _);
            return new RepeatedSegmentSignature(candidate.First, candidate.Score, histogram);
        }).ToArray();

        return new StructureFeature(
            candidates,
            signatures,
            BuildRepetitionProfile(selected.Select(x => x.Score)),
            selected[0].Score,
            segment,
            "repeated_segment_candidate_diagnostic_only");
    }

    private static List<int> BuildStructureStarts(
        int totalStarts,
        OnsetExtraction onsets,
        int capacity)
    {
        var seeds = new HashSet<int> { 0, totalStarts - 1 };
        foreach (var index in onsets.OnsetIndices
                     .Where(index => index >= 0 && index < totalStarts)
                     .OrderByDescending(index => onsets.Novelty[index])
                     .ThenBy(index => index))
        {
            if (seeds.Count >= capacity) break;
            seeds.Add(index);
        }

        var remaining = capacity - seeds.Count;
        if (remaining > 0)
        {
            var stride = Math.Max(1, (int)Math.Ceiling(totalStarts / (double)remaining));
            for (var start = 0; start < totalStarts && remaining > 0; start += stride)
            {
                if (seeds.Add(start)) remaining--;
            }
        }
        return seeds.OrderBy(index => index).ToList();
    }

    private static ScoredRepeat? ScoreSegmentPair(
        IReadOnlyList<TemporalChromaFrame> censFrames,
        int first,
        int second,
        int segment,
        Options options)
    {
        if (second < first + segment) return null;
        if (!UsableSegment(censFrames, first, segment) ||
            !UsableSegment(censFrames, second, segment))
            return null;

        var bestScore = -1d;
        var bestShift = 0;
        for (var shift = 0; shift < PitchClassCount; shift++)
        {
            var total = 0d;
            for (var offset = 0; offset < segment; offset++)
                total += Dot(censFrames[first + offset].Values,
                    censFrames[second + offset].Values, shift);
            var score = total / segment;
            if (score <= bestScore) continue;
            bestScore = score;
            bestShift = shift;
        }
        return bestScore >= options.MinimumRepetitionSimilarity
            ? new ScoredRepeat(first, second, bestScore, bestShift)
            : null;
    }

    private static List<ScoredRepeat> RefineRepeats(
        List<ScoredRepeat> repeats,
        IReadOnlyList<TemporalChromaFrame> censFrames,
        int segment,
        Options options,
        int limit,
        int window,
        CancellationToken cancellationToken)
    {
        var totalStarts = censFrames.Count - segment + 1;
        var refined = new List<ScoredRepeat>();
        foreach (var candidate in repeats
                     .OrderByDescending(x => x.Score)
                     .ThenBy(x => x.First)
                     .ThenBy(x => x.Second)
                     .Take(limit))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var best = candidate;
            var firstFrom = Math.Max(0, candidate.First - window);
            var firstTo = Math.Min(totalStarts - 1, candidate.First + window);
            var secondFrom = Math.Max(candidate.First + segment, candidate.Second - window);
            var secondTo = Math.Min(totalStarts - 1, candidate.Second + window);
            for (var first = firstFrom; first <= firstTo; first++)
            {
                for (var second = Math.Max(secondFrom, first + segment); second <= secondTo; second++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var scored = ScoreSegmentPair(censFrames, first, second, segment, options);
                    if (scored is null) continue;
                    if (scored.Score > best.Score ||
                        (scored.Score == best.Score && (scored.First < best.First ||
                                                    (scored.First == best.First && scored.Second < best.Second))))
                        best = scored;
                }
            }
            if (!refined.Any(existing => existing.First == best.First && existing.Second == best.Second))
                refined.Add(best);
        }
        return refined;
    }

    private static bool UsableSegment(IReadOnlyList<TemporalChromaFrame> frames, int start, int length)
    {
        for (var i = 0; i < length; i++)
        {
            if (L2Norm(frames[start + i].Values) <= EnergyFloor) return false;
        }
        return true;
    }

    private static double[] IntervalHistogram(
        IReadOnlyList<int> pitches,
        int start,
        int length,
        out int transitions)
    {
        var histogram = new double[MelodicBinCount];
        transitions = 0;
        for (var i = Math.Max(start + 1, 1); i < start + length; i++)
        {
            var previous = pitches[i - 1];
            var current = pitches[i];
            if (previous < 0 || current < 0) continue;
            var interval = (current - previous + PitchClassCount) % PitchClassCount;
            histogram[interval] += 1d;
            transitions++;
        }
        NormalizeL2(histogram);
        return histogram;
    }

    private static double[] BuildRepetitionProfile(IEnumerable<double> scores)
    {
        var profile = new double[StructureProfileBinCount];
        foreach (var score in scores)
        {
            var normalized = Math.Clamp((score - 0.5d) / 0.5d, 0d, 1d);
            var bin = Math.Clamp((int)Math.Floor(normalized * StructureProfileBinCount),
                0, StructureProfileBinCount - 1);
            profile[bin] += Math.Clamp(score, 0d, 1d);
        }
        NormalizeL2(profile);
        return profile;
    }

    private static double BestSignatureSimilarity(
        IReadOnlyList<RepeatedSegmentSignature> left,
        IReadOnlyList<RepeatedSegmentSignature> right)
    {
        var best = 0d;
        foreach (var a in left)
        foreach (var b in right)
            best = Math.Max(best, Cosine(a.IntervalHistogram, b.IntervalHistogram));
        return best;
    }

    private static double Dot(IReadOnlyList<double> a, IReadOnlyList<double> b)
    {
        var total = 0d;
        for (var i = 0; i < PitchClassCount; i++) total += a[i] * b[i];
        return Math.Clamp(total, 0d, 1d);
    }

    private static double Dot(IReadOnlyList<double> a, IReadOnlyList<double> b, int shift)
    {
        var normalizedShift = NormalizeTranspositionSemitones(shift);
        var total = 0d;
        for (var pitch = 0; pitch < PitchClassCount; pitch++)
            total += a[pitch] * b[(pitch + normalizedShift) % PitchClassCount];
        return Math.Clamp(total, 0d, 1d);
    }

    private static double L2Norm(IReadOnlyList<double> values)
    {
        var norm = 0d;
        for (var i = 0; i < values.Count; i++) norm += values[i] * values[i];
        return Math.Sqrt(norm);
    }

    private static void NormalizeL2(double[] values)
    {
        var norm = L2Norm(values);
        if (!double.IsFinite(norm) || norm <= EnergyFloor) return;
        for (var i = 0; i < values.Length; i++) values[i] /= norm;
    }

    private static double Cosine(IReadOnlyList<double> a, IReadOnlyList<double> b)
    {
        if (a.Count != b.Count || a.Count == 0) return 0d;
        var normA = L2Norm(a);
        var normB = L2Norm(b);
        if (!double.IsFinite(normA) || !double.IsFinite(normB) ||
            normA <= EnergyFloor || normB <= EnergyFloor)
            return 0d;
        var dot = 0d;
        for (var i = 0; i < a.Count; i++) dot += a[i] * b[i];
        return Math.Clamp(dot / (normA * normB), 0d, 1d);
    }

    private static MusicFeatureSet EmptyFeatures(string reason, Options options) => new(
        EmptyRhythm(reason, options),
        new MelodicIntervalFeature(Array.Empty<double>(), 0, options.MinimumDominantFrames, reason),
        EmptyStructure(reason, options),
        reason);

    private static RhythmicFeature EmptyRhythm(string reason, Options options) =>
        new(Array.Empty<double>(), 0, 0, options.MinimumOnsetCount, reason);

    private static StructureFeature EmptyStructure(string reason, Options options) =>
        new(Array.Empty<RepeatedSegmentCandidate>(), Array.Empty<RepeatedSegmentSignature>(),
            Array.Empty<double>(), 0, options.RepeatedSegmentFrames, reason);

    private static MusicRecognitionComparison EmptyComparison(string reason) =>
        new(false, true, false, 0, 0, 0, 0, reason);
}
