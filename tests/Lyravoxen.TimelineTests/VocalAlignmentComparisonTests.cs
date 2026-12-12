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

        var recoveryOriginal = new[]
        {
            new WordCue { StartSeconds = 10.0, EndSeconds = 10.2, Text = "graça", SectionId = "chorus", OccurrenceId = "chorus_03", Layer = "lead" },
            new WordCue { StartSeconds = 10.4, EndSeconds = 10.6, Text = "e", SectionId = "chorus", OccurrenceId = "chorus_03", Layer = "lead" },
            new WordCue { StartSeconds = 10.8, EndSeconds = 11.0, Text = "paz", SectionId = "chorus", OccurrenceId = "chorus_03", Layer = "lead" },
            new WordCue { StartSeconds = 11.2, EndSeconds = 11.4, Text = "sempre", SectionId = "chorus", OccurrenceId = "chorus_03", Layer = "lead" }
        };
        var recoveryCandidate = new[]
        {
            new WordCue { StartSeconds = 10.1, EndSeconds = 10.3, Text = "graça", SectionId = "chorus", OccurrenceId = "chorus_03", Layer = "lead" },
            new WordCue { StartSeconds = 10.5, EndSeconds = 10.7, Text = "e", SectionId = "chorus", OccurrenceId = "chorus_03", Layer = "lead" },
            new WordCue { StartSeconds = 10.9, EndSeconds = 11.1, Text = "paz", SectionId = "chorus", OccurrenceId = "chorus_03", Layer = "lead" },
            new WordCue { StartSeconds = 11.7, EndSeconds = 11.9, Text = "sempre", SectionId = "chorus", OccurrenceId = "chorus_03", Layer = "lead" }
        };
        var recoveryDiagnostics = VocalAlignmentDiagnosticsService.Analyze(
            recoveryOriginal, recoveryCandidate, wordsPerSegment: 4);
        var recoveryPlan = AlignmentRecoveryWindowPlanner.Plan(
            recoveryOriginal, recoveryDiagnostics, "candidate-14g", "engine-ptbr",
            audioDurationSeconds: 20, contextSeconds: 1, maximumWindowSeconds: 8,
            maximumWindows: 4, driftThresholdMilliseconds: 120);
        Check(recoveryPlan.IsComparable && recoveryPlan.NeedsReview &&
              recoveryPlan.Windows.Count == 1 &&
              recoveryPlan.Windows[0].ReasonCodes.SequenceEqual(new[] { "segment_drift" }) &&
              recoveryPlan.Windows[0].FirstOriginalCueIndex == 0 &&
              recoveryPlan.Windows[0].LastOriginalCueIndex == 3 &&
              Math.Abs(recoveryPlan.Windows[0].StartSeconds - 9) < 0.001 &&
              Math.Abs(recoveryPlan.Windows[0].EndSeconds - 12.4) < 0.001 &&
              recoveryPlan.Windows[0].ShadowOnly &&
              recoveryPlan.Windows[0].RetryPlan.CandidateId == "candidate-14g" &&
              recoveryPlan.Windows[0].RetryPlan.TargetEngineId == "engine-ptbr",
            "14G.1 recovery planner creates bounded identity-bound shadow window for measured drift");

        var cleanRecoveryDiagnostics = VocalAlignmentDiagnosticsService.Analyze(
            recoveryOriginal, recoveryOriginal, wordsPerSegment: 4);
        var cleanRecoveryPlan = AlignmentRecoveryWindowPlanner.Plan(
            recoveryOriginal, cleanRecoveryDiagnostics, "candidate-clean", "engine-ptbr",
            audioDurationSeconds: 20, contextSeconds: 1);
        Check(cleanRecoveryPlan.IsComparable && cleanRecoveryPlan.NeedsReview &&
              cleanRecoveryPlan.Windows.Count == 0,
            "14G.1 clean comparison creates no unnecessary recovery window and keeps review gate");

        var outOfBoundsRecoveryPlan = AlignmentRecoveryWindowPlanner.Plan(
            recoveryOriginal, cleanRecoveryDiagnostics, "candidate-oob", "engine-ptbr",
            audioDurationSeconds: 11.0);
        Check(!outOfBoundsRecoveryPlan.IsComparable && outOfBoundsRecoveryPlan.NeedsReview &&
              outOfBoundsRecoveryPlan.Windows.Count == 0 &&
              outOfBoundsRecoveryPlan.Issues.Contains("retry_window_input_not_comparable"),
            "14G.1 out-of-audio cues fail closed without scheduling recovery");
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
