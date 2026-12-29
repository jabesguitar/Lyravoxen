using System;
using System.Threading;
using System.Threading.Tasks;

namespace Lyravoxen.Services;

/// <summary>
/// Owns exactly one successful SemaphoreSlim acquisition and releases it at most once.
/// Cancellation while waiting never releases a semaphore owned by another operation.
/// </summary>
public sealed class AsyncSemaphoreLease : IAsyncDisposable
{
    private SemaphoreSlim? _semaphore;

    private AsyncSemaphoreLease(SemaphoreSlim semaphore) => _semaphore = semaphore;

    public static async ValueTask<AsyncSemaphoreLease> AcquireAsync(
        SemaphoreSlim semaphore,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(semaphore);
        await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        return new AsyncSemaphoreLease(semaphore);
    }

    public ValueTask DisposeAsync()
    {
        Interlocked.Exchange(ref _semaphore, null)?.Release();
        return ValueTask.CompletedTask;
    }
}
