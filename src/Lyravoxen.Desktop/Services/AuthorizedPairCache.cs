using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
namespace Lyravoxen.Services;

// This is a local cache of an already validated AcousticPairManifest.Lease.
// It does not discover, download or establish rights to external audio.
internal static class AuthorizedPairCache
{
    private static string Hash(string p) { using var s=File.OpenRead(p); return Convert.ToHexString(SHA256.HashData(s)).ToLowerInvariant(); }
    private static bool Id(string v)=>Regex.IsMatch(v,@"\A[A-Za-z0-9_-]{11}\z");
    private static string Str(JsonNode? n,string key)=>n?[key]?.GetValue<string>()??throw new InvalidDataException(key);
    private static string Digest(JsonNode? n,string key){var h=Str(n,key);if(!Regex.IsMatch(h,@"\A[0-9a-f]{64}\z"))throw new InvalidDataException("hash");return h;}
    private static void CheckFile(string root,string name,string expected,long limit)
    {
        var p=Path.Combine(root,name);var f=new FileInfo(p);
        if(!f.Exists||f.Length<=0||f.Length>limit||(f.Attributes&FileAttributes.ReparsePoint)!=0||Hash(p)!=expected)throw new InvalidDataException("asset_mismatch:"+name);
    }
    private static JsonObject Load(string path)
    {
        var f=new FileInfo(path);
        if(!f.Exists||f.Length<=0||f.Length>2_000_000||(f.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("manifest");
        using var doc=JsonDocument.Parse(File.ReadAllText(path));
        bool Unique(JsonElement x)=>x.ValueKind switch{
            JsonValueKind.Object=>x.EnumerateObject().Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count()==x.EnumerateObject().Count()&&x.EnumerateObject().All(p=>Unique(p.Value)),
            JsonValueKind.Array=>x.EnumerateArray().All(Unique),_=>true};
        if(!Unique(doc.RootElement))throw new InvalidDataException("duplicate_property");
        return JsonNode.Parse(doc.RootElement.GetRawText()) as JsonObject??throw new InvalidDataException("manifest");
    }
    private static void Validate(JsonObject m,string root,string targetId)
    {
        if(m["authorized_local_inputs"]?.GetValue<bool>()!=true||m["pairs"] is not JsonArray pairs||pairs.Count!=1)throw new InvalidDataException("authorization");
        var p=pairs[0];var a=p?["reference"];var b=p?["target"];
        var rid=Str(a,"video_id");if(!Id(targetId)||!Id(rid)||rid==targetId||Str(b,"video_id")!=targetId)throw new InvalidDataException("identity");
        var rd=a?["duration_seconds"]?.GetValue<double>()??0;var td=b?["duration_seconds"]?.GetValue<double>()??0;
        if(!double.IsFinite(rd)||rd<6||rd>600||!double.IsFinite(td)||td<8||td>330)throw new InvalidDataException("duration");
        if(Str(a,"wav")!="reference.wav"||Str(b,"wav")!="target.wav"||Str(a,"annotations")!="reference.json")throw new InvalidDataException("relative_asset");
        var rh=Digest(a,"sha256");var th=Digest(b,"sha256");var ah=Digest(a,"annotations_sha256");
        if(rh==th)throw new InvalidDataException("same_audio");
        var pair=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(rid+"|"+targetId+"|"+rh+"|"+th+"|"+ah))).ToLowerInvariant();
        if(Str(p,"pair_id")!=pair)throw new InvalidDataException("pair_id");
        CheckFile(root,"reference.wav",rh,60_000_000);CheckFile(root,"target.wav",th,60_000_000);CheckFile(root,"reference.json",ah,2_000_000);
    }
    internal static void ValidatePublished(string manifest,string targetId,string revision,int lines)
    {
        var m=Load(manifest);
        if(Str(m,"association_kind")!="explicit-local-pair-v306"||Str(m,"target_revision")!=revision||m["lines_per_slide"]?.GetValue<int>()!=lines)throw new InvalidDataException("stale_association");
        var root=Path.GetDirectoryName(manifest)!;
        if((new DirectoryInfo(root).Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("destination");
        Validate(m,root,targetId);
    }
    internal static string Publish(string sourceManifest,string destManifest,string targetId,string revision,int lines,bool explicitlyAuthorized)
    {
        if(!explicitlyAuthorized||!Id(targetId)||string.IsNullOrWhiteSpace(revision)||revision.Length>65536||lines<1||lines>100)throw new InvalidDataException("scope");
        if(!Path.IsPathFullyQualified(sourceManifest)||!Path.IsPathFullyQualified(destManifest)||Path.GetFileName(destManifest)!="manifest.json")throw new InvalidDataException("path");
        var source=Path.GetDirectoryName(sourceManifest)!;var dest=Path.GetDirectoryName(destManifest)!;
        var parent=Path.GetDirectoryName(dest)!;var idHash=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(targetId))).ToLowerInvariant();
        if(Path.GetFileName(dest)!=idHash||Path.GetFileName(parent)!="AcousticInputs")throw new InvalidDataException("destination");
        var m=Load(sourceManifest);Validate(m,source,targetId);
        m["target_revision"]=revision;m["lines_per_slide"]=lines;m["association_kind"]="explicit-local-pair-v306";
        var rid=Str(m["pairs"]![0]!["reference"],"video_id");
        string re=RecordingLyricsHoldStore.Shared.ReviewEpoch(rid)??throw new InvalidDataException("reference_held");
        string te=RecordingLyricsHoldStore.Shared.ReviewEpoch(targetId)??throw new InvalidDataException("target_held");
        m["reference_review_epoch"]=re;m["target_review_epoch"]=te;
        bool Current()=>RecordingLyricsHoldStore.Shared.ReviewEpoch(rid)==re&&RecordingLyricsHoldStore.Shared.ReviewEpoch(targetId)==te;
        if(!Current())throw new InvalidDataException("authorization_changed");
        bool ExistingMatches(){
            if(!Directory.Exists(dest)||(new DirectoryInfo(dest).Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("destination");
            var existing=Load(destManifest);Validate(existing,dest,targetId);
            if(!Current())throw new InvalidDataException("authorization_changed");
            if(JsonNode.DeepEquals(m,existing))return true;
            // Explicit new consent can refresh epochs only for the identical
            // verified assets/revision. Never replace a conflicting association.
            var comparable=(JsonObject)existing.DeepClone();
            comparable["reference_review_epoch"]=re;comparable["target_review_epoch"]=te;
            if(!JsonNode.DeepEquals(m,comparable))return false;
            var temp=Path.Combine(dest,".manifest-"+Guid.NewGuid().ToString("N")+".tmp");
            try{
                File.WriteAllText(temp,m.ToJsonString());
                if(!Current())throw new InvalidDataException("authorization_changed");
                File.Move(temp,destManifest,true);return true;
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
        if(Directory.Exists(dest)){if(ExistingMatches())return destManifest;throw new InvalidDataException("association_conflict");}
        Directory.CreateDirectory(parent);
        if((new DirectoryInfo(parent).Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("destination");
        var stage=Path.Combine(parent,".pair-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(stage);
        try{
            foreach(var f in new[]{"reference.wav","target.wav","reference.json"})File.Copy(Path.Combine(source,f),Path.Combine(stage,f),false);
            Validate(m,stage,targetId);
            File.WriteAllText(Path.Combine(stage,"manifest.json"),m.ToJsonString());
            if(!Current())throw new InvalidDataException("authorization_changed");
            try{Directory.Move(stage,dest);}catch(IOException) when(Directory.Exists(dest)){if(!ExistingMatches())throw new InvalidDataException("association_conflict");}
            return destManifest;
        }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
    }
}
