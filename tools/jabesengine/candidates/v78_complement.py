"""Complementary local recovery; no downloads and no production authority."""
import hashlib,pathlib,math
import numpy as np
from scipy import signal
from v61_short_recovery import ShortBackingMatcher,prepare
from v62_percussion_recovery import percussion
RATE=22050
def separate(root,asset,x):
    import torch
    from torchaudio.models import hdemucs_high
    p=(root/asset["path"]).resolve(strict=True)
    if not p.is_relative_to(root) or not p.is_file() or p.stat().st_size>500_000_000:raise ValueError("local checkpoint required")
    with p.open("rb") as f:h=hashlib.file_digest(f,"sha256").hexdigest()
    if h!=asset["sha256"]:raise ValueError("checkpoint digest")
    torch.set_num_threads(2)
    model=hdemucs_high(sources=["drums","bass","other","vocals"]).eval()
    model.load_state_dict(torch.load(p,map_location="cpu",weights_only=True),strict=True)
    y=signal.resample_poly(x,2,1).astype(np.float32)
    width=441000;stride=352800;overlap=width-stride
    out=np.zeros((2,len(y)),np.float32);weights=np.zeros(len(y),np.float32)
    for start in range(0,len(y),stride):
        seg=y[start:start+width];n=len(seg)
        if n<width:seg=np.pad(seg,(0,width-n))
        inp=torch.from_numpy(np.stack([seg,seg]))[None]
        with torch.inference_mode():
            stems=model(inp)[0]
            z=torch.stack([stems[:3].sum(dim=0).mean(dim=0),stems[3].mean(dim=0)]).cpu().numpy()[:,:n]
        w=np.ones(n,np.float32)
        if start:w[:min(overlap,n)]=np.linspace(0,1,min(overlap,n),dtype=np.float32)
        if start+n<len(y):w[-overlap:]=np.linspace(1,0,overlap,dtype=np.float32)
        out[:,start:start+n]+=z*w;weights[start:start+n]+=w
    if not np.all(weights>0):raise ValueError("separation clock")
    z=signal.resample_poly(out/weights,1,2,axis=1)[:,:len(x)]
    if z.shape!=(2,len(x)) or not np.isfinite(z).all():raise ValueError("separation output")
    return z
def recover(rows,x,y,route):
    ref=prepare(x,RATE);matcher=ShortBackingMatcher(prepare(y,RATE))
    fixed=[q for q in rows if "start" in q];new=[]
    def conflict(q,p):
        return ((q["reference_end"]<=p["reference_start"] and q["end"]>p["start"]+.001) or
                (q["reference_start"]>=p["reference_end"] and q["start"]<p["end"]-.001) or
                (q["start"]<p["end"]-.001 and p["start"]<q["end"]-.001))
    for q in rows:
        if "start" in q:continue
        a,b=q["reference_start"],q["reference_end"]
        if b-a<4:continue
        starts=np.linspace(a,b-4,max(2,int(np.ceil((b-a-4)/2))+1))
        hits=[matcher.match(ref,float(s)) for s in starts]
        if not all(hits):continue
        offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
        if max(offsets)-min(offsets)>(.005 if route=="hpss_review" else .025):continue
        u=a+float(np.median(offsets));v=b+float(np.median(offsets))
        p=dict(q,status=route,start=u,end=v,display_at=max(0,u-1),needs_review=True,discovery=min(h["discovery"] for h in hits),heldout=min(h["heldout"] for h in hits),margin=min(h["margin"] for h in hits))
        if 0<=u<v<=len(y)/RATE and not any(conflict(p,z) for z in fixed):new.append(p)
    accepted={p["line_id"]:p for p in new if not any(p is not z and conflict(p,z) for z in new)}
    return [accepted.get(q["line_id"],q) for q in rows]
