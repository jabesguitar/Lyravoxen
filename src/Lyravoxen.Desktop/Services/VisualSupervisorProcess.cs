using System.IO;
using System.Diagnostics;
using System.Text.Json;
using System.Security.Cryptography;
using System.Globalization;
namespace Lyravoxen.Services;
internal static class VisualSupervisorProcess
{
    internal sealed record Card(double Start,double End,string Text);
    internal sealed record Result(bool Ready,string Reason,IReadOnlyList<Card> Cards,double Throughput,int Samples,int Processes);
    static Result Fail(string why)=>new(false,why,Array.Empty<Card>(),0,0,0);
    static bool Unique(JsonElement e)=>e.ValueKind switch{
        JsonValueKind.Object=>e.EnumerateObject().Select(x=>x.Name).Distinct(StringComparer.Ordinal).Count()==e.EnumerateObject().Count()&&e.EnumerateObject().All(x=>Unique(x.Value)),
        JsonValueKind.Array=>e.EnumerateArray().All(Unique),_=>true};
    internal static Result Read(string text,string id,string session,string revision,string sha,double duration)
    {
        try{
            if(text.Length>500000||!double.IsFinite(duration)||duration<=0||duration>300)return Fail("bounds");
            using var doc=JsonDocument.Parse(text);var root=doc.RootElement;var binding=root.GetProperty("binding");
            string S(JsonElement a,string k)=>a.GetProperty(k).GetString()??"";
            if(!Unique(root)||S(root,"schema")!="lyravoxen-supervisor-v248"||S(binding,"recording")!=id||S(binding,"session")!=session||
               S(binding,"revision")!=revision||S(root,"source_sha256")!=sha||root.GetProperty("projection_authority").ValueKind!=JsonValueKind.False||
               root.GetProperty("plan").ValueKind!=JsonValueKind.Null)return Fail("binding");
            var v=root.GetProperty("visual_candidate");double sourceDuration=v.GetProperty("duration").GetDouble();
            if(S(v,"source_sha256")!=sha||v.GetProperty("projection_authority").ValueKind!=JsonValueKind.False||
               v.GetProperty("lyrics_verified").ValueKind!=JsonValueKind.False||!double.IsFinite(sourceDuration)||Math.Abs(sourceDuration-duration)>.25)return Fail("visual_scope");
            var signals=root.GetProperty("signals");
            if(S(signals,"voice")!="unknown"||S(signals,"melody")!="unknown")return Fail("unqualified_audio");
            var rows=v.GetProperty("cards");if(rows.GetArrayLength()>1200)return Fail("inventory");
            var cards=new List<Card>();double last=0;
            foreach(var c in rows.EnumerateArray()){
                double a=c.GetProperty("start").GetDouble(),b=c.GetProperty("end").GetDouble(),confidence=c.GetProperty("confidence").GetDouble();string txt=S(c,"text");
                if(!double.IsFinite(a)||!double.IsFinite(b)||!double.IsFinite(confidence)||a<last||b<=a||b>duration+.25||
                    confidence<70||string.IsNullOrWhiteSpace(txt)||txt.Length>4096||S(c,"timing_kind")!="visible_card_not_vocal_onset")return Fail("card_scope");
                cards.Add(new(a,b,txt));last=b;
            }
            double speed=v.GetProperty("scan_realtime_factor").GetDouble();int samples=v.GetProperty("samples").GetInt32(),processes=v.GetProperty("ocr_processes").GetInt32();
            if(!double.IsFinite(speed)||speed<=0||samples<0||samples>1202||processes<0||processes>samples)return Fail("metrics");
            return new(true,S(root,"primary_route"),cards.AsReadOnly(),speed,samples,processes);
        }catch(Exception e) when(e is JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException or ArgumentException){return Fail("invalid_response");}
    }
    internal static async Task<Result> RunAsync(string app,string source,string id,string session,string revision,double duration,CancellationToken ct)
    {
        if(!GospelDiscoveryProcess.ValidId(id)||!Path.IsPathFullyQualified(source)||!File.Exists(source)||!double.IsFinite(duration)||duration<=0||duration>300)return Fail("unavailable");
        try{
            if(new FileInfo(source).Length>250_000_000)return Fail("size");
            string sha;await using(var file=File.OpenRead(source)){sha=Convert.ToHexString(await SHA256.HashDataAsync(file,ct)).ToLowerInvariant();}
            string worker=Path.Combine(app,"ai","acoustic-shadow"),python=Path.Combine(worker,"runtime","python.exe"),script=Path.Combine(worker,"v250_visual_worker.py");
            if(!File.Exists(python)||!File.Exists(script))return Fail("runtime_unavailable");
            var start=new ProcessStartInfo(python){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=worker};
            foreach(var arg in new[]{"-E","-s","-B",script,"--source",source,"--sha",sha,"--recording",id,"--session",session,"--revision",revision,"--duration",duration.ToString("R",CultureInfo.InvariantCulture)})start.ArgumentList.Add(arg);
            using var limit=CancellationTokenSource.CreateLinkedTokenSource(ct);limit.CancelAfter(TimeSpan.FromMinutes(4));
            using var p=new Process{StartInfo=start};limit.Token.ThrowIfCancellationRequested();if(!p.Start())return Fail("start");
            try{
                var o=GospelDiscoveryProcess.Bounded(p.StandardOutput,500000,limit.Token);var e=GospelDiscoveryProcess.Bounded(p.StandardError,65536,limit.Token);
                await await Task.WhenAny(o,e);await Task.WhenAll(o,e);await p.WaitForExitAsync(limit.Token);
                if(p.ExitCode!=0)return Fail("visual_runtime_or_source_unavailable");
                return Read(o.Result,id,session,revision,sha,duration);
            }finally{if(!p.HasExited)try{p.Kill(true);}catch(InvalidOperationException){}}
        }catch(OperationCanceledException){return Fail("cancelled_or_timeout");}
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or System.ComponentModel.Win32Exception){return Fail("unavailable");}
    }
}
