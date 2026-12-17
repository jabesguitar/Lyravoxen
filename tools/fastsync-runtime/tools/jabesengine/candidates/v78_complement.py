"""Complementary local recovery; no downloads and no production authority."""
import hashlib,pathlib,math,os,sys,tempfile,subprocess,json
import numpy as np
from scipy import signal
from v61_short_recovery import ShortBackingMatcher,prepare
from v62_percussion_recovery import percussion
RATE=22050
def load_model(root,asset):
    import torch
    from torchaudio.models import hdemucs_high
    p=(root/asset["path"]).resolve(strict=True)
    if not p.is_relative_to(root) or not p.is_file() or p.stat().st_size>500_000_000:raise ValueError("local checkpoint required")
    with p.open("rb") as f:h=hashlib.file_digest(f,"sha256").hexdigest()
    if h!=asset["sha256"]:raise ValueError("checkpoint digest")
    torch.set_num_threads(2)
    model=hdemucs_high(sources=["drums","bass","other","vocals"]).eval()
    model.load_state_dict(torch.load(p,map_location="cpu",weights_only=True),strict=True)
    return model

def separate_local(root,asset,x):
    import torch
    model=load_model(root,asset)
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
def separate(root,asset,x):
    if asset.get("separateProcess") is not True:return separate_local(root,asset,x)
    # Fixed local venv created by the application, not an executable from the manifest.
    venv=root.parent/"neural-env"
    py=(venv/"Scripts/python.exe") if os.name=="nt" else (venv/"bin/python")
    if not py.is_file():raise ValueError("isolated neural runtime unavailable")
    if x.ndim!=1 or not 54*RATE<=len(x)<=330*RATE or not np.isfinite(x).all():raise ValueError("neural PCM")
    env=dict(os.environ,HF_HUB_OFFLINE="1",TRANSFORMERS_OFFLINE="1",PYTHONIOENCODING="utf-8",OMP_NUM_THREADS="2",OPENBLAS_NUM_THREADS="1")
    env.pop("PYTHONPATH",None)
    with tempfile.TemporaryDirectory(prefix="fastsync-neural-") as tmp:
        base=pathlib.Path(tmp);inp=base/"in.npy";out=base/"out.npy"
        np.save(inp,np.asarray(x,dtype=np.float32),allow_pickle=False)
        proc=subprocess.run([str(py),"-B",str(pathlib.Path(__file__).resolve()),"--separate",str(root),asset["path"],asset["sha256"],str(inp),str(out)],env=env,capture_output=True,timeout=300,check=False)
        if proc.returncode!=0 or not out.is_file() or out.stat().st_size>2*330*RATE*4+4096:raise ValueError("isolated neural worker failed")
        z=np.load(out,allow_pickle=False)
        if z.shape!=(2,len(x)) or z.dtype!=np.float32 or not np.isfinite(z).all():raise ValueError("isolated neural clock")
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

if __name__=="__main__":
    if len(sys.argv) not in (5,7) or sys.argv[1] not in ("--verify","--separate"):raise SystemExit(2)
    root=pathlib.Path(sys.argv[2]).resolve(strict=True);asset=dict(path=sys.argv[3],sha256=sys.argv[4])
    if sys.argv[1]=="--verify" and len(sys.argv)==5:
        import torch,torchaudio
        if torch.__version__.split("+")[0]!="2.6.0" or torchaudio.__version__.split("+")[0]!="2.6.0" or torch.version.cuda is not None:raise ValueError("expected pinned CPU runtime")
        model=load_model(root,asset)
        print(json.dumps(dict(strictLoad=True,sha256=asset["sha256"],productionApproved=False)))
    elif sys.argv[1]=="--separate" and len(sys.argv)==7:
        inp=pathlib.Path(sys.argv[5]);out=pathlib.Path(sys.argv[6])
        if inp.stat().st_size>330*RATE*4+4096:raise ValueError("neural input size")
        x=np.load(inp,allow_pickle=False)
        if x.ndim!=1 or x.dtype!=np.float32 or not 54*RATE<=len(x)<=330*RATE or not np.isfinite(x).all():raise ValueError("neural PCM")
        np.save(out,separate_local(root,asset,x).astype(np.float32),allow_pickle=False)
    else:raise SystemExit(2)
