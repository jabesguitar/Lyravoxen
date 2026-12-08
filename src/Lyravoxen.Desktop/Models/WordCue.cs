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
    /// <summary>Musical section identity used to avoid cross-matching repeated choruses.</summary>
    public string SectionId { get; set; } = "";
    /// <summary>Concrete occurrence identity, for example chorus_01 versus chorus_02.</summary>
    public string OccurrenceId { get; set; } = "";
    /// <summary>Vocal layer identity, for example lead, backing_1 or adlib.</summary>
    public string Layer { get; set; } = "";

    public bool IsValid =>
        double.IsFinite(StartSeconds) &&
        double.IsFinite(EndSeconds) &&
        StartSeconds >= 0 &&
        EndSeconds > StartSeconds &&
        double.IsFinite(Confidence) && Confidence >= 0 && Confidence <= 1 &&
        !string.IsNullOrWhiteSpace(Text);
}
