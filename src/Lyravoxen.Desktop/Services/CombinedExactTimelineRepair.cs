using Lyravoxen.Models;
namespace Lyravoxen.Services;

// Combined coverage/timing repair for an already validated exact source.
// Separate review draft only. Does not modify source, player or projection.
internal static class CombinedExactTimelineRepair
{
    internal sealed record Result(IReadOnlyList<LyricCue> Cues,int Preserved,int Inserted,int Corrected);
    internal static Result? Plan(LibraryVideo video,SyncProfile profile,double duration)
    {
        if(video is null||profile is null||video.Cues is null||video.Sections is null||
           video.ExecutionOrder is null||video.TimelineAdjustments is null||
           video.Cues.Count==0||video.Cues.Count>5000||video.TimelineAdjustments.Count!=0||
           video.Cues.Any(c=>c is null||!double.IsFinite(c.Seconds)||c.Seconds<0||c.Seconds>duration||
               string.IsNullOrWhiteSpace(c.Text)||(c.NeedsReview&&!c.IsManual)))return null;
        for(int i=1;i<video.Cues.Count;i++)if(video.Cues[i].Seconds<=video.Cues[i-1].Seconds)return null;
        var snapshot=LyricsEditorDraft.CreatePreparationSnapshot(video);
        snapshot.Cues.Clear();
        if(!SavedTimelineSelectiveRepair.TryBuildExactValidatedInitialTimeline(snapshot,profile,duration,out var full)||
           full.Count<=video.Cues.Count)return null;
        bool structured=video.Sections.Count>0;
        bool Match(LyricCue a,LyricCue b)=>
            string.Equals(a.Text.Replace("\r\n","\n").Trim(),b.Text.Replace("\r\n","\n").Trim(),StringComparison.Ordinal)&&
            (!structured||(a.SectionId==b.SectionId&&a.OccurrenceIndex==b.OccurrenceIndex&&a.SourceLineIndex==b.SourceLineIndex));
        // Do not assign repeated choruses by proximity. Require a unique ordered embedding.
        int n=video.Cues.Count,cursor=0;
        int[] earliest=new int[n],latest=new int[n];
        for(int i=0;i<n;i++){
            while(cursor<full.Count&&!Match(video.Cues[i],full[cursor]))cursor++;
            if(cursor==full.Count)return null;
            earliest[i]=cursor++;
        }
        cursor=full.Count-1;
        for(int i=n-1;i>=0;i--){
            while(cursor>=0&&!Match(video.Cues[i],full[cursor]))cursor--;
            if(cursor<0)return null;
            latest[i]=cursor--;
        }
        if(!earliest.SequenceEqual(latest))return null;
        var output=new List<LyricCue>(full.Count);
        int kept=0,inserted=0,corrected=0,j=0;
        for(int i=0;i<full.Count;i++){
            if(j<n&&earliest[j]==i){
                var old=video.Cues[j++];
                var delta=Math.Abs(old.Seconds-full[i].Seconds);
                var cue=LyricsPreviewService.CopyCue(old);
                if(delta<=SavedTimelineSelectiveRepair.PreserveToleranceSeconds)kept++;
                else{
                    if(old.IsManual||delta<SavedTimelineSelectiveRepair.RepairThresholdSeconds)return null;
                    cue.Seconds=full[i].Seconds;cue.NeedsReview=true;cue.Confidence=null;corrected++;
                }
                output.Add(cue);
            }else{
                var cue=LyricsPreviewService.CopyCue(full[i]);cue.NeedsReview=true;cue.IsManual=false;
                cue.Confidence=null;output.Add(cue);inserted++;
            }
        }
        if(inserted==0||corrected==0)return null; // existing simple repairs remain untouched
        for(int i=1;i<output.Count;i++)if(output[i].Seconds<=output[i-1].Seconds)return null;
        return new(output.AsReadOnly(),kept,inserted,corrected);
    }
}
