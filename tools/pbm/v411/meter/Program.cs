using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using NAudio.Wave;

// Only short-window levels, never waveforms, track names, keystroke logs or microphone input.
sealed class Levels(int rate,int channels,Action<long,double> emit)
{
    int n;
    double sum;
    long frames;
    public void Add(ReadOnlySpan<float> samples){
        foreach(float value in samples){
            sum+=(double)value*value;
            if(++n==(rate/100)*channels){
                frames+=n/channels;
                emit(frames,10*Math.Log10(Math.Max(1e-12,sum/n)));
                n=0;
                sum=0;
            }
        }
    }
}
static class Program
{
    [DllImport("user32.dll",SetLastError=true)]
    static extern IntPtr SendMessageTimeout(IntPtr hwnd,uint msg,UIntPtr w,IntPtr l,uint flags,uint ms,out UIntPtr result);
    static int Main(string[] args){
        CultureInfo.DefaultThreadCurrentCulture=CultureInfo.InvariantCulture;
        if(args.SequenceEqual(new[]{"--check"})){
            var values=new List<double>();
            var level=new Levels(48000,2,(_,db)=>values.Add(db));
            level.Add(new float[321]);level.Add(new float[639]);
            level.Add(Enumerable.Repeat(.5f,960).ToArray());
            Console.WriteLine("LEVEL411 "+string.Join(",",values));
            return values.Count==2 && values[0]==-120 && Math.Abs(values[1]+6.0206)<.001?0:1;
        }
        try{return Run();}catch(Exception ex){Console.WriteLine("Medidor encerrado: "+ex.Message);Console.ReadLine();return 1;}
    }
    static int Run(){
        var apps=Process.GetProcessesByName("Lyravoxen").Where(p=>p.MainWindowHandle!=IntPtr.Zero).ToArray();
        if(apps.Length!=1)throw new Exception("Abra uma unica janela do Lyravoxen de teste.");
        using var app=apps[0];
        Console.WriteLine("Saida padrao de todo o Windows. Feche outros sons. Somente niveis e desempenho. Nenhum audio salvo.");
        Console.WriteLine("Enter inicia. Com esta janela em foco use P perda, R retorno, M mudo, T troca, F fim.");
        if(Console.ReadKey(true).Key!=ConsoleKey.Enter)return 0;
        using var capture=new WasapiLoopbackCapture();
        var fmt=capture.WaveFormat;
        if(fmt.Encoding!=WaveFormatEncoding.IeeeFloat || fmt.BitsPerSample!=32 || fmt.SampleRate%100!=0)
            throw new Exception("Formato de saida incompativel. Use 44,1 ou 48 kHz em ponto flutuante.");
        var name=Path.Combine(AppContext.BaseDirectory,"campo-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".csv");
        using var file=new StreamWriter(new FileStream(name,FileMode.CreateNew,FileAccess.Write,FileShare.Read));
        var sync=new object();
        var watch=Stopwatch.StartNew();
        file.WriteLine("ms,evento,frames,dbfs,cpu_acumulada_ms,memoria_bytes,resposta_ms");
        void Write(string data){lock(sync)file.WriteLine(watch.ElapsedMilliseconds+","+data);}
        Write($"taxa_{fmt.SampleRate}_canais_{fmt.Channels},,,,,");
        var levels=new Levels(fmt.SampleRate,fmt.Channels,(f,db)=>Write($"nivel,{f},{db:F2},,,"));
        using var stopped=new ManualResetEventSlim();
        long packets=0;
        Exception? failure=null;
        capture.DataAvailable+=(_,e)=>{
            try{Interlocked.Increment(ref packets);levels.Add(MemoryMarshal.Cast<byte,float>(e.Buffer.AsSpan(0,e.BytesRecorded)));}
            catch(Exception ex){Interlocked.CompareExchange(ref failure,ex,null);}
        };
        capture.RecordingStopped+=(_,e)=>{if(e.Exception!=null)Interlocked.CompareExchange(ref failure,e.Exception,null);stopped.Set();};
        capture.StartRecording();
        Console.WriteLine(name);
        try{
            while(!app.HasExited && !stopped.IsSet && failure==null && watch.Elapsed.TotalMinutes<30){
                if(Console.KeyAvailable){
                    var key=Console.ReadKey(true).Key;
                    if(key==ConsoleKey.F)break;
                    if(key is ConsoleKey.P or ConsoleKey.R or ConsoleKey.M or ConsoleKey.T){Write(key+",,,,,");Console.WriteLine(key);}
                }
                app.Refresh();
                var h=app.MainWindowHandle;
                var time=Stopwatch.StartNew();
                bool ok=h!=IntPtr.Zero && SendMessageTimeout(h,0,UIntPtr.Zero,IntPtr.Zero,2,150,out _)!=IntPtr.Zero;
                long response=ok?time.ElapsedMilliseconds:-1;
                Write($"app,,,{app.TotalProcessorTime.TotalMilliseconds:F0},{app.WorkingSet64},{response}");
                lock(sync)file.Flush();
                Thread.Sleep(200);
            }
        }finally{
            capture.StopRecording();
            stopped.Wait(3000);
        }
        if(failure!=null)throw failure;
        if(Interlocked.Read(ref packets)==0)Write("sem_amostras,,,,,");
        Write("fim,,,,,");
        return 0;
    }
}
