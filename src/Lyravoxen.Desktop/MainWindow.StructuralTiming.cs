using System.IO;
using Lyravoxen.Models;
using Lyravoxen.Services;
using Wpf=System.Windows;
namespace Lyravoxen;
public partial class MainWindow
{
    // New optional entry in the existing review menu. No player or clock changes.
    private async void PrepareStructuralTiming_Click(object sender,Wpf.RoutedEventArgs e)
    {
        if(_acousticReviewRunning)return;
        var video=_currentVideo;var token=_linkCheckToken;var size=_maxProjectionLines;
        if(video is null||video.IsOffline)return;
        string revision=StructuralEditorDraftAdapter.Revision(video,size);
        double duration=_playerDurationSeconds;
        bool CanStage()=>ReferenceEquals(_currentVideo,video)&&token==_linkCheckToken&&size==_maxProjectionLines&&
            StructuralEditorDraftAdapter.Revision(video,size)==revision&&double.IsFinite(duration)&&duration>=8&&duration<=330&&
            Math.Abs(_playerDurationSeconds-duration)<=.05&&!CurrentRecordingLyricsHeld&&!SavedLyricsOptOutActiveForCurrentVideo&&
            !_lyricsEditorHasUnsavedChanges&&!_manualDraftProjectionActive&&!_manualProjectionMode&&!_manualDraftActive&&
            _liveRecognition is null&&!_isLocalAudioPlaying&&_lastPlayerState!=1;
        if(!CanStage()){StatusText.Text="Pause a gravação, confira a letra e aguarde a duração antes de gerar tempos.";return;}
        _acousticReviewRunning=true;
        try{
            var dir=Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,"Lyravoxen");
            string source=StructuralEvidencePreparation.CandidatePath(dir,video.VideoId);
            if(!File.Exists(source))source=StructuralEvidencePreparation.PlanPath(dir,video.VideoId);
            if(!File.Exists(source)){
                var picker=new Microsoft.Win32.OpenFileDialog{Title="Evidência ou plano musical autorizado da gravação atual",Filter="Plano ou pacote estrutural JSON (*.json)|*.json",Multiselect=false};
                if(picker.ShowDialog(this)!=true||!CanStage())return;
                source=picker.FileName;
            }
            if(Wpf.MessageBox.Show(this,"A evidência musical está autorizada para análise local e corresponde a esta gravação e letra? O motor criará tempos para revisão, sem alterar a projeção.","Gerar sincronismo por estrutura musical",Wpf.MessageBoxButton.YesNo,Wpf.MessageBoxImage.Question)!=Wpf.MessageBoxResult.Yes||!CanStage())return;
            var snapshot=LyricsEditorDraft.CreatePreparationSnapshot(video);
            StatusText.Text="Motor LYRAVOXEN: gerando tempos pela estrutura musical.";
            var stage=await StructuralEvidencePreparation.RunAsync(AppContext.BaseDirectory,source,Path.Combine(dir,"StructuralScratch"),
                snapshot,size,Guid.NewGuid().ToString("N"),duration,CancellationToken.None);
            if(!CanStage())return;
            if(!stage.Ready||stage.Draft is null){StatusText.Text="Proposta estrutural indisponível ou incompleta: "+stage.Reason+" ("+stage.Proposed+" propostos, "+stage.Missing+" faltantes). Cadastro preservado.";return;}
            if(Wpf.MessageBox.Show(this,"Foram propostos "+stage.Proposed+" tempos novos e preservados "+stage.Preserved+". Conferir rascunho?","Revisão estrutural",Wpf.MessageBoxButton.YesNo,Wpf.MessageBoxImage.Question)!=Wpf.MessageBoxResult.Yes||!CanStage())return;
            var editorCards=_lyricsEditorCards.Select(card=>new AcousticCardIdentityMap.Card(card.SectionId,card.OccurrenceIndex,card.SourceLineIndex,card.Text)).ToArray();
            if(!AcousticCardIdentityMap.TryMap(editorCards,stage.Draft.Cues,out var exactCards)){StatusText.Text="A estrutura dos cartões mudou. Cadastro preservado.";return;}
            _lyricsEditorDraft=stage.Draft;_lyricsTimelineDraftOwner=video;
            var loading=_lyricsEditorLoadingDraft;_lyricsEditorLoadingDraft=true;
            try{MusicTrackBox.Text=_lyricsEditorDraft.TrackName;MusicArtistBox.Text=_lyricsEditorDraft.Artist;
                MusicComposerBox.Text=_lyricsEditorDraft.Composer;ManualLyricsBox.Text=_lyricsEditorDraft.FullLyrics;}
            finally{_lyricsEditorLoadingDraft=loading;}
            _savedLyricsReviewVideoId=video.VideoId;_manualDraftCues.Clear();
            _manualDraftCues.AddRange(_lyricsEditorDraft.Cues.Select(CloneLyricCue));_manualDraftCuesPendingSave=true;
            for(int i=0;i<exactCards.Count;i++){
                var card=_lyricsEditorCards[i];var cue=exactCards[i];
                card.Seconds=cue.Seconds;card.Confidence=cue.Confidence;card.NeedsReview=cue.NeedsReview;card.IsManual=cue.IsManual;
            }
            SetLyricsEditorDirty("Tempos gerados por estrutura musical; confira antes de salvar.");
            _legacyCueDraftPendingSave=true;UpdateLyricsEditorAvailability();WorkspaceTabs.SelectedItem=ManualSyncTab;
            StatusText.Text="Rascunho estrutural preparado; cadastro e projeção preservados.";
        }catch(Exception ex){AppLog.Error("Falha na preparação estrutural.",ex);if(CanStage())StatusText.Text="Preparação estrutural indisponível; cadastro preservado.";}
        finally{_acousticReviewRunning=false;}
    }
}
