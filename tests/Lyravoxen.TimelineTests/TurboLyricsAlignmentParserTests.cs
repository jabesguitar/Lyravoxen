using System.Text.Json;
using Lyravoxen.Services;

internal static class TurboLyricsAlignmentParserTests
{
    public static void Run()
    {
        var audioPath = Path.Combine(Path.GetTempPath(), "lyravoxen-turbo-lyrics-parser.wav");
        var valid = TurboLyricsAlignmentParser.Parse(
            BuildResult(audioPath), "Graça e paz", audioPath, 10);

        Check(valid.GatePassed && valid.LexicallyMatched && valid.AudioIdentityMatched &&
              valid.TimelineValid && valid.CanApply && valid.NeedsReview &&
              valid.Words.Count == 3 && valid.OccurrenceCues.Count == 3 &&
              valid.Words.All(word => word.Layer == "lead" &&
                  !string.IsNullOrWhiteSpace(word.SectionId) &&
                  !string.IsNullOrWhiteSpace(word.OccurrenceId)),
            "TurboLyrics parser aceita candidato CTC lexicalmente exato, identidade vinculada e revisão obrigatória");

        var gateRejected = Parse(audioPath, gatePassed: false);
        Check(!gateRejected.CanApply && gateRejected.NeedsReview && !gateRejected.GatePassed,
            "TurboLyrics parser rejeita resultado cujo gate CTC falhou");

        var wrongAudio = TurboLyricsAlignmentParser.Parse(
            BuildResult(audioPath + ".other"), "Graça e paz", audioPath, 10);
        Check(!wrongAudio.CanApply && !wrongAudio.AudioIdentityMatched && wrongAudio.NeedsReview,
            "TurboLyrics parser rejeita resultado de outro arquivo de áudio");

        var wrongLyrics = TurboLyricsAlignmentParser.Parse(
            BuildResult(audioPath), "Graça e luz", audioPath, 10);
        Check(!wrongLyrics.CanApply && !wrongLyrics.LexicallyMatched &&
              wrongLyrics.OccurrenceCues.Count == 0 && wrongLyrics.NeedsReview,
            "TurboLyrics parser rejeita divergência lexical e não atribui ocorrências");

        var wrongAlignmentMode = TurboLyricsAlignmentParser.Parse(
            BuildResult(audioPath, alignment: "asr"), "Graça e paz", audioPath, 10);
        Check(!wrongAlignmentMode.CanApply && wrongAlignmentMode.NeedsReview,
            "TurboLyrics parser rejeita resultado fora do modo CTC por letra de referência");

        var invalidScore = TurboLyricsAlignmentParser.Parse(
            BuildResult(audioPath, firstScore: 1.2), "Graça e paz", audioPath, 10);
        Check(!invalidScore.CanApply && invalidScore.NeedsReview &&
              invalidScore.Issues.Any(issue => issue.Contains("score CTC", StringComparison.Ordinal)),
            "TurboLyrics parser rejeita score CTC fora do intervalo normalizado");

        var overrun = TurboLyricsAlignmentParser.Parse(
            BuildResult(audioPath, lastEnd: 10.2), "Graça e paz", audioPath, 10);
        Check(!overrun.CanApply && !overrun.TimelineValid && overrun.NeedsReview,
            "TurboLyrics parser rejeita palavra que ultrapassa a duração física do WAV");

        var overlap = TurboLyricsAlignmentParser.Parse(
            BuildResult(audioPath, secondStart: 0.15), "Graça e paz", audioPath, 10);
        Check(!overlap.CanApply && !overlap.TimelineValid && overlap.NeedsReview,
            "TurboLyrics parser rejeita sobreposição temporal excessiva");

        var noDuration = TurboLyricsAlignmentParser.Parse(
            BuildResult(audioPath, includeDuration: false), "Graça e paz", audioPath);
        Check(!noDuration.CanApply && !noDuration.TimelineValid && noDuration.NeedsReview &&
              noDuration.Issues.Any(issue => issue.Contains("duração", StringComparison.OrdinalIgnoreCase)),
            "TurboLyrics parser exige duração verificável para elegibilidade");

        var malformed = false;
        try
        {
            TurboLyricsAlignmentParser.Parse("{}", "Graça e paz", audioPath, 10);
        }
        catch (InvalidDataException)
        {
            malformed = true;
        }
        Check(malformed, "TurboLyrics parser rejeita payload sem words[]");
    }

    private static TurboLyricsAlignmentPreview Parse(string audioPath, bool gatePassed = true) =>
        TurboLyricsAlignmentParser.Parse(BuildResult(audioPath, gatePassed: gatePassed),
            "Graça e paz", audioPath, 10);

    private static string BuildResult(
        string audioPath,
        bool gatePassed = true,
        string alignment = "ctc-reference",
        double firstScore = 0.95,
        double secondStart = 0.4,
        double lastEnd = 0.9,
        bool includeDuration = true)
    {
        var payload = new
        {
            engine = "turbo-lyrics",
            version = "0.1.0",
            audio_path = audioPath,
            data = new
            {
                source = "reference",
                alignment,
                gate = new
                {
                    passed = gatePassed,
                    metrics = new { mean_score = 0.93 }
                },
                vad = includeDuration ? new { duration_s = 10.0 } : null
            },
            words = new[]
            {
                new { word = "Graça", start = 0.1, end = 0.3, score = firstScore },
                new { word = "e", start = secondStart, end = 0.6, score = 0.92 },
                new { word = "paz", start = 0.7, end = lastEnd, score = 0.94 }
            }
        };
        return JsonSerializer.Serialize(payload);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
