using Lyravoxen.Services;

internal static class VocalReferenceSegmentBoundaryRegressionTests
{
    public static void Run()
    {
        var shuffled = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(2, 1, 4.0, 4.5),
            new VocalPlaybackOccurrenceSpan(1, 1, 1.0, 1.5),
            new VocalPlaybackOccurrenceSpan(2, 1, 4.6, 5.0),
            new VocalPlaybackOccurrenceSpan(1, 1, 1.6, 2.0)
        });
        Check(shuffled.IsValid && shuffled.Segments.Count == 2 &&
              shuffled.Segments[0].SectionId == "section-001" &&
              shuffled.Segments[1].SectionId == "section-002" &&
              Math.Abs(shuffled.Segments[0].StartSeconds - 1.0) < 0.0001 &&
              Math.Abs(shuffled.Segments[1].EndSeconds - 5.0) < 0.0001,
            "14F.4 segment builder normalizes shuffled word spans into deterministic chronological occurrences");

        var reentry = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(1, 1, 0.0, 1.0),
            new VocalPlaybackOccurrenceSpan(1, 2, 2.0, 3.0),
            new VocalPlaybackOccurrenceSpan(1, 1, 4.0, 5.0),
            new VocalPlaybackOccurrenceSpan(2, 1, 6.0, 7.0)
        });
        Check(!reentry.IsValid && reentry.ReasonCode == "occurrence_segments_overlap" &&
              reentry.Segments.Count == 0,
            "14F.4 stanza re-entry after a later occurrence is rejected instead of merged across sections");

        var touching = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(1, 1, 0.0, 1.0),
            new VocalPlaybackOccurrenceSpan(2, 1, 1.0, 2.0)
        });
        Check(touching.IsValid && touching.Segments.Count == 2,
            "14F.4 adjacent occurrences with a shared boundary remain valid");

        var negativeIdentity = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(-1, 1, 0.0, 1.0),
            new VocalPlaybackOccurrenceSpan(2, 1, 2.0, 3.0)
        });
        Check(!negativeIdentity.IsValid && negativeIdentity.ReasonCode == "occurrence_span_invalid",
            "14F.4 negative section identities are rejected");

        var nonFinite = VocalReferenceSegmentBuilder.Build(new[]
        {
            new VocalPlaybackOccurrenceSpan(1, 1, 0.0, double.NaN),
            new VocalPlaybackOccurrenceSpan(2, 1, 2.0, 3.0)
        });
        Check(!nonFinite.IsValid && nonFinite.ReasonCode == "occurrence_span_invalid",
            "14F.4 non-finite lyric boundaries are rejected before acoustic mapping");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
