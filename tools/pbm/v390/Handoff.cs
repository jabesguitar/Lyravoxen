using System;
using System.Threading.Tasks;
using System.Windows.Controls;
namespace Lyravoxen;
internal sealed class Handoff390
{
    internal static bool TransientReset(double previous,double sample,int state,bool intended)=>
        intended && previous>2 && sample<.25 && state is (-1 or 3 or 5);
    internal static async Task<double?> Seek(MediaElement player,double target,Func<bool> current)
    {
        if(!current()) return null;
        player.Pause();
        player.Play();
        player.Position=TimeSpan.FromSeconds(target);
        await Task.Delay(140);
        if(!current())return null;
        double actual=player.Position.TotalSeconds;
        if(!double.IsFinite(actual)||Math.Abs(actual-target)>1.25) {
            player.Pause();
            player.Position=TimeSpan.FromSeconds(target);
            player.Play();
            await Task.Delay(160);
            if(!current())return null;
            actual=player.Position.TotalSeconds;
        }
        return actual;
    }

    double priorLocal=-1,priorRemote=-1;
    internal bool Accept(bool current,string expected,string? id,int state,double local,double remote,
        double volume,bool muted,double observed,bool observedMute)
    {
        bool valid=current && expected.Length>0 && expected==id && state==1 &&
            local>=0 && remote>=0 && Math.Abs(local-remote)<=.65 &&
            Math.Abs(volume*100-observed)<=1 && muted==observedMute;
        bool moving=valid && priorRemote>=0 && remote-priorRemote>.04 && local-priorLocal>.04 &&
            Math.Abs((remote-priorRemote)-(local-priorLocal))<.32;
        priorLocal=valid?local:-1; priorRemote=valid?remote:-1;
        return moving;
    }
}
