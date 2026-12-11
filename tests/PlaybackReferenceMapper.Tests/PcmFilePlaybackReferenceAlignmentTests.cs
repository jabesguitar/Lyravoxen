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
            WriteSectionSequence(vocal, 16000, [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23]);
            WriteSectionSequence(instrumental, 16000, [7, 18, 2, 13, 22, 5, 16, 9, 1, 20, 11, 4, 15, 0, 19, 8, 23, 6, 14, 3, 21, 10, 17, 12, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23]);
            var segments = new[]
            {
                new VocalReferenceSegment("verse", "verse-1", 0, 12),
                new VocalReferenceSegment("chorus", "chorus-1", 12, 24)
            };
            var options = new PcmFilePlaybackAlignmentOptions(
                ExtractionOptions: new PcmChromaExtractionOptions(
                    WindowSeconds: 2, HopSeconds: 0.5, MinimumFrames: 6,
                    MinimumFrameRms: 0.0001),
                MinimumSimilarity: 0.70, MinimumMargin: 0.02, MinimumReferenceFrames: 6,
                MinimumPlaybackGapSeconds: 0);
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

            var repeatedPlayback = Path.Combine(root, "repeated-instrumental.wav");
            var repeatedSequence = Enumerable.Range(0, 24).Concat(Enumerable.Range(0, 24)).ToArray();
            WriteSectionSequence(repeatedPlayback, 16000, repeatedSequence);
            var ambiguous = PcmFilePlaybackReferenceAlignmentService.AlignForReview(
                vocal, repeatedPlayback, segments, options);
            Check(!ambiguous.IsComparable && ambiguous.NeedsReview &&
                  ambiguous.Alignment is not null &&
                  ambiguous.Alignment.ReasonCode == "segment_alignment_abstained" &&
                  ambiguous.Alignment.Segments[0].ReasonCode == "subsequence_candidates_too_close",
                "14.3E.1 abstém quando duas ocorrências de playback são equivalentes");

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
                new[] { segments[0], new VocalReferenceSegment("chorus", "chorus-1", 55, 60) },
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

    private static void WriteSectionSequence(string path, int sampleRate, int[] pitchClasses)
    {
        const int secondsPerSection = 1;
        const double amplitude = 11000;
        var frames = sampleRate * pitchClasses.Length * secondsPerSection;
        var dataBytes = checked(frames * 2);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write("RIFF"u8); writer.Write(36 + dataBytes); writer.Write("WAVE"u8);
        writer.Write("fmt "u8); writer.Write(16); writer.Write((short)1); writer.Write((short)1);
        writer.Write(sampleRate); writer.Write(sampleRate * 2); writer.Write((short)2); writer.Write((short)16);
        writer.Write("data"u8); writer.Write(dataBytes);
        for (var i = 0; i < frames; i++)
        {
            var section = Math.Min(pitchClasses.Length - 1, i / sampleRate);
            var frequency = 130.812783 * Math.Pow(2, pitchClasses[section] / 12d);
            var phase = 2 * Math.PI * frequency * i / sampleRate;
            writer.Write((short)Math.Round(Math.Sin(phase) * amplitude));
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
