"""Controlled arrangement matrix, not independent musical truth."""
import json,time
from pathlib import Path
import numpy as np
from v231_untimed_structural_clock import Binding
from v285_arrangement import choose
b=Binding("composition","target","reference","session","revision")
# Distinct nontransposition-equivalent patterns; repeated C is deliberately identical.
patterns={"E1":[0,2,7,4],"E2":[1,6,3,8],"E3":[2,9,5,1],"E4":[3,8,0,6],"C":[7,0,5,9],"P":[4,11,2,8]}
sections={k:np.eye(12)[v] for k,v in patterns.items()}
orders=[("E1","C","E2","C","E3","C"),("E1","C","E2","E3","E4","C"),("E1","C","E2","C","C","C"),("E1","C","E3","C"),("E1","C","P","C","C"),("E1","E2","E3","E4"),("E1","C","E2","C"),("E1","E2","C"),("E1","C","C")]
rng=np.random.default_rng(285)
results=[]
for i,o in enumerate(orders):
    for kind in ("regular","variable_dwell","transposed"):
        chords=np.concatenate([sections[k] for k in o])
        dwell=np.full(len(chords),5) if kind=="regular" else rng.integers(3,8,len(chords))
        target=np.repeat(chords,dwell,axis=0)
        if kind=="transposed":target=np.roll(target,3,axis=1)
        target=np.concatenate([np.zeros((4,12)),target,np.zeros((4,12))])
        t=time.perf_counter()
        result=choose(b,sections,orders,target,2,9)
        hit=result["order"]==list(o)
        rows=result["occurrences"]
        expected=np.cumsum([0]+list(dwell))
        expected_starts=[(4+expected[4*j]) for j in range(len(o))]
        times=[row["start"] for row in rows if row["start"] is not None]
        assert not result["projectionAuthority"]
        # Any reported occurrence must be aligned to the exact distinct slot.
        from v231_untimed_structural_clock import HOP
        errors=[abs(row["start"]/HOP-expected_starts[j])*HOP*1000 for j,row in enumerate(rows) if row["start"] is not None]
        results.append(dict(case=i,variant=kind,correct=hit,wrong=result["order"] is not None and not hit,proposed=len(times),total=len(o),max_error_ms=max(errors,default=None),reason=result["reason"],seconds=time.perf_counter()-t))
        assert hit and not any(e>HOP*1000+1e-6 for e in errors),results[-1]
# Silence, unrelated constant chroma and exact ambiguity (identical section labels).
for label,target in [("silence",np.zeros((100,12))),("unrelated",np.repeat(np.eye(12)[11:12],100,axis=0))]:
    z=choose(b,sections,orders,target,2,9);assert z["order"] is None and not z["occurrences"],label
amb=dict(sections,Alias=sections["C"])
z=choose(b,amb,[("E1","C"),("E1","Alias")],np.repeat(np.concatenate([sections["E1"],sections["C"]]),5,axis=0),2,9)
assert z["reason"]=="ambiguous_arrangement" and not z["occurrences"],z
report=dict(cases=len(results),correct=sum(r["correct"] for r in results),wrong=sum(r["wrong"] for r in results),negatives=3,proposed=sum(r["proposed"] for r in results),total=sum(r["total"] for r in results),synthetic=True,humanTruth=False,projectionAuthority=False,rows=results)
Path("evidence").mkdir(exist_ok=True);Path("evidence/v285.json").write_text(json.dumps(report,indent=2))
print("V285_MATRIX "+json.dumps({k:v for k,v in report.items() if k!="rows"}),flush=True)
