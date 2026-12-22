"""Offline research, no publication. Reuse verified CTC emissions for a repeated stanza."""
import hashlib
import json
from pathlib import Path
import numpy as np
from scipy.io import wavfile
from scipy.signal import fftconvolve, find_peaks, stft
from ctc390 import align
from vocal390 import tokens

def structure(lines):
    if len(lines)%2 or not 12<=len(lines)<=400:return False
    n=len(lines)//2
    equal=[i for i in range(n) if tokens(lines[i]) and tokens(lines[i])==tokens(lines[i+n])]
    return (len(equal)>=max(3,n*.25) and len({tuple(tokens(lines[i])) for i in equal})>=3
            and any(i+1 in equal for i in equal))

def recurrence(x):
    if x.ndim!=1 or x.dtype!=np.int16 or not 20*16000<=len(x)<=600*16000:return None
    _,_,spec=stft(x.astype('float32')/32768,16000,nperseg=2048,noverlap=1728)
    z=np.log1p(np.abs(spec[8:300]).T*800)
    del spec
    z-=np.mean(z,axis=0)
    z/=np.linalg.norm(z,axis=1,keepdims=True)+1e-6
    n=len(z)
    corr=np.zeros(n)
    for j in range(0,z.shape[1],16):
        part=z[:,j:j+16]
        corr+=fftconvolve(part,part[::-1],mode='full',axes=0)[n-1:].sum(1)
    corr/=np.arange(n,0,-1)
    peaks,_=find_peaks(corr,distance=150)
    candidates=sorted([(float(corr[i]),int(i)) for i in peaks if 600<i<n*.65],reverse=True)
    if not candidates or candidates[0][0]<.25:return None
    if len(candidates)>1 and candidates[0][0]<1.6*candidates[1][0]:return None
    quality,lag=candidates[0]
    return z,lag,quality

def choose(views,z,lag):
    rows=views[0].copy()
    n=len(rows)//2
    shift=lag*.02
    if abs(np.median([rows[i+n]['start']-rows[i]['start'] for i in range(n)])-shift)>.5:return rows,[]
    changes=[]
    for i in range(n):
        j=i+n
        if abs(rows[j]['start']-rows[i]['start']-shift)<=.30:continue
        t=round(rows[i]['start']*50)
        if t<100 or t+lag+100>len(z):continue
        sim=float((z[t-100:t+100]*z[t+lag-100:t+lag+100]).sum(1).mean())
        if sim<.30:continue
        # Prefer retaining one original observation. Never synthesize a timestamp from lag.
        choices={}
        for p,a in enumerate(views):
            for q,b in enumerate(views):
                if p and q:continue
                u,v=a[i],b[j]
                err=abs(v['start']-u['start']-shift)
                if err>.30:continue
                k,idx=(i,p) if p else (j,q)
                r=views[idx][k]
                if abs(r['start']-rows[k]['start'])>2:continue
                if k+1<len(rows) and r['end']>rows[k+1]['start']:continue
                prev=None
                if k and rows[k-1]['end']>r['start']:
                    prev=views[idx][k-1]
                    if prev['start']!=rows[k-1]['start'] or prev['end']>r['start']:continue
                key=(k,r['start'],r['end'])
                choices.setdefault(key,(err,idx,prev))
        ranked=sorted(choices.items(),key=lambda x:x[1][0])
        if not ranked or (len(ranked)>1 and ranked[1][1][0]-ranked[0][1][0]<.08):continue
        (k,_,_),(err,idx,prev)=ranked[0]
        if prev is not None:rows[k-1]=prev
        changes.append(dict(index=k,view=idx,prior=rows[k]['start'],observed=views[idx][k]['start'],
                            localSimilarity=sim,residual=err))
        rows[k]=views[idx][k]
    if any(x['end']>y['start'] for x,y in zip(rows,rows[1:])):raise ValueError('overlap')
    return rows,changes

def contrasted(logp,blank,vocab,lines):
    # Negative controls share emissions, not independent recordings. Relative
    # support is an experimental veto only, never an approval criterion.
    n=len(lines)//2
    baseline=align(logp,blank,vocab,lines)
    def support(rows):
        return float(np.mean([r['support'] for r in rows]))
    value=support(baseline)
    if value<.10:raise ValueError('weak acoustic support')
    controls=[]
    for rival in [lines[::-1],lines[n:]+lines[:n]]:
        if rival==lines:continue
        controls.append(support(align(logp,blank,vocab,rival)))
        if value<=1.10*controls[-1]:raise ValueError('unresolved text order')
    if not controls:raise ValueError('no contrast')
    return baseline,[value,*controls]

def generate(folder,emissions):
    plain=folder/'plain.json'
    lines=json.loads(plain.read_bytes())
    if not structure(lines):raise ValueError('no paired structure')
    path=folder/'choir.wav'
    sha=hashlib.sha256(path.read_bytes()).hexdigest()
    with np.load(emissions,allow_pickle=False) as d:
        if str(d['model'])!='c244caf8395a0c333bdc877e7b62ce5efea12ad8cfec0851c0fe6efb844b834e':
            raise ValueError('model')
        if sha!=str(d['wav']):raise ValueError('recording')
        sr,x=wavfile.read(path)
        if sr!=16000:raise ValueError('sample rate')
        detected=recurrence(x)
        if detected is None:raise ValueError('ambiguous recurrence')
        z,lag,quality=detected
        logp=d['logp']
        if abs(len(logp)-len(z))>5:raise ValueError('clock')
        vocab=json.loads(str(d['vocab']))
        baseline,contrast=contrasted(logp,int(d['blank']),vocab,lines)
        views=[baseline]+[align(logp,int(d['blank']),vocab,lines,frame_cost=c,edge_credit=e)
                          for c,e in [(.03,1),(.15,1),(.30,1),(.30,0)]]
        rows,changes=choose(views,z,lag)
        return dict(wav=sha,model=str(d['model']),textSha256=hashlib.sha256(plain.read_bytes()).hexdigest(),
                    contrast=contrast,lagSeconds=lag*.02,quality=quality,changes=changes,rows=rows,projection_authority=False)

if __name__=='__main__':
    import sys
    out=generate(Path('fixture'),Path('emissions.npz'))
    target=Path('repeat-review.json')
    target.write_text(json.dumps(out,allow_nan=False))
    restored=json.loads(target.read_bytes())
    if restored!=out:raise ValueError('roundtrip')
    print('REPEAT392',out['lagSeconds'],out['quality'],[c['index'] for c in out['changes']])
    if '--score' in sys.argv:
        ref=json.loads(Path(__file__).with_name('mec-reference.json').read_bytes())
        if ref['wavSha256']!=out['wav']:raise ValueError('reference')
        e=np.abs(np.array([r['start'] for r in restored['rows']])-ref['starts'])
        print('within500',int(sum(e<=.5)),len(e),'median',np.median(e),'p90',np.percentile(e,90),'max',max(e))
