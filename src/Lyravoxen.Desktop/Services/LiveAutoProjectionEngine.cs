using Lyravoxen.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lyravoxen.Services;

public sealed record OcrLyricMatch(
    int StartLine,
    int LineCount,
    string CleanBlockText,
    string NextBlockText,
    double Confidence,
    int DistinctiveWordsMatched,
    int ExplainedTokens,
    int TotalOcrTokens);

public sealed record LiveAutoProjectionDecision(
    bool ShouldProject,
    string Text,
    string NextText,
    string Source);

/// <summary>
/// Generic live auto-projection matcher & state machine for V438-P35.
/// Tolerates real-world OCR omissions (karaoke highlight / low-contrast words) and
/// glued adjacent words (e.g. "quaselimpossível" -> "quase impossível") while
/// requiring high OCR-token precision so unrelated lines never false-match.
/// </summary>
public static class LiveAutoProjectionEngine
{
    private static readonly Regex ClockLineRegex = new(
        @"^\d{1,2}\s*:\s*\d{2}(\s*[/|]\s*\d{1,2}\s*:\s*\d{2})?\s*[.,]?$",
        RegexOptions.CultureInvariant);

    private static readonly Regex UrlOrHandleRegex = new(
        @"(https?://|www\.|youtube\.com|youtu\.be|@\w{3,}|\.com\b|\.br\b)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly HashSet<string> WatermarkWords = new(StringComparer.Ordinal)
    {
        "PLAYBACK", "LEGENDADO", "KARAOKE", "INSCREVA", "CANAL", "OFICIAL",
        "OFFICIAL", "CHANNEL", "SUBSCRIBE", "LYRICS", "COM", "LETRA",
        "VIDEO", "VIDEOS", "MAIS", "TOM", "ABAIXO", "ACIMA", "ORIGINAL",
        "COVER", "STUDIO", "RECORDS", "PRODUCOES", "PRODUCAO", "GRAVACAO"
    };

    private static readonly HashSet<string> CommonShortWords = new(StringComparer.Ordinal)
    {
        "A", "O", "E", "DE", "DA", "DO", "EM", "NA", "NO", "UM", "UMA",
        "QUE", "SE", "TE", "ME", "EU", "TU", "OS", "AS", "AO", "POR",
        "COM", "SEM", "MAS", "NAO", "SIM", "PRA", "PRO", "SO", "JA",
        "THE", "AND", "FOR", "YOU", "NOT", "ARE", "BUT", "ALL", "CAN"
    };

    public static string NormalizeAsciiUpper(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        var decomposed = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsLetterOrDigit(ch)) sb.Append(char.ToUpperInvariant(ch));
            else sb.Append(' ');
        }
        return Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
    }

    public static string[] Tokenize(string? text)
    {
        var norm = NormalizeAsciiUpper(text);
        return string.IsNullOrEmpty(norm)
            ? Array.Empty<string>()
            : norm.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    private static int Levenshtein(string a, string b)
    {
        if (a == b) return 0;
        if (a.Length == 0) return b.Length;
        if (b.Length == 0) return a.Length;
        var prev = new int[b.Length + 1];
        var next = new int[b.Length + 1];
        for (int j = 0; j <= b.Length; j++) prev[j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            next[0] = i;
            for (int j = 1; j <= b.Length; j++)
            {
                int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                next[j] = Math.Min(Math.Min(next[j - 1] + 1, prev[j] + 1), prev[j - 1] + cost);
            }
            (prev, next) = (next, prev);
        }
        return prev[b.Length];
    }

    private static string NormalizeOcrConfusions(string token)
    {
        if (token.Length < 4) return token;
        bool hasLetter = false, hasDigit = false;
        for (int i = 0; i < token.Length; i++)
        {
            if (char.IsLetter(token[i])) hasLetter = true;
            else if (char.IsDigit(token[i])) hasDigit = true;
        }
        if (!hasLetter || !hasDigit) return token;
        var chars = token.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            chars[i] = chars[i] switch
            {
                '0' => 'O',
                '1' => 'I',
                '5' => 'S',
                '8' => 'B',
                _ => chars[i]
            };
        }
        return new string(chars);
    }

    private static bool SingleWordMatches(string ocrToken, string lyricWord)
    {
        if (ocrToken == lyricWord) return true;
        var normOcr = NormalizeOcrConfusions(ocrToken);
        if (normOcr == lyricWord) return true;
        int minLen = Math.Min(normOcr.Length, lyricWord.Length);
        int maxLen = Math.Max(normOcr.Length, lyricWord.Length);
        if (minLen < 4) return false;
        int dist = Levenshtein(normOcr, lyricWord);
        if (dist == 1 && maxLen >= 5) return true;
        if (dist == 2 && maxLen >= 7 && (double)dist / maxLen <= 0.28) return true;
        return false;
    }

    private static bool GluedPairMatches(string ocrToken, string w1, string w2)
    {
        if (ocrToken.Length < 4) return false;
        string glued = w1 + w2;
        if (Math.Abs(ocrToken.Length - glued.Length) > 2) return false;
        // Short glued pairs ("e"+"não" -> "Enão") are accepted only on an exact join.
        if (ocrToken == glued) return true;
        if (ocrToken.Length < 6) return false;
        int dist = Levenshtein(ocrToken, glued);
        int maxLen = Math.Max(ocrToken.Length, glued.Length);
        if (dist == 1 && maxLen >= 7) return true;
        if (dist == 2 && maxLen >= 10 && (double)dist / maxLen <= 0.20) return true;
        return false;
    }

    private static bool IsDistinctive(string word) =>
        word.Length >= 4 && !CommonShortWords.Contains(word);

    /// <summary>
    /// Matches a live OCR screen card against the full discovered/cached lyric lines,
    /// returning the CLEAN lyric block (never raw OCR) plus the next block preview.
    /// </summary>
    /// <summary>
    /// Divides lyric lines into fixed, non-overlapping pages of size N (1..10).
    /// Moving within the same page keeps the exact same page; crossing a page boundary
    /// swaps all N lines cleanly together with zero overlap.
    /// </summary>
    public static (int PageStart, string CurrentPageText, string NextPageText) BuildFixedPageBlock(
        IReadOnlyList<string> lines,
        int activeLineIndex,
        int linesPerPage)
    {
        if (lines is null || lines.Count == 0 || activeLineIndex < 0 || activeLineIndex >= lines.Count)
            return (-1, "", "—");
        int n = Math.Clamp(linesPerPage, 1, 10);
        int pageStart = (activeLineIndex / n) * n;
        int count = Math.Min(n, lines.Count - pageStart);
        static List<string> DedupAdjacent(IEnumerable<string> seq)
        {
            var res = new List<string>();
            foreach (var raw in seq)
            {
                var t = (raw ?? "").Trim();
                if (t.Length == 0) continue;
                if (res.Count > 0 && string.Equals(res[^1], t, StringComparison.OrdinalIgnoreCase)) continue;
                res.Add(t);
            }
            return res;
        }
        var current = string.Join("\n", DedupAdjacent(lines.Skip(pageStart).Take(count)));
        int nextStart = pageStart + n;
        var next = nextStart < lines.Count
            ? string.Join(" / ", DedupAdjacent(lines.Skip(nextStart).Take(Math.Min(n, lines.Count - nextStart))))
            : "—";
        return (pageStart, current, next);
    }

    /// <summary>
    /// Rhythm-aware active cue selector for fixed N-line projection blocks.
    /// Compensates the ~0.25s player-poll/Holyrics pipeline latency so the next block lands
    /// slightly BEFORE the singer starts its first line, while still protecting the last
    /// 1-2 lines of the previous block: fast phrases (last line <= 2.5s) lead 0.42-0.60s with a
    /// 60% minimum hold; sustained phrases lead 0.65-1.05s (max 35% of the last line) with a 62% hold.
    /// </summary>
    public static int FindAdaptiveBlockAwareCueIndex(
        IReadOnlyList<LyricCue> cues,
        double playbackSeconds,
        int linesPerPage,
        double maxLeadSeconds = 0.45,
        double holyricsLatencySeconds = 0.0)
    {
        if (cues is null || cues.Count == 0 || !double.IsFinite(playbackSeconds) || playbackSeconds < 0)
            return -1;

        // Compensate measured Holyrics ACK latency once (capped) so on-screen arrival stays in 0..+0.50s.
        double effectiveLatency = double.IsFinite(holyricsLatencySeconds)
            ? Math.Clamp(holyricsLatencySeconds, 0.0, 0.60)
            : 0.0;
        double effectiveTime = playbackSeconds + effectiveLatency;

        int baseIdx = CueTimeline.FindActiveIndex(cues, effectiveTime, 0);
        if (baseIdx < 0)
        {
            double firstStart = cues[0].Seconds;
            double firstLead = Math.Min(0.20, Math.Max(0, firstStart * 0.20));
            return effectiveTime >= firstStart - firstLead ? 0 : -1;
        }

        int n = Math.Clamp(linesPerPage, 1, 10);
        int pageStart = (baseIdx / n) * n;
        int nextPageStart = pageStart + n;

        if (nextPageStart < cues.Count && baseIdx == nextPageStart - 1)
        {
            double lastLineStart = cues[baseIdx].Seconds;
            double nextBlockStart = cues[nextPageStart].Seconds;
            double lastLineDur = Math.Max(0.0, nextBlockStart - lastLineStart);

            double lead;
            double minHoldFraction;
            if (lastLineDur <= 2.5)
            {
                // Fast/declamation phrase: 0.22-0.34s on-screen lead + 62% min hold.
                lead = Math.Clamp(0.22 + Math.Max(0.0, lastLineDur - 1.0) * 0.08, 0.22, 0.34);
                minHoldFraction = 0.62;
            }
            else
            {
                // Sustained/melodic phrase: 0.28-0.45s on-screen lead (max 30% of last line) + 65% min hold.
                double sustainedCap = Math.Clamp(maxLeadSeconds, 0.28, 0.45);
                lead = Math.Clamp(0.28 + (lastLineDur - 2.5) * 0.05, 0.28, sustainedCap);
                lead = Math.Min(lead, lastLineDur * 0.30);
                minHoldFraction = 0.65;
            }

            bool minHoldReached = effectiveTime >= lastLineStart + lastLineDur * minHoldFraction;
            bool inLeadWindow = effectiveTime >= nextBlockStart - lead;
            if (minHoldReached && inLeadWindow)
                return nextPageStart;
        }

        return baseIdx;
    }

    public static OcrLyricMatch? MatchOcrCardToLyrics(
        IReadOnlyList<string> lyricLines,
        string? ocrCardText,
        int hintLineIndex = 0,
        int maxBlockLines = 2,
        bool enforceMonotonicForward = false)
    {
        if (lyricLines is null || lyricLines.Count < 2 || string.IsNullOrWhiteSpace(ocrCardText))
            return null;

        static string StripRepeatAndHymnMarkers(string s) =>
            Regex.Replace(Regex.Replace(s ?? "", @"\(\s*[2-9]\s*x\s*\)|\b[2-9]\s*x\b|\b(?:refrao|refrão|coro|estribilho)\s*:?", " ", RegexOptions.IgnoreCase), @"^\s*\d{1,2}[.)\-]\s*", "", RegexOptions.Multiline);

        var cleanOcr = StripRepeatAndHymnMarkers(StripPlayerChromeAndQuotes(ocrCardText));
        var ocrTokens = Tokenize(cleanOcr);
        int minTokensRequired = hintLineIndex > 0 ? 2 : 3;
        if (ocrTokens.Length < minTokensRequired) return null;
        // Watermark/logo fragments (". pes", "1 A") must not lower OCR-token precision.
        int meaningfulTokens = ocrTokens.Count(t => t.Length >= 3 || CommonShortWords.Contains(t));
        if (meaningfulTokens < minTokensRequired) meaningfulTokens = ocrTokens.Length;

        var lineTokens = new string[lyricLines.Count][];
        var lineNormCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < lyricLines.Count; i++)
        {
            lineTokens[i] = Tokenize(StripRepeatAndHymnMarkers(lyricLines[i]));
            var key = string.Join(" ", lineTokens[i]);
            if (key.Length >= 8) lineNormCounts[key] = lineNormCounts.TryGetValue(key, out var c) ? c + 1 : 1;
        }

        int maxWindow = Math.Clamp(maxBlockLines + 2, 3, 5);
        var candidates = new List<(int start, int count, double score, int distinctive, int explained, double continuity)>();

        for (int start = 0; start < lyricLines.Count; start++)
        {
            if (lineTokens[start].Length == 0) continue;
            var windowWords = new List<string>(32);
            for (int count = 1; count <= maxWindow && start + count <= lyricLines.Count; count++)
            {
                windowWords.AddRange(lineTokens[start + count - 1]);
                if (windowWords.Count < 2) continue;

                int forwardDelta = hintLineIndex >= 0 ? start - hintLineIndex : int.MaxValue;
                bool inTightSingleLineForwardWindow = hintLineIndex > 0 && count == 1 && forwardDelta >= 0 && forwardDelta <= Math.Clamp(maxBlockLines, 1, 10) + 3;

                var eval = EvaluateOrderedSubsequence(ocrTokens, windowWords);
                bool unordered = false;
                double precision = eval.explained == 0 ? 0 : (double)eval.explainedMeaningful / meaningfulTokens;
                double minPrecision = inTightSingleLineForwardWindow ? 0.55 : 0.70;
                if (eval.explained == 0 || precision < minPrecision)
                {
                    // Karaoke cards often read stacked lines out of order (columns/highlights).
                    // Accept an order-free match only with stronger evidence.
                    var loose = EvaluateUnordered(ocrTokens, windowWords);
                    double loosePrecision = loose.explained == 0 ? 0 : (double)loose.explainedMeaningful / meaningfulTokens;
                    double minLoosePrecision = inTightSingleLineForwardWindow ? 0.60 : 0.72;
                    int minLooseDistinctive = inTightSingleLineForwardWindow ? 2 : 3;
                    if (loose.explained == 0 || loosePrecision < minLoosePrecision || loose.distinctive < minLooseDistinctive) continue;
                    eval = loose;
                    precision = loosePrecision;
                    unordered = true;
                }

                bool strongDistinctive =
                    eval.distinctive >= 2 ||
                    (eval.distinctive == 1 && eval.longestDistinctive >= 7 && eval.explained >= 3) ||
                    (inTightSingleLineForwardWindow && eval.distinctive >= 1 && eval.longestDistinctive >= 5 && eval.explained >= 2);
                if (!strongDistinctive) continue;

                double recall = Math.Min(1.0, (double)eval.matchedLyricWords / Math.Max(1, windowWords.Count));
                // Compact window preference: reward tighter spans that explain the same OCR tokens.
                double compactness = 1.0 / (1.0 + 0.08 * Math.Max(0, count - Math.Max(1, maxBlockLines)));
                double score = (precision * 0.62 + recall * 0.28 + Math.Min(1.0, eval.distinctive / 4.0) * 0.10) * compactness;
                if (unordered) score -= 0.04;

                // Forward-continuity preference around hintLineIndex so repeated choruses
                // advance monotonically and never jump backward to earlier choruses.
                int linesPerPageForBias = Math.Clamp(maxBlockLines, 1, 10);
                double continuity = 0.0;
                if (hintLineIndex >= 0 && hintLineIndex < lyricLines.Count)
                {
                    int delta = start - hintLineIndex;
                    int tightForward = linesPerPageForBias * 2 + 2;
                    if (enforceMonotonicForward && hintLineIndex > 0)
                    {
                        int hintPageStart = (hintLineIndex / linesPerPageForBias) * linesPerPageForBias;
                        var startKey = string.Join(" ", lineTokens[start]);
                        bool isRepeatedSection = startKey.Length >= 8 && lineNormCounts.TryGetValue(startKey, out var rCnt) && rCnt >= 2;
                        double backThreshold = isRepeatedSection ? 0.84 : 0.94;
                        if (start < hintPageStart && score < backThreshold)
                            continue;
                        if (delta >= 0 && delta <= tightForward) continuity = 0.14;
                        else if (delta > tightForward && delta <= tightForward * 2) continuity = 0.06;
                        else if (start >= hintPageStart && delta < 0) continuity = 0.04;
                    }
                    else
                    {
                        // On initial lock (hintLineIndex == 0), guard against jumping deep into a chorus on weak 2-word overlap.
                        if (hintLineIndex == 0 && start > 12 && (eval.distinctive < 4 || score < 0.88))
                            continue;
                        if (delta >= 0 && delta <= 6) continuity = 0.09;
                        else if (delta > 6 && delta <= 14) continuity = 0.04;
                        else if (delta >= -2 && delta < 0) continuity = 0.015;
                    }
                }

                candidates.Add((start, count, score, eval.distinctive, eval.explained, continuity));
            }
        }

        if (candidates.Count == 0) return null;

        // Deduplicate overlapping windows by start line, keeping the highest scoring window per start.
        var byStart = candidates
            .GroupBy(c => c.start)
            .Select(g => g.OrderByDescending(x => x.score + x.continuity).ThenBy(x => x.count).First())
            .OrderByDescending(x => x.score + x.continuity)
            .ThenByDescending(x => x.distinctive)
            .ToList();

        var best = byStart[0];
        bool bestInTightForward = hintLineIndex > 0 && best.start >= hintLineIndex && best.start <= hintLineIndex + Math.Clamp(maxBlockLines, 1, 10) + 3;
        double minFinalScore = bestInTightForward ? 0.48 : 0.56;
        if (best.score < minFinalScore) return null;

        // If two distant positions tie closely AND forward continuity didn't break the tie,
        // pick the first occurrence in forward order only when the score is very strong (>= 0.72).
        if (byStart.Count > 1)
        {
            var second = byStart[1];
            double margin = (best.score + best.continuity) - (second.score + second.continuity);
            if (margin < 0.015 && Math.Abs(best.start - second.start) > maxWindow && best.score < 0.72)
                return null;
        }

        int linesPerPage = Math.Clamp(maxBlockLines, 1, 10);
        var (pageStart, cleanBlock, nextBlock) = BuildFixedPageBlock(lyricLines, best.start, linesPerPage);
        int displayCount = Math.Min(linesPerPage, lyricLines.Count - pageStart);

        return new OcrLyricMatch(
            best.start,
            displayCount,
            cleanBlock,
            nextBlock,
            Math.Clamp(best.score, 0, 1),
            best.distinctive,
            best.explained,
            ocrTokens.Length);
    }

    private static (int explained, int distinctive, int longestDistinctive, int matchedLyricWords, int explainedMeaningful) EvaluateUnordered(
        string[] ocrTokens, List<string> windowWords)
    {
        var used = new bool[windowWords.Count];
        int explained = 0, distinctive = 0, longest = 0, matched = 0, meaningful = 0;
        foreach (var tok in ocrTokens)
        {
            bool hit = false;
            for (int j = 0; j < windowWords.Count && !hit; j++)
            {
                if (!used[j] && SingleWordMatches(tok, windowWords[j]))
                {
                    used[j] = true;
                    explained++; matched++;
                    if (tok.Length >= 3 || CommonShortWords.Contains(tok)) meaningful++;
                    if (IsDistinctive(windowWords[j])) { distinctive++; longest = Math.Max(longest, windowWords[j].Length); }
                    hit = true;
                }
            }
            for (int j = 0; j + 1 < windowWords.Count && !hit; j++)
            {
                if (!used[j] && !used[j + 1] && GluedPairMatches(tok, windowWords[j], windowWords[j + 1]))
                {
                    used[j] = used[j + 1] = true;
                    explained++; matched += 2;
                    if (tok.Length >= 3 || CommonShortWords.Contains(tok)) meaningful++;
                    foreach (var w in new[] { windowWords[j], windowWords[j + 1] })
                        if (IsDistinctive(w)) { distinctive++; longest = Math.Max(longest, w.Length); }
                    hit = true;
                }
            }
        }
        return (explained, distinctive, longest, matched, meaningful);
    }

    private static (int explained, int distinctive, int longestDistinctive, int matchedLyricWords, int explainedMeaningful) EvaluateOrderedSubsequence(
        string[] ocrTokens, List<string> windowWords)
    {
        int wIdx = 0;
        int explained = 0;
        int distinctive = 0;
        int longestDistinctive = 0;
        int matchedLyricWords = 0;
        int explainedMeaningful = 0;

        for (int oIdx = 0; oIdx < ocrTokens.Length && wIdx < windowWords.Count; oIdx++)
        {
            var tok = ocrTokens[oIdx];
            bool found = false;

            for (int j = wIdx; j < windowWords.Count; j++)
            {
                if (SingleWordMatches(tok, windowWords[j]))
                {
                    explained++;
                    matchedLyricWords++;
                    if (IsDistinctive(windowWords[j]))
                    {
                        distinctive++;
                        if (windowWords[j].Length > longestDistinctive) longestDistinctive = windowWords[j].Length;
                    }
                    wIdx = j + 1;
                    found = true;
                    break;
                }

                if (j + 1 < windowWords.Count && GluedPairMatches(tok, windowWords[j], windowWords[j + 1]))
                {
                    explained++;
                    matchedLyricWords += 2;
                    if (IsDistinctive(windowWords[j]))
                    {
                        distinctive++;
                        if (windowWords[j].Length > longestDistinctive) longestDistinctive = windowWords[j].Length;
                    }
                    if (IsDistinctive(windowWords[j + 1]))
                    {
                        distinctive++;
                        if (windowWords[j + 1].Length > longestDistinctive) longestDistinctive = windowWords[j + 1].Length;
                    }
                    wIdx = j + 2;
                    found = true;
                    break;
                }
            }

            if (found && (tok.Length >= 3 || CommonShortWords.Contains(tok))) explainedMeaningful++;
        }

        return (explained, distinctive, longestDistinctive, matchedLyricWords, explainedMeaningful);
    }

    /// <summary>Logo/watermark/player fragments: almost no letters, only tiny tokens, or digit+bracket overlays.</summary>
    private static bool IsWatermarkNoiseLine(string line)
    {
        int letters = line.Count(char.IsLetter);
        if (letters <= 2) return true;
        var toks = Tokenize(line);
        if (toks.Length > 0 && toks.All(t => t.Length <= 2)) return true;
        int digits = line.Count(char.IsDigit);
        if (digits > 0 && (line.Contains(')') || line.Contains('(')) && letters <= 18) return true;
        return false;
    }

    /// <summary>
    /// Removes persistent static overlay lines (e.g., title art "Mário Soares MARTÍRIO PLAYBACK")
    /// that remain unchanged across consecutive OCR batches while subtitle lines change.
    /// </summary>
    public static string FilterPersistentStaticLines(
        string? rawOcrText,
        IReadOnlyDictionary<string, int>? linePersistenceCounts,
        string? trackName = null,
        string? artist = null,
        int minPersistentBatches = 3)
    {
        if (string.IsNullOrWhiteSpace(rawOcrText)) return "";
        var normTrack = NormalizeAsciiUpper(trackName);
        var normArtist = NormalizeAsciiUpper(artist);
        var lines = rawOcrText.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        var kept = new List<string>(lines.Length);
        foreach (var rawLine in lines)
        {
            var trimmed = rawLine.Trim();
            if (trimmed.Length == 0) continue;
            var norm = NormalizeAsciiUpper(trimmed);
            if (norm.Length == 0) continue;

            // Exclude lines that match persistent track/artist title art overlays
            if (!string.IsNullOrEmpty(normTrack) && norm.Length >= 5 &&
                (norm == normTrack || (normTrack.Length >= 6 && norm.Contains(normTrack, StringComparison.Ordinal) && norm.Contains("PLAYBACK", StringComparison.Ordinal))))
                continue;
            if (!string.IsNullOrEmpty(normArtist) && norm.Length >= 5 && norm == normArtist)
                continue;

            if (linePersistenceCounts is not null &&
                linePersistenceCounts.TryGetValue(norm, out int count) &&
                count >= minPersistentBatches)
                continue;

            kept.Add(trimmed);
        }
        return string.Join("\n", kept);
    }
    /// <summary>
    /// Re-anchors an existing harmonic/timed cue timeline in-place to a confirmed live OCR hit
    /// at (matchedLineIndex, playbackSeconds), preserving relative spacing of all following lines
    /// so projection NEVER freezes between OCR hits and cue count stays consistent.
    /// </summary>
    public static bool ReanchorCuesToOcrHit(
        IList<LyricCue> cues,
        int matchedLineIndex,
        double playbackSeconds,
        double songDurationSeconds)
    {
        if (cues is null || cues.Count < 2 || matchedLineIndex < 0 || matchedLineIndex >= cues.Count ||
            !double.IsFinite(playbackSeconds) || playbackSeconds < 0)
            return false;

        double targetStart = Math.Max(0, Math.Round(playbackSeconds - 0.15, 3));
        double oldStart = cues[matchedLineIndex].Seconds;
        double oldLast = cues[^1].Seconds;
        double effectiveEnd = double.IsFinite(songDurationSeconds) && songDurationSeconds > targetStart + 2.0
            ? songDurationSeconds - 1.5
            : Math.Max(targetStart + (cues.Count - matchedLineIndex) * 2.5, oldLast + (targetStart - oldStart));

        double oldRemainingSpan = Math.Max(1.0, oldLast - oldStart);
        double newRemainingSpan = Math.Max(1.0, effectiveEnd - targetStart);
        // Blend between pure shift and proportional scaling to fit cleanly within song end without compressing too fast
        double rawScale = newRemainingSpan / oldRemainingSpan;
        double scale = Math.Clamp(rawScale, 0.45, 1.85);

        cues[matchedLineIndex].Seconds = targetStart;
        double prevSec = targetStart;
        for (int i = matchedLineIndex + 1; i < cues.Count; i++)
        {
            double rel = Math.Max(0.45, (cues[i].Seconds - oldStart) * scale);
            double nextSec = Math.Round(Math.Min(effectiveEnd, Math.Max(prevSec + 0.45, targetStart + rel)), 3);
            cues[i].Seconds = nextSec;
            prevSec = nextSec;
        }

        // Keep earlier cues strictly monotonic <= targetStart
        double capSec = targetStart;
        for (int i = matchedLineIndex - 1; i >= 0; i--)
        {
            if (cues[i].Seconds >= capSec - 0.35)
            {
                cues[i].Seconds = Math.Max(0, Math.Round(capSec - 0.35, 3));
            }
            capSec = cues[i].Seconds;
        }

        return true;
    }

    /// <summary>
    /// Generic end-of-song auto-clear rule: clears the projection screen cleanly when the song is
    /// in its final few seconds or after the final lyric block has finished playing.
    /// </summary>
    public static bool ShouldClearForEndOfSong(
        double playbackSeconds,
        double songDurationSeconds,
        int currentLineIndex,
        int totalLines,
        int maxBlockLines,
        double secondsSinceLastLineChange,
        bool hasRecentOcrText)
    {
        if (!double.IsFinite(playbackSeconds) || !double.IsFinite(songDurationSeconds) || songDurationSeconds < 20.0)
            return false;

        double remaining = songDurationSeconds - playbackSeconds;
        if (remaining <= 1.5) return true;
        if (remaining <= 3.5 && !hasRecentOcrText) return true;

        if (totalLines > 0 && currentLineIndex >= 0)
        {
            int n = Math.Clamp(maxBlockLines, 1, 10);
            bool onLastBlock = currentLineIndex >= Math.Max(0, totalLines - n);
            if (onLastBlock && remaining <= 12.0 && secondsSinceLastLineChange >= 8.0 && !hasRecentOcrText)
                return true;
        }
        return false;
    }

    public static string StripPlayerChromeAndQuotes(string raw)
    {
        var normalized = (raw ?? "").Replace("\r\n", "\n").Replace('\r', '\n');
        var kept = new List<string>();
        foreach (var rawLine in normalized.Split('\n'))
        {
            var line = rawLine.Trim()
                .Trim('"', '“', '”', '‘', '’', '|', '_', '~', '*');
            line = Regex.Replace(line, @"[ \t]+", " ").Trim();
            if (line.Length == 0) continue;
            if (ClockLineRegex.IsMatch(line)) continue;
            if (UrlOrHandleRegex.IsMatch(line)) continue;
            if (IsWatermarkNoiseLine(line)) continue;
            var toks = Tokenize(line);
            if (toks.Length == 2 && toks[0] == "MAIS" && toks[1] == "VIDEOS") continue;
            kept.Add(line);
        }
        return string.Join("\n", kept);
    }

    /// <summary>
    /// Strict fallback cleaner when no catalog lyric exists yet.
    /// Rejects watermarks, channel names, video titles, and noisy fragments.
    /// </summary>
    public static string? TryCleanOcrFallback(string? rawOcrText, string? trackName = null, string? artist = null)
    {
        if (string.IsNullOrWhiteSpace(rawOcrText)) return null;
        var cleaned = StripPlayerChromeAndQuotes(rawOcrText);
        if (cleaned.Length < 14) return null;

        var tokens = Tokenize(cleaned);
        int realWords = tokens.Count(t => t.Length >= 3 || CommonShortWords.Contains(t));
        if (tokens.Length < 3 || realWords < 3) return null;
        int singleCharTokens = tokens.Count(t => t.Length == 1 && !CommonShortWords.Contains(t));
        if (singleCharTokens >= 2 || (double)singleCharTokens / tokens.Length >= 0.34) return null;

        // Reject if it matches the track title or artist splash screen.
        var normCleaned = string.Join(" ", tokens);
        var normTrack = NormalizeAsciiUpper(trackName);
        var normArtist = NormalizeAsciiUpper(artist);
        if (!string.IsNullOrEmpty(normTrack) && (normCleaned == normTrack || normTrack.Contains(normCleaned, StringComparison.Ordinal))) return null;
        if (!string.IsNullOrEmpty(normArtist) && (normCleaned == normArtist || normArtist.Contains(normCleaned, StringComparison.Ordinal))) return null;

        int watermarkHits = tokens.Count(t => WatermarkWords.Contains(t));
        if (watermarkHits >= 2 || (double)watermarkHits / tokens.Length >= 0.40) return null;

        int letters = cleaned.Count(char.IsLetter);
        int nonSpace = cleaned.Count(c => !char.IsWhiteSpace(c));
        if (nonSpace == 0 || (double)letters / nonSpace < 0.72) return null;

        var lines = cleaned.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        return string.Join("\n", lines.Take(2));
    }
}

/// <summary>
/// Deterministic state machine for Ao Vivo real auto-projection in V438-P35.
/// </summary>
public sealed class LiveAutoProjectionState
{
    public bool Enabled { get; private set; } = true;
    public bool ManualOverrideActive { get; private set; }
    public string ActiveVideoId { get; private set; } = "";
    public string CurrentSource { get; private set; } = "none";
    public int CurrentBlockIndex { get; private set; } = -1;
    public int TotalBlocks { get; private set; }
    public string CurrentProjectedText { get; private set; } = "";
    public string NextProjectedText { get; private set; } = "—";
    public double LastLyricActivitySeconds { get; private set; } = double.NaN;
    public bool IsClearedForGap { get; private set; }
    public string BackgroundSyncStage { get; private set; } = "";

    public void ResetForVideo(string? videoId)
    {
        ActiveVideoId = videoId ?? "";
        ManualOverrideActive = false;
        CurrentSource = "none";
        CurrentBlockIndex = -1;
        TotalBlocks = 0;
        CurrentProjectedText = "";
        NextProjectedText = "—";
        LastLyricActivitySeconds = double.NaN;
        IsClearedForGap = false;
        BackgroundSyncStage = "";
    }

    public void SetEnabled(bool enabled)
    {
        Enabled = enabled;
        if (!enabled)
        {
            CurrentSource = "disabled";
        }
    }

    public void SetBackgroundSyncStage(string stage) => BackgroundSyncStage = stage ?? "";

    public void NotifyManualOverride()
    {
        ManualOverrideActive = true;
    }

    public void OnPlaybackEnded()
    {
        // Ending playback clears active projection state WITHOUT activating manual R1/R2 override,
        // so the next song starts with Auto-projeção IA ready immediately.
        CurrentSource = "none";
        CurrentBlockIndex = -1;
        CurrentProjectedText = "";
        NextProjectedText = "—";
        LastLyricActivitySeconds = double.NaN;
        IsClearedForGap = false;
    }

    public void ResumeAuto()
    {
        ManualOverrideActive = false;
    }

    public bool CanAutoProject => Enabled && !ManualOverrideActive;

    public LiveAutoProjectionDecision OnMatchedBlock(
        int blockIndex, int totalBlocks, string cleanText, string nextText, double playbackSeconds, string source, bool refreshActivityOnSameText = true)
    {
        if (!CanAutoProject || string.IsNullOrWhiteSpace(cleanText))
            return new LiveAutoProjectionDecision(false, "", "", CurrentSource);

        if (string.Equals(CurrentProjectedText, cleanText, StringComparison.Ordinal) &&
            CurrentSource == source)
        {
            if (refreshActivityOnSameText)
            {
                LastLyricActivitySeconds = playbackSeconds;
                IsClearedForGap = false;
            }
            CurrentBlockIndex = blockIndex;
            TotalBlocks = totalBlocks;
            return new LiveAutoProjectionDecision(false, cleanText, nextText, source);
        }

        LastLyricActivitySeconds = playbackSeconds;
        IsClearedForGap = false;

        CurrentSource = source;
        CurrentBlockIndex = blockIndex;
        TotalBlocks = totalBlocks;
        CurrentProjectedText = cleanText;
        NextProjectedText = string.IsNullOrWhiteSpace(nextText) ? "—" : nextText;
        return new LiveAutoProjectionDecision(true, CurrentProjectedText, NextProjectedText, source);
    }

    public LiveAutoProjectionDecision OnFallbackOcr(string cleanText, double playbackSeconds)
    {
        if (!CanAutoProject || string.IsNullOrWhiteSpace(cleanText))
            return new LiveAutoProjectionDecision(false, "", "", CurrentSource);

        // Clean full lyric blocks always take priority over raw OCR fallback.
        if (CurrentSource is "ocr_matched" or "audio_ref" or "auto_learned")
            return new LiveAutoProjectionDecision(false, CurrentProjectedText, NextProjectedText, CurrentSource);

        LastLyricActivitySeconds = playbackSeconds;
        IsClearedForGap = false;

        if (string.Equals(CurrentProjectedText, cleanText, StringComparison.Ordinal))
            return new LiveAutoProjectionDecision(false, cleanText, "—", "ocr_fallback");

        CurrentSource = "ocr_fallback";
        CurrentProjectedText = cleanText;
        NextProjectedText = "—";
        return new LiveAutoProjectionDecision(true, cleanText, "—", "ocr_fallback");
    }

    public bool EvaluateInstrumentalGap(
        double playbackSeconds,
        double gapThresholdSeconds = 9.0,
        bool hasUpcomingTimedCue = false,
        double nextTimedCueSeconds = double.NaN)
    {
        if (!CanAutoProject || IsClearedForGap || string.IsNullOrWhiteSpace(CurrentProjectedText))
            return false;
        if (!double.IsFinite(playbackSeconds) || !double.IsFinite(LastLyricActivitySeconds))
            return false;

        // If the user seeked backwards, do not treat as gap.
        if (playbackSeconds < LastLyricActivitySeconds - 0.5)
        {
            LastLyricActivitySeconds = playbackSeconds;
            return false;
        }

        if (playbackSeconds - LastLyricActivitySeconds < gapThresholdSeconds)
            return false;

        if (hasUpcomingTimedCue && double.IsFinite(nextTimedCueSeconds) &&
            nextTimedCueSeconds - playbackSeconds <= 3.0)
            return false;

        IsClearedForGap = true;
        CurrentProjectedText = "";
        return true;
    }

    public string BuildStatusLine()
    {
        if (!Enabled) return "Auto-projeção IA: desligada";
        if (ManualOverrideActive) return "Auto-projeção IA: pausada (controle manual R1/R2 ativo)";
        if (IsClearedForGap) return "Auto-projeção IA: intervalo instrumental (telão limpo)";
        if (CurrentSource == "ocr_matched")
            return $"Auto-projeção ativa (OCR + letra limpa): linha {CurrentBlockIndex + 1}/{Math.Max(1, TotalBlocks)}";
        if (CurrentSource == "ocr_fallback")
            return "Auto-projeção ativa (OCR visual direto; buscando letra completa...)";
        if (CurrentSource == "audio_ref")
            return $"Auto-projeção ativa (Áudio): bloco {Math.Max(1, CurrentBlockIndex + 1)}/{Math.Max(1, TotalBlocks)}";
        if (CurrentSource == "auto_learned")
            return $"Auto-projeção ativa (Aprendida): bloco {Math.Max(1, CurrentBlockIndex + 1)}/{Math.Max(1, TotalBlocks)}";
        if (CurrentSource == "harmonic_structure")
            return $"Auto-projeção ativa (Harmonia/Estrutura): bloco {Math.Max(1, CurrentBlockIndex + 1)}/{Math.Max(1, TotalBlocks)}";
        if (!string.IsNullOrWhiteSpace(BackgroundSyncStage))
            return BackgroundSyncStage;
        return "Auto-projeção IA: pronta (aguardando letra ou OCR)";
    }
}
