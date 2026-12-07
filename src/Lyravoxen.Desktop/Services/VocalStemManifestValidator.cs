// AGENTS.md is the repository's source-of-truth protocol.
// D1 contract only: this does not run separation or alter WhisperX.
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Lyravoxen.Services;

public enum VocalStemKind
{
    Vocals,
    Instrumental,
    Drums,
    Bass,
    Other
}

public sealed record AudioStemDescriptor(
    VocalStemKind Kind,
    string RelativePath,
    string Sha256,
    long ByteLength,
    double DurationSeconds,
    int SampleRate,
    int Channels,
    string Encoding);

public sealed record VocalSeparationManifest(
    int SchemaVersion,
    string EngineId,
    string EngineVersion,
    string ModelId,
    string ModelRevision,
    string CodeLicenseSpdx,
    string WeightsLicenseSpdx,
    string ModelSha256,
    string SourceSha256,
    double SourceDurationSeconds,
    int SourceSampleRate,
    int SourceChannels,
    IReadOnlyList<AudioStemDescriptor> Stems);

public sealed record StemValidationIssue(string Code, string Message);

public sealed record StemValidationResult(
    bool IsValid,
    IReadOnlyList<StemValidationIssue> Issues);

/// <summary>
/// Validates metadata/integrity of locally generated stems.
/// It deliberately does not invoke a separator, resample audio, or change source timelines.
/// All weights must have a separately approved license before an engine can be enabled.
/// </summary>
public static class VocalStemManifestValidator
{
    private static readonly HashSet<string> AllowedEncoding =
        new(StringComparer.OrdinalIgnoreCase) { "wav", "flac" };

    public static StemValidationResult Validate(
        VocalSeparationManifest manifest,
        string sourceAudioPath,
        string outputDirectory)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceAudioPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);

        var issues = new List<StemValidationIssue>();
        void Reject(string code, string message) => issues.Add(new(code, message));

        if (manifest.SchemaVersion != 1)
            Reject("schema_version", "Unsupported stem manifest schema.");
        if (string.IsNullOrWhiteSpace(manifest.EngineId) ||
            string.IsNullOrWhiteSpace(manifest.EngineVersion) ||
            string.IsNullOrWhiteSpace(manifest.ModelId) ||
            string.IsNullOrWhiteSpace(manifest.ModelRevision))
            Reject("engine_identity", "Engine and model identity must be pinned.");
        if (string.IsNullOrWhiteSpace(manifest.CodeLicenseSpdx) ||
            string.IsNullOrWhiteSpace(manifest.WeightsLicenseSpdx) ||
            manifest.WeightsLicenseSpdx.Equals("unknown", StringComparison.OrdinalIgnoreCase))
            Reject("license", "Code and weight licenses must be independently verified.");
        if (!IsSha256(manifest.ModelSha256) || !IsSha256(manifest.SourceSha256))
            Reject("source_hash", "Model and source SHA-256 values must be explicit.");
        if (!double.IsFinite(manifest.SourceDurationSeconds) || manifest.SourceDurationSeconds <= 0)
            Reject("source_duration", "Source duration must be positive and finite.");
        if (manifest.SourceSampleRate is < 8000 or > 192000 ||
            manifest.SourceChannels is < 1 or > 8)
            Reject("source_format", "Source sample rate/channels are outside the supported bounds.");
        if (!File.Exists(sourceAudioPath))
            Reject("source_missing", "Original source audio was not found.");

        if (File.Exists(sourceAudioPath) && IsSha256(manifest.SourceSha256))
        {
            using var stream = File.OpenRead(sourceAudioPath);
            var actualHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            if (!actualHash.Equals(manifest.SourceSha256, StringComparison.OrdinalIgnoreCase))
                Reject("source_hash_mismatch", "Source audio SHA-256 differs from the manifest.");
        }

        if (manifest.Stems is null || manifest.Stems.Count == 0)
            Reject("stems_missing", "At least one stem is required.");

        var seenKinds = new HashSet<VocalStemKind>();
        var seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var root = Path.GetFullPath(outputDirectory);
        if (!Directory.Exists(root))
            Reject("output_missing", "Stem output directory was not found.");
        else if (HasReparsePoint(root))
            Reject("output_reparse_point", "Stem output directory cannot be a symlink/junction.");

        foreach (var stem in manifest.Stems ?? Array.Empty<AudioStemDescriptor>())
        {
            if (!seenKinds.Add(stem.Kind))
                Reject("duplicate_stem", $"Duplicate stem kind: {stem.Kind}.");
            if (string.IsNullOrWhiteSpace(stem.RelativePath) || Path.IsPathRooted(stem.RelativePath))
            {
                Reject("stem_path", "Stem paths must be relative.");
                continue;
            }

            var fullPath = Path.GetFullPath(Path.Combine(root, stem.RelativePath));
            var prefix = root.EndsWith(Path.DirectorySeparatorChar)
                ? root : root + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                Reject("path_traversal", "Stem path escapes the output directory.");
                continue;
            }
            if (HasReparsePoint(fullPath))
            {
                Reject("stem_reparse_point", "Stem files cannot be reached through symlinks/junctions.");
                continue;
            }
            if (!seenPaths.Add(fullPath))
                Reject("duplicate_path", "Two stems cannot reference the same output path.");
            if (!File.Exists(fullPath))
            {
                Reject("stem_missing", $"Stem file is missing: {stem.RelativePath}.");
                continue;
            }

            var info = new FileInfo(fullPath);
            if (stem.ByteLength <= 0 || info.Length != stem.ByteLength)
                Reject("byte_length", $"Stem byte length differs: {stem.RelativePath}.");
            if (!IsSha256(stem.Sha256))
                Reject("stem_hash", $"Stem SHA-256 is invalid: {stem.RelativePath}.");
            else
            {
                using var stream = File.OpenRead(fullPath);
                var actualHash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
                if (!actualHash.Equals(stem.Sha256, StringComparison.OrdinalIgnoreCase))
                    Reject("stem_hash_mismatch", $"Stem SHA-256 differs: {stem.RelativePath}.");
            }

            if (!double.IsFinite(stem.DurationSeconds) || stem.DurationSeconds <= 0 ||
                Math.Abs(stem.DurationSeconds - manifest.SourceDurationSeconds) > 0.05)
                Reject("duration_mismatch", $"Stem duration differs from the source by more than 50 ms: {stem.RelativePath}.");
            if (stem.SampleRate != manifest.SourceSampleRate)
                Reject("sample_rate_mismatch", $"Stem sample rate differs from the source: {stem.RelativePath}.");
            if (stem.Channels is < 1 or > 8)
                Reject("channels", $"Stem channel count is invalid: {stem.RelativePath}.");
            if (!AllowedEncoding.Contains(stem.Encoding))
                Reject("encoding", $"Stem encoding is not lossless/allowed: {stem.RelativePath}.");
        }

        return new StemValidationResult(issues.Count == 0, issues);
    }

    private static bool HasReparsePoint(string path)
    {
        try { return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0; }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }
        catch (IOException) { return true; }
        catch (UnauthorizedAccessException) { return true; }
    }

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);
}
