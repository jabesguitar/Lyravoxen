using Lyravoxen.Models;
namespace Lyravoxen.Services;

/// <summary>Exact acoustic editor mapping. Validate the complete bijection before
/// any UI mutation; repeated text never substitutes for occurrence identity.</summary>
internal static class AcousticCardIdentityMap
{
    internal sealed record Card(string SectionId,int OccurrenceIndex,int SourceLineIndex,string Text);
    private static (string,int,int) Key(Card c)=>(c.SectionId,c.OccurrenceIndex,c.SourceLineIndex);
    private static (string,int,int) Key(LyricCue c)=>(c.SectionId,c.OccurrenceIndex,c.SourceLineIndex);
    private static string Text(string s)=>s.Replace("\r\n","\n").Replace('\r','\n').Trim();
    internal static bool TryMap(IReadOnlyList<Card> cards,IReadOnlyList<LyricCue> cues,out IReadOnlyList<LyricCue> result)
    {
        result=Array.Empty<LyricCue>();
        if(cards is null||cues is null||cards.Count is <1 or >5000||cards.Count!=cues.Count||
           cards.Any(c=>c is null||string.IsNullOrWhiteSpace(c.SectionId)||c.OccurrenceIndex<1||c.SourceLineIndex<0||string.IsNullOrWhiteSpace(c.Text))||
           cues.Any(c=>c is null||string.IsNullOrWhiteSpace(c.SectionId)||c.OccurrenceIndex<1||c.SourceLineIndex<0||
                string.IsNullOrWhiteSpace(c.Text)||!double.IsFinite(c.Seconds)||c.Seconds<0))
            return false;
        if(cards.Select(Key).Distinct().Count()!=cards.Count||cues.Select(Key).Distinct().Count()!=cues.Count)return false;
        var map=cues.ToDictionary(Key);
        var ordered=new List<LyricCue>();double previous=-1;
        foreach(var card in cards)
        {
            if(!map.TryGetValue(Key(card),out var cue)||Text(card.Text)!=Text(cue.Text)||cue.Seconds<=previous)return false;
            ordered.Add(LyricsPreviewService.CopyCue(cue));previous=cue.Seconds;
        }
        result=ordered.AsReadOnly();
        return true;
    }
}
