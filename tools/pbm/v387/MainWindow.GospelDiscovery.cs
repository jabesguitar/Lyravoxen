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
    private readonly Dictionary<string,Task<AutomaticMusicPreparation.Result>> _replacementJobs=new(StringComparer.Ordinal);
    private readonly Dictionary<string,(string Key,DateTime Created,AutomaticMusicPreparation.Result Result)> _replacementResults=new(StringComparer.Ordinal);
    private Task<AutomaticMusicPreparation.Result>? QueueReplacementDiscovery(string id,LibraryVideo? source)
    {
        if(_aiPreparationMode==AiPreparationMode.Offline||!GospelDiscoveryProcess.ValidId(id))return null;
        var key=RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,source);
        if(key is null)return null;
        if(_replacementResults.TryGetValue(id,out var done)&&done.Key==key&&DateTime.UtcNow-done.Created<TimeSpan.FromSeconds(90))
            return Task.FromResult(done.Result);
        if(_replacementJobs.TryGetValue(id,out var pending))return pending;
        if(_replacementJobs.Count+_gospelJobs.Count>=12)return null;
        var ct=_gospelStop.Token;
        async Task<AutomaticMusicPreparation.Result> Work(){
            await Task.Yield();
            bool entered=false;
            try{
                await _gospelSerial.WaitAsync(ct);entered=true;
                var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen","Discovery");
                var result=await AutomaticMusicPreparation.RunReplacementAsync(AppContext.BaseDirectory,dir,id,source,ct);
                if(!ct.IsCancellationRequested&&RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,source)==key){
                    if(_replacementResults.Count>=24)_replacementResults.Remove(_replacementResults.OrderBy(x=>x.Value.Created).First().Key);
                    _replacementResults[id]=(key,DateTime.UtcNow,result);
                    if(_requestsWindow?.IsVisible==true)RefreshRequestsWindow();
                    AppLog.Info("V386 busca substituta "+id+": "+result.State+"; variantes="+result.TextAlternatives.Count);
                    if(_currentVideo?.VideoId==id&&CurrentRecordingLyricsHeld&&!_lyricsEditorHasUnsavedChanges)
                        StatusText.Text=result.TextAlternatives.Count>0?"Motor LYRAVOXEN: possíveis letras substitutas encontradas. Consulte fontes musicais; associação anterior permanece suspensa.":"Motor LYRAVOXEN: busca substituta sem confirmação; associação anterior permanece suspensa.";
                }
                return result;
            }catch(OperationCanceledException){return new(id,"replacement_cancelled",null,null,null,null,0);}
            finally{if(entered)_gospelSerial.Release();_replacementJobs.Remove(id);}
        }
        var task=Work();_replacementJobs[id]=task;return task;
    }
    private void OfferText433(string id,LyricsPreview located)
    {
        if(_currentVideo is {} playing && playing.VideoId==id && !_lyricsEditorHasUnsavedChanges &&
           !SavedLyricsOptOutActiveForCurrentVideo && !CurrentRecordingLyricsHeld &&
           string.IsNullOrWhiteSpace(playing.FullLyrics) && _cues.Count==0 && playing.Cues.Count==0 &&
           (_currentCatalogLyrics==null||ReferenceEquals(_currentCatalogLyrics,_offer389))){
            _currentCatalogLyrics=located; _currentCatalogLyricsVideoId=id;
            UseCatalogLyricsButton.Content="Revisar letra encontrada";
            UseCatalogLyricsButton.Visibility=Wpf.Visibility.Visible;
            LinkLyricsStatusText.Text="Letra encontrada para revisão. Buscando evidência de tempo.";
            Schedule434(playing);
        }
    }

    private void QueueAutomaticMusic(string id,LyricsPreview preview,IEnumerable<LibraryFolder> folders)
    {
        if(_aiPreparationMode==AiPreparationMode.Offline||!GospelDiscoveryProcess.ValidId(id))return;
        if(_gospelJobs.Count+_replacementJobs.Count>=12&&!_gospelJobs.ContainsKey(id)&&!_replacementJobs.ContainsKey(id))return;
        var matches=folders.SelectMany(f=>f.Videos).Where(v=>v.VideoId==id).Distinct().Take(2).ToArray();
        if(matches.Length>1)return; // ambiguous library identity: do not manufacture a snapshot
        var source=matches.Length==1?matches[0]:_permanentLyrics?.Find(id,"https://www.youtube.com/watch?v="+id);
        if(source is null&&_currentVideo?.VideoId==id&&!_currentVideo.IsOffline)source=_currentVideo;
        if(RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,source) is not null){
            _=QueueReplacementDiscovery(id,source);
            return;
        }
        if(RecordingLyricsHoldStore.Shared.IsHeld(id)||source is not null&&(source.VideoId!=id||source.IsOffline||RecordingLyricsHoldStore.Shared.IsRecordBlocked(source)))return;
        var v=source is null?null:LyricsEditorDraft.CreatePreparationSnapshot(source);
        if(!AutomaticMusicPreparation.NeedsCooperative(id,preview,v,_maxProjectionLines))return;
        var revision=v is null?null:AcousticEditorStage.Revision(v);
        if(_automaticMusic.TryGetValue(id,out var done)&&done.Revision==revision&&done.Size==_maxProjectionLines&&DateTime.UtcNow-done.Created<TimeSpan.FromSeconds(90)){
            if(done.Result.Text is {} readyText)OfferText433(id,readyText);
            return;
        }
        _automaticMusic.Remove(id);
        if(!_automaticInputs.ContainsKey(id)&&!_automaticRunning.Contains(id)){
            bool needText=v is null||string.IsNullOrWhiteSpace(v.FullLyrics)||AcousticEditorStage.Canonical(v,_maxProjectionLines).Count==0;
            var candidate=needText?AutomaticMusicPreparation.ReviewTextFromPreview(id,preview):null;
            if(candidate!=null && !Priority389(id) && !_gospelJobs.ContainsKey(id) && !_replacementJobs.ContainsKey(id) &&
               (v==null || AcousticEditorStage.Canonical(v,_maxProjectionLines).Count==0) &&
               AutomaticMusicPreparation.Consensus(new[]{candidate})!=null){
                var ready=new AutomaticMusicPreparation.Result(id,"text_review_ready",candidate,null,null,null,0);
                if(_automaticMusic.Count>=24)_automaticMusic.Remove(_automaticMusic.OrderBy(x=>x.Value.Created).First().Key);
                _automaticMusic[id]=(DateTime.UtcNow,revision,_maxProjectionLines,ready);
                OfferText433(id,candidate);
                AppLog.Info("V433 "+id+" texto em revisão sem reconsulta de catálogo");
                return;
            }
            _automaticInputs[id]=(v,_maxProjectionLines,needText,candidate);
            AppLog.Info("V344 texto antecipado "+id+": "+(candidate is null?"requires_discovery":"cached_candidate"));
            AppLog.Info("V341 preparação antecipada enfileirada "+id+"; origem="+(source is null?"catalogo":matches.Length==1?"biblioteca":"arquivo")+"; tempos="+preview.CueCount);
        }
        _=QueueGospelDiscovery(id,true);
    }
    // Invoked only after the existing transactional editor save succeeds.
    // If the old revision is being prepared, wait for its job to retire before
    // registering the new snapshot; its finally block must not erase our input.
    private async Task QueueSavedLyricsPreparationAsync(LibraryVideo saved)
    {
        string id=saved.VideoId;int size=_maxProjectionLines;int token=_linkCheckToken;
        var ct=_gospelStop.Token;
        string revision=AcousticEditorStage.Revision(saved);
        bool Current()=>!ct.IsCancellationRequested&&_aiPreparationMode!=AiPreparationMode.Offline&&
            ReferenceEquals(_currentVideo,saved)&&_linkCheckToken==token&&_maxProjectionLines==size&&
            !_lyricsEditorHasUnsavedChanges&&!CurrentRecordingLyricsHeld&&
            AutomaticMusicPreparation.CanResumeSaved(id,saved,size,revision);
        try{
            if(!Current())return;
            if(_gospelJobs.TryGetValue(id,out var pending)){
                await pending;
                if(!Current())return;
            }
            if(_gospelJobs.ContainsKey(id)||_replacementJobs.ContainsKey(id)||_automaticRunning.Contains(id)||
               _automaticInputs.ContainsKey(id)||_gospelJobs.Count+_replacementJobs.Count>=12)return;
            if(_automaticMusic.TryGetValue(id,out var prior)&&prior.Revision==revision&&prior.Size==size&&
               DateTime.UtcNow-prior.Created<TimeSpan.FromSeconds(90))return;
            var snapshot=LyricsEditorDraft.CreatePreparationSnapshot(saved);
            if(!Current()||!AutomaticMusicPreparation.CanResumeSaved(id,snapshot,size,revision))return;
            _automaticMusic.Remove(id);
            _automaticInputs[id]=(snapshot,size,false,null);
            AppLog.Info("V387 revisão salva reenfileirada "+id+"; preparação local primeiro");
            var job=QueueGospelDiscovery(id,true);
            if(job is null){_automaticInputs.Remove(id);return;}
            await job;
        }catch(OperationCanceledException){}
        catch(Exception ex){AppLog.Error("Falha ao retomar preparação após salvar letra.",ex);}
    }
    private void StopGospelDiscovery(){var old=_gospelStop;_gospelStop=new();old.Cancel();old.Dispose();_vocalHints421.Clear();_automaticMusic.Clear();_automaticInputs.Clear();_replacementResults.Clear();}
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
                if(result.Ready && result.VideoId==id && !ct.IsCancellationRequested){
                    if(_vocalHints421.Count>=24)_vocalHints421.Remove(_vocalHints421.Keys.First());
                    _vocalHints421[id]=result.Candidates.Where(x=>x.Kind=="vocal_ref_candidates" &&
                        GospelDiscoveryProcess.ValidId(x.ReferenceId) && x.ReferenceId!=id)
                        .OrderBy(x=>x.Difference??int.MaxValue).Select(x=>x.ReferenceId).Distinct().Take(8).ToArray();
                }
                AppLog.Info("Descoberta musical "+id+": "+result.Reason+"; candidatos="+result.Candidates.Count(x=>x.Kind!="agent_coordination")+"; textos="+AutomaticMusicPreparation.TextCandidates(result).Count+"; consultas="+result.Requests+"; cache="+result.CacheHit+"; falhasOrigem="+result.Issues);
                if(_automaticInputs.Remove(id,out var input)&&!ct.IsCancellationRequested){
                    _automaticRunning.Add(id);
                    if(input.NeedText && input.Text==null && AutomaticMusicPreparation.TextCandidates(result).Count==0 &&
                       KnownReferenceRecovery.For(id) is {} known){
                        var localText=KnownReferenceRecovery.FromLibrary(known,_library.SelectMany(f=>f.Videos),
                            x=>x.VideoId==id||RecordingLyricsHoldStore.Shared.IsHeld(x.VideoId)||RecordingLyricsHoldStore.Shared.IsRecordBlocked(x));
                        input.Text=localText??await OfficialText389(id,"");
                        ct.ThrowIfCancellationRequested();
                    }
                    var auto=await AutomaticMusicPreparation.RunWithPreviewAsync(AppContext.BaseDirectory,Path.GetDirectoryName(dir)!,id,result,input.Snapshot,input.Size,input.NeedText,input.Text,ct);
                    if(!ct.IsCancellationRequested&&!RecordingLyricsHoldStore.Shared.IsHeld(id)){
                        if(_automaticMusic.Count>=24)_automaticMusic.Remove(_automaticMusic.OrderBy(x=>x.Value.Created).First().Key);
                        _automaticMusic[id]=(DateTime.UtcNow,input.Snapshot is null?null:AcousticEditorStage.Revision(input.Snapshot),input.Size,auto);
                        if(auto.Text is {} located)OfferText433(id,located);
                        if(_requestsWindow?.IsVisible==true)RefreshRequestsWindow();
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
            bool hasCached=_automaticMusic.TryGetValue(id,out var pre)&&DateTime.UtcNow-pre.Created<TimeSpan.FromSeconds(90)&&(pre.Result.Text is not null||pre.Result.TextAlternatives.Count>0);
            if(candidates.Count==0&&!hasCached){StatusText.Text="Fontes de letra insuficientes ou ambíguas; confira o catálogo.";return;}
            using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(40));
            IReadOnlyList<LyricsPreview> texts;
            if(_automaticMusic.TryGetValue(id,out var cached)&&DateTime.UtcNow-cached.Created<TimeSpan.FromSeconds(90)&&cached.Result.Text is {} ready)texts=new[]{ready};
            else if(hasCached&&pre.Result.TextAlternatives.Count>0)texts=pre.Result.TextAlternatives;
            else texts=await AutomaticMusicPreparation.FetchTextSetAsync(candidates,stop.Token);
            if(!Current())return;
            var variants=AutomaticMusicPreparation.TextVariants(texts);
            var selected=variants.Count==1?variants[0]:variants.Count>1?ChooseTextVariant(variants):null;
            bool incomplete=hasCached?pre.Result.State=="text_fetch_incomplete":texts.Count<candidates.Count;
            if(selected is null||!Current()){
                StatusText.Text="Texto não confirmado; cadastro e projeção preservados.";return;
            }
            if(Wpf.MessageBox.Show(this,(incomplete?"Consulta parcial. Há registros ainda não verificados.\n":"")+"Fonte candidata: "+selected.FoundTrack+" — "+selected.FoundArtist+
                "\n\nPreparar somente o texto para revisão? Nenhum tempo será aplicado.","Motor LYRAVOXEN",Wpf.MessageBoxButton.YesNo)!=Wpf.MessageBoxResult.Yes||!Current())return;
            _currentCatalogLyrics=selected;_currentCatalogLyricsVideoId=id;
            UseCatalogLyricsButton.Content="Revisar texto encontrado";UseCatalogLyricsButton.Visibility=Wpf.Visibility.Visible;
            StatusText.Text="Texto candidato disponível para revisão; sincronismo ainda pendente.";
        }catch(Exception ex){AppLog.Error("Falha ao preparar texto candidato.",ex);}
        finally{_discoveredTextRunning=false;}
    }
    // Optional operator review of conflicts; not automatic identity or timing.
    private LyricsPreview? ChooseTextVariant(IReadOnlyList<LyricsPreview> variants)
    {
        var dialog=new Wpf.Window{Title="Motor LYRAVOXEN — versões da letra",Owner=this,Width=620,Height=500,
            WindowStartupLocation=Wpf.WindowStartupLocation.CenterOwner};
        var panel=new System.Windows.Controls.DockPanel{Margin=new Wpf.Thickness(12)};
        var caption=new System.Windows.Controls.TextBlock{Text="Confira a versão da gravação. A escolha prepara apenas texto para revisão.",TextWrapping=Wpf.TextWrapping.Wrap,Margin=new Wpf.Thickness(0,0,0,8)};
        System.Windows.Controls.DockPanel.SetDock(caption,System.Windows.Controls.Dock.Top);panel.Children.Add(caption);
        var combo=new System.Windows.Controls.ComboBox{Margin=new Wpf.Thickness(0,0,0,8)};
        for(int i=0;i<variants.Count;i++)combo.Items.Add("Versão "+(i+1)+" — "+variants[i].FoundTrack+" / "+variants[i].FoundArtist+" — "+variants[i].PlainText.Split('\n').Length+" linhas");
        System.Windows.Controls.DockPanel.SetDock(combo,System.Windows.Controls.Dock.Top);panel.Children.Add(combo);
        var buttons=new System.Windows.Controls.StackPanel{Orientation=System.Windows.Controls.Orientation.Horizontal,HorizontalAlignment=Wpf.HorizontalAlignment.Right,Margin=new Wpf.Thickness(0,8,0,0)};
        var ok=new System.Windows.Controls.Button{Content="Revisar esta versão",IsDefault=true,Padding=new Wpf.Thickness(12,5,12,5)};
        var cancel=new System.Windows.Controls.Button{Content="Cancelar",IsCancel=true,Margin=new Wpf.Thickness(8,0,0,0)};
        buttons.Children.Add(ok);buttons.Children.Add(cancel);
        System.Windows.Controls.DockPanel.SetDock(buttons,System.Windows.Controls.Dock.Bottom);panel.Children.Add(buttons);
        var text=new System.Windows.Controls.TextBox{IsReadOnly=true,AcceptsReturn=true,TextWrapping=Wpf.TextWrapping.Wrap,VerticalScrollBarVisibility=System.Windows.Controls.ScrollBarVisibility.Auto};
        panel.Children.Add(text);dialog.Content=panel;
        combo.SelectionChanged+=(_,_)=>{if(combo.SelectedIndex>=0)text.Text=variants[combo.SelectedIndex].PlainText;};
        combo.SelectedIndex=0;ok.Click+=(_,_)=>{if(combo.SelectedIndex>=0)dialog.DialogResult=true;};
        return dialog.ShowDialog()==true&&combo.SelectedIndex>=0?variants[combo.SelectedIndex]:null;
    }
    private async void GospelDiscovery_Click(object sender,Wpf.RoutedEventArgs e)
    {
        var v=_currentVideo;if(v is null||v.IsOffline)return;
        var id=v.VideoId;var token=_linkCheckToken;
        try{
            var replacementKey=RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,v);
            if(replacementKey is not null){
                var pending=QueueReplacementDiscovery(id,v);if(pending is null)return;
                var replacement=await pending;
                if(_linkCheckToken!=token||!ReferenceEquals(v,_currentVideo)||_aiPreparationMode==AiPreparationMode.Offline||
                   RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,v)!=replacementKey)return;
                if(replacement.TextAlternatives.Count>0) {
                    var choice=ChooseTextVariant(replacement.TextAlternatives);
                    if(choice==null || _lyricsEditorHasUnsavedChanges || _manualDraftProjectionActive ||
                       _liveRecognition!=null || _automaticLyricsActive || _linkCheckToken!=token ||
                       !ReferenceEquals(v,_currentVideo) || _aiPreparationMode==AiPreparationMode.Offline ||
                       RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,v)!=replacementKey)return;
                    var excluded=RecordingLyricsHoldStore.Shared.ReplacementRejectedText(id,v);
                    if(AutomaticMusicPreparation.ReplacementCandidates(id,excluded,new[]{choice}).Count!=1)return;
                    if(StageLyricsCatalogResult(choice.FoundTrack,choice.FoundArtist,choice.PlainText,Array.Empty<LyricCue>()))
                        StatusText.Text="Substituição em rascunho. Confira e salve antes de liberar a gravação. Nenhum tempo importado.";
                }else Wpf.MessageBox.Show(this,"Busca substituta: "+replacement.State+". Associação anterior preservada e suspensa.","Motor LYRAVOXEN");
                return;
            }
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
