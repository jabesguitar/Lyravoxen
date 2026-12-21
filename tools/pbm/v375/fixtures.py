"""Temporary first-stanza pairs from verified public material. No timing labels."""
import hashlib,json,sys
from pathlib import Path
from scipy.io import wavfile
from pt_clock import load
from voice import (decode,identify,fit_clock,align,candidates,repair,first_stanza,
                   snapshot_download,WhisperModel,resample_poly)
def model():
    out=snapshot_download(repo_id="Systran/faster-whisper-small",
        revision="536b0662742c02347bc0e980a01041f333bce120",local_dir="small",
        allow_patterns=["model.bin","config.json","tokenizer.json","vocabulary.txt"])
    with (Path(out)/"model.bin").open("rb") as f:
        assert hashlib.file_digest(f,"sha256").hexdigest()=="3e305921506d8872816023e4c273e75d2419fb89b24da97b4fe7bce14170d671"
    model=WhisperModel(str(out),device="cpu",compute_type="int8",cpu_threads=4,local_files_only=True)
    return model

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
song=int(sys.argv[1])
for n in range(3):
    load(n)
refs={str(i):decode(Path(f"voice{i}.mp3"),"ffmpeg")[0] for i in range(3)}
raw=decode(Path(f"music{song}.mp3"),"ffmpeg")[0]
winner,hits,counts=identify(raw,refs)
assert winner==str(song) and all(n<2 for key,n in counts.items() if key!=winner)
hits=fit_clock(hits)
voice,back=[resample_poly(z[:22050*80],320,441).astype("f") for z in (refs[winner],raw)]
music,clock=align(voice,back,hits,16000)
lines=first_stanza(Path(f"source{song}.html").read_bytes())
engine=model()
old=candidates(engine,voice,music,lines)
found,stats=repair(engine,voice,music,lines,old)
assert all(found[k]==v for k,v in old.items())
rows=[dict(line_id=str(k),start=s,end=e) for k,(s,e) in sorted(found.items())
      if min(abs(h["referenceStart"]+3-s) for h in hits)<=6 and s>=1]
assert rows
print("SOURCE_COUNT",len(lines),len(rows),flush=True)
Path("fixtures").mkdir(exist_ok=True)
Path("fixtures/text.json").write_text(json.dumps(lines),encoding="utf8")
for j in range(3):

    root=Path("fixtures",str(j))
    root.mkdir(parents=True,exist_ok=True)
    a,b=Path(f"voice{song}.wav"),Path(f"music{j}.wav")
    ra,x=wavfile.read(a)
    rb,y=wavfile.read(b)
    assert ra==rb==22050
    ref="PTBRSRC000"+str(song)
    tgt="PTBRTGT000"+str(j)
    (root/"reference.wav").write_bytes(a.read_bytes())
    (root/"target.wav").write_bytes(b.read_bytes())
    ann=root/"reference.json"
    ann.write_text(json.dumps(dict(recording_id=ref,lines=rows,phrase_count=len(lines),machine_estimates=True)))
    pid=hashlib.sha256("|".join([ref,tgt,sha(a),sha(b),sha(ann)]).encode()).hexdigest()
    p=dict(pair_id=pid,reference=dict(video_id=ref,wav="reference.wav",sha256=sha(a),duration_seconds=len(x)/ra,annotations="reference.json",annotations_sha256=sha(ann)),target=dict(video_id=tgt,wav="target.wav",sha256=sha(b),duration_seconds=len(y)/rb))
    (root/"manifest.json").write_text(json.dumps(dict(authorized_local_inputs=True,pairs=[p])))
    (root.parent/(str(j)+".json")).write_text(json.dumps([None]*len(lines)))
