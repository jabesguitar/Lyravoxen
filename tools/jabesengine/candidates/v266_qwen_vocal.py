"""Independent Qwen3-ASR real singing trial and forced alignment, no projection.
Known lyrics used only for scoring free transcription, never as ASR context.
Controlled weak mixes include accompaniment, not isolated vocal stems."""
import os,sys,json,time,hashlib,re,unicodedata,subprocess,resource
from pathlib import Path
import numpy as np
import torch
import imageio_ffmpeg
from qwen_asr import Qwen3ASRModel,Qwen3ForcedAligner
root=Path(sys.argv[1])
torch.set_num_threads(3)
def tokens(s):return re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())
lines=[tokens(s) for s in ("Ouviram do Ipiranga as margens plácidas","De um povo heroico o brado retumbante","E o sol da liberdade em raios fúlgidos","Brilhou no céu da pátria nesse instante")]
def read(name,sha):
    p=root/(name+".ogg")
    if hashlib.sha1(p.read_bytes()).hexdigest()!=sha:raise ValueError("source identity")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-ss","16","-i",str(p),"-t","40","-ac","1","-ar","16000","-f","f32le","-"],timeout=60)
    x=np.frombuffer(raw,dtype="<f4").copy()
    if len(x)<30*16000 or not np.isfinite(x).all():raise ValueError("PCM")
    return x
a=read("choral","2c833a237214afa98c09c244dc6715b88feb70f7");b=read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a")
n=min(len(a),len(b));a=a[:n];b=b[:n]
rms=lambda x:float(np.sqrt(np.mean(x*x)))
cases={"instrumental":b,"choral":a}
for db in (-6,-12,-18):
    y=b+a*(rms(b)/max(rms(a),1e-8))*10**(db/20)
    cases[f"mix_{db}"]=y/max(1.,float(np.max(np.abs(y))))
t=time.perf_counter()
model=Qwen3ASRModel.from_pretrained(str(root/"asr"),dtype=torch.float32,device_map="cpu",local_files_only=True,max_inference_batch_size=1,max_new_tokens=256)
print("V266_LOAD",round(time.perf_counter()-t,3),flush=True)
rows=[];recognized={}
def save():
    Path("v266-evidence.json").write_text(json.dumps(dict(rows=rows,real_human_recordings=True,synthetic_mix_not_true_backing=True,independent_annotation=False,projection_authority=False),indent=2,allow_nan=False))
for name,x in cases.items():
    t=time.perf_counter()
    result=model.transcribe(audio=(x,16000),language="Portuguese")[0]
    text=tokens(result.text)
    found=[]
    for i,line in enumerate(lines,1):
        hits=sum(text[j:j+len(line)]==line for j in range(len(text)-len(line)+1))
        if hits==1:found.append(i)
    elapsed=time.perf_counter()-t
    recognized[name]=found
    row=dict(case=name,exact_lines=found,words=len(text),seconds=elapsed,media_seconds=len(x)/16000,speed=len(x)/16000/max(elapsed,1e-9),peak_rss_kib=resource.getrusage(resource.RUSAGE_SELF).ru_maxrss)
    rows.append(row);save();print("V266_ASR "+json.dumps(row),flush=True)
del model
import gc;gc.collect()
# Align only phrases independently recognized; instrumental control receives
# identical known text for diagnostic comparison, never eligible for promotion.
if recognized["choral"] and not recognized["instrumental"]:
    aligner=Qwen3ForcedAligner.from_pretrained(str(root/"aligner"),dtype=torch.float32,device_map="cpu",local_files_only=True)
    for idx in recognized["choral"]:
        phrase=" ".join(lines[idx-1])
        for name,x in (("choral",a),("instrumental_control",b),("choral_delay2",np.r_[np.zeros(32000,dtype=np.float32),a])):
            t=time.perf_counter()
            # Use overlapping 30s bounded excerpts; do not interpret forced
            # alignment on an absent phrase as recognition.
            r=aligner.align(audio=(x[:480000],16000),text=phrase,language="Portuguese")[0]
            spans=[(float(w.start_time),float(w.end_time)) for w in r.items]
            valid=len(spans)==len(lines[idx-1]) and all(np.isfinite(s+e) and 0<=s<e<=30.05 for s,e in spans)
            row=dict(case=name,line=idx,forced=True,independent_recognition=name!="instrumental_control",valid=bool(valid),start=spans[0][0]+16 if valid else None,end=spans[-1][1]+16 if valid else None,seconds=time.perf_counter()-t)
            rows.append(row);save();print("V266_ALIGN "+json.dumps(row),flush=True)
if recognized["instrumental"]:raise SystemExit("instrumental lexical false positive")
print("V266_COMPLETE",flush=True)
