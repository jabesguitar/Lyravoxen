using System.IO;
using System.Security.Cryptography;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Builds a candidate-only chroma frame sequence from an actual captured playback recording.
/// The caller must supply an independently established recording identity; this factory never
/// invents RecordingId, source identity, or duration and never publishes cues.
/// </summary>
public static class PlaybackChromaFrameSequenceFactory
{
    public sealed record Result(
        bool Success,
        string ReasonCode,
        VocalToInstrumentalOccurrenceAssociator.FrameSequence? Sequence,
        ChromaExtractionProvenance? ExtractionProvenance,
        double DurationSeconds,
        int FrameCount);

    // Production always uses the existing decoder. Tests may inject a deterministic delegate.
    internal static Func<string, TemporalChromaFeatureExtractor.Options, CancellationToken,
        TemporalChromaFeatureExtractor.ExtractionResult>? ExtractOverrideForTests { get; set; }

    internal static TemporalChromaFeatureExtractor.ExtractionResult ExtractFrames(
        string audioPath,
        TemporalChromaFeatureExtractor.Options options,
        CancellationToken cancellationToken)
    {
        var extractor = ExtractOverrideForTests ?? TemporalChromaFeatureExtractor.Extract;
        return extractor(audioPath, options, cancellationToken);
    }

    public static Result Create(
        string? audioPath,
        VocalToInstrumentalRecordingIdentity? playbackIdentity,
        TemporalChromaFeatureExtractor.Options? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new TemporalChromaFeatureExtractor.Options();
        if (playbackIdentity is null)
            return Failure("playback_identity_missing");
        if (playbackIdentity.Role != VocalToInstrumentalRecordingRole.InstrumentalPlayback)
            return Failure("recording_role_not_instrumental_playback");
        if (string.IsNullOrWhiteSpace(playbackIdentity.RecordingId) ||
            string.IsNullOrWhiteSpace(playbackIdentity.Source) ||
            string.IsNullOrWhiteSpace(playbackIdentity.Provenance) ||
            !IsSha256(playbackIdentity.AudioSha256) ||
            !double.IsFinite(playbackIdentity.DurationSeconds) ||
            playbackIdentity.DurationSeconds <= 0)
            return Failure("playback_identity_invalid");
        if (string.IsNullOrWhiteSpace(audioPath) || !File.Exists(audioPath))
            return Failure("playback_audio_file_missing");
        var validatedAudioPath = audioPath;

        cancellationToken.ThrowIfCancellationRequested();
        string actualHash;
        try
        {
            using var stream = new FileStream(validatedAudioPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            actualHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        }
        catch (UnauthorizedAccessException)
        {
            return Failure("playback_audio_access_denied");
        }
        catch (IOException)
        {
            return Failure("playback_audio_read_failed");
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (!CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(actualHash),
                Convert.FromHexString(playbackIdentity.AudioSha256)))
            return Failure("playback_audio_hash_mismatch");

        var extraction = ExtractFrames(validatedAudioPath, options, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            using var stream = new FileStream(validatedAudioPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var postExtractionHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            if (!CryptographicOperations.FixedTimeEquals(
                    Convert.FromHexString(actualHash),
                    Convert.FromHexString(postExtractionHash)))
                return Failure("playback_audio_changed_during_extraction",
                    extraction.DurationSeconds, extraction.Frames.Count);
        }
        catch (UnauthorizedAccessException)
        {
            return Failure("playback_audio_access_denied",
                extraction.DurationSeconds, extraction.Frames.Count);
        }
        catch (IOException)
        {
            return Failure("playback_audio_read_failed",
                extraction.DurationSeconds, extraction.Frames.Count);
        }
        if (!extraction.Success)
            return Failure("playback_chroma_" + extraction.ReasonCode,
                extraction.DurationSeconds, extraction.Frames.Count);
        if (!double.IsFinite(extraction.DurationSeconds) ||
            Math.Abs(extraction.DurationSeconds - playbackIdentity.DurationSeconds) > 0.05d)
            return Failure("playback_duration_mismatch",
                extraction.DurationSeconds, extraction.Frames.Count);
        if (extraction.Frames.Count < 8)
            return Failure("playback_chroma_sequence_too_short",
                extraction.DurationSeconds, extraction.Frames.Count);

        var priorTime = double.NegativeInfinity;
        foreach (var frame in extraction.Frames)
        {
            if (frame is null || !double.IsFinite(frame.TimeSeconds) ||
                frame.TimeSeconds <= priorTime || frame.TimeSeconds < 0 ||
                frame.TimeSeconds >= extraction.DurationSeconds ||
                frame.Values is null || frame.Values.Count != ArrangementSubsequenceMatcher.PitchClassCount ||
                frame.Values.Any(value => !double.IsFinite(value) || value < 0) ||
                frame.Values.Sum() <= 1e-9)
                return Failure("playback_chroma_frames_invalid",
                    extraction.DurationSeconds, extraction.Frames.Count);
            priorTime = frame.TimeSeconds;
        }

        var provenance = ChromaExtractionProvenance.Create(options);
        var provenanceValidation = ChromaExtractionProvenance.Validate(provenance);
        if (!provenanceValidation.IsValid)
            return Failure("playback_chroma_" + provenanceValidation.ReasonCode,
                extraction.DurationSeconds, extraction.Frames.Count);

        var sequence = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
            playbackIdentity.RecordingId, actualHash,
            Array.AsReadOnly(extraction.Frames.ToArray()));
        return new Result(true, "playback_chroma_frame_sequence_created",
            sequence, provenance, extraction.DurationSeconds, extraction.Frames.Count);
    }

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private static Result Failure(
        string reason,
        double durationSeconds = 0d,
        int frameCount = 0) =>
        new(false, reason, null, null, durationSeconds, frameCount);
}
