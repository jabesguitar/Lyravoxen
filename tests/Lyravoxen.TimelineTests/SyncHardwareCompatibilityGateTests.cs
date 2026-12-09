using Lyravoxen.Services;

public static class SyncHardwareCompatibilityGateTests
{
    public static void Run()
    {
        var legacyIntel = new SyncHardwareProfile("x64", 4, 4096, false, true, 2);
        var xeonAvx2 = new SyncHardwareProfile("x64", 8, 8192, true, true, 4);
        if (!SyncHardwareCompatibilityGate.Validate(legacyIntel).Eligible ||
            SyncHardwareCompatibilityGate.Validate(legacyIntel).ExecutionPath != "scalar_fallback")
            throw new Exception("Perfil Intel sem AVX2 deve permanecer elegível pelo fallback escalar.");
        if (!SyncHardwareCompatibilityGate.Validate(xeonAvx2).Eligible ||
            SyncHardwareCompatibilityGate.Validate(xeonAvx2).ExecutionPath != "avx2_with_scalar_fallback")
            throw new Exception("Perfil x64 com AVX2 deve selecionar caminho otimizado com fallback.");
        if (SyncHardwareCompatibilityGate.Validate(legacyIntel with { HasScalarFallback = false }).Eligible)
            throw new Exception("Compatibilidade universal exige fallback escalar.");
        if (SyncHardwareCompatibilityGate.Validate(legacyIntel with { AvailableMemoryMb = 256 }).Eligible)
            throw new Exception("Memória abaixo do mínimo deve bloquear.");
        if (SyncHardwareCompatibilityGate.Validate(legacyIntel with { MaxConcurrentJobs = 5 }).Eligible)
            throw new Exception("Concorrência não pode exceder os núcleos lógicos declarados.");
        Console.WriteLine("OK: gate x64, AVX2 opcional, fallback escalar e limites de concorrência/memória");
    }
}
