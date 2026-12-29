using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

public sealed record TechnologyEngineManifest(
    string EngineId,
    string DisplayName,
    string Version,
    string SourceUri,
    string LicenseId,
    string Sha256,
    IReadOnlyList<string> SupportedRuntimes,
    bool Enabled,
    DateTimeOffset RecordedAtUtc)
{
    public EngineResourceRequirements? ResourceRequirements { get; init; }
}

public sealed record EngineResourceRequirements(
    int SchemaVersion,
    string? Architecture = null,
    IReadOnlyList<string>? RequiredCpuFeatures = null,
    int? MinimumLogicalProcessors = null,
    long? MinimumPhysicalMemoryBytes = null,
    long? RecommendedPhysicalMemoryBytes = null,
    long? MinimumAvailablePhysicalMemoryBytes = null,
    long? MinimumGpuMemoryBytes = null,
    string? RequiredGpuBackend = null,
    long? ModelBytes = null,
    long? MinimumStagingBytes = null,
    string? EvidenceSourceUri = null,
    string? EvidenceRevision = null,
    string? EvidenceSha256 = null);

public enum EngineResourceCompatibilityStatus
{
    Compatible,
    Incompatible,
    Unknown
}

public sealed record EngineResourceCompatibilityAssessment(
    EngineResourceCompatibilityStatus Status,
    IReadOnlyList<string> PassedChecks,
    IReadOnlyList<string> FailedChecks,
    IReadOnlyList<string> UnknownChecks,
    IReadOnlyList<string> AdvisoryWarnings);

public sealed record TechnologyEngineValidation(
    bool IsValid,
    IReadOnlyList<string> Errors);

public sealed record TechnologyUpgradeAssessment(
    bool IsSameEngine,
    bool IsNewerVersion,
    bool HashChanged,
    bool LicenseChanged,
    bool RuntimeCompatibilityChanged,
    bool RequiresHumanApproval,
    IReadOnlyList<string> Differences,
    TechnologyEngineManifest? RollbackManifest);

/// <summary>
/// Local metadata-only engine registry. It never downloads, installs, executes or promotes engines.
/// </summary>
public static class TechnologyEngineRegistry
{
    private static readonly Regex Sha256Pattern = new("^[a-fA-F0-9]{64}$", RegexOptions.Compiled);

    public static TechnologyEngineValidation Validate(TechnologyEngineManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(manifest.EngineId)) errors.Add("EngineId is required.");
        if (string.IsNullOrWhiteSpace(manifest.DisplayName)) errors.Add("DisplayName is required.");
        if (!Version.TryParse(manifest.Version, out _)) errors.Add("Version must be a valid numeric version.");
        if (!Uri.TryCreate(manifest.SourceUri, UriKind.Absolute, out var source) ||
            source.Scheme is not ("https" or "file"))
            errors.Add("SourceUri must use HTTPS or a local file URI.");
        if (string.IsNullOrWhiteSpace(manifest.LicenseId)) errors.Add("LicenseId is required.");
        if (!Sha256Pattern.IsMatch(manifest.Sha256 ?? string.Empty)) errors.Add("Sha256 must contain exactly 64 hexadecimal characters.");
        if (manifest.SupportedRuntimes is null || manifest.SupportedRuntimes.Count == 0 ||
            manifest.SupportedRuntimes.Any(string.IsNullOrWhiteSpace))
            errors.Add("At least one supported runtime is required.");
        if (manifest.RecordedAtUtc == default) errors.Add("RecordedAtUtc is required.");
        if (manifest.ResourceRequirements is not null)
            errors.AddRange(TechnologyEngineResourceRequirementsValidator.Validate(manifest.ResourceRequirements)
                .Select(error => "ResourceRequirements: " + error));
        return new TechnologyEngineValidation(errors.Count == 0, errors);
    }

    public static TechnologyUpgradeAssessment Compare(
        TechnologyEngineManifest current,
        TechnologyEngineManifest candidate)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(candidate);
        var currentValidation = Validate(current);
        var candidateValidation = Validate(candidate);
        var differences = new List<string>();
        if (!currentValidation.IsValid) differences.AddRange(currentValidation.Errors.Select(error => "Current: " + error));
        if (!candidateValidation.IsValid) differences.AddRange(candidateValidation.Errors.Select(error => "Candidate: " + error));

        var sameEngine = string.Equals(current.EngineId, candidate.EngineId, StringComparison.Ordinal);
        if (!sameEngine) differences.Add("Engine identity differs.");
        var currentVersion = Version.TryParse(current.Version, out var cv) ? cv : new Version(0, 0);
        var candidateVersion = Version.TryParse(candidate.Version, out var nv) ? nv : new Version(0, 0);
        var newer = candidateVersion > currentVersion;
        if (!newer) differences.Add("Candidate version is not newer.");
        var hashChanged = !string.Equals(current.Sha256, candidate.Sha256, StringComparison.OrdinalIgnoreCase);
        if (hashChanged) differences.Add("Engine payload hash changed.");
        var licenseChanged = !string.Equals(current.LicenseId, candidate.LicenseId, StringComparison.Ordinal);
        if (licenseChanged) differences.Add("License identifier changed.");
        var currentRuntimes = current.SupportedRuntimes ?? Array.Empty<string>();
        var candidateRuntimes = candidate.SupportedRuntimes ?? Array.Empty<string>();
        var runtimeChanged = !currentRuntimes.OrderBy(x => x, StringComparer.Ordinal)
            .SequenceEqual(candidateRuntimes.OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal);
        var resourceRequirementsChanged = !ResourceRequirementsEquivalent(
            current.ResourceRequirements, candidate.ResourceRequirements);
        if (resourceRequirementsChanged) differences.Add("Engine resource requirements changed.");
        runtimeChanged |= resourceRequirementsChanged;

        // Even a valid, newer candidate is only assessed; no mutation or automatic promotion exists.
        return new TechnologyUpgradeAssessment(
            sameEngine, newer, hashChanged, licenseChanged, runtimeChanged,
            true, differences, current);
    }

    public static bool VerifyPayloadHash(Stream payload, string expectedSha256)
    {
        ArgumentNullException.ThrowIfNull(payload);
        if (!Sha256Pattern.IsMatch(expectedSha256 ?? string.Empty))
            return false;
        var actual = Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();
        return string.Equals(actual, expectedSha256, StringComparison.OrdinalIgnoreCase);
    }

    private static bool ResourceRequirementsEquivalent(
        EngineResourceRequirements? left, EngineResourceRequirements? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null || right is null) return false;
        var leftFeatures = (left.RequiredCpuFeatures ?? Array.Empty<string>())
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase);
        var rightFeatures = (right.RequiredCpuFeatures ?? Array.Empty<string>())
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase);
        return left.SchemaVersion == right.SchemaVersion &&
            string.Equals(left.Architecture, right.Architecture, StringComparison.OrdinalIgnoreCase) &&
            leftFeatures.SequenceEqual(rightFeatures, StringComparer.OrdinalIgnoreCase) &&
            left.MinimumLogicalProcessors == right.MinimumLogicalProcessors &&
            left.MinimumPhysicalMemoryBytes == right.MinimumPhysicalMemoryBytes &&
            left.RecommendedPhysicalMemoryBytes == right.RecommendedPhysicalMemoryBytes &&
            left.MinimumAvailablePhysicalMemoryBytes == right.MinimumAvailablePhysicalMemoryBytes &&
            left.MinimumGpuMemoryBytes == right.MinimumGpuMemoryBytes &&
            string.Equals(left.RequiredGpuBackend, right.RequiredGpuBackend, StringComparison.OrdinalIgnoreCase) &&
            left.ModelBytes == right.ModelBytes &&
            left.MinimumStagingBytes == right.MinimumStagingBytes &&
            string.Equals(left.EvidenceSourceUri, right.EvidenceSourceUri, StringComparison.Ordinal) &&
            string.Equals(left.EvidenceRevision, right.EvidenceRevision, StringComparison.Ordinal) &&
            string.Equals(left.EvidenceSha256, right.EvidenceSha256, StringComparison.OrdinalIgnoreCase);
    }
}

public static class TechnologyEngineResourceRequirementsValidator
{
    private static readonly Regex Sha256Pattern = new("^[a-fA-F0-9]{64}$", RegexOptions.Compiled);

    public static IReadOnlyList<string> Validate(EngineResourceRequirements requirements)
    {
        ArgumentNullException.ThrowIfNull(requirements);
        var errors = new List<string>();
        if (requirements.SchemaVersion != 1) errors.Add("SchemaVersion must be 1.");
        if (requirements.Architecture is not null && string.IsNullOrWhiteSpace(requirements.Architecture))
            errors.Add("Architecture cannot be empty.");
        var cpuFeatures = requirements.RequiredCpuFeatures ?? Array.Empty<string>();
        if (cpuFeatures.Any(string.IsNullOrWhiteSpace)) errors.Add("RequiredCpuFeatures cannot contain empty values.");
        if (cpuFeatures.Distinct(StringComparer.OrdinalIgnoreCase).Count() != cpuFeatures.Count)
            errors.Add("RequiredCpuFeatures cannot contain duplicates.");
        if (requirements.MinimumLogicalProcessors is <= 0)
            errors.Add("MinimumLogicalProcessors must be positive.");
        ValidatePositive(requirements.MinimumPhysicalMemoryBytes, "MinimumPhysicalMemoryBytes", errors);
        ValidatePositive(requirements.RecommendedPhysicalMemoryBytes, "RecommendedPhysicalMemoryBytes", errors);
        ValidatePositive(requirements.MinimumAvailablePhysicalMemoryBytes, "MinimumAvailablePhysicalMemoryBytes", errors);
        ValidatePositive(requirements.MinimumGpuMemoryBytes, "MinimumGpuMemoryBytes", errors);
        ValidatePositive(requirements.ModelBytes, "ModelBytes", errors);
        ValidatePositive(requirements.MinimumStagingBytes, "MinimumStagingBytes", errors);
        if (requirements.MinimumPhysicalMemoryBytes is long minimum &&
            requirements.RecommendedPhysicalMemoryBytes is long recommended && recommended < minimum)
            errors.Add("RecommendedPhysicalMemoryBytes cannot be below the minimum.");
        if (requirements.RequiredGpuBackend is not null && string.IsNullOrWhiteSpace(requirements.RequiredGpuBackend))
            errors.Add("RequiredGpuBackend cannot be empty.");

        if (requirements.EvidenceSourceUri is not null &&
            (!Uri.TryCreate(requirements.EvidenceSourceUri, UriKind.Absolute, out var source) ||
             !string.Equals(source.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)))
            errors.Add("EvidenceSourceUri must be an absolute HTTPS URI.");
        if (requirements.EvidenceRevision is not null && string.IsNullOrWhiteSpace(requirements.EvidenceRevision))
            errors.Add("EvidenceRevision cannot be empty.");
        if (requirements.EvidenceSha256 is not null && !Sha256Pattern.IsMatch(requirements.EvidenceSha256))
            errors.Add("EvidenceSha256 must contain exactly 64 hexadecimal characters.");

        var hasDeclaredRequirements = requirements.Architecture is not null || cpuFeatures.Count > 0 ||
            requirements.MinimumLogicalProcessors.HasValue || requirements.MinimumPhysicalMemoryBytes.HasValue ||
            requirements.RecommendedPhysicalMemoryBytes.HasValue ||
            requirements.MinimumAvailablePhysicalMemoryBytes.HasValue ||
            requirements.MinimumGpuMemoryBytes.HasValue || requirements.RequiredGpuBackend is not null ||
            requirements.ModelBytes.HasValue || requirements.MinimumStagingBytes.HasValue;
        if (hasDeclaredRequirements &&
            (string.IsNullOrWhiteSpace(requirements.EvidenceSourceUri) ||
             string.IsNullOrWhiteSpace(requirements.EvidenceRevision) ||
             !Sha256Pattern.IsMatch(requirements.EvidenceSha256 ?? string.Empty)))
            errors.Add("Declared resource values require HTTPS source, immutable evidence revision and SHA-256.");

        return errors;
    }

    private static void ValidatePositive(long? value, string name, List<string> errors)
    {
        if (value is <= 0) errors.Add(name + " must be positive when declared.");
    }
}

public static class EngineResourceCompatibilityEvaluator
{
    public static EngineResourceCompatibilityAssessment Evaluate(
        EngineResourceRequirements? requirements,
        HardwareCapabilityProfile hardware,
        StorageCapabilitySnapshot? storage = null)
    {
        ArgumentNullException.ThrowIfNull(hardware);
        var passed = new List<string>();
        var failed = new List<string>();
        var unknown = new List<string>();
        var advisories = new List<string>();
        if (requirements is null)
            return new EngineResourceCompatibilityAssessment(
                EngineResourceCompatibilityStatus.Unknown, passed, failed,
                new[] { "resource_requirements_missing" }, advisories);

        var validationErrors = TechnologyEngineResourceRequirementsValidator.Validate(requirements);
        if (validationErrors.Count > 0)
            return new EngineResourceCompatibilityAssessment(
                EngineResourceCompatibilityStatus.Unknown, passed, failed,
                new[] { "resource_manifest_invalid" }.Concat(validationErrors).ToArray(), advisories);

        var hasCompatibilityRequirement = false;
        if (requirements.Architecture is not null)
        {
            hasCompatibilityRequirement = true;
            if (string.IsNullOrWhiteSpace(hardware.Architecture))
                unknown.Add("architecture_unknown");
            else if (string.Equals(hardware.Architecture, requirements.Architecture, StringComparison.OrdinalIgnoreCase))
                passed.Add("architecture_match");
            else
                failed.Add("architecture_mismatch");
        }

        foreach (var feature in requirements.RequiredCpuFeatures ?? Array.Empty<string>())
        {
            hasCompatibilityRequirement = true;
            var supported = IsCpuFeatureAvailable(feature, hardware);
            if (supported is null) unknown.Add("cpu_feature_unknown:" + feature);
            else if (supported.Value) passed.Add("cpu_feature:" + feature.ToLowerInvariant());
            else failed.Add("cpu_feature_missing:" + feature.ToLowerInvariant());
        }

        if (requirements.MinimumLogicalProcessors is int minimumProcessors)
        {
            hasCompatibilityRequirement = true;
            if (hardware.LogicalProcessors <= 0) unknown.Add("logical_processors_unknown");
            else if (hardware.LogicalProcessors >= minimumProcessors) passed.Add("logical_processors_minimum_met");
            else failed.Add("logical_processors_below_minimum");
        }

        if (requirements.MinimumPhysicalMemoryBytes is long minimumPhysical)
        {
            hasCompatibilityRequirement = true;
            if (!hardware.PhysicalMemoryQuerySupported || hardware.PhysicalMemoryTotalBytes is not long totalPhysical)
                unknown.Add("physical_memory_total_unknown");
            else if (totalPhysical >= minimumPhysical) passed.Add("physical_memory_minimum_met");
            else failed.Add("physical_memory_below_minimum");
        }

        if (requirements.MinimumAvailablePhysicalMemoryBytes is long minimumAvailable)
        {
            hasCompatibilityRequirement = true;
            if (!hardware.PhysicalMemoryQuerySupported || hardware.PhysicalMemoryAvailableBytes is not long availablePhysical)
                unknown.Add("physical_memory_available_unknown");
            else if (availablePhysical >= minimumAvailable) passed.Add("physical_memory_available_minimum_met");
            else failed.Add("physical_memory_available_below_minimum");
        }

        if (requirements.RecommendedPhysicalMemoryBytes is long recommended &&
            hardware.PhysicalMemoryQuerySupported && hardware.PhysicalMemoryTotalBytes is long totalForRecommendation &&
            totalForRecommendation < recommended)
            advisories.Add("physical_memory_below_recommended");
        else if (requirements.RecommendedPhysicalMemoryBytes.HasValue && !hardware.PhysicalMemoryQuerySupported)
            advisories.Add("recommended_physical_memory_not_assessed");

        if (requirements.MinimumGpuMemoryBytes.HasValue)
        {
            hasCompatibilityRequirement = true;
            unknown.Add("gpu_vram_provider_unavailable");
        }
        if (requirements.RequiredGpuBackend is not null)
        {
            hasCompatibilityRequirement = true;
            unknown.Add("gpu_backend_provider_unavailable");
        }

        if (requirements.MinimumStagingBytes is long minimumStaging)
        {
            hasCompatibilityRequirement = true;
            if (storage is null) unknown.Add("staging_storage_unknown");
            else if (!storage.VolumeReady) failed.Add("staging_volume_unavailable");
            else if (storage.AvailableFreeSpaceBytes < minimumStaging) failed.Add("staging_space_below_minimum");
            else passed.Add("staging_space_minimum_met");
        }

        if (requirements.ModelBytes.HasValue)
            advisories.Add("model_size_declared_bytes:" + requirements.ModelBytes.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
        if (!hasCompatibilityRequirement)
            unknown.Add("resource_requirements_not_declared");

        var status = failed.Count > 0
            ? EngineResourceCompatibilityStatus.Incompatible
            : unknown.Count > 0 || passed.Count == 0
                ? EngineResourceCompatibilityStatus.Unknown
                : EngineResourceCompatibilityStatus.Compatible;
        return new EngineResourceCompatibilityAssessment(status, passed, failed, unknown, advisories);
    }

    private static bool? IsCpuFeatureAvailable(string feature, HardwareCapabilityProfile hardware) =>
        feature.Trim().ToLowerInvariant() switch
        {
            "sse" => hardware.Sse,
            "sse2" => hardware.Sse2,
            "avx" => hardware.Avx,
            "avx2" => hardware.Avx2,
            "fma" => hardware.Fma,
            "f16c" => hardware.F16C,
            "avx512f" => hardware.Avx512F,
            _ => null
        };
}
