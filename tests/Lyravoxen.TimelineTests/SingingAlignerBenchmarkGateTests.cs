using Lyravoxen.Services;

public static class SingingAlignerBenchmarkGateTests
{
    public static void Run()
    {
        var valid = new SingingAlignerBenchmarkEvidence("aligner-a", "1.2", "model-a", "rev-7",
            "MIT", "Apache-2.0", "pt-BR", "ptbr-gospel-v1", new string('b', 64),
            42, 0.12, 85, 190, 0.7, 1, DateTimeOffset.UtcNow);
        if (!SingingAlignerBenchmarkGate.Evaluate(valid).EligibleForControlledTrial)
            throw new Exception("Evidência de benchmark completa deveria habilitar teste controlado.");
        if (SingingAlignerBenchmarkGate.Evaluate(null).EligibleForControlledTrial)
            throw new Exception("Ausência de benchmark não pode eleger modelo.");
        if (SingingAlignerBenchmarkGate.Evaluate(valid with { LanguageTag = "en-US" }).EligibleForControlledTrial)
            throw new Exception("Benchmark fora de PT-BR não pode ser elegível para este corpus.");
        if (SingingAlignerBenchmarkGate.Evaluate(valid with { SampleCount = 4 }).EligibleForControlledTrial)
            throw new Exception("Amostra insuficiente não pode liberar teste controlado.");
        if (SingingAlignerBenchmarkGate.Evaluate(valid with { WeightsLicenseSpdx = "unknown" }).EligibleForControlledTrial)
            throw new Exception("Licença desconhecida dos pesos deve bloquear.");
        if (SingingAlignerBenchmarkGate.Evaluate(valid with { OnsetP95Milliseconds = 10 }).EligibleForControlledTrial)
            throw new Exception("P95 menor que MAE deve ser inválido.");
        Console.WriteLine("OK: gate de benchmark PT-BR, licença, corpus versionado e métricas acústicas");
    }
}
