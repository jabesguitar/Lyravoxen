// AGENTS.md is the repository's source-of-truth protocol.
using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;

namespace Lyravoxen.Services;

public sealed record PcmChromaExtractionOptions(
    double WindowSeconds = 2.0,
    double HopSeconds = 0.25,
    int MinimumFrames = 6,
    double MinimumFrameRms = 0.001,
    long MaximumAudioBytes = 512L * 1024 * 1024,
    int MaximumSamples = 24_000_000);

public sealed record PcmChromaExtractionResult(
    bool IsComparable,
    string ReasonCode,
    WaveAudioMetadata? Metadata,
    string? AudioSha256,
    IReadOnlyList<TemporalChromaFrame> Frames,
    int RejectedSilentFrames);

/// <summary>
/// Extracts timestamped, normalized 12-bin pitch-class energy from integer PCM RIFF/WAVE.
/// Diagnostic/discovery only: this representation is not a calibrated musical confidence
/// score, does not create anchors by itself and never authorizes projection.
/// </summary>
public static class PcmWaveChromaFeatureExtractor
{
    public static PcmChromaExtractionResult Extract(
        string path,
        PcmChromaExtractionOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        options ??= new PcmChromaExtractionOptions();
        if (!double.IsFinite(options.WindowSeconds) || options.WindowSeconds is < 0.5 or > 8 ||
            !double.IsFinite(options.HopSeconds) || options.HopSeconds is < 0.05 or > 4 ||
            options.HopSeconds > options.WindowSeconds ||
            options.MinimumFrames is < 3 or > 10000 ||
            !double.IsFinite(options.MinimumFrameRms) || options.MinimumFrameRms is < 0 or > 0.1 ||
            options.MaximumAudioBytes is < 4096 or > 2L * 1024 * 1024 * 1024 ||
            options.MaximumSamples is < 4096 or > 100_000_000)
            return Empty("invalid_extraction_options");

        cancellationToken.ThrowIfCancellationRequested();
        var metadata = WaveAudioMetadataReader.Read(path);
        if (metadata.DataBytes > options.MaximumAudioBytes)
            return new(false, "audio_exceeds_extraction_size_limit", metadata, null,
                Array.Empty<TemporalChromaFrame>(), 0);

        var sampleCount = metadata.DataBytes / (metadata.BitsPerSample / 8L) / metadata.Channels;
        if (sampleCount > options.MaximumSamples)
            return new(false, "audio_exceeds_sample_memory_limit", metadata, null,
                Array.Empty<TemporalChromaFrame>(), 0);

        var hash = HashFile(path, cancellationToken);
        var samples = ReadMonoPcm(path, metadata, checked((int)sampleCount), cancellationToken);
        var sampleRate = metadata.SampleRate;
        var windowSamples = checked((int)Math.Round(options.WindowSeconds * sampleRate));
        var hopSamples = checked((int)Math.Round(options.HopSeconds * sampleRate));
        var frameCount = samples.Length < windowSamples
            ? 0
            : 1 + (samples.Length - windowSamples) / hopSamples;
        if (frameCount < options.MinimumFrames || frameCount > 200000)
            return new(false, "insufficient_or_excessive_audio_frame_coverage", metadata, hash,
                Array.Empty<TemporalChromaFrame>(), 0);

        const int fftSize = 4096;
        var bins = Math.Min(fftSize, windowSamples);
        // The FFT receives uniformly spaced samples selected from the full window.
        var effectiveSampleRate = sampleRate * (double)bins / windowSamples;
        var nyquist = effectiveSampleRate / 2d;
        var fftReal = new double[fftSize];
        var fftImaginary = new double[fftSize];
        var frames = new List<TemporalChromaFrame>(frameCount);
        var rejectedSilent = 0;

        for (var frameIndex = 0; frameIndex < frameCount; frameIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var start = checked(frameIndex * hopSamples);
            var values = new double[12];
            var squareSum = 0d;
            Array.Clear(fftReal);
            Array.Clear(fftImaginary);
            for (var i = 0; i < bins; i++)
            {
                var sourceIndex = start + (int)((long)i * windowSamples / bins);
                var sample = samples[sourceIndex];
                squareSum += sample * sample;
                var hann = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / Math.Max(1, bins - 1));
                fftReal[i] = sample * hann;
            }

            var rms = Math.Sqrt(squareSum / bins);
            if (!double.IsFinite(rms) || rms < options.MinimumFrameRms)
            {
                rejectedSilent++;
                continue;
            }

            Fft(fftReal, fftImaginary);
            for (var bin = 2; bin < fftSize / 2; bin++)
            {
                var frequency = bin * effectiveSampleRate / fftSize;
                if (frequency < 65.0 || frequency > Math.Min(2000.0, nyquist))
                    continue;
                var magnitude = Math.Sqrt(fftReal[bin] * fftReal[bin] +
                                          fftImaginary[bin] * fftImaginary[bin]);
                if (!double.IsFinite(magnitude) || magnitude <= 1e-12)
                    continue;

                var midi = 69 + 12 * Math.Log2(frequency / 440.0);
                if (!double.IsFinite(midi))
                    continue;
                var nearest = (int)Math.Round(midi);
                var pitchClass = ((nearest % 12) + 12) % 12;
                var cents = Math.Abs(midi - nearest) * 100;
                var tuningWeight = Math.Max(0, 1 - cents / 50d);
                values[pitchClass] += magnitude * tuningWeight;
            }

            var norm = Math.Sqrt(values.Sum(value => value * value));
            if (!double.IsFinite(norm) || norm <= 1e-12)
            {
                rejectedSilent++;
                continue;
            }
            for (var i = 0; i < values.Length; i++)
                values[i] /= norm;

            var startSeconds = start / (double)sampleRate;
            var endSeconds = (start + windowSamples) / (double)sampleRate;
            frames.Add(new TemporalChromaFrame(startSeconds, endSeconds, values));
        }

        if (frames.Count < options.MinimumFrames)
            return new(false, "insufficient_non_silent_chroma_frames", metadata, hash,
                frames.ToArray(), rejectedSilent);
        return new(true, "chroma_features_extracted_diagnostic_only", metadata, hash,
            frames.ToArray(), rejectedSilent);
    }

    private static double[] ReadMonoPcm(
        string path, WaveAudioMetadata metadata, int sampleCount,
        CancellationToken cancellationToken)
    {
        var result = new double[sampleCount];
        var bytesPerSample = metadata.BitsPerSample / 8;
        var blockAlign = metadata.Channels * bytesPerSample;
        var buffer = new byte[blockAlign * 4096];
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        stream.Position = FindDataOffset(path);
        long remaining = metadata.DataBytes;
        var outputIndex = 0;

        while (remaining > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var read = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
            if (read <= 0 || read % blockAlign != 0)
                throw new InvalidDataException("WAV PCM data ended at an incomplete sample frame.");
            remaining -= read;
            for (var offset = 0; offset < read; offset += blockAlign)
            {
                var mixed = 0d;
                for (var channel = 0; channel < metadata.Channels; channel++)
                {
                    var sample = DecodeSample(
                        buffer.AsSpan(offset + channel * bytesPerSample, bytesPerSample),
                        metadata.BitsPerSample);
                    mixed += sample;
                }
                result[outputIndex++] = mixed / metadata.Channels;
            }
        }
        if (outputIndex != sampleCount)
            throw new InvalidDataException("WAV sample count changed during extraction.");
        return result;
    }

    private static int FindDataOffset(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        stream.Position = 12;
        Span<byte> header = stackalloc byte[8];
        while (stream.Position + 8 <= stream.Length)
        {
            ReadExactly(stream, header);
            var size = BinaryPrimitives.ReadUInt32LittleEndian(header[4..]);
            var offset = stream.Position;
            var next = checked(offset + size + (size & 1U));
            if (next > stream.Length)
                throw new InvalidDataException("WAV chunk exceeds file bounds.");
            if (header[..4].SequenceEqual("data"u8))
                return checked((int)offset);
            stream.Position = next;
        }
        throw new InvalidDataException("WAV data chunk was not found.");
    }

    private static double DecodeSample(ReadOnlySpan<byte> sample, int bits) => bits switch
    {
        8 => (sample[0] - 128) / 128d,
        16 => BinaryPrimitives.ReadInt16LittleEndian(sample) / 32768d,
        24 => Decode24(sample),
        32 => BinaryPrimitives.ReadInt32LittleEndian(sample) / 2147483648d,
        _ => throw new InvalidDataException("Unsupported integer PCM bit depth.")
    };

    private static double Decode24(ReadOnlySpan<byte> sample)
    {
        var value = sample[0] | sample[1] << 8 | sample[2] << 16;
        if ((value & 0x800000) != 0)
            value |= unchecked((int)0xff000000);
        return value / 8388608d;
    }

    private static string HashFile(string path, CancellationToken cancellationToken)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[65536];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            sha.AppendData(buffer, 0, read);
        }
        return Convert.ToHexString(sha.GetHashAndReset()).ToLowerInvariant();
    }

    private static void Fft(double[] real, double[] imaginary)
    {
        var n = real.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            var bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1)
                j ^= bit;
            j ^= bit;
            if (i >= j)
                continue;
            (real[i], real[j]) = (real[j], real[i]);
            (imaginary[i], imaginary[j]) = (imaginary[j], imaginary[i]);
        }

        for (var length = 2; length <= n; length <<= 1)
        {
            var angle = -2 * Math.PI / length;
            var rootReal = Math.Cos(angle);
            var rootImaginary = Math.Sin(angle);
            for (var offset = 0; offset < n; offset += length)
            {
                var currentReal = 1d;
                var currentImaginary = 0d;
                for (var j = 0; j < length / 2; j++)
                {
                    var even = offset + j;
                    var odd = even + length / 2;
                    var oddReal = real[odd] * currentReal - imaginary[odd] * currentImaginary;
                    var oddImaginary = real[odd] * currentImaginary + imaginary[odd] * currentReal;
                    real[odd] = real[even] - oddReal;
                    imaginary[odd] = imaginary[even] - oddImaginary;
                    real[even] += oddReal;
                    imaginary[even] += oddImaginary;
                    var nextReal = currentReal * rootReal - currentImaginary * rootImaginary;
                    currentImaginary = currentReal * rootImaginary + currentImaginary * rootReal;
                    currentReal = nextReal;
                }
            }
        }
    }

    private static PcmChromaExtractionResult Empty(string reason) =>
        new(false, reason, null, null, Array.Empty<TemporalChromaFrame>(), 0);

    private static void ReadExactly(Stream stream, Span<byte> buffer)
    {
        var offset = 0;
        while (offset < buffer.Length)
        {
            var read = stream.Read(buffer[offset..]);
            if (read == 0)
                throw new InvalidDataException("WAV ended unexpectedly while reading a chunk.");
            offset += read;
        }
    }
}
