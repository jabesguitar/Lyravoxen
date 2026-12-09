using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class SingingAlignmentEvaluationOrchestratorTests
{
    public static void Run()
    {
        var dependencies = new ThrowIfCalledDependencies();
        var orchestrator = new SingingAlignmentEvaluationOrchestrator(
            dependencies, dependencies, dependencies,
            () => DateTimeOffset.Parse("2026-12-09T20:00:00Z"));

        var missing = orchestrator.ExecuteAsync(null).GetAwaiter().GetResult();
        Check(missing.Status == SingingAlignmentExecutionStatus.Rejected &&
              missing.ReasonCode == "request_missing",
            "14K.3A-3 rejects a missing request deterministically.");
        CheckCandidateOnly(missing, "missing request");

        var incomplete = orchestrator.ExecuteAsync(BuildRequest(runId: "")).GetAwaiter().GetResult();
        Check(incomplete.Status == SingingAlignmentExecutionStatus.Rejected &&
              incomplete.ReasonCode == "package_identity_or_input_missing",
            "14K.3A-3 rejects an incomplete package before invoking adapters.");
        CheckCandidateOnly(incomplete, "incomplete package");

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var cancelled = orchestrator.ExecuteAsync(BuildRequest(), cancellation.Token)
            .GetAwaiter().GetResult();
        Check(cancelled.Status == SingingAlignmentExecutionStatus.Cancelled &&
              cancelled.ReasonCode == "cancelled",
            "14K.3A-3 preserves cancellation before preflight.");
        CheckCandidateOnly(cancelled, "cancelled request");

        Check(dependencies.InvocationCount == 0,
            "14K.3A-3 must not invoke integrity, runner or mapping adapters on rejected/cancelled requests.");
    }

    private static SingingAlignmentEvaluationRequest BuildRequest(string runId = "run-14k3a3")
        => new(
            runId, "vocal.wav", "instrumental.wav", "letra de teste",
            "lyrics-revision-1", new string('a', 64), "playback-1", "track-1",
            "vocal-asset-1", "instrumental-asset-1", "generation-1", 1,
            null!, null!, null!, null!);

    private static void CheckCandidateOnly(SingingAlignmentEvaluationResult result, string scenario)
    {
        Check(result.CandidateOnly && !result.PublishedToScheduler && !result.CanProject &&
              result.Receipt is null,
            $"14K.3A-3 keeps {scenario} candidate-only and non-projectable.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed class ThrowIfCalledDependencies :
        ISingingAlignmentAudioIntegrityVerifier,
        ISingingAlignmentLocalRunner,
        ISingingAlignmentCandidateMappingEvaluator
    {
        public int InvocationCount { get; private set; }
        public bool IsExplicitlyEnabled => true;

        public Task<SingingAlignmentAudioIntegrity> InspectAsync(
            string path, CancellationToken cancellationToken)
        {
            InvocationCount++;
            throw new InvalidOperationException("Unexpected integrity adapter invocation.");
        }

        public Task<SingingAlignmentLocalRunnerResult?> RunAsync(
            string vocalWavPath, string exactLyrics, CancellationToken cancellationToken)
        {
            InvocationCount++;
            throw new InvalidOperationException("Unexpected local runner invocation.");
        }

        public Task<(bool IsCandidate, string ReasonCode)> EvaluateAsync(
            AiSyncIncrementalSessionContract.Session session,
            VocalToInstrumentalMapBundle map,
            SingingAlignmentBenchmarkContract.CandidateResult vocalAlignment,
            CancellationToken cancellationToken)
        {
            InvocationCount++;
            throw new InvalidOperationException("Unexpected mapping adapter invocation.");
        }
    }
}
