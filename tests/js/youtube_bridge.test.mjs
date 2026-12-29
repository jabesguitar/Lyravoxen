// Runs the real embedded JavaScript with an isolated, deterministic IFrame API double.
// No external video playback, no acoustic or UI proof.
import fs from 'node:fs';
import vm from 'node:vm';
import assert from 'node:assert/strict';

export function verifyYoutubeBridge() {
  const source=fs.readFileSync(new URL('../../src/Lyravoxen.Desktop/YouTubePlayerPage.cs',import.meta.url),'utf8');
  const html=source.split('const string template = """\n')[1].split('\n""";')[0]
    .replaceAll('__SESSION_ID__','fixture-session').replaceAll('__VIDEO_ID__','fixture0001')
    .replaceAll('__START_SECONDS__','12').replaceAll('__AUTOPLAY__','true').replaceAll('__START_VOLUME__','75');
  const setup=()=>{
    let config, tick, errorHandler;
    const messages=[], calls=[];
    let actualUrl='https://www.youtube.com/watch?v=fixture0001';
    const fake={getVideoUrl:()=>actualUrl,getCurrentTime:()=>13,getDuration:()=>90,getPlayerState:()=>1,getVolume:()=>75,
      seekTo:(...x)=>calls.push(['seek',...x]),mute:()=>calls.push(['mute']),
      unMute:()=>calls.push(['unmute']),setVolume:x=>calls.push(['volume',x]),playVideo:()=>calls.push(['play'])};
    const window={chrome:{webview:{postMessage:m=>messages.push(JSON.parse(JSON.stringify(m)))}},
      setInterval:f=>{tick=f;},addEventListener:(n,f)=>{if(n==='error')errorHandler=f;}};
    const ctx=vm.createContext({window,YT:{Player:function(_,c){config=c;return fake;}}});
    for(const m of html.matchAll(/<script>([\s\S]*?)<\/script>/g))vm.runInContext(m[1],ctx);
    vm.runInContext('onYouTubeIframeAPIReady()',ctx);
    return {events:config.events,fake,messages,calls,changeVideo:url=>{actualUrl=url;},tick:()=>tick(),error:()=>errorHandler({target:{tagName:'SCRIPT',src:'https://www.youtube.com/iframe_api'}})};
  };
  const a=setup();a.events.onReady({target:a.fake});
  assert.deepEqual(a.calls,[['seek',12,true],['mute'],['volume',75],['play']]);
  a.events.onAutoplayBlocked();a.events.onAutoplayBlocked();
  assert.equal(a.messages.filter(m=>m.type==='autoplayBlocked').length,1);
  a.events.onStateChange({data:1});a.tick();
  assert(a.messages.some(m=>m.type==='time'&&m.seconds===13));
  assert(a.messages.some(m=>m.type==='state'&&m.videoUrl.endsWith('fixture0001')));
  a.changeVideo('https://www.youtube.com/watch?v=fixture0002');a.tick();
  assert.equal(a.messages.at(-1).videoUrl,'https://www.youtube.com/watch?v=fixture0002');
  a.events.onError({data:150});
  const length=a.messages.length;
  a.events.onError({data:101});a.events.onReady({target:a.fake});a.events.onStateChange({data:1});a.events.onAutoplayBlocked();a.tick();
  assert.equal(a.messages.length,length);
  assert.equal(a.messages.at(-1).code,150);
  assert(a.messages.every(m=>m.session==='fixture-session'));
  const b=setup();b.error();b.events.onReady({target:b.fake});b.tick();
  assert.equal(b.messages.length,1);assert.equal(b.messages[0].code,-1);
  console.log('PASS: actual YouTube bridge event sequencing with deterministic API double; not media playback.');
}
