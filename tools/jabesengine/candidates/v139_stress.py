"""Deterministic independent timing stress controls on generated PCM (not songs)."""
import json,tempfile,pathlib,math
import numpy as np
from scipy.io import wavfile
from private_pair_batch import digest
from blind_phrase_draft import propose

RATE=22050
spans=[1.,9.,17.,25.]
def cases(root,seed):
    rng=np.random.default_rng(seed)
    t=np.arange(34*RATE)/RATE
    raw=rng.normal(0,.13,len(t))+.10*np.sin(2*np.pi*(160*t+seed%7*t*t))
    x=(np.clip(raw,-.95,.95)*32767).astype(np.int16)
    def write(n,z):
        p=root/n;wavfile.write(p,RATE,z);return digest(p)
    ref=dict(video_id="FIXTURE0001",wav="ref.wav",sha256=write("ref.wav",x),annotations="ref.json")
    (root/"ref.json").write_text(json.dumps(dict(recording_id=ref["video_id"],lines=[dict(line_id=str(i),start=s,end=s+1) for i,s in enumerate(spans)])))
    ref["annotations_sha256"]=digest(root/"ref.json")
    silence=lambda n:np.zeros(round(RATE*n),dtype=np.int16)
    delay=1+(seed%3)*.5
    lead=lambda y:np.r_[silence(delay),y]
    truth=lambda offsets:[None if a is None else a+delay for a in offsets]
    variants=[("delay",lead(x),truth(spans)),
              ("gain",lead((x*.6).astype(np.int16)),truth(spans)),
              ("noise",lead(np.clip(x.astype(np.int32)+rng.integers(-1000,1000,len(x)),-32768,32767).astype(np.int16)),truth(spans)),
              ("insert",lead(np.r_[x[:16*RATE],silence(3),x[16*RATE:]]),truth([1,9,20,28])),
              ("cut",lead(np.r_[x[:16*RATE],x[24*RATE:]]),truth([1,9,None,17])),
              ("wrong",rng.integers(-13000,13000,36*RATE,dtype=np.int16),[None]*4)]
    out=[]
    for i,(name,y,expected) in enumerate(variants):
        file=name+".wav";sha=write(file,y)
        pair=dict(pair_id=name,reference=ref,target=dict(video_id=f"TARGET{i:05d}",wav=file,sha256=sha))
        report=propose(root,pair)
        assert report["target_truth_used"] is False and report["automatic_projection"] is False and report["requires_review"] is True
        assert len(report["rows"])==4
        for row,wanted in zip(report["rows"],expected):
            if wanted is None: assert row["status"]!="review",(seed,name,row)
            else:
                assert row["status"]=="review",(seed,name,row)
                assert abs(row["start"]-wanted)<.003,(seed,name,row,wanted)
                assert abs(row["end"]-(wanted+1))<.003
                assert abs(row["display_at"]-max(0,row["start"]-1))<1e-9
        out.append(dict(seed=seed,case=name,checked=len(expected),proposals=report["proposed"]))
    return out
if __name__=="__main__":
    result=[]
    with tempfile.TemporaryDirectory() as d:
        for seed in (139,140,141,142):
            root=pathlib.Path(d)/str(seed);root.mkdir()
            result.extend(cases(root,seed))
    print("V139_STRESS "+json.dumps(dict(cases=len(result),intervals=sum(r["checked"] for r in result),synthetic=True,verified=True,rows=result)))
