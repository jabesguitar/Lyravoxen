"""Independent harmonic affine fallback. Diagnostic only, no lyric authority."""
import time
import numpy as np
from scipy.signal import correlate
from cover_alignment_engine import extract
from hybrid_arrangement_engine import HybridArrangementEngine
STEP=.1
def harmonic(y):
    v=extract(y)
    if v is None:return None
    c=v[1][:,::5]
    return c
def locate(q,z):
    # Use central 80% for discovery; verify five disjoint windows separately.
    n=q.shape[1]; left=int(n*.1);right=int(n*.9)
    train=q[:,left:right]; rows=[]
    for scale in np.arange(.80,1.201,.01):
        width=round(train.shape[1]*scale)
        if width>z.shape[1]:continue
        ix=np.minimum(np.round(np.arange(width)/scale).astype(int),train.shape[1]-1)
        for shift in range(12):
            a=np.roll(train[:,ix],shift,axis=0)
            score=sum(correlate(z[i],a[i],mode="valid",method="fft") for i in range(12))/width
            j=int(np.argmax(score));rows.append((float(score[j]),float(scale),shift,j-left*scale))
    if not rows:return None
    rows.sort(reverse=True); best=rows[0]
    # Reject distinct timing or key hypotheses with nearly equal evidence.
    score,scale,shift,offset=best
    rival=max((x[0] for x in rows[1:] if x[2]!=shift or abs(x[3]-offset)>5 or abs((x[1]-scale)*n+x[3]-offset)>5),default=0.)
    return dict(score=score,scale=scale,shift=shift,offset=offset,clockMargin=score-rival)
class HarmonyFallback:
    def __init__(self,references):
        self.base=HybridArrangementEngine(references)
        self.references=references
        self.features=None
    def compare(self,target):
        t=time.perf_counter();r=self.base.compare(target)
        if r["candidate"] or r["route"] in ("silence","ambiguous_shared_backing"):return r
        if self.features is None:self.features={k:harmonic(y) for k,y in self.references.items()}
        z=harmonic(target)
        if z is None:return r
        ranked=[(k,locate(q,z)) for k,q in self.features.items() if q is not None]
        ranked=sorted([(k,h) for k,h in ranked if h is not None],key=lambda x:x[1]["score"],reverse=True)
        if len(ranked)<2:return r
        k,h=ranked[0];margin=h["score"]-ranked[1][1]["score"]
        # Validate clock at five separated regions, including edges outside discovery.
        q=np.roll(self.features[k],h["shift"],axis=0)
        checks=[]
        for frac in (.04,.25,.5,.75,.96):
            center=int(frac*q.shape[1]);ix=np.arange(max(0,center-10),min(q.shape[1],center+10))
            dest=np.round(ix*h["scale"]+h["offset"]).astype(int)
            if len(ix)<10 or min(dest)<0 or max(dest)>=z.shape[1]:return r
            checks.append(float(np.mean(np.sum(q[:,ix]*z[:,dest],axis=0))))
        evidence=dict(score=h["score"],compositionMargin=margin,clockMargin=h["clockMargin"],windowScores=checks)
        if h["score"]<.95 or margin<.08 or h["clockMargin"]<.012 or min(checks)<.90:return dict(r,harmonyFallback=evidence)
        times=[25.,48.,74.,100.,126.]
        mapped=[u*h["scale"]+h["offset"]*STEP for u in times]
        if min(mapped)<0 or max(mapped)>=z.shape[1]*STEP:return r
        return dict(r,candidate=True,winner=k,route="harmonic_affine_candidate",clock=dict(source=times,mapped=mapped),harmonyFallback=evidence,seconds=time.perf_counter()-t,automaticProjection=False)
