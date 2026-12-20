using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Lyravoxen.Services;
var root=Path.Combine(Path.GetTempPath(),"pbm-v304-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
int count=0;
void Check(bool c,string name){if(!c)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
void Reject(Action action,string name){try{action();}catch(InvalidDataException){Check(true,name);return;}throw new Exception("unexpected accept:"+name);}
string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
const string rid="REF00000001",tid="TGT00000001";
var rev=new string('a',64);
var src=Path.Combine(root,"scratch");Directory.CreateDirectory(src);
File.WriteAllBytes(Path.Combine(src,"reference.wav"),new byte[]{1,2,3});File.WriteAllBytes(Path.Combine(src,"target.wav"),new byte[]{4,5,6});File.WriteAllText(Path.Combine(src,"reference.json"),"[]");
var rh=Hash(Path.Combine(src,"reference.wav"));var th=Hash(Path.Combine(src,"target.wav"));var ah=Hash(Path.Combine(src,"reference.json"));
var pair=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rid+"|"+tid+"|"+rh+"|"+th+"|"+ah))).ToLowerInvariant();
var mf=Path.Combine(src,"manifest.json");
var original=JsonSerializer.Serialize(new{authorized_local_inputs=true,pairs=new[]{new{pair_id=pair,reference=new{video_id=rid,wav="reference.wav",sha256=rh,annotations="reference.json",annotations_sha256=ah,duration_seconds=65d},target=new{video_id=tid,wav="target.wav",sha256=th,duration_seconds=65d}}}});
File.WriteAllText(mf,original);
string Dest(string name)=>Path.Combine(root,name,"AcousticInputs",Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(tid))).ToLowerInvariant(),"manifest.json");
try{
var dest=Dest("profile");
Reject(()=>AuthorizedPairCache.Publish(mf,dest,tid,rev,2,false),"no_consent");
Check(AuthorizedPairCache.Publish(mf,dest,tid,rev,2,true)==dest,"registered");
var j=JsonNode.Parse(File.ReadAllText(dest))!;
Check(j["target_revision"]!.GetValue<string>()==rev&&j["lines_per_slide"]!.GetValue<int>()==2,"revision_and_size_binding");
Check(Hash(Path.Combine(Path.GetDirectoryName(dest)!,"target.wav"))==th,"exact_asset");
Check(AuthorizedPairCache.Publish(mf,dest,tid,rev,2,true)==dest,"idempotent");
Reject(()=>AuthorizedPairCache.Publish(mf,dest,tid,new string('b',64),2,true),"conflict_preserved");
Check(JsonNode.Parse(File.ReadAllText(dest))!["target_revision"]!.GetValue<string>()==rev,"old_revision_intact");
File.AppendAllText(Path.Combine(src,"reference.wav"),"tamper");
Reject(()=>AuthorizedPairCache.Publish(mf,Dest("tampered"),tid,rev,2,true),"tampered_input");
File.WriteAllBytes(Path.Combine(src,"reference.wav"),new byte[]{1,2,3});
File.WriteAllText(mf,original.Replace("reference.wav","../reference.wav"));
Reject(()=>AuthorizedPairCache.Publish(mf,Dest("path"),tid,rev,2,true),"path_escape");
File.WriteAllText(mf,original.Replace("\"authorized_local_inputs\":true","\"authorized_local_inputs\":false"));
Reject(()=>AuthorizedPairCache.Publish(mf,Dest("notauthorized"),tid,rev,2,true),"manifest_authorization");
File.WriteAllText(mf,original);
File.AppendAllText(Path.Combine(Path.GetDirectoryName(dest)!,"target.wav"),"tamper");
Reject(()=>AuthorizedPairCache.Publish(mf,dest,tid,rev,2,true),"tampered_cache");
Check(!Directory.GetDirectories(root,".pair-*",SearchOption.AllDirectories).Any(),"no_staging_residue");
Console.WriteLine("V304_CACHE "+JsonSerializer.Serialize(new{passed=count,synthetic=true,acousticVerified=false,productionTouched=false}));
}finally{Directory.Delete(root,true);}
