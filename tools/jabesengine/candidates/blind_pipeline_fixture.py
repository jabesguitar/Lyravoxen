"""End-to-end controlled inputs: blind proposal CLI, separate truth manifest, no songs downloaded."""
import json,pathlib,sys
import numpy as np
from scipy.io import wavfile
from private_pair_batch import digest

def main(root):
    root.mkdir(parents=True,exist_ok=True)
    sr=22050;rng=np.random.default_rng(14297)
    x=rng.normal(0,.14,sr*34)
    t=np.arange(len(x))/sr
    x+=.12*np.sin(2*np.pi*(170*t+3.1*t*t))
    x=(np.clip(x,-.97,.97)*32767).astype(np.int16)
    def write(name,pcm):
        wavfile.write(root/name,sr,pcm)
        return digest(root/name)
    sha=write("reference.wav",x)
    spans=[1.,9.,17.,25.]
    refid="FIXTURE0001"
    (root/"reference.json").write_text(json.dumps(dict(recording_id=refid,annotator_id="generated-reference",lines=[dict(line_id=str(i),start=s,end=s+1) for i,s in enumerate(spans)])),encoding="utf-8")
    ref=dict(video_id=refid,wav="reference.wav",sha256=sha,annotations="reference.json",annotations_sha256=digest(root/"reference.json"))
    silence=lambda n:np.zeros(sr*n,dtype=np.int16)
    delay=lambda z:np.r_[silence(2),z]
    cases=[
      ("delay",delay(x),[3,11,19,27]),
      ("gain",delay((x*.6).astype(np.int16)),[3,11,19,27]),
      ("noise",delay(np.clip(x.astype(np.int32)+rng.integers(-1200,1200,len(x)), -32768,32767).astype(np.int16)),[3,11,19,27]),
      ("insert",delay(np.r_[x[:16*sr],silence(3),x[16*sr:]]),[3,11,22,30]),
      ("cut",delay(np.r_[x[:16*sr],x[24*sr:]]),[3,11,None,19]),
      ("wrong",rng.integers(-13000,13000,36*sr,dtype=np.int16),[None]*4)
    ]
    pairs=[];truth=[]
    for i,(name,y,expected) in enumerate(cases):
        targetid=f"TARGET{i:05d}"
        wav=name+".wav";h=write(wav,y)
        pairs.append(dict(pair_id=name,reference=ref,target=dict(video_id=targetid,wav=wav,sha256=h)))
        truth.append(dict(pair_id=name,reference_id=refid,target_id=targetid,target_sha256=h,
            annotation_sha256=ref["annotations_sha256"],duration=len(y)/sr,expected=expected))
    (root/"manifest.json").write_text(json.dumps(dict(authorized_local_inputs=True,pairs=pairs)),encoding="utf-8")
    (root/"truth.json").write_text(json.dumps(truth),encoding="utf-8")
if __name__=="__main__":main(pathlib.Path(sys.argv[1]).resolve())
