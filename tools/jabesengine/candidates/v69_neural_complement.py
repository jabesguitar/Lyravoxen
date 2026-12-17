"""V69 only unaccepted V65 positives plus all negative controls; four complementary lots.
Two official checkpoints and residual variant, no learned threshold relaxation.
Real stems with controlled edits, not independent lyric truth."""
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
gain=[8.,16.,8.,16.][shard]
x=g+gain*v

prior_doc=json.loads(pathlib.Path(sys.argv[3]).read_text())
assert prior_doc["gain"]==gain
prior={(q["lane"],q["start"]):q for q in prior_doc["rows"] if q["method"]=="cascade"}
assert len(prior)==73 and prior_doc["summary"]["cascade"]["wrong"]==0 and prior_doc["summary"]["cascade"]["falseAccepts"]==0
bundle=torchaudio.pipelines.HDEMUCS_HIGH_MUSDB if shard<2 else torchaudio.pipelines.HDEMUCS_HIGH_MUSDB_PLUS
model=bundle.get_model().eval()
assert list(model.sources)==["drums","bass","other","vocals"]
def separate(x):
    y=signal.resample_poly(x,2,1).astype(np.float32)
    width=441000; stride=352800; overlap=width-stride
    accum=np.zeros(len(y),np.float32); weights=np.zeros(len(y),np.float32)
    for start in range(0,len(y),stride):
        seg=y[start:start+width]; length=len(seg)
        if length<width:seg=np.pad(seg,(0,width-length))
        inp=torch.from_numpy(np.stack([seg,seg]))[None]
        with torch.inference_mode():
            stems=model(inp)[0]
            if shard<2:
                out=stems[:3].sum(dim=0).mean(dim=0).cpu().numpy()[:length]
            else:
                out=(inp[0]-stems[3]).mean(dim=0).cpu().numpy()[:length]
        w=np.ones(length,np.float32)
        if start:w[:min(overlap,length)]=np.linspace(0,1,min(overlap,length),dtype=np.float32)
        if start+length<len(y):w[-overlap:]=np.linspace(1,0,overlap,dtype=np.float32)
        accum[start:start+length]+=out*w;weights[start:start+length]+=w
    assert np.all(weights>0)
    z=signal.resample_poly(accum/weights,1,2)[:len(x)]
    assert len(z)==len(x) and np.isfinite(z).all()
    return z

t=time.perf_counter()
ref=prepare(separate(x),rate)
elapsed=time.perf_counter()-t
rows=[]
for lane in ("delay0","delay2","delay5","reverse","silence","cut"):
    if lane.startswith("delay"):y=np.r_[np.zeros(int(lane[-1])*rate),g]
    elif lane=="reverse":y=g[::-1].copy()
    elif lane=="silence":y=np.zeros_like(g)
    else:y=np.r_[g[:80*rate],g[90*rate:]]
    m=ShortBackingMatcher(prepare(y,rate))
    for s in starts+([78.] if lane=="cut" else []):
        p=prior[(lane,s)]
        if p["accepted"]:continue
        truth=s+int(lane[-1]) if lane.startswith("delay") else (s if lane=="cut" and s+4<=80 else s-10 if lane=="cut" and s>=90 else None)
        assert p["positive"]==(truth is not None)
        h=m.match(ref,s)
        error=abs(h["playbackStart"]-truth)*1000 if h and truth is not None else None
        rows.append(dict(lane=lane,start=s,positive=truth is not None,accepted=h is not None,correct=h is not None and error is not None and error<=250,errorMs=error))
r=dict(shard=shard,gain=gain,method="musdb_sum" if shard<2 else "plus_vocal_residual",attempted=len(rows),positive=sum(q["positive"] for q in rows),newCorrect=sum(q["correct"] for q in rows),wrong=sum(q["positive"] and q["accepted"] and not q["correct"] for q in rows),falseAccepts=sum(not q["positive"] and q["accepted"] for q in rows),seconds=elapsed,independentLyrics=False,automaticProjection=False)
pathlib.Path("v69-"+str(shard)+".json").write_text(json.dumps(dict(report=r,rows=rows),allow_nan=False))
print("V69_MATRIX",json.dumps(r),flush=True)
assert r["wrong"]==0 and r["falseAccepts"]==0
