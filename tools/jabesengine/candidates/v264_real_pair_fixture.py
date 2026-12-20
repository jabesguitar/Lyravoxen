import sys,json,hashlib
from pathlib import Path
import numpy as np
import soundfile as sf
from scipy.signal import resample_poly
from scipy.io import wavfile
from math import gcd
from private_pair_batch import digest
from v264_cooperative_review import cooperative
root=Path(sys.argv[1]).resolve();root.mkdir(exist_ok=True)
def read(name,expected):
    f=root/(name+".ogg")
    if hashlib.sha1(f.read_bytes()).hexdigest()!=expected:raise ValueError("source hash")
    x,sr=sf.read(f,dtype="float32",always_2d=True)
    x=x[:65*sr].mean(axis=1);g=gcd(sr,22050)
    x=resample_poly(x,22050//g,sr//g)
    if len(x)<65*22050-2:raise ValueError("length")
    return (np.clip(x[:65*22050],-.999,.999)*32767).astype(np.int16)
a=read("choral","2c833a237214afa98c09c244dc6715b88feb70f7")
b=read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a")
def audio(name,x):
    f=root/(name+".wav");wavfile.write(f,22050,x);return digest(f)
ref=dict(video_id="MECREF00001",wav="ref.wav",sha256=audio("ref",a),annotations="reference.json")
f=root/"reference.json";f.write_text(json.dumps(dict(recording_id=ref["video_id"],lines=[dict(line_id="0",start=42.46,end=46.02)])))
ref["annotations_sha256"]=digest(f)
for name,x,vid in [("real",b,"MECTGT00001"),("negative",b[::-1].copy(),"MECTGT00002")]:
    p=dict(pair_id=name,reference=ref,target=dict(video_id=vid,wav=name+".wav",sha256=audio(name,x),duration_seconds=len(x)/22050))
    (root/(name+".json")).write_text(json.dumps(dict(authorized_local_inputs=True,pairs=[p])))
    hit=cooperative(root,p,["0"])
    print("V264_PAIR "+json.dumps(dict(case=name,proposals=hit,reference_independent=False)),flush=True)
    if (name=="real")!=bool(hit):raise ValueError("cooperative gate")
