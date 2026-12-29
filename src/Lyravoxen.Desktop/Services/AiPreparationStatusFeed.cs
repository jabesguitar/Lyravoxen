using Lyravoxen.Models;

namespace Lyravoxen.Services;

internal enum AiPreparationPriority { CurrentPlayback = 0, NextTrack = 10, Request = 20, Background = 30 }

internal enum AiPreparationStage
{
    Received, Queued, Identifying, LookingUpProfile, FindingLyrics,
    Aligning, Saving, SavingProfile, Ready, NeedsReview, Failed, Cancelled
}

internal sealed record AiPreparationStatus(
    string JobKey, string VideoId, AiPreparationMode Mode,
    AiPreparationPriority Priority, AiPreparationStage Stage,
    DateTime UpdatedAtUtc, string? Message = null, bool IsAlignment = false)
{
    public bool IsTerminal => Stage is AiPreparationStage.Ready or AiPreparationStage.NeedsReview
        or AiPreparationStage.Failed or AiPreparationStage.Cancelled;
}

internal sealed class AiPreparationStatusChangedEventArgs(AiPreparationStatus status) : EventArgs
{
    public AiPreparationStatus Status { get; } = status;
}

/// <summary>Thread-safe preparation status feed. UI subscribers marshal updates to the dispatcher.</summary>
internal sealed class AiPreparationStatusFeed
{
    private const int MaxRetainedStatuses = 200;
    private readonly object _gate = new();
    private readonly Dictionary<string, AiPreparationStatus> _items = new(StringComparer.Ordinal);
    public event EventHandler<AiPreparationStatusChangedEventArgs>? Changed;

    public IReadOnlyList<AiPreparationStatus> Snapshot()
    {
        lock (_gate)
            return _items.Values.OrderBy(item => item.Priority)
                .ThenByDescending(item => item.UpdatedAtUtc).ToArray();
    }

    // A finished discovery stage must not hide an active alignment for the same recording.
    // Only relevant recordings participate; current playback wins among active work.
    public AiPreparationStatus? SelectIndicator(Func<AiPreparationStatus, bool> isRelevant) =>
        Snapshot().Where(isRelevant)
            .GroupBy(item => item.VideoId, StringComparer.Ordinal)
            .Select(group => group.OrderByDescending(item => item.IsAlignment && !item.IsTerminal)
                .ThenBy(item => item.IsAlignment && !item.IsTerminal ? (int)item.Priority : 0)
                .ThenByDescending(item => item.UpdatedAtUtc).First())
            .OrderBy(item => item.IsTerminal)
            .ThenBy(item => item.Priority)
            .ThenByDescending(item => item.UpdatedAtUtc)
            .FirstOrDefault();

    public void Publish(AiPreparationStatus status)
    {
        lock (_gate)
        {
            _items[status.JobKey] = status;
            if (_items.Count > MaxRetainedStatuses)
            {
                var excess = _items.Values
                    .OrderBy(item => item.UpdatedAtUtc)
                    .Take(_items.Count - MaxRetainedStatuses)
                    .Select(item => item.JobKey)
                    .ToList();
                foreach (var key in excess) _items.Remove(key);
            }
        }
        Changed?.Invoke(this, new AiPreparationStatusChangedEventArgs(status));
    }

    public void Remove(string jobKey)
    {
        lock (_gate) _items.Remove(jobKey);
    }
}