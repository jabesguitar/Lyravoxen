"""Original generated chord sequences; separate known transformation oracle.
No actual singing, no independent arrangements in real life, no lyric approval.
"""
import json,pathlib,time
import numpy as np
from v141_harmonic_clock import HarmonicClock,RATE
rng=np.random.default_rng(1412026)
chords=[(0,4,7),(2,5,9),(4,7,11),(5,9,0),(7,11,2),(9,0,4),(11,2,5),(1,5,8),(3,7,10),(6,10,1)]
seq={k:rng.integers(0,len(chords),24) for k in ("a","b","c","unknown")}
def render(k,key=0,scale=1.,delay=0.,timbre=0,lead=False,choral=False):
    n=round(3*RATE*scale);t=np.arange(n)/RATE
    env=np.minimum(1,t/.04)*np.minimum(1,(n/RATE-t)/.05)
    blocks=[]
    for idx in seq[k]:
        notes=chords[idx]
        x=np.zeros(n)
        for p in notes:
            a=2*np.pi*440*2**((48+p+key-69)/12)*t
            x+=np.sin(a)+(.12 if timbre==0 else .25)*np.sin(2*a+.3)
        if lead:
            p=notes[0];a=2*np.pi*440*2**((72+p+key-69)/12)*t
            x+=.22*np.sin(a)
        if choral:
            p=notes[1];a=2*np.pi*440*2**((60+p+key-69)/12)*t
            x+=.17*(np.sin(a+.1)+.3*np.sin(2*a))
        blocks.append((.12*env*x).astype("f"))
    return np.r_[np.zeros(round(delay*RATE),dtype="f"),*blocks]
refs={k:render(k,lead=True) for k in ("a","b","c")}
engine=HarmonicClock(refs);rows=[]
spec=[("no_lead",0,1.,0.,False),("higher",2,1.,1.,False),("lower",-3,1.,.75,False),
      ("slower",0,1.10,2.,False),("faster",1,.92,1.5,False),("choral_like",-2,1.04,1.,True)]
for k in refs:
    for name,key,scale,delay,choral in spec:
        t=time.perf_counter();r=engine.compare(render(k,key,scale,delay,1,False,choral))
        correct=r.get("candidate") and r.get("winner")==k
        errors=[abs(v-(s*scale+delay))*1000 for s,v in zip(r.get("clock",{}).get("source",[]),r.get("clock",{}).get("mapped",[]))]
        rows.append(dict(track=k,case=name,expected=k,correct=bool(correct),clockPass=bool(errors and max(errors)<=500),maxErrorMs=max(errors,default=None),seconds=time.perf_counter()-t,**r))
for name,target in (("unrelated",render("unknown")),("reverse",refs["a"][::-1].copy()),("silence",np.zeros_like(refs["a"]))):
    r=engine.compare(target);rows.append(dict(case=name,expected=None,correct=not r["candidate"],**r))
amb=HarmonicClock({"a":refs["a"],"different_identity":refs["a"]}).compare(render("a",timbre=1))
rows.append(dict(case="identical_harmony",expected=None,correct=not amb["candidate"],**amb))
summary=dict(positiveCases=18,correctIdentity=sum(r["correct"] for r in rows if r["expected"] is not None),clockPasses=sum(r["clockPass"] for r in rows if r["expected"] is not None),negativeCases=4,falseAccepts=sum(r["candidate"] for r in rows if r["expected"] is None),synthetic=True,leadAbsent=True,choralLikeSynthetic=True,actualBackingVocals=False,automaticProjection=False)
pathlib.Path("v141-harmonic.json").write_text(json.dumps(dict(summary=summary,rows=rows),allow_nan=False))
print("V141_HARMONIC "+json.dumps(summary),flush=True)
assert summary["correctIdentity"]==18 and summary["clockPasses"]==18 and summary["falseAccepts"]==0
