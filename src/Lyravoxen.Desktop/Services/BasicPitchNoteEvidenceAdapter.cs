using System.Globalization;
using System.IO;

namespace Lyravoxen.Services;

/// <summary>
/// Converts externally transcribed Basic Pitch note events into diagnostic
/// temporal chroma for the existing matcher. No inference, network, cues or
/// projection authorization is performed by this adapter.
/// </summary>
public static class BasicPitchNoteEvidenceAdapter
{
    private const string Header = "start_time_s,end_time_s,pitch_midi,velocity,pitch_bend";
    private const int MaxCsvCharacters = 8 * 1024 * 1024;
    private const int MaxNotes = 50000;
    private const long MaxOverlapOperations = 2_000_000;

    public static IReadOnlyList<TemporalChromaFrame> Parse(
        string csv, double durationSeconds, double hopSeconds = 0.25,
        int maximumFrames = TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrEmpty(csv) || csv.Length > MaxCsvCharacters ||
            !double.IsFinite(durationSeconds) || durationSeconds <= 0 ||
            !double.IsFinite(hopSeconds) || hopSeconds is < 0.05 or > 2 ||
            maximumFrames < 1 || maximumFrames > TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames)
            throw new ArgumentException("invalid_note_evidence_input");
        var requiredFrames = Math.Ceiling(durationSeconds / hopSeconds);
        if (!double.IsFinite(requiredFrames) || requiredFrames > maximumFrames + 1d)
            throw new ArgumentException("note_evidence_frame_budget_exceeded");
        if (requiredFrames < 1) throw new ArgumentException("invalid_note_evidence_duration");
        // Division can round across an integer grid boundary. Use the same
        // multiplication as frame timestamps before enforcing the frame budget.
        if (requiredFrames > 1 && (requiredFrames - 1) * hopSeconds >= durationSeconds)
            requiredFrames--;
        if (requiredFrames * hopSeconds < durationSeconds)
            requiredFrames++;
        if (requiredFrames > maximumFrames)
            throw new ArgumentException("note_evidence_frame_budget_exceeded");
        var count = (int)requiredFrames;
        var values = new double[count][];
        for (var i = 0; i < count; i++) values[i] = new double[12];
        using var reader = new StringReader(csv);
        if (!string.Equals(reader.ReadLine()?.TrimStart('\uFEFF'), Header, StringComparison.Ordinal))
            throw new FormatException("note_evidence_header_invalid");
        string? line;
        var notes = 0;
        long operations = 0;
        while ((line = reader.ReadLine()) is not null)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (++notes > MaxNotes) throw new ArgumentException("note_evidence_note_budget_exceeded");
            // Upstream writes four numeric fields followed by zero or more
            // integer pitch bends. Bends are validated but not used for chroma.
            var parts = line.Split(',');
            if (parts.Length < 4 ||
                !double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var start) ||
                !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var end) ||
                !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var pitch) ||
                !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var velocity) ||
                !double.IsFinite(start) || !double.IsFinite(end) ||
                start < 0 || end <= start || end > durationSeconds ||
                pitch is < 0 or > 127 || velocity is < 0 or > 127)
                throw new FormatException("note_evidence_event_invalid");
            for (var bend = 4; bend < parts.Length; bend++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!int.TryParse(parts[bend], NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                    throw new FormatException("note_evidence_pitch_bend_invalid");
            }
            if (velocity == 0) continue;
            var first = Math.Min(count - 1, (int)Math.Floor(start / hopSeconds));
            var last = Math.Min(count - 1, (int)Math.Ceiling(end / hopSeconds) - 1);
            // Correct one-cell division rounding using actual grid boundaries.
            // Keep every strictly positive overlap, however small.
            if (first > 0 && first * hopSeconds > start) first--;
            else if (first + 1 < count && (first + 1) * hopSeconds <= start) first++;
            if (last > 0 && last * hopSeconds >= end) last--;
            else if (last + 1 < count && (last + 1) * hopSeconds < end) last++;
            operations += last - first + 1;
            if (operations > MaxOverlapOperations)
                throw new ArgumentException("note_evidence_overlap_budget_exceeded");
            for (var i = first; i <= last; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var frameStart = i * hopSeconds;
                var frameEnd = Math.Min(durationSeconds, (i + 1) * hopSeconds);
                var overlap = Math.Min(end, frameEnd) - Math.Max(start, frameStart);
                if (overlap > 0) values[i][pitch % 12] += overlap * velocity / 127d;
            }
        }
        if (notes == 0) throw new FormatException("note_evidence_empty");
        var result = new TemporalChromaFrame[count];
        for (var i = 0; i < count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var norm = Math.Sqrt(values[i].Sum(x => x * x));
            if (norm > 0)
                for (var p = 0; p < 12; p++) values[i][p] /= norm;
            result[i] = new TemporalChromaFrame(i * hopSeconds,
                Math.Min(durationSeconds, (i + 1) * hopSeconds), Array.AsReadOnly(values[i]));
        }
        return Array.AsReadOnly(result);
    }

    /// <summary>
    /// Match a caller-selected musical excerpt on its original clock, even when
    /// the full reference exceeds the per-match frame budget. Only complete
    /// frames inside the explicit interval are eligible; the whole playback
    /// remains searchable. No internal silence is removed or time-compressed.
    /// </summary>
    public static SubsequenceAlignmentResult AlignExcerpt(
        string referenceCsv, double referenceDuration,
        string playbackCsv, double playbackDuration,
        double referenceStartSeconds, double referenceEndSeconds,
        double hopSeconds = 0.25, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!double.IsFinite(referenceDuration) || !double.IsFinite(referenceStartSeconds) || !double.IsFinite(referenceEndSeconds) ||
            referenceStartSeconds < 0 || referenceEndSeconds <= referenceStartSeconds ||
            referenceEndSeconds > referenceDuration)
            throw new ArgumentException("note_evidence_excerpt_invalid");

        var reference = Parse(referenceCsv, referenceDuration, hopSeconds,
            TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames, cancellationToken);
        var excerpt = new List<TemporalChromaFrame>();
        var offset = -1;
        for (var index = 0; index < reference.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var frame = reference[index];
            if (frame.StartSeconds < referenceStartSeconds) continue;
            if (frame.EndSeconds > referenceEndSeconds) break;
            if (excerpt.Count == TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames)
                return new SubsequenceAlignmentResult(false, true, null, null, 0,
                    "note_evidence_excerpt_frame_limit_exceeded");
            if (offset < 0) offset = index;
            excerpt.Add(frame);
        }
        if (excerpt.Count < 6)
            return new SubsequenceAlignmentResult(false, true, null, null, 0,
                "note_evidence_excerpt_too_short");

        var playback = Parse(playbackCsv, playbackDuration, hopSeconds,
            TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames, cancellationToken);
        var result = ChromaSubsequenceAligner.AlignTempoWarped(excerpt, playback,
            cancellationToken: cancellationToken);
        // The matcher's reference indices are excerpt-relative. Translate them
        // back to the full reference grid so downstream diagnostics cannot
        // mistake an excerpt at minute three for a cue at time zero.
        if (result.Best is not null)
        {
            result = result with { Best = result.Best with
                {
                    ReferenceStartIndex = result.Best.ReferenceStartIndex + offset,
                    ReferenceEndIndex = result.Best.ReferenceEndIndex + offset
                } };
        }
        return result;
    }

    /// <summary>One candidate source, same diagnostic matcher, same trust boundary.</summary>
    public static SubsequenceAlignmentResult Align(
        string referenceCsv, double referenceDuration, string playbackCsv, double playbackDuration,
        double hopSeconds = 0.25, CancellationToken cancellationToken = default)
    {
        var reference = Parse(referenceCsv, referenceDuration, hopSeconds,
            TempoWarpedChromaSubsequenceMatcher.MaxReferenceFrames, cancellationToken);
        var playback = Parse(playbackCsv, playbackDuration, hopSeconds,
            TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames, cancellationToken);
        return ChromaSubsequenceAligner.AlignTempoWarped(reference, playback,
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Aligns independently identified sections of a full reference recording using
    /// the existing section-level matcher. The reference timeline may exceed the
    /// single-section budget; each individual section still obeys that budget.
    /// All results remain diagnostic and require human review.
    /// </summary>
    public static PlaybackReferenceAlignmentResult AlignSections(
        string referenceCsv, double referenceDuration, string playbackCsv, double playbackDuration,
        IReadOnlyList<VocalReferenceSegment> segments, double hopSeconds = 0.25,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (segments is null || segments.Count < 2 ||
            segments.Count > PlaybackReferenceAlignmentService.MaxReferenceSegments)
            return new PlaybackReferenceAlignmentResult(false, true, null,
                Array.Empty<PlaybackReferenceSegmentDiagnostic>(), "reference_segment_count_out_of_range");
        // Reject sections outside the measured reference duration instead of
        // allowing the section service to silently match a truncated slice.
        foreach (var segment in segments)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (segment is null || !double.IsFinite(segment.StartSeconds) ||
                !double.IsFinite(segment.EndSeconds) || segment.StartSeconds < 0 ||
                segment.EndSeconds <= segment.StartSeconds || segment.EndSeconds > referenceDuration)
                return new PlaybackReferenceAlignmentResult(false, true, null,
                    Array.Empty<PlaybackReferenceSegmentDiagnostic>(), "note_evidence_section_outside_reference");
        }

        var reference = Parse(referenceCsv, referenceDuration, hopSeconds,
            TempoWarpedChromaSubsequenceMatcher.MaxTemporalFeatureFrames, cancellationToken);
        var playback = Parse(playbackCsv, playbackDuration, hopSeconds,
            TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames, cancellationToken);
        // V438-P24: same conservative fallback as the acoustic candidate producer;
        // results remain diagnostic and require human review.
        return PlaybackReferenceAlignmentService.AlignSegmentsWithGlobalGuideFallback(reference, playback, segments,
            cancellationToken: cancellationToken);
    }
}
