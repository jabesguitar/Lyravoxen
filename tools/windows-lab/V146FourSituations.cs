using System.Reflection;
using System.Text.Json;
using System.Collections;
using FlaUI.Core.AutomationElements;
internal static class V146FourSituations
{
    static Assembly A=null!;
    static Type T(string n)=>A.GetType("Lyravoxen."+n,true)!;
    const BindingFlags Static=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    const BindingFlags Instance=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static object? Call(string type,string method,params object?[] args)=>T(type).GetMethod(method,Static)!.Invoke(null,args);
    static object? P(object x,string name)=>x.GetType().GetProperty(name,Instance)!.GetValue(x);
    static void Check(bool ok,string what){if(!ok)throw new InvalidOperationException(what);}
    static object Create(string type,object value)=>JsonSerializer.Deserialize(JsonSerializer.Serialize(value),T(type))!;
    static object[] Items(object? x)=>((IEnumerable)x!).Cast<object>().ToArray();
    static string Snapshot(object o)=>JsonSerializer.Serialize(o,o.GetType());
    static string Hash(string o)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(o)));
    static object Video(string id,string artist,string title,string lyrics,object[] cues)=>Create("Models.LibraryVideo",new {VideoId=id,Url="https://www.youtube.com/watch?v="+id,Artist=artist,TrackName=title,FullLyrics=lyrics,Cues=cues,LyricsRevision="v146-fixture"});
    static object Cue(string text,double seconds,bool manual=false)=>new{Text=text,Seconds=seconds,IsManual=manual,NeedsReview=false};
    static bool Try(string method,object video,object profile,out object[] rows)
    {
        object?[] args={video,profile,16d,null};
        bool ok=(bool)T("Services.SavedTimelineSelectiveRepair").GetMethod(method,Static)!.Invoke(null,args)!;
        rows=Items(args[3]);return ok;
    }
    static string Route(object video,object profile)=>P(Call("Services.SavedTimelineSelectiveRepair","Plan",P(video,"Cues"),P(profile,"Words"),16d)!,"Disposition")!.ToString()!;
    internal static void Verify(string dir)
    {
        A=Assembly.LoadFrom(Path.Combine(dir,"Lyravoxen.dll"));
        var lane=Environment.GetEnvironmentVariable("V146_LANE")??throw new InvalidOperationException("lane");
        var output=Environment.GetEnvironmentVariable("V146_OUTPUT")??throw new InvalidOperationException("output");
        var report=new List<object>();
        for(int index=0;index<3;index++)
        {
            // Deliberately artificial lines, never asserted to be the lyrics of any public video.
            var id="fixture"+index.ToString("D4");
            string[] lines={"marca alfa","ponto beta","sinal gama"};
            string lyric=string.Join("\n",lines);
            double d=index*.1;
            object[] words=lines.SelectMany((s,i)=>s.Split(' ').Select((w,j)=>(object)new{Text=w,StartSeconds=2d+4*i+j*.4+d,EndSeconds=2.2+4*i+j*.4+d,Confidence=.99})).ToArray();
            string title="Composição controle "+index, artist="Intérprete controle";
            string key=(string)Call("Services.SyncProfileStore","BuildCompositionKey",title,artist,"")!;
            string revision=(string)Call("Services.SyncProfileStore","ComputeLyricsRevision",lyric)!;
            var profile=Create("Models.SyncProfile",new{SourceVideoId=id,SourceDurationSeconds=16d,CompositionKey=key,LyricsRevision=revision,ExpectedWordCount=words.Length,Words=words,Confidence=.99,Status=2});
            object[] exact=lines.Select((s,i)=>Cue(s,2+4*i+d,i==0)).ToArray();
            var correct=Video(id,artist,title,lyric,exact);
            var before=Snapshot(correct);
            Check(Route(correct,profile)=="Preserve","correct route");
            Check(!Try("TryBuildExactValidatedYouTubeRepair",correct,profile,out _)&&Snapshot(correct)==before,"preserve idempotence");
            var checks=new List<string>{"preserve_no_rewrite"};
            if(lane=="partial")
            {
                var drift=Video(id,artist,title,lyric,new[]{exact[0],Cue(lines[1],4+d),exact[2]});string snap=Snapshot(drift);
                Check(Route(drift,profile)=="RepairSelective","partial drift route");
                Check(Try("TryBuildExactValidatedYouTubeRepair",drift,profile,out var repaired)&&Math.Abs((double)P(repaired[1],"Seconds")!-(6+d))<.001&&Snapshot(drift)==snap,"repair only incorrect time");
                var missing=Video(id,artist,title,lyric,new[]{exact[0],exact[2]});snap=Snapshot(missing);
                Check(Route(missing,profile)=="CompleteMissingTiming","missing line route");
                Check(Try("TryBuildExactValidatedMissingTimingCandidate",missing,profile,out var draft)&&draft.Length==3&&(bool)P(draft[1],"NeedsReview")!&&Snapshot(missing)==snap,"missing line review draft");
                checks.AddRange(new[]{"selective_drift","missing_line","draft_nonmutation"});
            }
            else if(lane=="wrong")
            {
                var wrong=Video(id,"Outro intérprete","Outra composição","texto errado",new[]{Cue("texto errado",3)});
                string snap=Snapshot(wrong);
                Check(Route(wrong,profile)=="ReidentifyComposition","generic wrong composition");
                Check(!Try("TryBuildExactValidatedYouTubeRepair",wrong,profile,out _),"wrong identity not repaired as timing");
                string path=Path.Combine(output,"private-hold-"+index+".json");
                var hold=T("Services.RecordingLyricsHoldStore");
                var store=Activator.CreateInstance(hold,Instance,null,new object[]{path},null)!;
                object? Invoke(object target,string name,params object?[] a)=>hold.GetMethod(name,Instance)!.Invoke(target,a);
                Check((bool)Invoke(store,"SetHeld",id,true,wrong)!,"hold write");
                var reopened=Activator.CreateInstance(hold,Instance,null,new object[]{path},null)!;
                Check((bool)Invoke(reopened,"IsRecordBlocked",wrong,id)!,"hold persists");
                Check((bool)Invoke(reopened,"SetHeld",id,false,correct)!,"explicit fixture approval");
                Check(!(bool)Invoke(reopened,"IsRecordBlocked",correct,id)!&&(bool)Invoke(reopened,"IsRecordBlocked",wrong,id)!&&Snapshot(wrong)==snap,"old record remains blocked");
                File.Delete(path);checks.AddRange(new[]{"generic_reidentify","hold_persistence","approved_revision_only"});
            }
            else if(lane=="absent")
            {
                var blank=Video(id,artist,title,"",Array.Empty<object>());string snap=Snapshot(blank);
                Check(!Try("TryBuildExactValidatedInitialTimeline",blank,profile,out _),"cannot invent missing text");
                var discovered=Video(id,artist,title,lyric,Array.Empty<object>());string s2=Snapshot(discovered);
                Check(Try("TryBuildExactValidatedInitialTimeline",discovered,profile,out var initial)&&initial.Length==3&&initial.All(x=>!(bool)P(x,"NeedsReview")!)&&Snapshot(discovered)==s2&&Snapshot(blank)==snap,"initial candidate from exact validated fixture only");
                checks.AddRange(new[]{"no_text_no_guess","validated_initial_timeline"});
            }
            // Cross-record identity must fail even if all words and times match.
            var other=Video("other00000"+index,artist,title,lyric,new[]{exact[0],Cue(lines[1],4+d),exact[2]});
            Check(!Try("TryBuildExactValidatedYouTubeRepair",other,profile,out _),"cross recording rejected");
            checks.Add("cross_recording_negative");
            report.Add(new{index,checks,passed=true,syntheticReference=true,actualDll=true,automaticSaveTested=false});
        }
        File.WriteAllText(Path.Combine(output,"four-situations.json"),JsonSerializer.Serialize(new{lane,report,acousticTruth=false,actualDll=true}));
        Console.WriteLine("V146_FOUR "+JsonSerializer.Serialize(new{lane,fixtures=report.Count,passed=true,syntheticReference=true,automaticSaveTested=false}));
    }
    internal static void Incident(Window w,string output)
    {
        const string id="M0phH2a8iFw";
        var root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen");
        string file=Path.Combine(root,"recording-lyrics-holds.json");
        AutomationElement Find(string name)=>w.FindFirstDescendant(c=>c.ByAutomationId(name))??throw new Exception("missing "+name);
        var ready=DateTime.UtcNow.AddSeconds(50);
        while(!File.Exists(Path.Combine(output,"webview-ready.txt"))&&DateTime.UtcNow<ready)Thread.Sleep(250);
        bool webviewReady=File.Exists(Path.Combine(output,"webview-ready.txt"));
        bool held=false,snapshot=false,previewObserved=false,wrongVisible=false;
        if(webviewReady)
        {
            Find("LiveWorkspaceTab").AsTabItem().Select();
            Find("YoutubeUrlBox").AsTextBox().Text="https://www.youtube.com/watch?v="+id;
            Find("LoadYoutubeButton").AsButton().Invoke();
            var until=DateTime.UtcNow.AddSeconds(55);
            while(DateTime.UtcNow<until)
            {
                Thread.Sleep(500);
                var preview=w.FindFirstDescendant(c=>c.ByAutomationId("ProjectionPreviewText"));
                if(preview!=null&&!preview.IsOffscreen){previewObserved=true;wrongVisible|=(preview.Name??"").Contains("V146-INCORRETO",StringComparison.Ordinal);}
                if(File.Exists(file))
                {
                    try{using var doc=JsonDocument.Parse(File.ReadAllText(file));if(doc.RootElement.TryGetProperty(id,out var entry)){held=entry.GetProperty("Held").GetBoolean();snapshot=(entry.GetProperty("OriginalSnapshot").GetString()??"").Contains("V146-INCORRETO",StringComparison.Ordinal);}}catch(IOException){}catch(JsonException){}
                }
                if(held&&snapshot&&previewObserved){Thread.Sleep(2000);break;}
            }
        }
        var result=new{id,webviewReady,held,snapshotPreserved=snapshot,previewObserved,wrongVisible,passed=held&&snapshot&&previewObserved&&!wrongVisible,fixtureReconstruction=true,realLyricsCorrected=false,acousticVerified=false,actualUI=true};
        File.WriteAllText(Path.Combine(output,"incident.json"),JsonSerializer.Serialize(result));
        Console.WriteLine("V146_INCIDENT "+JsonSerializer.Serialize(result));
        Check(result.passed,"incident quarantine not proven in native UI");
    }
}
