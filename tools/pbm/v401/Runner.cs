using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Lyravoxen;
class Runner{
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);}
    [STAThread] static int Main(string[] args){
        var app=new Application();
        var path=Path.GetFullPath(args[0]);
        var p=new MediaElement{LoadedBehavior=MediaState.Manual,UnloadedBehavior=MediaState.Manual,Volume=.37,IsMuted=true};
        var win=new Window{Content=p,Width=90,Height=90};
        int code=1;
        win.Loaded+=async (_,_)=>{
            try{
                var opened=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                p.MediaOpened+=(_,_)=>opened.TrySetResult(true);
                var timer=Stopwatch.StartNew();
                p.Source=new Uri(path);p.Pause();
                await opened.Task.WaitAsync(TimeSpan.FromSeconds(6));
                var duration=p.NaturalDuration.TimeSpan.TotalSeconds;
                var cold=timer.Elapsed.TotalMilliseconds;
                var first=await Handoff390.Seek(p,4,()=>true);
                Check(first.HasValue,"cold seek");
                Console.WriteLine($"COLD402 open={cold} confirmed={timer.Elapsed.TotalMilliseconds}");
                p.Close();p.Source=null;
                var rejected=new Standby402(p,"old",path);
                Check(!await rejected.Prepare(duration+10,CancellationToken.None) && p.Source==null,"mismatch");
                var cts=new CancellationTokenSource();
                var obsolete=new Standby402(p,"old",path);
                var preparing=obsolete.Prepare(duration,cts.Token);
                cts.Cancel();obsolete.Cancel();
                Check(!await preparing && !obsolete.Take("new",path),"cancel");
                File.WriteAllText("invalid.mp4","not media");
                Check(!await new Standby402(p,"bad","invalid.mp4").Prepare(duration,CancellationToken.None) && p.Source==null,"bad media");
                var item=new Standby402(p,"session",path);
                timer.Restart();
                Check(await item.Prepare(duration,CancellationToken.None),"prepare");
                var prep=timer.Elapsed.TotalMilliseconds;
                double initial=p.Position.TotalSeconds;await Task.Delay(300);
                Check(p.IsMuted && Math.Abs(initial-p.Position.TotalSeconds)<.01 && Math.Abs(p.Volume-.37)<.001,"silent");
                Check(!item.Take("wrong",path) && !item.Take("session","invalid.mp4"),"identity");
                timer.Restart();
                Check(item.Take("session",path) && !item.Take("session",path),"one transfer");
                var warm=await Handoff390.Seek(p,4,()=>true);
                Check(warm.HasValue && p.IsMuted,"seek");
                Console.WriteLine($"STANDBY402 prep={prep} confirmed={timer.Elapsed.TotalMilliseconds} position={warm} badMedia=true cancel=true wrongSession=true mute={p.IsMuted} volume={p.Volume}");
                p.Close();code=0;
            }catch(Exception ex){Console.WriteLine(ex);}finally{app.Shutdown();}
        };
        win.Show();app.Run();return code;
    }
}