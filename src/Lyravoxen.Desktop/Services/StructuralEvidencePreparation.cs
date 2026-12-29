using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Lyravoxen.Models;
namespace Lyravoxen.Services;

// Local, explicitly authorized evidence package. It contains features/score
// occurrence association, never a previously synchronized target profile.
// The recording association is provenance from the source, not proof of audio identity.
internal static class StructuralEvidencePreparation
{
    internal static string CandidatePath(string root,string videoId)
    {
        var key=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(videoId))).ToLowerInvariant();
        return Path.Combine(root,"StructuralEvidence",key+".json");
    }

    internal static string PlanPath(string root,string videoId)=>Path.Combine(root,"StructuralPlans",Path.GetFileName(CandidatePath(root,videoId)));
    static StructuralEditorDraftAdapter.Stage Fail(string reason)=>new(false,reason,null,0,0,0);
    static bool Unique(JsonElement e)=>e.ValueKind switch{
        JsonValueKind.Object=>e.EnumerateObject().Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count()==e.EnumerateObject().Count()&&e.EnumerateObject().All(p=>Unique(p.Value)),
        JsonValueKind.Array=>e.EnumerateArray().All(Unique),_=>true};
    internal static async Task<StructuralEditorDraftAdapter.Stage> RunAsync(string app,string source,string scratch,LibraryVideo video,
        int size,string session,double duration,CancellationToken ct)
    {
        if(!Path.IsPathFullyQualified(source)||!File.Exists(source)||!double.IsFinite(duration)||duration<8||duration>330||
           video.IsOffline||string.IsNullOrWhiteSpace(session)||session.Length>256)return Fail("unavailable");
        string? generated=null;
        try{
            if(new FileInfo(source).Length>5_000_000)return Fail("manifest_limit");
            var raw=await File.ReadAllBytesAsync(source,ct);
            if(raw.Length>5_000_000)return Fail("manifest_limit");
            using var doc=JsonDocument.Parse(raw);var root=doc.RootElement;
            if(!Unique(root))return Fail("duplicate_manifest_members");
            if(root.GetProperty("schema").GetString()!="lyravoxen-structural-plan-v236")
                return await RunManifestAsync(app,source,scratch,video,size,session,duration,ct);
            if(raw.Length>2_000_000||!root.GetProperty("authorized_local_inputs").GetBoolean())return Fail("plan_scope");
            var identity=root.GetProperty("binding");
            var composition=SyncProfileStore.BuildCompositionKey(video.TrackName,video.Artist,video.Composer);
            if(string.IsNullOrWhiteSpace(composition)||identity.GetProperty("composition").GetString()!=composition||
               identity.GetProperty("recording").GetString()!=video.VideoId)return Fail("recording_binding");
            var cards=StructuralEditorDraftAdapter.Cards(video,size);
            var ids=cards.Select(StructuralEditorDraftAdapter.Id).ToArray();
            var rows=root.GetProperty("occurrences");
            if(ids.Length==0||rows.GetArrayLength()!=ids.Length||!rows.EnumerateArray().Select(x=>x[0].GetString()).SequenceEqual(ids))
                return Fail("occurrence_binding");
            var revision=StructuralEditorDraftAdapter.Revision(video,size);
            var worker=Path.Combine(app,"ai","acoustic-shadow");
            var python=Path.Combine(worker,"runtime","python.exe");
            var script=Path.Combine(worker,"v236_structural_evidence_builder.py");
            if(!File.Exists(python)||!File.Exists(script))return Fail("builder_unavailable");
            Directory.CreateDirectory(scratch);
            generated=Path.GetFullPath(Path.Combine(scratch,Guid.NewGuid().ToString("N")+".generated.json"));
            var digest=Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();
            var start=new ProcessStartInfo(python){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=worker};
            foreach(var arg in new[]{"-E","-s","-B",script,source,generated,digest})start.ArgumentList.Add(arg);
            start.Environment["OPENBLAS_NUM_THREADS"]="1";start.Environment["OMP_NUM_THREADS"]="1";
            using var proc=new Process{StartInfo=start};
            using var deadline=CancellationTokenSource.CreateLinkedTokenSource(ct);deadline.CancelAfter(TimeSpan.FromSeconds(90));
            if(!proc.Start())return Fail("builder_start");
            try{
                await proc.WaitForExitAsync(deadline.Token);
                if(proc.ExitCode!=0||!File.Exists(generated))return Fail("builder_rejected");
            }finally{if(!proc.HasExited){try{proc.Kill(true);}catch(InvalidOperationException){}}}
            if(StructuralEditorDraftAdapter.Revision(video,size)!=revision)return Fail("stale_revision");
            return await RunManifestAsync(app,generated,scratch,video,size,session,duration,ct);
        }catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Fail("builder_timeout");}
        catch(Exception ex) when(ex is IOException or JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException or FormatException or OverflowException or NullReferenceException or UnauthorizedAccessException or System.ComponentModel.Win32Exception){return Fail("invalid_plan");}
        finally{if(generated is not null)try{File.Delete(generated);}catch(IOException){}catch(UnauthorizedAccessException){}}
    }
    private static async Task<StructuralEditorDraftAdapter.Stage> RunManifestAsync(string app,string source,string scratch,LibraryVideo video,
        int size,string session,double duration,CancellationToken ct)
    {
        if(!Path.IsPathFullyQualified(source)||!File.Exists(source)||!double.IsFinite(duration)||duration<8||duration>330||
           video.IsOffline||string.IsNullOrWhiteSpace(session)||session.Length>256)return Fail("unavailable");
        string? temp=null;
        try {
            if(new FileInfo(source).Length>5_000_000)return Fail("manifest_limit");
            var bytes=await File.ReadAllBytesAsync(source,ct);
            if(bytes.Length>5_000_000)return Fail("manifest_limit");
            // Parse once before rebuilding to refuse duplicate properties.
            using var check=JsonDocument.Parse(bytes);
            if(!Unique(check.RootElement))return Fail("duplicate_manifest_members");
            var root=JsonNode.Parse(bytes)!.AsObject();
            string S(JsonNode n,string k)=>n[k]!.GetValue<string>();
            if(S(root,"schema")!="lyravoxen-structural-v233"||root["authorized_local_inputs"]!.GetValue<bool>()!=true)return Fail("scope");
            var identity=root["binding"]!;
            string composition=SyncProfileStore.BuildCompositionKey(video.TrackName,video.Artist,video.Composer);
            string reference=S(identity,"reference");
            if(string.IsNullOrWhiteSpace(composition)||S(identity,"composition")!=composition||S(identity,"recording")!=video.VideoId||
               string.IsNullOrWhiteSpace(reference)||reference==video.VideoId)return Fail("recording_binding");
            var cards=StructuralEditorDraftAdapter.Cards(video,size);
            if(cards.Count==0)return Fail("canonical_structure");
            var ids=cards.Select(StructuralEditorDraftAdapter.Id).ToArray();
            var occurrences=root["occurrences"]!.AsArray();
            if(occurrences.Count!=ids.Length||!occurrences.Select(x=>x![0]!.GetValue<string>()).SequenceEqual(ids))
                return Fail("occurrence_binding");
            // Rebind only the transient session and current snapshot revision.
            // Score, recording IDs, occurrence text identities and cache hashes remain fixed.
            string revision=StructuralEditorDraftAdapter.Revision(video,size);
            identity["session"]=session;identity["revision"]=revision;
            var target=root["target"]!;var referenceCache=root["reference"]!;
            var targetBytes=Convert.FromBase64String(S(target,"blob"));
            if(targetBytes.Length>2_000_000)return Fail("cache_limit");
            using var cache=JsonDocument.Parse(targetBytes);
            var cacheRoot=cache.RootElement;
            int frameCount=cacheRoot.GetProperty("frames").GetArrayLength();
            double cacheDuration=frameCount*.25;
            if(frameCount is <32 or >1320||Math.Abs(duration-cacheDuration)>.25)return Fail("duration_binding");
            var q=new StructuralReviewProcess.Request(new(composition,video.VideoId,reference,session,revision),
                S(root,"grid"),S(referenceCache,"source"),S(target,"source"),cacheDuration,ids);
            var worker=Path.Combine(app,"ai","acoustic-shadow");
            Directory.CreateDirectory(scratch);
            temp=Path.Combine(scratch,Guid.NewGuid().ToString("N")+".json");
            await File.WriteAllTextAsync(temp,root.ToJsonString(),ct);
            var result=await StructuralReviewProcess.RunAsync(Path.Combine(worker,"runtime","python.exe"),
                Path.Combine(worker,"v233_structural_worker.py"),temp,q,ct);
            if(!result.Ready)return Fail(result.Reason);
            if(Math.Abs(duration-cacheDuration)>.25||StructuralEditorDraftAdapter.Revision(video,size)!=revision)return Fail("stale_revision");
            return StructuralEditorDraftAdapter.Prepare(video,size,session,q,result);
        }catch(Exception ex) when(ex is IOException or JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException or FormatException or OverflowException or NullReferenceException or UnauthorizedAccessException){return Fail("invalid_evidence");}
        finally{if(temp is not null)try{File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}}
    }
}
