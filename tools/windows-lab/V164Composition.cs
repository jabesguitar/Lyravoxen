using System.Reflection;
using System.Text.Json;
using System.Collections;
using System.Security.Cryptography;
using System.Text;
internal static class V164Composition
{
    internal static async Task<int> Run(string app,string output)
    {
        var a=Assembly.LoadFrom(Path.Combine(Path.GetFullPath(app),"Lyravoxen.dll"));
        var t=a.GetType("Lyravoxen.Services.LyricsPreviewService",true)!;
        object? Call(string n,params object?[] args)=>t.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static).Single(m=>m.Name==n&&m.GetParameters().Length==args.Length).Invoke(null,args);
        object? Get(object o,string n)=>o.GetType().GetProperty(n)!.GetValue(o);
        var rows=new List<object>();
        // A different composition-name hypothesis, not a retry of the failed exact performer query.
        foreach(var q in new[]{(id:"M0phH2a8iFw",title:"Chuvas de Verão",artist:"Cícero Nogueira"),(id:"4zIwbXuygkY",title:"Face a Face",artist:"Harpa Cristã")})
        {
            var task=(Task)Call("SearchCandidatesAsync",q.title,q.artist)!;
            await task;
            var found=Get(task,"Result")!;
            bool ok=(bool)Get(found,"Ok")!;
            var candidates=((IEnumerable)Get(found,"Candidates")!).Cast<object>().Select(x=>new{
                title=Get(x,"FoundTrack"),artist=Get(x,"FoundArtist"),availability=Get(x,"Availability")?.ToString(),
                textDigest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Get(x,"PlainText")?.ToString()??""))),
                safeForRecording=(bool)Call("IsSafeAutomaticMatch",x,q.id)!
            }).ToArray();
            rows.Add(new{q.id,q.title,q.artist,catalogueOk=ok,count=candidates.Length,candidates,compositionReviewOnly=true,recordingVerified=false});
            if(!ok)break;
        }
        Directory.CreateDirectory(output);
        var report=new{rows,actualDeliveredDll=true,automaticSave=false,acousticVerified=false,queriesAtMost=2};
        string json=JsonSerializer.Serialize(report);
        File.WriteAllText(Path.Combine(output,"composition.json"),json);
        Console.WriteLine("V164_COMPOSITION "+json);
        return 0; // evidence receipt only; no musical accuracy certification
    }
}
