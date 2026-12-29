using System.IO;
using System.Diagnostics;
using System.Text.Json;
using System.Security.Cryptography;
namespace Lyravoxen.Services;

// Separate observation contract: never return LyricCue or modify the existing journal.
internal static class TonalShadowProcess
{
    internal sealed record Result(bool Ready,string Reason,int Proposed,int Total,string? EvidencePath);
    internal static async Task<Result> RunAsync(string app,string manifest,string evidence,BlindPhraseReviewBridge.Binding binding,CancellationToken ct)
    {
        Result Fail(string reason)=>new(false,reason,0,0,null);
        var worker=Path.Combine(app,"ai","acoustic-shadow");
        var python=Path.Combine(worker,"runtime","python.exe");
        var script=Path.Combine(worker,"v211_tonal_shadow_worker.py");
        if(!Path.IsPathFullyQualified(manifest)||!Path.IsPathFullyQualified(evidence)||!File.Exists(python)||!File.Exists(script)||!File.Exists(manifest))
            return Fail("shadow_unavailable");
        string temp=Path.Combine(Path.GetTempPath(),"Lyravoxen-Tonal-"+Guid.NewGuid().ToString("N"));
        try
        {
            if(new FileInfo(manifest).Length>2_000_000)return Fail("manifest_limit");
            using var input=JsonDocument.Parse(await File.ReadAllTextAsync(manifest,ct));
            var pairs=input.RootElement.GetProperty("pairs");
            if(!input.RootElement.GetProperty("authorized_local_inputs").GetBoolean()||pairs.GetArrayLength()!=1)return Fail("manifest_scope");
            var p=pairs[0];var a=p.GetProperty("reference");var b=p.GetProperty("target");
            if(p.GetProperty("pair_id").GetString()!=binding.PairId||a.GetProperty("video_id").GetString()!=binding.ReferenceId||
               b.GetProperty("video_id").GetString()!=binding.TargetId||b.GetProperty("sha256").GetString()!=binding.AudioSha256||
               a.GetProperty("annotations_sha256").GetString()!=binding.AnnotationSha256)return Fail("manifest_binding");
            string root=Path.GetDirectoryName(manifest)!;
            string annotation=Path.GetFullPath(Path.Combine(root,a.GetProperty("annotations").GetString()!));
            if(!annotation.StartsWith(Path.GetFullPath(root)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||
                !File.Exists(annotation)||new FileInfo(annotation).Length>2_000_000)return Fail("annotation_path");
            var bytes=await File.ReadAllBytesAsync(annotation,ct);
            if(!Convert.ToHexString(SHA256.HashData(bytes)).Equals(binding.AnnotationSha256,StringComparison.OrdinalIgnoreCase))return Fail("annotation_hash");
            using var annotations=JsonDocument.Parse(bytes);
            var ids=annotations.RootElement.GetProperty("lines").EnumerateArray().Select(x=>x.GetProperty("line_id").GetString()).ToArray();
            if(ids.Length is <1 or >100||ids.Any(string.IsNullOrWhiteSpace)||ids.Distinct(StringComparer.Ordinal).Count()!=ids.Length)return Fail("annotation_inventory");
            Directory.CreateDirectory(temp);
            string output=Path.Combine(temp,"shadow.json");
            var start=new ProcessStartInfo(python){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=temp};
            foreach(var arg in new[]{"-E","-s","-B",script,manifest,output})start.ArgumentList.Add(arg);
            start.Environment["OMP_NUM_THREADS"]="1";start.Environment["OPENBLAS_NUM_THREADS"]="1";start.Environment["NUMBA_NUM_THREADS"]="1";
            using var process=new Process{StartInfo=start};
            using var deadline=CancellationTokenSource.CreateLinkedTokenSource(ct);
            deadline.CancelAfter(TimeSpan.FromMinutes(4));
            if(!process.Start())return Fail("shadow_start");
            try{
                var stdout=BasicPitchNoteRuntimeClient.ReadBoundedAsync(process.StandardOutput,65536,deadline.Token);
                var stderr=BasicPitchNoteRuntimeClient.ReadBoundedAsync(process.StandardError,65536,deadline.Token);
                await process.WaitForExitAsync(deadline.Token);
                await Task.WhenAll(stdout,stderr);
                if(process.ExitCode!=0||!File.Exists(output)||new FileInfo(output).Length>2_000_000)return Fail("shadow_process_failed");
                var receipt=await File.ReadAllBytesAsync(output,deadline.Token);
                using var doc=JsonDocument.Parse(receipt);
                var r=doc.RootElement;
                string? S(string n)=>r.GetProperty(n).GetString();
                if(S("schema")!="lyravoxen-tonal-shadow-v1"||S("pair_id")!=binding.PairId||S("reference_id")!=binding.ReferenceId||
                    S("target_id")!=binding.TargetId||S("target_sha256")!=binding.AudioSha256||S("reference_annotation_sha256")!=binding.AnnotationSha256||
                    r.GetProperty("automatic_projection").GetBoolean()||r.GetProperty("target_truth_used").GetBoolean()||
                    !r.GetProperty("requires_review").GetBoolean()||r.GetProperty("eligible_for_existing_review_bridge").GetBoolean())return Fail("shadow_policy");
                double duration=r.GetProperty("duration").GetDouble();
                if(!double.IsFinite(duration)||Math.Abs(duration-binding.Duration)>.05)return Fail("shadow_duration");
                var rows=r.GetProperty("rows");
                if(rows.GetArrayLength()!=ids.Length)return Fail("shadow_inventory");
                int i=0,n=0;double last=-1;
                foreach(var row in rows.EnumerateArray()){
                    if(row.GetProperty("line_id").GetString()!=ids[i++])return Fail("shadow_line");
                    var value=row.GetProperty("proposed_start");var status=row.GetProperty("status").GetString();
                    if(value.ValueKind==JsonValueKind.Null){if(status!="unresolved")return Fail("shadow_status");continue;}
                    double t=value.GetDouble();
                    if(status!="shadow"||!double.IsFinite(t)||t<0||t>=duration||t<=last)return Fail("shadow_bounds");
                    last=t;n++;
                }
                Directory.CreateDirectory(evidence);
                if(Directory.EnumerateFiles(evidence,"tonal-shadow-*.json").Take(1000).Count()>=1000)return Fail("shadow_journal_full");
                string path=Path.Combine(evidence,"tonal-shadow-"+Convert.ToHexString(SHA256.HashData(receipt))+".json");
                if(!File.Exists(path)){
                    string staging=path+"."+Guid.NewGuid().ToString("N")+".tmp";
                    try{await File.WriteAllBytesAsync(staging,receipt,ct);try{File.Move(staging,path);}catch(IOException) when(File.Exists(path)){}}
                    finally{if(File.Exists(staging))File.Delete(staging);}
                }
                if(!(await File.ReadAllBytesAsync(path,ct)).AsSpan().SequenceEqual(receipt))return Fail("shadow_journal_identity");
                return new(true,"shadow_only",n,ids.Length,path);
            }finally{if(!process.HasExited){try{process.Kill(true);}catch(InvalidOperationException){}}}
        }
        catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Fail("shadow_timeout");}
        catch(Exception ex) when(ex is IOException or JsonException or InvalidOperationException or UnauthorizedAccessException or ArgumentException or KeyNotFoundException or System.ComponentModel.Win32Exception or FormatException)
        {return Fail("shadow_invalid");}
        finally{try{Directory.Delete(temp,true);}catch(IOException){}catch(UnauthorizedAccessException){}}
    }
}
