using System.IO;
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
    public bool F16C { get; init; }
    // GC memory values describe the managed runtime's memory budget/load, not physical free RAM.
    public long MemoryLoadBytes { get; init; }
    public long HighMemoryLoadThresholdBytes { get; init; }
    public bool PhysicalMemoryQuerySupported { get; init; }
    public long? PhysicalMemoryTotalBytes { get; init; }
    public long? PhysicalMemoryAvailableBytes { get; init; }
    public string? PhysicalMemoryFailureReason { get; init; }
}

public static class HardwareCapabilityService
{
    /// <summary>
    /// Conservatively limits concurrent lyric discovery on low-core or memory-constrained machines.
    /// This is a scheduling policy, not a CPU-engine compatibility gate.
    /// </summary>
    public static int GetRecommendedAiWorkerCount(HardwareCapabilityProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var lowCoreCount = profile.LogicalProcessors <= 2;
        var lowMemoryBudget = profile.AvailableMemoryBytes < 4L * 1024 * 1024 * 1024;
        var memoryPressure = profile.HighMemoryLoadThresholdBytes > 0 &&
            profile.MemoryLoadBytes >= profile.HighMemoryLoadThresholdBytes;
        return lowCoreCount || lowMemoryBudget || memoryPressure ? 1 : 2;
    }

    public static HardwareCapabilityProfile GetLocalProfile()
    {
        var gc = GC.GetGCMemoryInfo();
        var physical = GetPhysicalMemorySnapshot();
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
            F16C = IsF16CSupported(),
            MemoryLoadBytes = gc.MemoryLoadBytes,
            HighMemoryLoadThresholdBytes = gc.HighMemoryLoadThresholdBytes,
            PhysicalMemoryQuerySupported = physical.QuerySupported,
            PhysicalMemoryTotalBytes = physical.QuerySupported ? physical.TotalPhysicalBytes : null,
            PhysicalMemoryAvailableBytes = physical.QuerySupported ? physical.AvailablePhysicalBytes : null,
            PhysicalMemoryFailureReason = physical.FailureReason
        };
    }

    public static PhysicalMemoryCapabilitySnapshot GetPhysicalMemorySnapshot()
    {
        if (!OperatingSystem.IsWindows())
            return new PhysicalMemoryCapabilitySnapshot(false, 0, 0, "physical_memory_unsupported_platform");

        try
        {
            var status = new MemoryStatusEx
            {
                Length = (uint)Marshal.SizeOf<MemoryStatusEx>()
            };
            if (!GlobalMemoryStatusEx(ref status))
                return new PhysicalMemoryCapabilitySnapshot(false, 0, 0,
                    "physical_memory_query_failed_win32_" + Marshal.GetLastWin32Error());

            if (status.TotalPhysicalBytes == 0 || status.AvailablePhysicalBytes > status.TotalPhysicalBytes)
                return new PhysicalMemoryCapabilitySnapshot(false, 0, 0, "physical_memory_metrics_invalid");

            return new PhysicalMemoryCapabilitySnapshot(true,
                checked((long)status.TotalPhysicalBytes),
                checked((long)status.AvailablePhysicalBytes), null);
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or
                                   BadImageFormatException or MarshalDirectiveException or
                                   System.Security.SecurityException or OverflowException)
        {
            return new PhysicalMemoryCapabilitySnapshot(false, 0, 0,
                "physical_memory_query_failed_" + ex.GetType().Name);
        }
    }

    [DllImport("kernel32.dll", SetLastError = true, EntryPoint = "GlobalMemoryStatusEx")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhysicalBytes;
        public ulong AvailablePhysicalBytes;
        public ulong TotalPageFileBytes;
        public ulong AvailablePageFileBytes;
        public ulong TotalVirtualBytes;
        public ulong AvailableVirtualBytes;
        public ulong AvailableExtendedVirtualBytes;
    }

    public static StorageCapabilitySnapshot GetStorageSnapshot(string directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath))
            return new StorageCapabilitySnapshot(string.Empty, false, false, 0, 0, "storage_path_missing");

        try
        {
            var fullPath = Path.GetFullPath(directoryPath);
            var volumeRoot = Path.GetPathRoot(fullPath);
            if (string.IsNullOrWhiteSpace(volumeRoot))
                return new StorageCapabilitySnapshot(string.Empty, false, false, 0, 0, "volume_root_unavailable");

            var directoryExists = Directory.Exists(fullPath);
            var drive = new DriveInfo(volumeRoot);
            if (!drive.IsReady)
                return new StorageCapabilitySnapshot(volumeRoot, directoryExists, false, 0, 0, "volume_not_ready");

            var available = drive.AvailableFreeSpace;
            var total = drive.TotalSize;
            if (available < 0 || total < 0 || available > total)
                return new StorageCapabilitySnapshot(volumeRoot, directoryExists, false, 0, 0, "volume_metrics_invalid");

            return new StorageCapabilitySnapshot(volumeRoot, directoryExists, true, available, total, null);
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or
                                   NotSupportedException or System.Security.SecurityException)
        {
            return new StorageCapabilitySnapshot(string.Empty, false, false, 0, 0,
                "storage_query_failed_" + ex.GetType().Name);
        }
    }

    private static bool IsF16CSupported() =>
        X86Base.IsSupported && Avx.IsSupported &&
        (X86Base.CpuId(1, 0).Ecx & (1 << 29)) != 0;

}

public sealed record PhysicalMemoryCapabilitySnapshot(bool QuerySupported, long TotalPhysicalBytes,
    long AvailablePhysicalBytes, string? FailureReason);

public sealed record StorageCapabilitySnapshot(
    string VolumeRoot,
    bool DirectoryExists,
    bool VolumeReady,
    long AvailableFreeSpaceBytes,
    long TotalSizeBytes,
    string? FailureReason);
