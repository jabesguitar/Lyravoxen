import fs from 'node:fs';
const read=p=>JSON.parse(fs.readFileSync(new URL(p,import.meta.url),'utf8'));
const fresh=read('../fixtures/youtube_rotation_v9.json');
const history=['./gospel_repertoire.json','./gospel_evaluation_candidates.json','./gospel_contemporary_candidates.json'].flatMap(p=>read(p).cases.map(x=>x.id));
const ids=new Set([...history,'M0phH2a8iFw','FQMVePi6vjw','4VhaVaBa__s']);
const rows=[];
for(const item of fresh.cases){
 if(!/^[a-zA-Z0-9_-]{11}$/.test(item.id)||ids.has(item.id))throw Error('Duplicate/invalid new ID: '+item.id);
 ids.add(item.id);
 const url='https://www.youtube.com/watch?v='+item.id;
 const row={...item,url,status:'metadata_unconfirmed',acousticVerified:false,lyricsVerified:false};
 try{
  const r=await fetch('https://www.youtube.com/oembed?format=json&url='+encodeURIComponent(url),{signal:AbortSignal.timeout(10000)});
  row.http=r.status;
  if(r.ok){const j=await r.json();row.actualTitle=j.title;row.channel=j.author_name;row.status=typeof j.title==='string'&&j.title.trim()?'metadata_observed':'metadata_unconfirmed';}
 }catch(e){row.error=String(e.message);}
 rows.push(row);console.log('ROTATION '+JSON.stringify(row));
}
fs.writeFileSync('youtube-rotation-evidence.json',JSON.stringify({rows,acousticVerified:0,lyricsVerified:0},null,2));
