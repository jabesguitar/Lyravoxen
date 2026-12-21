import json,pathlib,sys,hashlib
import numpy as np
from scipy.io import wavfile
SR=22050
def hash(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def sample(seed):
    r=np.random.default_rng(seed);x=np.zeros(42*SR)
    for i in range(168):
        a=i*SR//4;n=min((i+1)*SR//4,len(x))-a;t=np.arange(n)/SR
        f=55*2**(r.integers(0,25)/12);env=np.exp(-t*r.uniform(4,18))
        x[a:a+n]=.32*np.sin(2*np.pi*f*t)*env+.12*r.normal(size=n)*np.exp(-t*r.uniform(15,55))+.08*np.sin(2*np.pi*f*r.integers(3,9)*t)*env
    return np.clip(x*32767,-32767,32767).astype(np.int16)
root=pathlib.Path(sys.argv[1]).resolve();root.mkdir(parents=True,exist_ok=True)
for mode,id in [("clean","V360TGT0001"),("phase","V360TGT0002"),("cut","V360TGT0003"),("scale","V365TGT0004")]:
    d=root/mode;d.mkdir();x=sample(359);y=x.astype(float)
    if mode=="scale":
        from scipy.signal import resample_poly
        y=resample_poly(y,11,10)
    if mode=="phase":y[8*SR:18*SR]*=np.where(np.arange(10*SR)//(SR//2)%2,1,-1)
    if mode=="cut":y=np.r_[y[:28*SR],y[34*SR:]]
    y=np.r_[np.zeros(round(.2*SR)),np.clip(y*.72,-32767,32767)].astype(np.int16)
    wavfile.write(d/"reference.wav",SR,x);wavfile.write(d/"target.wav",SR,y)
    rid="V360REF0001"
    (d/"reference.json").write_text(json.dumps(dict(recording_id=rid,lines=[dict(line_id=str(i),start=s,end=s+1) for i,s in enumerate([3.,12.,19.,31.,37.])])))
    rh,th,ah=[hash(d/n) for n in ["reference.wav","target.wav","reference.json"]]
    pid=hashlib.sha256("|".join([rid,id,rh,th,ah]).encode()).hexdigest()
    p=dict(pair_id=pid,reference=dict(video_id=rid,wav="reference.wav",sha256=rh,duration_seconds=42.,annotations="reference.json",annotations_sha256=ah),target=dict(video_id=id,wav="target.wav",sha256=th,duration_seconds=len(y)/SR))
    (d/"manifest.json").write_text(json.dumps(dict(authorized_local_inputs=True,pairs=[p])))
