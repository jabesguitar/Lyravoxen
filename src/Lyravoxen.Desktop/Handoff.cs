using System;
using System.Threading.Tasks;
using System.Windows.Controls;
namespace Lyravoxen;
internal sealed class Handoff390
{
    internal static bool TransientReset(double previous,double sample,int state,bool intended)=>
        intended && previous>2 && sample<.25 && state is (-1 or 3 or 5);
    // A decoder may acknowledge a seek without actually advancing. Do not
    // publish or persist that sample as a successful handoff.
    internal static bool MovingSeek(double target,double first,double next)=>
        double.IsFinite(target) && double.IsFinite(first) && double.IsFinite(next) &&
        target>=0 && first>=0 && next>=0 &&
        Math.Abs(first-target)<=1.25 && Math.Abs(next-target)<=1.25 &&
        next-first>.04 && next-first<=.8;

    internal static async Task<double?> Seek(MediaElement player,double target,Func<bool> current,Action<long,long>? observe=null)
    {
        if(!current())return null;
        if(!double.IsFinite(target)||target<0)throw new ArgumentOutOfRangeException(nameof(target));
        var watch=System.Diagnostics.Stopwatch.StartNew();
        async Task<double?> Confirm(int delay)
        {
            await Task.Delay(delay);
            if(!current())return null;
            double first=player.Position.TotalSeconds;
            if(!double.IsFinite(first)||Math.Abs(first-target)>1.25)return null;
            var firstMs=watch.ElapsedMilliseconds;
            // Poll once halfway through the existing observation window.
            await Task.Delay(80);
            if(!current())return null;
            double early=player.Position.TotalSeconds;
            if(MovingSeek(target,first,early)){
                observe?.Invoke(firstMs,watch.ElapsedMilliseconds);
                return early;
            }
            await Task.Delay(80);
            if(!current())return null;
            double next=player.Position.TotalSeconds;
            if(MovingSeek(target,first,next)){
                observe?.Invoke(firstMs,watch.ElapsedMilliseconds);
                return next;
            }
            // At the natural end there may be no advancing second sample.
            // Accept only a measured terminal position, never a frozen mid-track seek.
            if(player.NaturalDuration.HasTimeSpan) {
                double finish=player.NaturalDuration.TimeSpan.TotalSeconds;
                if(double.IsFinite(finish) && finish>0 && target>=finish-.25 &&
                   first>=finish-.25 && next>=finish-.25 && next>=first &&
                   next<=finish+.05 && Math.Abs(next-target)<=.25)return next;
            }
            return null;
        }
        player.Pause();
        player.Play();
        player.Position=TimeSpan.FromSeconds(target);
        var actual=await Confirm(140);
        if(!current())return null;
        if(actual.HasValue)return actual;
        player.Pause();
        player.Position=TimeSpan.FromSeconds(target);
        player.Play();
        actual=await Confirm(160);
        if(!current())return null;
        if(actual.HasValue)return actual;
        player.Pause();
        throw new InvalidOperationException("Decodificador não confirmou avanço após duas tentativas.");
    }

    // Only bypass the JS acknowledgement after WebView confirms its own audio gate.
    // No continuation is allowed to operate on a subsequent playback session.
    internal static Task Quiet396(Func<bool> silence,Func<Task> command,Action<Exception> report)
    {
        bool gated=false;
        try { gated=silence(); } catch(Exception ex){report(ex);}
        Task pending;
        try{pending=command();}catch(Exception ex){return gated?Logged(ex):Task.FromException(ex);}
        if(!gated)return PauseBridge(pending);
        _=Observe(pending);
        return Task.CompletedTask;
        Task Logged(Exception error){report(error);return Task.CompletedTask;}
        async Task Observe(Task task){
            try{await task.ConfigureAwait(false);}catch(Exception ex){report(ex);}
        }
    }

    internal static async Task PauseBridge(Task command,int limitMs=300)
    {
        await command.WaitAsync(TimeSpan.FromMilliseconds(limitMs));
    }

    double priorLocal=-1,priorRemote=-1;
    internal bool Accept(bool current,string expected,string? id,int state,double local,double remote,
        double volume,bool muted,double observed,bool observedMute)
    {
        bool valid=current && expected.Length>0 && expected==id && state==1 &&
            volume>=0 && volume<=1 && observed>=0 && observed<=100 && local>=0 && remote>=0 && Math.Abs(local-remote)<=.65 &&
            Math.Abs(volume*100-observed)<=1 && muted==observedMute;
        bool moving=valid && priorRemote>=0 && remote-priorRemote>.04 && local-priorLocal>.04 &&
            Math.Abs((remote-priorRemote)-(local-priorLocal))<.32;
        priorLocal=valid?local:-1; priorRemote=valid?remote:-1;
        return moving;
    }
}
