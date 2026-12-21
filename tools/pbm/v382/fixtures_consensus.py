"""Temporary first-stanza pairs from verified public material. No timing labels."""
import hashlib,json,sys,os,platform,importlib.metadata as md,time,subprocess,math,statistics
from unittest.mock import patch
import pt_clock,voice as voice_module,v120_review
from pathlib import Path
from scipy.io import wavfile
from pt_clock import load
from voice import (decode,identify,fit_clock,align,candidates,repair,first_stanza,
                   snapshot_download,WhisperModel,resample_poly)
def model(threads):
    out=snapshot_download(repo_id="Systran/faster-whisper-small",
        revision="536b0662742c02347bc0e980a01041f333bce120",local_dir="small",
        allow_patterns=["model.bin","config.json","tokenizer.json","vocabulary.txt"])
    with (Path(out)/"model.bin").open("rb") as f:
        assert hashlib.file_digest(f,"sha256").hexdigest()=="3e305921506d8872816023e4c273e75d2419fb89b24da97b4fe7bce14170d671"
    model=WhisperModel(str(out),device="cpu",compute_type="int8",cpu_threads=threads,local_files_only=True)
    return model

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
song=int(sys.argv[1])
original_fetch=pt_clock.fetch
def retry_fetch(url,dest):
    for attempt in range(2):
        try:
            return original_fetch(url,dest)
        except subprocess.CalledProcessError as exc:
            if attempt or exc.returncode not in (6,7,28,52,56):raise
            time.sleep(2)
with patch.object(pt_clock,"fetch",retry_fetch):
    for n in range(3):load(n)
refs={str(i):decode(Path(f"voice{i}.mp3"),"ffmpeg")[0] for i in range(3)}
raw=decode(Path(f"music{song}.mp3"),"ffmpeg")[0]
winner,hits,counts=identify(raw,refs)
assert winner==str(song) and all(n<2 for key,n in counts.items() if key!=winner)
hits=fit_clock(hits)
voice,back=[resample_poly(z[:22050*80],320,441).astype("f") for z in (refs[winner],raw)]
music,clock=align(voice,back,hits,16000)
lines=first_stanza(Path(f"source{song}.html").read_bytes())
def qualified(mapping):
    return {k:(float(s),float(e)) for k,(s,e) in mapping.items()
            if math.isfinite(s+e) and 1<=s<e and min(abs(h["referenceStart"]+3-s) for h in hits)<=6}
def one_view(threads,shift=0):
    tick=time.monotonic()
    engine=model(threads)
    original=v120_review.attention
    def shifted(model,pcm,group,offset):
        adjusted=offset+shift
        # Do not create incomplete/negative windows or relax any gate.
        if adjusted<0 or adjusted+30>len(pcm)/16000:adjusted=offset
        return original(model,pcm,group,adjusted)
    with patch.object(v120_review,"attention",shifted),patch.object(voice_module,"attention",shifted):
        old=candidates(engine,voice,music,lines)
        found,stats=repair(engine,voice,music,lines,old)
    assert all(found[k]==v for k,v in old.items())
    result=qualified(found)
    del engine
    return result,dict(threads=threads,shift=shift,baseline=sorted(old),accepted=sorted(result),
                       repair_reasons=stats,seconds=round(time.monotonic()-tick,3))
def combine(base,views):
    out=dict(base)
    audit={}
    for k in sorted(set().union(*(set(v) for _,v in views))-set(base)):
        votes=[(label,v[k]) for label,v in views if k in v]
        points=[p for _,p in votes]
        # Thread variants alone are not independent acoustic evidence:
        # require an original and a shifted context, with agreement of ALL votes.
        if len(points)<2 or not any(label[1]==0 for label,_ in votes) or not any(label[1]!=0 for label,_ in votes):
            audit[k]="insufficient_context";continue
        if any(max(p[i] for p in points)-min(p[i] for p in points)>.25 for i in (0,1)):
            audit[k]="timing_conflict";continue
        # Use an actual accepted proposal, not an interpolated timestamp.
        candidate=min(points,key=lambda p:sum(abs(p[i]-statistics.median(q[i] for q in points)) for i in (0,1)))
        a,b=candidate
        if not all((j<k and e<=a) or (j>k and s>=b) for j,(s,e) in out.items()):
            audit[k]="overlap";continue
        out[k]=candidate;audit[k]="accepted_review_only"
    assert all(out[k]==v for k,v in base.items())
    return out,audit
# Small deterministic checks of the policy, not musical evidence.
assert combine({0:(1,2)},[((2,0),{1:(3,4)}),((1,1),{1:(3.1,4.1)})])[0][1] in [(3,4),(3.1,4.1)]
assert 1 not in combine({0:(1,2)},[((2,0),{1:(3,4)}),((4,0),{1:(3,4)})])[0]
assert 1 not in combine({0:(1,2)},[((2,0),{1:(3,4)}),((1,1),{1:(3.5,4.5)})])[0]
assert 1 not in combine({0:(1,2)},[((2,0),{1:(1.5,3)}),((1,1),{1:(1.5,3)})])[0]
base_rows,base_stat=one_view(1)
views=[((1,0),base_rows)]
stats=[base_stat]
# Same runner and same parsed text/audio across all thread counts.
for threads in (2,4):
    result,stat=one_view(threads)
    views.append(((threads,0),result));stats.append(stat)
# Additional window contexts only for incomplete baseline.
if len(base_rows)<len(lines):
    for shift in (-1,1):
        result,stat=one_view(1,shift)
        views.append(((1,shift),result));stats.append(stat)
found,decisions=combine(base_rows,views)
rows=[dict(line_id=str(k),start=s,end=e) for k,(s,e) in sorted(found.items())]
assert rows
print("V382_SOURCE_CONSENSUS",json.dumps(dict(song=song,total=len(lines),base=sorted(base_rows),
      combined=sorted(found),decisions=decisions,views=stats,
      canonical_text_sha256=hashlib.sha256(json.dumps(lines,ensure_ascii=False,separators=(",",":")).encode()).hexdigest(),
      inputs={str(p):sha(p) for p in [Path(f"voice{song}.mp3"),Path(f"music{song}.mp3"),Path(f"voice{song}.wav"),Path(f"music{song}.wav"),Path(f"source{song}.html")]},
      versions={k:md.version(k) for k in ("numpy","scipy","faster-whisper","ctranslate2","tokenizers")},
      review_only=True),sort_keys=True),flush=True)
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
