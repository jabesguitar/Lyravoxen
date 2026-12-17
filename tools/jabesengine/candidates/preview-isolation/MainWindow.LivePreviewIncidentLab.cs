using System.IO;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Lyravoxen.Models;
using Wpf=System.Windows;
namespace Lyravoxen;

public partial class MainWindow
{
    // CI-only field incident regression, synthetic text, no real player.
    private void InitializeLivePreviewIncidentLab()
    {
        var dir=Environment.GetEnvironmentVariable("LYRAVOXEN_PREVIEW_INCIDENT_DIR");
        if(string.IsNullOrWhiteSpace(dir)||!Path.IsPathFullyQualified(dir))return;
        Loaded+=async (_,_)=>{
            try{
                await Task.Delay(1800);
                Directory.CreateDirectory(dir);
                if(_currentVideo!=null)throw new InvalidOperationException("isolated test account required");
                _holyricsEnabled=false;_maxProjectionLines=3;
                OpenLocalProjection_Click(this,new Wpf.RoutedEventArgs());
                var display=(Wpf.Controls.TextBlock)_projection!.FindName("LyricDisplay");
                void Check(bool condition,string reason){if(!condition)throw new InvalidOperationException(reason);}
                var wrong=new LyricsEditorCard{Text="Texto de outra composição - controle",SectionId="wrong",OccurrenceIndex=1};
                _currentVideo=new LibraryVideo{VideoId="M0phH2a8iFw",TrackName="Chuva de Verão",Artist="Abdias Guilherme",FullLyrics="Controle de letra incompatível"};
                Check(CurrentRecordingLyricsHeld,"known rejected fixture must be held");
                _cues.Clear();PublishProjectionOnly("");
                _lyricsEditorCards.Clear();_lyricsEditorCards.Add(wrong);LyricsLineCardsList.SelectedItem=wrong;
                Check(ProjectionPreviewText.Text=="Aguardando a próxima frase..."&&display.Text=="","held selection leaked into live preview");
                ProjectLyricsEditorCard(wrong);
                Check(ProjectionPreviewText.Text=="Aguardando a próxima frase..."&&display.Text=="","held manual output leaked");
                await Dispatcher.InvokeAsync(()=>UpdateLayout(),System.Windows.Threading.DispatcherPriority.Render);
                CaptureIncident((Wpf.FrameworkElement)Content,Path.Combine(dir,"held-operator.png"));
                CaptureIncident((Wpf.FrameworkElement)_projection.Content,Path.Combine(dir,"held-output.png"));
                _currentVideo=new LibraryVideo{VideoId="FIXTURE0001",TrackName="Controle",Artist="Autor"};
                Check(!CurrentRecordingLyricsHeld,"valid fixture blocked");
                _manualProjectionMode=false;_cues.Add(new LyricCue{Seconds=3,Text="Frase correta de controle",IsManual=true});
                _lastAutomaticCue=FindActiveCue(2);PublishCueBlock(_lastAutomaticCue);
                Check(ProjectionPreviewText.Text=="Frase correta de controle"&&display.Text=="Frase correta de controle","valid projection absent");
                var alternate=new LyricsEditorCard{Text="Outro cartão não projetado",SectionId="other",OccurrenceIndex=1};
                _lyricsEditorCards.Add(alternate);LyricsLineCardsList.SelectedItem=alternate;
                Check(ProjectionPreviewText.Text=="Frase correta de controle"&&display.Text=="Frase correta de controle","editor selection changed live output");
                _lyricsEditorCards.Clear();
                Check(ProjectionPreviewText.Text=="Frase correta de controle"&&display.Text=="Frase correta de controle","editor clear changed live output");
                await Dispatcher.InvokeAsync(()=>UpdateLayout(),System.Windows.Threading.DispatcherPriority.Render);
                CaptureIncident((Wpf.FrameworkElement)Content,Path.Combine(dir,"valid-operator.png"));
                CaptureIncident((Wpf.FrameworkElement)_projection.Content,Path.Combine(dir,"valid-output.png"));
                PublishProjectionOnly("");
                Check(display.Text=="","output clear");
                File.WriteAllText(Path.Combine(dir,"result.json"),JsonSerializer.Serialize(new{verified=true,heldSelectionBlocked=true,heldManualBlocked=true,validOutput=true,editorSelectionIsolated=true,editorClearIsolated=true,outputCleared=true,synthetic=true,realPlayback=false,physicalDisplay=false}));
                _projection.Close();Wpf.Application.Current.Shutdown(0);
            }catch(Exception ex){Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"failure.txt"),ex.ToString());Wpf.Application.Current.Shutdown(1);}
        };
    }
    private static void CaptureIncident(Wpf.FrameworkElement view,string path)
    {
        int w=(int)Math.Ceiling(view.ActualWidth),h=(int)Math.Ceiling(view.ActualHeight);
        if(w<=0||h<=0||w>4096||h>4096)throw new InvalidOperationException("render bounds");
        var bitmap=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);bitmap.Render(view);
        var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var output=File.Create(path);encoder.Save(output);
    }
}
