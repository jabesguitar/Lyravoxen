"""V66 alternate recurrent neural separator, compared with immutable V65 evidence."""
import json,sys,pathlib,time
import numpy as np
from scipy.io import wavfile
from scipy import signal
import torch,torchaudio
from v61_short_recovery import ShortBackingMatcher,prepare,rate
from v62_percussion_recovery import percussion
root=pathlib.Path(sys.argv[1]); shard=int(sys.argv[2])
torch.set_num_threads(2)
def read(name):
    sr,x=wavfile.read(root/(name+".wav"))
    assert sr==rate and x.ndim==1 and x.dtype==np.int16
    return x.astype(np.float32)/32768
v,g=read("vocal"),read("guitar")
n=min(len(v),len(g));v=v[:n];g=g[:n]
assert n>160*rate
starts=[12.,24.,36.,48.,60.,72.,84.,96.,108.,120.,132.,148.]
gain=[2.,4.,8.,16.][shard]
x=g+gain*v

import openunmix,hashlib
old=json.loads(pathlib.Path(sys.argv[3]).read_text())
assert old["gain"]==gain and old["summary"]["cascade"]["positive"]==47 and old["summary"]["cascade"]["wrong"]==0 and old["summary"]["cascade"]["falseAccepts"]==0
prior={(q["lane"],q["start"]):q for q in old["rows"] if q["method"]=="cascade"}
assert len(prior)==73
# Official vocals UMX-HQ checkpoint, single source plus residual, no remote code.
p=pathlib.Path(sys.argv[4]);digest=hashlib.sha256(p.read_bytes()).hexdigest()
assert digest.startswith("b62c91ce")
model=openunmix.umxhq(targets=["vocals"],residual=True,niter=0,device="cpu",pretrained=False).eval()
state=torch.load(p,map_location="cpu",weights_only=True)
# Official legacy checkpoint contains only these obsolete non-learned buffers.
# Validate them, then require every trainable weight and remaining buffer strictly.
expected=set(model.target_models["vocals"].state_dict())
extra=set(state)-expected
allowed={"sample_rate","stft.window","transform.0.window"}
assert extra<=allowed,sorted(extra-allowed)
if "sample_rate" in extra:
    assert state["sample_rate"].numel()==1 and float(state["sample_rate"].item())==44100.
for key in extra-{"sample_rate"}:
    w=state[key]
    assert w.numel()==4096 and torch.isfinite(w).all()
    assert torch.allclose(w.reshape(-1),torch.hann_window(4096,dtype=w.dtype),atol=1e-5,rtol=1e-5)
model.target_models["vocals"].load_state_dict({k:v for k,v in state.items() if k not in extra},strict=True)
print("V66_CHECKPOINT_COMPAT",json.dumps(dict(removedLegacyBuffers=sorted(extra),strictLearnedWeights=True)),flush=True)
def separate(x):
    y=signal.resample_poly(x,2,1).astype(np.float32)
    width=441000;stride=352800;overlap=width-stride
    accum=np.zeros(len(y),np.float32);weights=np.zeros(len(y),np.float32)
    for start in range(0,len(y),stride):
        seg=y[start:start+width];length=len(seg)
        if length<width:seg=np.pad(seg,(0,width-length))
        inp=torch.from_numpy(np.stack([seg,seg]))[None]
        with torch.inference_mode():
            z=model(inp)
            out=model.to_dict(z)["residual"][0].mean(dim=0).cpu().numpy()[:length]
        w=np.ones(length,np.float32)
        if start:w[:min(overlap,length)]=np.linspace(0,1,min(overlap,length),dtype=np.float32)
        if start+length<len(y):w[-overlap:]=np.linspace(1,0,overlap,dtype=np.float32)
        accum[start:start+length]+=out*w;weights[start:start+length]+=w
    assert np.all(weights>0)
    z=signal.resample_poly(accum/weights,1,2)[:len(x)]
    assert len(z)==len(x) and np.isfinite(z).all()
    return z
t=time.perf_counter(); separated=separate(x);seconds=time.perf_counter()-t
ref=prepare(separated,rate);rows=[]
for lane in ("delay0","delay2","delay5","reverse","silence","cut"):
    if lane.startswith("delay"):y=np.r_[np.zeros(int(lane[-1])*rate),g]
    elif lane=="reverse":y=g[::-1].copy()
    elif lane=="silence":y=np.zeros_like(g)
    else:y=np.r_[g[:80*rate],g[90*rate:]]
    matcher=ShortBackingMatcher(prepare(y,rate))
    for s in starts+([78.] if lane=="cut" else []):
        prev=prior[(lane,s)]
        truth=s+int(lane[-1]) if lane.startswith("delay") else (s if lane=="cut" and s+4<=80 else s-10 if lane=="cut" and s>=90 else None)
        assert prev["positive"]==(truth is not None)
        h=matcher.match(ref,s);error=abs(h["playbackStart"]-truth)*1000 if h and truth is not None else None
        correct=h is not None and error is not None and error<=250
        # Existing qualified proposal takes precedence; only fill rejected cases.
        combined=prev["correct"] or (not prev["accepted"] and correct)
        rows.append(dict(lane=lane,start=s,positive=truth is not None,priorAccepted=prev["accepted"],priorCorrect=prev["correct"],accepted=h is not None,correct=correct,errorMs=error,combinedCorrect=combined,combinedAccepted=prev["accepted"] or h is not None))
report=dict(gain=gain,positive=sum(q["positive"] for q in rows),priorCorrect=sum(q["priorCorrect"] for q in rows),umxCorrect=sum(q["correct"] for q in rows),combinedCorrect=sum(q["combinedCorrect"] for q in rows),newCorrect=sum(q["combinedCorrect"] and not q["priorCorrect"] for q in rows),wrong=sum(q["positive"] and q["combinedAccepted"] and not q["combinedCorrect"] for q in rows),falseAccepts=sum(not q["positive"] and q["combinedAccepted"] for q in rows),seconds=seconds,weightSha256=digest,independentLyrics=False,automaticProjection=False)
pathlib.Path("v66-"+str(shard)+".json").write_text(json.dumps(dict(report=report,rows=rows),allow_nan=False))
print("V66_MATRIX",json.dumps(report),flush=True)
assert report["wrong"]==0 and report["falseAccepts"]==0
