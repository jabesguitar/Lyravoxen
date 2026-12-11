using System;
using System.Collections.Generic;
using System.Linq;

namespace Lyravoxen.Services;

/// <summary>
/// Builds ordered vocal section/occurrence spans from the CTC shadow result and
/// aligns those spans against an instrumental chroma sequence. Diagnostic only.
/// </summary>
public sealed record VocalPlaybackOccurrence(
    int SectionIndex, int OccurrenceNumber, double StartSeconds, double EndSeconds, string? SectionLabel = null);

public static class VocalPlaybackShadowPreviewService
{
    public static PlaybackReferenceAlignmentResult Align(
        IReadOnlyList<TemporalChromaFrame> vocalFrames,
        IReadOnlyList<TemporalChromaFrame> playbackFrames,
        IReadOnlyList<VocalPlaybackOccurrence> occurrenceCues)
    {
        var segments = BuildSegments(occurrenceCues);
        if (segments.Count < 2)
            return new PlaybackReferenceAlignmentResult(false, true, null,
                Array.Empty<PlaybackReferenceSegmentDiagnostic>(), "insufficient_vocal_occurrences");
        return PlaybackReferenceAlignmentService.AlignSegments(vocalFrames, playbackFrames, segments);
    }

    public static IReadOnlyList<VocalReferenceSegment> BuildSegments(
        IReadOnlyList<TurboLyricsOccurrenceCue> occurrenceCues)
    {
        ArgumentNullException.ThrowIfNull(occurrenceCues);
        if (occurrenceCues.Count == 0) return Array.Empty<VocalReferenceSegment>();

        var segments = new List<VocalReferenceSegment>();
        var first = occurrenceCues[0];
        var sectionIndex = first.SectionIndex;
        var occurrenceNumber = first.OccurrenceNumber;
        var start = first.StartSeconds;
        var end = first.EndSeconds;
        var previousStart = first.StartSeconds;

        if (!ValidCue(first)) return Array.Empty<VocalReferenceSegment>();
        for (var i = 1; i < occurrenceCues.Count; i++)
        {
            var cue = occurrenceCues[i];
            if (!ValidCue(cue) || cue.StartSeconds < previousStart)
                return Array.Empty<VocalReferenceSegment>();
            if (cue.SectionIndex == sectionIndex && cue.OccurrenceNumber == occurrenceNumber)
            {
                if (cue.StartSeconds < end) return Array.Empty<VocalReferenceSegment>();
                end = cue.EndSeconds;
            }
            else
            {
                segments.Add(Create(sectionIndex, occurrenceNumber, start, end, first.SectionLabel));
                sectionIndex = cue.SectionIndex;
                occurrenceNumber = cue.OccurrenceNumber;
                start = cue.StartSeconds;
                end = cue.EndSeconds;
                first = cue;
            }
            previousStart = cue.StartSeconds;
        }
        segments.Add(Create(sectionIndex, occurrenceNumber, start, end, first.SectionLabel));
        return segments;
    }

    private static bool ValidCue(VocalPlaybackOccurrence cue) =>
        cue is not null && cue.SectionIndex >= 0 && cue.OccurrenceNumber >= 0 &&
        double.IsFinite(cue.StartSeconds) && double.IsFinite(cue.EndSeconds) &&
        cue.StartSeconds >= 0 && cue.EndSeconds > cue.StartSeconds;

    private static VocalReferenceSegment Create(
        int sectionIndex, int occurrenceNumber, double start, double end, string? sectionLabel)
    {
        var sectionId = "section-" + sectionIndex.ToString(System.Globalization.CultureInfo.InvariantCulture) +
            (string.IsNullOrWhiteSpace(sectionLabel) ? "" : "-" + NormalizeId(sectionLabel));
        var occurrenceId = sectionId + "-occurrence-" +
            occurrenceNumber.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return new VocalReferenceSegment(sectionId, occurrenceId, start, end);
    }

    private static string NormalizeId(string value)
    {
        var normalized = new string(value.Trim().ToLowerInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
        while (normalized.Contains("--", StringComparison.Ordinal))
            normalized = normalized.Replace("--", "-", StringComparison.Ordinal);
        return normalized.Trim('-');
    }
}
