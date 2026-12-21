"""Prepare authorized pinned public test pairs. Never upload media or expected times."""
import csv,hashlib,json,pathlib,sys
import numpy as np
import librosa
from scipy.io import wavfile
from scipy.signal import resample_poly
from types import SimpleNamespace
P=pathlib.Path
NAMES=["Cortez_-_Feel__Stripped_","Lower_Loveday_-_Is_It_Right_","Rxbyn_-_Bad_Side"]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()

def make(o):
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
    root=P("fixtures",o.case).resolve();root.mkdir(parents=True,exist_ok=True)
    def write(name,z):
        p=root/name;wavfile.write(p,sr,(np.clip(z,-1,1)*32767).astype(np.int16));return sha(p)
    ann=root/"reference.json";ann.write_text(json.dumps(dict(recording_id="REF00000001",annotator_id="JamendoLyrics_manual_word_derived_line_times",lines=[dict(line_id=str(i),start=s,end=e) for i,(s,e) in enumerate(rows)])))
    p=dict(pair_id="v362",reference=dict(video_id="REF00000001",wav="reference.wav",sha256=write("reference.wav",x),duration_seconds=len(x)/sr,annotations="reference.json",annotations_sha256=sha(ann)),target=dict(video_id=f"ASTRATGT{o.index:03}",wav="target.wav",sha256=write("target.wav",y),duration_seconds=len(y)/sr))

    pair="|".join(["REF00000001",p["target"]["video_id"],p["reference"]["sha256"],p["target"]["sha256"],sha(ann)])
    p["pair_id"]=hashlib.sha256(pair.encode()).hexdigest()
    (root/"manifest.json").write_text(json.dumps(dict(authorized_local_inputs=True,pairs=[p])))
    (root.parent/(o.case+".json")).write_text(json.dumps(expected))

if __name__=="__main__":
    root=P("historical-input/tools/jabesengine/candidates")
    sys.path.insert(0,str(root.resolve()))
    from v278_fetch import get
    n=int(sys.argv[1])
    for row in json.loads((root/'v278_downloads.json').read_text())['jamendo'][3*n:3*n+2]:
        get(*row)
    for i,case in enumerate(["phase","phase_alt","structure","tempo","slower","wrong"]):
        make(SimpleNamespace(case=case,index=i,song=n))
