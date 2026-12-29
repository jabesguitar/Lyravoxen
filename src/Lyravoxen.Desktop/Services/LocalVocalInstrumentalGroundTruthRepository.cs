using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record LocalVocalInstrumentalGroundTruthMatchResult(
    bool IsLoaded,
    string ReasonCode,
    string CorpusRoot,
    string ManifestSha256,
    string RecordingId,
    int ManifestSchemaVersion,
    bool RightsEvidenceComplete,
    bool TrustEstablished,
    VocalInstrumentalGroundTruthLoadResult? GroundTruth,
    IReadOnlyList<string> Errors)
{
    public bool DiagnosticOnly => true;
    public bool CanSatisfyAcceptanceGate => false;
}

/// <summary>
/// Loads an authorized PT-BR corpus from local application data and selects the exact
/// vocal/instrumental pair by SHA-256. No network, Dropbox, signature fabrication or
/// automatic cue promotion. Host signing trust is intentionally reported as unestablished.
/// </summary>
public static class LocalVocalInstrumentalGroundTruthRepository
{
    public const string ManifestFileName = "authorized-corpus-manifest.json";
    public const int MaximumManifestBytes = 4 * 1024 * 1024;

    public static string DefaultCorpusRoot => Path.Combine(
        Lyravoxen.AppDataPath.LocalApplicationData,
        "Lyravoxen", "ResearchData", "PTBR");

    public static LocalVocalInstrumentalGroundTruthMatchResult LoadMatchingFromDefaultDirectory(
        string vocalAudioSha256, string instrumentalAudioSha256) =>
        LoadMatchingFromDirectory(DefaultCorpusRoot, vocalAudioSha256, instrumentalAudioSha256);

    public static LocalVocalInstrumentalGroundTruthMatchResult LoadMatchingFromDirectory(
        string corpusRoot, string vocalAudioSha256, string instrumentalAudioSha256)
    {
        if (!IsSha256(vocalAudioSha256) || !IsSha256(instrumentalAudioSha256))
            return Blocked("ground_truth_audio_hash_invalid", corpusRoot);
        try
        {
            var root = Path.GetFullPath(corpusRoot);
            if (!Directory.Exists(root))
                return Blocked("ground_truth_corpus_root_not_found", root);
            var manifestPath = Path.Combine(root, ManifestFileName);
            if (!File.Exists(manifestPath))
                return Blocked("ground_truth_manifest_not_found", root);
            if ((File.GetAttributes(manifestPath) & FileAttributes.ReparsePoint) != 0)
                return Blocked("ground_truth_manifest_symlink_rejected", root);
            var info = new FileInfo(manifestPath);
            if (info.Length <= 0 || info.Length > MaximumManifestBytes)
                return Blocked("ground_truth_manifest_size_invalid", root);
            var bytes = File.ReadAllBytes(manifestPath);
            if (bytes.Length > MaximumManifestBytes)
                return Blocked("ground_truth_manifest_size_invalid", root);
            var manifestHash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            var json = new UTF8Encoding(false, true).GetString(bytes);
            var manifest = AuthorizedSingingCorpusManifestJson.Deserialize(json);
            return LoadMatching(manifest, root, vocalAudioSha256, instrumentalAudioSha256, manifestHash);
        }
        catch (JsonException)
        {
            return Blocked("ground_truth_manifest_json_invalid", corpusRoot);
        }
        catch (DecoderFallbackException)
        {
            return Blocked("ground_truth_manifest_encoding_invalid", corpusRoot);
        }
        catch (UnauthorizedAccessException)
        {
            return Blocked("ground_truth_manifest_access_denied", corpusRoot);
        }
        catch (IOException)
        {
            return Blocked("ground_truth_manifest_io_error", corpusRoot);
        }
        catch (ArgumentException)
        {
            return Blocked("ground_truth_corpus_root_invalid", corpusRoot);
        }
    }

    public static LocalVocalInstrumentalGroundTruthMatchResult LoadMatching(
        AuthorizedSingingCorpusManifest manifest,
        string corpusRoot,
        string vocalAudioSha256,
        string instrumentalAudioSha256,
        string? manifestSha256 = null)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        if (!IsSha256(vocalAudioSha256) || !IsSha256(instrumentalAudioSha256))
            return Blocked("ground_truth_audio_hash_invalid", corpusRoot);

        AuthorizedSingingCorpusValidation validation;
        try
        {
            validation = AuthorizedSingingCorpusManifestValidator.Validate(manifest, corpusRoot);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return Blocked("ground_truth_manifest_validation_exception", corpusRoot,
                new[] { exception.GetType().Name });
        }
        if (!validation.IsValid)
            return Blocked("ground_truth_manifest_validation_failed", corpusRoot, validation.Errors);

        var matches = manifest.Recordings.Where(item =>
            string.Equals(item.VocalAudioSha256, vocalAudioSha256, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(item.InstrumentalAudioSha256, instrumentalAudioSha256, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        if (matches.Length == 0)
            return Blocked("ground_truth_audio_pair_not_found", corpusRoot);
        if (matches.Length != 1)
            return Blocked("ground_truth_audio_pair_ambiguous", corpusRoot);

        var recording = matches[0];
        VocalInstrumentalGroundTruthLoadResult loaded;
        try
        {
            loaded = VocalInstrumentalGroundTruthLoader.Load(manifest, corpusRoot, recording.RecordingId);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or JsonException)
        {
            return Blocked("ground_truth_loader_exception", corpusRoot,
                new[] { exception.GetType().Name });
        }
        if (!loaded.IsSuccess)
            return new LocalVocalInstrumentalGroundTruthMatchResult(
                false, "ground_truth_loader_not_successful", corpusRoot,
                manifestSha256 ?? ComputeManifestSha256(manifest), recording.RecordingId,
                manifest.SchemaVersion, manifest.SchemaVersion >= 2, false, loaded, loaded.Errors);

        return new LocalVocalInstrumentalGroundTruthMatchResult(
            true, "ground_truth_loaded_diagnostic_only_host_trust_anchor_not_provisioned",
            corpusRoot, manifestSha256 ?? ComputeManifestSha256(manifest), recording.RecordingId,
            manifest.SchemaVersion, manifest.SchemaVersion >= 2, false, loaded, Array.Empty<string>());
    }

    private static string ComputeManifestSha256(AuthorizedSingingCorpusManifest manifest)
    {
        var bytes = Encoding.UTF8.GetBytes(AuthorizedSingingCorpusManifestJson.Serialize(manifest));
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }

    private static LocalVocalInstrumentalGroundTruthMatchResult Blocked(
        string reason, string? corpusRoot = null, IReadOnlyList<string>? errors = null) =>
        new(false, reason, corpusRoot ?? "", "", "", 0, false, false, null, errors ?? new[] { reason });

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);
}
