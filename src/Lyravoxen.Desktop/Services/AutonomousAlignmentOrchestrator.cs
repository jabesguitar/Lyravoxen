using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Lyravoxen.Services;

public sealed record AlignmentEngineRequest(
    string RecordingId, string AudioPath, string AudioSha256, string LyricsText,
    string LyricsSha256, string LanguageTag, double AudioDurationSeconds, string StagingDirectory);

public interface IAlignmentEngineTrustProvider
{
    bool IsTrusted(AlignmentEngineCapability capability, string codeSha256, string modelSha256);
}

public interface IAutonomousAlignmentEngineAdapter
{
    AlignmentEngineCapability Capability { get; }
    string CodeSha256 { get; }
    string ModelSha256 { get; }
    Task<AlignmentCandidate> AlignAsync(AlignmentEngineRequest request, CancellationToken cancellationToken);
}

public enum AlignmentEngineRunStatus { Succeeded, Incompatible, Failed, TimedOut, Cancelled }

public sealed record AlignmentEngineRunResult(
    string EngineId, string ModelRevision, AlignmentEngineRunStatus Status,
    AlignmentCandidate? Candidate, string ReasonCode, TimeSpan Elapsed);

public sealed record AutonomousAlignmentRunReport(
    string RecordingId, string AudioSha256, string LyricsSha256, string LanguageTag,
    IReadOnlyList<AlignmentEngineRunResult> Results, int EligibleEngineCount,
    int MaximumConcurrency, bool ShadowOnly, TimeSpan Elapsed);

public sealed record AutonomousAlignmentOrchestratorOptions(
    int RequestedMaximumConcurrency = 2, TimeSpan? PerEngineTimeout = null,
    TimeSpan? GlobalBudget = null, bool ShadowOnly = true)
{
    public TimeSpan EffectivePerEngineTimeout => PerEngineTimeout ?? TimeSpan.FromMinutes(4);
    public TimeSpan EffectiveGlobalBudget => GlobalBudget ?? TimeSpan.FromMinutes(8);
}

/// <summary>Bounded local-first candidate coordinator. It never mutates live cues or promotes output.</summary>
public sealed class AutonomousAlignmentOrchestrator
{
    private readonly IReadOnlyList<IAutonomousAlignmentEngineAdapter> _adapters;
    private readonly AutonomousAlignmentOrchestratorOptions _options;
    private readonly Func<HardwareCapabilityProfile> _hardwareProfile;
    private readonly IAlignmentEngineTrustProvider? _trustProvider;

    public AutonomousAlignmentOrchestrator(IEnumerable<IAutonomousAlignmentEngineAdapter> adapters,
        AutonomousAlignmentOrchestratorOptions? options = null,
        Func<HardwareCapabilityProfile>? hardwareProfile = null,
        IAlignmentEngineTrustProvider? trustProvider = null)
    {
        ArgumentNullException.ThrowIfNull(adapters);
        _adapters = adapters.ToArray();
        _options = options ?? new AutonomousAlignmentOrchestratorOptions();
        _hardwareProfile = hardwareProfile ?? HardwareCapabilityService.GetLocalProfile;
        _trustProvider = trustProvider;
        if (_options.RequestedMaximumConcurrency is < 1 or > 8)
            throw new ArgumentOutOfRangeException(nameof(options), "Concurrency must be between 1 and 8.");
        if (_options.EffectivePerEngineTimeout <= TimeSpan.Zero || _options.EffectiveGlobalBudget <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(options), "Timeouts must be positive.");
    }

    public async Task<AutonomousAlignmentRunReport> RunAsync(string recordingId, string audioPath,
        string lyricsText, string languageTag, double audioDurationSeconds, string stagingRoot,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recordingId);
        ArgumentException.ThrowIfNullOrWhiteSpace(audioPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(lyricsText);
        ArgumentException.ThrowIfNullOrWhiteSpace(languageTag);
        ArgumentException.ThrowIfNullOrWhiteSpace(stagingRoot);
        if (!File.Exists(audioPath)) throw new FileNotFoundException("Audio source not found.", audioPath);
        if (!double.IsFinite(audioDurationSeconds) || audioDurationSeconds <= 0 || audioDurationSeconds > 86400)
            throw new ArgumentOutOfRangeException(nameof(audioDurationSeconds));

        var stopwatch = Stopwatch.StartNew();
        var fullAudioPath = Path.GetFullPath(audioPath);
        var audioSha = await HashFileAsync(fullAudioPath, cancellationToken).ConfigureAwait(false);
        var lyricsSha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(lyricsText))).ToLowerInvariant();
        var profile = _hardwareProfile();
        var concurrency = DetermineConcurrency(profile, _options.RequestedMaximumConcurrency);
        var eligible = _adapters.Where(adapter => IsEligible(adapter, languageTag)).ToArray();
        string fullStagingRoot;
        if (eligible.Length > 0)
        {
            var storage = HardwareCapabilityService.GetStorageSnapshot(stagingRoot);
            if (!storage.VolumeReady)
                throw new IOException("staging_volume_unavailable:" + (storage.FailureReason ?? "unknown"));
            if (storage.AvailableFreeSpaceBytes <= 0)
                throw new IOException("staging_volume_no_free_space");
            fullStagingRoot = Path.GetFullPath(stagingRoot);
            Directory.CreateDirectory(fullStagingRoot);
        }
        else
        {
            fullStagingRoot = Path.GetFullPath(stagingRoot);
        }

        var results = _adapters.Except(eligible).Select(adapter => new AlignmentEngineRunResult(
            adapter.Capability.EngineId, adapter.Capability.ModelRevision, AlignmentEngineRunStatus.Incompatible,
            null, EligibilityReason(adapter, languageTag), TimeSpan.Zero)).ToList();

        using var globalBudget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        globalBudget.CancelAfter(_options.EffectiveGlobalBudget);
        using var semaphore = new SemaphoreSlim(concurrency, concurrency);
        var tasks = eligible.Select(adapter => RunAdapterAsync(adapter, semaphore, globalBudget.Token,
            recordingId, fullAudioPath, audioSha, lyricsText, lyricsSha, languageTag,
            audioDurationSeconds, fullStagingRoot)).ToArray();

        var completed = await Task.WhenAll(tasks).ConfigureAwait(false);
        results.AddRange(completed);
        stopwatch.Stop();
        return new AutonomousAlignmentRunReport(recordingId, audioSha, lyricsSha, languageTag,
            results.OrderBy(result => result.EngineId, StringComparer.OrdinalIgnoreCase).ToArray(),
            eligible.Length, concurrency, _options.ShadowOnly, stopwatch.Elapsed);
    }

    private async Task<AlignmentEngineRunResult> RunAdapterAsync(IAutonomousAlignmentEngineAdapter adapter,
        SemaphoreSlim semaphore, CancellationToken globalToken, string recordingId, string audioPath,
        string audioSha, string lyrics, string lyricsSha, string language, double duration, string stagingRoot)
    {
        try
        {
            var coordinator = new ShadowAlignmentRetryCoordinator();
            var report = await coordinator.RunAsync(
                (attempt, token) => RunAdapterAttemptAsync(adapter, semaphore, token, recordingId,
                    audioPath, audioSha, lyrics, lyricsSha, language, duration, stagingRoot, attempt),
                maximumRetries: 1,
                globalBudget: _options.EffectiveGlobalBudget,
                cancellationToken: globalToken).ConfigureAwait(false);
            return report.FinalResult;
        }
        catch (OperationCanceledException)
        {
            return new AlignmentEngineRunResult(adapter.Capability.EngineId, adapter.Capability.ModelRevision,
                AlignmentEngineRunStatus.Cancelled, null, "global_cancelled_or_budget_exhausted", TimeSpan.Zero);
        }
    }

    private async Task<AlignmentEngineRunResult> RunAdapterAttemptAsync(IAutonomousAlignmentEngineAdapter adapter,
        SemaphoreSlim semaphore, CancellationToken globalToken, string recordingId, string audioPath,
        string audioSha, string lyrics, string lyricsSha, string language, double duration, string stagingRoot,
        int attempt)
    {
        var capability = adapter.Capability;
        var watch = Stopwatch.StartNew();
        var entered = false;
        try
        {
            await semaphore.WaitAsync(globalToken).ConfigureAwait(false);
            entered = true;
            using var engineTimeout = CancellationTokenSource.CreateLinkedTokenSource(globalToken);
            engineTimeout.CancelAfter(_options.EffectivePerEngineTimeout);
            var engineKey = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(capability.EngineId))).ToLowerInvariant();
            var engineDirectory = Path.GetFullPath(Path.Combine(stagingRoot, $"{engineKey}-attempt-{attempt}"));
            var rootPrefix = Path.TrimEndingDirectorySeparator(stagingRoot) + Path.DirectorySeparatorChar;
            if (!engineDirectory.StartsWith(rootPrefix, OperatingSystem.IsWindows()
                    ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                return Result(AlignmentEngineRunStatus.Failed, null, "staging_path_escape");
            Directory.CreateDirectory(engineDirectory);

            var request = new AlignmentEngineRequest(recordingId, audioPath, audioSha, lyrics,
                lyricsSha, language, duration, engineDirectory);
            var candidate = await adapter.AlignAsync(request, engineTimeout.Token).ConfigureAwait(false);
            if (candidate is null) return Result(AlignmentEngineRunStatus.Failed, null, "adapter_returned_null");
            if (!string.Equals(candidate.SourceAudioSha256, audioSha, StringComparison.OrdinalIgnoreCase))
                return Result(AlignmentEngineRunStatus.Failed, candidate, "candidate_source_audio_identity_mismatch");
            if (!string.Equals(candidate.EngineId, capability.EngineId, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(candidate.ModelRevision, capability.ModelRevision, StringComparison.Ordinal) ||
                !string.Equals(candidate.AudioSha256, audioSha, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(candidate.LyricsSha256, lyricsSha, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(candidate.LanguageTag, language, StringComparison.OrdinalIgnoreCase) ||
                !double.IsFinite(candidate.AudioDurationSeconds) ||
                Math.Abs(candidate.AudioDurationSeconds - duration) > 0.5)
                return Result(AlignmentEngineRunStatus.Failed, candidate, "candidate_identity_mismatch");
            if (candidate.Status != AlignmentCandidateStatus.Succeeded)
                return Result(AlignmentEngineRunStatus.Failed, candidate, "candidate_not_successful");
            return Result(AlignmentEngineRunStatus.Succeeded, candidate, "candidate_collected");
        }
        catch (OperationCanceledException) when (!globalToken.IsCancellationRequested)
        {
            return Result(AlignmentEngineRunStatus.TimedOut, null, "engine_timeout");
        }
        catch (OperationCanceledException)
        {
            return Result(AlignmentEngineRunStatus.Cancelled, null, "global_cancelled_or_budget_exhausted");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
        {
            return Result(AlignmentEngineRunStatus.Failed, null, "engine_exception_" + ex.GetType().Name);
        }
        finally
        {
            if (entered) semaphore.Release();
        }

        AlignmentEngineRunResult Result(AlignmentEngineRunStatus status, AlignmentCandidate? candidate, string reason)
        {
            watch.Stop();
            return new AlignmentEngineRunResult(capability.EngineId, capability.ModelRevision, status, candidate, reason, watch.Elapsed);
        }
    }

    private bool IsEligible(IAutonomousAlignmentEngineAdapter adapter, string language)
    {
        if (adapter is null || adapter.Capability is null) return false;
        var c = adapter.Capability;
        return c.IsInstalled && c.IsEnabled && c.SupportsSinging && c.SupportsReferenceLyrics &&
            c.SupportsWordTimestamps &&
            c.Languages.Any(item => string.Equals(item, language, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item, language.Split('-')[0], StringComparison.OrdinalIgnoreCase)) &&
            !string.IsNullOrWhiteSpace(c.EngineId) && !string.IsNullOrWhiteSpace(c.EngineVersion) &&
            !string.IsNullOrWhiteSpace(c.ModelId) && !string.IsNullOrWhiteSpace(c.ModelRevision) &&
            IsKnownLicense(c.CodeLicenseSpdx) && IsKnownLicense(c.ModelLicenseSpdx) &&
            AlignmentEvidenceValidator.IsSha256(adapter.CodeSha256) &&
            AlignmentEvidenceValidator.IsSha256(adapter.ModelSha256) &&
            _trustProvider is not null && _trustProvider.IsTrusted(c, adapter.CodeSha256, adapter.ModelSha256);
    }

    private string EligibilityReason(IAutonomousAlignmentEngineAdapter adapter, string language)
    {
        if (adapter is null || adapter.Capability is null) return "adapter_or_capability_missing";
        var c = adapter.Capability;
        if (!c.IsInstalled) return "engine_not_installed";
        if (!c.IsEnabled) return "engine_disabled";
        if (!c.SupportsSinging) return "singing_not_supported";
        if (!c.SupportsReferenceLyrics) return "reference_lyrics_not_supported";
        if (!c.SupportsWordTimestamps) return "word_timestamps_not_supported";
        if (!c.Languages.Any(item => string.Equals(item, language, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(item, language.Split('-')[0], StringComparison.OrdinalIgnoreCase))) return "language_not_supported";
        if (!IsKnownLicense(c.CodeLicenseSpdx) || !IsKnownLicense(c.ModelLicenseSpdx)) return "license_unknown";
        if (!AlignmentEvidenceValidator.IsSha256(adapter.CodeSha256) ||
            !AlignmentEvidenceValidator.IsSha256(adapter.ModelSha256)) return "engine_or_model_hash_invalid";
        if (_trustProvider is null) return "engine_manifest_trust_provider_missing";
        if (!_trustProvider.IsTrusted(c, adapter.CodeSha256, adapter.ModelSha256)) return "engine_manifest_untrusted";
        return "engine_identity_incomplete";
    }

    private static bool IsKnownLicense(string? value) =>
        !string.IsNullOrWhiteSpace(value) && !value.Equals("unknown", StringComparison.OrdinalIgnoreCase) &&
        !value.Equals("NOASSERTION", StringComparison.OrdinalIgnoreCase);

    private static int DetermineConcurrency(HardwareCapabilityProfile profile, int requested)
    {
        if (profile.LogicalProcessors <= 2 || profile.AvailableMemoryBytes < 8L * 1024 * 1024 * 1024 || !profile.Avx)
            return 1;
        var safeLimit = profile.AvailableMemoryBytes < 16L * 1024 * 1024 * 1024 ? 2 : 4;
        return Math.Max(1, Math.Min(requested, Math.Min(safeLimit, Math.Max(1, profile.LogicalProcessors / 2))));
    }

    private static async Task<string> HashFileAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
