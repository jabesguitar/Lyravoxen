using System.IO;
using System.Text.Json;
using Lyravoxen.Models;
using Lyravoxen.Services;
using Wpf=System.Windows;
using Controls=System.Windows.Controls;

namespace Lyravoxen;

public partial class MainWindow
{
    private sealed record AcousticReferenceOption(LibraryVideo Video,SyncProfile Profile,string Label);

    // Candidate path: select a validated vocal recording and explicit local WAV
    // association; automatically derive the intervals and manifest. Never
    // infer a download or an acoustic identity from a YouTube URL alone.
    private async void PrepareAcousticReference_Click(object sender,Wpf.RoutedEventArgs e)
    {
        if(_acousticReviewRunning)return;
        var video=_currentVideo;
        var token=_linkCheckToken;
        var size=_maxProjectionLines;
        if(video is null)return;
        string revision=AcousticEditorStage.Revision(video);
        double Duration()=>video.IsOffline?(LocalAudioPlayer.NaturalDuration.HasTimeSpan?LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds:0):_playerDurationSeconds;
        double duration=Duration();
        bool CanStage()=>ReferenceEquals(_currentVideo,video)&&token==_linkCheckToken&&size==_maxProjectionLines&&
            AcousticEditorStage.Revision(video)==revision&&double.IsFinite(duration)&&duration>0&&Math.Abs(Duration()-duration)<=.05&&
            !CurrentRecordingLyricsHeld&&!SavedLyricsOptOutActiveForCurrentVideo&&!_lyricsEditorHasUnsavedChanges&&
            !_manualDraftProjectionActive&&!_manualProjectionMode&&!_manualDraftActive&&_liveRecognition is null&&
            !_isLocalAudioPlaying&&_lastPlayerState!=1;
        if(!CanStage()){StatusText.Text="Pause a gravação e confira a letra antes da preparação acústica.";return;}
        _acousticReviewRunning=true;
        try{
            var dir=Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,"Lyravoxen");

            var script=Path.Combine(AppContext.BaseDirectory,"ai","acoustic-worker","blind_phrase_draft.py");
            var python=AcousticRuntimeLocator.Resolve(dir,AppContext.BaseDirectory);
            if(python is null){StatusText.Text="Runtime acústico local indisponível.";return;}
            var key=SyncProfileStore.BuildCompositionKey(video.TrackName,video.Artist,video.Composer);
            if(string.IsNullOrWhiteSpace(key)||AcousticEditorStage.Canonical(video,size).Count==0)
                {StatusText.Text="A letra atual precisa de estrutura de cartões.";return;}
            var profiles=await SyncProfileStore.FindCandidatesAsync(SyncProfileStore.DefaultDirectory,key);
            if(!CanStage())return;
            var records=_library.SelectMany(f=>f.Videos).Where(v=>!v.IsOffline&&v.VideoId!=video.VideoId&&!IsRecordingLyricsHeld(v))
                .GroupBy(v=>v.VideoId,StringComparer.Ordinal).Where(g=>g.Count()==1).Select(g=>g.Single()).ToArray();
            var options=(from profile in profiles
                         from candidateRecord in records
                         where candidateRecord.VideoId==profile.SourceVideoId&&
                           AcousticReferenceIntervals.Build(candidateRecord,video,profile,profile.SourceDurationSeconds,size).Count>0
                         select new AcousticReferenceOption(candidateRecord,profile,candidateRecord.Title+" | "+candidateRecord.VideoId+" | "+profile.ProfileId)).Take(101).ToArray();
            if(options.Length==0||options.Length>100)
                {StatusText.Text="Nenhuma referência vocal exata e inequívoca disponível.";return;}
            var dialog=new Wpf.Window{Owner=this,Title="Referência vocal validada",Width=720,Height=340,WindowStartupLocation=Wpf.WindowStartupLocation.CenterOwner,ShowInTaskbar=false};
            var panel=new Controls.DockPanel{Margin=new Wpf.Thickness(12)};
            var buttons=new Controls.StackPanel{Orientation=Controls.Orientation.Horizontal,HorizontalAlignment=Wpf.HorizontalAlignment.Right};
            Controls.DockPanel.SetDock(buttons,Controls.Dock.Bottom);panel.Children.Add(buttons);
            var list=new Controls.ListBox{ItemsSource=options,DisplayMemberPath="Label",SelectedIndex=0};
            var accept=new Controls.Button{Content="Selecionar referência",IsDefault=true,Margin=new Wpf.Thickness(6)};
            var cancel=new Controls.Button{Content="Cancelar",IsCancel=true,Margin=new Wpf.Thickness(6)};
            buttons.Children.Add(cancel);buttons.Children.Add(accept);panel.Children.Add(list);
            accept.Click+=(_,_)=>{if(list.SelectedItem is AcousticReferenceOption)dialog.DialogResult=true;};
            dialog.Content=panel;
            if(dialog.ShowDialog()!=true||list.SelectedItem is not AcousticReferenceOption option||!CanStage())return;
            var source=option.Video;var sourceRevision=AcousticEditorStage.Revision(source);
            bool SourceCurrent()=>_library.SelectMany(f=>f.Videos).Any(v=>ReferenceEquals(v,source))&&!IsRecordingLyricsHeld(source)&&AcousticEditorStage.Revision(source)==sourceRevision;
            string? Pick(string title)
            {
                var picker=new Microsoft.Win32.OpenFileDialog{Title=title,Filter="WAV PCM mono 22050 Hz (*.wav)|*.wav",Multiselect=false};
                return picker.ShowDialog(this)==true?picker.FileName:null;
            }
            var referenceWav=Pick("WAV da referência vocal: "+source.Title);
            if(referenceWav is null||!CanStage()||!SourceCurrent())return;
            var targetWav=Pick("WAV do playback atual: "+video.Title);
            if(targetWav is null||!CanStage()||!SourceCurrent())return;
            if(Wpf.MessageBox.Show(this,"Confirma que os dois WAVs correspondem exatamente às gravações selecionadas e estão autorizados para análise local? A associação será guardada somente neste computador, para reutilização nas próximas preparações. Nenhum tempo será aplicado automaticamente.","Conferir associação de áudio",Wpf.MessageBoxButton.YesNo,Wpf.MessageBoxImage.Question)!=Wpf.MessageBoxResult.Yes)return;
            if(!CanStage()||!SourceCurrent())return;
            var sourceSnapshot=LyricsEditorDraft.CreatePreparationSnapshot(source);
            var targetSnapshot=LyricsEditorDraft.CreatePreparationSnapshot(video);
            var profileSnapshot=JsonSerializer.Deserialize<SyncProfile>(JsonSerializer.Serialize(option.Profile))!;
            StatusText.Text="IA: criando referência e preparando sincronismo acústico.";
            using var lease=await Task.Run(()=>AcousticPairManifest.Create(Path.Combine(dir,"AcousticScratch"),sourceSnapshot,targetSnapshot,profileSnapshot,
                referenceWav,targetWav,profileSnapshot.SourceDurationSeconds,duration,size,true));
            if(!CanStage()||!SourceCurrent())return;
            // Preserve this explicitly authorized, exact pair locally; failure
            // must not disable the previous manual review workflow.
            try{
                var cachePath=AutomaticMusicPreparation.ManifestPath(dir,targetSnapshot.VideoId);
                await Task.Run(()=>AuthorizedPairCache.Publish(lease.ManifestPath,cachePath,targetSnapshot.VideoId,
                    lease.Request.Revision,size,true));
            }catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidDataException or JsonException or ArgumentException or InvalidOperationException){
                AppLog.Error("Associação local não reutilizada; revisão manual preservada.",ex);
            }
            if(!CanStage()||!SourceCurrent())return;
            if(Environment.GetEnvironmentVariable("LYRAVOXEN_TONAL_SHADOW")=="1")
            {
                StatusText.Text="Motor LYRAVOXEN: análise tonal complementar (somente diagnóstico).";
                var shadow=await TonalShadowProcess.RunAsync(AppContext.BaseDirectory,lease.ManifestPath,Path.Combine(dir,"AcousticShadow"),lease.Request.Binding,CancellationToken.None);
                if(!CanStage()||!SourceCurrent())return;
                StatusText.Text=shadow.Ready?$"Análise tonal: {shadow.Proposed}/{shadow.Total} propostas para conferência.": "Análise tonal indisponível; mantendo o motor anterior.";
                if(Environment.GetEnvironmentVariable("LYRAVOXEN_CAUSAL_REPLAY")=="1")
                {
                    var causal=await CausalReplayProcess.RunAsync(AppContext.BaseDirectory,lease.ManifestPath,lease.Request.Binding,CancellationToken.None);
                    if(!CanStage()||!SourceCurrent())return;
                    StatusText.Text=causal.Ready?$"Diagnóstico causal: {causal.Proposed}/{causal.Frames} quadros.": "Diagnóstico causal indisponível; motor anterior preservado.";
                }
            }
            var result=await AcousticPreparationWorker.RunAssociatedAsync(AppContext.BaseDirectory,python,script,
                lease.ManifestPath,Path.Combine(dir,"AcousticReview"),targetSnapshot,lease.Request,
                _aiPreparationMode!=AiPreparationMode.Offline,CancellationToken.None);
            if(!CanStage()||!SourceCurrent())return;
            if(!result.Ready||result.JournalPath is null){StatusText.Text=result.PartialJournalPath is not null?"Evidência parcial preservada para revisão; cadastro e projeção inalterados.":"Proposta incompleta ou indisponível: "+result.Reason;return;}
            var staged=AcousticReviewJournal.Open(result.JournalPath,video,lease.Request);
            if(!staged.Ready||staged.Draft is null)return;
            if(Wpf.MessageBox.Show(this,"Foram preparados "+staged.Draft.Cues.Count+" cartões. Conferir o rascunho antes de salvar?","Revisão acústica",Wpf.MessageBoxButton.YesNo,Wpf.MessageBoxImage.Question)!=Wpf.MessageBoxResult.Yes)return;
            if(!CanStage()||!SourceCurrent())return;
            staged=AcousticReviewJournal.Open(result.JournalPath,video,lease.Request);
            if(!staged.Ready||staged.Draft is null)return;
            var editorCards=_lyricsEditorCards.Select(card=>new AcousticCardIdentityMap.Card(card.SectionId,card.OccurrenceIndex,card.SourceLineIndex,card.Text)).ToArray();
            if(!AcousticCardIdentityMap.TryMap(editorCards,staged.Draft.Cues,out var exactCards))
            {StatusText.Text="A estrutura dos cartões mudou. Cadastro preservado; confira a ordem da letra.";return;}
            _lyricsEditorDraft=staged.Draft;_lyricsTimelineDraftOwner=video;
            var loading=_lyricsEditorLoadingDraft;_lyricsEditorLoadingDraft=true;
            try{MusicTrackBox.Text=_lyricsEditorDraft.TrackName;MusicArtistBox.Text=_lyricsEditorDraft.Artist;
                MusicComposerBox.Text=_lyricsEditorDraft.Composer;ManualLyricsBox.Text=_lyricsEditorDraft.FullLyrics;}
            finally{_lyricsEditorLoadingDraft=loading;}
            _savedLyricsReviewVideoId=video.VideoId;_manualDraftCues.Clear();
            _manualDraftCues.AddRange(_lyricsEditorDraft.Cues.Select(CloneLyricCue));_manualDraftCuesPendingSave=true;
            for(int i=0;i<exactCards.Count;i++)
            {
                var card=_lyricsEditorCards[i];var cue=exactCards[i];
                card.Seconds=cue.Seconds;card.Confidence=cue.Confidence;card.NeedsReview=cue.NeedsReview;card.IsManual=cue.IsManual;
            }
            SetLyricsEditorDirty("Proposta acústica em rascunho; confira os tempos antes de salvar.");
            _legacyCueDraftPendingSave=true;UpdateLyricsEditorAvailability();WorkspaceTabs.SelectedItem=ManualSyncTab;
            StatusText.Text="Rascunho acústico preparado; cadastro e projeção preservados.";
        }catch(Exception ex){AppLog.Error("Falha na referência acústica local.",ex);if(CanStage())StatusText.Text="Referência acústica indisponível; cadastro preservado.";}
        finally{_acousticReviewRunning=false;}
    }
}
