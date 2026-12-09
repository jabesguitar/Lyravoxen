using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Lyravoxen.Models;
using NAudio.Wave;

namespace Lyravoxen.Services;

/// <summary>Stable metadata captured while verifying one local WAV without retaining its bytes.</summary>
public sealed record SingingAlignmentAudioIntegrity(
    string Sha256, long Length, long LastWriteUtcTicks, double DurationSeconds, int SampleRate);

public interface ISingingAlignmentAudioIntegrityVerifier
{
    Task<SingingAlignmentAudioIntegrity> InspectAsync(string path, CancellationToken cancellationToken);
}

/// <summary>
/// Reads only local WAV metadata and hashes. The before/after snapshots detect replacement or
/// mutation during an evaluation; this does not classify the musical contents of the recording.
/// </summary>
public sealed class WaveSingingAlignmentAudioIntegrityVerifier : ISingingAlignmentAudioIntegrityVerifier
{
    public Task<SingingAlignmentAudioIntegrity> InspectAsync(
        string path, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Audio path is required.", nameof(path));
        var fullPath = Path.GetFullPath(path);
        var before = new FileInfo(fullPath);
        if (!before.Exists) throw new FileNotFoundException("Evaluation WAV was not found.", fullPath);
        var length = before.Length;
        var ticks = before.LastWriteTimeUtc.Ticks;
        string hash;
        using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            hash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();

        cancellationToken.ThrowIfCancellationRequested();
        double duration;
        int sampleRate;
        using (var reader = new WaveFileReader(fullPath))
        {
            duration = reader.TotalTime.TotalSeconds;
            sampleRate = reader.WaveFormat.SampleRate;
            if (reader.WaveFormat.Encoding != WaveFormatEncoding.Pcm &&
                reader.WaveFormat.Encoding != WaveFormatEncoding.IeeeFloat)
                throw new InvalidDataException("Only PCM/IEEE-float WAV inputs are accepted by this verifier.");
        }

        var after = new FileInfo(fullPath);
        if (!after.Exists || after.Length != length || after.LastWriteTimeUtc.Ticks != ticks)
            throw new InvalidDataException("audio_changed_during_integrity_check");
        cancellationToken.ThrowIfCancellationRequested();
        using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var afterHash = SHA256.HashData(stream);
            if (!CryptographicOperations.FixedTimeEquals(Convert.FromHexString(hash), afterHash))
                throw new InvalidDataException("audio_hash_changed_during_integrity_check");
        }
        return Task.FromResult(new SingingAlignmentAudioIntegrity(
            hash, length, ticks, duration, sampleRate));
    }
}

/// <summary>Explicit local runner boundary. Disabled or unavailable engines must abstain.</summary>
public interface ISingingAlignmentLocalRunner
{
    bool IsExplicitlyEnabled { get; }
    Task<SingingAlignmentLocalRunnerResult?> RunAsync(
        string vocalWavPath, string exactLyrics, CancellationToken cancellationToken);
}

public sealed record SingingAlignmentLocalRunnerResult(
    SingingAlignmentBenchmarkContract.EngineProfile EngineProfile,
    SingingAlignmentBenchmarkContract.CandidateResult Candidate,
    string WorkerSha256,
    string AttestationFingerprint);

/// <summary>Mapping validation is injected so orchestration never fabricates anchors or matches.</summary>
public interface ISingingAlignmentCandidateMappingEvaluator
{
    Task<(bool IsCandidate, string ReasonCode)> EvaluateAsync(
        AiSyncIncrementalSessionContract.Session session,
        VocalToInstrumentalMapBundle map,
        SingingAlignmentBenchmarkContract.CandidateResult vocalAlignment,
        CancellationToken cancellationToken);
}

public sealed record SingingAlignmentEvaluationRequest(
    string RunId,
    string VocalWavPath,
    string InstrumentalWavPath,
    string ExactLyrics,
    string LyricRevisionId,
    string LyricSha256,
    string PlaybackId,
    string TrackIdentity,
    string VocalAssetId,
    string InstrumentalAssetId,
    string CancellationGenerationId,
    int ExpectedSessionRevision,
    AiSyncIncrementalSessionContract.Session Session,
    AuthorizedCorpusManifest.Manifest Manifest,
    VocalToInstrumentalMapBundle Map,
    ChromaExtractionProvenance ChromaProfile);

public sealed record SingingAlignmentEvaluationResult(
    SingingAlignmentExecutionStatus Status,
    string ReasonCode,
    SingingAlignmentExecutionReceipt? Receipt)
{
    public bool CandidateOnly => true;
    public bool PublishedToScheduler => false;
    public bool CanProject => false;
}

/// <summary>
/// 14K.3A-2 orchestration boundary. All dependencies are injected; inputs are checked before
/// invoking the opt-in local runner and both WAVs are re-hashed after processing. It never
/// creates projection cues, mutates playback, publishes to the scheduler, or stores media.
/// </summary>
public sealed class SingingAlignmentEvaluationOrchestrator
{
    private readonly ISingingAlignmentAudioIntegrityVerifier _integrity;
    private readonly ISingingAlignmentLocalRunner _runner;
    private readonly ISingingAlignmentCandidateMappingEvaluator _mapping;
    private readonly Func<DateTimeOffset> _utcNow;

    public SingingAlignmentEvaluationOrchestrator(
        ISingingAlignmentAudioIntegrityVerifier integrity,
        ISingingAlignmentLocalRunner runner,
        ISingingAlignmentCandidateMappingEvaluator mapping,
        Func<DateTimeOffset>? utcNow = null)
    {
        _integrity = integrity ?? throw new ArgumentNullException(nameof(integrity));
        _runner = runner ?? throw new ArgumentNullException(nameof(runner));
        _mapping = mapping ?? throw new ArgumentNullException(nameof(mapping));
        _utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);
    }

    public async Task<SingingAlignmentEvaluationResult> ExecuteAsync(
        SingingAlignmentEvaluationRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null) return Abstain(SingingAlignmentExecutionStatus.Rejected, "request_missing");
        var started = _utcNow();
        var stages = new List<SingingAlignmentStageReceipt>();
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var preflightStart = _utcNow();
            var preflight = ValidatePackage(request);
            stages.Add(Stage("preflight", preflightStart, _utcNow(),
                preflight.IsValid ? SingingAlignmentStageOutcome.Completed : SingingAlignmentStageOutcome.Rejected,
                preflight.ReasonCode));
            if (!preflight.IsValid)
                return Abstain(SingingAlignmentExecutionStatus.Rejected, preflight.ReasonCode);

            if (!_runner.IsExplicitlyEnabled)
                return Abstain(SingingAlignmentExecutionStatus.NotMeasured, "local_runner_not_explicitly_enabled");

            var vocalAsset = FindAsset(request.Manifest, request.VocalAssetId);
            var playbackAsset = FindAsset(request.Manifest, request.InstrumentalAssetId);
            var integrityStart = _utcNow();
            var vocalBefore = await _integrity.InspectAsync(request.VocalWavPath, cancellationToken).ConfigureAwait(false);
            var playbackBefore = await _integrity.InspectAsync(request.InstrumentalWavPath, cancellationToken).ConfigureAwait(false);
            var integrityValidation = ValidateIntegrity(vocalBefore, playbackBefore, vocalAsset!, playbackAsset!);
            stages.Add(Stage("input_integrity_before", integrityStart, _utcNow(),
                integrityValidation.IsValid ? SingingAlignmentStageOutcome.Completed : SingingAlignmentStageOutcome.Rejected,
                integrityValidation.ReasonCode));
            if (!integrityValidation.IsValid)
                return Abstain(SingingAlignmentExecutionStatus.Rejected, integrityValidation.ReasonCode);

            var alignmentStart = _utcNow();
            var runnerResult = await _runner.RunAsync(
                Path.GetFullPath(request.VocalWavPath), request.ExactLyrics, cancellationToken).ConfigureAwait(false);
            if (runnerResult is null)
            {
                stages.Add(Stage("local_alignment", alignmentStart, _utcNow(),
                    SingingAlignmentStageOutcome.Abstained, "local_runner_abstained"));
                return Abstain(SingingAlignmentExecutionStatus.NotMeasured, "local_runner_abstained");
            }
            var profileValidation = SingingAlignmentBenchmarkContract.ValidateProfile(runnerResult.EngineProfile);
            var candidateValidation = SingingAlignmentBenchmarkContract.ValidateCandidate(runnerResult.Candidate);
            if (!profileValidation.IsValid || !candidateValidation.IsValid ||
                !IsSha256(runnerResult.WorkerSha256) || !IsSha256(runnerResult.AttestationFingerprint) ||
                !string.Equals(runnerResult.Candidate.RecordingId, vocalAsset!.RecordingId, StringComparison.Ordinal) ||
                !string.Equals(runnerResult.Candidate.AudioSha256, vocalBefore.Sha256, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(runnerResult.Candidate.EngineId, runnerResult.EngineProfile.EngineId, StringComparison.Ordinal))
            {
                stages.Add(Stage("local_alignment", alignmentStart, _utcNow(),
                    SingingAlignmentStageOutcome.Rejected, "runner_provenance_or_output_invalid"));
                return Abstain(SingingAlignmentExecutionStatus.Rejected, "runner_provenance_or_output_invalid");
            }
            stages.Add(Stage("local_alignment", alignmentStart, _utcNow(),
                runnerResult.Candidate.Abstained ? SingingAlignmentStageOutcome.Abstained : SingingAlignmentStageOutcome.Completed,
                runnerResult.Candidate.Abstained ? "alignment_candidate_abstained" : "alignment_candidate_ready"));
            if (runnerResult.Candidate.Abstained)
                return Abstain(SingingAlignmentExecutionStatus.NotMeasured, "alignment_candidate_abstained");

            cancellationToken.ThrowIfCancellationRequested();
            var mappingStart = _utcNow();
            var mapping = await _mapping.EvaluateAsync(
                request.Session, request.Map, runnerResult.Candidate, cancellationToken).ConfigureAwait(false);
            stages.Add(Stage("candidate_mapping", mappingStart, _utcNow(),
                mapping.IsCandidate ? SingingAlignmentStageOutcome.Completed : SingingAlignmentStageOutcome.Rejected,
                mapping.ReasonCode));
            if (!mapping.IsCandidate)
                return Abstain(SingingAlignmentExecutionStatus.Rejected, "mapping_" + SafeReason(mapping.ReasonCode));

            var postIntegrityStart = _utcNow();
            var vocalAfter = await _integrity.InspectAsync(request.VocalWavPath, cancellationToken).ConfigureAwait(false);
            var playbackAfter = await _integrity.InspectAsync(request.InstrumentalWavPath, cancellationToken).ConfigureAwait(false);
            var stable = SameSnapshot(vocalBefore, vocalAfter) && SameSnapshot(playbackBefore, playbackAfter);
            stages.Add(Stage("input_integrity_after", postIntegrityStart, _utcNow(),
                stable ? SingingAlignmentStageOutcome.Completed : SingingAlignmentStageOutcome.Rejected,
                stable ? "input_files_unchanged" : "audio_changed_during_evaluation"));
            if (!stable)
                return Abstain(SingingAlignmentExecutionStatus.Rejected, "audio_changed_during_evaluation");

            cancellationToken.ThrowIfCancellationRequested();
            var completed = _utcNow();
            var profile = runnerResult.EngineProfile;
            var receipt = new SingingAlignmentExecutionReceipt(
                SingingAlignmentExecutionReceipt.CurrentSchemaVersion,
                request.RunId, started, completed, SingingAlignmentExecutionStatus.CandidateReady,
                "candidate_ready_needs_review",
                new[]
                {
                    SourceReceipt(vocalAsset!, vocalBefore),
                    SourceReceipt(playbackAsset!, playbackBefore)
                },
                request.LyricRevisionId, request.LyricSha256,
                profile.EngineId, profile.ModelId, profile.ModelRevision, profile.ModelSha256,
                profile.RuntimeId, runnerResult.WorkerSha256, runnerResult.AttestationFingerprint,
                request.ChromaProfile.Fingerprint, stages,
                CountWords(request.ExactLyrics), runnerResult.Candidate.Words.Count,
                null, null, HashCandidate(runnerResult.Candidate));
            var receiptValidation = SingingAlignmentExecutionReceipt.Validate(receipt);
            return receiptValidation.IsValid
                ? new SingingAlignmentEvaluationResult(SingingAlignmentExecutionStatus.CandidateReady,
                    "candidate_ready_needs_review", receipt)
                : Abstain(SingingAlignmentExecutionStatus.Rejected, receiptValidation.ReasonCode);
        }
        catch (OperationCanceledException)
        {
            stages.Add(Stage("execution", started, _utcNow(), SingingAlignmentStageOutcome.Cancelled, "cancelled"));
            return Abstain(SingingAlignmentExecutionStatus.Cancelled, "cancelled");
        }
        catch (Exception ex)
        {
            stages.Add(Stage("execution", started, _utcNow(), SingingAlignmentStageOutcome.Failed,
                ex is InvalidDataException ? SafeReason(ex.Message) : "local_execution_failed"));
            return Abstain(SingingAlignmentExecutionStatus.Failed,
                ex is InvalidDataException ? SafeReason(ex.Message) : "local_execution_failed");
        }
    }

    private static (bool IsValid, string ReasonCode) ValidatePackage(SingingAlignmentEvaluationRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.RunId) || string.IsNullOrWhiteSpace(r.VocalWavPath) ||
            string.IsNullOrWhiteSpace(r.InstrumentalWavPath) || string.IsNullOrWhiteSpace(r.ExactLyrics) ||
            string.IsNullOrWhiteSpace(r.TrackIdentity) || string.IsNullOrWhiteSpace(r.CancellationGenerationId))
            return (false, "package_identity_or_input_missing");
        if (string.IsNullOrWhiteSpace(r.LyricRevisionId) || !IsSha256(r.LyricSha256))
            return (false, "lyric_revision_or_hash_invalid");
        if (!ChromaExtractionProvenance.Validate(r.ChromaProfile).IsValid)
            return (false, "chroma_profile_invalid");
        var session = AiSyncIncrementalSessionContract.ValidateBoundSession(r.Session);
        if (!session.IsValid) return (false, "session_" + session.ReasonCode);
        var binding = r.Session!.Binding!;
        if (r.Session.Revision != r.ExpectedSessionRevision ||
            !string.Equals(r.Session.PlaybackId, r.PlaybackId, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(r.VocalAssetId) || string.IsNullOrWhiteSpace(r.InstrumentalAssetId) ||
            string.Equals(r.VocalAssetId, r.InstrumentalAssetId, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(binding.VocalSourceId) || string.IsNullOrWhiteSpace(binding.PlaybackSourceId) ||
            !string.Equals(binding.TrackIdentity, r.TrackIdentity, StringComparison.Ordinal) ||
            !string.Equals(binding.LyricRevisionId, r.LyricRevisionId, StringComparison.Ordinal) ||
            !string.Equals(binding.CancellationGenerationId, r.CancellationGenerationId, StringComparison.Ordinal))
            return (false, "session_binding_stale_or_mismatched");

        var manifest = AuthorizedCorpusManifest.Validate(r.Manifest);
        if (!manifest.IsValid) return (false, "manifest_" + manifest.ReasonCode);
        var vocal = FindAsset(r.Manifest, r.VocalAssetId);
        var playback = FindAsset(r.Manifest, r.InstrumentalAssetId);
        if (vocal is null || playback is null) return (false, "manifest_source_binding_missing");
        if (vocal.Role != "vocal-reference" || playback.Role != "instrumental-playback" ||
            vocal.AssetId == playback.AssetId || vocal.RecordingId == playback.RecordingId ||
            string.Equals(vocal.Sha256, playback.Sha256, StringComparison.OrdinalIgnoreCase))
            return (false, "manifest_sources_not_independent");
        if (!string.Equals(vocal.RecordingId, r.Map?.VocalRecording?.RecordingId, StringComparison.Ordinal) ||
            !string.Equals(playback.RecordingId, r.Map?.PlaybackRecording?.RecordingId, StringComparison.Ordinal) ||
            !string.Equals(vocal.Sha256, r.Map?.VocalRecording?.AudioSha256, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(playback.Sha256, r.Map?.PlaybackRecording?.AudioSha256, StringComparison.OrdinalIgnoreCase))
            return (false, "map_manifest_source_mismatch");
        var map = VocalToInstrumentalMapValidator.Validate(r.Map);
        if (!map.IsValid) return (false, "map_" + map.ReasonCode);
        if (!LocalUriMatches(vocal.SourceUri, r.VocalWavPath) ||
            !LocalUriMatches(playback.SourceUri, r.InstrumentalWavPath))
            return (false, "manifest_local_path_mismatch");
        return (true, "package_valid");
    }

    private static (bool IsValid, string ReasonCode) ValidateIntegrity(
        SingingAlignmentAudioIntegrity vocal, SingingAlignmentAudioIntegrity playback,
        AuthorizedCorpusManifest.Asset vocalAsset, AuthorizedCorpusManifest.Asset playbackAsset)
    {
        if (!string.Equals(vocal.Sha256, vocalAsset.Sha256, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(playback.Sha256, playbackAsset.Sha256, StringComparison.OrdinalIgnoreCase))
            return (false, "audio_hash_manifest_mismatch");
        if (vocal.SampleRate != vocalAsset.SampleRate || playback.SampleRate != playbackAsset.SampleRate ||
            Math.Abs(vocal.DurationSeconds - vocalAsset.DurationSeconds) > 0.05 ||
            Math.Abs(playback.DurationSeconds - playbackAsset.DurationSeconds) > 0.05)
            return (false, "audio_metadata_manifest_mismatch");
        return (true, "audio_integrity_verified");
    }

    private static AuthorizedCorpusManifest.Asset? FindAsset(
        AuthorizedCorpusManifest.Manifest manifest, string assetId) =>
        manifest.Assets.FirstOrDefault(a => string.Equals(a.AssetId, assetId, StringComparison.Ordinal));

    private static bool LocalUriMatches(string sourceUri, string path)
    {
        if (!Uri.TryCreate(sourceUri, UriKind.Absolute, out var uri) || !uri.IsFile) return false;
        var left = Path.GetFullPath(uri.LocalPath);
        var right = Path.GetFullPath(path);
        return string.Equals(left, right, OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
    }

    private static bool SameSnapshot(SingingAlignmentAudioIntegrity a, SingingAlignmentAudioIntegrity b) =>
        a.Length == b.Length && a.LastWriteUtcTicks == b.LastWriteUtcTicks &&
        string.Equals(a.Sha256, b.Sha256, StringComparison.OrdinalIgnoreCase) &&
        a.SampleRate == b.SampleRate && Math.Abs(a.DurationSeconds - b.DurationSeconds) <= 0.001;

    private static SingingAlignmentSourceReceipt SourceReceipt(
        AuthorizedCorpusManifest.Asset asset, SingingAlignmentAudioIntegrity integrity) =>
        new(asset.AssetId, asset.RecordingId,
            asset.Role == "vocal-reference" ? SingingAlignmentSourceRole.VocalReference :
                SingingAlignmentSourceRole.InstrumentalPlayback,
            integrity.Sha256, integrity.DurationSeconds, integrity.SampleRate);

    private static SingingAlignmentStageReceipt Stage(
        string id, DateTimeOffset start, DateTimeOffset end,
        SingingAlignmentStageOutcome outcome, string reason) =>
        new(id, start, end < start ? start : end, outcome, SafeReason(reason), 0);

    private static SingingAlignmentEvaluationResult Abstain(
        SingingAlignmentExecutionStatus status, string reason) => new(status, SafeReason(reason), null);

    private static string HashCandidate(SingingAlignmentBenchmarkContract.CandidateResult candidate)
    {
        var json = JsonSerializer.Serialize(candidate);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();
    }

    private static int CountWords(string lyrics) =>
        lyrics.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private static string SafeReason(string? reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) return "unspecified";
        var safe = new string(reason.Trim().ToLowerInvariant()
            .Where(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-').Take(80).ToArray());
        return safe.Length == 0 ? "unspecified" : safe;
    }
}
