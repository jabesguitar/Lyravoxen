using System.IO;
using System.Buffers.Binary;
using System.Security.Cryptography;
using NAudio.Wave;
using NAudio.Dsp;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record TemporalChromaFrame(double StartSeconds, double EndSeconds, IReadOnlyList<double> Values);

/// <summary>
/// Creates a versioned, gain-normalized exact-content identity for user-provided local audio.
/// Decoding and temporary spooling are streaming; memory use does not grow with track duration.
/// A coarse transposition-invariant hash and a fine 48-segment chroma sequence are emitted for candidate discovery only.
/// The fine sequence uses bounded DTW to tolerate local tempo changes; neither signal validates or applies a sync profile.
/// </summary>
public static class LocalAudioFingerprintService
{
    private const int FingerprintSampleRate = 11025;
    private const int ReadBufferSamples = 8192;
    private const int ChromaFftSize = 4096;
    private const int TemporalFeatureHopSize = 4096;
    private const int TemporalFeatureFftSize = 4096;
    private const int TemporalFeatureFftOrder = 12;
    private const int TemporalFeatureMinFrames = 4;
    private const int TemporalFeatureMaxFrames = 24000;

    private const int ChromaFftOrder = 12;
    private const int ChromaHopSize = 2048;
    private const int ChromaSegmentCount = 12;
    private const int ChromaFeatureSegmentCount = 48;
    private const string ChromaFeaturePrefix = "chroma-features-v1:";
    private const string FingerprintPrefix = "sha256:v2:";

    /// <summary>
    /// Extracts normalized chroma frames with real timestamps. Unlike ArrangementFeatures
    /// this sequence is not aggregated into 48 track-wide bins and can support subsequence
    /// discovery. It remains candidate evidence only, never projection authority.
    /// </summary>
    public static IReadOnlyList<TemporalChromaFrame> ExtractTemporalChromaFrames(
        string audioPath, double hopSeconds = 0.25, int maximumFrames = TemporalFeatureMaxFrames)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(audioPath);
        if (!File.Exists(audioPath)) throw new FileNotFoundException("Arquivo de áudio não encontrado.", audioPath);
        if (!double.IsFinite(hopSeconds) || hopSeconds is < 0.05 or > 2.0)
            throw new ArgumentOutOfRangeException(nameof(hopSeconds));
        if (maximumFrames is < TemporalFeatureMinFrames or > TemporalFeatureMaxFrames)
            throw new ArgumentOutOfRangeException(nameof(maximumFrames));

        using var reader = new AudioFileReader(audioPath);
        var format = reader.WaveFormat;
        if (format.Channels < 1 || format.SampleRate < 8000)
            throw new InvalidDataException("Formato de áudio não suportado para features temporais.");

        var frameLength = TemporalFeatureFftSize;
        var hopSamples = Math.Max(1, (int)Math.Round(hopSeconds * format.SampleRate));
        var window = new float[frameLength];
        var fft = new Complex[frameLength];
        var chroma = new double[12];
        var interleaved = new float[ReadBufferSamples];
        var sampleFrame = 0L;
        var windowCount = 0;
        var nextFrameSample = frameLength;
        var frames = new List<TemporalChromaFrame>();
        double? previousStart = null;

        while (true)
        {
            var read = reader.Read(interleaved, 0, interleaved.Length);
            if (read <= 0) break;
            var count = read / format.Channels;
            for (var i = 0; i < count; i++)
            {
                var mono = 0f;
                for (var channel = 0; channel < format.Channels; channel++)
                    mono += interleaved[i * format.Channels + channel] / format.Channels;
                window[windowCount++] = mono;
                sampleFrame++;

                if (windowCount == frameLength)
                {
                    var end = sampleFrame / (double)format.SampleRate;
                    var start = Math.Max(0d, end - frameLength / (double)format.SampleRate);
                    if (previousStart is null || start - previousStart.Value >= hopSeconds * 0.90)
                    {
                        AccumulateChroma(window, fft, format.SampleRate, chroma);
                        var norm = Math.Sqrt(chroma.Sum(v => v * v));
                        var normalized = norm <= 1e-12
                            ? new double[12]
                            : chroma.Select(v => v / norm).ToArray();
                        frames.Add(new TemporalChromaFrame(start, end, normalized));
                        previousStart = start;
                        if (frames.Count > maximumFrames)
                            throw new InvalidDataException("Áudio excedeu o limite de frames temporais permitido.");
                    }
                    Array.Copy(window, Math.Min(hopSamples, frameLength), window, 0,
                        Math.Max(0, frameLength - Math.Min(hopSamples, frameLength)));
                    windowCount = Math.Max(0, frameLength - hopSamples);
                    if (hopSamples > frameLength)
                    {
                        windowCount = 0;
                        while (sampleFrame < nextFrameSample) { /* consumed by outer sample loop */ break; }
                    }
                }
            }
        }
        if (frames.Count < TemporalFeatureMinFrames)
            throw new InvalidDataException("Áudio insuficiente para extrair frames temporais de cromagrama.");
        return frames;
    }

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
            video.AudioContentHashFileLength, video.AudioContentHashLastWriteUtcTicks) &&
            video.ArrangementHash.StartsWith("chroma-temporal-v2:", StringComparison.Ordinal) &&
            video.ArrangementFeatures.StartsWith(ChromaFeaturePrefix, StringComparison.Ordinal))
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
        video.ArrangementHash = fingerprint.ArrangementHash;
        video.ArrangementFeatures = fingerprint.ArrangementFeatures;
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


    private static void AccumulateChroma(float[] window, Complex[] fft, int sampleRate, double[] chroma)
    {
        Array.Clear(chroma);
        Array.Clear(fft);
        for (var i = 0; i < ChromaFftSize; i++)
        {
            var hann = 0.5d - 0.5d * Math.Cos(2d * Math.PI * i / (ChromaFftSize - 1));
            fft[i].X = (float)(window[i] * hann);
            fft[i].Y = 0;
        }

        FastFourierTransform.FFT(true, ChromaFftOrder, fft);
        for (var bin = 1; bin < ChromaFftSize / 2; bin++)
        {
            var frequency = bin * (double)sampleRate / ChromaFftSize;
            if (frequency < 55d || frequency > 1800d) continue;
            var magnitude = Math.Sqrt(fft[bin].X * fft[bin].X + fft[bin].Y * fft[bin].Y);
            if (magnitude <= 0) continue;
            var midi = 69d + 12d * Math.Log2(frequency / 440d);
            var pitchClass = ((int)Math.Round(midi) % 12 + 12) % 12;
            chroma[pitchClass] += magnitude;
        }
    }

    /// <summary>Temporal pitch-class sequence canonicalized across global transposition; candidate-only, never validates a sync profile.</summary>
    private static string BuildTranspositionInvariantChromaHash(double[][] segments)
    {
        var quantized = new byte[ChromaSegmentCount][];
        for (var segment = 0; segment < ChromaSegmentCount; segment++)
        {
            var values = segments[segment];
            var total = values.Sum();
            quantized[segment] = new byte[12];
            if (!double.IsFinite(total) || total <= 1e-9) continue;
            for (var pitch = 0; pitch < 12; pitch++)
                quantized[segment][pitch] = (byte)Math.Clamp(
                    (int)Math.Round(values[pitch] / total * 15d), 0, 15);
        }

        // Choose one global pitch-class rotation for the whole temporal sequence.
        // This preserves chord order while tolerating a global transposition.
        var bestShift = 0;
        for (var shift = 1; shift < 12; shift++)
        {
            for (var segment = 0; segment < ChromaSegmentCount; segment++)
            {
                var decided = false;
                for (var pitch = 0; pitch < 12; pitch++)
                {
                    var candidate = quantized[segment][(pitch + shift) % 12];
                    var best = quantized[segment][(pitch + bestShift) % 12];
                    if (candidate == best) continue;
                    if (candidate < best) bestShift = shift;
                    decided = true;
                    break;
                }
                if (decided) break;
            }
        }

        var canonical = new byte[ChromaSegmentCount * 12];
        var offset = 0;
        for (var segment = 0; segment < ChromaSegmentCount; segment++)
        for (var pitch = 0; pitch < 12; pitch++)
            canonical[offset++] = quantized[segment][(pitch + bestShift) % 12];

        if (canonical.All(value => value == 0)) return "";
        return "chroma-temporal-v2:" + Convert.ToHexString(SHA256.HashData(canonical)).ToLowerInvariant();
    }

    /// <summary>Stores a fine-grained, transposition-neutrality-preserving sequence for candidate discovery only.</summary>
    private static string BuildArrangementFeatures(double[][] segments)
    {
        var encoded = new byte[ChromaFeatureSegmentCount * 12];
        var offset = 0;
        foreach (var values in segments)
        {
            var total = values.Sum();
            for (var pitch = 0; pitch < 12; pitch++)
            {
                encoded[offset++] = !double.IsFinite(total) || total <= 1e-9
                    ? (byte)0
                    : (byte)Math.Clamp((int)Math.Round(values[pitch] / total * 15d), 0, 15);
            }
        }
        return encoded.All(value => value == 0)
            ? ""
            : ChromaFeaturePrefix + Convert.ToBase64String(encoded);
    }

    /// <summary>
    /// Compares two local chroma sequences with a bounded dynamic-time-warping path and one global pitch rotation.
    /// The score is a candidate hint only; it must never validate or apply word timings.
    /// </summary>
    /// <summary>
    /// Candidate-only similarity. It must never validate or apply word timings.
    /// </summary>
    public static double CompareArrangementFeatures(string? left, string? right) =>
        ArrangementFeatureComparer.Compare(left, right);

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
        var chromaWindow = new float[ChromaFftSize];
        var chromaFft = new Complex[ChromaFftSize];
        var chromaSegments = Enumerable.Range(0, ChromaSegmentCount)
            .Select(_ => new double[12]).ToArray();
        var chromaFeatureSegments = Enumerable.Range(0, ChromaFeatureSegmentCount)
            .Select(_ => new double[12]).ToArray();
        var chromaWindowValues = new double[12];
        var durationSeconds = Math.Max(0.5, reader.TotalTime.TotalSeconds);
        var chromaWindowCount = 0;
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

                        chromaWindow[chromaWindowCount++] = (float)sample;
                        if (chromaWindowCount == ChromaFftSize)
                        {
                            var normalizedPosition = frameCount / (double)format.SampleRate / durationSeconds;
                            var segment = Math.Clamp((int)(normalizedPosition * ChromaSegmentCount), 0, ChromaSegmentCount - 1);
                            var featureSegment = Math.Clamp((int)(normalizedPosition * ChromaFeatureSegmentCount),
                                0, ChromaFeatureSegmentCount - 1);
                            AccumulateChroma(chromaWindow, chromaFft, format.SampleRate, chromaWindowValues);
                            for (var pitch = 0; pitch < 12; pitch++)
                            {
                                chromaSegments[segment][pitch] += chromaWindowValues[pitch];
                                chromaFeatureSegments[featureSegment][pitch] += chromaWindowValues[pitch];
                            }
                            Array.Copy(chromaWindow, ChromaHopSize, chromaWindow, 0, ChromaFftSize - ChromaHopSize);
                            chromaWindowCount = ChromaFftSize - ChromaHopSize;
                        }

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

            var arrangementHash = BuildTranspositionInvariantChromaHash(chromaSegments);
            var arrangementFeatures = BuildArrangementFeatures(chromaFeatureSegments);
            return new MusicFingerprint
            {
                TrackTitle = trackTitle.Trim(),
                Artist = artist.Trim(),
                Composer = composer.Trim(),
                DurationSeconds = reader.TotalTime.TotalSeconds,
                AudioContentHash = FingerprintPrefix + Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant(),
                ArrangementHash = arrangementHash,
                ArrangementFeatures = arrangementFeatures,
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