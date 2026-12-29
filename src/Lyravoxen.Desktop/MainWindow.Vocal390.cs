using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Security.Cryptography;
using Lyravoxen.Models;
using Lyravoxen.Services;
using NAudio.Wave;
namespace Lyravoxen;

public partial class MainWindow
{
    private sealed record Word390(double start,double end,string text);
    private sealed record Proposal390(string video,string reference,double duration,string revision,
        VisibleCard[] phrases,int lines,string kind,bool projection_authority,bool segmented=false);
    private sealed record Receipt390(string identity,Proposal390 proposal,string? textKey=null);
    // One directory observer per live window. Callbacks only mark a generation.
    private sealed class Evidence394 : IDisposable
    {
        private FileSystemWatcher? watcher;
        private long generation, seen, changed, next;
        private int fault;
        private long recheck;
        private string identity="";
        internal void Signal(long now) {
            Interlocked.Exchange(ref changed,now);
            Interlocked.Increment(ref generation);
        }
        internal void Watch(string directory) {
            var now=Environment.TickCount64;
            if(now<recheck && Volatile.Read(ref fault)==0)return;
            recheck=now+15000;
            if(Interlocked.Exchange(ref fault,0)!=0 || !Directory.Exists(directory))Dispose();
            if(watcher!=null)return;
            try {
                Directory.CreateDirectory(directory);
                watcher=new FileSystemWatcher(directory,"*.sync.json"){
                    NotifyFilter=NotifyFilters.FileName|NotifyFilters.LastWrite|NotifyFilters.Size
                };
                void Mark(object sender,FileSystemEventArgs args)=>Signal(Environment.TickCount64);
                watcher.Changed+=Mark; watcher.Created+=Mark; watcher.Deleted+=Mark;
                watcher.Renamed+=Mark;
                watcher.Error+=(_,_)=>{Interlocked.Exchange(ref fault,1);Signal(Environment.TickCount64);};
                watcher.EnableRaisingEvents=true;
                if(identity.Length>0)Signal(now);
            } catch(Exception ex) {
                Dispose();
                AppLog.Error("Observação de perfis indisponível",ex);
            }
        }
        internal bool Dirty=>Interlocked.Read(ref generation)!=seen;
        internal bool Take(string key,long now,bool manual) {
            var current=Interlocked.Read(ref generation);
            if(!manual && identity==key && (current==seen || now<next ||
                now-Interlocked.Read(ref changed)<650))return false;
            identity=key; seen=current; next=now+4000;
            return true;
        }
        public void Dispose(){watcher?.Dispose();watcher=null;}
    }
    private static bool Races403(){
        using var gate=new Evidence394();
        if(!gate.Take("session1",0,false))return false;
        System.Threading.Tasks.Parallel.For(0,1000,i=>gate.Signal(2000));
        if(!gate.Dirty || gate.Take("session1",2400,false))return false;
        if(!gate.Take("session2",2401,false) || gate.Dirty)return false;
        gate.Signal(2402);
        if(!gate.Dirty || gate.Take("session2",5000,false))return false;
        return gate.Take("session2",6600,false) && !gate.Dirty && !gate.Take("session2",12000,false);
    }

    private readonly Evidence394 _profiles394=new();
    private string _probeKey394="";
    private long _probeAfter394;
    private bool Probe394(string key) {
        var now=Environment.TickCount64;
        if(key==_probeKey394 && now<_probeAfter394)return false;
        _probeKey394=key;
        _probeAfter394=now+(_profiles394.Dirty?800:5000);
        return true;
    }
    private static async Task<bool> CheckEvidence394(string dir) {
        using var gate=new Evidence394();
        gate.Watch(dir);
        if(!gate.Take("a",0,false) || gate.Take("a",5000,false))return false;
        var path=Path.Combine(dir,"arrival.sync.json");
        File.WriteAllText(path+".tmp","{}");
        File.Move(path+".tmp",path);
        for(int i=0;i<100 && !gate.Dirty;i++)await Task.Delay(20).ConfigureAwait(false);
        if(!gate.Dirty)return false;
        File.Delete(path);
        using var test=new Evidence394();
        if(!test.Take("a",0,false))return false;
        for(int i=0;i<1000;i++)test.Signal(3200+i);
        return !test.Take("a",4500,false) && test.Take("a",5000,false) &&
            !test.Take("a",10000,false) && test.Take("b",10001,false) && test.Take("b",10002,true);
    }

    // Read only the header and tail of a unique, unexpired same-ID local file.
    // No decoder, playback, network request, open handle or projection survives this task.
    private string _warmKey394="";
    private CancellationTokenSource? _warmStop394;
    private static async Task<int> Warm394(string path,CancellationToken stop) {
        stop.ThrowIfCancellationRequested();
        if(!Path.IsPathFullyQualified(path) || path.StartsWith(@"\\") ||
            new DriveInfo(Path.GetPathRoot(path)!).DriveType!=DriveType.Fixed)return 0;
        await using var file=new FileStream(path,FileMode.Open,FileAccess.Read,
            FileShare.ReadWrite|FileShare.Delete,4096,FileOptions.Asynchronous|FileOptions.RandomAccess);
        var buffer=new byte[131072];
        int total=0;
        foreach(long offset in new[]{0L,Math.Max(buffer.Length,file.Length-buffer.Length)}) {
            if(offset>=file.Length)break;
            total+=await RandomAccess.ReadAsync(file.SafeFileHandle,buffer,offset,stop).ConfigureAwait(false);
        }
        return total;
    }
    private Standby402? _reserve402;
    private bool _cleanup402;
    private long _retry411;
    private bool Consume402(LibraryVideo incoming,bool preserve){
        bool take=false;
        try {
            if(preserve && _wasAutomaticallySwitchedToOffline && _currentVideo is {} online &&
               !online.IsOffline && incoming.VideoId==online.VideoId &&
               !string.IsNullOrEmpty(incoming.LocalPath) && Offline390(online.VideoId) is {} copy &&
               copy.LocalPath==incoming.LocalPath &&
               (string.IsNullOrEmpty(online.AudioContentHash) || copy.AudioContentHash==online.AudioContentHash))
                take=_reserve402?.Take(Binding389(online),incoming.LocalPath)==true;
        }catch(Exception ex){AppLog.Error("Reserva indisponível",ex);}
        if(take)_reserve402=null;
        CancelWarm394();
        return take;
    }
    private void CancelWarm394(){
        var item=_reserve402;
        _reserve402=null;
        try{item?.Cancel();}catch(Exception ex){AppLog.Error("Liberar reserva",ex);}
        _warmStop394?.Cancel();
        _warmKey394="";
    }
    private async Task PrepareReserve394(LibraryVideo video,string key) {
        if(_warmKey394==key && (_warmStop394!=null || _reserve402!=null || Environment.TickCount64<_retry411))return;
        CancelWarm394();
        _warmKey394=key;
        _retry411=Environment.TickCount64+15000;
        if(!_cleanup402){_cleanup402=true;Closed+=(_,_)=>CancelWarm394();}
        using var cts=CancellationTokenSource.CreateLinkedTokenSource(_gospelStop.Token);
        _warmStop394=cts;
        try {
            cts.CancelAfter(3500);
            await Task.Delay(750,cts.Token);
            if(!SurfaceAvailable389(video)||Binding389(video)!=key || _lastPlayerState!=1)return;
            var copy=Offline390(video.VideoId);
            if(copy==null || string.IsNullOrWhiteSpace(copy.LocalPath) ||
               (!string.IsNullOrWhiteSpace(video.AudioContentHash) && video.AudioContentHash!=copy.AudioContentHash))return;
            var path=copy.LocalPath;
            var timer=Stopwatch.StartNew();
            if(!Path.IsPathFullyQualified(path)||path.StartsWith(@"\\") ||
                new DriveInfo(Path.GetPathRoot(path)!).DriveType!=DriveType.Fixed ||
                _pendingLocalSeek || _pendingOnlineResume || _isLocalAudioPlaying || _playbackEnded)return;
            var item=new Standby402(LocalAudioPlayer,key,path);
            _reserve402=item;
            bool prepared=await item.Prepare(_playerDurationSeconds,cts.Token);
            if(!ReferenceEquals(_reserve402,item))return;
            if(!prepared || cts.IsCancellationRequested || !SurfaceAvailable389(video) || Binding389(video)!=key ||
               !ReferenceEquals(copy,Offline390(video.VideoId)) || path!=copy.LocalPath){
                _reserve402=null;
                item.Cancel();
                return;
            }
            AppLog.Info($"STANDBY402 readyMs={timer.ElapsedMilliseconds} muted=true");
        } catch(OperationCanceledException){} catch(Exception ex){AppLog.Error("Reserva silenciosa",ex);}
        finally{
            if(ReferenceEquals(_warmStop394,cts)){
                _warmStop394=null;
                if(_reserve402==null)_retry411=Environment.TickCount64+15000;
            }
        }
    }
    private bool _watchBound394;
    private bool _working390;
    // Only acoustic words, never decisions or reviewed cues. Bounded to this window.
    private sealed class Words411 {
        readonly Dictionary<string,Word390[]> entries=new(StringComparer.Ordinal);
        readonly Queue<string> order=new();
        internal Word390[]? Read(string key)=>entries.TryGetValue(key,out var words)?words:null;
        internal void Put(string key,Word390[] words){
            if(words.Length is <1 or >5000 || entries.ContainsKey(key))return;
            if(entries.Count>=3)entries.Remove(order.Dequeue());
            entries.Add(key,words);
            order.Enqueue(key);
        }
    }
    private readonly Words411 _cache411=new();
    private static bool CacheTest411(){
        var cache=new Words411();
        var a=new[]{new Word390(1,2,"voz")};
        cache.Put("a:1",a);cache.Put("b:2",a);
        if(cache.Read("a:1")!=a || cache.Read("a:2")!=null)return false;
        cache.Put("c:3",a);cache.Put("d:4",a);
        return cache.Read("a:1")==null && cache.Read("b:2")==a;
    }
    private string _attemptKey390="";
    private int _count390, _fail390;
    private long _retryVocal437;
    // Metadata only; no audio is read and no cache is accepted as evidence here.
    // A new model, runtime or local copy makes a failed attempt eligible again.
    private static string FileStamp437(string path){
        try{
            var f=new FileInfo(path);
            return f.Exists?f.Length+":"+f.LastWriteTimeUtc.Ticks:"missing";
        }catch(IOException){return "io";}
        catch(UnauthorizedAccessException){return "access";}
    }
    private static string CtcStamp437(string directory){
        if(!Directory.Exists(directory))return "absent";
        try{
            // Ignore transient inference directories: our own temporary work must
            // never reset the three-attempt budget. Only bounded, real cache files count.
            var files=Directory.EnumerateFiles(directory,"*.npz",SearchOption.TopDirectoryOnly).Take(13).ToArray();
            var cache=files.Length>12?"inventory_limit":string.Join(";",files.OrderBy(x=>x,StringComparer.Ordinal)
                .Select(x=>Path.GetFileName(x)+":"+FileStamp437(x)));
            return string.Join("|",cache,
                FileStamp437(Path.Combine(directory,"pytorch_model.bin")),
                FileStamp437(Path.Combine(directory,"config.json")),
                FileStamp437(Path.Combine(directory,"vocab.json")),
                FileStamp437(Path.Combine(directory,"enabled434")),
                FileStamp437(Path.Combine(directory,"runtime434","Scripts","python.exe")));
        }catch(IOException){return "io";}
        catch(UnauthorizedAccessException){return "access";}
    }
    private static bool RetryVocal437(bool review,int failures,int previous,int cards,long now,long retryAt) =>
        review || (failures<3 && (failures>0?now>=retryAt:previous==0 || cards>=previous+4));
    private static bool RetryTest437(){
        return RetryVocal437(false,0,0,0,0,0) &&
            !RetryVocal437(false,0,1,0,100,0) &&
            RetryVocal437(false,0,1,5,100,0) &&
            !RetryVocal437(false,1,1,0,14999,15000) &&
            RetryVocal437(false,1,1,0,15000,15000) &&
            RetryVocal437(false,2,1,0,45000,45000) &&
            !RetryVocal437(false,3,1,100,99999,0) &&
            RetryVocal437(true,3,1,0,0,99999);
    }
    private static bool StampTest437(){
        var dir=Path.Combine(Path.GetTempPath(),"lyravoxen-stamp-"+Guid.NewGuid().ToString("N"));
        try{
            var absent=CtcStamp437(dir);
            Directory.CreateDirectory(dir);
            var empty=CtcStamp437(dir);
            var model=Path.Combine(dir,"pytorch_model.bin");
            File.WriteAllText(model,"model");
            var provisioned=CtcStamp437(dir);
            var temporary=Path.Combine(dir,"inference-temp");
            Directory.CreateDirectory(temporary);
            File.WriteAllText(Path.Combine(temporary,"new.npz"),"not a persistent cache");
            var during=CtcStamp437(dir);
            Directory.Delete(temporary,true);
            var after=CtcStamp437(dir);
            var before=FileStamp437(model);
            File.AppendAllText(model,"changed");
            var changed=CtcStamp437(dir);
            File.WriteAllText(Path.Combine(dir,"persistent.npz"),"cache");
            return absent!=empty && empty!=provisioned &&
                during==provisioned && after==provisioned &&
                before!=FileStamp437(model) && provisioned!=changed &&
                changed!=CtcStamp437(dir) && CtcStamp437(dir)==CtcStamp437(dir);
        }finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}
    }

    private static string VocalFolder390()=>Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),"Lyravoxen","VisualReview");

    private static string Reference390(string id)=>id switch {
        "yJ_KVNusxzQ"=>"uI9k8WQ98TY", "M0phH2a8iFw"=>"VCYKcIphGb4", "4zIwbXuygkY"=>"safY_Kko1tY", _=>id
    };

    private LibraryVideo? Offline390(string id)
    {
        var matches=_library.SelectMany(f=>f.Videos).Where(x=>x.IsOffline && x.VideoId==id &&
            (!x.OfflineExpiresAt.HasValue || x.OfflineExpiresAt.Value>DateTime.Now) &&
            (string.IsNullOrWhiteSpace(x.Url)||YouTubeLink.TryGetVideoId(x.Url)==id) &&
            File.Exists(x.LocalPath)).Take(2).ToArray();
        return matches.Length==1?matches[0]:null;
    }

    private readonly Dictionary<string,string[]> _vocalHints421=new(StringComparer.Ordinal);
    private string _bank421="";
    private string? _nominee421;
    // Only local, current, unexpired copies. Metadata ranks candidates, never verifies them.
    private async Task<string?> Nominate421(LibraryVideo video,LibraryVideo target,string key,CancellationToken stop){
        var id=video.VideoId;
        var held=RecordingLyricsHoldStore.Shared;
        var hints=_vocalHints421.GetValueOrDefault(id)??Array.Empty<string>();
        var pool=hints.Concat(_library.SelectMany(f=>f.Videos).Where(x=>x.IsOffline)
            .Select(x=>x.VideoId)).Where(x=>x!=id && GospelDiscoveryProcess.ValidId(x) && !held.IsHeld(x))
            .Distinct().Take(32).Select(x=>Offline390(x)).OfType<LibraryVideo>()
            .Where(x=>!held.IsRecordBlocked(x)).Prepend(target)
            .Where(x=>!string.IsNullOrEmpty(x.LocalPath) && Path.IsPathFullyQualified(x.LocalPath) &&
                !x.LocalPath.StartsWith(@"\\") && new DriveInfo(Path.GetPathRoot(x.LocalPath)!).DriveType==DriveType.Fixed)
            .Take(5).ToArray();
        if(pool.Length<3 || pool[0]!=target)return null;
        var files=pool.Select(x=>x.LocalPath!).ToArray();
        string Stamp()=>JsonSerializer.Serialize(new{key,items=pool.Select(x=>new{x.VideoId,x.LocalPath,
            epoch=held.ReviewEpoch(x.VideoId),time=File.GetLastWriteTimeUtc(x.LocalPath!),size=new FileInfo(x.LocalPath!).Length})});
        var stamp=Stamp();
        if(stamp==_bank421)return _nominee421;
        _bank421=stamp;_nominee421=null;
        var dir=Path.Combine(AppContext.BaseDirectory,"ai","acoustic-shadow");
        var scratch=Path.Combine(VocalFolder390(),Guid.NewGuid().ToString("N"));
        try{
            Directory.CreateDirectory(scratch);
            var psi=new ProcessStartInfo(Path.Combine(dir,"runtime","python.exe")){
                WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
            foreach(var arg in new[]{"-E","-s","-B","nominate421.py"})psi.ArgumentList.Add(arg);
            await Task.Run(()=>{
                foreach(var path in files){
                    stop.ThrowIfCancellationRequested();
                    var output=Path.Combine(scratch,Guid.NewGuid().ToString("N")+".wav");
                    DecodePcm421(path,output,2);
                    psi.ArgumentList.Add(output);
                }
            },stop);
            using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stop);
            timeout.CancelAfter(TimeSpan.FromSeconds(65));
            using var p=Process.Start(psi)??throw new IOException("worker421");
            using var reg=timeout.Token.Register(()=>{try{p.Kill(true);}catch{}});
            var outputTask=p.StandardOutput.ReadToEndAsync();
            var err=p.StandardError.ReadToEndAsync();
            await p.WaitForExitAsync(timeout.Token);
            await err;
            if(p.ExitCode!=0 || !int.TryParse(await outputTask,out int n) || n<0 || n>=pool.Length-1)return null;
            if(stamp!=Stamp() || !SurfaceAvailable389(video) || Binding389(video)!=key ||
                pool.Any(x=>Offline390(x.VideoId)!=x || held.IsHeld(x.VideoId)))return null;
            AppLog.Info($"V421 referência acústica candidata; banco={pool.Length-1}; verificação de acompanhamento pendente");
            return _nominee421=pool[n+1].VideoId;
        }finally{try{Directory.Delete(scratch,true);}catch(IOException){}}
    }
    private static double Decode390(string path,string output)=>DecodePcm421(path,output,1);
    private static double DecodePcm421(string path,string output,int channels)
    {
        using var reader=new MediaFoundationReader(path);
        if(reader.TotalTime.TotalSeconds is < 3 or > 600)throw new InvalidDataException("Duração inválida");
        using var converter=new MediaFoundationResampler(reader,new WaveFormat(16000,16,channels));
        using var writer=new WaveFileWriter(output,converter.WaveFormat);
        byte[] buffer=new byte[32000];
        int total=0,n;
        while((n=converter.Read(buffer,0,buffer.Length))>0){
            total+=n;
            if(total>600*32000*channels)throw new InvalidDataException("PCM longo");
            writer.Write(buffer,0,n);
        }
        return total/(32000d*channels);
    }

    private static async Task<Word390[]> Transcribe390(string path,CancellationToken stop)
    {
        var model=LiveAudioTranscriptionService.ModelPath;
        using var check=File.OpenRead(model);
        if(!Convert.ToHexString(await SHA256.HashDataAsync(check,stop)).Equals(
            WhisperModelManager.ExpectedSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Hash do modelo Whisper divergente.");
        AppLog.Info($"Whisper CPU avx={System.Runtime.Intrinsics.X86.Avx.IsSupported} avx2={System.Runtime.Intrinsics.X86.Avx2.IsSupported} fma={System.Runtime.Intrinsics.X86.Fma.IsSupported} logical={Environment.ProcessorCount} vcompSystem={File.Exists(Path.Combine(Environment.SystemDirectory,"vcomp140.dll"))}");
        using var factory=WhisperDiagnostics.CreateFactory(model);
        using var processor=factory.CreateBuilder().WithLanguage("pt").WithTokenTimestamps().Build();
        using var audio=File.OpenRead(path);
        var words=new List<Word390>();
        await foreach(var segment in processor.ProcessAsync(audio,stop)) {
            foreach(var word in LiveAudioTranscriptionService.BuildWordCues(segment.Tokens,0))
                words.Add(new(word.StartSeconds,word.EndSeconds,word.Text));
        }
        AppLog.Info("V390 reconhecimento PT palavras="+words.Count+" runtime="+Whisper.net.LibraryLoader.RuntimeOptions.LoadedLibrary);
        return words.ToArray();
    }

    private static Task<Proposal390> Align390(object request,string reference,string target,CancellationToken stop,string app)
        => AlignWorker429(request,reference,target,stop,app,null);

    // Decode stereo only after a specific mono insufficiency, with the caller's source file lock held.
    private static async Task<Proposal390> AlignWithResidual429(object request,string reference,string target,
        string sourcePath,CancellationToken stop,string app)
    {
        try{return await Align390(request,reference,target,stop,app);}
        catch(InvalidDataException ex) when(reference!=target && ex.Message=="insufficient shared accompaniment"){
            stop.ThrowIfCancellationRequested();
            var stereo=Path.Combine(Path.GetDirectoryName(reference)!,"source-stereo429.wav");
            DecodePcm421(sourcePath,stereo,2);
            stop.ThrowIfCancellationRequested();
            return await AlignWorker429(request,reference,target,stop,app,stereo);
        }
    }

    private static async Task<Proposal390> AlignWorker429(object request,string reference,string target,CancellationToken stop,string app,string? stereo)
    {
        var dir=Path.Combine(app,"ai","acoustic-shadow");
        var psi=new ProcessStartInfo(Path.Combine(dir,"runtime","python.exe")){
            WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,
            RedirectStandardOutput=true,RedirectStandardError=true,StandardInputEncoding=new System.Text.UTF8Encoding(false)};
        foreach(var arg in new[]{"-E","-s","-B","vocal390.py",reference,target})psi.ArgumentList.Add(arg);
        if(stereo!=null)psi.ArgumentList.Add(stereo);
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stop);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));
        using var p=Process.Start(psi)??throw new IOException("worker");
        using var cancel=timeout.Token.Register(()=>{try{p.Kill(true);}catch{}});
        var output=p.StandardOutput.ReadToEndAsync();
        var error=p.StandardError.ReadToEndAsync();
        await p.StandardInput.WriteAsync(JsonSerializer.Serialize(request));
        p.StandardInput.Close();
        await p.WaitForExitAsync(timeout.Token);
        var json=await output;
        var reason=await error;
        if(p.ExitCode!=0 || json.Length>500000)
            throw new InvalidDataException(p.ExitCode==2?reason.Trim():"Falha no alinhamento acústico.");
        return JsonSerializer.Deserialize<Proposal390>(json)??throw new InvalidDataException();
    }

    private LyricsPreview? _visualOnly434;
    private string? _visualEpoch434;
    private bool _dispatch434;
    private string _lastStatus434="";
    private readonly Evidence394 _arrival434=new();
    private bool _watch434;

    private void Report434(string id,string state,string message) {
        string key=_playerSessionId+"|"+id+"|"+state;
        if(key==_lastStatus434)return;
        _lastStatus434=key;
        AppLog.Info("V434 "+id+" "+state);
        if(_currentVideo?.VideoId==id && !_lyricsEditorHasUnsavedChanges && !CurrentRecordingLyricsHeld &&
           _cues.Count==0 && !SavedLyricsOptOutActiveForCurrentVideo)
            LinkLyricsStatusText.Text=message;
    }

    // The offer must still describe this exact run of the current surface.
    private bool VisualOnly434(LibraryVideo v) =>
        _visualOnly434 is {} offer && ReferenceEquals(offer,_offer389) &&
        ReferenceEquals(offer,_currentCatalogLyrics) && _currentCatalogLyricsVideoId==v.VideoId &&
        ReferenceEquals(v,_currentVideo) && _binding389==Binding389(v) &&
        !CurrentRecordingLyricsHeld && _visualEpoch434==RecordingLyricsHoldStore.Shared.ReviewEpoch(v.VideoId) &&
        _cues.Count==0 && v.Cues.Count==0 && string.IsNullOrWhiteSpace(v.FullLyrics) &&
        _cards389.Count>=2 && offer.PlainText==string.Join("\n",_cards389.Select(c=>c.text)) &&
        (!_automaticMusic.TryGetValue(v.VideoId,out var slot) ||
          (slot.Result.Text==null && slot.Result.TextAlternatives.Count==0));

    private async void Schedule434(LibraryVideo v) {
        if(_dispatch434 || _working390)return;
        _dispatch434=true;
        try{
            // Coalesce discovery and OCR callbacks before taking a snapshot.
            await Task.Yield();
            if(_working390 || !SurfaceAvailable389(v) || _lastPlayerState!=1 ||
               _manualProjectionMode || _automaticLyricsActive || _binding389!=Binding389(v))return;
            var id=v.VideoId;
            var key=Binding389(v);
            var session=_playerSessionId;
            var epoch=RecordingLyricsHoldStore.Shared.ReviewEpoch(id);
            var plain=Untimed390(v);
            var cards=_cards389.ToArray();
            if(plain.Length<2 && cards.Length<2){
                Report434(id,"awaiting_text","Aguardando letra ou trechos legíveis no vídeo.");
                return;
            }
            var text=string.Join("\n",plain);
            var raw=VisualOnly434(v);
            bool Same()=>SurfaceAvailable389(v) && _playerSessionId==session && _lastPlayerState==1 &&
                Binding389(v)==key && RecordingLyricsHoldStore.Shared.ReviewEpoch(id)==epoch &&
                !_manualProjectionMode && !_automaticLyricsActive && raw==VisualOnly434(v) &&
                Untimed390(v).SequenceEqual(plain);
            bool CanApply()=>Same() && !CurrentRecordingLyricsHeld && _cues.Count==0 && v.Cues.Count==0 &&
                string.IsNullOrWhiteSpace(v.FullLyrics) && !_working390;
            if(plain.Length>=2 && CanApply()){
                var composition=SyncProfileStore.BuildCompositionKey(MusicTrackBox.Text,MusicArtistBox.Text,v.Composer);
                if(!_watch434){_watch434=true;Closed+=(_,_)=>_arrival434.Dispose();}
                _arrival434.Watch(SyncProfileStore.DefaultDirectory);
                var identity=JsonSerializer.Serialize(new{key,epoch,composition,raw,
                    revision=SyncProfileStore.ComputeLyricsRevision(text),duration=Math.Round(_playerDurationSeconds,2)});
                if(composition.Length>0 && _arrival434.Take(identity,Environment.TickCount64,false)){
                    // Only a reopened Validated profile with complete canonical coverage can commit.
                    if(await TryApplyValidatedYouTubeProfileAsync(id,text,_linkCheckToken,session,
                            ()=>CanApply() && !_arrival434.Dirty)){
                        AppLog.Info("V434 "+id+" exact_validated_applied");
                        return;
                    }
                    if(!Same() || _cues.Count!=0 || v.Cues.Count!=0)return;
                }
            }
            if(raw && Offline390(id)==null){
                Report434(id,"visual_text_only","Letra visual para revisão. Sem fonte vocal confirmada.");
                return;
            }
            await PrepareVocal390(v,cards,false);
        }catch(OperationCanceledException){}
        catch(Exception ex){AppLog.Error("V434 preparação automática",ex);}
        finally{_dispatch434=false;}
    }

    private string[] Untimed390(LibraryVideo v)
    {
        var id=v.VideoId;
        string? plain=null;
        if(CurrentRecordingLyricsHeld){
            if(_replacementResults.TryGetValue(id,out var hit) &&
               hit.Key==RecordingLyricsHoldStore.Shared.ReplacementSearchKey(id,v) &&
               hit.Result.State!="replacement_incomplete_review" && hit.Result.TextAlternatives.Count==1)
                plain=hit.Result.TextAlternatives[0].PlainText;
        }else if(!string.IsNullOrWhiteSpace(v.FullLyrics))plain=v.FullLyrics;
        else if(_automaticMusic.TryGetValue(id,out var prepared) && prepared.Result.Text is {} candidate)
            plain=candidate.PlainText;
        else if(_cues.Count==0 && v.Cues.Count==0 && ReferenceEquals(v,_currentVideo) &&
                _binding389==Binding389(v) && _offer389 is {} ranked &&
                ReferenceEquals(ranked,_currentCatalogLyrics) && _currentCatalogLyricsVideoId==id &&
                _automaticMusic.TryGetValue(id,out var conflict) && conflict.Result.Recording==id &&
                conflict.Result.State=="text_review_conflict" &&
                ReferenceEquals(ranked,AutomaticMusicPreparation.DistinctVisualText425(
                    conflict.Result.TextAlternatives,_cards389.Select(c=>c.text).ToArray())))
            // Text only. Recheck after seeks and each await. No OCR timestamp is a vocal onset.
            plain=ranked.PlainText;
        else if(VisualOnly434(v))plain=_visualOnly434!.PlainText;
        return string.IsNullOrWhiteSpace(plain)||plain.Length>80000?Array.Empty<string>():
            plain.Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
    }

    // The saved anchors must form a unique subsequence in the proposed text.
    // Keep every existing cue object, including manual flags and occurrence metadata.
    private static LyricCue[]? FillVocalGaps(LyricCue[] saved,VisibleCard[] proposal)
    {
        if(saved.Length<2 || proposal.Length<=saved.Length || proposal.Length>400)return null;
        static string Clean(string text)=>string.Join(" ",text.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries));
        var indexes=new int[saved.Length];
        int left=0;
        for(int i=0;i<saved.Length;i++){
            var cue=saved[i];
            if(string.IsNullOrWhiteSpace(cue.Text) || !double.IsFinite(cue.Seconds) || cue.Seconds<0 ||
                (cue.NeedsReview && !cue.IsManual) || (i>0 && saved[i-1].Seconds>=cue.Seconds))return null;
            while(left<proposal.Length && Clean(proposal[left].text)!=Clean(cue.Text))left++;
            if(left==proposal.Length || Math.Abs(cue.Seconds-proposal[left].start)>.5)return null;
            indexes[i]=left++;
        }
        int right=proposal.Length-1;
        for(int i=saved.Length-1;i>=0;i--){
            while(right>=0 && Clean(proposal[right].text)!=Clean(saved[i].Text))right--;
            if(right--!=indexes[i])return null;
        }
        if(indexes[0]!=0 || indexes[^1]!=proposal.Length-1)return null;
        var result=new List<LyricCue>();
        int k=0;
        for(int j=0;j<proposal.Length;j++){
            var p=proposal[j];
            if(string.IsNullOrWhiteSpace(p.text) || !double.IsFinite(p.end) ||
               !(p.start>=0 && p.start<p.end) || (j>0 && p.start<proposal[j-1].end))return null;
            var next=indexes[k]==j?saved[k++]:new LyricCue{Seconds=p.start,Text=p.text,NeedsReview=true};
            if(result.Count>0 && next.Seconds-result[^1].Seconds<.1)return null;
            result.Add(next);
        }
        return result.ToArray();
    }

    // Change only an isolated, flagged, nonmanual estimate between two
    // independently retained neighbours. No global shift or interpolation.
    private static LyricCue[]? RepairDrift415(LyricCue[] saved,VisibleCard[] plan){
        if(saved.Length<3||saved.Length!=plan.Length||saved.Length>400)return null;
        var copy=saved.ToArray();
        bool changed=false;
        for(int i=0;i<plan.Length;i++){
            var c=saved[i];var p=plan[i];
            if(string.IsNullOrWhiteSpace(c.Text)||c.Text!=p.text||!double.IsFinite(c.Seconds)||c.Seconds<0||
                !double.IsFinite(p.start)||!double.IsFinite(p.end)||p.start<0||p.start>=p.end||
                (i>0&&(p.start<plan[i-1].end||c.Seconds<=saved[i-1].Seconds)))return null;
            double delta=Math.Abs(c.Seconds-p.start);
            if(delta<=.25)continue;
            if(delta>2||i==0||i==plan.Length-1||c.IsManual||!c.NeedsReview||
               saved[i-1].NeedsReview||saved[i+1].NeedsReview||
               p.start-saved[i-1].Seconds<.1||saved[i+1].Seconds-p.start<.1)return null;
            var updated=CloneLyricCue(c);
            updated.Seconds=p.start;
            copy[i]=updated;changed=true;
        }
        return changed?copy:null;
    }

    // Reuse a single exact, pre-existing acoustic word analysis, never a UI timestamp.
    // No PCM, model or approved line timeline is required on this route.
    private static Word390[]? LinkWords393(SyncProfile[] all,string id,double duration,string composition,string revision,string? expectedFingerprint)
    {
        if(!GospelDiscoveryProcess.ValidId(id) || !(duration>0 && duration<=600) ||
           string.IsNullOrWhiteSpace(composition) || string.IsNullOrWhiteSpace(revision))return null;
        var matches=all.Where(p=>p.SourceVideoId==id && p.CompositionKey==composition &&
            p.LyricsRevision==revision && Math.Abs(p.SourceDurationSeconds-duration)<=.5).Take(2).ToArray();
        if(matches.Length!=1)return null;
        var profile=matches[0];
        // The original producer emits WhisperX local profiles with a SHA-256 v2 audio key.
        // Never strip that key or silently downgrade to a video-only match.
        if(!string.IsNullOrWhiteSpace(profile.ArrangementFingerprint)){
            if(profile.EngineVersion!="whisperx-pt-forced-alignment-v1" ||
                !System.Text.RegularExpressions.Regex.IsMatch(profile.ArrangementFingerprint,
                    @"\Asha256:v2:[a-f0-9]{64}\z") ||
                !string.Equals(profile.ArrangementFingerprint,expectedFingerprint,StringComparison.Ordinal))return null;
        }else if(!string.IsNullOrWhiteSpace(expectedFingerprint))return null;
        if((profile.EngineVersion??"").StartsWith("whisper.net-",StringComparison.OrdinalIgnoreCase))return null;
        if(profile.Status is not (SyncProfileStatus.Prepared or SyncProfileStatus.NeedsReview) ||
            profile.Words is not { Count: >= 6 and <= 5000 } || string.IsNullOrWhiteSpace(profile.AlignmentModel) ||
            profile.AppliedCorrections is not {Count:0})return null;
        var words=new List<Word390>();
        double end=0;
        foreach(var w in profile.Words){
            if(w==null || !w.IsValid || w.StartSeconds<end || w.EndSeconds>duration ||
                w.AlignmentScore is not double score || !double.IsFinite(score) ||
                (!string.IsNullOrWhiteSpace(w.Layer) && !string.Equals(w.Layer,"lead",StringComparison.OrdinalIgnoreCase)) ||
                w.Text.Length>120)return null;
            words.Add(new Word390(w.StartSeconds,w.EndSeconds,w.Text));
            end=w.EndSeconds;
        }
        return words.ToArray();
    }

    private static async Task<Proposal390?> BuildLink393(string directory,string app,string id,double duration,
        string composition,string revision,string[] plain,string? expectedFingerprint,string lyricKey,CancellationToken stop)
    {
        if(plain.Length<2 || plain.Length>400)return null;
        if(string.IsNullOrWhiteSpace(lyricKey))return null;
        var profiles=await SyncProfileStore.FindCandidatesAsync(directory,composition,stop);
        var words=LinkWords393(profiles.ToArray(),id,duration,composition,lyricKey,expectedFingerprint);
        if(words==null)return null;
        var request=new{video=id,reference=id,duration,targetDuration=duration,revision,plain,
            cards=Array.Empty<VisibleCard>(),words};
        // Same-source branch in vocal390.draft never opens a media path.
        var proposal=await Align390(request,"words-only","words-only",stop,app);
        if(proposal.video!=id || proposal.reference!=id || proposal.revision!=revision ||
           proposal.duration!=duration || proposal.projection_authority || proposal.lines!=plain.Length ||
           proposal.phrases.Length<2 || proposal.phrases.Length>plain.Length)return null;
        double previous=0;
        foreach(var phrase in proposal.phrases){
            if(!(previous<=phrase.start && phrase.start<phrase.end && phrase.end<=duration) ||
                !plain.Contains(phrase.text,StringComparer.Ordinal) ||
                !words.Any(w=>w.start==phrase.start) || !words.Any(w=>w.end==phrase.end))return null;
            previous=phrase.end;
        }
        return proposal with {kind="exact_profile_words_review"};
    }

    private static Proposal390 SaveLink393(string directory,Proposal390 proposal)
    {
        if(!GospelDiscoveryProcess.ValidId(proposal.video) || proposal.video!=proposal.reference ||
           proposal.projection_authority || proposal.kind!="exact_profile_words_review")throw new InvalidDataException();
        Directory.CreateDirectory(directory);
        var path=Path.Combine(directory,proposal.video+".link393.json");
        var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        var bytes=JsonSerializer.SerializeToUtf8Bytes(proposal);
        try{
            File.WriteAllBytes(temp,bytes);
            if(!File.ReadAllBytes(temp).SequenceEqual(bytes))throw new IOException("Divergência no rascunho");
            File.Move(temp,path,true);
            var restored=File.ReadAllBytes(path);
            if(!restored.SequenceEqual(bytes))throw new IOException("Rascunho alterado");
            return JsonSerializer.Deserialize<Proposal390>(restored)??throw new InvalidDataException();
        }finally{File.Delete(temp);}
    }

    private static Word390[]? Donor396(SyncProfile[] profiles,string video,string reference,
        double duration,string composition,string text,string hash)
    {
        if(Reference390(video)!=reference || video==reference || string.IsNullOrWhiteSpace(hash))return null;
        return LinkWords393(profiles,reference,duration,composition,text,hash);
    }

    private static async Task<Proposal390?> Transfer396(string directory,string video,string reference,
        string target,string source,double duration,string composition,string revision,string[] plain,
        string text,string? targetKey,CancellationToken stop) {
        var profiles=(await SyncProfileStore.FindCandidatesAsync(directory,composition,stop)).ToArray();
        if(!profiles.Any(p=>p.SourceVideoId==reference && p.LyricsRevision==text &&
            p.EngineVersion=="whisperx-pt-forced-alignment-v1" && !string.IsNullOrWhiteSpace(p.ArrangementFingerprint)))return null;
        using var lockA=File.OpenRead(source);
        using var lockB=File.OpenRead(target);
        var hash=(await LocalAudioFingerprintService.CreateAsync(source,cancellationToken:stop)).AudioContentHash;
        if(!string.IsNullOrWhiteSpace(targetKey) && targetKey!=
            (await LocalAudioFingerprintService.CreateAsync(target,cancellationToken:stop)).AudioContentHash)return null;
        var scratch=Path.Combine(VocalFolder390(),Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(scratch);
        try{
            var a=Path.Combine(scratch,"source.wav");
            var b=Path.Combine(scratch,"target.wav");
            var words=Donor396(profiles,video,reference,Decode390(source,a),composition,text,hash);
            if(words==null)return null;
            stop.ThrowIfCancellationRequested();
            var targetDuration=Decode390(target,b);
            if(Math.Abs(duration-targetDuration)>=.75)return null;
            var result=await AlignWithResidual429(new{video,reference,duration,targetDuration,revision,plain,
                cards=Array.Empty<VisibleCard>(),words,allowSegments=true},a,b,source,stop,AppContext.BaseDirectory);
            if(result.video!=video || result.reference!=reference || result.duration!=duration ||
                result.revision!=revision || result.projection_authority || result.lines!=plain.Length ||
                result.phrases.Length<2 || result.phrases.Length>plain.Length)return null;
            double end=0;
            int cursor=0;
            foreach(var p in result.phrases){
                if(!(end<=p.start && p.start<p.end && p.end<=duration))return null;
                while(cursor<plain.Length && plain[cursor]!=p.text)cursor++;
                if(cursor++>=plain.Length)return null;
                end=p.end;
            }
            return result with {kind="donor396_review"};
        }finally{Directory.Delete(scratch,true);}
    }

    private async Task<bool> TryLink393(LibraryVideo v,string[] plain,string key,string session,
        double duration,string revision,bool review,CancellationToken stop,bool preferCache=false)
    {

        var id=v.VideoId;
        var held=RecordingLyricsHoldStore.Shared;
        var epoch=held.ReviewEpoch(id);
        string Composition()=>SyncProfileStore.BuildCompositionKey(MusicTrackBox.Text,MusicArtistBox.Text,v.Composer);
        var composition=Composition();
        var fingerprint=v.AudioContentHash;
        string Revision()=>SyncProfileStore.ComputeLyricsRevision(string.IsNullOrWhiteSpace(v.FullLyrics)
            ?string.Join("\n",plain):v.FullLyrics);
        var lyricKey=Revision();
        bool Current()=>!stop.IsCancellationRequested && session==_playerSessionId && SurfaceAvailable389(v) &&
            Binding389(v)==key && Math.Abs(duration-_playerDurationSeconds)<.1 &&
            !CurrentRecordingLyricsHeld && held.ReviewEpoch(id)==epoch && Composition()==composition &&
            v.AudioContentHash==fingerprint && Revision()==lyricKey && Untimed390(v).SequenceEqual(plain);
        if(!Current() || plain.Length<2 || string.IsNullOrWhiteSpace(MusicTrackBox.Text) ||
           string.IsNullOrWhiteSpace(MusicArtistBox.Text)){
            if(review && !preferCache)StatusText.Text="Aguardando identificação e letra independente para a análise por link.";
            return false;
        }
        if(!_watchBound394) {
            _watchBound394=true;
            Closed+=(_,_)=>{_profiles394.Dispose();CancelWarm394();};
        }
        var donorId=Reference390(id);
        var donor=donorId==id?null:Offline390(donorId);
        var local=donor==null?null:Offline390(id);
        var sourcePath=donor?.LocalPath;
        var targetPath=local?.LocalPath;
        var donorEpoch=held.ReviewEpoch(donorId);
        var identity394=JsonSerializer.Serialize(new{preferCache,session,key,composition,fingerprint,lyricKey,epoch,donorEpoch,sourcePath,targetPath,seconds=Math.Round(duration,1)});
        _profiles394.Watch(SyncProfileStore.DefaultDirectory);
        if(!_profiles394.Take(identity394,Environment.TickCount64,review))return false;
        _working390=true;
        try{
            var result=await Task.Run(()=>BuildLink393(SyncProfileStore.DefaultDirectory,AppContext.BaseDirectory,
                id,duration,composition,revision,plain,fingerprint,lyricKey,stop),stop);
            if(!Current() || _profiles394.Dirty)return false;
            if(result==null && donor!=null && local!=null && sourcePath!=null && targetPath!=null &&
                !held.IsHeld(donorId) && plain.Length<=400){
                result=await Task.Run(()=>Transfer396(SyncProfileStore.DefaultDirectory,id,donorId,targetPath,
                    sourcePath,duration,composition,revision,plain,lyricKey,fingerprint,stop),stop);
                if(!Current() || _profiles394.Dirty || held.ReviewEpoch(donorId)!=donorEpoch || held.IsHeld(donorId) ||
                    !ReferenceEquals(local,Offline390(id)) || !ReferenceEquals(donor,Offline390(donorId)) ||
                    sourcePath!=donor.LocalPath || targetPath!=local.LocalPath)return false;
                if(result!=null && (!preferCache || (result.phrases.Length==plain.Length &&
                    result.phrases.Select(p=>p.text).SequenceEqual(plain)))){
                    var dir=VocalFolder390();
                    Directory.CreateDirectory(dir);
                    var path=Path.Combine(dir,id+".donor396.json");
                    var bytes=JsonSerializer.SerializeToUtf8Bytes(result);
                    var tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
                    try{
                        File.WriteAllBytes(tmp,bytes);
                        if(!File.ReadAllBytes(tmp).SequenceEqual(bytes))throw new InvalidDataException();
                        File.Move(tmp,path,true);
                        if(!File.ReadAllBytes(path).SequenceEqual(bytes))throw new InvalidDataException();
                    }finally{File.Delete(tmp);}
                    var note=$"Referência {donorId} → {id} | {result.phrases.Length}/{result.lines} em consulta";
                    LinkLyricsStatusText.Text=note;
                    if(review)System.Windows.MessageBox.Show(this,note+"\n"+string.Join("\n",
                        result.phrases.Take(10).Select(p=>$"{p.start:F2}  {p.text}")));
                    return true;
                }
            }
            if(preferCache && (result==null || result.phrases.Length!=plain.Length ||
                !result.phrases.Select(p=>p.text).SequenceEqual(plain)))return false;
            if(result==null){
                if(review)StatusText.Text="Sem análise vocal compatível com esta gravação e letra. A legenda não define entradas vocais.";
                return false;
            }
            var proposal=SaveLink393(VocalFolder390(),result);
            var summary=$"Análise por link {id} — {proposal.phrases.Length}/{proposal.lines} frases para conferir";
            AppLog.Info(summary);
            LinkLyricsStatusText.Text=summary;
            if(!review)return true;
            var preview=string.Join("\n",proposal.phrases.Take(10).Select(p=>$"{p.start:F2}–{p.end:F2}  {p.text}"));
            var saved=_cues.ToArray();
            var snapshot=JsonSerializer.Serialize(saved);
            var repair=FillVocalGaps(saved,proposal.phrases)??RepairDrift415(saved,proposal.phrases);
            if(repair!=null && repair.Length==saved.Length)summary+=" — ajustar desvios marcados em rascunho";
            else if(repair!=null)summary+=$" — preencher {repair.Length-saved.Length} lacuna(s) internas mantendo os tempos existentes";
            bool Eligible()=>Current() && !_profiles394.Dirty && Reference390(id)==id && snapshot==JsonSerializer.Serialize(_cues.ToArray()) &&
                (saved.Length==0?v.Cues.Count==0:repair!=null && snapshot==JsonSerializer.Serialize(v.Cues.ToArray())) &&
                proposal.lines==proposal.phrases.Length &&
                !_automaticLyricsActive && !_manualProjectionMode && proposal.phrases.Select(p=>p.text).SequenceEqual(plain);
            if(!Eligible()){
                System.Windows.MessageBox.Show(this,summary+"\n"+preview+"\nSomente consulta.");
                return true;
            }
            if(System.Windows.MessageBox.Show(this,summary+"\n"+preview+"\nAbrir rascunho para revisão?",
                "Análise por link",System.Windows.MessageBoxButton.YesNo)!=System.Windows.MessageBoxResult.Yes ||
                !Eligible() || !CanBeginLegacyCueEdit())return true;
            if(repair!=null){_cues.Clear();_cues.AddRange(repair);}
            else _cues.AddRange(proposal.phrases.Select(p=>new LyricCue{Seconds=p.start,Text=p.text,NeedsReview=true}));
            RefreshCueList();
            _lastAutomaticCue=-1;
            StageLegacyCueChanges("Confira cada entrada vocal antes de salvar.",string.Join("\n",plain));
            WorkspaceTabs.SelectedItem=ManualSyncTab;
            return true;
        }catch(OperationCanceledException){}
        catch(Exception ex){
            AppLog.Error("Análise de palavras por link",ex);
            if(review && Current())StatusText.Text="Não foi possível confirmar as palavras nesta gravação.";
        }finally{_working390=false;}
        return false;
    }

    // A visual draft is independent from all vocal profiles. Require every
    // matched line in order, with explicit occurrences and no inferred timestamps.
    private static VisibleCard[] ScreenDraft412(string[] plain,VisibleCard[] cards,double duration){
        var draft=ScreenDraft412(plain,cards,duration,null,null,1.0,out var covered,out var total);
        return covered==total?draft:Array.Empty<VisibleCard>();
    }
    private static VisibleCard[] ScreenDraft412(string[] plain,VisibleCard[] cards,double duration,
        string? title,string? artist,double minimumConfidence,out int covered,out int total){
        covered=0;total=plain.Length;
        string Norm(string x)=>System.Text.RegularExpressions.Regex.Replace(x.Trim().Normalize(),@"\s+"," ").ToUpperInvariant();
        if(!double.IsFinite(duration)||duration<=0||plain.Length is <2 or >300||
           plain.Select(Norm).Distinct().Count()<2)return Array.Empty<VisibleCard>();
        var matched=Field438.MatchCards(plain,cards.Select(c=>c.text).ToArray(),title,artist,minimumConfidence,out covered);
        if(matched.Length<2)return Array.Empty<VisibleCard>();
        var draft=matched.Select(m=>new VisibleCard(cards[m.FirstCard].start,cards[m.LastCard].end,
            string.Join("\n",plain.Skip(m.FirstLine).Take(m.LineCount)))).ToArray();
        double last=-1;
        for(int i=0;i<draft.Length;i++){
            var c=draft[i];
            if(!double.IsFinite(c.start)||!double.IsFinite(c.end)||c.start<0||c.start<last||
               c.end<=c.start||c.end>duration)return Array.Empty<VisibleCard>();
            last=c.end;
        }
        return draft;
    }
    private bool ReviewScreen412(LibraryVideo v,VisibleCard[] cards){
        var key=Binding389(v);
        var plain=Untimed390(v);
        var match=ScreenDraft412(plain,cards,_playerDurationSeconds,v.TrackName,v.Artist,.85,out var covered,out var total);
        bool Safe()=>SurfaceAvailable389(v)&&Binding389(v)==key&&!CurrentRecordingLyricsHeld&&
            !_automaticLyricsActive&&!_manualProjectionMode&&_cues.Count==0&&v.Cues.Count==0&&
            !string.IsNullOrWhiteSpace(v.FullLyrics)&&Untimed390(v).SequenceEqual(plain);
        if(match.Length==0||covered<2||!Safe())return false;
        var complete=covered==total;
        var coverage=complete?"Cobertura visual completa.":$"Cobertura visual parcial: {covered}/{total} linhas. Linhas não capturadas não serão inferidas.";
        LinkLyricsStatusText.Text=coverage+" Rascunho exige revisão; não comprova entrada vocal.";
        var preview=string.Join("\n",match.Take(8).Select(x=>$"{x.start:F2} s   {x.text}"));
        var prompt=coverage+"\n\n"+preview+"\n\nAbrir marcações de tela para conferir? Não indicam entrada vocal."+
            (complete?"":" Complete as linhas ausentes antes de salvar.");
        if(System.Windows.MessageBox.Show(this,prompt,"Rascunho visual",System.Windows.MessageBoxButton.YesNo)!=System.Windows.MessageBoxResult.Yes)
            return true;
        if(!Safe()||!CanBeginLegacyCueEdit())return true;
        _cues.AddRange(match.Select((c,i)=>new LyricCue{Seconds=c.start,Text=c.text,NeedsReview=true}));
        RefreshCueList();_lastAutomaticCue=-1;
        StageLegacyCueChanges((complete?"Confira o canto antes de salvar.":$"Rascunho parcial {covered}/{total}. Complete as linhas ausentes antes de salvar.")+" Marcas de tela sem antecipação.",string.Join("\n",plain));
        WorkspaceTabs.SelectedItem=ManualSyncTab;
        return true;
    }
    private async void ReviewVocal390(object sender,System.Windows.RoutedEventArgs e)
    {
        try{
            if(_currentVideo is not {} v || !SurfaceAvailable389(v)) {
                StatusText.Text="Abra a gravação online e aguarde a identificação da duração.";return;
            }
            var path=Path.Combine(VocalFolder390(),v.VideoId+".json");
            if(!File.Exists(path)){
                if(ReviewScreen412(v,_cards389.ToArray()))return;
                if(Untimed390(v).Length<2){StatusText.Text="Aguardando texto ou cartões visuais.";return;}
                await PrepareVocal390(v,Array.Empty<VisibleCard>(),true);return;
            }
            using var doc=JsonDocument.Parse(File.ReadAllText(path));
            var root=doc.RootElement;
            if(root.GetProperty("binding").GetProperty("recording").GetString()!=v.VideoId ||
               Math.Abs(root.GetProperty("duration").GetDouble()-_playerDurationSeconds)>.1 ||
               root.GetProperty("projection_authority").GetBoolean())throw new InvalidDataException();
            var cards=root.GetProperty("cards").Deserialize<VisibleCard[]>()!;
            if(root.GetProperty("binding").GetProperty("session").GetString()!=_playerSessionId){
                if(!ReviewScreen412(v,_cards389.ToArray()))await PrepareVocal390(v,Array.Empty<VisibleCard>(),true);
                return;
            }
            if(root.GetProperty("timing_kind").GetString()=="visible_card_not_vocal_onset" &&
               root.GetProperty("binding").GetProperty("revision").GetString()==StructuralEditorDraftAdapter.Revision(v,_maxProjectionLines)
               && ReviewScreen412(v,cards))return;
            await PrepareVocal390(v,cards,true);
        }catch(Exception ex){AppLog.Error("V390 revisão",ex);StatusText.Text="Revisão vocal indisponível.";}
    }

    private async Task PrepareVocal390(LibraryVideo v,VisibleCard[] cards,bool review)
    {
        if(_working390 || !SurfaceAvailable389(v))return;
        var plain=Untimed390(v);
        if(cards.Length<2 && plain.Length<2)return;
        var id=v.VideoId;
        var key=Binding389(v);
        var session=_playerSessionId;
        var revision=StructuralEditorDraftAdapter.Revision(v,_maxProjectionLines);
        var duration=_playerDurationSeconds;
        var stop=_gospelStop.Token;
        var target=Offline390(id);
        var whisper=LiveAudioTranscriptionService.IsModelInstalled;
        var ctcDir=Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,"Lyravoxen","Models","CTC-PT");
        var ctcPossible=plain.Length>=4 && Directory.Exists(ctcDir) && !CurrentRecordingLyricsHeld && !VisualOnly434(v);
        var candidate=whisper?Reference390(id):id;
        if(candidate!=id && Offline390(candidate)==null)candidate=id;
        if(target!=null && candidate==id && !CurrentRecordingLyricsHeld && whisper && !VisualOnly434(v) &&
            duration>=60 && duration<=480 && plain.Length>=2){
            _working390=true;
            try{candidate=await Nominate421(v,target,key,stop)??id;}
            catch(OperationCanceledException){return;}
            catch(Exception ex){AppLog.Info("V421 sem indicação local: "+ex.GetType().Name);}
            finally{_working390=false;}
            if(stop.IsCancellationRequested || !SurfaceAvailable389(v) || Binding389(v)!=key ||
               CurrentRecordingLyricsHeld || target!=Offline390(id) || !Untimed390(v).SequenceEqual(plain))return;
        }
        var source=Offline390(candidate);
        // An exact sung local recording may supply its own word evidence.
        // If only the target exists, recognize its own words. Backing voices
        // are evidence for review only and never establish a lead vocal.
        if(source==null)source=target;
        var backingOnly=candidate!=Reference390(id) || (candidate!=id && ReferenceEquals(source,target));
        if(target==null || source==null || (!whisper && !ctcPossible)) {
            var linked=await TryLink393(v,plain,key,session,duration,revision,review,stop);
            if(!linked && SurfaceAvailable389(v) && Binding389(v)==key && !CurrentRecordingLyricsHeld && !review)
                Report434(id,target==null?"awaiting_audio_or_profile":"recognizer_unavailable",
                    target==null?"Letra em análise. Sem áudio local associado ou perfil exato confirmado.":
                    "Áudio disponível. Whisper ausente e CTC local sem condições de análise.");
            if(!linked && !VisualOnly434(v) && cards.Length>=2 && SurfaceAvailable389(v) && Binding389(v)==key && !CurrentRecordingLyricsHeld){
                var draft=ScreenDraft412(plain,cards,duration,v.TrackName,v.Artist,.85,out var covered,out var total);
                // V438-P12 shadow only: visible-card start times feed the temporal pass 2B of the
                // diagnosis. The draft above (ScreenDraft412) keeps using text only.
                var shadowTimes412=cards.Select(c=>c.start).ToArray();
                var shadow412=Field438.DiagnoseCards(plain,cards.Select(c=>c.text).ToArray(),v.TrackName,v.Artist,.85,shadowTimes412);
                // V438-P2 shadow only: if canonical text is empty during text_review_conflict,
                // diagnose a same-VideoId candidate only when the screen itself selects one.
                // Unresolved alternatives are counted, never chosen. Draft, cues and library stay unchanged.
                var shadowCandidate412="";
                if(plain.Length<2 && _automaticMusic.TryGetValue(id,out var conflict412) &&
                   conflict412.Result.Recording==id && conflict412.Result.State=="text_review_conflict"){
                    var alternatives412=conflict412.Result.TextAlternatives.Where(x=>!string.IsNullOrWhiteSpace(x.PlainText)).ToArray();
                    var supported412=AutomaticMusicPreparation.DistinctVisualText425(
                        conflict412.Result.TextAlternatives,cards.Select(c=>c.text).ToArray());
                    if(supported412!=null && !string.IsNullOrWhiteSpace(supported412.PlainText)){
                        var candidateLines412=supported412.PlainText.Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
                        var candidateDiag412=Field438.DiagnoseCards(candidateLines412,cards.Select(c=>c.text).ToArray(),v.TrackName,v.Artist,.85,shadowTimes412);
                        shadowCandidate412=$" sombra_candidato=unico linhas_candidato={candidateLines412.Length} {candidateDiag412.Format()}";
                    }else shadowCandidate412=$" sombra_candidato=conflito_nao_resolvido alternativas={alternatives412.Length}";
                }
                // V438-P4 shadow only: when the canonical text is empty, diagnose the PreparationCache
                // entry of this exact VideoId (read-only). Draft, cues, library, voz and projection stay unchanged.
                var shadowCache412="";
                if(plain.Length<2 && cards.Length>0){
                    try{
                        shadowCache412=" "+Field438PreparationCacheShadow.Summarize(
                            Path.Combine(Lyravoxen.AppDataPath.LocalApplicationData,"Lyravoxen","PreparationCache"),
                            id,cards.Select(c=>c.text).ToArray(),v.TrackName,v.Artist,shadowTimes412);
                    }catch(Exception ex){shadowCache412=" sombra_cache=erro:"+ex.GetType().Name;}
                }
                AppLog.Info($"V412 {id} tela={cards.Length} cartões mapeados={draft.Length} linhas={covered}/{total} voz=false {shadow412.Format()} projection_authority=false{shadowCandidate412}{shadowCache412}");
                if(draft.Length>=2)LinkLyricsStatusText.Text=$"Rascunho visual disponível: {covered}/{total} linhas. Confira em Revisar proposta vocal; sem validação vocal.";
            }
            return;
        }
        var reference=source.VideoId;
        var sourcePath=source.LocalPath!;
        var targetPath=target.LocalPath!;
        var held=RecordingLyricsHoldStore.Shared;
        var epoch=held.ReviewEpoch(id);
        var referenceEpoch=held.ReviewEpoch(reference);
        var held411=CurrentRecordingLyricsHeld;
        bool Current()=>held411==CurrentRecordingLyricsHeld && Untimed390(v).SequenceEqual(plain) && session==_playerSessionId && !stop.IsCancellationRequested && SurfaceAvailable389(v) && key==Binding389(v) &&
            Math.Abs(duration-_playerDurationSeconds)<.1 && held.ReviewEpoch(id)==epoch && held.ReviewEpoch(reference)==referenceEpoch &&
            ReferenceEquals(target,Offline390(id)) && ReferenceEquals(source,Offline390(reference)) &&
            source.LocalPath==sourcePath && target.LocalPath==targetPath && (id==reference||!held.IsHeld(reference));
        if(!Current())return;
        var localKey396=JsonSerializer.Serialize(new{session,key,plain,revision,reference,sourcePath,targetPath,epoch,referenceEpoch,whisper,ctcPossible,
            sourceStamp=FileStamp437(sourcePath),targetStamp=FileStamp437(targetPath),
            ctcStamp=ctcPossible?CtcStamp437(ctcDir):""});
        if(_attemptKey390!=localKey396){_attemptKey390=localKey396;_count390=0;_fail390=0;_retryVocal437=0;}
        if(!RetryVocal437(review,_fail390,_count390,cards.Length,Environment.TickCount64,_retryVocal437))return;
        var prep411=Stopwatch.StartNew();
        if(candidate==Reference390(id) && plain.Length>=2 && !CurrentRecordingLyricsHeld && (id==reference || source!=target) &&
            (id!=reference || !string.IsNullOrWhiteSpace(v.AudioContentHash))){
            if(await TryLink393(v,plain,key,session,duration,revision,review,stop,true)){
                _count390=Math.Max(1,cards.Length);
                AppLog.Info($"PREP411 route=profile totalMs={prep411.ElapsedMilliseconds}");
                return;
            }
            if(!Current() || !Untimed390(v).SequenceEqual(plain))return;
        }
        _count390=Math.Max(1,cards.Length);
        _working390=true;
        var folder=VocalFolder390();
        var scratch=Path.Combine(folder,Guid.NewGuid().ToString("N"));
        try {
            Directory.CreateDirectory(scratch);
            using var targetFile=File.OpenRead(targetPath);
            using var sourceFile=File.OpenRead(sourcePath);
            var hashes=await Task.Run(()=>{
                var targetHash=Convert.ToHexString(SHA256.HashData(targetFile));
                var sourceHash=id==reference?targetHash:Convert.ToHexString(SHA256.HashData(sourceFile));
                return (targetHash,sourceHash);
            },stop);
            var identity=hashes.targetHash+hashes.sourceHash;
            var speechKey=reference+":"+hashes.sourceHash+":"+WhisperModelManager.ExpectedSha256;
            var textKey=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(new {plain,cards}))));
            if(!Current())return;
            var path=Path.Combine(folder,id+".vocal390.json");
            Proposal390? Read(string file,bool compareCards=true){
                if(!File.Exists(file))return null;
                var receipt=JsonSerializer.Deserialize<Receipt390>(File.ReadAllText(file));
                var r=receipt?.proposal;
                if(receipt?.identity!=identity || (compareCards && receipt.textKey!=textKey) || r==null || r.video!=id || r.reference!=reference ||
                    (r.kind!="whisper_words_review" && r.kind!="phonetic_review" && r.kind!="ctc_review" && r.kind!="residual_review") || r.projection_authority || r.revision!=revision ||
                    Math.Abs(duration-r.duration)>.1 || r.phrases.Length<2 || r.phrases.Length>r.lines || r.lines>400)return null;
                double last=0;
                foreach(var p in r.phrases){
                    if(!(last<=p.start && p.start<p.end && p.end<=duration) || string.IsNullOrWhiteSpace(p.text))return null;
                    last=p.end;
                }
                return r;
            }
            var prior=Read(path);
            if(prior==null) {
                var result=await Task.Run(async ()=>{
                    var a=Path.Combine(scratch,"source.wav");
                    var b=id==reference?a:Path.Combine(scratch,"target.wav");
                    var targetDuration=Decode390(targetPath,b);
                    if(Math.Abs(targetDuration-duration)>=.75)throw new InvalidDataException("Duração do alvo divergente");
                    if(a!=b)Decode390(sourcePath,a);
                    var cached=_cache411.Read(speechKey);
                    var timer=Stopwatch.StartNew();
                    Word390[] speech;
                    bool nativeFailed=false;
                    try { speech=cached??(whisper?await Transcribe390(a,stop):Array.Empty<Word390>()); }
                    catch(InvalidOperationException ex) when(a==b && id==reference && ex.InnerException!=null &&
                        WhisperDiagnostics.IsNativeLoadFailure(ex.InnerException)){
                        stop.ThrowIfCancellationRequested();
                        AppLog.Error("V432 Whisper nativo indisponível. Verificando CTC local da própria gravação.",ex);
                        nativeFailed=true;
                        speech=Array.Empty<Word390>();
                    }
                    stop.ThrowIfCancellationRequested();
                    if(cached==null && !nativeFailed && speech.Length>0)_cache411.Put(speechKey,speech);
                    AppLog.Info($"PREP411 cache={cached!=null} inferenceMs={timer.ElapsedMilliseconds}");
                    try{
                        return await AlignWithResidual429(new{video=id,reference,duration,targetDuration,revision,cards,plain,words=speech,allowSegments=true,localReview420=true},a,b,sourcePath,stop,AppContext.BaseDirectory);
                    }catch(InvalidDataException ex) when(nativeFailed && ex.Message.Contains("missing vocal words",StringComparison.Ordinal)){
                        throw new InvalidDataException("Whisper nativo indisponível e CTC local sem evidência suficiente para esta gravação.",ex);
                    }
                },stop);
                if(!Current())return;
                var previous=Read(path,false);
                if(previous==null || (result.kind=="whisper_words_review" && previous.kind!="whisper_words_review") ||
                    (previous.kind==result.kind && result.phrases.Length>=previous.phrases.Length)){
                    var tmp=Path.Combine(scratch,"proposal.json");
                    File.WriteAllText(tmp,JsonSerializer.Serialize(new Receipt390(identity,result,textKey)));
                    if(Read(tmp)==null || !Current())throw new InvalidDataException("Identidade da proposta divergente");
                    File.Move(tmp,path,true);
                }else{
                    if(review)StatusText.Text="Proposta anterior preservada. O novo resultado tem cobertura ou origem diferente.";
                    return;
                }
            }
            AppLog.Info($"PREP411 route=local reopened={prior!=null} totalMs={prep411.ElapsedMilliseconds} workingSet={Environment.WorkingSet}");
            var proposal=Read(path)??throw new InvalidDataException("Reabertura recusada");
            _fail390=0;_retryVocal437=0;
            var summary=(proposal.kind=="residual_review"?"Acompanhamento residual, somente consulta. ":"")+(proposal.kind=="ctc_review"?"CTC parcial, somente consulta. ":"")+(proposal.kind=="phonetic_review"?"Fonética aproximada, somente consulta. ":"")+(proposal.segmented?"Cortes detectados, somente consulta. ":"")+(backingOnly?"Possível voz de apoio, somente consulta. ":"")+$"V390 {id} referência {reference} — {proposal.phrases.Length}/{proposal.lines} frases em revisão";
            AppLog.Info(summary);
            if(!review){LinkLyricsStatusText.Text=summary;return;}
            var preview=string.Join("\n",proposal.phrases.Take(10).Select(p=>$"{p.start:F2}–{p.end:F2}  {p.text}"));
            var saved=_cues.ToArray();
            var original=JsonSerializer.Serialize(saved);
            var repair=FillVocalGaps(saved,proposal.phrases)??RepairDrift415(saved,proposal.phrases);
            var canonical=Untimed390(v);
            bool ExactText()=>canonical.SequenceEqual(proposal.phrases.Select(p=>p.text),StringComparer.Ordinal);
            bool Eligible()=>Current() && proposal.kind=="whisper_words_review" && !proposal.segmented && !backingOnly && !VisualOnly434(v) && !CurrentRecordingLyricsHeld &&
                !_automaticLyricsActive && !_manualProjectionMode && proposal.phrases.Length==proposal.lines &&
                original==JsonSerializer.Serialize(_cues.ToArray()) &&
                (saved.Length==0 ? v.Cues.Count==0 && (string.IsNullOrWhiteSpace(v.FullLyrics)||ExactText()) :
                 repair!=null && ExactText() && original==JsonSerializer.Serialize(v.Cues.ToArray()));
            if(!Eligible()){
                System.Windows.MessageBox.Show(this,summary+"\n"+preview+"\nSomente consulta. Verifique bloqueios, cadastro e cobertura.");
                return;
            }
            if(repair!=null && repair.Length==saved.Length)summary+=" — ajustar desvios marcados em rascunho";
            else if(repair!=null)summary+=$" — inserir {repair.Length-saved.Length} lacuna(s) no rascunho, mantendo os tempos salvos";
            if(System.Windows.MessageBox.Show(this,summary+"\n"+preview+"\nAbrir rascunho para conferir? A projeção automática exige validação.",
                "Tempos vocais estimados",System.Windows.MessageBoxButton.YesNo)!=System.Windows.MessageBoxResult.Yes ||
                !Eligible() || !CanBeginLegacyCueEdit())return;
            if(repair!=null){
                _cues.Clear();
                _cues.AddRange(repair);
            }else _cues.AddRange(proposal.phrases.Select(p=>new LyricCue{Seconds=p.start,Text=p.text,NeedsReview=true}));
            RefreshCueList();
            _lastAutomaticCue=-1;
            StageLegacyCueChanges("Confira cada entrada vocal antes de salvar.",string.Join("\n",proposal.phrases.Select(p=>p.text)));
            WorkspaceTabs.SelectedItem=ManualSyncTab;
        }catch(OperationCanceledException){}
        catch(Exception ex){
            _fail390++;
            _retryVocal437=Environment.TickCount64+15000L*Math.Min(3,_fail390);
            AppLog.Error("V390 proposta vocal sem promoção",ex);
            if(Current()){
                if(review)StatusText.Text="V390 "+ex.Message;
                else if(ex is InvalidDataException && ex.Message.StartsWith("ctc_",StringComparison.Ordinal))
                    Report434(id,ex.Message,"CTC local indisponível ou sem evidência suficiente. Consulte o diagnóstico vocal.");
            }
        }finally{
            _working390=false;
            try{if(Directory.Exists(scratch))Directory.Delete(scratch,true);}catch(Exception ex){AppLog.Error("V390 limpeza temporária",ex);}
        }
    }
}
