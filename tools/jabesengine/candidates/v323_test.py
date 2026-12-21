from pathlib import Path
import hashlib,json,time,sys
import numpy as np
import librosa
sys.path.insert(0,str(Path("historical-input/tools/jabesengine/candidates").resolve()))
from shared_backing_matcher import prepare
from v317_occurrence_review import occurrence_review
from v323_functional_harmony import functions,signature,symbolic_choice,extract,key_hypotheses,review
SR=22050
checks={}
def check(name,ok):
    checks[name]=bool(ok)
# Explicit chord fixtures, not detected chords. No claim about actual song phrases.
major=[(2,"m7"),(7,"7"),(0,"maj"),(11,"hdim7"),(4,"7"),(9,"min"),(5,"maj"),(7,"7"),(0,"maj")]
minor=[(2,"hdim7"),(7,"7"),(0,"min"),(8,"maj"),(5,"min"),(7,"7"),(0,"min")]
secondary_iv=[(2,"min"),(9,"7"),(2,"min")] # not used as proof of a key
def shift(c,k):return [((r+k)%12,q) for r,q in c]
for k in range(12):
    x=functions(shift(major,k),k,"major")
    y=functions(shift(minor,k),k,"minor")
    check(f"major_{k}",[v["roman"] for v in x][:3]==["ii","V7","I"])
    check(f"minor_{k}",[v["roman"] for v in y][:3]==["ii°","V7","i"])
    check(f"secondary_dominant_{k}",x[4]["roman"]=="V7/vi")
    check(f"secondary_predominant_{k}",x[3]["roman"]=="iiø/vi")
    check(f"relative_minor_{k}",x[5]["roman"]=="vi" and functions(shift([(9,"min"),(4,"7"),(9,"min")],k),(k+9)%12,"minor")[0]["roman"]=="i")
    check(f"secondary_subdominant_{k}",functions(shift([(2,"min"),(4,"7"),(9,"min")],k),k,"major")[0]["roman"]=="iv/vi")
    check(f"transpose_{k}",signature(shift(major,k),k,"major")==signature(major,0,"major"))
    check(f"unique_{k}",symbolic_choice(shift(major,k),k,"major",{"a":(major,0,"major"),"b":(minor,0,"minor")})=="a")
    check(f"ambiguity_{k}",symbolic_choice(shift(major,k),k,"major",{"a":(major,0,"major"),"b":(shift(major,5),5,"major")}) is None)
    check(f"single_chord_{k}",symbolic_choice(shift([(0,"maj")]*5,k),k,"major",{"a":(major,0,"major")}) is None)
Path("evidence").mkdir(exist_ok=True)
Path("evidence/v323-symbolic.json").write_text(json.dumps(checks,indent=2))
print("V323_SYMBOLIC "+json.dumps(dict(passed=sum(checks.values()),total=len(checks),failed=[k for k,v in checks.items() if not v])),flush=True)
assert all(checks.values())
hashes={"choral":"77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7","instrumental":"0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"}
def load(n):
    p=Path("media")/(n+".ogg")
    assert hashlib.sha256(p.read_bytes()).hexdigest()==hashes[n]
    x,sr=librosa.load(p,sr=SR,mono=True);assert sr==SR
    return x.astype(np.float64)
x,y=load("choral"),load("instrumental")
ref=prepare(x,SR);rf=extract(x)
assert rf is not None
full_target=extract(y);assert full_target is not None
print("V323_KEYS "+json.dumps(dict(reference=key_hypotheses(rf),instrumental=key_hypotheses(full_target),hypotheses_only=True)),flush=True)
rows=[];t0=time.perf_counter()
for group,start in enumerate((58.,89.,112.,138.)):
    starts={k:start+6*i for i,k in enumerate("ABC")}
    clips={}
    for k,s in {**starts,"U":12.}.items():
        j=round((s-.1535625)*SR);clips[k]=y[j:j+6*SR]
    for case,seq,negative in [("plain","ABC",False),("repeated","ABACB",False),("reordered","CAB",False),("omitted","AC",False),
                              ("unknown","AUC",True),("reversed","ABC",True),("silence","ABC",True),("ambiguous","A",True)]:
        a=np.concatenate([clips[k] for k in seq])
        if case=="reversed":a=a[::-1].copy()
        if case=="silence":a=np.zeros_like(a)
        ss=starts if case!="ambiguous" else {"A":starts["A"],"B":starts["A"]}
        old=occurrence_review(ref,prepare(a,SR),ss)
        z=review(rf,a,ss,old)
        got=[v["section"] for v in z["sections"]];exact=not negative and got==list(seq)
        err=max((abs(v["start"]-6*i) for i,v in enumerate(z["sections"])),default=None) if exact else None
        row=dict(group=group,case=case,negative=negative,actual=got,reason=z["reason"],exact=exact,boundary_ok=exact and err<=.25,
                 error=err,accepted=bool(got),wrong=bool(got) and not exact,old_full=bool(old["sections"]),new_full=bool(got) and not old["sections"])
        assert not z["projectionAuthority"]
        rows.append(row);print("V323_CASE "+json.dumps(row,allow_nan=False),flush=True)
report=dict(symbolic_passed=sum(checks.values()),symbolic_total=len(checks),positive_cases=16,
    exact=sum(r["exact"] for r in rows),boundary_ok=sum(r["boundary_ok"] for r in rows),wrong=sum(r["wrong"] for r in rows),
    negatives_rejected=sum(r["negative"] and not r["accepted"] for r in rows),negative_cases=16,
    previous_full_preserved=all(r["boundary_ok"] for r in rows if r["old_full"]),
    new_full=sum(r["new_full"] and r["boundary_ok"] for r in rows),seconds=time.perf_counter()-t0,
    same_accompaniment_only=True,independent_song_truth=False,projectionAuthority=False,rows=rows)
Path("evidence/v323.json").write_text(json.dumps(report,indent=2,allow_nan=False))
print("V323_GATE "+json.dumps({k:v for k,v in report.items() if k!="rows"},allow_nan=False),flush=True)
assert report["wrong"]==0 and report["negatives_rejected"]==16 and report["previous_full_preserved"] and report["boundary_ok"]>=12,report
