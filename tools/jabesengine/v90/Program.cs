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
        window.Close();app.Shutdown();
        Console.WriteLine("V90_RESULT "+JsonSerializer.Serialize(new {passed,fixtureIntervals=true,actualWpfWindow=true,automaticProductionApproval=false,physicalSecondMonitor=false}));
        return 0;
    }
}
