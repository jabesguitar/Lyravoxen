"""Generate private, fixed signal probes. No lyrics or guessed reference times."""
import hashlib,json,sys
from pathlib import Path
from scipy.io import wavfile
from pt_clock import load
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
song=int(sys.argv[1])
for n in range(3):
    load(n)
for j in range(3):
    root=Path("fixtures",str(j))
    root.mkdir(parents=True,exist_ok=True)
    a,b=Path(f"voice{song}.wav"),Path(f"music{j}.wav")
    ra,x=wavfile.read(a)
    rb,y=wavfile.read(b)
    assert ra==rb==22050
    ref="PTBRSRC000"+str(song)
    tgt="PTBRTGT000"+str(j)
    rows=[dict(line_id=str(i),start=s+1.,end=s+5.) for i,s in enumerate(range(0,int(len(x)/ra)-5,6))]
    (root/"reference.wav").write_bytes(a.read_bytes())
    (root/"target.wav").write_bytes(b.read_bytes())
    ann=root/"reference.json"
    ann.write_text(json.dumps(dict(recording_id=ref,lines=rows)))
    pid=hashlib.sha256("|".join([ref,tgt,sha(a),sha(b),sha(ann)]).encode()).hexdigest()
    p=dict(pair_id=pid,reference=dict(video_id=ref,wav="reference.wav",sha256=sha(a),duration_seconds=len(x)/ra,annotations="reference.json",annotations_sha256=sha(ann)),target=dict(video_id=tgt,wav="target.wav",sha256=sha(b),duration_seconds=len(y)/rb))
    (root/"manifest.json").write_text(json.dumps(dict(authorized_local_inputs=True,pairs=[p])))
    (root.parent/(str(j)+".json")).write_text(json.dumps([None]*len(rows)))
