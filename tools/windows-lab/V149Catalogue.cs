using System.Reflection;
using System.Text.Json;
using System.Collections;
using System.Security.Cryptography;
using System.Text;
internal static class V149Catalogue
{
    static Assembly A=null!;
    const BindingFlags Flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    static Type S=>A.GetType("Lyravoxen.Services.LyricsPreviewService",true)!;
    static object? P(object o,string k)=>o.GetType().GetProperty(k)!.GetValue(o);
    static object Invoke(string name,params object?[] args)=>S.GetMethods(Flags).Single(m=>m.Name==name&&m.GetParameters().Length==args.Length).Invoke(null,args)!;
    static object[] ArrayOf(object? o)=>((IEnumerable)o!).Cast<object>().ToArray();
    static string Str(object x,string p)=>P(x,p)?.ToString()??"";
    static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    static string Script(string text)
    {
        int latin=0,arabic=0,other=0;
        foreach(char c in text){if(!char.IsLetter(c))continue;if(c>=0x600&&c<=0x6ff||c>=0x750&&c<=0x77f||c>=0x8a0&&c<=0x8ff)arabic++;else if(c<=0x24f)latin++;else other++;}
        return arabic>latin+other?"arabic_dominant":other>latin+arabic?"other_script":latin>0?"latin":"empty";
    }
    static int Locale(string t)=>(int)A.GetType("Lyravoxen.Models.LyricsCatalogRanking",true)!.GetMethod("ScoreBrazilianPortuguese",Flags)!.Invoke(null,new object?[]{t,null})!;
    static object Candidate(string title,string artist,string plain,bool timed)=>new{trackName=title,artistName=artist,plainLyrics=plain,syncedLyrics=timed?"[00:02.00] "+plain.Replace("\n","\n[00:07.00] "):""};
    static JsonElement[] AsItems(List<object> items)=>JsonSerializer.SerializeToElement(items).EnumerateArray().Select(x=>x.Clone()).ToArray();
    static async Task<object?> AsyncResult(object t){var task=(Task)t;await task;return task.GetType().GetProperty("Result")!.GetValue(task);}
    static object Describe(object p,string id)
    {
        var text=Str(p,"PlainText");
        return new{availability=Str(p,"Availability"),track=Str(p,"FoundTrack"),artist=Str(p,"FoundArtist"),artistMatches=P(p,"ArtistMatches"),script=Script(text),localeScore=Locale(text),textHash=Hash(text),cueCount=ArrayOf(P(p,"Cues")).Length,safeAutomatic=(bool)Invoke("IsSafeAutomaticMatch",p,id)};
    }
    internal static async Task<int> Run(string dir,string planPath,string output,string lane)
    {
        A=Assembly.LoadFrom(Path.Combine(Path.GetFullPath(dir),"Lyravoxen.dll"));
        Directory.CreateDirectory(output);
        using var doc=JsonDocument.Parse(File.ReadAllText(planPath));
        var must=doc.RootElement.GetProperty("mandatory").EnumerateArray().Select(x=>x.Clone()).ToList();
        var sample=doc.RootElement.GetProperty("random").EnumerateArray().Select(x=>x.Clone()).ToList();
        if(lane=="fixtures")
        {
            var rows=new List<object>();int rankPass=0,safeReject=0,checks=0;
            var rng=new Random(20261218);
            foreach(var entry in must.Concat(sample))
            {
                string id=entry.GetProperty("id").GetString()!,title=entry.GetProperty("title").GetString()!.Split('—')[0].Trim();
                string artist=entry.TryGetProperty("artist",out var a)?a.GetString()!:"Intérprete controle";
                // These are invented control phrases, not the songs' actual lyrics.
                const string pt="Meu coração tem esperança\nMinha vida tem alegria";
                const string ar="هذا نص تجريبي مختلف\nهذه كلمات اختبار أخرى";
                const string en="The other test words\nYou never know this heart";
                foreach(string mode in new[]{"single_wrong_artist","multi_foreign_same_identity","multi_foreign_wrong_artist","all_wrong"})
                {
                    var items=new List<object>();
                    if(mode!="all_wrong")items.Add(Candidate(title,artist,pt,false));
                    if(mode=="single_wrong_artist")items.Add(Candidate(title,"Outro intérprete",en,true));
                    else{
                        for(int k=0;k<7;k++)items.Add(Candidate(title,mode=="multi_foreign_same_identity"?artist:"Outro "+k,(k%2==0?ar:en)+" "+k,true));
                        items.Add(Candidate("Composição sem relação","Outro intérprete",pt,true));
                    }
                    items=items.OrderBy(_=>rng.Next()).ToList();
                    var data=AsItems(items);
                    var byNames=Invoke("PickByNames",data,title,artist);
                    var byVideo=Invoke("Pick",data,title+" - "+artist,artist);
                    var list=ArrayOf(Invoke("CandidatesByNames",data,title,artist));
                    bool safe=new[]{byNames,byVideo}.Concat(list).All(x=>!(bool)Invoke("IsSafeAutomaticMatch",x,id));
                    bool expect=mode!="all_wrong";
                    bool correct=expect&&Str(byNames,"PlainText")==pt&&Str(byVideo,"PlainText")==pt&&list.Length>0&&Str(list[0],"PlainText")==pt;
                    if(expect){checks++;if(correct)rankPass++;}
                    if(safe&& (mode!="all_wrong" || (list.Length==0&&Str(byNames,"Availability")=="NotFound")))safeReject++;
                    rows.Add(new{id,mode,expectedCorrectCandidate=expect,correctRank=expect?(bool?)correct:null,safeNoUnverifiedProjection=safe,byNames=Describe(byNames,id),byVideo=Describe(byVideo,id),candidateCount=list.Length,first=list.Length>0?Describe(list[0],id):null});
                }
            }
            var result=new{fixtures=rows.Count,rankChecks=checks,rankPass,unverifiedProjectionRejected=safeReject,actualDll=true,synthetic=true,acousticVerified=false,rows};
            File.WriteAllText(Path.Combine(output,"fixtures.json"),JsonSerializer.Serialize(result));
            Console.WriteLine("V149_FIXTURES "+JsonSerializer.Serialize(new{result.fixtures,result.rankChecks,result.rankPass,result.unverifiedProjectionRejected,result.actualDll,result.synthetic}));
            return rankPass==checks&&safeReject==rows.Count?0:1;
        }
        var live=new List<object>();
        foreach(var entry in must.Concat(sample.Take(4)))
        {
            string id=entry.GetProperty("id").GetString()!;
            var meta=await AsyncResult(Invoke("ResolveVideoMetadataAsync",id,Array.Empty<string>(),false));
            if(meta==null){live.Add(new{id,metadata=false,reason="metadata_unavailable"});continue;}
            string title=Str(meta,"Track"),artist=Str(meta,"Artist");
            var found=await AsyncResult(Invoke("SearchCandidatesAsync",title,artist));
            var candidates=ArrayOf(P(found!,"Candidates"));
            bool ok=(bool)P(found!,"Ok")!;
            live.Add(new{id,metadata=true,observedTitle=Str(meta,"VideoTitle"),observedChannel=Str(meta,"VideoChannel"),parsedTrack=title,parsedArtist=artist,confident=P(meta,"Confident"),catalogueOk=ok,count=candidates.Length,candidates=candidates.Select(x=>Describe(x,id)).ToArray(),acousticVerified=false});
            if(!ok)break; // Respect the existing rate-limit/error contract; do not retry.
        }
        File.WriteAllText(Path.Combine(output,"live-catalogue.json"),JsonSerializer.Serialize(live));
        Console.WriteLine("V149_LIVE "+JsonSerializer.Serialize(new{planned=6,attempted=live.Count,results=live,actualDll=true,acousticVerified=false}));
        return 0; // Receipt generation only, not an accuracy pass.
    }
}
