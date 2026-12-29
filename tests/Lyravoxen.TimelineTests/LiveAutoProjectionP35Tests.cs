using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class LiveAutoProjectionP35Tests
{
    public static void Run(Action<bool, string> check)
    {
        TestOcrMatcherGluedAndPartialCards(check);
        TestNoisyKaraokeCardsWithWatermarkJunk(check);
        TestOcrFallbackQualityFilter(check);
        TestAutoProjectionStateMachine(check);
        TestAutoLearnedLibraryStoreCaseSensitiveSidecar(check);
    }

    private static void TestOcrMatcherGluedAndPartialCards(Action<bool, string> check)
    {
        var lyricLines = new[]
        {
            "Não é nada fácil ser constante",
            "Quando o cansaço está tão grande",
            "Que é quase impossível de continuar",
            "Ansiedade, preocupações",
            "Me fazem perder a direção",
            "Não me deixe esquecer quem eu sou em Ti",
            "Que o Teu amor me alcançou"
        };

        // 1. Real-world OCR pattern: glued word ("quaselimpossível") + dropped word ("continuar") + smart quotes.
        var gluedCard = "\"\nQue é quaselimpossível\nde\n“Ansiedade,\npreocupações ”";
        var m1 = LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyricLines, gluedCard, hintLineIndex: 0, maxBlockLines: 2);
        check(m1 is not null, "P35 matcher resolves glued+partial OCR card");
        check(m1 is not null && m1.StartLine == 2, "P35 matcher aligns glued card to exact clean lyric start line");
        check(m1 is not null && m1.CleanBlockText == "Que é quase impossível de continuar\nAnsiedade, preocupações",
            "P35 matcher outputs CLEAN full lyric block instead of raw OCR fragments");
        check(m1 is not null && m1.NextBlockText.Contains("Me fazem perder a direção"),
            "P35 matcher computes clean NextBlockText preview");

        // 2. Partial karaoke OCR card (only 3 surviving words across 2 lines, unique in song).
        var partialCard = "Não\nQuando\ngrande”";
        var m0 = LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyricLines, partialCard, hintLineIndex: 0, maxBlockLines: 2);
        check(m0 is not null && m0.StartLine == 0 && m0.CleanBlockText.Contains("Não é nada fácil ser constante"),
            "P35 matcher resolves partial 3-word karaoke card cleanly when unique");

        // 3. Unrelated text must NOT false-match.
        var unrelated = "Inscreva-se no canal e ative o sininho agora";
        var mBad = LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyricLines, unrelated, hintLineIndex: 0, maxBlockLines: 2);
        check(mBad is null, "P35 matcher rejects unrelated OCR text without false positive");

        // 4. Repeated chorus forward continuity: when hintLineIndex is near chorus #2, advance forward.
        var repeatedLyrics = new[]
        {
            "Verso um da canção",
            "Santo és Tu Senhor para sempre",
            "Teu nome é grande na terra",
            "Verso dois continua aqui",
            "Santo és Tu Senhor para sempre",
            "Teu nome é grande na terra"
        };
        var chorusCard = "Santo és Tu Senhor\nTeu nome é grande";
        var mChorus2 = LiveAutoProjectionEngine.MatchOcrCardToLyrics(repeatedLyrics, chorusCard, hintLineIndex: 3, maxBlockLines: 2);
        check(mChorus2 is not null && mChorus2.StartLine == 4,
            "P35 matcher prefers forward chorus occurrence based on hintLineIndex");
    }

    private static void TestNoisyKaraokeCardsWithWatermarkJunk(Action<bool, string> check)
    {
        var lyrics = new[]
        {
            "Não é nada fácil ser constante",
            "Quando o cansaço está tão grande",
            "Que é quase impossível se manter de pé",
            "Ansiedade, preocupações",
            "Quero trazer à memória",
            "Tudo que o Senhor já fez",
            "E a minha fé se renova",
            "De que eu viverei milagres mais uma vez",
            "Eu sei que eu vou viver",
            "Por tantas coisas já passei",
            "Mas eu sobrevivi",
            "Eu já sorri e já chorei",
            "Mas olha eu aqui",
            "E não é porque sou forte",
            "Ou fiz por merecer",
            "Mas é por causa da sua misericórdia",
            "E disso não posso me esquecer",
            "Não me deixe esquecer, Senhor",
            "De tudo que eu já vivi",
            "Se não fosse a sua mão",
            "Eu nem estaria aqui"
        };

        var watermarkCard = "Quero\n“tudo o\nEa minha\nDe que eu viverei milagres.\n. pes\n1 A";
        var m1 = LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyrics, watermarkCard, 0, 2);
        check(m1 is not null && m1.StartLine == 4,
            "P35 matcher ignores trailing watermark junk (. pes / 1 A) and matches clean chorus block");
        check(m1 is not null && !m1.CleanBlockText.Contains("pes") && m1.CleanBlockText.StartsWith("Quero trazer"),
            "P35 matcher returns clean official lyric block, never watermark text");

        var partial = "Por já passei,\neu\nchorei,";
        var m2 = LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyrics, partial, 8, 2);
        check(m2 is not null && m2.StartLine == 9,
            "P35 matcher resolves partial multi-line karaoke card with missing words");

        var glued = "Enão forte\nfiz\nMas é\nda Suamisericórdia\ndisso não possoime";
        var m3 = LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyrics, glued, 12, 2);
        check(m3 is not null && m3.StartLine == 13,
            "P35 matcher resolves glued OCR words across stacked karaoke lines");

        var glued2 = "Enão forte\nfiz\n'Mas é poncausa\nda\nE disso não possoime esquecer”";
        var m4 = LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyrics, glued2, 13, 2);
        check(m4 is not null && m4.StartLine == 13,
            "P35 matcher resolves noisy glued card with OCR substitutions");

        var chorus = "Nãojme deixelesquecer, Senhor,\nSenão fosse Mão,\neu";
        var m5 = LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyrics, chorus, 16, 2);
        check(m5 is not null && m5.StartLine == 17,
            "P35 matcher resolves glued chorus card");

        var overlay = "NAO ESQUECERVA 4) E)\nQuero\nminha renova\n“De que";
        var m6 = LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyrics, overlay, 4, 2);
        check(m6 is null || m6.StartLine == 4,
            "P35 matcher with title overlay either matches the chorus or rejects, never another block");

        check(LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyrics, ". pes\n1 A\n2 B", 0, 2) is null,
            "P35 matcher rejects watermark-only card");
        check(LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyrics, "Inscreva-se no canal\nAtive o sininho\nObrigado", 0, 2) is null,
            "P35 matcher still rejects unrelated overlay text");
        check(LiveAutoProjectionEngine.MatchOcrCardToLyrics(lyrics, "Bom dia igreja\nVamos orar juntos\nHoje", 0, 2) is null,
            "P35 matcher rejects unrelated speech text");
    }

    private static void TestOcrFallbackQualityFilter(Action<bool, string> check)
    {
        check(LiveAutoProjectionEngine.TryCleanOcrFallback("PLAYBACK LEGENDADO OFICIAL CANAL", "Música", "Artista") is null,
            "P35 OCR fallback rejects watermark/channel splash text");
        check(LiveAutoProjectionEngine.TryCleanOcrFallback("01:23 / 04:10", "Música", "Artista") is null,
            "P35 OCR fallback rejects player clock chrome");
        check(LiveAutoProjectionEngine.TryCleanOcrFallback("Não me deixe esquecer", "Não me deixe esquecer", "Valesca") is null,
            "P35 OCR fallback rejects bare track title splash");

        var good = LiveAutoProjectionEngine.TryCleanOcrFallback("“Quando o cansaço está tão grande”", "Outra", "Artista");
        check(good == "Quando o cansaço está tão grande",
            "P35 OCR fallback cleans quotes and accepts genuine multi-word lyric line");
    }

    private static void TestAutoProjectionStateMachine(Action<bool, string> check)
    {
        var state = new LiveAutoProjectionState();
        state.ResetForVideo("LQTGoAQFgwI");
        check(state.Enabled && state.CanAutoProject, "P35 state starts enabled and ready");

        // Fallback projects when no clean lyric matched yet.
        var dFallback = state.OnFallbackOcr("Quando o cansaço está tão grande", playbackSeconds: 30.0);
        check(dFallback.ShouldProject && dFallback.Source == "ocr_fallback",
            "P35 state allows clean OCR fallback before catalog lyric matches");

        // Clean full lyric match overrides fallback and blocks future raw OCR fallback.
        var dClean = state.OnMatchedBlock(2, 79, "Que é quase impossível de continuar\nAnsiedade, preocupações",
            "Me fazem perder a direção", playbackSeconds: 36.0, source: "ocr_matched");
        check(dClean.ShouldProject && dClean.Source == "ocr_matched",
            "P35 state upgrades cleanly to full matched lyric block");
        var dBlockedFallback = state.OnFallbackOcr("Outro fragmento OCR qualquer", playbackSeconds: 38.0);
        check(!dBlockedFallback.ShouldProject,
            "P35 state enforces clean-lyric-over-OCR priority once matched");

        // Instrumental gap clearing after > 9s without lyric activity.
        check(!state.EvaluateInstrumentalGap(playbackSeconds: 42.0, gapThresholdSeconds: 9.0),
            "P35 state does not clear before gap threshold");
        check(state.EvaluateInstrumentalGap(playbackSeconds: 46.0, gapThresholdSeconds: 9.0),
            "P35 state clears projection during sustained instrumental gap");
        check(state.IsClearedForGap && string.IsNullOrEmpty(state.CurrentProjectedText),
            "P35 state marks gap cleared and empties current text");

        // Manual R1/R2 override immediately blocks auto-projection until resumed.
        state.NotifyManualOverride();
        check(!state.CanAutoProject, "P35 manual R1/R2 override immediately pauses auto-projection");
        var dWhileManual = state.OnMatchedBlock(4, 79, "Me fazem perder a direção", "—", playbackSeconds: 50.0, source: "ocr_matched");
        check(!dWhileManual.ShouldProject, "P35 never overrides manual R1/R2 projection");

        // Disable toggle also stops auto-projection.
        state.ResumeAuto();
        state.SetEnabled(false);
        check(!state.CanAutoProject, "P35 toggle OFF disables auto-projection");
    }

    private static void TestAutoLearnedLibraryStoreCaseSensitiveSidecar(Action<bool, string> check)
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "lyravoxen-p35-store-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var sidecarPath = Path.Combine(tempDir, "library-auto-learned.json");
            var fakeLibraryPath = Path.Combine(tempDir, "library.json");
            File.WriteAllText(fakeLibraryPath, "PROTECTED-ORIGINAL");

            var store = new AutoLearnedLibraryStore(sidecarPath);
            var saved = store.Save(new AutoLearnedEntry
            {
                VideoId = "LQTGoAQFgwI",
                TrackName = "Não Me Deixe Esquecer",
                Artist = "Valesca Mayssa",
                Source = "ocr_live",
                FullLyrics = "Linha 1\nLinha 2",
                DurationSeconds = 372.0,
                Cues = new List<LyricCue>
                {
                    new() { Seconds = 35.7, Text = "Linha 2", NeedsReview = true },
                    new() { Seconds = 30.3, Text = "Linha 1", NeedsReview = false }
                }
            });
            check(saved && File.Exists(sidecarPath), "P35 sidecar saves atomically to library-auto-learned.json");
            check(File.ReadAllText(fakeLibraryPath) == "PROTECTED-ORIGINAL",
                "P35 sidecar never touches library.json");

            // Reload from disk with a fresh store instance.
            var reloaded = new AutoLearnedLibraryStore(sidecarPath);
            var exact = reloaded.TryGet("LQTGoAQFgwI");
            var wrongCase = reloaded.TryGet("lqtgoaqfgwi");
            check(exact is not null && exact.Cues.Count == 2 && exact.Cues[0].Seconds == 30.3 && !exact.Cues[1].NeedsReview,
                "P35 sidecar reloads exact VideoId sorted cues cleanly");
            check(wrongCase is null,
                "P35 sidecar enforces strict case-sensitive VideoId lookup");
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }

        // === Adaptive Rhythm-Aware Fixed-Block Page-Turn Tests ===
        var fastCues = new List<LyricCue>
        {
            new() { Seconds = 10.0, Text = "Linha 1" },
            new() { Seconds = 11.6, Text = "Linha 2" },
            new() { Seconds = 13.2, Text = "Linha 3" },
            new() { Seconds = 14.8, Text = "Linha 4" }, // last line of block 0, dur = 1.6s (fast!)
            new() { Seconds = 16.4, Text = "Linha 5" }, // start of block 1
            new() { Seconds = 18.0, Text = "Linha 6" },
            new() { Seconds = 19.6, Text = "Linha 7" },
            new() { Seconds = 21.2, Text = "Linha 8" }
        };
        // At 15.40s (37.5% through 1.6s last line 4, before 45% min hold): MUST hold block 0!
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(fastCues, 15.40, 4) == 3,
            "Adaptive block turn holds fast 4th line before 45% min hold");
        // At 15.90s (69% through 1.6s last line 4, 0.50s before next block, outside 0.22-0.34s target lead): still holds block 0!
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(fastCues, 15.90, 4) == 3,
            "Adaptive block turn holds fast 4th line outside 0.22-0.34s lead");
        // At 16.16s (85% through last line 4, 0.24s before next block, inside 0.22-0.34s lead): turns to block 1!
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(fastCues, 16.16, 4) == 4,
            "Adaptive block turn advances fast 4th line inside 0.22-0.34s lead");
        // At 16.22s (89% through last line 4, 0.18s before next block): already on block 1!
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(fastCues, 16.22, 4) == 4,
            "Adaptive block turn is already on next block before its start on fast lines");

        var sustainedCues = new List<LyricCue>
        {
            new() { Seconds = 10.0, Text = "Linha 1" },
            new() { Seconds = 13.0, Text = "Linha 2" },
            new() { Seconds = 16.0, Text = "Linha 3" },
            new() { Seconds = 19.0, Text = "Linha 4" }, // last line of block 0, dur = 5.0s (breathing room)
            new() { Seconds = 24.0, Text = "Linha 5" }  // start of block 1
        };
        // At 21.30s (46% through 5s line, before 65% hold): still holds block 0
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(sustainedCues, 21.30, 4) == 3,
            "Adaptive block turn holds sustained 4th line before 65% min hold");
        // At 23.00s (1.00s before block 1): MUST still hold block 0 (never over-anticipate > 0.50s!)
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(sustainedCues, 23.00, 4) == 3,
            "Adaptive block turn never over-anticipates 1.00s early when sustained");
        // At 23.62s (0.38s before block 1, inside 0.28-0.45s target lead): turns cleanly to block 1!
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(sustainedCues, 23.62, 4) == 4,
            "Adaptive block turn gives 0.28-0.45s balanced anticipation lead when sustained");
        // With 0.25s measured Holyrics latency, sends at 23.37s so it lands on Holyrics screen at 23.62s (+0.38s lead)!
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(sustainedCues, 23.37, 4, holyricsLatencySeconds: 0.25) == 4,
            "Adaptive block turn compensates measured Holyrics latency without stacking");
        // First-block lead is capped at <= 0.20s (never 0.80s early!)
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(sustainedCues, 9.50, 4) == -1,
            "Adaptive first-block lead does not jump 0.50s early");
        check(LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(sustainedCues, 9.82, 4) == 0,
            "Adaptive first-block lead enters cleanly within 0.20s of cue0");

        // === Local Voice Bible Matcher & DSP Anti-Noise Tests ===
        var matcher = new BibleVoiceMatcher(seedCommonVerses: true);
        var t0 = new DateTimeOffset(2026, 12, 28, 15, 0, 0, TimeSpan.Zero);

        var dIsa = matcher.TryDetect("Isaías capítulo um versículo sete", t0);
        check(dIsa is not null && dIsa.Reference.Book.Name == "Isaías" && dIsa.Reference.Chapter == 1 && dIsa.Reference.VerseStart == 7,
            "Voice Bible detects spoken 'Isaías capítulo um versículo sete'");

        // LS-54: dropped "um" between "capítulo" and "versículo" must resolve to chapter 1, verse N (never chapter N!).
        var d1Pe2 = matcher.TryDetect("primeira pedro capítulo versículo dois", t0.AddSeconds(0.2));
        check(d1Pe2 is not null && d1Pe2.Reference.Book.Name == "1 Pedro" && d1Pe2.Reference.Chapter == 1 && d1Pe2.Reference.VerseStart == 2,
            "LS-54: 'primeira pedro capítulo versículo dois' resolves to 1 Pedro 1:2");
        var d1Pe12 = matcher.TryDetect("primeira pedro capítulo versículo doze", t0.AddSeconds(0.4));
        check(d1Pe12 is not null && d1Pe12.Reference.Book.Name == "1 Pedro" && d1Pe12.Reference.Chapter == 1 && d1Pe12.Reference.VerseStart == 12,
            "LS-54: 'primeira pedro capítulo versículo doze' resolves to 1 Pedro 1:12");
        // LS-54: OOV phonetic aliases (Habacuque, 2 Coríntios).
        var dHab = matcher.TryDetect("aba cuca capítulo três versículo dois", t0.AddSeconds(0.6));
        check(dHab is not null && dHab.Reference.Book.Name == "Habacuque" && dHab.Reference.Chapter == 3 && dHab.Reference.VerseStart == 2,
            "LS-54: phonetic Habacuque resolves to Habacuque 3:2");
        var d2Co = matcher.TryDetect("segunda corinto capítulo um versículo três", t0.AddSeconds(0.8));
        check(d2Co is not null && d2Co.Reference.Book.Name == "2 Coríntios" && d2Co.Reference.Chapter == 1 && d2Co.Reference.VerseStart == 3,
            "LS-54: phonetic 2 Coríntios resolves to 2 Coríntios 1:3");
        // LS-54: stale contextual command (>30s) or [unk]-tainted transcript must NOT jump to old book.
        var dStale = matcher.TryDetect("versículo cinco", t0.AddSeconds(45));
        check(dStale is null, "LS-54: stale contextual 'versículo cinco' (>30s) does not jump to old book");
        var dUnkCtx = matcher.TryDetect("[unk] versículo cinco", t0.AddSeconds(0.9));
        check(dUnkCtx is null, "LS-54: [unk]-prefixed 'versículo cinco' does not misfire contextual command");
        // LS-54: BuildFixedPageBlock deduplicates consecutive identical lines.
        var dupPage = LiveAutoProjectionEngine.BuildFixedPageBlock(new[] { "Entrando no meu coração", "Entrando no meu coração", "Que mudança" }, 0, 3);
        check(dupPage.CurrentPageText == "Entrando no meu coração\nQue mudança",
            "LS-54: BuildFixedPageBlock deduplicates adjacent identical lines");

        // === EXHAUSTIVE 66-BOOK BIBLE MATRIX (t83u) ===
        int all66Passed = 0;
        var matrixMatcher = new BibleVoiceMatcher(seedCommonVerses: false) { CooldownWindow = TimeSpan.Zero };
        for (int bIdx = 0; bIdx < BibleReferenceParser.Books.Count; bIdx++)
        {
            var bk = BibleReferenceParser.Books[bIdx];
            var spokenName = bk.Name.StartsWith("1 ") ? "primeira " + bk.Name[2..]
                : bk.Name.StartsWith("2 ") ? "segunda " + bk.Name[2..]
                : bk.Name.StartsWith("3 ") ? "terceira " + bk.Name[2..]
                : bk.Name;
            var det66 = matrixMatcher.TryDetect($"{spokenName} capítulo um versículo dois", t0.AddSeconds(100 + bIdx));
            if (det66 is not null && det66.Reference.Book.Number == bk.Number && det66.Reference.Chapter == 1 && det66.Reference.VerseStart == 2)
                all66Passed++;
        }
        check(all66Passed == 66, $"MATRIX-BIBLE-66: all 66 books matched ({all66Passed}/66)");

        // OOV sound-alike & confusable-number matrix
        var oovCases = new (string Heard, string Expected)[]
        {
            ("abafou que dos três", "Habacuque 2:3"),
            ("ábaco sete três", "Habacuque 3:3"),
            ("a bacon que dois três", "Habacuque 2:3"),
            ("a voz dos três", "Amós 2:3"),
            ("amós sete um", "Amós 7:1"),
            ("primeiro as correntes capítulo um versículo três", "1 Coríntios 1:3"),
            ("primeira carta aos coríntios capítulo um versículo três", "1 Coríntios 1:3"),
            ("segunda corinto capítulo um versículo três", "2 Coríntios 1:3"),
            ("eclesiastes dos quatro", "Eclesiastes 2:4"),
            ("segunda crônicas três sete", "2 Crônicas 3:7"),
            ("segunda reis três dezessete", "2 Reis 3:17"),
            ("éfeso capítulo dois versículo oito", "Efésios 2:8"),
            ("filipe capítulo quatro versículo treze", "Filipenses 4:13"),
            ("colosso capítulo três versículo dois", "Colossenses 3:2"),
            ("primeira tessalônica capítulo cinco versículo dezessete", "1 Tessalonicenses 5:17"),
            ("nemias capítulo oito versículo dez", "Neemias 8:10"),
            ("esdra capítulo sete versículo dez", "Esdras 7:10"),
            ("oseia capítulo seis versículo três", "Oseias 6:3"),
            ("obadia capítulo um versículo quatro", "Obadias 1:4"),
            ("miqueia capítulo seis versículo oito", "Miqueias 6:8"),
            ("nahum capítulo um versículo sete", "Naum 1:7"),
            ("sinfonias capítulo três versículo dezessete", "Sofonias 3:17"),
            ("agueu capítulo dois versículo nove", "Ageu 2:9"),
            ("filemon capítulo um versículo seis", "Filemom 1:6"),
            ("deuteronômo capítulo seis versículo quatro", "Deuteronômio 6:4"),
            ("evangelho de joão capítulo três versículo dezesseis", "João 3:16"),
            ("livro de salmos capítulo vinte e três versículo um", "Salmos 23:1"),
        };
        int oovPassed = 0;
        for (int i = 0; i < oovCases.Length; i++)
        {
            var d = matrixMatcher.TryDetect(oovCases[i].Heard, t0.AddSeconds(200 + i));
            if (d is not null && d.Reference.ToString() == oovCases[i].Expected) oovPassed++;
            else Console.Error.WriteLine($"  OOV MISS: '{oovCases[i].Heard}' -> {d?.Reference} (expected {oovCases[i].Expected})");
        }
        check(oovPassed == oovCases.Length, $"MATRIX-BIBLE-OOV: all OOV & variant cases passed ({oovPassed}/{oovCases.Length})");

        // Casual speech negative matrix (MUST NOT trigger!)
        var casualPhrases = new[] { "é joão", "falei com pedro", "o livro de timóteo", "a voz dele é boa", "o amor de deus", "tentei falar com lucas" };
        int casualBlocked = 0;
        foreach (var cp in casualPhrases)
            if (matrixMatcher.TryDetect(cp, t0.AddSeconds(300)) is null) casualBlocked++;
        check(casualBlocked == casualPhrases.Length, $"MATRIX-BIBLE-CASUAL: all casual phrases blocked ({casualBlocked}/{casualPhrases.Length})");

        // Cross-pass OOV book extraction test (open-vocab phonetic book + constrained numbers)
        var bkHab = BibleReferenceParser.TryExtractBookOnly("tentei abafou que dos três");
        var bk1Co = BibleReferenceParser.TryExtractBookOnly("primeiro as correntes capital");
        var bkAmos = BibleReferenceParser.TryExtractBookOnly("a voz dos três não");
        check(bkHab?.Name == "Habacuque" && bk1Co?.Name == "1 Coríntios" && bkAmos?.Name == "Amós",
            "MATRIX-BIBLE-CROSSPASS: TryExtractBookOnly recovers Habacuque, 1 Coríntios, and Amós from open-vocab noise");

        // === 10-SCENARIO SYNC ENGINE REGRESSION MATRIX (t83u) ===
        var sup = new SyncSupervisorAgent();
        sup.ResetForVideo("BRWscNJ8SSo");
        // S5: OCR locks authority; HarmonyProvisional MUST be blocked mid-song
        var dOcrLock = sup.EvaluateAuthority("BRWscNJ8SSo", SyncAuthorityMode.OcrVisual, "OCR", 0.95, 25.0);
        var dHarmBlocked = sup.EvaluateAuthority("BRWscNJ8SSo", SyncAuthorityMode.HarmonyProvisional, "Harmonia", 0.65, 137.0);
        check(dOcrLock.Accepted && !dHarmBlocked.Accepted && sup.CurrentAuthority == SyncAuthorityMode.OcrVisual,
            "MATRIX-SYNC-S5: OCR authority blocks mid-song HarmonyProvisional overwrite");
        // S7 & S8: Instrumental clear blocked while OCR sees text (<14s), allowed after >=14s empty
        sup.RecordOcrVisibleText("BRWscNJ8SSo", 120.0);
        check(sup.HasRecentOcrText(124.4, 14.0), "MATRIX-SYNC-S7: OCR visible text heartbeat blocks false instrumental clear at 124.4s");
        check(!sup.HasRecentOcrText(135.0, 14.0), "MATRIX-SYNC-S8: OCR instrumental clear allowed after >=14s with no text");
        // S6: Repeated chorus (2x)/(4x) matching & backward jump allowed
        var chorusLines = new[] { "O universo chora", "O sol se apagou", "Pra sempre exaltado é", "Pra sempre adorado é", "Todo o poder das trevas", "A morte não segurou", "Pra sempre exaltado é", "Pra sempre adorado é" };
        var m2x = LiveAutoProjectionEngine.MatchOcrCardToLyrics(chorusLines, "Pra sempre exaltado é (2x)\nPra sempre adorado é", 4, 2, enforceMonotonicForward: true);
        check(m2x is not null && m2x.CleanBlockText.Contains("Pra sempre exaltado"),
            "MATRIX-SYNC-S6: Repeated chorus with (2x) marker matches cleanly");
        // S9: Static image + melody (Olhai Pra o Cordeiro de Deus / Coral Orlando V N) — MUST NOT regress!
        var olhaiSpec = FastLookaheadSyncService.CleanTrackAndArtistForSearch("Olhai Pra o Cordeiro de Deus", "Coral Orlando V N");
        check(FastLookaheadSyncService.IsLetrasMusBrCandidateVerified("Olhai Para o Cordeiro de Deus - 494", "Harpa Cristã", olhaiSpec),
            "MATRIX-SYNC-S9a: Colloquial 'Olhai Pra o Cordeiro de Deus' verifies Harpa Cristã candidate");
        sup.ResetForVideo("6EPy3KDHb6g");
        var dStaticHarm = sup.EvaluateAuthority("6EPy3KDHb6g", SyncAuthorityMode.HarmonyProvisional, "Harmonia", 0.65, 10.0);
        check(dStaticHarm.Accepted && sup.CurrentAuthority == SyncAuthorityMode.HarmonyProvisional,
            "MATRIX-SYNC-S9b: Static-image melody song accepts HarmonyProvisional cleanly when OCR is absent");

        var dJo = matcher.TryDetect("João capítulo três versículo dezesseis", t0.AddSeconds(1));
        check(dJo is not null && dJo.Reference.Book.Name == "João" && dJo.Reference.Chapter == 3 && dJo.Reference.VerseStart == 16,
            "Voice Bible detects spoken 'João capítulo três versículo dezesseis'");

        // Cooldown prevents duplicate spam within 12s
        check(matcher.TryDetect("João 3 16", t0.AddSeconds(5)) is null,
            "Voice Bible cooldown suppresses duplicate verse within 12s");
        // After cooldown (>12s), same verse can be detected again
        check(matcher.TryDetect("João 3 16", t0.AddSeconds(15)) is not null,
            "Voice Bible allows same verse again after cooldown expires");

        var dNext = matcher.TryDetect("próximo versículo", t0.AddSeconds(16));
        check(dNext is not null && dNext.Reference.Book.Name == "João" && dNext.Reference.Chapter == 3 && dNext.Reference.VerseStart == 17,
            "Voice Bible contextual 'próximo versículo' advances to João 3:17");

        var dCor = matcher.TryDetect("Primeira Coríntios 13 versículo 4", t0.AddSeconds(17));
        check(dCor is not null && dCor.Reference.Book.Name == "1 Coríntios" && dCor.Reference.Chapter == 13 && dCor.Reference.VerseStart == 4,
            "Voice Bible detects ordinal 'Primeira Coríntios 13 versículo 4'");

        var dSl = matcher.TryDetect("Salmo 23", t0.AddSeconds(18));
        check(dSl is not null && dSl.Reference.Book.Name == "Salmos" && dSl.Reference.Chapter == 23,
            "Voice Bible detects 'Salmo 23'");

        var dQuote = matcher.TryDetect("Porque Deus amou o mundo de tal maneira que deu o seu Filho unigênito", t0.AddSeconds(35));
        check(dQuote is not null && dQuote.Reference.Book.Name == "João" && dQuote.Reference.Chapter == 3 && dQuote.Reference.VerseStart == 16 && dQuote.Confidence >= 0.72,
            "Voice Bible quoted-passage matcher finds João 3:16 without reference spoken");

        var dNoise = matcher.TryDetect("bom dia igreja sejam todos bem vindos ao nosso culto de hoje", t0.AddSeconds(36));
        check(dNoise is null,
            "Voice Bible rejects ordinary non-Bible speech without false positives");

        // DSP 90Hz high-pass attenuates 30Hz rumble while preserving 1kHz speech
        var rumble = new float[1600];
        var speech = new float[1600];
        for (int i = 0; i < 1600; i++)
        {
            rumble[i] = 0.25f * MathF.Sin(2f * MathF.PI * 30f * i / 16000f);
            speech[i] = 0.25f * MathF.Sin(2f * MathF.PI * 1000f * i / 16000f);
        }
        float rIn = 0, rOut = 0, sIn = 0, sOut = 0;
        BibleVoiceAudioDsp.ApplyHighPass90Hz(rumble, ref rIn, ref rOut);
        BibleVoiceAudioDsp.ApplyHighPass90Hz(speech, ref sIn, ref sOut);
        check(BibleVoiceAudioDsp.ComputeRms(rumble) < BibleVoiceAudioDsp.ComputeRms(speech) * 0.55f,
            "Voice Bible 90Hz high-pass filter strongly attenuates 30Hz rumble vs 1kHz speech");

        var quiet = new float[1600];
        for (int i = 0; i < 1600; i++) quiet[i] = 0.04f * MathF.Sin(2f * MathF.PI * 600f * i / 16000f);
        BibleVoiceAudioDsp.NormalizeSoftAgc(quiet);
        check(BibleVoiceAudioDsp.ComputeRms(quiet) > 0.10f && quiet.All(v => MathF.Abs(v) <= 1.0f),
            "Voice Bible soft AGC lifts quiet mic/soundboard speech cleanly without clipping");

        // === Clamping, repeated numbers, and chapter-only downgrade guard ===
        var clampMatcher = new BibleVoiceMatcher(seedCommonVerses: false);
        var cLuk = clampMatcher.TryDetect("Lucas noventa e nove um", t0.AddSeconds(50));
        check(cLuk is not null && cLuk.Reference.ToString() == "Lucas 24:1",
            "Voice Bible clamps Lucas 99:1 -> Lucas 24:1");
        var cSl = clampMatcher.TryDetect("Salmos três cinquenta", t0.AddSeconds(51));
        check(cSl is not null && cSl.Reference.ToString() == "Salmos 3:8",
            "Voice Bible clamps Salmos 3:50 -> Salmos 3:8");
        var cJud = clampMatcher.TryDetect("Judas cinco quarenta", t0.AddSeconds(52));
        check(cJud is not null && cJud.Reference.ToString() == "Judas 1:25",
            "Voice Bible clamps Judas 5:40 -> Judas 1:25");
        var cIsa10 = clampMatcher.TryDetect("Isaías dez dez", t0.AddSeconds(53));
        check(cIsa10 is not null && cIsa10.Reference.ToString() == "Isaías 10:10",
            "Voice Bible parses repeated number Isaías dez dez -> Isaías 10:10");
        var cLukE = clampMatcher.TryDetect("Lucas dez e vinte e nove", t0.AddSeconds(54));
        // Numbered Bible books: all spoken PT-BR variants (1/2/3 + filler phrases)
        check(clampMatcher.TryDetect("primeira epístola de Pedro dois nove", t0.AddSeconds(55))?.Reference.ToString() == "1 Pedro 2:9",
            "Voice Bible parses 'primeira epístola de Pedro dois nove' -> 1 Pedro 2:9");
        check(clampMatcher.TryDetect("segunda as crônicas sete quatorze", t0.AddSeconds(56))?.Reference.ToString() == "2 Crônicas 7:14",
            "Voice Bible parses 'segunda as crônicas sete quatorze' -> 2 Crônicas 7:14");
        check(clampMatcher.TryDetect("um João um nove", t0.AddSeconds(57))?.Reference.ToString() == "1 João 1:9",
            "Voice Bible parses 'um João um nove' -> 1 João 1:9");
        check(clampMatcher.TryDetect("dois João um seis", t0.AddSeconds(58))?.Reference.ToString() == "2 João 1:6",
            "Voice Bible parses 'dois João um seis' -> 2 João 1:6");
        check(clampMatcher.TryDetect("três João um dois", t0.AddSeconds(59))?.Reference.ToString() == "3 João 1:2",
            "Voice Bible parses 'três João um dois' -> 3 João 1:2");
        check(clampMatcher.TryDetect("segunda Reis dois onze", t0.AddSeconds(60))?.Reference.ToString() == "2 Reis 2:11",
            "Voice Bible parses 'segunda Reis dois onze' -> 2 Reis 2:11");
        check(clampMatcher.TryDetect("segunda carta aos Coríntios cinco dezessete", t0.AddSeconds(61))?.Reference.ToString() == "2 Coríntios 5:17",
            "Voice Bible parses 'segunda carta aos Coríntios cinco dezessete' -> 2 Coríntios 5:17");
        check(clampMatcher.TryDetect("primeiro livro de Samuel dezessete quarenta e cinco", t0.AddSeconds(62))?.Reference.ToString() == "1 Samuel 17:45",
            "Voice Bible parses 'primeiro livro de Samuel dezessete quarenta e cinco' -> 1 Samuel 17:45");
        check(clampMatcher.TryDetect("duas Timóteo três dezesseis", t0.AddSeconds(63))?.Reference.ToString() == "2 Timóteo 3:16",
            "Voice Bible parses 'duas Timóteo três dezesseis' -> 2 Timóteo 3:16");
        check(clampMatcher.TryDetect("uma Tessalonicenses cinco dezessete", t0.AddSeconds(64))?.Reference.ToString() == "1 Tessalonicenses 5:17",
            "Voice Bible parses 'uma Tessalonicenses cinco dezessete' -> 1 Tessalonicenses 5:17");

        check(cLukE is not null && cLukE.Reference.ToString() == "Lucas 10:29",
            "Voice Bible parses Lucas dez e vinte e nove -> Lucas 10:29");

        // Immediate vocal-band opening onset detection
        var rmsOpen = Enumerable.Repeat(0.01, 200).ToList();
        var vocOpen = Enumerable.Repeat(0.005, 200).ToList();
        for (int i = 4; i < 180; i++) { rmsOpen[i] = 0.25; vocOpen[i] = 0.18; }
        var openCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(
            rmsOpen, null, 0.20, 40.0,
            new[] { "Declamação inicial", "Segunda linha", "Terceira linha", "Quarta linha" },
            vocalBandEnergy: vocOpen, vocalFlux: vocOpen);
        check(openCues.Count == 4 && openCues[0].Seconds <= 1.5,
            "Harmonic sync detects immediate opening declamation via vocal-band energy (<1.5s)");

        // --- MATRIX-SYNC S10: Santo Santo (static image) early envelope_only start + vocal onset anticipation ---
        var hymnLines = Enumerable.Range(1, 48).Select(i => $"Santo santo és Tu Senhor linha {i}").ToArray();
        var envOnlyCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(
            Array.Empty<double>(), null, 0.20, 244.0, hymnLines);
        check(envOnlyCues.Count == 48 && envOnlyCues[0].Seconds <= 5.1,
            $"S10a envelope_only starts promptly near song beginning (got {envOnlyCues[0].Seconds:F2}s, expected <=5.1s)");

        var rmsIntro = Enumerable.Repeat(0.08, 600).ToList(); // 120s
        var vocIntro = Enumerable.Repeat(0.005, 600).ToList();
        // Instrumental intro 0..10s, vocal + backing vocal onset at 10.0s (frame 50)
        for (int i = 50; i < 550; i++) { rmsIntro[i] = 0.28; vocIntro[i] = 0.22; }
        var vocalOnsetCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(
            rmsIntro, null, 0.20, 120.0, hymnLines.Take(20).ToArray(),
            vocalBandEnergy: vocIntro, vocalFlux: vocIntro);
        check(vocalOnsetCues.Count == 20 && vocalOnsetCues[0].Seconds >= 8.8 && vocalOnsetCues[0].Seconds <= 9.8,
            $"S10b vocal/backing-vocal onset at 10.0s anchors cue 0 slightly ahead ({vocalOnsetCues[0].Seconds:F2}s)");

        // --- MATRIX-SYNC S11: Martírio (single-line subtitle karaoke) replay: static title exclusion + partial OCR + digit norm + re-anchor (zero freeze) ---
        var martirioLines = new[]
        {
            "Quando falo sobre o martírio de Jesus",
            "Sinto o meu coração se quebrantar",
            "Pois sei que foi por mim que Ele sofreu",
            "Naquela dura cruz em meu lugar",
            "Coroa de espinhos colocaram",
            "Em Sua fronte pura e sem pecar",
            "Cravaram Suas mãos e os Seus pés",
            "E o Seu sangue começou a derramar",
            "Inclinando a cabeça expirou",
            "Uma lança traspassou o corpo de Jesus",
            "Sangue e água então derramou",
            "As potências dos céus foram abaladas",
            "O véu do templo se rasgou ao meio",
            "E está assentado à destra do Pai",
            "Hoje Ele vive para sempre amém Aleluia"
        };
        var persist = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            [LiveAutoProjectionEngine.NormalizeAsciiUpper("Mário Soares MARTÍRIO PLAYBACK")] = 5
        };
        var filteredCard = LiveAutoProjectionEngine.FilterPersistentStaticLines(
            "Mário Soares MARTÍRIO PLAYBACK\nQuando falo sobre o martír1o",
            persist, "Mário Soares MARTÍRIO", "RECORDANDO & CANTANDO", minPersistentBatches: 3);
        check(!filteredCard.Contains("PLAYBACK", StringComparison.OrdinalIgnoreCase) &&
              filteredCard.Contains("martír1o", StringComparison.OrdinalIgnoreCase),
            "S11a persistent static title art excluded while keeping single-line subtitle");

        var mDigit = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
            martirioLines, "Quando falo sobre martír1o", hintLineIndex: 0, maxBlockLines: 3, enforceMonotonicForward: true);
        check(mDigit is not null && mDigit.StartLine == 0,
            "S11b OCR digit confusion (martír1o -> martírio) matches line 0");

        // Tight forward order-prior partial single-line match (2-word stylized subtitle)
        var mPartial = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
            martirioLines, "potências céus", hintLineIndex: 9, maxBlockLines: 3, enforceMonotonicForward: true);
        check(mPartial is not null && mPartial.StartLine == 11,
            "S11c partial 2-word single-line subtitle advances via order prior (line 9 -> 11)");

        var mDestra = LiveAutoProjectionEngine.MatchOcrCardToLyrics(
            martirioLines, "assentad0 destra Pai", hintLineIndex: 11, maxBlockLines: 3, enforceMonotonicForward: true);
        check(mDestra is not null && mDestra.StartLine == 13,
            "S11d stylized OCR typo 'assentad0 destra Pai' advances cleanly to line 13");

        // Re-anchoring preserves all 15 cues (never clears to 0) and advances smoothly between sparse OCR hits
        var simCues = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(
            Array.Empty<double>(), null, 0.20, 180.0, martirioLines);
        check(LiveAutoProjectionEngine.ReanchorCuesToOcrHit(simCues, 8, 100.0, 180.0),
            "S11e ReanchorCuesToOcrHit succeeds in-place");
        check(simCues.Count == 15 && Math.Abs(simCues[8].Seconds - 99.85) < 0.05 && simCues[14].Seconds > simCues[8].Seconds,
            $"S11f Re-anchored timeline keeps all 15 cues monotonic (line 8={simCues[8].Seconds:F2}s, line 14={simCues[14].Seconds:F2}s)");
        // Verify progression during a 40s OCR blackout (lines 9..13 must still advance, never freeze on line 8!)
        int idxAfterBlackout = LiveAutoProjectionEngine.FindAdaptiveBlockAwareCueIndex(simCues, 145.0, 3);
        check(idxAfterBlackout > 8,
            $"S11g No freeze during 45s OCR blackout: cue advanced from 8 to {idxAfterBlackout}");

        // --- MATRIX-SYNC S12: End-of-song auto-clear (Martírio 5:16 / 5:24 regression) ---
        check(LiveAutoProjectionEngine.ShouldClearForEndOfSong(316.0, 324.0, 13, 15, 3, 10.0, hasRecentOcrText: false),
            "S12a End-of-song clears on final block at 5:16/5:24 after 10s hold with no OCR");
        check(LiveAutoProjectionEngine.ShouldClearForEndOfSong(322.8, 324.0, 14, 15, 3, 2.0, hasRecentOcrText: true),
            "S12b End-of-song always clears inside final 1.5s");
        check(!LiveAutoProjectionEngine.ShouldClearForEndOfSong(180.0, 324.0, 7, 15, 3, 5.0, hasRecentOcrText: false),
            "S12c Mid-song does not falsely trigger end-of-song clear");

        // --- MATRIX-SYNC S13: Partial Whisper anchor merge into harmonic structure ---
        var harm20 = FastLookaheadSyncService.AlignPlainLyricsByHarmonicEnergyEnvelope(
            Array.Empty<double>(), null, 0.20, 120.0, martirioLines);
        var partialWhisp = new List<LyricCue>
        {
            new() { Seconds = 12.0, Text = martirioLines[0] },
            new() { Seconds = 42.0, Text = martirioLines[4] },
            new() { Seconds = 78.0, Text = martirioLines[8] },
            new() { Seconds = 104.0, Text = martirioLines[11] }
        };
        var merged = FastLookaheadSyncService.MergeWhisperAnchorsIntoHarmonicCues(harm20, partialWhisp, martirioLines);
        check(merged.Count == 15 && Math.Abs(merged[0].Seconds - 12.0) < 0.05 &&
              Math.Abs(merged[4].Seconds - 42.0) < 0.05 && Math.Abs(merged[8].Seconds - 78.0) < 0.05 &&
              merged[14].Seconds > merged[11].Seconds,
            "S13 MergeWhisperAnchorsIntoHarmonicCues warps all 15 lines smoothly through 4 partial Whisper anchors");
    }
}
