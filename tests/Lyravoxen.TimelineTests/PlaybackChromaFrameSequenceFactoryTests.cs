using System.Security.Cryptography;
using System.Text;
using Lyravoxen.Models;
using Lyravoxen.Services;

public static class PlaybackChromaFrameSequenceFactoryTests
{
    public static void Run()
    {
        var originalExtractor = PlaybackChromaFrameSequenceFactory.ExtractForTesting;
        try
        {
            RunFactoryCases();
            RunCancellationCase();
        }
        finally
        {
            PlaybackChromaFrameSequenceFactory.ExtractForTesting = originalExtractor;
        }
    }

    private static void RunFactoryCases()
    {
        var path = CreateWaveFile(22050, 8d);
        try
        {
            var hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
            var identity = new VocalToInstrumentalRecordingIdentity(
                "captured-instrumental-01",
                VocalToInstrumentalRecordingRole.InstrumentalPlayback,
                hash, 8d, "captured playback WAV", "loopback-capture-test-01");
            var options = new TemporalChromaFeatureExtractor.Options(
                SampleRate: 11025, FftSize: 2048, HopSize: 512, MaximumFrames: 512);

            var result = PlaybackChromaFrameSequenceFactory.Create(path, identity, options);
            Check(result.Success && result.ReasonCode == "playback_chroma_frame_sequence_created",
                "14G.3A cria sequência temporal a partir de fixture WAV sintética e identidade instrumental explícita");
            Check(result.Sequence is not null &&
                  result.Sequence.RecordingId == identity.RecordingId &&
                  result.Sequence.AudioSha256 == hash &&
                  result.Sequence.Frames.Count >= 8,
                "14G.3A preserva RecordingId, SHA-256 e frames temporais da fixture");
            Check(result.ExtractionProvenance is not null &&
                  ChromaExtractionProvenance.Validate(result.ExtractionProvenance).IsValid,
                "14G.3A registra proveniência versionada da extração cromática");

            var wrongRole = PlaybackChromaFrameSequenceFactory.Create(
                path, identity with { Role = VocalToInstrumentalRecordingRole.VocalReference }, options);
            Check(!wrongRole.Success && wrongRole.ReasonCode == "recording_role_not_instrumental_playback",
                "14G.3B rejeita gravação vocal apresentada como playback instrumental");

            var wrongHash = PlaybackChromaFrameSequenceFactory.Create(
                path, identity with { AudioSha256 = new string('a', 64) }, options);
            Check(!wrongHash.Success && wrongHash.ReasonCode == "playback_audio_hash_mismatch",
                "14G.3 rejeita arquivo que não corresponde ao hash da identidade de playback");

            var wrongDuration = PlaybackChromaFrameSequenceFactory.Create(
                path, identity with { DurationSeconds = 7.5d }, options);
            Check(!wrongDuration.Success && wrongDuration.ReasonCode == "playback_duration_mismatch",
                "14G.3 rejeita duração divergente da gravação instrumental");

            var missingIdentity = PlaybackChromaFrameSequenceFactory.Create(path, null, options);
            Check(!missingIdentity.Success && missingIdentity.ReasonCode == "playback_identity_missing",
                "14G.3B não inventa identidade quando ela não foi fornecida");

            var missingFile = PlaybackChromaFrameSequenceFactory.Create(
                path + ".missing", identity, options);
            Check(!missingFile.Success && missingFile.ReasonCode == "playback_audio_file_missing",
                "14G.3B abstém quando o arquivo de captura não existe");
        }
        finally
        {
            try { File.Delete(path); } catch { }
        }
    }

    private static void RunCancellationCase()
    {
        var path = CreateWaveFile(22050, 8d);
        try
        {
            var hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
            var identity = new VocalToInstrumentalRecordingIdentity(
                "cancel-test-recording",
                VocalToInstrumentalRecordingRole.InstrumentalPlayback,
                hash, 8d, "synthetic fixture only", "test-cancellation");
            var options = new TemporalChromaFeatureExtractor.Options(
                SampleRate: 11025, FftSize: 2048, HopSize: 512, MaximumFrames: 512);

            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();
            var cancelledBeforeWork = false;
            try
            {
                PlaybackChromaFrameSequenceFactory.Create(path, identity, options, cancelled.Token);
            }
            catch (OperationCanceledException) { cancelledBeforeWork = true; }
            Check(cancelledBeforeWork,
                "14G.3B respeita cancelamento antes de iniciar hash/extração");

            var extractionCancelled = false;
            using var duringExtraction = new CancellationTokenSource();
            PlaybackChromaFrameSequenceFactory.ExtractForTesting = (audioPath, extractionOptions, token) =>
            {
                duringExtraction.Cancel();
                token.ThrowIfCancellationRequested();
                return TemporalChromaFeatureExtractor.Extract(audioPath, extractionOptions, token);
            };
            try
            {
                PlaybackChromaFrameSequenceFactory.Create(path, identity, options, duringExtraction.Token);
            }
            catch (OperationCanceledException) { extractionCancelled = true; }
            Check(extractionCancelled,
                "14G.3B propaga cancelamento durante a extração cromática");
        }
        finally
        {
            PlaybackChromaFrameSequenceFactory.ExtractForTesting = TemporalChromaFeatureExtractor.Extract;
            try { File.Delete(path); } catch { }
        }
    }

    private static string CreateWaveFile(int sampleRate, double durationSeconds)
    {
        var path = Path.Combine(Path.GetTempPath(),
            "lyravoxen-playback-chroma-" + Guid.NewGuid().ToString("N") + ".wav");
        var frameCount = (int)Math.Round(sampleRate * durationSeconds);
        var dataLength = checked(frameCount * sizeof(short));
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write(Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataLength);
        writer.Write(Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(sampleRate);
        writer.Write(sampleRate * sizeof(short));
        writer.Write((short)sizeof(short));
        writer.Write((short)16);
        writer.Write(Encoding.ASCII.GetBytes("data"));
        writer.Write(dataLength);
        for (var index = 0; index < frameCount; index++)
        {
            var time = index / (double)sampleRate;
            var sample = 0.28d * Math.Sin(2d * Math.PI * 220d * time) +
                         0.22d * Math.Sin(2d * Math.PI * 277.18d * time) +
                         0.18d * Math.Sin(2d * Math.PI * 329.63d * time);
            writer.Write((short)Math.Clamp(
                (int)Math.Round(sample * short.MaxValue), short.MinValue, short.MaxValue));
        }
        return path;
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
