using System.IO;
using System.Buffers.Binary;
using System.Security.Cryptography;
using NAudio.Wave;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Creates a versioned, gain-normalized exact-content identity for user-provided local audio.
/// Decoding and temporary spooling are streaming; memory use does not grow with track duration.
/// This is not a transposition/tempo-invariant arrangement matcher.
/// </summary>
public static class LocalAudioFingerprintService
{
    private const int FingerprintSampleRate = 11025;
    private const int ReadBufferSamples = 8192;
    private const string FingerprintPrefix = "sha256:v2:";
    private static readonly SemaphoreSlim FingerprintGate = new(1, 1);

    public static bool IsCacheValid(string audioPath, string? fingerprint, long cachedLength, long cachedLastWriteUtcTicks)
    {
        if (string.IsNullOrWhiteSpace(fingerprint) ||
            !fingerprint.StartsWith(FingerprintPrefix, StringComparison.Ordinal) ||
            !File.Exists(audioPath)) return false;
        var info = new FileInfo(audioPath);
        return info.Length == cachedLength && info.LastWriteTimeUtc.Ticks == cachedLastWriteUtcTicks;
    }

    public static async Task<string> EnsureFingerprintAsync(
        LibraryVideo video, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(video);
        if (string.IsNullOrWhiteSpace(video.LocalPath)) return video.AudioContentHash ?? "";
        if (!File.Exists(video.LocalPath))
            throw new FileNotFoundException("Arquivo de áudio local não encontrado.", video.LocalPath);

        if (IsCacheValid(video.LocalPath, video.AudioContentHash,
            video.AudioContentHashFileLength, video.AudioContentHashLastWriteUtcTicks))
            return video.AudioContentHash;

        var before = new FileInfo(video.LocalPath);
        var beforeLength = before.Length;
        var beforeLastWriteTicks = before.LastWriteTimeUtc.Ticks;
        var fingerprint = await CreateAsync(video.LocalPath,
            string.IsNullOrWhiteSpace(video.TrackName) ? video.Title ?? "" : video.TrackName,
            video.Artist ?? "", video.Composer ?? "", cancellationToken).ConfigureAwait(false);
        var after = new FileInfo(video.LocalPath);
        if (after.Length != beforeLength || after.LastWriteTimeUtc.Ticks != beforeLastWriteTicks)
            throw new IOException("O arquivo de áudio foi alterado durante o cálculo do fingerprint; tente novamente.");

        video.AudioContentHash = fingerprint.AudioContentHash;
        video.AudioContentHashFileLength = beforeLength;
        video.AudioContentHashLastWriteUtcTicks = beforeLastWriteTicks;
        return video.AudioContentHash;
    }

    public static async Task<MusicFingerprint> CreateAsync(
        string audioPath, string trackTitle = "", string artist = "", string composer = "",
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(audioPath);
        if (!File.Exists(audioPath)) throw new FileNotFoundException("Arquivo de áudio não encontrado.", audioPath);
        await FingerprintGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await Task.Run(
                () => Create(audioPath, trackTitle, artist, composer, cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            FingerprintGate.Release();
        }
    }

    private static MusicFingerprint Create(
        string audioPath, string trackTitle, string artist, string composer,
        CancellationToken cancellationToken)
    {
        using var reader = new AudioFileReader(audioPath);
        var format = reader.WaveFormat;
        if (format.Channels < 1 || format.SampleRate < 8000)
            throw new InvalidDataException("Formato de áudio não suportado para fingerprint local.");

        var spoolPath = Path.Combine(Path.GetTempPath(), "lyravoxen-fingerprint-" + Guid.NewGuid().ToString("N") + ".tmp");
        long frameCount = 0;
        double sumSquares = 0;
        double previousSample = 0;
        double nextOutputPosition = 0;
        var interleaved = new float[ReadBufferSamples];

        try
        {
            using (var spool = new FileStream(spoolPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                64 * 1024, FileOptions.SequentialScan))
            using (var writer = new BinaryWriter(spool))
            {
                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var read = reader.Read(interleaved, 0, interleaved.Length);
                    if (read <= 0) break;
                    var frames = read / format.Channels;
                    for (var frame = 0; frame < frames; frame++)
                    {
                        var sum = 0f;
                        for (var channel = 0; channel < format.Channels; channel++)
                            sum += interleaved[frame * format.Channels + channel];
                        var sample = (double)(sum / format.Channels);
                        sumSquares += sample * sample;

                        if (frameCount == 0)
                        {
                            writer.Write((float)sample);
                            nextOutputPosition = (double)format.SampleRate / FingerprintSampleRate;
                        }
                        else
                        {
                            while (nextOutputPosition <= frameCount)
                            {
                                var fraction = Math.Clamp(nextOutputPosition - (frameCount - 1), 0d, 1d);
                                writer.Write((float)(previousSample + (sample - previousSample) * fraction));
                                nextOutputPosition += (double)format.SampleRate / FingerprintSampleRate;
                            }
                        }

                        previousSample = sample;
                        frameCount++;
                    }
                }
                writer.Flush();
            }

            if (frameCount < format.SampleRate / 2)
                throw new InvalidDataException("O áudio é curto demais para identificar a gravação.");

            var rms = Math.Sqrt(sumSquares / frameCount);
            if (rms < 0.00001d)
                throw new InvalidDataException("O áudio está silencioso; não é possível gerar fingerprint.");

            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var encoded = new byte[sizeof(short)];
            using (var spool = new FileStream(spoolPath, FileMode.Open, FileAccess.Read, FileShare.Read,
                64 * 1024, FileOptions.SequentialScan))
            using (var samples = new BinaryReader(spool))
            {
                var sampleIndex = 0;
                while (spool.Position < spool.Length)
                {
                    if ((sampleIndex++ & 0x3FFF) == 0) cancellationToken.ThrowIfCancellationRequested();
                    var normalized = Math.Clamp(samples.ReadSingle() / rms, -4d, 4d);
                    // RMS normalization removes gain differences; 5-bit quantization absorbs PCM rounding noise.
                    var quantized = (short)Math.Clamp((int)Math.Round(normalized * 31d), -124, 124);
                    BinaryPrimitives.WriteInt16LittleEndian(encoded, quantized);
                    hash.AppendData(encoded);
                }
            }

            return new MusicFingerprint
            {
                TrackTitle = trackTitle.Trim(),
                Artist = artist.Trim(),
                Composer = composer.Trim(),
                DurationSeconds = reader.TotalTime.TotalSeconds,
                AudioContentHash = FingerprintPrefix + Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant(),
                CapturedAtUtc = DateTime.UtcNow
            };
        }
        finally
        {
            try { if (File.Exists(spoolPath)) File.Delete(spoolPath); }
            catch { /* A stale temporary spool is safe; never mask the primary decode/hash error. */ }
        }
    }
}