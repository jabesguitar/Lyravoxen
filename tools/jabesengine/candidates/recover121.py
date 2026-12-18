"""Segunda análise de bordas. Não altera os comprovantes nem os filtros V120."""
import json,sys,re,hashlib
from pathlib import Path
import numpy as np
from v120_review import decode,first_stanza,resample_poly,digest,align,onset
from vocal121 import Vocal

def probe(net,x,phrase):
    import torch
    from whisperx.alignment import get_trellis,backtrack
    p=net.posterior(x)
    text=re.sub(r"[^a-zà-ü ]","",phrase.lower()).strip()
    tokens=net.proc.tokenizer(text).input_ids
    if len(tokens)<6 or len(tokens)*2>len(p) or 3 in tokens:raise ValueError("texto incompatível")
    t=torch.from_numpy(p)
    path=backtrack(get_trellis(t,tokens),t,tokens)
    if not path:raise ValueError("sem caminho")
    indices={}
    for pt in path:indices.setdefault(pt.token_index,pt.time_index)
    scores=np.array([p[indices[k],token] for k,token in enumerate(tokens)])
    return [path[0].time_index*.02,(path[-1].time_index+1)*.02,float(np.mean(scores)),int((scores>-1).sum())]

def run(net,d,base):
    raw=(base/'receipt.json').read_bytes()
    old=json.loads(raw)
    pred=json.loads((base/'prediction.json').read_bytes())
    if pred.pop('inference_receipt_sha256')!=digest(raw) or old['prediction']!=pred:raise ValueError('receipt')
    for key,sha in [('vocal.mp3',old['reference']),('playback.mp3',pred['audio_sha256']),('lyrics.html',pred['reference_annotation_sha256'])]:
        if digest((d/key).read_bytes())!=sha:raise ValueError('identity')
    lines=first_stanza((d/'lyrics.html').read_bytes())
    rows=pred['rows']
    if [digest(s.encode()) for s in lines]!=[r['text_sha256'] for r in rows]:raise ValueError('text')
    gaps=[i for i,r in enumerate(rows) if r['start'] is None]
    if len(gaps)!=1 or gaps[0] not in (0,len(rows)-1):return None
    i=gaps[0]
    voice,back=[resample_poly(decode(d/(k+'.mp3'),'ffmpeg')[0][:22050*80],320,441).astype('f') for k in ('vocal','playback')]
    music,c=align(voice,back,old['anchors'],16000)
    scale=1+c['driftPPM']/1e6
    inv=lambda t:(t-c['offset'])/scale
    lo,hi=(max(0,onset(voice,music)-.5),inv(rows[1]['start'])) if i==0 else (inv(rows[i-1]['end']),min(80,inv(rows[i-1]['end'])+7))
    a,b=round(lo*16000),round(hi*16000)
    if b-a<16000:raise ValueError('window')
    target=lines[i]
    results=[probe(net,x[a:b],s) for x,s in ((voice,target),(music,target),(voice,' '.join(target.split()[::-1])),(voice,lines[1 if i==0 else i-1]))]
    return dict(track=d.name,index=i,lo=lo,hi=hi,tests=results)

if __name__=='__main__':
    net=Vocal(sys.argv[1])
    for i,n in enumerate(sys.argv[3:]):
        print(json.dumps(run(net,Path(n),Path(sys.argv[2])/str(i))),flush=True)
