using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Nodes;
var app=Path.GetFullPath(args[0]);var media=Path.GetFullPath(args[1]);var root=Path.GetFullPath("auto-isolated");
AssemblyLoadContext.Default.Resolving+=(c,n)=>{var p=Path.Combine(app,n.Name+".dll");return File.Exists(p)?c.LoadFromAssemblyPath(p):null;};
var asm=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(app,"Lyravoxen.dll"));
var flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
var inst=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
object? Call(Type t,string n,params object?[] a)=>t.GetMethod(n,flags)!.Invoke(null,a);
object? Prop(object x,string n)=>x.GetType().GetProperty(n,inst)!.GetValue(x);
var auto=asm.GetType("Lyravoxen.Services.AutomaticMusicPreparation",true)!;
var stage=asm.GetType("Lyravoxen.Services.AcousticEditorStage",true)!;
var journal=asm.GetType("Lyravoxen.Services.AcousticReviewJournal",true)!;
var discovery=asm.GetType("Lyravoxen.Services.GospelDiscoveryProcess",true)!;
var candidate=discovery.GetNestedType("Candidate",BindingFlags.Public|BindingFlags.NonPublic)!;
var resultType=discovery.GetNestedType("Result",BindingFlags.Public|BindingFlags.NonPublic)!;
var video=asm.GetType("Lyravoxen.Models.LibraryVideo",true)!;
Directory.CreateDirectory(root);
var rows=new List<object>();
foreach(var name in new[]{"real","negative"}){
    var raw=JsonNode.Parse(File.ReadAllText(Path.Combine(media,name+".json")))!;
    string id=raw["pairs"]![0]!["target"]!["video_id"]!.GetValue<string>();
    var v=JsonSerializer.Deserialize(JsonSerializer.Serialize(new{VideoId=id,TrackName="Hino Nacional Brasileiro - diagnóstico",Artist="MEC",LyricsRevision="v268",FullLyrics="Brilhou no céu da pátria nesse instante",Sections=new[]{new{SectionId="v",Label="Verse",Lines=new[]{"Brilhou no céu da pátria nesse instante"}}},ExecutionOrder=new[]{new{SectionId="v",OccurrenceIndex=1}}}),video)!;
    string before=JsonSerializer.Serialize(v,video);
    string rev=(string)Call(stage,"Revision",v)!;
    // Explicit fixture discovery receipt, NOT a YouTube API response.
    var receipt=Activator.CreateInstance(resultType,inst,null,new object[]{true,"local_fixture",id,Array.CreateInstance(candidate,0),false,0},null)!;
    resultType.GetProperty("TargetDuration",inst)!.SetValue(receipt,65);
    async Task<object> Run(){
        var task=(Task)Call(auto,"RunAsync",app,root,id,receipt,v,1,false,CancellationToken.None)!;
        await task;return Prop(task,"Result")!;
    }
    string path=(string)Call(auto,"ManifestPath",root,id)!;
    if(name=="real"){
        var missing=await Run();
        if((string?)Prop(missing,"State")!="awaiting_associated_audio")throw new Exception("missing input gate");
        Console.WriteLine("V268_MISSING "+Prop(missing,"State"));
    }
    string folder=Path.GetDirectoryName(path)!;Directory.CreateDirectory(folder);
    foreach(string f in new[]{"ref.wav","reference.json",name+".wav"})File.Copy(Path.Combine(media,f),Path.Combine(folder,f),true);
    raw["target_revision"]="wrong-revision";raw["lines_per_slide"]=1;
    File.WriteAllText(path,raw.ToJsonString());
    if(name=="real"){
        var stale=await Run();
        if((string?)Prop(stale,"State")!="manifest_revision")throw new Exception("stale revision gate");
        Console.WriteLine("V268_STALE "+Prop(stale,"State"));
    }
    raw["target_revision"]=rev;File.WriteAllText(path,raw.ToJsonString());
    var result=await Run();
    string status=(string)Prop(result,"State")!;double? time=null;bool reviewOnly=false,staleRejected=false;
    if(status=="timing_review_ready"){
        var request=Prop(result,"Request")!;var journalPath=(string)Prop(result,"JournalPath")!;
        var opened=Call(journal,"Open",journalPath,v,request)!;
        if(!(bool)Prop(opened,"Ready")!)throw new Exception("journal");
        var cue=((System.Collections.IEnumerable)Prop(Prop(opened,"Draft")!,"Cues")!).Cast<object>().Single();
        time=(double)Prop(cue,"Seconds")!;reviewOnly=(bool)Prop(cue,"NeedsReview")!&&!(bool)Prop(cue,"IsManual")!;
        var altered=JsonSerializer.Deserialize(before,video)!;video.GetProperty("FullLyrics")!.SetValue(altered,"Outra frase de controle");
        staleRejected=!(bool)Prop(Call(journal,"Open",journalPath,altered,request)!,"Ready")!;
    }
    var row=new{case_id=name,status,time,reviewOnly,staleRejected,unchanged=before==JsonSerializer.Serialize(v,video),fixture_discovery=true,independent_timing=false};
    rows.Add(row);Console.WriteLine("V268_AUTO "+JsonSerializer.Serialize(row));
    if(name=="real"&&(status!="timing_review_ready"||!reviewOnly||!staleRejected||Math.Abs(time!.Value-42.3065)>.25))throw new Exception("automatic positive");
    if(name=="negative"&&!status.StartsWith("timing_unresolved:",StringComparison.Ordinal))throw new Exception("automatic negative");
    if(!row.unchanged)throw new Exception("original changed");
}
File.WriteAllText("evidence/v268-auto.json",JsonSerializer.Serialize(rows));return 0;
