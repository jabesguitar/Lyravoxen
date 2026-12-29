using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

public sealed record BenchmarkCorpusRecording(
    string RecordingId,
    string RelativeAudioPath,
    string AudioSha256,
    string LyricsRevision,
    string ConsentReference,
    string RightsReference,
    string RelativeLyricsPath = "",
    string LyricsSha256 = "");
public sealed record BenchmarkCorpusManifest(int SchemaVersion, string LanguageTag, string Owner,
    DateTimeOffset CreatedAtUtc, IReadOnlyList<BenchmarkCorpusRecording> Recordings);
public sealed record BenchmarkCorpusValidation(bool IsValid, IReadOnlyList<string> Errors);

/// <summary>Consent-, identity-, lyrics- and path-safe validation for the three-recording PT-BR benchmark.</summary>
public static class BenchmarkCorpusManifestValidator
{
    private static readonly Regex HashPattern = new("^[a-fA-F0-9]{64}$", RegexOptions.Compiled);

    public static BenchmarkCorpusValidation Validate(BenchmarkCorpusManifest manifest, string corpusRoot)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentException.ThrowIfNullOrWhiteSpace(corpusRoot);

        var errors = new List<string>();
        if (manifest.SchemaVersion != 2) errors.Add("Unsupported corpus schema; schema 2 requires audio and lyric hashes.");
        if (!string.Equals(manifest.LanguageTag, "pt-BR", StringComparison.Ordinal))
            errors.Add("Corpus language must be pt-BR.");
        if (string.IsNullOrWhiteSpace(manifest.Owner)) errors.Add("Corpus owner is required.");
        if (manifest.CreatedAtUtc == default) errors.Add("Creation time is required.");
        if (manifest.Recordings is null)
        {
            errors.Add("Recording list is required.");
            return new BenchmarkCorpusValidation(false, errors);
        }
        if (manifest.Recordings.Count != 3) errors.Add("Exactly three recordings are required.");
        if (manifest.Recordings.Any(item => item is null))
        {
            errors.Add("Recording entries cannot be null.");
            return new BenchmarkCorpusValidation(false, errors);
        }
        if (manifest.Recordings.Select(item => item.RecordingId).Distinct(StringComparer.Ordinal).Count() != manifest.Recordings.Count)
            errors.Add("Recording IDs must be unique.");

        string root;
        try
        {
            root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(corpusRoot));
            if (!Directory.Exists(root))
            {
                errors.Add("Corpus root directory does not exist.");
                return new BenchmarkCorpusValidation(false, errors);
            }
            if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
            {
                errors.Add("Corpus root cannot be a symlink/reparse point.");
                return new BenchmarkCorpusValidation(false, errors);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            errors.Add("Corpus root is invalid or inaccessible: " + ex.Message);
            return new BenchmarkCorpusValidation(false, errors);
        }

        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var pathPrefix = Path.EndsInDirectorySeparator(root) ? root : root + Path.DirectorySeparatorChar;
        var seenPaths = new HashSet<string>(OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        var seenAudioHashes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in manifest.Recordings)
        {
            if (string.IsNullOrWhiteSpace(item.RecordingId) || string.IsNullOrWhiteSpace(item.LyricsRevision) ||
                string.IsNullOrWhiteSpace(item.ConsentReference) || string.IsNullOrWhiteSpace(item.RightsReference))
                errors.Add("Recording ID, lyric revision, consent and rights references are mandatory.");

            if (!HashPattern.IsMatch(item.AudioSha256 ?? ""))
            {
                errors.Add("Audio SHA-256 is invalid.");
                continue;
            }
            if (!HashPattern.IsMatch(item.LyricsSha256 ?? ""))
            {
                errors.Add("Lyrics SHA-256 is invalid.");
                continue;
            }

            if (!TryResolveContainedFile(root, pathPrefix, comparison, item.RelativeAudioPath,
                    "Audio", out var audioPath, out var audioPathError))
            {
                errors.Add(audioPathError);
                continue;
            }
            if (!TryResolveContainedFile(root, pathPrefix, comparison, item.RelativeLyricsPath,
                    "Lyrics", out var lyricsPath, out var lyricsPathError))
            {
                errors.Add(lyricsPathError);
                continue;
            }

            if (!seenPaths.Add(audioPath))
                errors.Add("Each recording must use a distinct audio/lyrics file path.");
            if (!seenPaths.Add(lyricsPath))
                errors.Add("Each recording must use a distinct audio/lyrics file path.");

            try
            {
                using var audioStream = new FileStream(audioPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                var audioHash = Convert.ToHexString(SHA256.HashData(audioStream)).ToLowerInvariant();
                if (!string.Equals(audioHash, item.AudioSha256, StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add("Audio hash differs from manifest.");
                    continue;
                }
                if (!seenAudioHashes.Add(audioHash))
                    errors.Add("Each recording must have a distinct audio SHA-256.");

                var lyricsBytes = File.ReadAllBytes(lyricsPath);
                var lyricsText = new UTF8Encoding(false, true).GetString(lyricsBytes);
                if (string.IsNullOrWhiteSpace(lyricsText))
                {
                    errors.Add("Lyrics file must contain non-empty UTF-8 text.");
                    continue;
                }
                var lyricsHash = Convert.ToHexString(SHA256.HashData(lyricsBytes)).ToLowerInvariant();
                if (!string.Equals(lyricsHash, item.LyricsSha256, StringComparison.OrdinalIgnoreCase))
                    errors.Add("Lyrics hash differs from manifest.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or DecoderFallbackException)
            {
                errors.Add("Audio or lyrics file could not be read safely: " + ex.Message);
            }
        }

        return new BenchmarkCorpusValidation(errors.Count == 0, errors);
    }

    private static bool TryResolveContainedFile(
        string root,
        string pathPrefix,
        StringComparison comparison,
        string relativePath,
        string label,
        out string fullPath,
        out string error)
    {
        fullPath = "";
        error = "";
        if (string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath))
        {
            error = label + " path must be a non-empty relative path.";
            return false;
        }

        var segments = relativePath.Replace('\\', '/').Split('/');
        if (segments.Length == 0 || segments.Any(segment =>
            string.IsNullOrWhiteSpace(segment) || segment == "." || segment == ".." ||
            segment.Contains(':') || segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
        {
            error = label + " path contains an invalid segment or traversal.";
            return false;
        }

        try
        {
            fullPath = Path.GetFullPath(Path.Combine(new[] { root }.Concat(segments).ToArray()));
            if (!fullPath.StartsWith(pathPrefix, comparison))
            {
                error = label + " path escapes corpus root.";
                return false;
            }

            var current = root;
            for (var index = 0; index < segments.Length; index++)
            {
                current = Path.Combine(current, segments[index]);
                var attributes = File.GetAttributes(current);
                if ((attributes & FileAttributes.ReparsePoint) != 0)
                {
                    error = label + " path cannot traverse symlinks/reparse points.";
                    return false;
                }

                var isFile = index == segments.Length - 1;
                if (isFile ? !File.Exists(current) : !Directory.Exists(current))
                {
                    error = isFile ? label + " file does not exist." : label + " path directory does not exist.";
                    return false;
                }
            }
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            error = label + " path is invalid or inaccessible: " + ex.Message;
            return false;
        }
    }
}
