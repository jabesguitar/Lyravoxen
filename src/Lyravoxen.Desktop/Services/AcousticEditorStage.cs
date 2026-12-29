using System.Text.Json;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

/// <summary>Staging adapter for existing isolated lyrics editor and rollback.
/// Only complete, recording-bound acoustic drafts are staged. No write or live
/// projection. Caller captures revision and card size before starting worker.</summary>
internal static class AcousticEditorStage
{
    internal sealed record Request(string Revision,int LinesPerSlide,BlindPhraseReviewBridge.Binding Binding);
    internal sealed record Result(bool Ready,string Reason,LyricsEditorDraft? Draft);
    private static Result Reject(string reason)=>new(false,reason,null);
    internal static string Revision(LibraryVideo video)=>SavedTimelineAuditCoalescer<string>.RevisionKey(video);
    internal static IReadOnlyList<BlindPhraseReviewBridge.Line> Canonical(LibraryVideo video,int linesPerSlide)
    {
        if(linesPerSlide is <1 or >10||video.Sections.Count==0||video.ExecutionOrder.Count==0)
            return Array.Empty<BlindPhraseReviewBridge.Line>();
        if(video.Sections.Select(s=>s.SectionId).Distinct(StringComparer.Ordinal).Count()!=video.Sections.Count||
           video.ExecutionOrder.Select(o=>(o.SectionId,o.OccurrenceIndex)).Distinct().Count()!=video.ExecutionOrder.Count||
           video.ExecutionOrder.Any(o=>o.OccurrenceIndex<1||!video.Sections.Any(s=>s.SectionId==o.SectionId))||
           video.Sections.Any(s=>s.NeedsReview||!video.ExecutionOrder.Any(o=>o.SectionId==s.SectionId)))
            return Array.Empty<BlindPhraseReviewBridge.Line>();
        var analysis=new LyricsStructureAnalysis{Sections=video.Sections,ExecutionOrder=video.ExecutionOrder};
        return LyricsCardSequenceBuilder.Build(analysis,video.ExecutionOrder,video.ExecutionOrder.Count,linesPerSlide)
            .Select((c,i)=>new BlindPhraseReviewBridge.Line(i.ToString(System.Globalization.CultureInfo.InvariantCulture),c.SectionId,c.OccurrenceIndex,c.SourceLineIndex,c.Text)).ToArray();
    }
    internal static Result Prepare(LibraryVideo current,Request request,string receipt)
    {
        if(current is null||request is null||request.Binding is null||
           !string.Equals(current.VideoId,request.Binding.TargetId,StringComparison.Ordinal)||
           !string.Equals(Revision(current),request.Revision,StringComparison.Ordinal))
            return Reject("stale_recording_or_revision");
        var lines=Canonical(current,request.LinesPerSlide);
        if(lines.Count==0)return Reject("canonical_structure_missing");
        var result=BlindPhraseReviewBridge.Build(receipt,request.Binding,lines,current.Cues);
        if(!result.Accepted)return Reject(result.Reason);
        // Do not replace saved editor content with a partial proposal.
        if(result.Missing!=0)return Reject("incomplete_coverage");
        var draft=LyricsEditorDraft.From(current);
        var preserved=draft.Cues.Where(c=>c.IsManual||!c.NeedsReview);
        draft.Cues=preserved.Concat(result.Drafts.Select(LyricsPreviewService.CopyCue)).OrderBy(c=>c.Seconds).ToList();
        if(draft.Cues.Count!=lines.Count||!string.Equals(Revision(current),request.Revision,StringComparison.Ordinal))
            return Reject("revision_changed_or_coverage");
        return new(true,"review_required",draft);
    }
}
