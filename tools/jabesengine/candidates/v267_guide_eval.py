"""Independent free ASR against generated guides plus a real instrumental bed.
Synthetic speech robustness only; no claims about singing or true backing vocals."""
import sys,json,re,unicodedata,time,subprocess,hashlib
from pathlib import Path
import numpy as np
import soundfile as sf
import imageio_ffmpeg
from faster_whisper import WhisperModel
root=Path(sys.argv[1])
def tok(s):return re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())
phrases=list(map(tok,["A luz chegou antes da manhã.","A voz surgiu depois da canção.","O caminho começa perto da ponte."]))
p=root/"instrumental.ogg"
if hashlib.sha1(p.read_bytes()).hexdigest()!="61f67b1f444a46e3dac05a22b5f4ababe2f67a5a":raise ValueError("audio hash")
bed=np.frombuffer(subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-t","24","-ar","16000","-ac","1","-f","f32le","-"]),dtype="<f4")
model=WhisperModel(str(root/"whisper"),device="cpu",compute_type="int8",cpu_threads=2,local_files_only=True)
rows=[]
def run(label,y,expected):
    t=time.perf_counter()
    segs,_=model.transcribe(y,language="pt",beam_size=5,condition_on_previous_text=False,vad_filter=False,word_timestamps=True)
    words=[(k,float(w.start),float(w.end)) for s in segs for w in s.words or [] for k in tok(w.word)]
    text=[w[0] for w in words];hits=[]
    for i,q in enumerate(phrases):
        ix=[j for j in range(len(text)-len(q)+1) if text[j:j+len(q)]==q]
        if len(ix)==1:hits.append(i)
    row=dict(case=label,expected=expected,hits=hits,correct=hits==([] if expected is None else [expected]),seconds=time.perf_counter()-t)
    rows.append(row);print("V267_TEST "+json.dumps(row),flush=True)
    Path("v267-evidence.json").write_text(json.dumps(dict(synthetic_guides=True,real_instrumental_bed=True,acoustic_certified=False,rows=rows)))
run("instrumental_negative",bed,None)
for g in json.loads((root/"guides.json").read_text()):
    i=g["phrase"];name=g["voice"];x,sr=sf.read(root/f"guide-{name}-{i}.wav",dtype="float32")
    if sr!=16000:raise ValueError("rate")
    run(f"{name}_{i}_clean",x,i)
    ref=bed[:len(x)+32000].copy()
    if len(ref)<len(x)+32000:raise ValueError("bed")
    rms=lambda q:float(np.sqrt(np.mean(q*q)))
    for db in (-6,-12,-18):
        y=ref.copy();y[32000:]+=x*rms(ref[32000:])/max(rms(x),1e-8)*10**(db/20)
        run(f"{name}_{i}_{db}",y/max(1.,float(np.max(np.abs(y)))),i)
print("V267_COMPLETE",sum(x["correct"] for x in rows),len(rows),flush=True)
