using Lyravoxen.Models;

namespace Lyravoxen.Services;

public enum VocalToInstrumentalTransferStatus { MappedForReview, Blocked }

/// <summary>
/// Verifiable provenance asserted by an evidence producer for one matched event.
/// The session fields must be identical across all anchors; the artifact hash is per event.
/// </summary>
public sealed record AcousticAnchorPairEvidence(
    string SessionId,
    string ProducerId,
    string ProducerVersion,
    string MethodId,
    string SourceAudioSha256,
    string TargetAudioSha256,
    string EvidenceArtifactSha256,
    int SchemaVersion = 2,
    string KeyId = "",
    DateTimeOffset IssuedAtUtc = default,
    DateTimeOffset ExpiresAtUtc = default,
    string SignatureBase64 = "",
    string SourceEventId = "",
    string TargetEventId = "",
    double SourceTimeSeconds = double.NaN,
    double TargetTimeSeconds = double.NaN,
    double FeatureSimilarity = double.NaN,
    double AmbiguityMargin = double.NaN,
    string FingerprintSha256 = "",
    string SectionId = "",
    string OccurrenceId = "");

public interface IAcousticAnchorPairEvidenceTrustProvider
{
    bool IsTrusted(AcousticAnchorPairEvidence evidence);
}

/// <summary>
/// Legacy IndependentlyExtracted is retained for source compatibility only and is never
/// accepted as proof. Evidence must be supplied and accepted by a trusted provider.
/// </summary>
public sealed record AcousticAnchorPair(
    string SourceEventId,
    string TargetEventId,
    double SourceTimeSeconds,
    double TargetTimeSeconds,
    double FeatureSimilarity,
    double AmbiguityMargin,
    string FingerprintSha256,
    bool IndependentlyExtracted,
    AcousticAnchorPairEvidence? Evidence = null,
    string SectionId = "",
    string OccurrenceId = "");

public sealed record VocalToInstrumentalTransferReport(
    VocalToInstrumentalTransferStatus Status,
    IReadOnlyList<WordCue> MappedCues,
    int AcceptedAnchorCount,
    double MinimumLocalScale,
    double MaximumLocalScale,
    IReadOnlyList<string> Issues)
{
    public bool RequiresHumanReview => true;
    public bool CanApplyAutomatically => false;
}

/// <summary>
/// Maps a vocal reference timeline onto an instrumental playback timeline using only
/// independently extracted acoustic anchor pairs with trusted, same-session provenance.
/// It never estimates anchors from lyrics, copies raw timestamps, extrapolates outside the
/// anchor span, or applies cues to playback.
/// </summary>
public static class VocalToInstrumentalAnchorMapper
{
    public const int MinimumAnchorCount = 3;
    public const int MinimumAnchorsPerOccurrence = 2;
    public const int MaximumAnchorCount = 5000;
    public const int MaximumCueCount = 10000;

    /// <summary>
    /// Compatibility overload. Without an external trust provider the mapper abstains.
    /// The legacy IndependentlyExtracted flag is deliberately not treated as evidence.
    /// </summary>
    public static VocalToInstrumentalTransferReport Map(
        IReadOnlyList<WordCue> vocalCues,
        IReadOnlyList<AcousticAnchorPair> anchors,
        double sourceDurationSeconds,
        double targetDurationSeconds,
        double minimumFeatureSimilarity = 0.85,
        double minimumAmbiguityMargin = 0.10,
        double minimumLocalScale = 0.50,
        double maximumLocalScale = 2.00) =>
        Map(vocalCues, anchors, sourceDurationSeconds, targetDurationSeconds, null,
            minimumFeatureSimilarity, minimumAmbiguityMargin, minimumLocalScale, maximumLocalScale);

    public static VocalToInstrumentalTransferReport Map(
        IReadOnlyList<WordCue> vocalCues,
        IReadOnlyList<AcousticAnchorPair> anchors,
        double sourceDurationSeconds,
        double targetDurationSeconds,
        IAcousticAnchorPairEvidenceTrustProvider? evidenceTrustProvider,
        double minimumFeatureSimilarity = 0.85,
        double minimumAmbiguityMargin = 0.10,
        double minimumLocalScale = 0.50,
        double maximumLocalScale = 2.00)
    {
        ArgumentNullException.ThrowIfNull(vocalCues);
        ArgumentNullException.ThrowIfNull(anchors);
        var issues = new List<string>();
        if (!double.IsFinite(sourceDurationSeconds) || sourceDurationSeconds <= 0 ||
            !double.IsFinite(targetDurationSeconds) || targetDurationSeconds <= 0)
            issues.Add("audio_duration_invalid");
        if (!double.IsFinite(minimumFeatureSimilarity) || minimumFeatureSimilarity is < 0.5 or > 1 ||
            !double.IsFinite(minimumAmbiguityMargin) || minimumAmbiguityMargin is < 0 or > 1 ||
            !double.IsFinite(minimumLocalScale) || !double.IsFinite(maximumLocalScale) ||
            minimumLocalScale <= 0 || maximumLocalScale < minimumLocalScale)
            issues.Add("mapping_thresholds_invalid");
        if (vocalCues.Count == 0 || vocalCues.Count > MaximumCueCount ||
            !WordCueTimelineValidator.IsValid(vocalCues))
            issues.Add("vocal_timeline_invalid");
        if (anchors.Count < MinimumAnchorCount || anchors.Count > MaximumAnchorCount)
            issues.Add("insufficient_or_excessive_acoustic_anchors");

        if (evidenceTrustProvider is null)
            issues.Add("acoustic_anchor_evidence_trust_provider_required");

        var sourceIds = new HashSet<string>(StringComparer.Ordinal);
        var targetIds = new HashSet<string>(StringComparer.Ordinal);
        AcousticAnchorPairEvidence? session = null;
        foreach (var anchor in anchors)
        {
            if (anchor is null || string.IsNullOrWhiteSpace(anchor.SourceEventId) ||
                string.IsNullOrWhiteSpace(anchor.TargetEventId) ||
                !sourceIds.Add(anchor.SourceEventId) || !targetIds.Add(anchor.TargetEventId))
                issues.Add("anchor_event_identity_missing_or_duplicate");
            if (anchor is null || string.IsNullOrWhiteSpace(anchor.SectionId) ||
                string.IsNullOrWhiteSpace(anchor.OccurrenceId))
                issues.Add("anchor_occurrence_identity_missing");
            if (anchor is null || !double.IsFinite(anchor.SourceTimeSeconds) ||
                !double.IsFinite(anchor.TargetTimeSeconds) || anchor.SourceTimeSeconds < 0 ||
                anchor.TargetTimeSeconds < 0 || anchor.SourceTimeSeconds > sourceDurationSeconds ||
                anchor.TargetTimeSeconds > targetDurationSeconds)
                issues.Add("anchor_time_outside_audio");
            if (anchor is null || !double.IsFinite(anchor.FeatureSimilarity) ||
                anchor.FeatureSimilarity < minimumFeatureSimilarity ||
                !double.IsFinite(anchor.AmbiguityMargin) || anchor.AmbiguityMargin < minimumAmbiguityMargin)
                issues.Add("anchor_match_is_weak_or_ambiguous");

            var evidence = anchor?.Evidence;
            if (anchor is null || !HasCompleteEvidence(evidence) ||
                !AcousticAnchorEvidenceArtifactValidator.IsSha256(anchor.FingerprintSha256) ||
                !string.Equals(anchor.FingerprintSha256, evidence!.FingerprintSha256,
                    StringComparison.OrdinalIgnoreCase))
            {
                issues.Add("anchor_lacks_independent_acoustic_provenance");
                continue;
            }

            if (!EvidenceMatchesAnchor(evidence!, anchor))
                issues.Add("anchor_fields_do_not_match_signed_evidence");

            if (session is null)
                session = evidence;
            else if (!SameEvidenceSession(session, evidence!))
                issues.Add("anchor_evidence_session_mismatch");

            try
            {
                if (evidenceTrustProvider is not null && !evidenceTrustProvider.IsTrusted(evidence!))
                    issues.Add("anchor_evidence_untrusted_or_incomplete");
            }
            catch (Exception)
            {
                issues.Add("anchor_evidence_trust_provider_failed");
            }
        }

        if (issues.Count > 0) return Blocked(anchors.Count, issues);

        var ordered = anchors.OrderBy(anchor => anchor.SourceTimeSeconds).ToArray();
        var completedOccurrences = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 1; i < ordered.Length; i++)
        {
            var previous = ordered[i - 1];
            var current = ordered[i];
            if (string.Equals(previous.OccurrenceId, current.OccurrenceId, StringComparison.Ordinal))
            {
                if (!string.Equals(previous.SectionId, current.SectionId, StringComparison.Ordinal))
                    issues.Add("anchor_occurrence_section_identity_conflict");
            }
            else
            {
                completedOccurrences.Add(previous.OccurrenceId);
                if (completedOccurrences.Contains(current.OccurrenceId))
                    issues.Add("anchor_occurrence_reappears_after_later_occurrence");
            }
        }
        if (issues.Count > 0) return Blocked(ordered.Length, issues);

        var occurrenceGroups = ordered
            .GroupBy(anchor => (anchor.SectionId, anchor.OccurrenceId))
            .ToDictionary(group => group.Key, group => group.ToArray());
        if (occurrenceGroups.Values.Any(group => group.Length < MinimumAnchorsPerOccurrence))
            return Blocked(ordered.Length, new[] { "occurrence_anchor_coverage_insufficient" });

        var scales = new List<double>(ordered.Length - occurrenceGroups.Count);
        for (var i = 1; i < ordered.Length; i++)
        {
            var previous = ordered[i - 1];
            var current = ordered[i];
            var sourceDelta = current.SourceTimeSeconds - previous.SourceTimeSeconds;
            var targetDelta = current.TargetTimeSeconds - previous.TargetTimeSeconds;
            if (sourceDelta < 0.05 || targetDelta < 0.05)
            {
                issues.Add("anchor_order_not_strictly_monotonic");
                continue;
            }

            // Local tempo is meaningful only within one occurrence, never across a section boundary.
            if (!string.Equals(previous.OccurrenceId, current.OccurrenceId, StringComparison.Ordinal))
                continue;
            var scale = targetDelta / sourceDelta;
            scales.Add(scale);
            if (!double.IsFinite(scale) || scale < minimumLocalScale || scale > maximumLocalScale)
                issues.Add("local_time_scale_out_of_bounds");
        }
        if (issues.Count > 0 || scales.Count == 0)
            return Blocked(ordered.Length, issues.Count > 0 ? issues : new[] { "occurrence_anchor_coverage_insufficient" });

        var mapped = new List<WordCue>(vocalCues.Count);
        foreach (var cue in vocalCues)
        {
            if (string.IsNullOrWhiteSpace(cue.SectionId) || string.IsNullOrWhiteSpace(cue.OccurrenceId))
                return Blocked(ordered.Length, new[] { "cue_occurrence_identity_missing" });
            if (!occurrenceGroups.TryGetValue((cue.SectionId, cue.OccurrenceId), out var cueAnchors))
                return Blocked(ordered.Length, new[] { "cue_occurrence_anchor_missing" });
            if (cue.StartSeconds < cueAnchors[0].SourceTimeSeconds ||
                cue.EndSeconds > cueAnchors[^1].SourceTimeSeconds)
                return Blocked(ordered.Length, new[] { "cue_outside_anchor_span_extrapolation_forbidden" });

            var start = MapTime(cue.StartSeconds, cueAnchors);
            var end = MapTime(cue.EndSeconds, cueAnchors);
            if (start is null || end is null || end <= start)
                return Blocked(ordered.Length, new[] { "mapped_interval_invalid" });
            mapped.Add(new WordCue
            {
                StartSeconds = start.Value,
                EndSeconds = end.Value,
                Text = cue.Text,
                Confidence = cue.Confidence,
                AlignmentScore = cue.AlignmentScore,
                SectionId = cue.SectionId,
                OccurrenceId = cue.OccurrenceId,
                Layer = cue.Layer
            });
        }

        if (!WordCueTimelineValidator.IsValid(mapped) ||
            mapped.Any(cue => cue.EndSeconds > targetDurationSeconds + 0.05))
            return Blocked(ordered.Length, new[] { "mapped_timeline_invalid" });

        return new VocalToInstrumentalTransferReport(
            VocalToInstrumentalTransferStatus.MappedForReview,
            mapped,
            ordered.Length,
            scales.Min(),
            scales.Max(),
            new[] { "diagnostic_mapping_only_human_review_required" });
    }


    public static VocalToInstrumentalTransferReport MapWithArtifact(
        IReadOnlyList<WordCue> vocalCues, IReadOnlyList<AcousticAnchorPair> anchors,
        double sourceDurationSeconds, double targetDurationSeconds,
        string evidenceArtifactJson, string evidenceArtifactSha256,
        IAcousticAnchorPairEvidenceTrustProvider? evidenceTrustProvider,
        double minimumFeatureSimilarity = 0.85, double minimumAmbiguityMargin = 0.10,
        double minimumLocalScale = 0.50, double maximumLocalScale = 2.00)
    {
        if (anchors is null || anchors.Count == 0 || anchors[0]?.Evidence is null)
            return Blocked(anchors?.Count ?? 0,new[] { "acoustic_artifact_evidence_missing" });
        var e=anchors[0].Evidence!;
        if (!AcousticAnchorEvidenceArtifactValidator.TryValidate(evidenceArtifactJson,evidenceArtifactSha256,
            e.SessionId,e.ProducerId,e.ProducerVersion,e.MethodId,e.SourceAudioSha256,e.TargetAudioSha256,
            anchors,out var reason))
            return Blocked(anchors.Count,new[] { string.IsNullOrWhiteSpace(reason) ? "acoustic_artifact_invalid" : reason });
        return Map(vocalCues,anchors,sourceDurationSeconds,targetDurationSeconds,evidenceTrustProvider,
            minimumFeatureSimilarity,minimumAmbiguityMargin,minimumLocalScale,maximumLocalScale);
    }

    private static bool HasCompleteEvidence(AcousticAnchorPairEvidence? evidence) =>
        evidence is not null && evidence.SchemaVersion == 2 &&
        !string.IsNullOrWhiteSpace(evidence.SessionId) &&
        !string.IsNullOrWhiteSpace(evidence.ProducerId) &&
        !string.IsNullOrWhiteSpace(evidence.ProducerVersion) &&
        !string.IsNullOrWhiteSpace(evidence.MethodId) &&
        !string.IsNullOrWhiteSpace(evidence.SectionId) &&
        !string.IsNullOrWhiteSpace(evidence.OccurrenceId) &&
        AcousticAnchorEvidenceArtifactValidator.IsSha256(evidence.SourceAudioSha256) &&
        AcousticAnchorEvidenceArtifactValidator.IsSha256(evidence.TargetAudioSha256) &&
        AcousticAnchorEvidenceArtifactValidator.IsSha256(evidence.EvidenceArtifactSha256) &&
        !string.IsNullOrWhiteSpace(evidence.SourceEventId) &&
        !string.IsNullOrWhiteSpace(evidence.TargetEventId) &&
        double.IsFinite(evidence.SourceTimeSeconds) &&
        double.IsFinite(evidence.TargetTimeSeconds) &&
        double.IsFinite(evidence.FeatureSimilarity) &&
        double.IsFinite(evidence.AmbiguityMargin) &&
        AcousticAnchorEvidenceArtifactValidator.IsSha256(evidence.FingerprintSha256);

    private static bool EvidenceMatchesAnchor(AcousticAnchorPairEvidence evidence, AcousticAnchorPair anchor) =>
        string.Equals(evidence.SourceEventId, anchor.SourceEventId, StringComparison.Ordinal) &&
        string.Equals(evidence.TargetEventId, anchor.TargetEventId, StringComparison.Ordinal) &&
        evidence.SourceTimeSeconds.Equals(anchor.SourceTimeSeconds) &&
        evidence.TargetTimeSeconds.Equals(anchor.TargetTimeSeconds) &&
        evidence.FeatureSimilarity.Equals(anchor.FeatureSimilarity) &&
        evidence.AmbiguityMargin.Equals(anchor.AmbiguityMargin) &&
        string.Equals(evidence.FingerprintSha256, anchor.FingerprintSha256, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(evidence.SectionId, anchor.SectionId, StringComparison.Ordinal) &&
        string.Equals(evidence.OccurrenceId, anchor.OccurrenceId, StringComparison.Ordinal);

    private static bool SameEvidenceSession(AcousticAnchorPairEvidence expected, AcousticAnchorPairEvidence actual) =>
        string.Equals(expected.SessionId, actual.SessionId, StringComparison.Ordinal) &&
        string.Equals(expected.ProducerId, actual.ProducerId, StringComparison.Ordinal) &&
        string.Equals(expected.ProducerVersion, actual.ProducerVersion, StringComparison.Ordinal) &&
        string.Equals(expected.MethodId, actual.MethodId, StringComparison.Ordinal) &&
        expected.SchemaVersion == actual.SchemaVersion &&
        string.Equals(expected.EvidenceArtifactSha256, actual.EvidenceArtifactSha256, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(expected.KeyId, actual.KeyId, StringComparison.Ordinal) &&
        string.Equals(expected.SourceAudioSha256, actual.SourceAudioSha256, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(expected.TargetAudioSha256, actual.TargetAudioSha256, StringComparison.OrdinalIgnoreCase);

    private static double? MapTime(double sourceTime, IReadOnlyList<AcousticAnchorPair> anchors)
    {
        if (sourceTime < anchors[0].SourceTimeSeconds || sourceTime > anchors[^1].SourceTimeSeconds)
            return null;
        for (var i = 1; i < anchors.Count; i++)
        {
            var left = anchors[i - 1];
            var right = anchors[i];
            if (sourceTime > right.SourceTimeSeconds) continue;
            var fraction = (sourceTime - left.SourceTimeSeconds) /
                           (right.SourceTimeSeconds - left.SourceTimeSeconds);
            return left.TargetTimeSeconds +
                   fraction * (right.TargetTimeSeconds - left.TargetTimeSeconds);
        }
        return anchors[^1].TargetTimeSeconds;
    }

    private static VocalToInstrumentalTransferReport Blocked(int count, IReadOnlyList<string> issues) =>
        new(VocalToInstrumentalTransferStatus.Blocked, Array.Empty<WordCue>(), count,
            0, 0, issues.Distinct(StringComparer.Ordinal).ToArray());
}


/// <summary>Validates the complete canonical candidate artifact; never signs or creates trust.</summary>
public static class AcousticAnchorEvidenceArtifactValidator
{
    public const int MaximumArtifactJsonCharacters = 8 * 1024 * 1024;

    public static bool TryValidate(string artifactJson, string artifactSha256,
        string sessionId, string producerId, string producerVersion, string methodId,
        string sourceAudioSha256, string targetAudioSha256,
        IReadOnlyList<AcousticAnchorPair> anchors, out string reasonCode)
    {
        reasonCode = "acoustic_artifact_invalid";
        if (artifactJson is not null && artifactJson.Length > MaximumArtifactJsonCharacters)
        { reasonCode = "acoustic_artifact_too_large"; return false; }
        if (string.IsNullOrWhiteSpace(artifactJson) ||
            !IsSha256(artifactSha256) ||
            string.IsNullOrWhiteSpace(sessionId) || anchors is null ||
            anchors.Count is < VocalToInstrumentalAnchorMapper.MinimumAnchorCount or > VocalToInstrumentalAnchorMapper.MaximumAnchorCount)
            return false;
        try
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(artifactJson);
            var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
            if (!string.Equals(hash, artifactSha256, StringComparison.OrdinalIgnoreCase))
            { reasonCode = "acoustic_artifact_sha256_mismatch"; return false; }
            using var doc = System.Text.Json.JsonDocument.Parse(bytes);
            var root = doc.RootElement;
            if (ContainsDuplicateJsonMembers(root))
            { reasonCode = "acoustic_artifact_duplicate_json_member"; return false; }
            if (root.ValueKind != System.Text.Json.JsonValueKind.Object ||
                !ReadString(root,"SessionId",out var actualSession) ||
                !ReadString(root,"ProducerId",out var actualProducer) ||
                !ReadString(root,"ProducerVersion",out var actualVersion) ||
                !ReadString(root,"MethodId",out var actualMethod) ||
                !ReadString(root,"SourceAudioSha256",out var actualSource) ||
                !ReadString(root,"TargetAudioSha256",out var actualTarget) ||
                !root.TryGetProperty("SchemaVersion",out var schema) || !schema.TryGetInt32(out var version) || version != 1 ||
                !root.TryGetProperty("Candidates",out var candidates) || candidates.ValueKind != System.Text.Json.JsonValueKind.Array)
            { reasonCode = "acoustic_artifact_schema_invalid"; return false; }
            if (actualSession != sessionId || actualProducer != producerId ||
                actualVersion != producerVersion || actualMethod != methodId ||
                !string.Equals(actualSource,sourceAudioSha256,StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(actualTarget,targetAudioSha256,StringComparison.OrdinalIgnoreCase))
            { reasonCode = "acoustic_artifact_identity_mismatch"; return false; }
            if (candidates.GetArrayLength() != anchors.Count)
            { reasonCode = "acoustic_artifact_anchor_count_mismatch"; return false; }

            var index = new Dictionary<(string Source,string Target),System.Text.Json.JsonElement>();
            var sourceIds = new HashSet<string>(StringComparer.Ordinal);
            var targetIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var c in candidates.EnumerateArray())
            {
                if (c.ValueKind != System.Text.Json.JsonValueKind.Object ||
                    !ReadString(c,"SourceEventId",out var sourceId) ||
                    !ReadString(c,"TargetEventId",out var targetId) ||
                    !ReadString(c,"FeatureFingerprintSha256",out var featureHash) ||
                    !ReadString(c,"SectionId",out _) || !ReadString(c,"OccurrenceId",out _) ||
                    !ReadDouble(c,"SourceTimeSeconds",out _) || !ReadDouble(c,"TargetTimeSeconds",out _) ||
                    !ReadDouble(c,"FeatureSimilarity",out _) || !ReadDouble(c,"AmbiguityMargin",out _) ||
                    !IsSha256(featureHash) ||
                    !sourceIds.Add(sourceId) || !targetIds.Add(targetId) ||
                    !index.TryAdd((sourceId,targetId),c))
                { reasonCode = "acoustic_artifact_candidate_invalid_or_duplicate"; return false; }
            }

            var matched = new HashSet<(string Source,string Target)>();
            foreach (var anchor in anchors)
            {
                var e = anchor?.Evidence;
                if (anchor is null || e is null ||
                    !index.TryGetValue((anchor.SourceEventId,anchor.TargetEventId),out var c) ||
                    !matched.Add((anchor.SourceEventId,anchor.TargetEventId)) ||
                    !ReadString(c,"FeatureFingerprintSha256",out var featureFingerprint) ||
                    !ReadDouble(c,"SourceTimeSeconds",out var sourceTime) ||
                    !ReadDouble(c,"TargetTimeSeconds",out var targetTime) ||
                    !ReadDouble(c,"FeatureSimilarity",out var similarity) ||
                    !ReadDouble(c,"AmbiguityMargin",out var margin))
                { reasonCode = "acoustic_artifact_anchor_not_found"; return false; }
                if (e.SchemaVersion != 2 || e.SessionId != actualSession ||
                    e.ProducerId != actualProducer || e.ProducerVersion != actualVersion || e.MethodId != actualMethod ||
                    !string.Equals(e.SourceAudioSha256,actualSource,StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(e.TargetAudioSha256,actualTarget,StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(e.EvidenceArtifactSha256,artifactSha256,StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(anchor.FingerprintSha256,e.FingerprintSha256,StringComparison.OrdinalIgnoreCase) ||
                    e.SourceEventId != anchor.SourceEventId || e.TargetEventId != anchor.TargetEventId ||
                    !sourceTime.Equals(anchor.SourceTimeSeconds) || !targetTime.Equals(anchor.TargetTimeSeconds) ||
                    !similarity.Equals(anchor.FeatureSimilarity) || !margin.Equals(anchor.AmbiguityMargin) ||
                    !string.Equals(featureFingerprint,e.FingerprintSha256,StringComparison.OrdinalIgnoreCase) ||
                    !ReadString(c,"SectionId",out var candidateSectionId) || candidateSectionId != anchor.SectionId ||
                    !ReadString(c,"OccurrenceId",out var candidateOccurrenceId) || candidateOccurrenceId != anchor.OccurrenceId ||
                    e.SectionId != anchor.SectionId || e.OccurrenceId != anchor.OccurrenceId)
                { reasonCode = "acoustic_artifact_anchor_fields_mismatch"; return false; }
            }
            if (matched.Count != index.Count)
            { reasonCode = "acoustic_artifact_unconsumed_candidate"; return false; }
            reasonCode = "";
            return true;
        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or ArgumentException or
            System.Security.Cryptography.CryptographicException or InvalidOperationException)
        { reasonCode = "acoustic_artifact_parse_failed"; return false; }
    }

    // JSON object member names must have a single meaning across parsers.
    // JsonDocument.TryGetProperty otherwise returns the last matching value.
    internal static bool ContainsDuplicateJsonMembers(
        System.Text.Json.JsonElement element,
        System.Threading.CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (element.ValueKind == System.Text.Json.JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in element.EnumerateObject())
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!names.Add(property.Name) || ContainsDuplicateJsonMembers(property.Value, cancellationToken))
                    return true;
            }
        }
        else if (element.ValueKind == System.Text.Json.JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                if (ContainsDuplicateJsonMembers(item, cancellationToken)) return true;
        }
        return false;
    }

    private static bool ReadString(System.Text.Json.JsonElement e,string name,out string value)
    {
        value="";
        if (!e.TryGetProperty(name,out var p) || p.ValueKind != System.Text.Json.JsonValueKind.String) return false;
        value=p.GetString() ?? "";
        return !string.IsNullOrWhiteSpace(value);
    }

    private static bool ReadDouble(System.Text.Json.JsonElement e,string name,out double value)
    {
        value=double.NaN;
        if (!e.TryGetProperty(name,out var p) || !p.TryGetDouble(out value)) return false;
        return double.IsFinite(value);
    }

    public static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(Uri.IsHexDigit);
}
