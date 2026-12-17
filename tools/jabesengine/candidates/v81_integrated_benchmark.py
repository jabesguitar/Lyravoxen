"""Exercise actual FastSync entrypoint with catalogue competition and review events.
Synthetic interval text is a fixture, not lyrics or proof of vocal alignment."""
import hashlib,json,pathlib,sys,subprocess,os
import numpy as np
from scipy.io import wavfile
from scipy import signal
from v78_fastsync_integrated import card_text_sha,RATE
root=pathlib.Path(sys.argv[1]).resolve();lane=sys.argv[2]
root.mkdir(parents=True,exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def write(p,obj):p.write_text(json.dumps(obj,ensure_ascii=False,sort_keys=True),encoding="utf-8")
def song(seed):
    rng=np.random.default_rng(seed)
    # Unique rhythmic broadband events and slowly changing tonal harmonics.
    n=68*RATE;t=np.arange(n)/RATE
    x=np.zeros(n,np.float32)
    for start in range(0,n,RATE//4):
        end=min(n,start+RATE//4);u=np.arange(end-start)/RATE
        f=float(rng.choice([110,131,147,165,196,220,247,294,330,392]))
        chunk=(.12*np.sin(2*np.pi*f*u)+.06*np.sin(2*np.pi*2*f*u)+.05*rng.standard_normal(len(u)))*np.exp(-u*6)
        x[start:end]=chunk
    return x
def wav(name,x):
    p=root/name;wavfile.write(p,RATE,np.clip(x*32767,-32768,32767).astype(np.int16));return p
if lane=="controlled":
    a=song(78);b=song(79);c=song(80)
    files=[wav("r1.wav",a),wav("r2.wav",b),wav("r3.wav",c)]
    target=wav("target.wav",np.r_[np.zeros(2*RATE,np.float32),a])
    spans=[(4.,12.),(16.,24.),(28.,36.),(40.,48.),(52.,60.)]
    winner="r1";expected_offset=2.
else:
    old=json.loads(pathlib.Path(sys.argv[3]).read_text())
    files=[root/"1-v.mp3",root/"3-v.mp3",root/"36-v.mp3"]
    target=root/"3-b.mp3"
    for k,p in zip(("1-v","3-v","36-v","3-b"),files+[target]):
        assert sha(p)==old["hashes"][k], "original media identity"
    spans=[(8.,16.),(24.,32.),(40.,48.),(64.,72.),(96.,104.),(120.,128.)]
    winner="r2";expected_offset=None
entries=[]
for i,p in enumerate(files,1):
    k="r"+str(i)
    lines=[dict(id="fixture|1|"+str(j),text="Cartão de teste "+str(j+1)) for j in range(len(spans))]
    rows=[dict(id=c["id"],start=a,end=b) for c,(a,b) in zip(lines,spans)]
    ann=root/(k+".json")
    text_hash=hashlib.sha256(json.dumps(lines,sort_keys=True,separators=(",",":"),ensure_ascii=False).encode()).hexdigest()
    write(ann,dict(reference_sha256=sha(p),lyrics_sha256=text_hash,rows=rows))
    entries.append(dict(id=k,role="sung",authorized=True,path=p.name,sha256=sha(p),title=("wrong title" if k==winner else "plena paz matching metadata"),lyrics=lines,reference_annotations=ann.name,annotations_sha256=sha(ann)))
entries.append(dict(id="target",role="playback",authorized=True,path=target.name,sha256=sha(target),title="plena paz matching metadata"))
write(root/"index.json",dict(authorized_local_inputs=True,entries=entries))
manifest=root/"manifest.json";write(manifest,dict(authorized_local_inputs=True,generation="v81-"+lane,target_id="target",catalogue_file="index.json",online_metadata=os.environ.get('V89_LOCAL_FIRST')=='1',allow_direct_media=False))
worker=pathlib.Path(__file__).with_name("v78_fastsync_integrated.py")
command=[sys.executable,str(worker),str(manifest)]
if os.environ.get("V89_LOCAL_FIRST")=="1":
    command=[sys.executable,"-c","import sys;from unittest.mock import patch;sys.path.insert(0,sys.argv[1]);import v78_fastsync_integrated as v;sys.argv=[sys.argv[0],sys.argv[2]];p=patch.object(v,'online_metadata',side_effect=AssertionError('unexpected network'));p.start();v.main()",str(worker.parent),str(manifest)]
proc=subprocess.run(command,capture_output=True,text=True,timeout=240)
if proc.returncode:
    print(proc.stderr[-5000:],flush=True);raise RuntimeError("integrated worker exit "+str(proc.returncode))
events=[json.loads(l) for l in proc.stdout.splitlines() if l.strip()]
assert all(e["sequence"]==i+1 and e["generation"]=="v81-"+lane and e["targetSha256"]==sha(target) and e["automaticProjection"] is False for i,e in enumerate(events))
assert events[-1]["stage"]=="audit_finished", events[-1]
if os.environ.get("V89_LOCAL_FIRST")=="1":
    search=next(e for e in events if e["stage"]=="search_completed")
    assert search["localComplete"] is True and search["onlineStatus"]=="deferred_local_complete"
final=events[-1];assert final["referenceId"]==winner and final["bindingVersion"]==1
assert final["requiresReview"] is True and final["independentLyrics"] is False
assert final["total"]==len(spans)
for q,c in zip(final["rows"],entries[int(winner[-1])-1]["lyrics"]):
    assert q["line_id"]==c["id"] and q["text_sha256"]==card_text_sha(c["text"]) and q["needs_review"] is True
first=next((e for e in events if e.get("stage")=="transfer_progress" and e.get("row",{}).get("start") is not None),None)
assert first is not None and first["sequence"]<final["sequence"]
snapshots=[e for e in events if e["stage"]=="audit_progress"]
assert snapshots and snapshots[0]["sequence"]<final["sequence"]
for e in snapshots:
    assert e["bindingVersion"]==1 and e["referenceId"]==winner and e["total"]==len(spans) and e["requiresReview"] is True
    assert len(e["rows"])==len(spans) and e["proposed"]==sum("start" in q for q in e["rows"])
    assert all(q["needs_review"] is True and q["text_sha256"]==card_text_sha(c["text"]) for q,c in zip(e["rows"],entries[int(winner[-1])-1]["lyrics"]))
    assert all("start" not in q for q in e["rows"][e["processed"]:])
errors=[]
if expected_offset is not None:
    for q in final["rows"]:
        if "start" in q:errors.append(max(abs(q["start"]-q["reference_start"]-expected_offset),abs(q["end"]-q["reference_end"]-expected_offset)))
    assert len(errors)==len(spans) and max(errors)<=.25,errors
result=dict(lane=lane,winner=winner,candidates=3,proposed=final["proposed"],total=final["total"],firstCandidateSeconds=first["elapsedSeconds"],auditSeconds=final["elapsedSeconds"],maxRelativeMs=max(errors,default=0)*1000 if errors else None,progressiveSnapshots=len(snapshots),firstSnapshotSeconds=snapshots[0]["elapsedSeconds"],fixtureIntervals=True,phoneticInferenceExecuted=False,automaticProjection=False)
# Reuse complete local review receipts only; do not promote them.
if final["proposed"]==final["total"]:
    m=json.loads(manifest.read_text());m["generation"]="v83-warm-"+lane;write(manifest,m)
    warm=subprocess.run(command,capture_output=True,text=True,timeout=90,check=True)
    replay=[json.loads(l) for l in warm.stdout.splitlines() if l.strip()]
    assert any(e["stage"]=="cache_hit" for e in replay)
    assert replay[-1]["rows"]==final["rows"] and replay[-1]["generation"]==m["generation"] and replay[-1]["automaticProjection"] is False
    result["warmReviewCacheSeconds"]=replay[-1]["elapsedSeconds"]
    result["warmReviewCacheHit"]=True
pathlib.Path("v81-"+lane+".json").write_text(json.dumps(dict(summary=result,events=events),allow_nan=False),encoding="utf-8")
print("V81_INTEGRATED",json.dumps(result),flush=True)
