"""Controlled weak-vocal recognition on public-domain MEC recordings.
Human singing in original choir, artificially mixed at controlled levels.
This is NOT a real backing-vocal production, independent onset truth or gate 6."""
import json,sys,re,unicodedata,time,hashlib,subprocess
from pathlib import Path
import numpy as np
import imageio_ffmpeg
from faster_whisper import WhisperModel
R=16000
ROOT=Path(sys.argv[1])
def read(name):
    p=ROOT/(name+".ogg")
    expected={"choral":"2c833a237214afa98c09c244dc6715b88feb70f7","instrumental":"61f67b1f444a46e3dac05a22b5f4ababe2f67a5a"}[name]
    if hashlib.sha1(p.read_bytes()).hexdigest()!=expected:raise ValueError("source digest")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-ss","16","-i",str(p),"-t","40","-ac","1","-ar",str(R),"-f","f32le","-"],timeout=60)
    a=np.frombuffer(raw,dtype="<f4").copy()
    if not 30*R<=len(a)<=40*R or not np.isfinite(a).all():raise ValueError("audio length "+str(len(a)))
    return a
def norm(s):return re.findall(r"[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())
# Public-domain anthem text, never sent as a prompt to ASR.
expected=[norm(s) for s in ("Ouviram do Ipiranga as margens plácidas","De um povo heroico o brado retumbante","E o sol da liberdade em raios fúlgidos","Brilhou no céu da pátria nesse instante")]
def rms(a):return float(np.sqrt(np.mean(a.astype(np.float64)**2)))
def decode(model,a):
    start=time.perf_counter();words=[]
    segments,_=model.transcribe(a,language="pt",beam_size=5,temperature=0,word_timestamps=True,condition_on_previous_text=False,vad_filter=False)
    for s in segments:
        for w in s.words or []:
            if w.start is not None and w.end is not None and 0<=w.start<w.end<=40.1:
                words.extend((t,float(w.start),float(w.end)) for t in norm(w.word))
    hits=[]
    for i,line in enumerate(expected):
        for j in range(len(words)-len(line)+1):
            z=words[j:j+len(line)]
            if [x[0] for x in z]==line:hits.append({"line":i+1,"start":z[0][1],"end":z[-1][2]})
    return dict(exact_lines=sorted(set(x["line"] for x in hits)),hits=hits,words=len(words),seconds=time.perf_counter()-start)
a=read("choral");b=read("instrumental");n=min(len(a),len(b));a=a[:n];b=b[:n];print("V254_COMMON_SAMPLES",n,flush=True);model=WhisperModel(str(ROOT/"small"),device="cpu",compute_type="int8",cpu_threads=4,num_workers=1,local_files_only=True)
rows={}
def run(label,x):
    x=(x/max(1.,float(np.max(np.abs(x))))).astype(np.float32)
    rows[label]=decode(model,x)
    print("V254_LANE "+label+" "+json.dumps(rows[label]),flush=True)
    Path("v254-backing.json").write_text(json.dumps(dict(real_source_audio=True,controlled_mix=True,actual_backing_vocal=False,independent_truth=False,projection_authority=False,lanes=rows),indent=2,allow_nan=False))
run("instrumental_negative",b)
run("original_choir",a)
# Levels refer to whole choir-track RMS, not isolated voice SNR.
for db in (-6,-12,-18):
    gain=rms(b)/max(1e-9,rms(a))*10**(db/20)
    run("choir_track_"+str(db)+"dB",b+a*gain)
print("V254_COMPLETE",flush=True)
