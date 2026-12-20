"""Independent *windows* held out from V311, same authorized recording.
Test unchanged V305/V311 decoder before packaging. Not independent songs.
No target truth supplied to decoder. No threshold tuning using holdout.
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
assert sr==SR and np.isfinite(audio).all() and len(audio)>=166*SR
# Predeclared before examining outputs; no overlap with V311 34–40,50–56,108–114,150–156.
groups=[dict(A=34,B=50,C=108,U=150),dict(A=12,B=72,C=124,U=140),dict(A=22,B=84,C=116,U=132),dict(A=4,B=42,C=92,U=160)]
def pool_old(y,step):
    n=round(len(y)/SR/step)
    e=extract(y)
    if e is None:return np.zeros((n,12),dtype=float)
    c,_=e
    out=[]
    for j in range(n):
        lo=round(j*step*FR);hi=round((j+1)*step*FR)
        v=np.mean(c[:,lo:hi],axis=1);norm=np.linalg.norm(v)
        out.append(v/norm if norm>1e-8 else np.zeros(12))
    return np.asarray(out)

def pool(y,step):
    # A single fixed pitch-class grid avoids estimating a different fractional
    # tuning from each short template and from its concatenated target.
    # Preserve decoder scores/thresholds, and pool on an identical fine grid.
    n=round(len(y)/SR/.125)
    if np.sqrt(np.mean(y*y))<1e-5:
        return np.zeros((round(len(y)/SR/step),12),dtype=float)
    c=librosa.feature.chroma_stft(y=y,sr=SR,n_fft=4096,hop_length=441,tuning=0.)
    c=librosa.util.normalize(c,norm=2,axis=0)
    out=[]
    for j in range(n):
        lo=round(j*.125*FR);hi=round((j+1)*.125*FR)
        v=np.mean(c[:,lo:hi],axis=1)
        out.append(v)
    z=np.asarray(out)
    if step==.375:
        assert len(z)%3==0
        z=z.reshape(-1,3,12).mean(axis=1)
    else:assert step==.125
    norm=np.linalg.norm(z,axis=1,keepdims=True)
    return np.divide(z,norm,out=np.zeros_like(z),where=norm>1e-8)

rows=[]
t0=time.perf_counter()
rng=np.random.default_rng(312)
for group,offsets in enumerate(groups):
    clips={k:audio[a*SR:(a+6)*SR].astype(np.float64) for k,a in offsets.items()}
    templates={k:pool(clips[k],.375) for k in "ABC"}
    b=Binding("MEC-holdout","edited-target","instrumental-template",f"v314-{group}","fixed-grid")
    # Diagnostic on each isolated source and its concatenated context.
    joined=np.concatenate([clips[k] for k in "ABC"])
    for label,pooler in [("old",pool_old),("fixed",pool)]:
        f=pooler(joined,.125)
        for idx,k in enumerate("ABC"):
            template=pooler(clips[k],.375)
            m=spans(template,f,2,4)
            v=m[idx*48,48]
            print("V314_SPAN "+json.dumps(dict(group=group,grid=label,section=k,
                exact_span_score=float(v) if np.isfinite(v) else None,
                admissible=bool(v>=.93))),flush=True)
    # Transpose and change tempo on complete individual clips, independently of decoder.
    cache={}
    for k,v in clips.items():
        for pitch,rate in [(0,1.),(-2,1.),(3,1.),(0,.9),(0,1.1),(-2,.9),(3,1.1)]:
            y=v
            if pitch:y=librosa.effects.pitch_shift(y,sr=SR,n_steps=pitch)
            if rate!=1.:y=librosa.effects.time_stretch(y,rate=rate)
            cache[k,pitch,rate]=y
    cases=[("plain","ABC",0,1.,False),("repeat","ABACB",0,1.,False),("reorder","CAB",0,1.,False),
           ("omit","AC",0,1.,False),("key_down","CAB",-2,1.,False),("key_up","ABACB",3,1.,False),
           ("slow","AC",0,.9,False),("fast","BCA",0,1.1,False),
           ("joint_slow_down","BCAB",-2,.9,False),("joint_fast_up","CAB",3,1.1,False),
           ("noise","BAC",0,1.,False),("unknown","AUC",0,1.,True),("silence","ABC",0,1.,True),
           ("ambiguous","A",0,1.,True)]
    for name,seq,pitch,rate,negative in cases:
        pieces=[cache[k,pitch,rate] for k in seq]
        expected=np.r_[0,np.cumsum([len(v)/SR for v in pieces])][:-1]
        signal=np.concatenate(pieces)
        if name=="silence":signal=np.zeros_like(signal)
        if name=="noise":signal=.55*signal+rng.normal(0,.002,len(signal))
        ts=templates if name!="ambiguous" else {"A":templates["A"],"B":templates["A"].copy()}
        z=decode(b,ts,pool(signal,.125),2,4)
        got=[r["section"] for r in z["sections"]]
        exact=got==list(seq) and not negative
        errs=[abs(r["start_frame"]*.125-float(expected[i])) for i,r in enumerate(z["sections"])] if exact else []
        row=dict(group=group,case=name,pitch=pitch,rate=rate,expected=list(seq) if not negative else None,
            actual=got,reason=z["reason"],score=z["score"],negative=negative,accepted=bool(got),
            exact=exact,wrong=bool(got) and (negative or not exact),
            max_boundary_seconds=max(errs,default=None),boundary_ok=exact and max(errs,default=float("inf"))<=.5)
        assert not z["projectionAuthority"]
        rows.append(row);print("V314_CASE "+json.dumps(row,allow_nan=False),flush=True)
pos=[r for r in rows if not r["negative"]];neg=[r for r in rows if r["negative"]]
report=dict(source_sha256=SHA,positive_cases=len(pos),exact=sum(r["exact"] for r in pos),
    boundary_ok=sum(r["boundary_ok"] for r in pos),negative_cases=len(neg),
    negative_rejected=sum(not r["accepted"] for r in neg),wrong=sum(r["wrong"] for r in rows),
    seconds=time.perf_counter()-t0,real_audio=True,controlled_edits=True,independent_recordings=False,
    humanTruth=False,projectionAuthority=False,rows=rows)
Path("evidence").mkdir(exist_ok=True)
Path("evidence/v314.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V314_RESULT "+json.dumps(report,allow_nan=False),flush=True)
# The previously successful five control sequences must not regress.
baseline=[r for r in rows if r["group"]==0 and r["case"] in ("plain","repeat","reorder","omit","noise")]
development=[r for r in rows if r["group"] in (1,2) and not r["negative"]]
fresh=[r for r in rows if r["group"]==3 and not r["negative"]]
report.update(baseline_exact=sum(r["boundary_ok"] for r in baseline),development_exact=sum(r["boundary_ok"] for r in development),
    fresh_exact=sum(r["boundary_ok"] for r in fresh),fresh_total=len(fresh))
Path("evidence/v314.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V314_GATE "+json.dumps({k:v for k,v in report.items() if k!="rows"},allow_nan=False),flush=True)
assert report["wrong"]==0 and report["negative_rejected"]==len(neg) and report["baseline_exact"]==5 and report["development_exact"]>=16 and report["fresh_exact"]>=8,report
