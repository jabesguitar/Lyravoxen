from pathlib import Path
import sys,shutil
root=Path(sys.argv[1])
here=Path(__file__).parent
shutil.copy(here/'Handoff.cs',root)
path=root/'MainWindow.MediaFailover.cs'
s=path.read_text(encoding='utf-8-sig')
def swap(a,b):
    global s
    if s.count(a)!=1: raise ValueError((a,s.count(a)))
    s=s.replace(a,b)
swap('await YoutubePlayer.CoreWebView2.ExecuteScriptAsync("if(typeof player !== \'undefined\' && player && typeof player.pauseVideo === \'function\') player.pauseVideo();");','await Handoff390.Quiet396(()=>{YoutubePlayer.CoreWebView2.IsMuted=true;return YoutubePlayer.CoreWebView2.IsMuted;},()=>YoutubePlayer.CoreWebView2.ExecuteScriptAsync("if(typeof player !== \'undefined\' && player && typeof player.pauseVideo === \'function\') player.pauseVideo();"),ex=>AppLog.Info("QUIET396 "+ex.Message));')
swap('var switchingSession = _playerSessionId;', '''var switchingSession = _playerSessionId;
        var bridgeWatch392=System.Diagnostics.Stopwatch.StartNew();''')
swap('\n        _wasAutomaticallySwitchedToOffline = true;', '''
        AppLog.Info($"BRIDGE392 pauseMs={bridgeWatch392.ElapsedMilliseconds} position={position}");
        _wasAutomaticallySwitchedToOffline = true;''')
swap('var encoded = await YoutubePlayer.CoreWebView2.ExecuteScriptAsync(script);',
     'var encoded = await YoutubePlayer.CoreWebView2.ExecuteScriptAsync(script).WaitAsync(TimeSpan.FromSeconds(1));')

i=s.index('            // Some decoders')
j=s.index('            var aligned',i)
swap(s[i:j],'''            var measured=await Handoff390.Seek(LocalAudioPlayer,target,StillCurrent,
                (first,done)=>AppLog.Info($"SEEK392 firstMs={first} confirmedMs={done} observationMs={done-first}"));
            if(!StillCurrent() || !measured.HasValue)return;
            var actual=measured.Value;
''')
swap('var requested = _pendingLocalPlaybackStartSeconds;', '''var requested = _pendingLocalPlaybackStartSeconds;
        var openingToken=_linkCheckToken;''')
swap('bool StillCurrent() => _pendingLocalSeek', 'bool StillCurrent() => openingToken==_linkCheckToken && _pendingLocalSeek')
swap('_lastKnownPlaybackSeconds = actual;', '''if(!aligned) {
                LocalAudioPlayer.Pause();
                AppLog.Info($"Seek recusado requested={requested} target={target} actual={actual}");
                throw new InvalidOperationException("Decodificador fora do ponto. Posição anterior preservada.");
            }
            _lastKnownPlaybackSeconds = actual;''')
swap('var checkReturn = _wasAutomaticallySwitchedToOffline && _isLocalAudioPlaying;', 'var checkReturn = _wasAutomaticallySwitchedToOffline && _isLocalAudioPlaying && !_pendingOnlineResume && !_pendingLocalSeek;')
swap('if (_consecutiveNetworkFailures >= 2)','if (_consecutiveNetworkFailures >= 2 || _youtubePlaybackHealth.IsStalled(DateTime.UtcNow))')
swap('YoutubePlayer.CoreWebView2.Navigate("https://lyravoxen.local/index.html");','''YoutubePlayer.CoreWebView2.IsMuted=true;
            YoutubePlayer.CoreWebView2.Navigate("https://lyravoxen.local/index.html?resume="+resumeSession);''')
swap('private void CancelPendingOnlineResume()\n    {','''private void CancelPendingOnlineResume()
    {
        if(_pendingOnlineResume) StopYoutubeBridgeForLocalPlayback();''')
swap('        LocalAudioPlayer.Pause();\n        _isLocalAudioPlaying = false;', '''        YoutubePlayer.CoreWebView2.IsMuted=false;
        LocalAudioPlayer.Pause();
        _isLocalAudioPlaying = false;''')
swap('for (var attempt = 0; attempt < 8; attempt++)','''var gate=new Handoff390();
        var source=_currentVideo;
        for (var attempt = 0; attempt < 8; attempt++)''')
swap('var localSeconds = Math.Max(0, LocalAudioPlayer.Position.TotalSeconds);','if(!_isLocalAudioPlaying || !ReferenceEquals(source,_currentVideo))return false;')
swap('JSON.stringify({state:', 'JSON.stringify({vol:(typeof player!==\\"undefined\\"&&player&&player.getVolume)?player.getVolume():-1,muted:(typeof player!==\\"undefined\\"&&player&&player.isMuted)?player.isMuted():false,state:')
i=s.index('            if (string.Equals(expectedId, reportedId')
j=s.index('            // YouTube can acknowledge',i)
swap(s[i:j],'''            var localSeconds=LocalAudioPlayer.Position.TotalSeconds;
            var vol=root.GetProperty("vol").GetDouble();
            var muted=root.GetProperty("muted").GetBoolean();
            if(gate.Accept(_isLocalAudioPlaying && ReferenceEquals(source,_currentVideo),expectedId,reportedId,state,
                localSeconds,remoteSeconds,LocalAudioPlayer.Volume,LocalAudioPlayer.IsMuted,vol,muted)) {
                AppLog.Info($"Retorno confirmado local={localSeconds} remoto={remoteSeconds} volume={vol} mudo={muted} frases={_cues.Count}");
                return true;
            }
''')
swap('"player.setVolume(" + volumePercent + ");player.seekTo(" + latest', '''"player.setVolume(" + ((int)Math.Round(LocalAudioPlayer.Volume*100)) + ");" +
                    (LocalAudioPlayer.IsMuted?"player.mute();":"player.unMute();")+"player.seekTo(" + latest''')
swap('if (_lastAutomaticCue >= 0) PublishCueBlock(_lastAutomaticCue);','''if (!_manualProjectionMode && !_manualDraftProjectionActive && !_automaticLyricsActive && !CurrentRecordingLyricsHeld) {
            if (_lastAutomaticCue >= 0) PublishCueBlock(_lastAutomaticCue);
            else PublishProjectionOnly("");
        }''')
path.write_text(s,encoding='utf8')
path=root/'MainWindow.xaml.cs'
s=path.read_text(encoding='utf-8-sig')
swap('var html = YouTubePlayerPage.Build(videoId, loadingPlayerSession,','''YoutubePlayer.CoreWebView2.IsMuted=false;
            var html = YouTubePlayerPage.Build(videoId, loadingPlayerSession,''')
swap('private void OfflinePlaybackToggle_Click(object sender, RoutedEventArgs e)\n    {','''private void OfflinePlaybackToggle_Click(object sender, RoutedEventArgs e)
    {
        if(_pendingOnlineResume) {
            CancelPendingOnlineResume();
            YoutubePlayer.Visibility=Visibility.Collapsed;
        }''')
path.write_text(s,encoding='utf8')
shutil.copy(here/'MainWindow.Vocal390.cs',root)
def edit(file,needle,value):
    global s
    p=root/file
    s=p.read_text(encoding='utf-8-sig')
    swap(needle,value)
    p.write_text(s,encoding='utf-8')
edit('Services/LiveAudioTranscriptionService.cs','private static IReadOnlyList<WordCue> BuildWordCues','internal static IReadOnlyList<WordCue> BuildWordCues')
menu='AutomationProperties.AutomationId="VisualSupervisorReview"/>'
edit('MainWindow.xaml',menu,menu+'<MenuItem Header="Revisar proposta vocal da gravação" Click="ReviewVocal390" AutomationProperties.AutomationId="Vocal390"/>')
edit('Services/WhisperDiagnostics.cs','throw new InvalidOperationException(Explain(), ex);','''var missingOpenMp=!File.Exists(Path.Combine(Environment.SystemDirectory,"vcomp140.dll")) &&
                !File.Exists(Path.Combine(AppContext.BaseDirectory,"runtimes","noavx","win-x64","vcomp140.dll"));
            throw new InvalidOperationException(Explain()+(missingOpenMp?
                " VCOMP140.dll ausente nos diretórios de carga. Verifique o Microsoft Visual C++ v14 x64 em https://aka.ms/vc14/vc_redist.x64.exe e execute o diagnóstico após o reparo.":""), ex);''')
edit('MainWindow.LiveVisual.cs','var key=Binding389(v);','var key=Binding389(v);\n            _ = PrepareReserve394(v,key);')
edit('MainWindow.LiveVisual.cs','_frames389.Clear(); return;','if(_playbackEnded || _isLocalAudioPlaying)CancelWarm394(); _frames389.Clear(); return;')
entry='if(seconds==_position389 || _cards389.Count>=300 || _errors389>=3)return;'
edit('MainWindow.LiveVisual.cs',entry,'''if(Probe394(key))Schedule434(v);
            '''+entry)

# Bound initialization as well as the JS reads. A failed attempt must leave the local player running.
path=root/'MainWindow.MediaFailover.cs'
s=path.read_text(encoding='utf-8-sig')
swap('await YoutubePlayer.EnsureCoreWebView2Async();',
     'await YoutubePlayer.EnsureCoreWebView2Async().WaitAsync(TimeSpan.FromSeconds(4));')
swap('        _pendingOnlineResume = true;', '''        _pendingOnlineResume = true;
            _returnStarted392=Environment.TickCount64;''')
swap('    private bool _onlineResumeCompleting;', '''    private bool _onlineResumeCompleting;
    private long _returnStarted392;''')
swap('Retorno confirmado local=', 'Retorno confirmado elapsedMs={Environment.TickCount64-_returnStarted392} deltaMs={1000*(remoteSeconds-localSeconds):0} local=')
swap('    private void HandleOnlineResumeFailure(string explanation, bool permanent)\n    {','''    private void HandleOnlineResumeFailure(string explanation, bool permanent)
    {
        AppLog.Info($"RETURN392 failed elapsedMs={Environment.TickCount64-_returnStarted392} permanent={permanent} local={LocalAudioPlayer.Position.TotalSeconds}");''')
path.write_text(s,encoding='utf8')
# Manual projection and its draft remain manual during a same-recording transition.
path=root/'MainWindow.xaml.cs'
s=path.read_text(encoding='utf-8-sig')
start=s.index('    private void PlayLocalAudio(')
end=s.index('            SyncLyricsProjectionModeControl();',start)
part=s[start:end]
assert part.count('_manualProjectionMode = false;')==1 and part.count('_manualDraftProjectionActive = false;')==1
part=part.replace('_manualProjectionMode = false;', 'if(!preserveProjection || !keepSameSongDraft)_manualProjectionMode = false;')
part=part.replace('_manualDraftProjectionActive = false;', 'if(!preserveProjection || !keepSameSongDraft)_manualDraftProjectionActive = false;')
s=s[:start]+part+s[end:]
path.write_text(s,encoding='utf8')

# No player replacement. Keep the existing seek handler and the cold path.
shutil.copy(here.parent/'v401'/'Standby402.cs',root)
path=root/'MainWindow.xaml.cs'
s=path.read_text(encoding='utf-8-sig')
swap('            _playerSessionId = Guid.NewGuid().ToString("N");','            CancelWarm394();\n            _playerSessionId = Guid.NewGuid().ToString("N");')
swap('            // Hiding a WebView does not stop audio.', '''            bool reuse402=Consume402(video,preserveProjection);
            // Hiding a WebView does not stop audio.''')
swap('            LocalAudioPlayer.Stop();\n            LocalAudioPlayer.Source = null;', '''            if(!reuse402){
                LocalAudioPlayer.Stop();
                LocalAudioPlayer.Source=null;
            }''')
swap('            LocalAudioPlayer.Source = new Uri(video.LocalPath);','''            if(reuse402){
                AppLog.Info("STANDBY402 taking existing muted decoder");
                LocalAudioPlayer_MediaOpened(LocalAudioPlayer,new RoutedEventArgs());
            }else LocalAudioPlayer.Source = new Uri(video.LocalPath);''')
swap('    private void EndPlayback(string status)\n    {','    private void EndPlayback(string status)\n    {\n        CancelWarm394();')
for name,kind in [('MediaFailed','ExceptionRoutedEventArgs'),('MediaEnded','RoutedEventArgs')]:
    start='    private void LocalAudioPlayer_'+name+'(object sender, '+kind+' e)\n    {'
    swap(start,start+'''
        if(!_pendingLocalSeek && !_isLocalAudioPlaying && _currentVideo is { IsOffline:false }) {
            CancelWarm394();
            return;
        }''')
path.write_text(s,encoding='utf8')

# Share only the actual oEmbed response, never a library title or operator label.
edit('Services/LyricsPreviewService.cs','    public static async Task<LyricsVideoMetadata?> ResolveVideoMetadataAsync(','''    internal static (string Title,string Channel)? DiscoveryMetadata432(string id)
    {
        lock(VideoMetadataCache)
            if(VideoMetadataCache.TryGetValue(id,out var entry) &&
               !string.IsNullOrWhiteSpace(entry.Title) && entry.Title.Length<=512 && entry.AuthorName.Length<=512)
                return (entry.Title,entry.AuthorName);
        return null;
    }

    public static async Task<LyricsVideoMetadata?> ResolveVideoMetadataAsync(''')
edit('Services/LyricsPreviewService.cs','            author = json.RootElement.TryGetProperty("author_name", out var a) ? a.GetString() ?? "" : "";','''            author = json.RootElement.TryGetProperty("author_name", out var a) ? a.GetString() ?? "" : "";
            if(!string.IsNullOrWhiteSpace(title)) lock(VideoMetadataCache) VideoMetadataCache[videoId]=(title,author);''')
edit('Services/WhisperDiagnostics.cs','private static bool IsNativeLoadFailure(', 'internal static bool IsNativeLoadFailure(')

shutil.copy(here.parent/'v434'/'WhisperPreload434.cs',root/'Services')
edit('Services/WhisperDiagnostics.cs','            RuntimeOptions.RuntimeLibraryOrder = decision.CpuNoAvxOnly','''            if(decision.CpuNoAvxOnly)
                AppLog.Info("V434 NoAVX "+WhisperPreload434.Prepare(AppContext.BaseDirectory));
            RuntimeOptions.RuntimeLibraryOrder = decision.CpuNoAvxOnly''')
