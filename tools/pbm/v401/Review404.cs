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
        var watch=System.Diagnostics.Stopwatch.StartNew();bool extra=args.Length==2 && args[1]=="independent";
        var wav=extra?"fixture/song393.mp3":"fixture/instrumental.wav";
        var plain=extra?"fixture/plain393.json":"fixture/instrumental-text.json";
        var lines=JsonSerializer.Deserialize<string[]>(File.ReadAllText(plain));
        var input=JsonDocument.Parse(File.ReadAllText(args[0])).RootElement;
        var sha=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(wav))).ToLowerInvariant();
        bool acoustic=input.TryGetProperty("rows",out var rows);
        Check(input.GetProperty(acoustic?"wav":"wavSha256").GetString()==sha,"wrong recording");
        if(acoustic){
            Check(!input.GetProperty("projection_authority").GetBoolean(),"review only");
            Check(input.GetProperty("textSha256").GetString()==Convert.ToHexString(
                SHA256.HashData(File.ReadAllBytes(plain))).ToLowerInvariant(),"wrong lyrics");
        }
        var starts=acoustic?rows.EnumerateArray().Select((r,i)=>{
            Check(r.GetProperty("index").GetInt32()==i,"order");
            return r.GetProperty("start").GetDouble();
        }).ToArray():input.GetProperty("starts").EnumerateArray().Select(s=>s.GetDouble()).ToArray();
        double finish=acoustic?rows[rows.GetArrayLength()-1].GetProperty("end").GetDouble():
            input.GetProperty("lastVocalEnd").GetDouble();
        var cues=starts.Select((s,i)=>new LyricCue{
            Seconds=s,Text=lines[i],IsManual=!acoustic,NeedsReview=acoustic,SourceLineIndex=rows[i].GetProperty("sourceIndex").GetInt32()}).ToList();
        Check(cues.Count>=2 && cues.Count<=36 && cues.Count==lines.Length,"structure");
        Directory.CreateDirectory("evidence");
        var file=extra?"fixture/independent-cues.json":acoustic?"evidence/ctc-review.json":"evidence/aural-manual.json";
        File.WriteAllText(file,JsonSerializer.Serialize(cues));
        cues=CueTimeline.Normalize(JsonSerializer.Deserialize<List<LyricCue>>(File.ReadAllText(file)));
        Check(cues.Count==lines.Length && cues.Select((c,i)=>c.Text==lines[i] && c.Seconds==starts[i] &&
            (!acoustic || (c.NeedsReview && !c.IsManual && !CueTimeline.IsAutomaticProjectionEligible(c)))).All(x=>x),"reopen");
        var window=new ProjectionWindow();
        window.SetMaxLines(4);
        window.Show();
        var display=(TextBlock)window.FindName("LyricDisplay");
        using var stream=new MediaFoundationReader(Path.GetFullPath(wav));
        byte[] buf=new byte[stream.WaveFormat.AverageBytesPerSecond/50];
        bool blanked=false;bool cleared=false;int prior=-1,total=0;
        double max=0;
        var receipt=new List<object>();
        string Clean(string text)=>Regex.Replace(text,@"\s+"," ").Trim();
        while(stream.Read(buf,0,buf.Length)>0){
            double time=stream.CurrentTime.TotalSeconds;
            if(time>=finish){
                window.ShowLyric("");Check(display.Text.Length==0,"end");cleared=true;break;
            }
            var index=CueTimeline.FindActiveIndex(cues,time,1d);
            if(index==prior){
                if(index>=0 && index+1<cues.Count && cues[index+1].SourceLineIndex>cues[index].SourceLineIndex+1 &&
                    time>=rows[index].GetProperty("end").GetDouble() && display.Text.Length>0){
                    window.ShowLyric("");window.UpdateLayout();Check(display.Text.Length==0,"blank gap");
                    Console.WriteLine($"BLANK399 {index} {time}");
                    blanked=true;
                }
                continue;
            }
            Check(index==prior+1,"skip");
            var text=acoustic?CueTimeline.BuildProjectionBlock(cues,index,1):CueTimeline.BuildAutomaticProjectionBlock(cues,index,1);
            window.ShowLyric(text);window.UpdateLayout();
            Check(Clean(display.Text)==Clean(lines[index]),"projection "+index);
            var bmp=new RenderTargetBitmap(1280,720,96,96,PixelFormats.Pbgra32);
            bmp.Render(display);
            if(acoustic && !extra && index==0){
                var encoder=new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bmp));
                using var shot=File.Create("evidence/preview404.png");
                encoder.Save(shot);
            }
            byte[] pixels=new byte[1280*720*4];
            bmp.CopyPixels(pixels,1280*4,0);
            Check(pixels.Any(x=>x>160),"empty frame");
            var diff=Math.Abs(time+1-cues[index].Seconds);
            max=Math.Max(max,diff);
            receipt.Add(new{index,source=cues[index].SourceLineIndex,time,delta=diff,pixels=Convert.ToHexString(SHA256.HashData(pixels))});
            prior=index;total++;
        }
        window.Close();
        Console.WriteLine($"REPLAY392 independent={extra} acousticReview={acoustic} count={total} output=WPF decodedClock=true maxSchedulerDelta={max} realtime=false speakers=false");
        File.WriteAllText(extra?"evidence/independent393.json":acoustic?"evidence/review404.json":"evidence/replay390.json",JsonSerializer.Serialize(new{sha,total,max,manual=!acoustic,projection_authority=false,receipt}));
        Check(cleared&&total==lines.Length&&max<.08,"clock");Console.WriteLine($"WPF404 ms={watch.Elapsed.TotalMilliseconds} cleared={cleared} blankGap={blanked}");
    }
}
