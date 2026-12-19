"""V231 experimental, review only. Untimed chord/occurrence grid -> target clock.
No player, media access, lyric persistence, or projection authority. Input chroma
must have authorized provenance. The caller supplies explicit chord/line association,
not pre-existing target lyric timestamps. Thresholds are laboratory hypotheses.
"""
from dataclasses import dataclass
from bisect import bisect_right
import math
import numpy as np
from v217_context_clock import ContextClock
from v214_causal_feature_clock import HOP

@dataclass(frozen=True)
class Binding:
    composition: str
    recording: str
    reference: str
    session: str
    revision: str
    def __post_init__(self):
        if any(not isinstance(x,str) or not x or len(x)>256 for x in
               (self.composition,self.recording,self.reference,self.session,self.revision)):
            raise ValueError("binding")
        if self.recording==self.reference: raise ValueError("separate recording/reference")

def features(x,maximum):
    a=np.asarray(x,dtype=np.float64)
    if a.ndim!=2 or a.shape[1]!=12 or not 1<=len(a)<=maximum or not np.isfinite(a).all() or (a<0).any():
        raise ValueError("features")
    n=np.linalg.norm(a,axis=1,keepdims=True)
    return np.divide(a,n,out=np.zeros_like(a),where=n>1e-8)

def path(sim,minimum,maximum,forbid=None):
    """Semi-Markov subsequence alignment; bounded dwell per chord, open intro/coda.
    Each chord contributes equally; score is mean similarity over its dwell.
    No implicit skipped chords or invented repeats. A competing path can be vetoed.
    """
    k,m=sim.shape
    prefix=np.pad(np.cumsum(sim,axis=1),((0,0),(1,0)))
    prior=np.zeros(m+1)
    back=np.full((k,m+1),-1,dtype=np.int16)
    for i in range(k):
        cur=np.full(m+1,-np.inf)
        for d in range(minimum,min(maximum,m)+1):
            starts=np.arange(m+1-d)
            q=(prefix[i,d:]-prefix[i,:-d])/d
            v=prior[:-d]+q
            v[q<.88]=-np.inf
            # Open start must follow an observed harmonic transition, or start
            # at the clip edge (which is not itself onset evidence). Do not
            # treat arbitrary suffixes of a sustained first chord as rivals.
            if i==0:
                inside=(starts>0)&(sim[0,np.maximum(starts-1,0)]>=.75)
                v[inside]=-np.inf
            if forbid and i==forbid[0]:
                v[np.abs(starts-forbid[1])<=forbid[2]]=-np.inf
            good=v>cur[d:]
            cur[d:][good]=v[good]
            back[i,d:][good]=starts[good]
        prior=cur
    end=int(np.argmax(prior))
    if not np.isfinite(prior[end]):return None
    score=float(prior[end]); bounds=[end]
    for i in range(k-1,-1,-1):
        end=int(back[i,end])
        if end<0:return None
        bounds.append(end)
    return score,tuple(reversed(bounds))

def draft(binding,chords,occurrences,target,minimum=2,maximum=16):
    """occurrences: [(stable occurrence ID, chord index)], no lyric times.
    Returns review-only target start times or abstentions. Bounds use HOP seconds.
    """
    if not isinstance(binding,Binding):raise ValueError("binding")
    if type(minimum)!=int or type(maximum)!=int or not 2<=minimum<=maximum<=32:raise ValueError("dwell")
    c,t=features(chords,64),features(target,1320)
    if len(c)<4 or np.any(np.linalg.norm(c,axis=1)<.99):raise ValueError("score")
    rows=tuple(occurrences)
    if not rows or len(rows)>64 or len({a for a,_ in rows})!=len(rows):raise ValueError("occurrences")
    if any(not isinstance(a,str) or not a or type(i)!=int or not 0<=i<len(c) for a,i in rows):raise ValueError("occurrences")
    if any(i>=j for (_,i),(_,j) in zip(rows,rows[1:])):raise ValueError("order")
    sims=[np.roll(c,k,axis=1)@t.T for k in range(12)]
    candidates=[(p[0],k,p[1]) for k,s in enumerate(sims) if (p:=path(s,minimum,maximum)) is not None]
    candidates.sort(reverse=True)
    def result(reason,items,anchors=()):
        return dict(binding=binding.__dict__.copy(),reason=reason,lines=items,anchors=anchors,
                    projectionAuthority=False,requiresReview=True)
    def missing(a,reason):return dict(id=a,start=None,status="abstain",reason=reason)
    if not candidates:return result("no_match",[missing(a,"no_match") for a,_ in rows])
    best,shift,bounds=candidates[0]
    if best/len(c)<.93:return result("weak",[missing(a,"weak") for a,_ in rows])
    def unique(i):
        if i==0 and bounds[0]==0:return False
        alt=path(sims[shift],minimum,maximum,(i,bounds[i],1))
        rivals=[v for v,k,p in candidates[1:] if abs(p[i]-bounds[i])>1 or k!=shift]
        if alt is not None:rivals.append(alt[0])
        return not rivals or best-max(rivals)>.12
    safe={i:unique(i) for i in range(len(c))}
    items=[dict(id=a,start=bounds[i]*HOP,status="review",evidence="estimated_from_structure")
           if safe[i] else missing(a,"ambiguous_path") for a,i in rows]
    # The chord index is structural, not a reference timestamp.
    anchors=tuple((i,bounds[i]*HOP) for i in range(len(c)) if safe[i])
    return result("candidate",items,anchors)

class OffsetShadow:
    """Consume a verified-in-process V217 candidate, no raw line-index guessing.
    Map must use the same reference clock as ContextClock (not chord indices).
    Offset is advisory only, never edits cues. Seek/pause/low evidence invalidate it.
    """
    def __init__(self,binding,clock_anchors,reference_features):
        if not isinstance(binding,Binding):raise ValueError("binding")
        self.binding=binding
        self.anchors=tuple((float(a),float(b)) for a,b in clock_anchors)
        if len(self.anchors)<2 or any(not math.isfinite(a+b) or min(a,b)<0 for a,b in self.anchors) or any(a>=c or b>=d for (a,b),(c,d) in zip(self.anchors,self.anchors[1:])):
            raise ValueError("anchors")
        ref=features(reference_features,1320)
        if len(ref)<32 or self.anchors[-1][0]>(len(ref)-1)*HOP:raise ValueError("reference clock")
        if np.count_nonzero(np.linalg.norm(ref,axis=1)>=.99)<32:raise ValueError("insufficient reference signal")
        self.clock=ContextClock(ref,binding.session,binding.recording,16)
        self.seq=-1;self.last=None;self.samples=[]
    def reset(self):
        self.clock.history.clear();self.clock.last=None;self.samples.clear();self.last=None
    def result(self,reason,offset=None):
        return dict(reason=reason,offset=offset,evidence="causally_adjusted" if offset is not None else None,
                    projectionAuthority=False,requiresReview=True)
    def step(self,binding,seq,position,state,feature):
        if binding!=self.binding:return self.result("identity")
        if type(seq)!=int or seq<=self.seq:return self.result("stale")
        oldseq=self.seq;self.seq=seq
        if type(position) not in (int,float) or not math.isfinite(position) or position<0 or state!="playing":
            self.reset();return self.result("inactive")
        if self.last is not None and (seq!=oldseq+1 or not .15<=position-self.last<=.40):
            self.reset()
        self.last=position
        r=self.clock.step(binding.session,binding.recording,position,state,feature)
        if r.get("reason")!="candidate" or r.get("score",0)<.90 or r.get("margin",0)<.035:
            self.samples.clear();return self.result(r.get("reason","no_candidate"))
        x=r["referenceSeconds"]
        j=bisect_right([a for a,_ in self.anchors],x)-1
        if not 0<=j<len(self.anchors)-1:
            self.samples.clear();return self.result("outside_anchors")
        a,b=self.anchors[j];c,d=self.anchors[j+1]
        if c-a>8:
            self.samples.clear();return self.result("anchor_gap")
        predicted=b+(d-b)*(x-a)/(c-a);residual=position-predicted
        if abs(residual)>1.5 or (self.samples and (x<=self.samples[-1][0] or abs(residual-self.samples[-1][1])>.3)):
            self.samples.clear();return self.result("discontinuity")
        self.samples.append((x,residual));self.samples=self.samples[-3:]
        if len(self.samples)<3:return self.result("confirming")
        return self.result("candidate",float(np.median([e for _,e in self.samples])))
