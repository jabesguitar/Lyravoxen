using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
var app=Path.GetFullPath(args[0]);var root=Path.GetFullPath(args[1]);
AssemblyLoadContext.Default.Resolving+=(c,n)=>{var p=Path.Combine(app,n.Name+".dll");return File.Exists(p)?c.LoadFromAssemblyPath(p):null;};
var asm=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(app,"Lyravoxen.dll"));
var flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
object? Call(Type t,string n,params object?[] args)=>t.GetMethod(n,flags)!.Invoke(null,args);
object Prop(object x,string n)=>x.GetType().GetProperty(n,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(x)!;
var stage=asm.GetType("Lyravoxen.Services.AcousticEditorStage",true)!;
var binding=asm.GetType("Lyravoxen.Services.BlindPhraseReviewBridge+Binding",true)!;
var service=asm.GetType("Lyravoxen.Services.AcousticPreparationWorker",true)!;
var journal=asm.GetType("Lyravoxen.Services.AcousticReviewJournal",true)!;
var video=asm.GetType("Lyravoxen.Models.LibraryVideo",true)!;
var worker=Path.Combine(app,"ai","acoustic-shadow");
var rows=new List<object>();
foreach(var name in new[]{"real","negative"}){
    var path=Path.Combine(root,name+".json");
    using var doc=JsonDocument.Parse(File.ReadAllText(path));var p=doc.RootElement.GetProperty("pairs")[0];var a=p.GetProperty("reference");var b=p.GetProperty("target");
    string S(JsonElement q,string k)=>q.GetProperty(k).GetString()!;
    var v=JsonSerializer.Deserialize(JsonSerializer.Serialize(new{VideoId=S(b,"video_id"),TrackName="MEC diagnostic",Artist="Fixture",LyricsRevision="v264",FullLyrics="Original public domain phrase",Sections=new[]{new{SectionId="v",Label="Verse",Lines=new[]{"Original public domain phrase"}}},ExecutionOrder=new[]{new{SectionId="v",OccurrenceIndex=1}}}),video)!;
    var before=JsonSerializer.Serialize(v,video);
    var bind=Activator.CreateInstance(binding,S(p,"pair_id"),S(a,"video_id"),S(b,"video_id"),S(b,"sha256"),S(a,"annotations_sha256"),b.GetProperty("duration_seconds").GetDouble())!;
    var req=Activator.CreateInstance(stage.GetNestedType("Request",BindingFlags.Public|BindingFlags.NonPublic)!,Call(stage,"Revision",v),1,bind)!;
    var task=(Task)Call(service,"RunAsync",Path.Combine(worker,"runtime","python.exe"),Path.Combine(worker,"v264_cooperative_review.py"),path,Path.Combine(root,"journal"),v,req,CancellationToken.None)!;
    await task;var res=Prop(task,"Result");bool ready=(bool)Prop(res,"Ready");double? time=null;bool reviewOnly=false;
    if(ready){
        var opened=Call(journal,"Open",Prop(res,"JournalPath"),v,req)!;
        if(!(bool)Prop(opened,"Ready"))throw new Exception("journal");
        var cue=((System.Collections.IEnumerable)Prop(Prop(opened,"Draft"),"Cues")).Cast<object>().Single();
        time=(double)Prop(cue,"Seconds");reviewOnly=(bool)Prop(cue,"NeedsReview")&&!(bool)Prop(cue,"IsManual");
    }
    var row=new{case_id=name,ready,reason=Prop(res,"Reason"),time,reviewOnly,unchanged=before==JsonSerializer.Serialize(v,video),acoustic_certified=false};
    rows.Add(row);Console.WriteLine("V264_APP "+JsonSerializer.Serialize(row));
    if((name=="real")!=ready||(ready&&(!reviewOnly||Math.Abs(time!.Value-42.3065)>.25))||!row.unchanged)throw new Exception("app gate");
}
File.WriteAllText("evidence/v264-app.json",JsonSerializer.Serialize(rows));return 0;
