using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>
/// Pure pre-projection planner. It does not send lyrics to any renderer or mutate timelines.
/// A caller must establish profile validation and acoustic provenance before requesting a plan.
/// </summary>
public static class ValidatedProjectionScheduler
{
    private sealed record Line(double Seconds, string Text, string SectionId, int OccurrenceIndex);

    public static ProjectionScheduleResult Plan(ProjectionScheduleRequest? request)
    {
        if (request is null)
            return Reject(ProjectionScheduleStatus.InvalidIdentity, "request_missing");
        if (!string.Equals(request.SessionId, request.ExpectedSessionId, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(request.SessionId) ||
            !IsValidVideoId(request.VideoId) ||
            !string.Equals(request.VideoId, request.ExpectedVideoId, StringComparison.Ordinal) ||
            string.IsNullOrWhiteSpace(request.LyricsRevision) ||
            !string.Equals(request.LyricsRevision, request.ExpectedLyricsRevision, StringComparison.Ordinal))
            return Reject(ProjectionScheduleStatus.InvalidIdentity, "session_video_or_lyrics_revision_mismatch");

        if (request.PlaybackState != ProjectionPlaybackState.Playing)
            return Reject(ProjectionScheduleStatus.NotPlaying, "playback_not_confirmed_playing");
        if (!double.IsFinite(request.PlaybackSeconds) || request.PlaybackSeconds < 0)
            return Reject(ProjectionScheduleStatus.InvalidClock, "playback_clock_invalid");
        if (!double.IsFinite(request.TargetLeadSeconds) ||
            request.TargetLeadSeconds <= 0 || request.TargetLeadSeconds > 5)
            return Reject(ProjectionScheduleStatus.InvalidClock, "target_lead_out_of_range");
        if (request.LinesPerBlock is < 1 or > 10)
            return Reject(ProjectionScheduleStatus.InvalidTimeline, "lines_per_block_out_of_range");
        if (request.ProfileStatus != SyncProfileStatus.Validated ||
            request.TimingEvidence != ProjectionTimingEvidence.AcousticObserved)
            return Reject(ProjectionScheduleStatus.UntrustedTiming, "validated_acoustic_timing_required");
        if (request.Cues is null || request.Cues.Count == 0)
            return Reject(ProjectionScheduleStatus.InvalidTimeline, "timeline_empty");
        if (request.Cues.Any(cue => cue is null || cue.NeedsReview ||
            !double.IsFinite(cue.StartSeconds) || cue.StartSeconds < 0 ||
            string.IsNullOrWhiteSpace(cue.Text)))
            return Reject(ProjectionScheduleStatus.UntrustedTiming, "timeline_contains_invalid_or_unreviewed_cue");

        var lines = ExpandLines(request.Cues);
        if (lines.Count == 0)
            return Reject(ProjectionScheduleStatus.InvalidTimeline, "timeline_has_no_renderable_lines");
        for (var i = 1; i < lines.Count; i++)
        {
            if (lines[i].Seconds < lines[i - 1].Seconds)
                return Reject(ProjectionScheduleStatus.InvalidTimeline, "timeline_not_monotonic");
            if (lines[i].Seconds == lines[i - 1].Seconds &&
                lines[i].SectionId == lines[i - 1].SectionId &&
                lines[i].OccurrenceIndex == lines[i - 1].OccurrenceIndex)
                return Reject(ProjectionScheduleStatus.InvalidTimeline, "duplicate_line_timestamp_in_same_occurrence");
        }

        var currentLineIndex = -1;
        for (var i = 0; i < lines.Count; i++)
        {
            if (lines[i].Seconds <= request.PlaybackSeconds)
                currentLineIndex = i;
            else
                break;
        }
        if (currentLineIndex < 0)
            return new ProjectionScheduleResult(ProjectionScheduleStatus.NotDue, null, "before_first_line");

        // Blocks are scoped to one section occurrence. Never carry a page across
        // verse/chorus boundaries or between repeated chorus occurrences.
        var currentLine = lines[currentLineIndex];
        var sectionStartIndex = currentLineIndex;
        while (sectionStartIndex > 0 &&
               string.Equals(lines[sectionStartIndex - 1].SectionId, currentLine.SectionId, StringComparison.Ordinal) &&
               lines[sectionStartIndex - 1].OccurrenceIndex == currentLine.OccurrenceIndex)
            sectionStartIndex--;

        var sectionEndIndex = currentLineIndex + 1;
        while (sectionEndIndex < lines.Count &&
               string.Equals(lines[sectionEndIndex].SectionId, currentLine.SectionId, StringComparison.Ordinal) &&
               lines[sectionEndIndex].OccurrenceIndex == currentLine.OccurrenceIndex)
            sectionEndIndex++;

        var currentBlockIndex = (currentLineIndex - sectionStartIndex) / request.LinesPerBlock;
        var nextBlockIndex = currentBlockIndex + 1;
        var nextBlockStartIndex = sectionStartIndex + nextBlockIndex * request.LinesPerBlock;
        if (nextBlockStartIndex >= sectionEndIndex)
        {
            // The next section/occurrence starts a fresh block. Never merge its
            // text into the current block, but keep the projection queue continuous.
            if (sectionEndIndex >= lines.Count)
                return Reject(ProjectionScheduleStatus.NoNextBlock, "no_next_block");
            nextBlockStartIndex = sectionEndIndex;
            nextBlockIndex = 0;
        }

        var nextLine = lines[nextBlockStartIndex];
        var prepareAt = Math.Max(0, nextLine.Seconds - request.TargetLeadSeconds);
        if (request.PlaybackSeconds < prepareAt)
            return new ProjectionScheduleResult(
                ProjectionScheduleStatus.NotDue, null, "next_block_prepare_window_not_reached");

        var plan = new ProjectionSchedulePlan(
            request.SessionId, request.VideoId, currentBlockIndex,
            nextBlockIndex, nextLine.Seconds, prepareAt,
            request.TargetLeadSeconds, nextLine.Seconds - request.PlaybackSeconds);
        return new ProjectionScheduleResult(
            ProjectionScheduleStatus.ReadyToPrepare, plan, "next_block_prepare_window_reached");
    }

    public static ProjectionScheduleTelemetry Measure(
        ProjectionSchedulePlan plan,
        double preparationPlaybackSeconds,
        double earlyToleranceSeconds = 0.15,
        double lateToleranceSeconds = 0.10)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (!double.IsFinite(preparationPlaybackSeconds) || preparationPlaybackSeconds < 0 ||
            !double.IsFinite(earlyToleranceSeconds) || earlyToleranceSeconds < 0 ||
            !double.IsFinite(lateToleranceSeconds) || lateToleranceSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(preparationPlaybackSeconds));

        var actualLead = plan.NextBlockStartSeconds - preparationPlaybackSeconds;
        var delta = actualLead - plan.TargetLeadSeconds;
        var early = delta > earlyToleranceSeconds;
        var late = delta < -lateToleranceSeconds;
        return new ProjectionScheduleTelemetry(
            plan.TargetLeadSeconds, actualLead, delta, early, late,
            preparationPlaybackSeconds > plan.NextBlockStartSeconds);
    }

    private static List<Line> ExpandLines(IReadOnlyList<ValidatedProjectionCue> cues)
    {
        var result = new List<Line>();
        foreach (var cue in cues)
        {
            var parts = (cue.Text ?? string.Empty)
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(value => value.Trim())
                .Where(value => value.Length > 0)
                .ToArray();
            foreach (var part in parts)
                result.Add(new Line(cue.StartSeconds, part, cue.SectionId ?? string.Empty, cue.OccurrenceIndex));
        }
        return result;
    }

    private static bool IsValidVideoId(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        System.Text.RegularExpressions.Regex.IsMatch(value, "^[A-Za-z0-9_-]{11}$");

    private static ProjectionScheduleResult Reject(ProjectionScheduleStatus status, string reason) =>
        new(status, null, reason);
}
