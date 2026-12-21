"""V370 experimental review-only path. Fall back to V369 on incomplete evidence."""
import json
import re
import sys
from pathlib import Path
from fractions import Fraction
from scipy.signal import resample_poly
from shared_backing_matcher import prepare
from private_pair_batch import lines
from v211_tonal_shadow_worker import pcm
from consensus_worker import consensus, review as prior, SR


def quick(root,p):
    a,b=p["reference"],p["target"]
    if any(not re.fullmatch(r"[A-Za-z0-9_-]{11}",v["video_id"]) for v in (a,b)):
        raise ValueError("pair identity")
    if a["video_id"]==b["video_id"] or a["sha256"].lower()==b["sha256"].lower():
        raise ValueError("identical identity or file")
    x,y=pcm(root,a),pcm(root,b)
    _,spans=lines(root,a,len(x)/22050)
    ratio=len(y)/len(x)
    if len(x)<20*22050 or not .82<=ratio<=1.22 or len(spans)<3:
        return None
    scaled=abs(ratio-1)>=.025
    choices=[Fraction(1)] if not scaled else sorted({
        Fraction(n,d) for d in range(2,33) for n in range(1,40)
        if abs(n/d-ratio)<=.008 and .82<=n/d<=1.22
    },key=lambda q:(abs(float(q)-ratio),q.denominator))[:5]
    target=prepare(y,22050)
    attempts=[]
    selected=None
    for q in choices:
        signal=x if q==1 else resample_poly(x,q.numerator,q.denominator)
        rows,diag=consensus(prepare(signal,22050),target,spans,q)
        attempts.append(diag)
        if not rows:
            continue
        if selected is not None or set(rows)!=set(spans):
            return None
        if diag["support"]!=len(diag["offsets"]):
            return None
        selected=[rows[k] for k in spans]
    if not selected:
        return None
    if not all(0<=r["start"]<r["end"]<=len(y)/22050 for r in selected):
        return None
    if any(r["start"]>=s["start"] or r["end"]>s["end"] for r,s in zip(selected,selected[1:])):
        return None
    return dict(schema="jabesengine-blind-phrase-draft-v1",pair_id=p["pair_id"],
        reference_id=a["video_id"],target_id=b["video_id"],target_sha256=b["sha256"],
        reference_annotation_sha256=a["annotations_sha256"],target_duration=len(target)/SR,
        total=len(selected),proposed=len(selected),rows=selected,requires_review=True,
        automatic_projection=False,target_truth_used=False,
        v365=dict(route="scale" if scaled else "phase",attempts=attempts,applied=True,
                  fast=True,veto=[],resolved_machine_conflicts=[]))


def review(root,p):
    r=quick(root,p)
    if r is None:
        r=prior(root,p)
        r["v365"]["fast"]=False
    if r["automatic_projection"] or r["target_truth_used"] or not r["requires_review"]:
        raise ValueError("unsafe receipt")
    return r


if __name__=="__main__":
    f = Path(sys.argv[1]).resolve(strict=True)
    if f.stat().st_size>2_000_000:
        raise ValueError("manifest limit")
    d = json.loads(f.read_text(encoding="utf-8"))
    if d.get("authorized_local_inputs") is not True or len(d["pairs"])!=1:
        raise ValueError("single authorized pair")
    result = review(f.parent,d["pairs"][0])
    Path(sys.argv[2]).write_text(json.dumps([result],allow_nan=False),encoding="utf-8")
    # Only this test entry point writes a minimal independent diagnostic.
    summary = dict(pair=d["pairs"][0]["pair_id"],count=len(result["rows"]),
                   proposed=result["proposed"],review=sum(v["status"]=="review" for v in result["rows"]),
                   safe=result["requires_review"] and not result["automatic_projection"] and not result["target_truth_used"])
    Path(__file__).with_name("diagnostic.json").write_text(json.dumps(summary,allow_nan=False),encoding="utf-8")
