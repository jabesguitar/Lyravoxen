using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record AlignmentShadowCacheIdentity(
    string RecordingId,
    string AudioSha256,
    string LyricsSha256,
    string LanguageTag,
    string EngineId,
    string EngineVersion,
    string ModelId,
    string ModelRevision,
    string PipelineSchema,
    string ConfigurationSha256);

public sealed record AlignmentShadowCacheEnvelope(
    int SchemaVersion,
    AlignmentShadowCacheIdentity Identity,
    DateTimeOffset CreatedAtUtc,
    string PayloadSha256,
    string PayloadJson);

public sealed record AlignmentShadowCacheReadResult(
    bool Hit,
    string ReasonCode,
    string? PayloadJson,
    string? EntrySha256);

/// <summary>
/// Additive cache for diagnostic/shadow alignment results only.
/// It never reads, writes, deletes or migrates the active lyric timeline, media library or engine runtime.
/// </summary>
public sealed class AlignmentShadowResultCache
{
    public const int CurrentSchemaVersion = 1;
    private const int MaximumPayloadCharacters = 4_000_000;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    private readonly string _root;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public AlignmentShadowResultCache(string dedicatedCacheDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dedicatedCacheDirectory);
        _root = Path.GetFullPath(dedicatedCacheDirectory);
    }

    public string CacheDirectory => _root;

    public async Task<string> StoreAsync(
        AlignmentShadowCacheIdentity identity,
        string payloadJson,
        CancellationToken cancellationToken = default)
    {
        ValidateIdentity(identity);
        ArgumentNullException.ThrowIfNull(payloadJson);
        if (payloadJson.Length is < 1 or > MaximumPayloadCharacters)
            throw new ArgumentOutOfRangeException(nameof(payloadJson), "Shadow cache payload size is outside the allowed bounds.");

        using var payloadDocument = JsonDocument.Parse(payloadJson);
        var canonicalPayload = payloadDocument.RootElement.GetRawText();
        var payloadHash = Sha256(Encoding.UTF8.GetBytes(canonicalPayload));
        var envelope = new AlignmentShadowCacheEnvelope(
            CurrentSchemaVersion, identity, DateTimeOffset.UtcNow, payloadHash, canonicalPayload);
        var serialized = JsonSerializer.Serialize(envelope, JsonOptions);
        var entryHash = Sha256(Encoding.UTF8.GetBytes(serialized));
        var destination = GetEntryPath(identity);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            Directory.CreateDirectory(_root);
            var temporary = Path.Combine(_root, "." + Path.GetFileName(destination) + "." +
                Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write,
                    FileShare.None, 16_384, FileOptions.Asynchronous | FileOptions.WriteThrough))
                {
                    var bytes = Encoding.UTF8.GetBytes(serialized);
                    await stream.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
                    await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
                    stream.Flush(flushToDisk: true);
                }

                cancellationToken.ThrowIfCancellationRequested();
                File.Move(temporary, destination, overwrite: true);
            }
            finally
            {
                try { if (File.Exists(temporary)) File.Delete(temporary); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
        finally { _gate.Release(); }

        return entryHash;
    }

    public async Task<AlignmentShadowCacheReadResult> TryReadAsync(
        AlignmentShadowCacheIdentity expectedIdentity,
        CancellationToken cancellationToken = default)
    {
        ValidateIdentity(expectedIdentity);
        var path = GetEntryPath(expectedIdentity);
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!File.Exists(path))
                return new(false, "cache_miss", null, null);

            string serialized;
            try
            {
                var info = new FileInfo(path);
                if (info.Length is <= 0 or > MaximumPayloadCharacters * 4L)
                    return new(false, "cache_entry_size_invalid", null, null);
                serialized = await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return new(false, "cache_read_failed_" + ex.GetType().Name, null, null);
            }

            AlignmentShadowCacheEnvelope? envelope;
            try
            {
                envelope = JsonSerializer.Deserialize<AlignmentShadowCacheEnvelope>(serialized, JsonOptions);
            }
            catch (JsonException)
            {
                return new(false, "cache_envelope_invalid", null, null);
            }

            if (envelope is null || envelope.SchemaVersion != CurrentSchemaVersion)
                return new(false, "cache_schema_unsupported", null, null);
            if (!IdentityEquals(expectedIdentity, envelope.Identity))
                return new(false, "cache_identity_mismatch", null, null);
            if (envelope.CreatedAtUtc == default || envelope.CreatedAtUtc > DateTimeOffset.UtcNow.AddMinutes(5))
                return new(false, "cache_timestamp_invalid", null, null);
            if (string.IsNullOrEmpty(envelope.PayloadJson) ||
                envelope.PayloadJson.Length > MaximumPayloadCharacters)
                return new(false, "cache_payload_invalid", null, null);

            string canonicalPayload;
            try
            {
                using var payloadDocument = JsonDocument.Parse(envelope.PayloadJson);
                canonicalPayload = payloadDocument.RootElement.GetRawText();
            }
            catch (JsonException)
            {
                return new(false, "cache_payload_json_invalid", null, null);
            }

            var actualPayloadHash = Sha256(Encoding.UTF8.GetBytes(canonicalPayload));
            if (!FixedTimeHexEquals(actualPayloadHash, envelope.PayloadSha256))
                return new(false, "cache_payload_hash_mismatch", null, null);

            var entryHash = Sha256(Encoding.UTF8.GetBytes(serialized));
            return new(true, "cache_hit", canonicalPayload, entryHash);
        }
        finally { _gate.Release(); }
    }

    private string GetEntryPath(AlignmentShadowCacheIdentity identity)
    {
        var keyMaterial = JsonSerializer.Serialize(identity, JsonOptions);
        var key = Sha256(Encoding.UTF8.GetBytes(keyMaterial));
        return Path.Combine(_root, key + ".shadow.json");
    }

    private static void ValidateIdentity(AlignmentShadowCacheIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(identity);
        static bool ValidText(string? value, int max = 512) =>
            !string.IsNullOrWhiteSpace(value) && value.Length <= max;
        if (!ValidText(identity.RecordingId) ||
            !AlignmentEvidenceValidator.IsSha256(identity.AudioSha256) ||
            !AlignmentEvidenceValidator.IsSha256(identity.LyricsSha256) ||
            !ValidText(identity.LanguageTag, 32) ||
            !ValidText(identity.EngineId) ||
            !ValidText(identity.EngineVersion) ||
            !ValidText(identity.ModelId) ||
            !ValidText(identity.ModelRevision) ||
            !ValidText(identity.PipelineSchema, 128) ||
            !AlignmentEvidenceValidator.IsSha256(identity.ConfigurationSha256))
            throw new ArgumentException("Shadow cache identity is incomplete or contains an invalid hash.", nameof(identity));
    }

    private static bool IdentityEquals(AlignmentShadowCacheIdentity expected, AlignmentShadowCacheIdentity? actual) =>
        actual is not null &&
        string.Equals(expected.RecordingId, actual.RecordingId, StringComparison.Ordinal) &&
        FixedTimeHexEquals(expected.AudioSha256, actual.AudioSha256) &&
        FixedTimeHexEquals(expected.LyricsSha256, actual.LyricsSha256) &&
        string.Equals(expected.LanguageTag, actual.LanguageTag, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(expected.EngineId, actual.EngineId, StringComparison.Ordinal) &&
        string.Equals(expected.EngineVersion, actual.EngineVersion, StringComparison.Ordinal) &&
        string.Equals(expected.ModelId, actual.ModelId, StringComparison.Ordinal) &&
        string.Equals(expected.ModelRevision, actual.ModelRevision, StringComparison.Ordinal) &&
        string.Equals(expected.PipelineSchema, actual.PipelineSchema, StringComparison.Ordinal) &&
        FixedTimeHexEquals(expected.ConfigurationSha256, actual.ConfigurationSha256);

    private static string Sha256(byte[] value) =>
        Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();

    private static bool FixedTimeHexEquals(string? left, string? right)
    {
        if (!AlignmentEvidenceValidator.IsSha256(left) || !AlignmentEvidenceValidator.IsSha256(right))
            return false;
        return CryptographicOperations.FixedTimeEquals(
            Convert.FromHexString(left!), Convert.FromHexString(right!));
    }
}
