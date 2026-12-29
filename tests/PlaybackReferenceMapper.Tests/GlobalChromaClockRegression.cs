using Lyravoxen.Services;
internal static class GlobalChromaClockRegression
{
    public static void Run()
    {
        var random=new Random(20261215);
        TemporalChromaFrame F(int i,double[] v)=>new(i*.25,i*.25+.185,v);
        double[] Tone(int p)=>Enumerable.Range(0,12).Select(x=>x==p?1d:0d).ToArray();
        var a=Enumerable.Range(0,240).Select(i=>F(i,Tone(random.Next(12)))).ToArray();
        var b=Enumerable.Range(0,8).Select(i=>F(i,new double[12])).Concat(
            a.Select((f,i)=>F(i+8,f.Values.ToArray()))).ToArray();
        var result=GlobalChromaClockCandidate.Find(a,b);
        if(!result.Comparable||Math.Abs(result.OffsetSeconds-2)>.001||result.Shift!=0||
            !GlobalChromaClockCandidate.SupportsInterval(result,a,b,10,15))
            throw new Exception("global clock failed known +2s control");
        var flat=Enumerable.Range(0,240).Select(i=>F(i,Tone(0))).ToArray();
        if(GlobalChromaClockCandidate.Find(flat,flat).Comparable)
            throw new Exception("global clock accepted ambiguous constant tone");
        var other=Enumerable.Range(0,240).Select(i=>F(i,Tone(random.Next(12)))).ToArray();
        if(GlobalChromaClockCandidate.Find(a,other).Comparable)
            throw new Exception("global clock accepted unrelated recording");
        if(GlobalChromaClockCandidate.SupportsInterval(result,a,b,59,61))
            throw new Exception("global clock extrapolated outside evidence");
    }
}
