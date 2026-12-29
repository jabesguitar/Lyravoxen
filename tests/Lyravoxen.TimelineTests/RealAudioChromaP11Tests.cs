using Lyravoxen.Services;

// V438-P11: offline-safe regression for the real-audio findings in the shadow cascade chroma path.
// Real YouTube audio begins or ends with silent chroma frames, and a full song at the default
// 0.25 s hop exceeds the matcher's 512-frame reference limit. Before V438-P11 the cascade
// abstained (reference_low_energy_frame / sequence_frame_limit_exceeded) on every full real song.
// Synthetic generic chroma only; never reads %TEMP% audio, never writes files.
static class RealAudioChromaP11Tests
{
    private static readonly int[] Progression = { 0, 5, 7, 0, 9, 5, 7, 4, 2, 7, 0, 5, 9, 4, 7, 0 };

    private static List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> Song(int shift, int repeats, int framesPerChord)
    {
        var frames = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        var t = 0d;
        for (var r = 0; r < repeats; r++)
            foreach (var chord in Progression)
                for (var k = 0; k < framesPerChord; k++)
                {
                    var v = new double[12];
                    var root = ((chord + shift) % 12 + 12) % 12;
                    var minor = chord == 9 || chord == 2 || chord == 4;
                    v[root] = 1.0;
                    v[(root + (minor ? 3 : 4)) % 12] = 0.7;
                    v[(root + 7) % 12] = 0.8;
                    // Small deterministic variation so repeated passes are not perfectly identical.
                    v[(root + 2 + r) % 12] += 0.05 * ((k + r) % 3);
                    frames.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(t, v));
                    t += 0.25;
                }
        return frames;
    }

    private static TempoWarpedChromaSubsequenceMatcher.ChromaFrame Silent(double t) =>
        new(t, new double[12]);

    private static List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> WithSilentEdges(
        List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame> inner, int lead, int tail)
    {
        var frames = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        for (var i = 0; i < lead; i++) frames.Add(Silent(i * 0.25));
        var offset = lead * 0.25;
        foreach (var f in inner) frames.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(f.TimeSeconds + offset, f.Values));
        var end = offset + inner.Count * 0.25;
        for (var i = 0; i < tail; i++) frames.Add(Silent(end + i * 0.25));
        return frames;
    }

    public static void Run(Action<bool, string> check)
    {
        // 1. Silent leading frame on the reference (real playback files start silent).
        var reference = WithSilentEdges(Song(0, 1, 3), 1, 0);
        var playback = WithSilentEdges(Song(-2, 1, 3), 0, 3);
        var rawBefore = TempoWarpedChromaSubsequenceMatcher.Match(reference, playback);
        var ev = SyncCascadeV438.EvaluateChroma(reference, playback);
        Console.WriteLine($"V438-P11 Teste 1 silencio nas bordas: matcher_direto={rawBefore.Status}/{rawBefore.ReasonCode} cascata={ev.Status}/{ev.ReasonCode} signed={ev.DetectedSemitoneShift?.ToString() ?? "n/a"} score={ev.Score:0.000} margin={ev.Margin:0.000}");
        check(rawBefore.ReasonCode == "reference_low_energy_frame",
            "V438-P11 Teste 1 matcher direto ainda rejeita referencia com silencio inicial (comportamento original preservado)");
        check(ev.Status == "Matched" && ev.DetectedSemitoneShift == -2,
            "V438-P11 Teste 1 cascata ignora silencio nas bordas e recupera -2 semitons");

        // 2. Full-song length above the 512-frame reference limit.
        var longRef = WithSilentEdges(Song(0, 12, 4), 1, 0);   // 768 + 1 frames
        var longPlayDown = WithSilentEdges(Song(-2, 12, 4), 0, 4);
        var longPlayUp = WithSilentEdges(Song(2, 12, 4), 0, 4);
        check(longRef.Count > TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames,
            "V438-P11 Teste 2 sequencia sintetica excede 512 frames como uma musica inteira real");
        var rawLong = TempoWarpedChromaSubsequenceMatcher.Match(longRef, longPlayDown);
        var evDown = SyncCascadeV438.EvaluateChroma(longRef, longPlayDown);
        var evUp = SyncCascadeV438.EvaluateChroma(longRef, longPlayUp);
        var evSame = SyncCascadeV438.EvaluateChroma(longRef, longRef);
        Console.WriteLine($"V438-P11 Teste 2 musica longa ({longRef.Count} frames): matcher_direto={rawLong.Status}/{rawLong.ReasonCode}; cascata -2: {evDown.Status} signed={evDown.DetectedSemitoneShift?.ToString() ?? "n/a"} score={evDown.Score:0.000} margin={evDown.Margin:0.000}; +2: {evUp.Status} signed={evUp.DetectedSemitoneShift?.ToString() ?? "n/a"} score={evUp.Score:0.000} margin={evUp.Margin:0.000}; igual: {evSame.Status} signed={evSame.DetectedSemitoneShift?.ToString() ?? "n/a"} score={evSame.Score:0.000}");
        check(rawLong.ReasonCode == "sequence_frame_limit_exceeded",
            "V438-P11 Teste 2 matcher direto ainda informa limite de frames (comportamento original preservado)");
        check(evDown.Status == "Matched" && evDown.DetectedSemitoneShift == -2,
            "V438-P11 Teste 2 cascata reduz frames de musica longa e recupera -2 semitons");
        check(evUp.Status == "Matched" && evUp.DetectedSemitoneShift == 2,
            "V438-P11 Teste 2 cascata reduz frames de musica longa e recupera +2 semitons");
        check(evSame.Status == "Matched" && evSame.DetectedSemitoneShift == 0,
            "V438-P11 Teste 2 musica longa contra ela mesma recupera 0 semitons");

        // 3. Interior silent rest is tolerated only when bounded; all-silent input still abstains.
        var restRef = Song(0, 1, 3);
        restRef[20] = Silent(restRef[20].TimeSeconds);
        var evRest = SyncCascadeV438.EvaluateChroma(restRef, Song(0, 1, 3));
        var allSilent = Enumerable.Range(0, 40).Select(i => Silent(i * 0.25)).ToArray();
        var evSilent = SyncCascadeV438.EvaluateChroma(allSilent, Song(0, 1, 3));
        Console.WriteLine($"V438-P11 Teste 3 pausa interna: {evRest.Status}/{evRest.ReasonCode} signed={evRest.DetectedSemitoneShift?.ToString() ?? "n/a"}; tudo silencio: {evSilent.Status}/{evSilent.ReasonCode} signed={evSilent.DetectedSemitoneShift?.ToString() ?? "n/a"}");
        check(evRest.Status == "Matched" && evRest.DetectedSemitoneShift == 0,
            "V438-P11 Teste 3 pausa interna curta nao impede o alinhamento na cascata");
        check(evSilent.Status == "Abstain" && evSilent.DetectedSemitoneShift == null,
            "V438-P11 Teste 3 referencia toda em silencio continua abstendo sem tom");

        // 4. Pooling keeps timestamps strictly increasing and normalizes.
        var pooled = SyncCascadeV438.PoolChroma(Song(0, 12, 4), 4);
        var increasing = true;
        for (var i = 1; i < pooled.Length; i++) if (pooled[i].TimeSeconds <= pooled[i - 1].TimeSeconds) increasing = false;
        check(pooled.Length == 192 && increasing && pooled.All(f => Math.Abs(Math.Sqrt(f.Values.Sum(v => v * v)) - 1d) < 1e-9),
            "V438-P11 Teste 4 agrupamento mantem tempos crescentes e croma normalizado");

        // 5. Unrelated chroma is still not accepted and gets no shift.
        var random = new Random(4242);
        var unrelated = new List<TempoWarpedChromaSubsequenceMatcher.ChromaFrame>();
        for (var i = 0; i < 768; i++)
        {
            var v = new double[12];
            var a = random.Next(12);
            v[a] = 1.0;
            v[(a + random.Next(1, 12)) % 12] = 0.6;
            v[(a + random.Next(1, 12)) % 12] = 0.4;
            unrelated.Add(new TempoWarpedChromaSubsequenceMatcher.ChromaFrame(i * 0.25, v));
        }
        var evNeg = SyncCascadeV438.EvaluateChroma(longRef, unrelated);
        Console.WriteLine($"V438-P11 Teste 5 controle sem relacao: {evNeg.Status}/{evNeg.ReasonCode} signed={evNeg.DetectedSemitoneShift?.ToString() ?? "n/a"} score={evNeg.Score:0.000} margin={evNeg.Margin:0.000}");
        check(evNeg.Status != "Matched" && evNeg.DetectedSemitoneShift == null,
            "V438-P11 Teste 5 croma sem relacao continua sem deslocamento aceito");
    }
}
