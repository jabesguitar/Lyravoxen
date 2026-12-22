"""Apply after assembly of the V388 sources, before build. No edits to media or saved timestamps."""
from pathlib import Path
import sys, subprocess, tempfile, shutil
src=Path(sys.argv[1] if len(sys.argv)>1 else "src/Lyravoxen.Desktop")
def patch(name,old,new,count=1):
    p=src/name
    s=p.read_text(encoding="utf-8-sig")
    if s.count(old)!=count: raise RuntimeError(f"{p} anchor {old!r} occurs {s.count(old)} times")
    p.write_text(s.replace(old,new),encoding="utf-8")
policy=r'''
namespace Lyravoxen.Models;

// Only exact validated profiles admitted by the existing source/recording gates.
// Never infer word ends from captions, text length or the spacing of cue starts.
internal sealed class AdaptivePhraseClock
{
    private readonly (string Text,double Start,double End)[] lines;
    private AdaptivePhraseClock((string,double,double)[] lines) => this.lines=lines;
    private static string Key(string s) => new string(s.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
    internal static AdaptivePhraseClock? FromValidated(IReadOnlyList<LyricCue> cues, IReadOnlyList<WordCue> words)
    {
        if (cues.Count==0 || words.Count==0) return null;
        var rows=new (string,double,double)[cues.Count];
        int w=0;
        double prior=0;
        for(int i=0;i<cues.Count;i++)
        {
            var cue=cues[i];
            if(!CueTimeline.IsAutomaticProjectionEligible(cue) || !double.IsFinite(cue.Seconds) ||
               cue.Seconds<prior || w>=words.Count || Math.Abs(cue.Seconds-words[w].StartSeconds)>.12) return null;
            var line=Key(cue.Text);
            if(line.Length==0) return null;
            int offset=0;
            while(offset<line.Length)
            {
                if(w>=words.Count) return null;
                var word=words[w++];
                if(!word.IsValid || word.StartSeconds<prior || word.Confidence<.82) return null;
                var token=Key(word.Text);
                if(token.Length==0 || !line.AsSpan(offset).StartsWith(token.AsSpan(),StringComparison.Ordinal)) return null;
                offset+=token.Length;
                prior=word.EndSeconds;
            }
            if(prior<=cue.Seconds) return null;
            rows[i]=(cue.Text,cue.Seconds,prior);
        }
        return w==words.Count ? new AdaptivePhraseClock(rows) : null;
    }
    internal bool Matches(IReadOnlyList<LyricCue> cues)
    {
        if(cues.Count!=lines.Length) return false;
        for(int i=0;i<lines.Length;i++)
            if(cues[i].Seconds!=lines[i].Start || cues[i].Text!=lines[i].Text ||
                !CueTimeline.IsAutomaticProjectionEligible(cues[i])) return false;
        return true;
    }
    // Experimental defaults. Cap the advance at half of the actual free interval.
    internal static int Active(IReadOnlyList<LyricCue> cues,double time,AdaptivePhraseClock? map,
        double cap=1.0,double pause=3.0)
    {
        if(!double.IsFinite(time) || time<0 || cues.Count==0) return -1;
        int i=CueTimeline.FindActiveIndex(cues,time,0);
        if(i<0) return time>=cues[0].Seconds-Math.Min(cap,cues[0].Seconds*.5) ? 0 : -1;
        if(map==null || !map.Matches(cues)) return i; // unknown end: hold until next onset
        double end=map.lines[i].End;
        if(time<end) return i;
        if(i+1==cues.Count) return -1;
        double next=cues[i+1].Seconds;
        double free=next-end;
        if(time>=next-Math.Min(cap,free*.5)) return i+1;
        return free>=pause ? -1 : i;
    }
    internal static string Page(IReadOnlyList<LyricCue> cues,int index,int count,AdaptivePhraseClock? map,
        double pause=3.0)
    {
        if(index<0 || index>=cues.Count) return "";
        if(map==null || !map.Matches(cues)) return CueTimeline.BuildAutomaticProjectionBlock(cues,index,count);
        int a=index,b=index+1;
        while(a>0 && cues[a].Seconds-map.lines[a-1].End<pause) --a;
        while(b<cues.Count && cues[b].Seconds-map.lines[b-1].End<pause) ++b;
        return CueTimeline.BuildAutomaticProjectionBlock(cues.Skip(a).Take(b-a).ToArray(),index-a,count);
    }
}
'''
tests=r'''
using Lyravoxen.Models;
var cues=new[]{new LyricCue{Text="Primeira frase",Seconds=3},new LyricCue{Text="Última",Seconds=9}};
var words=new[]{new WordCue{Text="Primeira",StartSeconds=3,EndSeconds=4},
    new WordCue{Text="frase",StartSeconds=4,EndSeconds=5},new WordCue{Text="última",StartSeconds=9,EndSeconds=11}};
void Check(bool ok){if(!ok)throw new Exception("Adaptive lyrics regression");}
foreach(double gap in new[]{2d,3d,4d})
foreach(double cap in new[]{.2,.4,.6,1d})
{
    words[1].EndSeconds=9-gap;
    var clock=AdaptivePhraseClock.FromValidated(cues,words);
    Check(clock!=null);
    int At(double t)=>AdaptivePhraseClock.Active(cues,t,clock,cap);
    Check(At(0)==-1 && At(3-cap)==0 && At(9-gap-.001)==0);
    Check(At(9-cap-.001)==(gap>=3?-1:0) && At(9-cap)==1);
    Check(At(10.999)==1 && At(11)==-1 && At(4)==0);
    Check(AdaptivePhraseClock.Page(cues,0,4,clock).Contains("Última")== (gap<3));
    Check(AdaptivePhraseClock.Active(cues,8.99,null,cap)==0);
}
// Verified long instrumental gap: remain blank even when page size changes.
words[1].EndSeconds=5;
var solo=AdaptivePhraseClock.FromValidated(cues,words);
Check(solo!=null);
foreach(int size in Enumerable.Range(1,10)){
    Check(AdaptivePhraseClock.Active(cues,6.5,solo)==-1);
    Check(AdaptivePhraseClock.Page(cues,-1,size,solo)=="");
    Check(AdaptivePhraseClock.Page(cues,0,size,solo)=="Primeira frase");
    Check(AdaptivePhraseClock.Page(cues,1,size,solo)=="Última");
}
Check(AdaptivePhraseClock.Active(cues,6.5,null)==0); // no invented instrumental boundary
Console.WriteLine("V428 verified instrumental gap and 10 page sizes; unknown evidence holds previous line.");
words[1].EndSeconds=8.9;
var tight=AdaptivePhraseClock.FromValidated(cues,words);
Check(tight!=null && AdaptivePhraseClock.Active(cues,8.91,tight)==0 && AdaptivePhraseClock.Active(cues,8.96,tight)==1);
cues[1].Text="outra";
Check(AdaptivePhraseClock.FromValidated(cues,words)==null && AdaptivePhraseClock.Active(cues,8.96,tight)==0);
Console.WriteLine("Adaptive 3x4 synthetic matrix passed; tight gap, seek, stale text, final word and pagination. No physical evidence.");
'''
with tempfile.TemporaryDirectory() as path:
    tmp=Path(path)
    for name in ("LyricCue.cs","WordCue.cs","CueTimeline.cs"):
        shutil.copy(src/"Models"/name,tmp/name)
    (tmp/"AdaptivePhraseClock.cs").write_text(policy,encoding="utf-8")
    (tmp/"Program.cs").write_text(tests,encoding="utf-8")
    (tmp/"Test.csproj").write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><NuGetAudit>false</NuGetAudit></PropertyGroup></Project>')
    subprocess.run(["dotnet","run","--project","Test.csproj"],cwd=tmp,check=True)
(src/"Models/AdaptivePhraseClock.cs").write_text(policy,encoding="utf-8")
patch("MainWindow.AiPreparationIntegration.cs","_activeWordCues = words;", """_activeWordCues = words;
                BindAdaptiveProfile(words);""",2)
main="MainWindow.xaml.cs"
patch(main,"    private int FindActiveCue(double playbackSeconds)",r'''    private AdaptivePhraseClock? _validatedPhrases;
    private LibraryVideo? _phraseOwner;
    private string? _phraseSession, _phraseSource, _phraseLyrics;
    private bool _phraseIsLocal;
    private void BindAdaptiveProfile(IReadOnlyList<WordCue> words)
    {
        _validatedPhrases = AdaptivePhraseClock.FromValidated(_cues,words);
        _phraseOwner = _currentVideo;
        _phraseSession = _playerSessionId;
        _phraseSource = _currentVideo?.VideoId;
        _phraseLyrics = _currentVideo?.FullLyrics;
        _phraseIsLocal = _isLocalAudioPlaying;
        if (_validatedPhrases!=null) _lastAutomaticCue = -2;
    }
    private AdaptivePhraseClock? ActivePhrases =>
        _currentVideo!=null && ReferenceEquals(_phraseOwner,_currentVideo) &&
        _phraseSource==_currentVideo.VideoId && _phraseSession==_playerSessionId &&
        _phraseIsLocal==_isLocalAudioPlaying && _phraseLyrics==_currentVideo.FullLyrics &&
        !_lyricsEditorHasUnsavedChanges && !SavedLyricsOptOutActiveForCurrentVideo
        ? _validatedPhrases : null;

    private int FindActiveCue(double playbackSeconds)''')
patch(main,"CueTimeline.FindActiveIndex(_cues, playbackSeconds, ProjectionLeadSeconds);",
    "AdaptivePhraseClock.Active(_cues, playbackSeconds, ActivePhrases, ProjectionLeadSeconds);")
patch(main,"CueTimeline.BuildAutomaticProjectionBlock(_cues, activeCueIndex, _maxProjectionLines);",
    "AdaptivePhraseClock.Page(_cues, activeCueIndex, _maxProjectionLines, ActivePhrases);")
patch(main,"_lastAutomaticCue = -1;\n                PublishProjectionOnly(\"\");\n            }\n            return;\n        }\n        if (cueIndex != _lastAutomaticCue)",
    "_lastAutomaticCue = -1;\n                PublishCueBlock(-1);\n            }\n            return;\n        }\n        if (cueIndex != _lastAutomaticCue)")
# A line-count refresh or seek into an instrumental pause must not retain stale text.
# Do not interfere with explicit manual or in-progress draft projection.
patch(main,"""        var activeIndex = _manualProjectionMode ? _manualCueIndex : FindActiveCue(GetPlaybackSeconds());
        if (activeIndex < 0) return;
        _lastAutomaticCue = activeIndex;""","""        var activeIndex = _manualProjectionMode ? _manualCueIndex : FindActiveCue(GetPlaybackSeconds());
        if (activeIndex < 0)
        {
            if (!_manualProjectionMode && !_manualDraftProjectionActive && !_automaticLyricsActive)
            {
                _lastAutomaticCue = -1;
                PublishCueBlock(-1);
            }
            return;
        }
        _lastAutomaticCue = activeIndex;""")
shadow=src/"MainWindow.LiveClockShadow.cs"
if shadow.exists():
    patch(shadow.name,"lead=ProjectionLeadSeconds,","lead=_cues[index].Seconds-seconds,leadCap=ProjectionLeadSeconds,")
