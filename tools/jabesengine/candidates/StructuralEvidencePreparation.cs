using System.IO;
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
    static StructuralEditorDraftAdapter.Stage Fail(string reason)=>new(false,reason,null,0,0,0);
    internal static async Task<StructuralEditorDraftAdapter.Stage> RunAsync(string app,string source,string scratch,LibraryVideo video,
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
            bool Unique(JsonElement e)=>e.ValueKind switch{
                JsonValueKind.Object=>e.EnumerateObject().Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count()==e.EnumerateObject().Count()&&e.EnumerateObject().All(p=>Unique(p.Value)),
                JsonValueKind.Array=>e.EnumerateArray().All(Unique),_=>true};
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
