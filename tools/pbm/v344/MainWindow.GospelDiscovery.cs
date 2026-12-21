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
    private readonly HashSet<string> _automaticRunning=new(StringComparer.Ordinal);
    private CancellationTokenSource _gospelStop=new();
    private readonly Dictionary<string,(DateTime Created,string? Revision,int Size,AutomaticMusicPreparation.Result Result)> _automaticMusic=new(StringComparer.Ordinal);
    private readonly Dictionary<string,(LibraryVideo? Snapshot,int Size,bool NeedText,LyricsPreview? Text)> _automaticInputs=new(StringComparer.Ordinal);
    private void QueueAutomaticMusic(string id,LyricsPreview preview,IEnumerable<LibraryFolder> folders)
    {
        if(_aiPreparationMode==AiPreparationMode.Offline||!GospelDiscoveryProcess.ValidId(id)||RecordingLyricsHoldStore.Shared.IsHeld(id))return;
        if(_gospelJobs.Count>=12&&!_gospelJobs.ContainsKey(id))return;
        var matches=folders.SelectMany(f=>f.Videos).Where(v=>v.VideoId==id).Distinct().Take(2).ToArray();
        if(matches.Length>1)return; // ambiguous library identity: do not manufacture a snapshot
        var source=matches.Length==1?matches[0]:_permanentLyrics?.Find(id,"https://www.youtube.com/watch?v="+id);
        if(source is not null&&(source.VideoId!=id||source.IsOffline||RecordingLyricsHoldStore.Shared.IsRecordBlocked(source)))return;
        var v=source is null?null:LyricsEditorDraft.CreatePreparationSnapshot(source);
        if(!AutomaticMusicPreparation.NeedsCooperative(id,preview,v,_maxProjectionLines))return;
        var revision=v is null?null:AcousticEditorStage.Revision(v);
        if(_automaticMusic.TryGetValue(id,out var done)&&done.Revision==revision&&done.Size==_maxProjectionLines&&DateTime.UtcNow-done.Created<TimeSpan.FromSeconds(90))return;
        _automaticMusic.Remove(id);
        if(!_automaticInputs.ContainsKey(id)&&!_automaticRunning.Contains(id)){
            bool needText=v is null||string.IsNullOrWhiteSpace(v.FullLyrics)||AcousticEditorStage.Canonical(v,_maxProjectionLines).Count==0;
            var candidate=needText?AutomaticMusicPreparation.ReviewTextFromPreview(id,preview):null;
            _automaticInputs[id]=(v,_maxProjectionLines,needText,candidate);
            AppLog.Info("V344 texto antecipado "+id+": "+(candidate is null?"requires_discovery":"cached_candidate"));
            AppLog.Info("V341 preparação antecipada enfileirada "+id+"; origem="+(source is null?"catalogo":matches.Length==1?"biblioteca":"arquivo")+"; tempos="+preview.CueCount);
        }
        _=QueueGospelDiscovery(id,true);
    }
    private void StopGospelDiscovery(){var old=_gospelStop;_gospelStop=new();old.Cancel();old.Dispose();_automaticMusic.Clear();_automaticInputs.Clear();}
    private Task<GospelDiscoveryProcess.Result>? QueueGospelDiscovery(string id,bool allowLocal=false)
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
                // Try existing, authorized local evidence before network lookup.
                // Do not skip discovery for manually requested source searches.
                if(allowLocal&&_automaticInputs.TryGetValue(id,out var early)&&early.Snapshot is {} local&&
                   !early.NeedText&&File.Exists(AutomaticMusicPreparation.ManifestPath(Path.GetDirectoryName(dir)!,id))){
                    _automaticRunning.Add(id);
                    var prepared=await AutomaticMusicPreparation.RunLocalAsync(AppContext.BaseDirectory,Path.GetDirectoryName(dir)!,id,local,early.Size,ct);
                    ct.ThrowIfCancellationRequested();
                    if(!RecordingLyricsHoldStore.Shared.IsHeld(id)&&prepared.State is "timing_review_ready" or "timing_partial_review_available" or "existing_timeline_preserved"){
                        if(_automaticMusic.Count>=24)_automaticMusic.Remove(_automaticMusic.OrderBy(x=>x.Value.Created).First().Key);
                        _automaticMusic[id]=(DateTime.UtcNow,AcousticEditorStage.Revision(local),early.Size,prepared);
                        _automaticInputs.Remove(id);
                        AppLog.Info("V342 preparação local antecipada "+id+": "+prepared.State+"; segundos="+prepared.Seconds.ToString("F2",System.Globalization.CultureInfo.InvariantCulture));
                        // Return an explicit local receipt, not a fabricated online catalogue result.
                        return new(true,"local_association_prepared",id,Array.Empty<GospelDiscoveryProcess.Candidate>(),true,0);
                    }
                    _automaticRunning.Remove(id);
                }
                var result=await GospelDiscoveryProcess.RunAsync(AppContext.BaseDirectory,dir,id,ct);
                AppLog.Info("Descoberta musical "+id+": "+result.Reason+"; candidatos="+result.Candidates.Count+"; consultas="+result.Requests);
                if(_automaticInputs.Remove(id,out var input)&&!ct.IsCancellationRequested){
                    _automaticRunning.Add(id);
                    var auto=await AutomaticMusicPreparation.RunWithPreviewAsync(AppContext.BaseDirectory,Path.GetDirectoryName(dir)!,id,result,input.Snapshot,input.Size,input.NeedText,input.Text,ct);
                    if(!ct.IsCancellationRequested&&!RecordingLyricsHoldStore.Shared.IsHeld(id)){
                        if(_automaticMusic.Count>=24)_automaticMusic.Remove(_automaticMusic.OrderBy(x=>x.Value.Created).First().Key);
                        _automaticMusic[id]=(DateTime.UtcNow,input.Snapshot is null?null:AcousticEditorStage.Revision(input.Snapshot),input.Size,auto);
                        AppLog.Info("Preparação cooperativa "+id+": "+auto.State+"; segundos="+auto.Seconds.ToString("F2",System.Globalization.CultureInfo.InvariantCulture));
                        if(_currentVideo is {} active&&active.VideoId==id&&
                           !_lyricsEditorHasUnsavedChanges&&!CurrentRecordingLyricsHeld&&_lastPlayerState!=1){
                            if(AutomaticMusicPreparation.CanOpen(auto,active,_maxProjectionLines,_playerDurationSeconds))
                                StatusText.Text="Motor LYRAVOXEN: tempos preparados. Abra a revisão acústica para conferir.";
                            else if(AutomaticMusicPreparation.CanInspectPartial(auto,active,_maxProjectionLines,_playerDurationSeconds))
                                StatusText.Text="Motor LYRAVOXEN: evidência parcial preservada; sincronismo completo ainda pendente.";
                        }
                    }
                }
                return result;
            }catch(OperationCanceledException){return new(false,"cancelled",id,Array.Empty<GospelDiscoveryProcess.Candidate>(),false,0);}
            finally{if(entered)_gospelSerial.Release();_gospelJobs.Remove(id);_automaticInputs.Remove(id);_automaticRunning.Remove(id);}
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
            var result=await job;
            if(result.Reason=="local_association_prepared"){job=QueueGospelDiscovery(id);if(job is null)return;result=await job;}if(!Current()||!result.Ready)return;
            var candidates=AutomaticMusicPreparation.TextCandidates(result);
            // Do not silently choose a conflicting composition or omit untested candidates.
            bool hasCached=_automaticMusic.TryGetValue(id,out var pre)&&DateTime.UtcNow-pre.Created<TimeSpan.FromSeconds(90)&&pre.Result.State=="text_review_ready"&&pre.Result.Text is not null;
            if(candidates.Count==0&&!hasCached){StatusText.Text="Fontes de letra insuficientes ou ambíguas; confira o catálogo.";return;}
            using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var texts=new List<LyricsPreview>();
            if(_automaticMusic.TryGetValue(id,out var cached)&&DateTime.UtcNow-cached.Created<TimeSpan.FromSeconds(90)&&cached.Result.Text is {} ready)texts.Add(ready);
            else foreach(var c in candidates){
                if(!Current())return;
                var text=await DiscoveredTextReview.FetchAsync(c,stop.Token);
                if(text is null||!Current())return;
                texts.Add(text);
            }
            var selected=AutomaticMusicPreparation.Consensus(texts);
            if(selected is null){
                StatusText.Text="Fontes encontradas discordam; escolha a letra correta no catálogo.";return;
            }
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
            if(result.Reason=="local_association_prepared"){job=QueueGospelDiscovery(id);if(job is null)return;result=await job;}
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
