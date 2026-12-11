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
        var stableOffset = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(1, 2, "verse", "v1"),
            new PlaybackReferenceAnchor(3, 4, "verse", "v1"),
            new PlaybackReferenceAnchor(5, 6, "chorus", "c1"),
            new PlaybackReferenceAnchor(7, 8, "chorus", "c1")
        });
        Check(stableOffset.IsComparable && stableOffset.NeedsReview &&
              Math.Abs(stableOffset.MedianOffsetMilliseconds!.Value - 1000) < 0.001 &&
              stableOffset.DriftMillisecondsPerMinute.HasValue &&
              Math.Abs(stableOffset.DriftMillisecondsPerMinute.Value) < 0.001 &&
              Math.Abs(stableOffset.P95ResidualMilliseconds!.Value) < 0.001 &&
              Math.Abs(stableOffset.MaximumResidualMilliseconds!.Value) < 0.001,
            "14.3D-B1 mede offset estável, P95, máximo e drift nulo mantendo revisão humana");

        var driftingOffset = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(1, 2.0, "verse", "v1"),
            new PlaybackReferenceAnchor(3, 4.1, "verse", "v1"),
            new PlaybackReferenceAnchor(5, 6.2, "chorus", "c1"),
            new PlaybackReferenceAnchor(7, 8.3, "chorus", "c1")
        });
        Check(driftingOffset.IsComparable && driftingOffset.DriftMillisecondsPerMinute.HasValue &&
              Math.Abs(driftingOffset.DriftMillisecondsPerMinute.Value - 3000) < 0.01 &&
              driftingOffset.MaximumResidualMilliseconds > 0,
            "14.3D-B1 quantifica deriva linear conhecida em ms/min e resíduos");

        var excessiveGap = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(1, 2, "verse", "v1"),
            new PlaybackReferenceAnchor(3, 4, "verse", "v1"),
            new PlaybackReferenceAnchor(30, 31, "chorus", "c1"),
            new PlaybackReferenceAnchor(32, 33, "chorus", "c1")
        });
        Check(!excessiveGap.IsComparable &&
              excessiveGap.ReasonCode == "non_monotonic_or_discontinuous_path",
            "14.3D-B1 abstém diante de lacuna excessiva entre âncoras");

    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
