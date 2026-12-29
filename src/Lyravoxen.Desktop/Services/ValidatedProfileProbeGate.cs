using System;
namespace Lyravoxen.Services;
internal sealed class ValidatedProfileProbeGate
{
    private string _key="";
    private bool _running,_done;
    private int _attempts;
    private long _next;
    internal string Status {get;private set;}="aguardando consulta";
    public bool TryBegin(string key,long now)
    {
        if(_running)return false;
        if(!string.Equals(key,_key,StringComparison.Ordinal)){
            _key=key;_done=false;_attempts=0;_next=0;Status="aguardando consulta";
        }
        if(_done||_attempts>=3||now<_next)return false;
        _running=true;_attempts++;Status="consultando perfil local · tentativa "+_attempts+"/3";
        return true;
    }
    public void Complete(string key,bool done,long now)
    {
        if(!_running||!string.Equals(key,_key,StringComparison.Ordinal))return;
        _running=false;_done=done;_next=now+30000;
        Status=done?"consulta concluída (conferir estado do sincronismo)":
            _attempts>=3?"sem perfil recuperado após 3 consultas":"sem perfil recuperado; nova consulta após 30 s";
    }
}
