using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
namespace Lyravoxen.Services;

// Independent review-only contract. Never writes catalogue or controls projection.
internal static class StructuralReviewProcess
{
    internal sealed record Binding(string Composition,string Recording,string Reference,string Session,string Revision);
    internal sealed record Request(Binding Identity,string Grid,string ReferenceSha,string TargetSha,double Duration,IReadOnlyList<string> Occurrences);
    internal sealed record Line(string Id,double? Start);
    internal sealed record Result(bool Ready,string Reason,IReadOnlyList<Line> Lines)
    { public bool CanApplyAutomatically => false; }
    static Result Fail(string reason)=>new(false,reason,Array.Empty<Line>());
    static bool Hash(string? s)=>s is not null&&s.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    static bool Unique(JsonElement e)=>e.ValueKind switch {
        JsonValueKind.Object=>e.EnumerateObject().Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count()==e.EnumerateObject().Count()&&e.EnumerateObject().All(p=>Unique(p.Value)),
        JsonValueKind.Array=>e.EnumerateArray().All(Unique),_=>true};
    static bool Valid(Request q)=>q.Identity is not null&&new[]{q.Identity.Composition,q.Identity.Recording,q.Identity.Reference,q.Identity.Session,q.Identity.Revision}.All(s=>!string.IsNullOrWhiteSpace(s)&&s.Length<=256)
        &&q.Identity.Recording!=q.Identity.Reference&&Hash(q.Grid)&&Hash(q.ReferenceSha)&&Hash(q.TargetSha)&&q.ReferenceSha!=q.TargetSha
        &&double.IsFinite(q.Duration)&&q.Duration>=8&&q.Duration<=330&&q.Occurrences.Count is >=1 and <=64
        &&q.Occurrences.All(s=>!string.IsNullOrWhiteSpace(s)&&s.Length<=256)&&q.Occurrences.Distinct(StringComparer.Ordinal).Count()==q.Occurrences.Count;
    static bool Identity(JsonElement b,Binding x)=>b.GetProperty("composition").GetString()==x.Composition
        &&b.GetProperty("recording").GetString()==x.Recording&&b.GetProperty("reference").GetString()==x.Reference
        &&b.GetProperty("session").GetString()==x.Session&&b.GetProperty("revision").GetString()==x.Revision;
    internal static Result Read(string json,Request q,string manifestSha)
    {
        try {
            if(!Valid(q)||!Hash(manifestSha)||json.Length>65536)return Fail("input");
            using var d=JsonDocument.Parse(json);var r=d.RootElement;
            string? S(string k)=>r.GetProperty(k).GetString();
            if(!Unique(r)||S("schema")!="lyravoxen-structural-result-v233"||S("manifest")!=manifestSha||!Identity(r.GetProperty("binding"),q.Identity)
                ||S("grid")!=q.Grid||S("reference_sha")!=q.ReferenceSha||S("target_sha")!=q.TargetSha||!Hash(S("receipt"))
                ||r.GetProperty("projectionAuthority").ValueKind!=JsonValueKind.False||r.GetProperty("requiresReview").ValueKind!=JsonValueKind.True)
                return Fail("binding");
            double duration=r.GetProperty("duration").GetDouble();
            var rows=r.GetProperty("lines");
            if(!double.IsFinite(duration)||Math.Abs(duration-q.Duration)>.000001||rows.GetArrayLength()!=q.Occurrences.Count)return Fail("inventory");
            var lines=new List<Line>();double last=-1;
            int i=0;
            foreach(var row in rows.EnumerateArray()){
                if(row.GetProperty("id").GetString()!=q.Occurrences[i])return Fail("occurrence");
                var t=row.GetProperty("start");double? seconds=null;
                if(t.ValueKind!=JsonValueKind.Null){
                    double v=t.GetDouble();
                    if(!double.IsFinite(v)||v<0||v>=duration||v<=last)return Fail("time");
                    seconds=v;last=v;
                }
                lines.Add(new(q.Occurrences[i++],seconds));
            }
            return lines.Any(l=>l.Start.HasValue)?new(true,"review_only",lines.AsReadOnly()):Fail("no_evidence");
        }catch(Exception ex) when(ex is JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException or FormatException or OverflowException){return Fail("invalid");}
    }
    static async Task<string> Bounded(System.IO.StreamReader reader,int max,CancellationToken ct){
        var buf=new char[4096];var sb=new System.Text.StringBuilder();
        while(true){int n=await reader.ReadAsync(buf.AsMemory(),ct);if(n==0)return sb.ToString();if(sb.Length+n>max)throw new System.IO.InvalidDataException("output limit");sb.Append(buf,0,n);}
    }
    internal static async Task<Result> RunAsync(string python,string script,string manifest,Request q,CancellationToken ct)
    {
        if(!Valid(q)||!System.IO.Path.IsPathFullyQualified(python)||!System.IO.Path.IsPathFullyQualified(script)||!System.IO.Path.IsPathFullyQualified(manifest)
            ||!System.IO.File.Exists(python)||!System.IO.File.Exists(script)||!System.IO.File.Exists(manifest))return Fail("unavailable");
        try {
            if(new System.IO.FileInfo(manifest).Length>5_000_000)return Fail("manifest_limit");
            var bytes=await System.IO.File.ReadAllBytesAsync(manifest,ct);
            if(bytes.Length>5_000_000)return Fail("manifest_limit");
            string sha=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            using(var doc=JsonDocument.Parse(bytes)){
                var root=doc.RootElement;
                if(!Unique(root)||root.GetProperty("schema").GetString()!="lyravoxen-structural-v233"||!root.GetProperty("authorized_local_inputs").GetBoolean()
                    ||!Identity(root.GetProperty("binding"),q.Identity)||root.GetProperty("grid").GetString()!=q.Grid
                    ||root.GetProperty("reference").GetProperty("source").GetString()!=q.ReferenceSha
                    ||root.GetProperty("target").GetProperty("source").GetString()!=q.TargetSha)return Fail("manifest_binding");
                var occ=root.GetProperty("occurrences");
                if(occ.GetArrayLength()!=q.Occurrences.Count||!occ.EnumerateArray().Select(x=>x[0].GetString()).SequenceEqual(q.Occurrences))return Fail("manifest_occurrences");
            }
            var start=new ProcessStartInfo(python){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=System.IO.Path.GetDirectoryName(script)!};
            foreach(var arg in new[]{"-E","-s","-B",script,manifest,sha})start.ArgumentList.Add(arg);
            start.Environment["OPENBLAS_NUM_THREADS"]="1";start.Environment["OMP_NUM_THREADS"]="1";
            using var p=new Process{StartInfo=start};
            using var deadline=CancellationTokenSource.CreateLinkedTokenSource(ct);deadline.CancelAfter(TimeSpan.FromSeconds(90));
            if(!p.Start())return Fail("start");
            try{
                var output=Bounded(p.StandardOutput,65536,deadline.Token);
                var error=Bounded(p.StandardError,65536,deadline.Token);
                // Observe output limit failures immediately rather than wait for a blocked child.
                var all=Task.WhenAll(output,error);
                var first=await Task.WhenAny(output,error);
                await first;await all;await p.WaitForExitAsync(deadline.Token);
                if(p.ExitCode!=0)return Fail("worker_error");
                return Read(output.Result,q,sha);
            }finally{if(!p.HasExited){try{p.Kill(true);}catch(InvalidOperationException){}}}
        }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Fail("timeout");}
        catch(Exception ex) when(ex is System.IO.IOException or JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException or FormatException or System.ComponentModel.Win32Exception or UnauthorizedAccessException){return Fail("invalid");}
    }
}
