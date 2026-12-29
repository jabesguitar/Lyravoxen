using System.IO;
using System.Security.Cryptography;
using System.Text;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public sealed record AlignmentRecoverySourceAudioBinding(
    string SourceRecordingId, string AudioPath, string ExpectedAudioSha256,
    string ProvenanceReference, string RightsEvidenceReference)
{
    public string? ConsentEvidenceReference { get; init; }
    public string? AuthorizedCorpusManifestPath { get; init; }
    public string? SignedManifestEnvelopePath { get; init; }
    public string? AuthorizedCorpusRootPath { get; init; }
    public string? TargetCorpusRecordingId { get; init; }
}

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
    public bool CorpusManifestIntegrityValidated { get; init; }
    public bool CorpusManifestSignatureTrusted { get; init; }
    public bool RightsConsentEvidenceFilesHashVerified { get; init; }
    public string? AuthorizedCorpusManifestSha256 { get; init; }
    public string? CorpusManifestEnvelopeSha256 { get; init; }
}

/// <summary>Identity-bound shadow recovery diagnostics; does not update or promote production cues.</summary>
public sealed class AlignmentRecoveryShadowCoordinator
{
    private readonly AlignmentRecoveryWindowExecutor _executor;
    private readonly IAuthorizedSingingCorpusManifestTrustProvider? _corpusTrustProvider;
    public AlignmentRecoveryShadowCoordinator(
        AlignmentRecoveryWindowExecutor? executor = null,
        IAuthorizedSingingCorpusManifestTrustProvider? corpusTrustProvider = null)
    {
        _executor = executor ?? new AlignmentRecoveryWindowExecutor();
        _corpusTrustProvider = corpusTrustProvider;
    }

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
        var authorizedCorpusValidated = false;
        string? authorizedCorpusManifestSha = null;
        var sourceAuthorizationUnverified = false;
        var corpusManifestSignatureTrusted = false;
        var rightsConsentEvidenceFilesHashVerified = false;
        string? corpusManifestEnvelopeSha = null;
        AuthorizedSingingCorpusManifest? authorizedCorpusManifest = null;
        if (sourceBinding is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceBinding.SourceRecordingId);
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceBinding.AudioPath);
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceBinding.ProvenanceReference);
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceBinding.RightsEvidenceReference);
            // Vocal and instrumental stems may share one recording identity; their asset paths/hashes must not alias.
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

            var manifestPath = sourceBinding.AuthorizedCorpusManifestPath;
            var corpusRootPath = sourceBinding.AuthorizedCorpusRootPath;
            if (!string.IsNullOrWhiteSpace(sourceBinding.SignedManifestEnvelopePath) &&
                string.IsNullOrWhiteSpace(manifestPath))
                throw new InvalidDataException("A signed manifest envelope cannot be supplied without its corpus manifest and root.");
            if (string.IsNullOrWhiteSpace(manifestPath) != string.IsNullOrWhiteSpace(corpusRootPath))
                throw new InvalidDataException("Authorized corpus manifest path and root must be supplied together.");
            if (string.IsNullOrWhiteSpace(manifestPath))
            {
                sourceAuthorizationUnverified = true;
            }
            else
            {
                var fullRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(corpusRootPath!));
                var fullManifestPath = Path.GetFullPath(manifestPath);
                var rootPrefix = fullRoot + Path.DirectorySeparatorChar;
                var pathComparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                if (!fullManifestPath.StartsWith(rootPrefix, pathComparison) ||
                    !File.Exists(fullManifestPath) ||
                    (File.GetAttributes(fullManifestPath) & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException("Authorized corpus manifest must be a regular file inside its corpus root.");

                var manifestBytes = await File.ReadAllBytesAsync(fullManifestPath, cancellationToken).ConfigureAwait(false);
                authorizedCorpusManifestSha = Convert.ToHexString(SHA256.HashData(manifestBytes)).ToLowerInvariant();
                authorizedCorpusManifest = AuthorizedSingingCorpusManifestJson.Deserialize(Encoding.UTF8.GetString(manifestBytes));
                var validation = AuthorizedSingingCorpusManifestValidator.Validate(authorizedCorpusManifest, fullRoot);
                if (!validation.IsValid)
                    throw new InvalidDataException("Authorized corpus manifest failed validation: " + string.Join(",", validation.Errors));

                if (!string.Equals(authorizedCorpusManifest.LanguageTag, request.LanguageTag, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Authorized corpus language does not match the recovery request.");
                var sourceEntry = authorizedCorpusManifest.Recordings.SingleOrDefault(item =>
                    string.Equals(item.RecordingId, sourceBinding.SourceRecordingId, StringComparison.Ordinal));
                var targetRecordingId = sourceBinding.TargetCorpusRecordingId ?? request.RecordingId;
                var targetEntry = authorizedCorpusManifest.Recordings.SingleOrDefault(item =>
                    string.Equals(item.RecordingId, targetRecordingId, StringComparison.Ordinal));
                if (sourceEntry is null || targetEntry is null ||
                    !string.Equals(sourceEntry.SongIdentity, targetEntry.SongIdentity, StringComparison.Ordinal) ||
                    !string.Equals(sourceEntry.VocalAudioSha256, sourceAudioSha, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Authorized corpus does not bind the requested vocal source and target song.");
                var expectedVocalPath = Path.GetFullPath(Path.Combine(fullRoot, sourceEntry.RelativeVocalAudioPath));
                var expectedInstrumentalPath = Path.GetFullPath(Path.Combine(fullRoot, targetEntry.RelativeInstrumentalAudioPath));
                if (!string.Equals(expectedVocalPath, sourceFullPath, pathComparison) ||
                    !string.Equals(expectedInstrumentalPath, targetFullPath, pathComparison) ||
                    !string.Equals(sourceEntry.RightsReference, sourceBinding.RightsEvidenceReference, StringComparison.Ordinal) ||
                    !string.Equals(sourceEntry.ConsentReference, sourceBinding.ConsentEvidenceReference, StringComparison.Ordinal))
                    throw new InvalidDataException("Authorized corpus asset paths or rights/consent references do not match the source binding.");
                if (!string.IsNullOrWhiteSpace(sourceBinding.SignedManifestEnvelopePath))
                {
                    var fullEnvelopePath = Path.GetFullPath(sourceBinding.SignedManifestEnvelopePath);
                    if (!fullEnvelopePath.StartsWith(rootPrefix, pathComparison) ||
                        !File.Exists(fullEnvelopePath) ||
                        (File.GetAttributes(fullEnvelopePath) & FileAttributes.ReparsePoint) != 0)
                        throw new InvalidDataException("Signed corpus manifest envelope must be a regular file inside its corpus root.");
                    if (_corpusTrustProvider is null)
                        throw new InvalidDataException("corpus_manifest_trust_provider_missing");
                    var envelopeBytes = await File.ReadAllBytesAsync(fullEnvelopePath, cancellationToken).ConfigureAwait(false);
                    corpusManifestEnvelopeSha = Convert.ToHexString(SHA256.HashData(envelopeBytes)).ToLowerInvariant();
                    var envelopeOptions = new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = false,
                        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
                    };
                    var envelope = System.Text.Json.JsonSerializer.Deserialize<SignedAuthorizedSingingCorpusManifestEnvelope>(
                        Encoding.UTF8.GetString(envelopeBytes), envelopeOptions);
                    if (envelope is null || !_corpusTrustProvider.IsTrusted(
                            envelope, authorizedCorpusManifestSha!, authorizedCorpusManifest!.Owner,
                            authorizedCorpusManifest.LanguageTag))
                        throw new InvalidDataException("corpus_manifest_signature_untrusted");
                    corpusManifestSignatureTrusted = true;
                }
                rightsConsentEvidenceFilesHashVerified = authorizedCorpusManifest.SchemaVersion >= 2;
                authorizedCorpusValidated = true;
            }
        }
        if (!WordCueTimelineValidator.IsValid(request.OriginalCues) || !WordCueTimelineValidator.IsValid(request.CandidateCues))
            throw new InvalidDataException("Recovery timelines must both be valid.");
        if (request.OriginalCues.Any(cue => cue.EndSeconds > request.AudioDurationSeconds + 0.05) ||
            request.CandidateCues.Any(cue => cue.EndSeconds > request.AudioDurationSeconds + 0.05))
            throw new InvalidDataException("Recovery cues cannot extend beyond the source audio.");

        var audioSha = await ComputeAudioSha256Async(request.AudioPath, cancellationToken).ConfigureAwait(false);
        if (authorizedCorpusValidated && authorizedCorpusManifest is not null && sourceBinding is not null)
        {
            var targetRecordingId = sourceBinding.TargetCorpusRecordingId ?? request.RecordingId;
            var targetEntry = authorizedCorpusManifest.Recordings.Single(item =>
                string.Equals(item.RecordingId, targetRecordingId, StringComparison.Ordinal));
            if (!string.Equals(targetEntry.InstrumentalAudioSha256, audioSha, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Instrumental playback audio does not match its authorized corpus SHA-256.");
        }
        var lyricsSha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.LyricsText))).ToLowerInvariant();
        var diagnostics = VocalAlignmentDiagnosticsService.Analyze(request.OriginalCues, request.CandidateCues);
        var plan = AlignmentRecoveryWindowPlanner.Plan(request.OriginalCues, diagnostics, request.CandidateId,
            request.TargetEngineId, request.AudioDurationSeconds, maximumWindows: maximumWindows);
        var issues = new List<string>(plan.Issues);
        if (sourceBinding is null)
            issues.Add("source_audio_identity_unbound");
        else if (sourceAuthorizationUnverified)
            issues.Add("source_authorization_unverified");
        if (authorizedCorpusValidated && !corpusManifestSignatureTrusted)
            issues.Add("rights_consent_authenticity_unverified");
        else if (corpusManifestSignatureTrusted && !rightsConsentEvidenceFilesHashVerified)
            issues.Add("rights_evidence_documents_unverified");
        else if (corpusManifestSignatureTrusted && rightsConsentEvidenceFilesHashVerified)
            issues.Add("rights_consent_legal_review_unverified");
        if (!plan.IsComparable)
        {
            var skipped = await _executor.ExecuteAsync(plan,
                (_, _, _) => throw new InvalidOperationException("A non-comparable plan cannot run."),
                globalBudget, maximumRetries, maximumWindows, cancellationToken).ConfigureAwait(false);
            return new AlignmentRecoveryShadowReport(request.RecordingId, audioSha, lyricsSha, request.CandidateId,
                request.TargetEngineId, request.ExpectedModelRevision, plan, skipped, true, issues)
            {
                SourceRecordingId = sourceBinding?.SourceRecordingId,
                SourceAudioSha256 = sourceAudioSha,
                CorpusManifestIntegrityValidated = authorizedCorpusValidated,
                CorpusManifestSignatureTrusted = corpusManifestSignatureTrusted,
                RightsConsentEvidenceFilesHashVerified = rightsConsentEvidenceFilesHashVerified,
                AuthorizedCorpusManifestSha256 = authorizedCorpusManifestSha,
                CorpusManifestEnvelopeSha256 = corpusManifestEnvelopeSha
            };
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
            if (authorizedCorpusValidated && sourceBinding?.AuthorizedCorpusManifestPath is { } manifestPath)
            {
                var manifestBeforeWindowSha = await ComputeAudioSha256Async(manifestPath, token).ConfigureAwait(false);
                if (!string.Equals(manifestBeforeWindowSha, authorizedCorpusManifestSha, StringComparison.OrdinalIgnoreCase))
                {
                    issues.Add("recovery_corpus_manifest_changed_before_window");
                    return new AlignmentEngineRunResult(request.TargetEngineId, request.ExpectedModelRevision,
                        AlignmentEngineRunStatus.Failed, null, "recovery_corpus_manifest_changed", TimeSpan.Zero);
                }
            }

            if (corpusManifestSignatureTrusted && sourceBinding?.SignedManifestEnvelopePath is { } envelopePath)
            {
                var envelopeBeforeWindowSha = await ComputeAudioSha256Async(envelopePath, token).ConfigureAwait(false);
                if (!string.Equals(envelopeBeforeWindowSha, corpusManifestEnvelopeSha, StringComparison.OrdinalIgnoreCase))
                {
                    issues.Add("recovery_corpus_manifest_envelope_changed_before_window");
                    return new AlignmentEngineRunResult(request.TargetEngineId, request.ExpectedModelRevision,
                        AlignmentEngineRunStatus.Failed, null, "recovery_corpus_manifest_envelope_changed", TimeSpan.Zero);
                }
            }

            var result = await executeWindow(window, attempt, audioSha, lyricsSha, token).ConfigureAwait(false);
            var audioAfterWindowSha = await ComputeAudioSha256Async(request.AudioPath, token).ConfigureAwait(false);
            var sourceAfterWindowSha = sourceBinding is null ? null :
                await ComputeAudioSha256Async(sourceBinding.AudioPath, token).ConfigureAwait(false);
            var manifestAfterWindowSha = authorizedCorpusValidated && sourceBinding?.AuthorizedCorpusManifestPath is { } manifestAfterPath
                ? await ComputeAudioSha256Async(manifestAfterPath, token).ConfigureAwait(false)
                : null;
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
            if (authorizedCorpusValidated &&
                !string.Equals(manifestAfterWindowSha, authorizedCorpusManifestSha, StringComparison.OrdinalIgnoreCase))
            {
                issues.Add("recovery_corpus_manifest_changed_during_window");
                return new AlignmentEngineRunResult(request.TargetEngineId, request.ExpectedModelRevision,
                    AlignmentEngineRunStatus.Failed, null, "recovery_corpus_manifest_changed", result.Elapsed);
            }

            var envelopeAfterWindowSha = corpusManifestSignatureTrusted && sourceBinding?.SignedManifestEnvelopePath is { } envelopeAfterPath
                ? await ComputeAudioSha256Async(envelopeAfterPath, token).ConfigureAwait(false)
                : null;
            if (corpusManifestSignatureTrusted &&
                !string.Equals(envelopeAfterWindowSha, corpusManifestEnvelopeSha, StringComparison.OrdinalIgnoreCase))
            {
                issues.Add("recovery_corpus_manifest_envelope_changed_during_window");
                return new AlignmentEngineRunResult(request.TargetEngineId, request.ExpectedModelRevision,
                    AlignmentEngineRunStatus.Failed, null, "recovery_corpus_manifest_envelope_changed", result.Elapsed);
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
        {
            SourceRecordingId = sourceBinding?.SourceRecordingId,
            SourceAudioSha256 = sourceAudioSha,
            CorpusManifestIntegrityValidated = authorizedCorpusValidated,
            CorpusManifestSignatureTrusted = corpusManifestSignatureTrusted,
            RightsConsentEvidenceFilesHashVerified = rightsConsentEvidenceFilesHashVerified,
            AuthorizedCorpusManifestSha256 = authorizedCorpusManifestSha,
            CorpusManifestEnvelopeSha256 = corpusManifestEnvelopeSha
        };
    }

    private static async Task<string> ComputeAudioSha256Async(string audioPath, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(Path.GetFullPath(audioPath), FileMode.Open, FileAccess.Read,
            FileShare.Read, 1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false))
            .ToLowerInvariant();
    }
}
