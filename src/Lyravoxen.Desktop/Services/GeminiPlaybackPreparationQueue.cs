using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

internal sealed record GeminiPreparationKey(string VideoId, string Track, string Artist,
    string TextRevision, string EvidenceRevision)
{
    public static GeminiPreparationKey Create(string videoId, string track, string artist,
        IReadOnlyList<string> lines, IReadOnlyList<LyricCue> independent) =>
        new(videoId, GeminiCandidateProjectionPolicy.Normalize(track),
            GeminiCandidateProjectionPolicy.Normalize(artist), Revision(lines), Revision(independent));

    private static string Revision<T>(T value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value))));
}

/// <summary>
/// One serialized alignment stage of AiPreparationCoordinator. Discovery workers
/// remain free while a remote alignment runs. All UI factories are submitted from
/// the dispatcher, whose context is captured by the pump. Cache is session-only.
/// </summary>
internal sealed class GeminiPlaybackPreparationQueue
{
    private sealed class Job
    {
        public required GeminiPreparationKey Key { get; init; }
        public required Func<CancellationToken, Task<GeminiPlaybackCandidate?>> Execute { get; init; }
        public int Priority { get; set; }
        public long Sequence { get; init; }
        public int Waiters { get; set; }
        public bool Abandoned { get; set; }
        public CancellationTokenSource Source { get; } = new();
        public TaskCompletionSource<GeminiPlaybackCandidate?> Completion { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private sealed record Cached(GeminiPlaybackCandidate? Candidate, DateTime ExpiresUtc);
    private readonly object _gate = new();
    private readonly Dictionary<GeminiPreparationKey, Job> _jobs = new();
    private readonly Dictionary<GeminiPreparationKey, Cached> _cache = new();
    private readonly List<Job> _pending = new();
    private Job? _active;
    private bool _pumping;
    private long _sequence;

    public Task<GeminiPlaybackCandidate?> PrepareAsync(GeminiPreparationKey key, int priority,
        bool force, Func<CancellationToken, Task<GeminiPlaybackCandidate?>> execute,
        CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled<GeminiPlaybackCandidate?>(cancellationToken);

        Job job;
        Job? preempt = null;
        bool start = false;
        lock (_gate)
        {
            if (!force && _cache.TryGetValue(key, out var cached) && cached.ExpiresUtc > DateTime.UtcNow)
                return Task.FromResult(cached.Candidate);

            if (_jobs.TryGetValue(key, out var existing) && !existing.Abandoned && !existing.Source.IsCancellationRequested &&
                !existing.Completion.Task.IsCompleted)
            {
                job = existing;
                job.Priority = Math.Min(job.Priority, priority);
            }
            else
            {
                if (priority > 0 && _pending.Count >= 20)
                    return Task.FromResult<GeminiPlaybackCandidate?>(null);
                _cache.Remove(key);
                job = new Job { Key = key, Priority = priority, Sequence = ++_sequence, Execute = execute };
                _jobs[key] = job;
                _pending.Add(job);
            }

            job.Waiters++;
            if (priority == 0 && _active is { Priority: > 0 } active && active.Key != key)
            {
                active.Abandoned = true;
                preempt = active;
            }
            if (!_pumping) { _pumping = true; start = true; }
        }

        TryCancel(preempt);
        if (start) _ = PumpAsync();
        return AwaitAsync(job, cancellationToken);
    }

    public void Promote(GeminiPreparationKey key, int priority)
    {
        lock (_gate)
            if (_jobs.TryGetValue(key, out var job))
                job.Priority = Math.Min(job.Priority, priority);
    }

    public void CancelBackground() => CancelMatching(backgroundOnly: true);
    public void CancelAll() => CancelMatching(backgroundOnly: false);

    private void CancelMatching(bool backgroundOnly)
    {
        Job[] jobs;
        lock (_gate)
        {
            jobs = _jobs.Values.Where(job => !backgroundOnly || job.Priority > 0).ToArray();
            foreach (var job in jobs) job.Abandoned = true;
        }
        foreach (var job in jobs) TryCancel(job);
    }

    private static void TryCancel(Job? job)
    {
        if (job is null) return;
        try { job.Source.Cancel(); }
        catch (ObjectDisposedException) { }
        catch (AggregateException) { }
    }

    private async Task<GeminiPlaybackCandidate?> AwaitAsync(Job job, CancellationToken token)
    {
        try { return await job.Completion.Task.WaitAsync(token).ConfigureAwait(false); }
        finally
        {
            bool cancel;
            lock (_gate)
            {
                cancel = --job.Waiters == 0 && !job.Completion.Task.IsCompleted;
                if (cancel) job.Abandoned = true;
            }
            if (cancel) TryCancel(job);
        }
    }

    private async Task PumpAsync()
    {
        while (true)
        {
            Job job;
            lock (_gate)
            {
                if (_pending.Count == 0) { _pumping = false; return; }
                job = _pending.OrderBy(item => item.Priority).ThenBy(item => item.Sequence).First();
                _pending.Remove(job);
                _active = job;
            }
            try
            {
                var token = job.Source.Token;
                lock (_gate)
                    if (job.Abandoned) throw new OperationCanceledException();
                token.ThrowIfCancellationRequested();
                var result = await job.Execute(token);
                token.ThrowIfCancellationRequested();
                if (result is not null &&
                    (!string.Equals(result.PlaybackVideoId, job.Key.VideoId, StringComparison.Ordinal) ||
                     string.IsNullOrWhiteSpace(result.SungVideoId) ||
                     string.Equals(result.SungVideoId, job.Key.VideoId, StringComparison.Ordinal)))
                    throw new InvalidOperationException("A preparação retornou outra identidade de gravação.");

                lock (_gate)
                {
                    if (job.Abandoned) throw new OperationCanceledException();
                    _cache[job.Key] = new Cached(result, DateTime.UtcNow.AddMinutes(result is null ? 2 : 30));
                    while (_cache.Count > 24)
                        _cache.Remove(_cache.OrderBy(pair => pair.Value.ExpiresUtc).First().Key);
                }
                job.Completion.TrySetResult(result);
            }
            catch (OperationCanceledException) { job.Completion.TrySetCanceled(); }
            catch (Exception ex) { job.Completion.TrySetException(ex); }
            finally
            {
                lock (_gate)
                {
                    _active = null;
                    if (_jobs.TryGetValue(job.Key, out var current) && ReferenceEquals(current, job))
                        _jobs.Remove(job.Key);
                }
                job.Source.Dispose();
            }
        }
    }
}
