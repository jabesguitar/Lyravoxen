using System.Text.Json;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

/// <summary>Import local acoustic proposals as review-only cues using the current
/// canonical lyrics, never text supplied by the acoustic process. No persistence
/// or projection authority is conferred by a receipt.</summary>
public static class BlindPhraseReviewBridge
{
    public sealed record Binding(string PairId,string ReferenceId,string TargetId,
        string AudioSha256,string AnnotationSha256,double Duration);
    public sealed record Line(string Id,string SectionId,int OccurrenceIndex,int SourceLineIndex,string Text);
    public sealed record Result(bool Accepted,string Reason,IReadOnlyList<LyricCue> Drafts,int Preserved,int Missing)
    { public bool CanApplyAutomatically=>false; }
    static Result Reject(string reason)=>new(false,reason,Array.Empty<LyricCue>(),0,0);
    static bool Hash(string s)=>s is not null&&s.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    static bool Id(string s)=>!string.IsNullOrWhiteSpace(s)&&s.Length<=256;
    static (string,int,int) Key(Line l)=>(l.SectionId,l.OccurrenceIndex,l.SourceLineIndex);
    static (string,int,int) CueKey(LyricCue l)=>(l.SectionId,l.OccurrenceIndex,l.SourceLineIndex);
    static bool Unique(JsonElement e)=>e.ValueKind switch {
        JsonValueKind.Object=>e.EnumerateObject().Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count()==e.EnumerateObject().Count()&&e.EnumerateObject().All(p=>Unique(p.Value)),
        JsonValueKind.Array=>e.EnumerateArray().All(Unique),_=>true};
    public static Result Build(string json,Binding expected,IReadOnlyList<Line> canonical,IReadOnlyList<LyricCue> existing)
    {
        if(expected is null||!Id(expected.PairId)||!Id(expected.ReferenceId)||!Id(expected.TargetId)||expected.ReferenceId==expected.TargetId||
           !Hash(expected.AudioSha256)||!Hash(expected.AnnotationSha256)||!double.IsFinite(expected.Duration)||expected.Duration<=0||expected.Duration>600||
           string.IsNullOrWhiteSpace(json)||json.Length>4_000_000||canonical is null||existing is null||canonical.Count is <1 or >5000||existing.Count>5000)
           return Reject("invalid_input");
        if(canonical.Any(l=>l is null||!Id(l.Id)||!Id(l.SectionId)||l.OccurrenceIndex<0||l.SourceLineIndex<0||string.IsNullOrWhiteSpace(l.Text))||
           canonical.Select(l=>l.Id).Distinct(StringComparer.Ordinal).Count()!=canonical.Count||canonical.Select(Key).Distinct().Count()!=canonical.Count||existing.Any(l=>l is null))
            return Reject("ambiguous_canonical_identity");
        var approved=existing.Where(l=>l.IsManual||!l.NeedsReview).ToArray();
        if(approved.Select(CueKey).Distinct().Count()!=approved.Length||
           approved.Any(l=>!double.IsFinite(l.Seconds)||l.Seconds<0||l.Seconds>expected.Duration))
            return Reject("invalid_approved");
        var approvedMap=approved.ToDictionary(CueKey);
        var canonMap=canonical.ToDictionary(Key);
        if(approved.Any(l=>!canonMap.TryGetValue(CueKey(l),out var line)||line.Text!=l.Text))return Reject("approved_identity_conflict");
        try
        {
            using var doc=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=16});
            var root=doc.RootElement;
            if(!Unique(root))return Reject("duplicate_json_members");
            string? S(string n)=>root.GetProperty(n).GetString();
            if(S("schema")!="jabesengine-blind-phrase-draft-v1"||S("pair_id")!=expected.PairId||S("reference_id")!=expected.ReferenceId||
               S("target_id")!=expected.TargetId||S("target_sha256")!=expected.AudioSha256||S("reference_annotation_sha256")!=expected.AnnotationSha256||
               Math.Abs(root.GetProperty("target_duration").GetDouble()-expected.Duration)>.001||
               !root.GetProperty("requires_review").GetBoolean()||root.GetProperty("automatic_projection").GetBoolean()||root.GetProperty("target_truth_used").GetBoolean())
                return Reject("receipt_binding_or_policy");
            var rows=root.GetProperty("rows");
            if(rows.GetArrayLength()!=canonical.Count||root.GetProperty("total").GetInt32()!=canonical.Count)return Reject("coverage_count");
            var byId=new Dictionary<string,JsonElement>(StringComparer.Ordinal);
            foreach(var row in rows.EnumerateArray())
                if(row.GetProperty("line_id").GetString() is not string id||!byId.TryAdd(id,row))return Reject("duplicate_line");
            if(canonical.Any(l=>!byId.ContainsKey(l.Id)))return Reject("unknown_or_missing_line");
            var drafts=new List<LyricCue>();int proposals=0,missing=0;double previous=-1,previousProposed=-1;
            foreach(var l in canonical)
            {
                var row=byId[l.Id];var status=row.GetProperty("status").GetString();
                double? start=null;
                if(status=="review")
                {
                    proposals++;
                    double t=row.GetProperty("start").GetDouble(),end=row.GetProperty("end").GetDouble(),lead=row.GetProperty("display_at").GetDouble();
                    double d=row.GetProperty("discovery").GetDouble(),h=row.GetProperty("heldout").GetDouble(),m=row.GetProperty("margin").GetDouble();
                    if(!double.IsFinite(t+end+lead+d+h+m)||t<0||end<=t||end>expected.Duration+.001||t<=previousProposed||
                       Math.Abs(lead-Math.Max(0,t-1))>.001||d<.32||h<.32||m<.08||d>1.000001||h>1.000001||m>2.000001)
                        return Reject("invalid_acoustic_proposal");
                    previousProposed=t;start=t;
                }
                else if(status!="unresolved"&&status!="conflict")return Reject("unknown_status");
                if(approvedMap.TryGetValue(Key(l),out var keep))start=keep.Seconds;
                else if(start.HasValue)drafts.Add(new LyricCue{Seconds=start.Value,Text=l.Text,SectionId=l.SectionId,OccurrenceIndex=l.OccurrenceIndex,SourceLineIndex=l.SourceLineIndex,NeedsReview=true,IsManual=false});
                else missing++;
                if(start.HasValue){if(start.Value<=previous)return Reject("crossing_approved_or_draft");previous=start.Value;}
            }
            if(proposals!=root.GetProperty("proposed").GetInt32()||approved.Length+drafts.Count+missing!=canonical.Count)return Reject("inconsistent_partition");
            return new(true,"review_required",drafts,approved.Length,missing);
        }
        catch(Exception ex) when(ex is JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException or ArgumentException)
        {return Reject("malformed_receipt");}
    }
}
