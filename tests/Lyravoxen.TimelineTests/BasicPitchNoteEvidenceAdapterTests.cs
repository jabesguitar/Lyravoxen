using System.Globalization;
using Lyravoxen.Services;

public static class BasicPitchNoteEvidenceAdapterTests
{
    private const string Header = "start_time_s,end_time_s,pitch_midi,velocity,pitch_bend\n";
    public static void Run()
    {
        var frames = BasicPitchNoteEvidenceAdapter.Parse(Header +
            "0.25,0.5,60,100\n0.25,0.5,64,100,0,1,-1\n", 1);
        Check(frames.Count == 4 && frames[0].Values.All(x => x == 0) &&
              frames[2].Values.All(x => x == 0) &&
              Math.Abs(frames[1].Values[0] - 1 / Math.Sqrt(2)) < 1e-12 &&
              Math.Abs(frames[1].Values[4] - 1 / Math.Sqrt(2)) < 1e-12 &&
              frames[1].StartSeconds == 0.25 && frames[1].EndSeconds == 0.5,
            "Basic Pitch note evidence preserves silence, polyphony and clock");
        var exactGridDuration = 7 * 0.3;
        var exactGrid = BasicPitchNoteEvidenceAdapter.Parse(Header +
            FormattableString.Invariant($"0,{exactGridDuration:R},60,100"), exactGridDuration,
            hopSeconds: 0.3, maximumFrames: 7);
        Check(exactGrid.Count == 7 && exactGrid.All(f => f.EndSeconds > f.StartSeconds) &&
              exactGrid[^1].EndSeconds == exactGridDuration,
            "Basic Pitch grid does not create an empty terminal frame or falsely exhaust its budget");
        var partialDuration = Math.BitIncrement(exactGridDuration);
        var partialGrid = BasicPitchNoteEvidenceAdapter.Parse(Header +
            FormattableString.Invariant($"0,{partialDuration:R},60,100"), partialDuration,
            hopSeconds: 0.3, maximumFrames: 8);
        Check(partialGrid.Count == 8 && partialGrid[^1].EndSeconds > partialGrid[^1].StartSeconds &&
              partialGrid[^1].Values[0] > 0 && partialGrid[^1].EndSeconds == partialDuration,
            "Basic Pitch grid retains a real positive terminal interval");
        var boundary = BasicPitchNoteEvidenceAdapter.Parse(Header + "1.26,1.316,60,100",
            1.4, hopSeconds: 0.07);
        Check(boundary[17].Values[0] > 0 && boundary[18].Values[0] > 0,
            "Basic Pitch grid retains positive overlap near a rounded start boundary");
        var sequence = new[] { 60, 64, 67, 62, 69, 65, 71, 63 };
        string Notes(int shift, double offset) => Header + string.Join("\n",
            sequence.Select((pitch, i) => FormattableString.Invariant(
                $"{offset + i * 0.25},{offset + (i + 1) * 0.25},{pitch + shift},100")));
        var match = BasicPitchNoteEvidenceAdapter.Align(Notes(0, 0), 2, Notes(5, 1), 4);
        Check(match.IsComparable && match.NeedsReview && match.Best is not null &&
              match.Best.TranspositionSemitones == 5 &&
              Math.Abs(match.Best.PlaybackStartSeconds - 1) < 1e-9,
            "Basic Pitch evidence reaches existing matcher with transposition and offset");
        var excerpt = BasicPitchNoteEvidenceAdapter.AlignExcerpt(
            Notes(0, 150), 155, Notes(5, 1), 4, 150, 152);
        Check(excerpt.IsComparable && excerpt.NeedsReview && excerpt.Best is not null &&
              excerpt.Best.ReferenceStartIndex == 600 && excerpt.Best.ReferenceEndIndex == 607 &&
              excerpt.Best.PlaybackStartSeconds == 1 && excerpt.Best.TranspositionSemitones == 5,
            "Note evidence locates an excerpt beyond the full-reference DTW frame budget");
        var shortExcerpt = BasicPitchNoteEvidenceAdapter.AlignExcerpt(
            Notes(0, 150), 155, Notes(5, 1), 4, 150, 150.5);
        Check(!shortExcerpt.IsComparable && shortExcerpt.ReasonCode == "note_evidence_excerpt_too_short",
            "Note evidence refuses too-short excerpts");
        Reject<ArgumentException>(() => BasicPitchNoteEvidenceAdapter.AlignExcerpt(
            Notes(0, 150), 155, Notes(5, 1), 4, 150, 156));
        var boundedExcerpt = BasicPitchNoteEvidenceAdapter.AlignExcerpt(
            Notes(0, 150), 155, Notes(5, 1), 4, 149.99, 152.01);
        Check(boundedExcerpt.IsComparable && boundedExcerpt.Best is not null &&
              boundedExcerpt.Best.ReferenceStartIndex == 600 && boundedExcerpt.Best.ReferenceEndIndex == 607,
            "Note evidence excludes partial boundary frames without compressing the clock");
        Reject<ArgumentException>(() => BasicPitchNoteEvidenceAdapter.AlignExcerpt(
            Notes(0, 150), double.NaN, Notes(5, 1), 4, 150, 152));
        var repeated = Notes(5, 1) + "\n" + Notes(5, 4).Substring(Header.Length);
        var ambiguous = BasicPitchNoteEvidenceAdapter.Align(Notes(0, 0), 2, repeated, 7);
        Check(!ambiguous.IsComparable && ambiguous.NeedsReview,
            "Basic Pitch evidence cannot promote ambiguous repeated occurrences");
        Reject<FormatException>(() => BasicPitchNoteEvidenceAdapter.Parse(Header + "0,NaN,60,100", 1));
        Reject<FormatException>(() => BasicPitchNoteEvidenceAdapter.Parse(Header + "0,1,128,100", 1));
        Reject<FormatException>(() => BasicPitchNoteEvidenceAdapter.Parse(Header + "0,2,60,100", 1));
        Reject<FormatException>(() => BasicPitchNoteEvidenceAdapter.Parse(Header + "0,1,60,100,no", 1));
        Reject<ArgumentException>(() => BasicPitchNoteEvidenceAdapter.Parse(Header + "0,1,60,100", 100000));
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        Reject<OperationCanceledException>(() => BasicPitchNoteEvidenceAdapter.Parse(
            Header + "0,1,60,100", 1, cancellationToken: cancelled.Token));

        // Full reference exceeds 512 frames, but each identified section is short.
        var fullReference = Notes(0, 1) + "\n" + Notes(0, 5).Substring(Header.Length);
        var fullPlayback = Notes(5, 2) + "\n" + Notes(5, 6).Substring(Header.Length);
        var sections = new[]
        {
            new VocalReferenceSegment("verse", "verse-1", 1, 3, 2, 2),
            new VocalReferenceSegment("chorus", "chorus-1", 5, 7, 6, 6)
        };
        Reject<ArgumentException>(() => BasicPitchNoteEvidenceAdapter.Align(
            fullReference, 140, fullPlayback, 10));
        var sectionResult = BasicPitchNoteEvidenceAdapter.AlignSections(
            fullReference, 140, fullPlayback, 10, sections);
        Check(sectionResult.IsComparable && sectionResult.NeedsReview &&
            sectionResult.Map is { NeedsReview: true } map && map.Anchors.Count == 4 &&
            map.Anchors[0].ReferenceSeconds == 1 && map.Anchors[0].PlaybackSeconds == 2 &&
            map.Anchors[2].ReferenceSeconds == 5 && map.Anchors[2].PlaybackSeconds == 6 &&
            map.Anchors[2].OccurrenceId == "chorus-1",
            "Basic Pitch full-reference sections preserve absolute times and occurrence identities");
        var outside = new[] { sections[0], sections[1] with { EndSeconds = 141 } };
        var rejected = BasicPitchNoteEvidenceAdapter.AlignSections(
            fullReference, 140, fullPlayback, 10, outside);
        Check(!rejected.IsComparable && rejected.NeedsReview && rejected.Map is null &&
            rejected.ReasonCode == "note_evidence_section_outside_reference",
            "Basic Pitch sections refuse truncated reference intervals");
        var insufficient = BasicPitchNoteEvidenceAdapter.AlignSections(
            "", 140, "", 10, sections.Take(1).ToArray());
        Check(!insufficient.IsComparable && insufficient.NeedsReview && insufficient.Map is null,
            "Basic Pitch sections refuse insufficient section count before parsing");
        Reject<OperationCanceledException>(() => BasicPitchNoteEvidenceAdapter.AlignSections(
            fullReference, 140, fullPlayback, 10, sections, cancellationToken: cancelled.Token));
    }

    private static void Reject<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { return; }
        throw new Exception("Basic Pitch evidence expected rejection: " + typeof(T).Name);
    }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception("Falha: " + message);
        Console.WriteLine("OK: " + message);
    }
}
