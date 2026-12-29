namespace Lyravoxen.Models;

public sealed class LibraryVideo
{
    public string? LocalPath { get; set; }
    public string AudioContentHash { get; set; } = "";
    public long AudioContentHashFileLength { get; set; }
    public long AudioContentHashLastWriteUtcTicks { get; set; }
    public string ArrangementHash { get; set; } = "";
    public string ArrangementFeatures { get; set; } = "";
    public string TrackName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Composer { get; set; } = "";
}
