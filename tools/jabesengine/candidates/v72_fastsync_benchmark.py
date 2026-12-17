"""Real Harpa catalogue and blind controls. No human lyric timings in this test."""
import hashlib,json,pathlib,subprocess,sys,time
import numpy as np
import imageio_ffmpeg
from v72_fastsync import FastSync,RATE
from harmony_affine_fallback import HarmonyFallback
root=pathlib.Path(sys.argv[1]);ev=pathlib.Path(sys.argv[2])
old=json.loads((ev/"v56-real-acceptance.json").read_text())
v70=json.loads((ev/"v70-harpa.json").read_text())
assert v70["summary"]["prior"]==55 and v70["summary"]["total"]==64
decode={}
def load(name):
    p=root/(name+".mp3");sha=hashlib.sha256(p.read_bytes()).hexdigest()
    assert sha==old["hashes"][name],name
    t=time.perf_counter()
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(RATE),"-t","300","-f","f32le","-"])
    y=np.frombuffer(raw,dtype="<f4").copy()
    elapsed=time.perf_counter()-t
    decode[name]=dict(duration=len(y)/RATE,seconds=elapsed,factor=len(y)/RATE/max(elapsed,1e-9),sha256=sha)
    return y
refs={k:load(k+"-v") for k in ("1","3","36")};targets={k:load(k+"-b") for k in refs};unknown=load("unknown")
t=time.perf_counter();engine=FastSync(refs,{"1":"Chuva de Graça","3":"Plena Paz","36":"O Exilado"});prep=time.perf_counter()-t
t=time.perf_counter();baseline=HarmonyFallback(refs);baseline_prep=time.perf_counter()-t
for row in v70["rows"]:
    k=row["hymn"];assert row["status"]=="tested" and row["sourceHash"]==decode[k+"-v"]["sha256"] and row["targetHash"]==decode[k+"-b"]["sha256"]
    engine.seed_verified_receipt(k,targets[k],row["rows"])
results=[];mapped=0;total=0;relative=[]
for k,y in targets.items():
    for lane,z in (("published",y),("delay2",np.r_[np.zeros(2*RATE,np.float32),y])):
        t=time.perf_counter();base=baseline.compare(z);base_time=time.perf_counter()-t
        # Deliberately misleading title: acoustic evidence must determine identity.
        hint="Plena Paz" if k!="3" else "O Exilado"
        sel=engine.select(z,hint);clock=engine.timeline(z,sel)
        ok=sel.get("candidate",False) and sel.get("winner")==k
        baseok=base.get("candidate",False) and base.get("winner")==k
        warm=engine.select(z,hint);warmclock=engine.timeline(z,warm)
        assert warm.get("winner")==sel.get("winner")
        row=dict(pair=k,lane=lane,correct=ok,baselineCorrect=baseok,route=sel["route"],identitySeconds=sel["seconds"],baselineSeconds=base_time,timelineSeconds=clock["seconds"],warmSeconds=warm["seconds"]+warmclock["seconds"],timelineCache=clock.get("cacheHit",False),audioSeconds=len(z)/RATE,covered=clock.get("covered",0),total=clock.get("total",0),automaticProjection=False)
        if lane=="published":
            mapped+=row["covered"];total+=row["total"];original=clock["rows"]
        else:
            d={(q["s"],q["e"]):q for q in clock["rows"]}
            for q in original:
                p=d.get((q["s"],q["e"]))
                if q["start"] is not None and p and p["start"] is not None:
                    relative.append(1000*max(abs(q["start"]+2-p["start"]),abs(q["end"]+2-p["end"])))
        results.append(row);print("V72_FASTSYNC_PAIR",json.dumps(row,allow_nan=False),flush=True)
neg=[]
for name,z in (("unknown",unknown),("reverse",targets["3"][::-1].copy()),("silence",np.zeros_like(targets["3"]))):
    sel=engine.select(z);neg.append(dict(name=name,accepted=bool(sel.get("candidate")),route=sel["route"]))
dup=FastSync({"a":refs["3"],"b":refs["3"]})
sel=dup.select(targets["3"]);neg.append(dict(name="duplicate_reference",accepted=bool(sel.get("candidate")),route=sel["route"]))
summary=dict(positives=len(results),correct=sum(q["correct"] for q in results),baselineCorrect=sum(q["baselineCorrect"] for q in results),falseAccepts=sum(q["accepted"] for q in neg),cachedPublishedCoverage=mapped,cachedPublishedTotal=total,relativeCompared=len(relative),relativeWithin250Ms=sum(e<=250 for e in relative),identitySeconds=sum(q["identitySeconds"] for q in results),baselineIdentitySeconds=sum(q["baselineSeconds"] for q in results),timelineSeconds=sum(q["timelineSeconds"] for q in results),warmSeconds=sum(q["warmSeconds"] for q in results),cataloguePrepSeconds=prep,baselinePrepSeconds=baseline_prep,decodeMinFactor=min(q["factor"] for q in decode.values()),independentLyrics=False,automaticProjection=False)
pathlib.Path("v72-fastsync.json").write_text(json.dumps(dict(summary=summary,rows=results,decode=decode,negatives=neg,relativeErrorsMs=relative),allow_nan=False))
print("V72_FASTSYNC_SUMMARY",json.dumps(summary,allow_nan=False),flush=True)
assert summary["correct"]==6 and summary["falseAccepts"]==0 and mapped==55 and total==64
