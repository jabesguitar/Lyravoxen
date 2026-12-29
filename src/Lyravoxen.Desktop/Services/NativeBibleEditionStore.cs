using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lyravoxen.Services;

// Host-provisioned trust anchors must be obtained independently of the package.
// Authentication protects the reviewed authorization metadata; it does not grant
// legal permission by itself or establish editorial fidelity.
public sealed record NativeBibleTrustedKey(string PublicKeyBase64, IReadOnlyList<string> AllowedEditionIds);
public sealed record NativeBibleSignedApproval(int SchemaVersion, string KeyId, string Issuer,
    DateTimeOffset IssuedAtUtc, DateTimeOffset ExpiresAtUtc, NativeBibleApproval Approval, string SignatureBase64);

public sealed class NativeBibleEditionTrust
{
    private readonly Dictionary<string, NativeBibleTrustedKey> _keys;
    private readonly HashSet<string> _revoked;
    public NativeBibleEditionTrust(IReadOnlyDictionary<string, NativeBibleTrustedKey> trustedKeys,
        IEnumerable<string>? revokedKeyIds = null)
    {
        ArgumentNullException.ThrowIfNull(trustedKeys);
        _keys = trustedKeys.ToDictionary(entry => entry.Key, entry =>
            new NativeBibleTrustedKey(entry.Value.PublicKeyBase64,
                Array.AsReadOnly(entry.Value.AllowedEditionIds.ToArray())), StringComparer.Ordinal);
        _revoked = new HashSet<string>(revokedKeyIds ?? Array.Empty<string>(), StringComparer.Ordinal);
    }

    public bool IsTrusted(NativeBibleSignedApproval envelope, DateTimeOffset nowUtc)
    {
        if (envelope is null || envelope.SchemaVersion != 1 || envelope.Approval is null ||
            string.IsNullOrWhiteSpace(envelope.KeyId) || envelope.KeyId.Length > 128 ||
            string.IsNullOrWhiteSpace(envelope.Issuer) || envelope.Issuer.Length > 256 ||
            _revoked.Contains(envelope.KeyId) || !_keys.TryGetValue(envelope.KeyId, out var anchor) ||
            !anchor.AllowedEditionIds.Contains(envelope.Approval.EditionId, StringComparer.Ordinal) ||
            envelope.IssuedAtUtc == default || envelope.IssuedAtUtc > nowUtc ||
            envelope.ExpiresAtUtc <= nowUtc || envelope.ExpiresAtUtc <= envelope.IssuedAtUtc ||
            string.IsNullOrWhiteSpace(envelope.SignatureBase64) || envelope.SignatureBase64.Length > 4096)
            return false;
        try
        {
            var publicKey = Convert.FromBase64String(anchor.PublicKeyBase64);
            var signature = Convert.FromBase64String(envelope.SignatureBase64);
            using var key = ECDsa.Create();
            key.ImportSubjectPublicKeyInfo(publicKey, out var read);
            return read == publicKey.Length && key.VerifyData(BuildSigningPayload(envelope),
                signature, HashAlgorithmName.SHA256);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or CryptographicException)
        { return false; }
    }

    public static byte[] BuildSigningPayload(NativeBibleSignedApproval envelope) =>
        JsonSerializer.SerializeToUtf8Bytes(new
        {
            Purpose = "Lyravoxen.NativeBibleApproval.v1",
            envelope.SchemaVersion, envelope.KeyId, envelope.Issuer,
            IssuedAtUtc = envelope.IssuedAtUtc.ToUniversalTime(),
            ExpiresAtUtc = envelope.ExpiresAtUtc.ToUniversalTime(),
            envelope.Approval
        });
}

public sealed record NativeBibleInstalledEdition(string EditionId, string Revision, string InstallationId,
    string Copyright, DateTimeOffset AuthorizationExpiresAtUtc);
public sealed record NativeBibleInstalledCatalog(IReadOnlyList<NativeBibleInstalledEdition> Editions, int RejectedCount);

// Provisioned by the host/maintainer after independent legal review. No trust
// anchors are shipped until an actual authorized source is obtained.
public sealed record NativeBibleHostTrustConfiguration(int SchemaVersion,
    Dictionary<string, NativeBibleTrustedKey> TrustedKeys, string[] RevokedKeyIds);

// Immutable directory per signed package, no implicit switch of an active edition.
// Package and authorization are promoted together, and are rechecked on every open.
public sealed class NativeBibleEditionStore
{
    private const int MaximumPackageBytes = 128 * 1024 * 1024;
    private const int MaximumApprovalBytes = 64 * 1024;
    private static readonly JsonSerializerOptions Options = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };
    private readonly string _root;
    private readonly NativeBibleEditionTrust _trust;
    public NativeBibleEditionStore(string root, NativeBibleEditionTrust trust)
    {
        _root = Path.GetFullPath(root);
        _trust = trust ?? throw new ArgumentNullException(nameof(trust));
    }

    public static NativeBibleEditionStore? OpenHostProvisioned(string storageRoot, string trustFile)
    {
        if (!File.Exists(trustFile)) return null;
        var bytes = ReadBounded(trustFile, MaximumApprovalBytes);
        var config = JsonSerializer.Deserialize<NativeBibleHostTrustConfiguration>(bytes, Options)
            ?? throw new InvalidDataException("Configuração de confiança vazia.");
        if (config.SchemaVersion != 1 || config.TrustedKeys is null || config.TrustedKeys.Count > 64 ||
            config.RevokedKeyIds is null || config.RevokedKeyIds.Length > 256)
            throw new InvalidDataException("Configuração de confiança inválida.");
        foreach (var entry in config.TrustedKeys)
        {
            if (string.IsNullOrWhiteSpace(entry.Key) || entry.Key.Length > 128 ||
                entry.Value is null || string.IsNullOrWhiteSpace(entry.Value.PublicKeyBase64) ||
                entry.Value.PublicKeyBase64.Length > 4096 ||
                entry.Value.AllowedEditionIds is null || entry.Value.AllowedEditionIds.Count is < 1 or > 64 ||
                entry.Value.AllowedEditionIds.Any(id => string.IsNullOrWhiteSpace(id) || id.Length > 128))
                throw new InvalidDataException("Entrada de confiança editorial inválida.");
        }
        if (config.RevokedKeyIds.Any(id => string.IsNullOrWhiteSpace(id) || id.Length > 128))
            throw new InvalidDataException("Identificador de revogação editorial inválido.");
        if (config.TrustedKeys.Count == 0) return null;
        return new NativeBibleEditionStore(storageRoot,
            new NativeBibleEditionTrust(config.TrustedKeys, config.RevokedKeyIds));
    }

    public NativeBibleInstalledEdition InstallFromFiles(string packagePath, string approvalPath,
        DateTimeOffset nowUtc)
    {
        var approval = JsonSerializer.Deserialize<NativeBibleSignedApproval>(
            ReadBounded(approvalPath, MaximumApprovalBytes), Options)
            ?? throw new InvalidDataException("Autorização vazia.");
        RequireTrust(approval, nowUtc);
        return Install(ReadBounded(packagePath, MaximumPackageBytes), approval, nowUtc);
    }

    // Only fully opened and revalidated editions are advertised as available.
    // Staging directories and failed/expired packages are never selected.
    public NativeBibleInstalledCatalog ListInstalled(DateTimeOffset nowUtc)
    {
        if (!Directory.Exists(_root))
            return new(Array.Empty<NativeBibleInstalledEdition>(), 0);
        CheckDirectory(_root);
        var valid = new List<NativeBibleInstalledEdition>();
        var rejected = 0;
        foreach (var directory in Directory.EnumerateDirectories(_root).Take(101))
        {
            var id = Path.GetFileName(directory);
            if (id.StartsWith(".stage-", StringComparison.Ordinal)) continue;
            if (valid.Count + rejected >= 100)
            {
                rejected++;
                break;
            }
            try { valid.Add(Open(id, nowUtc).Edition); }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or
                JsonException or ArgumentException or InvalidOperationException)
            { rejected++; }
        }
        return new(valid.OrderBy(item => item.EditionId == NativeBibleEditionCatalog.PreferredEdition ? 0 : 1)
            .ThenBy(item => item.EditionId, StringComparer.Ordinal)
            .ThenBy(item => item.Revision, StringComparer.Ordinal)
            .ThenBy(item => item.InstallationId, StringComparer.Ordinal).ToArray(), rejected);
    }

    public NativeBibleInstalledEdition Install(byte[] packageBytes, NativeBibleSignedApproval envelope,
        DateTimeOffset nowUtc)
    {
        ArgumentNullException.ThrowIfNull(packageBytes);
        RequireTrust(envelope, nowUtc);
        var package = NativeBibleEditionPackage.Load(packageBytes, envelope.Approval);
        var approvalBytes = JsonSerializer.SerializeToUtf8Bytes(envelope);
        if (approvalBytes.Length > MaximumApprovalBytes) throw new InvalidDataException("Autorização acima do limite.");
        var installationId = Convert.ToHexString(SHA256.HashData(approvalBytes));
        Directory.CreateDirectory(_root);
        CheckDirectory(_root);
        var finalPath = Path.Combine(_root, installationId);
        if (Directory.Exists(finalPath))
            return Open(installationId, nowUtc).Edition;
        var staging = Path.Combine(_root, ".stage-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        try
        {
            WriteNew(Path.Combine(staging, "edition.json"), packageBytes);
            WriteNew(Path.Combine(staging, "approval.json"), approvalBytes);
            // Check the actual staged bytes, not merely the inputs supplied by the caller.
            _ = OpenDirectory(staging, installationId, nowUtc);
            try { Directory.Move(staging, finalPath); }
            catch (IOException) when (Directory.Exists(finalPath)) { return Open(installationId, nowUtc).Edition; }
            return new(package.EditionId, package.Revision, installationId, package.Copyright, envelope.ExpiresAtUtc);
        }
        finally { try { if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true); } catch { } }
    }

    public (NativeBibleInstalledEdition Edition, NativeBibleEditionPackage Package) Open(string installationId,
        DateTimeOffset nowUtc)
    {
        if (installationId is null || installationId.Length != 64 ||
            installationId.Any(ch => !Uri.IsHexDigit(ch)) ||
            installationId != installationId.ToUpperInvariant())
            throw new InvalidDataException("Identificador de instalação inválido.");
        CheckDirectory(_root);
        return OpenDirectory(Path.Combine(_root, installationId), installationId, nowUtc);
    }

    private (NativeBibleInstalledEdition Edition, NativeBibleEditionPackage Package) OpenDirectory(
        string path, string installationId, DateTimeOffset nowUtc)
    {
        CheckDirectory(path);
        var approvalBytes = ReadBounded(Path.Combine(path, "approval.json"), MaximumApprovalBytes);
        if (!string.Equals(Convert.ToHexString(SHA256.HashData(approvalBytes)), installationId, StringComparison.Ordinal))
            throw new InvalidDataException("Autorização instalada alterada.");
        var envelope = JsonSerializer.Deserialize<NativeBibleSignedApproval>(approvalBytes, Options)
            ?? throw new InvalidDataException("Autorização instalada vazia.");
        RequireTrust(envelope, nowUtc);
        var bytes = ReadBounded(Path.Combine(path, "edition.json"), MaximumPackageBytes);
        var package = NativeBibleEditionPackage.Load(bytes, envelope.Approval);
        return (new(package.EditionId, package.Revision, installationId, package.Copyright,
            envelope.ExpiresAtUtc), package);
    }

    private void RequireTrust(NativeBibleSignedApproval envelope, DateTimeOffset nowUtc)
    {
        if (!_trust.IsTrusted(envelope, nowUtc))
            throw new InvalidDataException("Autorização sem assinatura confiável, revogada ou vencida.");
    }
    private static void CheckDirectory(string path)
    {
        var info = new DirectoryInfo(path);
        if (!info.Exists || (info.Attributes & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Pasta de edições ausente ou não confiável.");
    }
    private static byte[] ReadBounded(string path, int maximum)
    {
        var info = new FileInfo(path);
        if (!info.Exists || (info.Attributes & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Arquivo de edição ausente ou não confiável.");
        using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (input.Length <= 0 || input.Length > maximum)
            throw new InvalidDataException("Arquivo de edição acima do limite.");
        var bytes = new byte[checked((int)input.Length)];
        input.ReadExactly(bytes);
        if (input.ReadByte() != -1) throw new InvalidDataException("Arquivo de edição mudou durante leitura.");
        return bytes;
    }
    private static void WriteNew(string path, byte[] bytes)
    {
        using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            64 * 1024, FileOptions.WriteThrough);
        output.Write(bytes);
        output.Flush(flushToDisk: true);
    }
}
