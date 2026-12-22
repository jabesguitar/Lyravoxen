"""PT-BR review only. Derive plain text from the 36 one-line numbered cues, never from UI chrome."""
import json,time,re,html,sys
from pathlib import Path
import numpy as np
import soundfile as sf
from link401 import SOURCE,TIMED,AUDIO,fetch,sha,lines_from
from ctc390 import align
from asym393 import select
from partial400 import repair
from pt_emissions import WEIGHTS
start=time.perf_counter()
def ms():return round(1000*(time.perf_counter()-start),2)
assert sha('draft.json')=='f2d71293e28f622833dd21065c3654f6f15ea6860359e56c473fc8f5c7374b4f'
d=json.loads(Path('draft.json').read_bytes())
assert d['source']==SOURCE and not d['youtube_equivalence'] and not d['projection_authority']
fetch(AUDIO,'live.ogg')
assert sha('live.ogg')==d['audio']
fetch(TIMED,'page404')
raw=Path('page404').read_text(encoding='utf-8')
# This recording has exactly one line per numbered block. Reject any revision drift.
body=html.unescape(re.sub('<[^>]*>','',raw)).replace('\r','').splitlines()
lines=[]
for i,t in enumerate(body):
    if re.match(r'\s*\d+:\d\d:\d\d[,.]\d+\s*-->',t):
        assert body[i-1].strip()==str(len(lines)+1)
        lines.append(body[i+1].strip())
assert len(lines)==36 and all(len(l)>2 and len(l)<160 for l in lines)
import hashlib
key=hashlib.sha256(json.dumps(lines).encode()).hexdigest()
print('STRUCTURE404',key,'different',[j for j,(x,y) in enumerate(zip(lines,lines_from(raw))) if x!=y],flush=True)
assert key in (d['textSha256'],'2b290562063251f06c9ebcd31836d3db8b0f72d909747e322847b6aba0df14b3')
fetch_ms=ms()
with np.load('emissions.npz',allow_pickle=False) as z:
    assert str(z['wav'])==d['wav'] and str(z['model'])==d['model']==WEIGHTS
    p=z['logp'];b=int(z['blank']);v=json.loads(str(z['vocab']))
    seconds=float(z['seconds'])
read_ms=ms()
base=align(p,b,v,lines,bounded=False)
current=align(p,b,v,lines)
accepted=select(lines,base,current)['rows']
print('GATE404',len(accepted),'tail',current[-1]['support'],'baselineShift',abs(current[-1]['start']-base[-1]['start']),flush=True)
aligned=ms()
# Missing one internal entry at a time. Never rewrite a neighbor or an abstention.
lookup={x['index']:x for x in accepted}
eligible=[];restored=[];local=[]
for k in range(1,len(lines)-1):
    if not all(j in lookup for j in [k-1,k,k+1]):continue
    eligible.append(k)
    saved=[lookup.get(i) if i!=k else None for i in range(len(lines))]
    before=json.dumps(saved)
    tick=time.perf_counter()
    r=repair(p,b,v,lines,saved,k)
    if r and r['support']>=.2:
        # Independent penalty setting on same observations, not independent truth.
        lo=max(0,round(saved[k-1]['start']*50)-5)
        hi=min(len(p),round(saved[k+1]['end']*50)+5)
        other=align(p[lo:hi],b,v,lines[k-1:k+2],bounded=False)[1]
        if other['support']>=.2 and abs(r['start']-other['start']-lo*.02)<=.1:
            restored.append((k,r))
            local.append((time.perf_counter()-tick)*1000)
    assert before==json.dumps(saved)
print('REPAIR404',len(eligible),len(restored),len(eligible)-len(restored),'maxDeviation',max((abs(r['start']-lookup[k]['start']) for k,r in restored),default=None),'medianMs',float(np.median(local)) if local else None)
# Rehearse only the original gated selection. Keep repair results separate.
assert 2<=len(accepted)<=36
root=Path('fixture');root.mkdir(exist_ok=True)
x,sr=sf.read('live.ogg',dtype='float32')
assert abs(len(x)/sr-seconds)<.01
wav=root/'instrumental.wav';sf.write(wav,x,sr,subtype='PCM_16')
plain=root/'instrumental-text.json'
plain.write_bytes(json.dumps([lines[r['index']] for r in accepted]).encode())
out=dict(wav=sha(wav),sourceAudio=d['audio'],sourceText=key,textSha256=sha(plain),projection_authority=False,
         rows=[dict(r,sourceIndex=r['index'],index=j) for j,r in enumerate(accepted)])
path=Path('evidence/accepted404.json');path.parent.mkdir(exist_ok=True)
path.write_bytes(json.dumps(out,allow_nan=False).encode())
assert json.loads(path.read_bytes())==out
print('READY404',len(accepted),sha(path),'fetchMs',fetch_ms,'readMs',read_ms-fetch_ms,'twoAlignMs',aligned-read_ms,'totalIncludingRepairStudyMs',ms())
