using System;
using System.IO;
using System.Diagnostics;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Lyravoxen.Services;
namespace Lyravoxen;
public partial class MainWindow
{
    private readonly LiveClockShadow _liveClockShadow=new();
    private readonly object _clockShadowWriteGate=new();
    private readonly string? _clockShadowDir=Environment.GetEnvironmentVariable("LYRAVOXEN_CLOCK_SHADOW_DIR");
    private readonly string _clockShadowRun=Guid.NewGuid().ToString("N");
    private int _clockShadowCount;
    private double _clockShadowLastWrite=-1;
    private static double ClockShadowNow()=>Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
    private void WriteClockShadow(object row)
    {
        if(string.IsNullOrWhiteSpace(_clockShadowDir)||!Path.IsPathFullyQualified(_clockShadowDir)||
           _clockShadowCount>=1800)return;
        int sequence=++_clockShadowCount;
        string path=Path.Combine(_clockShadowDir,"clock-"+_clockShadowRun+".jsonl");
        string line=JsonSerializer.Serialize(new{sequence,row})+Environment.NewLine;
        _=Task.Run(()=>{try{lock(_clockShadowWriteGate){Directory.CreateDirectory(_clockShadowDir);File.AppendAllText(path,line);}}catch{}});
    }
    private void ObserveLiveClockShadow(double seconds,int state)
    {
        if(string.IsNullOrWhiteSpace(_clockShadowDir))return;
        try{
            if(_currentVideo is null||_currentVideo.IsOffline||_pendingOnlineResume||_isLocalAudioPlaying)return;
            var session=_playerSessionId;
            var id=YouTubeLink.TryGetVideoId(_currentVideo.Url)??_currentVideo.VideoId;
            if(string.IsNullOrWhiteSpace(session)||string.IsNullOrWhiteSpace(id))return;
            var now=ClockShadowNow();
            var receipt=_liveClockShadow.Observe(session,id,_playerReady,state,seconds,_playerDurationSeconds,now);
            if(now-_clockShadowLastWrite<.5)return;
            _clockShadowLastWrite=now;
            WriteClockShadow(new{kind="time",videoId=id,session,qpcSeconds=now,seconds,state,
                duration=double.IsFinite(_playerDurationSeconds)?(double?)_playerDurationSeconds:null,
                ready=_playerReady,receipt,shadowOnly=true});
        }catch{} // observation must never interrupt playback
    }
    private void ObserveLiveClockProjectionShadow(double seconds,int index)
    {
        if(string.IsNullOrWhiteSpace(_clockShadowDir))return;
        try{
            if(_currentVideo is null||_currentVideo.IsOffline||_pendingOnlineResume||_isLocalAudioPlaying||
                index<0||index>=_cues.Count||string.IsNullOrWhiteSpace(_playerSessionId))return;
            var id=YouTubeLink.TryGetVideoId(_currentVideo.Url)??_currentVideo.VideoId;
            if(string.IsNullOrWhiteSpace(id))return;
            var now=ClockShadowNow();
            WriteClockShadow(new{kind="projection_dispatch",videoId=id,session=_playerSessionId,
                qpcSeconds=now,seconds,index,cueSeconds=_cues[index].Seconds,lead=_cues[index].Seconds-seconds,leadCap=ProjectionLeadSeconds,
                estimatedSeconds=_liveClockShadow.Estimate(_playerSessionId,id,now),
                shadowOnly=true,visualDisplayVerified=false});
        }catch{}
    }
}
