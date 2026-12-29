using System.Globalization;

namespace Lyravoxen;

internal static class YouTubePlayerPage
{
    public static string Build(string videoId, string sessionId, double startSeconds = 0, bool autoplay = false, double startVolume = 1d, bool startMuted = false)
    {
        var safeStartSeconds = Math.Max(0, double.IsFinite(startSeconds) ? startSeconds : 0)
            .ToString("0.###", CultureInfo.InvariantCulture);
        var autoPlayLiteral = autoplay ? "true" : "false";
        var safeVolume = Math.Clamp(double.IsFinite(startVolume) ? startVolume : 1d, 0d, 1d);
        var volumeLiteral = Math.Round(safeVolume * 100d).ToString(CultureInfo.InvariantCulture);
        const string template = """
<!doctype html>
<html lang="pt-br">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="referrer" content="strict-origin-when-cross-origin">
<style>
html,body{margin:0;width:100%;height:100%;background:#080d12;overflow:hidden}
#player{width:100%;height:100%}
</style>
</head>
<body>
<div id="player"></div>
<script>
var player;
let terminalError = false;
let autoplayBlocked = false;
const sessionId = '__SESSION_ID__';
const resumeAtSeconds = __START_SECONDS__;
const resumeAutoplay = __AUTOPLAY__;
const resumeVolume = __START_VOLUME__;
const resumeMuted = __START_MUTED__;
let initialized = false;
let autoplayMutePending = false;
function sendMessage(message){ if(terminalError && message.type !== 'playerError') return; message.session = sessionId; window.chrome.webview.postMessage(message); }
function reportedVideoUrl(){ try { return player && typeof player.getVideoUrl === 'function' ? player.getVideoUrl() : ''; } catch { return ''; } }
function failPlayer(code, detail){ if(terminalError) return; terminalError = true; sendMessage({type:'playerError',code:code,detail:detail || ''}); }
function onYouTubeIframeAPIReady(){
  player = new YT.Player('player', {
    width:'100%', height:'100%', videoId:'__VIDEO_ID__',
    playerVars:{playsinline:1, controls:1, rel:0, origin:'https://lyravoxen.local'},
    events:{
      onReady:function(event){
        if(terminalError) return;
        if(initialized) return;
        event.target.setVolume(resumeVolume);
        autoplayMutePending = resumeAutoplay && !resumeMuted;
        if(resumeMuted || autoplayMutePending) event.target.mute();
        else event.target.unMute();
        initialized = true;
        sendMessage({type:'ready'});
        if(resumeAtSeconds > 0) event.target.seekTo(resumeAtSeconds, true);
        if(resumeAutoplay) event.target.playVideo();
      },
      onStateChange:function(event){
        if(terminalError) return;
        if(event.data === 1) autoplayBlocked = false;
        if(autoplayMutePending && event.data === 1){ autoplayMutePending = false; event.target.unMute(); }
        sendMessage({type:'state',state:event.data,videoUrl:reportedVideoUrl()});
      },
      onError:function(event){failPlayer(event.data);},
      onAutoplayBlocked:function(){
        if(terminalError || autoplayBlocked) return;
        autoplayBlocked = true;
        if(autoplayMutePending){ autoplayMutePending = false; player.unMute(); }
        sendMessage({type:'autoplayBlocked'});
      }
    }
  });
  window.setInterval(function(){
    if(!terminalError && initialized && player && typeof player.getCurrentTime === 'function'){
      sendMessage({type:'time',seconds:player.getCurrentTime(),duration:player.getDuration(),state:player.getPlayerState(),volume:player.getVolume(),muted:autoplayMutePending ? resumeMuted : player.isMuted(),videoUrl:reportedVideoUrl()});
    }
  },200);
}
</script>
<script>
window.addEventListener('error', function(event){
  if(event && event.target && event.target.tagName === 'SCRIPT' &&
     String(event.target.src || '').includes('youtube.com/iframe_api')){
    failPlayer(-1,'Não foi possível carregar a API oficial do player do YouTube. Verifique a conexão com a internet e tente novamente.');
  }
}, true);
</script>
<script src="https://www.youtube.com/iframe_api"></script>
</body>
</html>
""";
        return template.Replace("__VIDEO_ID__", videoId, StringComparison.Ordinal)
            .Replace("__SESSION_ID__", sessionId, StringComparison.Ordinal)
            .Replace("__START_SECONDS__", safeStartSeconds, StringComparison.Ordinal)
            .Replace("__AUTOPLAY__", autoPlayLiteral, StringComparison.Ordinal)
            .Replace("__START_VOLUME__", volumeLiteral, StringComparison.Ordinal)
            .Replace("__START_MUTED__", startMuted ? "true" : "false", StringComparison.Ordinal);
    }
}