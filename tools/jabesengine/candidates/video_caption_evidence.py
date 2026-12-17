"""Local video evidence: embedded text tracks or OCR of a selected image region.
No network, no player capture, no lyric/audio clock certification.
A visible card is not necessarily sung at that time. Preserve repeated cards.
"""
import csv,hashlib,io,json,math,os,pathlib,re,subprocess,unicodedata
from collections import OrderedDict
FPS=4
MIN_CONFIDENCE=70
MAX_SECONDS=300
def run(args,timeout=45):
    return subprocess.run(args,check=True,capture_output=True,timeout=timeout).stdout
def probe(path):
    p=pathlib.Path(path).resolve(strict=True)
    if not p.is_file() or p.stat().st_size>250_000_000:raise ValueError("bounded local file required")
    d=json.loads(run(["ffprobe","-v","error","-show_streams","-show_format","-of","json",str(p)]))
    dur=float(d["format"]["duration"])
    if not math.isfinite(dur) or not 0<dur<=MAX_SECONDS:raise ValueError("bounded duration required")
    return p,d,dur
def clock(s):
    h,m,z=s.replace(",",".").split(":")
    return int(h)*3600+int(m)*60+float(z)
def embedded(path,stream):
    p,d,dur=probe(path)
    s=next((x for x in d["streams"] if x["index"]==stream and x["codec_type"]=="subtitle"),None)
    if not s or s.get("codec_name") not in ("subrip","mov_text","webvtt","ass","ssa"):raise ValueError("explicit text subtitle stream required")
    raw=run(["ffmpeg","-nostdin","-v","error","-i",str(p),"-map",f"0:{stream}","-f","srt","-"]).decode("utf-8")
    rows=[]
    for block in re.split(r"\r?\n\r?\n",raw.strip()):
        lines=block.splitlines()
        if len(lines)<3:continue
        a,_,b=lines[1].partition(" --> ")
        start,end=clock(a),clock(b)
        text="\n".join(lines[2:]).strip()
        if text and 0<=start<end<=dur+.05:rows.append(dict(start=start,end=end,text=text))
    return dict(method="embedded_text",cards=rows,requiresReview=True,automaticProjection=False,sourceDuration=dur,track=stream)
def normalized(s):
    return " ".join(unicodedata.normalize("NFC",s).casefold().split())
def recognize(image):
    env=dict(os.environ,OMP_THREAD_LIMIT="1")
    p=subprocess.run(["tesseract","stdin","stdout","-l","por","--psm","6","tsv"],input=image,capture_output=True,check=True,timeout=15,env=env)
    groups=OrderedDict();confs=[]
    for row in csv.DictReader(io.StringIO(p.stdout.decode("utf-8")),delimiter="\t"):
        text=row.get("text","").strip()
        if not text:continue
        c=float(row["conf"])
        if c<0:continue
        key=tuple(row[k] for k in ("block_num","par_num","line_num"))
        groups.setdefault(key,[]).append(text);confs.append(c)
    text="\n".join(" ".join(words) for words in groups.values()).strip()
    if len(normalized(text))<3 or not confs or min(confs)<MIN_CONFIDENCE:return "",0.
    return text,min(confs)
def scan(path,roi):
    p,d,dur=probe(path)
    v=next(x for x in d["streams"] if x["codec_type"]=="video")
    # Reject media with nonzero video start until clock offsets are handled.
    if abs(float(v.get("start_time",0)))>.025:raise ValueError("nonzero video start")
    x,y,w,h=map(int,roi)
    if min(x,y)<0 or min(w,h)<16 or x+w>v["width"] or y+h>v["height"]:raise ValueError("invalid crop")
    # FFmpeg emits fixed 4 Hz samples of the chosen stream. No live player access.
    width=900;height=max(1,round(h*width/w))
    if height>900:raise ValueError("caption region too tall")
    vf=f"fps={FPS}:start_time=0,crop={w}:{h}:{x}:{y},scale={width}:{height},format=gray"
    args=["ffmpeg","-nostdin","-v","error","-i",str(p),"-map",f"0:{v['index']}","-an","-sn","-vf",vf,"-f","rawvideo","-pix_fmt","gray","-threads","1","-"]
    cache={};samples=[];calls=0
    with subprocess.Popen(args,stdout=subprocess.PIPE,stderr=subprocess.DEVNULL) as proc:
        try:
            size=width*height
            for i in range(math.ceil(dur*FPS)+2):
                raw=proc.stdout.read(size)
                if not raw:break
                if len(raw)!=size:raise ValueError("truncated frame")
                key=hashlib.sha256(raw).digest()
                if key not in cache:
                    image=f"P5\n{width} {height}\n255\n".encode()+raw
                    cache[key]=recognize(image);calls+=1
                text,confidence=cache[key]
                samples.append((text,confidence))
            if proc.stdout.read(1):raise ValueError("sample limit exceeded")
            if proc.wait(timeout=15):raise ValueError("decode failure")
        finally:
            if proc.poll() is None:proc.kill()
    cards=[];i=0
    while i<len(samples):
        text,confidence=samples[i];key=normalized(text);j=i+1
        while j<len(samples) and normalized(samples[j][0])==key:j+=1
        if key and j-i>=2:
            start=i/FPS;end=min(dur,j/FPS)
            if end>start:cards.append(dict(start=start,end=end,text=text,minConfidence=min(c for _,c in samples[i:j]),stableSamples=j-i))
        i=j
    # A static sheet (even containing many lyric lines) supplies no sequence.
    temporal=len({normalized(c["text"]) for c in cards})>=2
    return dict(method="video_ocr",cards=cards,temporalSequence=temporal,
                samples=len(samples),ocrCalls=calls,sampleInterval=1/FPS,
                requiresReview=True,automaticProjection=False,sourceDuration=dur)
