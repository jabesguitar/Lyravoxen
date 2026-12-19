using System.Text.Json;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
internal static class OperationalQueue
{
    internal static void Run(Window window,Application app,UIA3Automation automation,string output)
    {
        var rows=new List<object>();
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen");
        bool Queued(string id){
            try{
                using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"preferences.json")));
                var r=doc.RootElement;
                return (r.TryGetProperty("NextVideoUrl",out var u)&&u.ValueKind==JsonValueKind.String&&(u.GetString()??"").Contains(id,StringComparison.Ordinal))
                  ||(r.TryGetProperty("NextQueue",out var q)&&q.ValueKind==JsonValueKind.Array&&q.EnumerateArray().Any(x=>x.TryGetProperty("VideoId",out var v)&&v.GetString()==id));
            }catch(IOException){return false;}catch(JsonException){return false;}
        }
        bool Wait(Func<bool> f,int seconds){var until=DateTime.UtcNow.AddSeconds(seconds);while(DateTime.UtcNow<until){if(f())return true;Thread.Sleep(500);}return false;}
        void Snap(string name){try{using var shot=FlaUI.Core.Capturing.Capture.Element(window);shot.ToFile(Path.Combine(output,name+".png"));}catch(Exception ex){Console.WriteLine("V253 screenshot "+ex.GetType().Name);}}
        // Use actual queue UI and a real new link. No request to the public order endpoint.
        const string next="wd_fb2idpjY";
        try{
            var url=window.FindFirstDescendant(cf=>cf.ByAutomationId("YoutubeUrlBox"))?.AsTextBox()??throw new Exception("URL field absent");
            var add=window.FindFirstDescendant(cf=>cf.ByName("Adicionar link à fila"))?.AsButton()??throw new Exception("queue action absent");
            url.Text="https://www.youtube.com/watch?v="+next;add.Invoke();
            bool queued=Wait(()=>Queued(next),25);
            Snap("next-"+next);rows.Add(new{tab="Proxima musica",id=next,queued,playbackVerified=false,acousticVerified=false});
        }catch(Exception ex){rows.Add(new{tab="Proxima musica",id=next,queued=false,error=ex.Message,playbackVerified=false,acousticVerified=false});}
        const string request="4zIwbXuygkY";
        try{
            var button=window.FindFirstDescendant(cf=>cf.ByAutomationId("RequestsButton"))?.AsButton()??throw new Exception("requests button absent");
            button.Invoke();Window? dialog=null;
            Wait(()=>{dialog=app.GetAllTopLevelWindows(automation).FirstOrDefault(w=>w.Title.Contains("Pedidos recebidos",StringComparison.OrdinalIgnoreCase));return dialog!=null;},20);
            if(dialog==null)throw new Exception("requests dialog absent");
            AutomationElement? prepare=null;
            Wait(()=>{
                foreach(var element in dialog.FindAllDescendants()){
                    try{
                        if(!(element.Name??"").Contains("Face a Face",StringComparison.OrdinalIgnoreCase)||!element.Patterns.ExpandCollapse.IsSupported)continue;
                        element.Patterns.ExpandCollapse.Pattern.Expand();
                        prepare=element.FindAllDescendants(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button)).FirstOrDefault(t=>(t.Name??"").Contains("Preparar próxima",StringComparison.OrdinalIgnoreCase)&&t.IsEnabled);
                        if(prepare!=null)return true;
                    }catch(Exception){}
                }return false;
            },20);
            if(prepare==null)throw new Exception("request action absent");
            prepare.AsButton().Invoke();bool queued=Wait(()=>Queued(request),25);
            Snap("request-"+request);rows.Add(new{tab="Pedidos (local isolado)",id=request,queued,playbackVerified=false,acousticVerified=false});
        }catch(Exception ex){rows.Add(new{tab="Pedidos (local isolado)",id=request,queued=false,error=ex.Message,playbackVerified=false,acousticVerified=false});}
        File.WriteAllText(Path.Combine(output,"queue-summary.json"),JsonSerializer.Serialize(rows));Console.WriteLine("V253_QUEUE "+JsonSerializer.Serialize(rows));
    }
}
