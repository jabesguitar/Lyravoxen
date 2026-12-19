"""V232 joins independent structural drafts through common chord occurrences.
Offline preparation may inspect full authorized reference/target caches; live
tracking consumes only successive frames. No UI or projection authority.
"""
import hashlib,json,re,math
from dataclasses import dataclass
import numpy as np
from v216_causal_audio_cache import open_cache
from v231_untimed_structural_clock import Binding, draft, OffsetShadow, HOP

def sha(b):return hashlib.sha256(b).hexdigest()
def canonical(v):return json.dumps(v,sort_keys=True,separators=(",",":"),allow_nan=False).encode()
def grid_digest(chords,occurrences):
    return sha(canonical({"chords":np.asarray(chords).tolist(),"occurrences":list(occurrences),"hop":HOP}))
@dataclass(frozen=True)
class Cache:
    blob:bytes
    digest:str
    source:str
    def open(self,recording):
        if not all(isinstance(x,str) and re.fullmatch("[a-f0-9]{64}",x) for x in (self.digest,self.source)):
            raise ValueError("digest format")
        return open_cache(self.blob,self.digest,recording,self.source)

@dataclass(frozen=True)
class Prepared:
    binding:Binding
    grid:str
    reference_sha:str
    target_sha:str
    reference_cache:str
    target_cache:str
    anchors:tuple
    lines:tuple
    reference:tuple
    target_duration:float
    @property
    def receipt(self):
        return sha(canonical(dict(binding=self.binding.__dict__,grid=self.grid,
            reference=self.reference_sha,target=self.target_sha,referenceCache=self.reference_cache,
            targetCache=self.target_cache,anchors=self.anchors,lines=self.lines,
            duration=self.target_duration,authority=False)))

def prepare(binding,chords,occurrences,expected_grid,reference,target):
    if not isinstance(binding,Binding):raise ValueError("binding")
    occ=tuple(occurrences)
    if grid_digest(chords,occ)!=expected_grid:raise ValueError("grid binding")
    if reference.source==target.source or reference.digest==target.digest:raise ValueError("same recording")
    rf=reference.open(binding.reference);tf=target.open(binding.recording)
    # Independent match to the *same* score, not transferring raw vocal times.
    # The temporary binding identifies the score, never the other recording.
    score_id="score:"+expected_grid
    rb=Binding(binding.composition,binding.reference,score_id,binding.session,binding.revision)
    tb=Binding(binding.composition,binding.recording,score_id,binding.session,binding.revision)
    a=draft(rb,chords,occ,rf);z=draft(tb,chords,occ,tf)
    ar=dict(a["anchors"]);az=dict(z["anchors"])
    # No interpolation across an unobserved chord. Choose longest contiguous
    # common run; ties abstain. Preserve the structural line draft separately.
    runs=[]
    for i in sorted(ar.keys()&az.keys()):
        if not runs or i!=runs[-1][-1]+1:runs.append([])
        runs[-1].append(i)
    runs.sort(key=len,reverse=True)
    run=runs[0] if runs and len(runs[0])>=2 and (len(runs)==1 or len(runs[0])>len(runs[1])) else []
    anchors=tuple((ar[i],az[i]) for i in run)
    lines=tuple((row["id"],row["start"]) for row in z["lines"])
    return Prepared(binding,expected_grid,reference.source,target.source,reference.digest,target.digest,anchors,lines,
                    tuple(tuple(float(v) for v in f) for f in rf),len(tf)*HOP)

class LiveReview:
    def __init__(self,prepared,expected_receipt):
        if prepared.receipt!=expected_receipt:raise ValueError("receipt")
        self.p=prepared
        # Same existing V217 and V231 calibrator. V216 silence contributes zero.
        self.shadow=OffsetShadow(prepared.binding,prepared.anchors,prepared.reference) if len(prepared.anchors)>=2 else None
    def step(self,binding,source,sequence,position,state,feature):
        def result(reason,offset=None,lines=()):
            return dict(reason=reason,offset=offset,lines=lines,receipt=self.p.receipt,
                        projectionAuthority=False,requiresReview=True)
        if binding!=self.p.binding or source!=self.p.target_sha:return result("identity")
        if type(position) not in (float,int) or not math.isfinite(position) or not 0<=position<self.p.target_duration:
            if self.shadow:self.shadow.reset()
            return result("clock_bounds")
        if self.shadow is None:return result("no_common_anchors")
        z=self.shadow.step(binding,sequence,position,state,feature)
        offset=z["offset"]
        if offset is None:return result(z["reason"])
        # Bounded local advisory only: never shift past lines or extrapolate.
        lo,hi=self.p.anchors[0][1],self.p.anchors[-1][1]
        lines=tuple((i,round(t+offset,4)) for i,t in self.p.lines if t is not None
                    and lo<=t<=hi and lo<=t+offset<=hi and position<=t+offset<=position+2
                    and t+offset<self.p.target_duration)
        return result("candidate",offset,lines)
