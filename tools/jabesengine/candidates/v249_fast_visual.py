"""V249 exact-frame deduplication + batched Tesseract. No approximate image
merging, no dropping frames, no YouTube capture. Local authorized input only."""
import csv,hashlib,io,math,os,subprocess,tempfile,time
from pathlib import Path
from collections import OrderedDict
from concurrent.futures import ThreadPoolExecutor
from video_caption_evidence import probe,normalized,FPS,MIN_CONFIDENCE
def recognize_batch(images):
    if not 1<=len(images)<=32:raise ValueError("batch")
    with tempfile.TemporaryDirectory(prefix="lyravox-ocr-") as tmp:
        p=Path(tmp);files=[]
        for i,image in enumerate(images):
            f=p/f"{i:03d}.pgm";f.write_bytes(image);files.append(str(f))
        lst=p/"images.txt";lst.write_text("\n".join(files)+"\n",encoding="utf-8")
        env=dict(os.environ,OMP_THREAD_LIMIT="1")
        result=subprocess.run(["tesseract",str(lst),"stdout","-l","por","--psm","6","tsv"],capture_output=True,check=True,timeout=90,env=env)
        if len(result.stdout)>8_000_000:raise ValueError("OCR output limit")
        groups=[OrderedDict() for _ in images];confs=[[] for _ in images];pages=set()
        for row in csv.DictReader(io.StringIO(result.stdout.decode("utf-8")),delimiter="\t"):
            idx=int(row["page_num"])-1
            if not 0<=idx<len(images):raise ValueError("page binding")
            pages.add(idx);text=row.get("text","").strip()
            if not text:continue
            c=float(row["conf"])
            if not math.isfinite(c) or c<0:continue
            key=tuple(row[k] for k in ("block_num","par_num","line_num"))
            groups[idx].setdefault(key,[]).append(text);confs[idx].append(c)
        if pages!=set(range(len(images))):raise ValueError("missing OCR page")
        out=[]
        for g,c in zip(groups,confs):
            text="\n".join(" ".join(v) for v in g.values()).strip()
            out.append((text,min(c)) if len(normalized(text))>=3 and c and min(c)>=MIN_CONFIDENCE else ("",0.))
        return out
def scan_fast(path,roi,batch=16,workers=2):
    if type(batch) is not int or not 1<=batch<=32 or type(workers) is not int or not 1<=workers<=4:raise ValueError("budget")
    p,d,dur=probe(path);v=next(x for x in d["streams"] if x["codec_type"]=="video")
    if abs(float(v.get("start_time",0)))>.025:raise ValueError("nonzero video start")
    x,y,w,h=map(int,roi)
    if min(x,y)<0 or min(w,h)<16 or x+w>v["width"] or y+h>v["height"]:raise ValueError("invalid crop")
    width=900;height=max(1,round(h*width/w))
    if height>900:raise ValueError("caption region too tall")
    vf=f"fps={FPS}:start_time=0,crop={w}:{h}:{x}:{y},scale={width}:{height},format=gray"
    args=["ffmpeg","-nostdin","-v","error","-i",str(p),"-map",f"0:{v['index']}","-an","-sn","-vf",vf,"-f","rawvideo","-pix_fmt","gray","-threads","1","-"]
    samples=[];cache={};pending={};queue=[];jobs=[];calls=0;unique=0
    with ThreadPoolExecutor(max_workers=workers) as pool:
        def collect():
            ids,future=jobs.pop(0);rows=future.result()
            if len(ids)!=len(rows):raise ValueError("OCR correspondence")
            for key,value in zip(ids,rows):cache[key]=value;pending.pop(key)
        def submit():
            nonlocal calls
            if not queue:return
            ids,images=zip(*queue);queue.clear()
            jobs.append((ids,pool.submit(recognize_batch,images)));calls+=1
            if len(jobs)>=workers*2:collect()
        with subprocess.Popen(args,stdout=subprocess.PIPE,stderr=subprocess.DEVNULL) as proc:
            try:
                size=width*height
                for i in range(math.ceil(dur*FPS)+2):
                    raw=proc.stdout.read(size)
                    if not raw:break
                    if len(raw)!=size:raise ValueError("truncated frame")
                    key=hashlib.sha256(raw).digest();samples.append(key)
                    if key not in cache and key not in pending:
                        image=f"P5\n{width} {height}\n255\n".encode()+raw
                        pending[key]=True;queue.append((key,image));unique+=1
                        if len(queue)>=batch:submit()
                if proc.stdout.read(1):raise ValueError("sample limit")
                if proc.wait(timeout=15):raise ValueError("decode failure")
            finally:
                if proc.poll() is None:proc.kill();proc.wait()
        submit()
        while jobs:collect()
    samples=[cache[k] for k in samples];cards=[];i=0
    while i<len(samples):
        text,confidence=samples[i];key=normalized(text);j=i+1
        while j<len(samples) and normalized(samples[j][0])==key:j+=1
        if key and j-i>=2:
            a=i/FPS;b=min(dur,j/FPS)
            if b>a:cards.append(dict(start=a,end=b,text=text,minConfidence=min(c for _,c in samples[i:j]),stableSamples=j-i))
        i=j
    return dict(method="video_ocr",cards=cards,temporalSequence=len({normalized(c["text"]) for c in cards})>=2,
        samples=len(samples),ocrCalls=unique,ocrProcesses=calls,sampleInterval=1/FPS,requiresReview=True,automaticProjection=False,sourceDuration=dur)
