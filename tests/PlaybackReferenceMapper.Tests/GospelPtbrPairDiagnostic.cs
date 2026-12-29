using System.Diagnostics;
using System.Text.Json;
using Lyravoxen.Services;

internal static class GospelPtbrPairDiagnostic
{
    public static void Run(string folder)
    {
        var sw=Stopwatch.StartNew();
        var source=LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"vocal.wav"));
        var target=LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"instrumental.wav"));
        using var timing=JsonDocument.Parse(File.ReadAllText(Path.Combine(folder,"timing.json")));
        var rows=new List<object>();
        var clock=GlobalChromaClockCandidate.Find(source,target);
        var drift=DriftClockDiagnostic.Find(source,target);
        var globalMapped=0;
        double? globalLastEnd=null;
        var accepted=0;
        var ordinal=0;
        double? lastEnd=null;
        foreach (var stanza in timing.RootElement.GetProperty("stanzas").EnumerateArray())
        foreach (var line in stanza.GetProperty("lines").EnumerateArray())
        {
            ordinal++;
            var words=line.EnumerateArray().ToArray();
            if(words.Length==0) continue;
            var start=words.Min(w=>w.GetProperty("t").GetDouble());
            var end=words.Max(w=>w.GetProperty("t").GetDouble()+w.GetProperty("d").GetDouble());
            if(!double.IsFinite(start)||!double.IsFinite(end)||start<0||end<=start)
                throw new InvalidDataException("Invalid published lyric interval.");
            var clip=source.Where(f=>f.EndSeconds>start && f.StartSeconds<end).ToArray();
            var match=ChromaSubsequenceAligner.AlignTempoWarped(clip,target);
            double? mappedStart=null,mappedEnd=null;
            var reason=match.ReasonCode;
            if(match.IsComparable && match.Best is {} b && clip.Length>0)
            {
                // No extrapolation beyond observed frame boundaries. The source
                // lyric reference is external and the target mapping is diagnostic.
                if(start>=clip[0].StartSeconds && end<=clip[^1].EndSeconds)
                {
                    var ratio=(b.PlaybackEndSeconds-b.PlaybackStartSeconds)/(clip[^1].EndSeconds-clip[0].StartSeconds);
                    var a=b.PlaybackStartSeconds+(start-clip[0].StartSeconds)*ratio;
                    var z=b.PlaybackStartSeconds+(end-clip[0].StartSeconds)*ratio;
                    if(double.IsFinite(a)&&double.IsFinite(z)&&a>=0&&z>a&&
                       (!lastEnd.HasValue || a>=lastEnd.Value))
                    {
                        mappedStart=a; mappedEnd=z; lastEnd=z; accepted++;
                    }
                    else reason="non_monotonic_or_invalid_transfer";
                }
                else reason="reference_interval_not_covered";
            }
            var ga=start+clock.OffsetSeconds;var gz=end+clock.OffsetSeconds;
            var globalSupported=GlobalChromaClockCandidate.SupportsInterval(clock,source,target,start,end) &&
                (!globalLastEnd.HasValue || ga>=globalLastEnd.Value);
            if(globalSupported){globalMapped++;globalLastEnd=gz;}
            rows.Add(new {global_target_start=globalSupported?(double?)ga:null,global_target_end=globalSupported?(double?)gz:null,
                global_display_start=globalSupported?(double?)Math.Max(0,ga-1):null,line=ordinal,source_start=start,source_end=end,target_start=mappedStart,
                target_end=mappedEnd,display_start=mappedStart.HasValue?Math.Max(0,mappedStart.Value-1):(double?)null,
                reason,match.Margin,match.Best});
        }
        var report=new {status="real_ptbr_transfer_attempt_executed",song="A Balada Da Cruz",
            source="ChurchApps/WorshipCommonsContent",year=2001,lines=rows.Count,mapped=accepted,
            global_clock=clock,drift_clock=drift,global_mapped=globalMapped,elapsed_ms=sw.Elapsed.TotalMilliseconds,accuracy_measured=false,needs_review=true,
            gate_6_eligible=false,automatic_projection=false,results=rows};
        var json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(folder,"report.json"),json);Console.WriteLine(json);
    }
}
