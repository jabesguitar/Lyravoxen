using Lyravoxen.Services;

var anchors = new[]
{
    new PlaybackReferenceAnchor(1, 1.4, "verse", "verse_01"),
    new PlaybackReferenceAnchor(3, 3.4, "verse", "verse_01"),
    new PlaybackReferenceAnchor(5, 5.4, "chorus", "chorus_01"),
    new PlaybackReferenceAnchor(7, 7.4, "chorus", "chorus_01")
};
var mapped = PlaybackReferenceMapper.Build(anchors);
Check(mapped.IsComparable && mapped.NeedsReview && mapped.Anchors.Count == 4, "monotonic diagnostic map");
Check(mapped.MedianOffsetMilliseconds == 400 && mapped.MaximumResidualMilliseconds == 0, "constant offset metric");

var drift = anchors.Select((a, i) => a with { PlaybackSeconds = a.PlaybackSeconds + i * 0.15 }).ToArray();
var driftReport = PlaybackReferenceMapper.Build(drift);
Check(driftReport.IsComparable && driftReport.MaximumResidualMilliseconds > 0 && driftReport.NeedsReview, "drift residual");

var repeated = anchors.Select(a => a with { OccurrenceId = a.SectionId == "chorus" ? "chorus_02" : a.OccurrenceId }).ToArray();
var repeatedReport = PlaybackReferenceMapper.Build(repeated);
Check(repeatedReport.IsComparable && repeatedReport.Anchors[2].OccurrenceId == "chorus_02", "repeated occurrence identity");

var reversed = PlaybackReferenceMapper.Build(anchors.Reverse().ToArray());
Check(!reversed.IsComparable && reversed.ReasonCode == "non_monotonic_or_discontinuous_path", "non-monotonic rejection");

var sparse = PlaybackReferenceMapper.Build(anchors.Take(2).ToArray());
Check(!sparse.IsComparable && sparse.ReasonCode == "insufficient_anchors", "insufficient evidence abstention");

static void Check(bool ok, string name)
{
    if (!ok) throw new InvalidOperationException("PlaybackReferenceMapper failed: " + name);
    Console.WriteLine("PASS: " + name);
}