"""Private CPU worker for measured phrase transfer on actual authorized WAV pairs.
Input manifest is local/private; no downloading, publishing lyrics or automatic projection.
Uses the already qualified shared-accompaniment matcher, not a universal cover matcher.
"""
import argparse,concurrent.futures,hashlib,json,math,pathlib,re
import numpy as np
from scipy.io import wavfile
from shared_backing_matcher import SharedBackingMatcher,prepare

def local_file(root,name):
    if not isinstance(name,str) or not name:raise ValueError("file missing")
    p=(root/name).resolve(strict=True)
    if not p.is_relative_to(root) or not p.is_file():raise ValueError("invalid local input")
    return p
def digest(path):
    with path.open("rb") as f:return hashlib.file_digest(f,"sha256").hexdigest()
def load_audio(root,item):
    p=local_file(root,item["wav"])
    if p.stat().st_size>60_000_000:raise ValueError("audio exceeds limit")
    before=digest(p)
    if before!=item["sha256"].lower():raise ValueError("audio hash mismatch")
    rate,x=wavfile.read(p)
    if digest(p)!=before:raise ValueError("audio changed")
    if rate!=22050 or x.ndim!=1 or x.dtype!=np.int16 or not 6*rate<=len(x)<=600*rate:
        raise ValueError("expected bounded mono PCM16 22050")
    return prepare(x.astype(np.float64)/32768,rate)
def lines(root,entry,duration):
    p=local_file(root,entry["annotations"])
    if p.stat().st_size>2_000_000 or digest(p)!=entry["annotations_sha256"].lower():raise ValueError("annotation identity")
    d=json.loads(p.read_text(encoding="utf-8"))
    if d["recording_id"]!=entry["video_id"] or not 1<=len(d["lines"])<=5000:raise ValueError("annotation recording identity")
    out={}; previous=-1
    for row in d["lines"]:
        key=row["line_id"]; a=float(row["start"]);b=float(row["end"])
        if not isinstance(key,str) or not key or key in out or not math.isfinite(a+b) or not (0<=a<b<=duration+.025 and previous<a):raise ValueError("invalid phrase annotation")
        out[key]=(a,b);previous=a
    return d,out
def run_pair(task):
    root,p=task
    try:
        a,b=p["reference"],p["target"]
        if any(not re.fullmatch(r"[A-Za-z0-9_-]{11}",i["video_id"]) for i in (a,b)) or a["video_id"]==b["video_id"]:raise ValueError("pair identity")
        if a["sha256"]==b["sha256"]:raise ValueError("identical files")
        x,y=load_audio(root,a),load_audio(root,b)
        rd,ref=lines(root,a,len(x)/4410);td,truth=lines(root,b,len(y)/4410)
        if rd.get("annotator_id")==td.get("annotator_id") or not rd.get("annotator_id") or not td.get("annotator_id"):
            raise ValueError("independent annotators not declared")
        if set(ref)!=set(truth):raise ValueError("annotation line identities differ")
        m=SharedBackingMatcher(y)
        rows=[];previous=-1
        # Match first, then compare to independent target annotations. No target
        # timestamps are supplied to discovery or gate selection.
        for k,(s,e) in ref.items():
            # A six-second window must contain the entire phrase.
            if e-s>6 or len(x)/4410<6:
                rows.append(dict(line_id=k,status="outside_window"));continue
            start=min(s,len(x)/4410-6)
            if e>start+6+.001:
                rows.append(dict(line_id=k,status="outside_window"));continue
            hit=m.match(x,start)
            if not hit:
                rows.append(dict(line_id=k,status="unresolved"));continue
            estimate=hit["playbackStart"]+s-hit["referenceStart"]
            estimate_end=hit["playbackStart"]+e-hit["referenceStart"]
            if estimate<=previous or estimate_end>len(y)/4410:
                rows.append(dict(line_id=k,status="order_or_bounds_conflict"));continue
            previous=estimate
            error=abs(estimate-truth[k][0])*1000
            rows.append(dict(line_id=k,status="mapped",estimate=estimate,estimate_end=estimate_end,error_ms=error))
        errors=[r["error_ms"] for r in rows if r["status"]=="mapped"]
        return dict(pair_id=p["pair_id"],reference_id=a["video_id"],target_id=b["video_id"],total=len(rows),mapped=len(errors),
                    coverage=len(errors)/len(rows),median_error_ms=float(np.median(errors)) if errors else None,
                    p95_error_ms=float(np.percentile(errors,95)) if errors else None,
                    max_error_ms=max(errors) if errors else None,rows=rows,method="shared_backing_disjoint_holdout",
                    real_input_processed=True,independence_declared_not_attested=True,automatic_projection=False)
    except Exception as e:
        return dict(pair_id=p.get("pair_id","unknown"),real_input_processed=False,error=type(e).__name__,detail=str(e) if isinstance(e,ValueError) else None)
def main():
    ap=argparse.ArgumentParser();ap.add_argument("manifest");ap.add_argument("output");ap.add_argument("--workers",type=int,default=4);args=ap.parse_args()
    mf=pathlib.Path(args.manifest).resolve(strict=True);root=mf.parent
    if mf.stat().st_size>2_000_000:raise ValueError("manifest exceeds limit")
    doc=json.loads(mf.read_text(encoding="utf-8"));pairs=doc["pairs"]
    if not 1<=len(pairs)<=24 or len({p["pair_id"] for p in pairs})!=len(pairs):raise ValueError("invalid pair inventory")
    if doc.get("authorized_local_inputs") is not True:raise ValueError("authorized input declaration required")
    with concurrent.futures.ProcessPoolExecutor(max_workers=max(1,min(4,args.workers,len(pairs)))) as pool:
        results=list(pool.map(run_pair,[(root,p) for p in pairs]))
    report=dict(schema="jabesengine-private-pair-review-v1",pairs=len(results),processed=sum(r["real_input_processed"] for r in results),results=results,automatic_projection=False,milestone_certified=False)
    pathlib.Path(args.output).write_text(json.dumps(report,indent=2,allow_nan=False))
    return 0 if report["processed"]==len(results) else 1
if __name__=="__main__":raise SystemExit(main())
