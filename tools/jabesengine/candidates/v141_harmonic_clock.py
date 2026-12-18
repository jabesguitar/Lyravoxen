"""V141 harmonic clock candidate: no lead required, no lyric or projection authority.
Bounded affine mapping on pitch-class features, central discovery and separate edge verification.
Does not resolve arbitrary rearrangement or repeated section identity.
"""
import math
import numpy as np
from scipy.signal import correlate
from v107_chroma import chroma
RATE=22050
STEP=(RATE//4)/RATE

def features(y):
    z=chroma(y)
    if len(z)<80 or np.mean(np.linalg.norm(z,axis=1)>.5)<.5:return None
    return z

def locate(q,z):
    n=len(q);left=n//5;right=n-left
    train=q[left:right];best=[]
    for scale in np.arange(.85,1.151,.01):
        width=round(len(train)*scale)
        if width>len(z):continue
        ix=np.minimum(np.round(np.arange(width)/scale).astype(int),len(train)-1)
        for key in range(12):
            a=np.roll(train[ix],key,axis=1)
            s=sum(correlate(z[:,i],a[:,i],mode="valid",method="fft") for i in range(12))/width
            # Reject offsets that cannot map the two held-out edges of the reference.
            j=np.arange(len(s));offset=j-left*scale
            mask=(offset>=-1)&(offset+(n-1)*scale<=len(z))
            if not mask.any():continue
            s=np.where(mask,s,-np.inf)
            j=int(np.argmax(s))
            best.append((float(s[j]),float(scale),key,float(j-left*scale)))
    if not best:return None
    best.sort(reverse=True)
    score,scale,key,offset=best[0]
    rival=max((x[0] for x in best[1:] if x[2]!=key or abs(x[3]-offset)>3 or abs((x[1]-scale)*(n-1)+x[3]-offset)>3),default=0.)
    # Independent regions outside the central search span.
    q=np.roll(q,key,axis=1);checks=[]
    for a,b in ((n//20,left),(right,n-n//20)):
        i=np.arange(a,b);j=np.rint(i*scale+offset).astype(int)
        if len(i)<8 or j.min()<0 or j.max()>=len(z):return None
        checks.append(float(np.mean(np.sum(q[i]*z[j],axis=1))))
    return dict(score=score,scale=scale,key=key,offset=offset,clockMargin=score-rival,edgeScores=checks)

class HarmonicClock:
    def __init__(self,references):
        if not 2<=len(references)<=12:raise ValueError("bounded catalogue")
        self.refs={k:features(v) for k,v in references.items()}
        if any(v is None for v in self.refs.values()):raise ValueError("invalid harmonic reference")
    def compare(self,target):
        empty=dict(candidate=False,automaticProjection=False,independentLyrics=False,route="unresolved_harmonic")
        z=features(target)
        if z is None:return dict(empty,route="silence_or_insufficient_tonal_signal")
        ranked=sorted(((k,h) for k,q in self.refs.items() if (h:=locate(q,z)) is not None),key=lambda v:v[1]["score"],reverse=True)
        if len(ranked)<2:return empty
        k,h=ranked[0];margin=h["score"]-ranked[1][1]["score"]
        evidence=dict(h,compositionMargin=margin)
        if h["score"]<.88 or margin<.07 or min(h["edgeScores"])<.82 or h["clockMargin"]<.012:
            return dict(empty,evidence=evidence)
        n=len(self.refs[k]);source=[i*STEP for i in (n*.1,n*.3,n*.5,n*.7,n*.9)]
        mapped=[s*h["scale"]+h["offset"]*STEP for s in source]
        if min(mapped)<0 or max(mapped)>=len(z)*STEP:return empty
        return dict(empty,candidate=True,winner=k,route="harmonic_clock_review",evidence=evidence,clock=dict(source=source,mapped=mapped))
