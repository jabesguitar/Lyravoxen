using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lyravoxen.Services;

public sealed record VocalInstrumentalGroundTruthEventPair(
    string SourceEventId,
    string TargetEventId,
    [property: JsonRequired] double SourceTimeSeconds,
    [property: JsonRequired] double TargetTimeSeconds,
    string SectionId,
    string OccurrenceId);

public sealed record VocalInstrumentalGroundTruthAnnotation(
    int SchemaVersion,
    string RecordingId,
    string SongIdentity,
    string ArrangementIdentity,
    string VocalAudioSha256,
    string InstrumentalAudioSha256,
    string AnnotatorId,
    string AnnotationRevision,
    bool IsAdjudicated,
    IReadOnlyList<VocalInstrumentalGroundTruthEventPair> EventPairs);

/// <summary>File envelope supplied by the corpus loader after hashing the exact annotation bytes.</summary>
public sealed record VocalInstrumentalGroundTruthArtifact(
    string RelativePath,
    string Sha256,
    VocalInstrumentalGroundTruthAnnotation Annotation);

public sealed record VocalInstrumentalGroundTruthValidation(
    bool IsValid,
    IReadOnlyList<string> Errors);

/// <summary>
/// Versioned human ground-truth contract for vocal-to-instrumental event pairs.
/// It validates annotations only; it does not extract events, trust a producer, or promote cues.
/// </summary>
public static class VocalInstrumentalGroundTruthContract
{
    public const int CurrentSchemaVersion = 1;
    private const int MinimumEventPairs = VocalToInstrumentalAnchorMapper.MinimumAnchorCount;
    private const int MaximumEventPairs = VocalToInstrumentalAnchorMapper.MaximumAnchorCount;

    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = false,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            WriteIndented = true
        };
        return options;
    }

    public static string Serialize(VocalInstrumentalGroundTruthAnnotation annotation)
    {
        ArgumentNullException.ThrowIfNull(annotation);
        return JsonSerializer.Serialize(annotation, JsonOptions);
    }

    public static VocalInstrumentalGroundTruthAnnotation Deserialize(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        using var document = JsonDocument.Parse(json);
        if (AcousticAnchorEvidenceArtifactValidator.ContainsDuplicateJsonMembers(document.RootElement))
            throw new JsonException("Ground-truth annotation contains duplicate JSON members.");
        var annotation = document.RootElement.Deserialize<VocalInstrumentalGroundTruthAnnotation>(JsonOptions)
            ?? throw new JsonException("Ground-truth annotation cannot be null.");
        if (annotation.EventPairs is null || annotation.EventPairs.Any(pair => pair is null))
            throw new JsonException("Ground-truth annotation requires a non-null eventPairs array.");
        return annotation;
    }

    public static VocalInstrumentalGroundTruthValidation Validate(
        AuthorizedSingingCorpusEntry corpusEntry,
        IReadOnlyList<VocalInstrumentalGroundTruthArtifact> artifacts,
        double vocalDurationSeconds,
        double instrumentalDurationSeconds)
    {
        ArgumentNullException.ThrowIfNull(corpusEntry);
        ArgumentNullException.ThrowIfNull(artifacts);
        var errors = new List<string>();

        if (!double.IsFinite(vocalDurationSeconds) || vocalDurationSeconds <= 0 ||
            !double.IsFinite(instrumentalDurationSeconds) || instrumentalDurationSeconds <= 0)
            errors.Add("ground_truth_audio_duration_invalid");

        if (artifacts.Count != 3)
            errors.Add("ground_truth_requires_two_independent_and_one_adjudicated_annotation");

        var expectedAnnotations = corpusEntry.Annotations ?? Array.Empty<SingingCorpusAnnotation>();
        var usedAnnotators = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var adjudicatedCount = 0;
        foreach (var artifact in artifacts)
        {
            if (artifact is null || artifact.Annotation is null)
            {
                errors.Add("ground_truth_artifact_missing");
                continue;
            }

            var annotation = artifact.Annotation;
            if (annotation.SchemaVersion != CurrentSchemaVersion)
                errors.Add("ground_truth_schema_version_unsupported");
            if (string.IsNullOrWhiteSpace(annotation.RecordingId) ||
                !string.Equals(annotation.RecordingId, corpusEntry.RecordingId, StringComparison.Ordinal) ||
                !string.Equals(annotation.SongIdentity, corpusEntry.SongIdentity, StringComparison.Ordinal) ||
                !string.Equals(annotation.ArrangementIdentity, corpusEntry.ArrangementIdentity, StringComparison.Ordinal))
                errors.Add("ground_truth_recording_identity_mismatch");
            if (!IsSha256(annotation.VocalAudioSha256) ||
                !string.Equals(annotation.VocalAudioSha256, corpusEntry.VocalAudioSha256, StringComparison.OrdinalIgnoreCase) ||
                !IsSha256(annotation.InstrumentalAudioSha256) ||
                !string.Equals(annotation.InstrumentalAudioSha256, corpusEntry.InstrumentalAudioSha256, StringComparison.OrdinalIgnoreCase))
                errors.Add("ground_truth_audio_hash_binding_mismatch");

            if (string.IsNullOrWhiteSpace(annotation.AnnotatorId) ||
                string.IsNullOrWhiteSpace(annotation.AnnotationRevision) ||
                !usedAnnotators.Add(annotation.AnnotatorId))
                errors.Add("ground_truth_annotator_identity_invalid_or_duplicate");

            var manifestAnnotation = expectedAnnotations.FirstOrDefault(item =>
                item is not null &&
                string.Equals(item.AnnotatorId, annotation.AnnotatorId, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(item.AnnotationRevision, annotation.AnnotationRevision, StringComparison.Ordinal));
            if (manifestAnnotation is null ||
                manifestAnnotation.IsAdjudicated != annotation.IsAdjudicated ||
                !string.Equals(manifestAnnotation.RelativePath, artifact.RelativePath, StringComparison.Ordinal) ||
                !IsSha256(artifact.Sha256) ||
                !string.Equals(manifestAnnotation.Sha256, artifact.Sha256, StringComparison.OrdinalIgnoreCase))
                errors.Add("ground_truth_annotation_manifest_binding_mismatch");

            if (annotation.IsAdjudicated) adjudicatedCount++;
            ValidatePairs(annotation);
        }

        if (artifacts.Count == 3 &&
            (usedAnnotators.Count != 3 || adjudicatedCount != 1 ||
             artifacts.Count(item => item?.Annotation is { IsAdjudicated: false }) != 2))
            errors.Add("ground_truth_requires_two_independent_and_one_adjudicated_annotation");

        return new(errors.Count == 0, errors.Distinct(StringComparer.Ordinal).ToArray());

        void ValidatePairs(VocalInstrumentalGroundTruthAnnotation annotation)
        {
            var pairs = annotation.EventPairs;
            if (pairs is null || pairs.Count is < MinimumEventPairs or > MaximumEventPairs)
            {
                errors.Add("ground_truth_event_pair_count_invalid");
                return;
            }

            var sourceIds = new HashSet<string>(StringComparer.Ordinal);
            var targetIds = new HashSet<string>(StringComparer.Ordinal);
            var occurrenceAnchorCounts = new Dictionary<(string SectionId, string OccurrenceId), int>();
            // Preserve serialized annotation order. Sorting here would conceal source/target timestamp regressions.
            var completedOccurrences = new HashSet<string>(StringComparer.Ordinal);
            string? activeOccurrence = null;
            string? activeSection = null;
            for (var i = 0; i < pairs.Count; i++)
            {
                var pair = pairs[i];
                if (pair is null || string.IsNullOrWhiteSpace(pair.SourceEventId) ||
                    string.IsNullOrWhiteSpace(pair.TargetEventId) ||
                    !sourceIds.Add(pair.SourceEventId) || !targetIds.Add(pair.TargetEventId))
                {
                    errors.Add("ground_truth_event_identity_missing_or_duplicate");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(pair.SectionId) || string.IsNullOrWhiteSpace(pair.OccurrenceId))
                    errors.Add("ground_truth_occurrence_identity_missing");
                else
                {
                    var occurrenceKey = (pair.SectionId, pair.OccurrenceId);
                    occurrenceAnchorCounts.TryGetValue(occurrenceKey, out var occurrenceAnchorCount);
                    occurrenceAnchorCounts[occurrenceKey] = occurrenceAnchorCount + 1;
                }
                if (!double.IsFinite(pair.SourceTimeSeconds) || !double.IsFinite(pair.TargetTimeSeconds) ||
                    pair.SourceTimeSeconds < 0 || pair.TargetTimeSeconds < 0 ||
                    pair.SourceTimeSeconds > vocalDurationSeconds ||
                    pair.TargetTimeSeconds > instrumentalDurationSeconds)
                    errors.Add("ground_truth_event_time_outside_audio");

                if (i > 0)
                {
                    var previous = pairs[i - 1];
                    if (previous is null || pair.SourceTimeSeconds - previous.SourceTimeSeconds < 0.001 ||
                        pair.TargetTimeSeconds - previous.TargetTimeSeconds < 0.001)
                        errors.Add("ground_truth_event_order_not_strictly_monotonic");
                }

                if (!string.Equals(activeOccurrence, pair.OccurrenceId, StringComparison.Ordinal))
                {
                    if (activeOccurrence is not null) completedOccurrences.Add(activeOccurrence);
                    if (completedOccurrences.Contains(pair.OccurrenceId))
                        errors.Add("ground_truth_occurrence_reappears_after_later_occurrence");
                    activeOccurrence = pair.OccurrenceId;
                    activeSection = pair.SectionId;
                }
                else if (!string.Equals(activeSection, pair.SectionId, StringComparison.Ordinal))
                    errors.Add("ground_truth_occurrence_section_identity_conflict");
            }

            if (occurrenceAnchorCounts.Values.Any(count => count < VocalToInstrumentalAnchorMapper.MinimumAnchorsPerOccurrence))
                errors.Add("ground_truth_occurrence_anchor_coverage_insufficient");
        }
    }

    private static bool IsSha256(string? value) =>
        value is { Length: 64 } && value.All(character =>
            character is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F');
}
