"""V214 causal harmonic feature clock candidate, standard-library only.
Input features must come from an authorized source and identical extractor.
No media access, no lyrics, no projection authority, no future target frames.
"""
import hashlib,json,math
from collections import deque

HOP=.25
FEATURE="chroma12-frame-v214-experimental"

def normalized(v):
    if not isinstance(v,(list,tuple)) or len(v)!=12 or any(type(x) not in (int,float) or not math.isfinite(x) or x<0 for x in v):
        raise ValueError("invalid feature")
    n=math.sqrt(sum(x*x for x in v))
    if n<1e-8:return None
    return tuple(x/n for x in v)

def load_reference(blob,expected_digest,recording,source_sha,annotation_sha):
    if len(blob)>2_000_000 or hashlib.sha256(blob).hexdigest()!=expected_digest:raise ValueError("cache digest")
    d=json.loads(blob)
    if (d["schema"],d["recording"],d["source_sha256"],d["annotation_sha256"],d["hop"])!=(FEATURE,recording,source_sha,annotation_sha,HOP):
        raise ValueError("cache binding")
    if not 32<=len(d["frames"])<=1320:raise ValueError("frame inventory")
    rows=[normalized(v) for v in d["frames"]]
    if any(v is None for v in rows):raise ValueError("unsupported silent reference frame")
    return rows

class CausalClock:
    def __init__(self,reference,session,target):
        self.ref=reference;self.session=session;self.target=target
        self.history=deque(maxlen=8);self.last=None
    def result(self,reason,**kw):
        return dict(reason=reason,projectionAuthority=False,**kw)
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
        if q is None:
            self.history.clear();return self.result("insufficient_evidence")
        # Per-frame dot products, no future frames and no raw target audio retained.
        dots=[]
        for shift in range(12):
            rotated=q[shift:]+q[:shift]
            dots.append([sum(a*b for a,b in zip(rotated,r)) for r in self.ref])
        self.history.append(dots)
        if len(self.history)<8:return self.result("warming")
        candidates=[]
        for shift in range(12):
            for rate in (.8,.9,1.,1.1,1.2):
                offsets=[round((7-i)*rate) for i in range(8)]
                for end in range(offsets[0],len(self.ref)):
                    score=sum(d[shift][end-off] for d,off in zip(self.history,offsets))/8
                    candidates.append((score,end,shift,rate))
        score,end,shift,rate=max(candidates)
        rival=max((s for s,j,k,r in candidates if k!=shift or abs(j-end)>=4),default=0.)
        if score<.90 or score-rival<.035:return self.result("ambiguous",score=score,margin=score-rival)
        return self.result("candidate",referenceSeconds=end*HOP,score=score,margin=score-rival,rotation=shift,rateHypothesis=rate)
