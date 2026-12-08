using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;

namespace Lyravoxen.Services;

public sealed record HardwareCapabilityProfile(
    string OperatingSystem, string Architecture, string CpuIdentifier, int LogicalProcessors,
    long AvailableMemoryBytes, bool Avx, bool Avx2, bool Fma, string RecommendedProfile)
{
    // Optional runtime capabilities preserve the original positional constructor for existing consumers.
    public bool Sse { get; init; }
    public bool Sse2 { get; init; }
    public bool Avx512F { get; init; }
    // GC memory values describe the managed runtime's memory budget/load, not physical free RAM.
    public long MemoryLoadBytes { get; init; }
    public long HighMemoryLoadThresholdBytes { get; init; }
}

public static class HardwareCapabilityService
{
    public static HardwareCapabilityProfile GetLocalProfile()
    {
        var gc = GC.GetGCMemoryInfo();
        var memory = gc.TotalAvailableMemoryBytes;
        var avx = Avx.IsSupported;
        var avx2 = Avx2.IsSupported;
        var recommended = !avx ? "Compatibilidade básica — engines sem AVX" :
            !avx2 ? "Leve — AVX sem AVX2" :
            memory < 8L * 1024 * 1024 * 1024 ? "Leve — orçamento de memória limitado" :
            memory < 16L * 1024 * 1024 * 1024 ? "Equilibrado — orçamento intermediário" :
            "Equilibrado — perfil avançado depende dos requisitos da engine";
        return new HardwareCapabilityProfile(
            RuntimeInformation.OSDescription,
            RuntimeInformation.ProcessArchitecture.ToString(),
            Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "CPU não identificada",
            Environment.ProcessorCount,
            memory, avx, avx2, Fma.IsSupported, recommended)
        {
            Sse = System.Runtime.Intrinsics.X86.Sse.IsSupported,
            Sse2 = System.Runtime.Intrinsics.X86.Sse2.IsSupported,
            Avx512F = System.Runtime.Intrinsics.X86.Avx512F.IsSupported,
            MemoryLoadBytes = gc.MemoryLoadBytes,
            HighMemoryLoadThresholdBytes = gc.HighMemoryLoadThresholdBytes
        };
    }
}
