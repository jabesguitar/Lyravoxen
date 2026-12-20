"""Same inputs for free vs constrained path; real donor intervals are frozen V278 proposals, not human truth."""
import json,time,subprocess,hashlib
from pathlib import Path
import numpy as np
from v279_dense_clock import path_map,proposals,FR
from v203_tonal_clock_alignment import extract,SR

ROOT=Path(__file__).parent
def read(name,sha):
    p=Path("media")/(name+".ogg")
    if hashlib.sha256(p.read_bytes()).hexdigest()!=sha:raise ValueError("identity")
    return np.frombuffer(subprocess.check_output(["ffmpeg","-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(SR),"-f","f32le","-"],timeout=60),dtype="<f4").copy()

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
    return dict(candidates=len(p),denominator=len(truth),within_1s=sum(e<=1 for e in err),within_250ms=sum(e<=.25 for e in err),p95_s=float(np.quantile(err,.95)) if err else None)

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
        r=compare(a,b,rows,way);controls[key]={**r,**metrics(r.pop("proposals"),truth)}
    for key,bad in [("reverse",b[:,::-1]),("unrelated",rng.random(b.shape)**4),("silence",np.zeros_like(b))]:
        r=compare(a,bad,rows,[]);controls[key]={**r,"candidate_count":len(r.pop("proposals"))}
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
    Path("evidence").mkdir(exist_ok=True)
    Path("evidence/v279.json").write_text(json.dumps(report,indent=2,allow_nan=False))
    assert controls["anchored"]["within_1s"]>=24,"controlled coverage gate"
    assert all(controls[k]["candidate_count"]==0 for k in ("reverse","unrelated","silence")),"false proposals"
if __name__=="__main__":main()
