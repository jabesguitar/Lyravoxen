"""V73 FastSync incremental review stream, original sample clock.
Progress means evaluated work, not approved lyrics. No projection authorization."""
import copy,time,json,math
import numpy as np
from v72_fastsync import FastSync,digest,RATE
from shared_backing_matcher import prepare,SharedBackingMatcher
from long_card_match import match_card
from v59_occurrence_core import recover_edges

def stream(engine,target,generation,annotations,hint=""):
    if not isinstance(generation,str) or not generation or len(generation)>128:raise ValueError("generation")
    x=np.array(target,dtype=np.float32,copy=True);x.setflags(write=False)
    if x.ndim!=1 or not np.isfinite(x).all() or not 54*RATE<=len(x)<=330*RATE:raise ValueError("target PCM")
    h=digest(x);t=time.perf_counter();seq=0
    def event(stage,**kw):
        nonlocal seq
        seq+=1
        return dict(schema="fastsync-review-v73",generation=generation,targetSha256=h,sequence=seq,stage=stage,elapsedSeconds=time.perf_counter()-t,automaticProjection=False,**kw)
    yield event("identifying",processed=0,total=None,proposed=0)
    s=engine.select(x,hint)
    if not s.get("candidate"):
        yield event("needs_review",reason=s["route"],processed=0,total=0,proposed=0)
        return
    k=s["winner"];ref=engine.refs[k];refhash=digest(ref)
    cards=annotations[k]
    if not 1<=len(cards)<=256:raise ValueError("annotation count")
    ids=set();previous=0.
    for c in cards:
        i,a,b=c["id"],float(c["start"]),float(c["end"])
        if not isinstance(i,str) or not i or i in ids or not math.isfinite(a+b) or not previous<=a<b<=len(ref)/RATE:raise ValueError("annotation order or identity")
        ids.add(i);previous=b
    annotation_hash=__import__("hashlib").sha256(json.dumps(cards,sort_keys=True,separators=(",",":"),allow_nan=False).encode()).hexdigest()
    binding=dict(referenceId=k,referenceSha256=refhash,annotationSha256=annotation_hash)
    yield event("identity_candidate",**binding,processed=0,total=len(cards),proposed=0,route=s["route"])
    prepared=prepare(ref,RATE);matcher=SharedBackingMatcher(prepare(x,RATE))
    rows=[];end=-1.
    for i,c in enumerate(cards):
        a,b=float(c["start"]),float(c["end"])
        hit=match_card(matcher,prepared,a,b)
        q=dict(line_id=c["id"],reference_start=a,reference_end=b,status="unresolved",needs_review=True)
        if hit and 0<=hit["start"]<hit["end"]<=len(x)/RATE and hit["start"]>=end-.001:
            u,v=hit["start"],hit["end"];end=v
            q.update(status="exact_candidate",start=u,end=v,display_at=max(0,u-1))
        rows.append(q)
        # Immutable snapshot, early review only. No cue can be published from this event.
        yield event("acoustic_scan",**binding,processed=i+1,total=len(cards),proposed=sum("start" in z for z in rows),row=copy.deepcopy(q))
    # Fill remaining gaps only after checking all earlier candidates. Never overwrite exact proposals.
    spans=[(float(c["start"]),float(c["end"])) for c in cards]
    context=recover_edges(ref,x,spans)
    fixed=[dict(z) for z in rows if "start" in z];pending=[]
    for q,p in zip(rows,context):
        if "start" in q or p["start"] is None:continue
        u,v=p["start"],p["end"]
        if not 0<=u<v<=len(x)/RATE:continue
        if any((z["reference_end"]<=q["reference_start"] and z["end"]>u+.001) or (z["reference_start"]>=q["reference_end"] and z["start"]<v-.001) or (u<z["end"]-.001 and z["start"]<v-.001) for z in fixed):continue
        pending.append(dict(q,status=p["status"],start=u,end=v,display_at=max(0,u-1)))
    # Reject both competing proposals using an immutable snapshot.
    for q in pending:
        if any(p is not q and ((p["reference_end"]<=q["reference_start"] and p["end"]>q["start"]+.001) or (p["reference_start"]>=q["reference_end"] and p["start"]<q["end"]-.001) or (q["start"]<p["end"]-.001 and p["start"]<q["end"]-.001)) for p in pending):continue
        rows[next(i for i,z in enumerate(rows) if z["line_id"]==q["line_id"])]=q
    prefix=0
    for q in rows:
        if "start" not in q:break
        prefix+=1
    yield event("audit_finished",**binding,processed=len(cards),total=len(cards),proposed=sum("start" in z for z in rows),contiguousReviewPrefix=prefix,rows=copy.deepcopy(rows),independentLyrics=False)
class ReceiptGate:
    """Consumer guard: discard stale events after track change, never authorizes output."""
    def __init__(self,generation,target_hash):
        self.generation=generation;self.target_hash=target_hash;self.sequence=0;self.closed=False
    def accept(self,e):
        if self.closed or e.get("schema")!="fastsync-review-v73" or e.get("generation")!=self.generation or e.get("targetSha256")!=self.target_hash or e.get("automaticProjection") is not False:return False
        if type(e.get("sequence")) is not int or e.get("sequence")!=self.sequence+1:return False
        self.sequence=e["sequence"]
        if e.get("stage") in ("audit_finished","needs_review"):self.closed=True
        return True
