using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Lyravoxen;

// V438-P4 shadow-only, read-only bridge from PreparationCache to the visual diagnosis.
// Used only for logging when the canonical text is empty. It never writes files, never
// changes drafts, cues, vocal status or projection authority, and never picks a cache
// entry whose VideoId differs from the exact recording being diagnosed.
internal static class Field438PreparationCacheShadow
{
    internal const double MinimumConfidence = 0.85;
    private const long MaxFileBytes = 4 * 1024 * 1024;

    internal sealed record CacheShadowResult(bool Found, string? VideoId, int LineCount, int DistinctLines,
        int FilesScanned, int ExactVideoIdEntries, int MalformedIgnored, int Covered,
        Field438.CardDiagnosisSummary? Diagnosis, Field438.CardDiagnosis[] MatchedRows,
        // V438-P28: "preparation_cache" or "letras_permanentes_somente_leitura" when the lyric came
        // from the permanent lyrics archive (read-only, exact case-sensitive VideoId).
        string LyricSource = "preparation_cache")
    {
        internal string Format()
        {
            if (!Found || Diagnosis == null) return "sombra_cache=ausente";
            var inv = CultureInfo.InvariantCulture;
            var fromPermanent = string.Equals(LyricSource, Lyravoxen.Services.PermanentLyricsShadowReader.SourcePermanentReadOnly, StringComparison.Ordinal);
            var head = fromPermanent
                ? $"sombra_cache=ausente sombra_letra_permanente=somente_leitura linhas_permanentes={LineCount} "
                : $"sombra_cache=ok linhas_cache={LineCount} ";
            if (Diagnosis.InputRejected) return head + "diag=entrada_rejeitada covered=0";
            return head +
                $"matched={Diagnosis.Matched} covered={Covered} below_conf={Diagnosis.BelowConfidence} " +
                $"ambiguous={Diagnosis.AmbiguousRepeat} short={Diagnosis.ShortCard} meta={Diagnosis.Metadata} " +
                $"repeat_obs={Diagnosis.RepeatObservation} empty={Diagnosis.EmptyText} " +
                $"max_score={Diagnosis.MaxScore.ToString("0.000", inv)}";
        }
    }

    private sealed record Candidate(string VideoId, string PlainText, DateTime CreatedAtUtc, string File);

    internal static string Summarize(string? cacheDir, string? expectedVideoId, string[] cards,
        string? title, string? artist) =>
        Diagnose(cacheDir, expectedVideoId, cards, title, artist).Format();

    // V438-P12 shadow only: same read-only summary, with visible-card start times so the
    // conservative temporal pass 2B can run. Null times keep the P4/P5 result exactly.
    internal static string Summarize(string? cacheDir, string? expectedVideoId, string[] cards,
        string? title, string? artist, double[]? cardTimes) =>
        Diagnose(cacheDir, expectedVideoId, cards, title, artist, MinimumConfidence, cardTimes).Format();

    internal static CacheShadowResult Diagnose(string? cacheDir, string? expectedVideoId, string[] cards,
        string? title, string? artist, double minimumConfidence = MinimumConfidence, double[]? cardTimes = null,
        string? permanentLyricsPath = null)
    {
        cards ??= Array.Empty<string>();
        var scanned = 0; var exact = 0; var malformed = 0;
        var absent = new CacheShadowResult(false, null, 0, 0, 0, 0, 0, 0, null, Array.Empty<Field438.CardDiagnosis>());
        if (string.IsNullOrEmpty(expectedVideoId)) return absent;
        if (string.IsNullOrWhiteSpace(cacheDir))
            return WithPermanentFallback(absent, expectedVideoId, cards, title, artist, minimumConfidence, cardTimes, permanentLyricsPath);
        string[] files;
        try
        {
            if (!Directory.Exists(cacheDir))
                return WithPermanentFallback(absent, expectedVideoId, cards, title, artist, minimumConfidence, cardTimes, permanentLyricsPath);
            files = Directory.GetFiles(cacheDir, "*.prep.json", SearchOption.TopDirectoryOnly);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return absent;
        }
        Array.Sort(files, StringComparer.Ordinal);
        var candidates = new List<Candidate>();
        foreach (var file in files)
        {
            scanned++;
            try
            {
                var info = new FileInfo(file);
                if (info.Length <= 0 || info.Length > MaxFileBytes) { malformed++; continue; }
                using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var doc = JsonDocument.Parse(stream);
                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object) { malformed++; continue; }
                if (!root.TryGetProperty("VideoId", out var vidEl) || vidEl.ValueKind != JsonValueKind.String) { malformed++; continue; }
                var vid = vidEl.GetString();
                // Exact, case-sensitive VideoId. Another recording's cache never supplies text.
                if (!string.Equals(vid, expectedVideoId, StringComparison.Ordinal)) continue;
                exact++;
                if (!root.TryGetProperty("PlainText", out var textEl) || textEl.ValueKind != JsonValueKind.String) continue;
                var text = textEl.GetString() ?? "";
                if (string.IsNullOrWhiteSpace(text) || text.Length > 80000) continue;
                var lines = SplitLines(text);
                if (lines.Distinct(StringComparer.Ordinal).Count() < 2) continue;
                var created = DateTime.MinValue;
                if (root.TryGetProperty("CreatedAtUtc", out var createdEl) && createdEl.ValueKind == JsonValueKind.String &&
                    DateTime.TryParse(createdEl.GetString(), CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed))
                    created = parsed;
                else
                    created = info.LastWriteTimeUtc;
                candidates.Add(new Candidate(vid!, text, created, file));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException)
            {
                malformed++;
            }
        }
        if (candidates.Count == 0)
            return WithPermanentFallback(
                absent with { FilesScanned = scanned, ExactVideoIdEntries = exact, MalformedIgnored = malformed },
                expectedVideoId, cards, title, artist, minimumConfidence, cardTimes, permanentLyricsPath);
        var chosen = candidates
            .OrderByDescending(c => c.CreatedAtUtc)
            .ThenByDescending(c => c.File, StringComparer.Ordinal)
            .First();
        var chosenLines = SplitLines(chosen.PlainText);
        var times = cardTimes != null && cardTimes.Length == cards.Length ? cardTimes : null;
        var diag = Field438.DiagnoseCards(chosenLines, cards, title, artist, minimumConfidence, times);
        var covered = 0;
        if (!diag.InputRejected)
            Field438.MatchCards(chosenLines, cards, title, artist, minimumConfidence, times, out covered);
        var matchedRows = diag.Cards.Where(r => r.Outcome == "matched").ToArray();
        return new CacheShadowResult(true, chosen.VideoId, chosenLines.Length,
            chosenLines.Distinct(StringComparer.Ordinal).Count(), scanned, exact, malformed, covered, diag, matchedRows);
    }

    // V438-P28 shadow only: the PreparationCache had no usable lyric for this exact VideoId.
    // Consult the permanent lyrics archive read-only, only for a record whose VideoId equals the
    // expected one with ordinal, case-sensitive comparison. Never writes; never throws.
    private static CacheShadowResult WithPermanentFallback(CacheShadowResult absent, string expectedVideoId, string[] cards,
        string? title, string? artist, double minimumConfidence, double[]? cardTimes, string? permanentLyricsPath)
    {
        try
        {
            var permanent = Lyravoxen.Services.PermanentLyricsShadowReader.TryReadExact(permanentLyricsPath, expectedVideoId);
            if (permanent == null || !string.Equals(permanent.VideoId, expectedVideoId, StringComparison.Ordinal)) return absent;
            var lines = SplitLines(permanent.PlainText);
            if (lines.Distinct(StringComparer.Ordinal).Count() < 2) return absent;
            var times = cardTimes != null && cardTimes.Length == cards.Length ? cardTimes : null;
            var diag = Field438.DiagnoseCards(lines, cards, title, artist, minimumConfidence, times);
            var covered = 0;
            if (!diag.InputRejected)
                Field438.MatchCards(lines, cards, title, artist, minimumConfidence, times, out covered);
            var matchedRows = diag.Cards.Where(r => r.Outcome == "matched").ToArray();
            return absent with
            {
                Found = true, VideoId = permanent.VideoId, LineCount = lines.Length,
                DistinctLines = lines.Distinct(StringComparer.Ordinal).Count(), Covered = covered,
                Diagnosis = diag, MatchedRows = matchedRows,
                LyricSource = Lyravoxen.Services.PermanentLyricsShadowReader.SourcePermanentReadOnly
            };
        }
        catch
        {
            return absent;
        }
    }

    internal static string[] SplitLines(string? text) =>
        (text ?? "").Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
