import fs from 'node:fs';
import {createRequire} from 'node:module';
const require=createRequire(import.meta.url);
const {chromium}=require(process.env.PW_MODULES+'/playwright');
const cases=[
  {id:'M0phH2a8iFw',role:'operator_wrong_lyrics_old_gospel'},
  {id:'FQMVePi6vjw',role:'operator_contemporary_gospel'},
  {id:'4VhaVaBa__s',role:'operator_medley'},
  {id:'M7lc1UVf-VE',role:'official_player_control'}
];
const browser=await chromium.launch({headless:true,args:['--no-sandbox']});
const rows=[];
try {
 for(const batch of [cases.slice(0,2),cases.slice(2)]) {
 const group=await Promise.all(batch.map(async item=>{
   const url='https://www.youtube.com/watch?v='+item.id;
   const r={...item,url,metadata:null,playback:'not_confirmed',acousticSync:'not_measured',lyricsIdentity:'not_measured'};
   try {
    const o=await fetch('https://www.youtube.com/oembed?format=json&url='+encodeURIComponent(url),{signal:AbortSignal.timeout(12000)});
    r.oembedStatus=o.status;
    if(o.ok){const x=await o.json();r.metadata={title:x.title,author:x.author_name};}
   }catch(e){r.oembedError=String(e.message);}
   const ctx=await browser.newContext();
   try {
    const p=await ctx.newPage();
    await p.goto(url,{waitUntil:'domcontentloaded',timeout:25000});
    await p.waitForTimeout(3000);
    r.pageTitle=await p.title();
    // Official watch page only. No media extraction, caption access, login, or access bypass.
    const video=p.locator('video').first();
    if(await video.count()){
      const sample=()=>video.evaluate(v=>({seconds:v.currentTime,duration:v.duration,paused:v.paused,ready:v.readyState,error:v.error?.code??null}));
      await video.evaluate(v=>{v.muted=true;}).catch(()=>{});
      await video.click({timeout:3000}).catch(()=>{});
      const a=await sample();await p.waitForTimeout(1800);const b=await sample();
      r.first=a;r.second=b;
      const id=new URL(p.url()).searchParams.get('v');
      // Watch page can be playing a preroll ad; don't certify it as the requested recording.
      const ad=await p.locator('.ad-showing,.ad-interrupting').count();
      if(id===item.id&&!ad&&!a.paused&&!b.paused&&a.error===null&&b.error===null&&Number.isFinite(b.duration)&&b.duration>0&&b.seconds-a.seconds>.3&&Math.abs(a.duration-b.duration)<.25)
        r.playback='watch_clock_candidate_not_acoustic';
    }
    r.finalUrl=p.url();
   }catch(e){r.watchError=String(e.message).split('\n')[0];}
   finally{await ctx.close();}
   console.log('OPERATOR_YOUTUBE '+JSON.stringify(r));return r;
 }));
 rows.push(...group);fs.writeFileSync('operator-youtube-evidence.json',JSON.stringify(rows,null,2));
 }
}finally{await browser.close();}
console.log('OPERATOR_SUMMARY '+JSON.stringify({userCases:3,metadata:rows.filter(r=>r.role!=='official_player_control'&&r.metadata).length,watchClockCandidates:rows.filter(r=>r.role!=='official_player_control'&&r.playback==='watch_clock_candidate_not_acoustic').length,acousticVerified:0,lyricsVerified:0}));
