using Lyravoxen.Services;

internal static class PlaybackReferenceMapperBoundaryContractRegressionTests
{
    public static void Run()
    {
        var map = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 5.7, "verse", "verse-1"),
            new PlaybackReferenceAnchor(10, 11.0, "chorus", "chorus-1"),
            new PlaybackReferenceAnchor(15, 16.3, "chorus", "chorus-1")
        });

        Check(map.IsComparable && map.NeedsReview,
            "14F.5 mapper remains diagnostic and review-only");
        Check(PlaybackReferenceMapper.TryMapPlaybackSeconds(map, 0, out var first) &&
              Math.Abs(first - 0.5) < 0.000001,
            "14F.5 interpolation includes the first anchor boundary");
        Check(PlaybackReferenceMapper.TryMapPlaybackSeconds(map, 15, out var last) &&
              Math.Abs(last - 16.3) < 0.000001,
            "14F.5 interpolation includes the final anchor boundary");
        Check(!PlaybackReferenceMapper.TryMapPlaybackSeconds(null, 5, out _) &&
              !PlaybackReferenceMapper.TryMapPlaybackSeconds(
                  map with { IsComparable = false }, 5, out _),
            "14F.5 rejects null and non-comparable maps");
        Check(!PlaybackReferenceMapper.TryMapPlaybackSeconds(map, double.NaN, out _) &&
              !PlaybackReferenceMapper.TryMapPlaybackSeconds(map, double.PositiveInfinity, out _),
            "14F.5 rejects non-finite reference timestamps");

        var insufficient = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 5.7, "verse", "verse-1"),
            new PlaybackReferenceAnchor(10, 11, "chorus", "chorus-1")
        });
        Check(!insufficient.IsComparable && insufficient.ReasonCode == "insufficient_anchors" &&
              !PlaybackReferenceMapper.TryMapPlaybackSeconds(insufficient, 5, out _),
            "14F.5 refuses maps below the minimum anchor count");

        var discontinuous = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.5, "verse", "verse-1"),
            new PlaybackReferenceAnchor(5, 5.7, "verse", "verse-1"),
            new PlaybackReferenceAnchor(30, 31, "chorus", "chorus-1"),
            new PlaybackReferenceAnchor(35, 36, "chorus", "chorus-1")
        });
        Check(!discontinuous.IsComparable &&
              discontinuous.ReasonCode == "non_monotonic_or_discontinuous_path",
            "14F.5 rejects anchor gaps beyond the mapper continuity bound");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
