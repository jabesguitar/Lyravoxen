using Lyravoxen.Services;

public static class AuthorizedCorpusGateTests
{
    public static void Run()
    {
        var valid = new CorpusSampleEvidence("sample-001", "pt-BR",
            new string('a', 64), new string('b', 64), "https://archive.example/sample",
            CorpusRightsStatus.VerifiedOpenLicense, "CC-BY-4.0", null, true, 2, true);
        if (!AuthorizedCorpusGate.Validate(valid).EligibleForBenchmark)
            throw new Exception("Amostra sintética com proveniência completa deveria passar no gate.");
        if (AuthorizedCorpusGate.Validate(valid with { ConsentRecorded = false }).EligibleForBenchmark)
            throw new Exception("Consentimento ausente deve bloquear.");
        if (AuthorizedCorpusGate.Validate(valid with { IndependentAnnotatorCount = 1 }).EligibleForBenchmark)
            throw new Exception("Uma única anotação não deve liberar benchmark.");
        if (AuthorizedCorpusGate.Validate(valid with { RightsStatus = CorpusRightsStatus.Unknown }).EligibleForBenchmark)
            throw new Exception("Direitos desconhecidos devem bloquear.");
        if (AuthorizedCorpusGate.Validate(valid with { LicenseSpdx = "UNLICENSED" }).EligibleForBenchmark)
            throw new Exception("Licença não permitida deve bloquear.");
        if (AuthorizedCorpusGate.Validate(valid with { RecordingSha256 = "bad" }).EligibleForBenchmark)
            throw new Exception("Hash inválido deve bloquear.");
        if (AuthorizedCorpusGate.Validate(valid with { SourceUri = "http://archive.example/sample" }).EligibleForBenchmark)
            throw new Exception("Fonte insegura deve bloquear.");
        Console.WriteLine("OK: gate de corpus autorizado, consentimento, licença, hashes e dupla anotação");
    }
}
