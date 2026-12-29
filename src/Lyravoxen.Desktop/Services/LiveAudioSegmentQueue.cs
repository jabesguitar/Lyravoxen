using System.Runtime.CompilerServices;

namespace Lyravoxen.Services;

internal readonly record struct LiveAudioSegment(short[] Samples, double StartSeconds);

/// <summary>
/// A completion-aware queue for captured playback segments. Complete() wakes the reader,
/// but queued segments are always returned before the reader terminates.
/// </summary>
internal sealed class LiveAudioSegmentQueue : IDisposable
{
    private readonly Queue<LiveAudioSegment> _queue = new();
    private readonly SemaphoreSlim _signal = new(0);
    private readonly object _gate = new();
    private bool _completed;
    private bool _disposed;

    public void Enqueue(short[] samples, double startSeconds)
    {
        ArgumentNullException.ThrowIfNull(samples);
        if (samples.Length == 0) return;
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_completed) throw new InvalidOperationException("A fila de áudio já foi concluída.");
            _queue.Enqueue(new LiveAudioSegment(samples, startSeconds));
            _signal.Release();
        }
    }

    public void Complete()
    {
        lock (_gate)
        {
            if (_disposed || _completed) return;
            _completed = true;
            _signal.Release();
        }
    }

    public async IAsyncEnumerable<LiveAudioSegment> ReadAllAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        while (true)
        {
            await _signal.WaitAsync(cancellationToken).ConfigureAwait(false);
            LiveAudioSegment segment = default;
            bool hasSegment;
            bool isCompleted;
            lock (_gate)
            {
                hasSegment = _queue.Count > 0;
                if (hasSegment) segment = _queue.Dequeue();
                isCompleted = _completed && !hasSegment;
            }

            if (hasSegment)
            {
                yield return segment;
                continue;
            }
            if (isCompleted) yield break;
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _disposed = true;
            _signal.Dispose();
        }
    }
}
