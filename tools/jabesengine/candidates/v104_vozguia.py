"""V104: real Portuguese choral and instrumental diagnostic, no projection authority.
Sources: Wikimedia Commons, MEC recordings, public-domain file descriptions.
Exact lyrics are used only for scoring independent ASR, not supplied as a prompt.
Neither ASR times nor this recording pair count as independent acoustic ground truth.
"""
import hashlib,json,math,pathlib,re,subprocess,sys,time,unicodedata
import numpy as np
import imageio_ffmpeg
from faster_whisper import WhisperModel
from shared_backing_matcher import prepare
from v98_verified_backing import VerifiedBackingMatcher as SharedBackingMatcher
root=pathlib.Path(sys.argv[1]).resolve()
def digest(p,algorithm="sha256"):
    with p.open("rb") as f:return hashlib.file_digest(f,algorithm).hexdigest()
sources={"choral":"2c833a237214afa98c09c244dc6715b88feb70f7","instrumental":"61f67b1f444a46e3dac05a22b5f4ababe2f67a5a"}
for name,want in sources.items():assert digest(root/(name+".ogg"),"sha1")==want,"source identity"
assert digest(root/"small"/"model.bin")=="3e305921506d8872816023e4c273e75d2419fb89b24da97b4fe7bce14170d671","model"
def tokens(s):
    return re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())
expected=[tokens("Ouviram do Ipiranga as margens plácidas"),tokens("De um povo heroico o brado retumbante"),tokens("E o sol da liberdade em raios fúlgidos"),tokens("Brilhou no céu da pátria nesse instante")]
def read(path,rate=16000):
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(path),"-t","240","-ac","1","-ar",str(rate),"-f","f32le","-"],timeout=60)
    x=np.frombuffer(raw,dtype="<f4").copy()
    assert 60*rate<=len(x)<=240*rate and np.isfinite(x).all()
    return x
def locate(rows):
    flat=[(t,a,b) for word,a,b in rows for t in tokens(word)]
    result=[]
    for idx,phrase in enumerate(expected):
        hits=[i for i in range(len(flat)-len(phrase)+1) if [q[0] for q in flat[i:i+len(phrase)]]==phrase]
        if len(hits)==1:
            i=hits[0];result.append(dict(line=idx+1,start=flat[i][1],end=flat[i+len(phrase)-1][2]))
    return result
# V96: train alignment/gain on early audio; test independent later window.
from scipy import signal
import datetime as dt
def now():return dt.datetime.now(dt.timezone.utc)
end=now()+dt.timedelta(minutes=18)
report=dict(schema="fastsync-v104-vozguia-vocal-v1",source="MEC pair (complementary non-gospel)",realAudio=True,productionApproved=False,independentTemporalAnnotations=False,automaticProjection=False,startedUTC=now().isoformat(),cases={})
out=pathlib.Path("v104-vozguia.json")
def save():out.write_text(json.dumps(report,indent=2,allow_nan=False),encoding="utf-8")
save()
r=read(root/"choral.ogg");p=read(root/"instrumental.ogg")
ref=prepare(read(root/"choral.ogg",22050),22050)
target=SharedBackingMatcher(prepare(read(root/"instrumental.ogg",22050),22050))
duration=len(ref)/target.rate
hits=[h for s in np.linspace(.5,duration-6.5,8) if (h:=target.match(ref,float(s))) is not None]
offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
spread=max(offsets)-min(offsets) if offsets else None
report["anchors"]=dict(accepted=len(hits),spreadSeconds=spread)
save()
assert len(hits)>=6 and spread<=.025,"no coherent backing"
rate=16000
guess=round(float(np.median(offsets))*rate)
# Fit the sample lag on a separate early 8-second training span.
a=rate*3;b=rate*11;lo=guess-1600;hi=guess+1600
assert a+lo>=0 and b+hi<=len(p)
q=r[a:b].astype(np.float64);search=p[a+lo:b+hi].astype(np.float64)
raw=signal.correlate(search,q,mode="valid",method="fft")
cs=np.r_[0.,np.cumsum(search*search)]
norm=np.sqrt(np.maximum(1e-12,cs[len(q):]-cs[:-len(q)]))*np.linalg.norm(q)
lag=int(np.argmax(raw/norm))+lo
u=p[a+lag:b+lag].astype(np.float64)
gain=float(np.dot(q,u)/max(1e-12,np.dot(u,u)))
def corr(x,y):return float(np.dot(x,y)/max(1e-12,np.linalg.norm(x)*np.linalg.norm(y)))
held=r[rate*12:rate*20];heldp=p[rate*12+lag:rate*20+lag]
train=corr(q,u);valid=corr(held,heldp)
report["subtraction"]=dict(lagSamples=lag,gain=gain,trainingCorrelation=train,heldoutCorrelation=valid,eligible=bool(.2<=gain<=3 and train>=.35 and valid>=.25))
save()
model=WhisperModel(str(root/"small"),device="cpu",compute_type="int8",cpu_threads=2,num_workers=1,local_files_only=True)
def edits(a,b):
    d=list(range(len(b)+1))
    for i,x in enumerate(a,1):
        n=[i]
        for j,y in enumerate(b,1):n.append(min(n[-1]+1,d[j]+1,d[j-1]+(x!=y)))
        d=n
    return d[-1]
def similarity(rows):
    words=[t for q in rows for t in tokens(q[0])]
    scores=[]
    for phrase in expected:
        n=len(phrase)
        best=min((edits(phrase,words[i:i+k]) for k in range(max(1,n-2),n+3) for i in range(max(0,len(words)-k+1))),default=n)
        scores.append(max(0.,1-best/n))
    return scores
def scan(audio,sec):
    allrows=[];windows=[];t0=time.perf_counter()
    for sec in (sec,):
        if now()>=end:break
        clip=audio[sec*rate:(sec+30)*rate]
        if len(clip)<rate:break
        t=time.perf_counter()
        segments,_=model.transcribe(clip,language="pt",beam_size=5,word_timestamps=True,condition_on_previous_text=False,vad_filter=False)
        rows=[]
        for seg in segments:
            for q in seg.words or []:
                a,b=float(q.start),float(q.end)
                if math.isfinite(a+b) and 0<=a<b<=len(clip)/rate+.05:rows.append((q.word,a+sec,b+sec))
        allrows.extend(rows)
        windows.append(dict(start=sec,seconds=len(clip)/rate,computeSeconds=time.perf_counter()-t,recognizedWords=len(rows)))
    return dict(windows=windows,exact=locate(allrows),lexicalSimilarity=similarity(allrows),elapsedSeconds=time.perf_counter()-t0)
if not report["subtraction"]["eligible"]:
    raise RuntimeError("no subtraction")
residual=r.copy()
left=max(0,-lag); right=min(len(r),len(p)-lag)
residual[left:right]-=gain*p[left+lag:right+lag]
residual/=max(float(np.max(np.abs(residual))),1.)
from v102_vozguia import align,mask
try:
    matched,report["drift"]=align(r,p,hits,rate)
    aligned=r-gain*matched
except ValueError as exc:
    if str(exc)!="unstable drift":
        raise
    # Reject global clock transfer. The separately validated intro lag is only
    # used for spectral subtraction on the diagnostic excerpts.
    report["drift"]=dict(rejected=str(exc),fallback="intro lag; two spectral strengths",
                         clockApproved=False)
    matched=np.zeros_like(r)
    matched[left:right]=p[left+lag:right+lag]
    aligned=mask(r,matched*gain*.65)
aligned/=max(1.,float(np.max(np.abs(aligned))))
spectral=mask(r,matched*gain)
print("V104_DRIFT",report["drift"],flush=True)
starts=(16,19,22,25)
for name,audio in (("residual",residual),("raw",r),("negative",p),("mask65" if "rejected" in report["drift"] else "aligned",aligned),("mask",spectral)):
    views=[scan(audio,s) for s in starts]
    agreed=[]
    for line in range(1,5):
        times=[hit["start"] for v in views for hit in v["exact"] if hit["line"]==line]
        if len(times)>=2 and max(times)-min(times)<=.35:
            agreed.append(dict(line=line,start=float(np.median(times)),spread=max(times)-min(times)))
    report["cases"][name]=dict(views=views,consensus=agreed)
    save()
    print("V104_RESULT",name,json.dumps(dict(exact=[v["exact"] for v in views],consensus=agreed)),flush=True)
report["finishedUTC"]=now().isoformat()
save()
if any(v["exact"] for v in report["cases"]["negative"]["views"]):
    raise RuntimeError("instrumental exact false positive")
