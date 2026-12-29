// Public official-player smoke diagnostic only. No download, audio capture,
// caption extraction, OCR or synchronization approval.
import fs from 'node:fs';
import http from 'node:http';
import { fileURLToPath } from 'node:url';
import { createRequire } from 'node:module';
const cases = JSON.parse(fs.readFileSync(new URL('./gospel_repertoire.json', import.meta.url), 'utf8')).cases;
const evaluationCases=JSON.parse(fs.readFileSync(new URL('./gospel_evaluation_candidates.json',import.meta.url),'utf8')).cases;
const contemporaryCases=JSON.parse(fs.readFileSync(new URL('./gospel_contemporary_candidates.json',import.meta.url),'utf8')).cases;
export function validateCases(items) {
  if (!Array.isArray(items) || items.length !== 23) throw Error('expected 23 repertoire videos');
  const ids = new Set();
  for (const x of items) {
    if (!/^[A-Za-z0-9_-]{11}$/.test(x.id) || ids.has(x.id) ||
        x.visualLyrics !== 'unverified' || x.acousticRights !== 'unverified') throw Error('invalid repertoire identity or evidence');
    ids.add(x.id);
  }
  for (const x of items) if (x.reference && !items.some(y=>y.id===x.reference && y.kind==='vocal' && y.title===x.title))
    throw Error('unmatched reference identity');
  return items;
}
export function validateEvaluationCases(items, regression) {
  if(!Array.isArray(items)||items.length<2||items.length>30)throw Error('invalid evaluation cohort size');
  const ids=new Set(regression.map(x=>x.id));
  for(const x of items) {
    if(!/^[A-Za-z0-9_-]{11}$/.test(x.id)||ids.has(x.id)||!x.group||x.visualLyrics!=='unverified'||x.acousticRights!=='unverified')throw Error('invalid or overlapping evaluation candidate');
    ids.add(x.id);
  }
  if(items.filter(x=>x.kind==='control').length!==1)throw Error('expected one infrastructure control');
  for(const x of items)if(x.reference&&!items.some(y=>y.id===x.reference&&y.kind==='vocal'&&y.group===x.group))throw Error('evaluation reference outside composition group');
  return items;
}
export function verifyClockSamples(first,second,expectedId) {
  return [first,second].every(x=>x&&x.playing===true&&x.error===null&&x.videoId===expectedId&&
    Number.isFinite(x.seconds)&&x.seconds>=0&&Number.isFinite(x.duration)&&x.duration>0&&x.seconds<=x.duration+.25)&&
    Math.abs(second.duration-first.duration)<=.25&&second.seconds-first.seconds>.3&&second.seconds-first.seconds<=4;
}
const pageHtml = `<!doctype html><meta charset="utf-8"><style>html,body{margin:0}#player{width:100vw;height:100vh}</style>
<div id="player"></div><script>
window.result={ready:false,playing:false,autoplayBlocked:false,error:null};
let player;
function onYouTubeIframeAPIReady(){
 player=new YT.Player('player',{videoId:new URL(location.href).searchParams.get('id'),
 width:640,height:360,playerVars:{origin:location.origin,playsinline:1,controls:1},
 events:{onReady:e=>{result.ready=true;e.target.mute();e.target.playVideo()},
 onStateChange:e=>{result.playing=e.data===1},
 onAutoplayBlocked:()=>{result.autoplayBlocked=true},
 onError:e=>{result.error=e.data}}});
}
window.sample=()=>({ ...result,seconds:player&&typeof player.getCurrentTime==='function'?player.getCurrentTime():null,
 duration:player&&typeof player.getDuration==='function'?player.getDuration():null,
 videoId:player&&typeof player.getVideoData==='function'?player.getVideoData().video_id:null });
</script><script src="https://www.youtube.com/iframe_api" onerror="result.error='api_load_failed'"></script>`;
export async function probeRepertoire(chromium, options={}) {
  const regression=validateCases(cases);
  const evaluation=validateEvaluationCases(evaluationCases,regression);
  const contemporary=validateEvaluationCases(contemporaryCases,regression.concat(evaluation.filter(x=>x.kind!=='control')));
  const items=options.cohort==='contemporary'?contemporary:options.cohort==='evaluation'?evaluation:regression;
  const server=http.createServer((req,res)=>{res.writeHead(200,{'Content-Type':'text/html; charset=utf-8','Referrer-Policy':'strict-origin-when-cross-origin'});res.end(pageHtml)});
  let browser;
  try {
    await new Promise((resolve,reject)=>{server.once('error',reject);server.listen(0,'127.0.0.1',resolve)});
    browser=await chromium.launch({headless:true,args:['--no-sandbox']});
    const origin='http://127.0.0.1:'+server.address().port;
    const results=[];
    for (let i=0;i<items.length;i+=3) {
      const batch=await Promise.all(items.slice(i,i+3).map(async x=>{
        let context;
        const result={id:x.id,title:x.title,kind:x.kind,visualLyrics:'unverified',acousticSync:'not_tested',status:'blocked'};
        try {
          context=await browser.newContext({viewport:{width:640,height:360}});
          const p=await context.newPage();
          await p.goto(origin+'/?id='+x.id,{waitUntil:'domcontentloaded',timeout:12000});
          await p.waitForFunction(()=>window.result&&(result.playing||result.autoplayBlocked||result.error!==null),null,{timeout:15000}).catch(()=>{});
          const first=await p.evaluate(()=>window.sample());
          if(first.playing && first.error===null && first.videoId===x.id && first.duration>0){
            await p.waitForTimeout(1800);
            const second=await p.evaluate(()=>window.sample());
            if(verifyClockSamples(first,second,x.id)){
              result.status='playing_clock_verified';result.duration=second.duration;
              result.deltaSeconds=second.seconds-first.seconds;
              // Optional screenshots for a later human visual review; no auto-classification.
              if(options.screenshots){
                fs.mkdirSync(options.screenshots,{recursive:true});
                for (const [index,seconds] of [Math.min(15,second.duration*.2),Math.min(60,second.duration*.6)].entries()){
                  await p.evaluate(s=>player.seekTo(s,true),seconds);
                  await p.waitForTimeout(1200);
                  await p.screenshot({path:options.screenshots+'/'+x.id+'-'+index+'.png'});
                }
              }
            }
          }
          result.ready=first.ready;result.playerError=first.error;result.autoplayBlocked=first.autoplayBlocked;
          if([101,150].includes(first.error))result.restriction='embedding_not_allowed';
          if(result.status==='blocked')result.reason=first.error!==null?'official_player_error':first.autoplayBlocked?'autoplay_blocked':'playback_not_confirmed';
        }catch(e){result.reason='browser_or_network_unavailable';result.detail=String(e.message).split('\n')[0].slice(0,180)}
        finally{if(context)await context.close().catch(()=>{})}
        console.log('GOSPEL_PLAYER_PROBE '+JSON.stringify(result));return result;
      }));
      results.push(...batch);
    }
    console.log('GOSPEL_PLAYER_SUMMARY '+JSON.stringify({cohort:options.cohort||'regression',total:results.length,playing:results.filter(x=>x.status==='playing_clock_verified').length,control:results.find(x=>x.kind==='control')?.status||'not_in_cohort',visualVerified:0,acousticVerified:0}));
    return results;
  }finally{
    if(browser)await browser.close().catch(()=>{});
    await new Promise(resolve=>server.close(resolve));
  }
}
if(process.argv[1] && fileURLToPath(import.meta.url)===process.argv[1]){
  if(process.argv.includes('--validate-only')){
    const regression=validateCases(cases);
    const evaluation=validateEvaluationCases(evaluationCases,regression);
    validateEvaluationCases(contemporaryCases,regression.concat(evaluation.filter(x=>x.kind!=='control')));
    console.log('23 regression identities, '+evaluation.length+' evaluation and '+contemporaryCases.length+' contemporary/control identities validated; no playback or acoustic test');
  }
  else{
    const require=createRequire(import.meta.url);
    const playwright=process.env.PW_MODULES?require(process.env.PW_MODULES+'/playwright'):require('playwright');
    const ix=process.argv.indexOf('--screenshots');
    await probeRepertoire(playwright.chromium,{screenshots:ix>=0?process.argv[ix+1]:null,cohort:process.argv.includes('--contemporary')?'contemporary':process.argv.includes('--evaluation')?'evaluation':'regression'});
  }
}
