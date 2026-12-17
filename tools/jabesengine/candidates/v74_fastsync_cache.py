"""V74 immutable acoustic cache preview. Not a lyric approval or projection authority."""
import hashlib,json,math,copy,re,time
def sha(b):return hashlib.sha256(b).hexdigest()
def require_hash(s):
    if not isinstance(s,str) or not re.fullmatch("[0-9a-f]{64}",s):raise ValueError("SHA-256")
def load_verified_receipt(blob,expected_digest,source_bytes,target_bytes,source_duration,target_duration):
    require_hash(expected_digest)
    if len(blob)>2_000_000 or sha(blob)!=expected_digest:raise ValueError("receipt digest")
    if not 0<source_duration<=330 or not 0<target_duration<=330:raise ValueError("duration")
    doc=json.loads(blob)
    if doc["summary"]["tested"]!=3 or doc["summary"]["prior"]!=55 or doc["summary"]["total"]!=64 or doc["summary"]["new"]!=0:raise ValueError("unexpected V70 receipt")
    h1,h2=sha(source_bytes),sha(target_bytes)
    found=[q for q in doc["rows"] if q["status"]=="tested" and q["sourceHash"]==h1 and q["targetHash"]==h2]
    if len(found)!=1:raise ValueError("recording binding")
    pair=found[0];rows=pair["rows"]
    if len(rows)!=pair["total"] or not 1<=len(rows)<=256:raise ValueError("inventory")
    out=[];prev_ref=0.;prev_target=0.
    for i,q in enumerate(rows):
        a,b=float(q["s"]),float(q["e"])
        if not math.isfinite(a+b) or not prev_ref<=a<b<=source_duration+.001:raise ValueError("reference clock")
        prev_ref=b
        row=dict(id=f"fixture-{i}",reference_start=a,reference_end=b,status=q["status"],needs_review=True)
        if q["status"]=="unresolved":
            if q["start"] is not None or q["end"] is not None:raise ValueError("unresolved timing")
        else:
            if q["status"] not in {"exact","context_review","edge_review","neural_review"}:raise ValueError("unknown status")
            u,v=float(q["start"]),float(q["end"])
            if not math.isfinite(u+v) or not 0<=u<v<=target_duration+.001 or u<prev_target-.001:raise ValueError("target clock")
            prev_target=v
            row.update(start=u,end=v,display_at=max(0,u-1))
        out.append(row)
    if sum("start" in q for q in out)!=pair["prior"]:raise ValueError("coverage")
    return dict(referenceId=pair["hymn"],sourceSha256=h1,targetSha256=h2,receiptSha256=expected_digest,rows=out,fixtureIntervals=True,independentLyrics=False,automaticProjection=False)
def events(receipt,generation):
    if not isinstance(generation,str) or not generation or len(generation)>128:raise ValueError("generation")
    rows=copy.deepcopy(receipt["rows"]);total=len(rows)
    binding={k:receipt[k] for k in ("referenceId","sourceSha256","targetSha256","receiptSha256")}
    count=0;prefix=0;t=time.perf_counter()
    for i,q in enumerate(rows):
        count+=int("start" in q)
        if prefix==i and "start" in q:prefix+=1
        yield dict(schema="fastsync-cache-review-v74",generation=generation,sequence=i+1,**binding,processed=i+1,total=total,progress=(i+1)/total,proposed=count,contiguousReviewPrefix=prefix,row=copy.deepcopy(q),stage="cache_review",elapsedSeconds=time.perf_counter()-t,automaticProjection=False)
    yield dict(schema="fastsync-cache-review-v74",generation=generation,sequence=total+1,**binding,processed=total,total=total,progress=1.,proposed=count,contiguousReviewPrefix=prefix,stage="cache_audit_finished",elapsedSeconds=time.perf_counter()-t,rows=rows,automaticProjection=False,independentLyrics=False)
class Gate:
    def __init__(self,generation,target_hash,receipt_hash):
        self.generation=generation;self.target_hash=target_hash;self.receipt_hash=receipt_hash;self.sequence=0;self.closed=False
    def accept(self,e):
        if self.closed or e.get("schema")!="fastsync-cache-review-v74" or e.get("generation")!=self.generation or e.get("targetSha256")!=self.target_hash or e.get("receiptSha256")!=self.receipt_hash or e.get("automaticProjection") is not False or e.get("sequence")!=self.sequence+1:return False
        self.sequence+=1
        if e.get("stage")=="cache_audit_finished":self.closed=True
        return True
