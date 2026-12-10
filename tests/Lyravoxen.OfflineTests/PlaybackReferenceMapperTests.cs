using Lyravoxen.Services;

namespace Lyravoxen.OfflineTests;

internal static class PlaybackReferenceMapperTests
{
    public static void Run(Action<bool, string> assert)
    {
        var valid = new[]
        {
            new PlaybackReferenceAnchor(1, 1.4, "verse", "verse_01"),
            new PlaybackReferenceAnchor(3, 3.4, "verse", "verse_01"),
            new PlaybackReferenceAnchor(5, 5.4, "chorus", "chorus_01"),
            new PlaybackReferenceAnchor(7, 7.4, "chorus", "chorus_01")
        };
        var mapped = PlaybackReferenceMapper.Build(valid);
        assert(mapped.IsComparable && mapped.NeedsReview && mapped.Anchors.Count == 4,
            "14.3A retains monotonic vocal-reference to instrumental-playback anchors as diagnostic only");
        assert(mapped.MedianOffsetMilliseconds == 400 &&
            mapped.MaximumResidualMilliseconds == 0,
            "14.3A reports constant temporal offset without fabricating word cues");

        var drift = valid.Select((a, i) => a with { PlaybackSeconds = a.PlaybackSeconds + i * 0.15 }).ToArray();
        var driftReport = PlaybackReferenceMapper.Build(drift);
        assert(driftReport.IsComparable && driftReport.NeedsReview &&
            driftReport.MaximumResidualMilliseconds > 0,
            "14.3A exposes non-constant offset as measurable residual drift");

        var repeatedChorus = valid.Select(a => a with
        {
            OccurrenceId = a.SectionId == "chorus" ? "chorus_02" : a.OccurrenceId
        }).ToArray();
        var occurrences = PlaybackReferenceMapper.Build(repeatedChorus);
        assert(occurrences.IsComparable && occurrences.Anchors[2].OccurrenceId == "chorus_02",
            "14.3A preserves repeated section occurrence identity");

        var reversed = valid.Reverse().ToArray();
        var rejected = PlaybackReferenceMapper.Build(reversed);
        assert(!rejected.IsComparable && rejected.ReasonCode == "non_monotonic_or_discontinuous_path",
            "14.3A rejects non-monotonic temporal mapping");

        var sparse = valid.Take(2).ToArray();
        assert(!PlaybackReferenceMapper.Build(sparse).IsComparable,
            "14.3A abstains when anchor coverage is insufficient");
    }
}
