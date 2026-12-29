using System.Diagnostics;
using System.Text.Json;
using Lyravoxen.Services;

// Real published recordings, controlled known delay, not a production gate.
internal static class GospelRealPairDiagnostic
{
    public static void Run(string folder)
    {
        var watch = Stopwatch.StartNew();
        var vocal = LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"vocal.wav"));
        var guitar = LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"guitar.wav"));
        var mix = LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"mix.wav"));
        var target = LocalAudioFingerprintService.ExtractTemporalChromaFrames(Path.Combine(folder,"target.wav"));
        // Fixed windows chosen before inference. Target is guitar with exactly 2s digital prefix.
        var results = new List<object>();
        var global = new List<object>();
        foreach (var (label, frames) in new[] { ("vocal_only",vocal), ("vocal_plus_guitar",mix), ("guitar_control",guitar) })
        {
            var clock=GlobalChromaClockCandidate.Find(frames,target);
            var checks=new List<object>();
            foreach(var t in new[]{8d,24d,40d,56d,72d,88d,104d,120d,136d,152d})
                checks.Add(new {start=t,supported=GlobalChromaClockCandidate.SupportsInterval(clock,frames,target,t,t+8)});
            global.Add(new {source=label,clock,offset_error_ms=clock.Comparable?(double?)((clock.OffsetSeconds-2)*1000):null,checks});
        }
        var accepted = 0;
        var within = 0;
        foreach (var (name,frames) in new[] { ("vocal_only",vocal), ("vocal_plus_guitar",mix), ("guitar_control",guitar) })
        foreach (var start in new[] { 8d, 24d, 40d, 56d, 72d, 88d, 104d, 120d, 136d, 152d })
        {
            var end = start + 8;
            var clip = frames.Where(x=>x.StartSeconds>=start && x.EndSeconds<=end).ToArray();
            if (clip.Length<6) continue;
            var match = ChromaSubsequenceAligner.AlignTempoWarped(clip,target);
            var expectedStart = clip[0].StartSeconds+2;
            var expectedEnd = clip[^1].EndSeconds+2;
            double? startError = match.Best is null ? null : 1000*(match.Best.PlaybackStartSeconds-expectedStart);
            double? endError = match.Best is null ? null : 1000*(match.Best.PlaybackEndSeconds-expectedEnd);
            var good = match.IsComparable && startError.HasValue && endError.HasValue &&
                Math.Abs(startError.Value)<=250 && Math.Abs(endError.Value)<=250 &&
                match.Best!.TranspositionSemitones==0;
            if (match.IsComparable) accepted++;
            if (good) within++;
            results.Add(new {source=name,reference_start=clip[0].StartSeconds,reference_end=clip[^1].EndSeconds,
                expected_start=expectedStart,expected_end=expectedEnd,accepted=match.IsComparable,
                start_error_ms=startError,end_error_ms=endError,within_one_frame=good,
                reason=match.ReasonCode,match.Best,match.Margin});
        }
        var drift = new { same_session=DriftClockDiagnostic.Find(mix,target),
            controlled_feature_warp=DriftClockDiagnostic.Controlled(mix,guitar),
            negative_reversed=DriftClockDiagnostic.Find(mix,guitar.Reverse().Select((v,i)=>v with {
                StartSeconds=guitar[i].StartSeconds,EndSeconds=guitar[i].EndSeconds}).ToArray()),
            scope="feature-domain tempo variation; not waveform tempo processing or lyric accuracy" };
        var report = new { status="real_audio_diagnostic_executed", song="What Child is This?",
            artist="Admiral Bob", year=2011, source="https://ccmixter.org/files/admiralbob77/34685",
            license="CC BY 3.0", scope="same_session_stems_with_controlled_two_second_delay",
            delay_seconds=2, elapsed_ms=watch.Elapsed.TotalMilliseconds, trials=results.Count,
            accepted, within_one_frame=within, gate_6_eligible=false, automatic_projection=false,
            lyric_alignment_measured=false, drift, global, results };
        var json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});
        File.WriteAllText(Path.Combine(folder,"report.json"),json);
        Console.WriteLine(json);
    }
}

 // Fit an affine clock against several independently matched musical blocks.
 // Experimental only: no publication or trust decisions.
internal static class DriftClockDiagnostic
{
    public sealed record Anchor(double Reference, double Target, int Shift, double Score, double Margin);
    public sealed record Fit(bool Comparable, double Scale, double Offset, int Shift,
        int Blocks, int Inliers, double MaxResidual, Anchor[] Evidence);
    public static Fit Find(IReadOnlyList<TemporalChromaFrame> a,IReadOnlyList<TemporalChromaFrame> b)
    {
        Fit Empty(Anchor[] e,int blocks)=>new(false,0,0,0,blocks,0,0,e);
        if(a.Count<80||b.Count<80||a.Count>4096||b.Count>4096) return Empty(Array.Empty<Anchor>(),0);
        var hop=a[1].StartSeconds-a[0].StartSeconds;
        if(!double.IsFinite(hop)||hop<.1||hop>.5||
            Math.Abs(hop-(b[1].StartSeconds-b[0].StartSeconds))>.001) return Empty(Array.Empty<Anchor>(),0);
        bool Valid(IReadOnlyList<TemporalChromaFrame> f)=>f.Select((v,i)=>v.Values.Count==12 &&
            v.Values.All(x=>double.IsFinite(x)&&x>=0) &&
            double.IsFinite(v.StartSeconds)&&double.IsFinite(v.EndSeconds)&&v.EndSeconds>v.StartSeconds &&
            Math.Abs(v.StartSeconds-(f[0].StartSeconds+i*hop))<.015).All(x=>x);
        if(!Valid(a)||!Valid(b)) return Empty(Array.Empty<Anchor>(),0);
        double[][] Norm(IReadOnlyList<TemporalChromaFrame> f)=>f.Select(v=>{
            var n=Math.Sqrt(v.Values.Sum(x=>x*x));
            return n>1e-12?v.Values.Select(x=>x/n).ToArray():new double[12];
        }).ToArray();
        var x=Norm(a);var y=Norm(b);
        var activeX=x.Select(v=>v.Any(z=>z>0)).ToArray();
        var activeY=y.Select(v=>v.Any(z=>z>0)).ToArray();
        var block=Math.Max(16,(int)Math.Round(12/hop));
        var anchors=new List<Anchor>(); int blocks=0;
        for(int start=0;start+block<=x.Length;start+=block)
        {
            blocks++;
            var center=start+block/2;
            var peaks=new List<(int Target,int Shift,double Score)>();
            int range=(int)Math.Ceiling(30/hop+.12*center);
            for(int j=Math.Max(0,center-range);j<Math.Min(y.Length,center+range+1);j++)
            for(int shift=0;shift<12;shift++)
            {
                double bestLocal=0;
                foreach(var localScale in new[]{.92,.96,1d,1.04,1.08})
                {
                    double sum=0;int n=0;
                    for(int k=0;k<block;k+=2)
                    {
                        int u=start+k,v=j+(int)Math.Round((k-block/2)*localScale);
                        if(v<0||v>=y.Length||!activeX[u]||!activeY[v])continue;
                        double dot=0;for(int p=0;p<12;p++)dot+=x[u][p]*y[v][(p+shift)%12];
                        sum+=dot;n++;
                    }
                    if(n>=Math.Ceiling(block*.375))bestLocal=Math.Max(bestLocal,sum/n);
                }
                if(bestLocal>0)peaks.Add((j,shift,bestLocal));
            }
            if(peaks.Count==0)continue;
            var ranked=peaks.OrderByDescending(p=>p.Score).ToArray();
            var best=ranked[0];var rival=ranked.Skip(1).FirstOrDefault(p=>p.Shift!=best.Shift||Math.Abs(p.Target-best.Target)*hop>=1);
            var margin=best.Score-rival.Score;
            if(best.Score>=.78&&margin>=.025)
                anchors.Add(new(a[center].StartSeconds,b[best.Target].StartSeconds,best.Shift,best.Score,margin));
        }
        var evidence=anchors.ToArray(); Anchor[] bestSet=Array.Empty<Anchor>();
        double bestError=double.PositiveInfinity;
        foreach(var first in evidence)
        foreach(var last in evidence)
        {
            var span=last.Reference-first.Reference;
            if(span<24||last.Shift!=first.Shift)continue;
            var scale=(last.Target-first.Target)/span;var offset=first.Target-scale*first.Reference;
            if(scale<.88||scale>1.12||Math.Abs(offset)>30)continue;
            var set=evidence.Where(p=>p.Shift==first.Shift&&Math.Abs(p.Target-(offset+scale*p.Reference))<=.5).ToArray();
            var error=set.Sum(p=>Math.Abs(p.Target-(offset+scale*p.Reference)));
            if(set.Length>bestSet.Length||(set.Length==bestSet.Length&&error<bestError)){bestSet=set;bestError=error;}
        }
        if(bestSet.Length<3)return new(false,0,0,0,blocks,bestSet.Length,0,evidence);
        var meanX=bestSet.Average(p=>p.Reference);var meanY=bestSet.Average(p=>p.Target);
        var slope=bestSet.Sum(p=>(p.Reference-meanX)*(p.Target-meanY))/bestSet.Sum(p=>Math.Pow(p.Reference-meanX,2));
        var intercept=meanY-slope*meanX;
        var residual=bestSet.Max(p=>Math.Abs(p.Target-(intercept+slope*p.Reference)));
        bool ok=bestSet.Length>=Math.Max(3,(int)Math.Ceiling(blocks*.6))&&slope>=.88&&slope<=1.12&&Math.Abs(intercept)<=30&&residual<=.5&&
            bestSet[^1].Reference-bestSet[0].Reference>=.4*(a[^1].StartSeconds-a[0].StartSeconds);
        return new(ok,slope,intercept,bestSet[0].Shift,blocks,bestSet.Length,residual,evidence);
    }
    public static object Controlled(IReadOnlyList<TemporalChromaFrame> source,IReadOnlyList<TemporalChromaFrame> instrumental)
    {
        var hop=instrumental[1].StartSeconds-instrumental[0].StartSeconds;
        var cases=new List<object>();
        foreach(var scale in new[]{.96,1.04})
        {
            var transformed=Enumerable.Range(0,(int)Math.Floor((instrumental.Count-1)*scale)+9)
                .Select(i=>{
                    var k=(int)Math.Round((i-8)/scale);
                    return new TemporalChromaFrame(i*hop,i*hop+.18,k>=0&&k<instrumental.Count?
                        instrumental[k].Values.ToArray():new double[12]);
                }).ToArray();
            var fit=Find(source,transformed);
            cases.Add(new {expected_scale=scale,expected_offset=8*hop,fit,
                scale_error=fit.Comparable?(double?)Math.Abs(fit.Scale-scale):null,
                offset_error_ms=fit.Comparable?(double?)Math.Abs(fit.Offset-8*hop)*1000:null});
        }
        return cases;
    }
}
