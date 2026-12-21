"""V379 review-only route contract. No fallback across annotation types.
Routing metadata is hash-bound, not evidence of musical identity.
The selected specialist must independently verify the pair.
"""
import json,math,re,sys
from pathlib import Path
import hashlib

def sha_bytes(b):return hashlib.sha256(b).hexdigest()

def read_meta(root,p):
    a,b=p["reference"],p["target"]
    if any(not re.fullmatch(r"[A-Za-z0-9_-]{11}",v["video_id"]) for v in (a,b)):
        raise ValueError("pair identity")
    if a["video_id"]==b["video_id"] or a["sha256"].lower()==b["sha256"].lower():
        raise ValueError("identical pair")
    for v in (a,b):
        if not re.fullmatch(r"[a-fA-F0-9]{64}",v["sha256"]):raise ValueError("audio hash")
    path=(root/a["annotations"]).resolve(strict=True)
    if not path.is_relative_to(root) or not path.is_file() or path.stat().st_size>2_000_000:
        raise ValueError("annotation path or size")
    raw=path.read_bytes()
    if sha_bytes(raw)!=a["annotations_sha256"].lower():raise ValueError("annotation identity")
    def pairs(items):
        out={}
        for k,v in items:
            if k in out:raise ValueError("duplicate JSON key")
            out[k]=v
        return out
    meta=json.loads(raw,object_pairs_hook=pairs)
    if meta["recording_id"]!=a["video_id"]:raise ValueError("recording identity")
    duration=float(a["duration_seconds"])
    if not math.isfinite(duration) or not 6<=duration<=600:raise ValueError("duration")
    rows=meta["lines"]
    if not isinstance(rows,list) or not 1<=len(rows)<=5000:raise ValueError("line inventory")
    ids=[];prev=-1
    for v in rows:
        k=v["line_id"];s=float(v["start"]);e=float(v["end"])
        if not isinstance(k,str) or not k or k in ids or not math.isfinite(s+e) or not 0<=s<e<=duration+.025 or s<=prev:
            raise ValueError("invalid phrase")
        ids.append(k);prev=s
    marker=meta.get("machine_estimates",False)
    if type(marker) is not bool:raise ValueError("ambiguous route marker")
    if marker:
        n=meta.get("phrase_count")
        if type(n) is not int or not 1<=n<=5000 or not set(ids)<=set(map(str,range(n))):raise ValueError("machine inventory")
        return "pt_witness",list(map(str,range(n))),set(ids)
    if "phrase_count" in meta and meta["phrase_count"]!=len(ids):raise ValueError("ambiguous cardinality")
    return "general_consensus",ids,set(ids)

def check_receipt(r,p,ids,source_ids):
    expected={"schema":"jabesengine-blind-phrase-draft-v1","pair_id":p["pair_id"],"reference_id":p["reference"]["video_id"],"target_id":p["target"]["video_id"],"target_sha256":p["target"]["sha256"],"reference_annotation_sha256":p["reference"]["annotations_sha256"]}
    if any(r.get(k)!=v for k,v in expected.items()):raise ValueError("receipt binding")
    if r.get("requires_review") is not True or r.get("automatic_projection") is not False or r.get("target_truth_used") is not False:raise ValueError("review authority")
    rows=r["rows"]
    if [v["line_id"] for v in rows]!=ids or r["total"]!=len(ids):raise ValueError("receipt inventory")
    dur=float(r["target_duration"]);target=float(p["target"]["duration_seconds"])
    if not math.isfinite(dur+target) or abs(dur-target)>.025:raise ValueError("target duration")
    last=-1;count=0
    for v in rows:
        if v["status"]=="unresolved":continue
        if v["status"]!="review" or v["line_id"] not in source_ids:raise ValueError("unwitnessed source cue")
        s,e,lead=[float(v[k]) for k in ("start","end","display_at")]
        if not math.isfinite(s+e+lead) or not 0<=s<e<=dur or s<=last or abs(lead-max(0,s-1))>1e-6:raise ValueError("timing contract")
        last=s;count+=1
    if r["proposed"]!=count:raise ValueError("receipt count")
    return r

def review(root,p,general=None,pt=None):
    root=Path(root).resolve(strict=True)
    route,ids,source_ids=read_meta(root,p)
    if route=="pt_witness":
        if pt is None:
            from pt_worker_v378 import review as pt
        r=pt(root,p)
    else:
        if general is None:
            from general_worker_v370 import review as general
        r=general(root,p)
    check_receipt(r,p,ids,source_ids)
    r["v379"]={"route":route,"review_only":True,"cross_route_fallback":False,"source_count":len(source_ids)}
    return r

def main():
    f=Path(sys.argv[1]).resolve(strict=True)
    if f.stat().st_size>2_000_000:raise ValueError("manifest limit")
    d=json.loads(f.read_text(encoding="utf-8"))
    if d.get("authorized_local_inputs") is not True or len(d["pairs"])!=1:raise ValueError("single authorized pair")
    p=d["pairs"][0];r=review(f.parent,p)
    Path(sys.argv[2]).write_text(json.dumps([r],allow_nan=False),encoding="utf-8")
    # Test instrumentation only, never production authority.
    summary=dict(pair=p["pair_id"],count=len(r["rows"]),proposed=r["proposed"],review=sum(v["status"]=="review" for v in r["rows"]),safe=r["requires_review"] and not r["automatic_projection"] and not r["target_truth_used"],route=r["v379"]["route"])
    Path(__file__).with_name("diagnostic.json").write_text(json.dumps(summary,allow_nan=False),encoding="utf-8")
if __name__=="__main__":main()
