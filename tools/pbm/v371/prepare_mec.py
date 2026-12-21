
"""Full historical public MEC pair, frozen machine annotations, no human certification.
Compare actual adaptive and previous workers, plus negative and structural controls.
No new lyrics, no player modification. Known pair: NOT heldout composition.
"""
import argparse,hashlib,json,pathlib,sys,time
import numpy as np
import librosa
from scipy.io import wavfile
P=pathlib.Path
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    ap=argparse.ArgumentParser();ap.add_argument("--history",required=True);ap.add_argument("--case",choices=["full","cut","insert","wrong"],required=True);a=ap.parse_args()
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
    root=P("fixtures",a.case).resolve();root.mkdir(parents=True,exist_ok=True)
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
    target=dict(video_id="TGT0000000"+str(["full","cut","insert","wrong"].index(a.case)),wav="target.wav",sha256=wav("target.wav",z),duration_seconds=len(z)/sr)
    p=dict(pair_id=a.case,reference=ref,target=target)
    pair="|".join([ref["video_id"],target["video_id"],ref["sha256"],target["sha256"],sha(ann)])
    p["pair_id"]=hashlib.sha256(pair.encode()).hexdigest()
    (root/"manifest.json").write_text(json.dumps(dict(authorized_local_inputs=True,pairs=[p])))
    (root.parent/(a.case+".json")).write_text(json.dumps(expected))

if __name__=="__main__":main()
