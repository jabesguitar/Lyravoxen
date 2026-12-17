"""V65 real-stem stress matrix: baseline, HPSS, neural, selective cascade.
Known edit clock, not lyric ground truth. No media published."""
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
# Load the neural bundle once per shard, separate overlapping 10s chunks
# with crossfades and preserve the input sample clock.
model=torchaudio.pipelines.HDEMUCS_HIGH_MUSDB_PLUS.get_model().eval()
assert list(model.sources)==["drums","bass","other","vocals"]
def separate(x):
    y=signal.resample_poly(x,2,1).astype(np.float32)
    width=441000; stride=352800; overlap=width-stride
    accum=np.zeros(len(y),np.float32); weights=np.zeros(len(y),np.float32)
    for start in range(0,len(y),stride):
        seg=y[start:start+width]; length=len(seg)
        if length<width:seg=np.pad(seg,(0,width-length))
        inp=torch.from_numpy(np.stack([seg,seg]))[None]
        with torch.inference_mode():out=model(inp)[0,:3].sum(dim=0).mean(dim=0).cpu().numpy()[:length]
        w=np.ones(length,np.float32)
        if start:w[:min(overlap,length)]=np.linspace(0,1,min(overlap,length),dtype=np.float32)
        if start+length<len(y):w[-overlap:]=np.linspace(1,0,overlap,dtype=np.float32)
        accum[start:start+length]+=out*w;weights[start:start+length]+=w
    assert np.all(weights>0)
    z=signal.resample_poly(accum/weights,1,2)[:len(x)]
    assert len(z)==len(x) and np.isfinite(z).all()
    return z
# No target truth used in selection; truth only in the evaluator.
t=time.perf_counter(); neural=separate(x); neural_seconds=time.perf_counter()-t
t=time.perf_counter(); hp=percussion(x); hg=percussion(g); hpss_seconds=time.perf_counter()-t
reps={"raw":prepare(x,rate),"hpss":prepare(hp,rate),"neural":prepare(neural,rate)}
target_reps={"raw":g,"hpss":hg,"neural":g}
rows=[]
for lane in ("delay0","delay2","delay5","reverse","silence","cut"):
    # Cut 10s at 80s; reject the crossing 78-82 interval explicitly in evaluator.
    def edit(y):
        if lane.startswith("delay"):return np.r_[np.zeros(int(lane[-1])*rate),y]
        if lane=="reverse":return y[::-1].copy()
        if lane=="silence":return np.zeros_like(y)
        return np.r_[y[:80*rate],y[90*rate:]]
    matchers={m:ShortBackingMatcher(prepare(edit(y),rate)) for m,y in target_reps.items()}
    test_starts=starts+[78.] if lane=="cut" else starts
    for s in test_starts:
        hits={m:matchers[m].match(q,s) for m,q in reps.items()}
        chosen=next((m for m in ("raw","hpss","neural") if hits[m] is not None),None)
        hits["cascade"]=hits[chosen] if chosen else None
        truth=None
        if lane.startswith("delay"):truth=s+int(lane[-1])
        elif lane=="cut":
            if s+4<=80:truth=s
            elif s>=90:truth=s-10
        for method,h in hits.items():
            e=abs(h["playbackStart"]-truth)*1000 if h and truth is not None else None
            rows.append(dict(gain=gain,lane=lane,start=s,method=method,positive=truth is not None,accepted=h is not None,correct=h is not None and e is not None and e<=250,errorMs=e,route=chosen if method=="cascade" else method))
summary={}
for m in ("raw","hpss","neural","cascade"):
    rr=[q for q in rows if q["method"]==m]
    summary[m]=dict(tests=len(rr),positive=sum(q["positive"] for q in rr),correct=sum(q["correct"] for q in rr),wrong=sum(q["positive"] and q["accepted"] and not q["correct"] for q in rr),falseAccepts=sum(not q["positive"] and q["accepted"] for q in rr))
report=dict(gain=gain,summary=summary,neuralSeconds=neural_seconds,hpssSeconds=hpss_seconds,realStemTruth=True,controlledEdits=True,independentLyrics=False,automaticProjection=False,rows=rows)
pathlib.Path("v65-"+str(shard)+".json").write_text(json.dumps(report,allow_nan=False))
print("V65_MATRIX",json.dumps({k:v for k,v in report.items() if k!="rows"}),flush=True)
# Fail safety, not a forced gain on every shard.
assert summary["cascade"]["wrong"]==0 and summary["cascade"]["falseAccepts"]==0
