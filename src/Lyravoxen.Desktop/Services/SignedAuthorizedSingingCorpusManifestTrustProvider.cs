using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lyravoxen.Services;

public sealed record SignedAuthorizedSingingCorpusManifestEnvelope(
    int SchemaVersion, string ManifestId, string KeyId, string ManifestSha256,
    string CorpusOwner, string LanguageTag, DateTimeOffset IssuedAtUtc,
    DateTimeOffset ExpiresAtUtc, string SignatureBase64);

public interface IAuthorizedSingingCorpusManifestTrustProvider
{
    bool IsTrusted(
        SignedAuthorizedSingingCorpusManifestEnvelope envelope,
        string actualManifestSha256,
        string corpusOwner,
        string languageTag);
}

/// <summary>
/// Verifies a corpus-manifest envelope against host-provisioned public anchors.
/// It authenticates the signed manifest metadata, not the underlying legal documents.
/// Missing, unknown, revoked, expired or mismatched anchors deny trust.
/// </summary>
public sealed class SignedAuthorizedSingingCorpusManifestTrustProvider : IAuthorizedSingingCorpusManifestTrustProvider, IDisposable
{
    private static readonly JsonSerializerOptions PayloadOptions = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = false
    };

    private readonly Dictionary<string, ECDsa> _keys = new(StringComparer.Ordinal);
    private readonly HashSet<string> _revoked;
    private readonly DateTimeOffset _nowUtc;
    private bool _disposed;

    public SignedAuthorizedSingingCorpusManifestTrustProvider(
        IReadOnlyDictionary<string, string> trustedPublicKeysBase64,
        IEnumerable<string>? revokedKeyIds = null,
        DateTimeOffset? nowUtc = null)
    {
        ArgumentNullException.ThrowIfNull(trustedPublicKeysBase64);
        _nowUtc = (nowUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
        _revoked = new HashSet<string>(revokedKeyIds ?? Array.Empty<string>(), StringComparer.Ordinal);
        foreach (var entry in trustedPublicKeysBase64)
        {
            if (string.IsNullOrWhiteSpace(entry.Key) || string.IsNullOrWhiteSpace(entry.Value) ||
                _revoked.Contains(entry.Key))
                continue;
            try
            {
                var bytes = Convert.FromBase64String(entry.Value);
                var key = ECDsa.Create();
                key.ImportSubjectPublicKeyInfo(bytes, out var read);
                if (read != bytes.Length || !_keys.TryAdd(entry.Key, key))
                    key.Dispose();
            }
            catch (Exception ex) when (ex is FormatException or CryptographicException or ArgumentException)
            {
                // Invalid anchors never become trusted keys.
            }
        }
    }

    public bool IsTrusted(
        SignedAuthorizedSingingCorpusManifestEnvelope envelope,
        string actualManifestSha256,
        string corpusOwner,
        string languageTag)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(SignedAuthorizedSingingCorpusManifestTrustProvider));
        if (envelope is null || envelope.SchemaVersion != 1 ||
            string.IsNullOrWhiteSpace(envelope.ManifestId) || envelope.ManifestId.Length > 256 ||
            string.IsNullOrWhiteSpace(envelope.KeyId) || _revoked.Contains(envelope.KeyId) ||
            !_keys.TryGetValue(envelope.KeyId, out var key) ||
            !AlignmentEvidenceValidator.IsSha256(envelope.ManifestSha256) ||
            !AlignmentEvidenceValidator.IsSha256(actualManifestSha256) ||
            !string.Equals(envelope.ManifestSha256, actualManifestSha256, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(envelope.CorpusOwner, corpusOwner, StringComparison.Ordinal) ||
            !string.Equals(envelope.LanguageTag, languageTag, StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(envelope.SignatureBase64))
            return false;

        var issued = envelope.IssuedAtUtc.ToUniversalTime();
        var expires = envelope.ExpiresAtUtc.ToUniversalTime();
        if (envelope.IssuedAtUtc == default || envelope.ExpiresAtUtc == default ||
            issued > _nowUtc || expires <= _nowUtc || expires <= issued)
            return false;

        byte[] signature;
        try { signature = Convert.FromBase64String(envelope.SignatureBase64); }
        catch (FormatException) { return false; }
        if (signature.Length == 0)
            return false;
        try
        {
            return key.VerifyData(BuildSigningPayload(envelope), signature, HashAlgorithmName.SHA256);
        }
        catch (CryptographicException)
        {
            return false;
        }
    }

    public static byte[] BuildSigningPayload(SignedAuthorizedSingingCorpusManifestEnvelope envelope)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        var payload = new SignedCorpusManifestPayload(
            envelope.SchemaVersion,
            envelope.ManifestId,
            envelope.KeyId,
            envelope.ManifestSha256.ToLowerInvariant(),
            envelope.CorpusOwner,
            envelope.LanguageTag,
            envelope.IssuedAtUtc.ToUniversalTime(),
            envelope.ExpiresAtUtc.ToUniversalTime());
        return JsonSerializer.SerializeToUtf8Bytes(payload, PayloadOptions);
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        foreach (var key in _keys.Values)
            key.Dispose();
        _keys.Clear();
        _disposed = true;
    }

    private sealed record SignedCorpusManifestPayload(
        int SchemaVersion, string ManifestId, string KeyId, string ManifestSha256,
        string CorpusOwner, string LanguageTag, DateTimeOffset IssuedAtUtc,
        DateTimeOffset ExpiresAtUtc);
}
