using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Text.RegularExpressions;
using Lyravoxen;
using Lyravoxen.Models;
using NAudio.Wave;
class Replay
{
    static void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);}
    [STAThread] static void Main(string[] args){
        var wav="fixture/choir.wav";
        var lines=JsonSerializer.Deserialize<string[]>(File.ReadAllText("fixture/plain.json"));
        var input=JsonDocument.Parse(File.ReadAllText(args[0])).RootElement;
        var sha=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(wav))).ToLowerInvariant();
        Check(input.GetProperty("wavSha256").GetString()==sha,"wrong recording");
        var cues=input.GetProperty("starts").EnumerateArray().Select((s,i)=>new LyricCue{
            Seconds=s.GetDouble(),Text=lines[i],IsManual=true,SourceLineIndex=i}).ToList();
        Check(cues.Count==52 && cues.Count==lines.Length,"structure");
        Directory.CreateDirectory("evidence");
        var file="evidence/aural-manual.json";
        File.WriteAllText(file,JsonSerializer.Serialize(cues));
        cues=CueTimeline.Normalize(JsonSerializer.Deserialize<List<LyricCue>>(File.ReadAllText(file)));
        var window=new ProjectionWindow();
        window.SetMaxLines(4);
        window.Show();
        var display=(TextBlock)window.FindName("LyricDisplay");
        using var stream=new MediaFoundationReader(Path.GetFullPath(wav));
        byte[] buf=new byte[stream.WaveFormat.AverageBytesPerSecond/50];
        int prior=-1,total=0;
        double max=0;
        var receipt=new List<object>();
        string Clean(string text)=>Regex.Replace(text,@"\s+"," ").Trim();
        while(stream.Read(buf,0,buf.Length)>0){
            double time=stream.CurrentTime.TotalSeconds;
            if(time>=input.GetProperty("lastVocalEnd").GetDouble()){
                window.ShowLyric("");Check(display.Text.Length==0,"end");break;
            }
            var index=CueTimeline.FindActiveIndex(cues,time,1d);
            if(index==prior)continue;
            Check(index==prior+1,"skip");
            var text=CueTimeline.BuildAutomaticProjectionBlock(cues,index,1);
            window.ShowLyric(text);window.UpdateLayout();
            Check(Clean(display.Text)==Clean(lines[index]),"projection "+index);
            var bmp=new RenderTargetBitmap(1280,720,96,96,PixelFormats.Pbgra32);
            bmp.Render(display);
            byte[] pixels=new byte[1280*720*4];
            bmp.CopyPixels(pixels,1280*4,0);
            Check(pixels.Any(x=>x>160),"empty frame");
            var diff=Math.Abs(time+1-cues[index].Seconds);
            max=Math.Max(max,diff);
            receipt.Add(new{index,time,delta=diff,pixels=Convert.ToHexString(SHA256.HashData(pixels))});
            prior=index;total++;
        }
        window.Close();
        Console.WriteLine($"REPLAY390 manual={total} output=WPF decodedClock=true maxSchedulerDelta={max} realtime=false speakers=false");
        File.WriteAllText("evidence/replay390.json",JsonSerializer.Serialize(new{sha,total,max,manual=true,receipt}));
        Check(total==52&&max<.08,"clock");
    }
}
