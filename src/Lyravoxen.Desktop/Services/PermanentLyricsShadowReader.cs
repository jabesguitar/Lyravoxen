using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Lyravoxen.Services;

// V438-P28: read-only shadow fallback to the permanent lyrics archive (Letras/letras-permanentes.json)
// when the PreparationCache has no usable lyric for the exact recording being diagnosed.
// Opens the archive with shared read access only, never writes, never creates folders, never reads
// or rewrites the .bak, never matches by title/artist/URL, and accepts only a record whose VideoId
// equals the requested VideoId with ordinal, case-sensitive comparison. Shadow only: nothing here
// grants projection or voice authority. No song, artist or VideoId is special-cased.
internal static class PermanentLyricsShadowReader
{
    internal const string SourcePermanentReadOnly = "letras_permanentes_somente_leitura";
    internal const string SourcePreparationCache = "preparation_cache";
    private const long MaxFileBytes = 16 * 1024 * 1024;

    internal sealed record PermanentLyric(string VideoId, string PlainText, IReadOnlyList<SyncCascadeCue> Cues, int LineCount);

    // Same location the app uses: offline-storage.json rootFolder (read-only), otherwise the default
    // Biblioteca Offline folder under the local app data. Never creates anything.
    internal static string? ResolveArchivePathReadOnly()
    {
        try
        {
            var local = Lyravoxen.AppDataPath.LocalApplicationData;
            var root = Path.Combine(local, "Lyravoxen", "Biblioteca Offline");
            var settings = Path.Combine(local, "Lyravoxen", "offline-storage.json");
            try
            {
                if (File.Exists(settings))
                {
                    using var stream = new FileStream(settings, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    using var doc = JsonDocument.Parse(stream);
                    if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                        doc.RootElement.TryGetProperty("rootFolder", out var rf) && rf.ValueKind == JsonValueKind.String &&
                        !string.IsNullOrWhiteSpace(rf.GetString()))
                        root = Path.GetFullPath(rf.GetString()!);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException)
            {
                // Keep the default folder; the app itself falls back the same way.
            }
            return Path.Combine(root, "Letras", "letras-permanentes.json");
        }
        catch
        {
            return null;
        }
    }

    // Returns the permanent lyric of exactly this VideoId, or null. Never throws.
    // archivePath null means the app's configured archive.
    internal static PermanentLyric? TryReadExact(string? archivePath, string? requestedVideoId)
    {
        try
        {
            if (string.IsNullOrEmpty(requestedVideoId)) return null;
            var path = archivePath ?? ResolveArchivePathReadOnly();
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
            var info = new FileInfo(path);
            if (info.Length <= 0 || info.Length > MaxFileBytes) return null;
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var doc = JsonDocument.Parse(stream);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return null;
            JsonElement? found = null;
            foreach (var pair in doc.RootElement.EnumerateObject())
            {
                if (pair.Value.ValueKind != JsonValueKind.Object) continue;
                if (!pair.Value.TryGetProperty("VideoId", out var vidEl) || vidEl.ValueKind != JsonValueKind.String) continue;
                // Exact, case-sensitive VideoId of the record itself. The dictionary key is not trusted.
                if (!string.Equals(vidEl.GetString(), requestedVideoId, StringComparison.Ordinal)) continue;
                if (found is not null) return null; // ambiguous duplicate identity: refuse
                found = pair.Value;
            }
            if (found is null) return null;
            var record = found.Value;
            var full = record.TryGetProperty("FullLyrics", out var fl) && fl.ValueKind == JsonValueKind.String ? fl.GetString() ?? "" : "";
            var cues = new List<SyncCascadeCue>();
            var cueTexts = new List<string>();
            if (record.TryGetProperty("Cues", out var cueArr) && cueArr.ValueKind == JsonValueKind.Array)
                foreach (var cue in cueArr.EnumerateArray())
                {
                    if (cue.ValueKind != JsonValueKind.Object) continue;
                    double? seconds = null;
                    if (cue.TryGetProperty("Seconds", out var s) && s.ValueKind == JsonValueKind.Number && s.TryGetDouble(out var sv)) seconds = sv;
                    var needsReview = cue.TryGetProperty("NeedsReview", out var nr) && nr.ValueKind == JsonValueKind.True;
                    cues.Add(new SyncCascadeCue(seconds, needsReview));
                    if (cue.TryGetProperty("Text", out var tx) && tx.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(tx.GetString()))
                        cueTexts.Add(tx.GetString()!.Trim());
                }
            var text = !string.IsNullOrWhiteSpace(full) ? full : string.Join("\n", cueTexts);
            if (string.IsNullOrWhiteSpace(text) || text.Length > 80000) return null;
            var lines = SplitLines(text);
            if (lines.Length == 0) return null;
            return new PermanentLyric(requestedVideoId, text, cues, lines.Length);
        }
        catch
        {
            return null;
        }
    }

    internal static string[] SplitLines(string? text) =>
        (text ?? "").Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
