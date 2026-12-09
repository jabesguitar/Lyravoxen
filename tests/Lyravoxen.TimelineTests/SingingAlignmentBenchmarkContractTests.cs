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
              Math.Abs(metrics.MaximumOnsetErrorSeconds!.Value - 0.12) < 1e-9 &&
              Math.Abs(metrics.EndToEndDriftSeconds!.Value - 0.02) < 1e-9,
            "14K.2 calcula mediana, P95, máximo e deriva entre primeiro e último offset assinado");
        Check(metrics.FalseNegativeRate == 1d / 3d &&
              metrics.FalsePositiveRate == 0d,
            "14C separa falsos negativos de falsos positivos");
        var oneWordMetrics = SingingAlignmentBenchmarkContract.Evaluate(
            new[] { new SingingAlignmentBenchmarkContract.GroundTruthWord("gloria", 1.0) },
            candidate with { DurationSeconds = 3, Words = new[] { new SingingAlignmentBenchmarkContract.WordOnset("gloria", 1.1) } });
        Check(oneWordMetrics.EndToEndDriftSeconds is null,
            "14K.2 não declara deriva com apenas uma correspondência");

        var accentedTruth = new[] { new SingingAlignmentBenchmarkContract.GroundTruthWord("glória", 1.0) };
        var accentedCandidate = candidate with
        {
            DurationSeconds = 3,
            Words = new[] { new SingingAlignmentBenchmarkContract.WordOnset("Glória", 1.0) }
        };
        Check(SingingAlignmentBenchmarkContract.Evaluate(accentedTruth, accentedCandidate).AlignedWords == 1,
            "14C normaliza caixa sem remover acentos do português");

        // 14J.1: engine profile and candidate identity/runtime guards.
        Check(SingingAlignmentBenchmarkContract.ValidateProfile(null).ReasonCode == "engine_profile_missing",
            "14J.1 rejeita perfil ausente");
        Check(SingingAlignmentBenchmarkContract.ValidateProfile(profile with { ModelSha256 = "bad" }).ReasonCode == "model_sha256_invalid",
            "14J.1 rejeita hash de modelo inválido");
        Check(SingingAlignmentBenchmarkContract.ValidateProfile(profile with { SampleRate = 44100 }).ReasonCode == "sample_rate_unsupported",
            "14J.1 rejeita taxa de amostragem não suportada");
        Check(SingingAlignmentBenchmarkContract.ValidateProfile(profile with { MaximumWindowSeconds = double.NaN }).ReasonCode == "window_limit_invalid",
            "14J.1 rejeita janela não finita");
        Check(SingingAlignmentBenchmarkContract.ValidateCandidate(candidate with { SchemaVersion = 2 }).ReasonCode == "schema_version_unsupported",
            "14J.1 rejeita schema futuro sem compatibilidade declarada");
        Check(SingingAlignmentBenchmarkContract.ValidateCandidate(candidate with { DurationSeconds = double.PositiveInfinity }).ReasonCode == "audio_duration_invalid",
            "14J.1 rejeita duração infinita");
        Check(SingingAlignmentBenchmarkContract.ValidateCandidate(candidate with { Words = null! }).ReasonCode == "word_onsets_missing",
            "14J.1 rejeita coleção de onsets ausente");
        Check(SingingAlignmentBenchmarkContract.ValidateCandidate(candidate with
        {
            Words = new[] { new SingingAlignmentBenchmarkContract.WordOnset("gloria", 1.1, double.NaN, 0.8) }
        }).ReasonCode == "confidence_out_of_range",
            "14J.2 rejeita confiança lexical NaN");
        Check(SingingAlignmentBenchmarkContract.ValidateCandidate(candidate with
        {
            Words = new[] { new SingingAlignmentBenchmarkContract.WordOnset("gloria", 1.1, 0.8, 1.01) }
        }).ReasonCode == "confidence_out_of_range",
            "14J.2 rejeita confiança acústica acima de um");
        Check(SingingAlignmentBenchmarkContract.ValidateCandidate(candidate with
        {
            Abstained = true,
            Words = new[] { new SingingAlignmentBenchmarkContract.WordOnset("gloria", 1.1) }
        }).ReasonCode == "abstained_result_contains_words",
            "14J.2 impede que uma abstenção carregue palavras aparentando alinhamento");

        var extraWordCandidate = candidate with
        {
            Words = new[]
            {
                new SingingAlignmentBenchmarkContract.WordOnset("gloria", 1.1),
                new SingingAlignmentBenchmarkContract.WordOnset("senhor", 2.12),
                new SingingAlignmentBenchmarkContract.WordOnset("aleluia", 3.0),
                new SingingAlignmentBenchmarkContract.WordOnset("extra", 4.0)
            }
        };
        var extraMetrics = SingingAlignmentBenchmarkContract.Evaluate(groundTruth, extraWordCandidate);
        Check(extraMetrics.AlignedWords == 3 && extraMetrics.ExtraWords == 1 &&
              extraMetrics.FalsePositiveRate == 0.25,
            "14J.2 contabiliza palavra extra sem inflar cobertura");
        var invalidTruthMetrics = SingingAlignmentBenchmarkContract.Evaluate(
            new[] { new SingingAlignmentBenchmarkContract.GroundTruthWord("gloria", double.NaN) }, candidate);
        Check(invalidTruthMetrics.MedianOnsetErrorSeconds is null &&
              invalidTruthMetrics.P95OnsetErrorSeconds is null,
            "14J.2 não calcula erro temporal sobre ground truth inválido");

        var sequenceTruth = new[]
        {
            new SingingAlignmentBenchmarkContract.GroundTruthWord("alfa", 1.0),
            new SingingAlignmentBenchmarkContract.GroundTruthWord("beta", 2.0),
            new SingingAlignmentBenchmarkContract.GroundTruthWord("gama", 3.0),
            new SingingAlignmentBenchmarkContract.GroundTruthWord("delta", 4.0)
        };
        var interleavedCandidate = candidate with
        {
            DurationSeconds = 10,
            Words = new[]
            {
                new SingingAlignmentBenchmarkContract.WordOnset("extra-inicial", 0.5),
                new SingingAlignmentBenchmarkContract.WordOnset("alfa", 1.1),
                new SingingAlignmentBenchmarkContract.WordOnset("beta", 2.1),
                new SingingAlignmentBenchmarkContract.WordOnset("extra-meio", 2.5),
                new SingingAlignmentBenchmarkContract.WordOnset("gama", 3.1),
                new SingingAlignmentBenchmarkContract.WordOnset("delta", 4.1),
                new SingingAlignmentBenchmarkContract.WordOnset("extra-final", 4.5)
            }
        };
        var interleavedMetrics = SingingAlignmentBenchmarkContract.Evaluate(sequenceTruth, interleavedCandidate);
        Check(interleavedMetrics.AlignedWords == 4 && interleavedMetrics.MissedWords == 0 &&
              interleavedMetrics.ExtraWords == 3 && interleavedMetrics.Coverage == 1d &&
              Math.Abs(interleavedMetrics.MedianOnsetErrorSeconds!.Value - 0.1) < 1e-9,
            "14K.2B alinha inserções no início/meio/fim sem deslocar os tokens corretos");

        var omittedCandidate = interleavedCandidate with
        {
            Words = new[]
            {
                new SingingAlignmentBenchmarkContract.WordOnset("alfa", 1.1),
                new SingingAlignmentBenchmarkContract.WordOnset("gama", 3.1),
                new SingingAlignmentBenchmarkContract.WordOnset("delta", 4.1)
            }
        };
        var omissionMetrics = SingingAlignmentBenchmarkContract.Evaluate(sequenceTruth, omittedCandidate);
        Check(omissionMetrics.AlignedWords == 3 && omissionMetrics.MissedWords == 1 &&
              omissionMetrics.ExtraWords == 0 && omissionMetrics.Coverage == 0.75,
            "14K.2B contabiliza omissão interna sem deslocar as palavras posteriores");

        var substitutionCandidate = interleavedCandidate with
        {
            Words = new[]
            {
                new SingingAlignmentBenchmarkContract.WordOnset("alfa", 1.1),
                new SingingAlignmentBenchmarkContract.WordOnset("xota", 2.1),
                new SingingAlignmentBenchmarkContract.WordOnset("gama", 3.1),
                new SingingAlignmentBenchmarkContract.WordOnset("delta", 4.1)
            }
        };
        var substitutionMetrics = SingingAlignmentBenchmarkContract.Evaluate(sequenceTruth, substitutionCandidate);
        Check(substitutionMetrics.AlignedWords == 3 && substitutionMetrics.MissedWords == 1 &&
              substitutionMetrics.ExtraWords == 1,
            "14K.2B trata substituição lexical como omissão mais extra, sem onset falso");

        var repeatedTruth = new[]
        {
            new SingingAlignmentBenchmarkContract.GroundTruthWord("gloria", 1.0),
            new SingingAlignmentBenchmarkContract.GroundTruthWord("santo", 2.0),
            new SingingAlignmentBenchmarkContract.GroundTruthWord("gloria", 3.0),
            new SingingAlignmentBenchmarkContract.GroundTruthWord("santo", 4.0)
        };
        var repeatedCandidate = interleavedCandidate with
        {
            Words = new[]
            {
                new SingingAlignmentBenchmarkContract.WordOnset("gloria", 1.05),
                new SingingAlignmentBenchmarkContract.WordOnset("extra", 1.5),
                new SingingAlignmentBenchmarkContract.WordOnset("santo", 2.05),
                new SingingAlignmentBenchmarkContract.WordOnset("gloria", 3.05),
                new SingingAlignmentBenchmarkContract.WordOnset("santo", 4.05)
            }
        };
        var repeatedFirst = SingingAlignmentBenchmarkContract.Evaluate(repeatedTruth, repeatedCandidate);
        var repeatedSecond = SingingAlignmentBenchmarkContract.Evaluate(repeatedTruth, repeatedCandidate);
        Check(repeatedFirst.AlignedWords == 4 && repeatedFirst.ExtraWords == 1 &&
              repeatedFirst.MissedWords == 0 && repeatedFirst.EndToEndDriftSeconds == repeatedSecond.EndToEndDriftSeconds,
            "14K.2B mantém refrões repetidos com pareamento determinístico");

        var tooLargeTruth = Enumerable.Range(0, 2001)
            .Select(index => new SingingAlignmentBenchmarkContract.GroundTruthWord($"t{index}", index + 1))
            .ToArray();
        var tooLargeCandidate = interleavedCandidate with
        {
            DurationSeconds = 3000,
            Words = Enumerable.Range(0, 2001)
                .Select(index => new SingingAlignmentBenchmarkContract.WordOnset($"t{index}", index + 1))
                .ToArray()
        };
        var limitedMetrics = SingingAlignmentBenchmarkContract.Evaluate(tooLargeTruth, tooLargeCandidate);
        Check(limitedMetrics.EvaluationStatus == "insufficient" &&
              limitedMetrics.ReasonCode == "sequence_alignment_limit_exceeded" &&
              limitedMetrics.Coverage is null,
            "14K.2B sinaliza limite de DP como insuficiente sem truncar ou inventar métricas");

        var abstained = SingingAlignmentBenchmarkContract.Evaluate(
            groundTruth, candidate with { Abstained = true, Words = Array.Empty<SingingAlignmentBenchmarkContract.WordOnset>() });
        Check(abstained.AlignedWords == 0 && abstained.Coverage == 0d &&
              abstained.MedianOnsetErrorSeconds is null && abstained.EndToEndDriftSeconds is null,
            "14C registra abstenção sem inventar erro temporal");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}

// 14K.2B sequence-DP regression coverage; CI-triggering contents commit.
