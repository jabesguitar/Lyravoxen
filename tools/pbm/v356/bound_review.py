"""V356 review-only bridge: authorized local candidates -> V355 -> unchanged V338.
A caller's declaration is not proof of rights or canonical lyrics. No publication,
projection, downloads, target annotations, or change to existing application routes.
"""
import argparse, hashlib, json, math, pathlib, re
from cooperative_association import SR,precompute,associate
from private_pair_batch import local_file,digest,lines
from v211_tonal_shadow_worker import pcm
from v264_cooperative_review import review

def require(ok,msg):
    if not ok:raise ValueError(msg)
def pairs_unique(pairs):
    seen=set()
    for k,v in pairs:
        require(k not in seen,"duplicate JSON field");seen.add(k)
    return dict(pairs)
def hex64(s):return isinstance(s,str) and bool(re.fullmatch("[a-f0-9]{64}",s))
def id11(s):return isinstance(s,str) and bool(re.fullmatch("[A-Za-z0-9_-]{11}",s))
def json_digest(obj):return hashlib.sha256(json.dumps(obj,sort_keys=True,separators=(",",":"),ensure_ascii=False,allow_nan=False).encode()).hexdigest()
def pair_id(a,b):
    return hashlib.sha256("|".join([a["video_id"],b["video_id"],a["sha256"],b["sha256"],a["annotations_sha256"]]).encode()).hexdigest()
def windows(x):
    if len(x)<26*SR:return None
    return [precompute(x[a*SR:(a+10)*SR]) for a in (0,16)]
def bound_review(root,doc):
    require(doc.get("schema")=="lyravoxen-v356-local-review-v1" and doc.get("authorized_local_inputs") is True,"explicit local input declaration")
    revision=doc["target_revision"];size=doc["lines_per_slide"];ids=doc["occurrence_ids"]
    require(isinstance(revision,str) and 0<len(revision)<=65536 and type(size) is int and 1<=size<=10,"revision/card size")
    require(isinstance(ids,list) and 1<=len(ids)<=100 and all(isinstance(i,str) and i for i in ids) and len(set(ids))==len(ids),"canonical inventory")
    # This revision binds the ordered occurrence inventory supplied by the caller.
    # It does not authenticate the text or assert correctness of the annotations.
    require(doc["inventory_sha256"]==json_digest([revision,size,ids]),"stale inventory")
    candidates=doc["candidates"];target=doc["target"]
    require(isinstance(candidates,list) and 1<=len(candidates)<=8,"bounded candidate inventory")
    require(set(target)=={"video_id","wav","sha256","duration_seconds"} and id11(target["video_id"]) and hex64(target["sha256"]),"target binding; no target annotations")
    tracked={}
    def track(entry,key,hkey):
        p=local_file(root,entry[key]);h=entry[hkey]
        require(hex64(h) and (p not in tracked or tracked[p]==h),"file binding collision");tracked[p]=h
    def get_audio(entry):
        track(entry,"wav","sha256");x=pcm(root,entry)
        require(type(entry["duration_seconds"]) in (float,int) and math.isfinite(entry["duration_seconds"]) and abs(len(x)/SR-entry["duration_seconds"])<=.025,"duration mismatch")
        return x
    y=get_audio(target);q=windows(y)
    def out(state,**kwargs):
        return dict(schema="lyravoxen-v356-review-v1",state=state,target_id=target["video_id"],target_sha256=target["sha256"],target_revision=revision,inventory_sha256=doc["inventory_sha256"],requires_review=True,automatic_projection=False,projection_authority=False,recording_verified=False,text_identity_verified=False,**kwargs)
    if q is None:return out("insufficient_target_windows")
    refs={};features={}
    for a in candidates:
        require(set(a)=={"video_id","wav","sha256","duration_seconds","annotations","annotations_sha256","text_review_receipt"} and id11(a["video_id"]) and hex64(a["sha256"]) and a["video_id"]!=target["video_id"] and a["video_id"] not in refs and a["sha256"]!=target["sha256"],"reference binding")
        # A separately supplied reviewed-text receipt must match the requested revision
        # and the actual annotation bytes. No automatic truth certification.
        t=a["text_review_receipt"]
        require(t==dict(target_revision=revision,inventory_sha256=doc["inventory_sha256"],annotations_sha256=a["annotations_sha256"],state="caller_reviewed"),"reference text receipt missing/stale")
        x=get_audio(a);track(a,"annotations","annotations_sha256")
        _,intervals=lines(root,a,len(x)/SR)
        require(list(intervals)==ids,"occurrence inventory mismatch")
        z=windows(x)
        if z is None or any(v is None for v in z):return out("candidate_inventory_incomplete")
        refs[a["video_id"]]=a;features[a["video_id"]]=z
    if any(v is None for v in q):return out("insufficient_target_signal")
    match=associate(q,features)
    if not match["winner"]:return out("association_unresolved",association=match)
    a=refs[match["winner"]]
    # Reuse full-track worker. No extrapolation from prefix offsets and no bypass of
    # independent occurrence evidence. Strip the new receipt before legacy worker.
    p=dict(pair_id=pair_id(a,target),reference={k:v for k,v in a.items() if k!="text_review_receipt"},target=target)
    require(all(digest(f)==h for f,h in tracked.items()),"input changed before review")
    result=review(root,p)
    require(all(digest(f)==h for f,h in tracked.items()),"input changed during review")
    require(result["pair_id"]==p["pair_id"] and result["reference_id"]==a["video_id"] and result["target_id"]==target["video_id"] and result["target_sha256"]==target["sha256"] and result["reference_annotation_sha256"]==a["annotations_sha256"],"worker binding")
    require(result["automatic_projection"] is False and result["target_truth_used"] is False and result["requires_review"] is True,"worker authority")
    rows=result["rows"];require([r["line_id"] for r in rows]==ids,"worker occurrence order")
    prev=-1
    for r in rows:
        require(r["status"] in ("review","unresolved","conflict"),"worker state")
        if r["status"]=="review":
            s,e,d=r["start"],r["end"],r["display_at"]
            require(all(math.isfinite(v) for v in (s,e,d)) and prev<s<e<=len(y)/SR and abs(d-max(0,s-1))<=1e-8,"worker timing invariant");prev=s
    n=sum(r["status"]=="review" for r in rows)
    require(n==result["proposed"],"worker count")
    return out("timing_review_ready" if n==len(ids) else "timing_partial_review" if n else "timing_unresolved",association=match,pair_id=p["pair_id"],reference_id=a["video_id"],reference_sha256=a["sha256"],reference_annotation_sha256=a["annotations_sha256"],proposed=n,total=len(ids),review=result)
def main():
    ap=argparse.ArgumentParser();ap.add_argument("manifest");ap.add_argument("output");o=ap.parse_args()
    f=pathlib.Path(o.manifest).resolve(strict=True);require(f.stat().st_size<=2_000_000,"manifest limit")
    d=json.loads(f.read_text(encoding="utf-8"),object_pairs_hook=pairs_unique)
    result=bound_review(f.parent,d)
    with pathlib.Path(o.output).open("x",encoding="utf-8") as h:json.dump(result,h,allow_nan=False,indent=2)
if __name__=="__main__":main()
