using System.IO;
using System.Text.Json;
namespace Lyravoxen;
public partial class MainWindow
{
    private void V147Stage(string stage, string? marker=null, Exception? error=null)
    {
        if(string.IsNullOrWhiteSpace(_youTubeLabDirectory)) return;
        try
        {
            Directory.CreateDirectory(_youTubeLabDirectory);
            var row=new {utc=DateTime.UtcNow,stage,errorType=error?.GetType().FullName,hresult=error?.HResult};
            File.AppendAllText(Path.Combine(_youTubeLabDirectory,"startup-stages.jsonl"),JsonSerializer.Serialize(row)+Environment.NewLine);
            if(marker is not null)File.WriteAllText(Path.Combine(_youTubeLabDirectory,marker),"ready");
        }
        catch { }
    }
}
