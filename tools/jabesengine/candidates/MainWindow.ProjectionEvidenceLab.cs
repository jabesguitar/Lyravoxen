using System.IO;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Lyravoxen.Models;
using Wpf=System.Windows;

namespace Lyravoxen;

// CI-only diagnostic. Never copied into a release. Actual WPF visuals and
// actual preview/projection methods; injected clock and synthetic lyric text.
public partial class MainWindow
{
    private void InitializeProjectionEvidenceLab()
    {
        var dir=Environment.GetEnvironmentVariable("LYRAVOXEN_PROJECTION_EVIDENCE_DIR");
        if(string.IsNullOrWhiteSpace(dir)||!Path.IsPathFullyQualified(dir))return;
        Loaded+=async (_,_)=>{
            try{
                await Task.Delay(1800);
                await RunProjectionEvidenceLab(dir);
                Wpf.Application.Current.Shutdown(0);
            }catch(Exception ex){
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir,"failure.txt"),ex.ToString());
                Wpf.Application.Current.Shutdown(1);
            }
        };
    }
    private async Task RunProjectionEvidenceLab(string dir)
    {
        Directory.CreateDirectory(dir);
        _holyricsEnabled=false;
        _loadingPreferences=true;
        HolyricsEnabledBox.IsChecked=false;
        SelectComboItem(LineCountBox,"3");
        _loadingPreferences=false;
        _manualProjectionMode=false;
        _manualDraftProjectionActive=false;
        _maxProjectionLines=3;
        _cues.Clear();
        string[] lyrics={"Primeira frase\nSegunda frase\nTerceira frase","Quarta frase\nQuinta frase\nSexta frase","Rascunho de teste bloqueado","Última frase segura"};
        double[] starts={3,19,35,43};
        for(int i=0;i<starts.Length;i++)_cues.Add(new LyricCue{Seconds=starts[i],Text=lyrics[i],SectionId="lab",OccurrenceIndex=i+1,SourceLineIndex=0,NeedsReview=i==2});
        // Real menu handler with no selected record: safe early exit.
        if(_currentVideo is not null)throw new InvalidOperationException("fresh CI library required");
        PrepareAcousticReference_Click(this,new Wpf.RoutedEventArgs());
        WorkspaceTabs.SelectedIndex=0;
        // Actual independent WPF projection window, windowed on VM. No claim of two physical monitors.
        _projection=new ProjectionWindow{ShowActivated=false,Width=1280,Height=720,Left=0,Top=0};
        _projection.SetMaxLines(3);
        _projection.Show();
        var display=(Wpf.Controls.TextBlock)_projection.FindName("LyricDisplay");
        var samples=new List<object>();
        static string Flat(string text)=>string.Join(" ",text.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries));
        async Task Sample(string label,double clock,int expected)
        {
            int idx=FindActiveCue(clock);
            if(idx!=expected)throw new InvalidOperationException(label+": active index");
            _lastAutomaticCue=idx;
            if(idx>=0)PublishCueBlock(idx);else PublishProjectionOnly("");
            await Dispatcher.InvokeAsync(()=>{UpdateLayout();_projection.UpdateLayout();},System.Windows.Threading.DispatcherPriority.Render);
            await Task.Delay(150);
            string desired=expected<0||expected==2?"":lyrics[expected];
            string preview=ProjectionPreviewText.Text;
            string tel=display.Text;
            if(!string.Equals(tel,desired.Replace("\n",Environment.NewLine),StringComparison.Ordinal)||Flat(tel)!=Flat(desired)||(!string.IsNullOrEmpty(desired)&&Flat(preview)!=Flat(desired))||
               (string.IsNullOrEmpty(desired)&&preview!="Aguardando a próxima frase..."))
                throw new InvalidOperationException(label+": visual mismatch");
            // Render actual WPF content (WebView2 native surface is not part of this bitmap).
            Capture((Wpf.FrameworkElement)Content,Path.Combine(dir,label+"-operator.png"));
            Capture((Wpf.FrameworkElement)_projection.Content,Path.Combine(dir,label+"-projection.png"));
            samples.Add(new{label,clock,index=idx,preview,projection=tel,expected=desired,leadSeconds=ProjectionLeadSeconds,
                exactLineBreaks=string.Equals(tel,desired.Replace("\n",Environment.NewLine),StringComparison.Ordinal),
                displayFont=display.FontSize});
        }
        await Sample("01-before",1.99,-1);
        await Sample("02-first",2,0);
        await Sample("03-before-next",17.99,0);
        await Sample("04-next",18,1);
        await Sample("05-unreviewed",34,2);
        await Sample("06-final",42,3);
        await Sample("07-backward-seek",2,0);
        if(!_cues.Select(c=>c.Seconds).SequenceEqual(starts))throw new InvalidOperationException("canonical times changed");
        int lineSizeChecks=0;
        var glyphChecks=new List<object>();
        for(int n=1;n<=10;n++){
            _cues.Clear();
            string text=string.Join(Environment.NewLine,Enumerable.Range(1,n).Select(i=>"Frase de teste "+i));
            _cues.Add(new LyricCue{Seconds=3,Text=text,SectionId="lab-lines",OccurrenceIndex=1,SourceLineIndex=0});
            _loadingPreferences=true;
            SelectComboItem(LineCountBox,n.ToString(System.Globalization.CultureInfo.InvariantCulture));
            _loadingPreferences=false;
            if(_maxProjectionLines!=n)throw new InvalidOperationException("line control mismatch");
            _lastAutomaticCue=FindActiveCue(2);PublishCueBlock(_lastAutomaticCue);
            await Dispatcher.InvokeAsync(()=>{UpdateLayout();_projection.UpdateLayout();},System.Windows.Threading.DispatcherPriority.Render);
            if(ProjectionPreviewText.Text!=text||display.Text!=text)throw new InvalidOperationException("line preservation "+n);
            await Task.Delay(180);
            UpdateLayout();_projection.UpdateLayout();
            Capture((Wpf.FrameworkElement)Content,Path.Combine(dir,$"lines-{n:00}-operator.png"));
            var rendered=Capture((Wpf.FrameworkElement)_projection.Content,Path.Combine(dir,$"lines-{n:00}-projection.png"));
            var preview=Render((Wpf.FrameworkElement)ProjectionPreviewText.Parent);
            int previewBands=BrightBands(preview),outputBands=BrightBands(rendered);
            if(previewBands!=n||outputBands!=n)throw new InvalidOperationException($"glyph clipping {n}: preview {previewBands}, projection {outputBands}");
            glyphChecks.Add(new{n,previewBands,outputBands,previewFont=ProjectionPreviewText.FontSize,projectionFont=display.FontSize});
            lineSizeChecks++;
        }
        var report=new{verified=true,lineSizeChecks,glyphChecks,syntheticClock=true,realPlayback=false,actualWpfRendering=true,physicalDualDisplayVerified=false,
            actualDisplayCount=System.Windows.Forms.Screen.AllScreens.Length,frames=samples.Count+lineSizeChecks,menuNoRecordSafe=true,
            samples,productionIntegrated=false};
        File.WriteAllText(Path.Combine(dir,"projection-evidence.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
        _projection.Close();
    }
    private static RenderTargetBitmap Render(Wpf.FrameworkElement view)
    {
        var width=(int)Math.Ceiling(view.ActualWidth);var height=(int)Math.Ceiling(view.ActualHeight);
        if(width<=0||height<=0||width>4096||height>4096)throw new InvalidOperationException("invalid render bounds");
        var bitmap=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        bitmap.Render(view);return bitmap;
    }
    private static RenderTargetBitmap Capture(Wpf.FrameworkElement view,string path)
    {
        var bitmap=Render(view);
        var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var output=File.Create(path);encoder.Save(output);return bitmap;
    }
    private static int BrightBands(RenderTargetBitmap bmp)
    {
        int stride=bmp.PixelWidth*4;
        var bytes=new byte[stride*bmp.PixelHeight];bmp.CopyPixels(bytes,stride,0);
        int bands=0,first=-1,last=-1;
        for(int y=0;y<bmp.PixelHeight;y++){
            int bright=0;
            for(int x=0;x<bmp.PixelWidth;x++){
                int i=y*stride+x*4;
                if(bytes[i]>200&&bytes[i+1]>200&&bytes[i+2]>200&&bytes[i+3]>128)bright++;
            }
            if(bright<4)continue;
            if(first<0){first=last=y;continue;}
            if(y-last>3){if(last-first>=2)bands++;first=y;}
            last=y;
        }
        if(first>=0&&last-first>=2)bands++;
        return bands;
    }
}
