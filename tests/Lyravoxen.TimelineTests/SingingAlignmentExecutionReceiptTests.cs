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
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
