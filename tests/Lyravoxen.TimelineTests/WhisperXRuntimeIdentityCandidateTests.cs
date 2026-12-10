using Lyravoxen.Services;

internal static class WhisperXRuntimeIdentityCandidateTests
{
    private static string Hash(char value) => new(value, 64);

    private static WhisperXRuntimeIdentityInput ValidInput() => new(
        "3.11.9", "x64", "cpu", "3.8.6", "2.8.0+cpu", "2.8.0+cpu", "0.23.0+cpu",
        Hash('a'), Hash('b'), Hash('c'),
        "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
        new string('d', 40), Hash('e'), Hash('f'));

    public static void Run()
    {
        Check(WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput(), out var first, out var reason) &&
              reason == "runtime_identity_candidate_created" &&
              first.CandidateOnly && !first.EligibleForRunner &&
              first.Status == "candidate_only_external_license_and_attestation_gates_pending",
            "14K.3A-3o.4a creates a fail-closed runtime identity candidate");

        Check(WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput(), out var second, out _) &&
              first.RuntimeId == second.RuntimeId &&
              first.FingerprintSha256.Length == 64,
            "14K.3A-3o.4a runtime identity is deterministic");

        Check(WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput() with { LockSha256 = Hash('9') }, out var changedLock, out _) &&
              first.RuntimeId != changedLock.RuntimeId,
            "14K.3A-3o.4a binds runtime identity to the exact lock hash");

        Check(WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput() with { PackageSnapshotSha256 = Hash('8') }, out var changedPackages, out _) &&
              first.RuntimeId != changedPackages.RuntimeId,
            "14K.3A-3o.4a binds runtime identity to the package snapshot");

        Check(WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput() with { ModelSha256 = Hash('7') }, out var changedModel, out _) &&
              first.RuntimeId != changedModel.RuntimeId,
            "14K.3A-3o.4a binds runtime identity to the actual model hash");

        Check(!WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput() with { Architecture = "x86" }, out _, out var architectureFailure) &&
              architectureFailure == "runtime_architecture_unsupported",
            "14K.3A-3o.4a rejects unsupported architecture");

        Check(!WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput() with { Device = "cuda" }, out _, out var deviceFailure) &&
              deviceFailure == "runtime_device_unsupported",
            "14K.3A-3o.4a rejects non-CPU runtime");

        Check(!WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput() with { LockSha256 = "unknown" }, out _, out var lockFailure) &&
              lockFailure == "runtime_lock_sha256_invalid",
            "14K.3A-3o.4a rejects missing or malformed lock hash");

        Check(!WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput() with { ModelRevision = "main" }, out _, out var revisionFailure) &&
              revisionFailure == "runtime_model_revision_not_immutable",
            "14K.3A-3o.4a rejects mutable model revision names");

        Check(!WhisperXRuntimeIdentityCandidateFactory.TryCreate(
                ValidInput() with { LicenseEvidenceSha256 = "" }, out _, out var licenseFailure) &&
              licenseFailure == "runtime_license_evidence_sha256_invalid",
            "14K.3A-3o.4a refuses identity without license evidence fingerprint");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
