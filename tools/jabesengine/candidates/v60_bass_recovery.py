"""V60: independent low-frequency spectrotemporal recovery of remaining windows."""
import numpy as np
from scipy import signal
from v59_occurrence_core import recover_edges,rate
def bass(x):
    f,t,z=signal.stft(x,fs=rate,nperseg=8192,noverlap=8192-1102,boundary="zeros",padded=True)
    z=np.abs(z[(f>=45)&(f<=420)]).T.astype(np.float64)
    # Whiten persistent instrument timbre, retain changing bass-note evidence.
    z=np.log1p(z/np.maximum(np.percentile(z,80,axis=0),1e-5))
    z-=z.mean(axis=0)
    return z
def corr(a,b):
    a=a.reshape(-1);b=b.reshape(-1)
    d=np.linalg.norm(a)*np.linalg.norm(b)
    return float(a@b/d) if d>1e-8 else -1.
def recover_bass(ref,target,intervals=None):
    rows=recover_edges(ref,target,intervals)
    exact=[q for q in rows if q["status"]=="exact"]
    if len(exact)<2:return rows
    sc,tc=bass(ref),bass(target);step=1102/rate
    for row in rows:
        if row["status"]!="unresolved":continue
        a,b=row["s"],row["e"];i,j=round(a/step),round(b/step)
        near=sorted(exact,key=lambda q:abs(q["s"]-a))[:3]
        offsets=[q["start"]-q["s"] for q in near]
        if max(offsets)-min(offsets)>.20 or abs(near[0]["s"]-a)>64:continue
        width=j-i
        if width<80 or j>len(sc):continue
        guess=round((a+float(np.median(offsets)))/step)
        # Separate discovery/holdout; avoid STFT overlap by guard bands.
        train=np.r_[np.arange(4,width//3-4),np.arange(width//2+4,2*width//3-4)]
        held=np.r_[np.arange(width//3+4,width//2-4),np.arange(2*width//3+4,width-4)]
        if len(train)<20 or len(held)<20:continue
        if len(tc)<width:continue
        q=sc[i+train]
        # Global rivals with same split, not just predicted clock neighborhood.
        vals=[]
        for p in range(len(tc)-width+1):
            vals.append(corr(q,tc[p+train]))
        p=int(np.argmax(vals));best=vals[p]
        rival=max((v for k,v in enumerate(vals) if abs(k-p)>=round(.75/step)),default=-1)
        heldscore=corr(sc[i+held],tc[p+held])
        if abs(p-guess)*step>.30 or best<.55 or heldscore<.55 or best-rival<.08:continue
        # Snap to exact-neighbor clock only when global bass discovery confirms it.
        u=a+float(np.median(offsets));v=b+float(np.median(offsets))
        if not 0<=u<v<=len(target)/rate:continue
        if any(q["start"] is not None and ((q["e"]<=a and q["end"]>u+.001) or (q["s"]>=b and q["start"]<v-.001) or (u<q["end"]-.001 and q["start"]<v-.001)) for q in rows if q is not row):continue
        row.update(status="bass_review",start=u,end=v,bassDiscovery=best,bassHoldout=heldscore,bassMargin=best-rival)
    return rows
