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
    /// <summary>Mensagem transitória de revisão de identidade; não faz parte da ficha persistida.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string SyncReviewMessage { get; set; } = "";
    public string VideoId { get; set; } = "";
    public string Title { get; set; } = "";
    public string TrackName { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Composer { get; set; } = "";
    /// <summary>Fingerprint local do áudio, cacheado para evitar decodificação repetida.</summary>
    public string AudioContentHash { get; set; } = "";
    /// <summary>Assinatura temporal grossa do arranjo; usada apenas para descobrir candidatos.</summary>
    public string ArrangementHash { get; set; } = "";
    /// <summary>Sequência cromática detalhada; nunca valida nem aplica sincronização automaticamente.</summary>
    public string ArrangementFeatures { get; set; } = "";
    public long AudioContentHashFileLength { get; set; }
    public long AudioContentHashLastWriteUtcTicks { get; set; }
    /// <summary>Copyright e editora informados pela fonte, especialmente CCLI SongSelect.</summary>
    public string CopyrightNotice { get; set; } = "";
    /// <summary>Número CCLI associado ao texto importado, quando existe.</summary>
    public string CcliSongNumber { get; set; } = "";
    public string Url { get; set; } = "";
    public bool IsOffline { get; set; }
    public string? LocalPath { get; set; }
    public string? Format { get; set; }
    // Full editable lyric saved independently from its optional timing cues.
    public string FullLyrics { get; set; } = "";
    public List<LyricCue> Cues { get; set; } = new();
    // Estrutura-fonte e ocorrências de execução: refrões podem reaparecer sem duplicar o texto.
    public List<LyricsSectionBlock> Sections { get; set; } = new();
    public List<LyricsExecutionOccurrence> ExecutionOrder { get; set; } = new();
    public List<LyricsTimelineAdjustment> TimelineAdjustments { get; set; } = new();
    /// <summary>Revisão única da última letra salva, usada para evitar reenvios duplicados.</summary>
    public string LyricsRevision { get; set; } = "";
    // Committed with the library, not the remote/cloud profile. Null means no pending archive write.
    public LyricsArchiveWriteIntent? PendingLyricsArchive { get; set; };

    /// <summary>Instante UTC da última alteração de letra, separado de SavedAt (que é local).</summary>
    public DateTime? LyricsModifiedAtUtc { get; set; }
    /// <summary>Identificador estável do aparelho que produziu a revisão.</summary>
    public string LyricsModifiedByDevice { get; set; } = "";
    /// <summary>Quando a letra/sincronia foi salva pela última vez (para mostrar as músicas salvas mais recentes).</summary>
    public DateTime SavedAt { get; set; }
    /// <summary>Data limite da cópia local importada; metadados e letra permanecem após expirar.</summary>
    public DateTime? OfflineExpiresAt { get; set; }
    /// <summary>Última posição conhecida para retomar a mesma gravação offline.</summary>
    public double LastPlaybackPositionSeconds { get; set; }
}

public sealed record LyricsArchiveWriteIntent(string Destination, string ExpectedDigest, string TargetDigest);
