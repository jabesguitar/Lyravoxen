"""V280 targeted shadow-only gap audit; preserve every V279 receipt exactly."""
import ast, json, time
from pathlib import Path
import numpy as np
from v279_compare import read, ROOT
from v279_dense_clock import path_map, proposals, FR
from v203_tonal_clock_alignment import extract

ELIGIBLE={1,2,3,4,5,6,7,8,12,13,14,15,16,17,18,25,26,27,28,29,30,31,32,36,37,38,39,40,41,42}
def frozen_screen():
    # Reuse the exact numeric-only V279 receipt, without executing its benchmark.
    tree=ast.parse((ROOT/"v279_compare.py").read_text())
    node=next(n for n in ast.walk(tree) if isinstance(n,ast.Assign) and any(isinstance(t,ast.Name) and t.id=="extra" for t in n.targets))
    rows=ast.literal_eval(node.value.generators[0].iter)
    assert len(rows)==20 and len({r[0] for r in rows})==20
    return [dict(line=i,start=s,end=e,score=v) for i,s,e,v in rows]

def diagnostic(m,row,locked):
    s,e=row["start"],row["end"]
    ref,tgt,sup=(m[k] for k in ("reference","target","support"))
    if not m["accepted"]:return {"reason":"global_support"}
    if not ref[0]<=s<e<=ref[-1]:return {"reason":"reference_bounds"}
    a,b=map(float,np.interp([s,e],ref,tgt))
    local=(ref>=s-.2)&(ref<=e+.2)
    q=float(np.quantile(sup[local],.2)) if local.any() else 0.
    conflicts=[x["line"] for x in locked if (x["line"]<row["line"] and x["target_end"]>a+.05) or (x["line"]>row["line"] and x["target_start"]<b-.05)]
    ratio=(b-a)/(e-s)
    reason="local_support" if q<.70 else "duration_ratio" if not .6<=ratio<=1.6 else "overlap" if conflicts else "eligible"
    return dict(reason=reason,local_q20=q,ratio=ratio,conflicts=conflicts,target_start=a,target_end=b)

def bracket(row,deep):
    # Use only prior deeper acoustic estimates, never newly screened proposals.
    before=[x for x in deep if x["line"]<row["line"] and x["end"]<=row["start"]]
    after=[x for x in deep if x["line"]>row["line"] and x["start"]>=row["end"]]
    if not before or not after:return None
    l=max(before,key=lambda x:x["line"]); r=min(after,key=lambda x:x["line"])
    return [(l["end"],l["target_end"]),(r["start"],r["target_start"])]

def recover(c,d,row,deep,locked,anchor):
    anchors=bracket(row,deep)
    if not anchors:return None,{"reason":"no_deep_bracket"}
    # A short bracket limits repetition ambiguity; no interpolation without donor intervals.
    if anchors[1][0]-anchors[0][0]>30:return None,{"reason":"bracket_too_wide"}
    way=sorted(set(tuple(x) for x in [anchor,*anchors]))
    flux=lambda z:np.maximum(0,np.diff(z,axis=1,prepend=z[:,:1]))
    reports=[]; candidates=[]
    for ons in (None,(flux(c),flux(d))):
        try:
            m=path_map(c,d,way,ons)
            reports.append(diagnostic(m,row,locked))
            p=next((x for x in proposals(m,[row],locked) if x["line"]==row["line"]),None)
            candidates.append(p)
        except ValueError as ex:return None,{"reason":"path_rejected","detail":str(ex)}
    if any(p is None for p in candidates):return None,{"reason":"gate_rejected","paths":reports}
    a,b=candidates
    delta=max(abs(a[k]-b[k]) for k in ("target_start","target_end"))
    if delta>.10:return None,{"reason":"path_disagreement","delta":delta,"paths":reports}
    return {**b,"tier":"bracket_dense_review","projection_authority":False},dict(reason="review_only",delta=delta,paths=reports)

def main():
    t=time.perf_counter()
    cold=json.loads((ROOT/"v278_results.json").read_text())["cold"]
    deep=cold["candidates"]
    x,y=[read(n,h) for n,h in zip(("choral","instrumental"),cold["source"])]
    c,d=extract(x)[0],extract(y)[0]
    feature_seconds=time.perf_counter()-t
    a=next(r for r in deep if r["line"]==4);anchor=(a["start"],a["target_start"])
    flux=lambda z:np.maximum(0,np.diff(z,axis=1,prepend=z[:,:1]))
    screen=frozen_screen()
    original=path_map(c,d,[anchor],(flux(c),flux(d)))
    locked=proposals(original,screen,deep)
    assert len(locked)==38 and len({r["line"] for r in locked}&ELIGIBLE)==29
    assert all(r in locked for r in deep)
    missing=set(range(1,49))-{r["line"] for r in locked}
    report=dict(baseline=38,eligible_before=29,missing_before=sorted(missing),diagnostics={},recovered=[],humanTruth=False,projectionAuthority=False,feature_seconds=feature_seconds)
    result=list(locked)
    for row in screen:
        if row["line"] not in missing:continue
        initial=diagnostic(original,row,locked)
        p,detail=recover(c,d,row,deep,result,anchor)
        report["diagnostics"][str(row["line"])]=dict(initial=initial,targeted=detail)
        if p is not None:
            result.append(p);report["recovered"].append(p["line"])
    assert all(r in result for r in locked)
    assert len({r["line"] for r in result})==len(result)
    assert all(not r.get("projection_authority",False) for r in result)
    report.update(total=len(result),eligible_after=len({r["line"] for r in result}&ELIGIBLE),missing_after=sorted(set(range(1,49))-{r["line"] for r in result}),no_donor_interval=sorted(missing-{r["line"] for r in screen}),total_seconds=time.perf_counter()-t)
    # Negative association controls with same path implementation; never accept new receipts.
    for label,bad in [("reverse",d[:,::-1]),("silence",np.zeros_like(d))]:
        m=path_map(c,bad)
        assert len(proposals(m,screen))==0,label
    report["negative_controls"]=2
    # Freeze numeric predictions before independent reviewers see them. No lyrics or truth.
    report["full_runtime_seconds"]=time.perf_counter()-t
    report["occurrence_predictions"]=[dict(line=i, start=next((x["target_start"] for x in result if x["line"]==i),None),end=next((x["target_end"] for x in result if x["line"]==i),None)) for i in range(1,49)]
    report["source_sha256"]=cold["source"]
    print("V280_GAP "+json.dumps(report,allow_nan=False),flush=True)
    Path("evidence").mkdir(exist_ok=True)
    Path("evidence/v280.json").write_text(json.dumps(report,indent=2,allow_nan=False))
if __name__=="__main__":main()
