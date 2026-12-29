using System.Security.Cryptography;
using System.Text.Json;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

// Uses the application's existing canonical cards and isolated editor snapshot.
// Never calls CommitTo, changes projection, or assigns authority to estimates.
internal static class StructuralEditorDraftAdapter
{
    internal sealed record Stage(bool Ready,string Reason,LyricsEditorDraft? Draft,int Preserved,int Proposed,int Missing);
    static Stage Fail(string reason,int kept=0,int proposed=0,int missing=0)=>new(false,reason,null,kept,proposed,missing);
    static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value))).ToLowerInvariant();
    internal static string Revision(LibraryVideo video,int size)=>Hash(new {video.VideoId,video.IsOffline,video.LocalPath,video.LyricsRevision,size,draft=LyricsEditorDraft.From(video)});
    internal static string Id(LyricsCardDefinition c)=>Hash(new{c.SectionId,c.OccurrenceIndex,c.SourceLineIndex,c.Text});
    static (string,int,int) Key(LyricsCardDefinition c)=>(c.SectionId,c.OccurrenceIndex,c.SourceLineIndex);
    static (string,int,int) Key(LyricCue c)=>(c.SectionId,c.OccurrenceIndex,c.SourceLineIndex);
    internal static IReadOnlyList<LyricsCardDefinition> Cards(LibraryVideo v,int size)
    {
        if(size is <1 or >10||v.Sections.Count==0||v.ExecutionOrder.Count==0||
           v.Sections.Any(s=>string.IsNullOrWhiteSpace(s.SectionId)||s.NeedsReview||s.Lines.Count==0)||
           v.Sections.Select(s=>s.SectionId).Distinct(StringComparer.Ordinal).Count()!=v.Sections.Count||
           v.ExecutionOrder.Select(o=>(o.SectionId,o.OccurrenceIndex)).Distinct().Count()!=v.ExecutionOrder.Count||
           v.ExecutionOrder.Any(o=>o.OccurrenceIndex<1||!v.Sections.Any(s=>s.SectionId==o.SectionId))||
           v.Sections.Any(s=>!v.ExecutionOrder.Any(o=>o.SectionId==s.SectionId)))
            return Array.Empty<LyricsCardDefinition>();
        var cards=LyricsCardSequenceBuilder.Build(new LyricsStructureAnalysis{Sections=v.Sections,ExecutionOrder=v.ExecutionOrder},
            v.ExecutionOrder,v.ExecutionOrder.Count,size);
        return cards.Count is >=1 and <=64&&cards.Select(Key).Distinct().Count()==cards.Count&&cards.All(c=>!c.NeedsReview&&!string.IsNullOrWhiteSpace(c.Text))?cards:Array.Empty<LyricsCardDefinition>();
    }
    internal static Stage Prepare(LibraryVideo video,int size,string session,StructuralReviewProcess.Request request,StructuralReviewProcess.Result result)
    {
        if(video.IsOffline||string.IsNullOrWhiteSpace(session)||request.Identity.Session!=session||video.VideoId!=request.Identity.Recording||
           Revision(video,size)!=request.Identity.Revision||
           SyncProfileStore.BuildCompositionKey(video.TrackName,video.Artist,video.Composer)!=request.Identity.Composition||
           !result.Ready||result.CanApplyAutomatically||!double.IsFinite(request.Duration)||request.Duration<=0)
            return Fail("stale_or_invalid");
        var cards=Cards(video,size);
        if(cards.Count==0||!cards.Select(Id).SequenceEqual(request.Occurrences)||!cards.Select(Id).SequenceEqual(result.Lines.Select(l=>l.Id)))
            return Fail("canonical_identity");
        var canon=cards.ToDictionary(Key);
        var approved=video.Cues.Where(c=>c.IsManual||!c.NeedsReview).ToArray();
        if(approved.Select(Key).Distinct().Count()!=approved.Length||
           approved.Any(c=>!canon.TryGetValue(Key(c),out var card)||card.Text!=c.Text||!double.IsFinite(c.Seconds)||c.Seconds<0||c.Seconds>=request.Duration))
            return Fail("approved_conflict");
        var keep=approved.ToDictionary(Key);var cues=new List<LyricCue>();int k=0,p=0,m=0;double last=-1;
        for(int i=0;i<cards.Count;i++){
            var card=cards[i];var line=result.Lines[i];
            if(line.Start.HasValue&&(!double.IsFinite(line.Start.Value)||line.Start.Value<0||line.Start.Value>=request.Duration))return Fail("invalid_proposal");
            LyricCue? cue=null;
            if(keep.TryGetValue(Key(card),out var old)){cue=LyricsPreviewService.CopyCue(old);k++;}
            else if(line.Start.HasValue){cue=new LyricCue{Text=card.Text,SectionId=card.SectionId,OccurrenceIndex=card.OccurrenceIndex,SourceLineIndex=card.SourceLineIndex,
                    Seconds=line.Start.Value,NeedsReview=true,IsManual=false};p++;}
            else m++;
            if(cue is not null){if(cue.Seconds<=last)return Fail("crossing_cues");last=cue.Seconds;cues.Add(cue);}
        }
        if(m!=0)return Fail("incomplete_review_only",k,p,m);
        if(p==0)return Fail("already_complete",k,0,0);
        if(Revision(video,size)!=request.Identity.Revision)return Fail("revision_changed");
        var draft=LyricsEditorDraft.From(video);draft.Cues=cues;
        return new(true,"review_required",draft,k,p,m);
    }
}
