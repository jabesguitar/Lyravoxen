using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Threading;
using System.Threading.Tasks;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record CleanedSearchSpec(
    string PrimaryTrack,
    string PrimaryArtist,
    bool UploaderLooksLikePlaybackChannel,
    IReadOnlyList<(string Track, string Artist)> LrcLibQueries,
    IReadOnlyList<string> VocalReferenceQueries,
    string NormalizedReferenceText);

public sealed record LrcLibScoredCandidate(
    string TrackName,
    string ArtistName,
    double DurationSeconds,
    string PlainLyrics,
    IReadOnlyList<LyricCue> TimedCues,
    double Score,
    string QueryUsed);

public sealed record QuickVideoMetadata(
    string VideoId,
    string Title,
    string Uploader,
    double DurationSeconds,
    string Description);

public sealed record FastLookaheadResult(
    bool Succeeded,
    string VideoId,
    string Method,
    string CleanedTrack,
    string CleanedArtist,
    string FullLyrics,
    IReadOnlyList<LyricCue> Cues,
    double DurationSeconds,
    double ElapsedSeconds,
    string Detail);

public static class FastLookaheadSyncService
{
    private static readonly HttpClient Http = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromSeconds(14) };
        c.DefaultRequestHeaders.UserAgent.ParseAdd("Lyravoxen/438-FastLookahead");
        return c;
    }

    private static readonly Regex ParenNoise = new(
        @"[(\[\{][^)\]\}]*(?:play\s*back|karaok[eê]|legendad[oa]|com\s+letra|c/\s*letra|sem\s+voz|instrumental|backing|tom\s+abaixo|tom\s+acima|tons\s+abaixo|tons\s+acima|meio\s+tom|[+-]\s*\d+\s*tom|oficial|official|clipe|v[ií]deo|lyric|lyrics|hd|4k|ao\s+vivo|live|ac[uú]stico|cover|vers[aã]o|original|gospel|louvor|adora[cç][aã]o|em\s+[a-g][#b]?m?)[^)\]\}]*[)\]\}]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex StandaloneNoise = new(
        @"\b(?:play\s*backs?|karaok[eê]s?|legendad[oa]s?|com\s+letra|c/\s*letra|sem\s+voz|instrumenta(?:l|is)|backing\s+track|meio\s+tom\s+(?:abaixo|acima)|[+-]?\s*\d+\s*(?:tom|tons)\s+(?:abaixo|acima)|tom\s+(?:abaixo|acima|original|masculino|feminino)|v[ií]deo\s+oficial|clipe\s+oficial|lyric\s+v[ií]deo|[aá]udio\s+oficial|oficial|official|hd|4k|full\s+hd|ao\s+vivo|ac[uú]stico|voz\s+e\s+viol[aã]o|playback\s+com\s+letra|playback\s+legendado|vers[aã]o\s+reduzid[ao]|reduzid[ao]|m[uú]sica\s+gospel\s+infantil|gospel\s+infantil)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex PlaybackChannelTokens = new(
        @"\b(?:play\s*backs?|karaok[eê]s?|legendad[oa]s?|canal|channel|studio|est[uú]dio|louvor(?:es)?|gospel|backing|instrumenta(?:l|is)|cifras?|letras?|records|produ[cç][oõ]es|adora[cç][aã]o|minist[eé]rio\s+de\s+louvor|music\s+play|tv)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex TitleSeparator = new(
        @"\s*(?:\||//|—|–|\s-\s|:\s)\s*",
        RegexOptions.CultureInvariant);

    private static readonly Regex LrcLineRegex = new(
        @"\[(\d{1,2}):(\d{2})(?:[.:](\d{1,3}))?\]",
        RegexOptions.CultureInvariant);

    private static readonly Regex DescriptionArtistRegex = new(
        @"(?im)^\s*(?:cantor(?:a)?|int[eé]rprete|artista|voz\s+original|original\s+de)\s*[:\-–]\s*([^\r\n]{2,60})",
        RegexOptions.CultureInvariant);

    private static readonly HashSet<string> StopWords = new(StringComparer.Ordinal)
    {
        "DE","DA","DO","DAS","DOS","E","EM","NO","NA","NOS","NAS","O","A","OS","AS",
        "COM","SEM","POR","PARA","PRA","QUE","UM","UMA","AO","AOS","THE","OF","AND","IN","TO"
    };

    public static bool IsEligibleForBackgroundRequestPreparation(DateTime? receivedAt, DateTime today) =>
        !RequestCardFreshness.Classify(receivedAt, today).IsExpired;

    private static readonly HashSet<string> InstrumentOrArrangementWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "violino", "violin", "piano", "sax", "saxofone", "saxophone", "violao", "guitarra", "guitar",
        "flauta", "flute", "teclado", "keyboard", "harpa", "harp", "orquestra", "orchestra",
        "instrumental", "playback", "karaoke", "acustico", "acoustic", "solo", "fundo", "musical",
        "melodia", "melody", "arranjo", "versao", "version", "cover", "musica", "hino", "louvor",
        "adoracao", "oracao", "relaxante", "calmo", "suave", "de", "com", "em", "no", "na", "ao", "e"
    };

    public static bool IsInstrumentOrArrangementLabel(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        var norm = NormalizeForOverlap(text);
        var tokens = norm.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0 || tokens.Length > 5) return false;
        bool hasInstrumentCore = false;
        foreach (var tok in tokens)
        {
            if (!InstrumentOrArrangementWords.Contains(tok)) return false;
            if (tok is "violino" or "violin" or "piano" or "sax" or "saxofone" or "saxophone" or "violao"
                or "guitarra" or "guitar" or "flauta" or "flute" or "teclado" or "keyboard" or "harpa"
                or "harp" or "orquestra" or "orchestra" or "instrumental" or "playback" or "karaoke"
                or "acustico" or "acoustic" or "solo" or "melodia" or "melody")
                hasInstrumentCore = true;
        }
        return hasInstrumentCore;
    }

    public static CleanedSearchSpec CleanTrackAndArtistForSearch(
        string? rawTitle,
        string? rawArtist,
        string? description = null)
    {
        string cleanTitle = StripPlaybackNoise(rawTitle ?? "");
        string rawArtistNoTopic = Regex.Replace(rawArtist ?? "", @"\s*-\s*Topic\s*$", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant).Trim();
        string cleanArtist = StripPlaybackNoise(rawArtistNoTopic);
        bool uploaderLooksLikeChannel = LooksLikePlaybackChannel(rawArtist ?? "");

        string descArtist = "";
        if (!string.IsNullOrWhiteSpace(description))
        {
            var m = DescriptionArtistRegex.Match(description);
            if (m.Success)
                descArtist = StripPlaybackNoise(m.Groups[1].Value);
        }

        var parts = TitleSeparator.Split(cleanTitle)
            .Select(p => CollapseSpaces(p.Trim(' ', '-', '–', '—', '|', ':', '/', '•', '·')))
            .Where(p => p.Length >= 2)
            .ToList();

        string primaryTrack = cleanTitle;
        string primaryArtist = uploaderLooksLikeChannel ? "" : cleanArtist;

        var queries = new List<(string Track, string Artist)>();
        var seenQ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void AddQuery(string t, string a)
        {
            t = CollapseSpaces(t);
            a = CollapseSpaces(a);
            if (t.Length < 2) return;
            var key = t + "||" + a;
            if (seenQ.Add(key)) queries.Add((t, a));
        }

        if (parts.Count < 2 && IsInstrumentOrArrangementLabel(cleanTitle) &&
            !string.IsNullOrWhiteSpace(cleanArtist) && !IsInstrumentOrArrangementLabel(cleanArtist))
        {
            cleanTitle = cleanArtist;
            cleanArtist = "";
            primaryTrack = cleanTitle;
            primaryArtist = descArtist;
            AddQuery(cleanTitle, "");
            AddQuery(cleanTitle, "Harpa Cristã");
        }

        if (parts.Count >= 2)
        {
            var p0 = parts[0];
            var p1 = parts[1];
            bool p0IsInstrument = IsInstrumentOrArrangementLabel(p0);
            bool p1IsInstrument = IsInstrumentOrArrangementLabel(p1);

            if (p0IsInstrument && !p1IsInstrument)
            {
                primaryTrack = p1;
                primaryArtist = !string.IsNullOrWhiteSpace(descArtist)
                    ? descArtist
                    : (!uploaderLooksLikeChannel && !string.IsNullOrWhiteSpace(cleanArtist) && !IsInstrumentOrArrangementLabel(cleanArtist)
                        ? cleanArtist : "");
                if (!string.IsNullOrWhiteSpace(primaryArtist))
                    AddQuery(p1, primaryArtist);
                AddQuery(p1, "");
                AddQuery(p1, "Harpa Cristã");
                AddQuery(p1, p0);
            }
            else if (p1IsInstrument && !p0IsInstrument)
            {
                primaryTrack = p0;
                primaryArtist = !string.IsNullOrWhiteSpace(descArtist)
                    ? descArtist
                    : (!uploaderLooksLikeChannel && !string.IsNullOrWhiteSpace(cleanArtist) && !IsInstrumentOrArrangementLabel(cleanArtist)
                        ? cleanArtist : "");
                if (!string.IsNullOrWhiteSpace(primaryArtist))
                    AddQuery(p0, primaryArtist);
                AddQuery(p0, "");
                AddQuery(p0, "Harpa Cristã");
                AddQuery(p0, p1);
            }
            else
            {
                primaryTrack = p0;
                primaryArtist = p1;

                AddQuery(p0, p1);
                AddQuery(p1, p0);
                if (!string.IsNullOrWhiteSpace(descArtist))
                    AddQuery(p0, descArtist);
                AddQuery(p0 + " " + p1, "");
                AddQuery(p0, "");
                if (!uploaderLooksLikeChannel && !string.IsNullOrWhiteSpace(cleanArtist))
                    AddQuery(p0, cleanArtist);
            }
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(descArtist))
            {
                primaryArtist = descArtist;
                AddQuery(cleanTitle, descArtist);
            }
            if (!uploaderLooksLikeChannel && !string.IsNullOrWhiteSpace(cleanArtist))
                AddQuery(cleanTitle, cleanArtist);

            // Se o título embute o nome do artista (ex.: "Chuva de Verão Cicero Nogueira"), gera variante sem o artista.
            if (!uploaderLooksLikeChannel && !string.IsNullOrWhiteSpace(cleanArtist))
            {
                var artistWords = NormalizeForOverlap(cleanArtist).Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var titleWords = cleanTitle.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var remaining = titleWords.Where(w => !artistWords.Contains(NormalizeForOverlap(w))).ToArray();
                if (remaining.Length >= 2 && remaining.Length < titleWords.Length)
                    AddQuery(string.Join(" ", remaining), cleanArtist);
            }
            AddQuery(cleanTitle, "");

            var words = cleanTitle.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length >= 4)
            {
                var trackMinus2 = string.Join(" ", words.Take(words.Length - 2));
                var artistLast2 = string.Join(" ", words.Skip(words.Length - 2));
                AddQuery(trackMinus2, artistLast2);

                var trackMinus1 = string.Join(" ", words.Take(words.Length - 1));
                var artistLast1 = words[^1];
                AddQuery(trackMinus1, artistLast1);

                var artistFirst2 = string.Join(" ", words.Take(2));
                var trackAfter2 = string.Join(" ", words.Skip(2));
                AddQuery(trackAfter2, artistFirst2);
            }
            else if (words.Length == 3)
            {
                AddQuery(string.Join(" ", words.Take(2)), words[2]);
            }

            if (uploaderLooksLikeChannel && !string.IsNullOrWhiteSpace(cleanArtist))
                AddQuery(cleanTitle, cleanArtist);
        }

        var vocalQueries = new List<string>();
        var seenV = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void AddVocal(string q)
        {
            q = CollapseSpaces(q);
            if (q.Length < 3) return;
            if (seenV.Add(q)) vocalQueries.Add(q);
        }

        if (parts.Count < 2 && IsInstrumentOrArrangementLabel(cleanTitle) &&
            !string.IsNullOrWhiteSpace(cleanArtist) && !IsInstrumentOrArrangementLabel(cleanArtist))
        {
            cleanTitle = cleanArtist;
            cleanArtist = "";
            primaryTrack = cleanTitle;
            primaryArtist = descArtist;
            AddQuery(cleanTitle, "");
            AddQuery(cleanTitle, "Harpa Cristã");
        }

        if (parts.Count >= 2)
        {
            AddVocal($"{parts[0]} {parts[1]} oficial");
            AddVocal($"{parts[0]} {parts[1]}");
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(descArtist) && !cleanTitle.Contains(descArtist, StringComparison.OrdinalIgnoreCase))
                AddVocal($"{cleanTitle} {descArtist} oficial");
            AddVocal($"{cleanTitle} oficial");
            if (!uploaderLooksLikeChannel && !string.IsNullOrWhiteSpace(cleanArtist) &&
                !cleanTitle.Contains(cleanArtist, StringComparison.OrdinalIgnoreCase))
                AddVocal($"{cleanTitle} {cleanArtist} oficial");
            AddVocal(cleanTitle);
        }

        var refText = NormalizeForOverlap(
            cleanTitle + " " +
            (uploaderLooksLikeChannel ? "" : cleanArtist) + " " +
            descArtist);

        return new CleanedSearchSpec(
            primaryTrack,
            primaryArtist,
            uploaderLooksLikeChannel,
            queries,
            vocalQueries,
            refText);
    }

    public static string StripPlaybackNoise(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "";
        var s = input;
        s = ParenNoise.Replace(s, " ");
        s = Regex.Replace(s, @"[(\[\{]\s*[+-]?\d*\s*[)\]\}]", " ");
        s = StandaloneNoise.Replace(s, " ");
        s = Regex.Replace(s, @"[^\p{L}\p{N}\s\-\–\—\|:/'’&]", " ");
        s = CollapseSpaces(s).Trim(' ', '-', '–', '—', '|', ':', '/');
        return s;
    }

    public static bool LooksLikePlaybackChannel(string? artist)
    {
        if (string.IsNullOrWhiteSpace(artist)) return true;
        return PlaybackChannelTokens.IsMatch(artist);
    }

    public static string NormalizeForOverlap(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        var formD = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(formD.Length);
        foreach (var ch in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }
        return Regex.Replace(sb.ToString().ToUpperInvariant(), @"[^A-Z0-9]+", " ").Trim();
    }

    private static HashSet<string> SignificantTokens(string? text) =>
        NormalizeForOverlap(text)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 2 && !StopWords.Contains(t))
            .ToHashSet(StringComparer.Ordinal);

    public static double ScoreLrcLibCandidate(
        string candidateTrack,
        string candidateArtist,
        int cueCount,
        bool hasPlainText,
        double candidateDuration,
        double playbackDuration,
        CleanedSearchSpec spec)
    {
        var refTokens = SignificantTokens(spec.NormalizedReferenceText);
        var candTrackTokens = SignificantTokens(candidateTrack);
        var candArtistTokens = SignificantTokens(candidateArtist);
        if (refTokens.Count == 0 || candTrackTokens.Count == 0) return 0;

        int trackHits = candTrackTokens.Count(refTokens.Contains);
        if (trackHits == 0) return 0;

        double trackPrecision = (double)trackHits / candTrackTokens.Count;
        double trackRecall = (double)trackHits / Math.Min(refTokens.Count, Math.Max(candTrackTokens.Count, 2));
        double trackF1 = (trackPrecision + trackRecall) > 0
            ? 2.0 * trackPrecision * trackRecall / (trackPrecision + trackRecall)
            : 0;

        var expectedArtistTokens = !spec.UploaderLooksLikePlaybackChannel && !string.IsNullOrWhiteSpace(spec.PrimaryArtist)
            ? SignificantTokens(spec.PrimaryArtist)
            : refTokens;
        int artistHits = candArtistTokens.Count(expectedArtistTokens.Contains);
        double artistBonus = candArtistTokens.Count > 0 && artistHits > 0
            ? 0.35 * ((double)artistHits / candArtistTokens.Count)
            : 0;

        double timedBonus = cueCount >= 6 ? 0.35 : (cueCount >= 4 ? 0.20 : 0);
        double plainBonus = hasPlainText ? 0.08 : 0;

        double durationFactor = 1.0;
        if (playbackDuration > 30 && candidateDuration > 30)
        {
            double diff = Math.Abs(candidateDuration - playbackDuration);
            if (diff <= 15) durationFactor = 1.12;
            else if (diff <= 45) durationFactor = 1.02;
            else if (diff > 90) durationFactor = 0.65;
        }

        // Proteção genérica contra colisão de artista/hino:
        // nunca aceitar música de outro intérprete sem sobreposição de artista quando o pedido é
        // de hinário/coral/hino ou quando o título não é exato ou a duração diverge >20s.
        var normAll = NormalizeForOverlap(spec.NormalizedReferenceText + " " + spec.PrimaryArtist).ToLowerInvariant();
        bool looksLikeHymnSource = Regex.IsMatch(normAll, @"\b(harpa|cantor\s+cristao|hinario|hino|coral|ccb|orlando)\b", RegexOptions.CultureInvariant);
        bool exactTitleMatch = trackPrecision >= 0.99 && trackRecall >= 0.99;
        bool durationMismatch = playbackDuration > 30 && candidateDuration > 30 && Math.Abs(candidateDuration - playbackDuration) > 20.0;
        if (!spec.UploaderLooksLikePlaybackChannel &&
            !string.IsNullOrWhiteSpace(spec.PrimaryArtist) &&
            candArtistTokens.Count > 0 &&
            artistHits == 0)
        {
            if (looksLikeHymnSource || !exactTitleMatch || durationMismatch || candTrackTokens.Count <= 2)
                return 0;
        }
        if (artistHits == 0 && trackPrecision < 0.75)
            return 0;

        return Math.Round((trackF1 + artistBonus + timedBonus + plainBonus) * durationFactor, 4);
    }

    public static List<LyricCue> ParseLrcSyncedLyrics(string? syncedLyrics)
    {
        var cues = new List<LyricCue>();
        if (string.IsNullOrWhiteSpace(syncedLyrics)) return cues;
        foreach (var rawLine in syncedLyrics.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            var matches = LrcLineRegex.Matches(rawLine);
            if (matches.Count == 0) continue;
            var text = LrcLineRegex.Replace(rawLine, "").Trim();
            if (text.Length < 2) continue;
            if (Regex.IsMatch(text, @"^[\s♪♫•·.\-_~]+$")) continue;

            foreach (Match m in matches)
            {
                if (!int.TryParse(m.Groups[1].Value, out int min)) continue;
                if (!int.TryParse(m.Groups[2].Value, out int sec)) continue;
                double frac = 0;
                if (m.Groups[3].Success)
                {
                    var fracStr = m.Groups[3].Value;
                    if (double.TryParse("0." + fracStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedFrac))
                        frac = parsedFrac;
                }
                double totalSec = min * 60.0 + sec + frac;
                if (!double.IsFinite(totalSec) || totalSec < 0) continue;
                cues.Add(new LyricCue
                {
                    Seconds = Math.Round(totalSec, 3),
                    Text = text,
                    NeedsReview = false,
                    IsManual = false
                });
            }
        }
        return cues.OrderBy(c => c.Seconds).ToList();
    }

    public static async Task<(LrcLibScoredCandidate? BestTimed, LrcLibScoredCandidate? BestPlain)> SearchBestLrcLibAsync(
        CleanedSearchSpec spec,
        double playbackDuration,
        CancellationToken ct)
    {
        var scored = new List<LrcLibScoredCandidate>();
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (track, artist) in spec.LrcLibQueries.Take(6))
        {
            ct.ThrowIfCancellationRequested();
            string qs = !string.IsNullOrWhiteSpace(artist)
                ? $"track_name={Uri.EscapeDataString(track)}&artist_name={Uri.EscapeDataString(artist)}"
                : $"q={Uri.EscapeDataString(track)}";

            var items = await QueryLrcLibOnceAsync(qs, ct);
            foreach (var item in items)
            {
                string idKey = item.TryGetProperty("id", out var idProp) ? idProp.ToString() : Guid.NewGuid().ToString("N");
                if (!seenIds.Add(idKey)) continue;

                string cTrack = item.TryGetProperty("trackName", out var tp) ? tp.GetString() ?? "" : "";
                string cArtist = item.TryGetProperty("artistName", out var ap) ? ap.GetString() ?? "" : "";
                double cDur = item.TryGetProperty("duration", out var dp) && dp.ValueKind == JsonValueKind.Number ? dp.GetDouble() : 0;
                string plain = item.TryGetProperty("plainLyrics", out var pp) ? pp.GetString() ?? "" : "";
                string synced = item.TryGetProperty("syncedLyrics", out var sp) ? sp.GetString() ?? "" : "";

                var cues = ParseLrcSyncedLyrics(synced);
                if (string.IsNullOrWhiteSpace(plain) && cues.Count > 0)
                    plain = string.Join("\n", cues.Select(c => c.Text));
                if (string.IsNullOrWhiteSpace(plain) && cues.Count == 0) continue;

                double score = ScoreLrcLibCandidate(cTrack, cArtist, cues.Count, !string.IsNullOrWhiteSpace(plain), cDur, playbackDuration, spec);
                if (score < 0.42) continue;

                scored.Add(new LrcLibScoredCandidate(cTrack, cArtist, cDur, plain.Trim(), cues, score, qs));
            }

            var currentBestTimed = scored.Where(s => s.TimedCues.Count >= 6).OrderByDescending(s => s.Score).FirstOrDefault();
            if (currentBestTimed is not null && currentBestTimed.Score >= 1.10)
                break;

            await Task.Delay(120, ct);
        }

        var bestTimed = scored
            .Where(s => s.TimedCues.Count >= 4)
            .OrderByDescending(s => s.Score)
            .ThenByDescending(s => s.TimedCues.Count)
            .FirstOrDefault();

        var bestPlain = bestTimed ?? scored
            .Where(s => !string.IsNullOrWhiteSpace(s.PlainLyrics))
            .OrderByDescending(s => s.Score)
            .FirstOrDefault();

        return (bestTimed, bestPlain);
    }

    private static async Task<List<JsonElement>> QueryLrcLibOnceAsync(string queryString, CancellationToken ct)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, "https://lrclib.net/api/search?" + queryString);
            using var resp = await Http.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode) return new List<JsonElement>();
            var json = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return new List<JsonElement>();
            return doc.RootElement.EnumerateArray().Select(e => e.Clone()).ToList();
        }
        catch (OperationCanceledException) { throw; }
        catch
        {
            return new List<JsonElement>();
        }
    }

    public static List<LyricCue> BuildFrameOcrTimelineFromSamples(
        IReadOnlyList<(double Seconds, string OcrText)> frameSamples,
        IReadOnlyList<string> cleanPlainLines,
        double leadSeconds = 0.0)
    {
        var result = new List<LyricCue>();
        if (frameSamples is null || frameSamples.Count == 0 || cleanPlainLines is null || cleanPlainLines.Count < 2)
            return result;

        int hintLine = 0;
        int lastEmittedStartLine = -1;
        double lastEmittedSec = -10.0;
        string lastEmittedNormText = "";

        foreach (var sample in frameSamples.OrderBy(s => s.Seconds))
        {
            if (!double.IsFinite(sample.Seconds) || sample.Seconds < 0) continue;
            if (string.IsNullOrWhiteSpace(sample.OcrText)) continue;

            var match = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
                cleanPlainLines, sample.OcrText, hintLineIndex: hintLine, maxBlockLines: 2);
            if (match is null || match.Confidence < 0.72) continue;

            var normBlock = NormalizeForOverlap(match.CleanBlockText);
            if (match.StartLine == lastEmittedStartLine || normBlock == lastEmittedNormText) continue;

            double cueSec = Math.Max(0, Math.Round(sample.Seconds - leadSeconds, 3));
            if (cueSec <= lastEmittedSec + 0.4)
                cueSec = Math.Round(lastEmittedSec + 0.5, 3);

            if (lastEmittedStartLine >= 0 && match.StartLine < lastEmittedStartLine &&
                (lastEmittedStartLine - match.StartLine) <= 2 &&
                (sample.Seconds - lastEmittedSec) < 8.0)
                continue;

            result.Add(new LyricCue
            {
                Seconds = cueSec,
                Text = match.CleanBlockText,
                NeedsReview = false,
                IsManual = false
            });

            lastEmittedStartLine = match.StartLine;
            lastEmittedNormText = normBlock;
            lastEmittedSec = cueSec;
            hintLine = Math.Min(cleanPlainLines.Count - 1, match.StartLine + match.LineCount);
        }

        return result;
    }

    public static string ExtractTextFromTesseractTsv(string tsv, double minConfidence = 40.0)
    {
        if (string.IsNullOrWhiteSpace(tsv)) return "";
        var linesByBlock = new Dictionary<(int Block, int Par, int Line), List<string>>();
        var order = new List<(int Block, int Par, int Line)>();

        foreach (var raw in tsv.Split('\n'))
        {
            var cols = raw.Split('\t');
            if (cols.Length < 12) continue;
            if (!int.TryParse(cols[0], out int level) || level != 5) continue;
            if (!double.TryParse(cols[10], NumberStyles.Float, CultureInfo.InvariantCulture, out double conf) || conf < minConfidence)
                continue;
            var word = cols[11].Trim();
            if (word.Length == 0) continue;

            int.TryParse(cols[2], out int blk);
            int.TryParse(cols[3], out int par);
            int.TryParse(cols[4], out int ln);
            var key = (blk, par, ln);
            if (!linesByBlock.TryGetValue(key, out var list))
            {
                list = new List<string>();
                linesByBlock[key] = list;
                order.Add(key);
            }
            list.Add(word);
        }

        var sb = new StringBuilder();
        foreach (var k in order)
        {
            var lineText = string.Join(" ", linesByBlock[k]).Trim();
            if (lineText.Length == 0) continue;
            if (sb.Length > 0) sb.Append('\n');
            sb.Append(lineText);
        }
        return sb.ToString();
    }

    public static string ResolveFfmpegPath()
    {
        var pathFile = Path.Combine(AppDataPath.LocalApplicationData, "Lyravoxen", "ffmpeg.path");
        if (File.Exists(pathFile))
        {
            var saved = File.ReadAllText(pathFile).Trim();
            if (!string.IsNullOrWhiteSpace(saved) && File.Exists(saved)) return saved;
        }
        var wingetLink = Path.Combine(AppDataPath.LocalApplicationData, "Microsoft", "WinGet", "Links", "ffmpeg.exe");
        if (File.Exists(wingetLink)) return wingetLink;
        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var dir in pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                var candidate = Path.Combine(dir.Trim(), "ffmpeg.exe");
                if (File.Exists(candidate)) return candidate;
            }
            catch { }
        }
        return "";
    }

    public static string ResolveYtDlpPath()
    {
        var local = Path.Combine(AppDataPath.LocalApplicationData, "Lyravoxen", "Tools", "yt-dlp.exe");
        if (File.Exists(local)) return local;
        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var dir in pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                var candidate = Path.Combine(dir.Trim(), "yt-dlp.exe");
                if (File.Exists(candidate)) return candidate;
            }
            catch { }
        }
        return "";
    }

    public static string ResolveDenoPath(string ytDlpPath = "")
    {
        if (!string.IsNullOrWhiteSpace(ytDlpPath))
        {
            var beside = Path.Combine(Path.GetDirectoryName(ytDlpPath) ?? "", "deno.exe");
            if (File.Exists(beside)) return beside;
        }
        var local = Path.Combine(AppDataPath.LocalApplicationData, "Lyravoxen", "Tools", "deno.exe");
        if (File.Exists(local)) return local;
        var realLocal = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lyravoxen", "Tools", "deno.exe");
        if (File.Exists(realLocal)) return realLocal;
        return "";
    }

    private static void AddStandardYtDlpArgs(List<string> args, string ytDlpPath)
    {
        args.Add("--ignore-config");
        args.Add("--no-playlist");
        args.Add("--no-warnings");
        args.Add("--no-progress");
        var deno = ResolveDenoPath(ytDlpPath);
        if (!string.IsNullOrWhiteSpace(deno))
        {
            args.Add("--js-runtimes");
            args.Add("deno:" + deno);
            args.Add("--remote-components");
            args.Add("ejs:github");
        }
    }

    public static async Task<QuickVideoMetadata?> FetchVideoMetadataQuickAsync(
        string ytDlpPath, string videoId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return null;

        // 1. Instant YouTube oEmbed HTTP lookup (no PyInstaller startup overhead).
        try
        {
            var oembedUrl = $"https://www.youtube.com/oembed?url=https://www.youtube.com/watch?v={Uri.EscapeDataString(videoId)}&format=json";
            using var resp = await Http.GetAsync(oembedUrl, ct);
            if (resp.IsSuccessStatusCode)
            {
                var json = await resp.Content.ReadAsStringAsync(ct);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                string title = root.TryGetProperty("title", out var t) ? t.GetString() ?? "" : "";
                string author = root.TryGetProperty("author_name", out var a) ? a.GetString() ?? "" : "";
                if (!string.IsNullOrWhiteSpace(title))
                    return new QuickVideoMetadata(videoId, title, author, 0, "");
            }
        }
        catch (OperationCanceledException) { throw; }
        catch { }

        // 2. Fallback to yt-dlp --dump-single-json with deno runtime.
        if (string.IsNullOrWhiteSpace(ytDlpPath) || !File.Exists(ytDlpPath))
            return null;

        var args = new List<string>();
        AddStandardYtDlpArgs(args, ytDlpPath);
        args.Add("--dump-single-json");
        args.Add("--no-download");
        args.Add($"https://www.youtube.com/watch?v={videoId}");

        var (ok, stdout, _) = await RunProcessBelowNormalAsync(ytDlpPath, args, TimeSpan.FromSeconds(35), ct);
        if (!ok || string.IsNullOrWhiteSpace(stdout)) return null;
        try
        {
            using var doc = JsonDocument.Parse(stdout);
            var root = doc.RootElement;
            string title = root.TryGetProperty("title", out var t) ? t.GetString() ?? "" : "";
            string uploader = root.TryGetProperty("uploader", out var u) ? u.GetString() ?? "" :
                              root.TryGetProperty("channel", out var ch) ? ch.GetString() ?? "" : "";
            double dur = root.TryGetProperty("duration", out var d) && d.ValueKind == JsonValueKind.Number ? d.GetDouble() : 0;
            string desc = root.TryGetProperty("description", out var ds) ? ds.GetString() ?? "" : "";
            return new QuickVideoMetadata(videoId, title, uploader, dur, desc);
        }
        catch
        {
            return null;
        }
    }

    public static async Task<bool> ExtractLocalAudioToWavAsync(
        string ffmpegPath, string localMediaPath, string outputWav, CancellationToken ct, int sampleRate = 11025)
    {
        if (string.IsNullOrWhiteSpace(ffmpegPath) || !File.Exists(ffmpegPath) || !File.Exists(localMediaPath))
            return false;

        int rate = Math.Clamp(sampleRate, 8000, 48000);
        var args = new[] { "-y", "-i", localMediaPath, "-vn", "-ar", rate.ToString(CultureInfo.InvariantCulture), "-ac", "1", outputWav };
        var (ok, _, _) = await RunProcessBelowNormalAsync(ffmpegPath, args, TimeSpan.FromSeconds(30), ct);
        return ok && File.Exists(outputWav) && new FileInfo(outputWav).Length > 4096;
    }

    private static string? TryExtractYouTubeVideoId(string? target)
    {
        if (string.IsNullOrWhiteSpace(target)) return null;
        var m = Regex.Match(target, @"(?:v=|youtu.be/|shorts/)([A-Za-z0-9_-]{11})");
        return m.Success ? m.Groups[1].Value : null;
    }

    public static string GetCachedAudioWavPath(string videoId, int sampleRate)
    {
        var safeId = Regex.Replace(videoId ?? "", @"[^A-Za-z0-9_-]", "");
        return Path.Combine(Path.GetTempPath(), "LyravoxenFastSync", safeId, $"audio_{sampleRate}.wav");
    }

    private static void AddFastDirectYtDlpArgs(List<string> args, string ytDlpPath = "")
    {
        args.Add("--ignore-config");
        args.Add("--no-playlist");
        args.Add("--no-warnings");
        args.Add("--no-progress");
        args.Add("--no-part");
        args.Add("--force-ipv4");
        var deno = ResolveDenoPath(ytDlpPath);
        if (!string.IsNullOrWhiteSpace(deno))
        {
            args.Add("--js-runtimes");
            args.Add("deno:" + deno);
        }
    }

    public static async Task<string?> DownloadAudioToWavAsync(
        string ytDlpPath, string ffmpegPath, string target, string tempSubDir, CancellationToken ct, int sampleRate = 11025, bool preferSmall = false)
    {
        var videoId = TryExtractYouTubeVideoId(target);
        if (!string.IsNullOrWhiteSpace(videoId))
        {
            var cachedWav = GetCachedAudioWavPath(videoId, sampleRate);
            try
            {
                if (File.Exists(cachedWav) && new FileInfo(cachedWav).Length > 4096)
                {
                    AppLog.Info($"V438-P35 DownloadAudioToWav cache_hit id={videoId} sr={sampleRate}");
                    return cachedWav;
                }
            }
            catch { }
        }

        Directory.CreateDirectory(tempSubDir);
        var outTemplate = Path.Combine(tempSubDir, "audio.%(ext)s");
        var primaryFmt = "140/bestaudio[ext=m4a]/bestaudio";

        bool ok = false;
        string lastErr = "";
        bool isSearchTarget = target.StartsWith("ytsearch", StringComparison.OrdinalIgnoreCase);
        var strat1Timeout = TimeSpan.FromSeconds(isSearchTarget ? 22 : 55);
        var strat2Timeout = TimeSpan.FromSeconds(isSearchTarget ? 18 : 30);

        // Strategy 1 (FAST): yt-dlp with local deno & IPv4, --no-part --no-continue to prevent HTTP 416 range errors.
        {
            var fastArgs = new List<string>();
            AddFastDirectYtDlpArgs(fastArgs, ytDlpPath);
            fastArgs.Add("--no-part");
            fastArgs.Add("--no-continue");
            fastArgs.Add("--format");
            fastArgs.Add(primaryFmt);
            fastArgs.Add("--output");
            fastArgs.Add(outTemplate);
            fastArgs.Add(target);

            var (runOk, _, stderr) = await RunProcessBelowNormalAsync(ytDlpPath, fastArgs, strat1Timeout, ct);
            if (runOk) ok = true;
            else lastErr = stderr;
        }

        // Strategy 2 (Fallback): clean partial files (especially after HTTP 416) and retry with alternate format.
        if (!ok)
        {
            bool is416 = !string.IsNullOrWhiteSpace(lastErr) &&
                lastErr.Contains("416", StringComparison.OrdinalIgnoreCase);
            try
            {
                foreach (var partial in Directory.GetFiles(tempSubDir, "audio.*"))
                    try { File.Delete(partial); } catch { }
            }
            catch { }

            var fallbackArgs = new List<string>();
            AddStandardYtDlpArgs(fallbackArgs, ytDlpPath);
            fallbackArgs.Add("--no-part");
            fallbackArgs.Add("--no-continue");
            fallbackArgs.Add("--force-ipv4");
            fallbackArgs.Add("--format");
            fallbackArgs.Add(is416
                ? "bestaudio[ext=webm]/bestaudio[ext=m4a]/bestaudio/worst"
                : "worstaudio[ext=m4a]/bestaudio/worst");
            fallbackArgs.Add("--output");
            fallbackArgs.Add(outTemplate);
            fallbackArgs.Add(target);

            var (runOk, _, stderr) = await RunProcessBelowNormalAsync(ytDlpPath, fallbackArgs, strat2Timeout, ct);
            if (runOk) ok = true;
            else if (!string.IsNullOrWhiteSpace(stderr)) lastErr = stderr;
        }

        if (!ok)
        {
            var tail = string.IsNullOrWhiteSpace(lastErr) ? "sem stderr" : lastErr.Trim().Split((char)10)[^1].Trim();
            AppLog.Info($"V438-P35 DownloadAudioToWav falhou target={target}: {tail}");
            return null;
        }

        var mediaFile = Directory.GetFiles(tempSubDir, "audio.*")
            .FirstOrDefault(f => !f.EndsWith(".part", StringComparison.OrdinalIgnoreCase) && !f.EndsWith(".wav", StringComparison.OrdinalIgnoreCase));
        if (mediaFile is null) return null;

        var outputWav = Path.Combine(tempSubDir, $"audio_{sampleRate}.wav");
        var converted = await ExtractLocalAudioToWavAsync(ffmpegPath, mediaFile, outputWav, ct, sampleRate);
        if (!converted)
        {
            AppLog.Info($"V438-P35 ffmpeg falhou ao converter {Path.GetFileName(mediaFile)} para WAV {sampleRate}Hz.");
            return null;
        }

        if (!string.IsNullOrWhiteSpace(videoId))
        {
            try
            {
                var cachedWav = GetCachedAudioWavPath(videoId, sampleRate);
                Directory.CreateDirectory(Path.GetDirectoryName(cachedWav)!);
                var tmpCopy = cachedWav + "." + Guid.NewGuid().ToString("N")[..6] + ".tmp";
                File.Copy(outputWav, tmpCopy, overwrite: true);
                File.Move(tmpCopy, cachedWav, overwrite: true);
                return cachedWav;
            }
            catch { }
        }

        return outputWav;
    }

    public static async Task<string?> DownloadOrExtractPlaybackWavAsync(
        string ytDlpPath, string ffmpegPath, string videoId, string? localOfflinePath, string tempDir, CancellationToken ct, int sampleRate = 16000)
    {
        if (string.IsNullOrWhiteSpace(ffmpegPath)) return null;
        Directory.CreateDirectory(tempDir);
        if (!string.IsNullOrWhiteSpace(localOfflinePath) && File.Exists(localOfflinePath))
        {
            var localWav = Path.Combine(tempDir, $"playback_{sampleRate}.wav");
            if (await ExtractLocalAudioToWavAsync(ffmpegPath, localOfflinePath, localWav, ct, sampleRate))
                return localWav;
        }
        if (string.IsNullOrWhiteSpace(ytDlpPath) || string.IsNullOrWhiteSpace(videoId)) return null;
        return await DownloadAudioToWavAsync(
            ytDlpPath, ffmpegPath, $"https://www.youtube.com/watch?v={videoId}", Path.Combine(tempDir, "pb"), ct, sampleRate, preferSmall: true);
    }

    /// <summary>
    /// Computes pixel-level Mean Absolute Difference (MAD) across consecutive grayscale probe frames.
    /// Returns true when every adjacent pair has MAD &lt; maxStaticMad (static album cover / art-track).
    /// </summary>
    public static bool IsStaticCoverSequence(IReadOnlyList<byte[]> grayscaleProbeFrames, double maxStaticMad = 4.5)
    {
        if (grayscaleProbeFrames is null || grayscaleProbeFrames.Count < 2) return false;
        int validPairs = 0;
        for (int i = 0; i + 1 < grayscaleProbeFrames.Count; i++)
        {
            var a = grayscaleProbeFrames[i];
            var b = grayscaleProbeFrames[i + 1];
            if (a is null || b is null) return false;
            int len = Math.Min(a.Length, b.Length);
            if (len < 16) return false;
            long diffSum = 0;
            for (int k = 0; k < len; k++)
                diffSum += Math.Abs(a[k] - b[k]);
            double mad = diffSum / (double)len;
            if (mad >= maxStaticMad) return false;
            validPairs++;
        }
        return validPairs >= 1;
    }

    /// <summary>
    /// Returns true if any probe OCR text shares at least one significant word (len &gt;= 4) with cleanPlainLines.
    /// </summary>
    public static bool HasAnyPlainLyricTokenMatch(IReadOnlyList<string> probeOcrTexts, IReadOnlyList<string> cleanPlainLines)
    {
        if (probeOcrTexts is null || probeOcrTexts.Count == 0 || cleanPlainLines is null || cleanPlainLines.Count == 0)
            return false;
        var lyricTokens = new HashSet<string>(StringComparer.Ordinal);
        foreach (var line in cleanPlainLines)
        {
            foreach (var tok in SignificantTokens(line))
                if (tok.Length >= 4) lyricTokens.Add(tok);
        }
        if (lyricTokens.Count == 0) return false;
        foreach (var text in probeOcrTexts)
        {
            if (string.IsNullOrWhiteSpace(text)) continue;
            foreach (var tok in SignificantTokens(text))
                if (tok.Length >= 4 && lyricTokens.Contains(tok)) return true;
        }
        return false;
    }

    public static async Task<List<LyricCue>> RunFastFrameOcrLookaheadAsync(
        string ytDlpPath,
        string ffmpegPath,
        string videoId,
        string[] cleanPlainLines,
        Func<byte[], CancellationToken, string> ocrPngToText,
        double sampleStepSeconds,
        CancellationToken ct,
        double durationSeconds = 0)
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "lyravoxen-frameocr-" + videoId + "-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(tempDir);
        try
        {
            var videoTemplate = Path.Combine(tempDir, "lowres.%(ext)s");
            var dlArgs = new List<string>();
            AddStandardYtDlpArgs(dlArgs, ytDlpPath);
            dlArgs.Add("--format");
            dlArgs.Add("worstvideo[height<=360]/worst[height<=360]/worst");
            dlArgs.Add("--output");
            dlArgs.Add(videoTemplate);
            dlArgs.Add($"https://www.youtube.com/watch?v={videoId}");

            var (dlOk, _, _) = await RunProcessBelowNormalAsync(ytDlpPath, dlArgs, TimeSpan.FromSeconds(15), ct);
            if (!dlOk) return new List<LyricCue>();

            var videoFile = Directory.GetFiles(tempDir, "lowres.*")
                .FirstOrDefault(f => !f.EndsWith(".part", StringComparison.OrdinalIgnoreCase));
            if (videoFile is null) return new List<LyricCue>();

            // 3-frame static-cover + lyric-word probe BEFORE extracting & OCR-ing the full video.
            var probeTimes = durationSeconds >= 30.0
                ? new[] { durationSeconds * 0.20, durationSeconds * 0.45, durationSeconds * 0.70 }
                : new[] { 25.0, 55.0, 85.0 };
            var probeGrayFrames = new List<byte[]>(3);
            var probeOcrTexts = new List<string>(3);
            for (int p = 0; p < probeTimes.Length; p++)
            {
                ct.ThrowIfCancellationRequested();
                var ts = probeTimes[p].ToString("0.##", CultureInfo.InvariantCulture);
                var rawPath = Path.Combine(tempDir, $"probe_{p}.gray");
                var (gOk, _, _) = await RunProcessBelowNormalAsync(ffmpegPath, new[]
                {
                    "-y", "-ss", ts, "-i", videoFile,
                    "-frames:v", "1", "-vf", "scale=64:36,format=gray", "-f", "rawvideo", rawPath
                }, TimeSpan.FromSeconds(5), ct);
                if (gOk && File.Exists(rawPath))
                {
                    var bytes = await File.ReadAllBytesAsync(rawPath, ct);
                    if (bytes.Length >= 64 * 36) probeGrayFrames.Add(bytes);
                }
            }
            if (probeGrayFrames.Count >= 2 && IsStaticCoverSequence(probeGrayFrames, 4.5))
            {
                AppLog.Info($"V438-P35 fast_frame_ocr static_cover_detected id={videoId} probes={probeGrayFrames.Count}");
                return new List<LyricCue>();
            }
            for (int p = 0; p < probeTimes.Length; p++)
            {
                ct.ThrowIfCancellationRequested();
                var ts = probeTimes[p].ToString("0.##", CultureInfo.InvariantCulture);
                var pngPath = Path.Combine(tempDir, $"probe_{p}.png");
                var (pOk, _, _) = await RunProcessBelowNormalAsync(ffmpegPath, new[]
                {
                    "-y", "-ss", ts, "-i", videoFile,
                    "-frames:v", "1", "-vf", "scale=640:-2", pngPath
                }, TimeSpan.FromSeconds(5), ct);
                if (pOk && File.Exists(pngPath))
                {
                    try
                    {
                        var pngBytes = await File.ReadAllBytesAsync(pngPath, ct);
                        var text = ocrPngToText(pngBytes, ct);
                        if (!string.IsNullOrWhiteSpace(text)) probeOcrTexts.Add(text);
                    }
                    catch (OperationCanceledException) { throw; }
                    catch { }
                }
            }
            if (probeOcrTexts.Count == 0 || !HasAnyPlainLyricTokenMatch(probeOcrTexts, cleanPlainLines))
            {
                AppLog.Info($"V438-P35 fast_frame_ocr no_lyric_words_in_probes id={videoId} ocrProbes={probeOcrTexts.Count}");
                return new List<LyricCue>();
            }

            var framesDir = Path.Combine(tempDir, "frames");
            Directory.CreateDirectory(framesDir);
            double fps = 1.0 / Math.Clamp(sampleStepSeconds, 1.5, 4.0);
            var fpsStr = fps.ToString("0.###", CultureInfo.InvariantCulture);

            var ffArgs = new[]
            {
                "-y", "-i", videoFile,
                "-vf", $"fps={fpsStr},scale=640:-2",
                "-frames:v", "140",
                Path.Combine(framesDir, "f_%04d.png")
            };
            var (ffOk, _, _) = await RunProcessBelowNormalAsync(ffmpegPath, ffArgs, TimeSpan.FromSeconds(45), ct);
            if (!ffOk) return new List<LyricCue>();

            var frameFiles = Directory.GetFiles(framesDir, "f_*.png").OrderBy(f => f, StringComparer.Ordinal).ToArray();
            if (frameFiles.Length == 0) return new List<LyricCue>();

            var samples = new List<(double Seconds, string OcrText)>(frameFiles.Length);
            for (int i = 0; i < frameFiles.Length; i++)
            {
                ct.ThrowIfCancellationRequested();
                double sec = i * sampleStepSeconds;
                try
                {
                    var pngBytes = await File.ReadAllBytesAsync(frameFiles[i], ct);
                    var text = ocrPngToText(pngBytes, ct);
                    if (!string.IsNullOrWhiteSpace(text))
                        samples.Add((sec, text));
                }
                catch (OperationCanceledException) { throw; }
                catch { }
            }

            return BuildFrameOcrTimelineFromSamples(samples, cleanPlainLines, leadSeconds: 0.15);
        }
        finally
        {
            try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
        }
    }

    public static async Task<(bool Ok, string Stdout, string Stderr)> RunProcessBelowNormalAsync(
        string fileName,
        IReadOnlyList<string> arguments,
        TimeSpan timeout,
        CancellationToken ct)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var a in arguments) psi.ArgumentList.Add(a);

        using var proc = Process.Start(psi);
        if (proc is null) return (false, "", "Process.Start returned null");

        try { proc.PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }

        using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct);
        linked.CancelAfter(timeout);

        var outTask = proc.StandardOutput.ReadToEndAsync(linked.Token);
        var errTask = proc.StandardError.ReadToEndAsync(linked.Token);

        try
        {
            await proc.WaitForExitAsync(linked.Token);
            var stdout = await outTask;
            var stderr = await errTask;
            return (proc.ExitCode == 0, stdout, stderr);
        }
        catch
        {
            try { if (!proc.HasExited) proc.Kill(true); } catch { }
            return (false, "", "timeout_or_cancelled");
        }
    }


    /// <summary>
    /// Leitor puro de WAV PCM 16-bit mono (11025 Hz) com extração de chroma de 12 semitons
    /// por janelas de 0,25 s (Goertzel sobre 4 oitavas, notas MIDI 36..83), sem depender de NAudio.
    /// </summary>
    public static List<TemporalChromaFrame> ExtractTemporalChromaFramesFromWav16Pcm(
        string wavPath, double hopSeconds = 0.25, CancellationToken ct = default)
    {
        var frames = new List<TemporalChromaFrame>();
        if (!File.Exists(wavPath)) return frames;
        var bytes = File.ReadAllBytes(wavPath);
        if (bytes.Length < 44) return frames;

        int sampleRate = 11025;
        int channels = 1;
        int bitsPerSample = 16;
        int dataOffset = -1;
        int dataSize = 0;

        int pos = 12;
        while (pos + 8 <= bytes.Length)
        {
            string chunkId = Encoding.ASCII.GetString(bytes, pos, 4);
            int chunkLen = BitConverter.ToInt32(bytes, pos + 4);
            if (chunkLen < 0 || pos + 8 + chunkLen > bytes.Length) break;
            if (chunkId == "fmt " && chunkLen >= 16)
            {
                channels = BitConverter.ToInt16(bytes, pos + 10);
                sampleRate = BitConverter.ToInt32(bytes, pos + 12);
                bitsPerSample = BitConverter.ToInt16(bytes, pos + 22);
            }
            else if (chunkId == "data")
            {
                dataOffset = pos + 8;
                dataSize = chunkLen;
                break;
            }
            pos += 8 + chunkLen + (chunkLen % 2);
        }

        if (dataOffset < 0 || bitsPerSample != 16 || sampleRate < 4000 || channels < 1) return frames;
        int bytesPerSampleFrame = channels * 2;
        int totalSamples = dataSize / bytesPerSampleFrame;
        var mono = new float[totalSamples];
        for (int i = 0; i < totalSamples; i++)
        {
            int o = dataOffset + i * bytesPerSampleFrame;
            if (channels == 1)
                mono[i] = BitConverter.ToInt16(bytes, o) / 32768f;
            else
            {
                float sum = 0;
                for (int c = 0; c < channels; c++)
                    sum += BitConverter.ToInt16(bytes, o + c * 2) / 32768f;
                mono[i] = sum / channels;
            }
        }

        int hop = Math.Max(256, (int)Math.Round(sampleRate * hopSeconds));
        int win = Math.Min(hop * 2, 4096);
        var hann = new double[win];
        for (int i = 0; i < win; i++)
            hann[i] = 0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / (win - 1));

        // Precompute Goertzel coefficients for MIDI 36 (C2 ~65.4Hz) to MIDI 83 (B5 ~987.8Hz)
        int noteCount = 48;
        var coeffs = new double[noteCount];
        var pcIdx = new int[noteCount];
        for (int k = 0; k < noteCount; k++)
        {
            int midi = 36 + k;
            double freq = 440.0 * Math.Pow(2.0, (midi - 69) / 12.0);
            double w = 2.0 * Math.PI * freq / sampleRate;
            coeffs[k] = 2.0 * Math.Cos(w);
            pcIdx[k] = midi % 12;
        }

        var windowed = new double[win];
        for (int start = 0; start + win <= totalSamples; start += hop)
        {
            ct.ThrowIfCancellationRequested();
            double energy = 0;
            for (int i = 0; i < win; i++)
            {
                double v = mono[start + i] * hann[i];
                windowed[i] = v;
                energy += v * v;
            }

            var chroma = new double[12];
            if (energy > 1e-6)
            {
                for (int k = 0; k < noteCount; k++)
                {
                    double c = coeffs[k];
                    double s0 = 0, s1 = 0, s2 = 0;
                    for (int i = 0; i < win; i++)
                    {
                        s0 = windowed[i] + c * s1 - s2;
                        s2 = s1;
                        s1 = s0;
                    }
                    double power = s1 * s1 + s2 * s2 - c * s1 * s2;
                    if (power > 0) chroma[pcIdx[k]] += Math.Sqrt(power);
                }

                double norm = 0;
                for (int p = 0; p < 12; p++) norm += chroma[p] * chroma[p];
                norm = Math.Sqrt(norm);
                if (norm > 1e-9)
                    for (int p = 0; p < 12; p++) chroma[p] /= norm;
            }

            double t0 = (double)start / sampleRate;
            double t1 = (double)(start + hop) / sampleRate;
            frames.Add(new TemporalChromaFrame(t0, t1, chroma));
        }

        return frames;
    }

    // ---------------------------------------------------------------------
    // Letras.mus.br plain-lyrics fallback (used only when LRCLIB has no verified match).
    // Search: public JSONP endpoint solr.sscdn.co/letras/m1/?q=...
    // Page:   https://www.letras.mus.br/<artist-dns>/<song-url>/  -> <div class="lyric-original">
    // The HTML pages accept HTTP/2 + browser-like headers + compression; plain HTTP/1.1 gets 403.
    // ---------------------------------------------------------------------

    public sealed record LetrasMusBrPlainLyrics(
        string TrackName,
        string ArtistName,
        string PlainLyrics,
        string PageUrl,
        string QueryUsed);

    private static readonly HttpClient LetrasHttp = CreateLetrasHttpClient();

    private static HttpClient CreateLetrasHttpClient()
    {
        var handler = new HttpClientHandler { AutomaticDecompression = System.Net.DecompressionMethods.All };
        var c = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(12) };
        c.DefaultRequestVersion = new Version(2, 0);
        c.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
        c.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        c.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/json;q=0.9,*/*;q=0.8");
        c.DefaultRequestHeaders.TryAddWithoutValidation("Accept-Language", "pt-BR,pt;q=0.9,en;q=0.8");
        c.DefaultRequestHeaders.TryAddWithoutValidation("Sec-Fetch-Mode", "navigate");
        c.DefaultRequestHeaders.TryAddWithoutValidation("Sec-Fetch-Site", "none");
        c.DefaultRequestHeaders.TryAddWithoutValidation("Sec-Fetch-Dest", "document");
        c.DefaultRequestHeaders.TryAddWithoutValidation("Upgrade-Insecure-Requests", "1");
        return c;
    }

    private static readonly Regex LetrasSlugRegex = new(@"^[a-z0-9][a-z0-9\-]{0,120}$", RegexOptions.CultureInvariant);
    private static readonly Regex LetrasLyricDivRegex = new(
        @"<div\s+class=""lyric-original""[^>]*>(?<body>.*?)</div>",
        RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex HtmlBreakRegex = new(@"<\s*br\s*/?\s*>|</\s*p\s*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex HtmlTagRegex = new(@"<[^>]+>", RegexOptions.CultureInvariant);

    public static List<string> BuildLetrasMusBrQueries(CleanedSearchSpec spec)
    {
        var list = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        void Add(string q)
        {
            q = CollapseSpaces(q);
            if (q.Length < 3) return;
            var key = NormalizeForOverlap(q);
            if (key.Length < 3) return;
            if (seen.Add(key)) list.Add(q);
        }

        foreach (var (track, artist) in spec.LrcLibQueries)
            Add(string.IsNullOrWhiteSpace(artist) ? track : track + " " + artist);
        Add(spec.PrimaryTrack + " " + spec.PrimaryArtist);
        Add(spec.PrimaryTrack);
        return list;
    }

    /// <summary>
    /// Generic verification: the candidate song title must be fully present in the reference
    /// (cleaned title + artist + description artist), and when the reference carries extra words
    /// (usually the artist) the candidate artist must share at least one of them.
    /// Short titles (1-2 significant words) always require the artist to be confirmed.
    /// </summary>
    private static readonly Regex ChoirHymnalMarkerRegex = new(
        @"\b(?:CORAL|CPAD|HARPA|IGREJA|MINISTERIO|ORQUESTRA|CONGREGACAO|HINARIO)\b",
        RegexOptions.CultureInvariant);

    private static readonly Regex HymnNumberSuffixRegex = new(
        @"(?:^\s*(?:n[º°o]?\.?\s*|#)?\d{1,4}\s*[\-–—:\.]\s*|\s*[\-–—:\.]\s*(?:n[º°o]?\.?\s*|#)?\d{1,4}\s*$|\s+\(\s*\d{1,4}\s*\)\s*$)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly HashSet<string> VerifiedHymnalCatalogArtists = new(StringComparer.Ordinal)
    {
        "HARPA CRISTA",
        "HINARIO",
        "CANTOR CRISTAO",
        "HINARIO ADVENTISTA",
        "CCB",
        "CONGREGACAO CRISTA NO BRASIL"
    };

    public static string StripHymnNumberFromTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title)) return "";
        var s = HymnNumberSuffixRegex.Replace(title.Trim(), " ");
        return CollapseSpaces(s).Trim(' ', '-', '–', '—', ':', '.');
    }

    public static bool HasChoirOrHymnalMarker(CleanedSearchSpec spec)
    {
        var norm = NormalizeForOverlap(spec.PrimaryArtist + " " + spec.NormalizedReferenceText);
        return ChoirHymnalMarkerRegex.IsMatch(norm);
    }

    public static bool IsVerifiedHymnalCatalogArtist(string? candidateArtist)
    {
        var norm = NormalizeForOverlap(candidateArtist);
        if (string.IsNullOrWhiteSpace(norm)) return false;
        if (VerifiedHymnalCatalogArtists.Contains(norm)) return true;
        return VerifiedHymnalCatalogArtists.Any(a => a.Length >= 6 && norm.Contains(a, StringComparison.Ordinal));
    }

    public static bool IsLetrasMusBrCandidateVerified(string candidateTrack, string candidateArtist, CleanedSearchSpec spec)
    {
        // Generic hymnal/choir catalog rule: when the YouTube uploader/artist contains a choir/hymnal/church marker
        // and the candidate is from a verified hymnal catalog (Harpa Cristã, Hinário, Cantor Cristão,
        // Hinário Adventista, CCB) with a 100% exact normalized title match (>= 2 words), accept it.
        if (HasChoirOrHymnalMarker(spec) && IsVerifiedHymnalCatalogArtist(candidateArtist))
        {
            static string ExpandColloquialPt(string s) =>
                Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(s, @"\bpra\b", "para"), @"\bpro\b", "para o"), @"\bpras\b", "para as"), @"\bpros\b", "para os");
            var normCandTitle = ExpandColloquialPt(NormalizeForOverlap(StripHymnNumberFromTitle(candidateTrack)));
            var normSpecTitle = ExpandColloquialPt(NormalizeForOverlap(StripHymnNumberFromTitle(spec.PrimaryTrack)));
            var wordCount = normCandTitle.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            if (wordCount >= 2 && (string.Equals(normCandTitle, normSpecTitle, StringComparison.Ordinal) || (SignificantTokens(normCandTitle).Count >= 2 && SignificantTokens(normCandTitle).SetEquals(SignificantTokens(normSpecTitle)))))
                return true;
        }

        var candTrack = SignificantTokens(candidateTrack);
        var candArtist = SignificantTokens(candidateArtist);
        if (candTrack.Count == 0) return false;

        var reference = SignificantTokens(
            spec.NormalizedReferenceText + " " +
            spec.PrimaryTrack + " " +
            spec.PrimaryArtist + " " +
            string.Join(" ", spec.LrcLibQueries.Select(q => q.Track + " " + q.Artist)));
        if (reference.Count == 0) return false;

        if (!candTrack.All(reference.Contains)) return false;

        var leftover = reference.Where(t => !candTrack.Contains(t)).ToHashSet(StringComparer.Ordinal);
        int artistHits = candArtist.Count(leftover.Contains);

        bool artistKnown = !spec.UploaderLooksLikePlaybackChannel && SignificantTokens(spec.PrimaryArtist).Count > 0;
        if (artistKnown)
        {
            var expected = SignificantTokens(spec.PrimaryArtist);
            // The known artist must not contradict the candidate artist when the candidate title is short.
            if (candTrack.Count <= 2 && candArtist.Count > 0 && !candArtist.Any(expected.Contains) && artistHits == 0)
                return false;
        }

        if (artistHits > 0) return true;

        // No artist confirmation: accept only distinctive titles whose words are all in the reference
        // and that explain most of the reference (reference has no extra artist words).
        if (candTrack.Count >= 3 && leftover.Count == 0) return true;
        if (candTrack.Count >= 2 && leftover.Count == 0 && !artistKnown) return true;
        return false;
    }

    public static string ExtractLetrasMusBrPlainLyrics(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return "";
        var m = LetrasLyricDivRegex.Match(html);
        if (!m.Success) return "";
        var body = m.Groups["body"].Value;
        body = HtmlBreakRegex.Replace(body, "\n");
        body = HtmlTagRegex.Replace(body, "");
        body = System.Net.WebUtility.HtmlDecode(body);
        var lines = body.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n')
            .Select(l => CollapseSpaces(l.Replace('\u00a0', ' ')));
        var text = string.Join("\n", lines).Trim();
        text = Regex.Replace(text, @"\n{3,}", "\n\n");
        try { text = LyricsTextCleaner.Clean(text); } catch { }
        return text.Trim();
    }

    public static async Task<LetrasMusBrPlainLyrics?> SearchBestLetrasMusBrPlainAsync(
        CleanedSearchSpec spec,
        CancellationToken ct)
    {
        var queries = BuildLetrasMusBrQueries(spec).ToList();
        var expandedTrack = Regex.Replace(Regex.Replace(spec.PrimaryTrack ?? "", @"\bpra\b", "para", RegexOptions.IgnoreCase), @"\bpro\b", "para o", RegexOptions.IgnoreCase).Trim();
        if (!string.IsNullOrWhiteSpace(expandedTrack) && !string.Equals(expandedTrack, spec.PrimaryTrack, StringComparison.OrdinalIgnoreCase))
        {
            queries.Insert(0, expandedTrack);
            if (HasChoirOrHymnalMarker(spec)) queries.Insert(0, expandedTrack + " Harpa Cristã");
        }
        else if (HasChoirOrHymnalMarker(spec) && !string.IsNullOrWhiteSpace(spec.PrimaryTrack))
            queries.Add(spec.PrimaryTrack + " Harpa Cristã");
        var tried = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int pageFetches = 0;

        foreach (var query in queries.Distinct(StringComparer.OrdinalIgnoreCase).Take(8))
        {
            ct.ThrowIfCancellationRequested();
            var docs = await QueryLetrasMusBrSearchAsync(query, ct);
            foreach (var doc in docs)
            {
                string type = doc.TryGetProperty("t", out var tProp) ? tProp.ToString() : "";
                if (type != "2") continue;
                string track = doc.TryGetProperty("txt", out var txtProp) ? txtProp.GetString() ?? "" : "";
                string artist = doc.TryGetProperty("art", out var artProp) ? artProp.GetString() ?? "" : "";
                string dns = doc.TryGetProperty("dns", out var dnsProp) ? dnsProp.GetString() ?? "" : "";
                string slug = doc.TryGetProperty("url", out var urlProp)
                    ? (urlProp.ValueKind == JsonValueKind.Number ? urlProp.GetRawText() : urlProp.GetString() ?? "")
                    : "";
                if (!LetrasSlugRegex.IsMatch(dns) || !LetrasSlugRegex.IsMatch(slug)) continue;
                if (!tried.Add(dns + "/" + slug)) continue;
                if (!IsLetrasMusBrCandidateVerified(track, artist, spec)) continue;

                if (pageFetches >= 3) return null;
                pageFetches++;
                var pageUrl = $"https://www.letras.mus.br/{dns}/{slug}/";
                var html = await FetchLetrasMusBrPageAsync(pageUrl, ct);
                var plain = ExtractLetrasMusBrPlainLyrics(html);
                int lineCount = plain.Split('\n').Count(l => l.Trim().Length > 0);
                if (lineCount < 4) continue;

                return new LetrasMusBrPlainLyrics(track.Trim(), artist.Trim(), plain, pageUrl, query);
            }
        }
        return null;
    }

    private static async Task<List<JsonElement>> QueryLetrasMusBrSearchAsync(string query, CancellationToken ct)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, "https://solr.sscdn.co/letras/m1/?q=" + Uri.EscapeDataString(query));
            req.Version = new Version(2, 0);
            using var resp = await LetrasHttp.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode) return new List<JsonElement>();
            var text = await resp.Content.ReadAsStringAsync(ct);
            int start = text.IndexOf('(');
            int end = text.LastIndexOf(')');
            if (start < 0 || end <= start) return new List<JsonElement>();
            using var doc = JsonDocument.Parse(text.Substring(start + 1, end - start - 1));
            if (!doc.RootElement.TryGetProperty("response", out var response) ||
                !response.TryGetProperty("docs", out var docs) ||
                docs.ValueKind != JsonValueKind.Array)
                return new List<JsonElement>();
            return docs.EnumerateArray().Select(e => e.Clone()).ToList();
        }
        catch (OperationCanceledException) { throw; }
        catch
        {
            return new List<JsonElement>();
        }
    }

    private static async Task<string> FetchLetrasMusBrPageAsync(string url, CancellationToken ct)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Version = new Version(2, 0);
            req.VersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            using var resp = await LetrasHttp.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode) return "";
            return await resp.Content.ReadAsStringAsync(ct);
        }
        catch (OperationCanceledException) { throw; }
        catch
        {
            return "";
        }
    }

    // ---------------------------------------------------------------------
    // Stage 3: Vocal-Reference Whisper-to-Plain-Lyrics + 12-Semitone Chroma Alignment
    // (Generic fallback for still-cover playbacks with verified plain lyrics and < 4 OCR cues)
    // ---------------------------------------------------------------------

    public sealed record WhisperTranscriptSegment(double StartSeconds, double EndSeconds, string Text);

    private static bool AreTokensFuzzyEqual(string a, string b)
    {
        if (string.Equals(a, b, StringComparison.Ordinal)) return true;
        if (a.Length < 4 || b.Length < 4) return false;
        if (Math.Abs(a.Length - b.Length) > 1) return false;
        if (a.Length >= 5 && b.Length >= 5 && a.AsSpan(0, 5).SequenceEqual(b.AsSpan(0, 5))) return true;

        int i = 0, j = 0, edits = 0;
        while (i < a.Length && j < b.Length)
        {
            if (a[i] == b[j]) { i++; j++; continue; }
            edits++;
            if (edits > 1) return false;
            if (a.Length > b.Length) i++;
            else if (b.Length > a.Length) j++;
            else { i++; j++; }
        }
        if (i < a.Length || j < b.Length) edits++;
        return edits <= 1;
    }

    private static (int StartLine, int LineCount, string CleanBlockText, double Confidence)? TryFuzzyMatchWhisperAroundHint(
        IReadOnlyList<string> cleanPlainLines,
        string whisperText,
        int hintLineIndex)
    {
        var wTokens = NormalizeForOverlap(whisperText)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 2)
            .ToArray();
        if (wTokens.Length < 3) return null;
        var wDistinctive = wTokens.Where(t => t.Length >= 3 && !StopWords.Contains(t)).ToArray();
        if (wDistinctive.Length < 2) return null;

        int minStart = Math.Max(0, hintLineIndex - 2);
        int maxStart = Math.Min(cleanPlainLines.Count - 1, hintLineIndex + 12);
        (int StartLine, int LineCount, string CleanBlockText, double Confidence)? best = null;

        for (int start = minStart; start <= maxStart; start++)
        {
            for (int count = 1; count <= 2 && start + count <= cleanPlainLines.Count; count++)
            {
                var blockText = count == 1
                    ? cleanPlainLines[start].Trim()
                    : cleanPlainLines[start].Trim() + "\n" + cleanPlainLines[start + 1].Trim();
                var lTokens = NormalizeForOverlap(blockText)
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Where(t => t.Length >= 2)
                    .ToArray();
                if (lTokens.Length < 2) continue;

                int matchedW = 0;
                int matchedDistinctive = 0;
                foreach (var wt in wTokens)
                {
                    if (lTokens.Any(lt => AreTokensFuzzyEqual(wt, lt)))
                    {
                        matchedW++;
                        if (wt.Length >= 3 && !StopWords.Contains(wt)) matchedDistinctive++;
                    }
                }
                if (matchedDistinctive < 2) continue;

                int matchedL = lTokens.Count(lt => wTokens.Any(wt => AreTokensFuzzyEqual(wt, lt)));
                double prec = (double)matchedW / wTokens.Length;
                double rec = (double)matchedL / lTokens.Length;
                double f1 = (prec + rec) > 0 ? (2.0 * prec * rec) / (prec + rec) : 0;
                if (f1 < 0.54) continue;

                double continuity = (start >= hintLineIndex && start <= hintLineIndex + 4) ? 0.04 : 0.0;
                double conf = Math.Min(0.95, f1 + continuity);
                if (best is null || conf > best.Value.Confidence)
                    best = (start, count, blockText, conf);
            }
        }
        return best;
    }

    public static List<LyricCue> AlignWhisperSegmentsToPlainLyrics(
        IReadOnlyList<WhisperTranscriptSegment> whisperSegments,
        IReadOnlyList<string> cleanPlainLines,
        double leadSeconds = 0.0)
    {
        var result = new List<LyricCue>();
        if (whisperSegments is null || whisperSegments.Count == 0 || cleanPlainLines is null || cleanPlainLines.Count < 2)
            return result;

        var ordered = whisperSegments
            .Where(s => s is not null && double.IsFinite(s.StartSeconds) && s.StartSeconds >= 0 && !string.IsNullOrWhiteSpace(s.Text))
            .OrderBy(s => s.StartSeconds)
            .ToList();
        if (ordered.Count == 0) return result;

        int hintLine = 0;
        int lastEmittedStartLine = -1;
        double lastEmittedSec = -10.0;
        string lastEmittedNormText = "";

        for (int i = 0; i < ordered.Count; i++)
        {
            var seg = ordered[i];
            int matchedStart = -1;
            int matchedCount = 0;
            string matchedCleanBlock = "";
            bool consumedNext = false;

            var direct = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
                cleanPlainLines, seg.Text, hintLineIndex: hintLine, maxBlockLines: 1);
            if (direct is not null && direct.Confidence >= 0.60)
            {
                matchedStart = direct.StartLine;
                matchedCount = direct.LineCount;
                matchedCleanBlock = direct.CleanBlockText;
            }

            if (matchedStart < 0 && i + 1 < ordered.Count)
            {
                var next = ordered[i + 1];
                double gap = next.StartSeconds - Math.Max(seg.StartSeconds, seg.EndSeconds);
                double span = Math.Max(next.EndSeconds, next.StartSeconds) - seg.StartSeconds;
                if (gap <= 2.5 && span <= 12.0)
                {
                    var combined = seg.Text.Trim() + " " + next.Text.Trim();
                    var combMatch = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
                        cleanPlainLines, combined, hintLineIndex: hintLine, maxBlockLines: 1);
                    if (combMatch is not null && combMatch.Confidence >= 0.62)
                    {
                        matchedStart = combMatch.StartLine;
                        matchedCount = combMatch.LineCount;
                        matchedCleanBlock = combMatch.CleanBlockText;
                        consumedNext = true;
                    }
                }
            }

            if (matchedStart < 0)
            {
                var fuzzy = TryFuzzyMatchWhisperAroundHint(cleanPlainLines, seg.Text, hintLine);
                if (fuzzy is not null)
                {
                    matchedStart = fuzzy.Value.StartLine;
                    matchedCount = fuzzy.Value.LineCount;
                    matchedCleanBlock = fuzzy.Value.CleanBlockText;
                }
            }

            if (matchedStart < 0 || string.IsNullOrWhiteSpace(matchedCleanBlock))
                continue;

            var normBlock = NormalizeForOverlap(matchedCleanBlock);
            if (matchedStart == lastEmittedStartLine || normBlock == lastEmittedNormText)
            {
                if (consumedNext) i++;
                continue;
            }

            if (lastEmittedStartLine >= 0 && matchedStart < lastEmittedStartLine &&
                (lastEmittedStartLine - matchedStart) <= 2 &&
                (seg.StartSeconds - lastEmittedSec) < 8.0)
            {
                if (consumedNext) i++;
                continue;
            }

            double cueSec = Math.Max(0, Math.Round(seg.StartSeconds - leadSeconds, 3));
            if (cueSec <= lastEmittedSec + 0.4)
                cueSec = Math.Round(lastEmittedSec + 0.5, 3);

            result.Add(new LyricCue
            {
                Seconds = cueSec,
                Text = matchedCleanBlock,
                NeedsReview = false,
                IsManual = false
            });

            lastEmittedStartLine = matchedStart;
            lastEmittedNormText = normBlock;
            lastEmittedSec = cueSec;
            hintLine = Math.Min(cleanPlainLines.Count - 1, matchedStart + Math.Max(1, matchedCount));
            if (consumedNext) i++;
        }

        return result;
    }

    public static async Task<(List<LyricCue> Cues, string Detail)> RunVocalWhisperAndChromaAlignmentAsync(
        string ytDlpPath,
        string ffmpegPath,
        string videoId,
        CleanedSearchSpec spec,
        string[] cleanPlainLines,
        string? localOfflinePath,
        Func<string, CancellationToken, Task<IReadOnlyList<WhisperTranscriptSegment>>> transcribeWavAsync,
        CancellationToken ct,
        string? existingPlaybackWavPath = null)
    {
        var empty = new List<LyricCue>();
        if (cleanPlainLines is null || cleanPlainLines.Length < 4 || transcribeWavAsync is null)
            return (empty, "invalid_inputs");

        var tempDir = Path.Combine(Path.GetTempPath(), "lyravoxen-vocalwhisper-" + videoId + "-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(tempDir);
        try
        {
            string? pbWav = !string.IsNullOrWhiteSpace(existingPlaybackWavPath) && File.Exists(existingPlaybackWavPath)
                ? existingPlaybackWavPath
                : null;
            if (pbWav is null && !string.IsNullOrWhiteSpace(localOfflinePath) && File.Exists(localOfflinePath))
            {
                var localWav = Path.Combine(tempDir, "playback_16k.wav");
                if (await ExtractLocalAudioToWavAsync(ffmpegPath, localOfflinePath, localWav, ct, sampleRate: 16000))
                    pbWav = localWav;
            }
            pbWav ??= await DownloadAudioToWavAsync(
                ytDlpPath, ffmpegPath, $"https://www.youtube.com/watch?v={videoId}", Path.Combine(tempDir, "pb"), ct, sampleRate: 16000, preferSmall: true);
            if (pbWav is null || !File.Exists(pbWav))
                return (empty, "playback_wav_unavailable");

            // First try Whisper directly on the exact playback WAV when it already carries vocal/backing-vocal energy.
            // This avoids redundant ytsearch1 downloads (and HTTP 416 errors) for vocal videos, hymns, and backing-vocal playbacks!
            if (HasSubstantialVocalBandEnergy(pbWav))
            {
                var directSegs = await transcribeWavAsync(pbWav, ct);
                var directCues = AlignWhisperSegmentsToPlainLyrics(directSegs, cleanPlainLines, leadSeconds: 0.10);
                if (directCues.Count >= 4)
                {
                    if (directCues.Count < cleanPlainLines.Length)
                    {
                        var harmonicBase = AlignPlainLyricsByHarmonicEnergyStructure(pbWav, cleanPlainLines, 0, ct);
                        var merged = MergeWhisperAnchorsIntoHarmonicCues(harmonicBase, directCues, cleanPlainLines);
                        if (merged.Count >= 4)
                            return (merged, $"direct_pb_whisper_merged(w={directSegs.Count},anchors={directCues.Count},total={merged.Count})");
                    }
                    return (directCues, $"direct_pb_whisper(w={directSegs.Count},cues={directCues.Count})");
                }
            }

            string? refWav = null;
            foreach (var vq in spec.VocalReferenceQueries.Take(1))
            {
                refWav = await DownloadAudioToWavAsync(
                    ytDlpPath, ffmpegPath, $"ytsearch1:{vq}", Path.Combine(tempDir, "ref_" + Guid.NewGuid().ToString("N")[..4]), ct, sampleRate: 16000);
                if (refWav is not null && File.Exists(refWav)) break;
            }
            if (refWav is null || !File.Exists(refWav))
                return (empty, "vocal_ref_wav_unavailable");

            var whisperSegments = await transcribeWavAsync(refWav, ct);
            var refCues = AlignWhisperSegmentsToPlainLyrics(whisperSegments, cleanPlainLines, leadSeconds: 0.10);
            if (refCues.Count < 4)
                return (empty, $"whisper_low_match(w={whisperSegments.Count},ref={refCues.Count})");

            var refFrames = ExtractTemporalChromaFramesFromWav16Pcm(refWav, 0.25, ct);
            var pbFrames = ExtractTemporalChromaFramesFromWav16Pcm(pbWav, 0.25, ct);
            if (refFrames.Count < 20 || pbFrames.Count < 20)
                return (empty, "chroma_frames_short");

            var segments = new List<VocalReferenceSegment>(refCues.Count);
            for (int i = 0; i < refCues.Count; i++)
            {
                double start = refCues[i].Seconds;
                double end = i + 1 < refCues.Count ? Math.Max(start + 1.5, refCues[i + 1].Seconds) : start + 4.0;
                segments.Add(new VocalReferenceSegment($"w{i}", $"wo{i}", start, Math.Min(end, start + 10.0)));
            }

            var aligned = PlaybackReferenceAlignmentService.AlignSegments(
                refFrames, pbFrames, segments, minimumSimilarity: 0.65, minimumMargin: 0.03, cancellationToken: ct);

            double refDur = refFrames[^1].EndSeconds;
            double pbDur = pbFrames[^1].EndSeconds;
            if ((!aligned.IsComparable || aligned.Map is null) && Math.Abs(refDur - pbDur) <= 12.0)
            {
                aligned = PlaybackReferenceAlignmentService.AlignSegments(
                    refFrames, pbFrames, segments, minimumSimilarity: 0.58, minimumMargin: 0.02, cancellationToken: ct);
            }

            if (!aligned.IsComparable || aligned.Map is null)
                return (empty, $"chroma_not_comparable(w={whisperSegments.Count},ref={refCues.Count},matched={aligned.Segments.Count(s => s.IsComparable)},reason={aligned.ReasonCode})");

            var mapped = new List<LyricCue>(refCues.Count);
            double lastSec = -1.0;
            for (int i = 0; i < refCues.Count; i++)
            {
                if (!PlaybackReferenceMapper.TryMapPlaybackSeconds(aligned.Map, refCues[i].Seconds, out var mappedSec) ||
                    !double.IsFinite(mappedSec) || mappedSec < 0) continue;
                double sec = Math.Max(0, Math.Round(mappedSec, 3));
                if (sec <= lastSec + 0.35) sec = Math.Round(lastSec + 0.45, 3);
                mapped.Add(new LyricCue
                {
                    Seconds = sec,
                    Text = refCues[i].Text.Trim(),
                    NeedsReview = false,
                    IsManual = false
                });
                lastSec = sec;
            }

            if (mapped.Count < 4)
                return (empty, $"chroma_mapped_short(mapped={mapped.Count})");

            return (mapped, $"vocal_whisper_12st(w={whisperSegments.Count},ref={refCues.Count},matched={aligned.Segments.Count(s => s.IsComparable)},anchors={aligned.Map.Anchors.Count})");
        }
        finally
        {
            try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
        }
    }

    // ---------------------------------------------------------------------
    // Stage 3: YouTube Subtitle / Auto-Caption (.vtt) Fallback
    // (Used only when BOTH LRCLIB and Letras.mus.br return no verified lyrics)
    // ---------------------------------------------------------------------

    private static readonly Regex VttTimestampLineRegex = new(
        @"(?:(?<h1>\d{1,2}):)?(?<m1>\d{2}):(?<s1>\d{2})\.(?<ms1>\d{3})\s*-->\s*(?:(?<h2>\d{1,2}):)?(?<m2>\d{2}):(?<s2>\d{2})\.(?<ms2>\d{3})",
        RegexOptions.CultureInvariant);

    private static readonly Regex VttInlineTagRegex = new(
        @"<[^>]+>",
        RegexOptions.CultureInvariant);

    private static readonly Regex VttBracketNoiseRegex = new(
        @"[\[\(]\s*(?:m[uú]sica|aplausos|risos|som|music|applause|laughter|instrumental|cantando|sil[eê]ncio)\s*[\]\)]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex VttSpamLineRegex = new(
        @"\b(?:inscreva\-?se|se\s+inscreva|deixe\s+(?:o\s+|seu\s+)?like|ativ[ea]\s+o\s+sininho|compartilhe|redes\s+sociais|obrigado\s+por\s+assistir|nosso\s+canal|play\s*back|karaok[eê])\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static List<LyricCue> ParseWebVttToCleanCues(string? vttContent)
    {
        var cues = new List<LyricCue>();
        if (string.IsNullOrWhiteSpace(vttContent)) return cues;

        var blocks = Regex.Split(vttContent.Replace("\r\n", "\n").Replace('\r', '\n'), @"\n\s*\n");
        var recentNormLines = new Queue<(double Sec, string Norm)>();
        double lastEmittedSec = -10.0;

        foreach (var rawBlock in blocks)
        {
            var lines = rawBlock.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();
            if (lines.Length < 2) continue;

            int tsIdx = -1;
            Match? tsMatch = null;
            for (int i = 0; i < Math.Min(2, lines.Length); i++)
            {
                var m = VttTimestampLineRegex.Match(lines[i]);
                if (m.Success) { tsIdx = i; tsMatch = m; break; }
            }
            if (tsIdx < 0 || tsMatch is null) continue;

            int h1 = tsMatch.Groups["h1"].Success ? int.Parse(tsMatch.Groups["h1"].Value, CultureInfo.InvariantCulture) : 0;
            int m1 = int.Parse(tsMatch.Groups["m1"].Value, CultureInfo.InvariantCulture);
            int s1 = int.Parse(tsMatch.Groups["s1"].Value, CultureInfo.InvariantCulture);
            int ms1 = int.Parse(tsMatch.Groups["ms1"].Value, CultureInfo.InvariantCulture);
            double startSec = h1 * 3600.0 + m1 * 60.0 + s1 + ms1 / 1000.0;
            if (!double.IsFinite(startSec) || startSec < 0) continue;

            while (recentNormLines.Count > 0 && (startSec - recentNormLines.Peek().Sec) > 8.0)
                recentNormLines.Dequeue();

            var freshLines = new List<string>();
            for (int i = tsIdx + 1; i < lines.Length; i++)
            {
                var cleaned = VttInlineTagRegex.Replace(lines[i], "");
                cleaned = System.Net.WebUtility.HtmlDecode(cleaned);
                cleaned = VttBracketNoiseRegex.Replace(cleaned, " ");
                cleaned = cleaned.Replace("♪", " ").Replace("♫", " ").Replace('\u00a0', ' ');
                cleaned = CollapseSpaces(cleaned).Trim(' ', '-', '–', '—', '•', '·');
                if (cleaned.Length < 3) continue;
                if (VttSpamLineRegex.IsMatch(cleaned)) continue;

                var norm = NormalizeForOverlap(cleaned);
                if (norm.Length < 3) continue;

                bool isRollingDup = recentNormLines.Any(r =>
                    r.Norm == norm ||
                    (norm.Length >= 6 && r.Norm.Contains(norm, StringComparison.Ordinal)) ||
                    (r.Norm.Length >= 6 && norm.StartsWith(r.Norm, StringComparison.Ordinal) && (startSec - r.Sec) <= 2.5));
                if (isRollingDup) continue;

                freshLines.Add(cleaned);
                recentNormLines.Enqueue((startSec, norm));
            }

            if (freshLines.Count == 0) continue;

            var text = string.Join("\n", freshLines.Take(2));
            double cueSec = Math.Round(startSec, 3);
            if (cueSec <= lastEmittedSec + 0.4)
                cueSec = Math.Round(lastEmittedSec + 0.5, 3);

            cues.Add(new LyricCue
            {
                Seconds = cueSec,
                Text = text,
                NeedsReview = false,
                IsManual = false
            });
            lastEmittedSec = cueSec;
        }

        return cues;
    }

    public sealed record YouTubeOEmbedMetadata(string Title, string AuthorName);

    public static async Task<YouTubeOEmbedMetadata?> FetchYouTubeOEmbedAsync(string videoId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return null;
        try
        {
            var url = $"https://www.youtube.com/oembed?url=https://www.youtube.com/watch?v={Uri.EscapeDataString(videoId)}&format=json";
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            using var resp = await Http.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode) return null;
            var json = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            string title = doc.RootElement.TryGetProperty("title", out var tp) ? (tp.GetString() ?? "").Trim() : "";
            string author = doc.RootElement.TryGetProperty("author_name", out var ap) ? (ap.GetString() ?? "").Trim() : "";
            if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(author)) return null;
            return new YouTubeOEmbedMetadata(title, author);
        }
        catch (OperationCanceledException) { throw; }
        catch { return null; }
    }

    /// <summary>
    /// Prefers live YouTube oEmbed title/author when cached metadata is empty or
    /// when the cached artist has zero token overlap with the live YouTube title/channel.
    /// </summary>
    public static (string Title, string Artist) ResolveEffectiveTitleAndArtist(
        string? cachedTrack,
        string? cachedArtist,
        YouTubeOEmbedMetadata? oEmbed)
    {
        string effTitle = (cachedTrack ?? "").Trim();
        string effArtist = (cachedArtist ?? "").Trim();
        if (oEmbed is null || string.IsNullOrWhiteSpace(oEmbed.Title))
            return (effTitle, effArtist);

        if (string.IsNullOrWhiteSpace(effTitle))
            return (oEmbed.Title, string.IsNullOrWhiteSpace(effArtist) ? oEmbed.AuthorName : effArtist);

        var oEmbedRef = SignificantTokens(oEmbed.Title + " " + oEmbed.AuthorName);
        var cachedArtistTokens = SignificantTokens(effArtist);
        bool artistConflictsWithYouTube = cachedArtistTokens.Count > 0 &&
            oEmbedRef.Count > 0 &&
            !cachedArtistTokens.Any(oEmbedRef.Contains);
        if (artistConflictsWithYouTube || string.IsNullOrWhiteSpace(effArtist))
            return (oEmbed.Title, oEmbed.AuthorName);

        return (effTitle, effArtist);
    }

    public static List<LyricCue> ParseYouTubeTimedTextXmlToCleanCues(string? xmlContent)
    {
        var cues = new List<LyricCue>();
        if (string.IsNullOrWhiteSpace(xmlContent)) return cues;
        try
        {
            var doc = XDocument.Parse(xmlContent);
            var root = doc.Root;
            if (root is null) return cues;

            var rawEntries = new List<(double StartSec, string Text)>();
            foreach (var p in root.Descendants("p"))
            {
                var tAttr = p.Attribute("t")?.Value;
                if (!double.TryParse(tAttr, NumberStyles.Float, CultureInfo.InvariantCulture, out var tMs)) continue;
                var sNodes = p.Elements("s").ToList();
                var raw = sNodes.Count > 0 ? string.Concat(sNodes.Select(s => s.Value)) : p.Value;
                rawEntries.Add((tMs / 1000.0, raw));
            }
            if (rawEntries.Count == 0)
            {
                foreach (var t in root.Descendants("text"))
                {
                    var sAttr = t.Attribute("start")?.Value;
                    if (!double.TryParse(sAttr, NumberStyles.Float, CultureInfo.InvariantCulture, out var startSec)) continue;
                    rawEntries.Add((startSec, t.Value));
                }
            }

            var recentNormLines = new Queue<(double Seconds, string Norm)>();
            double lastEmittedSec = -10;
            foreach (var (startSec, rawText) in rawEntries.OrderBy(e => e.StartSec))
            {
                if (!double.IsFinite(startSec) || startSec < 0) continue;
                while (recentNormLines.Count > 0 && startSec - recentNormLines.Peek().Seconds > 8.0)
                    recentNormLines.Dequeue();

                var decoded = WebUtility.HtmlDecode(rawText ?? "").Replace("\r\n", "\n").Replace('\r', '\n');
                var freshLines = new List<string>();
                foreach (var rawLine in decoded.Split('\n'))
                {
                    var cleaned = VttInlineTagRegex.Replace(rawLine, "");
                    cleaned = VttBracketNoiseRegex.Replace(cleaned, " ");
                    cleaned = cleaned.Replace("♪", " ").Replace("♫", " ");
                    cleaned = CollapseSpaces(cleaned).Trim(' ', '-', '–', '—', '>', '»', '|');
                    if (cleaned.Length < 4 || VttSpamLineRegex.IsMatch(cleaned)) continue;
                    if (cleaned.Count(char.IsLetter) < 3) continue;
                    var norm = NormalizeForOverlap(cleaned);
                    if (norm.Length < 4) continue;
                    bool isDup = recentNormLines.Any(r => r.Norm == norm ||
                        (norm.Length >= 8 && r.Norm.Contains(norm, StringComparison.Ordinal)) ||
                        (r.Norm.Length >= 8 && norm.Contains(r.Norm, StringComparison.Ordinal)));
                    if (isDup) continue;
                    freshLines.Add(cleaned);
                    recentNormLines.Enqueue((startSec, norm));
                }
                if (freshLines.Count == 0) continue;
                var text = string.Join("\n", freshLines.Take(2));
                double cueSec = Math.Round(startSec, 3);
                if (cueSec <= lastEmittedSec + 0.4) cueSec = Math.Round(lastEmittedSec + 0.5, 3);
                cues.Add(new LyricCue { Seconds = cueSec, Text = text, NeedsReview = false, IsManual = false });
                lastEmittedSec = cueSec;
            }
        }
        catch { }
        return cues;
    }

    public static async Task<(List<LyricCue> Cues, string Detail)> FetchYouTubeCaptionsDirectAsync(
        string videoId,
        CancellationToken ct)
    {
        var empty = new List<LyricCue>();
        if (string.IsNullOrWhiteSpace(videoId)) return (empty, "empty_video_id");
        try
        {
            var payload = JsonSerializer.Serialize(new
            {
                context = new
                {
                    client = new
                    {
                        clientName = "ANDROID",
                        clientVersion = "20.10.38",
                        hl = "pt",
                        gl = "BR"
                    }
                },
                videoId
            });
            using var req = new HttpRequestMessage(HttpMethod.Post, "https://www.youtube.com/youtubei/v1/player?prettyPrint=false")
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            };
            req.Headers.TryAddWithoutValidation("User-Agent", "com.google.android.youtube/20.10.38 (Linux; U; Android 14)");
            using var resp = await Http.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode) return (empty, $"innertube_http_{(int)resp.StatusCode}");
            var json = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("captions", out var capObj) ||
                !capObj.TryGetProperty("playerCaptionsTracklistRenderer", out var renderer) ||
                !renderer.TryGetProperty("captionTracks", out var tracksEl) ||
                tracksEl.ValueKind != JsonValueKind.Array)
                return (empty, "innertube_no_caption_tracks");

            string? bestUrl = null;
            string bestLang = "";
            int bestRank = -1;
            foreach (var tr in tracksEl.EnumerateArray())
            {
                var lang = tr.TryGetProperty("languageCode", out var lp) ? lp.GetString() ?? "" : "";
                var kind = tr.TryGetProperty("kind", out var kp) ? kp.GetString() ?? "" : "";
                var baseUrl = tr.TryGetProperty("baseUrl", out var up) ? up.GetString() ?? "" : "";
                if (string.IsNullOrWhiteSpace(baseUrl)) continue;
                if (!lang.StartsWith("pt", StringComparison.OrdinalIgnoreCase)) continue;
                int rank = (lang.Equals("pt-BR", StringComparison.OrdinalIgnoreCase) ? 2 : 1) + (kind == "asr" ? 0 : 4);
                if (rank > bestRank) { bestRank = rank; bestUrl = baseUrl; bestLang = lang + (kind == "asr" ? ":asr" : ""); }
            }
            if (string.IsNullOrWhiteSpace(bestUrl)) return (empty, "innertube_no_pt_track");

            using var capReq = new HttpRequestMessage(HttpMethod.Get, bestUrl);
            capReq.Headers.TryAddWithoutValidation("User-Agent", "com.google.android.youtube/20.10.38 (Linux; U; Android 14)");
            using var capResp = await Http.SendAsync(capReq, ct);
            if (!capResp.IsSuccessStatusCode) return (empty, $"timedtext_http_{(int)capResp.StatusCode}");
            var body = await capResp.Content.ReadAsStringAsync(ct);
            var cues = body.TrimStart().StartsWith("<", StringComparison.Ordinal)
                ? ParseYouTubeTimedTextXmlToCleanCues(body)
                : ParseWebVttToCleanCues(body);
            if (cues.Count < 4) return (empty, $"innertube_too_few(cues={cues.Count})");
            return (cues, $"yt_captions_direct(lang={bestLang},cues={cues.Count})");
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex) { return (empty, $"innertube_err({ex.GetType().Name})"); }
    }

    public static async Task<(List<LyricCue> Cues, string Detail)> RunYouTubeCaptionsFallbackAsync(
        string ytDlpPath,
        string videoId,
        CancellationToken ct)
    {
        var empty = new List<LyricCue>();
        if (string.IsNullOrWhiteSpace(videoId)) return (empty, "empty_video_id");
        var direct = await FetchYouTubeCaptionsDirectAsync(videoId, ct);
        if (direct.Cues.Count >= 4) return direct;
        if (string.IsNullOrWhiteSpace(ytDlpPath) || !File.Exists(ytDlpPath))
            return (empty, direct.Detail);

        var tempDir = Path.Combine(Path.GetTempPath(), "lyravoxen-ytcaps-" + videoId + "-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(tempDir);
        try
        {
            var outTemplate = Path.Combine(tempDir, "subs.%(ext)s");
            var args = new List<string>();
            AddStandardYtDlpArgs(args, ytDlpPath);
            args.Add("--skip-download");
            args.Add("--write-sub");
            args.Add("--write-auto-sub");
            args.Add("--sub-lang");
            args.Add("pt,pt-BR");
            args.Add("--sub-format");
            args.Add("vtt");
            args.Add("--output");
            args.Add(outTemplate);
            args.Add($"https://www.youtube.com/watch?v={videoId}");

            var (ok, _, _) = await RunProcessBelowNormalAsync(ytDlpPath, args, TimeSpan.FromSeconds(25), ct);
            var vttFiles = Directory.GetFiles(tempDir, "*.vtt")
                .OrderByDescending(f => new FileInfo(f).Length)
                .ToArray();
            if (vttFiles.Length == 0)
                return (empty, ok ? "no_pt_captions" : "yt_captions_fetch_failed");

            var vttContent = await File.ReadAllTextAsync(vttFiles[0], ct);
            var cues = ParseWebVttToCleanCues(vttContent);
            if (cues.Count < 4)
                return (empty, $"yt_captions_too_few(cues={cues.Count})");

            return (cues, $"yt_captions(file={Path.GetFileName(vttFiles[0])},cues={cues.Count})");
        }
        finally
        {
            try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
        }
    }

    // ---------------------------------------------------------------------
    // Stage 4: Pure-Instrumental Harmonic + Energy Structure Fallback
    // (When a static-cover playback has plain lyrics but no timed cues,
    //  no on-screen lyrics, and no vocal reference / alignment match.)
    // ---------------------------------------------------------------------

    public static bool HasSubstantialVocalBandEnergy(string? wavPath)
    {
        if (string.IsNullOrWhiteSpace(wavPath) || !File.Exists(wavPath)) return false;
        try
        {
            var bytes = File.ReadAllBytes(wavPath);
            if (bytes.Length < 44) return false;
            int sr = 16000, ch = 1, bits = 16, dataOff = -1, dataLen = 0, p = 12;
            while (p + 8 <= bytes.Length)
            {
                string id = Encoding.ASCII.GetString(bytes, p, 4);
                int len = BitConverter.ToInt32(bytes, p + 4);
                if (len < 0 || p + 8 + len > bytes.Length) break;
                if (id == "fmt " && len >= 16)
                {
                    ch = BitConverter.ToInt16(bytes, p + 10);
                    sr = BitConverter.ToInt32(bytes, p + 12);
                    bits = BitConverter.ToInt16(bytes, p + 22);
                }
                else if (id == "data") { dataOff = p + 8; dataLen = len; break; }
                p += 8 + len + (len & 1);
            }
            if (dataOff < 0 || bits != 16 || sr <= 0 || ch < 1) return false;
            int frameBytes = ch * 2;
            int totalSamples = Math.Min(dataLen / frameBytes, sr * 45);
            if (totalSamples < sr * 2) return false;
            double rcHp = 1.0 / (2.0 * Math.PI * 300.0), dt = 1.0 / sr, alphaHp = rcHp / (rcHp + dt);
            double rcLp = 1.0 / (2.0 * Math.PI * 3400.0), alphaLp = dt / (rcLp + dt);
            double hpPrevIn = 0, hpPrevOut = 0, lpPrevOut = 0, totalSq = 0, vocSq = 0;
            for (int i = 0; i < totalSamples; i++)
            {
                double v = BitConverter.ToInt16(bytes, dataOff + i * frameBytes) / 32768.0;
                totalSq += v * v;
                double hp = alphaHp * (hpPrevOut + v - hpPrevIn);
                hpPrevIn = v; hpPrevOut = hp;
                double bp = lpPrevOut + alphaLp * (hp - lpPrevOut);
                lpPrevOut = bp;
                vocSq += bp * bp;
            }
            if (totalSq < 1e-6) return false;
            return (vocSq / totalSq) >= 0.14;
        }
        catch { return false; }
    }

    public static List<LyricCue> MergeWhisperAnchorsIntoHarmonicCues(
        IReadOnlyList<LyricCue> harmonicBase,
        IReadOnlyList<LyricCue> whisperAnchors,
        IReadOnlyList<string> plainLines)
    {
        if (harmonicBase is null || harmonicBase.Count == 0) return whisperAnchors?.ToList() ?? new List<LyricCue>();
        if (whisperAnchors is null || whisperAnchors.Count == 0) return harmonicBase.ToList();

        var result = harmonicBase.Select(c => new LyricCue
        {
            Seconds = c.Seconds,
            Text = c.Text,
            NeedsReview = false,
            IsManual = false
        }).ToList();

        // Map whisper anchors by normalized text in forward order
        var anchorMap = new List<(int LineIdx, double Sec)>();
        int searchFrom = 0;
        foreach (var anc in whisperAnchors.OrderBy(a => a.Seconds))
        {
            var ancNorm = LiveAutoProjectionEngine.NormalizeAsciiUpper(anc.Text);
            if (string.IsNullOrEmpty(ancNorm)) continue;
            for (int i = searchFrom; i < result.Count; i++)
            {
                if (LiveAutoProjectionEngine.NormalizeAsciiUpper(result[i].Text) == ancNorm)
                {
                    anchorMap.Add((i, anc.Seconds));
                    searchFrom = i + 1;
                    break;
                }
            }
        }
        if (anchorMap.Count == 0) return result;

        // Piecewise linear warp of harmonic cues through the real Whisper anchors
        for (int a = 0; a < anchorMap.Count; a++)
            result[anchorMap[a].LineIdx].Seconds = Math.Round(Math.Max(0, anchorMap[a].Sec), 3);

        // Extrapolate before first anchor
        var first = anchorMap[0];
        if (first.LineIdx > 0)
        {
            double oldFirst = harmonicBase[first.LineIdx].Seconds;
            double shift = first.Sec - oldFirst;
            for (int i = 0; i < first.LineIdx; i++)
                result[i].Seconds = Math.Round(Math.Max(0, harmonicBase[i].Seconds + shift), 3);
        }

        // Interpolate between consecutive anchors
        for (int a = 0; a + 1 < anchorMap.Count; a++)
        {
            var (i1, t1) = anchorMap[a];
            var (i2, t2) = anchorMap[a + 1];
            if (i2 <= i1 + 1) continue;
            double oldSpan = Math.Max(0.5, harmonicBase[i2].Seconds - harmonicBase[i1].Seconds);
            double newSpan = Math.Max(0.5, t2 - t1);
            for (int i = i1 + 1; i < i2; i++)
            {
                double frac = Math.Clamp((harmonicBase[i].Seconds - harmonicBase[i1].Seconds) / oldSpan, 0, 1);
                result[i].Seconds = Math.Round(t1 + frac * newSpan, 3);
            }
        }

        // Extrapolate after last anchor preserving harmonic spacing
        var last = anchorMap[^1];
        if (last.LineIdx < result.Count - 1)
        {
            double shift = last.Sec - harmonicBase[last.LineIdx].Seconds;
            for (int i = last.LineIdx + 1; i < result.Count; i++)
                result[i].Seconds = Math.Round(Math.Max(0, harmonicBase[i].Seconds + shift), 3);
        }

        // Enforce monotonic spacing
        for (int i = 1; i < result.Count; i++)
        {
            if (result[i].Seconds < result[i - 1].Seconds + 0.40)
                result[i].Seconds = Math.Round(result[i - 1].Seconds + 0.40, 3);
        }
        return result;
    }

    public static List<LyricCue> AlignPlainLyricsByHarmonicEnergyEnvelope(
        IReadOnlyList<double> rmsEnergy,
        IReadOnlyList<double[]>? chromaFrames,
        double hopSeconds,
        double totalDurationSeconds,
        IReadOnlyList<string> plainLines,
        IReadOnlyList<double>? vocalBandEnergy = null,
        IReadOnlyList<double>? vocalFlux = null)
    {
        var result = new List<LyricCue>();
        if (plainLines is null || plainLines.Count == 0) return result;
        var cleanLines = plainLines.Select(l => (l ?? "").Trim()).Where(l => l.Length > 0).ToArray();
        if (cleanLines.Length == 0) return result;

        double hop = hopSeconds > 0.05 ? hopSeconds : 0.25;
        int nFrames = rmsEnergy?.Count ?? 0;
        double duration = totalDurationSeconds > 10 ? totalDurationSeconds : nFrames * hop;
        if (!double.IsFinite(duration) || duration < 10.0)
            duration = Math.Max(30.0, cleanLines.Length * 4.0);

        double introEnd = nFrames < 24
            ? Math.Clamp(duration * 0.025, 1.5, 5.0)
            : Math.Clamp(duration * 0.06, 3.0, Math.Min(22.0, duration * 0.22));
        double outroStart = Math.Clamp(duration * 0.94, introEnd + 10.0, Math.Max(introEnd + 10.0, duration - 2.5));
        var noveltyPeaks = new List<double>();

        if (nFrames >= 24)
        {
            // 1. Smooth RMS energy (moving average over ~1.5s) to locate intro end & outro start.
            int smoothWin = Math.Max(1, (int)Math.Round(1.5 / hop));
            var smooth = new double[nFrames];
            for (int i = 0; i < nFrames; i++)
            {
                int a = Math.Max(0, i - smoothWin / 2);
                int b = Math.Min(nFrames - 1, i + smoothWin / 2);
                double sum = 0;
                for (int k = a; k <= b; k++) sum += Math.Max(0, rmsEnergy![k]);
                smooth[i] = sum / (b - a + 1);
            }

            var sorted = smooth.OrderBy(v => v).ToArray();
            double p85 = sorted[(int)Math.Clamp(sorted.Length * 0.85, 0, sorted.Length - 1)];
            double activeThresh = p85 * 0.25;
            double outroThresh = p85 * 0.18;
            int minSustain = Math.Max(2, (int)Math.Round(1.5 / hop));

            if (p85 > 1e-6)
            {
                // 1A. Immediate vocal / opening declamation detection (0.4s .. 5.0s) using vocal-band (300-3400Hz) energy.
                bool foundImmediateVocal = false;
                if (vocalBandEnergy is not null && vocalBandEnergy.Count == nFrames)
                {
                    var vSorted = vocalBandEnergy.OrderBy(v => v).ToArray();
                    double vP85 = vSorted[(int)Math.Clamp(vSorted.Length * 0.85, 0, vSorted.Length - 1)];
                    double vFloor = vSorted[(int)Math.Clamp(vSorted.Length * 0.10, 0, vSorted.Length - 1)];
                    double vThresh = Math.Max(vP85 * 0.30, vFloor * 3.0);
                    int earlyStartIdx = Math.Max(1, (int)Math.Round(0.4 / hop));
                    int earlyEndIdx = Math.Min(nFrames - 1, (int)Math.Round(5.0 / hop));
                    int vSustain = Math.Max(2, (int)Math.Round(0.8 / hop));
                    int vRun = 0;
                    if (vP85 > 1e-6)
                    {
                        for (int i = earlyStartIdx; i <= earlyEndIdx; i++)
                        {
                            if (vocalBandEnergy[i] >= vThresh)
                            {
                                vRun++;
                                if (vRun >= vSustain)
                                {
                                    introEnd = Math.Clamp((i - vSustain + 1) * hop, 0.35, 5.0);
                                    foundImmediateVocal = true;
                                    break;
                                }
                            }
                            else vRun = 0;
                        }
                    }
                }

                // 1B. Vocal/backing-vocal onset scan (1.0s .. 24% duration) before full-band RMS fallback,
                // anchoring the first block ~0.55s ahead of the singer so projection never starts late.
                int minIntroIdx = (int)Math.Round(Math.Max(1.0, Math.Min(3.0, duration * 0.015)) / hop);
                int maxIntroIdx = Math.Min(nFrames - 1, (int)Math.Round(duration * 0.24 / hop));
                if (!foundImmediateVocal)
                {
                    bool foundVocalOnset = false;
                    if (vocalBandEnergy is not null && vocalBandEnergy.Count == nFrames)
                    {
                        var vSorted2 = vocalBandEnergy.OrderBy(v => v).ToArray();
                        double vP85_2 = vSorted2[(int)Math.Clamp(vSorted2.Length * 0.85, 0, vSorted2.Length - 1)];
                        double vFloor2 = vSorted2[(int)Math.Clamp(vSorted2.Length * 0.10, 0, vSorted2.Length - 1)];
                        double vThresh2 = Math.Max(vP85_2 * 0.24, vFloor2 * 2.5);
                        int vSustain2 = Math.Max(2, (int)Math.Round(0.8 / hop));
                        int vRun2 = 0;
                        if (vP85_2 > 1e-6)
                        {
                            for (int i = minIntroIdx; i <= maxIntroIdx; i++)
                            {
                                if (vocalBandEnergy[i] >= vThresh2)
                                {
                                    vRun2++;
                                    if (vRun2 >= vSustain2)
                                    {
                                        double onsetSec = (i - vSustain2 + 1) * hop;
                                        introEnd = Math.Clamp(onsetSec - 0.15, 0.35, duration * 0.24);
                                        foundVocalOnset = true;
                                        break;
                                    }
                                }
                                else vRun2 = 0;
                            }
                        }
                    }

                    if (!foundVocalOnset)
                    {
                        int run = 0;
                        for (int i = minIntroIdx; i <= maxIntroIdx; i++)
                        {
                            if (smooth[i] >= activeThresh)
                            {
                                run++;
                                if (run >= minSustain)
                                {
                                    double onsetSec = (i - minSustain + 1) * hop;
                                    introEnd = Math.Clamp(onsetSec - 0.15, 0.35, duration * 0.24);
                                    break;
                                }
                            }
                            else run = 0;
                        }
                    }
                }

                // Outro start: last sustained active energy frame before fade-out.
                int minOutroIdx = Math.Max(minIntroIdx + 8, (int)Math.Round(duration * 0.80 / hop));
                for (int i = nFrames - 1; i >= minOutroIdx; i--)
                {
                    if (smooth[i] >= outroThresh)
                    {
                        outroStart = Math.Clamp(i * hop, introEnd + 10.0, duration - 1.5);
                        break;
                    }
                }
            }

            // 2. Combined harmonic (12-bin chroma cosine distance) + RMS novelty curve.
            int stepWin = Math.Max(2, (int)Math.Round(2.0 / hop));
            var novelty = new double[nFrames];
            bool hasChroma = chromaFrames is not null && chromaFrames.Count == nFrames;
            for (int i = stepWin; i < nFrames - stepWin; i++)
            {
                double eDiff = Math.Abs(smooth[i + stepWin / 2] - smooth[i - stepWin / 2]) / Math.Max(1e-6, p85);
                double cDiff = 0;
                if (hasChroma && chromaFrames![i - stepWin / 2]?.Length == 12 && chromaFrames[i + stepWin / 2]?.Length == 12)
                {
                    var c1 = chromaFrames[i - stepWin / 2];
                    var c2 = chromaFrames[i + stepWin / 2];
                    double dot = 0, n1 = 0, n2 = 0;
                    for (int b = 0; b < 12; b++)
                    {
                        dot += c1[b] * c2[b];
                        n1 += c1[b] * c1[b];
                        n2 += c2[b] * c2[b];
                    }
                    double cos = (n1 > 1e-9 && n2 > 1e-9) ? dot / Math.Sqrt(n1 * n2) : 1.0;
                    cDiff = Math.Clamp(1.0 - cos, 0.0, 1.0);
                }
                novelty[i] = eDiff * 0.45 + cDiff * 0.55;
            }

            double novMean = novelty.Average();
            double novStd = Math.Sqrt(novelty.Select(v => (v - novMean) * (v - novMean)).Average());
            double peakThresh = novMean + novStd * 0.85;
            int minPeakDist = Math.Max(4, (int)Math.Round(6.0 / hop));
            int lastPeakIdx = -minPeakDist;
            for (int i = stepWin; i < nFrames - stepWin; i++)
            {
                double t = i * hop;
                if (t < introEnd + 2.0 || t > outroStart - 2.0) continue;
                if (novelty[i] >= peakThresh && novelty[i] >= novelty[i - 1] && novelty[i] >= novelty[i + 1] &&
                    i - lastPeakIdx >= minPeakDist)
                {
                    noveltyPeaks.Add(t);
                    lastPeakIdx = i;
                }
            }
        }

        // 3. Distribute plain lyric lines proportionally by syllable/character weight warped by
        //    local vocal-band (300-3400Hz) activity/flux rate across [introEnd .. outroStart],
        //    so rapid declamations compress cleanly and sustained melodic passages expand.
        double activeSpan = Math.Max(8.0, outroStart - introEnd);
        var weights = new double[cleanLines.Length];
        double totalWeight = 0;
        for (int i = 0; i < cleanLines.Length; i++)
        {
            int words = cleanLines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            int syllables = EstimatePortugueseSyllables(cleanLines[i]);
            double baseWeight = Math.Max(3.0, syllables * 1.15 + words * 0.9 + cleanLines[i].Length / 10.0);
            // Small inter-stanza breathing/interlude allowance every 4th line so verses don't drift early.
            if (i > 0 && (i + 1) % 4 == 0 && i + 1 < cleanLines.Length)
                baseWeight *= 1.18;
            weights[i] = baseWeight;
            totalWeight += weights[i];
        }

        // Build cumulative vocal-activity warp map over [introEnd .. outroStart] when real audio flux is available.
        double[]? warpTimes = null;
        double[]? warpCumActivity = null;
        if (nFrames >= 24 && vocalFlux is not null && vocalFlux.Count == nFrames)
        {
            int startF = Math.Clamp((int)Math.Floor(introEnd / hop), 0, nFrames - 1);
            int endF = Math.Clamp((int)Math.Ceiling(outroStart / hop), startF + 1, nFrames - 1);
            int spanF = endF - startF + 1;
            var rawAct = new double[spanF];
            double actSum = 0;
            bool hasVoc = vocalBandEnergy is not null && vocalBandEnergy.Count == nFrames;
            for (int k = 0; k < spanF; k++)
            {
                int idxF = startF + k;
                double fVal = Math.Max(0, vocalFlux[idxF]);
                double vVal = hasVoc ? Math.Max(0, vocalBandEnergy![idxF]) : 0;
                rawAct[k] = fVal * 0.65 + vVal * 0.35;
                actSum += rawAct[k];
            }
            double meanAct = actSum / Math.Max(1, spanF);
            if (meanAct > 1e-6)
            {
                // Smooth activity rate over ~2.5s window and clamp to [0.55 .. 1.85] so fast sections compress
                // and slow sections expand without ever collapsing or stalling.
                int rateWin = Math.Max(2, (int)Math.Round(2.5 / hop));
                warpTimes = new double[spanF];
                warpCumActivity = new double[spanF];
                double cum = 0;
                for (int k = 0; k < spanF; k++)
                {
                    int a = Math.Max(0, k - rateWin / 2);
                    int b = Math.Min(spanF - 1, k + rateWin / 2);
                    double s = 0;
                    for (int m = a; m <= b; m++) s += rawAct[m];
                    double localRate = Math.Clamp((s / (b - a + 1)) / meanAct, 0.55, 1.85);
                    if (k > 0) cum += localRate;
                    warpTimes[k] = (startF + k) * hop;
                    warpCumActivity[k] = cum;
                }
                if (cum > 1e-6)
                {
                    for (int k = 0; k < spanF; k++) warpCumActivity[k] /= cum;
                }
                else
                {
                    warpTimes = null;
                    warpCumActivity = null;
                }
            }
        }

        double accum = 0;
        double lastSec = -1.0;
        for (int i = 0; i < cleanLines.Length; i++)
        {
            double frac = totalWeight > 0 ? accum / totalWeight : (double)i / cleanLines.Length;
            double sec = introEnd + frac * activeSpan;
            if (warpTimes is not null && warpCumActivity is not null)
            {
                int lo = 0, hi = warpCumActivity.Length - 1;
                while (lo < hi)
                {
                    int mid = (lo + hi) >> 1;
                    if (warpCumActivity[mid] < frac) lo = mid + 1;
                    else hi = mid;
                }
                sec = warpTimes[lo];
            }
            accum += weights[i];

            // Snap every 4th line (approximate stanza/page boundary) to a nearby musical transition peak (±2.5s).
            if (i > 0 && i % 4 == 0 && noveltyPeaks.Count > 0)
            {
                double bestPeak = double.NaN;
                double bestDist = 2.5;
                foreach (var pk in noveltyPeaks)
                {
                    double d = Math.Abs(pk - sec);
                    if (d < bestDist) { bestDist = d; bestPeak = pk; }
                }
                if (double.IsFinite(bestPeak)) sec = bestPeak;
            }

            if (lastSec >= 0 && sec < lastSec + 0.55) sec = lastSec + 0.55;
            sec = Math.Min(sec, Math.Max(lastSec + 0.4, duration - 0.5));
            sec = Math.Round(Math.Max(0, sec), 3);
            result.Add(new LyricCue
            {
                Seconds = sec,
                Text = cleanLines[i],
                NeedsReview = false,
                IsManual = false
            });
            lastSec = sec;
        }

        return result;
    }

    public static List<LyricCue> AlignPlainLyricsByHarmonicEnergyStructure(
        string wavPath,
        IReadOnlyList<string> plainLines,
        double fallbackDurationSeconds = 0,
        CancellationToken ct = default)
    {
        var rms = new List<double>();
        var vocalBand = new List<double>();
        var vocalFlux = new List<double>();
        var chroma = new List<double[]>();
        double hop = 0.20;
        double wavDuration = fallbackDurationSeconds;

        if (!string.IsNullOrWhiteSpace(wavPath) && File.Exists(wavPath))
        {
            // Read raw 16-bit PCM RMS + vocal-band (300-3400Hz) energy & onset flux per 200ms hop.
            try
            {
                var bytes = File.ReadAllBytes(wavPath);
                if (bytes.Length >= 44)
                {
                    int sr = 16000, ch = 1, bits = 16, dataOff = -1, dataLen = 0, p = 12;
                    while (p + 8 <= bytes.Length)
                    {
                        string id = Encoding.ASCII.GetString(bytes, p, 4);
                        int len = BitConverter.ToInt32(bytes, p + 4);
                        if (len < 0 || p + 8 + len > bytes.Length) break;
                        if (id == "fmt " && len >= 16)
                        {
                            ch = BitConverter.ToInt16(bytes, p + 10);
                            sr = BitConverter.ToInt32(bytes, p + 12);
                            bits = BitConverter.ToInt16(bytes, p + 22);
                        }
                        else if (id == "data") { dataOff = p + 8; dataLen = len; break; }
                        p += 8 + len + (len & 1);
                    }
                    if (dataOff >= 0 && bits == 16 && sr > 0 && ch >= 1)
                    {
                        int frameBytes = ch * 2;
                        int totalSamples = dataLen / frameBytes;
                        int hopSamples = Math.Max(1, (int)Math.Round(sr * hop));
                        wavDuration = Math.Max(wavDuration, (double)totalSamples / sr);
                        // 1st-order cascade bandpass (HP ~300Hz + LP ~3400Hz) for speech/vocal energy & flux
                        double rcHp = 1.0 / (2.0 * Math.PI * 300.0);
                        double dt = 1.0 / sr;
                        double alphaHp = rcHp / (rcHp + dt);
                        double rcLp = 1.0 / (2.0 * Math.PI * 3400.0);
                        double alphaLp = dt / (rcLp + dt);
                        double hpPrevIn = 0, hpPrevOut = 0, lpPrevOut = 0;
                        double prevVocRms = 0;

                        for (int s = 0; s + hopSamples <= totalSamples; s += hopSamples)
                        {
                            ct.ThrowIfCancellationRequested();
                            double sumSq = 0;
                            double vocSq = 0;
                            double subFlux = 0;
                            int subWin = Math.Max(1, hopSamples / 4);
                            double prevSub = 0;
                            double curSubSq = 0;
                            int subCount = 0;

                            for (int k = 0; k < hopSamples; k++)
                            {
                                short sample = BitConverter.ToInt16(bytes, dataOff + (s + k) * frameBytes);
                                double v = sample / 32768.0;
                                sumSq += v * v;

                                double hp = alphaHp * (hpPrevOut + v - hpPrevIn);
                                hpPrevIn = v;
                                hpPrevOut = hp;
                                double bp = lpPrevOut + alphaLp * (hp - lpPrevOut);
                                lpPrevOut = bp;
                                vocSq += bp * bp;

                                curSubSq += bp * bp;
                                subCount++;
                                if (subCount >= subWin)
                                {
                                    double subRms = Math.Sqrt(curSubSq / subCount);
                                    if (subRms > prevSub) subFlux += (subRms - prevSub);
                                    prevSub = subRms;
                                    curSubSq = 0;
                                    subCount = 0;
                                }
                            }
                            double frameRms = Math.Sqrt(sumSq / hopSamples);
                            double frameVoc = Math.Sqrt(vocSq / hopSamples);
                            double flux = Math.Max(0, frameVoc - prevVocRms) + subFlux;
                            prevVocRms = frameVoc;
                            rms.Add(frameRms);
                            vocalBand.Add(frameVoc);
                            vocalFlux.Add(flux);
                        }
                    }
                }
            }
            catch { }

            var chromaFrames = ExtractTemporalChromaFramesFromWav16Pcm(wavPath, hop, ct);
            if (chromaFrames.Count > 0)
            {
                wavDuration = Math.Max(wavDuration, chromaFrames[^1].EndSeconds);
                foreach (var f in chromaFrames)
                {
                    var arr = new double[12];
                    for (int b = 0; b < 12 && b < f.Values.Count; b++) arr[b] = f.Values[b];
                    chroma.Add(arr);
                }
                if (rms.Count == 0)
                {
                    foreach (var arr in chroma)
                    {
                        double e = 0;
                        for (int b = 0; b < 12; b++) e += arr[b] * arr[b];
                        rms.Add(Math.Sqrt(e));
                    }
                }
            }
        }

        return AlignPlainLyricsByHarmonicEnergyEnvelope(
            rms,
            chroma.Count == rms.Count ? chroma : null,
            hop,
            wavDuration,
            plainLines,
            vocalBand.Count == rms.Count ? vocalBand : null,
            vocalFlux.Count == rms.Count ? vocalFlux : null);
    }

    public static async Task<(List<LyricCue> Cues, string Detail)> RunHarmonicEnergyStructureFallbackAsync(
        string ytDlpPath,
        string ffmpegPath,
        string videoId,
        IReadOnlyList<string> plainLines,
        double fallbackDurationSeconds,
        string? localOfflinePath,
        CancellationToken ct,
        string? existingPlaybackWavPath = null)
    {
        var empty = new List<LyricCue>();
        if (plainLines is null || plainLines.Count < 4) return (empty, "harmonic_plain_short");

        var tempDir = Path.Combine(Path.GetTempPath(), "lyravoxen-harm-" + videoId + "-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(tempDir);
        try
        {
            string? pbWav = !string.IsNullOrWhiteSpace(existingPlaybackWavPath) && File.Exists(existingPlaybackWavPath)
                ? existingPlaybackWavPath
                : null;
            if (!string.IsNullOrWhiteSpace(localOfflinePath) && File.Exists(localOfflinePath) && !string.IsNullOrWhiteSpace(ffmpegPath))
            {
                var localWav = Path.Combine(tempDir, "pb_16k.wav");
                if (await ExtractLocalAudioToWavAsync(ffmpegPath, localOfflinePath, localWav, ct, sampleRate: 16000))
                    pbWav = localWav;
            }

            if (pbWav is null && !string.IsNullOrWhiteSpace(ytDlpPath) && !string.IsNullOrWhiteSpace(ffmpegPath))
                pbWav = await DownloadAudioToWavAsync(ytDlpPath, ffmpegPath, $"https://www.youtube.com/watch?v={videoId}", Path.Combine(tempDir, "pb"), ct, sampleRate: 16000);

            var cues = AlignPlainLyricsByHarmonicEnergyStructure(pbWav ?? "", plainLines, fallbackDurationSeconds, ct);
            if (cues.Count < 4) return (empty, "harmonic_cues_short");
            return (cues, $"harmonic_structure(wav={(pbWav is not null ? "ok" : "envelope_only")},cues={cues.Count})");
        }
        finally
        {
            try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
        }
    }

    private static int EstimatePortugueseSyllables(string line)
    {
        if (string.IsNullOrWhiteSpace(line)) return 2;
        int count = 0;
        bool inVowel = false;
        foreach (var ch in line.ToLowerInvariant())
        {
            bool isV = ch is 'a' or 'á' or 'à' or 'â' or 'ã' or 'e' or 'é' or 'ê'
                or 'i' or 'í' or 'o' or 'ó' or 'ô' or 'õ' or 'u' or 'ú';
            if (isV && !inVowel) count++;
            inVowel = isV;
        }
        return Math.Max(2, count);
    }

    private static string CollapseSpaces(string s) =>
        Regex.Replace(s ?? "", @"\s+", " ").Trim();
}
