"""Full historical public MEC pair, frozen machine annotations, no human certification.
Compare actual adaptive and previous workers, plus negative and structural controls.
No new lyrics, no player modification. Known pair: NOT heldout composition.
"""
import argparse,hashlib,json,pathlib,sys,time
import numpy as np
import librosa
from scipy.io import wavfile
from v264_cooperative_review_v338 import review as legacy
from v264_cooperative_review import review as adaptive
P=pathlib.Path
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    ap=argparse.ArgumentParser();ap.add_argument("--history",required=True);ap.add_argument("--output",required=True);ap.add_argument("--case",choices=["full","cut","insert","wrong"],required=True);a=ap.parse_args()
    historical=P(a.history);d=json.loads((historical/"v278_results.json").read_text())["cold"]
    hashes=["77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7","0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"]
    assert d["source"]==hashes
    def read(n,h):
        p=P("media")/(n+".ogg");assert sha(p)==h
        x,sr=librosa.load(p,sr=22050,mono=True);assert sr==22050
        return x
    x,y=[read(n,h) for n,h in zip(("choral","instrumental"),hashes)];sr=22050
    # Full duration; transform target only. Keep old machine proposals as diagnostic references.
    selected=sorted(d["candidates"],key=lambda r:r["start"])
    assert len(selected)==20 and all(r["end"]<=len(x)/sr for r in selected)
    root=P("v361-fixture").resolve();root.mkdir(exist_ok=True)
    def wav(n,z):
        p=root/n;wavfile.write(p,sr,(np.clip(z,-1,1)*32767).astype(np.int16));return sha(p)
    refs=[dict(line_id=str(i),start=r["start"],end=r["end"]) for i,r in enumerate(selected)]
    ann=root/"reference.json";ann.write_text(json.dumps(dict(recording_id="REF00000001",annotator_id="historical_machine_proposals_not_human_truth",lines=refs)))
    ref=dict(video_id="REF00000001",wav="reference.wav",sha256=wav("reference.wav",x),annotations="reference.json",annotations_sha256=sha(ann),duration_seconds=len(x)/sr)
    lo,hi=90,96;z=y;expected=[]
    if a.case=="cut":z=np.r_[y[:lo*sr],y[hi*sr:]]
    if a.case=="insert":z=np.r_[y[:lo*sr],np.zeros(2*sr),y[lo*sr:]]
    if a.case=="wrong":z=y[::-1].copy()
    for r in selected:
        s,e=r["target_start"],r["target_end"]
        if a.case=="wrong":expected.append(None)
        elif a.case=="cut" and s<hi and e>lo:expected.append(None)
        elif a.case=="insert" and s<lo<e:expected.append(None)
        else:
            off=-6 if a.case=="cut" and s>=hi else 2 if a.case=="insert" and s>=lo else 0
            expected.append((s+off,e+off))
    target=dict(video_id="TGT00000001",wav="target.wav",sha256=wav("target.wav",z),duration_seconds=len(z)/sr)
    p=dict(pair_id=a.case,reference=ref,target=target)
    def run(fn):
        t=time.perf_counter();r=fn(root,p);secs=time.perf_counter()-t
        assert r["requires_review"] and not r["automatic_projection"] and not r["target_truth_used"]
        assert [v["line_id"] for v in r["rows"]]==[v["line_id"] for v in refs]
        return r,secs
    before,t0=run(legacy);after,t1=run(adaptive)
    def metrics(r):
        rows=r["rows"];errors=[];unexpected=[];proposed=[]
        for i,(v,e) in enumerate(zip(rows,expected)):
            if v["status"]!="review":continue
            proposed.append(i)
            assert abs(v["display_at"]-max(0,v["start"]-1))<1e-8
            if e is None:unexpected.append(i);continue
            errors.append(max(abs(v["start"]-e[0]),abs(v["end"]-e[1]))*1000)
        return dict(proposed=len(proposed),eligible=sum(e is not None for e in expected),unexpected=unexpected,diagnostic_within_250ms=sum(v<=250 for v in errors),median_agreement_ms=float(np.median(errors)) if errors else None,p95_agreement_ms=float(np.percentile(errors,95)) if errors else None,proposed_ids=proposed)
    b,c=metrics(before),metrics(after)
    prior={v["line_id"]:v for v in before["rows"] if v["status"]=="review"}
    now={v["line_id"]:v for v in after["rows"] if v["status"]=="review"}
    changed=[k for k,v in prior.items() if k not in now or abs(v["start"]-now[k]["start"])>.125 or abs(v["end"]-now[k]["end"])>.125]
    report=dict(case=a.case,reference_seconds=len(x)/sr,target_seconds=len(z)/sr,source_sha256=hashes,before=b,after=c,before_seconds=t0,after_seconds=t1,prior_review_changed=changed,adaptive=after["v360"],human_truth=False,independent_composition=False,projection_authority=False)
    P(a.output).write_text(json.dumps(report,indent=2,allow_nan=False))
    print("V361_REAL "+json.dumps(report,allow_nan=False),flush=True)
    # Diagnostic gates: never accept reversed recording or a known removed span;
    # don't promote if previous review cues disappear/change.
    assert not changed and not c["unexpected"],report
if __name__=="__main__":main()
