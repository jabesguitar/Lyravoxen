using Lyravoxen.Models;

namespace Lyravoxen.Models;

public enum ProjectionTimingEvidence
{
    Unknown,
    Estimated,
    AcousticObserved
}

public enum ProjectionPlaybackState
{
    Unknown,
    Playing,
    Paused,
    Buffering,
    Cued,
    Ended
}

public enum ProjectionScheduleStatus
{
    ReadyToPrepare,
    NotDue,
    NotPlaying,
    InvalidIdentity,
    InvalidTimeline,
    UntrustedTiming,
    NoNextBlock,
    InvalidClock
}

public sealed record ValidatedProjectionCue(
    double StartSeconds,
    string Text,
    string SectionId,
    int OccurrenceIndex,
    bool NeedsReview = false);

public sealed record ProjectionScheduleRequest(
    string SessionId,
    string VideoId,
    string ExpectedSessionId,
    string ExpectedVideoId,
    string LyricsRevision,
    string ExpectedLyricsRevision,
    SyncProfileStatus ProfileStatus,
    ProjectionTimingEvidence TimingEvidence,
    ProjectionPlaybackState PlaybackState,
    double PlaybackSeconds,
    IReadOnlyList<ValidatedProjectionCue> Cues,
    int LinesPerBlock = 4,
    double TargetLeadSeconds = 1.0);

public sealed record ProjectionSchedulePlan(
    string SessionId,
    string VideoId,
    int CurrentBlockIndex,
    int NextBlockIndex,
    double NextBlockStartSeconds,
    double PrepareAtPlaybackSeconds,
    double TargetLeadSeconds,
    double ObservedLeadAtDecisionSeconds);

public sealed record ProjectionScheduleResult(
    ProjectionScheduleStatus Status,
    ProjectionSchedulePlan? Plan,
    string ReasonCode);

public sealed record ProjectionScheduleTelemetry(
    double TargetLeadSeconds,
    double ActualLeadSeconds,
    double LeadDeltaSeconds,
    bool PreparedEarly,
    bool PreparedLate,
    bool MissedTarget);
