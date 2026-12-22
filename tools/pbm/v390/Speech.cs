using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Whisper.net;
using Whisper.net.LibraryLoader;
using NAudio.Wave;
using(var reader=new MediaFoundationReader(Path.GetFullPath(args[0]))){
    reader.CurrentTime=TimeSpan.FromSeconds(3);
    var buf=new byte[reader.WaveFormat.AverageBytesPerSecond];
    int bytes=reader.Read(buf,0,buf.Length);
    var t=reader.CurrentTime.TotalSeconds;
    Console.WriteLine($"MF390 time={t} bytes={bytes}");
    if(t<3.8||t>4.2||bytes==0||buf.All(x=>x==0))return 2;
}
RuntimeOptions.RuntimeLibraryOrder=new List<RuntimeLibrary>{RuntimeLibrary.CpuNoAvx};
using var factory=WhisperFactory.FromPath(args[1]);
using var proc=factory.CreateBuilder().WithLanguage("pt").WithTokenTimestamps().Build();
using var audio=File.OpenRead(args[0]);
string text="";
int words=0;
await foreach(var s in proc.ProcessAsync(audio)){
    text+=" "+s.Text;
    if(s.Tokens!=null)words+=s.Tokens.Count(w=>w.End>w.Start);
}
var matched=new[]{"hoje","casa","janela","cidade","dia","amigos","viagem","estrada","espera"}.Count(x=>text.Contains(x,StringComparison.OrdinalIgnoreCase));
Console.WriteLine($"ASR390 {RuntimeOptions.LoadedLibrary} tokens={words} hits={matched} synthetic={text}");
return RuntimeOptions.LoadedLibrary==RuntimeLibrary.CpuNoAvx && words>=4 && matched>=3?0:3;
