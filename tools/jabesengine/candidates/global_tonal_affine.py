"""Global tonal key/tempo hypothesis; independent held-out regions must agree.
No lyric timing or projection authority. Development on V35/36, fresh
opposite-transposition control in V37. Assumes approximately affine clock.
"""
import numpy as np
from scipy import signal
def match_sequence(reference,target):
    for a in (reference,target):
        if a.ndim!=2 or a.shape[0]!=12 or not np.isfinite(a).all() or a.shape[1]>3100:raise ValueError("features")
    result=dict(candidate=False,reason="insufficient_audio",windows=[],automaticProjection=False)
    if min(reference.shape[1],target.shape[1])<1450 or not np.any(target):return result
    # Discovery from 10–20, 55–65 and 105–115 seconds only.
    # Verify other disjoint windows later; target starts unknown.
    discover=[100,550,1050];width=100
    verify=[250,480,740,1000,1260];vwidth=80
    # Include both small and large uniform tempo changes; bounded CPU cost.
    scales=np.arange(.85,1.201,.005)
    candidates=[]
    # For each scale, use one correlation across all discovery regions.
    for scale in scales:
        n=int(round(1150*scale))
        if n>target.shape[1]:continue
        q=np.zeros((12,n),np.float32)
        ix=np.minimum((np.arange(n)/scale).astype(int),reference.shape[1]-1)
        mask=np.zeros(n,bool)
        for start in discover:mask|=(ix>=start)&(ix<start+width)
        q[:,mask]=reference[:,ix[mask]]
        active=int(mask.sum())
        if active<180:continue
        for shift in range(12):
            rolled=np.roll(q,shift,axis=0)
            score=sum(signal.correlate(target[k],rolled[k],mode="valid",method="fft") for k in range(12))/active
            i=int(np.argmax(score))
            candidates.append((float(score[i]),shift,float(scale),i))
            # Include different occurrence hypothesis for ambiguity.
            other=score.copy();other[max(0,i-20):min(len(other),i+21)]=-np.inf
            if np.isfinite(other).any():
                j=int(np.argmax(other));candidates.append((float(score[j]),shift,float(scale),j))
    if not candidates:return result
    candidates.sort(reverse=True);best=candidates[0];score,key,scale,offset=best
    others=[r for r in candidates[1:] if r[1]!=key or abs(r[3]-offset)>20]
    margin=score-max((r[0] for r in others),default=0.)
    summary=dict(result,reason="global_hypothesis_unconfirmed",discoveryScore=score,margin=margin,shift=key,timeScale=scale,offsetSeconds=offset*.1)
    # Frozen strong similarity threshold, independent of expected transform.
    if score<.975 or margin<.01:return summary
    windows=[]
    for start in verify:
        n=round(vwidth*scale)
        idx=np.minimum(start+(np.arange(n)/scale).astype(int),reference.shape[1]-1)
        q=np.roll(reference[:,idx],key,axis=0)
        p=round(offset+start*scale)
        options=[]
        for j in range(max(0,p-3),min(target.shape[1]-n,p+3)+1):
            score2=float(np.sum(q*target[:,j:j+n])/n);options.append((score2,j))
        if options:
            s,j=max(options);windows.append(dict(reference=start,score=s,target=j,residualSeconds=abs(j-p)*.1))
    accepted=[w for w in windows if w["score"]>=.975]
    return dict(summary,candidate=len(accepted)>=4,reason="diagnostic_affine_only" if len(accepted)>=4 else "heldout_unconfirmed",windows=windows,acceptedWindows=len(accepted),maxFitResidualSeconds=max((w["residualSeconds"] for w in accepted),default=None))
