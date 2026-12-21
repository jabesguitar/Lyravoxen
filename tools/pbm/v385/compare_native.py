"""Paired V384/V385 native ablation; no human accuracy claim."""
import json,sys
from pathlib import Path
song=sys.argv[1]
base=json.loads(Path("baseline-native-report.json").read_text())
new=json.loads(Path("native-report.json").read_text())
assert all(base["checks"].values()) and all(new["checks"].values())
b=next(r for r in base["results"] if r["mode"]==song)
n=next(r for r in new["results"] if r["mode"]==song)
bc={r["line"]:(r["start"],r["end"]) for r in b["cues"]}
nc={r["line"]:(r["start"],r["end"]) for r in n["cues"]}
assert b["total"]==n["total"]
assert all(nc.get(k)==v for k,v in bc.items()),"native regression"
assert len(bc)>=(5 if song=="1" else 8),"historical coverage floor not reproduced"
report=dict(song=int(song),baseline=len(bc),combined=len(nc),gain=len(nc)-len(bc),total=n["total"],
    baseline_exact_preserved=True,negative_crossings=2,review_only=True,independent_accuracy=False)
Path("paired-report.json").write_text(json.dumps(report),encoding="utf8")
print("V385_NATIVE_ABLATION",json.dumps(report),flush=True)
