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
    [STAThread] static int Main(){
        int result=1;
        var app=new Application();
        var p=new MediaElement{LoadedBehavior=MediaState.Manual,UnloadedBehavior=MediaState.Manual,Volume=.37,IsMuted=true};
        var window=new Window{Content=p,Width=80,Height=80};
        var path=Path.GetTempFileName()+".wav";
        using(var w=new BinaryWriter(File.Create(path))){
            w.Write("RIFF".ToCharArray());w.Write(320036);w.Write("WAVEfmt ".ToCharArray());w.Write(16);
            w.Write((short)1);w.Write((short)1);w.Write(16000);w.Write(32000);w.Write((short)2);w.Write((short)16);
            w.Write("data".ToCharArray());w.Write(320000);
            for(int i=0;i<160000;i++)w.Write((short)(1800*Math.Sin(i*.1)));
        }
        var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(15)};
        timer.Tick+=(_,_)=>{Console.WriteLine("WPF_TIMEOUT");app.Shutdown();};
        p.MediaFailed+=(_,e)=>{Console.WriteLine("WPF_FAILED "+e.ErrorException);app.Shutdown();};
        p.MediaOpened+=async (_,_)=>{
            try{
                double t=(await Handoff390.Seek(p,4,()=>true))??-1;
                await Task.Delay(350);
                double end=p.Position.TotalSeconds;
                Console.WriteLine($"WPF_POSITION target=4 measured={t} next={end} vol={p.Volume} mute={p.IsMuted}");
                Check(Math.Abs(t-4)<1.25 && end>t+.05 && p.IsMuted && Math.Abs(p.Volume-.37)<.01,"decoder");
                Check(await Handoff390.Seek(p,0,()=>false)==null,"cancel");
                result=0;
            }catch(Exception ex){Console.WriteLine(ex);}
            finally{app.Shutdown();}
        };
        foreach(bool mute in new[]{true,false}){
            var g=new Handoff390();
            bool Test(double a,double b,bool current=true,string id="abc",double vol=37,bool? m=null)=>
                g.Accept(current,"abc",id,1,a,b,.37,mute,vol,m??mute);
            Check(!Test(4,4)&&!Test(4.25,4)&&!Test(4.5,4.5,false)&&!Test(5,5,true,"other")&&
                !Test(6,6,true,"abc",0)&&!Test(7,7,true,"abc",37,!mute)&&!Test(8,0)&&
                !Test(8.25,8.27)&&Test(8.5,8.52),"handoff");
        }
        Console.WriteLine("GATE390 passed moving/frozen/cancel/id/volume/mute/zero");
        window.Show();timer.Start();p.Source=new Uri(path);p.Play();app.Run();return result;
    }
}
