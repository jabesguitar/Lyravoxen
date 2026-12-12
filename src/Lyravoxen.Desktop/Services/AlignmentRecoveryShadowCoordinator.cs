using System.IO;
using System.Security.Cryptography;
using System.Text;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record AlignmentRecoveryShadowRequest(
    string RecordingId, string AudioPath, string LyricsText, string LanguageTag,
    double AudioDurationSeconds, string CandidateId, string TargetEngineId,
    string ExpectedModelRevision, IReadOnlyList<WordCue> OriginalCues,
    IReadOnlyList<WordCue> CandidateCues);

public sealed record AlignmentRecoveryShadowReport(
    string RecordingId, string AudioSha256, string LyricsSha256, string CandidateId,
    string TargetEngineId, string ModelRevision, AlignmentRecoveryWindowPlan Plan,
    AlignmentRecoveryWindowExecutionReport Execution, bool ShadowOnly, IReadOnlyList<string> Issues);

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
        if (!plan.IsComparable)
        {
            var skipped = await _executor.ExecuteAsync(plan,
                (_, _, _) => throw new InvalidOperationException("A non-comparable plan cannot run."),
                globalBudget, maximumRetries, maximumWindows, cancellationToken).ConfigureAwait(false);
            return new AlignmentRecoveryShadowReport(request.RecordingId, audioSha, lyricsSha, request.CandidateId,
                request.TargetEngineId, request.ExpectedModelRevision, plan, skipped, true, issues);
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

            var result = await executeWindow(window, attempt, audioSha, lyricsSha, token).ConfigureAwait(false);
            var audioAfterWindowSha = await ComputeAudioSha256Async(request.AudioPath, token).ConfigureAwait(false);
            if (!string.Equals(audioAfterWindowSha, audioSha, StringComparison.OrdinalIgnoreCase))
            {
                issues.Add("recovery_audio_source_changed_during_window");
                return new AlignmentEngineRunResult(request.TargetEngineId, request.ExpectedModelRevision,
                    AlignmentEngineRunStatus.Failed, null, "recovery_audio_source_changed", result.Elapsed);
            }

            if (result.EngineId != request.TargetEngineId)
                throw new InvalidDataException("Recovery result belongs to another engine.");
            if (result.Status == AlignmentEngineRunStatus.Succeeded)
            {
                var candidate = result.Candidate;
                if (candidate is null || candidate.CandidateId != request.CandidateId ||
                    candidate.EngineId != request.TargetEngineId || candidate.ModelRevision != request.ExpectedModelRevision ||
                    candidate.AudioSha256 != audioSha || candidate.LyricsSha256 != lyricsSha ||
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
            request.TargetEngineId, request.ExpectedModelRevision, plan, execution, true, issues);
    }

    private static async Task<string> ComputeAudioSha256Async(string audioPath, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(Path.GetFullPath(audioPath), FileMode.Open, FileAccess.Read,
            FileShare.Read, 1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false))
            .ToLowerInvariant();
    }
}
