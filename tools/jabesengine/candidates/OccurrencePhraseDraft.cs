using System;
using System.Collections.Generic;
using System.Linq;
using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>Review-only phrase transfer. Explicit occurrence bindings are required;
/// missing intervals are reported rather than extrapolated. Never edits the active catalog.</summary>
public static class OccurrencePhraseDraft
{
    public sealed record Line(string SectionId, string OccurrenceId, int OccurrenceIndex,
        int SourceLineIndex, string Text, double ReferenceStart, double ReferenceEnd);
    public sealed record Result(IReadOnlyList<LyricCue> Drafts, IReadOnlyList<Line> Unmapped,
        bool IsComparable, string ReasonCode)
    {
        public bool CanApplyAutomatically => false;
    }

    public static Result Build(IReadOnlyList<PlaybackReferenceAnchor> anchors,
        IReadOnlyList<Line> lines, IReadOnlyList<LyricCue> existing)
    {
        var empty = Array.Empty<LyricCue>();
        if(lines is null || existing is null || lines.Count==0 || lines.Count>5000 || existing.Count>5000)
            return new(empty,Array.Empty<Line>(),false,"invalid_input");
        if(!DiscontinuousOccurrenceTransfer.TryCreate(anchors,out var transfer))
            return new(empty,lines.ToArray(),false,"invalid_map");
        var ids=new HashSet<(string,int,int)>();
        var occurrenceKeys=new Dictionary<string,(string,int)>(StringComparer.Ordinal);
        var occurrenceIds=new Dictionary<(string,int),string>();
        foreach(var l in lines)
        {
            if(l is null || string.IsNullOrWhiteSpace(l.SectionId) || string.IsNullOrWhiteSpace(l.OccurrenceId) ||
                l.OccurrenceIndex<0 || l.SourceLineIndex<0 || string.IsNullOrWhiteSpace(l.Text) ||
                !double.IsFinite(l.ReferenceStart) || !double.IsFinite(l.ReferenceEnd) ||
                l.ReferenceStart<0 || l.ReferenceEnd<=l.ReferenceStart ||
                !ids.Add((l.SectionId,l.OccurrenceIndex,l.SourceLineIndex)))
                return new(empty,Array.Empty<Line>(),false,"invalid_line_identity");
            var k=(l.SectionId,l.OccurrenceIndex);
            if((occurrenceKeys.TryGetValue(l.OccurrenceId,out var known)&&known!=k) ||
               (occurrenceIds.TryGetValue(k,out var id)&&id!=l.OccurrenceId))
                return new(empty,Array.Empty<Line>(),false,"ambiguous_occurrence_binding");
            occurrenceKeys[l.OccurrenceId]=k;occurrenceIds[k]=l.OccurrenceId;
        }
        if(existing.Any(x=>x is null))return new(empty,Array.Empty<Line>(),false,"invalid_existing");
        var protectedKeys=existing.Where(x=>x.IsManual||!x.NeedsReview)
            .Select(x=>(x.SectionId,x.OccurrenceIndex,x.SourceLineIndex)).ToHashSet();
        // An existing validated legacy cue cannot be identified safely by occurrence.
        if(existing.Any(x=>(x.IsManual||!x.NeedsReview)&&(string.IsNullOrWhiteSpace(x.SectionId)||x.SourceLineIndex<0)))
            return new(empty,lines.ToArray(),false,"unbound_protected_cue");
        var drafts=new List<LyricCue>();var missing=new List<Line>();
        foreach(var l in lines)
        {
            if(protectedKeys.Contains((l.SectionId,l.OccurrenceIndex,l.SourceLineIndex)))continue;
            if(!transfer!(l.SectionId,l.OccurrenceId,l.ReferenceStart,l.ReferenceEnd,out var start,out _))
            {missing.Add(l);continue;}
            drafts.Add(new LyricCue{Seconds=start,Text=l.Text,SectionId=l.SectionId,
                OccurrenceIndex=l.OccurrenceIndex,SourceLineIndex=l.SourceLineIndex,
                NeedsReview=true,IsManual=false});
        }
        return new(drafts.OrderBy(x=>x.Seconds).ToArray(),missing.ToArray(),true,"draft_requires_review");
    }
}
