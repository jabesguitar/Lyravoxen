using System.Collections.Concurrent;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Single-flight coordinator for pre-play lyric discovery.
/// This first stage deduplicates the existing lyric lookup; it does not claim
/// to perform sung-word forced alignment yet.
/// </summary>
internal sealed class AiPreparationCoordinator
{
    private readonly ConcurrentDictionary<string, Lazy<Task<LyricsPreview>>> _inFlight =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim _capacity = new(2, 2);

    public Task<LyricsPreview> PrepareLyricsAsync(
        string videoId,
        IReadOnlyCollection<LibraryFolder> library,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(videoId))
            throw new ArgumentException("Video ID obrigatório.", nameof(videoId));

        var key = videoId.Trim();
        var lazy = _inFlight.GetOrAdd(key, _ => new Lazy<Task<LyricsPreview>>(
            () => RunLookupAsync(key, library, cancellationToken),
            LazyThreadSafetyMode.ExecutionAndPublication));

        return AwaitAndReleaseAsync(key, lazy);
    }

    private async Task<LyricsPreview> AwaitAndReleaseAsync(
        string key,
        Lazy<Task<LyricsPreview>> lazy)
    {
        try { return await lazy.Value.ConfigureAwait(false); }
        finally
        {
            if (_inFlight.TryGetValue(key, out var current) && ReferenceEquals(current, lazy))
                _inFlight.TryRemove(key, out _);
        }
    }

    private async Task<LyricsPreview> RunLookupAsync(
        string videoId,
        IReadOnlyCollection<LibraryFolder> library,
        CancellationToken cancellationToken)
    {
        await _capacity.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await LyricsPreviewService.CheckAsync(videoId, library).ConfigureAwait(false);
        }
        finally
        {
            _capacity.Release();
        }
    }

    /// <summary>Allows a later explicit retry after a transient failed lookup.</summary>
    public void Forget(string videoId)
    {
        if (!string.IsNullOrWhiteSpace(videoId))
            _inFlight.TryRemove(videoId.Trim(), out _);
    }
}
