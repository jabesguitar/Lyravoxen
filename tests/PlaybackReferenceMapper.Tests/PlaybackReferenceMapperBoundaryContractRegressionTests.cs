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

        Check(PlaybackReferenceMapper.TryMapOccurrenceInterval(map, "verse", "verse-1", 0, 5,
                  out var intervalStart, out var intervalEnd) &&
              Math.Abs(intervalStart - 0.5) < 0.000001 && Math.Abs(intervalEnd - 5.7) < 0.000001,
            "shared engine maps exact occurrence endpoints without a UI");
        Check(!PlaybackReferenceMapper.TryMapOccurrenceInterval(map, "verse", "verse-1", 4, 11, out _, out _) &&
              !PlaybackReferenceMapper.TryMapOccurrenceInterval(map, "chorus", "verse-1", 0, 5, out _, out _) &&
              !PlaybackReferenceMapper.TryMapOccurrenceInterval(map, "verse", "verse-1", double.NaN, 5, out _, out _) &&
              !PlaybackReferenceMapper.TryMapOccurrenceInterval(map with { NeedsReview = false }, "verse", "verse-1", 0, 5, out _, out _),
            "shared engine rejects cross-occurrence, wrong identity, invalid interval and invalid diagnostic state");

        var mutableAnchors = map.Anchors.ToList();
        Check(PlaybackReferenceMapper.TryCreateOccurrenceIntervalMapper(map with { Anchors = mutableAnchors },
                  out var transfer) && transfer is not null,
            "shared engine validates and indexes occurrence anchors once");
        mutableAnchors.Clear();
        for (var i = 0; i < 100; i++)
        {
            var start = i / 100d;
            Check(transfer!("verse", "verse-1", start, start + .1, out var mappedStart, out var mappedEnd) &&
                  Math.Abs(mappedStart - (.5 + start * 1.04)) < 1e-9 &&
                  Math.Abs(mappedEnd - (.5 + (start + .1) * 1.04)) < 1e-9,
                "indexed interval lookup retains validated snapshot " + i);
        }
        Check(!transfer!("verse", "verse-1", 4, 11, out _, out _) &&
              !PlaybackReferenceMapper.TryCreateOccurrenceIntervalMapper(map with { Anchors = mutableAnchors }, out _),
            "indexed mapper rejects gap crossing and invalid source");
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var observed = false;
        try { PlaybackReferenceMapper.TryCreateOccurrenceIntervalMapper(map, out _, cancelled.Token); }
        catch (OperationCanceledException) { observed = true; }
        Check(observed, "indexed mapper respects cancellation before building");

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

        // V438-P18: a stanza longer than the 20 s continuity bound is still one continuous
        // occurrence; only the jump BETWEEN occurrences is bounded.
        var longStanzas = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 1.0, "verse", "verse-long"),
            new PlaybackReferenceAnchor(30, 31.0, "verse", "verse-long"),
            new PlaybackReferenceAnchor(32, 33.0, "chorus", "chorus-long"),
            new PlaybackReferenceAnchor(62, 63.0, "chorus", "chorus-long")
        });
        Check(longStanzas.IsComparable && longStanzas.NeedsReview &&
              PlaybackReferenceMapper.TryMapPlaybackSeconds(longStanzas, 15, out var midLong) &&
              Math.Abs(midLong - 16.0) < 0.000001 &&
              PlaybackReferenceMapper.TryMapOccurrenceInterval(longStanzas, "chorus", "chorus-long", 40, 50,
                  out var longStart, out var longEnd) &&
              Math.Abs(longStart - 41.0) < 0.000001 && Math.Abs(longEnd - 51.0) < 0.000001,
            "V438-P18 keeps a diagnostic map when each matched stanza lasts longer than the continuity bound");

        var longStanzaThenJump = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 1.0, "verse", "verse-long"),
            new PlaybackReferenceAnchor(30, 31.0, "verse", "verse-long"),
            new PlaybackReferenceAnchor(60, 61.0, "chorus", "chorus-long"),
            new PlaybackReferenceAnchor(90, 91.0, "chorus", "chorus-long")
        });
        Check(!longStanzaThenJump.IsComparable &&
              longStanzaThenJump.ReasonCode == "non_monotonic_or_discontinuous_path",
            "V438-P18 still rejects a gap beyond the continuity bound between two different occurrences");

        var longStanzaBackwards = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 1.0, "verse", "verse-long"),
            new PlaybackReferenceAnchor(30, 0.5, "verse", "verse-long"),
            new PlaybackReferenceAnchor(32, 33.0, "chorus", "chorus-long"),
            new PlaybackReferenceAnchor(62, 63.0, "chorus", "chorus-long")
        });
        Check(!longStanzaBackwards.IsComparable &&
              longStanzaBackwards.ReasonCode == "non_monotonic_or_discontinuous_path",
            "V438-P18 still rejects a long stanza whose playback anchors go backwards");

        // V438-P20: a monotonic path may still hold the playback while the reference advances.
        // Endpoint anchors of a 28 s stanza spanning only 10.5 s of playback (0.375x) must not
        // be accepted as a comparable diagnostic map.
        var compressedStanza = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(10, 33.0, "verse", "verse-held"),
            new PlaybackReferenceAnchor(38, 43.5, "verse", "verse-held"),
            new PlaybackReferenceAnchor(42, 48.0, "chorus", "chorus-held"),
            new PlaybackReferenceAnchor(77, 82.5, "chorus", "chorus-held"),
            new PlaybackReferenceAnchor(81, 86.5, "bridge", "bridge-held"),
            new PlaybackReferenceAnchor(109, 113.5, "bridge", "bridge-held")
        });
        Check(!compressedStanza.IsComparable &&
              compressedStanza.ReasonCode == "occurrence_duration_ratio_out_of_range" &&
              !PlaybackReferenceMapper.TryMapOccurrenceInterval(compressedStanza, "verse", "verse-held", 10, 38, out _, out _),
            "V438-P20 rejects a long stanza compressed to about 0.375x of its reference duration");

        var stretchedStanza = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.0, "verse", "verse-stretched"),
            new PlaybackReferenceAnchor(20, 32.0, "verse", "verse-stretched"),
            new PlaybackReferenceAnchor(22, 34.0, "chorus", "chorus-stretched"),
            new PlaybackReferenceAnchor(42, 54.0, "chorus", "chorus-stretched")
        });
        Check(!stretchedStanza.IsComparable &&
              stretchedStanza.ReasonCode == "occurrence_duration_ratio_out_of_range",
            "V438-P20 rejects a long stanza stretched to 1.6x of its reference duration");

        // Moderate tempo difference (0.84x) and a later anchor whose playback time is earlier
        // than its reference time, while playback itself keeps moving forward, stay comparable.
        var moderateAndLagging = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(10, 10.0, "verse", "verse-moderate"),
            new PlaybackReferenceAnchor(38, 33.5, "verse", "verse-moderate"),
            new PlaybackReferenceAnchor(42, 37.5, "chorus", "chorus-moderate"),
            new PlaybackReferenceAnchor(77, 72.5, "chorus", "chorus-moderate"),
            new PlaybackReferenceAnchor(81, 76.5, "bridge", "bridge-moderate"),
            new PlaybackReferenceAnchor(109, 105.0, "bridge", "bridge-moderate")
        });
        Check(moderateAndLagging.IsComparable && moderateAndLagging.NeedsReview &&
              PlaybackReferenceMapper.TryMapOccurrenceInterval(moderateAndLagging, "verse", "verse-moderate", 10, 38,
                  out var moderateStart, out var moderateEnd) &&
              Math.Abs(moderateStart - 10.0) < 0.000001 && Math.Abs(moderateEnd - 33.5) < 0.000001,
            "V438-P20 keeps a monotonic map whose stanza tempo ratio stays near 0.84x");

        var forwardLag = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(10, 10.5, "verse", "verse-lag"),
            new PlaybackReferenceAnchor(38, 38.5, "verse", "verse-lag"),
            new PlaybackReferenceAnchor(42, 42.5, "chorus", "chorus-lag"),
            new PlaybackReferenceAnchor(77, 77.5, "chorus", "chorus-lag"),
            new PlaybackReferenceAnchor(81, 79.5, "bridge", "bridge-lag"),
            new PlaybackReferenceAnchor(109, 109.5, "bridge", "bridge-lag")
        });
        Check(forwardLag.IsComparable && forwardLag.NeedsReview &&
              PlaybackReferenceMapper.TryMapOccurrenceInterval(forwardLag, "bridge", "bridge-lag", 81, 109,
                  out var lagStart, out var lagEnd) &&
              Math.Abs(lagStart - 79.5) < 0.000001 && Math.Abs(lagEnd - 109.5) < 0.000001,
            "V438-P20 keeps a map where playback lags the reference clock but never steps backwards");

        // Short spans are left alone: frame quantization can dominate a few seconds.
        var shortSpan = PlaybackReferenceMapper.Build(new[]
        {
            new PlaybackReferenceAnchor(0, 0.0, "verse", "verse-short"),
            new PlaybackReferenceAnchor(4, 1.0, "verse", "verse-short"),
            new PlaybackReferenceAnchor(6, 3.0, "chorus", "chorus-short"),
            new PlaybackReferenceAnchor(12, 9.0, "chorus", "chorus-short")
        });
        Check(shortSpan.IsComparable && shortSpan.ReasonCode == "diagnostic_map_requires_acoustic_validation",
            "V438-P20 does not judge the duration ratio of spans shorter than 8 seconds");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
