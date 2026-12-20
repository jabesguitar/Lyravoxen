"""V274 isolated ONNX separator adapter and real authorized audio benchmark.
No publication of audio, no app changes, no claims of true isolated stem truth.
Model metadata resolves to an immutable commit before downloading; LFS digests checked.
"""
import os,sys,json,time,hashlib,subprocess,re,unicodedata,resource
from pathlib import Path
import numpy as np
import torch
import onnxruntime as ort
import imageio_ffmpeg
from scipy.signal import resample_poly
from huggingface_hub import HfApi,hf_hub_download
from faster_whisper import WhisperModel
root=Path(sys.argv[1]).resolve();kind=sys.argv[2]
torch.set_num_threads(3)
SR=44100;HOP=441;FFT=2048
MODELS={
 "windowed":("mtsmfm/windowed-roformer-onnx",["windowed-roformer.onnx"],"mit",801,{}),
 "kara2":("musetric/mel-band-roformer-duality-kara2-student-onnx",["duality_kara2_student_core_t1100.onnx","duality_kara2_student_core_t1100.onnx.data"],"apache-2.0",1100,{"duality_kara2_student_core_t1100.onnx":"86a884e0225233a7d77f88e60d9a7e2febdb0d386d19ddc9476fcf51ed858228","duality_kara2_student_core_t1100.onnx.data":"176673d2446d8578976dd1a17ebca5fa0651dd23446967ff44fad5bf22c45d5c"})
}
repo,names,license,frames,known=MODELS[kind]
def sha(p):
    with p.open("rb") as f:return hashlib.file_digest(f,"sha256").hexdigest()
def fetch():
    api=HfApi()
    info=api.model_info(repo,revision={"kara2":"48a53200678a45f88e21dc1af957f1e4b55ba5ae","windowed":"7ab881ac34e456585d2d20f6ef86706c53db2377"}[kind],files_metadata=True,token=False)
    revision=info.sha
    if not re.fullmatch("[0-9a-f]{40}",revision) or info.card_data is None or info.card_data.license!=license:raise ValueError("revision or declared license")
    records=[]
    for name in names:
        remote=next(s for s in info.siblings if s.rfilename==name)
        if not remote.size or remote.size>1_200_000_000:raise ValueError("size")
        expected=known.get(name) or (remote.lfs.sha256 if remote.lfs else None)
        if not expected:raise ValueError("no model digest")
        p=Path(hf_hub_download(repo_id=repo,filename=name,revision=revision,local_dir=root/kind,token=False))
        if p.stat().st_size!=remote.size or sha(p)!=expected:raise ValueError("model identity")
        records.append(dict(name=name,sha256=expected,size=remote.size))
    print("V274_MODEL "+json.dumps(dict(kind=kind,revision=revision,license=license,files=records)),flush=True)
    (root/"model-receipt.json").write_text(json.dumps(dict(kind=kind,repo=repo,revision=revision,license=license,files=records)))
    return root/kind/names[0]
if sys.argv[3]=="fetch":fetch();sys.exit(0)
receipt=json.loads((root/"model-receipt.json").read_text())
if receipt["kind"]!=kind or receipt["repo"]!=repo:raise ValueError("receipt")
for entry in receipt["files"]:
    if sha(root/kind/entry["name"])!=entry["sha256"]:raise ValueError("offline digest")
# Input centered around the same known phrase; evaluate identical central 8 seconds.
n=(frames-1)*HOP
center=43.0;origin=center-n/(2*SR)
def read(name,expected):
    p=root/(name+".ogg")
    if hashlib.sha1(p.read_bytes()).hexdigest()!=expected:raise ValueError("source identity")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-ss",str(origin),"-i",str(p),"-ac","2","-ar",str(SR),"-f","f32le","-t",str(n/SR),"-"],timeout=45)
    x=np.frombuffer(raw,dtype="<f4").reshape(-1,2).T.copy()
    if x.shape[1]<n-4 or not np.isfinite(x).all():raise ValueError("PCM")
    return np.pad(x[:,:n],((0,0),(0,max(0,n-x.shape[1]))))
window=torch.hann_window(FFT)
def stft(x):
    return torch.stft(torch.from_numpy(x),FFT,HOP,window=window,center=True,pad_mode="reflect",return_complex=True)
def inv(z):
    return torch.istft(z,FFT,HOP,window=window,center=True,length=n).numpy()
def cv(x):return torch.view_as_complex(torch.from_numpy(np.ascontiguousarray(x)))
opts=ort.SessionOptions();opts.intra_op_num_threads=3;opts.inter_op_num_threads=1
opts.execution_mode=ort.ExecutionMode.ORT_SEQUENTIAL
t=time.perf_counter()
sess=ort.InferenceSession(str(root/kind/names[0]),sess_options=opts,providers=["CPUExecutionProvider"])
load=time.perf_counter()-t
inp=sess.get_inputs();out=sess.get_outputs()
shape=[1,2,1025,801,2] if kind=="windowed" else [1,2050,1100,2]
if len(inp)!=1 or inp[0].shape!=shape or inp[0].type!="tensor(float)":raise ValueError("graph input contract: "+str([(i.name,i.shape,i.type) for i in inp]))
print("V274_RUNTIME "+json.dumps(dict(kind=kind,load_seconds=load,input=inp[0].shape,outputs=[(x.name,x.shape,x.type) for x in out],providers=sess.get_providers())),flush=True)
rows=[];stems={};mixes={}
# Bounded energy preflight: absence is not inferred from a quiet stem.
# Skip recognition of very low energy separation residuals; report unknown.
def eligible(stem,mix):
    a=rms(stem);b=rms(mix)
    return bool(b>1e-5 and a>=1e-4 and a/b>=.005)

def rms(x):return float(np.sqrt(np.mean(np.asarray(x,dtype=np.float64)**2)))
def save():
    Path("v274-"+kind+".json").write_text(json.dumps(dict(model=receipt,rows=rows,real_human_audio=True,independent_stems=False,projection_authority=False),indent=2,allow_nan=False))
a=read("choral","2c833a237214afa98c09c244dc6715b88feb70f7")
b=read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a")
cases={"choral":a,"negative":b}
for db in (-6,-12,-18):
    cases[f"mix_{db}"]=b+a*rms(b)/max(rms(a),1e-8)*10**(db/20)
for case,x in cases.items():
    peak=float(np.max(np.abs(x)));x=x*.9/max(peak,1e-8)
    mixes[case]=x
    t=time.perf_counter();z=stft(x)
    if np.max(np.abs(inv(z)-x))>1e-4:raise ValueError("STFT roundtrip")
    packed=torch.view_as_real(z).numpy()
    if kind=="windowed":
        y=sess.run(None,{inp[0].name:packed[None]})[0]
        if y.shape!=tuple(shape):raise ValueError("windowed output shape "+str(y.shape))
        vocal=inv(cv(y[0]));back=None
    else:
        xpack=packed.transpose(1,0,2,3).reshape(1,2050,frames,2)
        masks=sess.run(None,{inp[0].name:np.ascontiguousarray(xpack)})[0]
        if masks.shape!=(2,2050,frames,2):raise ValueError("kara output shape "+str(masks.shape))
        vm=cv(masks[0].reshape(1025,2,frames,2).transpose(1,0,2,3));bm=cv(masks[1].reshape(1025,2,frames,2).transpose(1,0,2,3))
        vocal=inv(z*vm);back=inv(z*vm*bm)
    elapsed=time.perf_counter()-t
    if vocal.shape!=x.shape or not np.isfinite(vocal).all() or (back is not None and not np.isfinite(back).all()):raise ValueError("invalid stem")
    stems[(case,"raw")]=x;stems[(case,"vocals")]=vocal
    if back is not None:stems[(case,"backing")]=back;stems[(case,"lead")]=vocal-back
    row=dict(case=case,kind=kind,stage="separation",seconds=elapsed,media_seconds=n/SR,speed=n/SR/elapsed,vocal_rms_ratio=rms(vocal)/max(rms(x),1e-9),backing_rms_ratio=rms(back)/max(rms(x),1e-9) if back is not None else None,peak_rss_kib=resource.getrusage(resource.RUSAGE_SELF).ru_maxrss)
    rows.append(row);save();print("V274_SEPARATION "+json.dumps(row),flush=True)
del sess
import gc;gc.collect()
model=WhisperModel(str(root/"whisper"),device="cpu",compute_type="int8",cpu_threads=3,num_workers=1,local_files_only=True)
def tok(s):return re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())
expected=tok("Brilhou no céu da pátria nesse instante")
def edit(a,b):
    d=list(range(len(b)+1))
    for i,x in enumerate(a,1):
        k=[i]
        for j,y in enumerate(b,1):k.append(min(k[-1]+1,d[j]+1,d[j-1]+(x!=y)))
        d=k
    return d[-1]
for (case,variant),x in stems.items():
    left=(n-8*SR)//2;clip=x[:,left:left+8*SR].mean(axis=0)
    pcm=resample_poly(clip,160,441).astype(np.float32)
    pcm=pcm/max(1.,float(np.max(np.abs(pcm))))
    t=time.perf_counter()
    mix=mixes[case][:,left:left+8*SR]
    if variant!="raw" and not eligible(x[:,left:left+8*SR],mix):
        row=dict(case=case,variant=variant,stage="recognition",gate="low_energy_abstain",words=0,lexical_similarity=None,exact=False,start=None,end=None,seconds=time.perf_counter()-t)
        rows.append(row);save();print("V274_RECOGNITION "+json.dumps(row),flush=True);continue
    seg,_=model.transcribe(pcm,language="pt",beam_size=5,temperature=0,condition_on_previous_text=False,vad_filter=False,word_timestamps=True,compression_ratio_threshold=2.4,log_prob_threshold=-1.0,no_speech_threshold=.6)

    words=[(k,float(w.start),float(w.end)) for s in seg for w in s.words or [] if w.start is not None and w.end is not None for k in tok(w.word)]
    text=[w[0] for w in words]
    best=min((edit(expected,text[i:i+k]) for k in range(5,10) for i in range(max(0,len(text)-k+1))),default=len(expected))
    hits=[i for i in range(len(text)-len(expected)+1) if text[i:i+len(expected)]==expected]
    a,b=(words[hits[0]][1]+39,words[hits[0]+len(expected)-1][2]+39) if len(hits)==1 else (None,None)
    # A lexical observation cannot supply a cue without valid word times.
    valid=len(hits)==1 and a is not None and 39<=a<b<=47.05
    row=dict(case=case,variant=variant,stage="recognition",gate="analyzed",words=len(text),lexical_similarity=max(0.,1-best/len(expected)),exact=len(hits)==1,start=a if valid else None,end=b if valid else None,seconds=time.perf_counter()-t)
    rows.append(row);save();print("V274_RECOGNITION "+json.dumps(row),flush=True)
if any(r.get("words",0)>0 for r in rows if r["case"]=="negative"):raise ValueError("instrumental hallucination")
print("V274_COMPLETE",kind,flush=True)
