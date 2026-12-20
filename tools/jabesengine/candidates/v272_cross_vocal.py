"""Qwen independent lexical evidence with qualified matched-backing subtraction.
No stems claimed. No lyric prompting, forced timing, or projection authority."""
import sys,json,time,hashlib,re,unicodedata,subprocess,resource
from pathlib import Path
import numpy as np
from scipy import signal
import torch,imageio_ffmpeg
from qwen_asr import Qwen3ASRModel
from shared_backing_matcher import prepare
from v98_verified_backing import VerifiedBackingMatcher
from v102_vozguia import mask
root=Path(sys.argv[1]);sr=16000
torch.set_num_threads(3)
def tok(s):return re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())
lines=[tok(s) for s in ("Ouviram do Ipiranga as margens plácidas","De um povo heroico o brado retumbante","E o sol da liberdade em raios fúlgidos","Brilhou no céu da pátria nesse instante")]
def read(name,sha,rate):
    p=root/(name+".ogg")
    if hashlib.sha1(p.read_bytes()).hexdigest()!=sha:raise ValueError("source identity")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(p),"-t","65","-ac","1","-ar",str(rate),"-f","f32le","-"],timeout=60)
    x=np.frombuffer(raw,dtype="<f4").copy()
    if not 60*rate<=len(x)<=65*rate or not np.isfinite(x).all():raise ValueError("PCM")
    return x
a=read("choral","2c833a237214afa98c09c244dc6715b88feb70f7",sr);b=read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a",sr)
q=prepare(read("choral","2c833a237214afa98c09c244dc6715b88feb70f7",22050),22050)
m=VerifiedBackingMatcher(prepare(read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a",22050),22050))
# Fixed early region, held-out later region. Do not fit to recognized words.
hits=[h for sec in range(2,17,2) if (h:=m.match(q,float(sec))) is not None]
if len(hits)<2:raise ValueError("no qualified backing")
offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
if np.ptp(offsets)>.1:raise ValueError("unstable backing")
guess=round(float(np.median(offsets))*sr);lo=guess-1600;hi=guess+1600
start,end=3*sr,11*sr
x=a[start:end].astype(np.float64);search=b[start+lo:end+hi].astype(np.float64)
raw=signal.correlate(search,x,mode="valid",method="fft");cs=np.r_[0.,np.cumsum(search**2)]
den=np.sqrt(np.maximum(1e-12,cs[len(x):]-cs[:-len(x)]))*np.linalg.norm(x)
lag=int(np.argmax(raw/den))+lo
p=b[start+lag:end+lag].astype(np.float64)
gain=float(x@p/max(1e-12,p@p))
corr=lambda x,y:float(x@y/max(1e-12,np.linalg.norm(x)*np.linalg.norm(y)))
train=corr(x,p);held=corr(a[12*sr:20*sr],b[12*sr+lag:20*sr+lag])
eligible=.2<=gain<=3 and train>=.35 and held>=.25
print("V270_BACKING "+json.dumps(dict(anchors=len(hits),lag=lag,gain=gain,train=train,heldout=held,eligible=eligible)),flush=True)
if not eligible:raise ValueError("backing subtraction unqualified")
aligned=np.zeros_like(a);left=max(0,-lag);right=min(len(a),len(b)-lag)
aligned[left:right]=b[left+lag:right+lag]
residual=a-gain*aligned
# Only actual authorized audio. Two representations of the same recording
# aren't independent human labels. Wrong lyrics are fixed reordered controls.
variants={"raw":a,"residual":residual,"mask65":mask(a,aligned*gain*.65),"negative":aligned}
def dist(a,b):
    d=list(range(len(b)+1))
    for i,x in enumerate(a,1):
        n=[i]
        for j,y in enumerate(b,1):n.append(min(n[-1]+1,d[j]+1,d[j-1]+(x!=y)))
        d=n
    return d[-1]
def scores(text):
    result=[]
    for line in lines:
        n=len(line)
        best=min((dist(line,text[i:i+k]) for k in range(max(1,n-2),n+3) for i in range(max(0,len(text)-k+1))),default=n)
        result.append(max(0.,1-best/n))
    return result
# Cross-model lexical agreement plus Whisper word times, no forced alignment
# of unrecognized phrases. A different model is not independent human truth.
from faster_whisper import WhisperModel
import gc
qwen=Qwen3ASRModel.from_pretrained(str(root/"asr"),dtype=torch.float32,device_map="cpu",local_files_only=True,max_inference_batch_size=1,max_new_tokens=128)
rows=[];wh=[];proposals=[]
def save():
    Path("v272-evidence.json").write_text(json.dumps(dict(qwen=rows,whisper=wh,proposals=proposals,independent_human_truth=False,projection_authority=False),indent=2,allow_nan=False))
def exact(text):
    return [i+1 for i,line in enumerate(lines) if sum(text[j:j+len(line)]==line for j in range(len(text)-len(line)+1))==1]
def view(variant,start):
    x=variants[variant][start*sr:(start+30)*sr].astype(np.float32)
    return x/max(1.,float(np.max(np.abs(x))))
for variant,start in (("residual",16),("residual",22),("negative",16)):
    t=time.perf_counter()
    text=tok(qwen.transcribe(audio=(view(variant,start),sr),language="Portuguese")[0].text)
    row=dict(variant=variant,offset=start,exact=exact(text),seconds=time.perf_counter()-t)
    rows.append(row);save();print("V272_QWEN "+json.dumps(row),flush=True)
del qwen;gc.collect()
whisper=WhisperModel(str(root/"whisper"),device="cpu",compute_type="int8",cpu_threads=3,num_workers=1,local_files_only=True)
for variant,start in (("residual",16),("residual",19),("residual",22),("residual",25),("negative",16),("negative",25)):
    t=time.perf_counter()
    seg,_=whisper.transcribe(view(variant,start),language="pt",beam_size=5,temperature=0,word_timestamps=True,vad_filter=False,condition_on_previous_text=False)
    words=[(k,float(w.start)+start,float(w.end)+start) for s in seg for w in s.words or [] if w.start is not None and w.end is not None for k in tok(w.word)]
    text=[w[0] for w in words];hits=[]
    for i in exact(text):
        line=lines[i-1];j=next(j for j in range(len(text)-len(line)+1) if text[j:j+len(line)]==line)
        a0,b0=words[j][1],words[j+len(line)-1][2]
        if np.isfinite(a0+b0) and start<=a0<b0<=start+30.05:hits.append(dict(line=i,start=a0,end=b0))
    row=dict(variant=variant,offset=start,hits=hits,seconds=time.perf_counter()-t)
    wh.append(row);save();print("V272_WHISPER "+json.dumps(row),flush=True)
if any(r["exact"] for r in rows if r["variant"]=="negative") or any(r["hits"] for r in wh if r["variant"]=="negative"):raise ValueError("instrumental false positive")
for i in range(1,5):
    supported=any(i in r["exact"] for r in rows if r["variant"]=="residual")
    z=[h for r in wh if r["variant"]=="residual" for h in r["hits"] if h["line"]==i]
    if not supported or len(z)<2:continue
    spread=max(np.ptp([h[k] for h in z]) for k in ("start","end"))
    if spread>.35:continue
    row=dict(line=i,start=float(np.median([h["start"] for h in z])),end=float(np.median([h["end"] for h in z])),whisper_views=len(z),qwen_lexical_support=True,spread=float(spread),review_only=True)
    proposals.append(row);print("V272_CANDIDATE "+json.dumps(row),flush=True)
save();print("V272_COMPLETE",len(proposals),flush=True)
