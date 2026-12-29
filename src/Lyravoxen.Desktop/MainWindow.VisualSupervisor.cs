using System.IO;
using Lyravoxen.Services;
using Wpf=System.Windows;
using Microsoft.Web.WebView2.Core;
namespace Lyravoxen;
public partial class MainWindow
{
    private bool _visualSupervisorRunning;

    private async void VisualSupervisor_Click(object sender,Wpf.RoutedEventArgs e)
    {
        if(_visualSupervisorRunning||_acousticReviewRunning)return;
        var v=_currentVideo;
        if(v is null||v.IsOffline)return;

        // The live YouTube surface is the primary visual source. This path is
        // read-only, works while playing or paused, and remains available for a
        // held/mismatched recording without releasing that hold or projecting.
        if(_lastPlayerState is 1 or 2)
        {
            if(YoutubePlayer.CoreWebView2 is null||!YoutubePlayer.IsVisible||
               !GospelDiscoveryProcess.ValidId(v.VideoId)||YouTubeLink.TryGetVideoId(v.Url)!=v.VideoId||
               !double.IsFinite(_playerDurationSeconds)||_playerDurationSeconds<=0||_playerDurationSeconds>21600)
            {
                StatusText.Text="Supervisão da tela ao vivo indisponível. Confira o player e a duração.";
                return;
            }

            var token=_linkCheckToken;
            var size=_maxProjectionLines;
            var session=_playerSessionId;
            var rev=StructuralEditorDraftAdapter.Revision(v,size);
            var duration=_playerDurationSeconds;
            var held=CurrentRecordingLyricsHeld;
            bool Current()=>ReferenceEquals(_currentVideo,v)&&token==_linkCheckToken&&size==_maxProjectionLines&&
                session==_playerSessionId&&StructuralEditorDraftAdapter.Revision(v,size)==rev&&
                Math.Abs(_playerDurationSeconds-duration)<=.05&&!v.IsOffline&&!_isLocalAudioPlaying&&
                !_pendingOnlineResume&&!_playbackEnded&&
                !SavedLyricsOptOutActiveForCurrentVideo&&YoutubePlayer.IsVisible&&
                YoutubePlayer.CoreWebView2 is not null&&_lastPlayerState is 1 or 2;

            _visualSupervisorRunning=true;
            try
            {
                StatusText.Text="Motor LYRAVOXEN: lendo a tela atual do YouTube em memória.";
                var stop=_gospelStop.Token;
                var core=YoutubePlayer.CoreWebView2;
                var frames=new List<SurfaceSample>(6);
                var first=Math.Clamp(_lastKnownPlaybackSeconds,0,Math.Max(0,duration-1.25));
                for(var i=0;i<6;i++)
                {
                    stop.ThrowIfCancellationRequested();
                    if(!Current()||!ReferenceEquals(core,YoutubePlayer.CoreWebView2))
                    {
                        StatusText.Text="A captura visual foi descartada porque a reprodução mudou.";
                        return;
                    }
                    using var image=new MemoryStream();
                    await core!.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,image);
                    if(image.Length is <100 or >4_000_000)
                    {
                        StatusText.Text="A captura da tela do player não produziu uma imagem válida.";
                        return;
                    }
                    frames.Add(new SurfaceSample(Math.Min(duration,first+i*.25),image.ToArray()));
                    if(i<5)await Task.Delay(250,stop);
                }

                var binding=new{recording=v.VideoId,session,revision=rev};
                var request=new{binding,frames=frames.ToArray()};
                var cards=await Task.Run(()=>ReadSurface389(request,binding,stop,AppContext.BaseDirectory,reviewOnlyFallback:true),stop);
                if(!Current())
                {
                    StatusText.Text="A captura visual foi descartada porque a reprodução mudou.";
                    return;
                }

                var distinct=cards.Select(c=>c.text.Trim()).Where(t=>t.Length>0)
                    .Distinct(StringComparer.OrdinalIgnoreCase).Take(12).ToArray();
                if(distinct.Length==0)
                {
                    StatusText.Text="Supervisão visual concluída. Nenhum texto legível nesta amostra.";
                    _visualSupervisorRunning=false;
                    AppLog.Info($"V438 live-screen review id={v.VideoId} cartões=0 held={held}");
                    Wpf.MessageBox.Show(this,
                        "O OCR não encontrou texto legível nos quadros capturados do player.\n\n"+
                    "A letra cadastrada e os tempos foram preservados. Nenhuma projeção foi enviada.",
                        "Supervisão visual do YouTube",Wpf.MessageBoxButton.OK,Wpf.MessageBoxImage.Information);
                    return;
                }

                var listing=string.Join("\n\n",distinct);
                var note=held
                    ? "A letra desta gravação continua suspensa para conferência."
                    : "Esta leitura é visual e não confirma entrada vocal.";
                if(cards.Any(card=>card.isUnconfirmedSnapshot))
                    note+="\nAmostras sem consenso entre quadros podem conter erro de OCR e exigem conferência.";
                StatusText.Text=$"Supervisão visual concluída; {distinct.Length} textos legíveis para revisão. Sem projeção.";
                _visualSupervisorRunning=false;
                AppLog.Info($"V438 live-screen review id={v.VideoId} cartões={distinct.Length} held={held}; sem autoridade vocal ou projeção");
                Wpf.MessageBox.Show(this,
                    listing+"\n\n"+note+"\nNenhum texto ou tempo foi salvo e nenhuma projeção foi enviada.",
                    "Supervisão visual do YouTube",Wpf.MessageBoxButton.OK,Wpf.MessageBoxImage.Information);
            }
            catch(OperationCanceledException)
            {
                StatusText.Text="A supervisão visual foi cancelada porque a reprodução mudou.";
            }
            catch(Exception ex)
            {
                AppLog.Error("V438 supervisão visual da tela ao vivo indisponível.",ex);
                StatusText.Text="Supervisão visual da tela ao vivo indisponível. Consulte a atividade do motor.";
                _visualSupervisorRunning=false;
                Wpf.MessageBox.Show(this,"A leitura visual não terminou. A letra e a projeção permaneceram intactas.",
                    "Supervisão visual do YouTube",Wpf.MessageBoxButton.OK,Wpf.MessageBoxImage.Warning);
            }
            finally{_visualSupervisorRunning=false;}
            return;
        }

        // A file-based accelerated scan remains available for authorized local
        // video. Its output is still a visual draft, never vocal timing.
        if(CurrentRecordingLyricsHeld)return;
        var fileToken=_linkCheckToken;
        var fileSize=_maxProjectionLines;
        var fileRevision=StructuralEditorDraftAdapter.Revision(v,fileSize);
        double fileDuration=_playerDurationSeconds;
        bool FileCurrent()=>ReferenceEquals(_currentVideo,v)&&fileToken==_linkCheckToken&&fileSize==_maxProjectionLines&&
            StructuralEditorDraftAdapter.Revision(v,fileSize)==fileRevision&&
            Math.Abs(_playerDurationSeconds-fileDuration)<=.05&&!CurrentRecordingLyricsHeld&&_lastPlayerState!=1;
        if(!double.IsFinite(fileDuration)||fileDuration<=0)
        {
            StatusText.Text="Supervisão visual indisponível: a duração do vídeo não foi confirmada.";
            AppLog.Info($"V438 live-screen review not started id={v.VideoId} reason=duration_unavailable state={_lastPlayerState}");
            return;
        }
        if(fileDuration>300)
        {
            StatusText.Text="A reprodução do YouTube terminou. Reproduza ou pause o vídeo para capturar a tela atual.";
            AppLog.Info($"V438 live-screen review not started id={v.VideoId} reason=player_not_active duration={fileDuration:F2} state={_lastPlayerState}");
            return;
        }
        var picker=new Microsoft.Win32.OpenFileDialog{Title="Vídeo local autorizado correspondente à gravação atual",Filter="Vídeo (*.mp4;*.mkv;*.webm)|*.mp4;*.mkv;*.webm",Multiselect=false};
        if(picker.ShowDialog(this)!=true||!FileCurrent())return;
        if(Wpf.MessageBox.Show(this,"Confirma que o arquivo corresponde à gravação atual e está autorizado para análise? A leitura visual não confirma o momento cantado.","Supervisão visual",Wpf.MessageBoxButton.YesNo,Wpf.MessageBoxImage.Question)!=Wpf.MessageBoxResult.Yes||!FileCurrent())return;
        _visualSupervisorRunning=true;
        try{
            StatusText.Text="Motor LYRAVOXEN: supervisão visual do arquivo local em análise.";
            var result=await VisualSupervisorProcess.RunAsync(AppContext.BaseDirectory,picker.FileName,v.VideoId,Guid.NewGuid().ToString("N"),fileRevision,fileDuration,CancellationToken.None);
            if(!FileCurrent())return;
            StatusText.Text=result.Ready?"Supervisão visual concluída; "+result.Cards.Count+" cartões para revisão.":"Supervisão visual indisponível: "+result.Reason;
            if(!result.Ready)return;
            string rows=string.Join("\n",result.Cards.Take(12).Select(c=>c.Start.ToString("F2")+" s — "+c.Text));
            Wpf.MessageBox.Show(this,rows+"\n\n"+result.Throughput.ToString("F2")+"x de análise. Tempos de exibição, não de entrada vocal. Cadastro preservado.","Motor LYRAVOXEN — supervisão visual");
        }catch(Exception ex){AppLog.Error("Falha na supervisão visual.",ex);}
        finally{_visualSupervisorRunning=false;}
    }
}
