"""FastSync V72: bounded offline shortlist, original audio clock, review-only.
No platform fetching, playback manipulation or automatic lyric promotion."""
import copy,hashlib,time,re
import numpy as np
from shared_backing_matcher import prepare,SharedBackingMatcher
from v61_short_recovery import recover_short
RATE=22050
def digest(y):
    return hashlib.sha256(np.ascontiguousarray(y,dtype="<f4").tobytes()).hexdigest()
def tokens(s):return set(re.findall(r"\w+",str(s).lower()))
class FastSync:
    def __init__(self,references,metadata=None):
        if not 2<=len(references)<=12:raise ValueError("bounded catalogue")
        self.refs={k:np.array(v,dtype=np.float32,copy=True) for k,v in references.items()}
        for v in self.refs.values():v.setflags(write=False)
        for v in self.refs.values():
            if v.ndim!=1 or not 54*RATE<=len(v)<=300*RATE or not np.isfinite(v).all() or not np.any(v):raise ValueError("invalid reference")
        self.prepared={k:prepare(v,RATE) for k,v in self.refs.items()}
        self.metadata=metadata or {};self.fallback=None;self.cache={};self.timeline_cache={}
    def select(self,target,hint=""):
        t=time.perf_counter();y=np.asarray(target,dtype=np.float32)
        if y.ndim!=1 or not 54*RATE<=len(y)<=330*RATE or not np.isfinite(y).all():raise ValueError("invalid target")
        key=digest(y)
        if key in self.cache:
            return dict(copy.deepcopy(self.cache[key]),cacheHit=True,seconds=time.perf_counter()-t)
        if not np.any(y):
            return dict(candidate=False,route="silence",targetSha256=key,automaticProjection=False,seconds=time.perf_counter()-t,cacheHit=False)
        # Metadata and duration prioritize search order only; all candidates compete.
        ordered=sorted(self.refs,key=lambda k:(-len(tokens(hint)&tokens(self.metadata.get(k,""))),abs(len(self.refs[k])-len(y)),k))
        m=SharedBackingMatcher(prepare(y,RATE))
        results={}
        for k in ordered:
            q=self.prepared[k];duration=len(q)/m.rate
            starts=np.linspace(.5,duration-6.5,8)
            hits=[h for s in starts if (h:=m.match(q,float(s))) is not None]
            offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
            spread=max(offsets)-min(offsets) if offsets else None
            ordered_hits=all(a["playbackEnd"]<=b["playbackStart"]+.025 for a,b in zip(hits,hits[1:]))
            results[k]=dict(matches=len(hits),spread=spread,coherent=len(hits)>=6 and spread<=.025 and ordered_hits,anchors=hits)
        winners=[k for k,v in results.items() if v["coherent"]]
        if len(winners)>1:
            result=dict(candidate=False,route="ambiguous_full_track")
        elif len(winners)==1 and all(v["matches"]<2 for k,v in results.items() if k!=winners[0]):
            result=dict(candidate=True,winner=winners[0],route="shared_full_track",anchors=results[winners[0]]["anchors"])
        else:
            # Existing qualified cover/harmony route remains available; no metadata-based exclusion.
            try:
                from harmony_affine_fallback import HarmonyFallback
                if self.fallback is None:self.fallback=HarmonyFallback(self.refs)
                result=self.fallback.compare(y)
            except (ImportError,OSError):
                # Optional cover stack absent: do not weaken identity gates.
                result=dict(candidate=False,route="cover_runtime_unavailable")
        result.update(targetSha256=key,probeCounts={k:v["matches"] for k,v in results.items()},candidateOrder=ordered,automaticProjection=False,cacheHit=False,seconds=time.perf_counter()-t)
        self.cache[key]=copy.deepcopy(result)
        return result
    def seed_verified_receipt(self,reference_id,target,rows):
        # Caller must verify the persisted recording hashes and receipt digest.
        # In-memory candidate only, not a production trust signature.
        if reference_id not in self.refs:raise ValueError("reference identity")
        self.timeline_cache[(reference_id,digest(target))]=copy.deepcopy(rows)
    def timeline(self,target,selection):
        t=time.perf_counter()
        if not selection.get("candidate") or selection.get("winner") not in self.refs:
            return dict(rows=[],candidate=False,automaticProjection=False,seconds=time.perf_counter()-t)
        target=np.asarray(target,dtype=np.float32)
        if target.ndim!=1 or not 54*RATE<=len(target)<=330*RATE or not np.isfinite(target).all():raise ValueError("invalid target")
        k=selection["winner"];target_hash=digest(target)
        confirmed=self.cache.get(target_hash)
        if (selection.get("targetSha256")!=target_hash or selection.get("automaticProjection") is not False
            or not confirmed or confirmed.get("candidate") is not True or confirmed.get("winner")!=k):
            return dict(rows=[],candidate=False,reason="stale_or_unverified_selection",automaticProjection=False,seconds=time.perf_counter()-t)
        key=(k,target_hash);hit=key in self.timeline_cache
        if not hit:self.timeline_cache[key]=recover_short(self.refs[k],target)
        rows=copy.deepcopy(self.timeline_cache[key])
        return dict(rows=rows,covered=sum(q["start"] is not None for q in rows),total=len(rows),cacheHit=hit,seconds=time.perf_counter()-t,automaticProjection=False,independentLyrics=False)
