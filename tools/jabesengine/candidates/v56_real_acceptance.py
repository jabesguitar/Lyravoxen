"""V56 real audio matrix. Acoustic windows are not lyrics or human annotations."""
import os,sys,json,pathlib,hashlib,subprocess,time
import numpy as np
import imageio_ffmpeg
from harmony_affine_fallback import HarmonyFallback
from shared_backing_matcher import prepare,SharedBackingMatcher
from long_card_match import match_card
RATE=22050
root=pathlib.Path(sys.argv[1])
hashes={}
def read(name):
    p=root/(name+".mp3"); hashes[name]=hashlib.sha256(p.read_bytes()).hexdigest()
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(RATE),"-t","300","-f","f32le","-"])
    y=np.frombuffer(raw,dtype="<f4").copy()
    if not RATE*54<len(y)<=RATE*300 or not np.isfinite(y).all():raise ValueError("invalid audio")
    return y
refs={k:read(k+"-v") for k in ("1","3","36")}
targets={k:read(k+"-b") for k in refs};other=read("unknown")
assert len(set(hashes.values()))==7
engine=HarmonyFallback(refs)
rows=[]
for k,y in targets.items():
    target=np.r_[np.zeros(2*RATE,np.float32),y]
    results=[]
    for lane,a in (("published_playback",y),("delay_control",target)):
        t=time.perf_counter();r=engine.compare(a)
        correct=bool(r["candidate"] and r.get("winner")==k)
        results.append(dict(lane=lane,correct=correct,candidate=bool(r["candidate"]),winner=r.get("winner"),route=r["route"],seconds=time.perf_counter()-t))
    # Acoustic correspondence over the entire available reference, not cherry-picked phrases.
    ref=prepare(refs[k],RATE);m=SharedBackingMatcher(prepare(y,RATE));d=SharedBackingMatcher(prepare(target,RATE))
    duration=len(ref)/m.rate; starts=list(np.arange(0,max(0,duration-8),8.))
    windows=[]
    for s in starts:
        e=min(s+8,duration)
        a=match_card(m,ref,float(s),float(e));b=match_card(d,ref,float(s),float(e))
        err=1000*max(abs(b["start"]-a["start"]-2),abs(b["end"]-a["end"]-2)) if a and b else None
        windows.append(dict(referenceStart=float(s),referenceEnd=float(e),mappedStart=a["start"] if a else None,mappedEnd=a["end"] if a else None,relativeDelayErrorMs=float(err) if err is not None else None))
    relative=[w["relativeDelayErrorMs"] for w in windows if w["relativeDelayErrorMs"] is not None]
    row=dict(title=k,identity=results,windows=windows,covered=sum(w["mappedStart"] is not None for w in windows),total=len(windows),delayVerified=len(relative),maxRelativeErrorMs=max(relative) if relative else None,independentLyricTruth=False,absenceOfVocalsAttested=False)
    rows.append(row);print("V56_REAL_PAIR",json.dumps({k:v for k,v in row.items() if k!="windows"},allow_nan=False),flush=True)
neg=[]
for name,y in (("cross_song",other),("reverse",targets["3"][::-1].copy()),("silence",np.zeros_like(targets["3"]))):
    r=engine.compare(y);neg.append(dict(lane=name,accepted=bool(r["candidate"]),route=r["route"]))
summary=dict(realPairs=len(rows),positiveCases=sum(len(x["identity"]) for x in rows),correct=sum(y["correct"] for x in rows for y in x["identity"]),falseAccepts=sum(n["accepted"] for n in neg),windows=sum(x["total"] for x in rows),covered=sum(x["covered"] for x in rows),delayVerified=sum(x["delayVerified"] for x in rows),humanAnnotations=0,automaticProjection=False,milestoneCertified=False)
pathlib.Path("v56-real-acceptance.json").write_text(json.dumps(dict(summary=summary,hashes=hashes,rows=rows,negatives=neg),allow_nan=False))
print("V56_REAL_SUMMARY",json.dumps(summary),flush=True)
assert summary["correct"]==summary["positiveCases"] and summary["falseAccepts"]==0
