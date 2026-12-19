"""V256 compare existing ASR and independent Portuguese CTC on controlled
mixtures of human choir/instrumental. Not actual backing-vocal stems, not gate 6.
No media extraction from YouTube; no automatic projection or lyric changes."""
import sys,json,hashlib,time,subprocess,re,unicodedata
from pathlib import Path
import numpy as np
import imageio_ffmpeg
from scipy.signal import butter,sosfiltfilt
ROOT=Path(sys.argv[1]);MODE=sys.argv[2];R=16000
LINES=("Ouviram do Ipiranga as margens plácidas","De um povo heroico o brado retumbante","E o sol da liberdade em raios fúlgidos","Brilhou no céu da pátria nesse instante")
def tokens(s):return re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",s).encode("ascii","ignore").decode().lower())
def read(name,sha):
    p=ROOT/(name+".ogg")
    if hashlib.sha1(p.read_bytes()).hexdigest()!=sha:raise ValueError("source identity")
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-ss","16","-i",str(p),"-t","40","-ac","1","-ar",str(R),"-f","f32le","-"],timeout=60)
    x=np.frombuffer(raw,dtype="<f4").copy()
    if not 30*R<=len(x)<=40*R or not np.isfinite(x).all():raise ValueError("source duration")
    return x
a=read("choral","2c833a237214afa98c09c244dc6715b88feb70f7");b=read("instrumental","61f67b1f444a46e3dac05a22b5f4ababe2f67a5a");n=min(len(a),len(b));a=a[:n];b=b[:n]
def rms(x):return float(np.sqrt(np.mean(x.astype(np.float64)**2)))
def clip(x):return (x/max(1.,float(np.max(np.abs(x))))).astype(np.float32)
lanes={"instrumental_negative":b,"original_choir":a}
for db in (-6,-12,-18):lanes["mix_"+str(db)+"dB"]=clip(b+a*rms(b)/max(1e-9,rms(a))*10**(db/20))
def stable(hits):
    out=[]
    for i in range(1,5):
        z=[h for h in hits if h["line"]==i]
        for j,x in enumerate(z):
            other=[y for y in z[j+1:] if y["view"]!=x["view"] and abs(y["start"]-x["start"])<=.35 and abs(y["end"]-x["end"])<=.5]
            if other:
                out.append(dict(line=i,start=x["start"],end=x["end"],views=2));break
    return out
def asr():
    from faster_whisper import WhisperModel
    from v105_follow import score
    model=WhisperModel(str(ROOT/"small"),device="cpu",compute_type="int8",cpu_threads=4,num_workers=1,local_files_only=True)
    result={}
    for name,pcm in lanes.items():
        hits=[];start=time.perf_counter()
        for variant,processed in [("raw",pcm),("bandpass",clip(sosfiltfilt(butter(4,[150,4000],btype="bandpass",fs=R,output="sos"),pcm)))]:
            for sec in (0,10):
                window=processed[sec*R:(sec+30)*R]
                seg,_=model.transcribe(window,language="pt",beam_size=5,temperature=0,word_timestamps=True,vad_filter=False,condition_on_previous_text=False)
                words=[(w.word,sec+w.start,sec+w.end) for s in seg for w in s.words or [] if w.start is not None and w.end is not None and 0<=w.start<w.end<=len(window)/R+.1]
                for h in score([tokens(t) for t in LINES],words):
                    h["view"]=variant+":"+str(sec);hits.append(h)
        result[name]=dict(exact=stable([h for h in hits if h["exact"]]),partial=stable(hits),single_view_exact=len({h["line"] for h in hits if h["exact"]}),seconds=time.perf_counter()-start)
        print("V256_ASR "+name+" "+json.dumps(result[name]),flush=True)
    return result
def ctc():
    import torch
    from v112_ptbr import OfflineCTC,Pronunciation,match
    from v257_phonetic_vocab import CompatiblePronunciation
    torch.set_num_threads(4)
    model=OfflineCTC("apt-br",ROOT/"apt")
    g=CompatiblePronunciation(model.labels,"espeak-ng",apt=True)
    seq=[g.line(x) for x in LINES]
    print("V257_PHONETIC_PREFLIGHT "+json.dumps(dict(usable=sum(bool(x) for x in seq),total=len(seq),unsupported=sorted(g.unsupported),lengths=[len(x or ()) for x in seq])),flush=True)
    if not all(seq):raise ValueError("incomplete pronunciation; no inference attempted")
    result={}
    for name,pcm in lanes.items():
        start=time.perf_counter();hits=[]
        for sec in (0,10):
            window=pcm[sec*R:(sec+30)*R];events=model.hear(window,sec)
            for i,query in enumerate(seq,1):
                hit=match(query,events)
                if hit and hit["similarity"]>=.80 and hit["medianPeak"]>=.55:
                    hits.append(dict(line=i,view=str(sec),**hit))
        result[name]=dict(phones=stable(hits),usable=sum(bool(x) for x in seq),single_view=len({h["line"] for h in hits}),seconds=time.perf_counter()-start)
        print("V257_CTC "+name+" "+json.dumps(result[name]),flush=True)
    return result
rows=asr() if MODE=="asr" else ctc()
Path("v257-"+MODE+".json").write_text(json.dumps(dict(mode=MODE,real_source=True,controlled_mix=True,actual_backing_vocal=False,independent_timing=False,projection_authority=False,rows=rows),indent=2,allow_nan=False))
