using System.IO;
using Lyravoxen.Models;

namespace Lyravoxen.Services;


/// <summary>
/// Shared single-flight scheduler for lyric discovery. Cache entries are isolated by mode and engine version.
/// UI status events are raised from worker threads; subscribers must dispatch before touching controls.
/// </summary>
internal sealed record LocalAudioPreparationResult(
    string AudioFingerprint, string ArrangementSignature, string CompositionKey, string LyricsRevision,
    IReadOnlyList<SyncProfile> Candidates, IReadOnlyList<SyncProfile> ArrangementCandidates,
    SyncProfile? ExactValidatedProfile);

internal sealed class AiPreparationCoordinator
{
    private const string EngineVersion = "lyrics-discovery/3";
    private sealed class Job
    {
        public required string Key { get; init; }
        public required string VideoId { get; init; }
        public required IReadOnlyCollection<LibraryFolder> LibrarySnapshot { get; init; }
        public required TaskCompletionSource<LyricsPreview> Completion { get; init; }
        public AiPreparationPriority Priority { get; set; }
        public AiPreparationMode Mode { get; init; }
        public bool Force { get; set; }
        public bool AuditExistingOnly { get; init; }
        public long Revision { get; set; }
        public bool IsRunning { get; set; }
        public int ReferenceCount { get; set; }
    }

    private readonly object _gate = new();
    private readonly Dictionary<string, Job> _inFlight = new(StringComparer.Ordinal);
    private readonly PriorityQueue<(Job Job, long Revision), (int Priority, long Sequence)> _queue = new();
    private readonly SemaphoreSlim _signal = new(0);
    private readonly Task[] _workers;
    private readonly Func<string, IReadOnlyCollection<LibraryFolder>, Task<LyricsPreview>> _lookup;
    private readonly Func<string, IReadOnlyCollection<LibraryFolder>, Task<LyricsPreview>> _onlineLookup;
    private readonly PreparationResultCache _cache;
    private long _sequence;

    public AiPreparationStatusFeed StatusFeed { get; } = new();
    internal GeminiPlaybackPreparationQueue PlaybackAlignment { get; } = new();
    public event EventHandler<AiPreparationStatusChangedEventArgs>? StatusChanged;

    public AiPreparationCoordinator(
        int workerCount = 2,
        Func<string, IReadOnlyCollection<LibraryFolder>, Task<LyricsPreview>>? lookup = null,
        Func<string, IReadOnlyCollection<LibraryFolder>, Task<LyricsPreview>>? onlineLookup = null,
        PreparationResultCache? cache = null)
    {
        _lookup = lookup ?? ((videoId, library) => LyricsPreviewService.CheckAsync(videoId, library));
        _onlineLookup = onlineLookup ?? ((videoId, library) => LyricsPreviewService.CheckOnlineAsync(videoId, library));
        _cache = cache ?? new PreparationResultCache(
            Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,
                "Lyravoxen", "PreparationCache"), EngineVersion);
        var count = Math.Clamp(workerCount, 1, 2);
        _workers = Enumerable.Range(0, count).Select(_ => Task.Run(WorkerLoopAsync)).ToArray();
    }

    public Task<LyricsPreview> PrepareLyricsAsync(
        string videoId, IReadOnlyCollection<LibraryFolder> library,
        AiPreparationPriority priority = AiPreparationPriority.Background,
        AiPreparationMode mode = AiPreparationMode.Hybrid, bool force = false,
        CancellationToken cancellationToken = default, bool auditExistingOnly = false)
    {
        if (string.IsNullOrWhiteSpace(videoId))
            throw new ArgumentException("Video ID obrigatório.", nameof(videoId));

        var key = videoId.Trim();
        var jobKey = ((int)mode).ToString() + ":" + key + (auditExistingOnly ? ":saved-audit" : "");
        Task<LyricsPreview> sharedTask;
        Job selectedJob;
        AiPreparationStatus queuedStatus;

        lock (_gate)
        {
            // A completion continuation may run before the previous worker's finally.
            // Never join a completed task when a new request arrives in that window.
            if (_inFlight.TryGetValue(jobKey, out var completed) && completed.Completion.Task.IsCompleted)
                _inFlight.Remove(jobKey);
            if (_inFlight.TryGetValue(jobKey, out var existing))
            {
                existing.Force |= force;
                if (!existing.IsRunning && priority < existing.Priority)
                {
                    existing.Priority = priority;
                    existing.Revision++;
                    Enqueue(existing);
                }
                selectedJob = existing;
                existing.ReferenceCount++;
                queuedStatus = CreateStatus(existing, existing.IsRunning
                    ? AiPreparationStage.FindingLyrics : AiPreparationStage.Queued);
                sharedTask = existing.Completion.Task;
            }
            else
            {
                var job = new Job
                {
                    Key = jobKey, VideoId = key, LibrarySnapshot = SnapshotLibrary(library),
                    Priority = priority, Mode = mode, Force = force, AuditExistingOnly = auditExistingOnly,
                    Completion = new TaskCompletionSource<LyricsPreview>(TaskCreationOptions.RunContinuationsAsynchronously)
                };
                _inFlight.Add(jobKey, job);
                job.ReferenceCount = 1;
                selectedJob = job;
                Enqueue(job);
                queuedStatus = CreateStatus(job, AiPreparationStage.Queued);
                sharedTask = job.Completion.Task;
            }
        }

        Publish(queuedStatus);
        return AwaitSharedTaskAsync(selectedJob, sharedTask, cancellationToken);
    }


    private async Task<LyricsPreview> AwaitSharedTaskAsync(
        Job job, Task<LyricsPreview> sharedTask, CancellationToken cancellationToken)
    {
        try
        {
            return cancellationToken.CanBeCanceled
                ? await sharedTask.WaitAsync(cancellationToken).ConfigureAwait(false)
                : await sharedTask.ConfigureAwait(false);
        }
        finally
        {
            ReleaseJobReference(job);
        }
    }

    private void ReleaseJobReference(Job job)
    {
        AiPreparationStatus? cancelledStatus = null;
        lock (_gate)
        {
            if (job.ReferenceCount > 0) job.ReferenceCount--;
            if (job.ReferenceCount == 0 && !job.IsRunning && !job.Completion.Task.IsCompleted &&
                _inFlight.TryGetValue(job.Key, out var current) && ReferenceEquals(current, job))
            {
                _inFlight.Remove(job.Key);
                cancelledStatus = CreateStatus(job, AiPreparationStage.Cancelled,
                    "Todos os solicitantes cancelaram; tarefa removida antes de iniciar.");
            }
        }
        if (cancelledStatus is not null) Publish(cancelledStatus);
    }

    public async Task<LocalAudioPreparationResult> PrepareLocalAudioAsync(
        LibraryVideo video, AiPreparationPriority priority = AiPreparationPriority.CurrentPlayback,
        string? profileDirectory = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(video);
        if (string.IsNullOrWhiteSpace(video.LocalPath))
            throw new ArgumentException("Arquivo de áudio local obrigatório.", nameof(video));

        var identity = !string.IsNullOrWhiteSpace(video.VideoId)
            ? video.VideoId.Trim()
            : "local:" + Path.GetFullPath(video.LocalPath);
        var directory = profileDirectory ?? SyncProfileStore.DefaultDirectory;
        var track = string.IsNullOrWhiteSpace(video.TrackName) ? video.Title ?? "" : video.TrackName;
        var compositionKey = SyncProfileStore.BuildCompositionKey(track, video.Artist, video.Composer);

        PublishStatus(identity, AiPreparationMode.Offline, AiPreparationStage.Identifying,
            "Identificando arquivo de áudio local...", priority);
        try
        {
            var fingerprint = await LocalAudioFingerprintService.EnsureFingerprintAsync(video, cancellationToken)
                .ConfigureAwait(false);
            PublishStatus(identity, AiPreparationMode.Offline, AiPreparationStage.LookingUpProfile,
                "Consultando perfis locais da gravação...", priority);

            var candidates = compositionKey.Length == 0
                ? Array.Empty<SyncProfile>()
                : await SyncProfileStore.FindCandidatesAsync(directory, compositionKey, cancellationToken)
                    .ConfigureAwait(false);
            var arrangementCandidates = string.IsNullOrWhiteSpace(video.ArrangementFeatures)
                ? Array.Empty<SyncProfile>()
                : candidates.Where(profile =>
                    (string.Equals(profile.ArrangementSignature, video.ArrangementHash, StringComparison.Ordinal) ||
                     LocalAudioFingerprintService.CompareArrangementFeatures(
                         profile.ArrangementSignature, video.ArrangementFeatures) >= 0.75) &&
                    !string.Equals(profile.ArrangementFingerprint, fingerprint, StringComparison.Ordinal))
                    .ToArray();
            var lyricsRevision = SyncProfileStore.ComputeLyricsRevision(video.FullLyrics);
            SyncProfile? exact = null;
            if (compositionKey.Length > 0 && !string.IsNullOrWhiteSpace(fingerprint) &&
                !string.IsNullOrWhiteSpace(lyricsRevision))
            {
                exact = await SyncProfileStore.FindBestExactArrangementAsync(
                    directory, compositionKey, fingerprint, lyricsRevision,
                    requireValidated: true, cancellationToken: cancellationToken).ConfigureAwait(false);
            }

            PublishStatus(identity, AiPreparationMode.Offline,
                exact is null ? AiPreparationStage.NeedsReview : AiPreparationStage.Ready,
                exact is null
                    ? arrangementCandidates.Length > 0
                        ? $"{arrangementCandidates.Length} perfil(is) de arranjo semelhante encontrados; exigem revisão manual."
                        : candidates.Count == 0 ? "Nenhum perfil local exato encontrado." : "Há perfis candidatos, mas nenhum corresponde exatamente ao áudio e à letra."
                    : "Perfil Validated exato encontrado para o áudio local.",
                priority);
            return new LocalAudioPreparationResult(fingerprint, video.ArrangementFeatures, compositionKey, lyricsRevision, candidates, arrangementCandidates, exact);
        }
        catch (Exception ex)
        {
            PublishStatus(identity, AiPreparationMode.Offline, AiPreparationStage.Failed,
                "Falha na preparação do áudio local: " + ex.Message, priority);
            throw;
        }
    }

    public void PublishStatus(
        string videoId, AiPreparationMode mode, AiPreparationStage stage,
        string? message = null, AiPreparationPriority priority = AiPreparationPriority.CurrentPlayback,
        bool alignment = false)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return;
        var normalizedId = videoId.Trim();
        var key = ((int)mode).ToString() + ":" + normalizedId + (alignment ? ":alignment:" + (int)priority : "");
        Publish(new AiPreparationStatus(key, normalizedId, mode, priority, stage, DateTime.UtcNow, message, alignment));
    }

    public bool TryGetStatus(string videoId, AiPreparationMode mode,
        out bool isRunning, out AiPreparationPriority priority)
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

    private static AiPreparationStatus CreateStatus(Job job, AiPreparationStage stage, string? message = null) =>
        new(job.Key, job.VideoId, job.Mode, job.Priority, stage, DateTime.UtcNow, message);

    private void Publish(AiPreparationStatus status)
    {
        StatusFeed.Publish(status);
        StatusChanged?.Invoke(this, new AiPreparationStatusChangedEventArgs(status));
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
                        ReferenceEquals(current, entry.Job) && current.Revision == entry.Revision)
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
                if (RecordingLyricsHoldStore.Shared.IsHeld(job.VideoId))
                {
                    Publish(CreateStatus(job, AiPreparationStage.NeedsReview, RecordingLyricsHoldStore.ReviewMessage));
                    job.Completion.TrySetResult(LyricsPreviewService.Suspended(job.VideoId));
                    continue;
                }
                Publish(CreateStatus(job, AiPreparationStage.Identifying));
                if (job.AuditExistingOnly || job.Mode is AiPreparationMode.Offline or AiPreparationMode.Hybrid)
                {
                    var libraryPreview = FindLocalLibraryLyrics(job);
                    if (libraryPreview is not null)
                    {
                        Publish(CreateStatus(job, AiPreparationStage.LookingUpProfile));
                        var localProfiles = await FindSavedProfilesAsync(job).ConfigureAwait(false);
                        if (RecordingLyricsHoldStore.Shared.IsHeld(job.VideoId))
                        {
                            Publish(CreateStatus(job, AiPreparationStage.NeedsReview, RecordingLyricsHoldStore.ReviewMessage));
                            job.Completion.TrySetResult(LyricsPreviewService.Suspended(job.VideoId));
                            continue;
                        }
                        if (job.AuditExistingOnly)
                        {
                            var record = job.LibrarySnapshot.SelectMany(folder => folder.Videos)
                                .FirstOrDefault(video => string.Equals(video.VideoId, job.VideoId, StringComparison.Ordinal) &&
                                    !video.IsOffline && !RecordingLyricsHoldStore.Shared.IsRecordBlocked(video));
                            var missingCards = 0;
                            var comparison = record is null ? null : PlanFromStoredProfile(record, localProfiles, out missingCards);
                            var auditMessage = missingCards > 0
                                ? $"Conferência antecipada: {missingCards} cartão(ões) ausente(s) identificado(s); confirmar duração real e revisar. Cadastro preservado."
                                : comparison is null
                                ? "Letra salva preservada; não há perfil exato para conferência antecipada."
                                : comparison.Disposition == SavedTimelineAuditDisposition.CompleteMissingTiming
                                    ? "Conferência antecipada: há ocorrências ausentes. Preparar complementação e confirmar duração real; cadastro preservado."
                                : comparison.Disposition == SavedTimelineAuditDisposition.ReidentifyComposition
                                    ? "Conferência antecipada: texto/ordem divergente da referência; reidentificar antes de substituir."
                                : !comparison.IsComparable
                                    ? "Conferência antecipada inconclusiva; cadastro preservado."
                                    : comparison.RequiresReview
                                        ? $"Conferência antecipada: {comparison.PreservedCount} preservadas, {comparison.Changes.Count} divergentes e {comparison.UncertainCount} incertas; confirmar duração real."
                                        : "Tempos salvos conferem com perfil exato armazenado; confirmar duração quando disponível. Nenhuma alteração.";
                            // The duration above came from the stored reference, not the current media.
                            // A preliminary comparison cannot advertise final readiness.
                            Publish(CreateStatus(job, AiPreparationStage.NeedsReview, auditMessage));
                            job.Completion.TrySetResult(libraryPreview with { SavedProfileCandidates = localProfiles.ToList() });
                            continue;
                        }
                        var localNeedsReview = libraryPreview.Cues.Count == 0 ||
                            libraryPreview.Cues.Any(cue => cue.NeedsReview && !cue.IsManual);
                        Publish(CreateStatus(job, localNeedsReview ? AiPreparationStage.NeedsReview : AiPreparationStage.Ready,
                            localNeedsReview ? "Letra local encontrada; tempos ausentes ou provisórios exigem revisão." :
                                "Letra atual da biblioteca local prevaleceu sobre o cache."));
                        job.Completion.TrySetResult(libraryPreview with { SavedProfileCandidates = localProfiles.ToList() });
                        continue;
                    }
                }

                if (job.AuditExistingOnly)
                {
                    Publish(CreateStatus(job, AiPreparationStage.NeedsReview, "Ficha exata não encontrada para conferência antecipada; nenhuma consulta externa iniciada."));
                    job.Completion.TrySetResult(new LyricsPreview { Availability = LyricsAvailability.OfflineNotFound });
                    continue;
                }
                if (!job.Force && !RecordingLyricsHoldStore.Shared.WasHeld(job.VideoId))
                {
                    var cached = await _cache.TryGetAsync(job.VideoId, job.Mode).ConfigureAwait(false);
                    if (cached is not null)
                    {
                        Publish(CreateStatus(job, AiPreparationStage.LookingUpProfile));
                        var cachedProfiles = await FindSavedProfilesAsync(job).ConfigureAwait(false);
                        if (RecordingLyricsHoldStore.Shared.WasHeld(job.VideoId) ||
                            RecordingLyricsHoldStore.Shared.WasHeld(cached.SourceVideoId))
                        {
                            Publish(CreateStatus(job, AiPreparationStage.NeedsReview, RecordingLyricsHoldStore.ReviewMessage));
                            job.Completion.TrySetResult(LyricsPreviewService.Suspended(job.VideoId));
                            continue;
                        }
                        var cachedIdentityReview = LyricsPreviewService.RequiresSyncReviewForVideo(cached, job.VideoId);
                        var cachedNeedsReview = cachedIdentityReview || cached.Cues.Count == 0 ||
                            cached.Cues.Any(cue => cue.NeedsReview && !cue.IsManual);
                        Publish(CreateStatus(job,
                            cachedNeedsReview ? AiPreparationStage.NeedsReview : AiPreparationStage.Ready,
                            cachedIdentityReview ? LyricsPreviewService.BuildSyncReviewMessage(cached, job.VideoId) :
                            cachedNeedsReview ? "Resultado do cache tem tempos ausentes ou provisórios; exige revisão." :
                                "Resultado recuperado do cache persistente."));
                        job.Completion.TrySetResult(cached with { SavedProfileCandidates = cachedProfiles.ToList() });
                        continue;
                    }
                }

                Publish(CreateStatus(job, AiPreparationStage.LookingUpProfile));
                var profiles = await FindSavedProfilesAsync(job).ConfigureAwait(false);
                Publish(CreateStatus(job, AiPreparationStage.FindingLyrics));
                var result = job.Mode switch
                {
                    AiPreparationMode.Offline => LyricsPreviewService.CheckLocal(job.VideoId, job.LibrarySnapshot),
                    AiPreparationMode.Online => await _onlineLookup(job.VideoId, job.LibrarySnapshot).ConfigureAwait(false),
                    _ => job.Force
                        ? await LyricsPreviewService.CheckAsync(job.VideoId, job.LibrarySnapshot, force: true).ConfigureAwait(false)
                        : await _lookup(job.VideoId, job.LibrarySnapshot).ConfigureAwait(false)
                };

                if (RecordingLyricsHoldStore.Shared.IsHeld(job.VideoId) ||
                    RecordingLyricsHoldStore.Shared.IsHeld(result.SourceVideoId))
                {
                    Publish(CreateStatus(job, AiPreparationStage.NeedsReview, RecordingLyricsHoldStore.ReviewMessage));
                    job.Completion.TrySetResult(LyricsPreviewService.Suspended(job.VideoId));
                    continue;
                }
                // Only cache positive findings; transient NotFound/Error must not suppress later discovery.
                if (result.Availability is LyricsAvailability.Synced or LyricsAvailability.PlainOnly or LyricsAvailability.Library)
                {
                    var source = job.Mode switch
                    {
                        AiPreparationMode.Offline => "local-library",
                        AiPreparationMode.Online => "online-catalog",
                        _ => "hybrid-lookup"
                    };
                    Publish(CreateStatus(job, AiPreparationStage.Saving, "Salvando resultado de preparação no cache local."));
                    await _cache.SaveAsync(job.VideoId, job.Mode, result, source).ConfigureAwait(false);
                }

                var identityReview = LyricsPreviewService.RequiresSyncReviewForVideo(result, job.VideoId);
                var needsReview = identityReview || result.Cues.Any(cue => cue.NeedsReview && !cue.IsManual) ||
                    ((result.Availability is LyricsAvailability.Synced or LyricsAvailability.Library) && result.Cues.Count == 0);
                var finalStage = needsReview
                    ? AiPreparationStage.NeedsReview
                    : result.Availability is LyricsAvailability.Synced or LyricsAvailability.Library
                        ? AiPreparationStage.Ready
                        : result.Availability == LyricsAvailability.PlainOnly
                            ? AiPreparationStage.NeedsReview
                            : result.Availability == LyricsAvailability.Error
                                ? AiPreparationStage.Failed : AiPreparationStage.NeedsReview;
                var finalMessage = identityReview
                    ? LyricsPreviewService.BuildSyncReviewMessage(result, job.VideoId)
                    : needsReview ? "Tempos ausentes ou provisórios exigem revisão." : result.Headline;
                Publish(CreateStatus(job, finalStage, finalMessage));
                job.Completion.TrySetResult(result with { SavedProfileCandidates = profiles.ToList() });
            }
            catch (Exception ex)
            {
                Publish(CreateStatus(job, AiPreparationStage.Failed, ex.Message));
                job.Completion.TrySetException(ex);
            }
            finally
            {
                lock (_gate)
                {
                    if (_inFlight.TryGetValue(job.Key, out var current) && ReferenceEquals(current, job))
                        _inFlight.Remove(job.Key);
                }
            }
        }
    }


    // Early audit only: actual playback must recheck the measured duration.
    private static SavedTimelineRepairPlan? PlanFromStoredProfile(
        LibraryVideo video, IEnumerable<SyncProfile> profiles, out int missingCards)
    {
        missingCards = 0;
        if (video.IsOffline || string.IsNullOrWhiteSpace(video.VideoId) ||
            string.IsNullOrWhiteSpace(video.FullLyrics) || video.Cues.Count == 0)
            return null;
        var composition = SyncProfileStore.BuildCompositionKey(video.TrackName, video.Artist, video.Composer);
        var revision = SyncProfileStore.ComputeLyricsRevision(video.FullLyrics);
        var profile = profiles.Where(profile => SyncProfileStore.IsExactValidatedSourceVideoProfile(
                profile, composition, video.VideoId, profile.SourceDurationSeconds, revision))
            .OrderByDescending(profile => profile.Confidence)
            .ThenByDescending(profile => profile.UpdatedAtUtc).FirstOrDefault();
        if (profile is null) return null;
        missingCards = SavedTimelineAuditCoalescer<string>.CountPreliminaryMissingCards(video, profile);
        return SavedTimelineSelectiveRepair.Plan(video.Cues,
            profile.Words.OrderBy(word => word.StartSeconds).ToArray(), profile.SourceDurationSeconds);
    }

    private static LyricsPreview? FindLocalLibraryLyrics(Job job)
    {
        var video = job.LibrarySnapshot.SelectMany(folder => folder.Videos ?? new List<LibraryVideo>())
            .FirstOrDefault(item =>
                string.Equals(item.VideoId, job.VideoId, StringComparison.Ordinal) &&
                !RecordingLyricsHoldStore.Shared.IsRecordBlocked(item) &&
                ((item.Cues?.Count ?? 0) > 0 || !string.IsNullOrWhiteSpace(item.FullLyrics)));
        if (video is null) return null;

        // Reuse the existing canonical preview builder; do not erase review flags
        // or occurrence identity when preparing an already saved recording.
        return LyricsPreviewService.FromSavedVideo(video) with
        {
            GuessTrack = string.IsNullOrWhiteSpace(video.TrackName) ? video.Title ?? "" : video.TrackName,
            GuessArtist = video.Artist ?? ""
        };
    }

    private static async Task<IReadOnlyList<SyncProfile>> FindSavedProfilesAsync(Job job)
    {
        var sourceVideo = job.LibrarySnapshot.SelectMany(folder => folder.Videos)
            .FirstOrDefault(video => string.Equals(video.VideoId, job.VideoId, StringComparison.Ordinal));
        var track = string.IsNullOrWhiteSpace(sourceVideo?.TrackName) ? sourceVideo?.Title ?? "" : sourceVideo.TrackName;
        var key = SyncProfileStore.BuildCompositionKey(track, sourceVideo?.Artist, sourceVideo?.Composer);
        if (key.Length == 0) return Array.Empty<SyncProfile>();
        try
        {
            return await SyncProfileStore.FindCandidatesAsync(SyncProfileStore.DefaultDirectory, key).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            AppLog.Error("[IA preparação] Falha ao consultar perfis locais; continuando a busca de letra.", ex);
            return Array.Empty<SyncProfile>();
        }
    }

    private static IReadOnlyCollection<LibraryFolder> SnapshotLibrary(IReadOnlyCollection<LibraryFolder> library) =>
        library.Select(folder => new LibraryFolder
        {
            Id = folder.Id, Name = folder.Name,
            Videos = (folder.Videos ?? new List<LibraryVideo>())
                .Select(LyricsEditorDraft.CreatePreparationSnapshot).ToList()
        }).ToArray();

    public void Forget(string videoId)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return;
        lock (_gate)
        {
            foreach (var key in _inFlight.Where(pair =>
                string.Equals(pair.Value.VideoId, videoId.Trim(), StringComparison.Ordinal) &&
                pair.Value.Completion.Task.IsCompleted).Select(pair => pair.Key).ToList())
                _inFlight.Remove(key);
        }
    }
}