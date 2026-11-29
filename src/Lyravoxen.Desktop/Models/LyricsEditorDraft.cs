namespace Lyravoxen.Models;

/// <summary>
/// Isolated, mutable editor snapshot. It never writes through to LibraryVideo until CommitTo is called.
/// </summary>
public sealed class LyricsEditorDraft
{
    public string TrackName { get; set; } = "";
    public string Composer { get; set; } = "";
    public string CopyrightNotice { get; set; } = "";
    public string CcliSongNumber { get; set; } = "";
    public string Artist { get; set; } = "";
    public string FullLyrics { get; set; } = "";
    public List<LyricCue> Cues { get; set; } = new();
    public List<LyricsSectionBlock> Sections { get; set; } = new();
    public List<LyricsExecutionOccurrence> ExecutionOrder { get; set; } = new();
    public List<LyricsTimelineAdjustment> TimelineAdjustments { get; set; } = new();

    public static LyricsEditorDraft From(LibraryVideo source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new LyricsEditorDraft
        {
            TrackName = source.TrackName ?? "",
            Composer = source.Composer ?? "",
            CopyrightNotice = source.CopyrightNotice ?? "",
            CcliSongNumber = source.CcliSongNumber ?? "",
            Artist = source.Artist ?? "",
            FullLyrics = source.FullLyrics ?? "",
            Cues = source.Cues.Select(CloneCue).ToList(),
            Sections = source.Sections.Select(CloneSection).ToList(),
            ExecutionOrder = source.ExecutionOrder.Select(CloneOccurrence).ToList(),
            TimelineAdjustments = source.TimelineAdjustments.Select(CloneAdjustment).ToList()
        };
    }

    /// <summary>Commits a complete snapshot to the target. Call only from the explicit Save action.</summary>
    public void CommitTo(LibraryVideo target)
    {
        ArgumentNullException.ThrowIfNull(target);
        target.TrackName = TrackName ?? "";
        target.Composer = Composer ?? "";
        target.CopyrightNotice = CopyrightNotice ?? "";
        target.CcliSongNumber = CcliSongNumber ?? "";
        target.Artist = Artist ?? "";
        target.FullLyrics = FullLyrics ?? "";
        target.Cues = Cues.Select(CloneCue).ToList();
        target.Sections = Sections.Select(CloneSection).ToList();
        target.ExecutionOrder = ExecutionOrder.Select(CloneOccurrence).ToList();
        target.TimelineAdjustments = TimelineAdjustments.Select(CloneAdjustment).ToList();
    }

    private static LyricCue CloneCue(LyricCue cue) => new()
    {
        Seconds = cue.Seconds,
        Text = cue.Text,
        SectionId = cue.SectionId,
        OccurrenceIndex = cue.OccurrenceIndex,
        SourceLineIndex = cue.SourceLineIndex,
        Confidence = cue.Confidence,
        NeedsReview = cue.NeedsReview,
        IsManual = cue.IsManual
    };

    private static LyricsSectionBlock CloneSection(LyricsSectionBlock section) => new()
    {
        SectionId = section.SectionId,
        Label = section.Label,
        Kind = section.Kind,
        SourceIndex = section.SourceIndex,
        Lines = new List<string>(section.Lines),
        RepeatCount = section.RepeatCount,
        OccurrenceCount = section.OccurrenceCount,
        ExplicitlyLabeled = section.ExplicitlyLabeled,
        NeedsReview = section.NeedsReview
    };

    private static LyricsExecutionOccurrence CloneOccurrence(LyricsExecutionOccurrence occurrence) => new()
    {
        SectionId = occurrence.SectionId,
        Label = occurrence.Label,
        Kind = occurrence.Kind,
        OccurrenceIndex = occurrence.OccurrenceIndex,
        SourceIndex = occurrence.SourceIndex,
        LineOrder = new List<int>(occurrence.LineOrder)
    };

    private static LyricsTimelineAdjustment CloneAdjustment(LyricsTimelineAdjustment adjustment) => new()
    {
        SectionId = adjustment.SectionId,
        OccurrenceIndex = adjustment.OccurrenceIndex,
        SourceLineIndex = adjustment.SourceLineIndex,
        AnchorOrderIndex = adjustment.AnchorOrderIndex,
        DeltaSeconds = adjustment.DeltaSeconds
    };
}
