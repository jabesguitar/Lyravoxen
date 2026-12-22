"""Windows only. Exercise real callback + pipe, substituting PCM for the hardware."""
import os,tempfile,subprocess,sys
from pathlib import Path
import field
from field import signal,bind
here=Path(__file__).resolve().parent
with tempfile.TemporaryDirectory() as folder:
    t=Path(folder)
    for f in here.glob('*.py'):(t/f.name).write_bytes(f.read_bytes())
    field.here=t
    bind('TestTone001',None)
    (t/'samples.bin').write_bytes(b''.join(x.tobytes() for x in signal()))
    src=(here/'LiveTap.cs').read_text()
    i=src.index('        using var mm=')
    j=src.index('        mono=new',i)
    src=src[:i]+'        sr=48000;ch=1;tap=null!;endpoint=null!;\n'+src[j:]
    src=src[:src.index('        tap.DataAvailable')]+src[src.index('        timer=new'):]
    src=src.replace('tap.StartRecording();','').replace('void Audio(','internal void Audio(')
    # Test-only visibility: fail quickly on worker exit, without changing shipped LiveTap.
    anchor='    void Reset(){active=false;epoch++;seq=count=0;}'
    assert src.count(anchor)==1, 'LiveTap probe anchor'
    src=src.replace(anchor,'    internal bool ProbeWorkerExited => worker.HasExited;\n'+anchor)
    (t/'Tap.cs').write_text(src)
    (t/'Probe.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
<OutputType>Exe</OutputType><TargetFramework>net8.0-windows</TargetFramework>
<ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup>
<ItemGroup><PackageReference Include="NAudio" Version="2.2.1"/></ItemGroup></Project>''')
    (t/'Program.cs').write_text('''using Lyravoxen;
using NAudio.Wave;
using System.Diagnostics;
using System.Text.Json;
var log=Path.Combine(Path.GetTempPath(),"LV219-"+Environment.ProcessId+".jsonl");
if(File.Exists(log)) File.Delete(log);
using var tap=LiveTap.Open()??throw new Exception("open");
string[] Logs()=>File.Exists(log)?File.ReadAllLines(log):Array.Empty<string>();
bool IsReady()
{
    try{
        foreach(var line in Logs()){
            try{
                using var doc=JsonDocument.Parse(line);
                var row=doc.RootElement;
                if(row.TryGetProperty("result",out var r) &&
                    r.TryGetProperty("reason",out var reason) && reason.GetString()=="ready" &&
                    r.TryGetProperty("projectionAuthority",out var authority) &&
                    authority.ValueKind==JsonValueKind.False)return true;
            }catch(JsonException){} // concurrent append may leave an incomplete final row
        }
    }catch(IOException){} // retry only the log read, never fabricate readiness
    return false;
}
var startup=Stopwatch.StartNew();
bool ready=SpinWait.SpinUntil(()=>IsReady()||tap.ProbeWorkerExited,45000) && IsReady();
Console.WriteLine($"V430_BRIDGE_READY ready={ready} elapsedMs={startup.ElapsedMilliseconds} workerExited={tap.ProbeWorkerExited}");
if(!ready)throw new Exception("Live219 readiness: "+string.Join(" ",Logs()));
var data=File.ReadAllBytes("samples.bin");
var clock=Stopwatch.StartNew();
for(int i=0;i<240;i++){
    tap.Observe("TestTone001","mock",i*.05,1,true);
    while(clock.Elapsed.TotalSeconds<(i+1)*.05)Thread.Sleep(1);
    tap.Audio(null,new WaveInEventArgs(data[(i*9600)..((i+1)*9600)],9600));
}
Thread.Sleep(200);
tap.Stop();
int n=Logs().Length;
tap.Audio(null,new WaveInEventArgs(data[..48000],48000));
Thread.Sleep(100);
var rows=Logs();
int candidates=rows.Count(l=>{using var j=JsonDocument.Parse(l);return j.RootElement.TryGetProperty("result",out var r)&&r.GetProperty("reason").GetString()=="candidate";});
var reasons=rows.Select(l=>{using var j=JsonDocument.Parse(l);var r=j.RootElement;return r.TryGetProperty("result",out var v)?v.GetProperty("reason").GetString():r.GetProperty("reason").GetString();}).GroupBy(x=>x).ToDictionary(g=>g.Key??"unknown",g=>g.Count());
Console.WriteLine("V265_CALLBACK_REASONS "+JsonSerializer.Serialize(reasons));
Console.WriteLine($"CSharp synthetic callback candidates={candidates} afterStop={rows.Length-n}");
if(candidates<5 || rows.Length!=n || rows.Any(l=>l.Contains("pcm")))throw new Exception("bridge");
''')
    env=dict(os.environ,LV_PERMIT='AUTHORIZED_SOURCE',LV_DIR=str(t),LV_VIDEO='TestTone001',
             LV_PYTHON=sys.executable,LV_DEVICE='mock')
    subprocess.run(['dotnet','run','-c','Release'],env=env,cwd=t,check=True)
