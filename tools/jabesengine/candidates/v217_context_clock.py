"""V217 vectorized causal context comparator, no media or projection access.
Same V215 score/margin gates. Compare 8-frame parity and 16-frame evidence.
"""
import math
from collections import deque
import numpy as np
from v214_causal_feature_clock import normalized,HOP

class ContextClock:
    def __init__(self,reference,session,target,window=8):
        if window not in (8,16):raise ValueError("window")
        self.ref=np.asarray(reference,dtype=np.float64)
        if self.ref.ndim!=2 or self.ref.shape[1]!=12 or not 32<=len(self.ref)<=1320 or not np.isfinite(self.ref).all():raise ValueError("reference")
        self.session=session;self.target=target;self.window=window
        self.history=deque(maxlen=window);self.last=None
        hypotheses={}
        for rate in (.8,.9,1.,1.1,1.2):
            for phase in (0.,.1,.2,.3,.4,.5,.6,.7,.8,.9):
                ix=[math.floor(i*rate+phase+1e-9) for i in range(window)]
                offsets=tuple(ix[-1]-i for i in ix)
                hypotheses.setdefault(offsets,rate)
        self.patterns=np.array(list(hypotheses),dtype=np.intp)
        self.rates=list(hypotheses.values())
        ends=np.arange(len(self.ref),dtype=np.intp)
        indices=ends[None,None,:]-self.patterns[:,:,None]
        self.valid=indices[:,0,:]>=0
        self.indices=np.maximum(indices,0)
    def result(self,reason,**kw):return dict(reason=reason,projectionAuthority=False,**kw)
    def step(self,session,target,position,state,feature):
        if session!=self.session or target!=self.target:return self.result("identity")
        if type(position) not in (int,float) or not math.isfinite(position) or position<0:
            self.history.clear();self.last=None;return self.result("invalid_clock")
        if state!="playing":
            self.history.clear();self.last=None;return self.result("not_playing")
        if self.last is not None and not .15<=position-self.last<=.4:self.history.clear()
        self.last=position
        try:q=normalized(feature)
        except ValueError:self.history.clear();return self.result("invalid_feature")
        if q is None:self.history.clear();return self.result("insufficient_evidence")
        v=np.asarray(q)
        self.history.append(np.stack([self.ref@np.roll(v,-k) for k in range(12)]))
        if len(self.history)<self.window:return self.result("warming")
        h=np.stack(self.history)
        # Gather frame-specific historical scores at each candidate endpoint.
        scores=np.zeros((12,len(self.patterns),len(self.ref)),dtype=np.float64)
        for i in range(self.window):scores+=h[i][:,self.indices[:,i,:]]
        scores/=self.window
        scores=np.where(self.valid[None,:,:],scores,-np.inf)
        k,p,end=np.unravel_index(np.argmax(scores),scores.shape)
        score=float(scores[k,p,end])
        # Rival must differ by rotation or >=1 second, exactly as V215.
        other=scores.copy()
        other[k,:,max(0,end-3):end+4]=-np.inf
        rival=float(np.max(other))
        if score<.90 or score-rival<.035:return self.result("ambiguous",score=score,margin=score-rival)
        return self.result("candidate",referenceSeconds=float(end*HOP),score=score,margin=score-rival,rotation=int(k),rateHypothesis=self.rates[p])
