using System.Text.Json;
using System.Text;
using System.Security.Cryptography;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;
internal static class V149Operator
{
    static AutomationElement ById(Window w,string id)=>w.FindFirstDescendant(c=>c.ByAutomationId(id))??throw new Exception("missing:"+id);
    static AutomationElement? Button(Window w,string label)=>w.FindAllDescendants(c=>c.ByControlType(ControlType.Button)).FirstOrDefault(x=>x.IsEnabled&&!x.IsOffscreen&&(x.Name??"").Contains(label,StringComparison.OrdinalIgnoreCase));
    static bool Wait(Func<bool> f,int seconds){var end=DateTime.UtcNow.AddSeconds(seconds);while(DateTime.UtcNow<end){try{if(f())return true;}catch(IOException){}catch(System.Runtime.InteropServices.COMException){}catch(JsonException){}Thread.Sleep(400);}return false;}
    static string Root=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen");
    static bool Queued(string id)
    {
        var p=Path.Combine(Root,"preferences.json");if(!File.Exists(p))return false;
        using var j=JsonDocument.Parse(File.ReadAllText(p));var r=j.RootElement;
        return (r.TryGetProperty("NextVideoUrl",out var u)&&u.ValueKind==JsonValueKind.String&&(u.GetString()??"").EndsWith(id,StringComparison.Ordinal))
          ||(r.TryGetProperty("NextQueue",out var q)&&q.ValueKind==JsonValueKind.Array&&q.EnumerateArray().Any(e=>e.TryGetProperty("VideoId",out var v)&&v.GetString()==id));
    }
    static bool Imported(string id)
    {
        var p=Path.Combine(Root,"pedidos.json");if(!File.Exists(p))return false;
        using var j=JsonDocument.Parse(File.ReadAllText(p));
        return j.RootElement.EnumerateArray().Any(e=>e.TryGetProperty("Url",out var u)&&(u.GetString()??"").EndsWith(id,StringComparison.Ordinal));
    }
    static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    static List<JsonElement> Read(string output,string id,DateTime started)
    {
        var rows=new List<JsonElement>();var p=Path.Combine(output,"player-samples.jsonl");if(!File.Exists(p))return rows;
        try{foreach(var line in File.ReadAllLines(p)){try{using var d=JsonDocument.Parse(line);var r=d.RootElement;if(r.GetProperty("videoId").GetString()==id&&r.GetProperty("utc").GetDateTime()>=started)rows.Add(r.Clone());}catch(JsonException){}}}catch(IOException){}
        return rows;
    }
    static object Audit(Window w,string output,string id,DateTime started)
    {
        var observed=new HashSet<string>();var playClicked=false;
        List<JsonElement> rows=new();List<double> times=new();List<double> leads=new();int? error=null;
        var end=DateTime.UtcNow.AddSeconds(45);
        while(DateTime.UtcNow<end)
        {
            Thread.Sleep(500);rows=Read(output,id,started);
            var preview=w.FindFirstDescendant(c=>c.ByAutomationId("ProjectionPreviewText"));
            if(preview!=null&&!preview.IsOffscreen)observed.Add(Hash(preview.Name??""));
            times=rows.Where(r=>r.GetProperty("kind").GetString()=="time"&&r.GetProperty("ready").GetBoolean()&&r.GetProperty("state").GetInt32()==1&&r.GetProperty("duration").GetDouble()>0).Select(r=>r.GetProperty("seconds").GetDouble()).ToList();
            leads=rows.Select(r=>YouTubeNativeLab.TryReadProjectionLead(r,out var lead)?(double?)lead:null).Where(v=>v.HasValue).Select(v=>v!.Value).ToList();
            error=rows.Where(r=>r.GetProperty("kind").GetString()=="error"&&r.GetProperty("error").ValueKind==JsonValueKind.Number).Select(r=>(int?)r.GetProperty("error").GetInt32()).LastOrDefault();
            if(error.HasValue)break;
            if(!playClicked&&times.Count==0&&rows.Any(r=>r.GetProperty("kind").GetString()=="ready"))
            {
                var play=w.FindAllDescendants(c=>c.ByControlType(ControlType.Button)).FirstOrDefault(x=>x.IsEnabled&&!x.IsOffscreen&&new[]{"Play","Reproduzir","Reproduzir (k)","Play (k)"}.Contains(x.Name,StringComparer.OrdinalIgnoreCase));
                if(play!=null){play.Click();playClicked=true;}
            }
            if(times.Count>=3&&times[^1]-times[0]>5&&leads.Count>=2)break;
        }
        bool clock=error==null&&times.Count>=3&&times[^1]-times[0]>2;
        return new{clockVerified=clock,error,manualPlayClicked=playClicked,timeSamples=times.Count,diagnosticStages=rows.Select(r=>r.GetProperty("kind").GetString()).Distinct().ToArray(),uiPreviewHashes=observed.Count,projectionTransitions=leads.Count,leadsWithinRange=leads.Count(x=>x>=.55&&x<=1.30),acousticVerified=false,lyricsVerified=false,terminal=error.HasValue?"player_refused":clock?"clock_observed":"clock_unverified"};
    }
    internal static void Run(Window w,Application app,UIA3Automation automation,string output)
    {
        var lane=Environment.GetEnvironmentVariable("V144_LANE")??throw new Exception("lane");
        var idArg=Environment.GetEnvironmentVariable("V145_ID")??throw new Exception("id");
        var titleArg=Environment.GetEnvironmentVariable("V145_TITLE")??throw new Exception("title");
        if(!System.Text.RegularExpressions.Regex.IsMatch(idArg,@"^[A-Za-z0-9_-]{11}$"))throw new Exception("invalid_id");
        var list=new[]{(titleArg,idArg)};
        var results=new List<object>();bool blocked=false;
        foreach(var (title,id) in list)
        {
            bool entered=false,prepared=false,confirmed=false;string stage="start";
            if(blocked){results.Add(new{id,stage="not_attempted_prior_queue",entered,prepared,confirmed});continue;}
            try
            {
                stage="webview_ready";
                if(lane=="next") ById(w,"NextMusicTab").AsTabItem().Select();
                bool ready=lane=="requests"||Wait(()=>File.Exists(Path.Combine(output,lane=="live"?"player-ready.txt":"webview-ready.txt")),65);
                // Requests ingestion does not require a WebView. Online lanes do.
                if(!ready&&lane!="requests")throw new Exception("webview_not_ready");
                stage="select_workspace";
                if(lane!="next") ById(w,"LiveWorkspaceTab").AsTabItem().Select();
                var started=DateTime.UtcNow;string url="https://www.youtube.com/watch?v="+id;
                if(lane=="requests")
                {
                    stage="receive";using var http=new HttpClient();var endpoint=Environment.GetEnvironmentVariable("V144_LOCAL_WORKER")??"";
                    if(!Uri.TryCreate(endpoint,UriKind.Absolute,out var uri)||uri.Host!="127.0.0.1"||uri.Scheme!="http")throw new Exception("not_loopback");
                    var page=http.GetStringAsync(endpoint+"/pedido").GetAwaiter().GetResult();if(!page.Contains("/enviar"))throw new Exception("form_missing");
                    var payload=new StringContent(JsonSerializer.Serialize(new{text="Conjunto: Laboratório\n"+title+" - "+url}),Encoding.UTF8,"application/json");
                    var response=http.PostAsync(endpoint+"/enviar",payload).GetAwaiter().GetResult();response.EnsureSuccessStatusCode();
                    if(!Wait(()=>Imported(id),45))throw new Exception("not_imported");entered=true;
                    stage="open_requests";
                    var req=ById(w,"RequestsButton");
                    if(!Wait(()=>req.IsEnabled&&!req.IsOffscreen,15))throw new Exception("requests_not_visible");
                    req.AsButton().Invoke();Window? dialog=null;
                    if(!Wait(()=>{var handleFile=Path.Combine(output,"requests-hwnd.txt");
                        if(File.Exists(handleFile)&&long.TryParse(File.ReadAllText(handleFile),out var handle)&&handle!=0)
                        {
                            NativeMethods.GetWindowThreadProcessId(new IntPtr(handle),out uint pid);
                            if(pid==(uint)app.ProcessId)dialog=automation.FromHandle(new IntPtr(handle)).AsWindow();
                        }
                        if(dialog==null)dialog=app.GetAllTopLevelWindows(automation).FirstOrDefault(x=>x.Title.Contains("Pedidos recebidos",StringComparison.OrdinalIgnoreCase));
                        if(dialog==null)dialog=automation.GetDesktop().FindAllChildren(c=>c.ByControlType(ControlType.Window)).Where(x=>x.Properties.ProcessId.ValueOrDefault==app.ProcessId).Select(x=>x.AsWindow()).FirstOrDefault(x=>x.Title.Contains("Pedidos recebidos",StringComparison.OrdinalIgnoreCase));
                        return dialog!=null;},20))throw new Exception("dialog_missing");
                    stage="prepare_request";AutomationElement? prepare=null;
                    if(!Wait(()=>{foreach(var e in dialog!.FindAllDescendants()){try{if(!(e.Name??"").Contains(title,StringComparison.OrdinalIgnoreCase)||!e.Patterns.ExpandCollapse.IsSupported)continue;e.Patterns.ExpandCollapse.Pattern.Expand();prepare=ButtonForCard(e);if(prepare!=null)return true;}catch(Exception ex) when(ex is System.Runtime.InteropServices.COMException or InvalidOperationException){}}return false;},30))throw new Exception("prepare_missing");
                    prepare!.AsButton().Invoke();if(!Wait(()=>Queued(id),35))throw new Exception("queue_identity");prepared=true;
                    if(dialog!=null)try{dialog.Close();}catch{}
                }
                else if(lane=="next")
                {
                    stage="search_link";ById(w,"NextMusicTab").AsTabItem().Select();
                    if(!Wait(()=>!ById(w,"YoutubeSearchBox").IsOffscreen,15))throw new Exception("search_not_visible");
                    ById(w,"YoutubeSearchBox").AsTextBox().Text=url;
                    (Button(w,"Pesquisar")??throw new Exception("search_missing")).AsButton().Invoke();entered=true;Thread.Sleep(16000);
                    stage="prepare_next";(Button(w,"Preparar próxima")??throw new Exception("prepare_missing")).AsButton().Invoke();
                    if(!Wait(()=>Queued(id),35))throw new Exception("queue_identity");prepared=true;
                    stage="confirm";Thread.Sleep(6000);var confirm=Button(w,"Confirmar");if(confirm!=null){confirm.AsButton().Invoke();confirmed=true;}
                }
                else
                {
                    stage="load_live";ById(w,"LiveWorkspaceTab").AsTabItem().Select();
                    if(!Wait(()=>!ById(w,"YoutubeUrlBox").IsOffscreen,15))throw new Exception("live_not_visible");
                    ById(w,"YoutubeUrlBox").AsTextBox().Text=url;
                    var load=ById(w,"LoadYoutubeButton");if(!Wait(()=>load.IsEnabled,25))throw new Exception("load_disabled");load.AsButton().Invoke();entered=true;
                }
                if(lane!="live")
                {
                    stage="play_next";ById(w,"LiveWorkspaceTab").AsTabItem().Select();var play=ById(w,"PlayNextButton");
                    if(!Wait(()=>play.IsEnabled,25))throw new Exception("play_next_disabled");started=DateTime.UtcNow;play.AsButton().Invoke();
                }
                stage="audit";var evidence=Audit(w,output,id,started);
                results.Add(new{id,stage,entered,prepared,confirmClicked=confirmed,evidence});
                // A failed playback can leave a protected queue head. Do not play a wrong recording.
                if(lane!="live"&&Queued(id))blocked=true;
            }
            catch(Exception ex){results.Add(new{id,stage,entered,prepared,confirmClicked=confirmed,errorType=ex.GetType().Name,reason=ex.Message.Length>120?ex.Message[..120]:ex.Message,uiStatus=StatusCategory(w),windowTitles=Windows(app,automation)});if(lane!="live")blocked=true;}
            File.WriteAllText(Path.Combine(output,"v149-route-report.json"),JsonSerializer.Serialize(results));
        }
        File.WriteAllText(Path.Combine(output,"v149-route-report.json"),JsonSerializer.Serialize(results));
        Console.WriteLine("V149_ROUTE "+JsonSerializer.Serialize(new{lane,results,productionTouched=false,uiAutomation=true,independentAcousticTruth=false}));
    }
    static string StatusCategory(Window w)
    {
        try{var e=w.FindFirstDescendant(c=>c.ByAutomationId("StatusText"));var s=e?.Name??"";
        return s.Contains("WebView",StringComparison.OrdinalIgnoreCase)?"webview":s.Contains("player",StringComparison.OrdinalIgnoreCase)?"player":s.Contains("inicial",StringComparison.OrdinalIgnoreCase)?"initializing":s.Contains("pedido",StringComparison.OrdinalIgnoreCase)?"request":s.Length>0?"other":"unavailable";}catch{return "unavailable";}
    }
    static string[] Windows(Application app,UIA3Automation automation)
    {try{return app.GetAllTopLevelWindows(automation).Select(x=>x.Title.Contains("Pedidos recebidos",StringComparison.OrdinalIgnoreCase)?"requests":x.Title.Contains("Estúdio de Letras",StringComparison.OrdinalIgnoreCase)?"main":"other").ToArray();}catch{return Array.Empty<string>();}}
    static AutomationElement? ButtonForCard(AutomationElement card)=>card.FindAllDescendants(c=>c.ByControlType(ControlType.Button)).FirstOrDefault(x=>x.IsEnabled&&(x.Name??"").Contains("Preparar próxima",StringComparison.OrdinalIgnoreCase));
}
