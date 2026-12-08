namespace Lyravoxen.Models;

/// <summary>Estado de uma análise. Concluída não significa necessariamente validada.</summary>
public enum SyncProfileStatus
{
    Prepared,
    NeedsReview,
    Validated
}

/// <summary>
/// Perfil persistível de sincronização por arranjo/gravação.
/// Perfis diferentes da mesma composição não devem sobrescrever uns aos outros.
/// </summary>
public sealed class SyncProfile
{
    public int SchemaVersion { get; set; } = 2;
    /// <summary>Expected lyric word count used to prevent validating incomplete word timelines.</summary>
    public int ExpectedWordCount { get; set; }
    public string ProfileId { get; set; } = Guid.NewGuid().ToString("N");
    public string CompositionKey { get; set; } = "";
    public string ArrangementFingerprint { get; set; } = "";
    /// <summary>Exact YouTube source ID fallback when no local audio file/hash exists.</summary>
    public string SourceVideoId { get; set; } = "";
    /// <summary>Player-reported source duration; source-ID reuse requires a 0.5s match.</summary>
    public double SourceDurationSeconds { get; set; }
    /// <summary>Fine temporal chroma feature sequence; similarity is candidate discovery only, never exact identity.</summary>
    public string ArrangementSignature { get; set; } = "";
    public string LyricsRevision { get; set; } = "";
    public string EngineVersion { get; set; } = "";
    public string ReferenceDescription { get; set; } = "";
    public SyncProfileStatus Status { get; set; } = SyncProfileStatus.Prepared;
    /// <summary>Média da similaridade textual das palavras alinhadas; não é confiança acústica.</summary>
    public double Confidence { get; set; }
    /// <summary>Average worker process CPU utilization; null means not measured.</summary>
    public double? AlignmentCpuPercent { get; set; }
    /// <summary>Worker process RSS after alignment in MB; this is not peak RSS.</summary>
    public double? AlignmentRamMb { get; set; }
    /// <summary>Wall-clock duration of the local alignment worker in seconds.</summary>
    public double? AlignmentElapsedSeconds { get; set; }
    /// <summary>Exact Hugging Face alignment model identifier used for this draft.</summary>
    public string AlignmentModel { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public List<WordCue> Words { get; set; } = new();
    public List<string> AppliedCorrections { get; set; } = new();
}
