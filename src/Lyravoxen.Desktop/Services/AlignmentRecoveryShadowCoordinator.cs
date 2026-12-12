using System.IO;
using System.Security.Cryptography;
using System.Text;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record AlignmentRecoverySourceAudioBinding(
    string SourceRecordingId, string AudioPath, string ExpectedAudioSha256,
    string ProvenanceReference, string RightsEvidenceReference);

public sealed record AlignmentRecoveryShadowRequest(
    string RecordingId, string AudioPath, string LyricsText, string LanguageTag,
    double AudioDurationSeconds, string CandidateId, string TargetEngineId,
    string ExpectedModelRevision, IReadOnlyList<WordCue> OriginalCues,
    IReadOnlyList<WordCue> CandidateCues)
{
    // Optional for generic same-recording recovery; required for vocal-to-instrumental recovery.
    public AlignmentRecoverySourceAudioBinding? SourceAudio { get; init; }
}

public sealed record AlignmentRecoveryShadowReport(
    string RecordingId, string AudioSha256, string LyricsSha256, string CandidateId,
    string TargetEngineId, string ModelRevision, AlignmentRecoveryWindowPlan Plan,
    AlignmentRecoveryWindowExecutionReport Execution, bool ShadowOnly, IReadOnlyList<string> Issues)
{
    public string? SourceRecordingId { get; init; }
    public string? SourceAudioSha256 { get; init; }
}

/// <summary>Identity-bound shadow recovery diagnostics; does not update or promote production cues.</summary>
public sealed class AlignmentRecoveryShadowCoordinator
{
    private readonly AlignmentRecoveryWindowExecutor _executor;
    public AlignmentRecoveryShadowCoordinator(AlignmentRecoveryWindowExecutor? executor = null)
        => _executor = executor ?? new AlignmentRecoveryWindowExecutor();

    public async Task<AlignmentRecoveryShadowReport> ExecuteAsync(
        AlignmentRecoveryShadowRequest request,
        Func<AlignmentRecoveryWindow, int, string, string, CancellationToken, Task<AlignmentEngineRunResult>> executeWindow,
        TimeSpan globalBudget, int maximumRetries = 1, int maximumWindows = 8,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(executeWindow);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.RecordingId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.AudioPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.LyricsText);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.LanguageTag);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.CandidateId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.TargetEngineId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.ExpectedModelRevision);
        ArgumentNullException.ThrowIfNull(request.OriginalCues);
        ArgumentNullException.ThrowIfNull(request.CandidateCues);
        if (!double.IsFinite(request.AudioDurationSeconds) || request.AudioDurationSeconds <= 0 || request.AudioDurationSeconds > 86400)
            throw new ArgumentOutOfRangeException(nameof(request.AudioDurationSeconds));
        if (!File.Exists(request.AudioPath)) throw new FileNotFoundException("Recovery audio source was not found.", request.AudioPath);
        if ((File.GetAttributes(request.AudioPath) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Recovery audio cannot be a symlink or reparse point.");
        var sourceBinding = request.SourceAudio;
        string? sourceAudioSha = null;
        if (sourceBinding is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceBinding.SourceRecordingId);
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceBinding.AudioPath);
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceBinding.ProvenanceReference);
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceBinding.RightsEvidenceReference);
            if (string.Equals(sourceBinding.SourceRecordingId, request.RecordingId, StringComparison.Ordinal))
                throw new InvalidDataException("Vocal source and instrumental target recording identities must be independent.");
            var sourceFullPath = Path.GetFullPath(sourceBinding.AudioPath);
            var targetFullPath = Path.GetFullPath(request.AudioPath);
            if (string.Equals(sourceFullPath, targetFullPath,
                    OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                throw new InvalidDataException("Vocal source and instrumental target must be separate audio files.");
            if (!AlignmentEvidenceValidator.IsSha256(sourceBinding.ExpectedAudioSha256))
                throw new InvalidDataException("Vocal source audio SHA-256 is invalid.");
            if (!File.Exists(sourceBinding.AudioPath))
                throw new FileNotFoundException("Vocal reference audio was not found.", sourceBinding.AudioPath);
            if ((File.GetAttributes(sourceBinding.AudioPath) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Vocal reference audio cannot be a symlink or reparse point.");
            sourceAudioSha = await ComputeAudioSha256Async(sourceBinding.AudioPath, cancellationToken).ConfigureAwait(false);
            if (!string.Equals(sourceAudioSha, sourceBinding.ExpectedAudioSha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Vocal reference audio does not match its bound SHA-256.");
        }
        if (!WordCueTimelineValidator.IsValid(request.OriginalCues) || !WordCueTimelineValidator.IsValid(request.CandidateCues))
            throw new InvalidDataException("Recovery timelines must both be valid.");
        if (request.OriginalCues.Any(cue => cue.EndSeconds > request.AudioDurationSeconds + 0.05) ||
            request.CandidateCues.Any(cue => cue.EndSeconds > request.AudioDurationSeconds + 0.05))
            throw new InvalidDataException("Recovery cues cannot extend beyond the source audio.");

        var audioSha = await ComputeAudioSha256Async(request.AudioPath, cancellationToken).ConfigureAwait(false);
        var lyricsSha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.LyricsText))).ToLowerInvariant();
        var diagnostics = VocalAlignmentDiagnosticsService.Analyze(request.OriginalCues, request.CandidateCues);
        var plan = AlignmentRecoveryWindowPlanner.Plan(request.OriginalCues, diagnostics, request.CandidateId,
            request.TargetEngineId, request.AudioDurationSeconds, maximumWindows: maximumWindows);
        var issues = new List<string>(plan.Issues);
        if (sourceBinding is null)
            issues.Add("source_audio_identity_unbound");
        if (!plan.IsComparable)
        {
            var skipped = await _executor.ExecuteAsync(plan,
                (_, _, _) => throw new InvalidOperationException("A non-comparable plan cannot run."),
                globalBudget, maximumRetries, maximumWindows, cancellationToken).ConfigureAwait(false);
            return new AlignmentRecoveryShadowReport(request.RecordingId, audioSha, lyricsSha, request.CandidateId,
                request.TargetEngineId, request.ExpectedModelRevision, plan, skipped, true, issues)
            { SourceRecordingId = sourceBinding?.SourceRecordingId, SourceAudioSha256 = sourceAudioSha };
        }
        var execution = await _executor.ExecuteAsync(plan, async (window, attempt, token) =>
        {
            if (window.RetryPlan.CandidateId != request.CandidateId || window.RetryPlan.TargetEngineId != request.TargetEngineId)
                throw new InvalidDataException("Recovery window identity differs from the active request.");

            var audioBeforeWindowSha = await ComputeAudioSha256Async(request.AudioPath, token).ConfigureAwait(false);
            if (!string.Equals(audioBeforeWindowSha, audioSha, StringComparison.OrdinalIgnoreCase))
            {
                issues.Add("recovery_audio_source_changed_before_window");
                return new AlignmentEngineRunResult(request.TargetEngineId, request.ExpectedModelRevision,
                    AlignmentEngineRunStatus.Failed, null, "recovery_audio_source_changed", TimeSpan.Zero);
            }
            if (sourceBinding is not null)
            {
                var sourceBeforeWindowSha = await ComputeAudioSha256Async(sourceBinding.AudioPath, token).ConfigureAwait(false);
                if (!string.Equals(sourceBeforeWindowSha, sourceAudioSha, StringComparison.OrdinalIgnoreCase))
                {
                    issues.Add("recovery_vocal_source_changed_before_window");
                    return new AlignmentEngineRunResult(request.TargetEngineId, request.ExpectedModelRevision,
                        AlignmentEngineRunStatus.Failed, null, "recovery_vocal_source_changed", TimeSpan.Zero);
                }
            }

            var result = await executeWindow(window, attempt, audioSha, lyricsSha, token).ConfigureAwait(false);
            var audioAfterWindowSha = await ComputeAudioSha256Async(request.AudioPath, token).ConfigureAwait(false);
            var sourceAfterWindowSha = sourceBinding is null ? null :
                await ComputeAudioSha256Async(sourceBinding.AudioPath, token).ConfigureAwait(false);
            if (!string.Equals(audioAfterWindowSha, audioSha, StringComparison.OrdinalIgnoreCase))
            {
                issues.Add("recovery_audio_source_changed_during_window");
                return new AlignmentEngineRunResult(request.TargetEngineId, request.ExpectedModelRevision,
                    AlignmentEngineRunStatus.Failed, null, "recovery_audio_source_changed", result.Elapsed);
            }
            if (sourceBinding is not null &&
                !string.Equals(sourceAfterWindowSha, sourceAudioSha, StringComparison.OrdinalIgnoreCase))
            {
                issues.Add("recovery_vocal_source_changed_during_window");
                return new AlignmentEngineRunResult(request.TargetEngineId, request.ExpectedModelRevision,
                    AlignmentEngineRunStatus.Failed, null, "recovery_vocal_source_changed", result.Elapsed);
            }

            if (result.EngineId != request.TargetEngineId)
                throw new InvalidDataException("Recovery result belongs to another engine.");
            if (result.Status == AlignmentEngineRunStatus.Succeeded)
            {
                var candidate = result.Candidate;
                if (candidate is null || candidate.CandidateId != request.CandidateId ||
                    candidate.EngineId != request.TargetEngineId || candidate.ModelRevision != request.ExpectedModelRevision ||
                    candidate.AudioSha256 != audioSha || candidate.LyricsSha256 != lyricsSha ||
                    !AlignmentEvidenceValidator.IsSha256(candidate.SourceAudioSha256) ||
                    (sourceBinding is not null &&
                     !string.Equals(candidate.SourceAudioSha256, sourceAudioSha, StringComparison.OrdinalIgnoreCase)) ||
                    !string.Equals(candidate.LanguageTag, request.LanguageTag, StringComparison.OrdinalIgnoreCase) ||
                    !double.IsFinite(candidate.AudioDurationSeconds) ||
                    Math.Abs(candidate.AudioDurationSeconds - request.AudioDurationSeconds) > 0.5 ||
                    candidate.Status != AlignmentCandidateStatus.Succeeded || candidate.Words is null ||
                    !WordCueTimelineValidator.IsValid(candidate.Words) ||
                    candidate.Words.Any(word => word.EndSeconds > request.AudioDurationSeconds + 0.05))
                    throw new InvalidDataException("Recovery candidate failed its recording/candidate/model identity contract.");
            }
            return result;
        }, globalBudget, maximumRetries, maximumWindows, cancellationToken).ConfigureAwait(false);
        return new AlignmentRecoveryShadowReport(request.RecordingId, audioSha, lyricsSha, request.CandidateId,
            request.TargetEngineId, request.ExpectedModelRevision, plan, execution, true, issues)
        { SourceRecordingId = sourceBinding?.SourceRecordingId, SourceAudioSha256 = sourceAudioSha };
    }

    private static async Task<string> ComputeAudioSha256Async(string audioPath, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(Path.GetFullPath(audioPath), FileMode.Open, FileAccess.Read,
            FileShare.Read, 1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false))
            .ToLowerInvariant();
    }
}
