using System.Text;
using Lyravoxen.Services;

internal static class LocalAudioFingerprintServiceTests
{
    public static void Run()
    {
        var audioPath = Path.Combine(Path.GetTempPath(), "lyravoxen-chroma-" + Guid.NewGuid().ToString("N") + ".wav");
        var silencePath = Path.Combine(Path.GetTempPath(), "lyravoxen-silence-" + Guid.NewGuid().ToString("N") + ".wav");
        try
        {
            WritePcmWave(audioPath, silence: false);
            var frames = LocalAudioFingerprintService.ExtractTemporalChromaFrames(audioPath, hopSeconds: 0.25);
            Check(frames.Count >= 20,
                "14.3B decodifica WAV PCM e extrai sequência temporal suficiente");
            Check(frames.All(frame => frame.Values.Count == 12 &&
                    frame.Values.All(value => double.IsFinite(value) && value >= 0)) &&
                  frames.Zip(frames.Skip(1)).All(pair =>
                    pair.First.StartSeconds < pair.Second.StartSeconds &&
                    pair.First.EndSeconds < pair.Second.EndSeconds),
                "14.3B preserva timestamps monotônicos e vetores cromáticos válidos");
            Check(frames.Any(frame => Math.Sqrt(frame.Values.Sum(value => value * value)) > 0.9),
                "14.3B extrai evidência cromática não nula de sinal musical sintético");

            WritePcmWave(silencePath, silence: true);
            var silentFrames = LocalAudioFingerprintService.ExtractTemporalChromaFrames(silencePath, hopSeconds: 0.25);
            Check(silentFrames.Count >= 20 &&
                  silentFrames.All(frame => frame.Values.All(value => value == 0)),
                "14.3B representa silêncio como cromagrama nulo, sem inventar notas");
        }
        finally
        {
            try { if (File.Exists(audioPath)) File.Delete(audioPath); } catch { }
            try { if (File.Exists(silencePath)) File.Delete(silencePath); } catch { }
        }
    }

    private static void WritePcmWave(string path, bool silence)
    {
        const int sampleRate = 22050;
        const int channels = 1;
        const short bitsPerSample = 16;
        const int seconds = 6;
        var sampleCount = sampleRate * seconds;
        var dataBytes = sampleCount * channels * bitsPerSample / 8;
        var frequencies = new[] { 220d, 261.63d, 329.63d, 392d };

        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write(Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataBytes);
        writer.Write(Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)channels);
        writer.Write(sampleRate);
        writer.Write(sampleRate * channels * bitsPerSample / 8);
        writer.Write((short)(channels * bitsPerSample / 8));
        writer.Write(bitsPerSample);
        writer.Write(Encoding.ASCII.GetBytes("data"));
        writer.Write(dataBytes);

        for (var i = 0; i < sampleCount; i++)
        {
            var time = i / (double)sampleRate;
            var frequency = frequencies[Math.Min(frequencies.Length - 1, (int)(time / 1.5))];
            var sample = silence ? 0d : 0.45d * Math.Sin(2d * Math.PI * frequency * time);
            writer.Write((short)Math.Clamp((int)Math.Round(sample * short.MaxValue), short.MinValue, short.MaxValue));
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
