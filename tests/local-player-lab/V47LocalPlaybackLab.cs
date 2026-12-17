using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Lyravoxen.Models;
namespace Lyravoxen;
public partial class MainWindow
{
    // Compiled only in an isolated CI checkout, never shipped to operators.
    private async Task RunV46LocalPlaybackLabAsync(string root)
    {
        var rows=new List<object>(); var observed=new HashSet<string>();
        bool ended=false,mirror=false,closedMirror=false; string? failure=null;
        var events=new List<string>(); var samples=new List<object>();
        LocalAudioPlayer.MediaOpened+=(_,_)=>events.Add("MediaOpened");
        LocalAudioPlayer.MediaFailed+=(_,e)=>events.Add("MediaFailed:"+e.ErrorException?.Message);
        LocalAudioPlayer.MediaEnded+=(_,_)=>events.Add("MediaEnded");
        try
        {
            var file=Path.Combine(root,"instrumental.wav");
            if (!File.Exists(file)||new FileInfo(file).Length<10000) throw new Exception("audio missing");
            // Original test labels, NOT musical lyrics or automatically approved timings.
            var cues=new List<LyricCue>{new(){Seconds=3,Text="Marcador um"},new(){Seconds=7,Text="Marcador dois"},new(){Seconds=11,Text="Marcador três"}};
            var video=new LibraryVideo{VideoId="V46LAB00001",Title="Ensaio instrumental",TrackName="Ensaio instrumental",IsOffline=true,LocalPath=file,Format="wav",FullLyrics=string.Join("\n",cues.Select(x=>x.Text)),Cues=cues};
            WorkspaceTabs.SelectedIndex=0;
            LineCountBox.SelectedIndex=0;
            _maxProjectionLines=1;
            await Task.Delay(300);
            EnsureProjectionWindow(activate:false);
            PlayLocalAudio(video,0);
            events.Add("after-play:"+StatusText.Text);
            var nextSample=DateTime.UtcNow;
            var deadline=DateTime.UtcNow.AddSeconds(35);
            while(DateTime.UtcNow<deadline)
            {
                await Task.Delay(40);
                var seconds=LocalAudioPlayer.Position.TotalSeconds;
                if(DateTime.UtcNow>=nextSample)
                {
                    samples.Add(new{seconds,playing=_isLocalAudioPlaying,pending=_pendingLocalSeek,cues=_cues.Count,held=CurrentRecordingLyricsHeld,manual=_manualProjectionMode,recognizing=_automaticLyricsActive,visible=LocalAudioPlayer.IsVisible,source=LocalAudioPlayer.Source is not null,status=StatusText.Text});
                    nextSample=DateTime.UtcNow.AddSeconds(2);
                }
                if(_isLocalAudioPlaying&&_currentProjectedLyric.Length>0&&observed.Add(_currentProjectedLyric))
                {
                    var expected=cues.SingleOrDefault(x=>x.Text==_currentProjectedLyric)??throw new Exception("unexpected projected text");
                    var actual=(_projection?.FindName("LyricDisplay") as TextBlock)?.Text;
                    if(actual!=expected.Text)throw new Exception("physical output text mismatch");
                    var lead=expected.Seconds-seconds;
                    rows.Add(new{label=expected.Text,seconds,lead,outputMatches=true});
                    if(lead<.55||lead>1.10)throw new Exception("projection lead out of range");
                }
                if(!mirror&&observed.Count>=1)
                {
                    OpenAiStudioWorkspace();
                    await Task.Delay(400);
                    // Verify the actual mirror uses the same live ProjectionWindow visual.
                    var rectangles=Descendants(AiWorkspaceHost).OfType<System.Windows.Shapes.Rectangle>();
                    mirror=rectangles.Any(x=>x.Fill is VisualBrush brush&&ReferenceEquals(brush.Visual,_projection?.Content));
                    if(!mirror)throw new Exception("live projection mirror not attached");
                }
                if(observed.Count==3)break;
            }
            if(observed.Count!=3||!mirror)throw new Exception("local clock or projection incomplete");
            _projection?.Close();
            await Task.Delay(350);
            closedMirror=Descendants(AiWorkspaceHost).OfType<System.Windows.Shapes.Rectangle>().All(x=>x.Fill is not VisualBrush);
            if(!closedMirror)throw new Exception("stale projection mirror");
            LocalAudioPlayer.Stop(); EndPlayback("Laboratório encerrado");
            ended=!_isLocalAudioPlaying&&string.IsNullOrEmpty(_currentProjectedLyric);
            if(!ended)throw new Exception("local stop did not clear projection");
        }
        catch(Exception ex){failure=ex.Message;}
        finally
        {
            try{LocalAudioPlayer.Stop();_projection?.Close();}catch{}
            var report=new{passed=failure is null,transitions=rows,mirror,closedMirror,ended,failure,events,samples,actualLocalPlayer=true,realInstrumentalAudio=true,controlledMarkers=true,realLyricsVerified=false};
            File.WriteAllText(Path.Combine(root,"v46-local.json"),JsonSerializer.Serialize(report));
            System.Windows.Application.Current.Shutdown(failure is null?0:1);
        }
    }
    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(root);i++)
        {
            var child=VisualTreeHelper.GetChild(root,i);
            yield return child;
            foreach(var descendant in Descendants(child))yield return descendant;
        }
    }
}