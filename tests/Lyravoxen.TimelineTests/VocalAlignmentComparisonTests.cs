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

        var occurrenceOriginal = new[]
        {
            new WordCue { StartSeconds = 0.0, EndSeconds = 0.2, Text = "graça", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 0.4, EndSeconds = 0.6, Text = "e", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 0.8, EndSeconds = 1.0, Text = "paz", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 2.0, EndSeconds = 2.2, Text = "graça", SectionId = "chorus", OccurrenceId = "chorus_01", Layer = "lead" },
            new WordCue { StartSeconds = 2.4, EndSeconds = 2.6, Text = "e", SectionId = "chorus", OccurrenceId = "chorus_01", Layer = "lead" },
            new WordCue { StartSeconds = 2.8, EndSeconds = 3.0, Text = "paz", SectionId = "chorus", OccurrenceId = "chorus_01", Layer = "lead" }
        };
        var occurrenceCandidate = new[]
        {
            new WordCue { StartSeconds = 0.1, EndSeconds = 0.3, Text = "graça", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 0.5, EndSeconds = 0.7, Text = "e", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 0.95, EndSeconds = 1.15, Text = "paz", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 2.1, EndSeconds = 2.3, Text = "graça", SectionId = "chorus", OccurrenceId = "chorus_01", Layer = "lead" },
            new WordCue { StartSeconds = 2.5, EndSeconds = 2.7, Text = "e", SectionId = "chorus", OccurrenceId = "chorus_01", Layer = "lead" },
            new WordCue { StartSeconds = 4.0, EndSeconds = 4.2, Text = "extra", SectionId = "bridge", OccurrenceId = "bridge_01", Layer = "lead" }
        };
        var occurrenceReport = VocalAlignmentDiagnosticsService.Analyze(
            occurrenceOriginal, occurrenceCandidate, wordsPerSegment: 3);
        var verseOccurrence = occurrenceReport.Occurrences.Single(item => item.OccurrenceId == "verse_01");
        var chorusOccurrence = occurrenceReport.Occurrences.Single(item => item.OccurrenceId == "chorus_01");
        var candidateOnlyOccurrence = occurrenceReport.Occurrences.Single(item => item.OccurrenceId == "bridge_01");
        Check(occurrenceReport.Occurrences.Count == 3 && verseOccurrence.IsComparable &&
              verseOccurrence.MatchedWordCount == 3 && verseOccurrence.MissingWordCount == 0 &&
              verseOccurrence.P95BoundaryDeltaMilliseconds is { } occurrenceP95 && occurrenceP95 >= 149 &&
              verseOccurrence.MaximumBoundaryDeltaMilliseconds is { } occurrenceMax && occurrenceMax >= 149 &&
              verseOccurrence.CumulativeDriftMilliseconds is { } occurrenceDrift &&
              Math.Abs(occurrenceDrift - 50) < 0.001,
            "N5.1 reports per-occurrence onset/offset P95, maximum and drift without mixing sections");
        Check(chorusOccurrence.MatchedWordCount == 2 && chorusOccurrence.MissingWordCount == 1 &&
              candidateOnlyOccurrence.ExtraWordCount == 1 &&
              candidateOnlyOccurrence.Issues.Contains("candidate_occurrence_not_in_reference"),
            "N5.1 reports omissions and candidate-only extra occurrences independently");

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

        var splitOriginal = new[]
        {
            new WordCue { StartSeconds = 1.0, EndSeconds = 1.2, Text = "graça", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 1.4, EndSeconds = 1.6, Text = "e", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 3.0, EndSeconds = 3.2, Text = "paz", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 3.4, EndSeconds = 3.6, Text = "sempre", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" }
        };
        var splitCandidate = new[]
        {
            new WordCue { StartSeconds = 1.0, EndSeconds = 1.2, Text = "graça", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 1.7, EndSeconds = 1.9, Text = "e", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 3.0, EndSeconds = 3.2, Text = "paz", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" },
            new WordCue { StartSeconds = 3.9, EndSeconds = 4.1, Text = "sempre", SectionId = "verse", OccurrenceId = "verse_01", Layer = "lead" }
        };
        var splitDiagnostics = VocalAlignmentDiagnosticsService.Analyze(
            splitOriginal, splitCandidate, wordsPerSegment: 4);
        var splitPlan = AlignmentRecoveryWindowPlanner.Plan(
            splitOriginal, splitDiagnostics, "candidate-split", "engine-ptbr",
            audioDurationSeconds: 10, contextSeconds: 0.2, maximumWindowSeconds: 1.5,
            maximumWindows: 4, driftThresholdMilliseconds: 120);
        Check(splitPlan.IsComparable && splitPlan.Windows.Count == 2 &&
              splitPlan.Windows.All(window => window.EndSeconds - window.StartSeconds <= 1.5 &&
                  window.ShadowOnly && window.ReasonCodes.SequenceEqual(new[] { "segment_drift" })) &&
              splitPlan.Windows[0].FirstOriginalCueIndex == 0 &&
              splitPlan.Windows[0].LastOriginalCueIndex == 1 &&
              splitPlan.Windows[1].FirstOriginalCueIndex == 2 &&
              splitPlan.Windows[1].LastOriginalCueIndex == 3,
            "14G.3 splits long drift segments into windows that respect the maximum duration");

        var oversizedOriginal = new[]
        {
            new WordCue { StartSeconds = 1.0, EndSeconds = 2.5, Text = "graça", SectionId = "verse", OccurrenceId = "verse_02", Layer = "lead" },
            new WordCue { StartSeconds = 3.0, EndSeconds = 3.2, Text = "paz", SectionId = "verse", OccurrenceId = "verse_02", Layer = "lead" }
        };
        var oversizedCandidate = new[]
        {
            new WordCue { StartSeconds = 1.0, EndSeconds = 2.5, Text = "graça", SectionId = "verse", OccurrenceId = "verse_02", Layer = "lead" },
            new WordCue { StartSeconds = 3.3, EndSeconds = 3.5, Text = "paz", SectionId = "verse", OccurrenceId = "verse_02", Layer = "lead" }
        };
        var oversizedDiagnostics = VocalAlignmentDiagnosticsService.Analyze(
            oversizedOriginal, oversizedCandidate, wordsPerSegment: 2);
        var oversizedPlan = AlignmentRecoveryWindowPlanner.Plan(
            oversizedOriginal, oversizedDiagnostics, "candidate-oversized", "engine-ptbr",
            audioDurationSeconds: 10, contextSeconds: 0.5, maximumWindowSeconds: 2,
            maximumWindows: 4, driftThresholdMilliseconds: 120);
        Check(oversizedPlan.IsComparable && oversizedPlan.Windows.Count == 1 &&
              oversizedPlan.Issues.Contains("retry_window_cue_exceeds_maximum_window") &&
              oversizedPlan.Windows[0].FirstOriginalCueIndex == 1 &&
              oversizedPlan.Windows[0].LastOriginalCueIndex == 1 &&
              oversizedPlan.Windows.All(window => window.EndSeconds - window.StartSeconds <= 2),
            "14G.3 skips an individually oversized cue rather than emitting an unbounded retry window");

        var limitedOriginal = new[]
        {
            new WordCue { StartSeconds = 1.0, EndSeconds = 1.2, Text = "graça", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 1.4, EndSeconds = 1.6, Text = "e", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 5.0, EndSeconds = 5.2, Text = "paz", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 5.4, EndSeconds = 5.6, Text = "sempre", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 9.0, EndSeconds = 9.2, Text = "luz", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 9.4, EndSeconds = 9.6, Text = "do", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" }
        };
        var limitedCandidate = new[]
        {
            new WordCue { StartSeconds = 1.0, EndSeconds = 1.2, Text = "graça", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 1.7, EndSeconds = 1.9, Text = "e", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 5.0, EndSeconds = 5.2, Text = "paz", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 5.7, EndSeconds = 5.9, Text = "sempre", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 9.0, EndSeconds = 9.2, Text = "luz", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" },
            new WordCue { StartSeconds = 9.7, EndSeconds = 9.9, Text = "do", SectionId = "verse", OccurrenceId = "verse_03", Layer = "lead" }
        };
        var limitedDiagnostics = VocalAlignmentDiagnosticsService.Analyze(
            limitedOriginal, limitedCandidate, wordsPerSegment: 2);
        var limitedPlan = AlignmentRecoveryWindowPlanner.Plan(
            limitedOriginal, limitedDiagnostics, "candidate-limit", "engine-ptbr",
            audioDurationSeconds: 12, contextSeconds: 0.2, maximumWindowSeconds: 3,
            maximumWindows: 2, driftThresholdMilliseconds: 120);
        Check(limitedPlan.IsComparable && limitedPlan.Windows.Count == 2 &&
              limitedPlan.Issues.Contains("retry_window_limit_reached"),
            "14G.3 enforces maximum recovery-window count and reports omitted windows");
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
