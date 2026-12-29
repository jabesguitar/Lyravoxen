using System;
namespace Lyravoxen.Services;
// Experimental observation only. Position is never sent to the player or projection.
internal sealed class LiveClockShadow
{
    internal sealed record Receipt(string Reason, bool Usable, double? Estimate, double? Rate, double? ResidualMs);
    private string? _session,_id;
    private double _time,_pos,_duration;
    private int _state;
    private bool _have;
    private double? _rate;
    internal Receipt Observe(string session,string id,bool ready,int state,double pos,double duration,double now)
    {
        if(string.IsNullOrWhiteSpace(session)||string.IsNullOrWhiteSpace(id)||!ready||
            !double.IsFinite(pos)||!double.IsFinite(duration)||!double.IsFinite(now)||
            pos<0||duration<=0||pos>duration+.05||now<0||state is not (0 or 1 or 2 or 3 or 5 or -1))
        { _have=false;_rate=null;return new("invalid",false,null,null,null); }
        var fresh=!_have||_session!=session||_id!=id;
        if(!fresh&&now<=_time)return new("out_of_order",false,null,null,null);
        var dt=fresh?0:now-_time;
        var delta=fresh?0:pos-_pos;
        var stable=!fresh&&state==1&&_state==1&&dt<=1.5&&
            Math.Abs(duration-_duration)<=1&&delta>=0&&delta<=4*dt+.15;
        double? residual=stable&&_rate.HasValue?(pos-(_pos+_rate.Value*dt))*1000:null;
        var measured=stable&&dt>=.04?delta/dt:double.NaN;
        var plausible=double.IsFinite(measured)&&measured>=.25&&measured<=4;
        string reason=fresh?"new_session":state!=1?"not_playing":!stable?"discontinuity":!plausible?"no_rate_evidence":"observed";
        _session=session;_id=id;_time=now;_pos=pos;_duration=duration;_state=state;_have=true;
        _rate=plausible?measured:null;
        return new(reason,_rate.HasValue,_rate.HasValue?pos:null,_rate,residual);
    }
    internal double? Estimate(string session,string id,double now)
    {
        if(!_have||_session!=session||_id!=id||_state!=1||!_rate.HasValue||
            !double.IsFinite(now)||now<_time||now-_time>.5)return null;
        return Math.Min(_duration,_pos+_rate.Value*(now-_time));
    }
}
