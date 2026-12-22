"""V397: transfer 52 experimental unvalidated PT-BR estimates to a real voiceless target."""
import argparse,hashlib,json,pathlib,sys,time
import numpy as np
import librosa
from scipy.io import wavfile
from v264_cooperative_review_v338 import review as legacy
from v264_cooperative_review import review as adaptive
P=pathlib.Path
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    ap=argparse.ArgumentParser();ap.add_argument("--history",required=True);ap.add_argument("--output",required=True);ap.add_argument("--case",choices=["tempo","modulation","break"],required=True);a=ap.parse_args()
    historical=P(a.history);d=json.loads((historical/"v278_results.json").read_text())["cold"]
    hashes=["77872e1db0e14fdc50c86202c060348dc9bb36c5cef422fdabed87af8715cbe7","0e496ce2ac3b69d922e297e9d13e94fde8bb7ced2239d2309037e4643d76a832"]
    assert d["source"]==hashes
    def read(n,h):
        p=P("media")/(n+".ogg");assert sha(p)==h
        x,sr=librosa.load(p,sr=22050,mono=True);assert sr==22050
        return x
    x,y=[read(n,h) for n,h in zip(("choral","instrumental"),hashes)];sr=22050
    # Full duration; transform target only. Keep old machine proposals as diagnostic references.
    seed=json.loads(P(__file__).with_name('mec397.json').read_text())
    assert seed["projection_authority"] is False
    selected=seed["rows"]
    assert len(selected)==52 and all(r["end"]<=len(x)/sr for r in selected)
    root=P("v361-fixture").resolve();root.mkdir(exist_ok=True)
    def wav(n,z):
        p=root/n;wavfile.write(p,sr,(np.clip(z,-1,1)*32767).astype(np.int16));return sha(p)
    refs=[dict(line_id=str(i),start=r["start"],end=r["end"]) for i,r in enumerate(selected)]
    ann=root/"reference.json";ann.write_text(json.dumps(dict(recording_id="REF00000001",annotator_id="historical_machine_proposals_not_human_truth",lines=refs)))
    ref=dict(video_id="REF00000001",wav="reference.wav",sha256=wav("reference.wav",x),annotations="reference.json",annotations_sha256=sha(ann),duration_seconds=len(x)/sr)
    if a.case=="tempo":
        z=librosa.effects.time_stretch(y,rate=1.04)
    if a.case=="modulation":
        z=np.r_[y[:100*sr],librosa.effects.pitch_shift(y[100*sr:],sr=sr,n_steps=2)]
    if a.case=="break":
        z=np.r_[np.zeros(3*sr),y[:90*sr],y[72*sr:90*sr],y[90*sr:]]
    target=dict(video_id="TGT00000001",wav="target.wav",sha256=wav("target.wav",z),duration_seconds=len(z)/sr)
    p=dict(pair_id=a.case,reference=ref,target=target)
    def run(fn):
        t=time.perf_counter();r=fn(root,p);secs=time.perf_counter()-t
        assert r["requires_review"] and not r["automatic_projection"] and not r["target_truth_used"]
        assert [v["line_id"] for v in r["rows"]]==[v["line_id"] for v in refs]
        return r,secs
    out,secs=run(adaptive)
    rows=[]
    for i,v in enumerate(out['rows']):
        if v['status']!='review':continue
        assert abs(v['display_at']-max(0,v['start']-1))<1e-8
        assert 0<=v['start']<v['end']<=len(z)/sr
        rows.append(dict(index=i,start=v['start'],end=v['end'],display=v['display_at']))
    receipt=dict(case=a.case,source=hashes,rows=rows,seconds=secs,human_truth=False,projection_authority=False)
    path=P(a.output)
    path.write_text(json.dumps(receipt,allow_nan=False))
    assert json.loads(path.read_text())==receipt
    print('MEC397',a.case,len(rows),round(secs,2),sha(path),flush=True)
    # Classify in a separate pass with no influence on alignment.
    from guard399 import filter_spans
    base={r['index']:r for r in json.loads(P(__file__).with_name('full397.json').read_bytes())['rows']}
    guarded=filter_spans(selected,rows)
    for mode,view in [('original',rows),('guarded',guarded)]:
        errors=[];cross=[];unscored=[]
        for r in view:
            k=r['index']
            if k not in base:unscored.append(k);continue
            u,v=base[k]['start'],base[k]['end']
            if a.case=='break' and u<90<v:cross.append(k);continue
            if a.case=='break' and u<90 and v>72:unscored.append(k);continue
            factor=1/1.04 if a.case=='tempo' else 1
            delta=(3 if v<=90 else 21) if a.case=='break' else 0
            errors.append(max(abs(r[edge]-base[k][edge]*factor-delta) for edge in ['start','end']))
        print('VARIANT405',a.case,mode,len(view),'comparable',len(errors),'within250',sum(t<=.25 for t in errors),'max',max(errors,default=None),'cross',cross,'ambiguous',unscored,flush=True)
if __name__=='__main__':main()
