using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
var app=Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (c,n)=>{
    var p=Path.Combine(app,n.Name+".dll");return File.Exists(p)?c.LoadFromAssemblyPath(p):null;
};
var a=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(app,"Lyravoxen.dll"));
var type=a.GetType("Lyravoxen.Services.GospelDiscoveryProcess",true)!;
var textType=a.GetType("Lyravoxen.Services.DiscoveredTextReview",true)!;
var flags=BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public;
var inst=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
object? Prop(object o,string p)=>o.GetType().GetProperty(p,inst)!.GetValue(o);
async Task<object?> Await(object work){
    var t=(Task)work;await t;return Prop(t,"Result");
}
var run=type.GetMethod("RunAsync",flags)!;
var fetch=textType.GetMethod("FetchAsync",flags)!;
var rows=new List<object>();
var root=Path.GetFullPath("discovery");Directory.CreateDirectory(root);
foreach(var id in new[]{"M0phH2a8iFw","WCfYHVDS-Sk","bv-FEq5ggeY"}){
    using var ct=new CancellationTokenSource(TimeSpan.FromSeconds(100));
    var receipt=await Await(run.Invoke(null,new object[]{app,root,id,ct.Token})!)??throw new Exception("receipt");
    var candidates=((System.Collections.IEnumerable)Prop(receipt,"Candidates")!).Cast<object>()
        .Where(c=>(string)Prop(c,"Kind")! =="lyrics_candidates"&&(int)Prop(c,"CatalogueId")!>0&&(bool)Prop(c,"HasPlain")!&&!(bool)Prop(c,"Instrumental")!).Take(3).ToArray();
    var records=new List<object>();
    foreach(var c in candidates){
        using var fetchCt=new CancellationTokenSource(TimeSpan.FromSeconds(12));
        var v=await Await(fetch.Invoke(null,new object[]{c,fetchCt.Token})!);
        string? plain=v is null?null:(string?)Prop(v,"PlainText");
        var valid=v is not null&&Prop(v,"Availability")?.ToString()=="PlainOnly"&&(int)Prop(v,"CueCount")! ==0&&(string)Prop(v,"SourceVideoId")! ==""&&!(bool)Prop(v,"ArtistMatches")!;
        if(v is not null&&!valid)throw new Exception("review scope");
        records.Add(new{catalogue_id=Prop(c,"CatalogueId"),title=Prop(c,"Title"),artist=Prop(c,"Artist"),reviewable=valid,line_count=plain?.Split('\n',StringSplitOptions.RemoveEmptyEntries).Length??0,projected_cues=0});
    }
    var row=new{id,ready=Prop(receipt,"Ready"),candidates=candidates.Length,records,acousticVerified=false};
    rows.Add(row);Console.WriteLine("V262_CASE "+JsonSerializer.Serialize(row));
    File.WriteAllText("evidence/v262-real-text.json",JsonSerializer.Serialize(rows));
}
if(!rows.Any())return 1;
return 0;
