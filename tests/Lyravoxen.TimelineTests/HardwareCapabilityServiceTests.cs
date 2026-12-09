using Lyravoxen.Services;

public static class HardwareCapabilityServiceTests
{
    public static void Run()
    {
        var profile = HardwareCapabilityService.GetLocalProfile();
        if (string.IsNullOrWhiteSpace(profile.OperatingSystem) ||
            string.IsNullOrWhiteSpace(profile.Architecture) ||
            string.IsNullOrWhiteSpace(profile.CpuIdentifier) ||
            string.IsNullOrWhiteSpace(profile.RecommendedProfile) ||
            profile.LogicalProcessors < 1 || profile.AvailableMemoryBytes <= 0)
            throw new Exception("Perfil de hardware deve fornecer capacidades básicas sem exigir CPU específica.");

        if (!profile.Avx && !profile.RecommendedProfile.Contains("sem AVX", StringComparison.OrdinalIgnoreCase))
            throw new Exception("CPU sem AVX deve receber perfil de compatibilidade básica.");

        if (profile.Avx2 && !profile.Avx)
            throw new Exception("AVX2 não pode ser reportado sem AVX.");

        if (profile.PhysicalMemoryQuerySupported)
        {
            if (profile.PhysicalMemoryTotalBytes is null or <= 0 ||
                profile.PhysicalMemoryAvailableBytes is null or < 0 ||
                profile.PhysicalMemoryAvailableBytes.Value > profile.PhysicalMemoryTotalBytes.Value)
                throw new Exception("Métricas físicas de memória devem permanecer dentro dos limites.");
        }
        else if (string.IsNullOrWhiteSpace(profile.PhysicalMemoryFailureReason))
            throw new Exception("Falha/indisponibilidade da consulta física deve ser explicada.");

        var storage = HardwareCapabilityService.GetStorageSnapshot(Path.GetTempPath());
        if (storage.VolumeReady &&
            (storage.TotalSizeBytes <= 0 || storage.AvailableFreeSpaceBytes < 0 ||
             storage.AvailableFreeSpaceBytes > storage.TotalSizeBytes))
            throw new Exception("Métricas de armazenamento devem ser consistentes.");

        Console.WriteLine("OK: hardware profile tolera CPU sem AVX e valida arquitetura, memória e armazenamento.");
    }
}
