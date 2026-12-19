using System.IO;
using Lyravoxen.Models;
using Lyravoxen.Services;
using Wpf=System.Windows;
namespace Lyravoxen;
public partial class MainWindow
{
    // Shared preparation path (Pedidos, Próxima música, Ao vivo), advisory only.
    private readonly Dictionary<string,Task<GospelDiscoveryProcess.Result>> _gospelJobs=new(StringComparer.Ordinal);
    private readonly SemaphoreSlim _gospelSerial=new(1,1);
    private CancellationTokenSource _gospelStop=new();
    private void StopGospelDiscovery(){var old=_gospelStop;_gospelStop=new();old.Cancel();old.Dispose();}
    private Task<GospelDiscoveryProcess.Result>? QueueGospelDiscovery(string id)
    {
        if(_aiPreparationMode==AiPreparationMode.Offline||!GospelDiscoveryProcess.ValidId(id)||RecordingLyricsHoldStore.Shared.IsHeld(id))return null;
        if(_gospelJobs.TryGetValue(id,out var existing))return existing;
        if(_gospelJobs.Count>=12)return null;
        var ct=_gospelStop.Token;
        async Task<GospelDiscoveryProcess.Result> Work(){
            // Ensure registration before a synchronous failure or cache hit completes.
            await Task.Yield();
            bool entered=false;
            try{
                await _gospelSerial.WaitAsync(ct);entered=true;ct.ThrowIfCancellationRequested();
                string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen","Discovery");
                var result=await GospelDiscoveryProcess.RunAsync(AppContext.BaseDirectory,dir,id,ct);
                AppLog.Info("Descoberta musical "+id+": "+result.Reason+"; candidatos="+result.Candidates.Count+"; consultas="+result.Requests);
                return result;
            }catch(OperationCanceledException){return new(false,"cancelled",id,Array.Empty<GospelDiscoveryProcess.Candidate>(),false,0);}
            finally{if(entered)_gospelSerial.Release();_gospelJobs.Remove(id);}
        }
        var task=Work();_gospelJobs[id]=task;return task;
    }
    private bool _discoveredTextRunning;
    private async void DiscoveredTextReview_Click(object sender,Wpf.RoutedEventArgs e)
    {
        if(_discoveredTextRunning||_aiPreparationMode==AiPreparationMode.Offline)return;
        var video=_currentVideo;if(video is null||video.IsOffline||CurrentRecordingLyricsHeld||_lyricsEditorHasUnsavedChanges||
            _cues.Count!=0||video.Cues.Count!=0||!string.IsNullOrWhiteSpace(video.FullLyrics))return;
        string id=video.VideoId;int token=_linkCheckToken;
        bool Current()=>ReferenceEquals(_currentVideo,video)&&_linkCheckToken==token&&!CurrentRecordingLyricsHeld&&!_lyricsEditorHasUnsavedChanges&&
            _aiPreparationMode!=AiPreparationMode.Offline&&_cues.Count==0&&video.Cues.Count==0&&string.IsNullOrWhiteSpace(video.FullLyrics);
        _discoveredTextRunning=true;
        try{
            var job=QueueGospelDiscovery(id);if(job is null)return;
            var result=await job;if(!Current()||!result.Ready)return;
            var candidates=result.Candidates.Where(x=>x.Kind=="lyrics_candidates"&&x.CatalogueId>0&&x.HasPlain&&!x.Instrumental)
                .GroupBy(x=>x.CatalogueId).Select(x=>x.First()).ToArray();
            // Do not silently choose a conflicting composition or omit untested candidates.
            if(candidates.Length==0||candidates.Length>3){StatusText.Text="Fontes de letra insuficientes ou ambíguas; confira o catálogo.";return;}
            using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var texts=new List<LyricsPreview>();
            foreach(var c in candidates){
                if(!Current())return;
                var text=await DiscoveredTextReview.FetchAsync(c,stop.Token);
                if(text is null||!Current())return;
                texts.Add(text);
            }
            if(texts.Select(x=>x.PlainText.Replace("\r\n","\n").Trim()).Distinct(StringComparer.Ordinal).Count()!=1){
                StatusText.Text="Fontes encontradas discordam; escolha a letra correta no catálogo.";return;
            }
            var selected=texts[0];
            if(Wpf.MessageBox.Show(this,"Fonte candidata: "+selected.FoundTrack+" — "+selected.FoundArtist+
                "\n\nPreparar somente o texto para revisão? Nenhum tempo será aplicado.","Motor LYRAVOXEN",Wpf.MessageBoxButton.YesNo)!=Wpf.MessageBoxResult.Yes||!Current())return;
            _currentCatalogLyrics=selected;_currentCatalogLyricsVideoId=id;
            UseCatalogLyricsButton.Content="Revisar texto encontrado";UseCatalogLyricsButton.Visibility=Wpf.Visibility.Visible;
            StatusText.Text="Texto candidato disponível para revisão; sincronismo ainda pendente.";
        }catch(Exception ex){AppLog.Error("Falha ao preparar texto candidato.",ex);}
        finally{_discoveredTextRunning=false;}
    }
    private async void GospelDiscovery_Click(object sender,Wpf.RoutedEventArgs e)
    {
        var v=_currentVideo;if(v is null||v.IsOffline)return;
        var id=v.VideoId;var token=_linkCheckToken;
        try{
            var job=QueueGospelDiscovery(id);
            if(job is null){Wpf.MessageBox.Show(this,"Busca indisponível no modo OFFLINE, gravação suspensa ou fila cheia.","Descoberta musical");return;}
            var result=await job;
            if(_linkCheckToken!=token||!ReferenceEquals(v,_currentVideo)||_aiPreparationMode==AiPreparationMode.Offline)return;
            var shortlist=result.Candidates.Where(x=>x.Kind=="vocal_ref_candidates"&&x.Difference.HasValue&&x.Difference.Value<=5).OrderBy(x=>x.Difference).Take(6).ToArray();
            string near=shortlist.Length==0?"":"\n\nReferências próximas em duração (não verificadas):\n"+string.Join("\n",shortlist.Select(x=>x.Title+" — "+x.ReferenceId+" · diferença "+x.Difference+" s"));
            string body=result.Ready
                ? (result.Candidates.Count==0?"Nenhuma fonte candidata localizada.":string.Join("\n",result.Candidates.Take(12).Select(x=>x.Title+" — "+x.Detail)))+"\n\nEstado: "+result.Reason+"; consultas: "+result.Requests+"\nFontes para revisão. Duração e álbum são pistas, não prova de sincronismo. Nenhuma alteração de letra ou projeção."
                :"Descoberta indisponível: "+result.Reason;
            Wpf.MessageBox.Show(this,body+near,"Motor LYRAVOXEN — fontes musicais");
        }catch(Exception ex){AppLog.Error("Falha na descoberta musical.",ex);}
    }
}
