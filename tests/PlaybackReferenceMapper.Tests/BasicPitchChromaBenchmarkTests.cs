using System.Text;
using Lyravoxen.Services;

/// <summary>
/// Benchmarks the two diagnostic evidence producers through the same existing
/// matcher: the current audio chroma producer (LocalAudioFingerprintService)
/// against the real Basic Pitch note evidence (pinned runtime fixtures).
/// Discovery-only; neither path proves acoustic acceptance or 6/9.
/// </summary>
internal static class BasicPitchChromaBenchmarkTests
{
    public static void Run()
    {
        var referenceAudio = Path.Combine(Path.GetTempPath(), "lyravoxen-bp-bench-ref-" + Guid.NewGuid().ToString("N") + ".wav");
        var playbackAudio = Path.Combine(Path.GetTempPath(), "lyravoxen-bp-bench-play-" + Guid.NewGuid().ToString("N") + ".wav");
        try
        {
            WriteMelodyWave(referenceAudio, 0.0, 1.0);
            WriteMelodyWave(playbackAudio, 1.0, Math.Pow(2.0, 5.0 / 12.0));

            var referenceChroma = LocalAudioFingerprintService.ExtractTemporalChromaFrames(referenceAudio, 0.25);
            var playbackChroma = LocalAudioFingerprintService.ExtractTemporalChromaFrames(playbackAudio, 0.25);
            var chromaMatch = ChromaSubsequenceAligner.AlignTempoWarped(referenceChroma, playbackChroma);
            Check(chromaMatch.IsComparable && chromaMatch.Best is { } chromaBest &&
                  chromaBest.TranspositionSemitones == 5 &&
                  Math.Abs(chromaBest.PlaybackStartSeconds - 1.0) <= 0.26,
                $"Benchmark: produtor cromático existente encontra +5 semitons e offset ~1,0 s (similaridade {chromaMatch.Best?.Similarity:F3}, margem {chromaMatch.Margin:F3})");

            var referenceNotes = BasicPitchNoteEvidenceAdapter.Parse(
                File.ReadAllText(FixturePath("ref_melody.csv")), 4.0);
            var playbackNotes = BasicPitchNoteEvidenceAdapter.Parse(
                File.ReadAllText(FixturePath("play_melody.csv")), 5.0);
            var noteMatch = ChromaSubsequenceAligner.AlignTempoWarped(referenceNotes, playbackNotes);
            Check(noteMatch.IsComparable && noteMatch.Best is { } noteBest &&
                  noteBest.TranspositionSemitones == 5 &&
                  Math.Abs(noteBest.PlaybackStartSeconds - 0.986848) <= 0.26,
                $"Benchmark: evidência real Basic Pitch encontra +5 semitons e offset ~0,99 s (similaridade {noteMatch.Best?.Similarity:F3}, margem {noteMatch.Margin:F3})");

            Check(chromaMatch.Best is { } a && noteMatch.Best is { } b &&
                  Math.Abs(a.PlaybackStartSeconds - b.PlaybackStartSeconds) <= 0.26 &&
                  a.TranspositionSemitones == b.TranspositionSemitones,
                "Benchmark: os dois produtores concordam em transposição e offset dentro de um hop pelo mesmo matcher");

            BenchmarkSectionsAgreement();
        }
        finally
        {
            File.Delete(referenceAudio);
            File.Delete(playbackAudio);
        }
    }

    /// <summary>Section-level agreement: both producers feed the existing
    /// section service; occurrence identities and per-anchor offsets must agree.</summary>
    private static void BenchmarkSectionsAgreement()
    {
        var referenceAudio = Path.Combine(Path.GetTempPath(), "lyravoxen-bp-bench-sec-ref-" + Guid.NewGuid().ToString("N") + ".wav");
        var playbackAudio = Path.Combine(Path.GetTempPath(), "lyravoxen-bp-bench-sec-play-" + Guid.NewGuid().ToString("N") + ".wav");
        try
        {
            WriteSectionsWave(referenceAudio, 0.0, 1.0);
            WriteSectionsWave(playbackAudio, 1.0, Math.Pow(2.0, 5.0 / 12.0));
            var sections = new[]
            {
                new VocalReferenceSegment("section-a", "a-1", 0.0, 4.0),
                new VocalReferenceSegment("section-b", "b-1", 4.0, 8.0)
            };

            var chromaResult = PlaybackReferenceAlignmentService.AlignSegments(
                LocalAudioFingerprintService.ExtractTemporalChromaFrames(referenceAudio, 0.25),
                LocalAudioFingerprintService.ExtractTemporalChromaFrames(playbackAudio, 0.25),
                sections);
            Check(chromaResult.IsComparable && chromaResult.Map is { } chromaMap &&
                  chromaMap.Anchors.Count >= 4 &&
                  chromaMap.Anchors.All(x => Math.Abs(x.PlaybackSeconds - x.ReferenceSeconds - 1.0) <= 0.26),
                $"Benchmark por seções: produtor cromático alinha as duas ocorrências com offset ~1,0 s ({chromaMap.Anchors.Count} âncoras)");

            var noteResult = BasicPitchNoteEvidenceAdapter.AlignSections(
                File.ReadAllText(FixturePath("ref_sections.csv")), 8.0,
                File.ReadAllText(FixturePath("play_sections.csv")), 9.0, sections);
            Check(noteResult.IsComparable && noteResult.Map is { } noteMap &&
                  noteMap.Anchors.Count >= 4 &&
                  noteMap.Anchors.All(x => Math.Abs(x.PlaybackSeconds - x.ReferenceSeconds - 1.0) <= 0.26) &&
                  noteResult.Segments.All(s => s.IsComparable),
                $"Benchmark por seções: evidência real Basic Pitch alinha as mesmas ocorrências ({noteMap.Anchors.Count} âncoras)");
        }
        finally
        {
            File.Delete(referenceAudio);
            File.Delete(playbackAudio);
        }
    }

    private static string FixturePath(string name) =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "basic-pitch", name);

    private static void WriteMelodyWave(string path, double startOffsetSeconds, double frequencyShift)
    {
        const int rate = 22050;
        double[] notes = [440d, 523.25d, 659.25d, 783.99d, 659.25d, 523.25d, 440d, 349.23d];
        const double noteDuration = 0.5;
        var totalSamples = (int)((startOffsetSeconds + notes.Length * noteDuration) * rate);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        var dataBytes = totalSamples * 2;
        writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + dataBytes);
        writer.Write(Encoding.ASCII.GetBytes("WAVE")); writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16); writer.Write((short)1); writer.Write((short)1); writer.Write(rate);
        writer.Write(rate * 2); writer.Write((short)2); writer.Write((short)16);
        writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(dataBytes);
        for (var i = 0; i < totalSamples; i++)
        {
            var time = i / (double)rate;
            double sample;
            if (time < startOffsetSeconds) sample = 0d;
            else
            {
                var noteIndex = Math.Min(notes.Length - 1, (int)((time - startOffsetSeconds) / noteDuration));
                var frequency = notes[noteIndex] * frequencyShift;
                sample = 0.6d * (Math.Sin(2d * Math.PI * frequency * time)
                    + 0.5d * Math.Sin(4d * Math.PI * frequency * time)
                    + 0.25d * Math.Sin(6d * Math.PI * frequency * time));
            }
            writer.Write((short)Math.Clamp((int)Math.Round(sample * 32767 * 0.9), short.MinValue, short.MaxValue));
        }
    }

    private static void WriteSectionsWave(string path, double startOffsetSeconds, double frequencyShift)
    {
        const int rate = 22050;
        double[] sectionA = [440d, 523.25d, 659.25d, 783.99d, 659.25d, 523.25d, 440d, 349.23d];
        double[] sectionB = [293.66d, 349.23d, 440d, 523.25d, 440d, 349.23d, 293.66d, 196d];
        var notes = sectionA.Concat(sectionB).ToArray();
        const double noteDuration = 0.5;
        var totalSamples = (int)((startOffsetSeconds + notes.Length * noteDuration) * rate);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream);
        var dataBytes = totalSamples * 2;
        writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + dataBytes);
        writer.Write(Encoding.ASCII.GetBytes("WAVE")); writer.Write(Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16); writer.Write((short)1); writer.Write((short)1); writer.Write(rate);
        writer.Write(rate * 2); writer.Write((short)2); writer.Write((short)16);
        writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(dataBytes);
        for (var i = 0; i < totalSamples; i++)
        {
            var time = i / (double)rate;
            double sample;
            if (time < startOffsetSeconds) sample = 0d;
            else
            {
                var noteIndex = Math.Min(notes.Length - 1, (int)((time - startOffsetSeconds) / noteDuration));
                var frequency = notes[noteIndex] * frequencyShift;
                sample = 0.6d * (Math.Sin(2d * Math.PI * frequency * time)
                    + 0.5d * Math.Sin(4d * Math.PI * frequency * time)
                    + 0.25d * Math.Sin(6d * Math.PI * frequency * time));
            }
            writer.Write((short)Math.Clamp((int)Math.Round(sample * 32767 * 0.9), short.MinValue, short.MaxValue));
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
