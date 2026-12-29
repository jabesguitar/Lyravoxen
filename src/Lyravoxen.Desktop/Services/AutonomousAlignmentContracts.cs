using System.Text.RegularExpressions;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

public enum AlignmentEvidenceDimension { Lexical, Phonetic, Acoustic, Temporal, RecordingIdentity, Structural }
public enum AlignmentCandidateStatus { Succeeded, Failed, TimedOut, Cancelled, Incompatible }
public enum AlignmentPromotionStatus { Blocked, EligibleForCalibratedEvaluation, Approved }

public sealed record AlignmentEngineCapability(
    string EngineId, string EngineVersion, string ModelId, string ModelRevision,
    string CodeLicenseSpdx, string ModelLicenseSpdx, IReadOnlySet<string> Languages,
    bool SupportsSinging, bool SupportsReferenceLyrics, bool SupportsWordTimestamps,
    bool SupportsPhonemeTimestamps, bool IsInstalled, bool IsEnabled);

public sealed record AlignmentMetricProvenance(
    string ProducerId, string ProducerVersion, string ProducerSha256,
    string EvidenceArtifactSha256, string BenchmarkManifestSha256,
    string EvaluationMethodId, string EvaluationMethodVersion, string CalibrationReportSha256);

public sealed record AlignmentCandidateMetric(AlignmentEvidenceDimension Dimension, double Value,
    string Unit, string? CalibrationId = null)
{
    public AlignmentMetricProvenance? Provenance { get; init; }
}

public sealed record AlignmentCalibrationAttestation(
    string CalibrationId, string CalibrationReportSha256, string BenchmarkManifestSha256,
    string EvaluatorId, string EvaluatorVersion);

public interface IAlignmentEvidenceTrustProvider
{
    bool IsTrusted(AlignmentCalibrationAttestation attestation);
}

public sealed record AlignmentCandidate(
    string CandidateId, string EngineId, string EngineVersion, string ModelId, string ModelRevision,
    string AudioSha256, string LyricsSha256, string SourceAudioSha256, string LanguageTag,
    AlignmentCandidateStatus Status, bool IsIndependentEvidenceSource, bool UsedReferenceLyrics,
    double AudioDurationSeconds, IReadOnlyList<WordCue> Words,
    IReadOnlyList<AlignmentCandidateMetric> Metrics, string? FailureCode = null);

public sealed record AlignmentEvidenceBundle(
    int SchemaVersion, string RecordingId, string AudioSha256, string LyricsSha256,
    string LanguageTag, double AudioDurationSeconds, int ExpectedWordCount, string LyricsText,
    IReadOnlyList<AlignmentEngineCapability> AvailableEngines, IReadOnlyList<AlignmentCandidate> Candidates,
    string BenchmarkCalibrationId, bool HasPreRegisteredHoldoutEvidence, DateTimeOffset CreatedAtUtc)
{
    public AlignmentCalibrationAttestation? CalibrationAttestation { get; init; }

    // Null preserves the single-audio legacy contract: source and target are the same file.
    // Vocal-reference to instrumental-playback flows must set this to the independent vocal file hash.
    public string? SourceAudioSha256 { get; init; }
}

public sealed record AlignmentRetryPlan(string CandidateId, string ReasonCode, string TargetEngineId,
    double? WindowStartSeconds, double? WindowEndSeconds, int Attempt, int MaximumAttempts);

public sealed record AlignmentPromotionDecision(AlignmentPromotionStatus Status, string ReasonCode,
    string Explanation, string? SelectedCandidateId, IReadOnlyList<string> EvidenceCandidateIds,
    IReadOnlyList<string> FailedGates)
{
    public bool CanApplyAutomatically => Status == AlignmentPromotionStatus.Approved;
}

public sealed record AlignmentEvidenceValidation(bool IsValid, IReadOnlyList<string> Errors);

public static class AlignmentEvidenceValidator
{
    private static readonly Regex Sha256Pattern = new("^[a-f0-9]{64}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
    private static readonly Regex LanguageTagPattern = new("^[a-z]{2,3}(-[A-Za-z0-9]{2,8})*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static AlignmentEvidenceValidation Validate(AlignmentEvidenceBundle bundle)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        var errors = new List<string>();
        if (bundle.SchemaVersion != 1) errors.Add("schema_version_unsupported");
        if (string.IsNullOrWhiteSpace(bundle.RecordingId) || bundle.RecordingId.Length > 256) errors.Add("recording_id_invalid");
        if (!IsSha256(bundle.AudioSha256)) errors.Add("audio_sha256_invalid");
        if (!IsSha256(bundle.LyricsSha256)) errors.Add("lyrics_sha256_invalid");
        var expectedSourceAudioSha256 = bundle.SourceAudioSha256 ?? bundle.AudioSha256;
        if (!IsSha256(expectedSourceAudioSha256)) errors.Add("source_audio_sha256_invalid");
        if (!LanguageTagPattern.IsMatch(bundle.LanguageTag ?? "")) errors.Add("language_tag_invalid");
        if (!double.IsFinite(bundle.AudioDurationSeconds) || bundle.AudioDurationSeconds <= 0 || bundle.AudioDurationSeconds > 86400)
            errors.Add("audio_duration_invalid");
        if (bundle.ExpectedWordCount <= 0 || bundle.ExpectedWordCount > 100000) errors.Add("expected_word_count_invalid");
        if (string.IsNullOrWhiteSpace(bundle.LyricsText) || bundle.LyricsText.Length > 1000000) errors.Add("lyrics_text_invalid");
        else if (CountWords(bundle.LyricsText) != bundle.ExpectedWordCount) errors.Add("expected_word_count_mismatch");
        if (bundle.CreatedAtUtc == default) errors.Add("created_at_missing");
        if (bundle.AvailableEngines is null) errors.Add("engine_catalog_missing");
        if (bundle.Candidates is null) errors.Add("candidate_collection_missing");

        if (bundle.AvailableEngines is not null)
        {
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var engine in bundle.AvailableEngines)
            {
                if (engine is null) { errors.Add("engine_entry_null"); continue; }
                if (string.IsNullOrWhiteSpace(engine.EngineId) || string.IsNullOrWhiteSpace(engine.EngineVersion) ||
                    string.IsNullOrWhiteSpace(engine.ModelId) || string.IsNullOrWhiteSpace(engine.ModelRevision))
                    errors.Add("engine_identity_incomplete");
                if (string.IsNullOrWhiteSpace(engine.CodeLicenseSpdx) || engine.CodeLicenseSpdx.Equals("unknown", StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrWhiteSpace(engine.ModelLicenseSpdx) || engine.ModelLicenseSpdx.Equals("unknown", StringComparison.OrdinalIgnoreCase))
                    errors.Add("engine_license_unknown");
                if (engine.Languages is null || engine.Languages.Count == 0) errors.Add("engine_languages_missing");
                if (!string.IsNullOrWhiteSpace(engine.EngineId) && !ids.Add(engine.EngineId)) errors.Add("engine_id_duplicate");
            }
        }

        if (bundle.Candidates is not null)
        {
            var candidateIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var candidate in bundle.Candidates)
            {
                if (candidate is null) { errors.Add("candidate_null"); continue; }
                if (string.IsNullOrWhiteSpace(candidate.CandidateId) || !candidateIds.Add(candidate.CandidateId))
                    errors.Add("candidate_id_invalid_or_duplicate");
                if (string.IsNullOrWhiteSpace(candidate.EngineId) || string.IsNullOrWhiteSpace(candidate.EngineVersion) ||
                    string.IsNullOrWhiteSpace(candidate.ModelId) || string.IsNullOrWhiteSpace(candidate.ModelRevision))
                    errors.Add("candidate_engine_identity_missing");
                if (!IsSha256(candidate.AudioSha256) || !IsSha256(candidate.LyricsSha256) || !IsSha256(candidate.SourceAudioSha256))
                    errors.Add("candidate_hash_invalid");
                if (!string.Equals(candidate.AudioSha256, bundle.AudioSha256, StringComparison.OrdinalIgnoreCase))
                    errors.Add("candidate_audio_identity_mismatch");
                if (!string.Equals(candidate.SourceAudioSha256, expectedSourceAudioSha256, StringComparison.OrdinalIgnoreCase))
                    errors.Add("candidate_source_audio_identity_mismatch");
                if (!string.Equals(candidate.LyricsSha256, bundle.LyricsSha256, StringComparison.OrdinalIgnoreCase))
                    errors.Add("candidate_lyrics_identity_mismatch");
                if (!string.Equals(candidate.LanguageTag, bundle.LanguageTag, StringComparison.OrdinalIgnoreCase))
                    errors.Add("candidate_language_mismatch");
                if (!double.IsFinite(candidate.AudioDurationSeconds) || candidate.AudioDurationSeconds <= 0 ||
                    Math.Abs(candidate.AudioDurationSeconds - bundle.AudioDurationSeconds) > 0.5)
                    errors.Add("candidate_duration_mismatch");
                if (candidate.Words is null) { errors.Add("candidate_words_missing"); continue; }
                if (candidate.Status == AlignmentCandidateStatus.Succeeded &&
                    (candidate.Words.Count == 0 || !WordCueTimelineValidator.IsValid(candidate.Words)))
                    errors.Add("candidate_timeline_invalid");
                if (candidate.Words.Any(word => word is null || !word.IsValid || word.EndSeconds > bundle.AudioDurationSeconds + 0.05))
                    errors.Add("candidate_word_outside_audio");
                if (candidate.Metrics is null) { errors.Add("candidate_metrics_missing"); continue; }
                foreach (var metric in candidate.Metrics)
                {
                    if (!double.IsFinite(metric.Value) || string.IsNullOrWhiteSpace(metric.Unit))
                        errors.Add("candidate_metric_invalid");
                    var provenance = metric.Provenance;
                    if (provenance is null || string.IsNullOrWhiteSpace(provenance.ProducerId) ||
                        string.IsNullOrWhiteSpace(provenance.ProducerVersion) || !IsSha256(provenance.ProducerSha256) ||
                        !IsSha256(provenance.EvidenceArtifactSha256) || !IsSha256(provenance.BenchmarkManifestSha256) ||
                        string.IsNullOrWhiteSpace(provenance.EvaluationMethodId) ||
                        string.IsNullOrWhiteSpace(provenance.EvaluationMethodVersion) ||
                        !IsSha256(provenance.CalibrationReportSha256) ||
                        !string.Equals(metric.CalibrationId, bundle.BenchmarkCalibrationId, StringComparison.Ordinal))
                        errors.Add("candidate_metric_provenance_invalid");
                    if (provenance is not null && !string.Equals(provenance.BenchmarkManifestSha256,
                        bundle.CalibrationAttestation?.BenchmarkManifestSha256, StringComparison.OrdinalIgnoreCase))
                        errors.Add("candidate_metric_benchmark_mismatch");
                    if (provenance is not null && !string.Equals(provenance.CalibrationReportSha256,
                        bundle.CalibrationAttestation?.CalibrationReportSha256, StringComparison.OrdinalIgnoreCase))
                        errors.Add("candidate_metric_calibration_report_mismatch");
                }
            }
        }
        return new AlignmentEvidenceValidation(errors.Count == 0, errors.Distinct(StringComparer.Ordinal).ToArray());
    }

    public static int CountWords(string lyrics)
    {
        ArgumentNullException.ThrowIfNull(lyrics);
        return Regex.Matches(lyrics, @"[\p{L}\p{N}]+").Count;
    }

    public static bool IsSha256(string? value) => !string.IsNullOrWhiteSpace(value) && Sha256Pattern.IsMatch(value);
}

public static class AutonomousAlignmentPromotionPolicy
{
    public static AlignmentPromotionDecision Evaluate(AlignmentEvidenceBundle bundle, string selectedCandidateId,
        string requiredCalibrationId, int minimumIndependentEngineCount = 2,
        IAlignmentEvidenceTrustProvider? trustProvider = null)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        if (minimumIndependentEngineCount < 2 || minimumIndependentEngineCount > 8)
            throw new ArgumentOutOfRangeException(nameof(minimumIndependentEngineCount));
        var failed = new List<string>();
        var validation = AlignmentEvidenceValidator.Validate(bundle);
        if (!validation.IsValid) failed.AddRange(validation.Errors.Select(error => "evidence_" + error));
        if (string.IsNullOrWhiteSpace(requiredCalibrationId) ||
            !string.Equals(bundle.BenchmarkCalibrationId, requiredCalibrationId, StringComparison.Ordinal))
            failed.Add("calibration_id_mismatch");
        if (!bundle.HasPreRegisteredHoldoutEvidence) failed.Add("holdout_evidence_missing");

        var attestation = bundle.CalibrationAttestation;
        if (attestation is null || string.IsNullOrWhiteSpace(attestation.CalibrationId) ||
            string.IsNullOrWhiteSpace(attestation.EvaluatorId) || string.IsNullOrWhiteSpace(attestation.EvaluatorVersion) ||
            !IsShaValid(attestation.CalibrationReportSha256) || !IsShaValid(attestation.BenchmarkManifestSha256) ||
            !string.Equals(attestation.CalibrationId, requiredCalibrationId, StringComparison.Ordinal))
            failed.Add("calibration_attestation_invalid");
        else if (trustProvider is null || !trustProvider.IsTrusted(attestation))
            failed.Add("calibration_attestation_untrusted");

        var selected = bundle.Candidates?.FirstOrDefault(candidate =>
            string.Equals(candidate.CandidateId, selectedCandidateId, StringComparison.Ordinal));
        if (selected is null) failed.Add("selected_candidate_missing");
        else if (selected.Status != AlignmentCandidateStatus.Succeeded) failed.Add("selected_candidate_not_successful");
        else if (!selected.UsedReferenceLyrics) failed.Add("selected_candidate_not_reference_aligned");

        var independent = bundle.Candidates?.Where(candidate => candidate.Status == AlignmentCandidateStatus.Succeeded &&
            candidate.IsIndependentEvidenceSource &&
            string.Equals(candidate.AudioSha256, bundle.AudioSha256, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(candidate.SourceAudioSha256, bundle.SourceAudioSha256 ?? bundle.AudioSha256, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(candidate.LyricsSha256, bundle.LyricsSha256, StringComparison.OrdinalIgnoreCase))
            .GroupBy(candidate => candidate.EngineId, StringComparer.OrdinalIgnoreCase).Select(group => group.First()).ToArray()
            ?? Array.Empty<AlignmentCandidate>();
        if (independent.Length < minimumIndependentEngineCount) failed.Add("independent_engine_count_insufficient");

        bool HasTrustedMetric(AlignmentEvidenceDimension dimension, Func<double, bool> predicate) =>
            selected?.Metrics.Any(metric => metric.Dimension == dimension &&
                string.Equals(metric.CalibrationId, requiredCalibrationId, StringComparison.Ordinal) &&
                metric.Provenance is not null &&
                string.Equals(metric.Provenance.CalibrationReportSha256, attestation?.CalibrationReportSha256, StringComparison.OrdinalIgnoreCase) &&
                predicate(metric.Value)) == true;

        if (!HasTrustedMetric(AlignmentEvidenceDimension.Acoustic, value => value >= 0 && value <= 1))
            failed.Add("calibrated_acoustic_evidence_missing");
        if (!HasTrustedMetric(AlignmentEvidenceDimension.Structural, value => value >= 0.99 && value <= 1))
            failed.Add("structural_validation_missing");
        if (!HasTrustedMetric(AlignmentEvidenceDimension.Temporal, value => value >= 0 && value <= 1))
            failed.Add("calibrated_temporal_evidence_missing");

        var finalFailures = failed.Distinct(StringComparer.Ordinal).ToArray();
        var status = finalFailures.Length == 0 ? AlignmentPromotionStatus.Approved : AlignmentPromotionStatus.Blocked;
        var explanation = status == AlignmentPromotionStatus.Approved
            ? "Evidence bundle passed verified calibration and holdout gates."
            : "Automatic promotion is blocked. No manual timestamp correction should be required; eligible engines should retry or return low-evidence.";
        return new AlignmentPromotionDecision(status,
            status == AlignmentPromotionStatus.Approved ? "all_gates_passed" : "promotion_gate_blocked",
            explanation, selected?.CandidateId, independent.Select(candidate => candidate.CandidateId).ToArray(), finalFailures);
    }

    private static bool IsShaValid(string value) => AlignmentEvidenceValidator.IsSha256(value);
}
