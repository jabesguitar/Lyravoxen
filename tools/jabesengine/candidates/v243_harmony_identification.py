"""V243: contrastive harmonic candidate retrieval, independent of lead melody.
Input: bounded chroma and bass features on a shared sampling grid.
No text, timing authority, audio extraction or projection. Scores are heuristic.
"""
import numpy as np
from dataclasses import dataclass
@dataclass(frozen=True)
class Candidate:
    composition:str
    source:str
    features:object
def normalize(x):
    x=np.asarray(x,dtype=np.float64)
    if x.ndim!=3 or x.shape[1:]!=(2,12) or not 16<=len(x)<=1320 or not np.isfinite(x).all() or (x<0).any():raise ValueError("features")
    n=np.linalg.norm(x,axis=2,keepdims=True)
    return np.divide(x,n,out=np.zeros_like(x),where=n>1e-8)
def best_match(q,r):
    # Fixed sampling grid; allow modest uniform tempo differences and open start.
    n=len(q)
    active=np.linalg.norm(q[:,0],axis=1)>.5
    if active.sum()<.8*n:return None
    bass_active=active&(np.linalg.norm(q[:,1],axis=1)>.5)
    support=int(active.sum())
    from scipy.signal import correlate
    best=None
    for rate in (.8,.9,1.,1.1,1.2):
        length=round(len(r)*rate)
        if length<n:continue
        ref=r[np.minimum((np.arange(length)/rate).astype(int),len(r)-1)]
        # Circular rotation evaluates all possible keys, independently of the melody.
        for shift in range(12):
            a=np.roll(ref,shift,axis=2)
            harmony=sum(correlate(a[:,0,k],q[:,0,k],mode="valid",method="fft") for k in range(12))/support
            bass=sum(correlate(a[:,1,k],q[:,1,k],mode="valid",method="fft") for k in range(12))/max(1,bass_active.sum())
            weight=.30 if bass_active.sum()>=.8*support else 0.
            score=(1-weight)*harmony+weight*bass
            i=int(np.argmax(score));row=(float(score[i]),float(harmony[i]),float(bass[i]),shift,rate,i)
            if best is None or row[0]>best[0]:best=row
    return best
def rank(query,candidates):
    q=normalize(query)
    if len(candidates)>40 or len(candidates)<2:raise ValueError("catalogue inventory")
    if any(not isinstance(c,Candidate) or not c.composition or not c.source for c in candidates):raise ValueError("identity")
    distinct=len({c.composition for c in candidates})
    active=np.linalg.norm(q[:,0],axis=1)>.5
    changes=np.sum(np.sum(q[1:,0]*q[:-1,0],axis=1)<.8)
    def result(reason,rows=(),candidate=None,margin=None):
        return dict(reason=reason,composition_candidate=candidate,ranked=list(rows),margin=margin,projection_authority=False,plan=None)
    if distinct<2:return result("no_competing_composition")
    if active.sum()<.8*len(q) or changes<4:return result("insufficient_harmonic_information")
    # Each composition gets its strongest arrangement, not a vote per duplicate.
    by={}
    for c in candidates:
        z=best_match(q,normalize(c.features))
        if z is None:continue
        row=dict(composition=c.composition,source=c.source,score=z[0],harmony=z[1],bass=z[2],rotation=z[3],rate=z[4],start_frame=z[5])
        if c.composition not in by or row["score"]>by[c.composition]["score"]:by[c.composition]=row
    rows=sorted(by.values(),key=lambda x:x["score"],reverse=True)
    if len(rows)<2:return result("insufficient_competitors",rows)
    top,second=rows[:2];margin=top["score"]-second["score"]
    if top["score"]<.76 or top["harmony"]<.70 or margin<.055:return result("ambiguous_or_weak",rows,margin=margin)
    return result("candidate_only",rows,top["composition"],margin)
