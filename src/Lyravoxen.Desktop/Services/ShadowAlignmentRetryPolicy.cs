namespace Lyravoxen.Services;

public enum ShadowAlignmentRetryDisposition
{
    Retry,
    StopSucceeded,
    StopCancelled,
    StopIncompatible,
    StopAttemptsExhausted,
    StopBudgetExhausted,
    StopNonTransientFailure
}

public sealed record ShadowAlignmentRetryDecision(
    ShadowAlignmentRetryDisposition Disposition,
    int CurrentAttempt,
    int NextAttempt,
    TimeSpan Delay,
    string ReasonCode)
{
    public bool ShouldRetry => Disposition == ShadowAlignmentRetryDisposition.Retry;
}

/// <summary>
/// Deterministic retry policy for shadow-only alignment runs.
/// It does not execute engines, alter cues, or promote candidate timelines.
/// </summary>
public static class ShadowAlignmentRetryPolicy
{
    public const int MaximumAllowedRetries = 2;
    private static readonly TimeSpan MaximumDelay = TimeSpan.FromSeconds(8);

    public static ShadowAlignmentRetryDecision Evaluate(
        AlignmentEngineRunStatus status,
        string? reasonCode,
        int currentAttempt,
        int maximumRetries,
        TimeSpan remainingGlobalBudget,
        bool cancellationRequested)
    {
        if (currentAttempt < 1)
            throw new ArgumentOutOfRangeException(nameof(currentAttempt));
        if (maximumRetries is < 0 or > MaximumAllowedRetries)
            throw new ArgumentOutOfRangeException(nameof(maximumRetries));
        if (remainingGlobalBudget < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(remainingGlobalBudget));

        if (cancellationRequested || status == AlignmentEngineRunStatus.Cancelled)
            return Stop(ShadowAlignmentRetryDisposition.StopCancelled, "retry_cancelled");
        if (status == AlignmentEngineRunStatus.Succeeded)
            return Stop(ShadowAlignmentRetryDisposition.StopSucceeded, "retry_not_needed");
        if (status == AlignmentEngineRunStatus.Incompatible)
            return Stop(ShadowAlignmentRetryDisposition.StopIncompatible, "retry_engine_incompatible");
        if (currentAttempt > maximumRetries)
            return Stop(ShadowAlignmentRetryDisposition.StopAttemptsExhausted, "retry_attempts_exhausted");
        if (remainingGlobalBudget <= TimeSpan.Zero)
            return Stop(ShadowAlignmentRetryDisposition.StopBudgetExhausted, "retry_global_budget_exhausted");

        if (!IsTransient(status, reasonCode))
            return Stop(ShadowAlignmentRetryDisposition.StopNonTransientFailure, "retry_failure_not_transient");

        var exponent = Math.Min(currentAttempt - 1, 4);
        var delay = TimeSpan.FromSeconds(Math.Min(Math.Pow(2, exponent), MaximumDelay.TotalSeconds));
        if (delay >= remainingGlobalBudget)
            return Stop(ShadowAlignmentRetryDisposition.StopBudgetExhausted, "retry_delay_exceeds_budget");

        return new ShadowAlignmentRetryDecision(
            ShadowAlignmentRetryDisposition.Retry,
            currentAttempt,
            currentAttempt + 1,
            delay,
            "retry_transient_failure");

        ShadowAlignmentRetryDecision Stop(ShadowAlignmentRetryDisposition disposition, string reason) =>
            new(disposition, currentAttempt, currentAttempt, TimeSpan.Zero, reason);
    }

    private static bool IsTransient(AlignmentEngineRunStatus status, string? reasonCode)
    {
        if (status == AlignmentEngineRunStatus.TimedOut)
            return true;
        if (status != AlignmentEngineRunStatus.Failed || string.IsNullOrWhiteSpace(reasonCode))
            return false;

        return reasonCode.Equals("engine_timeout", StringComparison.Ordinal) ||
               reasonCode.Equals("adapter_temporarily_unavailable", StringComparison.Ordinal) ||
               reasonCode.Equals("engine_exception_IO", StringComparison.Ordinal) ||
               reasonCode.Equals("engine_exception_IOException", StringComparison.Ordinal) ||
               reasonCode.Equals("staging_volume_temporarily_unavailable", StringComparison.Ordinal);
    }
}
