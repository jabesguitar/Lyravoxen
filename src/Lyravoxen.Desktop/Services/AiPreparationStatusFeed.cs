using Lyravoxen.Models;

namespace Lyravoxen.Services;

internal enum AiPreparationStage
{
    Received, Queued, Identifying, LookingUpProfile, FindingLyrics,
    Aligning, Saving, SavingProfile, Ready, NeedsReview, Failed, Cancelled
}

internal sealed record AiPreparationStatus(
    string JobKey, string VideoId, AiPreparationMode Mode,
    AiPreparationPriority Priority, AiPreparationStage Stage,
    DateTime UpdatedAtUtc, string? Message = null);

internal sealed class AiPreparationStatusChangedEventArgs(AiPreparationStatus status) : EventArgs
{
    public AiPreparationStatus Status { get; } = status;
}

/// <summary>Thread-safe preparation status feed. UI subscribers marshal updates to the dispatcher.</summary>
internal sealed class AiPreparationStatusFeed
{
    private const int MaxEntries = 200;
    private const int MaxRetainedStatuses = 250;
    private readonly object _gate = new();
    private readonly Dictionary<string, AiPreparationStatus> _items = new(StringComparer.OrdinalIgnoreCase);
    public event EventHandler<AiPreparationStatusChangedEventArgs>? Changed;

    public IReadOnlyList<AiPreparationStatus> Snapshot()
    {
        lock (_gate)
            return _items.Values.OrderBy(item => item.Priority)
                .ThenByDescending(item => item.UpdatedAtUtc).ToArray();
    }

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