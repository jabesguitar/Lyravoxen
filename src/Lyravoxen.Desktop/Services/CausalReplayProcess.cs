using System.Diagnostics;
using System.IO;
using System.Text.Json;
namespace Lyravoxen.Services;

// V219: receive causal replay observations, never modify cues or publish.
internal static class CausalReplayProcess
{
    internal sealed record Result(bool Ready,string Reason,int Frames,int Proposed);
    internal static async Task<Result> RunAsync(string app,string manifest,BlindPhraseReviewBridge.Binding binding,CancellationToken ct)
    {
        Result Fail(string reason)=>new(false,reason,0,0);
        var worker=Path.Combine(app,"ai","acoustic-shadow");
        var python=Path.Combine(worker,"runtime","python.exe");
        var script=Path.Combine(worker,"v219_causal_replay.py");
        if(!Path.IsPathFullyQualified(manifest)||!File.Exists(manifest)||!File.Exists(python)||!File.Exists(script))return Fail("unavailable");
        try{
            if(new FileInfo(manifest).Length>2_000_000)return Fail("manifest_limit");
            using var m=JsonDocument.Parse(await File.ReadAllTextAsync(manifest,ct));
            var pairs=m.RootElement.GetProperty("pairs");
            if(!m.RootElement.GetProperty("authorized_local_inputs").GetBoolean()||pairs.GetArrayLength()!=1)return Fail("manifest_scope");
            var pair=pairs[0];var a=pair.GetProperty("reference");var b=pair.GetProperty("target");
            if(pair.GetProperty("pair_id").GetString()!=binding.PairId||a.GetProperty("video_id").GetString()!=binding.ReferenceId||
                b.GetProperty("video_id").GetString()!=binding.TargetId||b.GetProperty("sha256").GetString()!=binding.AudioSha256||
                a.GetProperty("annotations_sha256").GetString()!=binding.AnnotationSha256)return Fail("manifest_binding");
            var generation=Guid.NewGuid().ToString("N");
            var start=new ProcessStartInfo(python){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=worker};
            foreach(var arg in new[]{"-E","-s","-B",script,manifest,generation})start.ArgumentList.Add(arg);
            start.Environment["OPENBLAS_NUM_THREADS"]="1";start.Environment["OMP_NUM_THREADS"]="1";start.Environment["NUMBA_NUM_THREADS"]="1";
            using var process=new Process{StartInfo=start};
            using var deadline=CancellationTokenSource.CreateLinkedTokenSource(ct);
            deadline.CancelAfter(TimeSpan.FromMinutes(4));
            if(!process.Start())return Fail("start");
            try{
                var stderr=BasicPitchNoteRuntimeClient.ReadBoundedAsync(process.StandardError,65536,deadline.Token);
                int expected=0,total=0,proposed=0;double duration=0,referenceDuration=0;string? cache=null;bool finished=false;
                while(true){
                    var line=await process.StandardOutput.ReadLineAsync(deadline.Token);
                    if(line is null)break;
                    if(line.Length>8192||expected>1322||finished)return Fail("stream_limit");
                    using var doc=JsonDocument.Parse(line);var r=doc.RootElement;
                    string? S(string n)=>r.GetProperty(n).GetString();
                    if(S("schema")!="lyravoxen-causal-replay-v219"||S("generation")!=generation||S("pair")!=binding.PairId||
                        S("reference")!=binding.ReferenceId||S("target")!=binding.TargetId||S("targetSha256")!=binding.AudioSha256||
                        S("annotationSha256")!=binding.AnnotationSha256||r.GetProperty("projectionAuthority").GetBoolean()||
                        r.GetProperty("sequence").GetInt32()!=expected)return Fail("event_binding");
                    int count=r.GetProperty("total").GetInt32();
                    double td=r.GetProperty("targetDuration").GetDouble(),rd=r.GetProperty("referenceDuration").GetDouble();
                    string? h=S("cacheSha256");
                    if(count is <32 or >1320||!double.IsFinite(td)||!double.IsFinite(rd)||rd<8||rd>330||
                        Math.Abs(td-binding.Duration)>.05||count!=(int)Math.Floor(td*4)||h is null||h.Length!=64||!h.All(Uri.IsHexDigit))return Fail("event_bounds");
                    if(expected==0){
                        if(S("kind")!="start")return Fail("start_event");
                        total=count;duration=td;referenceDuration=rd;cache=h;
                    }else{
                        if(count!=total||td!=duration||rd!=referenceDuration||h!=cache)return Fail("stream_identity");
                        if(expected<=total){
                            if(S("kind")!="frame"||Math.Abs(r.GetProperty("targetSeconds").GetDouble()-(expected-1)*.25)>.000001)return Fail("frame_time");
                            var value=r.GetProperty("referenceSeconds");
                            if(value.ValueKind!=JsonValueKind.Null){
                                double t=value.GetDouble();
                                if(expected<16||S("reason")!="candidate"||!double.IsFinite(t)||t<0||t>=referenceDuration)return Fail("candidate_bounds");
                                proposed++;
                            }else if(S("reason")=="candidate")return Fail("missing_candidate");
                        }else{
                            if(expected!=total+1||S("kind")!="finish"||r.GetProperty("proposed").GetInt32()!=proposed)return Fail("finish_event");
                            finished=true;
                        }
                    }
                    expected++;
                }
                await process.WaitForExitAsync(deadline.Token);await stderr;
                if(process.ExitCode!=0||!finished)return Fail("incomplete");
                return new(true,"causal_replay_only",total,proposed);
            }finally{if(!process.HasExited){try{process.Kill(true);}catch(InvalidOperationException){}}}
        }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Fail("timeout");}
        catch(Exception ex) when(ex is IOException or JsonException or InvalidOperationException or UnauthorizedAccessException or ArgumentException or KeyNotFoundException or System.ComponentModel.Win32Exception or FormatException){return Fail("invalid");}
    }
}
