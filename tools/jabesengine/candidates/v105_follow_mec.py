"""V105: real Portuguese choral and instrumental diagnostic, no projection authority.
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
report=dict(schema="fastsync-v105-follow-vocal-v1",source="MEC pair (complementary non-gospel)",realAudio=True,productionApproved=False,independentTemporalAnnotations=False,automaticProjection=False,startedUTC=now().isoformat(),cases={})
out=pathlib.Path("v105-follow.json")
def save():out.write_text(json.dumps(report,indent=2,allow_nan=False),encoding="utf-8")
save()
from v105_follow import choose,score,consensus,previews
tool=imageio_ffmpeg.get_ffmpeg_exe()
video=root/"clip.mkv"
def ff(*args):
    subprocess.run([tool,"-nostdin","-loglevel","error",*map(str,args)],check=True,timeout=90)
ff("-f","lavfi","-i","color=black:s=160x90:r=1","-i",root/"instrumental.ogg","-c:v","ffv1","-c:a","copy","-shortest",video)
ff("-i",root/"choral.ogg","-af","areverse",root/"reverse.wav")
startRun=time.perf_counter()
catalog={"reversed":root/"reverse.wav","mec":root/"choral.ogg"}
selection=choose(video,catalog,tool)
report["selection"]=selection
print("V105_READ",json.dumps(selection),flush=True)
assert selection["winner"]=="mec"
r=read(catalog[selection["winner"]]);p=read(video)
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
    return dict(local=score(expected,allrows),windows=windows,exact=locate(allrows),lexicalSimilarity=similarity(allrows),elapsedSeconds=time.perf_counter()-t0)
if not report["subtraction"]["eligible"]:
    raise RuntimeError("no subtraction")
residual=r.copy()
left=max(0,-lag); right=min(len(r),len(p)-lag)
residual[left:right]-=gain*p[left+lag:right+lag]
residual/=max(float(np.max(np.abs(residual))),1.)
starts=(16,19,22,25)
for name,audio in (("residual",residual),("raw",r),("negative",p)):
    views=[scan(audio,s) for s in starts]
    agreed=[]
    for line in range(1,5):
        times=[hit["start"] for v in views for hit in v["exact"] if hit["line"]==line]
        if len(times)>=2 and max(times)-min(times)<=.35:
            agreed.append(dict(line=line,start=float(np.median(times)),spread=max(times)-min(times)))
    report["cases"][name]=dict(views=views,consensus=agreed)
    save()
    local=consensus([v["local"] for v in views])
    report["cases"][name]["local"]=local
    print("V105_LOCAL",name,json.dumps(local),flush=True)
    print("V99_RESULT",name,json.dumps(dict(exact=[v["exact"] for v in views],consensus=agreed)),flush=True)
assert not any(v["exact"] or v["local"] for v in report["cases"]["negative"]["views"])
agreed=report["cases"]["residual"]["local"]
near=[]
for line in agreed:
    if line["exactVotes"]<2:continue
    for shift in (1.,3.,5.):
        found=target.match(ref,max(0.,line["start"]-shift))
        if found and abs(found["playbackStart"]-found["referenceStart"]-lag/rate)<.025:
            near.append(found)
print("V107_LOCAL_ANCHORS",len(near),flush=True)
report["near"]=near
report["preview"]=previews(agreed,near)
report["elapsed"]=time.perf_counter()-startRun
print("V105_FINISH",report["elapsed"],report["preview"],flush=True)
report["finishedUTC"]=now().isoformat()
save()
if any(v["exact"] or v["local"] for v in report["cases"]["negative"]["views"]):
    raise RuntimeError("instrumental exact false positive")
