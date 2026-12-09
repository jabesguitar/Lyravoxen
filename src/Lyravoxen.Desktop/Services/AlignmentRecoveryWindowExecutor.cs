using System.Diagnostics;

namespace Lyravoxen.Services;

public sealed record AlignmentRecoveryWindowExecution(
    AlignmentRecoveryWindow Window, AlignmentEngineRunResult FinalResult,
    IReadOnlyList<AlignmentEngineRunResult> Attempts, bool ShadowOnly);

public sealed record AlignmentRecoveryWindowExecutionReport(
    IReadOnlyList<AlignmentRecoveryWindowExecution> Windows,
    bool ShadowOnly, bool Cancelled, bool BudgetExhausted, TimeSpan Elapsed);

/// <summary>Sequential bounded executor for planner-produced diagnostic windows; never mutates live cues.</summary>
public sealed class AlignmentRecoveryWindowExecutor
{
    public async Task<AlignmentRecoveryWindowExecutionReport> ExecuteAsync(
        AlignmentRecoveryWindowPlan plan,
        Func<AlignmentRecoveryWindow, int, CancellationToken, Task<AlignmentEngineRunResult>> executeWindow,
        TimeSpan globalBudget, int maximumRetries = 1, int maximumWindows = 8,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(executeWindow);
        if (globalBudget <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(globalBudget));
        if (maximumRetries is < 0 or > ShadowAlignmentRetryPolicy.MaximumAllowedRetries)
            throw new ArgumentOutOfRangeException(nameof(maximumRetries));
        if (maximumWindows is < 1 or > 32) throw new ArgumentOutOfRangeException(nameof(maximumWindows));
        var watch = Stopwatch.StartNew();
        var results = new List<AlignmentRecoveryWindowExecution>();
        if (!plan.IsComparable || plan.Windows is null || plan.Windows.Count == 0)
            return new AlignmentRecoveryWindowExecutionReport(results, true, false, false, watch.Elapsed);

        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(globalBudget);
        var selected = plan.Windows.Take(maximumWindows).ToArray();
        var exhausted = false;
        foreach (var window in selected)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var remaining = globalBudget - watch.Elapsed;
            if (remaining <= TimeSpan.Zero || budget.IsCancellationRequested)
            {
                exhausted = true;
                break;
            }
            var coordinator = new ShadowAlignmentRetryCoordinator();
            try
            {
                var report = await coordinator.RunAsync(
                    (attempt, token) => executeWindow(window, attempt, token),
                    maximumRetries, remaining, budget.Token).ConfigureAwait(false);
                results.Add(new AlignmentRecoveryWindowExecution(window, report.FinalResult,
                    report.Attempts, true));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (OperationCanceledException)
            {
                exhausted = true;
                break;
            }
        }
        watch.Stop();
        return new AlignmentRecoveryWindowExecutionReport(results, true, false, exhausted, watch.Elapsed);
    }
}
