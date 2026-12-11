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
            WriteHarmonicSections(vocal, 16000, [new[] { 0, 4, 7 }, new[] { 2, 5, 9 }], secondsPerSection: 16);
            WriteHarmonicSections(instrumental, 16000, [new[] { 0, 1, 6 }, new[] { 0, 4, 7 }, new[] { 2, 4, 11 }, new[] { 2, 5, 9 }], secondsPerSection: 16);
            var segments = new[]
            {
                new VocalReferenceSegment("verse", "verse-1", 0, 16, MinimumPlaybackStartSeconds: 32, MaximumPlaybackStartSeconds: 32),
                new VocalReferenceSegment("chorus", "chorus-1", 16, 32, MinimumPlaybackStartSeconds: 48, MaximumPlaybackStartSeconds: 48)
            };
            var options = new PcmFilePlaybackAlignmentOptions(
                ExtractionOptions: new PcmChromaExtractionOptions(
                    WindowSeconds: 2, HopSeconds: 0.5, MinimumFrames: 6,
                    MinimumFrameRms: 0.0001),
                MinimumSimilarity: 0.70, MinimumMargin: 0.02, MinimumReferenceFrames: 6,
                MinimumPlaybackGapSeconds: 0);
            var result = PcmFilePlaybackReferenceAlignmentService.AlignForReview(
                vocal, instrumental, segments, options);
            Check(result.NeedsReview, "14.3E.1 mantém saída marcada para revisão");
            Check(result.VocalAudioSha256 is { Length: 64 } &&
                  result.InstrumentalAudioSha256 is { Length: 64 } &&
                  result.VocalAudioSha256 != result.InstrumentalAudioSha256,
                "14.3E.1 preserva hashes distintos dos WAVs");
            Check(result.VocalExtraction?.Frames.Count > 0 &&
                  result.InstrumentalExtraction?.Frames.Count > 0,
                $"14.3E.1 extrai frames dos dois WAVs (vocal={result.VocalExtraction?.Frames.Count ?? 0}, instrumental={result.InstrumentalExtraction?.Frames.Count ?? 0})");
            Check(result.Alignment is not null,
                $"14.3E.1 produz diagnóstico do alinhador (reason={result.Alignment?.ReasonCode ?? result.ReasonCode})");
            Check(result.Alignment?.IsComparable == true && result.Alignment.Map is not null,
                $"14.3E.1 alinhamento comparável (reason={result.Alignment?.ReasonCode}, " +
                $"segments={string.Join(";", result.Alignment?.Segments.Select(x => $"{{{x.SectionId},start={x.PlaybackStartSeconds},index={x.PlaybackStartIndex},sim={x.Similarity},margin={x.Margin},reason={x.ReasonCode}}}") ?? Array.Empty<string>())}, " +
                $"anchors={string.Join(";", result.Alignment?.Map?.Anchors.Select(x => $"{{ref={x.ReferenceSeconds},play={x.PlaybackSeconds},section={x.SectionId}}}") ?? Array.Empty<string>())})");
            Check(result.Alignment?.Segments.Count == 2 &&
                  result.Alignment.Segments.All(s => s.IsComparable && s.Similarity >= options.MinimumSimilarity),
                "14.3E.1 duas seções comparáveis com similaridade acima do limiar");

            var repeatedPlayback = Path.Combine(root, "repeated-instrumental.wav");
            WriteHarmonicSections(repeatedPlayback, 16000, [new[] { 0, 4, 7 }, new[] { 2, 5, 9 }, new[] { 0, 4, 7 }, new[] { 2, 5, 9 }], secondsPerSection: 16);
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
                new[] { segments[0], new VocalReferenceSegment("chorus", "chorus-1", 31, 38) },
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

    private static void WriteHarmonicSections(string path, int sampleRate, int[][] sectionPitchClasses, int secondsPerSection)
    {
        const double amplitudePerTone = 3500;
        var frames = sampleRate * secondsPerSection * sectionPitchClasses.Length;
        var dataBytes = checked(frames * 2);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        writer.Write("RIFF"u8); writer.Write(36 + dataBytes); writer.Write("WAVE"u8);
        writer.Write("fmt "u8); writer.Write(16); writer.Write((short)1); writer.Write((short)1);
        writer.Write(sampleRate); writer.Write(sampleRate * 2); writer.Write((short)2); writer.Write((short)16);
        writer.Write("data"u8); writer.Write(dataBytes);
        for (var i = 0; i < frames; i++)
        {
            var section = Math.Min(sectionPitchClasses.Length - 1, i / (sampleRate * secondsPerSection));
            var sample = 0d;
            foreach (var pitchClass in sectionPitchClasses[section])
            {
                var frequency = 130.812783 * Math.Pow(2, pitchClass / 12d);
                sample += Math.Sin(2 * Math.PI * frequency * i / sampleRate) * amplitudePerTone;
            }
            writer.Write((short)Math.Clamp(Math.Round(sample), short.MinValue, short.MaxValue));
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
