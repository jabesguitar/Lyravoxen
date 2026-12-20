"""PBM: V305 decoder on controlled edits of the already pinned MEC instrumental.
Real acoustic input, artificial section order; not a lyric or independent musical truth test.
No target timings are supplied to the decoder. Do not change its thresholds.
"""
from pathlib import Path
import hashlib,json,time
import numpy as np
import librosa
from v203_tonal_clock_alignment import extract,SR,FR
from v231_untimed_structural_clock import Binding
from v286_open_arrangement import decode,spans
SHA="0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"
p=Path("media/instrumental.ogg")
assert hashlib.sha256(p.read_bytes()).hexdigest()==SHA
audio,sr=librosa.load(p,sr=SR,mono=True)
assert sr==SR and np.isfinite(audio).all() and len(audio)>=160*SR
# Predeclare distinct windows, not chosen by matching performance.
length=6
offsets={"A":34.0,"B":50.0,"C":108.0,"U":150.0}
clips={k:audio[round(a*SR):round((a+length)*SR)].astype(np.float64) for k,a in offsets.items()}
def pool(y,step):
    n=round(len(y)/SR/step)
    e=extract(y)
    if e is None:return np.zeros((n,12),dtype=float)
    c,_=e
    out=[]
    for j in range(n):
        lo=round(j*step*FR);hi=round((j+1)*step*FR)
        v=np.mean(c[:,lo:hi],axis=1)
        norm=np.linalg.norm(v)
        out.append(v/norm if norm>1e-8 else np.zeros(12))
    return np.asarray(out)
templates={k:pool(clips[k],.375) for k in ("A","B","C")}
b=Binding("MEC-controlled-edits","edited-instrumental","instrumental-templates","v309","fixed-windows")
rng=np.random.default_rng(309)
cases=[
    ("original","ABC",False,False),
    ("repeat_return","ABACB",False,False),
    ("reorder","CAB",False,False),
    ("omit","AC",False,False),
    ("gain_noise","BCAB",True,False),
    ("unknown_interior","AUC",False,True),
    ("silence","ABC",False,True),
    ("ambiguous","A",False,True),
]
rows=[]
t0=time.perf_counter()
for name,seq,noise,negative in cases:
    signal=np.concatenate([clips[k] for k in seq])
    if noise:signal=.55*signal+rng.normal(0,.002,len(signal))
    if name=="silence":signal=np.zeros_like(signal)
    ts=templates if name!="ambiguous" else {"A":templates["A"],"B":templates["A"].copy()}
    features=pool(signal,.125)
    if not negative:
        m=spans(ts[seq[0]],features,2,4)
        print("V311_SPAN "+json.dumps(dict(case=name,expected_duration=48,score=float(m[0,48]) if np.isfinite(m[0,48]) else None,admissible=int(np.sum(m[0]>=.93)))),flush=True)
    z=decode(b,ts,features,2,4)
    got=[r["section"] for r in z["sections"]]
    exact=got==list(seq) and not negative
    boundaries=[abs(r["start_frame"]*.125-i*length) for i,r in enumerate(z["sections"])] if exact else []
    within=exact and max(boundaries,default=float("inf"))<=.5
    row=dict(case=name,expected=list(seq) if not negative else None,actual=got,reason=z["reason"],
             accepted=bool(got),exact=exact,boundary_ok=within,max_boundary_seconds=max(boundaries,default=None),
             negative=negative,wrong=bool(got) and (negative or not exact),score=z["score"])
    assert not z["projectionAuthority"]
    rows.append(row);print("V311_CASE "+json.dumps(row,allow_nan=False),flush=True)
report=dict(source_sha256=SHA,source="existing MEC instrumental",real_audio=True,controlled_edits=True,
            independent_arrangements=False,humanTruth=False,projectionAuthority=False,positive_cases=5,
            exact=sum(r["exact"] for r in rows),boundary_ok=sum(r["boundary_ok"] for r in rows),
            wrong=sum(r["wrong"] for r in rows),negative_rejected=sum(r["negative"] and not r["accepted"] for r in rows),
            seconds=time.perf_counter()-t0,rows=rows)
Path("evidence").mkdir(exist_ok=True)
Path("evidence/v311.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V311_REAL_STRUCTURE "+json.dumps(report,allow_nan=False),flush=True)
# A diagnostic failure is evidence, not authority to weaken thresholds.
assert report["wrong"]==0 and report["boundary_ok"]>=4 and report["negative_rejected"]==3,report
