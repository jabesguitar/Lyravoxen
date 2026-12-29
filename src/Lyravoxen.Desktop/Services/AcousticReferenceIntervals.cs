using System.Text.Json;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

/// <summary>Derive reference card intervals from an exact previously validated
/// vocal profile. Does not require or consume target timestamps. Strict full
/// composition and ordered word matching: no guessing missing lyrics.</summary>
internal static class AcousticReferenceIntervals
{
    internal sealed record Interval(string line_id,double start,double end);
    internal static IReadOnlyList<Interval> Build(LibraryVideo reference,LibraryVideo target,SyncProfile profile,double referenceDuration,int linesPerSlide)
    {
        if(reference is null||target is null||profile is null||reference.IsOffline||reference.VideoId==target.VideoId||
           string.IsNullOrWhiteSpace(reference.VideoId)||string.IsNullOrWhiteSpace(target.VideoId))
            return Array.Empty<Interval>();
        var refKey=SyncProfileStore.BuildCompositionKey(reference.TrackName,reference.Artist,reference.Composer);
        var targetKey=SyncProfileStore.BuildCompositionKey(target.TrackName,target.Artist,target.Composer);
        if(string.IsNullOrWhiteSpace(reference.TrackName)||string.IsNullOrWhiteSpace(reference.Artist)||
           refKey!=targetKey||!SyncProfileStore.IsExactValidatedSourceVideoProfile(profile,refKey,reference.VideoId,referenceDuration,
              SyncProfileStore.ComputeLyricsRevision(reference.FullLyrics)))
            return Array.Empty<Interval>();
        var source=AcousticEditorStage.Canonical(reference,linesPerSlide);
        var destination=AcousticEditorStage.Canonical(target,linesPerSlide);
        if(source.Count==0||source.Count!=destination.Count||source.Count>5000)
            return Array.Empty<Interval>();
        var words=profile.Words.OrderBy(w=>w.StartSeconds).ToArray();
        var intervals=new List<Interval>();int pos=0;double previous=-1;
        for(int i=0;i<source.Count;i++){
            var a=source[i];var b=destination[i];
            if(a.OccurrenceIndex!=b.OccurrenceIndex||a.SourceLineIndex!=b.SourceLineIndex||
               LyricsPreviewService.Normalize(a.Text)!=LyricsPreviewService.Normalize(b.Text))
                return Array.Empty<Interval>();
            var tokens=LyricsPreviewService.Normalize(a.Text).Split(' ',StringSplitOptions.RemoveEmptyEntries);
            if(tokens.Length==0||tokens.Length>words.Length-pos)return Array.Empty<Interval>();
            double start=words[pos].StartSeconds;
            foreach(var t in tokens){
                if(t!=LyricsPreviewService.Normalize(words[pos++].Text))return Array.Empty<Interval>();
            }
            double end=words[pos-1].EndSeconds;
            if(start<=previous||end<=start||end>referenceDuration+.025)return Array.Empty<Interval>();
            intervals.Add(new Interval(b.Id,start,end));previous=start;
        }
        return pos==words.Length?intervals.AsReadOnly():Array.Empty<Interval>();
    }
    internal static string Encode(string referenceId,IReadOnlyList<Interval> intervals)=>
        JsonSerializer.Serialize(new{recording_id=referenceId,annotator_id="existing-validated-reference",lines=intervals});
}
