using Lyravoxen.Services;

namespace Lyravoxen.OfflineTests;

internal static class PlaybackReferenceMapperTests
{
    public static void Run()
    {
        var valid = new[]
        {
            new PlaybackReferenceAnchor(1, 1.4, "verse", "verse_01"),
            new PlaybackReferenceAnchor(3, 3.4, "verse", "verse_01"),
            new PlaybackReferenceAnchor(5, 5.4, "chorus", "chorus_01"),
            new PlaybackReferenceAnchor(7, 7.4, "chorus", "chorus_01")
        };
        var mapped = PlaybackReferenceMapper.Build(valid);
        Check(mapped.IsComparable && mapped.NeedsReview && mapped.Anchors.Count == 4,
            "14.3A accepts a monotonic reference-to-playback diagnostic map");
        Check(mapped.MedianOffsetMilliseconds == 400 && mapped.MaximumResidualMilliseconds == 0,
            "14.3A measures constant offset without fabricating word cues");

        var drift = valid.Select((a, i) => a with { PlaybackSeconds = a.PlaybackSeconds + i * 0.15 }).ToArray();
        var driftReport = PlaybackReferenceMapper.Build(drift);
        Check(driftReport.IsComparable && driftReport.NeedsReview &&
              driftReport.MaximumResidualMilliseconds > 0,
            "14.3A exposes non-constant offset as measurable residual drift");

        var repeatedChorus = valid.Select(a => a with
        {
            OccurrenceId = a.SectionId == "chorus" ? "chorus_02" : a.OccurrenceId
        }).ToArray();
        var occurrences = PlaybackReferenceMapper.Build(repeatedChorus);
        Check(occurrences.IsComparable && occurrences.Anchors[2].OccurrenceId == "chorus_02",
            "14.3A preserves repeated section occurrence identity");

        var reversed = valid.Reverse().ToArray();
        var rejected = PlaybackReferenceMapper.Build(reversed);
        Check(!rejected.IsComparable && rejected.ReasonCode == "non_monotonic_or_discontinuous_path",
            "14.3A rejects non-monotonic temporal mapping");

        var sparse = valid.Take(2).ToArray();
        Check(!PlaybackReferenceMapper.Build(sparse).IsComparable,
            "14.3A abstains when anchor coverage is insufficient");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        Console.WriteLine("PASS: " + message);
    }
}