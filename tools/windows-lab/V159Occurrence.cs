using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Collections;
using System.Security.Cryptography;
internal static class V159Occurrence
{
    static Assembly A=null!;
    const BindingFlags S=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    static Type T(string n)=>A.GetType("Lyravoxen."+n,true)!;
    static object? Get(object o,string p)=>o.GetType().GetProperty(p,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(o);
    static object? Call(string t,string m,params object?[] args)=>T(t).GetMethods(S).Single(x=>x.Name==m&&x.GetParameters().Length==args.Length).Invoke(null,args);
    static object Create(string t,object o)=>JsonSerializer.Deserialize(JsonSerializer.Serialize(o),T(t))!;
    static object Construct(string t,params object[] args)=>Activator.CreateInstance(T(t),BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,args,null)!;
    static async Task<object> Result(object t){var task=(Task)t;await task;return task.GetType().GetProperty("Result")!.GetValue(task)!;}
    static string Snap(object o)=>JsonSerializer.Serialize(o,o.GetType());
    static object[] Items(object? o)=>((IEnumerable)o!).Cast<object>().ToArray();
    static void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);}
    internal static async Task<int> Run(string app,string data,string output)
    {
        A=Assembly.LoadFrom(Path.Combine(Path.GetFullPath(app),"Lyravoxen.dll"));
        Directory.CreateDirectory(output);
        var manifest=JsonNode.Parse(File.ReadAllText(Path.Combine(data,"manifest.json")))!;
        // Reference truth is not in the worker's input. Separate oracle is
        // evaluated only after the bundled worker exits.
        string oraclePath=Path.Combine(output,"oracle-private.json");
        File.Move(Path.Combine(data,"truth.json"),oraclePath);
        var reports=new List<object>();
        foreach(var mode in new[]{"insert","cut"})
        {
            var pair=manifest["pairs"]!.AsArray().Single(p=>p!["pair_id"]!.GetValue<string>()==mode)!.DeepClone();
            var t=pair["target"]!;var a=pair["reference"]!;string id=t["video_id"]!.GetValue<string>();
            var video=Create("Models.LibraryVideo",new{VideoId=id,TrackName="Controle de repetição",Artist="Controle",LyricsRevision="fixture-159",FullLyrics="marca alfa\nponto beta",Sections=new[]{new{SectionId="chorus",Label="Refrão",Lines=new[]{"marca alfa","ponto beta"},RepeatCount=2,OccurrenceCount=2}},ExecutionOrder=new[]{new{SectionId="chorus",OccurrenceIndex=1},new{SectionId="chorus",OccurrenceIndex=2}}});
            string before=Snap(video);
            double duration=mode=="insert"?39d:28d;
            var binding=Construct("Services.BlindPhraseReviewBridge+Binding",mode,a["video_id"]!.GetValue<string>(),id,t["sha256"]!.GetValue<string>(),a["annotations_sha256"]!.GetValue<string>(),duration);
            var req=Construct("Services.AcousticEditorStage+Request",Call("Services.AcousticEditorStage","Revision",video)!,1,binding);
            var canonical=Items(Call("Services.AcousticEditorStage","Canonical",video,1));
            Check(canonical.Length==4,"canonical count");
            Check(canonical.Select(x=>(int)Get(x,"OccurrenceIndex")!).SequenceEqual(new[]{1,1,2,2}),"canonical occurrence order");
            string file=Path.Combine(data,"v159-"+mode+".json");
            File.WriteAllText(file,new JsonObject{["authorized_local_inputs"]=true,["pairs"]=new JsonArray(pair)}.ToJsonString());
            string worker=Path.Combine(Path.GetFullPath(app),"ai","acoustic-worker");
            var result=await Result(Call("Services.AcousticPreparationWorker","RunAsync",Path.Combine(worker,"runtime","python.exe"),Path.Combine(worker,"blind_phrase_draft.py"),Path.GetFullPath(file),Path.Combine(Path.GetFullPath(output),mode),Call("Models.LyricsEditorDraft","CreatePreparationSnapshot",video),req,CancellationToken.None)!);
            bool ready=(bool)Get(result,"Ready")!;
            Check(Snap(video)==before,"no library mutation");
            if(mode=="insert")
            {
                Check(ready,"insert:"+Get(result,"Reason"));
                string journal=(string)Get(result,"JournalPath")!;
                var reopened=Call("Services.AcousticReviewJournal","Open",journal,video,req)!;
                Check((bool)Get(reopened,"Ready")!,"journal reopen");
                var cues=Items(Get(Get(reopened,"Draft")!,"Cues"));
                var truth=JsonNode.Parse(File.ReadAllText(oraclePath))!.AsArray().Single(x=>x!["pair_id"]!.GetValue<string>()==mode)!["expected"]!.AsArray();
                Check(cues.Length==4,"draft count");
                for(int i=0;i<4;i++){
                    Check(Math.Abs((double)Get(cues[i],"Seconds")!-truth[i]!.GetValue<double>())<=.003,"oracle "+i);
                    Check((bool)Get(cues[i],"NeedsReview")!&&(int)Get(cues[i],"OccurrenceIndex")! == (i/2+1),"review occurrence "+i);
                }
                var bytes=File.ReadAllBytes(journal);
                File.AppendAllText(journal," ");
                Check(!(bool)Get(Call("Services.AcousticReviewJournal","Open",journal,video,req)!,"Ready")!,"tampered journal blocked");
                File.WriteAllBytes(journal,bytes);
                Check((bool)Get(Call("Services.AcousticReviewJournal","Open",journal,video,req)!,"Ready")!,"restored receipt reopened");
                reports.Add(new{mode,ready,correctOccurrences=4,reviewOnly=true,tamperRejected=true,catalogueUnchanged=true});
            }
            else
            {
                Check(!ready&&Get(result,"JournalPath")==null,"incomplete cut must not create complete draft");
                reports.Add(new{mode,ready,reason=Get(result,"Reason"),catalogueUnchanged=true});
            }
        }
        File.Delete(oraclePath);
        var report=new{actualDeliveredDll=true,actualWorker=true,synthetic=true,automaticLibrarySave=false,rows=reports};
        File.WriteAllText(Path.Combine(output,"occurrences.json"),JsonSerializer.Serialize(report));
        Console.WriteLine("V159_OCCURRENCE "+JsonSerializer.Serialize(report));return 0;
    }
}
