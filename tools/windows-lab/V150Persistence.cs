using System.Reflection;
using System.Text.Json;
using System.Security.Cryptography;
using System.Collections;
internal static class V150Persistence
{
    static Assembly A=null!;
    const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static;
    static Type T(string name)=>A.GetType("Lyravoxen."+name,true)!;
    static object? Get(object o,string p)=>o.GetType().GetProperty(p)!.GetValue(o);
    static object? Call(string t,string method,params object?[] args)=>T(t).GetMethods(Flags).Single(m=>m.Name==method&&m.GetParameters().Length==args.Length).Invoke(null,args);
    static async Task<object?> Await(object? o){var t=(Task)o!;await t;return t.GetType().GetProperty("Result")?.GetValue(t);}
    static object From(object o)=>JsonSerializer.Deserialize(JsonSerializer.Serialize(o),T("Models.SyncProfile"))!;
    static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
    static bool Exact(object p,string key,string id,double duration,string revision)=>(bool)Call("Services.SyncProfileStore","IsExactValidatedSourceVideoProfile",p,key,id,duration,revision,.90d)!;
    internal static async Task<int> Run(string app,string output)
    {
        A=Assembly.LoadFrom(Path.Combine(Path.GetFullPath(app),"Lyravoxen.dll"));
        Directory.CreateDirectory(output);
        var dir=Path.Combine(Path.GetFullPath(output),"isolated-profiles");
        Directory.CreateDirectory(dir);
        var result=new List<object>();bool all=true;
        for(int i=0;i<3;i++){
            string video="test000000"+i,profileId=Guid.NewGuid().ToString("N"),key=(string)Call("Services.SyncProfileStore","BuildCompositionKey","Controle "+i,"Intérprete de controle","")!,revision=(string)Call("Services.SyncProfileStore","ComputeLyricsRevision","marca alfa\nponto beta\nsinal gama")!;
            var words=new[]{"marca","alfa","ponto","beta","sinal","gama"}.Select((s,k)=>new{Text=s,StartSeconds=2d+k*1.5+i*.1,EndSeconds=2.4+k*1.5+i*.1,Confidence=.99d}).ToArray();
            object Make(string id,string rev,double confidence,int status)=>From(new{ProfileId=profileId,SourceVideoId=id,SourceDurationSeconds=16d,CompositionKey=key,LyricsRevision=rev,ExpectedWordCount=6,Words=words,Confidence=confidence,Status=status});
            async Task Save(object p)=>await Await(Call("Services.SyncProfileStore","SaveAsync",dir,p,CancellationToken.None));
            async Task<object> Load()=>(await Await(Call("Services.SyncProfileStore","LoadAsync",dir,profileId,CancellationToken.None)))!;
            var original=Make(video,revision,.99,2);await Save(original);
            var path=Path.Combine(dir,profileId+".sync.json");var baseline=Hash(path);
            var loaded=await Load();
            var checks=new Dictionary<string,bool>{
                ["roundtrip_exact"]=Exact(loaded,key,video,16,revision),
                ["six_words_reopened"]=((IEnumerable)Get(loaded,"Words")!).Cast<object>().Count()==6,
                ["wrong_recording_rejected"]=!Exact(loaded,key,"other000000",16,revision),
                ["wrong_revision_rejected"]=!Exact(loaded,key,video,16,"other"),
                ["wrong_duration_rejected"]=!Exact(loaded,key,video,17,revision),
                ["draft_not_eligible"]=!Exact(Make(video,revision,.99,1),key,video,16,revision)
            };
            bool inferior=false;
            try{await Save(Make(video,revision,.88,1));}catch(InvalidOperationException){inferior=true;}
            checks["inferior_save_rejected_and_bytes_preserved"]=inferior&&Hash(path)==baseline;
            // A different recording with the same validated profile ID must not overwrite this one.
            bool collision=false;
            try{await Save(Make("other000000",revision,.99,2));}catch(InvalidOperationException){collision=true;}
            checks["validated_identity_collision_rejected_and_bytes_preserved"]=collision&&Hash(path)==baseline;
            checks["reopened_original_identity"]=Exact(await Load(),key,video,16,revision);
            checks["no_temporary_files"]=!Directory.EnumerateFiles(dir,"*.tmp").Any();
            all&=checks.Values.All(x=>x);result.Add(new{caseIndex=i,checks});
        }
        var report=new{actualDeliveredDll=true,syntheticProfiles=true,checks=result,passed=all,acousticVerified=false,automaticLibrarySaveVerified=false};
        File.WriteAllText(Path.Combine(output,"persistence.json"),JsonSerializer.Serialize(report));
        Console.WriteLine("V150_PERSISTENCE "+JsonSerializer.Serialize(report));
        return all?0:1;
    }
}
