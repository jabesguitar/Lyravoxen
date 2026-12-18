using System.Text.Json;
using FlaUI.Core.AutomationElements;
internal static class V147Incident
{
    static void Check(bool ok,string what){if(!ok)throw new InvalidOperationException(what);}
    internal static void Incident(Window w,string output)
    {
        const string id="M0phH2a8iFw";
        var root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen");
        string file=Path.Combine(root,"recording-lyrics-holds.json");
        AutomationElement Find(string name)=>w.FindFirstDescendant(c=>c.ByAutomationId(name))??throw new Exception("missing "+name);
        var ready=DateTime.UtcNow.AddSeconds(50);
        while(!File.Exists(Path.Combine(output,"player-ready.txt"))&&DateTime.UtcNow<ready)Thread.Sleep(250);
        bool webviewReady=File.Exists(Path.Combine(output,"player-ready.txt"));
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
        Console.WriteLine("V147_INCIDENT "+JsonSerializer.Serialize(result));
        Check(result.passed,"incident quarantine not proven in native UI");
    }
}
