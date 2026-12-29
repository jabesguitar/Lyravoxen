// AGENTS.md is the repository's source-of-truth protocol.
using System.Buffers.Binary;
using System.IO;

namespace Lyravoxen.Services;

public sealed record WaveAudioMetadata(
    int SampleRate,
    int Channels,
    int BitsPerSample,
    long DataBytes,
    double DurationSeconds);

/// <summary>
/// Strict, streaming RIFF/WAVE PCM metadata reader.
/// It validates container bounds and format arithmetic without loading audio payloads into memory.
/// Compressed codecs and WAVE_FORMAT_EXTENSIBLE are deliberately rejected until separately tested.
/// </summary>
public static class WaveAudioMetadataReader
{
    public static WaveAudioMetadata Read(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length < 44)
            throw new InvalidDataException("WAV file is too short to contain a complete PCM header.");

        Span<byte> header = stackalloc byte[12];
        ReadExactly(stream, header);
        if (!header[..4].SequenceEqual("RIFF"u8) || !header[8..12].SequenceEqual("WAVE"u8))
            throw new InvalidDataException("Audio container is not RIFF/WAVE.");

        var riffSize = BinaryPrimitives.ReadUInt32LittleEndian(header[4..8]);
        var riffEnd = checked((long)riffSize + 8L);
        if (riffEnd != stream.Length || riffEnd < 44)
            throw new InvalidDataException("RIFF size does not match the physical file length.");

        ushort formatTag = 0;
        ushort channels = 0;
        ushort bitsPerSample = 0;
        uint sampleRate = 0;
        uint byteRate = 0;
        ushort blockAlign = 0;
        long dataBytes = -1;
        var hasFormat = false;

        while (stream.Position + 8 <= riffEnd)
        {
            Span<byte> chunkHeader = stackalloc byte[8];
            ReadExactly(stream, chunkHeader);
            var chunkSize = BinaryPrimitives.ReadUInt32LittleEndian(chunkHeader[4..8]);
            var chunkStart = stream.Position;
            var chunkEnd = checked(chunkStart + chunkSize);
            var paddedEnd = checked(chunkEnd + (chunkSize & 1U));
            if (chunkEnd > riffEnd || paddedEnd > riffEnd)
                throw new InvalidDataException("WAV chunk exceeds the declared RIFF boundary.");

            if (chunkHeader[..4].SequenceEqual("fmt "u8))
            {
                if (hasFormat || chunkSize < 16)
                    throw new InvalidDataException("WAV format chunk is duplicated or incomplete.");
                Span<byte> format = stackalloc byte[16];
                ReadExactly(stream, format);
                formatTag = BinaryPrimitives.ReadUInt16LittleEndian(format[0..2]);
                channels = BinaryPrimitives.ReadUInt16LittleEndian(format[2..4]);
                sampleRate = BinaryPrimitives.ReadUInt32LittleEndian(format[4..8]);
                byteRate = BinaryPrimitives.ReadUInt32LittleEndian(format[8..12]);
                blockAlign = BinaryPrimitives.ReadUInt16LittleEndian(format[12..14]);
                bitsPerSample = BinaryPrimitives.ReadUInt16LittleEndian(format[14..16]);
                hasFormat = true;
            }
            else if (chunkHeader[..4].SequenceEqual("data"u8))
            {
                if (dataBytes >= 0)
                    throw new InvalidDataException("WAV contains multiple data chunks; this reader requires one contiguous PCM stream.");
                dataBytes = chunkSize;
            }

            stream.Position = paddedEnd;
        }

        if (stream.Position != riffEnd || !hasFormat || dataBytes <= 0)
            throw new InvalidDataException("WAV is missing a complete format or non-empty data chunk.");
        if (formatTag != 1)
            throw new InvalidDataException("Only uncompressed integer PCM WAV is currently supported.");
        if (channels is < 1 or > 8 || sampleRate is < 8000 or > 192000)
            throw new InvalidDataException("WAV channel count or sample rate is outside supported bounds.");
        if (bitsPerSample is not (8 or 16 or 24 or 32))
            throw new InvalidDataException("WAV PCM bit depth must be 8, 16, 24 or 32 bits.");

        var expectedBlockAlign = checked((ushort)(channels * (bitsPerSample / 8)));
        var expectedByteRate = checked(sampleRate * expectedBlockAlign);
        if (blockAlign != expectedBlockAlign || byteRate != expectedByteRate)
            throw new InvalidDataException("WAV byte rate or block alignment is inconsistent with its PCM format.");
        if (dataBytes % blockAlign != 0)
            throw new InvalidDataException("WAV data length is not aligned to complete PCM frames.");

        var duration = dataBytes / (double)byteRate;
        if (!double.IsFinite(duration) || duration <= 0)
            throw new InvalidDataException("WAV duration is invalid.");

        return new WaveAudioMetadata((int)sampleRate, channels, bitsPerSample, dataBytes, duration);
    }

    private static void ReadExactly(Stream stream, Span<byte> buffer)
    {
        var offset = 0;
        while (offset < buffer.Length)
        {
            var read = stream.Read(buffer[offset..]);
            if (read == 0)
                throw new InvalidDataException("WAV ended unexpectedly while reading a chunk header.");
            offset += read;
        }
    }
}
