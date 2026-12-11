using Lyravoxen.Services;

internal static class PcmFilePlaybackReferenceAlignmentTests
{
    public static void Run()
    {
        var root = Path.Combine(Path.GetTempPath(), "lyravoxen-file-align-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var vocal = Path.Combine(root, "vocal.wav");
            var instrumental = Path.Combine(root, "instrumental.wav");
            WriteSequence(vocal, 16000, 40, 0);
            WriteSequence(instrumental, 16000, 50, 8);
            var segments = new[]
            {
                new VocalReferenceSegment("verse", "verse-1", 0, 12),
                new VocalReferenceSegment("chorus", "chorus-1", 14, 26)
            };
            var options = new PcmFilePlaybackAlignmentOptions(
                ExtractionOptions: new PcmChromaExtractionOptions(
                    WindowSeconds: 2, HopSeconds: 0.5, MinimumFrames: 6,
                    MinimumFrameRms: 0.0001),
                MinimumSimilarity: 0.70, MinimumMargin: 0.02, MinimumReferenceFrames: 6);
            var result = PcmFilePlaybackReferenceAlignmentService.AlignForReview(
                vocal, instrumental, segments, options);
            Check(result.NeedsReview && result.VocalAudioSha256 is { Length: 64 } &&
                  result.InstrumentalAudioSha256 is { Length: 64 } &&
                  result.VocalAudioSha256 != result.InstrumentalAudioSha256 &&
                  result.VocalExtraction?.Frames.Count > 0 &&
                  result.InstrumentalExtraction?.Frames.Count > 0 &&
                  result.Alignment is not null && result.Alignment.NeedsReview &&
                  result.Alignment.IsComparable && result.Alignment.Map is not null &&
                  result.Alignment.Segments.Count == 2 &&
                  result.Alignment.Segments.All(s => s.IsComparable && s.Similarity >= options.MinimumSimilarity),
                "14.3E.1 extrai ambos WAVs, preserva hashes e permanece em revisão");

            var missing = PcmFilePlaybackReferenceAlignmentService.AlignForReview(
                Path.Combine(root, "missing.wav"), instrumental, segments, options);
            Check(!missing.IsComparable && missing.ReasonCode == "vocal_wav_file_not_found",
                "14.3E.1 falha fechada quando o WAV vocal está ausente");

            var oneSection = PcmFilePlaybackReferenceAlignmentService.AlignForReview(
                vocal, instrumental, new[] { segments[0] }, options);
            Check(!oneSection.IsComparable && oneSection.ReasonCode == "insufficient_reviewed_vocal_segments",
                "14.3E.1 exige ao menos duas seções revisadas");

            var outside = PcmFilePlaybackReferenceAlignmentService.AlignForReview(
                vocal, instrumental,
                new[] { segments[0], new VocalReferenceSegment("chorus", "chorus-1", 35, 45) },
                options);
            Check(!outside.IsComparable && outside.ReasonCode == "vocal_segment_outside_source_audio",
                "14.3E.1 rejeita segmento além da duração real do WAV vocal");
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static void WriteSequence(string path, int sampleRate, int seconds, int offset)
    {
        var notes = new[] { 261.625565, 329.627557, 391.995436, 293.664768,
            349.228231, 440.0, 261.625565, 391.995436 };
        var frames = sampleRate * seconds;
        var dataBytes = checked(frames * 2);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write("RIFF"u8); writer.Write(36 + dataBytes); writer.Write("WAVE"u8);
        writer.Write("fmt "u8); writer.Write(16); writer.Write((short)1); writer.Write((short)1);
        writer.Write(sampleRate); writer.Write(sampleRate * 2); writer.Write((short)2); writer.Write((short)16);
        writer.Write("data"u8); writer.Write(dataBytes);
        for (var i = 0; i < frames; i++)
        {
            var elapsed = i / (double)sampleRate;
            var beat = (int)Math.Floor(elapsed / 1.5) + offset;
            var frequency = notes[((beat % notes.Length) + notes.Length) % notes.Length];
            writer.Write((short)Math.Round(Math.Sin(2 * Math.PI * frequency * i / sampleRate) * 12000));
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
