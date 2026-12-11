using System.Security.Cryptography;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed class SignedAcousticAnchorPairEvidenceTrustProvider : IAcousticAnchorPairEvidenceTrustProvider, IDisposable
{
    private static readonly JsonSerializerOptions PayloadOptions = new() { PropertyNamingPolicy = null, WriteIndented = false };
    private readonly Dictionary<string, ECDsa> _keys = new(StringComparer.Ordinal);
    private readonly HashSet<string> _revoked;
    private readonly DateTimeOffset _nowUtc;
    private bool _disposed;

    public SignedAcousticAnchorPairEvidenceTrustProvider(
        IReadOnlyDictionary<string, string> trustedPublicKeysBase64,
        IEnumerable<string>? revokedKeyIds = null,
        DateTimeOffset? nowUtc = null)
    {
        ArgumentNullException.ThrowIfNull(trustedPublicKeysBase64);
        _nowUtc = (nowUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
        _revoked = new HashSet<string>(revokedKeyIds ?? Array.Empty<string>(), StringComparer.Ordinal);
        foreach (var entry in trustedPublicKeysBase64)
        {
            if (string.IsNullOrWhiteSpace(entry.Key) || string.IsNullOrWhiteSpace(entry.Value) || _revoked.Contains(entry.Key))
                continue;
            try
            {
                var bytes = Convert.FromBase64String(entry.Value);
                var key = ECDsa.Create();
                key.ImportSubjectPublicKeyInfo(bytes, out var read);
                if (read != bytes.Length || !_keys.TryAdd(entry.Key, key)) key.Dispose();
            }
            catch (Exception ex) when (ex is FormatException or CryptographicException or ArgumentException)
            {
                // Invalid public keys never become trust anchors.
            }
        }
    }

    public bool IsTrusted(AcousticAnchorPairEvidence evidence)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(SignedAcousticAnchorPairEvidenceTrustProvider));
        if (!HasCompleteEvidence(evidence) || string.IsNullOrWhiteSpace(evidence.KeyId) ||
            string.IsNullOrWhiteSpace(evidence.SignatureBase64) || _revoked.Contains(evidence.KeyId) ||
            !_keys.TryGetValue(evidence.KeyId, out var key))
            return false;

        var issued = evidence.IssuedAtUtc.ToUniversalTime();
        var expires = evidence.ExpiresAtUtc.ToUniversalTime();
        if (evidence.IssuedAtUtc == default || evidence.ExpiresAtUtc == default ||
            issued > _nowUtc || expires <= _nowUtc || expires <= issued)
            return false;

        byte[] signature;
        try { signature = Convert.FromBase64String(evidence.SignatureBase64); }
        catch (FormatException) { return false; }
        if (signature.Length == 0) return false;
        try { return key.VerifyData(BuildSigningPayload(evidence), signature, HashAlgorithmName.SHA256); }
        catch (CryptographicException) { return false; }
    }

    public static byte[] BuildSigningPayload(AcousticAnchorPairEvidence evidence)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        var payload = new SignedAcousticAnchorEvidencePayload(
            evidence.SchemaVersion, evidence.SessionId, evidence.ProducerId, evidence.ProducerVersion,
            evidence.MethodId, evidence.SourceAudioSha256.ToLowerInvariant(),
            evidence.TargetAudioSha256.ToLowerInvariant(), evidence.EvidenceArtifactSha256.ToLowerInvariant(),
            evidence.KeyId, evidence.IssuedAtUtc.ToUniversalTime(), evidence.ExpiresAtUtc.ToUniversalTime(),
            evidence.SourceEventId, evidence.TargetEventId, evidence.SourceTimeSeconds, evidence.TargetTimeSeconds,
            evidence.FeatureSimilarity, evidence.AmbiguityMargin, evidence.FingerprintSha256.ToLowerInvariant());
        return JsonSerializer.SerializeToUtf8Bytes(payload, PayloadOptions);
    }

    public void Dispose()
    {
        if (_disposed) return;
        foreach (var key in _keys.Values) key.Dispose();
        _keys.Clear();
        _disposed = true;
    }

    private static bool HasCompleteEvidence(AcousticAnchorPairEvidence? evidence) =>
        evidence is not null && evidence.SchemaVersion == 1 &&
        !string.IsNullOrWhiteSpace(evidence.SessionId) &&
        !string.IsNullOrWhiteSpace(evidence.ProducerId) &&
        !string.IsNullOrWhiteSpace(evidence.ProducerVersion) &&
        !string.IsNullOrWhiteSpace(evidence.MethodId) &&
        IsSha256(evidence.SourceAudioSha256) && IsSha256(evidence.TargetAudioSha256) &&
        IsSha256(evidence.EvidenceArtifactSha256);

    private static bool IsSha256(string? value) => value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private sealed record SignedAcousticAnchorEvidencePayload(
        int SchemaVersion, string SessionId, string ProducerId, string ProducerVersion, string MethodId,
        string SourceAudioSha256, string TargetAudioSha256, string EvidenceArtifactSha256,
        string KeyId, DateTimeOffset IssuedAtUtc, DateTimeOffset ExpiresAtUtc,
        string SourceEventId, string TargetEventId, double SourceTimeSeconds, double TargetTimeSeconds,
        double FeatureSimilarity, double AmbiguityMargin, string FingerprintSha256);
}
