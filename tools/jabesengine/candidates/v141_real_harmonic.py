"""Use the same verified development corpus as V139, with NEW key/tempo transformations.
Only relative consistency is evaluated; no independent human lyric truth.
"""
import hashlib,json,pathlib,subprocess,sys,time
import numpy as np
from scipy.signal import resample_poly
from v141_harmonic_clock import HarmonicClock,RATE
root=pathlib.Path(sys.argv[1]);ev=pathlib.Path(sys.argv[2])
old=json.loads((ev/"v56-real-acceptance.json").read_text())
def load(name):
    p=root/(name+".mp3");assert hashlib.sha256(p.read_bytes()).hexdigest()==old["hashes"][name]
    raw=subprocess.check_output(["ffmpeg","-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(RATE),"-t","270","-f","f32le","-"])
    return np.frombuffer(raw,dtype="<f4").copy()
refs={k:load(k+"-v") for k in ("1","3","36")};targets={k:load(k+"-b") for k in refs}
engine=HarmonicClock(refs);rows=[]
for k,y in targets.items():
    baseline=None
    for lane,z,scale,offset in (("original",y,1.,0.),("slower_lower",resample_poly(y,1000,944).astype("f"),1000/944,0.),("faster_higher_intro",np.r_[np.zeros(RATE,dtype="f"),resample_poly(y,100,106).astype("f")],100/106,1.)):
        t=time.perf_counter();r=engine.compare(z)
        correct=r.get("candidate") and r.get("winner")==k
        errors=[]
        if correct:
            if lane=="original":baseline=r["clock"]["mapped"]
            elif baseline is not None:errors=[abs(v-(s*scale+offset))*1000 for s,v in zip(baseline,r["clock"]["mapped"])]
        rows.append(dict(pair=k,case=lane,expected=k,correct=bool(correct),relativeCompared=len(errors),relativeWithin500Ms=sum(e<=500 for e in errors),maxErrorMs=max(errors,default=None),seconds=time.perf_counter()-t,**r))
for name,z in (("unrelated",load("unknown")),("reverse",targets["3"][::-1].copy()),("silence",np.zeros_like(targets["1"]))):
    r=engine.compare(z);rows.append(dict(case=name,expected=None,correct=not r["candidate"],**r))
summary=dict(positiveCases=9,correctIdentity=sum(r["correct"] for r in rows if r["expected"] is not None),negativeCases=3,falseAccepts=sum(r["candidate"] for r in rows if r["expected"] is None),relativeCompared=sum(r.get("relativeCompared",0) for r in rows),relativeWithin500Ms=sum(r.get("relativeWithin500Ms",0) for r in rows),independentLyrics=False,automaticProjection=False)
pathlib.Path("v141-real.json").write_text(json.dumps(dict(summary=summary,rows=rows),allow_nan=False))
print("V141_REAL "+json.dumps(summary),flush=True)
assert summary["correctIdentity"]==9 and summary["falseAccepts"]==0 and summary["relativeCompared"]==30==summary["relativeWithin500Ms"]
