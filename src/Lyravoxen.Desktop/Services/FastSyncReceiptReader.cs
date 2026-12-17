using System.IO;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

/// <summary>Reads only review candidates bound to a real local recording and exact current cards.
/// No automatic application or promotion; no playback modification.</summary>
internal static class FastSyncReceiptReader
{
    internal sealed record Card(string SectionId, int OccurrenceIndex, int SourceLineIndex, string Text);
    internal sealed record Proposal(int Index, double Start, double End);
    private static string TextHash(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        text.Replace("\r\n", "\n").Replace("\r", "\n").Normalize(NormalizationForm.FormC).Trim()))).ToLowerInvariant();
    private static string Id(Card card) => card.SectionId + "|" +
        card.OccurrenceIndex.ToString(CultureInfo.InvariantCulture) + "|" + card.SourceLineIndex.ToString(CultureInfo.InvariantCulture);

    public static IReadOnlyList<Proposal> Read(string videoId, string localAudioPath, double measuredDuration, IReadOnlyList<Card> cards)
    {
        if (!Path.IsPathFullyQualified(localAudioPath) || !File.Exists(localAudioPath)) return Array.Empty<Proposal>();
        using var audio = new FileStream(localAudioPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (audio.Length <= 0 || audio.Length > 60_000_000) return Array.Empty<Proposal>();
        var hash = Convert.ToHexString(SHA256.HashData(audio)).ToLowerInvariant();
        var local = ReadBound("local-" + hash, hash, measuredDuration, cards);
        return local.Count > 0 ? local : ReadBound(videoId, hash, measuredDuration, cards);
    }

    private static IReadOnlyList<Proposal> ReadBound(string videoId, string hash, double measuredDuration, IReadOnlyList<Card> cards)
    {
        if (!FastSyncCatalogueService.IsKey(videoId) || !double.IsFinite(measuredDuration) || measuredDuration <= 0 || measuredDuration > 330 ||
            cards.Count < 1 || cards.Count > 256 || cards.Select(Id).Distinct(StringComparer.Ordinal).Count() != cards.Count)
            return Array.Empty<Proposal>();
        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Lyravoxen", "FastSync", "ReviewReceipts", videoId);
        if (!Directory.Exists(directory)) return Array.Empty<Proposal>();
        var files = Directory.EnumerateFiles(directory, "*.review.json").Concat(Directory.EnumerateFiles(directory, "*.partial.json")).Select(p => new FileInfo(p))
            .OrderByDescending(f => f.LastWriteTimeUtc).Take(8);
        foreach (var file in files)
        {
            try
            {
                if (file.Length > 2_000_000) continue;
                using var doc = JsonDocument.Parse(File.ReadAllText(file.FullName));
                var e = doc.RootElement;
                var generation = e.GetProperty("generation").GetString() ?? "";
                var partial = file.Name == generation + ".partial.json";
                if (!Regex.IsMatch(generation, "^[0-9a-f]{32}$") || (!partial && file.Name != generation + ".review.json") ||
                    (partial && !FastSyncReviewClient.IsActiveGeneration(videoId, generation)) ||
                    e.GetProperty("schema").GetString() != "fastsync-integrated-v78" ||
                    e.GetProperty("stage").GetString() != (partial ? "audit_progress" : "audit_finished") ||
                    e.GetProperty("bindingVersion").GetInt32() != 1 ||
                    e.GetProperty("targetId").GetString() != videoId || e.GetProperty("targetSha256").GetString() != hash ||
                    e.GetProperty("automaticProjection").ValueKind != JsonValueKind.False ||
                    e.GetProperty("requiresReview").ValueKind != JsonValueKind.True ||
                    e.GetProperty("independentLyrics").ValueKind != JsonValueKind.False ||
                    !Regex.IsMatch(e.GetProperty("referenceAnnotationSha256").GetString() ?? "", "^[0-9a-f]{64}$")) continue;
                var duration = e.GetProperty("targetDuration").GetDouble();
                var referenceDuration = e.GetProperty("referenceDuration").GetDouble();
                if (!double.IsFinite(duration) || Math.Abs(duration - measuredDuration) > .25 ||
                    !double.IsFinite(referenceDuration) || referenceDuration <= 0 || referenceDuration > 330) continue;
                var processed = e.GetProperty("processed").GetInt32();
                if (processed < 1 || processed > cards.Count || (!partial && processed != cards.Count)) continue;
                var rows = e.GetProperty("rows");
                if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() != cards.Count ||
                    e.GetProperty("total").GetInt32() != cards.Count) continue;
                var result = new List<Proposal>(); var index = 0; var end = 0d; var refEnd = 0d; var invalid = false;
                foreach (var row in rows.EnumerateArray())
                {
                    var card = cards[index];
                    var a = row.GetProperty("reference_start").GetDouble(); var b = row.GetProperty("reference_end").GetDouble();
                    if (row.GetProperty("line_id").GetString() != Id(card) || row.GetProperty("text_sha256").GetString() != TextHash(card.Text) ||
                        row.GetProperty("needs_review").ValueKind != JsonValueKind.True ||
                        !double.IsFinite(a) || !double.IsFinite(b) || a < refEnd || b <= a || b > referenceDuration)
                    { invalid = true; break; }
                    refEnd = b;
                    if (row.TryGetProperty("start", out var start))
                    {
                        var u = start.GetDouble(); var v = row.GetProperty("end").GetDouble();
                        if (index >= processed || !double.IsFinite(u) || !double.IsFinite(v) || u < end - .001 || u < 0 || v <= u || v > duration)
                        { invalid = true; break; }
                        result.Add(new Proposal(index, u, v)); end = v;
                    }
                    index++;
                }
                if (invalid || index != cards.Count || result.Count != e.GetProperty("proposed").GetInt32()) continue;
                if (partial && !FastSyncReviewClient.IsActiveGeneration(videoId, generation)) continue;
                return result;
            }
            catch (Exception ex) when (ex is IOException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
            { /* Ignore corrupt or obsolete review receipt; never change the existing timeline. */ }
        }
        return Array.Empty<Proposal>();
    }
}
