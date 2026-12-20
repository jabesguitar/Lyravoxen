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
# Reuse the previously qualified residual construction. Four fixed views
# and a negative, then align only independently recognized exact phrases.
from qwen_asr import Qwen3ForcedAligner
import gc
original_lines=("Ouviram do Ipiranga as margens plácidas","De um povo heroico o brado retumbante","E o sol da liberdade em raios fúlgidos","Brilhou no céu da pátria nesse instante")
model=Qwen3ASRModel.from_pretrained(str(root/"asr"),dtype=torch.float32,device_map="cpu",local_files_only=True,max_inference_batch_size=1,max_new_tokens=128)
rows=[];alignment=[]
def save():
    Path("v271-evidence.json").write_text(json.dumps(dict(recognition=rows,alignment=alignment,independent_human_truth=False,projection_authority=False),indent=2,allow_nan=False))
for variant,starts in (("residual",(16,19,22,25)),("negative",(16,25))):
    for start in starts:
        x=variants[variant][start*sr:(start+30)*sr].astype(np.float32)
        x/=max(1.,float(np.max(np.abs(x))))
        t=time.perf_counter()
        text=tok(model.transcribe(audio=(x,sr),language="Portuguese")[0].text)
        # Require unique, exact contiguous tokens for recognition, not just edit score.
        exact=[i+1 for i,line in enumerate(lines) if sum(text[j:j+len(line)]==line for j in range(len(text)-len(line)+1))==1]
        row=dict(variant=variant,offset=start,exact=exact,lexical_scores=scores(text),seconds=time.perf_counter()-t)
        rows.append(row);save();print("V271_RECOGNITION "+json.dumps(row),flush=True)
if any(r["exact"] for r in rows if r["variant"]=="negative"):raise ValueError("instrumental lexical false positive")
del model;gc.collect()
eligible=[i for i in range(1,5) if sum(i in r["exact"] for r in rows if r["variant"]=="residual")>=2]
print("V271_ELIGIBLE",eligible,flush=True)
if eligible:
    aligner=Qwen3ForcedAligner.from_pretrained(str(root/"aligner"),dtype=torch.float32,device_map="cpu",local_files_only=True)
    for i in eligible:
        views=[r["offset"] for r in rows if r["variant"]=="residual" and i in r["exact"]][:2]
        def align(audio,origin,delay):
            t=time.perf_counter()
            q=aligner.align(audio=(audio,sr),text=original_lines[i-1],language="Portuguese")[0]
            spans=[(float(w.start_time),float(w.end_time)) for w in q.items]
            good=len(spans)==len(lines[i-1]) and all(np.isfinite(s+e) and 0<=s<e<=len(audio)/sr+.05 for s,e in spans) and all(spans[j][1]<=spans[j+1][0]+.05 for j in range(len(spans)-1))
            return dict(origin=origin,delay=delay,start=spans[0][0]+origin-delay if good else None,end=spans[-1][1]+origin-delay if good else None,valid=bool(good),seconds=time.perf_counter()-t)
        out=[]
        for origin in views:
            x=residual[origin*sr:(origin+30)*sr].astype(np.float32)
            x/=max(1.,float(np.max(np.abs(x))))
            out.append(align(x,origin,0))
        origin=views[0];x=residual[origin*sr:(origin+30)*sr].astype(np.float32);x/=max(1.,float(np.max(np.abs(x))))
        shifted=align(np.pad(x,(sr,0)),origin,1)
        valid=all(q["valid"] for q in out+[shifted])
        spread=max(abs(out[0][k]-out[1][k]) for k in ("start","end")) if valid else None
        shift_error=max(abs(out[0][k]-shifted[k]) for k in ("start","end")) if valid else None
        row=dict(line=i,views=out,shifted=shifted,view_disagreement=spread,known_shift_error=shift_error,review_candidate=bool(valid and spread<=.35 and shift_error<=.35),reference_comparison_only=True)
        alignment.append(row);save();print("V271_ALIGNMENT "+json.dumps(row),flush=True)
print("V271_COMPLETE",flush=True)
