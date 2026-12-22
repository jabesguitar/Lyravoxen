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
    private sealed record VisibleCard(double start,double end,string text);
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
        !_playbackEnded && YoutubePlayer.IsVisible && !_lyricsEditorHasUnsavedChanges &&
        !_manualDraftProjectionActive && !SavedLyricsOptOutActiveForCurrentVideo &&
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
                _frames389.Clear(); return;
            }
            var key=Binding389(v);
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
                }
                _frames389.Clear(); _cards389.Clear(); _lastAttempt389="";
                _binding389=key;
            }
            if(!CurrentRecordingLyricsHeld && _cues.Count>0 && _cues.All(c=>c.IsManual || !c.NeedsReview) &&
                _cues.Count==AcousticEditorStage.Canonical(v,_maxProjectionLines).Count) {
                _next389=Environment.TickCount64+5000; return;
            }
            Recover412(v,key);
            if(_errors389>=3 && Environment.TickCount64>=_retry412)_errors389=0;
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
            var observed=await Task.Run(()=>ReadSurface389(new{binding,frames},binding,stop,AppContext.BaseDirectory));
            stop.ThrowIfCancellationRequested();
            if(!Current() || _lastKnownPlaybackSeconds<seconds-.35 || _lastKnownPlaybackSeconds>seconds+12)return;
            _errors389=0;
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
                var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Lyravoxen","VisualReview");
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
            if(CurrentRecordingLyricsHeld){
                AppLog.Info("V389 letra suspensa: investigação visual registrada, sem proposta ou autoridade de projeção; gravação="+id);
                return;
            }
            if(_cues.Count==0 && v.Cues.Count==0 && string.IsNullOrWhiteSpace(v.FullLyrics) &&
                _automaticMusic.TryGetValue(id,out var variants425) && variants425.Result.State=="text_review_conflict" &&
                (_currentCatalogLyrics==null || ReferenceEquals(_currentCatalogLyrics,_offer389)) &&
                AutomaticMusicPreparation.DistinctVisualText425(variants425.Result.TextAlternatives,cards.Select(c=>c.text).ToArray()) is {} choice425){
                _visualOnly434=null;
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
            var lyrics=string.IsNullOrWhiteSpace(v.FullLyrics)?text:v.FullLyrics;
            if(!LyricsTextCleaner.LooksLikeLyrics(lyrics)){Schedule434(v);return;}
            if(_cues.Count==0 && v.Cues.Count==0 && string.IsNullOrWhiteSpace(v.FullLyrics) &&
                (_currentCatalogLyrics==null || ReferenceEquals(_currentCatalogLyrics,_offer389))) {
                _offer389=new LyricsPreview{Availability=LyricsAvailability.PlainOnly,
                    PlainText=text,FoundArtist=v.Artist??"",FoundTrack=v.TrackName??"",CueCount=0,SourceVideoId=""};
                _visualOnly434=_offer389;
                _visualEpoch434=RecordingLyricsHoldStore.Shared.ReviewEpoch(id);
                _currentCatalogLyrics=_offer389; _currentCatalogLyricsVideoId=id;
                UseCatalogLyricsButton.Content="Revisar legenda visual (sem tempos vocais)";
                UseCatalogLyricsButton.Visibility=System.Windows.Visibility.Visible;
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

    // A Python launch or transport failure must not disable the bundled OCR engine.
    // Use the same immutable capture batch without writing images to disk.
    private static async Task<VisibleCard[]> ReadSurface389(object request,object expected,CancellationToken stop,string app)
    {
        try{return await Python415(request,expected,stop,app);}
        catch(Exception ex) when(ex is IOException or TimeoutException or System.ComponentModel.Win32Exception){
            stop.ThrowIfCancellationRequested();
            AppLog.Info("OCR415 alternando para Tesseract direto: "+ex.Message);
            return await Direct415(request,expected,stop,app);
        }
    }
    private static async Task<VisibleCard[]> Direct415(object request,object expected,CancellationToken stop,string app)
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
        string previous="";double last=-1;
        foreach(var frame in frames){
            var t=frame.seconds;
            if(!double.IsFinite(t)||t<0||t<=last||(last>=0&&t-last>1.6)||frame.png.Length is <8 or >4000000 ||
               !frame.png.AsSpan(0,8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}))throw new InvalidDataException();
            var hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(frame.png));
            if(!seen.TryGetValue(hash,out var text)){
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
                var data=await output;await errors;
                if(child.ExitCode!=0||data.Length>1000000)throw new IOException("Tesseract exit="+child.ExitCode);
                var words=new List<string>();
                string rowKey="";
                foreach(var row in data.Split('\n').Skip(1)){
                    var f=row.TrimEnd('\r').Split('\t');
                    if(f.Length!=12||f[0]!="5"||string.IsNullOrWhiteSpace(f[11]))continue;
                    if(!double.TryParse(f[10],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var score)||
                       !double.IsFinite(score)||score<70){words.Clear();break;}
                    var line=string.Join("/",f.Skip(2).Take(3));
                    words.Add((words.Count==0?"":rowKey==line?" ":"\n")+f[11].Trim());rowKey=line;
                }
                text=string.Concat(words);
                if(text.Length>1000||text.Count(char.IsLetterOrDigit)<8)text="";
                seen[hash]=text;
            }
            if(text!=""&&previous==text){
                if(list.Count>0&&list[^1].end==last&&list[^1].text==text)list[^1]=list[^1] with{end=t};
                else list.Add(new(last,t,text));
            }
            last=t;previous=text;
        }
        AppLog.Info("OCR415 direto cartões="+list.Count);
        return list.ToArray();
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
        timeout.CancelAfter(11000);
        using var p=Process.Start(psi)??throw new IOException("visual worker");
        using var registration=timeout.Token.Register(()=>{try{p.Kill(true);}catch{}});
        var stdout=p.StandardOutput.ReadToEndAsync();
        var stderr=p.StandardError.ReadToEndAsync();
        Exception? pipe=null;
        try{
            await using var input=p.StandardInput.BaseStream;
            await input.WriteAsync(payload.AsMemory(),timeout.Token);
        }catch(IOException ex){pipe=ex;}
        try{await p.WaitForExitAsync(timeout.Token);}
        catch(OperationCanceledException) when(!stop.IsCancellationRequested){
            throw new TimeoutException("OCR excedeu 11 s");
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
