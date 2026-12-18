using System.Text.Json;
using System.Security.Cryptography;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Definitions;
internal static class V159Screen
{
    internal static void Run(Window window,string output)
    {
        Directory.CreateDirectory(output);
        var receipts=new List<object>();
        foreach(var tab in new[]{"LiveWorkspaceTab","AiWorkspaceTab"})
        {
            var item=window.FindFirstDescendant(cf=>cf.ByAutomationId(tab))??throw new Exception("missing "+tab);
            item.AsTabItem().Select();
            Thread.Sleep(1800);
            var bounds=window.BoundingRectangle;
            if(bounds.Width<320||bounds.Height<240)throw new Exception("invalid window bounds");
            string path=Path.Combine(output,tab+".png");
            using(var capture=Capture.Element(window))capture.ToFile(path);
            // Native UIA peers need not implement AutomationId or Name.
            // Preserve the actual image even when optional metadata is absent.
            var controls=new List<object>();
            string Read(Func<string> f){try{return f()??"";}catch(FlaUI.Core.Exceptions.PropertyNotSupportedException){return "";}}
            foreach(var x in window.FindAllDescendants().Take(1200))
            {
                try
                {
                    if(x.IsOffscreen)continue;
                    string name=Read(()=>x.Name);
                    if(string.IsNullOrWhiteSpace(name))continue;
                    controls.Add(new{id=Read(()=>x.AutomationId),name,kind=Read(()=>x.ControlType.ToString())});
                    if(controls.Count>=250)break;
                }catch(FlaUI.Core.Exceptions.PropertyNotSupportedException){}
            }
            receipts.Add(new{tab,path=Path.GetFileName(path),sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))),width=bounds.Width,height=bounds.Height,visibleControls=controls,realScreenshot=true,playbackVerified=false});
        }
        File.WriteAllText(Path.Combine(output,"screens.json"),JsonSerializer.Serialize(receipts));
        Console.WriteLine("V159_SCREEN captured=2 actualWindows=true playbackVerified=false");
    }
}
