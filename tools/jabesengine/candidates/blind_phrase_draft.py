"""Generate review-only instrumental timing proposals WITHOUT target annotations.
The target is never scored during inference. Evaluator receives independent truth later.
Uses existing shared-backing matcher; different arrangements can remain unresolved.
"""
import argparse,hashlib,json,math,pathlib,re
from private_pair_batch import load_audio,lines
from shared_backing_matcher import SharedBackingMatcher
from long_card_match import match_card
def propose(root,p):
    a,b=p["reference"],p["target"]
    if any(not re.fullmatch(r"[A-Za-z0-9_-]{11}",i["video_id"]) for i in (a,b)) or a["video_id"]==b["video_id"]:
        raise ValueError("pair identity")
    if a["sha256"]==b["sha256"]:raise ValueError("identical files")
    # Explicitly discard all target annotation fields. Production proposals have no truth.
    x=load_audio(root,a)
    y=load_audio(root,{"video_id":b["video_id"],"wav":b["wav"],"sha256":b["sha256"]})
    _,ref=lines(root,a,len(x)/4410)
    m=SharedBackingMatcher(y)
    rows=[];previous=-1
    for k,(s,e) in ref.items():
        # Longer projection cards require evidence covering the entire interval.
        # Keep short-card path unchanged to preserve its qualified behavior.
        if e-s>6:
            hit=match_card(m,x,s,e)
            if hit is None:
                rows.append({"line_id":k,"status":"unresolved"});continue
            u,v=hit["start"],hit["end"]
        else:
            start=min(s,len(x)/4410-6)
            hit=m.match(x,start) if start>=0 and e<=start+6+.001 else None
            if hit is None:
                rows.append({"line_id":k,"status":"unresolved"});continue
            u=hit["playbackStart"]+s-hit["referenceStart"];v=hit["playbackStart"]+e-hit["referenceStart"]
        if not 0<=u<v<=len(y)/4410 or u<=previous:
            rows.append({"line_id":k,"status":"conflict"});continue
        previous=u
        rows.append(dict(line_id=k,status="review",start=u,end=v,display_at=max(0,u-1),
                         discovery=hit["discovery"],heldout=hit["heldout"],margin=hit["margin"]))
    return dict(schema="jabesengine-blind-phrase-draft-v1",pair_id=p["pair_id"],
        reference_id=a["video_id"],target_id=b["video_id"],target_sha256=b["sha256"],
        reference_annotation_sha256=a["annotations_sha256"],target_duration=len(y)/4410,
        total=len(rows),proposed=sum(r["status"]=="review" for r in rows),
        rows=rows,requires_review=True,automatic_projection=False,target_truth_used=False)
def score(report,truth_id,truth_sha,truth):
    import numpy as np
    if report["target_id"]!=truth_id or report["target_sha256"]!=truth_sha:
        raise ValueError("evaluation identity mismatch")
    ids=[r["line_id"] for r in report["rows"]]
    if len(set(ids))!=len(ids) or set(ids)!=set(truth):raise ValueError("evaluation line identity mismatch")
    err=[abs(r["start"]-truth[r["line_id"]][0])*1000 for r in report["rows"] if r["status"]=="review"]
    return dict(coverage=len(err)/len(ids),median_error_ms=float(np.median(err)) if err else None,
                p95_error_ms=float(np.percentile(err,95)) if err else None,
                max_error_ms=max(err) if err else None,automatic_projection=False)
def main():
    ap=argparse.ArgumentParser();ap.add_argument("manifest");ap.add_argument("output");args=ap.parse_args()
    f=pathlib.Path(args.manifest).resolve(strict=True)
    if f.stat().st_size>2_000_000:raise ValueError("manifest exceeds limit")
    d=json.loads(f.read_text(encoding="utf-8"))
    if d.get("authorized_local_inputs") is not True:raise ValueError("authorized inputs required")
    pairs=d["pairs"]
    if not 1<=len(pairs)<=24 or len({p["pair_id"] for p in pairs})!=len(pairs):raise ValueError("pair inventory")
    from concurrent.futures import ProcessPoolExecutor
    import functools
    with ProcessPoolExecutor(max_workers=min(4,len(pairs))) as pool:
        out=list(pool.map(functools.partial(propose,f.parent),pairs))
    pathlib.Path(args.output).write_text(json.dumps(out,indent=2,allow_nan=False),encoding="utf-8")
if __name__=="__main__":main()
