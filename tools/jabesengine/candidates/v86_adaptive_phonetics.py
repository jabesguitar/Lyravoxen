"""V86 adaptive phonetics: controlled comparison, no production authority.
Compare signal-tempo changes and baseline-guided original-rate windows.
Baseline agreement is not independently annotated accuracy. No audio or lyrics published.
"""
import hashlib,json,math,pathlib,statistics,subprocess,sys,time,re,unicodedata
import numpy as np
import torch
import whisperx
import imageio_ffmpeg
from v82_phonetic_runtime import resolve
root=pathlib.Path(sys.argv[1]).resolve()
old=json.loads(pathlib.Path(sys.argv[2]).read_text())
worker=pathlib.Path(__file__).resolve().parents[3]/"tools/whisperx-aligner/align.py"
source=root/"3-v.mp3"
def sha(p):
    with p.open("rb") as f:return hashlib.file_digest(f,"sha256").hexdigest()
assert sha(source)==old["hashes"]["3-v"],"recording identity"
ffmpeg=pathlib.Path(imageio_ffmpeg.get_ffmpeg_exe()).resolve(strict=True)
_,model_dir,_=resolve(dict(python=sys.executable,model_directory=str(root/"models"),environment_manifest=str(root/"attestation.json"),ffmpeg=str(ffmpeg)),worker)
torch.set_num_threads(2)
try:torch.set_num_interop_threads(1)
except RuntimeError:pass
lines=["Plena paz e santo gozo","Tenho em ti, ó meu Jesus"]
wrong="O trem chegou cedo. O jardim estava cheio de pedras."
text=" ".join(lines)
def words(s):return re.findall(r"[^\W_]+",unicodedata.normalize("NFC",s).casefold())
def decode(speed=1.):
    filters=[];remaining=speed
    while remaining>2:
        filters.append("atempo=2");remaining/=2
    if remaining!=1:filters.append("atempo="+str(remaining))
    cmd=[str(ffmpeg),"-nostdin","-v","error","-i",str(source),"-t","40","-ac","1","-ar","16000","-f","f32le","-"]
    # Trim on the original sample clock, then apply the tempo filter.
    if filters:cmd=[str(ffmpeg),"-nostdin","-v","error","-i",str(source),"-af","atrim=end=40,"+",".join(filters),"-ac","1","-ar","16000","-f","f32le","-"]
    return np.frombuffer(subprocess.check_output(cmd,timeout=60),dtype="<f4").copy()
report=dict(schema="fastsync-v86-adaptive-phonetics-v1",audioSha256=sha(source),independentAnnotations=False,productionApproved=False,automaticProjection=False,cases={})
out=pathlib.Path("v86-adaptive.json")
def save():
    out.write_text(json.dumps(report,indent=2,allow_nan=False),encoding="utf-8")
save()
t=time.perf_counter()
model,metadata=whisperx.load_align_model(language_code="pt",device="cpu",model_name="jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",model_dir=str(model_dir))
report["residentModelLoadSeconds"]=time.perf_counter()-t
def probe(audio,transcript,speed=1.,offset=0.):
    t=time.perf_counter()
    try:
        with torch.inference_mode():
            d=whisperx.align([dict(start=0.,end=len(audio)/16000,text=transcript)],model,metadata,audio,"cpu",return_char_alignments=False)
        elapsed=time.perf_counter()-t
        rows=[]
        for q in d.get("word_segments",[]):
            if not all(k in q for k in ("start","end","score","word")):continue
            a,b,s=map(float,(q["start"],q["end"],q["score"]))
            if not math.isfinite(a+b+s) or not 0<=a<b<=len(audio)/16000+.05 or not 0<=s<=1:continue
            rows.append((q["word"],a*speed+offset,b*speed+offset,s))
        expected=words(transcript)
        match=[w for q in rows for w in words(q[0])]==expected and len(rows)==len(expected)
        accepted=bool(match and all(q[3]>=.55 for q in rows) and all(a[2]<=b[1]+1e-6 for a,b in zip(rows,rows[1:])))
        return dict(seconds=elapsed,expectedWords=len(expected),returnedWords=len(rows),lexicalSequenceMatches=match,scoreMedian=statistics.median(q[3] for q in rows) if rows else None,gateAccepted=accepted),rows
    except Exception as exc:
        return dict(error=type(exc).__name__,gateAccepted=False,seconds=time.perf_counter()-t),[]
def comparison(rows,base):
    if len(rows)!=len(base) or not rows or any(words(a[0])!=words(b[0]) for a,b in zip(rows,base)):return None
    return max(max(abs(a[1]-b[1]),abs(a[2]-b[2])) for a,b in zip(rows,base))*1000
original=decode()
base_result,base=probe(original,text)
report["cases"]["1x"]=dict(positive=base_result,negative=probe(original,wrong)[0],signalSeconds=len(original)/16000)
save()
for speed in (1.5,2.,3.,5.):
    t=time.perf_counter()
    audio=decode(speed)
    decode_s=time.perf_counter()-t
    pos,rows=probe(audio,text,speed)
    neg,_=probe(audio,wrong,speed)
    delta=comparison(rows,base)
    report["cases"][str(speed)+"x"]=dict(positive=pos,negative=neg,decodeSeconds=decode_s,signalSeconds=len(audio)/16000,maxBaselineDeltaMs=delta,originalAudioSecondsPerComputeSecond=40/max(.000001,decode_s+pos["seconds"]),candidateOnly=bool(base_result["gateAccepted"] and pos["gateAccepted"] and not neg["gateAccepted"] and delta is not None and delta<=250))
    save()
# Oracle-guided windows: assess potential of a local original-rate check,
# not proof that the automatic locator knows these boundaries.
if base_result["lexicalSequenceMatches"]:
    rows=[];results=[];n=0
    for line in lines:
        count=len(words(line));chunk=base[n:n+count];n+=count
        lo=max(0,int((chunk[0][1]-1)*16000));hi=min(len(original),math.ceil((chunk[-1][2]+1)*16000))
        r,q=probe(original[lo:hi],line,offset=lo/16000)
        results.append(dict(windowSeconds=(hi-lo)/16000,**r));rows.extend(q)
    report["originalRateWindows"]=dict(baselineGuided=True,segments=results,seconds=sum(r["seconds"] for r in results),maxBaselineDeltaMs=comparison(rows,base))
save()
print("V86_ADAPTIVE",json.dumps(report,allow_nan=False),flush=True)
# Diagnostic report is valid even when all accelerated candidates abstain.
