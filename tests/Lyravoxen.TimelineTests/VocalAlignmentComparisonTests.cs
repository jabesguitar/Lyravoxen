using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class VocalAlignmentComparisonTests
{
    public static void Run()
    {
        var original = Timeline("lead", "chorus_01", 10.0);
        var vocal = Timeline("lead", "chorus_01", 10.125);
        var report = VocalAlignmentComparisonService.Compare(original, vocal);
        Check(report.IsComparable && report.MatchedWordCount == 3 &&
              report.MissingFromVocalCount == 0 && report.ExtraInVocalCount == 0,
            "04.2 vocal→instrumental compara ocorrências correspondentes");
        Check(report.InitialStartOffsetMilliseconds is >= 124 and <= 126 &&
              report.FinalStartOffsetMilliseconds is >= 124 and <= 126 &&
              report.CumulativeDriftMilliseconds == 0 &&
              report.RequiresHumanReview,
            "04.2 separa offset constante de drift e mantém revisão humana");

        var drifted = Timeline("lead", "chorus_01", 10.0, 0.040, 0.090);
        var driftReport = VocalAlignmentComparisonService.Compare(original, drifted);
        Check(driftReport.IsComparable && driftReport.CumulativeDriftMilliseconds is >= 89 and <= 91,
            "04.2 detecta deriva acumulada entre início e fim do trecho");

        var wrongOccurrence = Timeline("lead", "chorus_02", 10.0);
        var mismatch = VocalAlignmentComparisonService.Compare(original, wrongOccurrence);
        Check(!mismatch.IsComparable && mismatch.MatchedWordCount == 0,
            "04.2 não cruza ocorrências diferentes de refrão repetido");

        var wrongLayer = Timeline("backing_1", "chorus_01", 10.0);
        var layerMismatch = VocalAlignmentComparisonService.Compare(original, wrongLayer);
        Check(!layerMismatch.IsComparable && layerMismatch.MatchedWordCount == 0,
            "04.2 não mistura vocal principal com backing/adlib");

        var partialIdentity = new[]
        {
            new WordCue { StartSeconds = 1, EndSeconds = 1.2, Text = "graça", SectionId = "chorus" }
        };
        var invalidIdentity = VocalAlignmentComparisonService.Compare(partialIdentity, partialIdentity);
        Check(!invalidIdentity.IsComparable && invalidIdentity.Issues.Any(issue =>
                issue.Contains("section_id", StringComparison.Ordinal)),
            "04.2 exige identidade completa quando metadados de ocorrência são usados");

        var noIdentity = VocalAlignmentComparisonService.Compare(
            new[] { new WordCue { StartSeconds = 0, EndSeconds = 0.2, Text = "graça" } },
            new[] { new WordCue { StartSeconds = 0.1, EndSeconds = 0.3, Text = "graça" } });
        Check(noIdentity.IsComparable && noIdentity.MatchedWordCount == 1,
            "04.2 mantém compatibilidade diagnóstica com timelines legadas sem identidade");
    }

    private static WordCue[] Timeline(string layer, string occurrence, double start,
        double secondShift = 0.0, double thirdShift = 0.0)
    {
        var words = new[] { "graça", "e", "paz" };
        var times = new[] { start, start + 0.4, start + 0.8 };
        var shifts = new[] { 0.0, secondShift, thirdShift };
        return words.Select((word, index) => new WordCue
        {
            StartSeconds = times[index] + shifts[index],
            EndSeconds = times[index] + shifts[index] + 0.2,
            Text = word,
            SectionId = "chorus",
            OccurrenceId = occurrence,
            Layer = layer
        }).ToArray();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
