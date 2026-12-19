using System.Diagnostics;
using System.Text.Json;
using NAudio.CoreAudioApi;
using NAudio.Wave;

// Two permitted calibration frequencies, no external media or capture.
if(args.Length!=2||!int.TryParse(args[0],out int hz)||(hz!=440&&hz!=1000)||!Path.IsPathFullyQualified(args[1]))return 2;
string ready=args[1];
void Log(string status,object details)=>Console.WriteLine(JsonSerializer.Serialize(new{status,hz,details}));
try{
    using var enumerator=new MMDeviceEnumerator();
    int active=enumerator.EnumerateAudioEndPoints(DataFlow.Render,DeviceState.Active).Count;
    Log("endpoints",new{active});
    if(active==0)return 3;
    using var device=enumerator.GetDefaultAudioEndpoint(DataFlow.Render,Role.Multimedia);
    var mix=device.AudioClient.MixFormat;
    Log("mix",new{rate=mix.SampleRate,channels=mix.Channels,bits=mix.BitsPerSample});
    if(mix.SampleRate<8000||mix.SampleRate>192000||mix.Channels<1||mix.Channels>8)return 4;
    var tone=new OriginalTone(hz,mix.SampleRate,mix.Channels);
    using var output=new WasapiOut(device,AudioClientShareMode.Shared,false,100);
    Exception? stopped=null;
    output.PlaybackStopped+=(_,e)=>{if(e.Exception!=null)Interlocked.Exchange(ref stopped,e.Exception);};
    output.Init(tone);
    output.Play();
    var sw=Stopwatch.StartNew();
    while(sw.Elapsed.TotalSeconds<7&&tone.Frames<mix.SampleRate/4&&output.PlaybackState==PlaybackState.Playing)
        Thread.Sleep(100);
    if(tone.Frames<mix.SampleRate/4||output.PlaybackState!=PlaybackState.Playing||stopped!=null){
        Log("not_playing",new{frames=tone.Frames,state=output.PlaybackState.ToString(),error=stopped?.GetType().Name});return 5;
    }
    File.WriteAllText(ready,JsonSerializer.Serialize(new{hz,frames=tone.Frames,rate=mix.SampleRate,channels=mix.Channels}));
    Log("ready",new{frames=tone.Frames});
    long last=tone.Frames;
    for(int i=0;i<60;i++){
        Thread.Sleep(1000);
        long now=tone.Frames;
        if(stopped!=null||output.PlaybackState!=PlaybackState.Playing||now<=last){
            Log("interrupted",new{frames=now,state=output.PlaybackState.ToString(),error=stopped?.GetType().Name});return 6;
        }
        last=now;
        Log("running",new{seconds=i+1,frames=now});
    }
    output.Stop();
    return 0;
}catch(Exception e){Log("error",new{type=e.GetType().Name,hresult=e.HResult.ToString("X8")});return 7;}

sealed class OriginalTone:IWaveProvider
{
    readonly int hz,rate,channels;
    long frames;
    public long Frames=>Interlocked.Read(ref frames);
    public WaveFormat WaveFormat{get;}
    public OriginalTone(int frequency,int sampleRate,int channelCount){
        hz=frequency;rate=sampleRate;channels=channelCount;
        WaveFormat=WaveFormat.CreateIeeeFloatWaveFormat(rate,channels);
    }
    public int Read(byte[] buffer,int offset,int count){
        int n=count/(channels*4);
        long start=Frames;
        for(int i=0;i<n;i++){
            float v=(float)(.07*Math.Sin(2*Math.PI*hz*((start+i)%rate)/rate));
            for(int c=0;c<channels;c++)BitConverter.TryWriteBytes(buffer.AsSpan(offset+(i*channels+c)*4,4),v);
        }
        Interlocked.Add(ref frames,n);
        return n*channels*4;
    }
}
