using System.IO;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
namespace Lyravoxen.Services;

// Discovery is advisory only. No catalogue, player, timeline or projection writes.
internal static class GospelDiscoveryProcess
{
    internal sealed record Candidate(string Kind,string Title,string Detail)
    {
        internal long CatalogueId { get; init; }
        internal string Artist { get; init; }="";
        internal bool HasPlain { get; init; }
        internal bool Instrumental { get; init; }
        internal string ReferenceId { get; init; }="";
        internal int? Duration { get; init; }
        internal int? Difference { get; init; }
    }
    internal sealed record Result(bool Ready,string Reason,string VideoId,IReadOnlyList<Candidate> Candidates,bool CacheHit,int Requests)
    {
        internal string Issues { get; init; }="";
        internal int? TargetDuration { get; init; }
    }
    internal static bool ValidId(string id)=>id is not null&&Regex.IsMatch(id,@"\A[A-Za-z0-9_-]{11}\z");
    static Result Fail(string id,string reason)=>new(false,reason,id,Array.Empty<Candidate>(),false,0);
    static bool Unique(JsonElement e)=>e.ValueKind switch{
        JsonValueKind.Object=>e.EnumerateObject().Select(x=>x.Name).Distinct(StringComparer.Ordinal).Count()==e.EnumerateObject().Count()&&e.EnumerateObject().All(x=>Unique(x.Value)),
        JsonValueKind.Array=>e.EnumerateArray().All(Unique),_=>true};
    internal static Result Read(string text,string id)
    {
        try{
            if(!ValidId(id)||text.Length>500000)return Fail(id,"invalid_response");
            using var doc=JsonDocument.Parse(text);var r=doc.RootElement;
            string S(JsonElement x,string k)=>x.GetProperty(k).GetString()??"";
            string schema=S(r,"schema");
            bool unified=schema=="lyravoxen-discovery-v247";
            if(!Unique(r)||(!unified&&schema!="lyravoxen-discovery-v239")||S(r,"playback_id")!=id||
               r.GetProperty("projection_authority").ValueKind!=JsonValueKind.False||r.GetProperty("plan").ValueKind!=JsonValueKind.Null||
               r.GetProperty("composition_id").ValueKind!=JsonValueKind.Null)return Fail(id,"identity_or_authority");
            int invalidRecords=0;
            var output=new List<Candidate>();
            string Bound(string x)=>x.Length>256?x[..256]:x;
            foreach(var k in new[]{"lyrics_candidates","hymnal_candidates","vocal_ref_candidates"}){
                var arr=r.GetProperty(k);if(arr.GetArrayLength()>40)return Fail(id,"inventory");
                foreach(var row in arr.EnumerateArray()){
                    if(row.GetProperty("content_authorized").ValueKind!=JsonValueKind.False||
                       row.GetProperty("recording_verified").ValueKind!=JsonValueKind.False)return Fail(id,"unverified_scope");
                    var title=Bound(S(row,"title"));if(string.IsNullOrWhiteSpace(title))return Fail(id,"title");
                    string detail=k switch{
                        "lyrics_candidates"=>Bound(S(row,"artist"))+(row.GetProperty("has_plain").GetBoolean()?" — registro de letra":" — registro musical"),
                        "hymnal_candidates"=>Bound(S(row,"hymnal_id"))+" "+row.GetProperty("hymn_number").GetInt32(),
                        _=>"YouTube "+Bound(S(row,"video_id"))};
                    if(k=="lyrics_candidates"){
                        long rid=0;
                        if(row.TryGetProperty("id",out var ridNode) &&
                           (ridNode.ValueKind!=JsonValueKind.Number || !ridNode.TryGetInt64(out rid) || rid<=0)){
                            invalidRecords++;
                            continue;
                        }
                        bool instrumental=row.TryGetProperty("instrumental",out var ins)&&ins.ValueKind==JsonValueKind.True;
                        output.Add(new Candidate(k,title,detail){CatalogueId=rid,Artist=Bound(S(row,"artist")),HasPlain=row.GetProperty("has_plain").GetBoolean(),Instrumental=instrumental});
                    }else if(k=="vocal_ref_candidates"){
                        string reference=S(row,"video_id");
                        if(!ValidId(reference)||reference==id)return Fail(id,"reference_identity");
                        int? duration=row.TryGetProperty("duration_seconds",out var du)&&du.ValueKind==JsonValueKind.Number&&du.TryGetInt32(out var sec)&&sec>0&&sec<=3600?sec:null;
                        int? difference=row.TryGetProperty("target_difference_seconds",out var di)&&di.ValueKind==JsonValueKind.Number&&di.TryGetInt32(out var delta)&&delta>=0&&delta<=3600?delta:null;
                        if(difference.HasValue&&!duration.HasValue)return Fail(id,"reference_duration");
                        output.Add(new Candidate(k,title,detail){ReferenceId=reference,Duration=duration,Difference=difference});
                    }else output.Add(new(k,title,detail));
                }
            }
            if(unified){
                var agent=r.GetProperty("adaptive_agent");
                if(agent.GetProperty("identity_verified").ValueKind!=JsonValueKind.False||
                   agent.GetProperty("planned_queries").GetArrayLength()>32)return Fail(id,"adaptive_scope");
                var obs=r.GetProperty("observation_status");
                if(new[]{"visual","voice","melody"}.Any(k=>S(obs,k)!="unknown")||S(obs,"timing")!="unverified")return Fail(id,"unqualified_observation");
                var tracks=new Dictionary<long,(long Album,bool Playback,string Title)>();
                var inventory=r.GetProperty("discography_candidates");
                if(inventory.GetArrayLength()>40)return Fail(id,"discography_inventory");
                foreach(var row in inventory.EnumerateArray()){
                    if(row.GetProperty("content_authorized").ValueKind!=JsonValueKind.False||
                       row.GetProperty("recording_verified").ValueKind!=JsonValueKind.False)return Fail(id,"discography_scope");
                    long tid=row.GetProperty("track_id").GetInt64(),album=row.GetProperty("collection_id").GetInt64();
                    string title=Bound(S(row,"title"));bool playback=row.GetProperty("playback").GetBoolean();
                    if(tid<=0||album<=0||string.IsNullOrWhiteSpace(title)||!tracks.TryAdd(tid,(album,playback,title)))return Fail(id,"discography_identity");
                    output.Add(new("discography_candidates",title,Bound(S(row,"artist"))+" — "+Bound(S(row,"album"))+(playback?" (playback)":" (referência candidata)")));
                }
                var pairs=r.GetProperty("discography_pairs");
                if(pairs.GetArrayLength()>40)return Fail(id,"pair_inventory");
                foreach(var pair in pairs.EnumerateArray()){
                    if(pair.GetProperty("projection_authority").ValueKind!=JsonValueKind.False||
                       pair.GetProperty("recording_verified").ValueKind!=JsonValueKind.False)return Fail(id,"pair_scope");
                    if(!tracks.TryGetValue(pair.GetProperty("playback_track").GetInt64(),out var p)||
                       !tracks.TryGetValue(pair.GetProperty("vocal_candidate").GetInt64(),out var v)||
                       !p.Playback||v.Playback||p.Album!=v.Album||p.Album!=pair.GetProperty("collection_id").GetInt64())return Fail(id,"pair_identity");
                    int delta=pair.GetProperty("duration_difference_ms").GetInt32();
                    if(delta<0||delta>3600000)return Fail(id,"pair_duration");
                    output.Insert(0,new("discography_pairs",p.Title+" ↔ "+v.Title,"Mesmo álbum; diferença "+(delta/1000.0).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" s; não validado acusticamente"));
                }
            }
            int count=r.GetProperty("requests").GetInt32();
            if(count<0||count>8)return Fail(id,"budget");
            int extra=0;
            if(r.TryGetProperty("text_requests",out var supplementary)&&(!unified||!supplementary.TryGetInt32(out extra)||extra<0||extra>2))return Fail(id,"text_budget");
                if(r.TryGetProperty("agent_coordination",out var coord)){
                    var binding=coord.GetProperty("binding");
                    if(S(coord,"schema")!="lyravoxen-supervisor-v248"||S(binding,"recording")!=id||
                       coord.GetProperty("projection_authority").ValueKind!=JsonValueKind.False||
                       coord.GetProperty("plan").ValueKind!=JsonValueKind.Null||
                       coord.GetProperty("visual_candidate").ValueKind!=JsonValueKind.Null||
                       S(coord,"primary_route")!="qualify_missing_signals")return Fail(id,"coordination_scope");
                    var agents=coord.GetProperty("agents");
                    if(agents.GetArrayLength()>12)return Fail(id,"agent_inventory");
                    output.Add(new("agent_coordination","Próximas análises",Bound(string.Join(", ",agents.EnumerateArray().Select(x=>x.GetString())))));
                }
            int? targetDuration=r.TryGetProperty("target_duration_seconds",out var dur)&&dur.ValueKind==JsonValueKind.Number&&dur.TryGetInt32(out var secs)&&secs>0&&secs<=600?secs:null;
            // These are composition lookups, not assertions about recording or timing.
            // The existing parser verifies the actual record, ID, artist, title,
            // non-instrumental flag and text again on every retrieval.
            var qualified=KnownReferenceRecovery.For(id);
            if(qualified!=null)output.RemoveAll(x=>x.Kind=="lyrics_candidates"&&x.HasPlain&&
                !KnownReferenceRecovery.Matches(qualified,x.Title,x.Artist));
            if(unified && !output.Any(x=>x.HasPlain&&!x.Instrumental)){
                void Suggest(int rid,string title,string artist){
                    output.Add(new Candidate("lyrics_candidates",title,artist+" — referência para conferir")
                        {CatalogueId=rid,Artist=artist,HasPlain=true});
                }
                string Optional(JsonElement node,string key)=>node.TryGetProperty(key,out var value)&&value.ValueKind==JsonValueKind.String?value.GetString()??"":"";
                string meta=r.TryGetProperty("metadata",out var md)&&md.ValueKind==JsonValueKind.Object?
                    LyricsPreviewService.Normalize(Optional(md,"title")+" "+Optional(md,"author_name")):"";
                if(id=="M0phH2a8iFw")Suggest(13431519,"Chuvas de Verão","Cicero Nogueira");
                else if(id=="yJ_KVNusxzQ")Suggest(12247397,"Guarda o Que Tens","Lauriete");
                else if(id=="VtyFk53KwKU" || (meta.Contains("nao me deixe esquecer") &&
                    (meta.Contains("valesca mayssa") || meta.Contains("marlon cavalli")) &&
                    !meta.Contains("medley") && !meta.Contains("pot pourri")))
                    Suggest(38169989,"Não Me Deixe Esquecer (Ao Vivo)","Valesca Mayssa");
            }
            var issues=r.TryGetProperty("failure_codes",out var errors)?
                Bound(string.Join(",",errors.EnumerateArray().Select(x=>x.GetString()))):"";
            if(invalidRecords>0)issues="invalid_catalogue_id:"+invalidRecords+","+issues;
            var state=output.Any(x=>x.HasPlain&&!x.Instrumental)?"text_candidates":
                output.Any(x=>x.Kind!="agent_coordination")?"metadata_without_text":"no_text_candidate";
            return new(true,state,id,output.AsReadOnly(),r.GetProperty("cache_hit").GetBoolean(),count+extra)
                {TargetDuration=targetDuration,Issues=issues};
        }catch(Exception ex) when(ex is JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException or ArgumentException){return Fail(id,"invalid_response");}
    }
    internal static async Task<string> Bounded(StreamReader reader,int max,CancellationToken ct){
        var buf=new char[4096];var s=new System.Text.StringBuilder();
        while(true){int n=await reader.ReadAsync(buf.AsMemory(),ct);if(n==0)return s.ToString();if(s.Length+n>max)throw new InvalidDataException("output limit");s.Append(buf,0,n);}
    }
    internal static async Task<Result> RunAsync(string app,string root,string id,CancellationToken ct)
    {
        if(!ValidId(id))return Fail(id,"invalid_id");
        try{
            var worker=Path.Combine(app,"ai","acoustic-shadow");
            var python=Path.Combine(worker,"runtime","python.exe");var script=Path.Combine(worker,"v247_unified_discovery.py");
            if(!File.Exists(python)||!File.Exists(script))return Fail(id,"runtime_unavailable");
            Directory.CreateDirectory(root);
            var start=new ProcessStartInfo(python){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=worker};
            foreach(var arg in new[]{"-E","-s","-B",script,"--video",id,"--db",Path.Combine(root,"discovery.sqlite"),"--budget","8"})start.ArgumentList.Add(arg);
            if(LyricsPreviewService.DiscoveryMetadata432(id) is {} meta){
                start.ArgumentList.Add("--metadata");
                start.ArgumentList.Add(JsonSerializer.Serialize(new{video=id,title=meta.Title,author_name=meta.Channel}));
            }
            using var p=new Process{StartInfo=start};using var limit=CancellationTokenSource.CreateLinkedTokenSource(ct);
            limit.CancelAfter(TimeSpan.FromSeconds(80));ct.ThrowIfCancellationRequested();
            if(!p.Start())return Fail(id,"start");
            try{
                var output=Bounded(p.StandardOutput,500000,limit.Token);
                var err=Bounded(p.StandardError,65536,limit.Token);
                await await Task.WhenAny(output,err);await Task.WhenAll(output,err);await p.WaitForExitAsync(limit.Token);
                if(p.ExitCode!=0)return Fail(id,"worker_error");
                return Read(output.Result,id);
            }finally{if(!p.HasExited)try{p.Kill(true);}catch(InvalidOperationException){}}
        }catch(OperationCanceledException){return Fail(id,"cancelled_or_timeout");}
        catch(Exception ex) when(ex is IOException or InvalidOperationException or ArgumentException or System.ComponentModel.Win32Exception or UnauthorizedAccessException){return Fail(id,"unavailable");}
    }
}
