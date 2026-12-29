using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;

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
    double? DriftMillisecondsPerMinute)
{
    // No denominator means no measurement. Keep CoveragePercent for existing consumers.
    public double? ReferenceCoveragePercent => GroundTruthEventCount == 0 ? null : CoveragePercent;
    public double? CandidateMatchPercent => CandidateEventCount == 0 ? null : MatchedEventCount * 100d / CandidateEventCount;
}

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
    public double? ReferenceCoveragePercent => GroundTruthEventCount == 0 ? null : CoveragePercent;
    public double? CandidateMatchPercent => CandidateEventCount == 0 ? null : MatchedEventCount * 100d / CandidateEventCount;
    public bool DiagnosticOnly => true;
    public bool RequiresHumanReview => true;
    public bool CanApplyAutomatically => false;
    public bool IsAcousticAcceptanceEvidence => false;
    public string CandidateSessionId { get; init; } = "";
    public string CandidateProducerId { get; init; } = "";
    public string CandidateProducerVersion { get; init; } = "";
    public string CandidateMethodId { get; init; } = "";
    public string SourceAudioSha256 { get; init; } = "";
    public string TargetAudioSha256 { get; init; } = "";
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
        AcousticAnchorCandidateProductionResult? candidateProduction,
        VocalInstrumentalGroundTruthLoadResult? groundTruth,
        double sourceMatchToleranceSeconds = DefaultSourceMatchToleranceSeconds,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var recording = groundTruth?.Recording;
        if (groundTruth is null || !groundTruth.IsSuccess || recording is null ||
            groundTruth.Artifacts is null || groundTruth.Errors is null || groundTruth.Errors.Count != 0)
            return Blocked("ground_truth_loader_not_successful", recording);

        if (candidateProduction is null || !candidateProduction.IsComparable || !candidateProduction.NeedsReview ||
            !string.Equals(candidateProduction.ReasonCode,
                "candidate_artifact_requires_external_signature_and_human_review", StringComparison.Ordinal))
            return Blocked("candidate_production_not_reviewable", recording);

        if (string.IsNullOrWhiteSpace(candidateProduction.SessionId) ||
            candidateProduction.SessionId.Length > 128 ||
            !string.Equals(candidateProduction.ProducerId, AcousticAnchorCandidateProducer.ProducerId, StringComparison.Ordinal) ||
            !string.Equals(candidateProduction.ProducerVersion, AcousticAnchorCandidateProducer.ProducerVersion, StringComparison.Ordinal) ||
            !string.Equals(candidateProduction.MethodId, AcousticAnchorCandidateProducer.MethodId, StringComparison.Ordinal))
            return Blocked("candidate_producer_identity_mismatch", recording);

        if (!IsSha256(candidateProduction.SourceAudioSha256) ||
            !IsSha256(candidateProduction.TargetAudioSha256) ||
            !IsSha256(candidateProduction.EvidenceArtifactSha256) ||
            string.IsNullOrWhiteSpace(candidateProduction.EvidenceArtifactJson) ||
            candidateProduction.EvidenceArtifactJson.Length > 16 * 1024 * 1024)
            return Blocked("candidate_production_artifact_metadata_invalid", recording);

        if (!string.Equals(candidateProduction.SourceAudioSha256, recording.VocalAudioSha256, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(candidateProduction.TargetAudioSha256, recording.InstrumentalAudioSha256, StringComparison.OrdinalIgnoreCase))
            return Blocked("candidate_audio_hashes_do_not_match_ground_truth", recording);

        var actualArtifactHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(candidateProduction.EvidenceArtifactJson))).ToLowerInvariant();
        if (!string.Equals(actualArtifactHash, candidateProduction.EvidenceArtifactSha256, StringComparison.OrdinalIgnoreCase))
            return Blocked("candidate_artifact_hash_mismatch", recording);

        if (candidateProduction.Candidates is null ||
            candidateProduction.Candidates.Count == 0 ||
            candidateProduction.Candidates.Count > MaximumCandidateCount)
            return Blocked("candidate_event_count_invalid", recording);
        for (var index = 0; index < candidateProduction.Candidates.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (candidateProduction.Candidates[index] is null)
                return Blocked("candidate_event_missing", recording);
        }

        var artifactJsonError = ValidateCandidateProductionArtifact(candidateProduction, cancellationToken);
        if (artifactJsonError is not null)
            return Blocked(artifactJsonError, recording);

        for (var index = 0; index < candidateProduction.Candidates.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!string.Equals(candidateProduction.Candidates[index].FingerprintSha256,
                    candidateProduction.EvidenceArtifactSha256, StringComparison.OrdinalIgnoreCase))
                return Blocked("candidate_event_artifact_hash_mismatch", recording);
        }

        var report = Evaluate(candidateProduction.Candidates, groundTruth,
            sourceMatchToleranceSeconds, cancellationToken);
        if (!report.IsComparable) return report;
        return report with
        {
            CandidateSessionId = candidateProduction.SessionId,
            CandidateProducerId = candidateProduction.ProducerId,
            CandidateProducerVersion = candidateProduction.ProducerVersion,
            CandidateMethodId = candidateProduction.MethodId,
            SourceAudioSha256 = candidateProduction.SourceAudioSha256,
            TargetAudioSha256 = candidateProduction.TargetAudioSha256
        };
    }

    private static string? ValidateCandidateProductionArtifact(
        AcousticAnchorCandidateProductionResult production, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var document = JsonDocument.Parse(
                production.EvidenceArtifactJson,
                new JsonDocumentOptions { MaxDepth = 32 });
            cancellationToken.ThrowIfCancellationRequested();
            var root = document.RootElement;
            if (AcousticAnchorEvidenceArtifactValidator.ContainsDuplicateJsonMembers(root, cancellationToken))
                return "candidate_artifact_duplicate_json_member";
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("SchemaVersion", out var schemaVersion) ||
                !schemaVersion.TryGetInt32(out var version) || version != 1 ||
                !JsonStringEquals(root, "SessionId", production.SessionId) ||
                !JsonStringEquals(root, "ProducerId", production.ProducerId) ||
                !JsonStringEquals(root, "ProducerVersion", production.ProducerVersion) ||
                !JsonStringEquals(root, "MethodId", production.MethodId) ||
                !JsonStringEquals(root, "SourceAudioSha256", production.SourceAudioSha256, StringComparison.OrdinalIgnoreCase) ||
                !JsonStringEquals(root, "TargetAudioSha256", production.TargetAudioSha256, StringComparison.OrdinalIgnoreCase) ||
                !root.TryGetProperty("Candidates", out var events) ||
                events.ValueKind != JsonValueKind.Array ||
                events.GetArrayLength() != production.Candidates.Count)
                return "candidate_artifact_json_mismatch";

            var index = 0;
            foreach (var item in events.EnumerateArray())
            {
                var candidate = production.Candidates[index++];
                if (item.ValueKind != JsonValueKind.Object ||
                    !JsonStringEquals(item, "SourceEventId", candidate.SourceEventId) ||
                    !JsonStringEquals(item, "TargetEventId", candidate.TargetEventId) ||
                    !JsonNumberEquals(item, "SourceTimeSeconds", candidate.SourceTimeSeconds) ||
                    !JsonNumberEquals(item, "TargetTimeSeconds", candidate.TargetTimeSeconds) ||
                    !JsonNumberEquals(item, "FeatureSimilarity", candidate.FeatureSimilarity) ||
                    !JsonNumberEquals(item, "AmbiguityMargin", candidate.AmbiguityMargin) ||
                    !JsonStringEquals(item, "FeatureFingerprintSha256", candidate.FeatureFingerprintSha256, StringComparison.OrdinalIgnoreCase) ||
                    !JsonStringEquals(item, "SectionId", candidate.SectionId) ||
                    !JsonStringEquals(item, "OccurrenceId", candidate.OccurrenceId))
                    return "candidate_artifact_json_mismatch";
            }
            return null;
        }
        catch (JsonException)
        {
            return "candidate_artifact_json_invalid";
        }
    }

    private static bool JsonStringEquals(
        JsonElement element, string propertyName, string expected,
        StringComparison comparison = StringComparison.Ordinal) =>
        element.TryGetProperty(propertyName, out var value) &&
        value.ValueKind == JsonValueKind.String &&
        string.Equals(value.GetString(), expected, comparison);

    private static bool JsonNumberEquals(JsonElement element, string propertyName, double expected) =>
        element.TryGetProperty(propertyName, out var value) &&
        value.ValueKind == JsonValueKind.Number &&
        value.TryGetDouble(out var actual) &&
        actual.Equals(expected);

    public static VocalInstrumentalTransferEvaluationReport Evaluate(
        IReadOnlyList<AcousticAnchorCandidateEvent>? candidates,
        VocalInstrumentalGroundTruthLoadResult? groundTruth,
        double sourceMatchToleranceSeconds = DefaultSourceMatchToleranceSeconds,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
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
            candidates, groundTruth.VocalDurationSeconds, groundTruth.InstrumentalDurationSeconds,
            cancellationToken);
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

        cancellationToken.ThrowIfCancellationRequested();
        var keys = groundTruthGroups.Keys.Union(candidateGroups.Keys)
            .OrderBy(key => key.SectionId, StringComparer.Ordinal)
            .ThenBy(key => key.OccurrenceId, StringComparer.Ordinal)
            .ToArray();
        var allMatches = new List<VocalInstrumentalTransferMatchedEvent>();
        var occurrenceMetrics = new List<VocalInstrumentalTransferOccurrenceMetrics>();

        foreach (var key in keys)
        {
            cancellationToken.ThrowIfCancellationRequested();
            groundTruthGroups.TryGetValue(key, out var expected);
            candidateGroups.TryGetValue(key, out var observed);
            expected ??= Array.Empty<VocalInstrumentalGroundTruthEventPair>();
            observed ??= Array.Empty<AcousticAnchorCandidateEvent>();

            var occurrenceMatches = MatchOccurrenceEvents(
                key, expected, observed, sourceMatchToleranceSeconds, cancellationToken);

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

    private static List<VocalInstrumentalTransferMatchedEvent> MatchOccurrenceEvents(
        OccurrenceKey key,
        IReadOnlyList<VocalInstrumentalGroundTruthEventPair> expected,
        IReadOnlyList<AcousticAnchorCandidateEvent> observed,
        double sourceMatchToleranceSeconds,
        CancellationToken cancellationToken)
    {
        // Both inputs are already sorted by source time. A nearest-first greedy choice can
        // consume a candidate needed by the next event and undercount valid one-to-one matches.
        // Dynamic programming selects maximum cardinality first, then minimum total source-time
        // error. The decision matrix is bounded by MaximumAnchorCount (5,000 x 5,000 bytes).
        var expectedCount = expected.Count;
        var candidateCount = observed.Count;
        if (expectedCount == 0 || candidateCount == 0)
            return new List<VocalInstrumentalTransferMatchedEvent>();

        var width = candidateCount + 1;
        var directions = new byte[checked((expectedCount + 1) * width)];
        var previousCounts = new int[width];
        var currentCounts = new int[width];
        var previousCosts = new double[width];
        var currentCosts = new double[width];

        for (var expectedIndex = 1; expectedIndex <= expectedCount; expectedIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            currentCounts[0] = 0;
            currentCosts[0] = 0;
            directions[expectedIndex * width] = 1;
            // Allow one representable step for subtraction noise, capped at one nanosecond.
            var upperTime = expected[expectedIndex - 1].SourceTimeSeconds + sourceMatchToleranceSeconds;
            var inclusiveTolerance = sourceMatchToleranceSeconds +
                Math.Min(1e-9, Math.BitIncrement(upperTime) - upperTime);

            for (var candidateIndex = 1; candidateIndex <= candidateCount; candidateIndex++)
            {
                if ((candidateIndex & 0xFF) == 0)
                    cancellationToken.ThrowIfCancellationRequested();
                var bestCount = previousCounts[candidateIndex];
                var bestCost = previousCosts[candidateIndex];
                byte bestDirection = 1;

                var skipCandidateCount = currentCounts[candidateIndex - 1];
                var skipCandidateCost = currentCosts[candidateIndex - 1];
                if (IsBetterMatchScore(skipCandidateCount, skipCandidateCost, bestCount, bestCost))
                {
                    bestCount = skipCandidateCount;
                    bestCost = skipCandidateCost;
                    bestDirection = 2;
                }

                var delta = Math.Abs(
                    observed[candidateIndex - 1].SourceTimeSeconds -
                    expected[expectedIndex - 1].SourceTimeSeconds);
                if (delta <= inclusiveTolerance)
                {
                    var matchedCount = previousCounts[candidateIndex - 1] + 1;
                    var matchedCost = previousCosts[candidateIndex - 1] + delta;
                    if (IsBetterMatchScore(matchedCount, matchedCost, bestCount, bestCost) ||
                        IsEquivalentMatchScore(matchedCount, matchedCost, bestCount, bestCost))
                    {
                        bestCount = matchedCount;
                        bestCost = matchedCost;
                        bestDirection = 3;
                    }
                }

                currentCounts[candidateIndex] = bestCount;
                currentCosts[candidateIndex] = bestCost;
                directions[expectedIndex * width + candidateIndex] = bestDirection;
            }

            (previousCounts, currentCounts) = (currentCounts, previousCounts);
            (previousCosts, currentCosts) = (currentCosts, previousCosts);
        }

        var matches = new List<VocalInstrumentalTransferMatchedEvent>(previousCounts[candidateCount]);
        var i = expectedCount;
        var j = candidateCount;
        while (i > 0 && j > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            switch (directions[i * width + j])
            {
                case 1:
                    i--;
                    break;
                case 2:
                    j--;
                    break;
                case 3:
                {
                    var expectedEvent = expected[i - 1];
                    var candidate = observed[j - 1];
                    var sourceDelta = Math.Abs(candidate.SourceTimeSeconds - expectedEvent.SourceTimeSeconds);
                    matches.Add(new VocalInstrumentalTransferMatchedEvent(
                        key.SectionId,
                        key.OccurrenceId,
                        expectedEvent.SourceEventId,
                        expectedEvent.TargetEventId,
                        candidate.SourceEventId,
                        candidate.TargetEventId,
                        sourceDelta * 1000d,
                        (candidate.TargetTimeSeconds - expectedEvent.TargetTimeSeconds) * 1000d,
                        expectedEvent.SourceTimeSeconds));
                    i--;
                    j--;
                    break;
                }
                default:
                    i = 0;
                    j = 0;
                    break;
            }
        }

        matches.Reverse();
        return matches;
    }

    private static bool IsBetterMatchScore(int count, double cost, int bestCount, double bestCost) =>
        count > bestCount || (count == bestCount && cost < bestCost - 1e-9);

    private static bool IsEquivalentMatchScore(int count, double cost, int bestCount, double bestCost) =>
        count == bestCount && Math.Abs(cost - bestCost) <= 1e-9;

    private static string? ValidateCandidates(
        IReadOnlyList<AcousticAnchorCandidateEvent> candidates,
        double sourceDurationSeconds,
        double targetDurationSeconds,
        CancellationToken cancellationToken)
    {
        var sourceIds = new HashSet<string>(StringComparer.Ordinal);
        var targetIds = new HashSet<string>(StringComparer.Ordinal);
        string? artifactHash = null;
        foreach (var item in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (item is null) return "candidate_event_missing";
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

        // These anchors describe a single vocal-to-instrumental map, not parallel vocal layers.
        // Validate the entire timeline before matching individual occurrences: a per-group
        // check alone accepts crossed or duplicate timestamps at occurrence boundaries.
        cancellationToken.ThrowIfCancellationRequested();
        var ordered = candidates.OrderBy(item => item.SourceTimeSeconds).ToArray();
        for (var index = 1; index < ordered.Length; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (ordered[index].SourceTimeSeconds - ordered[index - 1].SourceTimeSeconds < 0.001 ||
                ordered[index].TargetTimeSeconds - ordered[index - 1].TargetTimeSeconds < 0.001)
                return "candidate_event_order_not_monotonic";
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
