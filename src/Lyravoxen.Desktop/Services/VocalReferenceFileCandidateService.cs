using System.IO;
using System.Security.Cryptography;
using Lyravoxen.Models;
using NAudio.Wave;

namespace Lyravoxen.Services;

/// <summary>
/// Creates a candidate-only identity for an explicitly selected and confirmed vocal-reference stem.
/// This does not separate vocals, infer file contents, align words, create cues, or authorize projection.
/// </summary>
public static class VocalReferenceFileCandidateService
{
    public sealed record CandidateResult(
        bool Success, string Status, string ReasonCode,
        VocalToInstrumentalRecordingIdentity? Identity,
        RecordingAudioSourceDescriptor? Source,
        long FileLength, long LastWriteUtcTicks);

    internal static Func<string, TimeSpan>? DurationReaderOverrideForTests { get; set; }

    public static CandidateResult Create(
        string? audioPath, bool userConfirmedVocalOnly,
        CancellationToken cancellationToken = default)
    {
        if (!userConfirmedVocalOnly)
            return Failure("vocal_reference_content_confirmation_required");
        if (string.IsNullOrWhiteSpace(audioPath))
            return Failure("vocal_reference_audio_path_missing");

        string fullPath;
        try { fullPath = Path.GetFullPath(audioPath); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        { return Failure("vocal_reference_audio_path_invalid"); }
        if (!File.Exists(fullPath))
            return Failure("vocal_reference_audio_file_missing");

        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var before = new FileInfo(fullPath);
            var beforeLength = before.Length;
            var beforeTicks = before.LastWriteTimeUtc.Ticks;
            string beforeHash;
            using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                beforeHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();

            cancellationToken.ThrowIfCancellationRequested();
            var duration = (DurationReaderOverrideForTests?.Invoke(fullPath) ??
                ReadDuration(fullPath)).TotalSeconds;
            cancellationToken.ThrowIfCancellationRequested();

            var after = new FileInfo(fullPath);
            if (!after.Exists || after.Length != beforeLength ||
                after.LastWriteTimeUtc.Ticks != beforeTicks)
                return Failure("vocal_reference_audio_changed_during_validation");

            string afterHash;
            using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                afterHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            if (!CryptographicOperations.FixedTimeEquals(
                    Convert.FromHexString(beforeHash), Convert.FromHexString(afterHash)))
                return Failure("vocal_reference_audio_hash_changed_during_validation");
            if (!double.IsFinite(duration) || duration <= 0.5d)
                return Failure("vocal_reference_audio_duration_invalid");

            var sourceId = "local-vocal-reference-file:" + Guid.NewGuid().ToString("N");
            var descriptor = new RecordingAudioSourceDescriptor(
                RecordingAudioSourceKind.VocalReferenceStemFile, sourceId,
                "user-selected local vocal stem; operator explicitly confirmed vocal-only content; SHA-256 verified",
                false);
            var validation = RecordingSourceProvenance.Validate(
                descriptor, VocalToInstrumentalRecordingRole.VocalReference);
            if (!validation.IsValid)
                return Failure("vocal_reference_source_" + validation.ReasonCode);

            var identity = new VocalToInstrumentalRecordingIdentity(
                Guid.NewGuid().ToString("N"), VocalToInstrumentalRecordingRole.VocalReference,
                beforeHash, duration, "explicitly selected local vocal reference file", sourceId);
            return new CandidateResult(true, "candidate", "vocal_reference_file_candidate_created",
                identity, descriptor, beforeLength, beforeTicks);
        }
        catch (OperationCanceledException) { throw; }
        catch (UnauthorizedAccessException) { return Failure("vocal_reference_audio_access_denied"); }
        catch (InvalidDataException) { return Failure("vocal_reference_audio_decode_failed"); }
        catch (IOException) { return Failure("vocal_reference_audio_read_failed"); }
        catch (Exception) { return Failure("vocal_reference_audio_validation_failed"); }
    }

    private static TimeSpan ReadDuration(string path)
    {
        using var reader = new AudioFileReader(path);
        return reader.TotalTime;
    }

    private static CandidateResult Failure(string reasonCode) =>
        new(false, "blocked", reasonCode, null, null, 0, 0);
}
