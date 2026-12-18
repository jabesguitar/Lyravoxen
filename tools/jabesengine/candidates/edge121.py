"""Recuperação conservadora de uma borda ausente, só para revisão cega."""
from pathlib import Path
import json,sys
import numpy as np
import soundfile as sf
from v120_review import digest,decode,resample_poly,align,attention,onset,first_stanza
from faster_whisper import WhisperModel

def propose(model,d,old,lines,i,ctc):
    rows=old['prediction']['rows']
    voice,back=[resample_poly(decode(d/(k+'.mp3'),'ffmpeg')[0][:22050*80],320,441).astype('f') for k in ('vocal','playback')]
    music,c=align(voice,back,old['anchors'],16000)
    stemfile=d/'stems/voice.wav'
    stem,sr=sf.read(stemfile)
    if sr!=44100 or stem.ndim!=1:raise ValueError('stem')
    stem=resample_poly(stem,160,441).astype('f')
    start=int(onset(voice,music))-2
    if start<1 or (start+30)*16000>len(stem):raise ValueError('window')
    pairs=[attention(model,stem,lines,start-j) for j in (0,1)]
    negative=np.array(attention(model,music,lines,start)[0])
    mix=np.array([attention(model,voice,lines,start-j)[0][i] for j in (0,1)])
    raw,rev=np.array(pairs).transpose(1,0,2,3)
    if not all(np.isfinite(a).all() for a in (raw,rev,negative,mix)):raise ValueError('finite')
    left,right,score=raw[:,i].T
    if (np.min(score)<.15 or np.min(score)-negative[i,2]<.08 or
        np.min(score-rev[:,i,2])<.04 or np.min(np.mean(raw[:,:,2]-rev[:,:,2],axis=1))<.04 or
        np.ptp(left)>.35 or np.ptp(right)>.35 or np.max(right)>=start+27.9):
        raise ValueError('contrast or stability')
    a,b=float(np.median(left)),float(np.median(right))
    scale=1+c['driftPPM']/1e6
    if i==0:
        # A primeira sílaba pode preceder a primeira palavra detectada pelo Whisper.
        e=np.sqrt(np.mean(stem[:960000].reshape(-1,1600)**2,axis=1))
        threshold=max(.02,np.percentile(e,80)*.3)
        active=e>threshold
        hits=[k for k in range(40,len(e)-5) if active[k] and active[k:k+5].sum()>=4]
        if not hits:raise ValueError('onset')
        a=hits[0]/10
        if abs(a-ctc[0])>.35 or abs(a-np.median(left))>1:raise ValueError('phonetic onset')
        # Duas janelas da mistura devem confirmar a transição já existente.
        edge=(rows[1]['start']-c['offset'])/scale
        if max(abs(mix[:,1]-edge))>.10 or abs(ctc[1]-edge)>.35:raise ValueError('transition')
        b=edge
    elif max(abs(mix[:,0]-a))>.35 or abs(ctc[1]-b)>.35:
        raise ValueError('final boundary')
    if not .45<=b-a<=12 or min(abs(h['referenceStart']+3-a) for h in old['anchors'])>6:raise ValueError('clock')
    u,v=[round(t*scale+c['offset'],3) for t in (a,b)]
    if not 1<=u<v<=old['prediction']['duration_seconds'] or (i and u<rows[i-1]['end']):raise ValueError('bounds')
    return dict(start=u,end=v,preview=round(u-1,3)),dict(stem=digest(stemfile.read_bytes()),scores=score.tolist(),reverse=rev[:,i,2].tolist(),negative=float(negative[i,2]),ctc=ctc,mix=mix.tolist())

def run(model,d,base,out,ctc):
    raw=(base/'receipt.json').read_bytes()
    old=json.loads(raw)
    pred=json.loads((base/'prediction.json').read_bytes())
    if pred.pop('inference_receipt_sha256')!=digest(raw) or old['prediction']!=pred or old['method']!='V120':raise ValueError('receipt')
    for key,sha in [('vocal.mp3',old['reference']),('playback.mp3',pred['audio_sha256']),('lyrics.html',pred['reference_annotation_sha256'])]:
        if digest((d/key).read_bytes())!=sha:raise ValueError('identity')
    lines=first_stanza((d/'lyrics.html').read_bytes())
    rows=pred['rows']
    if [digest(s.encode()) for s in lines]!=[r['text_sha256'] for r in rows]:raise ValueError('text')
    gaps=[i for i,r in enumerate(rows) if r['start'] is None]
    evidence={}
    if len(gaps)==1 and gaps[0] in (0,len(rows)-1):
        i=gaps[0]
        values,evidence=propose(model,d,old,lines,i,ctc[i])
        rows[i].update(values)
    old.update(method='V121-experimental',parent=digest(raw),prediction=pred,evidence=evidence)
    data=json.dumps(old,sort_keys=True,allow_nan=False).encode()
    pred['inference_receipt_sha256']=digest(data)
    out.mkdir(parents=True,exist_ok=False)
    (out/'receipt.json').write_bytes(data)
    (out/'prediction.json').write_text(json.dumps(pred,allow_nan=False))
    (out/'blind.json').write_bytes((base/'blind.json').read_bytes())
    print(d.name,sum(r['start'] is not None for r in rows),len(rows),flush=True)

if __name__=='__main__':
    from bind121 import manifest
    bound=json.loads(Path('inputs.json').read_bytes())
    if bound!=manifest(Path('.')) or digest(Path(sys.argv[2]).read_bytes())!=bound['ctc.out']:
        raise ValueError('mixed batch')
    if Path(sys.argv[1]).resolve()!=Path('small').resolve() or [Path(n).resolve() for n in sys.argv[5:]]!=[Path(n).resolve() for n in ('1','36','3')]:
        raise ValueError('expected small and verified corpus 1 36 3')
    model=WhisperModel(sys.argv[1],device='cpu',compute_type='int8',cpu_threads=3,local_files_only=True)
    ctc={n:a for n,k,a,b in map(json.loads,Path(sys.argv[2]).read_text().splitlines()) if k=='vocal'}
    for i,n in enumerate(sys.argv[5:]):
        run(model,Path(n),Path(sys.argv[3])/str(i),Path(sys.argv[4])/str(i),ctc[Path(n).name])
