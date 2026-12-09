using System.Text.RegularExpressions;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Structural validation only. A valid bundle is a monotonic map contract, not acoustic evidence
/// and never authorizes copying vocal timestamps or applying lyric cues to a playback.
/// </summary>
public static class VocalToInstrumentalMapValidator
{
    private static readonly Regex Sha256Pattern = new("^[0-9a-fA-F]{64}$", RegexOptions.Compiled);

    public static VocalToInstrumentalMapValidationResult Validate(VocalToInstrumentalMapBundle? bundle)
    {
        var issues = new List<string>();
        if (bundle is null) return VocalToInstrumentalMapValidationResult.Abstain("map_missing");

        if (bundle.SchemaVersion != 1) issues.Add("schema_version_unsupported");
        if (string.IsNullOrWhiteSpace(bundle.EvidenceSetId)) issues.Add("evidence_set_missing");

        ValidateRecording(bundle.VocalRecording, VocalToInstrumentalRecordingRole.VocalReference,
            "vocal_recording", issues);
        ValidateRecording(bundle.PlaybackRecording, VocalToInstrumentalRecordingRole.InstrumentalPlayback,
            "playback_recording", issues);

        if (bundle.VocalRecording is not null && bundle.PlaybackRecording is not null)
        {
            if (string.Equals(bundle.VocalRecording.RecordingId, bundle.PlaybackRecording.RecordingId,
                    StringComparison.Ordinal))
                issues.Add("recording_identity_not_independent");
            if (string.Equals(bundle.VocalRecording.AudioSha256, bundle.PlaybackRecording.AudioSha256,
                    StringComparison.OrdinalIgnoreCase))
                issues.Add("recording_audio_identity_not_independent");
        }

        if (bundle.Anchors is null || bundle.Anchors.Count < 2)
            issues.Add("insufficient_anchor_correspondences");
        else
            ValidateAnchors(bundle, issues);

        if (bundle.Segments is null || bundle.Segments.Count == 0)
            issues.Add("map_segments_missing");
        else
            ValidateSegments(bundle, issues);

        return issues.Count == 0
            ? VocalToInstrumentalMapValidationResult.Valid()
            : VocalToInstrumentalMapValidationResult.Abstain(issues.ToArray());
    }

    private static void ValidateRecording(
        VocalToInstrumentalRecordingIdentity? recording,
        VocalToInstrumentalRecordingRole expectedRole,
        string prefix,
        List<string> issues)
    {
        if (recording is null)
        {
            issues.Add(prefix + "_missing");
            return;
        }

        if (string.IsNullOrWhiteSpace(recording.RecordingId)) issues.Add(prefix + "_id_missing");
        if (recording.Role != expectedRole) issues.Add(prefix + "_role_mismatch");
        if (!Sha256Pattern.IsMatch(recording.AudioSha256 ?? string.Empty)) issues.Add(prefix + "_hash_invalid");
        if (!double.IsFinite(recording.DurationSeconds) || recording.DurationSeconds <= 0)
            issues.Add(prefix + "_duration_invalid");
        if (string.IsNullOrWhiteSpace(recording.Source)) issues.Add(prefix + "_source_missing");
        if (string.IsNullOrWhiteSpace(recording.Provenance)) issues.Add(prefix + "_provenance_missing");
    }

    private static void ValidateAnchors(VocalToInstrumentalMapBundle bundle, List<string> issues)
    {
        double previousVocal = -1;
        double previousPlayback = -1;
        var seenPairs = new HashSet<string>(StringComparer.Ordinal);

        foreach (var pair in bundle.Anchors)
        {
            if (pair is null || pair.VocalAnchor is null || pair.PlaybackAnchor is null)
            {
                issues.Add("anchor_pair_incomplete");
                continue;
            }

            var vocal = pair.VocalAnchor;
            var playback = pair.PlaybackAnchor;
            ValidateAnchor(vocal, bundle.VocalRecording, "vocal_anchor", issues);
            ValidateAnchor(playback, bundle.PlaybackRecording, "playback_anchor", issues);

            if (!double.IsFinite(vocal.TimeSeconds) || !double.IsFinite(playback.TimeSeconds))
            {
                issues.Add("anchor_time_invalid");
            }
            else
            {
                if (vocal.TimeSeconds <= previousVocal) issues.Add("vocal_anchor_order_not_strict");
                if (playback.TimeSeconds <= previousPlayback) issues.Add("playback_anchor_order_not_strict");
                previousVocal = vocal.TimeSeconds;
                previousPlayback = playback.TimeSeconds;
            }

            if (!SameMusicalIdentity(vocal, playback))
                issues.Add("anchor_musical_identity_mismatch");
            if (string.IsNullOrWhiteSpace(pair.MatchingMethod) || string.IsNullOrWhiteSpace(pair.EvidenceId))
                issues.Add("anchor_evidence_missing");

            var key = vocal.AnchorId + "|" + playback.AnchorId;
            if (!seenPairs.Add(key)) issues.Add("anchor_pair_duplicate");
        }
    }

    private static void ValidateAnchor(
        MusicalAnchor anchor,
        VocalToInstrumentalRecordingIdentity recording,
        string prefix,
        List<string> issues)
    {
        if (string.IsNullOrWhiteSpace(anchor.AnchorId)) issues.Add(prefix + "_id_missing");
        if (!double.IsFinite(anchor.TimeSeconds) || anchor.TimeSeconds < 0 ||
            !double.IsFinite(recording.DurationSeconds) || anchor.TimeSeconds >= recording.DurationSeconds)
            issues.Add(prefix + "_time_out_of_bounds");
        if (string.IsNullOrWhiteSpace(anchor.SectionId) ||
            string.IsNullOrWhiteSpace(anchor.OccurrenceId) ||
            string.IsNullOrWhiteSpace(anchor.Layer) ||
            string.IsNullOrWhiteSpace(anchor.EventKind))
            issues.Add(prefix + "_identity_incomplete");
    }

    private static bool SameMusicalIdentity(MusicalAnchor left, MusicalAnchor right) =>
        string.Equals(left.SectionId, right.SectionId, StringComparison.Ordinal) &&
        string.Equals(left.OccurrenceId, right.OccurrenceId, StringComparison.Ordinal) &&
        string.Equals(left.Layer, right.Layer, StringComparison.Ordinal) &&
        string.Equals(left.EventKind, right.EventKind, StringComparison.Ordinal);

    private static void ValidateSegments(VocalToInstrumentalMapBundle bundle, List<string> issues)
    {
        var vocalDuration = bundle.VocalRecording.DurationSeconds;
        var playbackDuration = bundle.PlaybackRecording.DurationSeconds;
        double previousVocalEnd = -1;
        double previousPlaybackEnd = -1;
        string? previousSection = null;
        string? previousOccurrence = null;
        string? previousLayer = null;

        foreach (var segment in bundle.Segments)
        {
            if (segment is null)
            {
                issues.Add("segment_missing");
                continue;
            }

            if (!double.IsFinite(segment.VocalStartSeconds) ||
                !double.IsFinite(segment.VocalEndSeconds) ||
                segment.VocalStartSeconds < 0 ||
                segment.VocalEndSeconds <= segment.VocalStartSeconds ||
                segment.VocalEndSeconds > vocalDuration)
                issues.Add("vocal_segment_bounds_invalid");

            if (!double.IsFinite(segment.PlaybackStartSeconds) ||
                !double.IsFinite(segment.PlaybackEndSeconds) ||
                segment.PlaybackStartSeconds < 0 ||
                segment.PlaybackEndSeconds <= segment.PlaybackStartSeconds ||
                segment.PlaybackEndSeconds > playbackDuration)
                issues.Add("playback_segment_bounds_invalid");

            // Compare the incoming segment with the *previous* segment before advancing
            // either cursor. Updating the cursors first would compare each start with its own end
            // and make every identity transition impossible to validate.
            var priorVocalEnd = previousVocalEnd;
            var priorPlaybackEnd = previousPlaybackEnd;
            if (segment.VocalStartSeconds < priorVocalEnd)
                issues.Add("vocal_segments_overlap_or_regress");
            if (segment.PlaybackStartSeconds < priorPlaybackEnd)
                issues.Add("playback_segments_overlap_or_regress");

            if (string.IsNullOrWhiteSpace(segment.SectionId) ||
                string.IsNullOrWhiteSpace(segment.OccurrenceId) ||
                string.IsNullOrWhiteSpace(segment.Layer))
            {
                issues.Add("segment_identity_incomplete");
            }
            else if (previousSection is not null &&
                     (segment.SectionId != previousSection ||
                      segment.OccurrenceId != previousOccurrence ||
                      segment.Layer != previousLayer))
            {
                if (segment.VocalStartSeconds <= priorVocalEnd ||
                    segment.PlaybackStartSeconds <= priorPlaybackEnd)
                    issues.Add("segment_identity_transition_not_separated");
            }

            previousVocalEnd = segment.VocalEndSeconds;
            previousPlaybackEnd = segment.PlaybackEndSeconds;
            previousSection = segment.SectionId;
            previousOccurrence = segment.OccurrenceId;
            previousLayer = segment.Layer;

            if (segment.IsMapped && !string.IsNullOrWhiteSpace(segment.UnmatchedReason))
                issues.Add("mapped_segment_has_unmatched_reason");
            if (!segment.IsMapped && string.IsNullOrWhiteSpace(segment.UnmatchedReason))
                issues.Add("unmatched_segment_reason_missing");
        }
    }
}
