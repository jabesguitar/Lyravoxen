using System.Security.Cryptography;
using System.Text;

namespace Lyravoxen.Services;

/// <summary>
/// Deterministic identity for a locally resolved WhisperX runtime candidate.
/// This fingerprint is provenance metadata only: it is not a signature, license approval,
/// runtime attestation, or permission to invoke an alignment engine.
/// </summary>
public sealed record WhisperXRuntimeIdentityInput(
    string PythonVersion,
    string Architecture,
    string Device,
    string WhisperXVersion,
    string TorchVersion,
    string TorchaudioVersion,
    string TorchvisionVersion,
    string LockSha256,
    string PackageSnapshotSha256,
    string WorkerScriptSha256,
    string ModelId,
    string ModelRevision,
    string ModelSha256,
    string LicenseEvidenceSha256);

public sealed record WhisperXRuntimeIdentityCandidate(
    string RuntimeId,
    string FingerprintSha256,
    bool CandidateOnly,
    bool EligibleForRunner,
    string Status);

public static class WhisperXRuntimeIdentityCandidateFactory
{
    public static bool TryCreate(
        WhisperXRuntimeIdentityInput? input,
        out WhisperXRuntimeIdentityCandidate candidate,
        out string reasonCode)
    {
        candidate = null!;
        reasonCode = "";

        if (input is null) return Fail("runtime_identity_input_missing", out reasonCode);
        if (Blank(input.PythonVersion) || Blank(input.WhisperXVersion) ||
            Blank(input.TorchVersion) || Blank(input.TorchaudioVersion) ||
            Blank(input.TorchvisionVersion) || Blank(input.ModelId))
            return Fail("runtime_component_version_missing", out reasonCode);
        if (!string.Equals(input.Architecture, "x64", StringComparison.OrdinalIgnoreCase))
            return Fail("runtime_architecture_unsupported", out reasonCode);
        if (!string.Equals(input.Device, "cpu", StringComparison.OrdinalIgnoreCase))
            return Fail("runtime_device_unsupported", out reasonCode);
        if (!IsSha256(input.LockSha256)) return Fail("runtime_lock_sha256_invalid", out reasonCode);
        if (!IsSha256(input.PackageSnapshotSha256)) return Fail("runtime_package_snapshot_sha256_invalid", out reasonCode);
        if (!IsSha256(input.WorkerScriptSha256)) return Fail("runtime_worker_sha256_invalid", out reasonCode);
        if (!IsSha256(input.ModelSha256)) return Fail("runtime_model_sha256_invalid", out reasonCode);
        if (!IsSha256(input.LicenseEvidenceSha256)) return Fail("runtime_license_evidence_sha256_invalid", out reasonCode);
        if (!IsImmutableRevision(input.ModelRevision)) return Fail("runtime_model_revision_not_immutable", out reasonCode);

        var canonical = string.Join("\n", new[]
        {
            "schema=1",
            "python=" + input.PythonVersion.Trim(),
            "architecture=x64",
            "device=cpu",
            "whisperx=" + input.WhisperXVersion.Trim(),
            "torch=" + input.TorchVersion.Trim(),
            "torchaudio=" + input.TorchaudioVersion.Trim(),
            "torchvision=" + input.TorchvisionVersion.Trim(),
            "lock_sha256=" + input.LockSha256.ToLowerInvariant(),
            "package_snapshot_sha256=" + input.PackageSnapshotSha256.ToLowerInvariant(),
            "worker_sha256=" + input.WorkerScriptSha256.ToLowerInvariant(),
            "model_id=" + input.ModelId.Trim(),
            "model_revision=" + input.ModelRevision.ToLowerInvariant(),
            "model_sha256=" + input.ModelSha256.ToLowerInvariant(),
            "license_evidence_sha256=" + input.LicenseEvidenceSha256.ToLowerInvariant()
        });
        var fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))).ToLowerInvariant();
        candidate = new WhisperXRuntimeIdentityCandidate(
            "whisperx-win-x64-py311-cpu:" + fingerprint,
            fingerprint,
            CandidateOnly: true,
            EligibleForRunner: false,
            Status: "candidate_only_external_license_and_attestation_gates_pending");
        reasonCode = "runtime_identity_candidate_created";
        return true;
    }

    private static bool IsImmutableRevision(string? value) =>
        value is { Length: 40 or 64 } && value.All(Uri.IsHexDigit);

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private static bool Blank(string? value) => string.IsNullOrWhiteSpace(value);

    private static bool Fail(string reason, out string reasonCode)
    {
        reasonCode = reason;
        return false;
    }
}
