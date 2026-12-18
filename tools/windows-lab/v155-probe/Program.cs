using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using NAudio.CoreAudioApi;
using NAudio.Wave;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        string output=Path.GetFullPath(args[0]); Directory.CreateDirectory(output);
        string wave=Path.Combine(output,"probe.wav");
        const int rate=22050, count=rate*6;
        using(var f=new BinaryWriter(File.Create(wave)))
        {
            void Four(string s)=>f.Write(System.Text.Encoding.ASCII.GetBytes(s));
            Four("RIFF");f.Write(36+2*count);Four("WAVE");Four("fmt ");f.Write(16);
            f.Write((short)1);f.Write((short)1);f.Write(rate);f.Write(rate*2);f.Write((short)2);f.Write((short)16);
            Four("data");f.Write(count*2);
            for(int i=0;i<count;i++)f.Write((short)(5000*Math.Sin(2*Math.PI*440*i/rate)));
        }
        int endpoints=-1;string? endpointError=null,loopbackError=null,mediaError=null;
        long captured=0;WasapiLoopbackCapture? capture=null;
        try
        {
            using var devices=new MMDeviceEnumerator();
            endpoints=devices.EnumerateAudioEndPoints(DataFlow.Render,DeviceState.Active).Count;
            if(endpoints>0){capture=new WasapiLoopbackCapture();capture.DataAvailable+=(_,e)=>Interlocked.Add(ref captured,e.BytesRecorded);capture.RecordingStopped+=(_,e)=>{if(e.Exception!=null)loopbackError=e.Exception.GetType().Name;};capture.StartRecording();}
        }catch(Exception ex){endpointError=ex.GetType().Name;}
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        var media=new MediaElement{LoadedBehavior=MediaState.Manual,UnloadedBehavior=MediaState.Manual,Volume=.3};
        var window=new Window{Title="V155 isolated media capability",Width=360,Height=180,Content=media};
        bool opened=false,ended=false;double maxPosition=0;
        var clock=System.Diagnostics.Stopwatch.StartNew();
        var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(100)};
        media.MediaOpened+=(_,_)=>{opened=true;media.Play();};
        media.MediaEnded+=(_,_)=>{ended=true;};
        media.MediaFailed+=(_,e)=>{mediaError=e.ErrorException?.GetType().Name+":"+e.ErrorException?.HResult;};
        window.Loaded+=(_,_)=>{media.Source=new Uri(wave);timer.Start();};
        timer.Tick+=(_,_)=>{
            maxPosition=Math.Max(maxPosition,media.Position.TotalSeconds);
            if(maxPosition>=2||clock.Elapsed.TotalSeconds>=14||mediaError!=null){timer.Stop();media.Stop();app.Shutdown();}
        };
        app.Run(window);
        try{capture?.StopRecording();capture?.Dispose();}catch(Exception ex){loopbackError=ex.GetType().Name;}
        bool ready=opened&&maxPosition>=2&&mediaError==null;
        var result=new{opened,ended,maxPosition,mediaError,activeRenderEndpoints=endpoints,endpointError,loopbackBytes=Interlocked.Read(ref captured),loopbackError,ready,synthetic=true,loopbackIsProbeOnly=true};
        var json=JsonSerializer.Serialize(result);File.WriteAllText(Path.Combine(output,"capability.json"),json);Console.WriteLine("V155_CAPABILITY "+json);
        File.Delete(wave);return ready?0:1;
    }
}
