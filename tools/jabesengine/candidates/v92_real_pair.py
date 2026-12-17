"""V92: real Portuguese choral and instrumental diagnostic, no projection authority.
Sources: Wikimedia Commons, MEC recordings, public-domain file descriptions.
Exact lyrics are used only for scoring independent ASR, not supplied as a prompt.
Neither ASR times nor this recording pair count as independent acoustic ground truth.
"""
import hashlib,json,math,pathlib,re,subprocess,sys,time,unicodedata
import numpy as np
import imageio_ffmpeg
from faster_whisper import WhisperModel
from shared_backing_matcher import prepare,SharedBackingMatcher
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
report=dict(schema="fastsync-v92-real-pair-diagnostic-v1",source="MEC national anthem, Wikimedia Commons",sources={k:dict(sha1=v,sha256=digest(root/(k+".ogg"))) for k,v in sources.items()},independentTemporalAnnotations=False,productionApproved=False,automaticProjection=False,gospelAcceptance=False,cases={})
out=pathlib.Path("v92-pair.json")
def save():out.write_text(json.dumps(report,indent=2,allow_nan=False),encoding="utf-8")
save()
t=time.perf_counter()
model=WhisperModel(str(root/"small"),device="cpu",compute_type="int8",cpu_threads=2,num_workers=1,local_files_only=True)
report["modelLoadSeconds"]=time.perf_counter()-t
def scan(audio):
    start=time.perf_counter();results=[];best=[];first=None
    for length in (6,12,24,40,60,90):
        clip=audio[:length*16000];t=time.perf_counter()
        segments,_=model.transcribe(clip,language="pt",beam_size=1,word_timestamps=True,condition_on_previous_text=False,vad_filter=False)
        rows=[]
        for seg in segments:
            for q in seg.words or []:
                a,b=float(q.start),float(q.end)
                if math.isfinite(a+b) and 0<=a<b<=len(clip)/16000+.05:rows.append((q.word,a,b))
        located=locate(rows)
        if len(located)>len(best):best=located
        if located and first is None:first=time.perf_counter()-start
        results.append(dict(windowSeconds=len(clip)/16000,computeSeconds=time.perf_counter()-t,recognizedWords=sum(len(tokens(q[0])) for q in rows),matchedLines=len(located)))
        if len(best)==len(expected) or len(clip)==len(audio):break
    return dict(windows=results,located=best,firstMatchSeconds=first,elapsedSeconds=time.perf_counter()-start)
# Report both cases even if exact matching abstains.
for name in sources:
    report["cases"][name]=scan(read(root/(name+".ogg")))
    save()
report["positiveMatchedLines"]=len(report["cases"]["choral"]["located"])
report["negativeMatchedLines"]=len(report["cases"]["instrumental"]["located"])
# Compare original recordings acoustically without assuming shared accompaniment.
ref=prepare(read(root/"choral.ogg",22050),22050)
target=SharedBackingMatcher(prepare(read(root/"instrumental.ogg",22050),22050))
duration=len(ref)/target.rate
hits=[h for s in np.linspace(.5,duration-6.5,8) if (h:=target.match(ref,float(s))) is not None]
offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
spread=max(offsets)-min(offsets) if offsets else None
ordered=all(a["playbackEnd"]<=b["playbackStart"]+.025 for a,b in zip(hits,hits[1:]))
report["sharedBacking"]=dict(probes=8,acceptedAnchors=len(hits),offsetSpreadSeconds=spread,coherent=bool(len(hits)>=6 and spread<=.025 and ordered),transferApproved=False)
save()
print("V92_PAIR",json.dumps(report,allow_nan=False),flush=True)
assert report["negativeMatchedLines"]==0,"instrumental false lexical match"
