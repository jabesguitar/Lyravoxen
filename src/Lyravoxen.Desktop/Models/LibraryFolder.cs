using Lyravoxen.Models;

namespace Lyravoxen.Models;

public sealed class LibraryFolder
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public List<LibraryVideo> Videos { get; set; } = new();
}

public sealed class LibraryVideo
{
    public string VideoId { get; set; } = "";
    public string Title { get; set; } = "";
    public string TrackName { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Composer { get; set; } = "";
    public string Url { get; set; } = "";
    public bool IsOffline { get; set; }
    public string? LocalPath { get; set; }
    public string? Format { get; set; }
    /// <summary>Fingerprint of normalized decoded local audio; cached to avoid repeated decoding.</summary>
    public string AudioContentHash { get; set; } = "";
    /// <summary>Stable coarse temporal chroma identity retained for compatibility and diagnostics.</summary>
    public string ArrangementHash { get; set; } = "";
    /// <summary>Fine temporal chroma sequence used only for similarity-based candidate discovery, never auto-application.</summary>
    public string ArrangementFeatures { get; set; } = "";
    public long AudioContentHashFileLength { get; set; }
    public long AudioContentHashLastWriteUtcTicks { get; set; }
    // Full editable lyric saved independently from its optional timing cues.
    public string FullLyrics { get; set; } = "";
    public List<LyricCue> Cues { get; set; } = new();
    /// <summary>Quando a letra/sincronia foi salva pela última vez (para mostrar as músicas salvas mais recentes).</summary>
    public DateTime SavedAt { get; set; }
}
