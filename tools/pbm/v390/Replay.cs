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
        bool realtime=args.Length==2 && args[1]=="reopen421";
        bool fresh=realtime || args.Length==2 && args[1]=="fresh";
        bool crowd=args.Length==2 && args[1]=="crowd";
        bool extra=fresh || crowd || args.Length==2 && args[1]=="independent";
        var wav=crowd?"fixture/song396.mp3":extra?"fixture/song393.mp3":"fixture/choir.wav";
        var plain=crowd?"fixture/plain396.json":extra?"fixture/plain393.json":"fixture/plain.json";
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
            Seconds=s,Text=lines[i],IsManual=!acoustic,NeedsReview=acoustic,SourceLineIndex=i}).ToList();
        Check(cues.Count==(fresh?lines.Length:crowd?82:extra?42:52) && cues.Count==lines.Length,"structure");
        Directory.CreateDirectory("evidence");
        var file=crowd?"fixture/crowd396-cues.json":extra?"fixture/independent-cues.json":acoustic?"evidence/ctc-review.json":"evidence/aural-manual.json";
        if(!realtime)File.WriteAllText(file,JsonSerializer.Serialize(cues));
        cues=CueTimeline.Normalize(JsonSerializer.Deserialize<List<LyricCue>>(File.ReadAllText(file)));
        Check(cues.Count==lines.Length && cues.Select((c,i)=>c.Text==lines[i] && c.Seconds==starts[i] &&
            (!acoustic || (c.NeedsReview && !c.IsManual && !CueTimeline.IsAutomaticProjectionEligible(c)))).All(x=>x),"reopen");
        if(crowd){
            var flags=System.Reflection.BindingFlags.NonPublic;
            var main=typeof(ProjectionWindow).Assembly.GetType("Lyravoxen.MainWindow",true);
            var type=main.GetNestedType("VisibleCard",flags);
            var plan=Array.CreateInstance(type,lines.Length);
            for(int i=0;i<lines.Length;i++)
                plan.SetValue(Activator.CreateInstance(type,starts[i],rows[i].GetProperty("end").GetDouble(),lines[i]),i);
            var method=main.GetMethod("FillVocalGaps",flags|System.Reflection.BindingFlags.Static);
            LyricCue[] Run(LyricCue[] saved)=>(LyricCue[])method.Invoke(null,new object[]{saved,plan});
            LyricCue[] Saved()=>cues.Select(c=>new LyricCue{Text=c.Text,Seconds=c.Seconds,IsManual=true}).ToArray();
            var full=Saved();
            Check(Run(full)==null,"intact");
            var partial=full.Where((_,j)=>j!=40).ToArray();
            var filled=Run(partial);
            // Repeated lines may make a given omission ambiguous. Only repair unique gaps.
            for(int j=1;filled==null && j<full.Length-1;j++){
                partial=full.Where((_,k)=>k!=j).ToArray();filled=Run(partial);
            }
            Check(filled!=null && filled.Length==82 && partial.All(c=>filled.Contains(c)) &&
                filled.Count(c=>c.NeedsReview)==1,"single repair");
            var drift=Saved().Take(81).ToArray();foreach(var c in drift)c.Seconds+=10;
            Check(Run(drift)==null,"total drift");
            var wrong=Saved().Take(81).ToArray();wrong[0].Text="Outra composição";
            Check(Run(wrong)==null,"foreign lyrics");
            Check(Run(Array.Empty<LyricCue>())==null && cues.All(c=>c.NeedsReview),"fresh draft");
            Console.WriteLine("CASES396 intact=preserved partial=1 drift=blocked wrong=blocked fresh=review");
        }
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
        var watch=System.Diagnostics.Stopwatch.StartNew();
        while(stream.Read(buf,0,buf.Length)>0){
            double time=stream.CurrentTime.TotalSeconds;
            if(realtime){
                while(watch.Elapsed.TotalSeconds<time){
                    System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(
                        System.Windows.Threading.DispatcherPriority.Background,new Action(()=>{}));
                    System.Threading.Thread.Sleep(2);
                }
            }
            if(time>=finish){
                window.ShowLyric("");Check(display.Text.Length==0,"end");break;
            }
            var index=CueTimeline.FindActiveIndex(cues,time,1d);
            if(index==prior)continue;
            Check(index==prior+1,"skip");
            var text=acoustic?CueTimeline.BuildProjectionBlock(cues,index,1):CueTimeline.BuildAutomaticProjectionBlock(cues,index,1);
            window.ShowLyric(text);window.UpdateLayout();
            Check(Clean(display.Text)==Clean(lines[index]),"projection "+index);
            var bmp=new RenderTargetBitmap(1280,720,96,96,PixelFormats.Pbgra32);
            bmp.Render(display);
            if(acoustic && !extra && index==0){
                var encoder=new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bmp));
                using var shot=File.Create("evidence/ctc-preview.png");
                encoder.Save(shot);
            }
            byte[] pixels=new byte[1280*720*4];
            bmp.CopyPixels(pixels,1280*4,0);
            Check(pixels.Any(x=>x>160),"empty frame");
            var diff=Math.Abs((realtime?watch.Elapsed.TotalSeconds:time)+1-cues[index].Seconds);
            max=Math.Max(max,diff);
            receipt.Add(new{index,time,delta=diff,pixels=Convert.ToHexString(SHA256.HashData(pixels))});
            prior=index;total++;
        }
        window.Close();
        Console.WriteLine($"REPLAY392 independent={extra} acousticReview={acoustic} count={total} output=WPF decodedClock=true maxSchedulerDelta={max} realtime={realtime} speakers=false");
        File.WriteAllText(realtime?"evidence/wall421.json":crowd?"evidence/crowd396.json":extra?"evidence/independent393.json":acoustic?"evidence/replay392.json":"evidence/replay390.json",JsonSerializer.Serialize(new{sha,total,max,manual=!acoustic,projection_authority=false,receipt}));
        Check(total==lines.Length&&max<(realtime ? .15:.08),"clock");
    }
}
