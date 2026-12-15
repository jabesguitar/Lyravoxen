using System.IO;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using NAudio.Wave;
using NAudio.Dsp;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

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
    private const int ChromaFftOrder = 12;
    private const int ChromaHopSize = 2048;
    private const int ChromaSegmentCount = 12;
    private const int ChromaFeatureSegmentCount = 48;
    private const string ChromaFeaturePrefix = "chroma-features-v1:";
    private const string FingerprintPrefix = "sha256:v2:";
    private const int TemporalFeatureMinFrames = 4;

    private const int MaxTemporalChromaCacheEntries = 8;
    private const int MaxTemporalChromaCacheFrames = 96000;
    private static readonly System.Text.RegularExpressions.Regex Sha256HexRegex = new("^[0-9a-fA-F]{64}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, TemporalChromaCacheEntry> TemporalChromaCache = new();
    private static readonly object TemporalChromaCacheGate = new();

    private sealed record TemporalChromaCacheEntry(IReadOnlyList<TemporalChromaFrame> Frames, long LastAccessTicks);

    /// <summary>
    /// Extracts normalized chroma frames with real timestamps. This sequence is
    /// candidate evidence only and never creates cues or authorizes projection.
    /// </summary>
    public static IReadOnlyList<TemporalChromaFrame> ExtractTemporalChromaFrames(
        string audioPath, double hopSeconds = 0.25, int maximumFrames = TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames,
        CancellationToken cancellationToken = default) =>
        ExtractTemporalChromaFrames(audioPath, contentSha256: null, hopSeconds, maximumFrames, cancellationToken);

    /// <summary>
    /// Same as the path-only overload, but optionally reuses a bounded in-memory
    /// chroma sequence when a valid content SHA-256 is supplied. Cache entries are
    /// diagnostic-only decoded frames keyed by content hash + extraction settings.
    /// </summary>
    public static IReadOnlyList<TemporalChromaFrame> ExtractTemporalChromaFrames(
        string audioPath, string? contentSha256, double hopSeconds = 0.25,
        int maximumFrames = TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(audioPath);
        if (!File.Exists(audioPath)) throw new FileNotFoundException("Arquivo de áudio não encontrado.", audioPath);
        if (!double.IsFinite(hopSeconds) || hopSeconds is < 0.05 or > 2.0)
            throw new ArgumentOutOfRangeException(nameof(hopSeconds));
        if (maximumFrames is < TemporalFeatureMinFrames or > TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames)
            throw new ArgumentOutOfRangeException(nameof(maximumFrames));

        var cacheKey = BuildTemporalChromaCacheKey(contentSha256, hopSeconds, maximumFrames);
        if (cacheKey is not null && TryGetTemporalChromaCache(cacheKey, out var cached))
            return cached;

        var frames = ExtractTemporalChromaFramesCore(audioPath, hopSeconds, maximumFrames, cancellationToken);
        if (cacheKey is not null)
            StoreTemporalChromaCache(cacheKey, frames);
        return frames;
    }

    internal static void ClearTemporalChromaCacheForTests() => TemporalChromaCache.Clear();

    private static string? BuildTemporalChromaCacheKey(string? contentSha256, double hopSeconds, int maximumFrames)
    {
        if (string.IsNullOrWhiteSpace(contentSha256) || !Sha256HexRegex.IsMatch(contentSha256))
            return null;
        return "temporal-chroma-v1|" + contentSha256.ToLowerInvariant() + "|" +
               hopSeconds.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "|" +
               maximumFrames.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    private static bool TryGetTemporalChromaCache(string cacheKey, out IReadOnlyList<TemporalChromaFrame> frames)
    {
        if (TemporalChromaCache.TryGetValue(cacheKey, out var entry))
        {
            TemporalChromaCache[cacheKey] = entry with { LastAccessTicks = DateTime.UtcNow.Ticks };
            frames = entry.Frames;
            return true;
        }

        frames = Array.Empty<TemporalChromaFrame>();
        return false;
    }

    private static void StoreTemporalChromaCache(string cacheKey, IReadOnlyList<TemporalChromaFrame> frames)
    {
        var copy = frames.Select(frame => new TemporalChromaFrame(frame.StartSeconds, frame.EndSeconds, frame.Chroma.ToArray())).ToArray();
        var entry = new TemporalChromaCacheEntry(copy, DateTime.UtcNow.Ticks);
        lock (TemporalChromaCacheGate)
        {
            TemporalChromaCache[cacheKey] = entry;
            while (TemporalChromaCache.Count > MaxTemporalChromaCacheEntries ||
                   TemporalChromaCache.Values.Sum(value => value.Frames.Count) > MaxTemporalChromaCacheFrames)
            {
                var oldestKey = TemporalChromaCache
                    .OrderBy(pair => pair.Value.LastAccessTicks)
                    .Select(pair => pair.Key)
                    .FirstOrDefault();
                if (oldestKey is null || !TemporalChromaCache.TryRemove(oldestKey, out _))
                    break;
            }
        }
    }

    private static IReadOnlyList<TemporalChromaFrame> ExtractTemporalChromaFramesCore(
        string audioPath, double hopSeconds, int maximumFrames, CancellationToken cancellationToken)
    {
        using var reader = new AudioFileReader(audioPath);
        var format = reader.WaveFormat;
        if (format.Channels is < 1 or > 8 || format.SampleRate is < 8000 or > 384000)
            throw new InvalidDataException("Formato de áudio não suportado para features temporais.");

        var frameLength = ChromaFftSize;
        var hopSamples = Math.Max(1, (int)Math.Round(hopSeconds * format.SampleRate));
        var channelWindows = Enumerable.Range(0, format.Channels)
            .Select(_ => new float[frameLength]).ToArray();
        var fft = new Complex[frameLength];
        var channelChroma = new double[12];
        var combinedChroma = new double[12];
        var interleaved = new float[ReadBufferSamples - (ReadBufferSamples % format.Channels)];
        var sampleFrame = 0L;
        var windowCount = 0;
        var samplesToSkip = 0;
        var frames = new List<TemporalChromaFrame>();
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var read = reader.Read(interleaved, 0, interleaved.Length);
            if (read <= 0) break;
            if (read % format.Channels != 0)
                throw new InvalidDataException("Leitor retornou um bloco intercalado incompleto.");
            var completeFrames = read / format.Channels;
            for (var i = 0; i < completeFrames; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                sampleFrame++;
                if (samplesToSkip > 0)
                {
                    samplesToSkip--;
                    continue;
                }

                var interleavedOffset = i * format.Channels;
                for (var channel = 0; channel < format.Channels; channel++)
                    channelWindows[channel][windowCount] = interleaved[interleavedOffset + channel];
                windowCount++;
                if (windowCount != frameLength) continue;

                var end = sampleFrame / (double)format.SampleRate;
                // Derive both boundaries from integer sample indices. Subtracting seconds
                // can place an exact boundary infinitesimally inside the previous section.
                var start = Math.Max(0L, sampleFrame - frameLength) / (double)format.SampleRate;
                Array.Clear(combinedChroma);

                // Compute magnitudes per channel before aggregation. Averaging waveforms
                // first can cancel phase-inverted stereo channels and fabricate silence.
                for (var channel = 0; channel < format.Channels; channel++)
                {
                    AccumulateChroma(channelWindows[channel], fft, format.SampleRate, channelChroma);
                    for (var pitch = 0; pitch < 12; pitch++)
                        combinedChroma[pitch] += channelChroma[pitch] / format.Channels;
                }

                var norm = Math.Sqrt(combinedChroma.Sum(v => v * v));
                if (frames.Count >= maximumFrames)
                    throw new InvalidDataException("Áudio excedeu o limite de frames temporais permitido.");
                var normalized = norm <= 1e-12
                    ? new double[12]
                    : combinedChroma.Select(v => v / norm).ToArray();
                frames.Add(new TemporalChromaFrame(start, end, normalized));

                if (hopSamples >= frameLength)
                {
                    windowCount = 0;
                    samplesToSkip = hopSamples - frameLength;
                }
                else
                {
                    var overlap = frameLength - hopSamples;
                    foreach (var channelWindow in channelWindows)
                        Array.Copy(channelWindow, hopSamples, channelWindow, 0, overlap);
                    windowCount = overlap;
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
    public static double CompareArrangementFeatures(string? left, string? right)
    {
        if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right) ||
            !left.StartsWith(ChromaFeaturePrefix, StringComparison.Ordinal) ||
            !right.StartsWith(ChromaFeaturePrefix, StringComparison.Ordinal))
            return 0;

        byte[] a, b;
        try
        {
            a = Convert.FromBase64String(left[ChromaFeaturePrefix.Length..]);
            b = Convert.FromBase64String(right[ChromaFeaturePrefix.Length..]);
        }
        catch (FormatException) { return 0; }

        var expectedLength = ChromaFeatureSegmentCount * 12;
        if (a.Length != expectedLength || b.Length != expectedLength) return 0;

        const int band = 12;
        var best = 0d;
        for (var shift = 0; shift < 12; shift++)
        {
            var costs = new double[ChromaFeatureSegmentCount + 1, ChromaFeatureSegmentCount + 1];
            var steps = new int[ChromaFeatureSegmentCount + 1, ChromaFeatureSegmentCount + 1];
            for (var i = 0; i <= ChromaFeatureSegmentCount; i++)
            for (var j = 0; j <= ChromaFeatureSegmentCount; j++)
                costs[i, j] = double.PositiveInfinity;
            costs[0, 0] = 0;

            for (var i = 1; i <= ChromaFeatureSegmentCount; i++)
            {
                var firstJ = Math.Max(1, i - band);
                var lastJ = Math.Min(ChromaFeatureSegmentCount, i + band);
                for (var j = firstJ; j <= lastJ; j++)
                {
                    var predecessorCost = costs[i - 1, j - 1];
                    var predecessorSteps = steps[i - 1, j - 1];
                    if (costs[i - 1, j] < predecessorCost)
                    {
                        predecessorCost = costs[i - 1, j];
                        predecessorSteps = steps[i - 1, j];
                    }
                    if (costs[i, j - 1] < predecessorCost)
                    {
                        predecessorCost = costs[i, j - 1];
                        predecessorSteps = steps[i, j - 1];
                    }
                    if (!double.IsFinite(predecessorCost)) continue;

                    var dot = 0d;
                    var normA = 0d;
                    var normB = 0d;
                    for (var pitch = 0; pitch < 12; pitch++)
                    {
                        var av = a[(i - 1) * 12 + pitch];
                        var bv = b[(j - 1) * 12 + (pitch + shift) % 12];
                        dot += av * bv;
                        normA += av * av;
                        normB += bv * bv;
                    }
                    var localDistance = normA <= 0 && normB <= 0
                        ? 0d
                        : normA <= 0 || normB <= 0
                            ? 1d
                            : 1d - Math.Clamp(dot / Math.Sqrt(normA * normB), 0d, 1d);
                    costs[i, j] = predecessorCost + localDistance;
                    steps[i, j] = predecessorSteps + 1;
                }
            }

            var pathLength = steps[ChromaFeatureSegmentCount, ChromaFeatureSegmentCount];
            if (pathLength == 0) continue;
            var similarity = 1d - costs[ChromaFeatureSegmentCount, ChromaFeatureSegmentCount] / pathLength;
            best = Math.Max(best, Math.Clamp(similarity, 0d, 1d));
        }
        return best;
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