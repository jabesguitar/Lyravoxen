using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Nodes;
var app=Path.GetFullPath(args[0]);var media=Path.GetFullPath(args[1]);var root=Path.GetFullPath("isolated-auto");
Directory.CreateDirectory(root);Directory.CreateDirectory("evidence");
AssemblyLoadContext.Default.Resolving+=(c,n)=>{var p=Path.Combine(app,n.Name+".dll");return File.Exists(p)?c.LoadFromAssemblyPath(p):null;};
var asm=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(app,"Lyravoxen.dll"));
var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static;
Type T(string name)=>asm.GetType("Lyravoxen.Services."+name,true)!;
object? Call(Type t,string n,params object?[] a)=>t.GetMethod(n,flags)!.Invoke(null,a);
object? P(object x,string n)=>x.GetType().GetProperty(n,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(x);
var auto=T("AutomaticMusicPreparation");var stage=T("AcousticEditorStage");var journal=T("AcousticReviewJournal");var discovery=T("GospelDiscoveryProcess");
var vt=asm.GetType("Lyravoxen.Models.LibraryVideo",true)!;
var rows=new List<object>();
async Task check(string name,string fixture,string expected,bool create=true,bool stale=false){
    var manifest=JsonNode.Parse(File.ReadAllText(Path.Combine(media,fixture+".json")))!.AsObject();
    var p=manifest["pairs"]![0]!;string id=p["target"]!["video_id"]!.GetValue<string>(); 
    var v=JsonSerializer.Deserialize(JsonSerializer.Serialize(new{VideoId=id,TrackName="MEC diagnostic",Artist="Fixture",LyricsRevision="v287",FullLyrics="Original public domain phrase",Sections=new[]{new{SectionId="v",Label="Verse",Lines=new[]{"Original public domain phrase"}}},ExecutionOrder=new[]{new{SectionId="v",OccurrenceIndex=1}}}),vt)!;
    var before=JsonSerializer.Serialize(v,vt);
    var rev=(string)Call(stage,"Revision",v)!;
    var local=Path.Combine(root,name);Directory.CreateDirectory(local);
    var mp=(string)Call(auto,"ManifestPath",local,id)!;
    if(create){
        string d=Path.GetDirectoryName(mp)!;Directory.CreateDirectory(d);
        foreach(var key in new[]{"reference","target"}){
            var item=p[key]!;string wav=item["wav"]!.GetValue<string>();File.Copy(Path.Combine(media,wav),Path.Combine(d,wav));
        }
        string ann=p["reference"]!["annotations"]!.GetValue<string>();File.Copy(Path.Combine(media,ann),Path.Combine(d,ann));
        manifest["target_revision"]=stale?"stale-revision":rev;manifest["lines_per_slide"]=1;File.WriteAllText(mp,manifest.ToJsonString());
    }
    // Fixture discovery: deliberate no-network replay, real audio worker and DLL.
    string discovered=JsonSerializer.Serialize(new{schema="lyravoxen-discovery-v239",playback_id=id,projection_authority=false,plan=(string?)null,composition_id=(string?)null,lyrics_candidates=Array.Empty<object>(),hymnal_candidates=Array.Empty<object>(),vocal_ref_candidates=Array.Empty<object>(),requests=0,target_duration_seconds=65,hymnal_status="fixture",cache_hit=false});
    var disc=Call(discovery,"Read",discovered,id)!;
    var task=(Task)Call(auto,"RunAsync",app,local,id,disc,v,1,false,CancellationToken.None)!;
    await task;var result=P(task,"Result")!;
    string state=(string)P(result,"State")!;
    bool can=(bool)Call(auto,"CanOpen",result,v,1,65d)!;
    double? onset=null;
    if(can){
        var opened=Call(journal,"Open",P(result,"JournalPath"),v,P(result,"Request"))!;
        if(!(bool)P(opened,"Ready")!)throw new Exception("journal did not reopen");
        var cue=((System.Collections.IEnumerable)P(P(opened,"Draft")!,"Cues")!).Cast<object>().Single();
        if(!(bool)P(cue,"NeedsReview")!||(bool)P(cue,"IsManual")!)throw new Exception("review policy");
        onset=(double)P(cue,"Seconds")!;
    }
    bool unchanged=before==JsonSerializer.Serialize(v,vt);
    bool ok=state.StartsWith(expected,StringComparison.Ordinal)&&can==(name=="real")&&unchanged&&(!can||Math.Abs(onset!.Value-42.3065)<.25);
    var row=new{case_id=name,state,canOpen=can,onset,unchanged,seconds=P(result,"Seconds"),passed=ok};
    rows.Add(row);Console.WriteLine("V287_AUTO "+JsonSerializer.Serialize(row));
    File.WriteAllText("evidence/v287-auto.json",JsonSerializer.Serialize(rows));
    if(!ok)throw new Exception("automatic path gate "+name);
}
await check("missing","real","awaiting_associated_audio",false);
await check("stale","real","manifest_revision",true,true);
await check("real","real","timing_review_ready");
await check("reverse","negative","timing_unresolved:");
Console.WriteLine("V287_AUTO_TERMINAL 4/4; no UI dispatch, no human truth, no projection");
