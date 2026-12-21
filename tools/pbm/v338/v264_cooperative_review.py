"""Cooperative acoustic recovery for the existing blind review contract.
Existing accepted cues are kept; fill only unresolved rows with local waveform
plus independent tonal agreement. Explicit local audio and reference annotations
are required; no target truth, network, or automatic projection."""
import json,sys,math,re
from pathlib import Path
import numpy as np
from blind_phrase_draft import propose
from private_pair_batch import lines,load_audio
from v211_tonal_shadow_worker import pcm
from v98_verified_backing import VerifiedBackingMatcher
from v203_tonal_clock_alignment import compare
from shared_backing_matcher import prepare

def cooperative(root,p,keys,anchor_pairs=(),dense_only=False):
    a,b=p["reference"],p["target"]
    if a["video_id"]==b["video_id"] or a["sha256"]==b["sha256"]:raise ValueError("pair identity")
    x,y=pcm(root,a),pcm(root,b)
    _,ref=lines(root,a,len(x)/22050)
    if not 1<=len(ref)<=100 or any(k not in ref for k in keys):raise ValueError("inventory")
    if not keys:return {}
    points=sorted(set(t for k in keys for t in ref[k]))
    if dense_only:
        from v283_dense_worker import prediction
        pred=prediction(x,y,ref,keys,anchor_pairs)
        if not pred:return {}
    else:
        tonal=compare(x,y,points)
        if tonal["status"]!="candidate":return {}
        pred=dict(zip(points,tonal["proposals"]))
    q=prepare(x,22050);m=VerifiedBackingMatcher(prepare(y,22050))
    cache={}
    def local(t):
        hits=[]
        for sec in range(max(0,math.floor(t)-8),min(math.floor(len(q)/4410)-6,math.ceil(t)+8)+1):
            if sec not in cache:cache[sec]=m.match(q,float(sec))
            if cache[sec]:hits.append(cache[sec])
        valid=[]
        for h in hits:
            if not h["referenceStart"]<=t<=h["referenceEnd"]:continue
            da=h["playbackStart"]-h["referenceStart"]
            for j in hits:
                if not (h["referenceEnd"]<=j["referenceStart"] or j["referenceEnd"]<=h["referenceStart"]):continue
                if min(abs(t-j["referenceStart"]),abs(t-j["referenceEnd"]))>8:continue
                db=j["playbackStart"]-j["referenceStart"]
                if abs(da-db)<=.10:valid.append((da,h,j))
        if not valid:return None
        offsets=[v[0] for v in valid]
        if max(offsets)-min(offsets)>.10:return None
        point=t+float(np.median(offsets))
        if abs(point-pred[t])>.25:return None
        _,h,j=max(valid,key=lambda z:min(z[1]["heldout"],z[2]["heldout"]))
        return point,h,j
    out={}
    for k in keys:
        s,e=ref[k]
        if s not in pred or e not in pred:continue
        a1,b1=local(s),local(e)
        if not a1 or not b1 or not 0<=a1[0]<b1[0]<=len(y)/22050:continue
        hits=a1[1:]+b1[1:]
        out[k]=dict(line_id=k,status="review",start=a1[0],end=b1[0],display_at=max(0,a1[0]-1),
            discovery=min(h["discovery"] for h in hits),heldout=min(h["heldout"] for h in hits),
            margin=min(h["margin"] for h in hits),method="cooperative_dense_waveform" if dense_only else "cooperative_local_tonal",agreement_seconds=max(abs(a1[0]-pred[s]),abs(b1[0]-pred[e])))
    return out

def review(root,p):
    base=propose(root,p)
    baseline_rows=[dict(r) for r in base["rows"] if r["status"]=="review"]
    missing=[r["line_id"] for r in base["rows"] if r["status"]=="unresolved"]
    if not missing:
        base['v338']=dict(version='V338',invoked=False,recovered=0,eligible=0,projectionAuthority=False,reason='baseline_complete')
        return base
    try:extra=cooperative(root,p,missing)
    except (ValueError,OSError,ImportError,RuntimeError):extra={}
    rows=base["rows"];changed=0
    for i,r in enumerate(rows):
        if r["line_id"] not in extra or r["status"]!="unresolved":continue
        v=extra[r["line_id"]]
        prev=next((z["start"] for z in reversed(rows[:i]) if z["status"]=="review"),-1)
        after=next((z["start"] for z in rows[i+1:] if z["status"]=="review"),float("inf"))
        if prev<v["start"]<after:rows[i]=v;changed+=1
    base["cooperative_recovered"]=changed
    # Only original waveform-confirmed baseline rows are anchor witnesses.
    pending=[r["line_id"] for r in rows if r["status"]=="unresolved"]
    dense={}
    if pending:
        try:
            from v283_dense_worker import anchors_from_base
            anchors=anchors_from_base(root,p,baseline_rows)
            if len(anchors)>=2:dense=cooperative(root,p,pending,anchors,dense_only=True)
        except (ValueError,OSError,ImportError,RuntimeError):dense={}
    n=0
    for i,r in enumerate(rows):
        if r["status"]!="unresolved" or r["line_id"] not in dense:continue
        v=dense[r["line_id"]]
        prev=next((z["start"] for z in reversed(rows[:i]) if z["status"]=="review"),-1)
        after=next((z["start"] for z in rows[i+1:] if z["status"]=="review"),float("inf"))
        if prev<v["start"]<after:rows[i]=v;n+=1
    base["dense_recovered"]=n
    base["proposed"]=sum(r["status"]=="review" for r in rows)
    from v338_bass_rhythm_review import augment
    return augment(root,p,base,baseline_rows)

def main():
    f=Path(sys.argv[1]).resolve(strict=True)
    if f.stat().st_size>2_000_000:raise ValueError("manifest limit")
    d=json.loads(f.read_text(encoding="utf-8"))
    if d.get("authorized_local_inputs") is not True or len(d["pairs"])!=1:raise ValueError("single authorized pair")
    result=review(f.parent,d["pairs"][0])
    Path(sys.argv[2]).write_text(json.dumps([result],allow_nan=False),encoding="utf-8")
if __name__=="__main__":main()
