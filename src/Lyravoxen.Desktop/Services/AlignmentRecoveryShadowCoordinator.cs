using System.IO;
using System.Security.Cryptography;
using System.Text;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record AlignmentRecoveryShadowRequest(
    string RecordingId,
    string AudioPath,
    string LyricsText,
    string LanguageTag,
    double AudioDurationSeconds,
    string CandidateId,
    string TargetEngineId,
    string ExpectedModelRevision,
    IReadOnlyList<WordCue> OriginalCues,
    IReadOnlyList<WordCue> CandidateCues);

public sealed record AlignmentRecoveryShadowReport(
    string RecordingId,
    string AudioSha256,
    string LyricsSha256,
    string CandidateId,
    string TargetEngineId,
    string ModelRevision,
    AlignmentRecoveryWindowPlan Plan,
    AlignmentRecoveryWindowExecutionReport Execution,
    bool ShadowOnly,
    IReadOnlyList<string> Issues);

/// <summary>
/// Binds recovery-window diagnostics to one recording, candidate and engine.
/// It is shadow-only and never writes or promotes a production WordCue timeline.
/// </summary>
public sealed class AlignmentRecoveryShadowCoordinator
{
    private readonly AlignmentRecoveryWindowExecutor _executor;

    public AlignmentRecoveryShadowCoordinator(AlignmentRecoveryWindowExecutor? executor = null)
        => _executor = executor ?? new AlignmentRecoveryWindowExecutor();

    public async Task<AlignmentRecoveryShadowReport> ExecuteAsync(
        AlignmentRecoveryShadowRequest request,
        Func<AlignmentRecoveryWindow, int, string, string, CancellationToken, Task<AlignmentEngineRunResult>> executeWindow,
        TimeSpan globalBudget,
        int maximumRetries = 1,
        int maximumWindows = 8,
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

        if (!double.IsFinite(request.AudioDurationSeconds) ||
            request.AudioDurationSeconds <= 0 || request.AudioDurationSeconds > 86400)
            throw new ArgumentOutOfRangeException(nameof(request.AudioDurationSeconds));
        if (!File.Exists(request.AudioPath))
            throw new FileNotFoundException("Recovery audio source was not found.", request.AudioPath);
        if ((File.GetAttributes(request.AudioPath) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Recovery audio cannot be a symlink or reparse point.");
        if (!WordCueTimelineValidator.IsValid(request.OriginalCues) ||
            !WordCueTimelineValidator.IsValid(request.CandidateCues))
            throw new InvalidDataException("Recovery timelines must both be valid.");
        if (request.OriginalCues.Any(cue => cue.EndSeconds > request.AudioDurationSeconds + 0.05) ||
            request.CandidateCues.Any(cue => cue.EndSeconds > request.AudioDurationSeconds + 0.05))
            throw new InvalidDataException("Recovery cues cannot extend beyond the source audio.");

        var audioPath = Path.GetFullPath(request.AudioPath);
        await using var audioStream = new FileStream(audioPath, FileMode.Open, FileAccess.Read, FileShare.Read,
            1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        var audioSha = Convert.ToHexString(await SHA256.HashDataAsync(audioStream, cancellationToken)
            .ConfigureAwait(false)).ToLowerInvariant();
        var lyricsSha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.LyricsText)))
            .ToLowerInvariant();

        var diagnostics = VocalAlignmentDiagnosticsService.Analyze(request.OriginalCues, request.CandidateCues);
        var plan = AlignmentRecoveryWindowPlanner.Plan(
            request.OriginalCues, diagnostics, request.CandidateId, request.TargetEngineId,
            request.AudioDurationSeconds, maximumWindows: maximumWindows);

        var issues = new List<string>(plan.Issues);
        if (!plan.IsComparable)
        {
            var noExecution = await _executor.ExecuteAsync(plan,
                (_, _, _) => throw new InvalidOperationException("A non-comparable recovery plan cannot execute."),
                globalBudget, maximumRetries, maximumWindows, cancellationToken).ConfigureAwait(false);
            return new AlignmentRecoveryShadowReport(request.RecordingId, audioSha, lyricsSha,
                request.CandidateId, request.TargetEngineId, request.ExpectedModelRevision,
                plan, noExecution, true, issues);
        }

        var execution = await _executor.ExecuteAsync(plan, async (window, attempt, token) =>
        {
            if (!string.Equals(window.RetryPlan.CandidateId, request.CandidateId, StringComparison.Ordinal) ||
                !string.Equals(window.RetryPlan.TargetEngineId, request.TargetEngineId, StringComparison.Ordinal))
                throw new InvalidDataException("Recovery window identity differs from the active request.");

            var result = await executeWindow(window, attempt, audioSha, lyricsSha, token).ConfigureAwait(false);
            if (!string.Equals(result.EngineId, request.TargetEngineId, StringComparison.Ordinal))
                throw new InvalidDataException("Recovery result belongs to another engine.");
            if (result.Status == AlignmentEngineRunStatus.Succeeded)
            {
                var candidate = result.Candidate;
                if (candidate is null ||
                    !string.Equals(candidate.CandidateId, request.CandidateId, StringComparison.Ordinal) ||
                    !string.Equals(candidate.EngineId, request.TargetEngineId, StringComparison.Ordinal) ||
                    !string.Equals(candidate.ModelRevision, request.ExpectedModelRevision, StringComparison.Ordinal) ||
                    !string.Equals(candidate.AudioSha256, audioSha, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(candidate.LyricsSha256, lyricsSha, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(candidate.LanguageTag, request.LanguageTag, StringComparison.OrdinalIgnoreCase) ||
                    !double.IsFinite(candidate.AudioDurationSeconds) ||
                    Math.Abs(candidate.AudioDurationSeconds - request.AudioDurationSeconds) > 0.5 ||
                    candidate.Status != AlignmentCandidateStatus.Succeeded ||
                    candidate.Words is null || !WordCueTimelineValidator.IsValid(candidate.Words))
                    throw new InvalidDataException("Successful recovery candidate failed the recording/candidate/model identity contract.");
            }
            else if (result.Candidate is not null &&
                     (!string.Equals(result.Candidate.CandidateId, request.CandidateId, StringComparison.Ordinal) ||
                      !string.Equals(result.Candidate.EngineId, request.TargetEngineId, StringComparison.Ordinal) ||
                      !string.Equals(result.Candidate.AudioSha256, audioSha, StringComparison.OrdinalIgnoreCase) ||
                      !string.Equals(result.Candidate.LyricsSha256, lyricsSha, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidDataException("Diagnostic recovery result carries mismatched candidate identity.");
            }
            return result;
        }, globalBudget, maximumRetries, maximumWindows, cancellationToken).ConfigureAwait(false);

        return new AlignmentRecoveryShadowReport(request.RecordingId, audioSha, lyricsSha,
            request.CandidateId, request.TargetEngineId, request.ExpectedModelRevision,
            plan, execution, true, issues);
    }
}
