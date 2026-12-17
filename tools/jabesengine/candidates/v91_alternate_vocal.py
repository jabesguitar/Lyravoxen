"""V87 independent acoustic lexical window locator, lab only.
Reuses the V48 Faster-Whisper small CPU INT8 model; no lyric prompt or forced
alignment oracle. Reference words are compared only after inference.
"""
import hashlib,json,math,pathlib,re,subprocess,sys,time,unicodedata
import numpy as np
import imageio_ffmpeg
from faster_whisper import WhisperModel
root=pathlib.Path(sys.argv[1]).resolve()
source=root/"alternate.mp3"
def sha(p):
    with p.open("rb") as f:return hashlib.file_digest(f,"sha256").hexdigest()
observed=sha(source)
assert sha(root/"small"/"model.bin")=="3e305921506d8872816023e4c273e75d2419fb89b24da97b4fe7bce14170d671"
def tokens(s):
    return re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())
expected=tokens("Plena paz e santo gozo Tenho em ti ó meu Jesus")
def read(p):
    a=np.frombuffer(subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-t","90","-ac","1","-ar","16000","-f","f32le","-"],timeout=45),dtype="<f4").copy()
    assert 0<len(a)<=1440000 and np.isfinite(a).all()
    return a
def match(rows):
    # Only a unique contiguous exact sequence can locate the known phrase.
    flat=[(t,a,b) for word,a,b in rows for t in tokens(word)]
    hits=[i for i in range(len(flat)-len(expected)+1) if [q[0] for q in flat[i:i+len(expected)]]==expected]
    return None if len(hits)!=1 else (flat[hits[0]][1],flat[hits[0]+len(expected)-1][2])
report=dict(schema="fastsync-v91-alternate-vocal-v1",audioSha256=observed,sameBytesAsPrevious=observed=="5406df5b809dfae09075b5b7c8763d340bb3ab86421c36b13efcd168df06f26c",realPlaybackControl=False,productionApproved=False,automaticProjection=False,independentTemporalAnnotations=False,model="existing-v48-small-int8",cases={})
out=pathlib.Path("v91-vocal.json")
def save():out.write_text(json.dumps(report,indent=2,allow_nan=False),encoding="utf-8")
save()
t=time.perf_counter()
model=WhisperModel(str(root/"small"),device="cpu",compute_type="int8",cpu_threads=2,num_workers=1,local_files_only=True)
report["modelLoadSeconds"]=time.perf_counter()-t
def scan(audio):
    start=time.perf_counter();results=[];located=None
    # Expand early window if it contains only intro, do not wait in real time.
    # 3s is an example, not an acceptance threshold.
    for length in (3,6,12,24,40,60,90):
        clip=audio[:length*16000];t=time.perf_counter()
        segments,_=model.transcribe(clip,language="pt",beam_size=1,word_timestamps=True,condition_on_previous_text=False,vad_filter=False)
        rows=[]
        for seg in segments:
            for q in seg.words or []:
                a,b=float(q.start),float(q.end)
                if math.isfinite(a+b) and 0<=a<b<=len(clip)/16000+.05:rows.append((q.word,a,b))
        hit=match(rows)
        results.append(dict(windowSeconds=len(clip)/16000,computeSeconds=time.perf_counter()-t,recognizedWords=sum(len(tokens(q[0])) for q in rows),exactUniquePhrase=hit is not None))
        if hit is not None:
            located=dict(start=hit[0],end=hit[1],elapsedSeconds=time.perf_counter()-start)
            break
        if len(clip)==len(audio):break
    return dict(windows=results,located=located,elapsedSeconds=time.perf_counter()-start)
report["cases"]["published_vocal"]=scan(read(source))
save()
# Deterministic synthetic harmonic control, not a real instrumental recording.
t=np.arange(40*16000,dtype=np.float32)/16000
control=(.12*np.sin(2*np.pi*220*t)+.06*np.sin(2*np.pi*330*t))*(.5+.5*np.sin(2*np.pi*2*t))
report["cases"]["synthetic_negative"]=scan(control.astype(np.float32))
report["candidateLocated"]=report["cases"]["published_vocal"]["located"] is not None
report["negativeRejected"]=report["cases"]["synthetic_negative"]["located"] is None
save()
print("V91_VOCAL",json.dumps(report,allow_nan=False),flush=True)
assert report["negativeRejected"],"synthetic negative unexpectedly matched"
