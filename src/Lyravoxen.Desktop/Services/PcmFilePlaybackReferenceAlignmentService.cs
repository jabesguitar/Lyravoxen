// AGENTS.md is the repository's source-of-truth protocol.
using System.IO;

namespace Lyravoxen.Services;

public sealed record PcmFilePlaybackAlignmentOptions(
    PcmChromaExtractionOptions? ExtractionOptions = null,
    double MinimumSimilarity = 0.78,
    double MinimumMargin = 0.06,
    int MinimumReferenceFrames = 6,
    double MinimumPlaybackGapSeconds = 0.05,
    double MaximumAnchorGapSeconds = 20);

public sealed record PcmFilePlaybackAlignmentResult(
    bool IsComparable,
    bool NeedsReview,
    string ReasonCode,
    string? VocalAudioSha256,
    string? InstrumentalAudioSha256,
    double? VocalDurationSeconds,
    double? InstrumentalDurationSeconds,
    PcmChromaExtractionResult? VocalExtraction,
    PcmChromaExtractionResult? InstrumentalExtraction,
    PlaybackReferenceAlignmentResult? Alignment);

/// <summary>
/// End-to-end PCM WAV -> timestamped chroma -> section subsequence alignment.
/// Diagnostic-only. Requires human-reviewed vocal section boundaries and never
/// creates authenticated evidence, word cues, or projection authorization.
/// </summary>
public static class PcmFilePlaybackReferenceAlignmentService
{
    public static PcmFilePlaybackAlignmentResult AlignForReview(
        string vocalReferenceWavPath,
        string instrumentalPlaybackWavPath,
        IReadOnlyList<VocalReferenceSegment> reviewedVocalSegments,
        PcmFilePlaybackAlignmentOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(vocalReferenceWavPath) ||
            string.IsNullOrWhiteSpace(instrumentalPlaybackWavPath) ||
            reviewedVocalSegments is null)
            return Empty("invalid_file_alignment_input");

        options ??= new PcmFilePlaybackAlignmentOptions();
        if (!double.IsFinite(options.MinimumSimilarity) || options.MinimumSimilarity is < 0 or > 1 ||
            !double.IsFinite(options.MinimumMargin) || options.MinimumMargin is < 0 or > 1 ||
            options.MinimumReferenceFrames is < 3 or > 10000 ||
            !double.IsFinite(options.MinimumPlaybackGapSeconds) || options.MinimumPlaybackGapSeconds < 0 ||
            !double.IsFinite(options.MaximumAnchorGapSeconds) || options.MaximumAnchorGapSeconds <= 0)
            return Empty("invalid_file_alignment_options");
        if (reviewedVocalSegments.Count < 2)
            return Empty("insufficient_reviewed_vocal_segments");

        var extractionOptions = options.ExtractionOptions ?? new PcmChromaExtractionOptions();
        var vocal = ExtractSafely(vocalReferenceWavPath, extractionOptions, cancellationToken, out var vocalFailure);
        if (!vocal.IsComparable || vocal.Metadata is null || vocal.AudioSha256 is null)
            return Failed(vocalFailure is null ? "vocal_chroma_extraction_failed" : $"vocal_{vocalFailure}", vocal, null);

        var instrumental = ExtractSafely(instrumentalPlaybackWavPath, extractionOptions, cancellationToken, out var instrumentalFailure);
        if (!instrumental.IsComparable || instrumental.Metadata is null ||
            instrumental.AudioSha256 is null)
            return Failed(instrumentalFailure is null ? "instrumental_chroma_extraction_failed" : $"instrumental_{instrumentalFailure}", vocal, instrumental);
        if (string.Equals(vocal.AudioSha256, instrumental.AudioSha256, StringComparison.Ordinal))
            return Failed("vocal_and_instrumental_audio_are_identical", vocal, instrumental);
        if (vocal.Frames.Count < options.MinimumReferenceFrames ||
            instrumental.Frames.Count < options.MinimumReferenceFrames)
            return Failed("insufficient_extracted_chroma_frames", vocal, instrumental);
        if (Math.Abs(MedianHop(vocal.Frames) - MedianHop(instrumental.Frames)) > 1e-6)
            return Failed("incompatible_extraction_hop", vocal, instrumental);
        if (reviewedVocalSegments.Any(s => s is null ||
            s.EndSeconds > vocal.Metadata.DurationSeconds))
            return Failed("vocal_segment_outside_source_audio", vocal, instrumental);

        cancellationToken.ThrowIfCancellationRequested();
        var alignment = PlaybackReferenceAlignmentService.AlignSegments(
            vocal.Frames, instrumental.Frames, reviewedVocalSegments,
            options.MinimumSimilarity, options.MinimumMargin,
            options.MinimumReferenceFrames, options.MinimumPlaybackGapSeconds,
            options.MaximumAnchorGapSeconds);
        return new PcmFilePlaybackAlignmentResult(
            alignment.IsComparable, true, alignment.ReasonCode,
            vocal.AudioSha256, instrumental.AudioSha256,
            vocal.Metadata.DurationSeconds, instrumental.Metadata.DurationSeconds,
            vocal, instrumental, alignment);
    }

    private static PcmChromaExtractionResult ExtractSafely(
        string path, PcmChromaExtractionOptions options, CancellationToken cancellationToken,
        out string? failureCode)
    {
        try
        {
            failureCode = null;
            return PcmWaveChromaFeatureExtractor.Extract(path, options, cancellationToken);
        }
        catch (FileNotFoundException)
        {
            failureCode = "wav_file_not_found";
        }
        catch (DirectoryNotFoundException)
        {
            failureCode = "wav_directory_not_found";
        }
        catch (UnauthorizedAccessException)
        {
            failureCode = "wav_access_denied";
        }
        catch (InvalidDataException)
        {
            failureCode = "invalid_wav_data";
        }
        catch (IOException)
        {
            failureCode = "wav_read_failed";
        }

        return new PcmChromaExtractionResult(false, failureCode, null, null,
            Array.Empty<TemporalChromaFrame>(), 0);
    }

    private static double MedianHop(IReadOnlyList<TemporalChromaFrame> frames)
    {
        if (frames.Count < 2) return double.NaN;
        var hops = frames.Zip(frames.Skip(1), (left, right) =>
            right.StartSeconds - left.StartSeconds).OrderBy(value => value).ToArray();
        var middle = hops.Length / 2;
        return hops.Length % 2 == 0 ? (hops[middle - 1] + hops[middle]) / 2d : hops[middle];
    }

    private static PcmFilePlaybackAlignmentResult Failed(
        string reason, PcmChromaExtractionResult? vocal, PcmChromaExtractionResult? instrumental) =>
        new(false, true, reason,
            vocal?.AudioSha256, instrumental?.AudioSha256,
            vocal?.Metadata?.DurationSeconds, instrumental?.Metadata?.DurationSeconds,
            vocal, instrumental, null);

    private static PcmFilePlaybackAlignmentResult Empty(string reason) =>
        new(false, true, reason, null, null, null, null, null, null, null);
}
