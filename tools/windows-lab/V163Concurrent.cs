using System.Reflection;
using System.Text.Json;
using System.Security.Cryptography;
internal static class V163Concurrent
{
    internal static async Task<int> Run(string app,string output)
    {
        var a=Assembly.LoadFrom(Path.Combine(Path.GetFullPath(app),"Lyravoxen.dll"));
        var store=a.GetType("Lyravoxen.Services.SyncProfileStore",true)!;
        var type=a.GetType("Lyravoxen.Models.SyncProfile",true)!;
        object? Call(string name,params object?[] args)=>store.GetMethods(BindingFlags.Public|BindingFlags.Static).Single(m=>m.Name==name&&m.GetParameters().Length==args.Length).Invoke(null,args);
        async Task<object?> Await(object? task){var t=(Task)task!;await t;return t.GetType().GetProperty("Result")?.GetValue(t);}
        string root=Path.Combine(Path.GetFullPath(output),"concurrent-isolated");
        Directory.CreateDirectory(root);
        var rows=new List<object>();int passed=0,total=0;
        for(int round=0;round<6;round++)
        {
            string dir=Path.Combine(root,round.ToString()),pid=Guid.NewGuid().ToString("N");
            object Make(int i)=>JsonSerializer.Deserialize(JsonSerializer.Serialize(new{
                ProfileId=pid,SourceVideoId="race"+i.ToString("D7"),SourceDurationSeconds=16d,
                CompositionKey=(string)Call("BuildCompositionKey","Controle "+i,"Intérprete de controle","")!,
                LyricsRevision=(string)Call("ComputeLyricsRevision","marca alfa ponto beta")!,
                ExpectedWordCount=4,Confidence=.99d,Status=2,
                Words=new[]{"marca","alfa","ponto","beta"}.Select((s,j)=>new{Text=s,StartSeconds=2d+j,EndSeconds=2.4+j,Confidence=.99}).ToArray()
            }),type)!;
            async Task Save(int i,CancellationToken ct)=>await Await(Call("SaveAsync",dir,Make(i),ct));
            var start=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var writes=Enumerable.Range(0,8).Select(async i=>{
                await start.Task;
                try{await Save(i,CancellationToken.None);return (i,status:"accepted");}
                catch(InvalidOperationException){return (i,status:"rejected");}
                catch(Exception ex){return(i,status:ex.GetType().Name);}
            }).ToArray();
            start.SetResult(true);
            var outcome=await Task.WhenAll(writes);
            var accepted=outcome.Where(x=>x.status=="accepted").ToArray();
            var loaded=await Await(Call("LoadAsync",dir,pid,CancellationToken.None));
            string file=Path.Combine(dir,pid+".sync.json");
            byte[]? frozen=File.Exists(file)?File.ReadAllBytes(file):null;
            bool one=accepted.Length==1&&outcome.Count(x=>x.status=="rejected")==7;
            string expected=one?"race"+accepted[0].i.ToString("D7"):"";
            bool bound=one&&loaded!=null&&type.GetProperty("SourceVideoId")!.GetValue(loaded)?.ToString()==expected;
            bool canceled=false;
            using(var ct=new CancellationTokenSource()){
                ct.Cancel();
                try{await Save(99,ct.Token);}catch(OperationCanceledException){canceled=true;}
            }
            var checks=new Dictionary<string,bool>{
                ["exactly_one_winner"]=one,
                ["winning_identity_reopened"]=bound,
                ["canceled_write_preserves_bytes"]=canceled&&frozen!=null&&File.ReadAllBytes(file).SequenceEqual(frozen),
                ["no_temporary_files"]=!Directory.EnumerateFiles(dir,"*.tmp").Any()
            };
            total+=checks.Count;passed+=checks.Values.Count(x=>x);
            rows.Add(new{round,checks,accepted=accepted.Length,rejected=outcome.Count(x=>x.status=="rejected")});
        }
        var result=new{passed,total,writerAttempts=48,preCanceledAttempts=6,actualDeliveredDll=true,processScopeOnly=true,synthetic=true,rows};
        File.WriteAllText(Path.Combine(output,"concurrency.json"),JsonSerializer.Serialize(result));
        Console.WriteLine("V163_DLL_CONCURRENCY "+JsonSerializer.Serialize(result));
        return passed==total&&total==24?0:1;
    }
}
