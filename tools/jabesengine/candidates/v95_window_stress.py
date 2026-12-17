"""One-off V95 controlled stress campaign; every case calls real existing functions.
No claims of real song recognition, no production promotion, no network in cases.
"""
import datetime as dt,hashlib,json,pathlib,random,sys,tempfile,time,traceback
from unittest.mock import patch
import numpy as np
from v73_fastsync_stream import ReceiptGate
from v79_media_resolution import resolve_asset
from shared_backing_matcher import SharedBackingMatcher
UTC=dt.timezone.utc
START=dt.datetime(2026,12,17,22,tzinfo=UTC)
END=START+dt.timedelta(hours=2)
slot=int(sys.argv[1]);assert 0<=slot<12
mode=sys.argv[2] if len(sys.argv)>2 else "scheduled"
scheduled=START+dt.timedelta(minutes=slot*10)
def now():return dt.datetime.now(UTC)
if mode=="scheduled":
    while now()<scheduled:time.sleep(min(10,max(.01,(scheduled-now()).total_seconds())))
started=now()
report=dict(schema="fastsync-v95-controlled-stress-v1",slot=slot+1,mode=mode,scheduledUTC=scheduled.isoformat(),startedUTC=started.isoformat(),delaySeconds=max(0,(started-scheduled).total_seconds()),controlled=True,realVocalInference=False,realPlayback=False,automaticProjection=False,productionApproved=False,cases=[],counts={})
out=pathlib.Path("v95-results")/f"slot-{slot+1:02}.json"
out.parent.mkdir(exist_ok=True)
def save():
    report["finishedUTC"]=now().isoformat()
    report["counts"]={k:sum(c["status"]==k for c in report["cases"]) for k in ("passed","failed")}
    out.write_text(json.dumps(report,indent=2,allow_nan=False),encoding="utf-8")
if mode=="scheduled" and started>=END:
    report["status"]="missed_window";save();print("V95_MISSED",slot+1,flush=True);sys.exit(1)
rng=random.Random(202612172100+slot)
nr=np.random.default_rng(202612172100+slot)
def check(name,fn):
    if mode=="scheduled" and now()>=END:return
    try:
        value=fn()
        if not value:raise AssertionError("expectation not met")
        report["cases"].append(dict(case=name,status="passed"))
    except Exception as e:
        report["cases"].append(dict(case=name,status="failed",errorType=type(e).__name__,detail=str(e)[:180]))
def guard_case(i):
    generation=f"g-{slot}-{i}-{rng.getrandbits(64):016x}"
    digest=hashlib.sha256(generation.encode()).hexdigest()
    gate=ReceiptGate(generation,digest)
    event=dict(generation=generation,targetSha256=digest,sequence=1,automaticProjection=False)
    variant=i%8
    bad=dict(event)
    if variant==0:bad["generation"]="stale"
    elif variant==1:bad["targetSha256"]="0"*64
    elif variant==2:bad["automaticProjection"]=True
    elif variant==3:bad.pop("automaticProjection")
    elif variant==4:bad["sequence"]=2
    elif variant==5:bad["sequence"]=0
    elif variant==6:bad["automaticProjection"]=None
    else:bad["generation"]=None
    return not gate.accept(bad) and gate.sequence==0 and gate.accept(event) and not gate.accept(event) and gate.accept(dict(event,sequence=2))
def cache_case(i):
    with tempfile.TemporaryDirectory() as tmp:
        root=pathlib.Path(tmp).resolve();cache=root/"media-cache";cache.mkdir()
        data=rng.randbytes(128+i);d=hashlib.sha256(data).hexdigest()
        p=cache/(d+".media");p.write_bytes(data)
        entry=dict(id="r",authorized=True,sha256=d)
        variant=i%4
        if variant==1:p.write_bytes(rng.randbytes(32))
        elif variant==2:p.unlink()
        elif variant==3:entry["authorized"]=False
        with patch("v79_media_resolution.urllib.request.build_opener",side_effect=AssertionError("network attempted")):
            try:
                e=resolve_asset(root,entry,set(),False)
                return variant==0 and root/e["path"]==p
            except ValueError:return variant!=0
def anchor_case(i):
    rate=4410
    ref=nr.normal(0,.15,rate*9)
    shift=int(nr.integers(rate//2,rate*2))
    if i%2==0:
        target=np.r_[np.zeros(shift),ref,np.zeros(rate)]
        hit=SharedBackingMatcher(target).match(ref,.5)
        return hit is not None and abs(hit["playbackStart"]-hit["referenceStart"]-shift/rate)<=1/rate+.00001
    target=nr.normal(0,.15,len(ref)+shift+rate)
    return SharedBackingMatcher(target).match(ref,.5) is None
for i in range(256):check("receipt-guard-"+str(i),lambda i=i:guard_case(i))
for i in range(32):check("offline-cache-"+str(i),lambda i=i:cache_case(i))
for i in range(16):check("acoustic-fixture-"+str(i),lambda i=i:anchor_case(i))
report["expectedCases"]=304
report["status"]="completed" if len(report["cases"])==304 else "partial_deadline"
save()
print("V95_SLOT",json.dumps({k:v for k,v in report.items() if k!="cases"}),flush=True)
sys.exit(0 if report["status"]=="completed" and not report["counts"]["failed"] else 1)
