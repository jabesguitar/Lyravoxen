"""Actual recorded Harpa pairs; 8s reference windows are fixtures, not lyrics."""
import hashlib,json,pathlib,subprocess,sys,time
import numpy as np
import imageio_ffmpeg
from v72_fastsync import FastSync,RATE,digest
from v73_fastsync_stream import stream,ReceiptGate
root=pathlib.Path(sys.argv[1]);ev=pathlib.Path(sys.argv[2])
old=json.loads((ev/"v56-real-acceptance.json").read_text())
v70=json.loads((ev/"v70-harpa.json").read_text())
def load(name):
    p=root/(name+".mp3");assert hashlib.sha256(p.read_bytes()).hexdigest()==old["hashes"][name]
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-ac","1","-ar",str(RATE),"-t","300","-f","f32le","-"])
    return np.frombuffer(raw,dtype="<f4").copy()
refs={k:load(k+"-v") for k in ("1","3","36")};targets={k:load(k+"-b") for k in refs}
engine=FastSync(refs,{"1":"Chuva de Graça","3":"Plena Paz","36":"O Exilado"})
# Only reference interval coordinates enter the candidate. No target times.
annotations={q["hymn"]:[dict(id="fixture-"+str(i),start=r["s"],end=r["e"]) for i,r in enumerate(q["rows"])] for q in v70["rows"]}
reports=[];prior_events=[]
for k,y in targets.items():
    original=None
    for lane,z in (("published",y),("delay2",np.r_[np.zeros(2*RATE,np.float32),y]),("delay075_gain",np.r_[np.zeros(int(.75*RATE),np.float32),y*.7])):
        generation=k+"-"+lane;events=list(stream(engine,z,generation,annotations,"wrong metadata"))
        gate=ReceiptGate(generation,digest(z))
        assert all(gate.accept(e) for e in events)
        assert not gate.accept(events[-1])
        assert not gate.accept(dict(events[-1],sequence=events[-1]["sequence"]+1))
        if prior_events:assert not gate.accept(prior_events[-1])
        prior_events=events
        finish=events[-1];assert finish["stage"]=="audit_finished" and finish["referenceId"]==k
        first=next((e["elapsedSeconds"] for e in events if e["stage"]=="acoustic_scan" and e["proposed"]>0),None)
        first_count=next((e["processed"] for e in events if e["stage"]=="acoustic_scan" and e["proposed"]>0),None)
        assert finish["processed"]==finish["total"] and all(not e["automaticProjection"] for e in events)
        relative=[]
        if lane=="published":original=finish["rows"]
        else:
            delta=2. if lane=="delay2" else int(.75*RATE)/RATE
            for a,b in zip(original,finish["rows"]):
                if "start" in a and "start" in b:relative.append(1000*max(abs(a["start"]+delta-b["start"]),abs(a["end"]+delta-b["end"])))
        if lane!="published":assert relative, "no comparable intervals"
        row=dict(hymn=k,lane=lane,events=len(events),firstCandidateSeconds=first,firstCandidateProcessed=first_count,finishedSeconds=finish["elapsedSeconds"],total=finish["total"],proposed=finish["proposed"],reviewPrefix=finish["contiguousReviewPrefix"],relativeCompared=len(relative),relativeWithin250Ms=sum(e<=250 for e in relative),fixtureIntervals=True,automaticProjection=False)
        reports.append(row);print("V139_STREAM",json.dumps(row),flush=True)
neg=[]
for label,y in (("silence",np.zeros_like(targets["3"])),("reverse",targets["3"][::-1].copy()),("unknown",load("unknown"))):
    e=list(stream(engine,y,label,annotations))
    neg.append(dict(lane=label,accepted=any(q["stage"]=="identity_candidate" for q in e)))
summary=dict(positive=len(reports),firstCandidateBeforeFinish=sum(q["firstCandidateSeconds"] is not None and q["firstCandidateSeconds"]<q["finishedSeconds"] for q in reports),falseAccepts=sum(q["accepted"] for q in neg),staleGuard=True,relativeCompared=sum(q["relativeCompared"] for q in reports),relativeWithin250Ms=sum(q["relativeWithin250Ms"] for q in reports),independentLyrics=False,automaticProjection=False)
pathlib.Path("v139-real-stream.json").write_text(json.dumps(dict(summary=summary,rows=reports,negatives=neg),allow_nan=False))
print("V139_STREAM_SUMMARY",json.dumps(summary),flush=True)
assert summary["positive"]==9 and summary["falseAccepts"]==0 and summary["firstCandidateBeforeFinish"]==9 and summary["relativeCompared"]==summary["relativeWithin250Ms"]
