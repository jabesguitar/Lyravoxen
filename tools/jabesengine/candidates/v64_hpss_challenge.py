"""V64 challenge: real CC BY vocal/guitar stems, known timing, controlled interference.
Not independent recording or Portuguese lyric ground truth."""
import json,sys,pathlib,time
import numpy as np
from scipy.io import wavfile
from scipy import signal
from v61_short_recovery import ShortBackingMatcher,prepare,rate
from v62_percussion_recovery import percussion
root=pathlib.Path(sys.argv[1])
def read(name):
    sr,x=wavfile.read(root/(name+".wav"))
    assert sr==rate and x.ndim==1 and x.dtype==np.int16
    return x.astype(np.float64)/32768
v,g=read("vocal"),read("guitar")
n=min(len(v),len(g));v=v[:n];g=g[:n]
assert n>160*rate
# Fixed independent timing windows and voice gain stress levels.
starts=[12.,36.,60.,84.,108.,132.,148.]
def evaluate(x,y,fn,expected):
    m=ShortBackingMatcher(prepare(fn(y),rate));ref=prepare(fn(x),rate)
    rows=[]
    for s in starts:
        h=m.match(ref,s)
        e=abs(h["playbackStart"]-s-expected)*1000 if h and expected is not None else None
        rows.append(dict(start=s,accepted=h is not None,errorMs=e))
    return rows
rows=[]
for gain in (2.,8.,16.):
    x=g+gain*v
    for name,fn in (("raw",lambda a:a),("hpss",percussion)):
        t=time.perf_counter()
        pos=evaluate(x,np.r_[np.zeros(2*rate),g],fn,2.)
        neg=evaluate(x,g[::-1].copy(),fn,None)
        rows.append(dict(gain=gain,method=name,attempts=len(pos),correct=sum(q["accepted"] and q["errorMs"]<=250 for q in pos),wrong=sum(q["accepted"] and q["errorMs"]>250 for q in pos),falseAccepts=sum(q["accepted"] for q in neg),seconds=time.perf_counter()-t))
for q in rows:print("V64_CHALLENGE",json.dumps(q),flush=True)
summary={m:dict(correct=sum(q["correct"] for q in rows if q["method"]==m),wrong=sum(q["wrong"] for q in rows if q["method"]==m),falseAccepts=sum(q["falseAccepts"] for q in rows if q["method"]==m),attempts=sum(q["attempts"] for q in rows if q["method"]==m)) for m in ("raw","hpss")}
print("V64_SUMMARY",json.dumps(summary),flush=True)
pathlib.Path("v64-hpss-challenge.json").write_text(json.dumps(dict(summary=summary,rows=rows,realStemTruth=True,controlledMix=True,independentRecording=False,automaticProjection=False)))
assert summary["hpss"]["correct"]>summary["raw"]["correct"] and summary["hpss"]["wrong"]==0 and summary["hpss"]["falseAccepts"]==0
