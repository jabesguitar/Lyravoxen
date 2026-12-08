namespace Lyravoxen.Models;

/// <summary>
/// Sinais usados para reconhecer uma composição/arranjo sem depender
/// exclusivamente do título, do tom ou da duração total.
/// </summary>
public sealed class MusicFingerprint
{
    public string VideoId { get; set; } = "";
    public string TrackTitle { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Composer { get; set; } = "";
    public double? DurationSeconds { get; set; }
    /// <summary>SHA-256 of normalized decoded local audio; exact-content identity only.</summary>
    public string AudioContentHash { get; set; } = "";
    public string Chromaprint { get; set; } = "";
    /// <summary>Stable coarse temporal chroma identity; candidate discovery only.</summary>
    public string ArrangementHash { get; set; } = "";
    /// <summary>Fine temporal chroma sequence for bounded DTW candidate comparison; never exact identity.</summary>
    public string ArrangementFeatures { get; set; } = "";
    public double? EstimatedTempoBpm { get; set; }
    public string EstimatedKey { get; set; } = "";
    public DateTime CapturedAtUtc { get; set; } = DateTime.UtcNow;
}
