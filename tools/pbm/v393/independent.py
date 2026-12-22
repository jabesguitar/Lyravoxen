"""Blind line generation with a frozen English acoustic front end. No annotation access in predict."""
import csv, hashlib, json, subprocess, sys, time
from pathlib import Path
import numpy as np
from scipy.io import wavfile
from ctc390 import align
from repeat392 import structure,recurrence,contrasted,choose
from segments392 import transfer_review
from vocal390 import tokens

HERE=Path(__file__).parent
SOURCES=json.loads((HERE/'inputs.json').read_bytes())
# JamendoLyrics, Durand/Stoller/Ewert. BY, BY-SA, BY respectively. Do not redistribute media or lyrics.
IDS=['1481500','1559614','1556580']
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def fetch(i,kind):
    name,url,sha=SOURCES[3*i+kind]
    path=Path(name);path.parent.mkdir(exist_ok=True)
    if not path.exists():
        subprocess.run(['curl','-fsSL','--proto','=https','--retry','2','--max-time','70','--max-filesize','30000000',url,'-o',str(path)],check=True)
    if digest(path)!=sha:raise ValueError('input digest')
    return path

def decode(i):
    import soundfile as sf
    from scipy.signal import resample_poly
    x,sr=sf.read(fetch(i,1),dtype='float32',always_2d=True)
    assert 30<len(x)/sr<600
    y=resample_poly(x.mean(axis=1),16000,sr)
    return np.clip(np.rint(y*32768),-32768,32767).astype(np.int16)

def lines_for(i):
    return [l.strip() for l in fetch(i,2).read_text(encoding='utf-8-sig').splitlines() if tokens(l)]

def infer(model,x):
    import torch
    chunks=[]
    with torch.inference_mode():
        for i in range(0,len(x)-399,256000):
            s=max(0,i-32000)
            a=torch.from_numpy(x[s:i+288000].astype('float32')/32768)
            a=(a-a.mean())/(a.std()+1e-7)
            lp=model(a[None])[0][0].log_softmax(-1)
            j=(i-s)//320
            chunks.append(lp[j:j+800].numpy())
    p=np.vstack(chunks)
    assert len(p)==1+(len(x)-400)//320
    return p

def predict(i,model,vocab,model_hash):
    t=time.monotonic()
    lines=lines_for(i);x=decode(i);p=infer(model,x)
    np.savez_compressed('hidden/'+str(i)+'.npz',p=p,vocab=json.dumps(vocab),model=model_hash)
    base=align(p,0,vocab,lines,bounded=False)
    current=align(p,0,vocab,lines)
    picked=current;reason='unpaired'
    if structure(lines):
        detected=recurrence(x)
        reason='no unique recurrence'
        if detected:
            z,lag,quality=detected
            try:
                first,_=contrasted(p,0,vocab,lines)
                views=[first]+[align(p,0,vocab,lines,frame_cost=c,edge_credit=e)
                              for c,e in [(.03,1),(.15,1),(.30,1),(.30,0)]]
                picked,changes=choose(views,z,lag)
                reason='observed changes '+str(len(changes))
            except ValueError as ex:reason=str(ex)
    report=dict(track=IDS[i],model=model_hash,pcm=hashlib.sha256(x.tobytes()).hexdigest(),
                text=digest(fetch(i,2)),base=base,current=current,rows=picked,repeat=reason,
                seconds=time.monotonic()-t,projection_authority=False)
    path=Path('results')/(str(i)+'.json')
    path.write_text(json.dumps(report,allow_nan=False))
    assert json.loads(path.read_bytes())==report
    print('SEALED',i,digest(path),len(lines),reason,round(report['seconds'],2),flush=True)

def score(i):
    path=Path('results')/(str(i)+'.json')
    o=json.loads(path.read_bytes())
    lines=lines_for(i)
    assert o['track']==IDS[i] and o['text']==digest(fetch(i,2))
    with fetch(i,0).open(encoding='utf-8-sig',newline='') as f:truth=list(csv.DictReader(f))
    if [tokens(l) for l in lines]!=[tokens(l['lyrics_line']) for l in truth]:
        print('ABSTAIN',i,'line mismatch',len(lines),len(truth));return
    ref=np.array([float(r['start_time']) for r in truth])
    assert np.isfinite(ref).all() and np.all(np.diff(ref)>0)
    for key in ['base','current','rows']:
        err=np.abs(np.array([r['start'] for r in o[key]])-ref)
        print('BLIND',i,key,len(err),int(sum(err<=.5)),np.round([np.median(err),np.percentile(err,90),max(err)],4),flush=True)
    x=decode(i);m=(len(x)//(12*16000))*6;pos=m*16000
    for label,y in [('insert',np.r_[x[:pos],np.zeros(32000,np.int16),x[pos:]]),
                    ('cut',np.r_[x[:pos],x[pos+96000:]]),('foreign',decode((i+1)%3))]:
        r=transfer_review(o['rows'],x,y)
        errors=[]
        for a in r['phrases']:
            q=o['rows'][a['index']]
            if label=='foreign':raise ValueError('foreign transfer')
            if q['end']<=m:offset=0
            elif q['start']>=m+(6 if label=='cut' else 0):offset=-6 if label=='cut' else 2
            else:raise ValueError('crossed edit')
            errors.append(abs(a['start']-q['start']-offset))
        print('SEGMENT',i,label,len(errors),len(lines),max(errors,default=None),flush=True)
        assert not errors or max(errors)<.02

if __name__=='__main__':
    if sys.argv[1]=='predict':
        import torch,torchaudio
        torch.set_num_threads(2)
        bundle=torchaudio.pipelines.WAV2VEC2_ASR_BASE_960H
        model=bundle.get_model().eval()
        vocab={c.lower():i for i,c in enumerate(bundle.get_labels())}
        sha=digest(next((Path(torch.hub.get_dir())/'checkpoints').glob('*.pth')))
        print('MODEL',sha,vocab.get('|'))
        Path('results').mkdir();Path('hidden').mkdir()
        for i in range(3):predict(i,model,vocab,sha)
    elif sys.argv[1]=='score':
        for i in range(3):score(i)
