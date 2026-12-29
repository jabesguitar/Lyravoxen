using Lyravoxen.Services;

// V438-P14: offline-safe regression for the generic harmonic chroma contrast preprocessing
// (quadratic peak sharpening) applied only inside the shadow cascade path
// SyncCascadeV438.EvaluateChroma. Real full-mix worship audio carries a dense, nearly flat
// chroma background, so the raw cosine similarity stays high (about 0.87-0.92) even for
// completely different songs. Synthetic generic chroma only; never reads %TEMP% audio,
// never writes files. No song, artist or VideoId is referenced.
static class ChromaContrastP14Tests
{
    private const double DenseBackground = 0.45;
    private const double ChordPeak = 0.8;
    private static readonly int[] ProgressionA = { 0, 5, 7, 0, 9, 5, 7, 4, 2, 7, 0, 5, 9, 4, 7, 0 };
    // Deterministic unrelated chord sequence (fixed seed), same dense background.
    private static readonly int[] ProgressionB = BuildUnrelatedProgression(4242);

    private static int[] BuildUnrelatedProgression(int seed)
    {
        var random = new Random(seed);
        var chords = new int[48];
        for (var i = 0; i < chords.Length; i++) chords[i] = random.Next(12);
        return chords;
    }

    private static List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> DenseChords(
        int[] chords, int shift, double background)
    {
        var frames = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        for (var i = 0; i < chords.Length; i++)
        {
            var v = new double[12];
            for (var p = 0; p < 12; p++) v[p] = background;
            var root = ((chords[i] + shift) % 12 + 12) % 12;
            v[root] += ChordPeak;
            v[(root + 3 + (i % 2)) % 12] += ChordPeak * 0.7;
            v[(root + 7) % 12] += ChordPeak * 0.8;
            frames.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(i * 0.25, v));
        }
        return frames;
    }

    private static List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> DenseSong(
        int[] progression, int shift, int repeats, int framesPerChord, double background)
    {
        var frames = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        var t = 0d;
        for (var r = 0; r < repeats; r++)
            foreach (var chord in progression)
                for (var k = 0; k < framesPerChord; k++)
                {
                    var v = new double[12];
                    for (var p = 0; p < 12; p++) v[p] = background;
                    var root = ((chord + shift) % 12 + 12) % 12;
                    var minor = chord == 9 || chord == 2 || chord == 4 || chord == 3 || chord == 10 || chord == 8;
                    v[root] += ChordPeak;
                    v[(root + (minor ? 3 : 4)) % 12] += ChordPeak * 0.7;
                    v[(root + 7) % 12] += ChordPeak * 0.8;
                    // Small deterministic variation so repeated passes are not perfectly identical.
                    v[(root + 2 + r) % 12] += 0.02 * ((k + r) % 3);
                    frames.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(t, v));
                    t += 0.25;
                }
        return frames;
    }

    private static double RawCosine(IReadOnlyList<double> a, IReadOnlyList<double> b)
    {
        double dot = 0, na = 0, nb = 0;
        for (var i = 0; i < 12; i++) { dot += a[i] * b[i]; na += a[i] * a[i]; nb += b[i] * b[i]; }
        return dot / Math.Sqrt(na * nb);
    }

    public static void Run(Action<bool, string> check)
    {
        // 0. The dense background really makes raw chroma of different chords look alike.
        var frameA = DenseSong(new[] { 0 }, 0, 1, 1, DenseBackground)[0];
        var frameB = DenseSong(new[] { 1 }, 0, 1, 1, DenseBackground)[0];
        var rawChordCosine = RawCosine(frameA.Values, frameB.Values);
        var sharpA = SyncCascadeV438.SharpenChromaContrast(new[] { frameA })[0];
        var sharpB = SyncCascadeV438.SharpenChromaContrast(new[] { frameB })[0];
        var sharpChordCosine = RawCosine(sharpA.Values, sharpB.Values);
        Console.WriteLine($"V438-P14 Teste 0 acordes diferentes com fundo denso: cosseno_bruto={rawChordCosine:0.000} cosseno_apos_contraste={sharpChordCosine:0.000}");
        // The sequence-level raw score of a different progression is checked in Teste 2 (> 0.90).
        check(rawChordCosine > sharpChordCosine,
            "V438-P14 Teste 0 fundo denso: cosseno bruto entre acordes diferentes maior que depois do contraste");
        check(sharpChordCosine < rawChordCosine - 0.10,
            "V438-P14 Teste 0 contraste quadratico reduz o cosseno entre acordes diferentes");
        check(sharpA.Values.All(v => v >= 0d) && Math.Abs(Math.Sqrt(sharpA.Values.Sum(v => v * v)) - 1d) < 1e-9,
            "V438-P14 Teste 0 contraste mantem valores nao negativos e norma L2 unitaria");

        // 0b. Sharpening is invariant to pitch-class rotation and maps silence to silence.
        var rotated = new double[12];
        for (var p = 0; p < 12; p++) rotated[(p + 5) % 12] = frameA.Values[p];
        var sharpRotated = SyncCascadeV438.SharpenChromaContrast(new[] { new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(0, rotated) })[0];
        var rotationOk = true;
        for (var p = 0; p < 12; p++)
            if (Math.Abs(sharpRotated.Values[(p + 5) % 12] - sharpA.Values[p]) > 1e-12) rotationOk = false;
        var silent = SyncCascadeV438.SharpenChromaContrast(new[] { new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(0, new double[12]) })[0];
        check(rotationOk, "V438-P14 Teste 0b contraste e invariante a rotacao de tom (nao muda o deslocamento detectado)");
        check(silent.Values.All(v => v == 0d), "V438-P14 Teste 0b quadro em silencio continua em silencio");

        // 1. Same dense progression transposed by -4, -2, -1, 0, +2 semitones.
        var reference = DenseSong(ProgressionA, 0, 3, 3, DenseBackground);
        foreach (var signed in new[] { -4, -2, -1, 0, 2 })
        {
            var playback = DenseSong(ProgressionA, signed, 3, 3, DenseBackground);
            var ev = SyncCascadeV438.EvaluateChroma(reference, playback);
            Console.WriteLine($"V438-P14 Teste 1 mesma progressao densa shift_aplicado={signed}: status={ev.Status} reason={ev.ReasonCode} signed={ev.DetectedSemitoneShift?.ToString() ?? "n/a"} score={ev.Score:0.000} margin={ev.Margin:0.000}");
            check(ev.Status == "Matched" && ev.DetectedSemitoneShift == signed,
                $"V438-P14 Teste 1 progressao densa transposta em {signed} semitons e recuperada exatamente e aceita");
        }

        // 2. Different dense progression with the same dense background: must be rejected, no shift.
        var different = DenseChords(ProgressionB, 0, DenseBackground);
        var rawDifferent = TempoWarpedChromaSubsequenceMatcher.Match(reference, different,
            new TempoWarpedChromaSubsequenceMatcher.Options(AllowBoundedReferenceRests: true));
        var neg = SyncCascadeV438.EvaluateChroma(reference, different);
        var assessment = SyncCascadeV438.Evaluate(new SyncCascadeRequest("genericVideoP14", null,
            ReferenceChroma: reference, PlaybackChroma: different));
        Console.WriteLine($"V438-P14 Teste 2 progressao diferente com mesmo fundo denso: matcher_bruto={rawDifferent.Status} score_bruto={rawDifferent.Score:0.000} margin_bruto={rawDifferent.Margin:0.000}; cascata={neg.Status}/{neg.ReasonCode} signed={neg.DetectedSemitoneShift?.ToString() ?? "n/a"} score={neg.Score:0.000} margin={neg.Margin:0.000}");
        check(rawDifferent.Score > 0.90,
            "V438-P14 Teste 2 croma bruto da progressao diferente com fundo denso fica com pontuacao alta (acima de 0,90)");
        check(neg.Status == "Abstain" && neg.ReasonCode == "subsequence_score_below_threshold" && neg.DetectedSemitoneShift == null,
            "V438-P14 Teste 2 progressao diferente com fundo denso e rejeitada limpa (Abstain abaixo do limiar) sem tom");
        check(neg.Score < rawDifferent.Score - 0.05,
            "V438-P14 Teste 2 pontuacao da progressao diferente cai claramente em relacao ao cosseno bruto");
        check(!assessment.ProjectionAuthority && !assessment.VoiceAuthority,
            "V438-P14 Teste 2 avaliacao continua em sombra (projection_authority=false, voz=false)");

        // 3. Different dense progression transposed: still rejected for every transposition.
        var falseShifts = 0;
        foreach (var signed in new[] { -4, -2, -1, 2, 5 })
        {
            var other = DenseChords(ProgressionB, signed, DenseBackground);
            var ev = SyncCascadeV438.EvaluateChroma(reference, other);
            if (ev.Status == "Matched" || ev.DetectedSemitoneShift != null) falseShifts++;
            Console.WriteLine($"V438-P14 Teste 3 progressao diferente shift={signed}: status={ev.Status} signed={ev.DetectedSemitoneShift?.ToString() ?? "n/a"} score={ev.Score:0.000} margin={ev.Margin:0.000}");
        }
        check(falseShifts == 0, "V438-P14 Teste 3 progressoes diferentes transpostas: 0 falsos positivos e 0 tons falsos");

        // 4. Sparse synthetic chroma (existing P6/P11 style) still recovers shifts after contrast.
        var sparseRef = DenseSong(ProgressionA, 0, 2, 3, 0d);
        foreach (var signed in new[] { -5, -2, 0, 2, 4 })
        {
            var ev = SyncCascadeV438.EvaluateChroma(sparseRef, DenseSong(ProgressionA, signed, 2, 3, 0d));
            check(ev.Status == "Matched" && ev.DetectedSemitoneShift == signed,
                $"V438-P14 Teste 4 croma esparso transposto em {signed} semitons continua recuperado");
        }
    }
}
