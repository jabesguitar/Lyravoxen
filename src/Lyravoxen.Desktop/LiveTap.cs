using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading.Channels;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace Lyravoxen;

internal sealed class LiveTap : IDisposable
{
    static double Now => Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
    readonly object gate=new();
    readonly string video,device,dir;
    readonly Process worker;
    readonly MMDevice endpoint;
    readonly WasapiCapture tap;
    readonly Channel<string> queue=Channel.CreateBounded<string>(2);
    readonly float[] mono;
    readonly int sr,ch;
    readonly System.Threading.Timer timer;
    string session="";
    int epoch,seq,count;
    double tick,position,lastAudio,lastNotice,first;
    bool active,closed,ready;
    static string Env(string k)=>Environment.GetEnvironmentVariable("LV_"+k)??"";
    static readonly string LogPath=Path.Combine(Path.GetTempPath(),"LV219-"+Environment.ProcessId+".jsonl");
    static void Log(string line){try{lock(typeof(LiveTap)) File.AppendAllText(LogPath,line+Environment.NewLine);}catch{}}
    static void Note(string reason)=>Log(JsonSerializer.Serialize(new{reason,projectionAuthority=false}));
    internal static LiveTap? Open()
    {
        if(Env("PERMIT")!="AUTHORIZED_SOURCE")return null;
        try{return new LiveTap();}catch(Exception ex){Note("open "+ex.Message);return null;}
    }
    LiveTap()
    {
        video=Env("VIDEO");device=Env("DEVICE");dir=Env("DIR");
        if(!System.Text.RegularExpressions.Regex.IsMatch(video,@"^[A-Za-z0-9_-]{11}$") ||
           !Path.IsPathFullyQualified(dir) || !Path.IsPathFullyQualified(Env("PYTHON")))throw new ArgumentException("config");
        using var mm=new MMDeviceEnumerator();
        var flow=Env("INPUT") switch {"line"=>DataFlow.Capture,"render"=>DataFlow.Render,_=>throw new ArgumentException("input")};
        endpoint=mm.EnumerateAudioEndPoints(flow,DeviceState.Active).Single(d=>string.Equals(d.ID,device,StringComparison.OrdinalIgnoreCase));
        tap=flow==DataFlow.Render ? new WasapiLoopbackCapture(endpoint) : new WasapiCapture(endpoint);
        var f=tap.WaveFormat;
        sr=f.SampleRate;ch=f.Channels;
        if(sr is not (44100 or 48000 or 96000) || ch is <1 or >2 || f.BitsPerSample!=32 ||
           !(f.Encoding==WaveFormatEncoding.IeeeFloat || f is WaveFormatExtensible w &&
             w.SubFormat==new Guid("00000003-0000-0010-8000-00aa00389b71")))throw new InvalidDataException(f.ToString());
        mono=new float[sr/4];
        var psi=new ProcessStartInfo(Env("PYTHON")){UseShellExecute=false,CreateNoWindow=true,
            RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=dir};
        foreach(var arg in new[]{"-E","-s","-B","-u",Path.Combine(dir,"live.py"),video,Path.Combine(dir,"refs")})psi.ArgumentList.Add(arg);
        worker=new Process{StartInfo=psi};
        worker.OutputDataReceived+=(_,e)=>{
            if(e.Data is not string line)return;
            try{
                using var json=JsonDocument.Parse(line);
                var d=json.RootElement;
                lock(gate){
                    if(closed)return;
                    if(d.GetProperty("reason").GetString()=="ready")ready=true;
                    else if(!active || d.GetProperty("session").GetString()!=session ||
                        d.GetProperty("video").GetString()!=video || d.GetProperty("epoch").GetInt32()!=epoch ||
                        d.GetProperty("device").GetString()!=device || Now-tick>.55){Note("discard");return;}
                    if(!d.TryGetProperty("projectionAuthority",out var authority)||authority.ValueKind!=JsonValueKind.False)return;
                    Log(JsonSerializer.Serialize(new{received=Now,result=d}));
                }
            }catch(Exception ex){Note("invalid output "+ex.Message);}
        };
        worker.ErrorDataReceived+=(_,e)=>{if(e.Data!=null)Note(e.Data);};
        worker.Start();worker.BeginOutputReadLine();worker.BeginErrorReadLine();
        _=Task.Run(async ()=>{
            try{await foreach(var line in queue.Reader.ReadAllAsync())await worker.StandardInput.WriteLineAsync(line);}
            catch(Exception ex){Note("pipe "+ex.Message);}
        });
        tap.DataAvailable+=Audio;
        tap.RecordingStopped+=(_,e)=>{lock(gate){ready=false;Reset();}Note(e.Exception?.Message??"stopped");};
        timer=new System.Threading.Timer(_=>{
            lock(gate){
                if(closed || !active)return;
                if(Now-tick>.55){Reset();Note("stale_clock");}
                else if(Now-lastAudio>.6 && Now-lastNotice>1){lastNotice=Now;count=0;epoch++;seq=0;Note("no_packets");}
            }
        },null,100,100);
        try{tap.StartRecording();Note("capture_started "+sr+" "+ch);}
        catch{Dispose();throw;}
    }
    void Reset(){active=false;epoch++;seq=count=0;}
    internal void Stop(){lock(gate){if(active){Reset();Note("reset");}}}
    internal void Observe(string id,string sid,double seconds,int state,bool audible)
    {
        lock(gate){
            double now=Now;
            if(closed || !ready || id!=video || string.IsNullOrEmpty(sid) || state!=1 || !audible ||
               !double.IsFinite(seconds) || seconds<0){Stop();return;}
            if(active && (session!=sid || now-tick>.55 || seconds<position ||
                Math.Abs(seconds-position-(now-tick))>.32)){Reset();Note("discontinuity");}
            if(active && seconds==position)return;
            if(!active){lastAudio=now;Note("clock_armed");}
            session=sid;position=seconds;tick=now;active=true;
        }
    }
    void Audio(object? sender,WaveInEventArgs e)
    {
        lock(gate){
            double now=Now;
            if(closed || !active || now-tick>.55)return;
            if(now-lastAudio>.35){count=seq=0;epoch++;}
            lastAudio=now;
            int n=e.BytesRecorded/(4*ch);
            for(int i=0;i<n;i++){
                if(count==0)first=now-(n-i)/(double)sr;
                float v=0;
                for(int j=0;j<ch;j++)v+=BitConverter.ToSingle(e.Buffer,(i*ch+j)*4);
                mono[count++]=v/ch;
                if(count!=mono.Length)continue;
                count=0;
                var bytes=new byte[mono.Length*4];
                Buffer.BlockCopy(mono,0,bytes,0,bytes.Length);
                double pos=position+(first-tick);
                if(pos<0)continue;
                var msg=JsonSerializer.Serialize(new{video,session,epoch,device,sr,seq=seq++,pos,state=1,
                    age=now-tick,first,sent=Now,pcm=bytes});
                if(!queue.Writer.TryWrite(msg)){Reset();Note("overrun");return;}
            }
        }
    }
    public void Dispose()
    {
        lock(gate){if(closed)return;closed=true;Reset();}
        timer.Dispose();queue.Writer.TryComplete();
        try{tap.StopRecording();tap.Dispose();endpoint.Dispose();}catch{}
        try{if(!worker.HasExited)worker.Kill(true);worker.Dispose();}catch{}
    }
}
