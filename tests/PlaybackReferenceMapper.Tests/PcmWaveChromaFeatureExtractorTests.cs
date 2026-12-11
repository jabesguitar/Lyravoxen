using Lyravoxen.Services;

internal static class PcmWaveChromaFeatureExtractorTests
{
    public static void Run()
    {
        var root = Path.Combine(Path.GetTempPath(), "lyravoxen-chroma-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var pitched = Path.Combine(root, "pitched.wav");
            WritePcm16(pitched, 16000, 1, 20, 261.625565);
            var extracted = PcmWaveChromaFeatureExtractor.Extract(pitched,
                new PcmChromaExtractionOptions(WindowSeconds: 1, HopSeconds: 0.5, MinimumFrames: 3));
            Check(extracted.IsComparable && extracted.Frames.Count >= 3 &&
                  extracted.AudioSha256 is { Length: 64 } &&
                  extracted.Frames.All(f => f.Values.Count == 12 &&
                      Math.Abs(Math.Sqrt(f.Values.Sum(v => v * v)) - 1) < 1e-6),
                "14.3E extrai chroma temporal normalizado de WAV PCM");
            Check(extracted.Frames.Zip(extracted.Frames.Skip(1)).All(pair =>
                      pair.First.StartSeconds < pair.Second.StartSeconds &&
                      pair.First.EndSeconds < pair.Second.EndSeconds),
                "14.3E preserva monotonicidade temporal das janelas");
            var pitchClass = Enumerable.Range(0, 12)
                .OrderByDescending(i => extracted.Frames[0].Values[i]).First();
            Check(pitchClass == 0,
                "14.3E classifica C4 no pitch-class de Dó");
            var silent = Path.Combine(root, "silent.wav");
            WritePcm16(silent, 16000, 1, 20, null);
            var silenceResult = PcmWaveChromaFeatureExtractor.Extract(silent,
                new PcmChromaExtractionOptions(WindowSeconds: 1, HopSeconds: 0.5, MinimumFrames: 3));
            Check(!silenceResult.IsComparable &&
                  silenceResult.ReasonCode == "insufficient_non_silent_chroma_frames" &&
                  silenceResult.RejectedSilentFrames >= 3,
                "14.3E rejeita silêncio sem produzir vetor cromático artificial");
            var invalid = PcmWaveChromaFeatureExtractor.Extract(pitched,
                new PcmChromaExtractionOptions(WindowSeconds: double.NaN));
            Check(!invalid.IsComparable && invalid.ReasonCode == "invalid_extraction_options",
                "14.3E rejeita opção não finita");
            var impossibleCoverage = PcmWaveChromaFeatureExtractor.Extract(pitched,
                new PcmChromaExtractionOptions(WindowSeconds: 0.5, HopSeconds: 0.25,
                    MinimumFrames: 3, MaximumSamples: 4096));
            Check(!impossibleCoverage.IsComparable &&
                  impossibleCoverage.ReasonCode == "audio_exceeds_sample_memory_limit" &&
                  impossibleCoverage.Frames.Count == 0,
                "14.3E rejeita WAV acima do limite de memória antes de alocar o buffer");
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static void WritePcm16(string path, int rate, int channels, int seconds, double? frequency)
    {
        var frames = rate * seconds;
        var dataBytes = checked(frames * channels * 2);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write("RIFF"u8);
        writer.Write(36 + dataBytes);
        writer.Write("WAVE"u8);
        writer.Write("fmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)channels);
        writer.Write(rate);
        writer.Write(rate * channels * 2);
        writer.Write((short)(channels * 2));
        writer.Write((short)16);
        writer.Write("data"u8);
        writer.Write(dataBytes);
        for (var i = 0; i < frames; i++)
        {
            var sample = frequency.HasValue
                ? (short)Math.Round(Math.Sin(2 * Math.PI * frequency.Value * i / rate) * 12000)
                : (short)0;
            for (var channel = 0; channel < channels; channel++)
                writer.Write(sample);
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
