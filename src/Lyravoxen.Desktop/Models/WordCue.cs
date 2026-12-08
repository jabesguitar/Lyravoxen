namespace Lyravoxen.Models;

/// <summary>
/// Palavra temporizada. Mantém início e fim separados para permitir
/// projeção por palavra sem quebrar as frases legadas (LyricCue).
/// </summary>
public sealed class WordCue
{
    public double StartSeconds { get; set; }
    public double EndSeconds { get; set; }
    public string Text { get; set; } = "";
    /// <summary>Score de similaridade textual do alinhamento; não é confiança acústica nem probabilidade.</summary>
    public double Confidence { get; set; } = 1.0;
    /// <summary>Score bruto informado pelo backend acústico; não é probabilidade nem substitui revisão humana.</summary>
    public double? AlignmentScore { get; set; }
    /// <summary>Stable musical section identity, normalized from the lyric header.</summary>
    public string SectionId { get; set; } = "";
    /// <summary>Concrete occurrence of that section, distinct across repeated choruses.</summary>
    public string OccurrenceId { get; set; } = "";
    /// <summary>Vocal layer identity; reference lyrics default to lead.</summary>
    public string Layer { get; set; } = "";

    public bool IsValid =>
        double.IsFinite(StartSeconds) &&
        double.IsFinite(EndSeconds) &&
        StartSeconds >= 0 &&
        EndSeconds > StartSeconds &&
        double.IsFinite(Confidence) && Confidence >= 0 && Confidence <= 1 &&
        !string.IsNullOrWhiteSpace(Text);
}
