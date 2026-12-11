using System.Diagnostics;

namespace Lyravoxen.Services;

public sealed record ShadowAlignmentRetryReport(
    AlignmentEngineRunResult FinalResult,
    IReadOnlyList<AlignmentEngineRunResult> Attempts,
    bool ShadowOnly,
    TimeSpan Elapsed);

/// <summary>
/// Executes bounded retries through an injected attempt delegate. The delegate must target
/// an isolated diagnostic/shadow execution path; this coordinator never receives or mutates live cues.
/// </summary>
public sealed class ShadowAlignmentRetryCoordinator
{
    public async Task<ShadowAlignmentRetryReport> RunAsync(
        Func<int, CancellationToken, Task<AlignmentEngineRunResult>> executeAttempt,
        int maximumRetries,
        TimeSpan globalBudget,
        CancellationToken cancellationToken = default,
        Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
    {
        ArgumentNullException.ThrowIfNull(executeAttempt);
        if (maximumRetries is < 0 or > ShadowAlignmentRetryPolicy.MaximumAllowedRetries)
            throw new ArgumentOutOfRangeException(nameof(maximumRetries));
        if (globalBudget <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(globalBudget));

        var watch = Stopwatch.StartNew();
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(globalBudget);
        var attempts = new List<AlignmentEngineRunResult>(maximumRetries + 1);
        AlignmentEngineRunResult? last = null;

        for (var attempt = 1; attempt <= maximumRetries + 1; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var remaining = globalBudget - watch.Elapsed;
            if (remaining <= TimeSpan.Zero)
            {
                last = BudgetResult(last, watch.Elapsed);
                break;
            }

            try
            {
                last = await executeAttempt(attempt, budget.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException) when (budget.IsCancellationRequested)
            {
                last = BudgetResult(last, watch.Elapsed);
                attempts.Add(last);
                break;
            }
            attempts.Add(last);

            var decision = ShadowAlignmentRetryPolicy.Evaluate(
                last.Status, last.ReasonCode, attempt, maximumRetries,
                globalBudget - watch.Elapsed, cancellationToken.IsCancellationRequested);
            if (!decision.ShouldRetry)
                break;

            if (decision.Delay > TimeSpan.Zero)
            {
                try
                {
                    if (delayAsync is null)
                        await Task.Delay(decision.Delay, budget.Token).ConfigureAwait(false);
                    else
                        await delayAsync(decision.Delay, budget.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (OperationCanceledException) when (budget.IsCancellationRequested)
                {
                    last = BudgetResult(last, watch.Elapsed);
                    attempts.Add(last);
                    break;
                }
            }
        }

        watch.Stop();
        last ??= new AlignmentEngineRunResult("unknown", "unknown",
            AlignmentEngineRunStatus.Failed, null, "retry_no_attempt_executed", watch.Elapsed);
        return new ShadowAlignmentRetryReport(last, attempts.ToArray(), true, watch.Elapsed);
    }

    private static AlignmentEngineRunResult BudgetResult(AlignmentEngineRunResult? previous, TimeSpan elapsed) =>
        new(previous?.EngineId ?? "unknown", previous?.ModelRevision ?? "unknown",
            AlignmentEngineRunStatus.TimedOut, null, "retry_global_budget_exhausted", elapsed);
}
