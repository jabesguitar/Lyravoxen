"""Harmony-only stress qualification, not actual songs or lyric truth."""
import json,time,pathlib
import numpy as np
from hybrid_arrangement_engine import RATE
from harmony_affine_fallback import HarmonyFallback as HybridArrangementEngine
# Original chord sequences. No samples, voice, backing vocals, or lead melody.
rng=np.random.default_rng(5309)
chords=[(0,4,7),(2,5,9),(4,7,11),(5,9,0),(7,11,2),(9,0,4),(11,2,5),(1,5,8),(3,7,10),(6,10,1)]
seq={k:rng.integers(0,len(chords),36).tolist() for k in ("a","b","other")}
def render(k,transpose=0,scale=1.,timbre=0,delay=0):
    n=round(4*RATE*scale)
    t=np.arange(n)/RATE
    envelope=np.minimum(1,t/.04)*np.minimum(1,(n/RATE-t)/.05)
    blocks=[]
    for index in seq[k]:
        pitches=chords[index]
        parts=[]
        for p in pitches:
            f=440*2**((48+p+transpose-69)/12)
            a=2*np.pi*f*t
            if timbre==0: y=np.sin(a)+.15*np.sin(2*a)
            else: y=.65*np.sin(a+.35)+.28*np.sin(2*a+.2)+.08*np.sin(3*a)
            parts.append(y)
        blocks.append((.12*envelope*sum(parts)).astype(np.float32))
    return np.r_[np.zeros(round(delay*RATE),np.float32),*blocks]
refs={k:render(k) for k in ("a","b")}
cases=[
 ("same_chords_recording","a",refs["a"],1.,0.),
 ("same_chords_delay","a",render("a",delay=2),1.,2.),
 ("different_timbre","a",render("a",timbre=1),1.,0.),
 ("key_up","b",render("b",transpose=2,timbre=1),1.,0.),
 ("key_down","a",render("a",transpose=-1,timbre=1),1.,0.),
 ("tempo_slower","b",render("b",scale=1.1,timbre=1),1.1,0.),
 ("tempo_and_intro","a",render("a",scale=.95,timbre=1,delay=3),.95,3.),
 ("unrelated_chords",None,render("other",timbre=1),None,None),
 ("reversed_chords",None,refs["a"][::-1].copy(),None,None),
 ("silence",None,np.zeros_like(refs["a"]),None,None)]
t=time.perf_counter();engine=HybridArrangementEngine(refs);prep=time.perf_counter()-t
rows=[]
for name,expected,x,scale,offset in cases:
    try:
        result=engine.compare(x)
        candidate=bool(result["candidate"]); correct=(candidate and result.get("winner")==expected) if expected else not candidate
        errors=[]
        if expected and correct:
            if result["route"]=="shared_backing":
                errors=[abs(result["offsetCandidateSeconds"]-offset)] if scale==1 else []
            elif result.get("clock"):
                clock=result["clock"]
                errors=[abs(v-(u*scale+offset)) for u,v in zip(clock["source"],clock["mapped"])]
        row=dict(name=name,expected=expected,identified=correct,accepted=candidate,route=result["route"],winner=result.get("winner"),anchorCount=len(errors),maxKnownAnchorErrorMs=float(1000*max(errors)) if errors else None,seconds=result["seconds"],automaticProjection=result["automaticProjection"])
    except Exception as e:
        row=dict(name=name,expected=expected,identified=False,accepted=False,error=type(e).__name__,automaticProjection=False)
    rows.append(row)
    print("V54_HARMONY_CASE",json.dumps(row,allow_nan=False),flush=True)
# Identical chord arrangements cannot establish distinct lyric identity.
amb=HybridArrangementEngine({"a":refs["a"],"different_lyric_identity":refs["a"].copy()}).compare(refs["a"])
summary=dict(cases=len(rows)+1,correct=sum(x["identified"] for x in rows)+int(not amb["candidate"]),positives=sum(x["identified"] for x in rows if x["expected"]),positiveCases=sum(x["expected"] is not None for x in rows),falseAccepts=sum(x["accepted"] for x in rows if x["expected"] is None)+int(amb["candidate"]),ambiguousRejected=not amb["candidate"],prepSeconds=prep,anchorToleranceMs=250,anchorPasses=int(sum(x.get("maxKnownAnchorErrorMs") is not None and x["maxKnownAnchorErrorMs"]<=250 for x in rows)),realSongs=0,voice=False,backingVocals=False,leadMelody=False,automaticProjection=False)
pathlib.Path("v54-harmony-only.json").write_text(json.dumps(dict(summary=summary,rows=rows),allow_nan=False))
print("V54_HARMONY_SUMMARY",json.dumps(summary),flush=True)
assert summary["correct"]==summary["cases"] and summary["anchorPasses"]==summary["positiveCases"] and summary["falseAccepts"]==0
