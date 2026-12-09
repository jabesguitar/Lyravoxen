using Lyravoxen.Services;

public static class SingingAlignmentBenchmarkContractTests
{
    public static void Run()
    {
        var profile = new SingingAlignmentBenchmarkContract.EngineProfile(
            "music-ctc-candidate",
            SingingAlignmentBenchmarkContract.EngineKind.MusicSpecificCtc,
            "mrfakename/w2v-bert-2.0-music-lyrics-ctc",
            new string('c', 40),
            new string('a', 64),
            "onnxruntime-cpu",
            "MIT",
            true,
            16000,
            30,
            true,
            true);
        Check(SingingAlignmentBenchmarkContract.ValidateProfile(profile).IsValid,
            "14C aceita perfil CTC musical com identidade, runtime e licença verificados");
        Check(SingingAlignmentBenchmarkContract.ValidateProfile(profile with { LicenseVerified = false }).ReasonCode ==
              "model_license_not_verified",
            "14C bloqueia modelo sem licença verificada");
        Check(SingingAlignmentBenchmarkContract.ValidateProfile(profile with { ModelRevision = "mutable-main" }).ReasonCode ==
              "engine_identity_or_runtime_missing",
            "14C exige revisão imutável do modelo");
        Check(SingingAlignmentBenchmarkContract.ValidateProfile(profile with { SupportsFullMix = false }).ReasonCode ==
              "music_ctc_capability_missing",
            "14C exige capacidade declarada para mix musical completo");

        var candidate = new SingingAlignmentBenchmarkContract.CandidateResult(
            1, profile.EngineId, "recording-fixture", new string('b', 64), 10,
            false, true, false,
            new[]
            {
                new SingingAlignmentBenchmarkContract.WordOnset("gloria", 1.1, 0.91, 0.84),
                new SingingAlignmentBenchmarkContract.WordOnset("senhor", 2.12, null, 0.77)
            });
        Check(SingingAlignmentBenchmarkContract.ValidateCandidate(candidate).IsValid,
            "14C aceita onsets monotônicos sem misturar confiança lexical e acústica");
        Check(SingingAlignmentBenchmarkContract.ValidateCandidate(candidate with { PublishedToScheduler = true }).ReasonCode ==
              "candidate_must_remain_unpublished",
            "14C impede publicação de candidatos no scheduler");
        Check(SingingAlignmentBenchmarkContract.ValidateCandidate(candidate with
        {
            Words = new[]
            {
                new SingingAlignmentBenchmarkContract.WordOnset("gloria", 2.0),
                new SingingAlignmentBenchmarkContract.WordOnset("senhor", 1.0)
            }
        }).ReasonCode == "word_onset_invalid_or_regressive",
            "14C rejeita onsets regressivos");

        var groundTruth = new[]
        {
            new SingingAlignmentBenchmarkContract.GroundTruthWord("gloria", 1.0),
            new SingingAlignmentBenchmarkContract.GroundTruthWord("senhor", 2.0),
            new SingingAlignmentBenchmarkContract.GroundTruthWord("aleluia", 3.0)
        };
        var metrics = SingingAlignmentBenchmarkContract.Evaluate(groundTruth, candidate);
        Check(metrics.ExpectedWords == 3 && metrics.AlignedWords == 2 &&
              metrics.MissedWords == 1 && metrics.Coverage == 2d / 3d,
            "14C calcula cobertura e omissões sem fabricar palavras");
        Check(Math.Abs(metrics.MedianOnsetErrorSeconds!.Value - 0.11) < 1e-9 &&
              Math.Abs(metrics.P95OnsetErrorSeconds!.Value - 0.12) < 1e-9 &&
              Math.Abs(metrics.MaximumOnsetErrorSeconds!.Value - 0.12) < 1e-9,
            "14C calcula mediana, P95 e máximo dos erros de onset");
        Check(metrics.FalseNegativeRate == 1d / 3d &&
              metrics.FalsePositiveRate == 0d,
            "14C separa falsos negativos de falsos positivos");
        var accentedTruth = new[] { new SingingAlignmentBenchmarkContract.GroundTruthWord("glória", 1.0) };
        var accentedCandidate = candidate with
        {
            DurationSeconds = 3,
            Words = new[] { new SingingAlignmentBenchmarkContract.WordOnset("Glória", 1.0) }
        };
        Check(SingingAlignmentBenchmarkContract.Evaluate(accentedTruth, accentedCandidate).AlignedWords == 1,
            "14C normaliza caixa sem remover acentos do português");

        var abstained = SingingAlignmentBenchmarkContract.Evaluate(
            groundTruth, candidate with { Abstained = true, Words = Array.Empty<SingingAlignmentBenchmarkContract.WordOnset>() });
        Check(abstained.AlignedWords == 0 && abstained.Coverage == 0d &&
              abstained.MedianOnsetErrorSeconds is null,
            "14C registra abstenção sem inventar erro temporal");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
