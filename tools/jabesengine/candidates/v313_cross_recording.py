"""Diagnostic transfer from known choral recording to instrumental counterpart.
Prior global offset (-.1535625 s) is frozen from V278, used ONLY to select clips.
No line timestamps are produced, no independent boundary truth, no projection.
"""
from pathlib import Path
import hashlib,json,time
import numpy as np
import librosa
from v203_tonal_clock_alignment import extract,SR,FR
from v231_untimed_structural_clock import Binding
from v286_open_arrangement import decode
hashes={"choral":"77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7",
"instrumental":"0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"}
def load(name):
    p=Path("media")/(name+".ogg")
    assert hashlib.sha256(p.read_bytes()).hexdigest()==hashes[name]
    a,sr=librosa.load(p,sr=SR,mono=True)
    assert sr==SR and np.isfinite(a).all() and len(a)>160*SR
    return a.astype(np.float64)
x,y=load("choral"),load("instrumental")
shift=-.1535625
def pool(y,step):
    n=round(len(y)/SR/step)
    e=extract(y)
    if e is None:return np.zeros((n,12))
    c,_=e
    out=[]
    for j in range(n):
        lo=round(j*step*FR);hi=round((j+1)*step*FR)
        v=np.mean(c[:,lo:hi],axis=1);norm=np.linalg.norm(v)
        out.append(v/norm if norm>1e-8 else np.zeros(12))
    return np.asarray(out)
def cut(a,s,length):
    k=round(s*SR);z=a[k:k+round(length*SR)]
    assert len(z)==round(length*SR)
    return z
rows=[];t0=time.perf_counter()
for k,start in enumerate([58.,89.,112.,138.]):
    target=cut(y,start+shift,18)
    target_templates={label:pool(cut(y,start+shift+6*i,6),.375) for i,label in enumerate("ABC")}
    reference_templates={label:pool(cut(x,start+6*i,6),.375) for i,label in enumerate("ABC")}
    target_features=pool(target,.125)
    for name,ts,features in [("self_control",target_templates,target_features),("cross_recording",reference_templates,target_features)]:
        b=Binding("MEC-known-composition",f"instrumental-window-{k}",f"{name}-reference",f"v313-{k}","fixed-offset-diagnostic")
        z=decode(b,ts,features,2,4)
        got=[s["section"] for s in z["sections"]]
        order=got==list("ABC")
        # Agreement with prior coarse partition, not independent ground truth.
        err=max(abs(s["start_frame"]*.125-i*6) for i,s in enumerate(z["sections"])) if order else None
        row=dict(window=k,reference_start=start,target_clip_start=start+shift,kind=name,actual=got,
                 reason=z["reason"],score=z["score"],ordered=order,prior_boundary_disagreement=err,
                 accepted=bool(got),wrong_order=bool(got) and not order)
        assert not z["projectionAuthority"]
        rows.append(row);print("V313_CASE "+json.dumps(row,allow_nan=False),flush=True)
    for name,ts,features in [("silence",reference_templates,np.zeros_like(target_features)),
                            ("ambiguous",{"A":reference_templates["A"],"B":reference_templates["A"].copy()},
                             pool(cut(x,start,6),.125))]:
        z=decode(Binding("MEC-negative","target","reference",f"v313-neg-{k}","fixed"),ts,features,2,4)
        assert not z["projectionAuthority"]
        row=dict(window=k,kind=name,reason=z["reason"],accepted=bool(z["sections"]))
        rows.append(row);print("V313_CASE "+json.dumps(row,allow_nan=False),flush=True)
selfs=[r for r in rows if r["kind"]=="self_control"]
cross=[r for r in rows if r["kind"]=="cross_recording"]
neg=[r for r in rows if r["kind"] in ("silence","ambiguous")]
report=dict(source_sha256=hashes,prior_offset=shift,windows=4,
    self_ordered=sum(r["ordered"] for r in selfs),
    cross_ordered=sum(r["ordered"] for r in cross),
    cross_within_prior_half_second=sum(r["ordered"] and r["prior_boundary_disagreement"]<=.5 for r in cross),
    wrong_order=sum(r["wrong_order"] for r in selfs+cross),
    negative_cases=len(neg),negative_rejected=sum(not r["accepted"] for r in neg),
    seconds=time.perf_counter()-t0,independent_recordings=True,independent_annotations=False,
    humanTruth=False,projectionAuthority=False,rows=rows)
Path("evidence").mkdir(exist_ok=True)
Path("evidence/v313.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V313_CROSS "+json.dumps(report,allow_nan=False),flush=True)
# Gate is diagnostic only: cross-source compatibility, not lyric timing or universality.
assert report["wrong_order"]==0 and report["self_ordered"]==4 and report["cross_within_prior_half_second"]>=3 and report["negative_rejected"]==len(neg),report
