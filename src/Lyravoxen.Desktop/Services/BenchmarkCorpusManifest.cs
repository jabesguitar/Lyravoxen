using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

public sealed record BenchmarkCorpusRecording(string RecordingId, string RelativeAudioPath, string AudioSha256,
    string LyricsRevision, string ConsentReference, string RightsReference);
public sealed record BenchmarkCorpusManifest(int SchemaVersion, string LanguageTag, string Owner,
    DateTimeOffset CreatedAtUtc, IReadOnlyList<BenchmarkCorpusRecording> Recordings);
public sealed record BenchmarkCorpusValidation(bool IsValid, IReadOnlyList<string> Errors);

/// <summary>Consent- and hash-gated package validation for the three-recording PT-BR benchmark.</summary>
public static class BenchmarkCorpusManifestValidator
{
    private static readonly Regex HashPattern = new("^[a-fA-F0-9]{64}$", RegexOptions.Compiled);
    public static BenchmarkCorpusValidation Validate(BenchmarkCorpusManifest manifest, string corpusRoot)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentException.ThrowIfNullOrWhiteSpace(corpusRoot);
        var errors = new List<string>();
        if (manifest.SchemaVersion != 1) errors.Add("Unsupported corpus schema.");
        if (manifest.LanguageTag != "pt-BR") errors.Add("Corpus language must be pt-BR.");
        if (string.IsNullOrWhiteSpace(manifest.Owner)) errors.Add("Corpus owner is required.");
        if (manifest.CreatedAtUtc == default) errors.Add("Creation time is required.");
        if (manifest.Recordings.Count != 3) errors.Add("Exactly three recordings are required.");
        if (manifest.Recordings.Select(item => item.RecordingId).Distinct(StringComparer.Ordinal).Count() != manifest.Recordings.Count)
            errors.Add("Recording IDs must be unique.");
        var root = Path.GetFullPath(corpusRoot);
        foreach (var item in manifest.Recordings)
        {
            if (string.IsNullOrWhiteSpace(item.RecordingId) || string.IsNullOrWhiteSpace(item.LyricsRevision) ||
                string.IsNullOrWhiteSpace(item.ConsentReference) || string.IsNullOrWhiteSpace(item.RightsReference))
                errors.Add("Recording ID, lyric revision, consent and rights references are mandatory.");
            if (!HashPattern.IsMatch(item.AudioSha256 ?? "")) { errors.Add("Audio SHA-256 is invalid."); continue; }
            if (Path.IsPathRooted(item.RelativeAudioPath)) { errors.Add("Audio path must be relative."); continue; }
            var full = Path.GetFullPath(Path.Combine(root, item.RelativeAudioPath));
            var prefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
            if (!full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) { errors.Add("Audio path escapes corpus root."); continue; }
            var info = new FileInfo(full);
            if (!info.Exists || (info.Attributes & FileAttributes.ReparsePoint) != 0) { errors.Add("Audio file missing or reparse point."); continue; }
            using var stream = File.OpenRead(full);
            var hash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
            if (!string.Equals(hash, item.AudioSha256, StringComparison.OrdinalIgnoreCase))
                errors.Add("Audio hash differs from manifest.");
        }
        return new BenchmarkCorpusValidation(errors.Count == 0, errors);
    }
}
