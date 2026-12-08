using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;

namespace Lyravoxen.Services;

public sealed record HardwareCapabilityProfile(
    string OperatingSystem, string Architecture, string CpuIdentifier, int LogicalProcessors,
    long AvailableMemoryBytes, bool Avx, bool Avx2, bool Fma, string RecommendedProfile);

public static class HardwareCapabilityService
{
    public static HardwareCapabilityProfile GetLocalProfile()
    {
        var memory = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        var avx = Avx.IsSupported;
        var avx2 = Avx2.IsSupported;
        var recommended = !avx ? "Compatibilidade básica — engines sem AVX" :
            !avx2 ? "Leve — AVX sem AVX2" :
            memory < 8L * 1024 * 1024 * 1024 ? "Leve — memória limitada" :
            memory < 16L * 1024 * 1024 * 1024 ? "Equilibrado — 8 a 16 GB disponíveis" :
            "Equilibrado; GPU local pode liberar perfil de alta qualidade";
        return new HardwareCapabilityProfile(
            RuntimeInformation.OSDescription,
            RuntimeInformation.ProcessArchitecture.ToString(),
            Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "CPU não identificada",
            Environment.ProcessorCount,
            memory, avx, avx2, Fma.IsSupported, recommended);
    }
}
