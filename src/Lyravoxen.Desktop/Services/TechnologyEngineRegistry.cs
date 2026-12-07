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
    DateTimeOffset RecordedAtUtc);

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
        if (runtimeChanged) differences.Add("Supported runtime set changed.");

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
}
