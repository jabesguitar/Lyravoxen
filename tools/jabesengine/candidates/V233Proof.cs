using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Lyravoxen.Services;
using P= Lyravoxen.Services.StructuralReviewProcess;
var manifest=Path.GetFullPath(args[0]);var python=Path.GetFullPath(args[1]);var script=Path.GetFullPath(args[2]);
var m=JsonNode.Parse(File.ReadAllText(manifest))!;
string S(JsonNode n,string key)=>n[key]!.GetValue<string>();
var b=m["binding"]!;
var q=new P.Request(new(S(b,"composition"),S(b,"recording"),S(b,"reference"),S(b,"session"),S(b,"revision")),
    S(m,"grid"),S(m["reference"]!,"source"),S(m["target"]!,"source"),23,
    m["occurrences"]!.AsArray().Select(x=>x![0]!.GetValue<string>()).ToArray());
int passed=0,failed=0;
void Check(string name,bool ok){Console.WriteLine($"V233 {name} {ok}");if(ok)passed++;else failed++;}
var z=await P.RunAsync(python,script,manifest,q,CancellationToken.None);
Console.WriteLine($"V233 actual_worker {z.Reason} {string.Join(",",z.Lines.Select(x=>x.Start))}");
Check("python_pcm_process",z.Ready&&z.Lines.Count==4&&!z.CanApplyAutomatically);
double[] truth={2,6.75,11.5,16};
Check("all_four_times",z.Lines.Count==4&&z.Lines.Select((x,i)=>x.Start.HasValue&&Math.Abs(x.Start.Value-truth[i])<=.25).All(x=>x));
var digest=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(manifest))).ToLowerInvariant();
var p=new JsonObject{["schema"]="lyravoxen-structural-result-v233",["manifest"]=digest,["binding"]=b.DeepClone(),["grid"]=q.Grid,
    ["reference_sha"]=q.ReferenceSha,["target_sha"]=q.TargetSha,["duration"]=q.Duration,["receipt"]=new string('a',64),["projectionAuthority"]=false,["requiresReview"]=true};
p["lines"]=new JsonArray(q.Occurrences.Select((id,i)=>(JsonNode)new JsonObject{["id"]=id,["start"]=truth[i]}).ToArray());
bool Reject(Action<JsonNode> change){var x=p.DeepClone();change(x);return !P.Read(x.ToJsonString(),q,digest).Ready;}
Check("valid_contract",P.Read(p.ToJsonString(),q,digest).Ready);
Check("stale_session",Reject(x=>x["binding"]!["session"]="old"));
Check("wrong_recording",Reject(x=>x["binding"]!["recording"]="other"));
Check("wrong_source",Reject(x=>x["target_sha"]=new string('0',64)));
Check("wrong_revision",Reject(x=>x["binding"]!["revision"]="old"));
Check("manifest_tamper",Reject(x=>x["manifest"]=new string('0',64)));
Check("authority_refused",Reject(x=>x["projectionAuthority"]=true));
Check("wrong_order",Reject(x=>x["lines"]![1]!["id"]=q.Occurrences[0]));
Check("past_duration",Reject(x=>x["lines"]![3]!["start"]=23));
Check("nonmonotonic",Reject(x=>x["lines"]![1]!["start"]=1));
var partial=p.DeepClone();partial["lines"]![1]!["start"]=null;
var pr=P.Read(partial.ToJsonString(),q,digest);
Check("partial_review_only",pr.Ready&&!pr.CanApplyAutomatically&&pr.Lines[1].Start is null);
Check("all_missing",Reject(x=>{foreach(var line in x["lines"]!.AsArray())line!["start"]=null;}));
Check("duplicate_json",!P.Read(p.ToJsonString().Insert(1,"\"schema\":\"invalid\","),q,digest).Ready);
Console.WriteLine($"V233_RESULT passed={passed} failed={failed}");return failed==0?0:1;
