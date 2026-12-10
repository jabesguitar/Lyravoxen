namespace Lyravoxen.Services;

/// <summary>
/// Immutable metadata-only receipt for one candidate-only singing alignment evaluation.
/// It deliberately contains no audio bytes, lyric text, absolute paths or projection authority.
/// </summary>
public sealed record SingingAlignmentExecutionReceipt(
    int SchemaVersion,
    string RunId,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset CompletedAtUtc,
    SingingAlignmentExecutionStatus Status,
    string ReasonCode,
    IReadOnlyList<SingingAlignmentSourceReceipt> Sources,
    string LyricRevisionId,
    string LyricSha256,
    string EngineId,
    string ModelId,
    string ModelRevision,
    string ModelSha256,
    string RuntimeId,
    string WorkerSha256,
    string AttestationFingerprint,
    string ChromaProfileFingerprint,
    IReadOnlyList<SingingAlignmentStageReceipt> Stages,
    int ExpectedWords,
    int AlignedWords,
    double? MedianOnsetErrorSeconds,
    double? P95OnsetErrorSeconds,
    string? ResultSha256)
{
    public const int CurrentSchemaVersion = 1;
    public bool CandidateOnly => true;
    public bool PublishedToScheduler => false;
    public bool CanProject => false;

    public static SingingAlignmentReceiptValidation Validate(SingingAlignmentExecutionReceipt? receipt)
    {
        if (receipt is null) return Invalid("receipt_missing");
        if (receipt.SchemaVersion != CurrentSchemaVersion) return Invalid("receipt_schema_unsupported");
        if (!Enum.IsDefined(receipt.Status)) return Invalid("receipt_status_unsupported");
        if (string.IsNullOrWhiteSpace(receipt.RunId) || string.IsNullOrWhiteSpace(receipt.ReasonCode))
            return Invalid("receipt_identity_missing");
        if (receipt.CompletedAtUtc < receipt.StartedAtUtc) return Invalid("receipt_time_order_invalid");
        if (receipt.Sources is null || receipt.Sources.Count != 2 ||
            receipt.Sources.Any(s => s is null)) return Invalid("receipt_requires_two_sources");
        if (receipt.Sources.Select(s => s.Role).Distinct().Count() != 2 ||
            !receipt.Sources.Any(s => s.Role == SingingAlignmentSourceRole.VocalReference) ||
            !receipt.Sources.Any(s => s.Role == SingingAlignmentSourceRole.InstrumentalPlayback))
            return Invalid("receipt_source_roles_invalid");
        if (receipt.Sources.Any(s => Blank(s.RecordingId) || !IsSha256(s.AudioSha256) ||
            !double.IsFinite(s.DurationSeconds) || s.DurationSeconds <= 0 ||
            s.SampleRate is < 8000 or > 192000))
            return Invalid("receipt_source_metadata_invalid");
        if (receipt.Sources.Select(s => s.AudioSha256).Distinct(StringComparer.OrdinalIgnoreCase).Count() != 2 ||
            receipt.Sources.Select(s => s.SourceId).Distinct(StringComparer.Ordinal).Count() != 2)
            return Invalid("receipt_sources_not_independent");
        if (Blank(receipt.LyricRevisionId) || !IsSha256(receipt.LyricSha256) ||
            Blank(receipt.EngineId) || Blank(receipt.ModelId) || Blank(receipt.ModelRevision) ||
            !IsSha256(receipt.ModelSha256) || Blank(receipt.RuntimeId) ||
            !IsSha256(receipt.WorkerSha256) || !IsSha256(receipt.AttestationFingerprint) ||
            !IsSha256(receipt.ChromaProfileFingerprint))
            return Invalid("receipt_engine_or_lyric_provenance_invalid");
        if (receipt.Stages is null || receipt.Stages.Count == 0 ||
            receipt.Stages.Any(s => s is null || Blank(s.StageId) ||
                !Enum.IsDefined(s.Outcome) || s.CompletedAtUtc < s.StartedAtUtc))
            return Invalid("receipt_stage_metadata_invalid");
        if (receipt.ExpectedWords < 0 || receipt.AlignedWords < 0 ||
            receipt.AlignedWords > receipt.ExpectedWords)
            return Invalid("receipt_word_counts_invalid");
        if ((receipt.MedianOnsetErrorSeconds is { } median && (!double.IsFinite(median) || median < 0)) ||
            (receipt.P95OnsetErrorSeconds is { } p95 && (!double.IsFinite(p95) || p95 < 0)) ||
            (receipt.MedianOnsetErrorSeconds is { } m && receipt.P95OnsetErrorSeconds is { } p && p < m))
            return Invalid("receipt_metrics_invalid");
        if (receipt.ResultSha256 is not null && !IsSha256(receipt.ResultSha256))
            return Invalid("receipt_result_hash_invalid");
        if (receipt.Status != SingingAlignmentExecutionStatus.EvaluationComplete &&
            (receipt.MedianOnsetErrorSeconds is not null || receipt.P95OnsetErrorSeconds is not null))
            return Invalid(receipt.Status == SingingAlignmentExecutionStatus.NotMeasured
                ? "not_measured_must_have_null_metrics"
                : "non_complete_status_must_have_null_metrics");
        if (receipt.Status == SingingAlignmentExecutionStatus.EvaluationComplete &&
            (receipt.ResultSha256 is null || receipt.MedianOnsetErrorSeconds is null ||
             receipt.P95OnsetErrorSeconds is null || receipt.ExpectedWords == 0))
            return Invalid("evaluation_complete_requires_ground_truth_metrics");
        return new(true, "receipt_valid_candidate_only");
    }

    private static bool Blank(string? value) => string.IsNullOrWhiteSpace(value);
    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);
    private static SingingAlignmentReceiptValidation Invalid(string reason) => new(false, reason);
}

public enum SingingAlignmentExecutionStatus
{
    NotMeasured = 1,
    Rejected = 2,
    Cancelled = 3,
    CandidateReady = 4,
    EvaluationComplete = 5,
    Failed = 6
}

public enum SingingAlignmentSourceRole
{
    VocalReference = 1,
    InstrumentalPlayback = 2
}

public enum SingingAlignmentStageOutcome
{
    Completed = 1,
    Abstained = 2,
    Rejected = 3,
    Cancelled = 4,
    Failed = 5
}

public sealed record SingingAlignmentSourceReceipt(
    string SourceId, string RecordingId, SingingAlignmentSourceRole Role,
    string AudioSha256, double DurationSeconds, int SampleRate);

public sealed record SingingAlignmentStageReceipt(
    string StageId, DateTimeOffset StartedAtUtc, DateTimeOffset CompletedAtUtc,
    SingingAlignmentStageOutcome Outcome, string ReasonCode, double ElapsedMilliseconds);

public sealed record SingingAlignmentReceiptValidation(bool IsValid, string ReasonCode);
