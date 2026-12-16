using System;
using System.Collections.Generic;
using System.Linq;

namespace Lyravoxen.Services;

/// <summary>Diagnostic-only occurrence-local transfer across verified discontinuities.
/// No interpolation between occurrences, no mutation or projection authority.
/// </summary>
public static class DiscontinuousOccurrenceTransfer
{
    public static bool TryCreate(IReadOnlyList<PlaybackReferenceAnchor>? anchors,
        out PlaybackReferenceMapper.OccurrenceIntervalMapper? transfer)
    {
        transfer = null;
        if (anchors is null || anchors.Count < 2 || anchors.Count > 5000 || anchors.Count % 2 != 0)
            return false;
        var snapshot = anchors.ToArray();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var local = new Dictionary<(string Section, string Occurrence), PlaybackReferenceMapper.OccurrenceIntervalMapper>();
        PlaybackReferenceAnchor? previous = null;
        for (int i = 0; i < snapshot.Length; i += 2)
        {
            var start = snapshot[i]; var end = snapshot[i+1];
            if (!Valid(start) || !Valid(end) ||
                !string.Equals(start.SectionId, end.SectionId, StringComparison.Ordinal) ||
                !string.Equals(start.OccurrenceId, end.OccurrenceId, StringComparison.Ordinal) ||
                !seen.Add(start.OccurrenceId)) return false;
            if (previous is not null)
            {
                double dr = start.ReferenceSeconds - previous.ReferenceSeconds;
                double dp = start.PlaybackSeconds - previous.PlaybackSeconds;
                if (dr < 0 || dp < 0 || (dr == 0 && dp > .025) || (dr > 0 && dp <= 0))
                    return false;
            }
            var map = PlaybackReferenceMapper.Build(new[]{start,end}, minimumAnchors:2);
            if (!map.NeedsReview || !PlaybackReferenceMapper.TryCreateOccurrenceIntervalMapper(map,out var t))
                return false;
            local.Add((start.SectionId,start.OccurrenceId),t!);
            previous = end;
        }
        transfer = (string section, string occurrence, double start, double end, out double a, out double b) =>
        {
            a = b = 0;
            return !string.IsNullOrWhiteSpace(section) && !string.IsNullOrWhiteSpace(occurrence)
                && local.TryGetValue((section,occurrence),out var map)
                && map(section,occurrence,start,end,out a,out b);
        };
        return true;
    }

    private static bool Valid(PlaybackReferenceAnchor? a) => a is not null &&
        double.IsFinite(a.ReferenceSeconds) && double.IsFinite(a.PlaybackSeconds) &&
        a.ReferenceSeconds >= 0 && a.PlaybackSeconds >= 0 &&
        !string.IsNullOrWhiteSpace(a.SectionId) && !string.IsNullOrWhiteSpace(a.OccurrenceId);
}
