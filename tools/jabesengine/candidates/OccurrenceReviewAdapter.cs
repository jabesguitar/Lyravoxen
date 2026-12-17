using System.Text.Json;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

/// <summary>Separate V59 review-only adapter. No conversion to trusted anchor evidence,
/// no mutation of saved cues, no automatic projection or persistence.</summary>
public static class OccurrenceReviewAdapter
{
    public sealed record Binding(string PairId,string ReferenceId,string TargetId,string AudioHash,string AnnotationHash,double Duration);
    public sealed record Card(string Id,string SectionId,int OccurrenceIndex,int SourceLineIndex,string Text,double ReferenceStart,double ReferenceEnd);
    public sealed record Result(bool Accepted,string Reason,IReadOnlyList<LyricCue> Drafts,int Preserved,int Missing)
    { public bool CanApplyAutomatically=>false; }
    static Result Reject(string reason)=>new(false,reason,Array.Empty<LyricCue>(),0,0);
    static bool Hash(string s)=>s is not null&&s.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    static bool Unique(JsonElement e)=>e.ValueKind switch{
        JsonValueKind.Object=>e.EnumerateObject().Select(x=>x.Name).Distinct().Count()==e.EnumerateObject().Count()&&e.EnumerateObject().All(x=>Unique(x.Value)),
        JsonValueKind.Array=>e.EnumerateArray().All(Unique),_=>true};
    static (string,int,int) Key(Card c)=>(c.SectionId,c.OccurrenceIndex,c.SourceLineIndex);
    static (string,int,int) Key(LyricCue c)=>(c.SectionId,c.OccurrenceIndex,c.SourceLineIndex);
    public static Result Read(string json,Binding b,IReadOnlyList<Card> cards,IReadOnlyList<LyricCue> existing)
    {
        if(b is null||!Hash(b.AudioHash)||!Hash(b.AnnotationHash)||b.ReferenceId==b.TargetId||!double.IsFinite(b.Duration)||b.Duration<=0||b.Duration>300||
           string.IsNullOrEmpty(json)||json.Length>4_000_000||cards is null||existing is null||cards.Count is <1 or >256||existing.Count>5000)return Reject("input");
        if(cards.Any(c=>c is null||string.IsNullOrWhiteSpace(c.Id)||string.IsNullOrWhiteSpace(c.SectionId)||string.IsNullOrWhiteSpace(c.Text)||c.OccurrenceIndex<0||c.SourceLineIndex<0||!double.IsFinite(c.ReferenceStart+c.ReferenceEnd)||c.ReferenceStart<0||c.ReferenceEnd<=c.ReferenceStart)||
           cards.Select(c=>c.Id).Distinct().Count()!=cards.Count||cards.Select(Key).Distinct().Count()!=cards.Count||
           cards.Zip(cards.Skip(1),(x,y)=>x.ReferenceEnd>y.ReferenceStart).Any(x=>x)||existing.Any(c=>c is null))return Reject("canonical");
        var approved=existing.Where(c=>c.IsManual||!c.NeedsReview).ToArray();
        if(approved.Select(Key).Distinct().Count()!=approved.Length||approved.Any(c=>!double.IsFinite(c.Seconds)||c.Seconds<0||c.Seconds>b.Duration||!cards.Any(x=>Key(x)==Key(c)&&x.Text==c.Text)))return Reject("approved_conflict");
        var keep=approved.ToDictionary(Key);
        try{
            using var doc=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=12});
            var r=doc.RootElement;
            string? S(string n)=>r.GetProperty(n).GetString();
            if(!Unique(r)||S("schema")!="jabesengine-occurrence-review-v59"||S("pair_id")!=b.PairId||S("reference_id")!=b.ReferenceId||S("target_id")!=b.TargetId||S("target_sha256")!=b.AudioHash||S("reference_annotation_sha256")!=b.AnnotationHash||!r.GetProperty("requires_review").GetBoolean()||r.GetProperty("automatic_projection").GetBoolean()||r.GetProperty("target_truth_used").GetBoolean())return Reject("binding_policy");
            var rows=r.GetProperty("rows");
            if(rows.GetArrayLength()!=cards.Count||r.GetProperty("total").GetInt32()!=cards.Count)return Reject("partition");
            var drafts=new List<LyricCue>();int count=0,missing=0,i=0;double prev=-1,prevEnd=-1;
            foreach(var row in rows.EnumerateArray()){
                var c=cards[i++];double a=row.GetProperty("reference_start").GetDouble(),z=row.GetProperty("reference_end").GetDouble();
                if(row.GetProperty("line_id").GetString()!=c.Id||!double.IsFinite(a+z)||Math.Abs(a-c.ReferenceStart)>.001||Math.Abs(z-c.ReferenceEnd)>.001)return Reject("occurrence_binding");
                var status=row.GetProperty("status").GetString();double? start=null;
                if(status is "exact" or "context_review" or "edge_review"){
                    count++;double t=row.GetProperty("start").GetDouble(),end=row.GetProperty("end").GetDouble(),lead=row.GetProperty("display_at").GetDouble();
                    if(!row.GetProperty("needs_review").GetBoolean()||!double.IsFinite(t+end+lead)||t<0||end<=t||end>b.Duration+.001||t<prevEnd-.001||Math.Abs(lead-Math.Max(0,t-1))>.001)return Reject("timing");
                    prevEnd=end;start=t;
                }else if(status is "unresolved" or "conflict"){
                    if(row.TryGetProperty("start",out _)||row.TryGetProperty("end",out _))return Reject("unresolved_has_timing");
                }else return Reject("status");
                if(keep.TryGetValue(Key(c),out var old))start=old.Seconds;
                else if(start.HasValue)drafts.Add(new LyricCue{Seconds=start.Value,Text=c.Text,SectionId=c.SectionId,OccurrenceIndex=c.OccurrenceIndex,SourceLineIndex=c.SourceLineIndex,NeedsReview=true,IsManual=false});
                else missing++;
                if(start.HasValue){if(start.Value<=prev)return Reject("sequence_conflict");prev=start.Value;}
            }
            if(count!=r.GetProperty("proposed").GetInt32()||approved.Length+drafts.Count+missing!=cards.Count)return Reject("count");
            return new(true,"review_only",drafts,approved.Length,missing);
        }catch(Exception e) when(e is JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException or ArgumentException){return Reject("malformed");}
    }
}
