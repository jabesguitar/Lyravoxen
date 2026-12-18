"""Independent post-process scoring; no application or matcher imports."""
import json, pathlib, sys
root=pathlib.Path(sys.argv[1])
def read(name):return json.loads((root/name).read_text(encoding="utf-8-sig"))
try:
    oracle=read("expected.json")
    samples=read("operator-samples.json")
    expected=oracle["expected"]
    pos=[s["position"] for s in samples if isinstance(s.get("position"),(int,float))]
    span=max(pos)-min(pos) if pos else 0
    rows=[]
    for i,t in enumerate(expected,1):
        seen=next((s for s in samples if s["position"]>.05 and s["visible"] and s["label"].splitlines() and s["label"].splitlines()[0].strip()==f"JABES-FIXTURE-{i}"),None)
        lead=t-seen["position"] if seen else None
        rows.append(dict(cue=i,expected=t,lead=lead,passed=lead is not None and .55<=lead<=1.30))
    passed=span>15 and all(r["passed"] for r in rows)
    result=dict(passed=passed,rows=rows,clockSpan=span,synthetic=True,acousticCaptureOfApp=False,independentSoftwareEvaluator=True)
except (OSError,ValueError,KeyError,TypeError) as e:
    result=dict(passed=False,reason=type(e).__name__,synthetic=True)
root.mkdir(parents=True,exist_ok=True)
(root/"independent-audit.json").write_text(json.dumps(result,allow_nan=False))
print("V155_INDEPENDENT "+json.dumps(result))
raise SystemExit(0 if result["passed"] else 1)
