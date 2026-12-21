"""V360 adaptive review worker at the existing trusted application entrypoint.
Explicitly associated local pair only. No new identity authority or projection.
Keep historical V338 implementation available as conservative fallback.
"""
import copy,json,sys
from pathlib import Path
from v264_cooperative_review_v338 import propose,cooperative,review as legacy
from v283_dense_worker import anchors_from_base
from v338_bass_rhythm_review import augment

def review(root,p):
    base=propose(root,p)
    original=[copy.deepcopy(r) for r in base["rows"] if r["status"]=="review"]
    stages=[]
    def pending():return [r["line_id"] for r in base["rows"] if r["status"]=="unresolved"]
    def merge(extra):
        rows=base["rows"];n=0
        for i,r in enumerate(rows):
            if r["status"]!="unresolved" or r["line_id"] not in extra:continue
            v=extra[r["line_id"]]
            prev=next((z["start"] for z in reversed(rows[:i]) if z["status"]=="review"),-1)
            after=next((z["start"] for z in rows[i+1:] if z["status"]=="review"),float("inf"))
            if prev<v["start"]<after:rows[i]=v;n+=1
        base["proposed"]=sum(r["status"]=="review" for r in rows)
        return n
    if not pending():
        base["v338"]=dict(version="V338",invoked=False,recovered=0,eligible=0,projectionAuthority=False,reason="baseline_complete")
    else:
        base=augment(root,p,base,original)
        stages.append(dict(stage="bass_rhythm",recovered=base["v338"]["recovered"],reason=base["v338"]["reason"]))
        if pending():
            try:n=merge(cooperative(root,p,pending()))
            except (ValueError,OSError,ImportError,RuntimeError):n=0
            base["cooperative_recovered"]=n;stages.append(dict(stage="tonal_waveform",recovered=n))
        if pending():
            n=0
            try:
                anchors=anchors_from_base(root,p,original)
                if len(anchors)>=2:n=merge(cooperative(root,p,pending(),anchors,dense_only=True))
            except (ValueError,OSError,ImportError,RuntimeError):pass
            base["dense_recovered"]=n;stages.append(dict(stage="dense_waveform",recovered=n))
        if pending():
            # Preserve historical behavior when adaptive route has incomplete coverage.
            base=legacy(root,p);stages.append(dict(stage="legacy_fallback",recovered=base["proposed"]))
    assert all(r in base["rows"] for r in original),"baseline changed"
    assert base["automatic_projection"] is False and base["target_truth_used"] is False
    base["v360"]=dict(version="V360",baseline=len(original),stages=stages,proposed=base["proposed"],projectionAuthority=False,explicitPairOnly=True)
    return base

def main():
    f=Path(sys.argv[1]).resolve(strict=True)
    if f.stat().st_size>2_000_000:raise ValueError("manifest limit")
    d=json.loads(f.read_text(encoding="utf-8"))
    if d.get("authorized_local_inputs") is not True or len(d["pairs"])!=1:raise ValueError("single authorized pair")
    Path(sys.argv[2]).write_text(json.dumps([review(f.parent,d["pairs"][0])],allow_nan=False),encoding="utf-8")
if __name__=="__main__":main()
