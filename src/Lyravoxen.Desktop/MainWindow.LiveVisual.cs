using System.Diagnostics;
using System.IO;
using System.Text.Json;
using Lyravoxen.Models;
using Lyravoxen.Services;
using Microsoft.Web.WebView2.Core;
namespace Lyravoxen;

public partial class MainWindow
{
    private sealed record SurfaceSample(double seconds, byte[] png);
    private sealed record VisibleCard(double start,double end,string text,bool isUnconfirmedSnapshot=false);
    private readonly List<SurfaceSample> _frames389 = new();
    private readonly List<VisibleCard> _cards389 = new();
    private string _binding389="", _lastAttempt389="";
    private LyricsPreview? _offer389;
    private long _next389;
    private double _position389=-1;
    private bool _busy389;
    private int _errors389;
    private long _retry412;
    private string _recover412="";
    private long _lookup412;
    private long _surfaceHeartbeat389;
    private int _staticNoTextBatches389;
    private string _lastFrameHash389 = "";

    // A bounded local heartbeat makes a silent automatic-screen gate visible
    // in the app log without recording frames or lyric content.
    private void LogSurfaceInput389(int state,double seconds)
    {
        var now=Environment.TickCount64;
        if(now<_surfaceHeartbeat389||_currentVideo is not {} v)return;
        _surfaceHeartbeat389=now+10000;
        var blocks=new List<string>();
        if(v.IsOffline)blocks.Add("offline");
        if(_isLocalAudioPlaying)blocks.Add("local_audio");
        if(_pendingOnlineResume)blocks.Add("resume_pending");
        if(_playbackEnded)blocks.Add("ended");
        if(!YoutubePlayer.IsVisible)blocks.Add("surface_hidden");
        if(_lyricsEditorHasUnsavedChanges && !AutoProjectionBypassesStaleHoldP35)blocks.Add("editor_unsaved");
        if(_manualDraftProjectionActive)blocks.Add("manual_draft");
        if(LiveSurfaceOptOutBlocksVisualP35)blocks.Add("visual_opt_out");
        if(_visualSupervisorRunning)blocks.Add("manual_visual_busy");
        if(_acousticReviewRunning)blocks.Add("acoustic_review_busy");
        if(!GospelDiscoveryProcess.ValidId(v.VideoId))blocks.Add("invalid_video_id");
        var observed=YouTubeLink.TryGetVideoId(v.Url);
        if(observed!=v.VideoId)blocks.Add("url_id_mismatch");
        if(!double.IsFinite(_playerDurationSeconds)||_playerDurationSeconds<=0)blocks.Add("duration_missing");
        AppLog.Info($"V389 input id={v.VideoId} session={_playerSessionId} state={state} seconds={seconds:F2} duration={_playerDurationSeconds:F2} held={CurrentRecordingLyricsHeld} blocks={(blocks.Count==0?"none":string.Join(",",blocks))}");
    }
    private void Recover412(LibraryVideo video,string key){
        if(_aiPreparationMode==AiPreparationMode.Offline ||
           (_recover412==key && Environment.TickCount64<_lookup412))return;
        _recover412=key; _lookup412=Environment.TickCount64+125000;
        if(RecordingLyricsHoldStore.Shared.ReplacementSearchKey(video.VideoId,video)!=null){
            _=QueueReplacementDiscovery(video.VideoId,video);
        }else if(!CurrentRecordingLyricsHeld && Untimed390(video).Length<2 && (_cues.Count==0 || _cues.Any(c=>c.NeedsReview && !c.IsManual))){
            QueueAutomaticMusic(video.VideoId,new LyricsPreview{FoundTrack=video.TrackName??"",
                FoundArtist=video.Artist??""},_library);
        }
    }

    private bool SurfaceAvailable389(LibraryVideo v) =>
        ReferenceEquals(_currentVideo,v) && !v.IsOffline && !_isLocalAudioPlaying && !_pendingOnlineResume &&
        !_playbackEnded && YoutubePlayer.IsVisible && (!_lyricsEditorHasUnsavedChanges || AutoProjectionBypassesStaleHoldP35) &&
        !_manualDraftProjectionActive && LiveSurfaceOptOutBlocksVisualP35 == false &&
        !_visualSupervisorRunning && !_acousticReviewRunning &&
        GospelDiscoveryProcess.ValidId(v.VideoId) && YouTubeLink.TryGetVideoId(v.Url)==v.VideoId &&
        _playerDurationSeconds>0 && double.IsFinite(_playerDurationSeconds);

    private string Binding389(LibraryVideo video) =>
        string.Join("|",video.VideoId,_playerSessionId,_linkCheckToken,_maxProjectionLines,
            StructuralEditorDraftAdapter.Revision(video,_maxProjectionLines));

    // Called only after the existing session + reported video URL checks.
    private async Task ObserveSurface389(int state,double seconds)
    {
        if(_busy389 || Environment.TickCount64<_next389) return;
        _busy389=true;
        try {
            _next389=Environment.TickCount64+450;
            if(state!=1 || _currentVideo is not {} v || !SurfaceAvailable389(v)) {
                if(_playbackEnded || _isLocalAudioPlaying)CancelWarm394(); _frames389.Clear(); return;
            }
            var key=Binding389(v);
            _ = PrepareReserve394(v,key);
            var id=v.VideoId;
            var session=_playerSessionId;
            var revision=StructuralEditorDraftAdapter.Revision(v,_maxProjectionLines);
            var duration=_playerDurationSeconds;
            bool Current()=>SurfaceAvailable389(v) && Binding389(v)==key &&
                Math.Abs(_playerDurationSeconds-duration)<.1;
            if(_binding389!=key || seconds<_position389 || seconds-_position389>6) {
                {
                    _errors389=0; _retry412=0; _position389=-1;
                    if(_offer389!=null && ReferenceEquals(_currentCatalogLyrics,_offer389)) {
                        _currentCatalogLyrics=null; _currentCatalogLyricsVideoId=null;
                        UseCatalogLyricsButton.Visibility=System.Windows.Visibility.Collapsed;
                    }
                    _offer389=null;_visualOnly434=null;
                    ReviewVisualDraftButton.Visibility=System.Windows.Visibility.Collapsed;
                }
                _frames389.Clear(); _cards389.Clear(); _lastAttempt389="";
                _staticNoTextBatches389=0; _lastFrameHash389="";
                _binding389=key;
            }
            if(!CurrentRecordingLyricsHeld && _cues.Count>0 && _cues.All(c=>c.IsManual || !c.NeedsReview) &&
                _cues.Count==AcousticEditorStage.Canonical(v,_maxProjectionLines).Count) {
                _next389=Environment.TickCount64+5000; return;
            }
            Recover412(v,key);
            if(_errors389>=3 && Environment.TickCount64>=_retry412)_errors389=0;
            if(Probe394(key))Schedule434(v);
            if(seconds==_position389 || _cards389.Count>=300 || _errors389>=3)return;
            _position389=seconds;
            var core=YoutubePlayer.CoreWebView2;
            if(core==null)return;
            using var image=new MemoryStream();
            await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,image);
            if(!Current() || _lastPlayerState!=1 || Math.Abs(_lastKnownPlaybackSeconds-seconds)>.35 ||
                image.Length is <100 or >4000000){_frames389.Clear();return;}
            if(_frames389.Count>0 && seconds-_frames389[^1].seconds>1.6)_frames389.Clear();
            _frames389.Add(new(seconds,image.ToArray()));
            if(_frames389.Count<4)return;
            var frames=_frames389.ToArray();
            _frames389.Clear();
            var binding=new{recording=id,session,revision};
            var stop=_gospelStop.Token;
            var latestHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(frames[^1].png));
            bool frameUnchanged = latestHash == _lastFrameHash389;
            _lastFrameHash389 = latestHash;
            var observed=await Task.Run(()=>ReadSurface389(new{binding,frames},binding,stop,AppContext.BaseDirectory));
            stop.ThrowIfCancellationRequested();
            if(!Current() || _lastKnownPlaybackSeconds<seconds-.35 || _lastKnownPlaybackSeconds>seconds+12)return;
            _errors389=0;
            if (observed.Length == 0 && frameUnchanged)
            {
                _staticNoTextBatches389++;
                if (_staticNoTextBatches389 >= 4)
                    _next389 = Environment.TickCount64 + Math.Min(5000, 1500 + (_staticNoTextBatches389 - 3) * 1000);
            }
            else
            {
                _staticNoTextBatches389 = 0;
            }
            if(_lastKnownPlaybackSeconds-seconds<1)_frames389.Add(frames[^1]);
            foreach(var card in observed) {
                if(!double.IsFinite(card.start)||!double.IsFinite(card.end)||card.start<frames[0].seconds||
                    card.end>seconds || card.start>=card.end || card.text.Length>1000)continue;
                if(_cards389.Count>0 && card.start>=_cards389[^1].end && card.start-_cards389[^1].end<=1.6 && _cards389[^1].text==card.text)
                    _cards389[^1]=_cards389[^1] with {end=card.end};
                else _cards389.Add(card);
            }
            if(observed.Length==0 || _cards389.Select(x=>x.text).Distinct().Count()<2)return;
            var cards=_cards389.ToArray();
            var text=string.Join("\n",cards.Select(x=>x.text));
            if(text.Length>80000 || text==_lastAttempt389)return;
            _lastAttempt389=text;
            await Task.Run(()=>{
                var dir=Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,"Lyravoxen","VisualReview");
                Directory.CreateDirectory(dir);
                var path=Path.Combine(dir,id+".json");
                var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
                try {
                    File.WriteAllText(temp,JsonSerializer.Serialize(new{binding,duration,cards,
                        timing_kind="visible_card_not_vocal_onset",projection_authority=false}));
                    File.Move(temp,path,true);
                } finally {File.Delete(temp);}
            });
            if(!Current())return;
            // A suspended association may be investigated, but never projected or promoted.
            // Keep OCR receipts isolated from the rejected lyric and all saved timelines.
            if(LiveHeldBlocksVisualObservationP35){
                AppLog.Info("V389 letra suspensa: investigação visual registrada, sem proposta ou autoridade de projeção; gravação="+id);
                return;
            }
            if(CurrentRecordingLyricsHeld){
                // Auto-projeção IA ligada: a suspensão antiga não impede a leitura ao vivo,
                // mas só blocos limpos casados com a letra podem ser projetados.
                OnLiveVisualCardsObservedP35(v, cards);
                return;
            }
            if(_cues.Count==0 && v.Cues.Count==0 && string.IsNullOrWhiteSpace(v.FullLyrics) &&
                _automaticMusic.TryGetValue(id,out var variants425) && variants425.Result.State=="text_review_conflict" &&
                (_currentCatalogLyrics==null || ReferenceEquals(_currentCatalogLyrics,_offer389)) &&
                AutomaticMusicPreparation.DistinctVisualText425(variants425.Result.TextAlternatives,cards.Select(c=>c.text).ToArray()) is {} choice425){
                _visualOnly434=null;
                ReviewVisualDraftButton.Visibility=System.Windows.Visibility.Collapsed;
                _offer389=choice425;_currentCatalogLyrics=choice425;_currentCatalogLyricsVideoId=id;
                UseCatalogLyricsButton.Content="Revisar variante compatível com a tela";
                UseCatalogLyricsButton.Visibility=System.Windows.Visibility.Visible;
                LinkLyricsStatusText.Text="Trechos distintos na ordem da tela. Confira a letra antes de usar.";
                Schedule434(v);
                return;
            }
            if(!string.IsNullOrWhiteSpace(v.FullLyrics)){
                // A matching excerpt is useful for review but cannot establish a sung onset.
                var line=cards[^1];
                string Clean(string x)=>System.Text.RegularExpressions.Regex.Replace(x.Trim(),@"\s+"," ");
                var excerpt=Clean(line.text);
                if(excerpt.Length>=12 && Clean(v.FullLyrics).Contains(excerpt,StringComparison.OrdinalIgnoreCase))
                    LinkLyricsStatusText.Text=$"Legenda confere com trecho cadastrado em {line.start:F1}–{line.end:F1} s de tela. Entrada vocal pendente.";
            }
            AppLog.Info("V389 "+id+" cartões visuais="+cards.Length+"; sem autoridade vocal");
            OnLiveVisualCardsObservedP35(v, cards);
            var lyrics=string.IsNullOrWhiteSpace(v.FullLyrics)?text:v.FullLyrics;
            var looksLikeLyrics=LyricsTextCleaner.LooksLikeLyrics(lyrics);
            var hasAutomaticText=_automaticMusic.TryGetValue(id,out var currentAutomatic) && currentAutomatic.Result.Text is not null;
            var automaticState=_automaticMusic.TryGetValue(id,out currentAutomatic)?currentAutomatic.Result.State:"none";
            var hasVisualConflict=_automaticMusic.TryGetValue(id,out var currentConflict) && currentConflict.Result.State=="text_review_conflict";
            var visualDraftText=VisualDraftText434(cards,v.TrackName,v.Artist);
            var visualDraftLooksLikeLyrics=LyricsTextCleaner.LooksLikeLyrics(visualDraftText);
            AppLog.Info($"V389 revisão de texto id={id} cartões={cards.Length}; cartõesOCRRevisáveis={visualDraftText.Length>0}; candidatosChars={text.Length}; linhasBase={Untimed390(v).Length}; textoNaBiblioteca={!string.IsNullOrWhiteSpace(v.FullLyrics)}; cues={v.Cues.Count}; cuesEmEdicao={_cues.Count}; letraPareceValida={looksLikeLyrics}; textoVisualFiltradoPareceLetra={visualDraftLooksLikeLyrics}; textoAutomatico={hasAutomaticText}; estadoAutomatico={automaticState}; conflitoTexto={hasVisualConflict}; ofertaAtual={_offer389!=null}; letraSuspensa={CurrentRecordingLyricsHeld}");
            if(!looksLikeLyrics){
                AppLog.Info("V389 revisão visual bloqueada: candidato OCR abaixo do filtro de letra; id="+id);
                Schedule434(v);return;
            }
            // Keep a visual-only review independent from catalog proposals. A proposal
            // may carry timings while still belonging to a different or unconfirmed
            // recording. Preserve it for its own review and offer OCR separately.
            var catalogOfferHasCues=_currentCatalogLyrics?.Cues.Count>0;
            if(!AutoProjectionEnabledP35 && _cues.Count==0 && v.Cues.Count==0 && string.IsNullOrWhiteSpace(v.FullLyrics) && visualDraftLooksLikeLyrics) {
                var visualIdentity=VisualDraftIdentity434(v);
                _visualOnly434=new LyricsPreview{Availability=LyricsAvailability.PlainOnly,
                    PlainText=visualDraftText,FoundArtist=visualIdentity.artist,FoundTrack=visualIdentity.track,CueCount=0,SourceVideoId=""};
                _visualEpoch434=RecordingLyricsHoldStore.Shared.ReviewEpoch(id);
                ReviewVisualDraftButton.Visibility=System.Windows.Visibility.Visible;
                LinkLyricsStatusText.Text=catalogOfferHasCues
                    ? "Legenda visual disponível para revisão em separado. A proposta de catálogo permanece preservada; sem tempos vocais."
                    : "Legenda capturada da tela disponível para revisão humana. Sem tempos vocais; nada foi salvo ou projetado.";
                AppLog.Info("V389 revisão visual oferecida em canal separado, sem tempos vocais; propostaTemporalPreservada="+catalogOfferHasCues+"; id="+id);
            }else{
                ReviewVisualDraftButton.Visibility=System.Windows.Visibility.Collapsed;
                AppLog.Info($"V389 revisão visual não oferecida; id={id}; bibliotecaVazia={string.IsNullOrWhiteSpace(v.FullLyrics)}; cues={v.Cues.Count}; cuesEmEdicao={_cues.Count}; catálogoTemporalPreservado={catalogOfferHasCues}; textoVisualElegível={visualDraftLooksLikeLyrics}");
            }
            // Existing exact source, composition, duration, revision, selective repair,
            // persistence and rollback checks remain the only authority.
            if(CurrentRecordingLyricsHeld)return;
            Schedule434(v);
            if(Current() && !_automaticRunning.Contains(id))
                QueueAutomaticMusic(id,new LyricsPreview{Availability=LyricsAvailability.PlainOnly,
                    PlainText=lyrics,FoundTrack=v.TrackName??"",FoundArtist=v.Artist??""},_library);
        } catch(OperationCanceledException) { _frames389.Clear(); _next389=Environment.TickCount64+1500; }
        catch(Exception ex) {
            _frames389.Clear(); _errors389++;
            _next389=Environment.TickCount64+2000*_errors389;
            _retry412=Environment.TickCount64+60000;
            AppLog.Error("V389 leitura visual indisponível; áudio preservado.",ex);
        } finally {_busy389=false;}
    }

    private static string VisualDraftText434(IReadOnlyList<VisibleCard> cards,string? trackName=null,string? artist=null)
    {
        static string PreserveLines(string? raw)
        {
            var source=(raw??"").Replace("\r\n","\n").Replace('\r','\n');
            var lines=source.Split('\n').Select(line=>System.Text.RegularExpressions.Regex.Replace(line,@"[ \t]+"," ").Trim()).ToArray();
            return System.Text.RegularExpressions.Regex.Replace(string.Join("\n",lines).Trim(),@"\n{3,}","\n\n");
        }
        static string Flatten(string? raw) => System.Text.RegularExpressions.Regex.Replace(raw??"",@"\s+"," ").Trim();
        static string IdentityKey(string? raw)
        {
            var decomposed=(raw??"").Normalize(System.Text.NormalizationForm.FormD);
            return System.Text.RegularExpressions.Regex.Replace(decomposed,@"\p{Mn}|[^\p{L}\p{N}]","",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
        static string PerformerFromVideoTitle(string? rawTitle)
        {
            var clean=LyricsPreviewService.CleanTitle(rawTitle);
            var parts=System.Text.RegularExpressions.Regex.Split(clean,@"\s+l\s+",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return parts.Length==2 && parts[0].Split(' ',StringSplitOptions.RemoveEmptyEntries).Length>=2 && parts[1].Length>=2
                ? parts[0].Trim() : "";
        }
        static string StripPerformerPrefix(string line,string? performer)
        {
            var name=(performer??"").Trim();
            if(name.Length<5)return line;
            var flat=Flatten(line);
            if(string.Equals(IdentityKey(flat),IdentityKey(name),StringComparison.OrdinalIgnoreCase))return "";
            var first=name.Split(' ',StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()??"";
            if(first.Length<5)return line;
            return System.Text.RegularExpressions.Regex.Replace(line,@"^\s*"+
                System.Text.RegularExpressions.Regex.Escape(first)+@"(?=\s|$)\s*","",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();
        }
        static bool IsPlayerMetadata(string line,string? track,string? performer,string? titlePerformer)
        {
            var flat=Flatten(line);
            if(flat.Length==0)return false;
            if(System.Text.RegularExpressions.Regex.IsMatch(flat,@"^\d{1,3}$"))return true;
            var key=IdentityKey(flat);
            var identities=new[]{track,performer,titlePerformer}.Select(IdentityKey).Where(x=>x.Length>=5).ToArray();
            var identifiesRecording=identities.Any(identity=>key.Contains(identity,StringComparison.OrdinalIgnoreCase));
            var hasVideoLabel=System.Text.RegularExpressions.Regex.IsMatch(flat,
                @"\b(?:playbacks?|com\s+letra|legendad[oa]s?|lyrics?|karaoke|clipe\s+oficial|video\s+oficial)\b",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            var isPlayerChrome=System.Text.RegularExpressions.Regex.IsMatch(flat,
                @"\b(?:youtube|inscreva-se|inscritos|compartilhar|assistir\s+no\s+youtube|mais\s+videos)\b",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            // Strip explicit video packaging and player UI. Keep ordinary lines unless
            // they identify this recording exactly, so lyric mentions of an artist survive.
            return isPlayerChrome || (hasVideoLabel && (identifiesRecording || flat.Length<=120)) ||
                identities.Any(identity=>key==identity);
        }
        static bool Candidate(string? raw)
        {
            var text=Flatten(raw);
            if(text.Length<24 || text.Length>1000)return false;
            if(System.Text.RegularExpressions.Regex.IsMatch(text,@"\b\d{1,2}:\d{2}(?:\s*/\s*\d{1,2}:\d{2})?\b"))return false;
            if(System.Text.RegularExpressions.Regex.IsMatch(text,
                @"\b(?:mais v[ií]deos|assistir no youtube|youtube|carinha do som|inscrever-se|inscritos|compartilhar)\b",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase))return false;
            return System.Text.RegularExpressions.Regex.Matches(text,@"[\p{L}\p{N}']+").Count>=5;
        }

        var kept=new List<(string text,string key)>();
        var titlePerformer=PerformerFromVideoTitle(trackName);
        foreach(var card in cards)
        {
            var text=string.Join("\n",PreserveLines(card.text).Split('\n')
                .Select(line=>StripPerformerPrefix(line,titlePerformer))
                .Where(line=>!IsPlayerMetadata(line,trackName,artist,titlePerformer))).Trim();
            var key=Flatten(text);
            if(!Candidate(text)||key.Length==0)continue;
            // Adjacent duplicates are repeated OCR observations of one visual card.
            // Non-adjacent repeats are retained as real song occurrences.
            if(kept.Count>0 && string.Equals(kept[^1].key,key,StringComparison.OrdinalIgnoreCase))continue;
            kept.Add((text,key));
        }
        // Blank lines are section boundaries understood by LyricsStructureAnalyzer.
        return string.Join("\n\n",kept.Select(item=>item.text));
    }
    private (string track,string artist) VisualDraftIdentity434(LibraryVideo video)
    {
        var rawTrack=video.TrackName??MusicTrackBox.Text.Trim();
        var cleanTrack=LyricsPreviewService.CleanTitle(rawTrack);
        var rawArtist=video.Artist??MusicArtistBox.Text.Trim();
        var cleanArtist=TrackTitleParser.CleanChannel(rawArtist);
        // Some providers put the playback channel in the artist field and encode
        // "artist l song" in the video title. Parse that exact title pattern only.
        if(string.IsNullOrWhiteSpace(cleanArtist) &&
           System.Text.RegularExpressions.Regex.IsMatch(cleanTrack,@"\s+l\s+",System.Text.RegularExpressions.RegexOptions.IgnoreCase))
        {
            var parseTitle=System.Text.RegularExpressions.Regex.Replace(cleanTrack,@"\s+l\s+"," - ",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            var parsed=TrackTitleParser.Parse(parseTitle,rawArtist,KnownArtists());
            if(!string.IsNullOrWhiteSpace(parsed.Track)&&!string.IsNullOrWhiteSpace(parsed.Artist))
                return (LyricsPreviewService.CleanTitle(parsed.Track),LyricsPreviewService.CleanTitle(parsed.Artist));
        }
        return (cleanTrack,LyricsPreviewService.CleanTitle(cleanArtist));
    }
    private bool VisualDraftReviewCurrent434(out LibraryVideo? video,out LyricsPreview? draft)
    {
        video=_currentVideo; draft=_visualOnly434;
        if(video is null || draft is null || CurrentRecordingLyricsHeld || _cues.Count!=0 ||
            video.Cues.Count!=0 || !string.IsNullOrWhiteSpace(video.FullLyrics) || _lyricsEditorHasUnsavedChanges ||
            _binding389!=Binding389(video) || _cards389.Count<2 ||
            _visualEpoch434!=RecordingLyricsHoldStore.Shared.ReviewEpoch(video.VideoId))return false;
        return draft.PlainText==VisualDraftText434(_cards389,video.TrackName,video.Artist) &&
            LyricsTextCleaner.LooksLikeLyrics(draft.PlainText);
    }

    private void ReviewVisualDraft_Click(object sender,System.Windows.RoutedEventArgs e)
    {
        if(!VisualDraftReviewCurrent434(out var video,out var draft) || video is null || draft is null){
            ReviewVisualDraftButton.Visibility=System.Windows.Visibility.Collapsed;
            StatusText.Text="A leitura visual mudou ou não está mais elegível. Nenhum texto foi salvo ou projetado.";
            AppLog.Info("V389 revisão visual dedicada expirou ou foi bloqueada; sem salvamento ou projeção");
            return;
        }
        var visualIdentity=VisualDraftIdentity434(video);
        if(!StageLyricsCatalogResult(visualIdentity.track,visualIdentity.artist,
                draft.PlainText,Array.Empty<LyricCue>())){
            ReviewVisualDraftButton.Visibility=System.Windows.Visibility.Collapsed;
            return;
        }
        ReviewVisualDraftButton.Visibility=System.Windows.Visibility.Collapsed;
        LinkLyricsStatusText.Text="Rascunho OCR aberto no Cadastro de Letras. Confira e edite antes de salvar. Sem tempos vocais e sem projeção.";
        StatusText.Text="Rascunho OCR aberto para revisão humana. Ainda não foi salvo nem projetado.";
        AppLog.Info("V389 rascunho OCR transferido ao editor manual; cueCount=0; salvo=False; projetado=False; id="+video.VideoId);
    }

    // A Python launch or transport failure must not disable the bundled OCR engine.
    // Use the same immutable capture batch without writing images to disk.
    private static async Task<VisibleCard[]> ReadSurface389(object request,object expected,CancellationToken stop,string app,bool reviewOnlyFallback=false)
    {
        // Bound the fallback to the 12-second freshness window of ObserveSurface389.
        using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);
        deadline.CancelAfter(11500);
        if(OperatingSystem.IsWindows() && Environment.Is64BitProcess){
            try{return await Direct415(request,expected,deadline.Token,app,true,reviewOnlyFallback);}
            catch(Exception ex) when(ex is System.ComponentModel.Win32Exception or IOException or EntryPointNotFoundException or DllNotFoundException or BadImageFormatException){
                AppLog.Info("V438 OCR nativo indisponível: "+ex.GetType().Name+" | "+ex.Message);
            }
        }
        try{
            var cards=await Python415(request,expected,deadline.Token,app);
            if(reviewOnlyFallback&&cards.Length==0&&OperatingSystem.IsWindows()&&Environment.Is64BitProcess)
                return await Direct415(request,expected,deadline.Token,app,false,true);
            return cards;
        }
        catch(Exception ex) when(ex is IOException or TimeoutException or System.ComponentModel.Win32Exception){
            stop.ThrowIfCancellationRequested();
            AppLog.Info("OCR415 alternando para Tesseract direto: "+ex.Message);
            try{return await Direct415(request,expected,deadline.Token,app,false,reviewOnlyFallback);}
            catch(IOException) when(deadline.IsCancellationRequested){throw new OperationCanceledException(deadline.Token);}
        }
    }
    internal static Action? OnOcrFrameTextObserved415;
    private static async Task<VisibleCard[]> Direct415(object request,object expected,CancellationToken stop,string app,bool native=false,bool reviewOnlyFallback=false)
    {
        var input=JsonSerializer.SerializeToElement(request);
        if(JsonSerializer.Serialize(input.GetProperty("binding"))!=JsonSerializer.Serialize(expected))throw new InvalidDataException();
        var frames=input.GetProperty("frames").Deserialize<SurfaceSample[]>()!;
        if(frames.Length is <2 or >6)throw new InvalidDataException();
        using var timer=CancellationTokenSource.CreateLinkedTokenSource(stop);
        timer.CancelAfter(TimeSpan.FromSeconds(10));
        var tess=Path.Combine(app,"ai","acoustic-shadow","ocr");
        var seen=new Dictionary<string,string>();
        var list=new List<VisibleCard>();
        var reviewSnapshots=new List<VisualReviewSnapshot>();
        string previous="";double last=-1;
        var wordsSeen=0;var wordsAccepted=0;var wordsBelowThreshold=0;var rowsWithWords=0;var bestScore=-1d;
        var nonEmptyFrames=0;var exactAdjacentMatches=0;var normalizedAdjacentMatches=0;var similarAdjacentMatches=0;
        var shortestText=int.MaxValue;var longestText=0;string previousNormalized="";
        foreach(var frame in frames){
            var t=frame.seconds;
            if(!double.IsFinite(t)||t<0||t<=last||(last>=0&&t-last>1.6)||frame.png.Length is <8 or >4000000 ||
               !frame.png.AsSpan(0,8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}))throw new InvalidDataException();
            var hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(frame.png));
            if(!seen.TryGetValue(hash,out var text)){
                string data;
                if(native){
                    data=Native438.Recognize(tess,frame.png,timer.Token);
                    if(data.Length>1000000)throw new InvalidDataException();
                }else{
                var info=new ProcessStartInfo(Path.Combine(tess,"tesseract.exe")){
                    WorkingDirectory=tess,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,
                    RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=System.Text.Encoding.UTF8};
                info.Environment["TESSDATA_PREFIX"]=Path.Combine(tess,"tessdata");
                info.Environment["OMP_THREAD_LIMIT"]="1";
                foreach(var arg in new[]{"stdin","stdout","-l","por","--psm","6","tsv"})info.ArgumentList.Add(arg);
                timer.Token.ThrowIfCancellationRequested();
                using var child=Process.Start(info)??throw new IOException("Tesseract indisponível");
                using var cancel=timer.Token.Register(()=>{try{child.Kill(true);}catch{}});
                var output=child.StandardOutput.ReadToEndAsync();
                var errors=child.StandardError.ReadToEndAsync();
                try{
                    await using(var stream=child.StandardInput.BaseStream)
                        await stream.WriteAsync(frame.png.AsMemory(),timer.Token);
                    await child.WaitForExitAsync(timer.Token);
                }finally{if(!child.HasExited)try{child.Kill(true);}catch{}}
                data=await output;await errors;
                if(child.ExitCode!=0||data.Length>1000000)throw new IOException("Tesseract exit="+child.ExitCode);
                }
                var words=new List<string>();
                var subBandWords=new List<string>();
                string rowKey=""; string subRowKey="";
                double pageHeight = 0;
                var frameRows=0;var frameAccepted=0;var frameBelowThreshold=0;var frameBestScore=-1d;
                foreach(var row in data.Split('\n').Skip(1)){
                    var f=row.TrimEnd('\r').Split('\t');
                    if(f.Length!=12)continue;
                    if(f[0]=="1" && double.TryParse(f[9],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var ph) && ph > 0){pageHeight=ph;continue;}
                    if(f[0]!="5"||string.IsNullOrWhiteSpace(f[11]))continue;
                    frameRows++;
                    if(!double.TryParse(f[10],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var score)){frameBelowThreshold++;continue;}
                    var wordText = f[11].Trim();
                    var line=string.Join("/",f.Skip(2).Take(3));
                    if(VisualOcrWordPolicy.Accept(score,reviewOnlyFallback)){
                        frameBestScore=Math.Max(frameBestScore,score);
                        words.Add((words.Count==0?"":rowKey==line?" ":"\n")+wordText);rowKey=line;
                        frameAccepted++;
                    }else{
                        // Adaptive lower-band subtitle capture (stylized yellow/white outlined karaoke text often scores 38-69 in Tesseract).
                        bool inSubBand = pageHeight > 0 &&
                            double.TryParse(f[7],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var topPx) &&
                            (topPx / pageHeight) >= 0.56;
                        if(!reviewOnlyFallback && inSubBand && score >= 38 && wordText.Any(char.IsLetterOrDigit)){
                            frameBestScore=Math.Max(frameBestScore,score);
                            subBandWords.Add((subBandWords.Count==0?"":subRowKey==line?" ":"\n")+wordText);subRowKey=line;
                            frameAccepted++;
                        }else{
                            frameBelowThreshold++;
                        }
                    }
                }
                wordsSeen+=frameRows;wordsAccepted+=frameAccepted;wordsBelowThreshold+=frameBelowThreshold;rowsWithWords+=frameRows>0?1:0;bestScore=Math.Max(bestScore,frameBestScore);
                text=string.Concat(words);
                if(text.Count(char.IsLetterOrDigit)<8 && subBandWords.Count>0){
                    var subText = string.Concat(subBandWords);
                    if(subText.Count(char.IsLetterOrDigit)>=6) text = subText;
                }
                if(text.Length>1000||text.Count(char.IsLetterOrDigit)<6)text="";
                seen[hash]=text;
            }
            if(reviewOnlyFallback&&text.Length>0)reviewSnapshots.Add(new(t,text));
            if(text!=""&&previous==text)exactAdjacentMatches++;
            var similarity=VisualTextSimilarity(previous,text);
            if(text!=""&&previous!=""&&similarity>=.60){
                similarAdjacentMatches++;
                var candidate=text.Length>=previous.Length?text:previous;
                if(list.Count>0&&Math.Abs(list[^1].end-last)<.0001&&VisualTextSimilarity(list[^1].text,candidate)>=.60){
                    var best=list[^1].text.Length>=candidate.Length?list[^1].text:candidate;
                    list[^1]=list[^1] with{end=t,text=best};
                }else list.Add(new(last,t,candidate));
            }
            var normalized=string.Concat(text.Where(char.IsLetterOrDigit)).ToUpperInvariant();
            if(normalized.Length>0){
                nonEmptyFrames++;
                shortestText=Math.Min(shortestText,text.Length);
                longestText=Math.Max(longestText,text.Length);
                if(previousNormalized.Length>0&&previousNormalized==normalized)normalizedAdjacentMatches++;
            }
            previousNormalized=normalized;
            last=t;previous=text;
        }
        var consensusCards=list.Count;
        if(reviewOnlyFallback&&list.Count==0){
            list.AddRange(VisualReviewSnapshotFallback.Build(reviewSnapshots).Select(card=>new VisibleCard(card.Start,card.End,card.Text,true)));
        }
        if (nonEmptyFrames > 0 || wordsAccepted > 0) OnOcrFrameTextObserved415?.Invoke();
        AppLog.Info($"OCR415 direto cartões={list.Count}; consenso={consensusCards}; amostrasRevisaoSemConsenso={(list.Count>0&&consensusCards==0)}; quadrosComPalavras={rowsWithWords}; palavrasDetectadas={wordsSeen}; palavrasAceitas={wordsAccepted}; abaixoDoLimite={wordsBelowThreshold}; maiorConfianca={bestScore:F1}; quadrosTexto={nonEmptyFrames}; repeticoesExatas={exactAdjacentMatches}; repeticoesNormalizadas={normalizedAdjacentMatches}; paresSemelhantes={similarAdjacentMatches}; caracteresTexto={(nonEmptyFrames==0?0:shortestText)}-{longestText}");
        return list.ToArray();
    }

    // Adjacent screen captures can contain the same lyric with OCR variations
    // in spacing, punctuation, accents, or a few low-confidence words. Keep a
    // conservative token-overlap gate for review-only visual cards.
    private static double VisualTextSimilarity(string first,string second)
    {
        static HashSet<string> Tokens(string value)=>value
            .Split(new[]{' ','\r','\n','\t','/','|','-','_',',' ,'.',':',';','!','?'},StringSplitOptions.RemoveEmptyEntries)
            .Select(token=>string.Concat(token.Normalize(System.Text.NormalizationForm.FormD)
                .Where(ch=>System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch)!=System.Globalization.UnicodeCategory.NonSpacingMark)))
            .Select(token=>token.ToUpperInvariant())
            .Where(token=>token.Length>=3)
            .ToHashSet(StringComparer.Ordinal);
        var left=Tokens(first);var right=Tokens(second);
        if(left.Count==0||right.Count==0)return 0;
        var shared=left.Intersect(right,StringComparer.Ordinal).Count();
        int maxCount = Math.Max(left.Count,right.Count);
        double ratio = (double)shared / maxCount;
        if(shared>=3) return ratio;
        if(shared>=2 && maxCount<=5 && ratio>=0.55) return ratio;
        return 0;
    }
    private static async Task<VisibleCard[]> Python415(object request,object expected,CancellationToken stop,string app)
    {
        var dir=Path.Combine(app,"ai","acoustic-shadow");
        var tess=Path.Combine(dir,"ocr");
        var psi=new ProcessStartInfo(Path.Combine(dir,"runtime","python.exe")) {
            UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=dir,
            RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,
            StandardInputEncoding=new System.Text.UTF8Encoding(false)
        };
        foreach(var path in new[]{psi.FileName,Path.Combine(dir,"live_visual.py"),
            Path.Combine(tess,"tesseract.exe"),Path.Combine(tess,"tessdata","por.traineddata")})
            if(!File.Exists(path))throw new FileNotFoundException("OCR ausente: "+Path.GetFileName(path));
        psi.ArgumentList.Add("-B");psi.ArgumentList.Add("-E");psi.ArgumentList.Add("-s");psi.ArgumentList.Add("live_visual.py");
        psi.Environment["PATH"]=tess+";"+Environment.SystemDirectory;
        psi.Environment["TESSDATA_PREFIX"]=Path.Combine(tess,"tessdata");
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stop);
        var payload=JsonSerializer.SerializeToUtf8Bytes(request);
        timeout.CancelAfter(5500);
        using var p=Process.Start(psi)??throw new IOException("visual worker");
        using var registration=timeout.Token.Register(()=>{try{p.Kill(true);}catch{}});
        var stdout=p.StandardOutput.ReadToEndAsync();
        var stderr=p.StandardError.ReadToEndAsync();
        Exception? pipe=null;
        try{
            await using var input=p.StandardInput.BaseStream;
            await input.WriteAsync(payload.AsMemory(),timeout.Token);
        }catch(IOException ex){pipe=ex;}
        catch(OperationCanceledException) when(!stop.IsCancellationRequested){
            throw new TimeoutException("Tempo esgotado ao enviar lote OCR");
        }
        try{await p.WaitForExitAsync(timeout.Token);}
        catch(OperationCanceledException) when(!stop.IsCancellationRequested){
            throw new TimeoutException("OCR excedeu 5,5 s");
        }
        var json=await stdout;
        var detail=await stderr;
        // Do not log frames, song text, paths or raw exceptions from Python.
        if(pipe!=null || p.ExitCode!=0 || json.Length>64000){
            var kind=new[]{"ModuleNotFoundError","ImportError","FileNotFoundError","PermissionError",
                "CalledProcessError","TimeoutExpired","JSONDecodeError","ValueError","MemoryError"}
                .FirstOrDefault(x=>detail.Contains(x))??"unknown";
            throw new IOException($"OCR exit={p.ExitCode} stderr={kind} bytes={payload.Length} pipe={pipe!=null}",pipe);
        }
        using var doc=JsonDocument.Parse(json);
        var r=doc.RootElement;
        if(JsonSerializer.Serialize(r.GetProperty("binding"))!=JsonSerializer.Serialize(expected) ||
            r.GetProperty("projection_authority").GetBoolean() || r.GetProperty("plan").ValueKind!=JsonValueKind.Null ||
            r.GetProperty("schema").GetString()!="lyravoxen-supervisor-v248")throw new InvalidDataException();
        return r.GetProperty("visual_candidate").GetProperty("cards").Deserialize<VisibleCard[]>()??Array.Empty<VisibleCard>();
    }
}
