using System.IO;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
namespace Lyravoxen.Services;

// Discovery is advisory only. No catalogue, player, timeline or projection writes.
internal static class GospelDiscoveryProcess
{
    internal sealed record Candidate(string Kind,string Title,string Detail);
    internal sealed record Result(bool Ready,string Reason,string VideoId,IReadOnlyList<Candidate> Candidates,bool CacheHit,int Requests);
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
            if(!Unique(r)||S(r,"schema")!="lyravoxen-discovery-v239"||S(r,"playback_id")!=id||
               r.GetProperty("projection_authority").ValueKind!=JsonValueKind.False||r.GetProperty("plan").ValueKind!=JsonValueKind.Null||
               r.GetProperty("composition_id").ValueKind!=JsonValueKind.Null)return Fail(id,"identity_or_authority");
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
                    output.Add(new(k,title,detail));
                }
            }
            int count=r.GetProperty("requests").GetInt32();
            if(count<0||count>8)return Fail(id,"budget");
            return new(true,Bound(S(r,"hymnal_status")),id,output.AsReadOnly(),r.GetProperty("cache_hit").GetBoolean(),count);
        }catch(Exception ex) when(ex is JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException or ArgumentException){return Fail(id,"invalid_response");}
    }
    static async Task<string> Bounded(StreamReader reader,int max,CancellationToken ct){
        var buf=new char[4096];var s=new System.Text.StringBuilder();
        while(true){int n=await reader.ReadAsync(buf.AsMemory(),ct);if(n==0)return s.ToString();if(s.Length+n>max)throw new InvalidDataException("output limit");s.Append(buf,0,n);}
    }
    internal static async Task<Result> RunAsync(string app,string root,string id,CancellationToken ct)
    {
        if(!ValidId(id))return Fail(id,"invalid_id");
        try{
            var worker=Path.Combine(app,"ai","acoustic-shadow");
            var python=Path.Combine(worker,"runtime","python.exe");var script=Path.Combine(worker,"v239_hymnal_discovery.py");
            if(!File.Exists(python)||!File.Exists(script))return Fail(id,"runtime_unavailable");
            Directory.CreateDirectory(root);
            var start=new ProcessStartInfo(python){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=worker};
            foreach(var arg in new[]{"-E","-s","-B",script,"--video",id,"--db",Path.Combine(root,"discovery.sqlite"),"--budget","8"})start.ArgumentList.Add(arg);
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
