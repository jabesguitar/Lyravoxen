using Lyravoxen.Services;

// V438-P17: offline-safe regression for the multi-genre real-audio stress test of the shadow
// cascade chroma path (SyncCascadeV438.EvaluateChroma). Real findings reproduced synthetically:
//  - a longer full arrangement used as reference against a shorter reduced/medley playback of the
//    same song is accepted with the correct signed semitone shift (both sequences long enough to
//    force frame pooling above the matcher's 512-frame reference limit);
//  - the swapped direction (shorter reduced playback as reference inside the longer, repetitive
//    full arrangement) finds competing occurrences and stays Ambiguous without reporting a tone
//    (no guess), exactly as the real reduced medley did in the reverse direction;
//  - a strict cross-song matrix of unrelated progressions (both directions, several transpositions)
//    yields 0 false positives;
//  - the shadow assessment never grants projection or voice authority.
// Synthetic generic chroma only; never reads %TEMP% audio, never writes files.
// No song, artist or VideoId is referenced.
static class MultiGenreChromaP17Tests
{
    private const double DenseBackground = 0.45;
    private static readonly int[] ProgressionA = { 0, 5, 7, 0, 9, 5, 7, 4, 2, 7, 0, 5, 9, 4, 7, 0 };
    private static readonly int[] ProgressionC = { 7, 4, 0, 2, 5, 9, 4, 0, 7, 11, 4, 7, 2, 5, 0, 7 };

    private static int[] Repeat(int[] progression, int repeats) =>
        Enumerable.Range(0, repeats).SelectMany(_ => progression).ToArray();

    private static int[] Unrelated(int seed, int length)
    {
        var random = new Random(seed);
        var chords = new int[length];
        for (var i = 0; i < length; i++) chords[i] = random.Next(12);
        return chords;
    }

    private static List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> DenseSong(int[] chords, int shift, int framesPerChord)
    {
        var frames = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        var t = 0d;
        foreach (var chord in chords)
            for (var k = 0; k < framesPerChord; k++)
            {
                var v = new double[12];
                for (var p = 0; p < 12; p++) v[p] = DenseBackground;
                var root = ((chord + shift) % 12 + 12) % 12;
                var minor = chord == 9 || chord == 2 || chord == 4 || chord == 3 || chord == 10 || chord == 8;
                v[root] += 0.8;
                v[(root + (minor ? 3 : 4)) % 12] += 0.56;
                v[(root + 7) % 12] += 0.64;
                v[(root + 2) % 12] += 0.02 * (k % 3);
                frames.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(t, v));
                t += 0.25;
            }
        return frames;
    }

    public static void Run(Action<bool, string> check)
    {
        // Full medley-like arrangement (two progressions, three passes each, repeated) and its
        // reduced version (two passes each). Both exceed 512 frames, so pooling is exercised.
        var fullChords = Repeat(Repeat(ProgressionA, 3).Concat(Repeat(ProgressionC, 3)).ToArray(), 3);
        var reducedChords = Repeat(Repeat(ProgressionA, 2).Concat(Repeat(ProgressionC, 2)).ToArray(), 3);
        var full = DenseSong(fullChords, 0, 12);
        check(full.Count > TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames &&
              DenseSong(reducedChords, 0, 12).Count > TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames,
            "V438-P17 Teste 1 sequencias sinteticas longas excedem o limite de 512 quadros (pooling da cascata exercitado)");

        // 1. Longer full arrangement as reference vs shorter reduced playback, transposed.
        foreach (var shift in new[] { -2, 4 })
        {
            var reduced = DenseSong(reducedChords, shift, 12);
            var ev = SyncCascadeV438.EvaluateChroma(full, reduced);
            Console.WriteLine($"V438-P17 Teste 1 arranjo completo longo -> reduzido curto shift={shift}: ref={full.Count} pb={reduced.Count} status={ev.Status} signed={ev.DetectedSemitoneShift?.ToString() ?? "n/a"} score={ev.Score:0.000} margin={ev.Margin:0.000}");
            check(ev.Status == "Matched" && ev.DetectedSemitoneShift == shift,
                $"V438-P17 Teste 1 arranjo completo (mais longo) contra playback reduzido (mais curto) aceito com tom {shift}");
        }

        // 2. Swapped durations: shorter reduced playback as reference inside the longer repetitive
        // full arrangement. Competing occurrences must keep it Ambiguous and no tone is reported.
        foreach (var shift in new[] { -2, 4 })
        {
            var reduced = DenseSong(reducedChords, shift, 12);
            var ev = SyncCascadeV438.EvaluateChroma(reduced, full);
            Console.WriteLine($"V438-P17 Teste 2 reduzido curto -> arranjo completo longo shift={shift}: ref={reduced.Count} pb={full.Count} status={ev.Status} reason={ev.ReasonCode} signed={ev.DetectedSemitoneShift?.ToString() ?? "n/a"} score={ev.Score:0.000} margin={ev.Margin:0.000}");
            check(ev.Status != "Matched" && ev.DetectedSemitoneShift == null,
                $"V438-P17 Teste 2 direcao invertida (reduzido como referencia, shift {shift}) nao aceita ocorrencia repetida e nao informa tom");
        }

        // 3. Strict cross-song negative matrix: unrelated progressions, both directions, several shifts.
        var others = new[] { Unrelated(4242, 32), Unrelated(777, 32), Unrelated(99, 32), Unrelated(2026, 32) }
            .Select(o => Repeat(o, 3)).ToArray();
        var falsePositives = 0;
        var falseShifts = 0;
        var pairs = 0;
        foreach (var chords in new[] { fullChords, reducedChords })
        {
            var song = DenseSong(chords, 0, 12);
            foreach (var other in others)
                foreach (var shift in new[] { -3, 0, 5 })
                {
                    var o = DenseSong(other, shift, 12);
                    foreach (var ev in new[] { SyncCascadeV438.EvaluateChroma(song, o), SyncCascadeV438.EvaluateChroma(o, song) })
                    {
                        pairs++;
                        if (ev.Status == "Matched") falsePositives++;
                        if (ev.DetectedSemitoneShift != null) falseShifts++;
                    }
                }
        }
        for (var i = 0; i < others.Length; i++)
            for (var j = 0; j < others.Length; j++)
            {
                if (i == j) continue;
                var ev = SyncCascadeV438.EvaluateChroma(DenseSong(others[i], 0, 12), DenseSong(others[j], 2, 12));
                pairs++;
                if (ev.Status == "Matched") falsePositives++;
                if (ev.DetectedSemitoneShift != null) falseShifts++;
            }
        Console.WriteLine($"V438-P17 Teste 3 matriz cruzada de musicas diferentes: pares={pairs} falsos_positivos={falsePositives} tons_falsos={falseShifts}");
        check(pairs >= 24 && falsePositives == 0 && falseShifts == 0,
            "V438-P17 Teste 3 matriz cruzada de progressoes diferentes: 0 falsos positivos e 0 tons falsos");

        // 4. Shadow-only authority flags.
        var assessment = SyncCascadeV438.Evaluate(new SyncCascadeRequest(
            "video-generico-p17",
            new SyncCascadeRegistration("video-generico-p17", null, true, SyncCascadeV438.AvailabilitySynced, "linha um\nlinha dois",
                new[] { new SyncCascadeCue(1.0, false), new SyncCascadeCue(2.0, false) }),
            ReferenceChroma: full,
            PlaybackChroma: DenseSong(reducedChords, -2, 12)));
        Console.WriteLine("V438-P17 Teste 4 " + assessment.Format());
        check(!assessment.ProjectionAuthority && !assessment.VoiceAuthority &&
              assessment.Format().Contains("projection_authority=False") && assessment.Format().Contains("voz=False"),
            "V438-P17 Teste 4 avaliacao continua em sombra (projection_authority=false, voz=false)");
        check(assessment.Chroma.Provided && assessment.Chroma.Status == "Matched" && assessment.DetectedSemitoneShift == -2,
            "V438-P17 Teste 4 cascata registra o tom -2 do playback reduzido apenas como evidencia em sombra");
    }
}
