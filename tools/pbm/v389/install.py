from pathlib import Path
import sys, shutil
root=Path(sys.argv[1])
def patch(name,old,new):
    path=root/("MainWindow."+name+".cs")
    s=path.read_text(encoding="utf-8-sig")
    if s.count(old)!=1: raise RuntimeError((path,old,s.count(old)))
    path.write_text(s.replace(old,new),encoding="utf-8")
shutil.copy(Path(__file__).with_name("MainWindow.LiveVisual.cs"),root)
patch("xaml","if (state != _lastPlayerState)","_ = ObserveSurface389(state,seconds);\n            if (state != _lastPlayerState)")
patch("AiPreparationIntegration","string videoId, string lyricsText, int requestToken)",
      "string videoId, string lyricsText, int requestToken, string? visualSession = null, Func<bool>? current434 = null)")
key="targetVideo.VideoId != videoId || SavedLyricsOptOutActiveForCurrentVideo || profile is null ||"
patch("AiPreparationIntegration",key,key+"\n            (visualSession!=null && (_playerSessionId!=visualSession || !SurfaceAvailable389(targetVideo))) ||")
# The late-text route requires complete canonical coverage immediately before committing.
needle434="        if (hadSavedCues)\n        {\n            if (!AuditSavedTimelineAgainstValidatedProfile(targetVideo, profile, expectedDuration))"
patch("AiPreparationIntegration",needle434,"        if (current434 != null && (!initialCanonical || !current434())) return false;\n"+needle434)
patch("xaml",'if (root.TryGetProperty("volume", out var volumeElement) &&',
      'if (!_pendingOnlineResume && !_isLocalAudioPlaying && root.TryGetProperty("volume", out var volumeElement) &&')
key="LocalAudioPlayer.Volume = Math.Clamp(OfflineVolumeSlider.Value, 0d, 1d);"
patch("xaml",key,key+"\n            LocalAudioPlayer.IsMuted = _wasAutomaticallySwitchedToOffline && _lastYoutubeMuted;")
patch("MediaFailover","autoplay: true, startVolume: resumeVolume);",
      "autoplay: true, startVolume: resumeVolume, startMuted: LocalAudioPlayer.IsMuted);")
key="_lastYoutubeVolume = Math.Clamp(LocalAudioPlayer.Volume, 0d, 1d);"
patch("MediaFailover",key,key+"\n        _lastYoutubeMuted = LocalAudioPlayer.IsMuted;")
print('V389 visual clock, profile gates and mute handoff installed')
shutil.copy(Path(__file__).with_name("MainWindow.OfficialDescription.cs"),root)
key='if(local is not null)return local;'
patch("KnownReferenceRecovery",key,key+"""
        if(await OfficialText389(videoId,rejected) is {} official)return official;""")
key='var result=await AutomaticMusicPreparation.RunReplacementAsync(AppContext.BaseDirectory,dir,id,source,ct);'
patch("GospelDiscovery",key,'''var official=await OfficialText389(id,RecordingLyricsHoldStore.Shared.ReplacementRejectedText(id,source));
                ct.ThrowIfCancellationRequested();
                var result=official is null
                    ? await AutomaticMusicPreparation.RunReplacementAsync(AppContext.BaseDirectory,dir,id,source,ct)
                    : new AutomaticMusicPreparation.Result(id,"replacement_official_description",null,null,null,null,0)
                        {TextAlternatives=new[]{official}};''')
