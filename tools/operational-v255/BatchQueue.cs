using System.Text.Json;
using FlaUI.Core.AutomationElements;
internal static class BatchQueue {
    internal static void Run(Window window,string output){
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen");
        var ids=File.ReadAllLines("batch-ids.txt").Where(x=>System.Text.RegularExpressions.Regex.IsMatch(x,"^[A-Za-z0-9_-]{11}$")).Distinct().ToArray();
        if(ids.Length!=6)throw new Exception("expected six unique links");
        bool Queued(string id){
            try{
                using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"preferences.json")));
                var r=doc.RootElement;
                return (r.TryGetProperty("NextVideoUrl",out var u)&&u.ValueKind==JsonValueKind.String&&(u.GetString()??"").Contains(id,StringComparison.Ordinal))
                  ||(r.TryGetProperty("NextQueue",out var q)&&q.ValueKind==JsonValueKind.Array&&q.EnumerateArray().Any(x=>x.TryGetProperty("VideoId",out var v)&&v.GetString()==id));
            }catch(IOException){return false;}catch(JsonException){return false;}
        }
        var rows=new List<object>();
        foreach(var id in ids){
            bool queued=false;string? error=null;
            try{
                var box=window.FindFirstDescendant(cf=>cf.ByAutomationId("YoutubeUrlBox"))?.AsTextBox()??throw new Exception("URL box");
                box.Text="https://www.youtube.com/watch?v="+id;
                var add=window.FindFirstDescendant(cf=>cf.ByName("Adicionar link à fila"))?.AsButton()??throw new Exception("queue action");
                add.Invoke();
                var end=DateTime.UtcNow.AddSeconds(12);
                while(DateTime.UtcNow<end&&!(queued=Queued(id)))Thread.Sleep(400);
            }catch(Exception ex){error=ex.GetType().Name+": "+ex.Message;}
            rows.Add(new{id,queued,error,playbackVerified=false,acousticVerified=false});
            File.WriteAllText(Path.Combine(output,"batch-queue.json"),JsonSerializer.Serialize(rows));
            Console.WriteLine("V255_QUEUE "+JsonSerializer.Serialize(rows[^1]));
        }
        try{using var shot=FlaUI.Core.Capturing.Capture.Element(window);shot.ToFile(Path.Combine(output,"queue.png"));}catch(Exception ex){Console.WriteLine("V255 screenshot "+ex.GetType().Name);}
        // Let the application's existing serial preparation queue complete.
        // Do not invoke extra catalogue requests or play the player blocked in CI.
        var until=DateTime.UtcNow.AddSeconds(110);
        while(DateTime.UtcNow<until)Thread.Sleep(1000);
        Console.WriteLine("V255_FINISHED_UI");
    }
}
