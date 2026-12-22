using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Whisper.net;
using Whisper.net.LibraryLoader;
using NAudio.Wave;
using System.Text;
using System.Text.Json;
if(args.Length==2)using(var reader=new MediaFoundationReader(Path.GetFullPath(args[0]))){
    reader.CurrentTime=TimeSpan.FromSeconds(3);
    var buf=new byte[reader.WaveFormat.AverageBytesPerSecond];
    int bytes=reader.Read(buf,0,buf.Length);
    var t=reader.CurrentTime.TotalSeconds;
    Console.WriteLine($"MF390 time={t} bytes={bytes}");
    if(t<3.8||t>4.2||bytes==0||buf.All(x=>x==0))return 2;
}
RuntimeOptions.RuntimeLibraryOrder=new List<RuntimeLibrary>{RuntimeLibrary.CpuNoAvx};
var preload434=Lyravoxen.Services.WhisperPreload434.Prepare(AppContext.BaseDirectory);
Console.WriteLine("PRELOAD434 "+preload434);
using var factory=WhisperFactory.FromPath(args[1]);
using var proc=factory.CreateBuilder().WithLanguage("pt").WithTokenTimestamps().Build();
using var audio=File.OpenRead(args[0]);
var rows=new List<object>();
string text="";
int words=0;
await foreach(var s in proc.ProcessAsync(audio)){
    text+=" "+s.Text;
    if(s.Tokens==null)continue;
    words+=s.Tokens.Count(w=>w.End>w.Start);
    var part=new StringBuilder();
    double start=0,end=0;
    void Flush(){
        if(part.Length>0 && end>start)rows.Add(new{start,end,text=part.ToString()});
        part.Clear();
    }
    foreach(var w in s.Tokens){
        var token=w.Text??"";
        if(token.Length==0||token.StartsWith("<|"))continue;
        if(char.IsWhiteSpace(token[0]))Flush();
        if(string.IsNullOrWhiteSpace(token)||w.Start<0||w.End<=w.Start)continue;
        if(part.Length==0)start=w.Start/100d;
        end=w.End/100d;
        part.Append(token.Trim());
    }
    Flush();
}
if(args.Length>2){
    File.WriteAllText(args[2],JsonSerializer.Serialize(rows));
    Console.WriteLine($"CHOIR390 runtime={RuntimeOptions.LoadedLibrary} words={rows.Count}");
    return rows.Count>=6?0:4;
}
var matched=new[]{"hoje","casa","janela","cidade","dia","amigos","viagem","estrada","espera"}.Count(x=>text.Contains(x,StringComparison.OrdinalIgnoreCase));
Console.WriteLine($"ASR390 {RuntimeOptions.LoadedLibrary} tokens={words} hits={matched} synthetic={text}");
return RuntimeOptions.LoadedLibrary==RuntimeLibrary.CpuNoAvx && words>=4 && matched>=3?0:3;
