"""Real historical audio trial of the integrated worker, not human timing truth."""
import hashlib, importlib.util, json, pathlib, sys, time
import numpy as np
import librosa
from scipy.io import wavfile
P=pathlib.Path
old_dir=P("candidate-tooling/tools/jabesengine/candidates").resolve()
new_dir=P("tools/pbm/v338").resolve()
sys.path[:0]=[str(P("tools/pbm/v348").resolve()),str(new_dir),str(old_dir)]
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
root=P("v348-real").resolve();root.mkdir(exist_ok=True)
def wav(n,a):
    p=root/n;wavfile.write(p,sr,(np.clip(a,-1,1)*32767).astype(np.int16));return sha(p)
rh=wav("reference.wav",x)
selected=[r for r in d["candidates"] if r["line"] in (2,3,4,6,7,8)]
assert len(selected)==6
ref=[dict(line_id=str(i),start=r["start"]-lo,end=r["end"]-lo) for i,r in enumerate(selected)]
ann=root/"reference.json"
ann.write_text(json.dumps(dict(recording_id="REF00000001",annotator_id="historical_machine_proposals_not_human_truth",lines=ref)))
a=dict(video_id="REF00000001",wav="reference.wav",sha256=rh,annotations="reference.json",annotations_sha256=sha(ann))
# Compare legacy and rescued matcher with all downstream gates unchanged.
# No human truth: known transformations of the same historical pair.
rng=np.random.default_rng(348)
variants=[("original",y,0.,True),("inverted",-y,0.,True),
          ("inverted_delay",np.r_[np.zeros(round(.75*sr)),-y],.75,True),
          ("inverted_gain",-.5*y,0.,True),
          ("inverted_noise",-y+rng.normal(0,np.sqrt(np.mean(y*y))*.1,len(y)),0.,True),
          ("reverse",y[::-1].copy(),0.,False),("inverted_reverse",-y[::-1].copy(),0.,False),
          ("silence",np.zeros_like(y),0.,False),
          ("unrelated_noise",rng.normal(0,np.sqrt(np.mean(y*y)),len(y)),0.,False)]
from shared_backing_matcher import SharedBackingMatcher
rescue=SharedBackingMatcher.match
baseline={};results=[];violations=[]
try:
    for name,z,delta,positive in variants:
        b=dict(video_id="TGT00000001",wav=name+".wav",sha256=wav(name+".wav",z))
        p=dict(pair_id=name,reference=a,target=b)
        rows={}
        for label,method in [("legacy",SharedBackingMatcher._positive_match),("rescued",rescue)]:
            SharedBackingMatcher.match=method
            t=time.perf_counter();out=new.review(root,p);elapsed=time.perf_counter()-t
            assert out["target_sha256"]==b["sha256"] and out["reference_annotation_sha256"]==a["annotations_sha256"]
            assert not out["automatic_projection"] and out["requires_review"] and not out["target_truth_used"]
            rr={r["line_id"]:r for r in out["rows"] if r["status"]=="review"}
            if name=="original" and label=="legacy":baseline={k:v["start"] for k,v in rr.items()}
            errs=[abs(v["start"]-baseline[k]-delta) for k,v in rr.items() if k in baseline]
            rows[label]=dict(proposed=len(rr),max_relative_error_seconds=max(errs) if errs else None,seconds=elapsed,starts={k:v["start"] for k,v in rr.items()})
            if not positive and rr:violations.append(name+":"+label+":false_positive")
            if positive and (any(e>.25 for e in errs) or any(k not in baseline for k in rr)):violations.append(name+":"+label+":relative_error")
        if name=="original" and (len(baseline)!=6 or rows["legacy"]["starts"]!=rows["rescued"]["starts"]):violations.append("original_changed")
        if any(k not in rows["rescued"]["starts"] or abs(rows["rescued"]["starts"][k]-v)>.000001 for k,v in rows["legacy"]["starts"].items()):violations.append(name+":legacy_regressed")
        for r in rows.values():r.pop("starts")
        result=dict(case=name,positive=positive,**rows,expected=len(baseline) if positive else 0,human_truth=False,projection_authority=False)
        print("V348_CASE "+json.dumps(result,allow_nan=False),flush=True);results.append(result)
finally:SharedBackingMatcher.match=rescue
report=dict(cases=results,violations=violations,positive_expected=30,legacy_proposed=sum(r["legacy"]["proposed"] for r in results if r["positive"]),rescued_proposed=sum(r["rescued"]["proposed"] for r in results if r["positive"]),same_pair=True,human_truth=False)
P("evidence/v348").mkdir(parents=True,exist_ok=True);P("evidence/v348/report.json").write_text(json.dumps(report,indent=2))
print("V348_SUMMARY "+json.dumps({k:v for k,v in report.items() if k!="cases"}),flush=True)
if violations:raise SystemExit(1)
