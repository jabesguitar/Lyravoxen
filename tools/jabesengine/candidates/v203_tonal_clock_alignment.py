"""V203 experimental tonal normalization + SyncToolbox comparison.
No media retrieval, no production or projection authority.
Inputs are authorized mono PCM arrays at 22050 Hz; generated fixture tests below.
"""
import json
import time
import numpy as np
import librosa
import mir_eval
from scipy.signal import resample_poly
from synctoolbox.dtw.mrmsdtw import sync_via_mrmsdtw

SR=22050
HOP=441
FR=50

def extract(x):
    x=np.asarray(x,dtype=np.float64)
    if x.ndim!=1 or not np.isfinite(x).all() or not SR<=len(x)<=330*SR:
        raise ValueError("bounded finite mono PCM required")
    if np.sqrt(np.mean(x*x))<1e-5:
        return None
    tuning=float(librosa.estimate_tuning(y=x,sr=SR,n_fft=4096))
    if not np.isfinite(tuning) or not -.5<=tuning<=.5:
        return None
    c=librosa.feature.chroma_stft(y=x,sr=SR,n_fft=4096,hop_length=HOP,tuning=tuning)
    return librosa.util.normalize(c,norm=2,axis=0),tuning

def checked_path(c1,c2):
    wp=np.asarray(sync_via_mrmsdtw(c1,c2,input_feature_rate=FR,verbose=False))
    if wp.ndim!=2 or wp.shape[0]!=2 or wp.shape[1]==0 or not np.isfinite(wp).all():
        raise ValueError("invalid path")
    if not np.allclose(wp,np.rint(wp),rtol=0,atol=1e-8):
        raise ValueError("nonintegral path")
    a,b=np.rint(wp).astype(np.intp)
    if np.any(a<0) or np.any(a>=c1.shape[1]) or np.any(b<0) or np.any(b>=c2.shape[1]) or np.any(np.diff(a)<0) or np.any(np.diff(b)<0):
        raise ValueError("out of bounds or nonmonotone path")
    return a,b

def compare(reference,target,anchors):
    """Return shadow-only proposals; never use target annotation to select a path."""
    r=extract(reference); t=extract(target)
    if r is None or t is None:
        return dict(status="abstained_silence",proposals=[],projectionAuthority=False)
    c1,tune1=r;c2,tune2=t
    candidates=[]
    # Enumerate twelve pitch-class rotations after independent fractional tuning.
    for shift in range(12):
        rotated=np.roll(c2,shift,axis=0)
        a,b=checked_path(c1,rotated)
        sim=np.sum(c1[:,a]*rotated[:,b],axis=0)
        score=float(np.median(sim))
        # All four temporal regions must have support. Prevent a high global score
        # from masking an unrelated portion. Fixed exploratory guard, not a formal gate.
        local=[float(np.median(s)) for s in np.array_split(sim,4)]
        candidates.append((score,shift,a,b,local))
    candidates.sort(key=lambda x:x[0],reverse=True)
    score,shift,a,b,local=candidates[0]
    margin=score-candidates[1][0]
    uniq=np.unique(a)
    mapping=np.array([np.median(b[a==i]) for i in uniq])
    anchors=np.asarray(anchors,dtype=float)
    if anchors.ndim!=1 or not np.isfinite(anchors).all() or len(anchors)==0 or np.any(np.diff(anchors)<=0):
        raise ValueError("invalid reference anchors")
    pred=np.interp(anchors*FR,uniq,mapping)/FR
    # Preserve V202's 0.85 median similarity guard; add rotation ambiguity,
    # local support and coverage. Do not extrapolate anchors outside the path.
    accepted=score>=.85 and margin>=.03 and min(local)>=.70 and np.all(np.diff(pred)>0) and anchors[0]*FR>=uniq[0] and anchors[-1]*FR<=uniq[-1]
    return dict(status="candidate" if accepted else "abstained",proposals=pred.tolist() if accepted else [],
                raw=pred.tolist(),score=score,rotation=shift,rotationMargin=margin,localSimilarity=local,
                referenceTuning=tune1,targetTuning=tune2,projectionAuthority=False)

def signal(seed):
    rng=np.random.default_rng(seed);chunks=[]
    for i in range(36):
        root=int(rng.integers(45,65));n=int(SR*(.55+.15*(i%4)))
        t=np.arange(n)/SR
        env=np.minimum(1,t/.025)*np.minimum(1,(n/SR-t)/.04)
        x=sum(a*np.sin(2*np.pi*440*2**((root+k-69)/12)*t) for k,a in [(0,.3),(4,.13),(7,.09),(12,.06)])
        chunks.append(x*env)
    return np.concatenate(chunks),np.cumsum([0]+[len(x) for x in chunks])/SR,chunks

def main():
    rows=[]
    # V202 seed plus a second generated sequence, not a real-music holdout.
    for seed in (173,941):
        ref,bounds,chunks=signal(seed)
        anchors=bounds[[4,9,14,19,24,29,33]]
        cases=[]
        for label,p,q,delay in [('same',1,1,0),('slower4',25,24,0),('faster4',25,26,0),('slower4-delay',25,24,2),('faster4-delay',25,26,1)]:
            y=resample_poly(ref,p,q)
            if delay:y=np.r_[np.zeros(SR*delay),y]
            cases.append((label,y,anchors*p/q+delay))
        rng=np.random.default_rng(seed+22)
        cases.append(('gain-noise',.55*ref+rng.normal(0,.008,len(ref)),anchors))
        for semitones in (-5,3):
            cases.append((f'pitch{semitones:+d}',librosa.effects.pitch_shift(ref,sr=SR,n_steps=semitones),anchors))
        cases.extend([('unrelated',signal(seed+691)[0],None),
                      ('same-chords-shuffled',np.concatenate([chunks[i] for i in rng.permutation(len(chunks))]),None),
                      ('repeated-fragment',np.tile(chunks[3],36),None),
                      ('silence',np.zeros_like(ref),None)])
        for label,y,truth in cases:
            start=time.perf_counter()
            out=compare(ref,y,anchors)
            pred=np.asarray(out.pop("proposals"))
            raw=out.pop("raw",None)
            row=dict(seed=seed,case=label,negative=truth is None,proposals=len(pred),runtimeSeconds=time.perf_counter()-start,**out)
            if truth is not None:
                if raw is not None:
                    err=np.abs(np.asarray(raw)-truth)*1000
                    row.update(rawMedianMs=float(np.median(err)),rawP95Ms=float(np.percentile(err,95)))
                f,p,r=mir_eval.onset.f_measure(truth,pred,window=.1)
                row.update(coverageWithin100ms=float(np.mean(np.abs(pred-truth)<=.1)) if len(pred)==len(truth) else 0.,f1At100ms=float(f),precision=float(p),recall=float(r))
            else:row['falsePositive']=bool(len(pred))
            rows.append(row)
            print('V203_CASE '+json.dumps(row,allow_nan=False),flush=True)
    pos=[x for x in rows if not x['negative']]
    neg=[x for x in rows if x['negative']]
    report=dict(syntheticAudio=True,realSong=False,projectionAuthority=False,algorithm='fractional tuning + twelve rotations + MrMsDTW',
                positiveCases=len(pos),acceptedPositive=sum(x['proposals']>0 for x in pos),negativeCases=len(neg),
                falsePositives=sum(x['falsePositive'] for x in neg),cases=rows)
    print('V203_RESULT '+json.dumps(report,allow_nan=False),flush=True)
    with open('evidence/acoustic.json','w') as f:json.dump(report,f,indent=2,allow_nan=False)
    # Successful execution alone is not acceptance. Fail on any negative proposal.
    return int(report['falsePositives']!=0)

if __name__=='__main__':
    raise SystemExit(main())
