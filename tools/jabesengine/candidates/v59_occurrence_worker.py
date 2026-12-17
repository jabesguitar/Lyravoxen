"""V59 private local occurrence worker; unsigned review-only receipts.
No target annotation, no network, no lyric publication, no automatic projection.
Algorithm derived from V58 bf981f2; not installed into Windows yet.
"""
import argparse,json,pathlib,re
import numpy as np
from scipy.io import wavfile
from private_pair_batch import local_file,digest,lines
from v59_occurrence_core import recover_edges,rate
def read(root,entry):
    p=local_file(root,entry["wav"])
    if p.stat().st_size>60_000_000:raise ValueError("audio size")
    before=digest(p)
    if before!=entry["sha256"].lower():raise ValueError("audio identity")
    sr,x=wavfile.read(p)
    if digest(p)!=before or sr!=rate or x.ndim!=1 or x.dtype!=np.int16 or not rate*6<=len(x)<=rate*300:raise ValueError("PCM format")
    return x.astype(np.float32)/32768
def run_pair(root,p):
    a,b=p["reference"],p["target"]
    if any(not re.fullmatch(r"[A-Za-z0-9_-]{11}",x["video_id"]) for x in (a,b)) or a["video_id"]==b["video_id"] or a["sha256"].lower()==b["sha256"].lower():raise ValueError("pair identity")
    if any(k in b for k in ("annotations","annotations_sha256","lines")):raise ValueError("target annotations prohibited in inference")
    x,y=read(root,a),read(root,b)
    _,ref=lines(root,a,len(x)/rate)
    spans=list(ref.values())
    if len(spans)>256 or any(q[0]<p[1] for p,q in zip(spans,spans[1:])):raise ValueError("nonoverlapping bounded intervals required")
    rows=recover_edges(x,y,spans)
    if len(rows)!=len(ref):raise ValueError("coverage partition")
    previous=-1.;out=[]
    for key,r in zip(ref,rows):
        item=dict(line_id=key,reference_start=r["s"],reference_end=r["e"],status=r["status"])
        if r["status"]!="unresolved":
            u,v=r["start"],r["end"]
            if not np.isfinite(u+v) or not 0<=u<v<=len(y)/rate or u<previous-.001:
                item["status"]="conflict"
            else:
                previous=v
                item.update(start=u,end=v,display_at=max(0,u-1),needs_review=True)
                item["evidence"]={k:v for k,v in r.items() if k in ("contextHarmony","contextRhythm","heldHarmony","heldRhythm","discoveryHarmony","discoveryRhythm","margin")}
        out.append(item)
    return dict(schema="jabesengine-occurrence-review-v59",pair_id=p["pair_id"],reference_id=a["video_id"],target_id=b["video_id"],target_sha256=b["sha256"],reference_annotation_sha256=a["annotations_sha256"],total=len(out),proposed=sum("start" in q for q in out),rows=out,requires_review=True,automatic_projection=False,target_truth_used=False)
def main():
    p=argparse.ArgumentParser();p.add_argument("manifest");p.add_argument("output");a=p.parse_args()
    f=pathlib.Path(a.manifest).resolve(strict=True)
    if f.stat().st_size>2_000_000:raise ValueError("manifest limit")
    d=json.loads(f.read_text(encoding="utf-8"))
    pairs=d["pairs"]
    if d.get("authorized_local_inputs") is not True or not 1<=len(pairs)<=12 or len({p["pair_id"] for p in pairs})!=len(pairs):raise ValueError("manifest policy")
    out=[run_pair(f.parent,p) for p in pairs]
    pathlib.Path(a.output).write_text(json.dumps(out,allow_nan=False,indent=2),encoding="utf-8")
if __name__=="__main__":main()
