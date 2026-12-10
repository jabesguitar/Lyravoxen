using Lyravoxen.Services;

internal static class PlaybackReferenceMapperTests
{
    public static void Run()
    {
        var anchors = new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 5.7, "verse", "verse-1"),
            new PlaybackReferenceAnchor(10, 11.0, "chorus", "chorus-1"),
            new PlaybackReferenceAnchor(15, 16.3, "chorus", "chorus-1")
        };
        var map = PlaybackReferenceMapper.Build(anchors);
        Check(map.IsComparable && map.NeedsReview && map.Anchors.Count == 4,
            "14.3A constrói mapa diagnóstico com âncoras monotônicas e mantém revisão humana");
        Check(PlaybackReferenceMapper.TryMapPlaybackSeconds(map, 12.5, out var mapped) &&
              Math.Abs(mapped - 13.65) < 0.001,
            "14.3C interpola tempo vocal para playback entre âncoras");
        Check(!PlaybackReferenceMapper.TryMapPlaybackSeconds(map, -0.1, out _) &&
              !PlaybackReferenceMapper.TryMapPlaybackSeconds(map, 15.1, out _),
            "14.3C proíbe extrapolação fora do intervalo observado");

        var reappearingOccurrence = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 5.7, "verse", "verse-1"),
            new PlaybackReferenceAnchor(10, 11.0, "chorus", "chorus-1"),
            new PlaybackReferenceAnchor(15, 16.3, "verse", "verse-1")
        });
        Check(!reappearingOccurrence.IsComparable &&
              reappearingOccurrence.ReasonCode == "occurrence_reappears_after_later_occurrence",
            "14.3A rejeita reutilização de identidade de ocorrência após avançar para outra");

        var conflictingSection = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "occurrence-1"),
            new PlaybackReferenceAnchor(5, 5.7, "chorus", "occurrence-1"),
            new PlaybackReferenceAnchor(10, 11.0, "bridge", "occurrence-2"),
            new PlaybackReferenceAnchor(15, 16.3, "bridge", "occurrence-2")
        });
        Check(!conflictingSection.IsComparable &&
              conflictingSection.ReasonCode == "occurrence_section_identity_conflict",
            "14.3A rejeita identidade de seção contraditória dentro da mesma ocorrência");

        var nonMonotonicPlayback = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 5.7, "verse", "verse-1"),
            new PlaybackReferenceAnchor(10, 5.6, "chorus", "chorus-1"),
            new PlaybackReferenceAnchor(15, 16.3, "chorus", "chorus-1")
        });
        Check(!nonMonotonicPlayback.IsComparable &&
              nonMonotonicPlayback.ReasonCode == "non_monotonic_or_discontinuous_path",
            "14.3A rejeita transferência que retrocede no playback");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
