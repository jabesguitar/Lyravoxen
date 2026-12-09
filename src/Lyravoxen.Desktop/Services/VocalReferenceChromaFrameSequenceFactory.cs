using System.IO;
using System.Security.Cryptography;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Extracts candidate-only chroma frames from an explicitly identified vocal reference.
/// It does not align lyrics, transfer timestamps, create cues, or authorize projection.
/// </summary>
public static class VocalReferenceChromaFrameSequenceFactory
{
    public sealed record Result(
        bool Success, string ReasonCode,
        VocalToInstrumentalOccurrenceAssociator.FrameSequence? Sequence,
        ChromaExtractionProvenance? ExtractionProvenance,
        double DurationSeconds, int FrameCount);

    internal static Func<string, TemporalChromaFeatureExtractor.Options, CancellationToken,
        TemporalChromaFeatureExtractor.ExtractionResult>? ExtractOverrideForTests { get; set; }

    public static Result Create(
        string? audioPath,
        VocalToInstrumentalRecordingIdentity? vocalIdentity,
        RecordingAudioSourceDescriptor? vocalSource,
        TemporalChromaFeatureExtractor.Options? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new TemporalChromaFeatureExtractor.Options();
        if (vocalIdentity is null)
            return Failure("vocal_reference_identity_missing");
        if (vocalIdentity.Role != VocalToInstrumentalRecordingRole.VocalReference)
            return Failure("recording_role_not_vocal_reference");
        if (string.IsNullOrWhiteSpace(vocalIdentity.RecordingId) ||
            string.IsNullOrWhiteSpace(vocalIdentity.Source) ||
            string.IsNullOrWhiteSpace(vocalIdentity.Provenance) ||
            !IsSha256(vocalIdentity.AudioSha256) ||
            !double.IsFinite(vocalIdentity.DurationSeconds) ||
            vocalIdentity.DurationSeconds <= 0)
            return Failure("vocal_reference_identity_invalid");

        var sourceValidation = RecordingSourceProvenance.Validate(
            vocalSource, VocalToInstrumentalRecordingRole.VocalReference);
        if (!sourceValidation.IsValid)
            return Failure("vocal_reference_source_" + sourceValidation.ReasonCode);
        if (!string.Equals(vocalIdentity.Provenance, vocalSource?.SourceId, StringComparison.Ordinal))
            return Failure("vocal_reference_source_provenance_mismatch");
        if (string.IsNullOrWhiteSpace(audioPath) || !File.Exists(audioPath))
            return Failure("vocal_reference_audio_file_missing");

        cancellationToken.ThrowIfCancellationRequested();
        string actualHash;
        try
        {
            using var stream = new FileStream(audioPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            actualHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        }
        catch (UnauthorizedAccessException) { return Failure("vocal_reference_audio_access_denied"); }
        catch (IOException) { return Failure("vocal_reference_audio_read_failed"); }

        cancellationToken.ThrowIfCancellationRequested();
        if (!CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(actualHash), Convert.FromHexString(vocalIdentity.AudioSha256)))
            return Failure("vocal_reference_audio_hash_mismatch");

        var extractor = ExtractOverrideForTests ?? TemporalChromaFeatureExtractor.Extract;
        var extraction = extractor(audioPath, options, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            using var stream = new FileStream(audioPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var afterHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            if (!CryptographicOperations.FixedTimeEquals(
                    Convert.FromHexString(actualHash), Convert.FromHexString(afterHash)))
                return Failure("vocal_reference_audio_changed_during_extraction",
                    extraction.DurationSeconds, extraction.Frames.Count);
        }
        catch (UnauthorizedAccessException)
        { return Failure("vocal_reference_audio_access_denied", extraction.DurationSeconds, extraction.Frames.Count); }
        catch (IOException)
        { return Failure("vocal_reference_audio_read_failed", extraction.DurationSeconds, extraction.Frames.Count); }

        if (!extraction.Success)
            return Failure("vocal_reference_chroma_" + extraction.ReasonCode,
                extraction.DurationSeconds, extraction.Frames.Count);
        if (!double.IsFinite(extraction.DurationSeconds) ||
            Math.Abs(extraction.DurationSeconds - vocalIdentity.DurationSeconds) > 0.05d)
            return Failure("vocal_reference_duration_mismatch",
                extraction.DurationSeconds, extraction.Frames.Count);
        if (extraction.Frames.Count < 8)
            return Failure("vocal_reference_chroma_sequence_too_short",
                extraction.DurationSeconds, extraction.Frames.Count);

        var priorTime = double.NegativeInfinity;
        foreach (var frame in extraction.Frames)
        {
            if (frame is null || !double.IsFinite(frame.TimeSeconds) ||
                frame.TimeSeconds <= priorTime || frame.TimeSeconds < 0 ||
                frame.TimeSeconds >= extraction.DurationSeconds ||
                frame.Values is null ||
                frame.Values.Count != ArrangementSubsequenceMatcher.PitchClassCount ||
                frame.Values.Any(value => !double.IsFinite(value) || value < 0) ||
                frame.Values.Sum() <= 1e-9)
                return Failure("vocal_reference_chroma_frames_invalid",
                    extraction.DurationSeconds, extraction.Frames.Count);
            priorTime = frame.TimeSeconds;
        }

        var provenance = ChromaExtractionProvenance.Create(options);
        var provenanceValidation = ChromaExtractionProvenance.Validate(provenance);
        if (!provenanceValidation.IsValid)
            return Failure("vocal_reference_chroma_" + provenanceValidation.ReasonCode,
                extraction.DurationSeconds, extraction.Frames.Count);

        var sequence = new VocalToInstrumentalOccurrenceAssociator.FrameSequence(
            vocalIdentity.RecordingId, actualHash,
            Array.AsReadOnly(extraction.Frames.ToArray()));
        return new Result(true, "vocal_reference_chroma_frame_sequence_created",
            sequence, provenance, extraction.DurationSeconds, extraction.Frames.Count);
    }

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private static Result Failure(string reason, double duration = 0d, int frameCount = 0) =>
        new(false, reason, null, null, duration, frameCount);
}
