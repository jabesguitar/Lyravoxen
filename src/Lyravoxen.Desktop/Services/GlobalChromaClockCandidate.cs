namespace Lyravoxen.Services;

/// <summary>Shadow-only constant-clock hypothesis over the whole recording.
/// Not valid for edits, tempo drift, or unrelated arrangements; never publishes cues.</summary>
public static class GlobalChromaClockCandidate
{
    public sealed record Result(bool Comparable, string Reason, double OffsetSeconds,
        int Shift, double Score, double Margin, double Coverage, int SupportingBlocks,
        double ReferenceStart, double ReferenceEnd, double TargetStart, double TargetEnd);
    private sealed record Peak(int Lag, int Shift, double Score, double Coverage, int Blocks);
    private static Result Empty(string reason) => new(false, reason, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

    public static Result Find(IReadOnlyList<TemporalChromaFrame> reference,
        IReadOnlyList<TemporalChromaFrame> target, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (reference.Count is < 80 or > 4096 || target.Count is < 80 or > 4096)
            return Empty("global_clock_frame_count");
        var hop = reference[1].StartSeconds-reference[0].StartSeconds;
        if (!double.IsFinite(hop) || hop < .1 || hop > .5 ||
            !Valid(reference,hop) || !Valid(target,hop))
            return Empty("global_clock_grid_invalid");
        var a = Normalize(reference); var b = Normalize(target);
        var active = a.Count(x=>x.Any(v=>v>0));
        if (active < 80) return Empty("global_clock_low_energy");
        var limit = Math.Min(300,(int)Math.Floor(30/hop));
        var blockSize = Math.Max(1,(int)Math.Round(15/hop));
        var peaks = new List<Peak>();
        for (var lag=-limit;lag<=limit;lag++)
        {
            ct.ThrowIfCancellationRequested();
            var first=Math.Max(0,-lag); var last=Math.Min(a.Length,b.Length-lag);
            if (last-first < .8*Math.Min(a.Length,b.Length)) continue;
            for(var shift=0;shift<12;shift++)
            {
                double sum=0, blockSum=0; int count=0, blockCount=0, blocks=0;
                for(var i=first;i<last;i++)
                {
                    if (a[i].Any(v=>v>0) && b[i+lag].Any(v=>v>0))
                    {
                        double dot=0;
                        for(var p=0;p<12;p++) dot+=a[i][p]*b[i+lag][(p+shift)%12];
                        sum+=dot; count++; blockSum+=dot; blockCount++;
                    }
                    if ((i-first+1)%blockSize==0 || i==last-1)
                    {
                        if(blockCount>=blockSize*.5 && blockSum/blockCount>=.75) blocks++;
                        blockSum=0;blockCount=0;
                    }
                }
                if(count>=.8*active) peaks.Add(new(lag,shift,sum/count,count/(double)active,blocks));
            }
        }
        if(peaks.Count==0) return Empty("global_clock_no_coverage");
        var ranked=peaks.OrderByDescending(x=>x.Score).ThenByDescending(x=>x.Coverage).ToArray();
        var best=ranked[0];
        // Compare distinct clock hypotheses and distinct pitch hypotheses, not adjacent samples.
        var exclusion=Math.Max(1,(int)Math.Ceiling(1/hop));
        var rival=ranked.Skip(1).FirstOrDefault(x=>Math.Abs(x.Lag-best.Lag)>=exclusion || x.Shift!=best.Shift);
        var margin=Math.Max(0,best.Score-(rival?.Score??0));
        var start=Math.Max(0,-best.Lag);var end=Math.Min(a.Length,b.Length-best.Lag)-1;
        var comparable=best.Score>=.78 && margin>=.025 && best.Blocks>=3;
        return new(comparable,comparable?"global_clock_candidate_review":"global_clock_weak_or_ambiguous",
            target[start+best.Lag].StartSeconds-reference[start].StartSeconds,best.Shift,best.Score,margin,best.Coverage,best.Blocks,
            reference[start].StartSeconds,reference[end].EndSeconds,target[start+best.Lag].StartSeconds,target[end+best.Lag].EndSeconds);
    }

    // Local confirmation is required even with a strong global hypothesis.
    public static bool SupportsInterval(Result clock,IReadOnlyList<TemporalChromaFrame> reference,
        IReadOnlyList<TemporalChromaFrame> target,double start,double end)
    {
        if(!clock.Comparable || !double.IsFinite(start) || !double.IsFinite(end) ||
            start<clock.ReferenceStart || end>clock.ReferenceEnd || end<=start ||
            start+clock.OffsetSeconds<clock.TargetStart || end+clock.OffsetSeconds>clock.TargetEnd) return false;
        var hop=target[1].StartSeconds-target[0].StartSeconds;
        var a=Normalize(reference.Where(f=>f.EndSeconds>start && f.StartSeconds<end).ToArray());
        var source=reference.Where(f=>f.EndSeconds>start && f.StartSeconds<end).ToArray();
        int n=0;double sum=0;
        for(int k=0;k<source.Length;k++)
        {
            var j=(int)Math.Round((source[k].StartSeconds+clock.OffsetSeconds-target[0].StartSeconds)/hop);
            if(j<0 || j>=target.Count || !a[k].Any(v=>v>0)) continue;
            var b=Normalize(new[]{target[j]})[0];
            if(!b.Any(v=>v>0)) continue;
            double dot=0;for(int p=0;p<12;p++)dot+=a[k][p]*b[(p+clock.Shift)%12];
            sum+=dot;n++;
        }
        return n>=Math.Max(6,source.Length*.75) && sum/n>=.78;
    }

    private static bool Valid(IReadOnlyList<TemporalChromaFrame> frames,double hop)
    {
        for(int i=0;i<frames.Count;i++)
        {
            var f=frames[i];
            if(!double.IsFinite(f.StartSeconds)||!double.IsFinite(f.EndSeconds)||f.StartSeconds<0||f.EndSeconds<=f.StartSeconds||
                f.Values.Count!=12||f.Values.Any(x=>!double.IsFinite(x)||x<0)||
                Math.Abs(f.StartSeconds-(frames[0].StartSeconds+i*hop))>.015) return false;
        }
        return true;
    }
    private static double[][] Normalize(IReadOnlyList<TemporalChromaFrame> frames) =>
        frames.Select(f=>{var norm=Math.Sqrt(f.Values.Sum(x=>x*x));return norm>1e-12 && double.IsFinite(norm)?
            f.Values.Select(x=>x/norm).ToArray():new double[12];}).ToArray();
}
