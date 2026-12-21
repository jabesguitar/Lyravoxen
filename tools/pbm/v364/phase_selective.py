"""V364 selective review with disjoint discovery and local verification.
No authority over manually approved timings; diagnostic proposals only.
"""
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
    discovery=[int(a) for a in np.linspace(sr,len(x)-2*sr,12)]
    hits=[anchor(a) for a in discovery]
    hits=[h for h in hits if h]
    if len(hits)<8:return {}
    off=int(round(np.median([h[0] for h in hits])))
    if any(abs(h[0]-off)>sr*.01 for h in hits):return {}
    # Independent verification: each endpoint and interior use local blocks
    # not used for discovery; sign can vary but location cannot.
    def witness(t):
        a=int(round(t*sr))-n//2
        vals=[]
        for k in (-3,-2,-1,0,1,2,3):
            j=a+k*n;i=j+off
            if j<0 or i<0 or j+n>len(x) or i+n>len(y):continue
            if any(j<a+n and a<j+n for a in discovery):continue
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
    # The trusted inputs contain reference annotations, not user-approved target cues.
    # Only independently witnessed review proposals may fill or revise rows.
    # Retain other rows; do not apply a non-monotone combined map.
    prior=r["rows"]
    merged=[];filled=0;revised=0;confirmed=0
    for v in prior:
        q=out.get(v["line_id"])
        if q is None or v["status"] not in ("review","unresolved"):
            merged.append(v);continue
        if v["status"]=="review":
            if abs(v["start"]-q["start"])<=.025 and abs(v["end"]-q["end"])<=.025:
                merged.append(v);confirmed+=1;continue
            revised+=1
        else:filled+=1
        merged.append(q)
    ordered=[v for v in merged if v["status"]=="review"]
    valid=all(0<=v["start"]<v["end"]<=len(y)/22050 for v in ordered) and all(a["start"]<b["start"] and a["end"]<=b["end"] for a,b in zip(ordered,ordered[1:]))
    if valid:
        r["rows"]=merged;r["proposed"]=len(ordered)
    r["phase_absolute"]={"witnessed":len(out),"applied":bool(valid and (filled or revised)),"filled":filled if valid else 0,"revised":revised if valid else 0,"confirmed":confirmed,"order_gate":valid,"disjoint_discovery_blocks":True}
    assert not r["automatic_projection"] and not r["target_truth_used"]
    return r
