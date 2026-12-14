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

// Recover one coherent lyrics bundle. A matching video ID alone cannot justify
// joining a different text/section revision to the current recording's timings.
internal static class SavedLyricsBundleRecovery
{
    internal const string ConflictMessage = "As versões salvas da letra ou da ordem divergem; confira o Cadastro de Letras antes de usar outros tempos.";

    internal static bool SameText(string? left, string? right) =>
        string.Equals((left ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Trim(),
                      (right ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Trim(),
                      StringComparison.Ordinal);

    private static bool CompatibleStructure<T>(List<T> current, List<T> source) =>
        current.Count == 0 || string.Equals(System.Text.Json.JsonSerializer.Serialize(current),
            System.Text.Json.JsonSerializer.Serialize(source), StringComparison.Ordinal);

    internal static bool TryRecoverMissing(LibraryVideo target, LibraryVideo source, out bool conflict)
    {
        conflict = false;
        if (ReferenceEquals(target, source) || target.Cues.Count > 0 ||
            string.IsNullOrWhiteSpace(target.VideoId) ||
            !string.Equals(target.VideoId, source.VideoId, StringComparison.Ordinal) ||
            (source.Cues.Count == 0 && string.IsNullOrWhiteSpace(source.FullLyrics)))
            return false;

        var targetHasText = !string.IsNullOrWhiteSpace(target.FullLyrics);
        if (targetHasText && source.Cues.Count == 0) return false;
        if (target.PendingLyricsArchive is not null ||
            (targetHasText && !SameText(target.FullLyrics, source.FullLyrics)) ||
            !CompatibleStructure(target.Sections, source.Sections) ||
            !CompatibleStructure(target.ExecutionOrder, source.ExecutionOrder) ||
            !CompatibleStructure(target.TimelineAdjustments, source.TimelineAdjustments))
        {
            conflict = true;
            return false;
        }

        var draft = LyricsEditorDraft.From(source);
        target.FullLyrics = draft.FullLyrics;
        target.Cues = draft.Cues;
        target.Sections = draft.Sections;
        target.ExecutionOrder = draft.ExecutionOrder;
        target.TimelineAdjustments = draft.TimelineAdjustments;
        if (string.IsNullOrWhiteSpace(target.TrackName)) target.TrackName = draft.TrackName;
        if (string.IsNullOrWhiteSpace(target.Artist)) target.Artist = draft.Artist;
        if (string.IsNullOrWhiteSpace(target.Composer)) target.Composer = draft.Composer;
        if (string.IsNullOrWhiteSpace(target.CopyrightNotice)) target.CopyrightNotice = draft.CopyrightNotice;
        if (string.IsNullOrWhiteSpace(target.CcliSongNumber)) target.CcliSongNumber = draft.CcliSongNumber;
        return true;
    }
}
