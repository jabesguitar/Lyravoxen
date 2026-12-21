"""Isolated V373 Windows probe, explicit pair only. Never authorize projection."""
import re,sys,json
from pathlib import Path
from private_pair_batch import load_audio,lines
from pt_clock import evaluate,VerifiedBackingMatcher

def review(root,p):
    a,b=p["reference"],p["target"]
    if any(not re.fullmatch(r"[A-Za-z0-9_-]{11}",v["video_id"]) for v in (a,b)):
        raise ValueError("pair identity")
    if a["video_id"]==b["video_id"] or a["sha256"].lower()==b["sha256"].lower():
        raise ValueError("identical pair")
    x,y=load_audio(root,a),load_audio(root,b)
    _,spans=lines(root,a,len(x)/4410)
    proofs=[]
    evidence=evaluate(VerifiedBackingMatcher(y),x,proofs)
    rows=[]
    last=-1
    for k,(s,e) in spans.items():
        row=dict(line_id=k,status="unresolved")
        matches=[(q,d,h) for lo,hi,q,d,h in proofs if lo<=s<e<=hi]
        if len(matches)==1 and evidence["identified"]:
            q,d,h=matches[0]
            u,v=q*s+d,q*e+d
            if 0<=u<v<=len(y)/4410 and u>last:
                row.update(status="review",start=u,end=v,display_at=max(0,u-1),
                           method="witnessed_pt_clock_review",discovery=h["discovery"],heldout=h["heldout"],margin=h["margin"])
                last=u
        rows.append(row)
    return dict(schema="jabesengine-blind-phrase-draft-v1",pair_id=p["pair_id"],
        reference_id=a["video_id"],target_id=b["video_id"],target_sha256=b["sha256"],
        reference_annotation_sha256=a["annotations_sha256"],target_duration=len(y)/4410,
        total=len(rows),proposed=sum(v["status"]=="review" for v in rows),
        rows=rows,requires_review=True,automatic_projection=False,target_truth_used=False,
        v373=dict(identified=evidence["identified"],witnesses=len(proofs),
                  piecewise=evidence.get("piecewise"),projection=False))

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
