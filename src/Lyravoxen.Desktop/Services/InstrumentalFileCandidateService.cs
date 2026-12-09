using System.IO;
using System.Security.Cryptography;
using Lyravoxen.Models;
using NAudio.Wave;

namespace Lyravoxen.Services;

/// <summary>
/// Creates a candidate-only identity for a user-selected local instrumental file.
/// This does not capture a live performance, infer the audio contents, create cues,
/// invoke a mapper, or authorize projection.
/// </summary>
public static class InstrumentalFileCandidateService
{
    public sealed record CandidateResult(
        bool Success,
        string Status,
        string ReasonCode,
        VocalToInstrumentalRecordingIdentity? Identity,
        RecordingAudioSourceDescriptor? Source,
        long FileLength,
        long LastWriteUtcTicks);

    internal static Func<string, TimeSpan>? DurationReaderOverrideForTests { get; set; }

    public static CandidateResult Create(
        string? audioPath,
        bool userConfirmedInstrumentalOnly,
        CancellationToken cancellationToken = default)
    {
        if (!userConfirmedInstrumentalOnly)
            return Failure("instrumental_content_confirmation_required");
        if (string.IsNullOrWhiteSpace(audioPath))
            return Failure("instrumental_audio_path_missing");

        string fullPath;
        try { fullPath = Path.GetFullPath(audioPath); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        { return Failure("instrumental_audio_path_invalid"); }

        if (!File.Exists(fullPath))
            return Failure("instrumental_audio_file_missing");

        cancellationToken.ThrowIfCancellationRequested();
        FileInfo before;
        string beforeHash;
        try
        {
            before = new FileInfo(fullPath);
            var beforeLength = before.Length;
            var beforeTicks = before.LastWriteTimeUtc.Ticks;
            using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                beforeHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();

            cancellationToken.ThrowIfCancellationRequested();
            var duration = (DurationReaderOverrideForTests?.Invoke(fullPath) ??
                ReadDuration(fullPath)).TotalSeconds;
            cancellationToken.ThrowIfCancellationRequested();

            var after = new FileInfo(fullPath);
            if (!after.Exists || after.Length != beforeLength ||
                after.LastWriteTimeUtc.Ticks != beforeTicks)
                return Failure("instrumental_audio_changed_during_validation");

            string afterHash;
            using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                afterHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            if (!CryptographicOperations.FixedTimeEquals(
                    Convert.FromHexString(beforeHash), Convert.FromHexString(afterHash)))
                return Failure("instrumental_audio_hash_changed_during_validation");

            if (!double.IsFinite(duration) || duration <= 0.5d)
                return Failure("instrumental_audio_duration_invalid");

            var sourceId = "local-instrumental-file:" + Guid.NewGuid().ToString("N");
            var descriptor = new RecordingAudioSourceDescriptor(
                RecordingAudioSourceKind.InstrumentalStemFile,
                sourceId,
                "user-selected local file; operator explicitly confirmed instrumental-only content; SHA-256 verified",
                true);
            var sourceValidation = RecordingSourceProvenance.Validate(
                descriptor, VocalToInstrumentalRecordingRole.InstrumentalPlayback);
            if (!sourceValidation.IsValid || !sourceValidation.CanBeInstrumentalPlayback)
                return Failure("instrumental_source_" + sourceValidation.ReasonCode);

            var identity = new VocalToInstrumentalRecordingIdentity(
                Guid.NewGuid().ToString("N"),
                VocalToInstrumentalRecordingRole.InstrumentalPlayback,
                beforeHash,
                duration,
                "explicitly selected local instrumental file",
                sourceId);
            return new CandidateResult(true, "candidate", "instrumental_file_candidate_created",
                identity, descriptor, beforeLength, beforeTicks);
        }
        catch (OperationCanceledException) { throw; }
        catch (UnauthorizedAccessException) { return Failure("instrumental_audio_access_denied"); }
        catch (IOException) { return Failure("instrumental_audio_read_failed"); }
        catch (InvalidDataException) { return Failure("instrumental_audio_decode_failed"); }
        catch (Exception) { return Failure("instrumental_audio_validation_failed"); }
    }

    private static TimeSpan ReadDuration(string path)
    {
        using var reader = new AudioFileReader(path);
        return reader.TotalTime;
    }

    private static CandidateResult Failure(string reasonCode) =>
        new(false, "blocked", reasonCode, null, null, 0, 0);
}
