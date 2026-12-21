"""Real historical audio trial of the integrated worker, not human timing truth."""
import hashlib, importlib.util, json, pathlib, sys, time
import numpy as np
import librosa
from scipy.io import wavfile
P=pathlib.Path
old_dir=P("candidate-tooling/tools/jabesengine/candidates").resolve()
new_dir=P("tools/pbm/v338").resolve()
sys.path[:0]=[str(new_dir),str(old_dir)]
import v264_cooperative_review as new
spec=importlib.util.spec_from_file_location("old_v264",old_dir/"v264_cooperative_review.py")
old=importlib.util.module_from_spec(spec);spec.loader.exec_module(old)
historical=P("historical-input/tools/jabesengine/candidates")
d=json.loads((historical/"v278_results.json").read_text())["cold"]
assert d["source"]==["77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7","0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(n,h):
    p=P("media")/(n+".ogg");assert sha(p)==h
    x,sr=librosa.load(p,sr=22050,mono=True);assert sr==22050
    return x
x,y=[read(n,h) for n,h in zip(("choral","instrumental"),d["source"])]
# Fixed, same-length excerpt, not a newly composed synthetic signal.
sr=22050;lo=30;hi=66
x=x[lo*sr:hi*sr];y=y[lo*sr:hi*sr]
root=P("v339-real").resolve();root.mkdir(exist_ok=True)
def wav(n,a):
    p=root/n;wavfile.write(p,sr,(np.clip(a,-1,1)*32767).astype(np.int16));return sha(p)
rh=wav("reference.wav",x)
selected=[r for r in d["candidates"] if r["line"] in (2,3,4,6,7,8)]
assert len(selected)==6
ref=[dict(line_id=str(i),start=r["start"]-lo,end=r["end"]-lo) for i,r in enumerate(selected)]
ann=root/"reference.json"
ann.write_text(json.dumps(dict(recording_id="REF00000001",annotator_id="historical_machine_proposals_not_human_truth",lines=ref)))
a=dict(video_id="REF00000001",wav="reference.wav",sha256=rh,annotations="reference.json",annotations_sha256=sha(ann))
results=[]
for name,z in [("historical_pair",y),("reverse",y[::-1].copy()),("silence",np.zeros_like(y))]:
    b=dict(video_id="TGT00000001",wav=name+".wav",sha256=wav(name+".wav",z))
    p=dict(pair_id=name,reference=a,target=b)
    t=time.perf_counter();before=old.review(root,p);base_seconds=time.perf_counter()-t
    t=time.perf_counter();after=new.review(root,p);candidate_seconds=time.perf_counter()-t
    br={r["line_id"]:r for r in before["rows"]};ar={r["line_id"]:r for r in after["rows"]}
    assert br.keys()==ar.keys()
    assert all(ar[k]==v for k,v in br.items() if v["status"]!="unresolved")
    added=[r for k,r in ar.items() if br[k]["status"]=="unresolved" and r["status"]=="review"]
    if name!="historical_pair":assert not added
    assert not after["automatic_projection"] and after["requires_review"] and not after["target_truth_used"]
    row=dict(case=name,before=before["proposed"],after=after["proposed"],added=len(added),base_seconds=base_seconds,candidate_seconds=candidate_seconds,specialist=after.get("v338"),historical_offset_agreement_ms=[abs(r["start"]-(selected[int(r["line_id"])]["target_start"]-lo))*1000 for r in added] if name=="historical_pair" else [],human_truth=False,projectionAuthority=False)
    print("V339_REAL_CASE "+json.dumps(row,allow_nan=False),flush=True);results.append(row)
P("evidence/v339-real").mkdir(parents=True,exist_ok=True)
P("evidence/v339-real/report.json").write_text(json.dumps(results,indent=2,allow_nan=False))
print("V339_REAL_COMPLETE "+json.dumps(dict(cases=len(results),source_sha256=d["source"],same_pair=True,human_truth=False,projectionAuthority=False)),flush=True)
