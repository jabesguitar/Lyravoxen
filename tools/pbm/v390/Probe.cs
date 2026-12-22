using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Threading.Tasks;
using Lyravoxen;
class Probe
{
    static void Check(bool ok,string label){if(!ok)throw new Exception(label);}
    [STAThread] static int Main(string[] args){
        int result=1;
        var app=new Application();
        var p=new MediaElement{LoadedBehavior=MediaState.Manual,UnloadedBehavior=MediaState.Manual,Volume=.37,IsMuted=true};
        var window=new Window{Content=p,Width=80,Height=80};
        var path=Path.GetFullPath(args[0]);
        var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(15)};
        timer.Tick+=(_,_)=>{Console.WriteLine("WPF_TIMEOUT");app.Shutdown();};
        p.MediaFailed+=(_,e)=>{Console.WriteLine("WPF_FAILED "+e.ErrorException);app.Shutdown();};
        p.MediaOpened+=async (_,_)=>{
            try{
                var stalled=new TaskCompletionSource<bool>();
                var watch=System.Diagnostics.Stopwatch.StartNew();
                try{await Handoff390.PauseBridge(stalled.Task);throw new Exception("missing timeout");}
                catch(TimeoutException){Console.WriteLine($"BRIDGE392 stalledMs={watch.ElapsedMilliseconds}");}
                await Handoff390.PauseBridge(Task.CompletedTask);
                var delayed396=new TaskCompletionSource<bool>();
                watch.Restart();
                var release396=Handoff390.Quiet396(()=>true,()=>delayed396.Task,e=>Console.WriteLine(e.Message));
                Check(release396.IsCompletedSuccessfully && !delayed396.Task.IsCompleted,"mute handoff");
                Console.WriteLine($"QUIET396 releaseMs={watch.Elapsed.TotalMilliseconds} jsPending={!delayed396.Task.IsCompleted}");
                delayed396.SetResult(true);
                var pending396=new TaskCompletionSource<bool>();
                var fallback396=Handoff390.Quiet396(()=>false,()=>pending396.Task,e=>Console.WriteLine(e.Message));
                Check(!fallback396.IsCompleted,"unconfirmed mute must wait");
                pending396.SetResult(true);await fallback396;
                double t=(await Handoff390.Seek(p,4,()=>true,(first,done)=>
                    Console.WriteLine($"SEEK392 firstMs={first} confirmedMs={done} observationMs={done-first}")))??-1;
                await Task.Delay(350);
                double end=p.Position.TotalSeconds;
                Console.WriteLine($"WPF_POSITION target=4 measured={t} next={end} vol={p.Volume} mute={p.IsMuted}");
                Check(Math.Abs(t-4)<1.25 && end>t+.05 && p.IsMuted && Math.Abs(p.Volume-.37)<.01,"decoder");
                Check(await Handoff390.Seek(p,0,()=>false)==null,"cancel");
                // Two WPF clocks on the same fixture. No network, WebView or audio endpoint.
                var returned=new MediaElement{LoadedBehavior=MediaState.Manual,UnloadedBehavior=MediaState.Manual,
                    Volume=p.Volume,IsMuted=p.IsMuted};
                var ready=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                returned.MediaOpened+=(_,_)=>ready.TrySetResult(true);
                returned.MediaFailed+=(_,err)=>ready.TrySetException(err.ErrorException);
                var other=new Window{Content=returned,Width=80,Height=80};
                other.Show();
                var reconnect=System.Diagnostics.Stopwatch.StartNew();
                returned.Source=new Uri(path);
                returned.Play();
                await ready.Task.WaitAsync(TimeSpan.FromSeconds(4));
                double before=p.Position.TotalSeconds;
                var synced=await Handoff390.Seek(returned,before,()=>true);
                Check(synced.HasValue,"second decoder");
                var gate=new Handoff390();
                bool accepted=false;
                double local=0,remote=0;
                for(int i=0;i<8 && !accepted;i++){
                    await Task.Delay(100);
                    local=p.Position.TotalSeconds;
                    remote=returned.Position.TotalSeconds;
                    accepted=gate.Accept(true,"fixture","fixture",1,local,remote,p.Volume,p.IsMuted,
                        returned.Volume*100,returned.IsMuted);
                }
                Check(accepted && local>before && returned.IsMuted && Math.Abs(returned.Volume-.37)<.01,"return");
                p.Pause();
                await Task.Delay(200);
                double progressed=returned.Position.TotalSeconds;
                Check(progressed>remote+.04,"return clock");
                Console.WriteLine($"CYCLE392 elapsedMs={reconnect.ElapsedMilliseconds} local={local} remote={remote} deltaMs={1000*(remote-local)} next={progressed} volume={returned.Volume} mute={returned.IsMuted} network=false speakers=false");
                returned.Stop();
                other.Close();
                result=0;
            }catch(Exception ex){Console.WriteLine(ex);}
            finally{app.Shutdown();}
        };
        Check(Handoff390.TransientReset(45,0,3,true) && !Handoff390.TransientReset(45,0,1,true) && !Handoff390.TransientReset(45,0,2,false),"buffer reset vs replay");
        foreach(bool mute in new[]{true,false}){
            var g=new Handoff390();
            bool Test(double a,double b,bool current=true,string id="abc",double vol=37,bool? m=null)=>
                g.Accept(current,"abc",id,1,a,b,.37,mute,vol,m??mute);
            Check(!Test(4,4)&&!Test(4.25,4)&&!Test(4.5,4.5,false)&&!Test(5,5,true,"other")&&
                !Test(6,6,true,"abc",0)&&!Test(7,7,true,"abc",37,!mute)&&!Test(8,0)&&
                !Test(8.25,8.27)&&Test(8.5,8.52),"handoff");
        }
        Check(Handoff390.MovingSeek(4,4.10,4.26),"seek moving");
        Check(!Handoff390.MovingSeek(4,4,4),"seek frozen");
        Check(!Handoff390.MovingSeek(4,4.3,4.1),"seek backwards");
        Check(!Handoff390.MovingSeek(4,0,0.16),"seek zero reset");
        Check(!Handoff390.MovingSeek(4,4.1,5.3),"seek jump");
        Check(!Handoff390.MovingSeek(4,double.NaN,4.2),"seek nonfinite");
        Check(!Handoff390.MovingSeek(.5,0,0),"seek near zero frozen");
        Console.WriteLine("GATE391 seek progression 7/7");
        Console.WriteLine("GATE390 passed moving/frozen/cancel/id/volume/mute/zero");
        window.Show();timer.Start();p.Source=new Uri(path);p.Play();app.Run();return result;
    }
}
