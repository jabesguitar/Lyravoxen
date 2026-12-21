using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
var app=Path.GetFullPath(args[0]);var fixtures=Path.GetFullPath(args[1]);var root=Path.GetFullPath(args[2]);Directory.CreateDirectory(root);
AssemblyLoadContext.Default.Resolving+=(c,n)=>{var p=Path.Combine(app,n.Name+".dll");return File.Exists(p)?c.LoadFromAssemblyPath(p):null;};
var asm=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(app,"Lyravoxen.dll"));
var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static;
Type T(string n)=>asm.GetType("Lyravoxen.Services."+n,true)!;
object? C(Type t,string n,params object?[] a)=>t.GetMethod(n,flags)!.Invoke(null,a);
object? P(object o,string n)=>o.GetType().GetProperty(n,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(o);
var stage=T("AcousticEditorStage");var auto=T("AutomaticMusicPreparation");var cache=T("AuthorizedPairCache");var vt=asm.GetType("Lyravoxen.Models.LibraryVideo",true)!;
var checks=new Dictionary<string,bool>();var results=new List<object>();
foreach(var mode in new[]{"0","1","2"}){
    bool paired=mode==args[3];
    string manifest=Path.Combine(fixtures,mode,"manifest.json");
    using var doc=JsonDocument.Parse(File.ReadAllText(manifest));var target=doc.RootElement.GetProperty("pairs")[0].GetProperty("target");
    string id=target.GetProperty("video_id").GetString()!;double duration=target.GetProperty("duration_seconds").GetDouble();
    var expected=JsonSerializer.Deserialize<double[]?[]>(File.ReadAllText(Path.Combine(fixtures,mode+".json")))!;
    string[] lines=JsonSerializer.Deserialize<string[]>(File.ReadAllText(Path.Combine(fixtures,"text.json")))!;
    if(lines.Length!=expected.Length)throw new Exception("text cardinality");
    var video=JsonSerializer.Deserialize(JsonSerializer.Serialize(new{VideoId=id,TrackName="Fixture",Artist="Fixture",LyricsRevision="v360",FullLyrics=string.Join("\n",lines),Sections=new[]{new{SectionId="v",Label="Verse",Lines=lines}},ExecutionOrder=new[]{new{SectionId="v",OccurrenceIndex=1}}}),vt)!;
    string before=JsonSerializer.Serialize(video,vt),rev=(string)C(stage,"Revision",video)!;
    string dest=(string)C(auto,"ManifestPath",root,id)!;
    checks[mode+"_published"]=(string)C(cache,"Publish",manifest,dest,id,rev,1,true)! ==dest;
    string diagnosticPath=Path.Combine(app,"ai","acoustic-shadow","diagnostic.json");
    if(File.Exists(diagnosticPath)) File.Delete(diagnosticPath);
    var task=(Task)C(auto,"RunLocalAsync",app,root,id,video,1,CancellationToken.None)!;task.GetAwaiter().GetResult();var result=P(task,"Result")!;
    var state=(string)P(result,"State")!;var journal=(string?)P(result,"JournalPath")??(string?)P(result,"PartialJournalPath");
    checks[mode+"_unchanged"]=before==JsonSerializer.Serialize(video,vt);
    bool open=(bool)C(auto,"CanOpen",result,video,1,duration)!;
    checks[mode+"_no_clock"]=!(bool)C(auto,"CanOpen",result,video,1,0d)!;
    if(journal is null){
        bool confirmed=false;
        int produced=-1;
        if(File.Exists(diagnosticPath)){
            using var receipt=JsonDocument.Parse(File.ReadAllText(diagnosticPath));
            var d=receipt.RootElement;
            produced=d.GetProperty("proposed").GetInt32();
            confirmed=d.GetProperty("pair").GetString()==doc.RootElement.GetProperty("pairs")[0].GetProperty("pair_id").GetString()
                &&d.GetProperty("count").GetInt32()==expected.Length&&d.GetProperty("safe").GetBoolean()&&d.GetProperty("route").GetString()=="pt_witness"
                &&d.GetProperty("proposed").GetInt32()==0&&d.GetProperty("review").GetInt32()==0;
        }
        checks[mode+"_verified_abstention"]=!paired&&confirmed&&!open&&state.StartsWith("timing_unresolved");
        results.Add(new{mode,state,open,confirmed,produced,seconds=P(result,"Seconds")});
    }else{
        using var j=JsonDocument.Parse(File.ReadAllText(journal));
        using var raw=JsonDocument.Parse(j.RootElement.GetProperty("Receipt").GetString()!);
        var r=raw.RootElement;
        checks[mode+"_route"]=r.GetProperty("v379").GetProperty("route").GetString()=="pt_witness"&&!r.GetProperty("v379").GetProperty("cross_route_fallback").GetBoolean();
        checks[mode+"_safe"]=!r.GetProperty("automatic_projection").GetBoolean()&&!r.GetProperty("target_truth_used").GetBoolean()&&r.GetProperty("requires_review").GetBoolean();
        var rows=r.GetProperty("rows").EnumerateArray().ToArray();
        int witnessed=0; bool ordered=true; double previous=-1;
        checks[mode+"_ids"]=rows.Length==expected.Length&&rows.Select((z,i)=>z.GetProperty("line_id").GetString()==i.ToString()).All(x=>x);
        for(int i=0;i<rows.Length;++i){
            var z=rows[i];
            if(z.GetProperty("status").GetString()!="review")continue;
            witnessed++;
            double start=z.GetProperty("start").GetDouble(),end=z.GetProperty("end").GetDouble();
            ordered &= start>previous && start>=0 && end>start && end<=duration &&
                Math.Abs(z.GetProperty("display_at").GetDouble()-Math.Max(0,start-1))<1e-6;
            previous=start;
        }
        var diag=r.GetProperty("v373");
        checks[mode+"_ordered"]=ordered;
        checks[mode+"_pair"]=paired&&diag.GetProperty("identified").GetBoolean()&&witnessed>0&&witnessed<=diag.GetProperty("source_count").GetInt32();
        checks[mode+"_gate"]=open==(witnessed==expected.Length);
        var delta=diag.GetProperty("v378");
        int previousCount=delta.GetProperty("prior").GetInt32();
        int floor=0;
        checks[mode+"_full_pilot_has_witness"]=witnessed>0;
        checks[mode+"_prior_floor"]=previousCount>=floor;
        checks[mode+"_preserved"]=delta.GetProperty("prior_preserved").GetBoolean()&&witnessed>=previousCount;
        checks[mode+"_exact_delta"]=witnessed==previousCount+delta.GetProperty("recovered").GetArrayLength();
        var cues=rows.Where(z=>z.GetProperty("status").GetString()=="review").Select(z=>new{line=z.GetProperty("line_id").GetString(),start=z.GetProperty("start").GetDouble(),end=z.GetProperty("end").GetDouble()}).ToArray();
        results.Add(new{mode,state,open,witnessed,total=rows.Length,seconds=P(result,"Seconds"),diagnostic=diag.Clone(),cues});
    }
    var report=new{checks,results,realCompiledService=true,machineReference=true,firstStanza=false,fullSongPilot=true,lyricAccuracyMeasured=false,physicalPlayback=false,formalGate6=false};
    File.WriteAllText("native-report.json",JsonSerializer.Serialize(report));
    Console.WriteLine("ASTRA_NATIVE "+JsonSerializer.Serialize(results.Last()));
}
if(checks.Values.Any(x=>!x))throw new Exception("full song diagnostic integrity gate");
