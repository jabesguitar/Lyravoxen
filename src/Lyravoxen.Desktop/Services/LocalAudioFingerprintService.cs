using System.IO;
using System.Buffers.Binary;
using System.Security.Cryptography;
using NAudio.Wave;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Generates a deterministic fingerprint of locally supplied audio content.
/// It is an exact-content identity signal, not a transposition/tempo-invariant arrangement matcher.
/// Audio is decoded locally; no network or external service is used.
/// </summary>
public static class LocalAudioFingerprintService
{
    private const int FingerprintSampleRate = 11025;
    private const int ReadBufferSamples = 8192;
    private static readonly SemaphoreSlim FingerprintGate = new(1, 1);

    public static bool IsCacheValid(string audioPath, string? fingerprint, long cachedLength, long cachedLastWriteUtcTicks)
    {
        if (string.IsNullOrWhiteSpace(fingerprint) || !File.Exists(audioPath)) return false;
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

        var mono = new List<float>(Math.Max(1, (int)(reader.TotalTime.TotalSeconds * format.SampleRate)));
        var interleaved = new float[ReadBufferSamples];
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
                mono.Add(sum / format.Channels);
            }
        }

        if (mono.Count < format.SampleRate / 2)
            throw new InvalidDataException("O áudio é curto demais para identificar a gravação.");

        var sumSquares = 0d;
        foreach (var sample in mono) sumSquares += (double)sample * sample;
        var rms = Math.Sqrt(sumSquares / mono.Count);
        if (rms < 0.00001d)
            throw new InvalidDataException("O áudio está silencioso; não é possível gerar fingerprint.");

        var outputCount = Math.Max(1, (int)Math.Round(mono.Count * (double)FingerprintSampleRate / format.SampleRate));
        var bytes = new byte[checked(outputCount * sizeof(short))];
        for (var i = 0; i < outputCount; i++)
        {
            if ((i & 0x3FFF) == 0) cancellationToken.ThrowIfCancellationRequested();
            var sourcePosition = i * (double)format.SampleRate / FingerprintSampleRate;
            var left = Math.Min((int)sourcePosition, mono.Count - 1);
            var right = Math.Min(left + 1, mono.Count - 1);
            var fraction = sourcePosition - left;
            var normalized = Math.Clamp(
                (mono[left] + (mono[right] - mono[left]) * fraction) / rms, -4d, 4d);
            // RMS normalization removes gain differences; 5-bit quantization absorbs PCM rounding noise.
            var quantized = (short)Math.Clamp((int)Math.Round(normalized * 31d), -124, 124);
            BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i * 2, 2), quantized);
        }

        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        return new MusicFingerprint
        {
            TrackTitle = trackTitle.Trim(),
            Artist = artist.Trim(),
            Composer = composer.Trim(),
            DurationSeconds = reader.TotalTime.TotalSeconds,
            AudioContentHash = "sha256:" + hash,
            CapturedAtUtc = DateTime.UtcNow
        };
    }
}