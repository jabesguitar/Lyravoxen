using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record SignedAlignmentEngineManifest(
    int SchemaVersion, string KeyId, string EngineId, string EngineVersion,
    string CodeSha256, string CodeLicenseSpdx, string CodeLicenseEvidenceSha256,
    string ModelId, string ModelRevision, string ModelSha256, string ModelLicenseSpdx,
    string ModelLicenseEvidenceSha256, bool SupportsSinging, bool SupportsReferenceLyrics,
    bool SupportsWordTimestamps, string[] Languages, DateTimeOffset NotBeforeUtc,
    DateTimeOffset ExpiresAtUtc, string ManifestId);

public sealed record SignedAlignmentEngineManifestEntry(
    SignedAlignmentEngineManifest Manifest, string SignatureBase64,
    string CodePayloadPath, string ModelPayloadPath,
    string CodeLicenseEvidencePath, string ModelLicenseEvidencePath);

/// <summary>
/// Verifies signed engine/model manifests, exact payload hashes and the actual license
/// evidence files. Public anchors must be provisioned by the host; absence or mismatch denies trust.
/// </summary>
public sealed class SignedAlignmentEngineTrustProvider : IAlignmentEngineTrustProvider, IDisposable
{
    private readonly Dictionary<string, ECDsa> _keys = new(StringComparer.Ordinal);
    private readonly HashSet<string> _revoked;
    private readonly Dictionary<string, (SignedAlignmentEngineManifest Manifest, string CodeHash, string ModelHash)> _valid =
        new(StringComparer.OrdinalIgnoreCase);
    private bool _disposed;

    public SignedAlignmentEngineTrustProvider(
        IEnumerable<SignedAlignmentEngineManifestEntry> entries,
        IReadOnlyDictionary<string, string> anchors,
        IEnumerable<string>? revoked = null,
        DateTimeOffset? nowUtc = null)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(anchors);
        _revoked = new HashSet<string>(revoked ?? Array.Empty<string>(), StringComparer.Ordinal);

        foreach (var anchor in anchors)
        {
            if (string.IsNullOrWhiteSpace(anchor.Key) || string.IsNullOrWhiteSpace(anchor.Value) ||
                _revoked.Contains(anchor.Key))
                continue;
            try
            {
                var bytes = Convert.FromBase64String(anchor.Value);
                var key = ECDsa.Create();
                key.ImportSubjectPublicKeyInfo(bytes, out var read);
                if (read != bytes.Length)
                {
                    key.Dispose();
                    continue;
                }
                _keys.Add(anchor.Key, key);
            }
            catch (Exception ex) when (ex is CryptographicException or FormatException or ArgumentException)
            {
            }
        }

        var now = (nowUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
        var ambiguous = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in entries)
        {
            if (entry?.Manifest is null || !Verify(entry, now, out var codeHash, out var modelHash))
                continue;
            var id = entry.Manifest.EngineId;
            if (ambiguous.Contains(id))
                continue;
            if (!_valid.TryAdd(id, (entry.Manifest, codeHash, modelHash)))
            {
                _valid.Remove(id);
                ambiguous.Add(id);
            }
        }
    }

    public bool IsTrusted(AlignmentEngineCapability capability, string codeHash, string modelHash)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(SignedAlignmentEngineTrustProvider));
        if (capability is null || capability.Languages is null ||
            !_valid.TryGetValue(capability.EngineId, out var verified))
            return false;

        var manifest = verified.Manifest;
        return capability.EngineVersion == manifest.EngineVersion &&
               capability.ModelId == manifest.ModelId &&
               capability.ModelRevision == manifest.ModelRevision &&
               capability.CodeLicenseSpdx == manifest.CodeLicenseSpdx &&
               capability.ModelLicenseSpdx == manifest.ModelLicenseSpdx &&
               capability.SupportsSinging == manifest.SupportsSinging &&
               capability.SupportsReferenceLyrics == manifest.SupportsReferenceLyrics &&
               capability.SupportsWordTimestamps == manifest.SupportsWordTimestamps &&
               manifest.Languages.Any(capability.Languages.Contains) &&
               string.Equals(codeHash, verified.CodeHash, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(modelHash, verified.ModelHash, StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        foreach (var key in _keys.Values)
            key.Dispose();
        _keys.Clear();
        _valid.Clear();
    }

    private bool Verify(
        SignedAlignmentEngineManifestEntry entry,
        DateTimeOffset now,
        out string codeHash,
        out string modelHash)
    {
        codeHash = modelHash = "";
        var manifest = entry.Manifest;
        if (manifest.SchemaVersion != 1 ||
            string.IsNullOrWhiteSpace(manifest.ManifestId) ||
            string.IsNullOrWhiteSpace(manifest.EngineId) ||
            string.IsNullOrWhiteSpace(manifest.EngineVersion) ||
            string.IsNullOrWhiteSpace(manifest.ModelId) ||
            string.IsNullOrWhiteSpace(manifest.ModelRevision) ||
            string.IsNullOrWhiteSpace(manifest.KeyId) ||
            _revoked.Contains(manifest.KeyId) ||
            !_keys.TryGetValue(manifest.KeyId, out var key) ||
            manifest.NotBeforeUtc > now ||
            manifest.ExpiresAtUtc <= now ||
            manifest.ExpiresAtUtc <= manifest.NotBeforeUtc ||
            !License(manifest.CodeLicenseSpdx) ||
            !License(manifest.ModelLicenseSpdx) ||
            !AlignmentEvidenceValidator.IsSha256(manifest.CodeLicenseEvidenceSha256) ||
            !AlignmentEvidenceValidator.IsSha256(manifest.ModelLicenseEvidenceSha256) ||
            !AlignmentEvidenceValidator.IsSha256(manifest.CodeSha256) ||
            !AlignmentEvidenceValidator.IsSha256(manifest.ModelSha256) ||
            manifest.Languages is null || manifest.Languages.Length == 0 ||
            !manifest.SupportsSinging || !manifest.SupportsReferenceLyrics ||
            !manifest.SupportsWordTimestamps || string.IsNullOrWhiteSpace(entry.SignatureBase64))
            return false;

        byte[] signature;
        try
        {
            signature = Convert.FromBase64String(entry.SignatureBase64);
        }
        catch (FormatException)
        {
            return false;
        }

        var payload = JsonSerializer.SerializeToUtf8Bytes(manifest);
        try
        {
            if (!key.VerifyData(payload, signature, HashAlgorithmName.SHA256))
                return false;
        }
        catch (CryptographicException)
        {
            return false;
        }

        try
        {
            codeHash = Hash(entry.CodePayloadPath);
            modelHash = Hash(entry.ModelPayloadPath);
            var codeLicenseHash = WhisperXRuntimeAttestationValidator.ComputeFileSha256(entry.CodeLicenseEvidencePath);
            var modelLicenseHash = WhisperXRuntimeAttestationValidator.ComputeFileSha256(entry.ModelLicenseEvidencePath);
            return string.Equals(codeHash, manifest.CodeSha256, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(modelHash, manifest.ModelSha256, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(codeLicenseHash, manifest.CodeLicenseEvidenceSha256, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(modelLicenseHash, manifest.ModelLicenseEvidenceSha256, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or
                                   InvalidOperationException or NotSupportedException)
        {
            codeHash = modelHash = "";
            return false;
        }
    }

    private static string Hash(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return Directory.Exists(path)
            ? WhisperXRuntimeAttestationValidator.ComputeDirectoryFingerprint(path).Sha256
            : WhisperXRuntimeAttestationValidator.ComputeFileSha256(path);
    }

    private static bool License(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        !value.Equals("unknown", StringComparison.OrdinalIgnoreCase) &&
        !value.Equals("NOASSERTION", StringComparison.OrdinalIgnoreCase) &&
        !value.Equals("pending", StringComparison.OrdinalIgnoreCase);
}
