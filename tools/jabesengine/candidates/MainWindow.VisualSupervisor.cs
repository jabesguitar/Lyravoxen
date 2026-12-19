using Lyravoxen.Services;
using Wpf=System.Windows;
namespace Lyravoxen;
public partial class MainWindow
{
    private bool _visualSupervisorRunning;
    private async void VisualSupervisor_Click(object sender,Wpf.RoutedEventArgs e)
    {
        if(_visualSupervisorRunning||_acousticReviewRunning)return;
        var v=_currentVideo;if(v is null||v.IsOffline||CurrentRecordingLyricsHeld||_lastPlayerState==1)return;
        var token=_linkCheckToken;var size=_maxProjectionLines;var rev=StructuralEditorDraftAdapter.Revision(v,size);double duration=_playerDurationSeconds;
        bool Current()=>ReferenceEquals(_currentVideo,v)&&token==_linkCheckToken&&size==_maxProjectionLines&&StructuralEditorDraftAdapter.Revision(v,size)==rev&&
            Math.Abs(_playerDurationSeconds-duration)<=.05&&!CurrentRecordingLyricsHeld&&_lastPlayerState!=1;
        if(!double.IsFinite(duration)||duration<=0||duration>300)return;
        var picker=new Microsoft.Win32.OpenFileDialog{Title="Vídeo local autorizado correspondente à gravação atual",Filter="Vídeo (*.mp4;*.mkv;*.webm)|*.mp4;*.mkv;*.webm",Multiselect=false};
        if(picker.ShowDialog(this)!=true||!Current())return;
        if(Wpf.MessageBox.Show(this,"Confirma que o arquivo corresponde à gravação atual e está autorizado para análise? A leitura visual não confirma o momento cantado.","Supervisão visual",Wpf.MessageBoxButton.YesNo,Wpf.MessageBoxImage.Question)!=Wpf.MessageBoxResult.Yes||!Current())return;
        _visualSupervisorRunning=true;
        try{
            StatusText.Text="Motor LYRAVOXEN: supervisão visual em análise.";
            var result=await VisualSupervisorProcess.RunAsync(AppContext.BaseDirectory,picker.FileName,v.VideoId,Guid.NewGuid().ToString("N"),rev,duration,CancellationToken.None);
            if(!Current())return;
            StatusText.Text=result.Ready?"Supervisão visual concluída; "+result.Cards.Count+" cartões para revisão.":"Supervisão visual indisponível: "+result.Reason;
            if(!result.Ready)return;
            string rows=string.Join("\n",result.Cards.Take(12).Select(c=>c.Start.ToString("F2")+" s — "+c.Text));
            Wpf.MessageBox.Show(this,rows+"\n\n"+result.Throughput.ToString("F2")+"x de análise. Tempos de exibição, não de entrada vocal. Cadastro preservado.","Motor LYRAVOXEN — supervisão visual");
        }catch(Exception ex){AppLog.Error("Falha na supervisão visual.",ex);}
        finally{_visualSupervisorRunning=false;}
    }
}
