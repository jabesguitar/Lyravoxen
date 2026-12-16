using Lyravoxen.Models;

namespace Lyravoxen.Services;

/// <summary>Bind review-only phrase proposals to a specific recording and lyric
/// revision. Existing approved times remain authoritative. Never saves or projects.</summary>
public static class BoundOccurrenceReview
{
    public sealed record Identity(string RecordingId,string ReferenceId,string LyricRevision);
    public sealed record Report(bool Comparable,string Reason,int Total,int Preserved,
        IReadOnlyList<LyricCue> Drafts,IReadOnlyList<OccurrencePhraseDraft.Line> Missing)
    {
        public bool CanApplyAutomatically=>false;
    }
    public static Report Build(Identity expected,Identity actual,
        IReadOnlyList<PlaybackReferenceAnchor> anchors,
        IReadOnlyList<OccurrencePhraseDraft.Line> lines,IReadOnlyList<LyricCue> existing)
    {
        Report Reject(string reason)=>new(false,reason,lines?.Count??0,0,
            Array.Empty<LyricCue>(),Array.Empty<OccurrencePhraseDraft.Line>());
        if(expected is null||actual is null||expected!=actual||
            string.IsNullOrWhiteSpace(expected.RecordingId)||
            string.IsNullOrWhiteSpace(expected.ReferenceId)||
            string.IsNullOrWhiteSpace(expected.LyricRevision))return Reject("stale_recording_or_revision");
        if(lines is null||existing is null||lines.Count>5000||existing.Count>5000||
            lines.Any(x=>x is null)||existing.Any(x=>x is null))return Reject("invalid_input");
        var protectedCues=existing.Where(x=>x.IsManual||!x.NeedsReview).ToArray();
        var protectedKeys=protectedCues.GroupBy(x=>(x.SectionId,x.OccurrenceIndex,x.SourceLineIndex)).ToArray();
        if(protectedKeys.Any(g=>g.Count()!=1))return Reject("duplicate_protected_identity");
        if(protectedCues.Any(x=>!double.IsFinite(x.Seconds)||x.Seconds<0))
            return Reject("invalid_protected_time");
        var byKey=lines.GroupBy(x=>(x.SectionId,x.OccurrenceIndex,x.SourceLineIndex)).ToDictionary(g=>g.Key,g=>g.ToArray());
        foreach(var cue in protectedCues)
        {
            if(!byKey.TryGetValue((cue.SectionId,cue.OccurrenceIndex,cue.SourceLineIndex),out var match)||
                match.Length!=1||!string.Equals(cue.Text,match[0].Text,StringComparison.Ordinal))
                return Reject("protected_text_or_occurrence_conflict");
        }
        var result=OccurrencePhraseDraft.Build(anchors,lines,existing);
        if(!result.IsComparable)return Reject(result.ReasonCode);
        var preserved=protectedCues.Length;
        if(preserved+result.Drafts.Count+result.Unmapped.Count!=lines.Count)return Reject("coverage_inconsistent");
        // Retain the original order and reject newly proposed times that cross
        // a protected cue. Unmapped intervals are never extrapolated.
        var draftByKey=result.Drafts.ToDictionary(x=>(x.SectionId,x.OccurrenceIndex,x.SourceLineIndex));
        var protectedByKey=protectedCues.ToDictionary(x=>(x.SectionId,x.OccurrenceIndex,x.SourceLineIndex));
        double? previous=null;
        foreach(var l in lines.OrderBy(x=>x.ReferenceStart))
        {
            var key=(l.SectionId,l.OccurrenceIndex,l.SourceLineIndex);
            if(!protectedByKey.TryGetValue(key,out var cue)&&!draftByKey.TryGetValue(key,out cue))continue;
            if(previous.HasValue&&cue.Seconds<=previous.Value)return Reject("proposed_timing_crosses_protected_or_prior_line");
            previous=cue.Seconds;
        }
        return new(true,"review_required",lines.Count,preserved,result.Drafts,result.Unmapped);
    }
}
