namespace Lyravoxen.Services;

public sealed record SyncHardwareProfile(
    string Architecture,
    int LogicalCoreCount,
    int AvailableMemoryMb,
    bool SupportsAvx2,
    bool HasScalarFallback,
    int MaxConcurrentJobs);

public sealed record SyncHardwareValidation(bool Eligible, IReadOnlyList<string> Errors, string ExecutionPath);

/// <summary>Checks a declared capability profile; it does not detect hardware or benchmark performance.</summary>
public static class SyncHardwareCompatibilityGate
{
    public static SyncHardwareValidation Validate(SyncHardwareProfile? profile)
    {
        var errors = new List<string>();
        if (profile is null) return new(false, new[] { "profile_missing" }, "none");
        if (!string.Equals(profile.Architecture, "x64", StringComparison.OrdinalIgnoreCase))
            errors.Add("x64_required");
        if (profile.LogicalCoreCount < 1) errors.Add("logical_cores_invalid");
        if (profile.AvailableMemoryMb < 512) errors.Add("minimum_memory_512mb_required");
        if (!profile.HasScalarFallback) errors.Add("scalar_fallback_required_for_compatibility");
        if (profile.MaxConcurrentJobs < 1 ||
            (profile.LogicalCoreCount > 0 && profile.MaxConcurrentJobs > profile.LogicalCoreCount))
            errors.Add("concurrency_out_of_range");

        var path = profile.SupportsAvx2 ? "avx2_with_scalar_fallback" : "scalar_fallback";
        return new(errors.Count == 0, errors, errors.Count == 0 ? path : "blocked");
    }
}
