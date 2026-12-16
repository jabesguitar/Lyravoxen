"""Real PT-BR published phrase timing transfer on independently edited targets.
Reports timing only; no lyric text, no media publication or automatic projection."""
import json, os, pathlib, subprocess, sys, wave
import numpy as np
from shared_backing_matcher import prepare, SharedBackingMatcher

root=pathlib.Path(sys.argv[1])
lane=sys.argv[2]
rate=4410
def read(p):
    with wave.open(str(p),"rb") as f:
        if f.getnchannels()!=1 or f.getsampwidth()!=2: raise ValueError("PCM format")
        return prepare(np.frombuffer(f.readframes(f.getnframes()),dtype="<i2"),f.getframerate())
vocal=read(root/"vocal.wav")
backing=read(root/"instrumental.wav")
timing=json.loads((root/"timing.json").read_text())
lines=[]
for stanza in timing["stanzas"]:
    for line in stanza["lines"]:
        if not line: continue
        a=min(w["t"] for w in line)
        b=max(w["t"]+w["d"] for w in line)
        if not np.isfinite([a,b]).all() or not 0<=a<b:raise ValueError("invalid timing")
        lines.append(dict(id=len(lines)+1,start=a,end=b))
# A control matches the original accompaniment to itself; the vocal source is
# independently matched to both original and transformed accompaniment.
def transformed(x):
    if lane=="baseline":return x
    if lane=="delay":return np.r_[np.zeros(2*rate),x]
    if lane=="cut":return np.r_[x[:60*rate],x[70*rate:]]
    if lane=="negative":return x[::-1].copy()
    raise ValueError("unknown lane")
target=transformed(backing)
base=SharedBackingMatcher(backing)
dest=SharedBackingMatcher(target)
rows=[]
for line in lines:
    a,b=line["start"],line["end"]
    # Each phrase must fit entirely inside an independently verified 6s window.
    s=max(0,int(np.floor(a)))
    if b>s+6 or s+6>len(vocal)/rate:
        rows.append({**line,"status":"outside_window"});continue
    m=base.match(vocal,s)
    n=dest.match(vocal,s)
    row={**line,"window":s,"baseline":m,"target":n}
    if lane=="negative":
        row["status"]="negative_accepted" if n else "negative_rejected"
    elif m is None:
        row["status"]="baseline_unresolved"
    else:
        p=m["playbackStart"]
        e=m["playbackEnd"]
        if lane=="cut" and p<70 and e>60:
            row["status"]="removed_or_crossing";row["unexpected"]=n is not None
        elif n is None:row["status"]="target_unresolved"
        else:
            expected=2 if lane=="delay" else -10 if lane=="cut" and p>=70 else 0
            residual=abs(n["playbackStart"]-p-expected)*1000
            row["status"]="mapped";row["relative_error_ms"]=residual
    rows.append(row)
out=dict(lane=lane,lines=len(lines),source="publisher automatic lyric timing",
         independent_human_ground_truth=False,automatic_projection=False,rows=rows)
pathlib.Path("real-phrase-evidence.json").write_text(json.dumps(out))
