using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Lyravoxen.Services;

public sealed record VocalInstrumentalGroundTruthLoadResult(
    bool IsSuccess,
    AuthorizedSingingCorpusEntry? Recording,
    IReadOnlyList<VocalInstrumentalGroundTruthArtifact> Artifacts,
    double VocalDurationSeconds,
    double InstrumentalDurationSeconds,
    IReadOnlyList<string> Errors);

/// <summary>
/// Opt-in loader for adjudicated vocal-to-instrumental annotations.
/// It never promotes playback cues or grants trust to an unsigned producer.
/// </summary>
public static class VocalInstrumentalGroundTruthLoader
{
    public const int MaximumAnnotationBytes = 1_048_576;

    public static VocalInstrumentalGroundTruthLoadResult Load(
        AuthorizedSingingCorpusManifest manifest,
        string corpusRoot,
        string recordingId)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        if (string.IsNullOrWhiteSpace(corpusRoot) || string.IsNullOrWhiteSpace(recordingId))
            return Failure("ground_truth_loader_arguments_invalid");

        var corpusValidation = AuthorizedSingingCorpusManifestValidator.Validate(manifest, corpusRoot);
        if (!corpusValidation.IsValid)
            return new(false, null, Array.Empty<VocalInstrumentalGroundTruthArtifact>(), 0, 0,
                new[] { "ground_truth_corpus_manifest_invalid" }.Concat(corpusValidation.Errors).Distinct().ToArray());

        var matches = manifest.Recordings.Where(item =>
            string.Equals(item.RecordingId, recordingId, StringComparison.Ordinal)).ToArray();
        if (matches.Length != 1)
            return Failure(matches.Length == 0
                ? "ground_truth_recording_not_found"
                : "ground_truth_recording_identity_ambiguous");

        var recording = matches[0];
        try
        {
            var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(corpusRoot));
            var vocalPath = ResolveValidatedPath(root, recording.RelativeVocalAudioPath);
            var instrumentalPath = ResolveValidatedPath(root, recording.RelativeInstrumentalAudioPath);
            var vocalMetadata = WaveAudioMetadataReader.Read(vocalPath);
            var instrumentalMetadata = WaveAudioMetadataReader.Read(instrumentalPath);
            if (!MatchesPhysicalHash(vocalPath, recording.VocalAudioSha256) ||
                !MatchesPhysicalHash(instrumentalPath, recording.InstrumentalAudioSha256))
                return Failure("ground_truth_audio_changed_during_load");

            var artifacts = new List<VocalInstrumentalGroundTruthArtifact>(recording.Annotations.Count);
            foreach (var annotation in recording.Annotations)
            {
                var path = ResolveValidatedPath(root, annotation.RelativePath);
                var bytes = ReadBounded(path, MaximumAnnotationBytes);
                var actualHash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
                if (!string.Equals(actualHash, annotation.Sha256, StringComparison.OrdinalIgnoreCase))
                    return Failure("ground_truth_annotation_hash_mismatch");

                var json = new UTF8Encoding(false, true).GetString(bytes);
                var parsed = VocalInstrumentalGroundTruthContract.Deserialize(json);
                artifacts.Add(new(annotation.RelativePath, actualHash, parsed));
            }

            var validation = VocalInstrumentalGroundTruthContract.Validate(
                recording, artifacts, vocalMetadata.DurationSeconds, instrumentalMetadata.DurationSeconds);
            if (!validation.IsValid)
                return new(false, recording, artifacts, vocalMetadata.DurationSeconds,
                    instrumentalMetadata.DurationSeconds, validation.Errors);

            return new(true, recording, artifacts, vocalMetadata.DurationSeconds,
                instrumentalMetadata.DurationSeconds, Array.Empty<string>());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                                   ArgumentException or NotSupportedException or
                                   InvalidDataException or JsonException or DecoderFallbackException or
                                   CryptographicException or OverflowException)
        {
            return Failure("ground_truth_asset_read_or_parse_failed");
        }
    }

    private static string ResolveValidatedPath(string root, string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath))
            throw new InvalidDataException("Ground-truth asset path is invalid.");
        var segments = relativePath.Replace('\\', '/').Split('/');
        if (segments.Any(segment => string.IsNullOrWhiteSpace(segment) ||
                                    segment is "." or ".." || segment.Contains(':')))
            throw new InvalidDataException("Ground-truth asset path traversal is not allowed.");

        var full = Path.GetFullPath(Path.Combine(new[] { root }.Concat(segments).ToArray()));
        var prefix = root + Path.DirectorySeparatorChar;
        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        if (!full.StartsWith(prefix, comparison))
            throw new InvalidDataException("Ground-truth asset escaped the corpus root.");

        var current = root;
        for (var index = 0; index < segments.Length; index++)
        {
            current = Path.Combine(current, segments[index]);
            var attributes = File.GetAttributes(current);
            if ((attributes & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Ground-truth asset reparse points are not allowed.");
            if (index == segments.Length - 1 ? !File.Exists(current) : !Directory.Exists(current))
                throw new FileNotFoundException("Ground-truth asset is missing.", current);
        }
        return full;
    }

    private static byte[] ReadBounded(string path, int maximumBytes)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            64 * 1024, FileOptions.SequentialScan);
        if (stream.Length <= 0 || stream.Length > maximumBytes)
            throw new InvalidDataException("Ground-truth annotation exceeds its permitted size.");
        var bytes = new byte[checked((int)stream.Length)];
        var offset = 0;
        while (offset < bytes.Length)
        {
            var read = stream.Read(bytes, offset, bytes.Length - offset);
            if (read == 0)
                throw new InvalidDataException("Ground-truth annotation changed while being read.");
            offset += read;
        }
        if (stream.ReadByte() != -1)
            throw new InvalidDataException("Ground-truth annotation grew while being read.");
        return bytes;
    }

    private static bool MatchesPhysicalHash(string path, string expected)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            128 * 1024, FileOptions.SequentialScan);
        var actual = Convert.ToHexString(SHA256.HashData(stream));
        return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
    }

    private static VocalInstrumentalGroundTruthLoadResult Failure(string error) =>
        new(false, null, Array.Empty<VocalInstrumentalGroundTruthArtifact>(), 0, 0, new[] { error });
}
