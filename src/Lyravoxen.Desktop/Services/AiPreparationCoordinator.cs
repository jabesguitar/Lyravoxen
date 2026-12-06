using System.Collections.Concurrent;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

internal enum AiPreparationMode
{
    Offline,
    Hybrid,
    Online
}

internal enum AiPreparationPriority
{
    CurrentPlayback = 0,
    NextTrack = 10,
    Request = 20,
    Background = 30
}

/// <summary>
/// Shared single-flight scheduler for lyric discovery. Lower numeric priority runs first.
/// Duplicate requests join one job; a later higher-priority request promotes that job.
/// </summary>
internal sealed class AiPreparationCoordinator
{
    private sealed class Job
    {
        public required string Key { get; init; }
        public required string VideoId { get; init; }
        public required IReadOnlyCollection<LibraryFolder> LibrarySnapshot { get; init; }
        public required TaskCompletionSource<LyricsPreview> Completion { get; init; }
        public AiPreparationPriority Priority { get; set; }
        public AiPreparationMode Mode { get; init; }
        public bool Force { get; set; }
        public long Revision { get; set; }
        public bool IsRunning { get; set; }
    }

    private readonly object _gate = new();
    private readonly Dictionary<string, Job> _inFlight = new(StringComparer.OrdinalIgnoreCase);
    private readonly PriorityQueue<(Job Job, long Revision), (int Priority, long Sequence)> _queue = new();
    private readonly SemaphoreSlim _signal = new(0);
    private readonly Task[] _workers;
    private readonly Func<string, IReadOnlyCollection<LibraryFolder>, Task<LyricsPreview>> _lookup;
    private readonly Func<string, IReadOnlyCollection<LibraryFolder>, Task<LyricsPreview>> _onlineLookup;
    private long _sequence;

    public AiPreparationCoordinator(
        int workerCount = 2,
        Func<string, IReadOnlyCollection<LibraryFolder>, Task<LyricsPreview>>? lookup = null,
        Func<string, IReadOnlyCollection<LibraryFolder>, Task<LyricsPreview>>? onlineLookup = null)
    {
        _lookup = lookup ?? ((videoId, library) => LyricsPreviewService.CheckAsync(videoId, library));
        _onlineLookup = onlineLookup ?? ((videoId, library) => LyricsPreviewService.CheckOnlineAsync(videoId, library));
        var count = Math.Clamp(workerCount, 1, 2);
        _workers = Enumerable.Range(0, count)
            .Select(_ => Task.Run(WorkerLoopAsync))
            .ToArray();
    }

    public Task<LyricsPreview> PrepareLyricsAsync(
        string videoId,
        IReadOnlyCollection<LibraryFolder> library,
        AiPreparationPriority priority = AiPreparationPriority.Background,
        AiPreparationMode mode = AiPreparationMode.Hybrid,
        bool force = false,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(videoId))
            throw new ArgumentException("Video ID obrigatório.", nameof(videoId));

        var key = videoId.Trim();
        var jobKey = ((int)mode).ToString() + ":" + key;
        Task<LyricsPreview> sharedTask;

        lock (_gate)
        {
            if (_inFlight.TryGetValue(jobKey, out var existing))
            {
                existing.Force |= force;
                if (!existing.IsRunning && priority < existing.Priority)
                {
                    existing.Priority = priority;
                    existing.Revision++;
                    Enqueue(existing);
                }
                sharedTask = existing.Completion.Task;
            }
            else
            {
                var job = new Job
                {
                    Key = jobKey,
                    VideoId = key,
                    LibrarySnapshot = SnapshotLibrary(library),
                    Priority = priority,
                    Mode = mode,
                    Force = force,
                    Completion = new TaskCompletionSource<LyricsPreview>(TaskCreationOptions.RunContinuationsAsynchronously)
                };
                _inFlight.Add(jobKey, job);
                Enqueue(job);
                sharedTask = job.Completion.Task;
            }
        }

        return cancellationToken.CanBeCanceled
            ? sharedTask.WaitAsync(cancellationToken)
            : sharedTask;
    }

    public bool TryGetStatus(
        string videoId,
        AiPreparationMode mode,
        out bool isRunning,
        out AiPreparationPriority priority)
    {
        lock (_gate)
        {
            var key = ((int)mode).ToString() + ":" + videoId.Trim();
            if (_inFlight.TryGetValue(key, out var job))
            {
                isRunning = job.IsRunning;
                priority = job.Priority;
                return true;
            }
        }

        isRunning = false;
        priority = AiPreparationPriority.Background;
        return false;
    }

    private void Enqueue(Job job)
    {
        _queue.Enqueue((job, job.Revision), ((int)job.Priority, ++_sequence));
        _signal.Release();
    }

    private async Task WorkerLoopAsync()
    {
        while (true)
        {
            await _signal.WaitAsync().ConfigureAwait(false);
            Job? job = null;

            lock (_gate)
            {
                while (_queue.TryDequeue(out var entry, out _))
                {
                    if (_inFlight.TryGetValue(entry.Job.Key, out var current) &&
                        ReferenceEquals(current, entry.Job) &&
                        current.Revision == entry.Revision)
                    {
                        current.IsRunning = true;
                        job = current;
                        break;
                    }
                }
            }

            if (job is null) continue;

            try
            {
                var sourceVideo = job.LibrarySnapshot.SelectMany(folder => folder.Videos)
                    .FirstOrDefault(video => !video.IsOffline &&
                        string.Equals(video.VideoId, job.VideoId, StringComparison.Ordinal));
                var track = string.IsNullOrWhiteSpace(sourceVideo?.TrackName)
                    ? sourceVideo?.Title ?? ""
                    : sourceVideo.TrackName;
                var compositionKey = SyncProfileStore.BuildCompositionKey(
                    track, sourceVideo?.Artist, sourceVideo?.Composer);
                IReadOnlyList<SyncProfile> savedProfiles = Array.Empty<SyncProfile>();
                if (compositionKey.Length > 0)
                {
                    try
                    {
                        savedProfiles = await SyncProfileStore.FindCandidatesAsync(
                            SyncProfileStore.DefaultDirectory, compositionKey).ConfigureAwait(false);
                    }
                    catch (Exception profileError)
                    {
                        AppLog.Error("[IA preparação] Falha ao consultar perfis locais; continuando a busca de letra.", profileError);
                    }
                }

                var result = job.Mode switch
                {
                    AiPreparationMode.Offline => LyricsPreviewService.CheckLocal(job.VideoId, job.LibrarySnapshot),
                    AiPreparationMode.Online => await _onlineLookup(job.VideoId, job.LibrarySnapshot).ConfigureAwait(false),
                    _ => job.Force
                        ? await LyricsPreviewService.CheckAsync(job.VideoId, job.LibrarySnapshot, force: true).ConfigureAwait(false)
                        : await _lookup(job.VideoId, job.LibrarySnapshot).ConfigureAwait(false)
                };
                job.Completion.TrySetResult(result with
                {
                    SavedProfileCandidates = savedProfiles.ToList()
                });
            }
            catch (Exception ex)
            {
                job.Completion.TrySetException(ex);
            }
            finally
            {
                lock (_gate)
                {
                    if (_inFlight.TryGetValue(job.Key, out var current) && ReferenceEquals(current, job))
                        _inFlight.Remove(job.VideoId);
                }
            }
        }
    }

    private static IReadOnlyCollection<LibraryFolder> SnapshotLibrary(IReadOnlyCollection<LibraryFolder> library) =>
        library.Select(folder => new LibraryFolder
        {
            Id = folder.Id,
            Name = folder.Name,
            Videos = (folder.Videos ?? new List<LibraryVideo>()).Select(video => new LibraryVideo
            {
                VideoId = video.VideoId,
                Title = video.Title,
                TrackName = video.TrackName,
                Artist = video.Artist,
                Composer = video.Composer,
                Url = video.Url,
                IsOffline = video.IsOffline,
                LocalPath = video.LocalPath,
                Format = video.Format,
                FullLyrics = video.FullLyrics,
                Cues = (video.Cues ?? new List<LyricCue>()).Select(cue => new LyricCue { Seconds = cue.Seconds, Text = cue.Text }).ToList(),
                SavedAt = video.SavedAt
            }).ToList()
        }).ToArray();

    /// <summary>Removes a completed or obsolete cache entry; active work is not force-cancelled.</summary>
    public void Forget(string videoId)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return;
        lock (_gate)
        {
            foreach (var key in _inFlight.Where(pair => string.Equals(pair.Value.VideoId, videoId.Trim(), StringComparison.OrdinalIgnoreCase) && pair.Value.Completion.Task.IsCompleted).Select(pair => pair.Key).ToList())
                _inFlight.Remove(key);
        }
    }
}
