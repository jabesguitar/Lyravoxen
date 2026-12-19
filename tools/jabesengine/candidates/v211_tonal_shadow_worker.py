"""V211 review-only shadow adapter. No changes to the existing receipt or player.
Use only explicitly authorized local inputs. No target truth used.
Structural functions retained from V207 qualified experiment.
"""
import argparse,json,pathlib,re,hashlib
import numpy as np
from scipy.io import wavfile
from v203_tonal_clock_alignment import compare,extract,SR,FR
from private_pair_batch import local_file,digest,lines

def guarded(ref,target,anchors,base):
    if not base['proposals']:
        return [None]*len(anchors), []
    c1,_=extract(ref); c2,_=extract(target)
    c2=np.roll(c2,base['rotation'],axis=0)
    out=[]; audit=[]
    offsets=np.arange(-50,51,5)
    for anchor,p in zip(anchors,base['proposals']):
        ri=np.rint(anchor*FR+offsets).astype(int)
        if ri.min()<0 or ri.max()>=c1.shape[1]:
            out.append(None);audit.append({'reason':'reference_boundary'});continue
        q=c1[:,ri]
        centers=np.arange(0,c2.shape[1],5)
        best=np.full(centers.shape,-1.,dtype=float)
        for rate in (.85,.9,.95,1.,1.05,1.1,1.15):
            ti=np.rint(centers[:,None]+offsets[None,:]*rate).astype(int)
            valid=(ti[:,0]>=0)&(ti[:,-1]<c2.shape[1])
            idx=ti[valid]
            if len(idx):
                sims=np.sum(c2[:,idx]*q[:,None,:],axis=0)
                best[valid]=np.maximum(best[valid],np.mean(sims,axis=1))
        near=np.abs(centers/FR-p)<=.20
        other=np.abs(centers/FR-p)>=.75
        local=float(np.max(best[near])) if np.any(near) else -1.
        alternative=float(np.max(best[other])) if np.any(other) else -1.
        # Fixed developmental guard. Not a formal acceptance threshold.
        accept=local>=.85 and local-alternative>=.035
        out.append(float(p) if accept else None)
        audit.append(dict(proposed=float(p),local=local,alternative=alternative,accepted=bool(accept)))
    return out,audit
# Recover only when global comparison abstained; require unique local evidence,
# shared rotation and monotonic agreement across at least four anchors.
def recover(ref,target,anchors,allow_cut=False):
    r=extract(ref); t=extract(target)
    if r is None or t is None:return [None]*len(anchors)
    c1,_=r;c2,_=t
    offsets=np.arange(-50,51,5)
    centers=np.arange(0,c2.shape[1],2)
    hypotheses=[]
    for shift in range(12):
        c=np.roll(c2,shift,axis=0)
        result=[]
        for anchor in anchors:
            ri=np.rint(anchor*FR+offsets).astype(int)
            if ri.min()<0 or ri.max()>=c1.shape[1]:
                result.append(None);continue
            q=c1[:,ri]
            best=np.full(centers.shape,-1.)
            for rate in (.85,.9,.95,1.,1.05,1.1,1.15):
                ti=np.rint(centers[:,None]+offsets[None,:]*rate).astype(int)
                valid=(ti[:,0]>=0)&(ti[:,-1]<c.shape[1])
                idx=ti[valid]
                if len(idx):best[valid]=np.maximum(best[valid],np.mean(np.sum(c[:,idx]*q[:,None,:],axis=0),axis=1))
            k=int(np.argmax(best))
            other=np.abs(centers-centers[k])>=.75*FR
            alt=float(np.max(best[other])) if np.any(other) else -1.
            result.append((float(centers[k]/FR),float(best[k])) if best[k]>=.90 and best[k]-alt>=.035 else None)
        present=[(i,z) for i,z in enumerate(result) if z is not None]
        if len(present)<4:continue
        if any(b[1][0]<=a[1][0] for a,b in zip(present,present[1:])):continue
        slopes=[(b[1][0]-a[1][0])/(anchors[b[0]]-anchors[a[0]]) for a,b in zip(present,present[1:])]
        anomalies=[i for i,v in enumerate(slopes) if v<.70 or v>1.40]
        if anomalies:
            if not allow_cut or len(anomalies)!=1:continue
            i=anomalies[0]
            # A single deletion must be bracketed by >=2 unique anchors
            # on both sides and ordinary slope on every other interval.
            if i<1 or len(present)-i-1<2 or slopes[i]<.20 or slopes[i]>=.70:continue
            left,right=present[i],present[i+1]
            # Require an omitted reference anchor within the discontinuity.
            if right[0]-left[0]<2:continue
            deleted=(anchors[right[0]]-anchors[left[0]])-(right[1][0]-left[1][0])
            if not .6<=deleted<=6.:continue
        hypotheses.append((len(present),float(np.mean([z[1] for _,z in present])),result))
    if not hypotheses:return [None]*len(anchors)
    hypotheses.sort(key=lambda h:(h[0],h[1]),reverse=True)
    n,score,result=hypotheses[0]
    if len(hypotheses)>1 and hypotheses[1][0]==n and score-hypotheses[1][1]<.03:return [None]*len(anchors)
    return [z[0] if z else None for z in result]

def pcm(root,entry):
    path=local_file(root,entry["wav"])
    if path.stat().st_size>15_000_000:raise ValueError("bounded audio")
    h=digest(path)
    if h!=entry["sha256"].lower():raise ValueError("audio hash mismatch")
    rate,x=wavfile.read(path)
    if digest(path)!=h or rate!=SR or x.ndim!=1 or x.dtype!=np.int16 or not 6*SR<=len(x)<=330*SR:
        raise ValueError("invalid PCM")
    return x.astype(np.float64)/32768

def shadow(root,p):
    a,b=p["reference"],p["target"]
    if any(not re.fullmatch(r"[A-Za-z0-9_-]{11}",z["video_id"]) for z in (a,b)) or a["video_id"]==b["video_id"] or a["sha256"]==b["sha256"]:
        raise ValueError("pair identity")
    x,y=pcm(root,a),pcm(root,b)
    _,ref=lines(root,a,len(x)/SR)
    if len(ref)>100:raise ValueError("shadow card limit")
    keys=list(ref)
    anchors=np.array([ref[k][0] for k in keys])
    base=compare(x,y,anchors)
    points,_=guarded(x,y,anchors,base)
    if not base["proposals"]:
        points=recover(x,y,anchors)
        if not any(t is not None for t in points):points=recover(x,y,anchors,allow_cut=True)
    result=[]
    for k,t in zip(keys,points):
        if t is not None and (not np.isfinite(t) or not 0<=t<=len(y)/SR):raise ValueError("invalid point")
        result.append(dict(line_id=k,proposed_start=t,status="shadow" if t is not None else "unresolved"))
    return dict(schema="lyravoxen-tonal-shadow-v1",pair_id=p["pair_id"],reference_id=a["video_id"],target_id=b["video_id"],target_sha256=b["sha256"],reference_annotation_sha256=a["annotations_sha256"],duration=len(y)/SR,rows=result,automatic_projection=False,target_truth_used=False,requires_review=True,eligible_for_existing_review_bridge=False)

def main():
    ap=argparse.ArgumentParser();ap.add_argument("manifest");ap.add_argument("output");args=ap.parse_args()
    f=pathlib.Path(args.manifest).resolve(strict=True)
    if f.stat().st_size>2_000_000:raise ValueError("manifest limit")
    d=json.loads(f.read_text(encoding="utf-8"))
    if d.get("authorized_local_inputs") is not True or len(d["pairs"])!=1:raise ValueError("explicit single authorized pair required")
    report=shadow(f.parent,d["pairs"][0])
    pathlib.Path(args.output).write_text(json.dumps(report,indent=2,allow_nan=False),encoding="utf-8")
if __name__=="__main__":main()
