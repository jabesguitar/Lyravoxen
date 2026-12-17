using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Lyravoxen;
using Lyravoxen.Models;
using Lyravoxen.Services;

internal static class Program
{
    private static int passed;
    private static void Check(bool value,string name)
    {
        if (!value) throw new Exception("FAIL V90 "+name);
        passed++; Console.WriteLine("PASS V90 "+name);
    }
    private static bool PumpUntil(Func<bool> condition, TimeSpan timeout)
    {
        var sw=System.Diagnostics.Stopwatch.StartNew();
        while(!condition() && sw.Elapsed<timeout)
        {
            var frame=new System.Windows.Threading.DispatcherFrame();
            var timer=new System.Windows.Threading.DispatcherTimer { Interval=TimeSpan.FromMilliseconds(15) };
            timer.Tick+=(_,_)=>{timer.Stop();frame.Continue=false;};
            timer.Start();
            System.Windows.Threading.Dispatcher.PushFrame(frame);
        }
        return condition();
    }
    private static void ExerciseMediaClock(string file, FastSyncProjectionPrefix plan, FastSyncProjectionPrefix.Interval[] items,
        ProjectionWindow window, System.Windows.Controls.TextBlock display)
    {
        var media=new System.Windows.Media.MediaPlayer();
        bool opened=false; string? failure=null;
        media.MediaOpened+=(_,_)=>opened=true;
        media.MediaFailed+=(_,e)=>{failure=e.ErrorException?.Message??"unknown";Console.WriteLine("V93_MEDIA_FAILED HResult="+e.ErrorException?.HResult.ToString("X8")+" "+failure);};
        var observations=new List<(double time,string text)>();
        var tick=new System.Windows.Threading.DispatcherTimer { Interval=TimeSpan.FromMilliseconds(25) };
        tick.Tick+=(_,_)=>{
            var pos=media.Position.TotalSeconds;
            var text=plan.TextAt(pos,1);
            if(observations.Count==0||observations[^1].text!=text)
                observations.Add((pos,text));
            window.ShowLyric(text);
        };
        try
        {
            media.Volume=0;
            var absolute=Path.GetFullPath(file);
            Check(File.Exists(absolute)&&new FileInfo(absolute).Length>44,"local WAV exists");
            media.Open(new Uri(absolute));
            // Some WPF hosts initialize decoding only when playback is requested.
            media.Play();
            Check(PumpUntil(()=>opened||failure!=null,TimeSpan.FromSeconds(15))&&opened&&failure==null,"local MediaPlayer opened WAV");
            media.Pause();
            Check(media.NaturalDuration.HasTimeSpan && media.NaturalDuration.TimeSpan.TotalSeconds>=items[^1].End,"actual duration covers cues");
            window.SetMaxLines(1);
            media.Position=TimeSpan.Zero;
            tick.Start();
            media.Play();
            var boundary=items[0].Cue.Seconds-1;
            Check(PumpUntil(()=>observations.Any(x=>x.text==items[0].Cue.Text)||failure!=null,TimeSpan.FromSeconds(boundary+15))&&failure==null,"live clock reached first projection");
            var first=observations.First(x=>x.text==items[0].Cue.Text);
            Check(Math.Abs(first.time-boundary)<=.35,"live projection lead within 350 ms");
            Check(display.Text==items[0].Cue.Text,"live WPF display matches first cue");
            Check(observations.Any(x=>x.text==""&&x.time<boundary),"no early display before lead");
            media.Pause();
            PumpUntil(()=>false,TimeSpan.FromMilliseconds(180));
            var paused=media.Position.TotalSeconds;
            PumpUntil(()=>false,TimeSpan.FromMilliseconds(350));
            Check(Math.Abs(media.Position.TotalSeconds-paused)<.15,"paused playback clock stable");
            media.Position=TimeSpan.FromSeconds(items[2].Cue.Seconds-.5);
            Check(PumpUntil(()=>display.Text==items[2].Cue.Text,TimeSpan.FromSeconds(5)),"forward seek updates WPF");
            media.Position=TimeSpan.FromSeconds(items[0].Cue.Seconds-.5);
            Check(PumpUntil(()=>display.Text==items[0].Cue.Text,TimeSpan.FromSeconds(5)),"backward seek updates WPF");
            media.Position=TimeSpan.FromSeconds(items[^1].End+.1);
            Check(PumpUntil(()=>display.Text=="",TimeSpan.FromSeconds(5)),"end clears WPF on real media position");
            Console.WriteLine("V93_CLOCK "+JsonSerializer.Serialize(new {firstProjectionPosition=first.time,expectedPosition=boundary,leadErrorMs=Math.Abs(first.time-boundary)*1000,actualMediaClock=true}));
        }
        finally { tick.Stop();media.Close(); }
    }
    [STAThread]
    private static int Main(string[] args)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(args[0]));
        var root=doc.RootElement;
        Check(root.GetProperty("summary").GetProperty("fixtureIntervals").GetBoolean(),"controlled fixture only");
        var final=root.GetProperty("events").EnumerateArray().Last();
        Check(final.GetProperty("stage").GetString()=="audit_finished" &&
            !final.GetProperty("automaticProjection").GetBoolean() &&
            final.GetProperty("requiresReview").GetBoolean(),"review-only receipt");
        var items=final.GetProperty("rows").EnumerateArray().Select((q,i)=>{
            var a=q.GetProperty("start").GetDouble();var b=q.GetProperty("end").GetDouble();
            Check(Math.Abs(a-q.GetProperty("reference_start").GetDouble()-2)<.25,"transfer start "+i);
            Check(Math.Abs(b-q.GetProperty("reference_end").GetDouble()-2)<.25,"transfer end "+i);
            return new FastSyncProjectionPrefix.Interval(new LyricCue {Seconds=a,Text="Cartao "+(i+1),SectionId="fixture",OccurrenceIndex=1,SourceLineIndex=i,NeedsReview=true},b);
        }).ToArray();
        Check(items.Length==5,"all five transferred");
        var duration=final.GetProperty("targetDuration").GetDouble();
        Check(FastSyncProjectionPrefix.Create(items,duration,false)==null,"unapproved rejected");
        Check(FastSyncProjectionPrefix.Create(items,duration,true)==null,"review flag rejected");
        // Explicit acceptance of synthetic fixture only, never a real user approval.
        foreach(var item in items)item.Cue.NeedsReview=false;
        var plan=FastSyncProjectionPrefix.Create(items,duration,true) ?? throw new Exception("approved fixture rejected");
        Check(plan.Count==5,"five cue clock");
        var app=new System.Windows.Application { ShutdownMode=ShutdownMode.OnExplicitShutdown };
        var window=new ProjectionWindow();
        window.Show();window.UpdateLayout();
        Check(window.IsVisible,"actual WPF output window opened");
        var display=window.FindName("LyricDisplay") as System.Windows.Controls.TextBlock ?? throw new Exception("missing output text");
        for(int i=0;i<items.Length;i++)
        {
            var start=items[i].Cue.Seconds;
            var expected=items[i].Cue.Text;
            Check(plan.TextAt(start-1-.001,1)==(i==0?"":items[i-1].Cue.Text),"before lead boundary "+i);
            Check(plan.TextAt(start-1,1)==expected,"one second lead "+i);
            window.SetMaxLines(1);window.ShowLyric(plan.TextAt(start-1,1));window.UpdateLayout();
            Check(display.Text==expected,"WPF lyric "+i);
        }
        for(int lines=1;lines<=10;lines++)
        {
            var expected=string.Join(Environment.NewLine,items.Take(lines).Select(q=>q.Cue.Text));
            Check(plan.TextAt(items[0].Cue.Seconds-1,lines)==expected,"block size "+lines);
        }
        Check(plan.TextAt(items[0].Cue.Seconds-1,1)==items[0].Cue.Text,"backward seek");
        Check(plan.TextAt(items[^1].End,1)=="","end exclusive");
        Check(plan.TextAt(double.NaN,1)=="","invalid clock");
        var prefix=FastSyncProjectionPrefix.Create(items.Take(2).ToArray(),duration,true)!;
        Check(prefix.TextAt(items[2].Cue.Seconds-1,1)=="","no unapproved tail");
        window.ClearDisplay();Check(display.Text=="","WPF clears output");
        ExerciseMediaClock(args[1],plan,items,window,display);
        window.Close();app.Shutdown();
        Console.WriteLine("V93_RESULT "+JsonSerializer.Serialize(new {passed,fixtureIntervals=true,actualWpfWindow=true,actualMediaClock=true,automaticProductionApproval=false,physicalSecondMonitor=false}));
        return 0;
    }
}
