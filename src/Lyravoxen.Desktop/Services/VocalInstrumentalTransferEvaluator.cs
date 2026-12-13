using System.Security.Cryptography;

namespace Lyravoxen.Services;

public sealed record VocalInstrumentalTransferMatchedEvent(
    string SectionId,
    string OccurrenceId,
    string GroundTruthSourceEventId,
    string GroundTruthTargetEventId,
    string CandidateSourceEventId,
    string CandidateTargetEventId,
    double SourceMatchDeltaMilliseconds,
    double SignedTargetErrorMilliseconds,
    double SourceTimeSeconds);

public sealed record VocalInstrumentalTransferOccurrenceMetrics(
    string SectionId,
    string OccurrenceId,
    int GroundTruthEventCount,
    int CandidateEventCount,
    int MatchedEventCount,
    int OmissionCount,
    int ExtraCount,
    double CoveragePercent,
    double? MedianAbsoluteTargetErrorMilliseconds,
    double? P95AbsoluteTargetErrorMilliseconds,
    double? MaximumAbsoluteTargetErrorMilliseconds,
    double? DriftMillisecondsPerMinute);

public sealed record VocalInstrumentalTransferEvaluationReport(
    bool IsComparable,
    string ReasonCode,
    string RecordingId,
    string SongIdentity,
    double SourceMatchToleranceSeconds,
    string AdjudicatedGroundTruthSha256,
    string CandidateArtifactSha256,
    int GroundTruthEventCount,
    int CandidateEventCount,
    int MatchedEventCount,
    int OmissionCount,
    int ExtraCount,
    double CoveragePercent,
    double? MedianAbsoluteTargetErrorMilliseconds,
    double? P95AbsoluteTargetErrorMilliseconds,
    double? MaximumAbsoluteTargetErrorMilliseconds,
    double? DriftMillisecondsPerMinute,
    IReadOnlyList<VocalInstrumentalTransferOccurrenceMetrics> Occurrences,
    IReadOnlyList<VocalInstrumentalTransferMatchedEvent> Matches,
    IReadOnlyList<string> ValidationErrors)
{
    public bool DiagnosticOnly => true;
    public bool RequiresHumanReview => true;
    public bool CanApplyAutomatically => false;
    public bool IsAcousticAcceptanceEvidence => false;
}

/// <summary>
/// Compares unsigned acoustic candidate events with the adjudicated event map already
/// validated by VocalInstrumentalGroundTruthLoader. Matching is one-to-one by occurrence
/// and source-time proximity. This service is diagnostic only: it never signs evidence,
/// calls the mapper, creates WordCue values, or promotes a timeline.
/// </summary>
public static class VocalInstrumentalTransferEvaluator
{
    public const double DefaultSourceMatchToleranceSeconds = 0.20;
    public const double MaximumSourceMatchToleranceSeconds = 5.0;
    public const int MaximumCandidateCount = VocalToInstrumentalAnchorMapper.MaximumAnchorCount;

    public static VocalInstrumentalTransferEvaluationReport Evaluate(
        IReadOnlyList<AcousticAnchorCandidateEvent>? candidates,
        VocalInstrumentalGroundTruthLoadResult? groundTruth,
        double sourceMatchToleranceSeconds = DefaultSourceMatchToleranceSeconds)
    {
        if (groundTruth is null || !groundTruth.IsSuccess || groundTruth.Recording is null ||
            groundTruth.Artifacts is null || groundTruth.Errors is null || groundTruth.Errors.Count != 0)
            return Blocked("ground_truth_loader_not_successful");

        var recording = groundTruth.Recording;
        if (!double.IsFinite(groundTruth.VocalDurationSeconds) || groundTruth.VocalDurationSeconds <= 0 ||
            !double.IsFinite(groundTruth.InstrumentalDurationSeconds) || groundTruth.InstrumentalDurationSeconds <= 0)
            return Blocked("ground_truth_audio_duration_invalid", recording);

        if (!double.IsFinite(sourceMatchToleranceSeconds) ||
            sourceMatchToleranceSeconds < 0.001 ||
            sourceMatchToleranceSeconds > MaximumSourceMatchToleranceSeconds)
            return Blocked("source_match_tolerance_invalid", recording);

        var validation = VocalInstrumentalGroundTruthContract.Validate(
            recording, groundTruth.Artifacts,
            groundTruth.VocalDurationSeconds, groundTruth.InstrumentalDurationSeconds);
        if (!validation.IsValid)
            return Blocked("ground_truth_contract_invalid", recording, validation.Errors);

        var adjudicated = groundTruth.Artifacts
            .Where(item => item?.Annotation is { IsAdjudicated: true })
            .ToArray();
        if (adjudicated.Length != 1)
            return Blocked("adjudicated_ground_truth_missing_or_ambiguous", recording);

        var annotation = adjudicated[0].Annotation;
        if (candidates is null || candidates.Count > MaximumCandidateCount)
            return Blocked("candidate_event_count_invalid", recording);

        var candidateError = ValidateCandidates(
            candidates, groundTruth.VocalDurationSeconds, groundTruth.InstrumentalDurationSeconds);
        if (candidateError is not null)
            return Blocked(candidateError, recording);

        var candidateArtifactHash = candidates.Count == 0 ? "" : candidates[0].FingerprintSha256;
        var groundTruthHash = adjudicated[0].Sha256;
        var groundTruthGroups = annotation.EventPairs
            .GroupBy(item => new OccurrenceKey(item.SectionId, item.OccurrenceId))
            .ToDictionary(group => group.Key, group => group.OrderBy(item => item.SourceTimeSeconds).ToArray());
        var candidateGroups = candidates
            .GroupBy(item => new OccurrenceKey(item.SectionId, item.OccurrenceId))
            .ToDictionary(group => group.Key, group => group
                .OrderBy(item => item.SourceTimeSeconds)
                .ThenBy(item => item.SourceEventId, StringComparer.Ordinal)
                .ToArray());

        var keys = groundTruthGroups.Keys.Union(candidateGroups.Keys)
            .OrderBy(key => key.SectionId, StringComparer.Ordinal)
            .ThenBy(key => key.OccurrenceId, StringComparer.Ordinal)
            .ToArray();
        var allMatches = new List<VocalInstrumentalTransferMatchedEvent>();
        var occurrenceMetrics = new List<VocalInstrumentalTransferOccurrenceMetrics>();

        foreach (var key in keys)
        {
            groundTruthGroups.TryGetValue(key, out var expected);
            candidateGroups.TryGetValue(key, out var observed);
            expected ??= Array.Empty<VocalInstrumentalGroundTruthEventPair>();
            observed ??= Array.Empty<AcousticAnchorCandidateEvent>();

            var used = new bool[observed.Length];
            var occurrenceMatches = new List<VocalInstrumentalTransferMatchedEvent>();
            foreach (var expectedEvent in expected)
            {
                var bestIndex = -1;
                var bestDelta = double.PositiveInfinity;
                for (var index = 0; index < observed.Length; index++)
                {
                    if (used[index]) continue;
                    var delta = Math.Abs(observed[index].SourceTimeSeconds - expectedEvent.SourceTimeSeconds);
                    if (delta > sourceMatchToleranceSeconds) continue;
                    if (delta < bestDelta)
                    {
                        bestDelta = delta;
                        bestIndex = index;
                    }
                }

                if (bestIndex < 0) continue;
                used[bestIndex] = true;
                var candidate = observed[bestIndex];
                occurrenceMatches.Add(new VocalInstrumentalTransferMatchedEvent(
                    key.SectionId,
                    key.OccurrenceId,
                    expectedEvent.SourceEventId,
                    expectedEvent.TargetEventId,
                    candidate.SourceEventId,
                    candidate.TargetEventId,
                    bestDelta * 1000d,
                    (candidate.TargetTimeSeconds - expectedEvent.TargetTimeSeconds) * 1000d,
                    expectedEvent.SourceTimeSeconds));
            }

            allMatches.AddRange(occurrenceMatches);
            var metrics = CalculateMetrics(occurrenceMatches);
            var expectedCount = expected.Length;
            var candidateCount = observed.Length;
            occurrenceMetrics.Add(new VocalInstrumentalTransferOccurrenceMetrics(
                key.SectionId,
                key.OccurrenceId,
                expectedCount,
                candidateCount,
                occurrenceMatches.Count,
                expectedCount - occurrenceMatches.Count,
                candidateCount - occurrenceMatches.Count,
                expectedCount == 0 ? 0 : occurrenceMatches.Count * 100d / expectedCount,
                metrics.Median,
                metrics.P95,
                metrics.Maximum,
                metrics.Drift));
        }

        allMatches.Sort((left, right) => left.SourceTimeSeconds.CompareTo(right.SourceTimeSeconds));
        var aggregate = CalculateMetrics(allMatches);
        var groundTruthCount = annotation.EventPairs.Count;
        var matchedCount = allMatches.Count;
        return new VocalInstrumentalTransferEvaluationReport(
            true,
            "diagnostic_only_no_promotion",
            recording.RecordingId,
            recording.SongIdentity,
            sourceMatchToleranceSeconds,
            groundTruthHash,
            candidateArtifactHash,
            groundTruthCount,
            candidates.Count,
            matchedCount,
            groundTruthCount - matchedCount,
            candidates.Count - matchedCount,
            groundTruthCount == 0 ? 0 : matchedCount * 100d / groundTruthCount,
            aggregate.Median,
            aggregate.P95,
            aggregate.Maximum,
            aggregate.Drift,
            occurrenceMetrics,
            allMatches,
            Array.Empty<string>());
    }

    private static string? ValidateCandidates(
        IReadOnlyList<AcousticAnchorCandidateEvent> candidates,
        double sourceDurationSeconds,
        double targetDurationSeconds)
    {
        if (candidates.Any(item => item is null))
            return "candidate_event_missing";

        var sourceIds = new HashSet<string>(StringComparer.Ordinal);
        var targetIds = new HashSet<string>(StringComparer.Ordinal);
        string? artifactHash = null;
        foreach (var item in candidates)
        {
            if (string.IsNullOrWhiteSpace(item.SourceEventId) ||
                string.IsNullOrWhiteSpace(item.TargetEventId) ||
                !sourceIds.Add(item.SourceEventId) ||
                !targetIds.Add(item.TargetEventId))
                return "candidate_event_identity_missing_or_duplicate";
            if (string.IsNullOrWhiteSpace(item.SectionId) || string.IsNullOrWhiteSpace(item.OccurrenceId))
                return "candidate_occurrence_identity_missing";
            if (!double.IsFinite(item.SourceTimeSeconds) || !double.IsFinite(item.TargetTimeSeconds) ||
                item.SourceTimeSeconds < 0 || item.TargetTimeSeconds < 0 ||
                item.SourceTimeSeconds > sourceDurationSeconds || item.TargetTimeSeconds > targetDurationSeconds)
                return "candidate_event_time_outside_audio";
            if (!double.IsFinite(item.FeatureSimilarity) || item.FeatureSimilarity is < 0 or > 1 ||
                !double.IsFinite(item.AmbiguityMargin) || item.AmbiguityMargin is < 0 or > 1)
                return "candidate_feature_metric_invalid";
            if (!IsSha256(item.FingerprintSha256) || !IsSha256(item.FeatureFingerprintSha256))
                return "candidate_fingerprint_invalid";
            if (artifactHash is null) artifactHash = item.FingerprintSha256;
            else if (!string.Equals(artifactHash, item.FingerprintSha256, StringComparison.OrdinalIgnoreCase))
                return "candidate_artifact_identity_mismatch";
        }

        foreach (var group in candidates.GroupBy(item => new OccurrenceKey(item.SectionId, item.OccurrenceId)))
        {
            var ordered = group.OrderBy(item => item.SourceTimeSeconds).ToArray();
            for (var index = 1; index < ordered.Length; index++)
            {
                if (ordered[index].SourceTimeSeconds - ordered[index - 1].SourceTimeSeconds < 0.001 ||
                    ordered[index].TargetTimeSeconds - ordered[index - 1].TargetTimeSeconds < 0.001)
                    return "candidate_event_order_not_monotonic";
            }
        }

        return null;
    }

    private static (double? Median, double? P95, double? Maximum, double? Drift) CalculateMetrics(
        IReadOnlyList<VocalInstrumentalTransferMatchedEvent> matches)
    {
        if (matches.Count == 0) return (null, null, null, null);
        var errors = matches.Select(item => Math.Abs(item.SignedTargetErrorMilliseconds))
            .OrderBy(value => value).ToArray();
        var median = errors.Length % 2 == 0
            ? (errors[(errors.Length / 2) - 1] + errors[errors.Length / 2]) / 2d
            : errors[errors.Length / 2];
        var p95Index = Math.Clamp((int)Math.Ceiling(errors.Length * 0.95d) - 1, 0, errors.Length - 1);
        var ordered = matches.OrderBy(item => item.SourceTimeSeconds).ToArray();
        var span = ordered[^1].SourceTimeSeconds - ordered[0].SourceTimeSeconds;
        double? drift = span < 0.001
            ? null
            : (ordered[^1].SignedTargetErrorMilliseconds - ordered[0].SignedTargetErrorMilliseconds) * 60d / span;
        return (median, errors[p95Index], errors[^1], drift);
    }

    private static VocalInstrumentalTransferEvaluationReport Blocked(
        string reason,
        AuthorizedSingingCorpusEntry? recording = null,
        IReadOnlyList<string>? errors = null) =>
        new(false, reason, recording?.RecordingId ?? "", recording?.SongIdentity ?? "",
            0, "", "", 0, 0, 0, 0, 0, 0, null, null, null, null,
            Array.Empty<VocalInstrumentalTransferOccurrenceMetrics>(),
            Array.Empty<VocalInstrumentalTransferMatchedEvent>(),
            errors ?? new[] { reason });

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);

    private readonly record struct OccurrenceKey(string SectionId, string OccurrenceId);
}
