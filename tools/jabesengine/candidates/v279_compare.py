"""Same inputs for free vs constrained path; real donor intervals are frozen V278 proposals, not human truth."""
import json,time,hashlib
import soundfile as sf
from scipy.signal import resample_poly
from math import gcd
from pathlib import Path
import numpy as np
from v279_dense_clock import path_map,proposals,FR
from v203_tonal_clock_alignment import extract,SR

ROOT=Path(__file__).parent
def read(name,sha):
    p=Path("media")/(name+".ogg")
    if hashlib.sha256(p.read_bytes()).hexdigest()!=sha:raise ValueError("identity")
    x,rate=sf.read(p,dtype="float32",always_2d=True)
    x=x.mean(axis=1)
    g=gcd(rate,SR)
    if rate!=SR:x=resample_poly(x,SR//g,rate//g)
    if not 60*SR<=len(x)<=330*SR or not np.isfinite(x).all():raise ValueError("PCM bounds")
    return x

def compare(a,b,rows,anchors,onsets=None):
    t=time.perf_counter()
    try:
        m=path_map(a,b,anchors,onsets)
        p=proposals(m,rows)
        return dict(accepted=m["accepted"],score=m["score"],quarters=m["quarters"],seconds=time.perf_counter()-t,proposals=p)
    except ValueError as e:
        return dict(accepted=False,reason=str(e),seconds=time.perf_counter()-t,proposals=[])

def metrics(p,truth):
    err=[max(abs(x["target_start"]-truth[x["line"]][0]),abs(x["target_end"]-truth[x["line"]][1])) for x in p if x["line"] in truth]
    return dict(candidates=len(p),denominator=len(truth),within_1s=int(sum(e<=1 for e in err)),within_250ms=int(sum(e<=.25 for e in err)),p95_s=float(np.quantile(err,.95)) if err else None)

def main():
    rng=np.random.default_rng(279);base=rng.random((12,60))**4
    # deterministic feature-level warp with 30 known intervals; not audio or lyrics.
    a=np.repeat(base,25,axis=1)
    t=np.arange(a.shape[1])/FR
    tx=np.interp(t,[0,10,20,t[-1]],[0,11,19,t[-1]+1])
    grid=np.arange(int(tx[-1]*FR)+1)/FR
    b=a[:,np.minimum(np.rint(np.interp(grid,tx,t)*FR).astype(int),a.shape[1]-1)]
    rows=[dict(line=k+1,start=.5+k*.9,end=.9+k*.9) for k in range(30)]
    truth={r["line"]:tuple(np.interp([r["start"],r["end"]],t,tx)) for r in rows}
    anchor=[(10.,11.)]
    controls={}
    for key,way in [("free",[]),("anchored",anchor)]:
        r=compare(a,b,rows,way);p=r.pop("proposals");controls[key]={**r,**metrics(p,truth)}
    for key,bad in [("reverse",b[:,::-1]),("unrelated",rng.random(b.shape)**4),("silence",np.zeros_like(b))]:
        r=compare(a,bad,rows,[]);p=r.pop("proposals");controls[key]={**r,"candidate_count":len(p)}
    # Negative contract and immutable locked cue tests.
    try: path_map(a,b,[(10,11),(9,12)]);raise AssertionError("crossing accepted")
    except ValueError:pass
    m=path_map(a,b,anchor)
    lock=dict(line=1,target_start=.123,target_end=.4,tier="locked")
    assert next(x for x in proposals(m,rows,[lock]) if x["line"]==1)==lock
    report=dict(controls=controls,projectionAuthority=False,humanTruth=False,real={})
    print("V279_CONTROL "+json.dumps(controls),flush=True)
    frozen=json.loads((ROOT/"v278_results.json").read_text())["cold"]
    x,y=[read(n,h) for n,h in zip(("choral","instrumental"),frozen["source"])]
    c,d=extract(x)[0],extract(y)[0]
    candidates=frozen["candidates"]
    row=next(r for r in candidates if r["line"]==4)
    anchor=[(row["start"],row["target_start"])]
    donor=[r for r in candidates if r["line"]!=4]
    target={r["line"]:(r["target_start"],r["target_end"]) for r in donor}
    # These are comparisons to prior acoustic estimates, NOT ground truth.
    onset=lambda z:np.maximum(0,np.diff(z,axis=1,prepend=z[:,:1]))
    for key,way,ons in [("free",[],None),("anchored",anchor,None),("anchored_chroma_flux",anchor,(onset(c),onset(d)))]:
        r=compare(c,d,donor,way,ons);p=r.pop("proposals")
        report["real"][key]={**r,**metrics(p,target),"agreementOnly":True}
        print("V279_REAL "+json.dumps(dict(mode=key,**report["real"][key])),flush=True)
    # Numeric-only research receipt derived from the operator-supplied V278 ZIP.
    # results/screen.json SHA256 b05a66b35c6b3193e2fffab06086b45d35c3f7c5be1e09dbc7c37a6e56987d4a.
    # Same MEC media hashes, 20 screened-only occurrences; no human truth or projection authority.
    extra=[dict(line=i,start=s,end=e,score=v) for i,s,e,v in [
        (1,29.66,34.1,.8235),(5,46.02,50.28,.908),(11,65.68,67.36,.9524),
        (12,67.36,71.68,.9677),(13,71.68,75.16,1.),(14,75.16,79.54,.7682),
        (15,79.54,83.22,.9455),(16,84.34,88.1,1.),(17,88.1,92.76,.8558),
        (27,116.88,121.1,.9123),(29,125.84,130.1,.9098),(30,130.46,133.48,.8713),
        (31,134.26,137.62,1.),(32,138.6,141.74,1.),(34,143.5,144.54,.8),
        (36,146.52,150.84,1.),(39,159.58,162.34,.9406),(40,163.78,167.08,.8343),
        (45,178.64,179.46,.8571),(47,181.02,184.66,.9831)]]
    eligible={1,2,3,4,5,6,7,8,12,13,14,15,16,17,18,25,26,27,28,29,30,31,32,36,37,38,39,40,41,42}
    # Preserve V278 deeper review receipts exactly, not promote them to Validated.
    try:
        dense=path_map(c,d,anchor,(onset(c),onset(d)))
        draft=proposals(dense,extra,candidates)
        new=[r for r in draft if r["line"] not in {x["line"] for x in candidates}]
        assert all(r in draft for r in candidates)
        report["screenFusion"]=dict(base=20,screenOnlyAvailable=len(extra),newReviewCandidates=len(new),
            total=len(draft),eligible=sum(r["line"] in eligible for r in draft),eligibleDenominator=30,
            newLines=[r["line"] for r in new],projectionAuthority=False,humanTruth=False)
    except ValueError as e:
        report["screenFusion"]=dict(reason=str(e),base=20,newReviewCandidates=0,total=20,eligible=14,eligibleDenominator=30,projectionAuthority=False,humanTruth=False)
    print("V279_FUSION "+json.dumps(report["screenFusion"]),flush=True)
    Path("evidence").mkdir(exist_ok=True)
    Path("evidence/v279.json").write_text(json.dumps(report,indent=2,allow_nan=False))
    assert controls["anchored"]["within_1s"]>=24,"controlled coverage gate"
    assert all(controls[k]["candidate_count"]==0 for k in ("reverse","unrelated","silence")),"false proposals"
if __name__=="__main__":main()
