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

    // Background preparation must not lose section/occurrence identity,
    // timeline adjustments or lyric revision, nor share mutable editor objects.
    internal static LibraryVideo CreatePreparationSnapshot(LibraryVideo source) => new()
    {
        VideoId = source.VideoId, Title = source.Title, TrackName = source.TrackName,
        Artist = source.Artist, Composer = source.Composer, Url = source.Url,
        IsOffline = source.IsOffline, LocalPath = source.LocalPath, Format = source.Format,
        AudioContentHash = source.AudioContentHash, ArrangementHash = source.ArrangementHash,
        ArrangementFeatures = source.ArrangementFeatures,
        AudioContentHashFileLength = source.AudioContentHashFileLength,
        AudioContentHashLastWriteUtcTicks = source.AudioContentHashLastWriteUtcTicks,
        CopyrightNotice = source.CopyrightNotice, CcliSongNumber = source.CcliSongNumber,
        FullLyrics = source.FullLyrics, LyricsRevision = source.LyricsRevision,
        LyricsModifiedAtUtc = source.LyricsModifiedAtUtc, LyricsModifiedByDevice = source.LyricsModifiedByDevice,
        Cues = (source.Cues ?? new List<LyricCue>()).Select(CloneCue).ToList(),
        Sections = (source.Sections ?? new List<LyricsSectionBlock>()).Select(CloneSection).ToList(),
        ExecutionOrder = (source.ExecutionOrder ?? new List<LyricsExecutionOccurrence>()).Select(CloneOccurrence).ToList(),
        TimelineAdjustments = (source.TimelineAdjustments ?? new List<LyricsTimelineAdjustment>()).Select(CloneAdjustment).ToList(),
        SavedAt = source.SavedAt, OfflineExpiresAt = source.OfflineExpiresAt,
        LastPlaybackPositionSeconds = source.LastPlaybackPositionSeconds
    };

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

// Restores only the fields changed by a lyrics save, preserving object identity,
// offline media paths, and unrelated playback metadata.
internal sealed class LyricsSaveRollback
{
    private readonly Action[] _restoreRecords;
    private readonly LibraryFolder[] _originalFolders;
    private readonly (LibraryFolder Folder, LibraryVideo[] Videos)[] _originalLists;

    internal LyricsSaveRollback(List<LibraryFolder> folders, LibraryVideo target)
    {
        _originalFolders = folders.ToArray();
        _originalLists = folders.Select(folder => (folder, folder.Videos.ToArray())).ToArray();
        _restoreRecords = folders.SelectMany(folder => folder.Videos)
            .Where(item => item.IsOffline == target.IsOffline &&
                (item.IsOffline
                    ? string.Equals(item.LocalPath, target.LocalPath, StringComparison.OrdinalIgnoreCase)
                    : string.Equals(item.VideoId, target.VideoId, StringComparison.Ordinal)))
            .Append(target).Distinct().Select(Capture).ToArray();
    }

    private static Action Capture(LibraryVideo record)
    {
        var draft = LyricsEditorDraft.From(record);
        var title = record.Title;
        var url = record.Url;
        var savedAt = record.SavedAt;
        var revision = record.LyricsRevision;
        var modifiedAt = record.LyricsModifiedAtUtc;
        var device = record.LyricsModifiedByDevice;
        var pendingArchive = record.PendingLyricsArchive;
        return () =>
        {
            draft.CommitTo(record);
            record.Title = title;
            record.Url = url;
            record.SavedAt = savedAt;
            record.LyricsRevision = revision;
            record.LyricsModifiedAtUtc = modifiedAt;
            record.LyricsModifiedByDevice = device;
            record.PendingLyricsArchive = pendingArchive;
        };
    }

    internal void Restore(List<LibraryFolder> folders)
    {
        foreach (var restore in _restoreRecords) restore();
        foreach (var entry in _originalLists)
        {
            entry.Folder.Videos.Clear();
            entry.Folder.Videos.AddRange(entry.Videos);
        }
        folders.Clear();
        folders.AddRange(_originalFolders);
    }
}
