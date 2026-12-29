using System.IO;
using System.Text.Json;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private bool _acousticReviewRunning;
    // Explicit local manifest route, never an automatic replacement of the
    // current YouTube preparation, player or existing validated timeline.
    private async void PrepareAcousticReview_Click(object sender,System.Windows.RoutedEventArgs e)
    {
        if(_acousticReviewRunning)return;
        var video=_currentVideo;
        var token=_linkCheckToken;
        var size=_maxProjectionLines;
        bool CanStage()=>video is not null&&ReferenceEquals(_currentVideo,video)&&token==_linkCheckToken&&size==_maxProjectionLines&&
            !CurrentRecordingLyricsHeld&&!SavedLyricsOptOutActiveForCurrentVideo&&!_lyricsEditorHasUnsavedChanges&&
            !_manualDraftProjectionActive&&!_manualProjectionMode&&!_manualDraftActive&&_liveRecognition is null&&
            !_isLocalAudioPlaying&&_lastPlayerState!=1;
        if(!CanStage()){StatusText.Text="Carregue a gravação, pause e encerre a edição pendente.";return;}
        var dir=Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,"Lyravoxen");

        var script=Path.Combine(AppContext.BaseDirectory,"ai","acoustic-worker","blind_phrase_draft.py");
        try
        {
            AcousticEditorStage.Request request;
            AcousticPreparationWorker.Result result;
            if(_aiPreparationMode!=AiPreparationMode.Offline&&video is not null&&
               _automaticMusic.TryGetValue(video.VideoId,out var prepared)&&
               AutomaticMusicPreparation.CanOpen(prepared.Result,video,size,_playerDurationSeconds))
            {
                _acousticReviewRunning=true;
                request=prepared.Result.Request!;
                result=new(true,"review_required",prepared.Result.JournalPath);
            }
            else
            {
            var python=AcousticRuntimeLocator.Resolve(dir,AppContext.BaseDirectory);
            if(python is null){StatusText.Text="Runtime acústico local indisponível.";return;}
            var picker=new Microsoft.Win32.OpenFileDialog{Title="Selecionar manifesto local de referência e playback",Filter="Manifesto JSON (*.json)|*.json",Multiselect=false};
            if(picker.ShowDialog(this)!=true||!CanStage())return;
            var file=picker.FileName;
            if(new FileInfo(file).Length>2_000_000)throw new InvalidDataException("manifest_limit");
            using var manifest=JsonDocument.Parse(File.ReadAllText(file));
            var pairs=manifest.RootElement.GetProperty("pairs");
            if(pairs.GetArrayLength()!=1||!manifest.RootElement.GetProperty("authorized_local_inputs").GetBoolean())
                throw new InvalidDataException("manifest_scope");
            var p=pairs[0];var a=p.GetProperty("reference");var b=p.GetProperty("target");
            string Get(JsonElement x,string key)=>x.GetProperty(key).GetString()??"";
            double duration=video!.IsOffline?(LocalAudioPlayer.NaturalDuration.HasTimeSpan?LocalAudioPlayer.NaturalDuration.TimeSpan.TotalSeconds:0):_playerDurationSeconds;
            double declared=b.GetProperty("duration_seconds").GetDouble();
            if(!double.IsFinite(duration)||!double.IsFinite(declared)||duration<=0||declared<=0||Math.Abs(duration-declared)>.5)
                throw new InvalidDataException("duration_binding");
            if(Get(b,"video_id")!=video.VideoId)throw new InvalidDataException("recording_binding");
            request=new AcousticEditorStage.Request(AcousticEditorStage.Revision(video),size,
                new BlindPhraseReviewBridge.Binding(Get(p,"pair_id"),Get(a,"video_id"),Get(b,"video_id"),Get(b,"sha256"),Get(a,"annotations_sha256"),declared));
            if(AcousticEditorStage.Canonical(video,size).Count==0)
                throw new InvalidDataException("canonical_structure_missing");
            _acousticReviewRunning=true;
            StatusText.Text="IA: preparando tempos acústicos locais para revisão.";
            var snapshot=LyricsEditorDraft.CreatePreparationSnapshot(video);
            result=await AcousticPreparationWorker.RunAsync(python,script,file,Path.Combine(dir,"AcousticReview"),
                snapshot,request,CancellationToken.None);
            if(!CanStage())return;
            // Preserve the qualified legacy result; try cooperative recovery only
            // when the first worker cannot produce a reviewable draft.
            if(!result.Ready&&_aiPreparationMode!=AiPreparationMode.Offline&&AcousticEditorStage.Revision(video)==request.Revision)
            {
                var shadow=Path.Combine(AppContext.BaseDirectory,"ai","acoustic-shadow");
                var alternative=await AcousticPreparationWorker.RunAsync(Path.Combine(shadow,"runtime","python.exe"),
                    Path.Combine(shadow,"v264_cooperative_review.py"),file,Path.Combine(dir,"AcousticReview"),snapshot,request,CancellationToken.None);
                if(!CanStage())return;
                if(alternative.Ready)result=alternative;
            }
            }
            if(!CanStage())return;
            if(!result.Ready||result.JournalPath is null){StatusText.Text="Proposta acústica não disponível: "+result.Reason;return;}
            var staged=AcousticReviewJournal.Open(result.JournalPath,video,request);
            if(!staged.Ready||staged.Draft is null){StatusText.Text="A proposta mudou ou ficou incompleta; cadastro preservado.";return;}
            var cues=staged.Draft.Cues;
            if(System.Windows.MessageBox.Show(this,"Proposta para "+cues.Count+" cartões. Os tempos novos ainda precisam de revisão. Preparar rascunho sem alterar a projeção?","Revisão acústica",System.Windows.MessageBoxButton.YesNo,System.Windows.MessageBoxImage.Question)!=System.Windows.MessageBoxResult.Yes)return;
            if(!CanStage())return;
            staged=AcousticReviewJournal.Open(result.JournalPath,video,request);
            if(!staged.Ready||staged.Draft is null)return;
            var editorCards=_lyricsEditorCards.Select(card=>new AcousticCardIdentityMap.Card(card.SectionId,card.OccurrenceIndex,card.SourceLineIndex,card.Text)).ToArray();
            if(!AcousticCardIdentityMap.TryMap(editorCards,staged.Draft.Cues,out var exactCards))
            {StatusText.Text="A estrutura dos cartões mudou. Cadastro preservado; confira a ordem da letra.";return;}
            _lyricsEditorDraft=staged.Draft;
            _lyricsTimelineDraftOwner=video;
            var loading=_lyricsEditorLoadingDraft;
            _lyricsEditorLoadingDraft=true;
            try{
                MusicTrackBox.Text=_lyricsEditorDraft.TrackName;
                MusicArtistBox.Text=_lyricsEditorDraft.Artist;
                MusicComposerBox.Text=_lyricsEditorDraft.Composer;
                ManualLyricsBox.Text=_lyricsEditorDraft.FullLyrics;
            }finally{_lyricsEditorLoadingDraft=loading;}
            _savedLyricsReviewVideoId=video.VideoId;
            _manualDraftCues.Clear();
            _manualDraftCues.AddRange(_lyricsEditorDraft.Cues.Select(CloneLyricCue));
            _manualDraftCuesPendingSave=true;
            for(int i=0;i<exactCards.Count;i++)
            {
                var card=_lyricsEditorCards[i];var cue=exactCards[i];
                card.Seconds=cue.Seconds;card.Confidence=cue.Confidence;card.NeedsReview=cue.NeedsReview;card.IsManual=cue.IsManual;
            }
            SetLyricsEditorDirty("Proposta acústica em rascunho; confira os tempos antes de salvar.");
            _legacyCueDraftPendingSave=true;
            UpdateLyricsEditorAvailability();
            WorkspaceTabs.SelectedItem=ManualSyncTab;
            StatusText.Text="Proposta acústica preparada. Cadastro e projeção atuais preservados.";
        }
        catch(Exception ex){AppLog.Error("Falha na preparação acústica local.",ex);if(CanStage())StatusText.Text="Preparação acústica indisponível; nenhum tempo aplicado.";}
        finally{_acousticReviewRunning=false;}
    }
}
