"""Apply after the historical and recovery overlays. Keep only exact adaptive phrase maps."""
from pathlib import Path
import sys
root=Path(sys.argv[1])
path=root/'MainWindow.MediaFailover.cs'
s=path.read_text(encoding='utf-8-sig')
def swap(a,b):
    global s
    if s.count(a)!=1:raise ValueError((a,s.count(a)))
    s=s.replace(a,b)
swap('    private async Task SwitchToOfflineAtCurrentPositionAsync()', '''    private void RebindPhrase390(AdaptivePhraseClock? map,LibraryVideo owner,string? id,string? lyrics)
    {
        if(map==null || !ReferenceEquals(_currentVideo,owner) || string.IsNullOrWhiteSpace(id) ||
            owner.VideoId!=id || owner.FullLyrics!=lyrics || CurrentRecordingLyricsHeld ||
            SavedLyricsOptOutActiveForCurrentVideo || _lyricsEditorHasUnsavedChanges ||
            _manualDraftProjectionActive || !map.Matches(_cues))return;
        _validatedPhrases=map;
        _phraseSession=_playerSessionId;
        _phraseSource=id;
        _phraseOwner=owner;
        _phraseLyrics=lyrics;
        _phraseIsLocal=_isLocalAudioPlaying;
    }

    private async Task SwitchToOfflineAtCurrentPositionAsync()''')
swap('PlayLocalAudio(localVersion, position, preserveProjection: true);','''var map390=match.MatchedByVideoId ? ActivePhrases : null;
        PlayLocalAudio(localVersion, position, preserveProjection: true);
        if(_pendingLocalSeek) RebindPhrase390(map390,localVersion,switchingVideo.VideoId,switchingVideo.FullLyrics);''')
swap('            _audioTimer.Start();\n            _lastAutomaticCue = -1;', '''            if(_wasAutomaticallySwitchedToOffline && ReferenceEquals(_phraseOwner,openedVideo) &&
               _phraseSession==_playerSessionId && openedVideo!=null)
                RebindPhrase390(_validatedPhrases,openedVideo,_phraseSource,_phraseLyrics);
            _audioTimer.Start();
            _lastAutomaticCue = -1;''')
swap('            _playerSessionId = resumeSession;', '''            var map390=ActivePhrases;
            _playerSessionId = resumeSession;
            RebindPhrase390(map390,source,videoId,source.FullLyrics);''')
swap('        YoutubePlayer.CoreWebView2.IsMuted=false;', '''        var returnMap390=ActivePhrases;
        YoutubePlayer.CoreWebView2.IsMuted=false;''')
swap('        YoutubePlayer.CoreWebView2.IsMuted=false;\n        LocalAudioPlayer.Pause();', '''        LocalAudioPlayer.Pause();
        try{ YoutubePlayer.CoreWebView2.IsMuted=false; }
        catch{ LocalAudioPlayer.Play(); throw; }''')
swap('        _lastAutomaticCue = FindActiveCue(position);','''        RebindPhrase390(returnMap390,onlineVersion,_phraseSource,_phraseLyrics);
        _lastAutomaticCue = FindActiveCue(position);''')
swap('        StopYoutubeBridgeForLocalPlayback();\n        _pendingOnlineResume = false;', '''        var retryMap390=ActivePhrases;
        StopYoutubeBridgeForLocalPlayback();
        if(_currentVideo is {} retry390)RebindPhrase390(retryMap390,retry390,_phraseSource,_phraseLyrics);
        _pendingOnlineResume = false;''')
path.write_text(s,encoding='utf8')
path=root/'MainWindow.xaml.cs'
s=path.read_text(encoding='utf-8-sig')
# A buffering/unstarted message from an interrupted stream is not a rewind.
swap('            _lastKnownPlaybackSeconds = seconds;\n            PersistCurrentPlaybackPosition(seconds);','''            if(root.TryGetProperty("state",out var report390) && report390.TryGetInt32(out var code390) &&
                Handoff390.TransientReset(_lastKnownPlaybackSeconds,seconds,code390,_youtubePlaybackIntended)){
                _youtubePlaybackHealth.Observe(code390,_lastKnownPlaybackSeconds,DateTime.UtcNow);
                return;
            }
            _lastKnownPlaybackSeconds = seconds;
            PersistCurrentPlaybackPosition(seconds);''')
path.write_text(s,encoding='utf8')
