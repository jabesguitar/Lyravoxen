using System;
using System.Linq;
using System.Windows.Threading;
using Lyravoxen.Models;
using Lyravoxen.Services;
namespace Lyravoxen;
public partial class MainWindow
{
    private readonly ValidatedProfileProbeGate _engineProbeGate=new();
    private LibraryVideo? _engineProbeVideo;
    private long _engineProbeTick=long.MinValue;
    private void InitializeEngineStatusPanel()
    {
        var timer=new DispatcherTimer(DispatcherPriority.Background,Dispatcher){Interval=TimeSpan.FromMilliseconds(750)};
        timer.Tick+=(_,_)=>{if(EngineLoadState.IsVisible)UpdateEngineStatusPanel();RefreshEmbeddedQueue();};
        Closed+=(_,_)=>timer.Stop();
        timer.Start();
        UpdateEngineStatusPanel();
    }
    private void UpdateEngineStatusPanel()
    {
        if (EngineLoadState is null || EngineLyricsState is null || EngineSyncState is null ||
            EngineProjectionState is null || EngineActivityState is null ||
            EngineCurrentLine is null || EngineNextLine is null || NextProjectionPreviewText is null)
            return;
        var video=_currentVideo;
        bool local=video?.IsOffline==true;
        bool ready=video!=null&&(local?LocalAudioPlayer.NaturalDuration.HasTimeSpan:_playerReady);
        bool held=video!=null&&CurrentRecordingLyricsHeld&&!AutoProjectionBypassesStaleHoldP35;
        bool opted=video!=null&&LiveSurfaceOptOutBlocksVisualP35;
        int eligible=_cues.Count(CueTimeline.IsAutomaticProjectionEligible);
        EngineLoadState.Text="Carregamento: "+(video==null?"aguardando música":ready?(local?"player offline pronto":"player YouTube pronto"):"aguardando player");
        EngineLyricsState.Text="Letra: "+(video==null?"aguardando música":held?"associação bloqueada":
            string.IsNullOrWhiteSpace(video.FullLyrics)?"não confirmada":video.Sections.Count>0?"cadastrada ("+video.Sections.Count+" seções)":"cadastrada");
        EngineSyncState.Text="Sincronismo: "+(held?"bloqueado":opted?"suspenso":_acousticReviewRunning?"preparação acústica em andamento":
            _manualDraftProjectionActive?"rascunho em uso":_manualProjectionMode?"modo manual (R1/R2)":
            AutoProjectionEnabledP35&&!ExplicitSessionLyricsOptOutP35?_autoProjStateP35.BuildStatusLine():
            eligible>0?eligible+" frases elegíveis (não equivale a validação acústica)":"sem tempos elegíveis");
        EngineProjectionState.Text="Projeção: "+(_projection is {IsVisible:true,IsBibleDisplaying:false}?"janela própria aberta":
            _holyricsEnabled?"Holyrics habilitado; saída não confirmada":"sem saída própria ativa");
        EngineActivityState.Text="Consulta local: "+(ReferenceEquals(video,_engineProbeVideo)&&video!=null?_engineProbeGate.Status:"aguardando consulta")+
            (_acousticReviewRunning?" · processador acústico em execução":"");
        EngineCurrentLine.Text="Bloco atual: "+(video==null||held||string.IsNullOrWhiteSpace(_currentProjectedLyric)?"—":_currentProjectedLyric);
        EngineNextLine.Text=video==null||held?"Próxima: —":NextProjectionPreviewText.Text;
    }
}
