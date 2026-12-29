using System.Runtime.InteropServices;

namespace Lyravoxen.Services;

internal readonly record struct WhisperRuntimeSelectionDecision(
    bool ApplyRuntimeOrder,
    bool CpuNoAvxOnly,
    string ReasonCode);

/// <summary>Pure policy for selecting a Whisper runtime without probing unsupported x86 instructions.</summary>
internal static class WhisperRuntimeSelectionPolicy
{
    public static WhisperRuntimeSelectionDecision Decide(
        Architecture architecture,
        bool avx,
        bool avx2,
        bool fma,
        bool f16c,
        bool runtimeAlreadyLoaded)
    {
        if (runtimeAlreadyLoaded)
            return new(false, false, "runtime_already_loaded");

        if (architecture is not (Architecture.X86 or Architecture.X64))
            return new(false, false, "non_x86_architecture_default_order");

        if (avx && avx2 && fma && f16c)
            return new(true, false, "x86_cpu_optimized_supported_with_noavx_fallback");

        var missing = new List<string>();
        if (!avx) missing.Add("avx");
        if (!avx2) missing.Add("avx2");
        if (!fma) missing.Add("fma");
        if (!f16c) missing.Add("f16c");

        return new(true, true, "x86_cpu_noavx_only_missing_" + string.Join("_", missing));
    }
}
