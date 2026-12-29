using System.Globalization;

namespace Lyravoxen.Services;

public sealed record VocalPlaybackOccurrenceSpan(
    int SectionIndex,
    int StanzaIndex,
    double StartSeconds,
    double EndSeconds,
    string Layer = "lead");

public sealed record VocalReferenceSegmentBuildResult(
    bool IsValid,
    string ReasonCode,
    IReadOnlyList<VocalReferenceSegment> Segments);

/// <summary>
/// Converts word-level occurrence positions from the vocal preview into ordered,
/// section/stanza-level reference segments. This is lexical/temporal grouping only;
/// acoustic matching remains the responsibility of the incremental orchestrator.
/// </summary>
public static class VocalReferenceSegmentBuilder
{
    public static VocalReferenceSegmentBuildResult Build(
        IReadOnlyList<VocalPlaybackOccurrenceSpan> spans)
    {
        ArgumentNullException.ThrowIfNull(spans);
        if (spans.Count == 0)
            return Invalid("occurrence_spans_missing");

        if (spans.Any(span => span is null ||
            span.SectionIndex < 0 || span.StanzaIndex < 0 ||
            !double.IsFinite(span.StartSeconds) || !double.IsFinite(span.EndSeconds) ||
            span.StartSeconds < 0 || span.EndSeconds <= span.StartSeconds))
            return Invalid("occurrence_span_invalid");

        var layers = spans.Select(span => NormalizeLayer(span.Layer))
            .Distinct(StringComparer.Ordinal).ToArray();
        if (layers.Any(layer => layer is not ("lead" or "backing" or "adlib")))
            return Invalid("vocal_layer_invalid");
        if (layers.Length != 1)
            return Invalid("mixed_vocal_layers_require_separate_alignment");
        var layer = layers[0];

        var segments = spans
            .GroupBy(span => (span.SectionIndex, span.StanzaIndex))
            .Select(group =>
            {
                var section = group.Key.SectionIndex;
                var stanza = group.Key.StanzaIndex;
                var sectionId = "section-" + section.ToString("D3", CultureInfo.InvariantCulture) +
                    (layer == "lead" ? string.Empty : "-layer-" + layer);
                return new VocalReferenceSegment(
                    sectionId,
                    sectionId + "-stanza-" + stanza.ToString("D3", CultureInfo.InvariantCulture),
                    group.Min(span => span.StartSeconds),
                    group.Max(span => span.EndSeconds));
            })
            .OrderBy(segment => segment.StartSeconds)
            .ThenBy(segment => segment.EndSeconds)
            .ToArray();

        if (segments.Length < 2)
            return Invalid("insufficient_occurrence_segments");

        for (var index = 1; index < segments.Length; index++)
        {
            if (segments[index].StartSeconds < segments[index - 1].EndSeconds)
                return Invalid("occurrence_segments_overlap");
        }

        if (segments.Select(segment => segment.OccurrenceId)
            .Distinct(StringComparer.Ordinal).Count() != segments.Length)
            return Invalid("occurrence_segment_identity_duplicate");

        return new VocalReferenceSegmentBuildResult(true, "segments_valid", segments);
    }

    private static string NormalizeLayer(string? layer) => (layer ?? string.Empty).Trim().ToLowerInvariant();

    private static VocalReferenceSegmentBuildResult Invalid(string reasonCode) =>
        new(false, reasonCode, Array.Empty<VocalReferenceSegment>());
}
