"""Short split-window acoustic recovery. Full interval support, not interpolation."""
import numpy as np
from scipy.fft import rfft, irfft, next_fast_len
from v59_occurrence_core import recover_edges,rate
from shared_backing_matcher import prepare
class ShortBackingMatcher:
    rate=4410
    def __init__(self, target):
        self.target=np.asarray(target,dtype=np.float64)
        self.n=2*self.rate
        if not self.n<=len(target)<=600*self.rate or not np.isfinite(self.target).all():
            raise ValueError("invalid target")
        self.size=next_fast_len(len(target)+self.n-1)
        self.spectrum=rfft(self.target,self.size)
        p=np.r_[0.,np.cumsum(self.target**2)]
        self.norm=np.sqrt(np.maximum(0,p[self.n:]-p[:-self.n]))
    def scores(self, query):
        q=np.asarray(query,dtype=np.float64)
        if len(q)!=self.n or not np.isfinite(q).all() or np.linalg.norm(q)<1e-8:
            return None
        raw=irfft(self.spectrum*rfft(q[::-1],self.size),self.size)[self.n-1:len(self.target)]
        den=self.norm*np.linalg.norm(q)
        return np.divide(raw,den,out=np.zeros_like(raw),where=den>1e-8)
    def match(self, reference, start_seconds):
        a=round(start_seconds*self.rate); n=self.n
        # A 3 second discovery window and a distinct 3 second verification window.
        q=reference[a:a+n]; held=reference[a+n:a+2*n]
        if len(q)!=n or len(held)!=n:return None
        score=self.scores(q)
        if score is None:return None
        index=int(np.argmax(score)); best=float(score[index])
        if index+2*n>len(self.target):return None
        exclusion=self.rate//2
        rival=max(float(np.max(score[:max(0,index-exclusion)],initial=-1)),
                  float(np.max(score[index+exclusion:],initial=-1)))
        segment=self.target[index+n:index+2*n]
        norm=np.linalg.norm(held)*np.linalg.norm(segment)
        verify=float(np.dot(held,segment)/norm) if norm>1e-8 else 0.
        # Frozen gates, never derived from expected offset.
        if best<.32 or best-rival<.08 or verify<.32:return None
        return {"referenceStart":a/self.rate,"referenceEnd":(a+2*n)/self.rate,
                "playbackStart":index/self.rate,"playbackEnd":(index+2*n)/self.rate,
                "discovery":best,"margin":best-rival,"heldout":verify}

def recover_short(ref,target):
    rows=recover_edges(ref,target)
    x,y=prepare(ref,rate),prepare(target,rate)
    matcher=ShortBackingMatcher(y)
    for row in rows:
        if row["status"]!="unresolved":continue
        a,b=row["s"],row["e"]
        if b-a<4 or b>len(x)/matcher.rate:continue
        starts=np.linspace(a,b-4,max(2,int(np.ceil((b-a-4)/2))+1))
        hits=[matcher.match(x,float(s)) for s in starts]
        if not all(hits):continue
        offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
        if max(offsets)-min(offsets)>2/matcher.rate:continue
        u=a+float(np.median(offsets));v=b+float(np.median(offsets))
        if not 0<=u<v<=len(y)/matcher.rate:continue
        if any(q["start"] is not None and ((q["e"]<=a and q["end"]>u+.001) or (q["s"]>=b and q["start"]<v-.001) or (u<q["end"]-.001 and q["start"]<v-.001)) for q in rows if q is not row):continue
        row.update(status="short_review",start=u,end=v,discovery=min(h["discovery"] for h in hits),heldout=min(h["heldout"] for h in hits),margin=min(h["margin"] for h in hits))
    return rows
