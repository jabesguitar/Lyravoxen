using System.Buffers.Binary;
using System.IO;

namespace Lyravoxen.Services;

public sealed record AudioSignalQualityReport(
    long SampleCount,
    double PeakAmplitude,
    double RmsAmplitude,
    double DcOffset,
    double ClippedSampleFraction,
    double NearSilentSampleFraction,
    bool HasClipping,
    bool HasDcOffset,
    bool IsMostlySilent,
    IReadOnlyList<string> Flags);

/// <summary>
/// Streaming diagnostic analysis for validated integer PCM WAV files.
/// Flags are advisory only and never approve/reject a stem or modify source audio.
/// </summary>
public static class WaveAudioSignalAnalyzer
{
    public const double ClippingAmplitudeThreshold = 0.999;
    public const double ClippedFractionThreshold = 0.001;
    public const double NearSilenceAmplitudeThreshold = 0.001;
    public const double MostlySilentFractionThreshold = 0.98;
    public const double MostlySilentRmsThreshold = 0.003;
    public const double DcOffsetThreshold = 0.02;

    public static AudioSignalQualityReport Analyze(string path)
    {
        var metadata = WaveAudioMetadataReader.Read(path);
        var bytesPerSample = metadata.BitsPerSample / 8;
        var dataOffset = FindDataOffset(path);
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        stream.Position = dataOffset;

        var blockAlign = metadata.Channels * bytesPerSample;
        var buffer = new byte[65536 - (65536 % blockAlign)];
        var remaining = metadata.DataBytes;
        var leftover = 0;
        long sampleCount = 0;
        long clippedCount = 0;
        long nearSilentCount = 0;
        double sum = 0;
        double sumSquares = 0;
        double peak = 0;

        while (remaining > 0)
        {
            var requested = (int)Math.Min(buffer.Length - leftover, remaining);
            var read = stream.Read(buffer, leftover, requested);
            if (read == 0)
                throw new InvalidDataException("WAV data ended unexpectedly during signal analysis.");
            remaining -= read;

            var available = leftover + read;
            var usable = available - (available % bytesPerSample);
            for (var offset = 0; offset < usable; offset += bytesPerSample)
            {
                var sample = DecodeSample(buffer.AsSpan(offset, bytesPerSample), metadata.BitsPerSample);
                var absolute = Math.Abs(sample);
                peak = Math.Max(peak, absolute);
                sum += sample;
                sumSquares += sample * sample;
                if (absolute >= ClippingAmplitudeThreshold) clippedCount++;
                if (absolute <= NearSilenceAmplitudeThreshold) nearSilentCount++;
                sampleCount++;
            }

            leftover = available - usable;
            if (leftover > 0)
                Buffer.BlockCopy(buffer, usable, buffer, 0, leftover);
        }

        if (leftover != 0 || sampleCount == 0)
            throw new InvalidDataException("WAV PCM payload ended with an incomplete or empty sample.");

        var rms = Math.Sqrt(sumSquares / sampleCount);
        var dcOffset = sum / sampleCount;
        var clippedFraction = clippedCount / (double)sampleCount;
        var nearSilentFraction = nearSilentCount / (double)sampleCount;
        var hasClipping = clippedFraction > ClippedFractionThreshold;
        var hasDcOffset = Math.Abs(dcOffset) > DcOffsetThreshold;
        var mostlySilent = nearSilentFraction >= MostlySilentFractionThreshold &&
                           rms <= MostlySilentRmsThreshold;
        var flags = new List<string>();
        if (hasClipping) flags.Add("clipping");
        if (hasDcOffset) flags.Add("dc_offset");
        if (mostlySilent) flags.Add("mostly_silent");

        return new AudioSignalQualityReport(
            sampleCount, peak, rms, dcOffset, clippedFraction, nearSilentFraction,
            hasClipping, hasDcOffset, mostlySilent, flags);
    }

    private static double DecodeSample(ReadOnlySpan<byte> sample, int bitsPerSample) =>
        bitsPerSample switch
        {
            8 => (sample[0] - 128) / 128d,
            16 => BinaryPrimitives.ReadInt16LittleEndian(sample) / 32768d,
            24 => Decode24Bit(sample),
            32 => BinaryPrimitives.ReadInt32LittleEndian(sample) / 2147483648d,
            _ => throw new InvalidDataException("Unsupported PCM bit depth for signal analysis.")
        };

    private static double Decode24Bit(ReadOnlySpan<byte> sample)
    {
        var value = sample[0] | (sample[1] << 8) | (sample[2] << 16);
        if ((value & 0x800000) != 0)
            value |= unchecked((int)0xFF000000);
        return value / 8388608d;
    }

    private static long FindDataOffset(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        stream.Position = 12;
        Span<byte> chunkHeader = stackalloc byte[8];
        while (stream.Position + 8 <= stream.Length)
        {
            ReadExactly(stream, chunkHeader);
            var size = BinaryPrimitives.ReadUInt32LittleEndian(chunkHeader[4..8]);
            var dataOffset = stream.Position;
            var next = checked(dataOffset + size + (size & 1U));
            if (next > stream.Length)
                throw new InvalidDataException("WAV chunk boundary is invalid.");
            if (chunkHeader[..4].SequenceEqual("data"u8))
                return dataOffset;
            stream.Position = next;
        }
        throw new InvalidDataException("WAV data chunk was not found.");
    }

    private static void ReadExactly(Stream stream, Span<byte> buffer)
    {
        var offset = 0;
        while (offset < buffer.Length)
        {
            var read = stream.Read(buffer[offset..]);
            if (read == 0)
                throw new InvalidDataException("WAV ended unexpectedly while locating audio data.");
            offset += read;
        }
    }
}
