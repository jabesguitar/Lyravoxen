from pathlib import Path
import hashlib,json,time,sys
import numpy as np
import librosa
sys.path.insert(0,str(Path("historical-input/tools/jabesengine/candidates").resolve()))
from shared_backing_matcher import prepare
from v315_occurrence_review import occurrence_review
SR=22050
hashes={"choral":"77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7",
        "instrumental":"0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"}
def load(n):
    p=Path("media")/(n+".ogg")
    assert hashlib.sha256(p.read_bytes()).hexdigest()==hashes[n]
    x,sr=librosa.load(p,sr=SR,mono=True);assert sr==SR
    return x.astype(np.float64)
x,y=load("choral"),load("instrumental")
ref=prepare(x,SR);rows=[];t0=time.perf_counter()
# Freeze clips using prior approximate offset ONLY to construct the fixture.
# The decoder receives the full edited target and searches every position.
for group,start in enumerate((58.,89.,112.,138.)):
    starts={k:start+6*i for i,k in enumerate("ABC")}
    clips={}
    for k,s in {**starts,"U":12.}.items():
        j=round((s-.1535625)*SR)
        clips[k]=y[j:j+6*SR]
    for case,seq,negative in [("plain","ABC",False),("repeated","ABACB",False),
                             ("reordered","CAB",False),("omitted","AC",False),
                             ("unknown","AUC",True),("reversed","ABC",True),
                             ("silence","ABC",True),("ambiguous","A",True)]:
        a=np.concatenate([clips[k] for k in seq])
        if case=="reversed":a=a[::-1].copy()
        if case=="silence":a=np.zeros_like(a)
        ss=starts if case!="ambiguous" else {"A":starts["A"],"B":starts["A"]}
        z=occurrence_review(ref,prepare(a,SR),ss)
        got=[r["section"] for r in z["sections"]]
        exact=not negative and got==list(seq)
        err=max((abs(r["start"]-6*i) for i,r in enumerate(z["sections"])),default=None) if exact else None
        row=dict(group=group,case=case,expected=list(seq) if not negative else None,
                 actual=got,reason=z["reason"],negative=negative,accepted=bool(got),
                 exact=exact,boundary_ok=exact and err<=.25,error=err,
                 wrong=bool(got) and (negative or not exact))
        assert not z["projectionAuthority"]
        rows.append(row);print("V315_CASE "+json.dumps(row,allow_nan=False),flush=True)
report=dict(source_sha256=hashes,positive_cases=16,exact=sum(r["exact"] for r in rows),
    boundary_ok=sum(r["boundary_ok"] for r in rows),wrong=sum(r["wrong"] for r in rows),
    negative_cases=16,negative_rejected=sum(r["negative"] and not r["accepted"] for r in rows),
    seconds=time.perf_counter()-t0,real_audio=True,controlled_edits=True,
    same_accompaniment_only=True,humanTruth=False,projectionAuthority=False,rows=rows)
Path("evidence").mkdir(exist_ok=True);Path("evidence/v315.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V315_OCCURRENCES "+json.dumps(report,allow_nan=False),flush=True)
assert report["wrong"]==0 and report["negative_rejected"]==16 and report["boundary_ok"]>=12,report
