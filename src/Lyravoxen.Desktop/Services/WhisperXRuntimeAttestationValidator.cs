using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record WhisperXRuntimeAttestation(
    string AlignmentModel,
    string ModelDirectorySha256,
    int ModelFileCount,
    long ModelTotalBytes,
    string WorkerScriptSha256);

public sealed record WhisperXDirectoryFingerprint(string Sha256, int FileCount, long TotalBytes);

/// <summary>
/// Verifies the local WhisperX model payload and the exact worker script against the offline
/// preparation manifest. This is local integrity evidence only; it is not a signed trust
/// provider, license approval, benchmark calibration, or proof of singing accuracy.
/// </summary>
public sealed record WhisperXTrustPolicy(
    bool HasIndependentTrustRoot,
    string TrustRootId,
    IReadOnlyDictionary<string, string> ApprovedCodeSha256,
    IReadOnlyDictionary<string, string> ApprovedModelSha256,
    IReadOnlyDictionary<string, string> ApprovedLicenseIds);

public sealed record WhisperXTrustDecision(bool IsTrusted, string ReasonCode);

/// <summary>
/// Fail-closed trust gate. A local integrity manifest proves consistency, not provenance.
/// This policy accepts only independently provisioned, reviewed SHA-256 allowlists.
/// No allowlist is bundled by default and the adapter cannot authorize itself.
/// </summary>
public static class WhisperXIndependentTrustPolicy
{
    public static WhisperXTrustDecision Evaluate(
        WhisperXTrustPolicy? policy,
        string engineId,
        string codeSha256,
        string modelSha256,
        string codeLicenseId,
        string modelLicenseId)
    {
        if (policy is null || !policy.HasIndependentTrustRoot ||
            string.IsNullOrWhiteSpace(policy.TrustRootId))
            return new(false, "independent_trust_root_missing");

        if (!AlignmentEvidenceValidator.IsSha256(codeSha256) ||
            !AlignmentEvidenceValidator.IsSha256(modelSha256))
            return new(false, "engine_or_model_hash_invalid");

        if (string.IsNullOrWhiteSpace(engineId) ||
            string.IsNullOrWhiteSpace(codeLicenseId) ||
            string.IsNullOrWhiteSpace(modelLicenseId))
            return new(false, "engine_license_identity_missing");

        if (policy.ApprovedCodeSha256 is null ||
            !policy.ApprovedCodeSha256.TryGetValue(engineId, out var approvedCode) ||
            !string.Equals(approvedCode, codeSha256, StringComparison.OrdinalIgnoreCase))
            return new(false, "engine_code_not_independently_approved");

        if (policy.ApprovedModelSha256 is null ||
            !policy.ApprovedModelSha256.TryGetValue(engineId, out var approvedModel) ||
            !string.Equals(approvedModel, modelSha256, StringComparison.OrdinalIgnoreCase))
            return new(false, "engine_model_not_independently_approved");

        if (policy.ApprovedLicenseIds is null ||
            !policy.ApprovedLicenseIds.TryGetValue(engineId, out var approvedLicense) ||
            !string.Equals(approvedLicense, codeLicenseId + "|" + modelLicenseId, StringComparison.Ordinal))
            return new(false, "engine_license_not_independently_approved");

        return new(true, "independent_allowlist_match");
    }
}

public static class WhisperXRuntimeAttestationValidator
{
    private const string ExpectedAlignmentModel = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese";
    private static readonly JsonDocumentOptions DocumentOptions = new() { MaxDepth = 16 };

    public static bool TryValidate(
        string manifestPath,
        string modelDirectory,
        string workerScriptPath,
        out WhisperXRuntimeAttestation attestation,
        out string failureCode)
    {
        attestation = null!;
        failureCode = "";

        if (string.IsNullOrWhiteSpace(manifestPath) || !File.Exists(manifestPath))
            return Fail("manifest_missing", out failureCode);
        if (string.IsNullOrWhiteSpace(modelDirectory) || !Directory.Exists(modelDirectory))
            return Fail("model_directory_missing", out failureCode);
        if (string.IsNullOrWhiteSpace(workerScriptPath) || !File.Exists(workerScriptPath))
            return Fail("worker_script_missing", out failureCode);

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(manifestPath), DocumentOptions);
            var root = document.RootElement;
            if (!HasString(root, "status", "verified_offline") ||
                !HasString(root, "language", "pt") ||
                !HasString(root, "device", "cpu") ||
                !HasString(root, "alignment_model", ExpectedAlignmentModel) ||
                !HasBoolean(root, "offline", true))
                return Fail("manifest_identity_mismatch", out failureCode);

            if (!TryGetString(root, "model_directory", out var manifestModelDirectory) ||
                !PathsEqual(manifestModelDirectory, modelDirectory))
                return Fail("model_directory_identity_mismatch", out failureCode);

            if (!TryGetString(root, "model_directory_sha256", out var expectedModelHash) ||
                !AlignmentEvidenceValidator.IsSha256(expectedModelHash) ||
                !TryGetInt32(root, "model_file_count", out var expectedFileCount) || expectedFileCount <= 0 ||
                !TryGetInt64(root, "model_total_bytes", out var expectedTotalBytes) || expectedTotalBytes <= 0)
                return Fail("model_fingerprint_missing_or_invalid", out failureCode);

            if (!TryGetString(root, "worker_script_sha256", out var expectedWorkerHash) ||
                !AlignmentEvidenceValidator.IsSha256(expectedWorkerHash))
                return Fail("worker_fingerprint_missing_or_invalid", out failureCode);

            var actualModel = ComputeDirectoryFingerprint(modelDirectory);
            if (!string.Equals(actualModel.Sha256, expectedModelHash, StringComparison.OrdinalIgnoreCase))
                return Fail("model_directory_hash_mismatch", out failureCode);
            if (actualModel.FileCount != expectedFileCount)
                return Fail("model_file_count_mismatch", out failureCode);
            if (actualModel.TotalBytes != expectedTotalBytes)
                return Fail("model_total_bytes_mismatch", out failureCode);

            var actualWorkerHash = ComputeFileSha256(workerScriptPath);
            if (!string.Equals(actualWorkerHash, expectedWorkerHash, StringComparison.OrdinalIgnoreCase))
                return Fail("worker_script_hash_mismatch", out failureCode);

            attestation = new WhisperXRuntimeAttestation(
                ExpectedAlignmentModel, actualModel.Sha256, actualModel.FileCount,
                actualModel.TotalBytes, actualWorkerHash);
            return true;
        }
        catch (InvalidDataException)
        {
            return Fail("model_directory_empty", out failureCode);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or
                                   ArgumentException or InvalidOperationException or OverflowException or NotSupportedException)
        {
            return Fail("manifest_or_payload_unreadable", out failureCode);
        }
    }

    public static WhisperXDirectoryFingerprint ComputeDirectoryFingerprint(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        if (!Directory.Exists(directory))
            throw new DirectoryNotFoundException("WhisperX model directory was not found.");

        var root = Path.GetFullPath(directory);
        var files = Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .Select(path => new
            {
                FullPath = Path.GetFullPath(path),
                RelativePath = Path.GetRelativePath(root, path).Replace('\\', '/')
            })
            .OrderBy(item => item.RelativePath, OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal)
            .ToArray();
        if (files.Length == 0)
            throw new InvalidDataException("WhisperX model directory contains no files.");

        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var separator = new byte[] { 0 };
        var buffer = new byte[1024 * 1024];
        long totalBytes = 0;
        foreach (var item in files)
        {
            digest.AppendData(Encoding.UTF8.GetBytes(item.RelativePath));
            digest.AppendData(separator);
            using var stream = new FileStream(item.FullPath, FileMode.Open, FileAccess.Read, FileShare.Read,
                buffer.Length, FileOptions.SequentialScan);
            int read;
            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                digest.AppendData(buffer, 0, read);
                totalBytes = checked(totalBytes + read);
            }
        }

        return new WhisperXDirectoryFingerprint(
            Convert.ToHexString(digest.GetHashAndReset()).ToLowerInvariant(), files.Length, totalBytes);
    }

    public static string ComputeFileSha256(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            1024 * 1024, FileOptions.SequentialScan);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    private static bool PathsEqual(string left, string right)
    {
        try
        {
            return string.Equals(Path.GetFullPath(left), Path.GetFullPath(right),
                OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }
        catch { return false; }
    }

    private static bool HasString(JsonElement root, string property, string expected) =>
        TryGetString(root, property, out var actual) &&
        string.Equals(actual, expected, StringComparison.Ordinal);

    private static bool TryGetString(JsonElement root, string property, out string value)
    {
        value = "";
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty(property, out var element) || element.ValueKind != JsonValueKind.String)
            return false;
        value = element.GetString() ?? "";
        return !string.IsNullOrWhiteSpace(value);
    }

    private static bool HasBoolean(JsonElement root, string property, bool expected) =>
        root.ValueKind == JsonValueKind.Object && root.TryGetProperty(property, out var element) &&
        (element.ValueKind == JsonValueKind.True || element.ValueKind == JsonValueKind.False) &&
        element.GetBoolean() == expected;

    private static bool TryGetInt32(JsonElement root, string property, out int value)
    {
        value = 0;
        return root.ValueKind == JsonValueKind.Object && root.TryGetProperty(property, out var element) &&
            element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out value);
    }

    private static bool TryGetInt64(JsonElement root, string property, out long value)
    {
        value = 0;
        return root.ValueKind == JsonValueKind.Object && root.TryGetProperty(property, out var element) &&
            element.ValueKind == JsonValueKind.Number && element.TryGetInt64(out value);
    }

    private static bool Fail(string reason, out string failureCode)
    {
        failureCode = reason;
        return false;
    }
}
