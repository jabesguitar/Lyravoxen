using System.Text.Json;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;
internal static class BatchQueue {
    internal static void Run(Window window,string output,UIA3Automation automation){
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen");
        var ids=File.ReadAllLines("batch-ids.txt").Where(x=>System.Text.RegularExpressions.Regex.IsMatch(x,"^[A-Za-z0-9_-]{11}$")).Distinct().ToArray();
        if(ids.Length!=4)throw new Exception("expected four unique links");
        var route=Environment.GetEnvironmentVariable("LYRAVOXEN_V294_ROUTE")??"";
        if(route!="live_queue"&&route!="requests_local"&&route!="next_tab")throw new Exception("unexpected route");
        bool Wait(Func<bool> action,int seconds){
            var until=DateTime.UtcNow.AddSeconds(seconds);
            do {try{if(action())return true;}catch(IOException){}catch(JsonException){} Thread.Sleep(400);}while(DateTime.UtcNow<until);
            return false;
        }
        bool Queued(string id){
            try{
                using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"preferences.json")));
                var r=doc.RootElement;
                return (r.TryGetProperty("NextVideoUrl",out var u)&&u.ValueKind==JsonValueKind.String&&(u.GetString()??"").Contains(id,StringComparison.Ordinal))
                  ||(r.TryGetProperty("NextQueue",out var q)&&q.ValueKind==JsonValueKind.Array&&q.EnumerateArray().Any(x=>x.TryGetProperty("VideoId",out var v)&&v.GetString()==id));
            }catch(IOException){return false;}catch(JsonException){return false;}
        }
        bool Requested(string id){
            try{
                using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"pedidos.json")));
                return doc.RootElement.ValueKind==JsonValueKind.Array&&doc.RootElement.EnumerateArray().Any(x=>x.TryGetProperty("Url",out var v)&&(v.GetString()??"").Contains(id,StringComparison.Ordinal));
            }catch(IOException){return false;}catch(JsonException){return false;}
        }
        Window FindWindow(string name){
            Window? found=null;
            if(!Wait(()=>{found=automation.GetDesktop().FindFirstChild(cf=>cf.ByName(name))?.AsWindow();return found!=null;},15))throw new Exception("window_not_found:"+name);
            return found!;
        }
        string? routeError=null;
        var rows=new List<object>();
        void Save(){File.WriteAllText(Path.Combine(output,"batch-queue.json"),JsonSerializer.Serialize(rows));}
        void Add(string id,bool entered,bool queued,bool imported,string? error){
            rows.Add(new{id,route,entered,queued,imported,error,playbackVerified=false,acousticVerified=false});
            Save();Console.WriteLine("V294_ENTRY "+JsonSerializer.Serialize(rows[^1]));
        }
        if(route=="requests_local"){
            try{
                (window.FindFirstDescendant(cf=>cf.ByAutomationId("RequestsButton"))?.AsButton()??throw new Exception("requests_button_missing")).Invoke();
                var requests=FindWindow("Lyravoxen — Pedidos recebidos");
                var expand=requests.FindFirstDescendant(cf=>cf.ByName("⚙ Configurar recebimento de pedidos e links"))??throw new Exception("requests_settings_missing");
                expand.Patterns.ExpandCollapse.Pattern.Expand();
                (requests.FindFirstDescendant(cf=>cf.ByName("Colar pedido"))?.AsButton()??throw new Exception("paste_request_missing")).Invoke();
                var dialog=FindWindow("Importar pedido");
                var field=dialog.FindFirstDescendant(cf=>cf.ByControlType(ControlType.Edit))?.AsTextBox()??throw new Exception("request_input_missing");
                field.Text=string.Join("\n",ids.Select(id=>"https://www.youtube.com/watch?v="+id));
                (dialog.FindFirstDescendant(cf=>cf.ByName("Importar"))?.AsButton()??throw new Exception("import_button_missing")).Invoke();
                Wait(()=>ids.All(Requested),20);
                // Prepare one received song through its actual UI action; report which ID really persisted.
                var prepare=requests.FindFirstDescendant(cf=>cf.ByName("▶ Preparar próxima"))?.AsButton();
                if(prepare!=null){prepare.Invoke();Wait(()=>ids.Any(Queued),15);}
                try{using var shot=FlaUI.Core.Capturing.Capture.Element(requests);shot.ToFile(Path.Combine(output,"requests.png"));}catch(Exception ex){Console.WriteLine("V294_CAPTURE "+ex.GetType().Name);}
            }catch(Exception ex){routeError=ex.GetType().Name+": "+ex.Message;}
            foreach(var id in ids)Add(id,Requested(id),Queued(id),Requested(id),routeError);
        }else{
            if(route=="next_tab"){
                try{
                    (window.FindFirstDescendant(cf=>cf.ByAutomationId("NextMusicTab"))?.AsTabItem()??throw new Exception("next_tab_missing")).Select();
                    Thread.Sleep(700);
                }catch(Exception ex){routeError=ex.GetType().Name+": "+ex.Message;}
            }
            foreach(var id in ids){
                bool entered=false,queued=false;string? error=routeError;
                try{
                    if(routeError!=null)throw new Exception(routeError);
                    var url="https://www.youtube.com/watch?v="+id;
                    if(route=="live_queue"){
                        var box=window.FindFirstDescendant(cf=>cf.ByAutomationId("YoutubeUrlBox"))?.AsTextBox()??throw new Exception("URL box");
                        box.Text=url;entered=true;
                        (window.FindFirstDescendant(cf=>cf.ByName("Adicionar link à fila"))?.AsButton()??throw new Exception("queue action")).Invoke();
                    }else{
                        var box=window.FindFirstDescendant(cf=>cf.ByAutomationId("YoutubeSearchBox"))?.AsTextBox()??throw new Exception("search_box_missing");
                        box.Text=url;entered=true;
                        (window.FindFirstDescendant(cf=>cf.ByName("⌕ Pesquisar"))?.AsButton()??throw new Exception("search_action_missing")).Invoke();
                        Thread.Sleep(6000);
                        (window.FindFirstDescendant(cf=>cf.ByName("▶ Preparar próxima"))?.AsButton()??throw new Exception("prepare_action_missing")).Invoke();
                    }
                    queued=Wait(()=>Queued(id),15);
                    if(!queued){error="queue_receipt_missing";if(route=="next_tab")routeError="next_route_failed_stop_without_retry";}
                }catch(Exception ex){error=ex.GetType().Name+": "+ex.Message;if(route=="next_tab")routeError="next_route_failed_stop_without_retry";}
                Add(id,entered,queued,false,error);
            }
        }
        try{using var shot=FlaUI.Core.Capturing.Capture.Element(window);shot.ToFile(Path.Combine(output,"app.png"));}catch(Exception ex){Console.WriteLine("V294_CAPTURE "+ex.GetType().Name);}
        // Allow existing preparation queue to run; no extra direct catalogue requests.
        var until=DateTime.UtcNow.AddSeconds(170);
        while(DateTime.UtcNow<until)Thread.Sleep(1000);
        Console.WriteLine("V294_FINISHED_UI");
    }
}
