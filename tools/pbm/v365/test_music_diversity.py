"""V362: independent source annotations, three public CC songs, derived target clocks.
Not instrumental pairs, not Portuguese, not Gate6. Never store audio or lyrics in reports.
"""
import argparse,csv,hashlib,json,pathlib,time
import numpy as np
import librosa
from scipy.io import wavfile
from scipy.signal import resample_poly
from phase_selective import review as phase
from scale_specialist import review as scale
from consensus_worker import review as new
P=pathlib.Path
NAMES=["Cortez_-_Feel__Stripped_","Lower_Loveday_-_Is_It_Right_","Rxbyn_-_Bad_Side"]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    a=argparse.ArgumentParser();a.add_argument("--song",type=int,choices=range(3),required=True);a.add_argument("--case",choices=["phase","phase_alt","tempo","slower","wrong","structure"],required=True);o=a.parse_args()
    name=NAMES[o.song];x,sr=librosa.load(P("hold")/(name+".mp3"),sr=22050,mono=True);assert sr==22050
    with (P("hold")/(name+".csv")).open(encoding="utf-8-sig",newline="") as f:
        rows=[(float(r["start_time"]),float(r["end_time"])) for r in csv.DictReader(f)]
    rows=[(s,e) for s,e in rows if 0<=s<e<=len(x)/sr and e-s>=.6]
    assert len(rows)>=12 and all(a[0]<b[0] for a,b in zip(rows,rows[1:]))
    # Entire track, source annotations independent of engine; target clock known from transform.
    y=x.copy();delay=.2;ratio=1.;extra=0.;pivot=len(x)//2/sr
    if o.case in ("phase","phase_alt"):
        lo,hi=int(len(x)*.25),int(len(x)*.55)
        period=sr//2 if o.case=="phase" else sr//3
        y[lo:hi]*=np.where(np.arange(hi-lo)//period%2,1,-1)
    elif o.case=="tempo":
        y=resample_poly(x,10,11);ratio=10/11
    elif o.case=="slower":
        y=resample_poly(x,11,10);ratio=11/10
    elif o.case=="wrong":
        y=x[::-1].copy()
    else:
        k=int(pivot*sr);y=np.r_[x[:k],np.zeros(2*sr),x[k:]];extra=2.
    y=np.r_[np.zeros(round(delay*sr)),y*.72]
    expected=[]
    for s,e in rows:
        if o.case=="wrong" or (extra and s<pivot<e):expected.append(None)
        else:
            off=extra if s>=pivot else 0.
            expected.append((s*ratio+off+delay,e*ratio+off+delay))
    root=P("v362").resolve();root.mkdir(exist_ok=True)
    def write(name,z):
        p=root/name;wavfile.write(p,sr,(np.clip(z,-1,1)*32767).astype(np.int16));return sha(p)
    ann=root/"reference.json";ann.write_text(json.dumps(dict(recording_id="REF00000001",annotator_id="JamendoLyrics_manual_word_derived_line_times",lines=[dict(line_id=str(i),start=s,end=e) for i,(s,e) in enumerate(rows)])))
    p=dict(pair_id="v362",reference=dict(video_id="REF00000001",wav="reference.wav",sha256=write("reference.wav",x),duration_seconds=len(x)/sr,annotations="reference.json",annotations_sha256=sha(ann)),target=dict(video_id="TGT00000001",wav="target.wav",sha256=write("target.wav",y),duration_seconds=len(y)/sr))
    # Alternate order across jobs. Report timing as descriptive only, not controlled speed.
    old=scale if ratio!=1 else phase
    runs={}
    for key,fn in ([("old",old),("new",new)] if o.song%2==0 else [("new",new),("old",old)]):
        t=time.perf_counter();r=fn(root,p);elapsed=time.perf_counter()-t
        assert r["requires_review"] and not r["automatic_projection"] and not r["target_truth_used"]
        assert [v["line_id"] for v in r["rows"]]==[str(i) for i in range(len(rows))]
        correct=bad=0;errs=[];good=[]
        for i,(v,e) in enumerate(zip(r["rows"],expected)):
            if v["status"]!="review":continue
            assert abs(v["display_at"]-max(0,v["start"]-1))<1e-8
            err=max(abs(v["start"]-e[0]),abs(v["end"]-e[1])) if e else None
            if err is None or err>.25:bad+=1
            else:correct+=1;errs.append(err*1000);good.append(i)
        runs[key]=dict(correct=correct,incorrect=bad,eligible=sum(e is not None for e in expected),proposed=r["proposed"],p95_ms=float(np.percentile(errs,95)) if errs else None,seconds=elapsed,correct_ids=good,diag=r.get("v365"),phase=r.get("phase_absolute"),scale=r.get("v363"))
    lost=sorted(set(runs["old"]["correct_ids"])-set(runs["new"]["correct_ids"]))
    report=dict(song=name,case=o.case,source_seconds=len(x)/sr,source_sha256=sha(P("hold")/(name+".mp3")),annotation_sha256=sha(P("hold")/(name+".csv")),reference_annotations="human_word_derived_lines",target_truth="known_transform_not_independent_instrumental",results=runs,prior_correct_lost=lost,formal_gate6=False,projection_authority=False)
    P("report.json").write_text(json.dumps(report,indent=2,allow_nan=False));print("ASTRA_RESULT "+json.dumps(report,allow_nan=False),flush=True)
    # This diagnostic fails unsafe regression, not low coverage; both remain visible.
    assert not lost and runs["new"]["incorrect"]<=runs["old"]["incorrect"],report
    if o.case=="wrong":assert runs["new"]["proposed"]==0,report
if __name__=="__main__":main()
