"""Phase-invariant review, only for globally consistent same-clock recordings."""
import numpy as np
from scipy.signal import correlate
from shared_backing_matcher import prepare
from private_pair_batch import lines
from v211_tonal_shadow_worker import pcm
from v360_adaptive_worker import review as baseline

def recover(x,y,intervals):
    x,y=prepare(x,22050),prepare(y,22050)
    sr=4410;n=sr//4
    if abs(len(x)-len(y))>sr*3 or len(x)<sr*20:return {}
    # Discovery uses absolute correlations of disjoint quarter-second blocks.
    # Rank globally, not just around the expected clock.
    energy=np.r_[0.,np.cumsum(y*y)]
    norm=np.sqrt(np.maximum(0,energy[n:]-energy[:-n]))
    def anchor(a):
        q=x[a:a+n];den=norm*np.linalg.norm(q)
        raw=correlate(y,q,mode="valid",method="fft")
        z=np.abs(np.divide(raw,den,out=np.zeros_like(raw),where=den>1e-8))
        i=int(np.argmax(z));best=float(z[i])
        rival=max(float(np.max(z[:max(0,i-sr//2)],initial=0)),float(np.max(z[i+sr//2:],initial=0)))
        if best<.65 or best-rival<.12:return None
        return i-a,best,best-rival
    hits=[anchor(int(a)) for a in np.linspace(sr,len(x)-2*sr,12)]
    hits=[h for h in hits if h]
    if len(hits)<8:return {}
    off=int(round(np.median([h[0] for h in hits])))
    if any(abs(h[0]-off)>sr*.01 for h in hits):return {}
    # Independent verification: each endpoint and interior use local blocks
    # not used for discovery; sign can vary but location cannot.
    def witness(t):
        a=int(round(t*sr))-n//2
        vals=[]
        for k in (-2,-1,0,1,2):
            j=a+k*n;i=j+off
            if j<0 or i<0 or j+n>len(x) or i+n>len(y):continue
            q=x[j:j+n];v=y[i:i+n];d=np.linalg.norm(q)*np.linalg.norm(v)
            if d>1e-8:vals.append(abs(float(np.dot(q,v)/d)))
        good=[v for v in vals if v>=.65]
        return min(good) if len(good)>=3 else None
    out={}
    for k,(s,e) in intervals.items():
        ss,ee=s+off/sr,e+off/sr
        if not 0<=ss<ee<=len(y)/sr:continue
        checks=[witness(t) for t in np.linspace(s,e,max(3,int(np.ceil(e-s))+1))]
        if any(v is None for v in checks):continue
        out[k]=dict(line_id=k,status="review",start=ss,end=ee,display_at=max(0,ss-1),discovery=min(h[1] for h in hits),margin=min(h[2] for h in hits),heldout=min(checks),method="phase_absolute_local_review",agreement_seconds=max(abs(h[0]-off) for h in hits)/sr)
    return out

def review(root,p):
    r=baseline(root,p)
    a,b=p["reference"],p["target"]
    x,y=pcm(root,a),pcm(root,b)
    _,intervals=lines(root,a,len(x)/22050)
    out=recover(x,y,intervals)
    # Replace only a complete independently witnessed map. Otherwise retain baseline.
    if len(out)==len(intervals):
        r["rows"]=[out[v["line_id"]] for v in r["rows"]]
        r["proposed"]=len(out)
    r["phase_absolute"]={"witnessed":len(out),"applied":len(out)==len(intervals)}
    assert not r["automatic_projection"] and not r["target_truth_used"]
    return r
