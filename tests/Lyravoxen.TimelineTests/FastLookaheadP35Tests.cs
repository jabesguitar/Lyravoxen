using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Lyravoxen;
using Lyravoxen.Models;
using Lyravoxen.Services;
using Whisper.net;
using Whisper.net.LibraryLoader;

internal static class FastLookaheadP35Tests
{
    public static void Run(Action<bool, string> check)
    {
        // 1. Fixed non-overlapping page blocks (N=3, N=4): zero overlap between pages.
        {
            var tenLines = Enumerable.Range(1, 10).Select(i => $"Linha {i}").ToArray();
            var p0 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 0, 3);
            var p1 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 1, 3);
            var p2 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 2, 3);
            var p3 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 3, 3);
            check(p0.PageStart == 0 && p0.CurrentPageText == "Linha 1\nLinha 2\nLinha 3" && p0.NextPageText == "Linha 4 / Linha 5 / Linha 6",
                "FixedPage(N=3): line 0 yields page 0..2 and next preview 3..5");
            check(p1.CurrentPageText == p0.CurrentPageText && p2.CurrentPageText == p0.CurrentPageText,
                "FixedPage(N=3): lines 1 and 2 stay on the exact same page without sliding");
            check(p3.PageStart == 3 && p3.CurrentPageText == "Linha 4\nLinha 5\nLinha 6" && p3.NextPageText == "Linha 7 / Linha 8 / Linha 9",
                "FixedPage(N=3): line 3 swaps cleanly to page 3..5 with zero overlap");

            var q2 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 2, 4);
            var q4 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 4, 4);
            check(q2.PageStart == 0 && q2.CurrentPageText == "Linha 1\nLinha 2\nLinha 3\nLinha 4",
                "FixedPage(N=4): line 2 stays on page 0..3");
            check(q4.PageStart == 4 && q4.CurrentPageText == "Linha 5\nLinha 6\nLinha 7\nLinha 8" && q4.NextPageText == "Linha 9 / Linha 10",
                "FixedPage(N=4): line 4 swaps cleanly to page 4..7 with zero overlap");
        }

        // 2. Monotonic OCR forward bias: rejects backward chorus jump (e.g. 37 -> 25) without rewind.
        {
            var song = new List<string>();
            for (int i = 0; i < 45; i++)
            {
                if (i == 25) song.Add("Santo e poderoso Deus eterno");
                else if (i == 26) song.Add("Tua gloria enche toda a terra");
                else if (i == 37) song.Add("Ergue os olhos para o alto monte");
                else if (i == 38) song.Add("De onde vem o meu socorro agora");
                else song.Add($"Estrofe generica numero {i + 1} da cancao");
            }
            var earlierChorusOcr = "Santo poderoso Deus eterno\nTua gloria enche";
            var backwardBlocked = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
                song, earlierChorusOcr, hintLineIndex: 37, maxBlockLines: 3, enforceMonotonicForward: true);
            check(backwardBlocked is null || backwardBlocked.StartLine >= 36,
                "MonotonicOCR: rejects backward chorus jump from line 37 to line 25 without rewind");
        }

        // 3. end_playback (OnPlaybackEnded) does NOT leave ManualOverrideActive on next song.
        {
            var st = new LiveAutoProjectionState();
            st.ResetForVideo("songA");
            var d1 = st.OnMatchedBlock(0, 10, "Linha 1\nLinha 2", "Linha 3", 12.0, "ocr_matched");
            check(d1.ShouldProject && st.CanAutoProject, "EndPlaybackState: active song projects normally");
            st.OnPlaybackEnded();
            check(!st.ManualOverrideActive && st.CanAutoProject && string.IsNullOrEmpty(st.CurrentProjectedText),
                "EndPlaybackState: OnPlaybackEnded clears projection WITHOUT setting ManualOverrideActive");
            var dNext = st.OnMatchedBlock(0, 8, "Nova musica linha 1", "Nova musica linha 2", 4.0, "harmonic_structure");
            check(dNext.ShouldProject && st.BuildStatusLine().Contains("Harmonia/Estrutura"),
                "EndPlaybackState: next song auto-projects immediately with Harmonia/Estrutura status");
        }

        // 3b. UpdateCheckService.TryReadPeDateVersion reads PE version resource in <1ms on real yt-dlp.exe.
        {
            var ytPath = UpdateCheckService.ResolveYtDlpPath();
            if (!string.IsNullOrWhiteSpace(ytPath) && File.Exists(ytPath))
            {
                var peVer = UpdateCheckService.TryReadPeDateVersion(ytPath);
                check(!string.IsNullOrWhiteSpace(peVer) && System.Text.RegularExpressions.Regex.IsMatch(peVer, @"^[0-9]{4}\.[0-9]{1,2}\.[0-9]{1,2}$"),
                    $"UpdateCheckService.TryReadPeDateVersion: reads real yt-dlp.exe PE date version ({peVer ?? "null"})");
            }
        }

        // 3c. Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest blocks YouTube/Google ad endpoints without blocking normal playback.
        {
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://googleads.g.doubleclick.net/pagead/id")),
                "YouTubeAdBlock: blocks doubleclick.net");
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://www.youtube.com/api/stats/ads?adformat=15")),
                "YouTubeAdBlock: blocks /api/stats/ads");
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://www.youtube.com/pagead/interaction/?ai=1")),
                "YouTubeAdBlock: blocks /pagead/");
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://rr1---sn.googlevideo.com/videoplayback?expire=1&ctier=L&itag=140")),
                "YouTubeAdBlock: blocks googlevideo ad segment ctier=L");
            check(!Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://www.youtube.com/watch?v=nOOwJNR_EOU")),
                "YouTubeAdBlock: preserves normal YouTube watch URL");
            check(!Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://rr1---sn.googlevideo.com/videoplayback?expire=1&itag=140&mime=audio%2Fmp4")),
                "YouTubeAdBlock: preserves normal googlevideo videoplayback stream");
        }

        // 3d. Harmonic envelope on a 220s song with 41 lines spans full active song (~200s+) instead of compressing to ~150s.
        {
            var fortyOneLines = Enumerable.Range(1, 41).Select(i => $"Linha da estrofe numero {i} com ritmo normal").ToArray();
            var cues220 = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(Array.Empty<double>(), null, 0.25, 220.0, fortyOneLines);
            check(cues220.Count == 41 && cues220[0].Seconds >= 1.5 && cues220[0].Seconds <= 5.5 && cues220[^1].Seconds >= 195.0 && cues220[^1].Seconds < 220.0,
                $"Harmonic220s: 41 lines span {cues220[0].Seconds:F1}s..{cues220[^1].Seconds:F1}s across 220s song");
        }

        // 4. AlignPlainLyricsByHarmonicEnergyEnvelope produces monotonic, intro-aware cues across synthetic envelope.
        {
            // 180s synthetic song (720 frames at 0.25s hop): 16s quiet intro, active body 16..164s with section shift at 70s & 120s, fade outro 164..180s.
            const double hop = 0.25;
            int totalFrames = 720;
            var rms = new double[totalFrames];
            var chroma = new List<double[]>(totalFrames);
            for (int f = 0; f < totalFrames; f++)
            {
                double t = f * hop;
                rms[f] = t < 16.0 ? 0.02 : (t > 164.0 ? 0.03 : (Math.Abs(t - 70.0) < 2.0 ? 0.95 : 0.65));
                var c = new double[12];
                if (t < 70.0) { c[0] = 1.0; c[4] = 0.8; c[7] = 0.9; }
                else if (t < 120.0) { c[5] = 1.0; c[9] = 0.8; c[0] = 0.7; }
                else { c[7] = 1.0; c[11] = 0.8; c[2] = 0.9; }
                chroma.Add(c);
            }
            var plain = Enumerable.Range(1, 16).Select(i => $"Verso instrumental numero {i} com palavras claras").ToArray();
            var harmCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(rms, chroma, hop, 180.0, plain);
            bool strictlyMonotonic = harmCues.Count == plain.Length;
            for (int i = 1; i < harmCues.Count; i++)
                if (harmCues[i].Seconds <= harmCues[i - 1].Seconds) strictlyMonotonic = false;
            check(strictlyMonotonic, "HarmonicFallback: produces strictly monotonic cues for all plain lines");
            check(harmCues.Count > 0 && harmCues[0].Seconds >= 12.0 && harmCues[0].Seconds <= 22.0,
                $"HarmonicFallback: detects instrumental intro end (~16s, got {harmCues.FirstOrDefault()?.Seconds:F1}s)");
            check(harmCues.Count > 0 && harmCues[^1].Seconds <= 170.0,
                $"HarmonicFallback: finishes before outro fade-out (got {harmCues.LastOrDefault()?.Seconds:F1}s)");
        }

        // 5. Static-cover probe detection (MAD) & lyric-token probe check + UpdateCheckService yt-dlp path resolution.
        {
            var f1 = new byte[64 * 36];
            var f2 = new byte[64 * 36];
            var f3 = new byte[64 * 36];
            for (int i = 0; i < f1.Length; i++)
            {
                byte baseVal = (byte)((i * 7) % 200);
                f1[i] = baseVal;
                f2[i] = (byte)Math.Clamp(baseVal + (i % 3 == 0 ? 1 : 0), 0, 255);
                f3[i] = (byte)Math.Clamp(baseVal + (i % 5 == 0 ? 2 : 0), 0, 255);
            }
            check(FastLookaheadSyncService.IsStaticCoverSequence(new[] { f1, f2, f3 }),
                "StaticCoverProbe: near-identical frames detected as static cover");

            var lyricFrame = (byte[])f2.Clone();
            for (int i = 0; i < lyricFrame.Length; i += 2) lyricFrame[i] = 250;
            check(!FastLookaheadSyncService.IsStaticCoverSequence(new[] { f1, lyricFrame, f3 }),
                "StaticCoverProbe: changing lyric frames NOT classified as static cover");

            var plain = new[] { "Eu te louvo de todo coracao", "Tua graca me sustenta sempre" };
            check(FastLookaheadSyncService.HasAnyPlainLyricTokenMatch(new[] { "TUA GRACA ME SUSTENTA" }, plain),
                "LyricProbeTokens: matches when probe OCR contains lyric words");
            check(!FastLookaheadSyncService.HasAnyPlainLyricTokenMatch(new[] { "ALBUM INSTRUMENTAL VOL 2" }, plain),
                "LyricProbeTokens: rejects unrelated cover art text");

            var expectedLocalYtDlp = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Lyravoxen", "Tools", "yt-dlp.exe");
            var resolvedYtDlp = UpdateCheckService.ResolveYtDlpPath();
            if (File.Exists(expectedLocalYtDlp))
            {
                check(string.Equals(resolvedYtDlp, expectedLocalYtDlp, StringComparison.OrdinalIgnoreCase),
                    $"UpdateCheckService: resolves local Tools yt-dlp.exe cleanly (got '{resolvedYtDlp}')");
            }
            else
            {
                check(resolvedYtDlp is not null, "UpdateCheckService: ResolveYtDlpPath returns non-null cleanly");
            }
        }

        {
            var spec = FastLookaheadSyncService.CleanTrackAndArtistForSearch(
                "CHUVA DE VERAO - CICERO NOGUEIRA (PLAYBACK LEGENDADO 1 TOM ABAIXO)",
                "Canal Playbacks Gospel HD");
            check(spec.UploaderLooksLikePlaybackChannel,
                "FastLookahead: detects generic playback channel uploader");
            check(spec.PrimaryTrack.Equals("CHUVA DE VERAO", StringComparison.OrdinalIgnoreCase),
                "FastLookahead: strips playback/legendado/tom-abaixo noise from primary track");
            check(spec.PrimaryArtist.Equals("CICERO NOGUEIRA", StringComparison.OrdinalIgnoreCase),
                "FastLookahead: extracts artist from dash-separated playback title");
            check(spec.LrcLibQueries.Any(q =>
                    q.Track.Equals("CHUVA DE VERAO", StringComparison.OrdinalIgnoreCase) &&
                    q.Artist.Equals("CICERO NOGUEIRA", StringComparison.OrdinalIgnoreCase)),
                "FastLookahead: generates (track, artist) LRCLIB query from dash title");
            check(spec.VocalReferenceQueries.Any(q => q.Contains("CICERO NOGUEIRA", StringComparison.OrdinalIgnoreCase) && !q.Contains("PLAYBACK", StringComparison.OrdinalIgnoreCase)),
                "FastLookahead: generates clean vocal reference query without playback noise");
        }

        // 1. Fixed non-overlapping page blocks (N=3, N=4): zero overlap between pages.
        {
            var tenLines = Enumerable.Range(1, 10).Select(i => $"Linha {i}").ToArray();
            var p0 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 0, 3);
            var p1 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 1, 3);
            var p2 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 2, 3);
            var p3 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 3, 3);
            check(p0.PageStart == 0 && p0.CurrentPageText == "Linha 1\nLinha 2\nLinha 3" && p0.NextPageText == "Linha 4 / Linha 5 / Linha 6",
                "FixedPage(N=3): line 0 yields page 0..2 and next preview 3..5");
            check(p1.CurrentPageText == p0.CurrentPageText && p2.CurrentPageText == p0.CurrentPageText,
                "FixedPage(N=3): lines 1 and 2 stay on the exact same page without sliding");
            check(p3.PageStart == 3 && p3.CurrentPageText == "Linha 4\nLinha 5\nLinha 6" && p3.NextPageText == "Linha 7 / Linha 8 / Linha 9",
                "FixedPage(N=3): line 3 swaps cleanly to page 3..5 with zero overlap");

            var q2 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 2, 4);
            var q4 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 4, 4);
            check(q2.PageStart == 0 && q2.CurrentPageText == "Linha 1\nLinha 2\nLinha 3\nLinha 4",
                "FixedPage(N=4): line 2 stays on page 0..3");
            check(q4.PageStart == 4 && q4.CurrentPageText == "Linha 5\nLinha 6\nLinha 7\nLinha 8" && q4.NextPageText == "Linha 9 / Linha 10",
                "FixedPage(N=4): line 4 swaps cleanly to page 4..7 with zero overlap");
        }

        // 2. Monotonic OCR forward bias: rejects backward chorus jump (e.g. 37 -> 25) without rewind.
        {
            var song = new List<string>();
            for (int i = 0; i < 45; i++)
            {
                if (i == 25) song.Add("Santo e poderoso Deus eterno");
                else if (i == 26) song.Add("Tua gloria enche toda a terra");
                else if (i == 37) song.Add("Ergue os olhos para o alto monte");
                else if (i == 38) song.Add("De onde vem o meu socorro agora");
                else song.Add($"Estrofe generica numero {i + 1} da cancao");
            }
            var earlierChorusOcr = "Santo poderoso Deus eterno\nTua gloria enche";
            var backwardBlocked = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
                song, earlierChorusOcr, hintLineIndex: 37, maxBlockLines: 3, enforceMonotonicForward: true);
            check(backwardBlocked is null || backwardBlocked.StartLine >= 36,
                "MonotonicOCR: rejects backward chorus jump from line 37 to line 25 without rewind");
        }

        // 3. end_playback (OnPlaybackEnded) does NOT leave ManualOverrideActive on next song.
        {
            var st = new LiveAutoProjectionState();
            st.ResetForVideo("songA");
            var d1 = st.OnMatchedBlock(0, 10, "Linha 1\nLinha 2", "Linha 3", 12.0, "ocr_matched");
            check(d1.ShouldProject && st.CanAutoProject, "EndPlaybackState: active song projects normally");
            st.OnPlaybackEnded();
            check(!st.ManualOverrideActive && st.CanAutoProject && string.IsNullOrEmpty(st.CurrentProjectedText),
                "EndPlaybackState: OnPlaybackEnded clears projection WITHOUT setting ManualOverrideActive");
            var dNext = st.OnMatchedBlock(0, 8, "Nova musica linha 1", "Nova musica linha 2", 4.0, "harmonic_structure");
            check(dNext.ShouldProject && st.BuildStatusLine().Contains("Harmonia/Estrutura"),
                "EndPlaybackState: next song auto-projects immediately with Harmonia/Estrutura status");
        }

        // 3b. UpdateCheckService.TryReadPeDateVersion reads PE version resource in <1ms on real yt-dlp.exe.
        {
            var ytPath = UpdateCheckService.ResolveYtDlpPath();
            if (!string.IsNullOrWhiteSpace(ytPath) && File.Exists(ytPath))
            {
                var peVer = UpdateCheckService.TryReadPeDateVersion(ytPath);
                check(!string.IsNullOrWhiteSpace(peVer) && System.Text.RegularExpressions.Regex.IsMatch(peVer, @"^[0-9]{4}\.[0-9]{1,2}\.[0-9]{1,2}$"),
                    $"UpdateCheckService.TryReadPeDateVersion: reads real yt-dlp.exe PE date version ({peVer ?? "null"})");
            }
        }

        // 3c. Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest blocks YouTube/Google ad endpoints without blocking normal playback.
        {
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://googleads.g.doubleclick.net/pagead/id")),
                "YouTubeAdBlock: blocks doubleclick.net");
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://www.youtube.com/api/stats/ads?adformat=15")),
                "YouTubeAdBlock: blocks /api/stats/ads");
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://www.youtube.com/pagead/interaction/?ai=1")),
                "YouTubeAdBlock: blocks /pagead/");
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://rr1---sn.googlevideo.com/videoplayback?expire=1&ctier=L&itag=140")),
                "YouTubeAdBlock: blocks googlevideo ad segment ctier=L");
            check(!Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://www.youtube.com/watch?v=nOOwJNR_EOU")),
                "YouTubeAdBlock: preserves normal YouTube watch URL");
            check(!Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://rr1---sn.googlevideo.com/videoplayback?expire=1&itag=140&mime=audio%2Fmp4")),
                "YouTubeAdBlock: preserves normal googlevideo videoplayback stream");
        }

        // 3d. Harmonic envelope on a 220s song with 41 lines spans full active song (~200s+) instead of compressing to ~150s.
        {
            var fortyOneLines = Enumerable.Range(1, 41).Select(i => $"Linha da estrofe numero {i} com ritmo normal").ToArray();
            var cues220 = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(Array.Empty<double>(), null, 0.25, 220.0, fortyOneLines);
            check(cues220.Count == 41 && cues220[0].Seconds >= 1.5 && cues220[0].Seconds <= 5.5 && cues220[^1].Seconds >= 195.0 && cues220[^1].Seconds < 220.0,
                $"Harmonic220s: 41 lines span {cues220[0].Seconds:F1}s..{cues220[^1].Seconds:F1}s across 220s song");
        }

        // 4. AlignPlainLyricsByHarmonicEnergyEnvelope produces monotonic, intro-aware cues across synthetic envelope.
        {
            // 180s synthetic song (720 frames at 0.25s hop): 16s quiet intro, active body 16..164s with section shift at 70s & 120s, fade outro 164..180s.
            const double hop = 0.25;
            int totalFrames = 720;
            var rms = new double[totalFrames];
            var chroma = new List<double[]>(totalFrames);
            for (int f = 0; f < totalFrames; f++)
            {
                double t = f * hop;
                rms[f] = t < 16.0 ? 0.02 : (t > 164.0 ? 0.03 : (Math.Abs(t - 70.0) < 2.0 ? 0.95 : 0.65));
                var c = new double[12];
                if (t < 70.0) { c[0] = 1.0; c[4] = 0.8; c[7] = 0.9; }
                else if (t < 120.0) { c[5] = 1.0; c[9] = 0.8; c[0] = 0.7; }
                else { c[7] = 1.0; c[11] = 0.8; c[2] = 0.9; }
                chroma.Add(c);
            }
            var plain = Enumerable.Range(1, 16).Select(i => $"Verso instrumental numero {i} com palavras claras").ToArray();
            var harmCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(rms, chroma, hop, 180.0, plain);
            bool strictlyMonotonic = harmCues.Count == plain.Length;
            for (int i = 1; i < harmCues.Count; i++)
                if (harmCues[i].Seconds <= harmCues[i - 1].Seconds) strictlyMonotonic = false;
            check(strictlyMonotonic, "HarmonicFallback: produces strictly monotonic cues for all plain lines");
            check(harmCues.Count > 0 && harmCues[0].Seconds >= 12.0 && harmCues[0].Seconds <= 22.0,
                $"HarmonicFallback: detects instrumental intro end (~16s, got {harmCues.FirstOrDefault()?.Seconds:F1}s)");
            check(harmCues.Count > 0 && harmCues[^1].Seconds <= 170.0,
                $"HarmonicFallback: finishes before outro fade-out (got {harmCues.LastOrDefault()?.Seconds:F1}s)");
        }

        // 5. Static-cover probe detection (MAD) & lyric-token probe check + UpdateCheckService yt-dlp path resolution.
        {
            var f1 = new byte[64 * 36];
            var f2 = new byte[64 * 36];
            var f3 = new byte[64 * 36];
            for (int i = 0; i < f1.Length; i++)
            {
                byte baseVal = (byte)((i * 7) % 200);
                f1[i] = baseVal;
                f2[i] = (byte)Math.Clamp(baseVal + (i % 3 == 0 ? 1 : 0), 0, 255);
                f3[i] = (byte)Math.Clamp(baseVal + (i % 5 == 0 ? 2 : 0), 0, 255);
            }
            check(FastLookaheadSyncService.IsStaticCoverSequence(new[] { f1, f2, f3 }),
                "StaticCoverProbe: near-identical frames detected as static cover");

            var lyricFrame = (byte[])f2.Clone();
            for (int i = 0; i < lyricFrame.Length; i += 2) lyricFrame[i] = 250;
            check(!FastLookaheadSyncService.IsStaticCoverSequence(new[] { f1, lyricFrame, f3 }),
                "StaticCoverProbe: changing lyric frames NOT classified as static cover");

            var plain = new[] { "Eu te louvo de todo coracao", "Tua graca me sustenta sempre" };
            check(FastLookaheadSyncService.HasAnyPlainLyricTokenMatch(new[] { "TUA GRACA ME SUSTENTA" }, plain),
                "LyricProbeTokens: matches when probe OCR contains lyric words");
            check(!FastLookaheadSyncService.HasAnyPlainLyricTokenMatch(new[] { "ALBUM INSTRUMENTAL VOL 2" }, plain),
                "LyricProbeTokens: rejects unrelated cover art text");

            var expectedLocalYtDlp = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Lyravoxen", "Tools", "yt-dlp.exe");
            var resolvedYtDlp = UpdateCheckService.ResolveYtDlpPath();
            if (File.Exists(expectedLocalYtDlp))
            {
                check(string.Equals(resolvedYtDlp, expectedLocalYtDlp, StringComparison.OrdinalIgnoreCase),
                    $"UpdateCheckService: resolves local Tools yt-dlp.exe cleanly (got '{resolvedYtDlp}')");
            }
            else
            {
                check(resolvedYtDlp is not null, "UpdateCheckService: ResolveYtDlpPath returns non-null cleanly");
            }
        }

        {
            var spec = FastLookaheadSyncService.CleanTrackAndArtistForSearch(
                "NAO ME DEIXE ESQUECER VALESCA MAYSSA",
                "Marlon Cavalli");
            check(spec.LrcLibQueries.Any(q => q.Track.Equals("NAO ME DEIXE ESQUECER VALESCA MAYSSA", StringComparison.OrdinalIgnoreCase) && q.Artist == ""),
                "FastLookahead: generates free-text title-only LRCLIB query for unseparated titles");
            check(spec.LrcLibQueries.Any(q =>
                    q.Track.Equals("NAO ME DEIXE ESQUECER", StringComparison.OrdinalIgnoreCase) &&
                    q.Artist.Equals("VALESCA MAYSSA", StringComparison.OrdinalIgnoreCase)),
                "FastLookahead: generates generic trailing 2-word artist split for unseparated titles");
        }

        // 1. Fixed non-overlapping page blocks (N=3, N=4): zero overlap between pages.
        {
            var tenLines = Enumerable.Range(1, 10).Select(i => $"Linha {i}").ToArray();
            var p0 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 0, 3);
            var p1 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 1, 3);
            var p2 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 2, 3);
            var p3 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 3, 3);
            check(p0.PageStart == 0 && p0.CurrentPageText == "Linha 1\nLinha 2\nLinha 3" && p0.NextPageText == "Linha 4 / Linha 5 / Linha 6",
                "FixedPage(N=3): line 0 yields page 0..2 and next preview 3..5");
            check(p1.CurrentPageText == p0.CurrentPageText && p2.CurrentPageText == p0.CurrentPageText,
                "FixedPage(N=3): lines 1 and 2 stay on the exact same page without sliding");
            check(p3.PageStart == 3 && p3.CurrentPageText == "Linha 4\nLinha 5\nLinha 6" && p3.NextPageText == "Linha 7 / Linha 8 / Linha 9",
                "FixedPage(N=3): line 3 swaps cleanly to page 3..5 with zero overlap");

            var q2 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 2, 4);
            var q4 = LiveAutoProjectionEngine.BuildFixedPageBlock(tenLines, 4, 4);
            check(q2.PageStart == 0 && q2.CurrentPageText == "Linha 1\nLinha 2\nLinha 3\nLinha 4",
                "FixedPage(N=4): line 2 stays on page 0..3");
            check(q4.PageStart == 4 && q4.CurrentPageText == "Linha 5\nLinha 6\nLinha 7\nLinha 8" && q4.NextPageText == "Linha 9 / Linha 10",
                "FixedPage(N=4): line 4 swaps cleanly to page 4..7 with zero overlap");
        }

        // 2. Monotonic OCR forward bias: rejects backward chorus jump (e.g. 37 -> 25) without rewind.
        {
            var song = new List<string>();
            for (int i = 0; i < 45; i++)
            {
                if (i == 25) song.Add("Santo e poderoso Deus eterno");
                else if (i == 26) song.Add("Tua gloria enche toda a terra");
                else if (i == 37) song.Add("Ergue os olhos para o alto monte");
                else if (i == 38) song.Add("De onde vem o meu socorro agora");
                else song.Add($"Estrofe generica numero {i + 1} da cancao");
            }
            var earlierChorusOcr = "Santo poderoso Deus eterno\nTua gloria enche";
            var backwardBlocked = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
                song, earlierChorusOcr, hintLineIndex: 37, maxBlockLines: 3, enforceMonotonicForward: true);
            check(backwardBlocked is null || backwardBlocked.StartLine >= 36,
                "MonotonicOCR: rejects backward chorus jump from line 37 to line 25 without rewind");
        }

        // 3. end_playback (OnPlaybackEnded) does NOT leave ManualOverrideActive on next song.
        {
            var st = new LiveAutoProjectionState();
            st.ResetForVideo("songA");
            var d1 = st.OnMatchedBlock(0, 10, "Linha 1\nLinha 2", "Linha 3", 12.0, "ocr_matched");
            check(d1.ShouldProject && st.CanAutoProject, "EndPlaybackState: active song projects normally");
            st.OnPlaybackEnded();
            check(!st.ManualOverrideActive && st.CanAutoProject && string.IsNullOrEmpty(st.CurrentProjectedText),
                "EndPlaybackState: OnPlaybackEnded clears projection WITHOUT setting ManualOverrideActive");
            var dNext = st.OnMatchedBlock(0, 8, "Nova musica linha 1", "Nova musica linha 2", 4.0, "harmonic_structure");
            check(dNext.ShouldProject && st.BuildStatusLine().Contains("Harmonia/Estrutura"),
                "EndPlaybackState: next song auto-projects immediately with Harmonia/Estrutura status");
        }

        // 3b. UpdateCheckService.TryReadPeDateVersion reads PE version resource in <1ms on real yt-dlp.exe.
        {
            var ytPath = UpdateCheckService.ResolveYtDlpPath();
            if (!string.IsNullOrWhiteSpace(ytPath) && File.Exists(ytPath))
            {
                var peVer = UpdateCheckService.TryReadPeDateVersion(ytPath);
                check(!string.IsNullOrWhiteSpace(peVer) && System.Text.RegularExpressions.Regex.IsMatch(peVer, @"^[0-9]{4}\.[0-9]{1,2}\.[0-9]{1,2}$"),
                    $"UpdateCheckService.TryReadPeDateVersion: reads real yt-dlp.exe PE date version ({peVer ?? "null"})");
            }
        }

        // 3c. Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest blocks YouTube/Google ad endpoints without blocking normal playback.
        {
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://googleads.g.doubleclick.net/pagead/id")),
                "YouTubeAdBlock: blocks doubleclick.net");
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://www.youtube.com/api/stats/ads?adformat=15")),
                "YouTubeAdBlock: blocks /api/stats/ads");
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://www.youtube.com/pagead/interaction/?ai=1")),
                "YouTubeAdBlock: blocks /pagead/");
            check(Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://rr1---sn.googlevideo.com/videoplayback?expire=1&ctier=L&itag=140")),
                "YouTubeAdBlock: blocks googlevideo ad segment ctier=L");
            check(!Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://www.youtube.com/watch?v=nOOwJNR_EOU")),
                "YouTubeAdBlock: preserves normal YouTube watch URL");
            check(!Lyravoxen.Offline.BrowserRequestPolicy.IsYouTubeAdNetworkRequest(new Uri("https://rr1---sn.googlevideo.com/videoplayback?expire=1&itag=140&mime=audio%2Fmp4")),
                "YouTubeAdBlock: preserves normal googlevideo videoplayback stream");
        }

        // 3d. Harmonic envelope on a 220s song with 41 lines spans full active song (~200s+) instead of compressing to ~150s.
        {
            var fortyOneLines = Enumerable.Range(1, 41).Select(i => $"Linha da estrofe numero {i} com ritmo normal").ToArray();
            var cues220 = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(Array.Empty<double>(), null, 0.25, 220.0, fortyOneLines);
            check(cues220.Count == 41 && cues220[0].Seconds >= 1.5 && cues220[0].Seconds <= 5.5 && cues220[^1].Seconds >= 195.0 && cues220[^1].Seconds < 220.0,
                $"Harmonic220s: 41 lines span {cues220[0].Seconds:F1}s..{cues220[^1].Seconds:F1}s across 220s song");
        }

        // 4. AlignPlainLyricsByHarmonicEnergyEnvelope produces monotonic, intro-aware cues across synthetic envelope.
        {
            // 180s synthetic song (720 frames at 0.25s hop): 16s quiet intro, active body 16..164s with section shift at 70s & 120s, fade outro 164..180s.
            const double hop = 0.25;
            int totalFrames = 720;
            var rms = new double[totalFrames];
            var chroma = new List<double[]>(totalFrames);
            for (int f = 0; f < totalFrames; f++)
            {
                double t = f * hop;
                rms[f] = t < 16.0 ? 0.02 : (t > 164.0 ? 0.03 : (Math.Abs(t - 70.0) < 2.0 ? 0.95 : 0.65));
                var c = new double[12];
                if (t < 70.0) { c[0] = 1.0; c[4] = 0.8; c[7] = 0.9; }
                else if (t < 120.0) { c[5] = 1.0; c[9] = 0.8; c[0] = 0.7; }
                else { c[7] = 1.0; c[11] = 0.8; c[2] = 0.9; }
                chroma.Add(c);
            }
            var plain = Enumerable.Range(1, 16).Select(i => $"Verso instrumental numero {i} com palavras claras").ToArray();
            var harmCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(rms, chroma, hop, 180.0, plain);
            bool strictlyMonotonic = harmCues.Count == plain.Length;
            for (int i = 1; i < harmCues.Count; i++)
                if (harmCues[i].Seconds <= harmCues[i - 1].Seconds) strictlyMonotonic = false;
            check(strictlyMonotonic, "HarmonicFallback: produces strictly monotonic cues for all plain lines");
            check(harmCues.Count > 0 && harmCues[0].Seconds >= 12.0 && harmCues[0].Seconds <= 22.0,
                $"HarmonicFallback: detects instrumental intro end (~16s, got {harmCues.FirstOrDefault()?.Seconds:F1}s)");
            check(harmCues.Count > 0 && harmCues[^1].Seconds <= 170.0,
                $"HarmonicFallback: finishes before outro fade-out (got {harmCues.LastOrDefault()?.Seconds:F1}s)");
        }

        // 5. Static-cover probe detection (MAD) & lyric-token probe check + UpdateCheckService yt-dlp path resolution.
        {
            var f1 = new byte[64 * 36];
            var f2 = new byte[64 * 36];
            var f3 = new byte[64 * 36];
            for (int i = 0; i < f1.Length; i++)
            {
                byte baseVal = (byte)((i * 7) % 200);
                f1[i] = baseVal;
                f2[i] = (byte)Math.Clamp(baseVal + (i % 3 == 0 ? 1 : 0), 0, 255);
                f3[i] = (byte)Math.Clamp(baseVal + (i % 5 == 0 ? 2 : 0), 0, 255);
            }
            check(FastLookaheadSyncService.IsStaticCoverSequence(new[] { f1, f2, f3 }),
                "StaticCoverProbe: near-identical frames detected as static cover");

            var lyricFrame = (byte[])f2.Clone();
            for (int i = 0; i < lyricFrame.Length; i += 2) lyricFrame[i] = 250;
            check(!FastLookaheadSyncService.IsStaticCoverSequence(new[] { f1, lyricFrame, f3 }),
                "StaticCoverProbe: changing lyric frames NOT classified as static cover");

            var plain = new[] { "Eu te louvo de todo coracao", "Tua graca me sustenta sempre" };
            check(FastLookaheadSyncService.HasAnyPlainLyricTokenMatch(new[] { "TUA GRACA ME SUSTENTA" }, plain),
                "LyricProbeTokens: matches when probe OCR contains lyric words");
            check(!FastLookaheadSyncService.HasAnyPlainLyricTokenMatch(new[] { "ALBUM INSTRUMENTAL VOL 2" }, plain),
                "LyricProbeTokens: rejects unrelated cover art text");

            var expectedLocalYtDlp = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Lyravoxen", "Tools", "yt-dlp.exe");
            var resolvedYtDlp = UpdateCheckService.ResolveYtDlpPath();
            if (File.Exists(expectedLocalYtDlp))
            {
                check(string.Equals(resolvedYtDlp, expectedLocalYtDlp, StringComparison.OrdinalIgnoreCase),
                    $"UpdateCheckService: resolves local Tools yt-dlp.exe cleanly (got '{resolvedYtDlp}')");
            }
            else
            {
                check(resolvedYtDlp is not null, "UpdateCheckService: ResolveYtDlpPath returns non-null cleanly");
            }
        }

        {
            var spec = FastLookaheadSyncService.CleanTrackAndArtistForSearch(
                "Lugar Secreto | Gabriela Rocha (Playback Com Letra)",
                "Studio Louvor Oficial",
                "Playback legendado\nCantora: Gabriela Rocha\nTom original");
            check(spec.PrimaryTrack.Equals("Lugar Secreto", StringComparison.OrdinalIgnoreCase) &&
                  spec.PrimaryArtist.Equals("Gabriela Rocha", StringComparison.OrdinalIgnoreCase),
                "FastLookahead: parses pipe-separated title and strips Playback Com Letra");
        }

        {
            var today = new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Local);
            check(FastLookaheadSyncService.IsEligibleForBackgroundRequestPreparation(today.AddHours(-2), today),
                "FastLookahead: active today request is eligible for background preparation");
            check(!FastLookaheadSyncService.IsEligibleForBackgroundRequestPreparation(today.AddDays(-1), today),
                "FastLookahead: yesterday expired (red) request is skipped in background preparation");
            check(!FastLookaheadSyncService.IsEligibleForBackgroundRequestPreparation(today.AddDays(-5), today),
                "FastLookahead: old expired (red) request is skipped in background preparation");
            check(FastLookaheadSyncService.IsEligibleForBackgroundRequestPreparation(null, today),
                "FastLookahead: missing timestamp stays eligible (matches RequestCardFreshness active policy)");
        }

        {
            var lrc = "[00:12.50]Primeira frase da música\n[00:16.00]♪\n[00:18.25]Segunda frase limpa\n[00:24.00]Terceira frase limpa\n[00:30.10]Quarta frase limpa";
            var cues = FastLookaheadSyncService.ParseLrcSyncedLyrics(lrc);
            check(cues.Count == 4 && Math.Abs(cues[0].Seconds - 12.5) < 0.01 && cues[1].Text == "Segunda frase limpa",
                "FastLookahead: ParseLrcSyncedLyrics parses timestamps and skips musical-note-only lines");

            var spec = FastLookaheadSyncService.CleanTrackAndArtistForSearch("Chuva de Verão - Cícero Nogueira (Playback)", "Playbacks Gospel");
            double goodScore = FastLookaheadSyncService.ScoreLrcLibCandidate("Chuva de Verão", "Cícero Nogueira", 30, true, 240, 245, spec);
            double badScore = FastLookaheadSyncService.ScoreLrcLibCandidate("Outra Musica Nada A Ver", "Desconhecido", 30, true, 240, 245, spec);
            var topicSpec = FastLookaheadSyncService.CleanTrackAndArtistForSearch("Gratidão (Playback)", "Eliã Oliveira - Topic");
            double sameArtistScore = FastLookaheadSyncService.ScoreLrcLibCandidate("Gratidão", "Eliã Oliveira", 30, true, 240, 245, topicSpec);
            double wrongArtistShortTitle = FastLookaheadSyncService.ScoreLrcLibCandidate("Gratidão", "L7NNON", 100, true, 240, 245, topicSpec);
            check(topicSpec.PrimaryArtist.Equals("Eliã Oliveira", StringComparison.OrdinalIgnoreCase),
                "FastLookahead: strips YouTube - Topic suffix from artist name");
            check(sameArtistScore > 1.0 && wrongArtistShortTitle < 0.42,
                $"FastLookahead: rejects wrong-artist collision on short 1-word title (wrong={wrongArtistShortTitle:F2})");

            check(goodScore > 1.0 && badScore == 0,
                "FastLookahead: ScoreLrcLibCandidate strongly rewards matching track/artist and rejects unrelated candidates");

            // Bug 1: zero-overlap artist on 2-word title must return 0 (never match another artist's song).
            var staleSpec = FastLookaheadSyncService.CleanTrackAndArtistForSearch("Chuva de Verão", "Abdias Guilherme");
            double zeroOverlapTwoWord = FastLookaheadSyncService.ScoreLrcLibCandidate("Chuva de Verão", "Soweto", 59, true, 234, 233.6, staleSpec);
            check(zeroOverlapTwoWord == 0,
                $"FastLookahead: zero-overlap artist on 2-word title returns 0 (got={zeroOverlapTwoWord:F2})");

            // Bug 1: ResolveEffectiveTitleAndArtist prefers live YouTube oEmbed when cached artist conflicts.
            var oEmbedSample = new FastLookaheadSyncService.YouTubeOEmbedMetadata("Playback Legendado- Chuva de Verão Cicero Nogueira.", "Cícero Nogueira Oficial");
            var (effT, effA) = FastLookaheadSyncService.ResolveEffectiveTitleAndArtist("Chuva de Verão", "Abdias Guilherme", oEmbedSample);
            check(effT.Contains("Cicero Nogueira", StringComparison.OrdinalIgnoreCase) && effA.Contains("Cícero Nogueira", StringComparison.OrdinalIgnoreCase),
                "FastLookahead: ResolveEffectiveTitleAndArtist overrides conflicting stale cached artist with live oEmbed");

            // Bug 2: ParseYouTubeTimedTextXmlToCleanCues parses srv3 XML cleanly and skips noise/dups.
            var srv3Xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><timedtext format=\"3\"><body>" +
                "<p t=\"1600\" d=\"3000\"><s>[Música]</s></p>" +
                "<p t=\"5000\" d=\"4000\"><s>Ele nasceu</s><s t=\"500\"> para mudar</s></p>" +
                "<p t=\"6000\" d=\"4000\"><s>Ele nasceu para mudar</s></p>" +
                "<p t=\"10500\" d=\"4000\"><s>A minha história toda</s></p>" +
                "<p t=\"16000\" d=\"4000\"><s>Jesus nasceu &amp; é Natal</s></p>" +
                "<p t=\"21000\" d=\"4000\"><s>Glória a Deus nas alturas</s></p></body></timedtext>";
            var xmlCues = FastLookaheadSyncService.ParseYouTubeTimedTextXmlToCleanCues(srv3Xml);
            check(xmlCues.Count == 4 && Math.Abs(xmlCues[0].Seconds - 5.0) < 0.01 && xmlCues[0].Text == "Ele nasceu para mudar" && xmlCues[2].Text == "Jesus nasceu & é Natal",
                $"FastLookahead: ParseYouTubeTimedTextXmlToCleanCues parses srv3, decodes HTML, skips [Música] and rolling dups (count={xmlCues.Count})");

            // Bug 2: tightened TryCleanOcrFallback accepts clean 3+ word karaoke lines and rejects garbage.
            var cleanOcr = LiveAutoProjectionEngine.TryCleanOcrFallback("ELE NASCEU PARA MUDAR\nA MINHA HISTÓRIA TODA", "JESUS NASCEU É NATAL", "DÉBORA TEEN");
            var dirtyOcr1 = LiveAutoProjectionEngine.TryCleanOcrFallback(". pes\n1 A", "Não Me Deixe Esquecer", "Valesca Mayssa");
            var dirtyOcr2 = LiveAutoProjectionEngine.TryCleanOcrFallback("JESUS NASCEU É NATAL", "JESUS NASCEU É NATAL", "DÉBORA TEEN");
            check(cleanOcr == "ELE NASCEU PARA MUDAR\nA MINHA HISTÓRIA TODA" && dirtyOcr1 is null && dirtyOcr2 is null,
                "LiveAutoProjection: TryCleanOcrFallback accepts clean karaoke lines and rejects . pes / 1 A / title splash");
        }

        {
            var cleanLines = new[]
            {
                "Não é nada fácil ser constante",
                "Quando o cansaço está tão grande",
                "Que é quase impossível se manter de pé",
                "Ansiedade preocupações",
                "Lutando forte contra os leões",
                "Eu sei como é"
            };
            var samples = new List<(double Seconds, string OcrText)>
            {
                (2.5, "PLAYBACK LEGENDADO INSCREVA-SE NO CANAL"),
                (5.0, "Não é nada fácil ser constante\nQuando o cansaço está tão grande"),
                (7.5, "Não é nada fácil ser constante\nQuando o cansaço está tão grande"),
                (12.5, "Que é quase impossível se manter de pé\nAnsiedade preocupações"),
                (17.5, "www.canalplayback.com.br 01:23 / 04:10"),
                (20.0, "Lutando forte contra os leões\nEu sei como é")
            };

            var cues = FastLookaheadSyncService.BuildFrameOcrTimelineFromSamples(samples, cleanLines, leadSeconds: 0.35);
            check(cues.Count == 3,
                $"FastLookahead: BuildFrameOcrTimelineFromSamples produces 3 clean deduplicated cues (got {cues.Count})");
            check(cues.Count == 3 && cues[0].Seconds < cues[1].Seconds && cues[1].Seconds < cues[2].Seconds,
                "FastLookahead: BuildFrameOcrTimelineFromSamples enforces strict monotonic timestamps");
            check(cues.All(c => !c.Text.Contains("PLAYBACK", StringComparison.OrdinalIgnoreCase) && !c.Text.Contains("www.", StringComparison.OrdinalIgnoreCase)),
                "FastLookahead: BuildFrameOcrTimelineFromSamples never emits splash/watermark junk");
        }
        // Stage 3 unit test 1: Hymnal / Choir artist acceptance rule in Letras.mus.br matcher
        {
            var choirSpec = FastLookaheadSyncService.CleanTrackAndArtistForSearch(
                "Face a Face (Playback)",
                "Coral Orlando V.N. - Topic");
            check(FastLookaheadSyncService.HasChoirOrHymnalMarker(choirSpec),
                "FastLookahead: detects choir/hymnal marker in Coral uploader");
            check(FastLookaheadSyncService.StripHymnNumberFromTitle("Face a Face - 118") == "Face a Face",
                "FastLookahead: strips trailing hymn number from Harpa Crista title");
            check(FastLookaheadSyncService.IsLetrasMusBrCandidateVerified("Face a Face - 118", "Harpa Cristã", choirSpec),
                "FastLookahead: accepts Harpa Crista exact-title hymn for Coral uploader");
            check(FastLookaheadSyncService.IsLetrasMusBrCandidateVerified("Face a Face", "Hinário Adventista", choirSpec),
                "FastLookahead: accepts Hinario Adventista exact-title hymn for Coral uploader");
            check(!FastLookaheadSyncService.IsLetrasMusBrCandidateVerified("Face a Face", "Matheus & Kauan", choirSpec),
                "FastLookahead: still rejects non-hymnal unrelated artist for Coral uploader");

            var topicGratidao = FastLookaheadSyncService.CleanTrackAndArtistForSearch(
                "Gratidão (Playback)",
                "Eliã Oliveira - Topic");
            check(!FastLookaheadSyncService.IsLetrasMusBrCandidateVerified("Gratidão", "L7NNON", topicGratidao),
                "FastLookahead: still rejects wrong-artist collision Gratidao / L7NNON on Letras.mus.br");
            check(FastLookaheadSyncService.IsLetrasMusBrCandidateVerified("Gratidão", "Eliã Oliveira", topicGratidao),
                "FastLookahead: accepts matching artist Gratidao / Elia Oliveira on Letras.mus.br");

            var oneWordChoir = FastLookaheadSyncService.CleanTrackAndArtistForSearch(
                "Gratidão (Playback)",
                "Coral Igreja Central");
            check(!FastLookaheadSyncService.IsLetrasMusBrCandidateVerified("Gratidão - 10", "Harpa Cristã", oneWordChoir),
                "FastLookahead: hymnal rule requires >= 2 words in normalized title");
        }

        // Stage 3 unit test 2: WebVTT subtitle / auto-caption parser & rolling deduplicator
        {
            var vtt = @"WEBVTT
Kind: captions
Language: pt

00:00:01.000 --> 00:00:03.500
[Música] Inscreva-se no canal e deixe seu like!

00:00:10.000 --> 00:00:12.500
<c>Jesus</c><00:00:10.400><c> nasceu</c><00:00:11.000><c> é Natal</c>

00:00:12.500 --> 00:00:12.510
Jesus nasceu é Natal
 

00:00:12.510 --> 00:00:15.200
Jesus nasceu é Natal
Vamos todos juntos celebrar

00:00:15.200 --> 00:00:18.000
Vamos todos juntos celebrar
O Salvador do mundo chegou

00:00:18.500 --> 00:00:21.000
[Aplausos] ♪
Glória a Deus nas alturas

00:00:22.000 --> 00:00:25.000
Paz na terra aos homens de bem
";
            var cues = FastLookaheadSyncService.ParseWebVttToCleanCues(vtt);
            check(cues.Count == 5,
                $"FastLookahead: ParseWebVttToCleanCues deduplicates rolling captions and strips spam/tags (got {cues.Count})");
            check(cues.Count >= 5 &&
                  cues[0].Text == "Jesus nasceu é Natal" &&
                  cues[1].Text == "Vamos todos juntos celebrar" &&
                  cues[2].Text == "O Salvador do mundo chegou" &&
                  cues[3].Text == "Glória a Deus nas alturas" &&
                  cues[4].Text == "Paz na terra aos homens de bem",
                "FastLookahead: ParseWebVttToCleanCues preserves exact clean Portuguese lyric lines");
            check(cues.All(c => !c.Text.Contains("<c>") && !c.Text.Contains("[Música]") && !c.Text.Contains("Inscreva")),
                "FastLookahead: ParseWebVttToCleanCues removes VTT tags, sound brackets, and channel spam");
            check(cues.Zip(cues.Skip(1)).All(p => p.Second.Seconds > p.First.Seconds),
                "FastLookahead: ParseWebVttToCleanCues emits strictly monotonic timestamps");
        }

        // Stage 3 unit test 3: Vocal-Whisper-to-plain-lyrics monotonic matcher
        {
            var officialLines = new[]
            {
                "Senhor eu venho aqui te agradecer",
                "Por tudo que fizeste em minha vida",
                "Não há palavras para descrever",
                "A tua graça que me sustenta",
                "Em meio às lutas pude perceber",
                "Que tua mão jamais me abandonou"
            };
            var whisperSegs = new List<FastLookaheadSyncService.WhisperTranscriptSegment>
            {
                new(12.0, 15.2, "Senhor eu venho aqui te agradecê"), // minor singing typo
                new(15.5, 18.8, "Por tudo que fizeste em minha vida"),
                new(19.0, 21.0, "Não há palavras"),
                new(21.2, 23.0, "para descrever"),
                new(24.0, 27.5, "A tua graça que me sustenta"),
                new(28.0, 31.5, "Em meio às lutas pude perceber Que tua mão jamais me abandonou")
            };
            var matched = FastLookaheadSyncService.AlignWhisperSegmentsToPlainLyrics(whisperSegs, officialLines);
            check(matched.Count >= 4,
                $"FastLookahead: AlignWhisperSegmentsToPlainLyrics matches >= 4 monotonic cues (got {matched.Count})");
            check(matched.All(c => !c.Text.Contains("agradecê", StringComparison.OrdinalIgnoreCase)),
                "FastLookahead: AlignWhisperSegmentsToPlainLyrics always emits clean official lyrics, never raw Whisper text");
            check(matched.Zip(matched.Skip(1)).All(p => p.Second.Seconds > p.First.Seconds),
                "FastLookahead: AlignWhisperSegmentsToPlainLyrics emits strictly monotonic cue times");
        }
    }

    private static async Task<IReadOnlyList<FastLookaheadSyncService.WhisperTranscriptSegment>> TranscribeWavNativeCpuNoAvxAsync(
        string wavPath, string[] cleanPlainLines, CancellationToken ct)
    {
        var list = new List<FastLookaheadSyncService.WhisperTranscriptSegment>();
        var realLocalAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var modelPath = Path.Combine(realLocalAppData, "Lyravoxen", "Models", "ggml-base.bin");
        if (!File.Exists(modelPath) || !File.Exists(wavPath)) return list;

        if (!RuntimeOptions.LoadedLibrary.HasValue)
            RuntimeOptions.RuntimeLibraryOrder = new List<RuntimeLibrary> { RuntimeLibrary.CpuNoAvx };

        var prompt = string.Join(" ", cleanPlainLines.Take(16));
        if (prompt.Length > 400) prompt = prompt[..400];

        using var factory = WhisperFactory.FromPath(modelPath);
        var builder = factory.CreateBuilder()
            .WithLanguage("pt")
            .WithThreads(2);
        if (!string.IsNullOrWhiteSpace(prompt))
            builder.WithPrompt(prompt);

        await using var processor = builder.Build();
        await using var stream = File.OpenRead(wavPath);
        await foreach (var seg in processor.ProcessAsync(stream, ct))
        {
            ct.ThrowIfCancellationRequested();
            var text = seg.Text?.Trim();
            if (string.IsNullOrWhiteSpace(text)) continue;
            list.Add(new FastLookaheadSyncService.WhisperTranscriptSegment(
                seg.Start.TotalSeconds, seg.End.TotalSeconds, text));
        }
        return list;
    }

    public static async Task RunRealBenchmarkAsync(string videoIdsCsv, string tessFolder)
    {
        var realLocalAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var ytDlp = Path.Combine(realLocalAppData, "Lyravoxen", "Tools", "yt-dlp.exe");
        var ffmpegPathFile = Path.Combine(realLocalAppData, "Lyravoxen", "ffmpeg.path");
        var ffmpeg = File.Exists(ffmpegPathFile) ? File.ReadAllText(ffmpegPathFile).Trim() : FastLookaheadSyncService.ResolveFfmpegPath();

        Console.WriteLine($"BENCHMARK_ENV ytDlp={File.Exists(ytDlp)} ffmpeg={File.Exists(ffmpeg)} tess={File.Exists(Path.Combine(tessFolder, "libtesseract-5.dll"))}");
        var ids = videoIdsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var videoId in ids)
        {
            var sw = Stopwatch.StartNew();
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(140));
            try
            {
                var meta = await FastLookaheadSyncService.FetchVideoMetadataQuickAsync(ytDlp, videoId, cts.Token);
                if (meta is null)
                {
                    Console.WriteLine($"RESULT|{videoId}|META_FAILED||||{sw.Elapsed.TotalSeconds:F1}s|0|metadata_unavailable|");
                    continue;
                }

                var spec = FastLookaheadSyncService.CleanTrackAndArtistForSearch(meta.Title, meta.Uploader, meta.Description);
                var (bestTimed, bestPlain) = await FastLookaheadSyncService.SearchBestLrcLibAsync(spec, meta.DurationSeconds, cts.Token);

                var chosenPlain = bestTimed?.PlainLyrics ?? bestPlain?.PlainLyrics ?? "";
                string plainSource = string.IsNullOrWhiteSpace(chosenPlain) ? "none" : "lrclib";
                string letrasLabel = "";

                // LRCLIB has no verified match: try the generic Letras.mus.br plain-lyrics fallback,
                // then feed that clean text into the same fast frame-OCR lookahead below.
                if (bestTimed is null && string.IsNullOrWhiteSpace(chosenPlain))
                {
                    var letras = await FastLookaheadSyncService.SearchBestLetrasMusBrPlainAsync(spec, cts.Token);
                    if (letras is not null && !string.IsNullOrWhiteSpace(letras.PlainLyrics))
                    {
                        chosenPlain = letras.PlainLyrics;
                        plainSource = "letras";
                        letrasLabel = letras.TrackName + "/" + letras.ArtistName;
                    }
                }
                var plainLines = chosenPlain.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n')
                    .Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
                var rawCues = bestTimed?.TimedCues?.ToList() ?? new List<LyricCue>();

                List<LyricCue>? finalCues = null;
                string method = "failed";
                string detail = "";

                if (rawCues.Count >= 4)
                {
                    var tempDir = Path.Combine(Path.GetTempPath(), "lyra-bench-" + videoId + "-" + Guid.NewGuid().ToString("N")[..6]);
                    Directory.CreateDirectory(tempDir);
                    try
                    {
                        var pbWav = await FastLookaheadSyncService.DownloadAudioToWavAsync(
                            ytDlp, ffmpeg, $"https://www.youtube.com/watch?v={videoId}", Path.Combine(tempDir, "pb"), cts.Token);
                        string? refWav = null;
                        if (pbWav is not null)
                        {
                            foreach (var vq in spec.VocalReferenceQueries.Take(1))
                            {
                                refWav = await FastLookaheadSyncService.DownloadAudioToWavAsync(
                                    ytDlp, ffmpeg, $"ytsearch1:{vq}", Path.Combine(tempDir, "ref_" + Guid.NewGuid().ToString("N")[..4]), cts.Token);
                                if (refWav is not null) break;
                            }
                        }

                        if (pbWav is not null && refWav is not null)
                        {
                            var refFrames = FastLookaheadSyncService.ExtractTemporalChromaFramesFromWav16Pcm(refWav, 0.25, cts.Token);
                            var pbFrames = FastLookaheadSyncService.ExtractTemporalChromaFramesFromWav16Pcm(pbWav, 0.25, cts.Token);
                            if (refFrames.Count >= 20 && pbFrames.Count >= 20)
                            {
                                var segs = new List<VocalReferenceSegment>();
                                for (int i = 0; i < rawCues.Count; i++)
                                {
                                    double s = rawCues[i].Seconds;
                                    double e = i + 1 < rawCues.Count ? Math.Max(s + 1.5, rawCues[i + 1].Seconds) : s + 4.0;
                                    segs.Add(new VocalReferenceSegment($"s{i}", $"o{i}", s, Math.Min(e, s + 10.0)));
                                }
                                var aligned = PlaybackReferenceAlignmentService.AlignSegments(refFrames, pbFrames, segs, minimumSimilarity: 0.65, minimumMargin: 0.03, cancellationToken: cts.Token);
                                if (aligned.IsComparable && aligned.Map is not null)
                                {
                                    var mapped = new List<LyricCue>();
                                    foreach (var rc in rawCues)
                                    {
                                        if (PlaybackReferenceMapper.TryMapPlaybackSeconds(aligned.Map, rc.Seconds, out var ms) &&
                                            double.IsFinite(ms) && ms >= 0)
                                        {
                                            mapped.Add(new LyricCue { Seconds = Math.Round(ms, 3), Text = rc.Text.Trim() });
                                        }
                                    }
                                    if (mapped.Count >= 4)
                                    {
                                        finalCues = mapped;
                                        method = "audio_ref_12st";
                                        detail = $"refMatch={bestTimed!.TrackName}/{bestTimed.ArtistName} score={bestTimed.Score:F2}";
                                    }
                                }
                            }
                        }
                    }
                    finally
                    {
                        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
                    }
                }

                if (finalCues is null && plainLines.Length >= 4 && File.Exists(Path.Combine(tessFolder, "libtesseract-5.dll")))
                {
                    var ocrCues = await FastLookaheadSyncService.RunFastFrameOcrLookaheadAsync(
                        ytDlp, ffmpeg, videoId, plainLines,
                        (png, token) => FastLookaheadSyncService.ExtractTextFromTesseractTsv(Native438.Recognize(tessFolder, png, token)),
                        sampleStepSeconds: 2.5,
                        cts.Token);
                    if (ocrCues.Count >= 4)
                    {
                        finalCues = ocrCues;
                        method = "fast_frame_ocr";
                        detail = $"ocr_cues={ocrCues.Count} plainLines={plainLines.Length} plainSource={plainSource}" + (plainSource == "letras" ? $" letras={letrasLabel}" : "");
                    }
                }

                // Stage 3 fallback A: Still-cover playback -> Native C# Whisper.net (CpuNoAvx, 2 threads) + 12-semitone chroma
                if (finalCues is null && plainLines.Length >= 4)
                {
                    var (wCues, wDetail) = await FastLookaheadSyncService.RunVocalWhisperAndChromaAlignmentAsync(
                        ytDlp, ffmpeg, videoId, spec, plainLines, localOfflinePath: null,
                        (wavPath, token) => TranscribeWavNativeCpuNoAvxAsync(wavPath, plainLines, token),
                        cts.Token);
                    if (wCues.Count >= 4)
                    {
                        finalCues = wCues;
                        method = "vocal_whisper_12st";
                        detail = (plainSource == "letras" ? $"letras={letrasLabel} " : "") + wDetail;
                    }
                    else if (string.IsNullOrWhiteSpace(detail))
                    {
                        detail = wDetail;
                    }
                }

                // Stage 3 fallback B: Neither LRCLIB nor Letras.mus.br returned verified lyrics -> YouTube pt captions (.vtt)
                if (finalCues is null && plainLines.Length == 0)
                {
                    var (ytCues, ytDetail) = await FastLookaheadSyncService.RunYouTubeCaptionsFallbackAsync(ytDlp, videoId, cts.Token);
                    if (ytCues.Count >= 4)
                    {
                        finalCues = ytCues;
                        method = "yt_captions";
                        detail = ytDetail;
                    }
                    else
                    {
                        detail = ytDetail;
                    }
                }

                if (finalCues is null && rawCues.Count >= 4)
                {
                    double lastSec = rawCues[^1].Seconds;
                    bool durOk = meta.DurationSeconds <= 0 ||
                        (lastSec <= meta.DurationSeconds + 8.0 && Math.Abs(meta.DurationSeconds - lastSec) <= Math.Max(45.0, meta.DurationSeconds * 0.28));
                    if (durOk)
                    {
                        finalCues = rawCues;
                        method = "lrclib_timed";
                        detail = $"lrclib={bestTimed!.TrackName}/{bestTimed.ArtistName} score={bestTimed.Score:F2}";
                    }
                }

                string sample = "";
                if (finalCues is { Count: >= 2 })
                {
                    var s0 = finalCues[0].Text.Replace("\n", " / ").Replace("|", " ");
                    var s1 = finalCues[1].Text.Replace("\n", " / ").Replace("|", " ");
                    sample = $"[{finalCues[0].Seconds:F1}s] {s0} ;; [{finalCues[1].Seconds:F1}s] {s1}";
                }
                else
                {
                    var baseDetail = plainLines.Length == 0 ? "no_lrclib_match_and_no_letras_match" : $"plain_only({plainLines.Length}_lines,{plainSource})";
                    detail = string.IsNullOrWhiteSpace(detail) ? baseDetail : $"{baseDetail}|{detail}";
                }

                string lrcStatus = bestTimed is not null ? $"TIMED({rawCues.Count})" : (plainSource == "letras" ? $"LETRAS_PLAIN({plainLines.Length})" : (plainLines.Length > 0 ? $"PLAIN({plainLines.Length})" : "NONE"));
                Console.WriteLine($"RESULT|{videoId}|{spec.PrimaryTrack.Replace("|"," ")} — {spec.PrimaryArtist.Replace("|"," ")}|{lrcStatus}|{method}|{sw.Elapsed.TotalSeconds:F1}s|{finalCues?.Count ?? 0}|{detail}|{sample}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"RESULT|{videoId}|ERROR|||{sw.Elapsed.TotalSeconds:F1}s|0|{ex.GetType().Name}:{ex.Message.Replace("|"," ")}|");
            }
        }
    }
}
