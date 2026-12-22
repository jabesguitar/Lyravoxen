// Tests the actual JavaScript embedded in the candidate C# player page.
const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
const source=fs.readFileSync(process.argv[2],'utf8');
const raw=source.match(/<script>\s*(var player;[\s\S]*?)<\/script>/)[1];
let n=0;
for(const volume of [0,25,50,75,100]) for(const muted of [false,true]) for(const autoplay of [false,true]){
 const messages=[];let interval,events,vol=100,mute=false,plays=0,sets=0;
 const player={setVolume(v){vol=v;sets++},getVolume(){return vol},mute(){mute=true},unMute(){mute=false},isMuted(){return mute},playVideo(){plays++},seekTo(){},getCurrentTime(){return 1},getDuration(){return 60},getPlayerState(){return 1},getVideoUrl(){return 'https://www.youtube.com/watch?v=ABCDEFGHIJK'}};
 const ctx=vm.createContext({window:{chrome:{webview:{postMessage:m=>messages.push(m)}},setInterval:f=>interval=f},YT:{Player:function(id,opts){events=opts.events;return player}}});
 const script=raw.replaceAll('__VIDEO_ID__','ABCDEFGHIJK').replaceAll('__SESSION_ID__','test-session').replaceAll('__START_SECONDS__','0').replaceAll('__AUTOPLAY__',String(autoplay)).replaceAll('__START_VOLUME__',String(volume)).replaceAll('__START_MUTED__',String(muted));
 vm.runInContext(script+'\nonYouTubeIframeAPIReady();',ctx);
 interval();assert.equal(messages.length,0,'no pre-ready overwrite');
 events.onReady({target:player});assert.equal(vol,volume);assert.equal(mute,muted||autoplay);assert.equal(plays,Number(autoplay));interval();
 assert.equal(messages.at(-1).muted,muted,'temporary mute not persisted');assert.equal(messages.at(-1).volume,volume);
 events.onStateChange({target:player,data:1});assert.equal(mute,muted);assert.equal(sets,1);
 player.setVolume(13);mute=!muted;events.onStateChange({target:player,data:2});events.onStateChange({target:player,data:1});
 assert.equal(vol,13);assert.equal(mute,!muted);interval();assert.equal(messages.at(-1).muted,!muted);assert.equal(messages.at(-1).volume,13);
 events.onReady({target:player});assert.equal(vol,13,'duplicate ready cannot reset');n++;
}
console.log('V388_VOLUME_MATRIX '+JSON.stringify({cases:n,passed:n,syntheticPlayer:true,realPlayback:false}));