using Lyravoxen.Services;

internal static class SingingAlignmentExecutionReceiptTests
{
    public static void Run()
    {
        var now = DateTimeOffset.Parse("2026-12-09T20:00:00Z");
        var hashA = new string('a', 64);
        var hashB = new string('b', 64);
        var receipt = new SingingAlignmentExecutionReceipt(
            1, "run-14k3a1", now, now.AddSeconds(2),
            SingingAlignmentExecutionStatus.NotMeasured, "ground_truth_missing",
            new[]
            {
                new SingingAlignmentSourceReceipt("vocal-source", "vocal-01",
                    SingingAlignmentSourceRole.VocalReference, hashA, 120, 48000),
                new SingingAlignmentSourceReceipt("playback-source", "playback-01",
                    SingingAlignmentSourceRole.InstrumentalPlayback, hashB, 120, 48000)
            },
            "lyrics-rev-1", hashA, "whisperx-local", "wav2vec2-pt", "revision-1",
            hashB, "python-local", hashA, hashB, hashA,
            new[] { new SingingAlignmentStageReceipt("validation", now, now.AddSeconds(1),
                SingingAlignmentStageOutcome.Completed, "inputs_valid", 1000) },
            0, 0, null, null, null);

        Check(SingingAlignmentExecutionReceipt.Validate(receipt).IsValid,
            "Valid NotMeasured receipt must preserve null metrics.");
        Check(!SingingAlignmentExecutionReceipt.Validate(receipt with
        {
            MedianOnsetErrorSeconds = 0.1
        }).IsValid, "NotMeasured receipt must reject fabricated metrics.");
        Check(!SingingAlignmentExecutionReceipt.Validate(receipt with
        {
            Sources = new[] { receipt.Sources[0], receipt.Sources[0] }
        }).IsValid, "Receipt must reject repeated source identity.");
        Check(!SingingAlignmentExecutionReceipt.Validate(receipt with
        {
            CompletedAtUtc = now.AddSeconds(-1)
        }).IsValid, "Receipt must reject invalid chronology.");
        Check(!SingingAlignmentExecutionReceipt.Validate(receipt with
        {
            LyricSha256 = "not-a-hash"
        }).IsValid, "Receipt must reject invalid lyric hash.");
        Check(receipt.CandidateOnly && !receipt.PublishedToScheduler && !receipt.CanProject,
            "Receipt must never authorize projection or scheduler publication.");

        Check(!SingingAlignmentExecutionReceipt.Validate(receipt with
        {
            Status = (SingingAlignmentExecutionStatus)999
        }).IsValid, "Receipt must reject an unknown execution status.");

        foreach (var nonCompleteStatus in new[]
        {
            SingingAlignmentExecutionStatus.CandidateReady,
            SingingAlignmentExecutionStatus.Rejected,
            SingingAlignmentExecutionStatus.Cancelled,
            SingingAlignmentExecutionStatus.Failed
        })
        {
            var contradictoryReceipt = receipt with
            {
                Status = nonCompleteStatus,
                ReasonCode = nonCompleteStatus.ToString().ToLowerInvariant(),
                MedianOnsetErrorSeconds = 0.01,
                P95OnsetErrorSeconds = 0.02
            };
            var validation = SingingAlignmentExecutionReceipt.Validate(contradictoryReceipt);
            Check(!validation.IsValid &&
                  validation.ReasonCode == "non_complete_status_must_have_null_metrics",
                $"{nonCompleteStatus} receipt must reject onset metrics without completed ground-truth evaluation.");
        }

        var candidateReady = receipt with
        {
            Status = SingingAlignmentExecutionStatus.CandidateReady,
            ReasonCode = "candidate_ready"
        };
        Check(SingingAlignmentExecutionReceipt.Validate(candidateReady).IsValid &&
              candidateReady.MedianOnsetErrorSeconds is null &&
              candidateReady.P95OnsetErrorSeconds is null,
            "CandidateReady receipt must be valid without ground-truth metrics.");

        var evaluationComplete = receipt with
        {
            Status = SingingAlignmentExecutionStatus.EvaluationComplete,
            ReasonCode = "evaluation_complete",
            ExpectedWords = 1,
            AlignedWords = 1,
            MedianOnsetErrorSeconds = 0.08,
            P95OnsetErrorSeconds = 0.14,
            ResultSha256 = hashA
        };
        Check(SingingAlignmentExecutionReceipt.Validate(evaluationComplete).IsValid,
            "EvaluationComplete receipt must require and accept ground-truth metrics and result hash.");
        Check(!SingingAlignmentExecutionReceipt.Validate(evaluationComplete with
        {
            ResultSha256 = null
        }).IsValid &&
              !SingingAlignmentExecutionReceipt.Validate(evaluationComplete with
              {
                  P95OnsetErrorSeconds = null
              }).IsValid,
            "EvaluationComplete receipt must reject missing result hash or P95 metric.");

        foreach (var terminalStatus in new[]
        {
            SingingAlignmentExecutionStatus.Rejected,
            SingingAlignmentExecutionStatus.Cancelled,
            SingingAlignmentExecutionStatus.Failed
        })
        {
            var terminalReceipt = receipt with
            {
                Status = terminalStatus,
                ReasonCode = terminalStatus.ToString().ToLowerInvariant()
            };
            Check(SingingAlignmentExecutionReceipt.Validate(terminalReceipt).IsValid &&
                  terminalReceipt.CandidateOnly &&
                  !terminalReceipt.PublishedToScheduler &&
                  !terminalReceipt.CanProject,
                $"{terminalStatus} receipt contract must remain valid and non-projectable.");
        }

        foreach (var stateReceipt in new[] { receipt, candidateReady, evaluationComplete })
        {
            Check(stateReceipt.CandidateOnly &&
                  !stateReceipt.PublishedToScheduler &&
                  !stateReceipt.CanProject,
                $"{stateReceipt.Status} receipt must never authorize scheduler publication or projection.");
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
