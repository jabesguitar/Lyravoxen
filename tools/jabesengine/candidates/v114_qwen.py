"""Diagnostic only. No lyrics, recordings or weights in the published report."""
import json,sys,subprocess,time,re,unicodedata
from pathlib import Path
import numpy as np
import imageio_ffmpeg
from bs4 import BeautifulSoup
from v112_ptbr import words

root=Path(sys.argv[1])
media=root/"v48"
mec=(media/"mec").exists()
if mec:
    lines=["Ouviram do Ipiranga as margens plácidas","De um povo heroico o brado retumbante",
           "E o sol da liberdade em raios fúlgidos","Brilhou no céu da pátria nesse instante"]
    offsets=(18,21,24)
else:
    soup=BeautifulSoup((media/"lyrics.html").read_bytes(),"html.parser")
    for tag in soup(["script","style","noscript"]):
        tag.decompose()
    for br in soup.find_all("br"):
        br.replace_with("\n")
    options=set()
    def extract(text):
        rows=[s.strip() for s in text.splitlines() if words(s)]
        for i,row in enumerate(rows):
            stanza=rows[i:i+6]
            if words(row)[:2]==["plena","paz"] and [len(words(s)) for s in stanza]==[5,6,9,4,3,5]:
                options.add(tuple(stanza))
    for tag in soup(["p","div","pre"]):
        extract(tag.get_text("",strip=False))
    if not options:
        extract("\n".join(tag.get_text("",strip=False) for tag in soup.find_all("p")))
    assert len(options)==1,"ambiguous stanza"
    lines=list(options.pop())
    offsets=(0,4,8)
def read(name):
    raw=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),"-v","error","-i",str(media/name),
             "-t","60","-ar","16000","-ac","1","-f","f32le","-"],timeout=45)
    data=np.frombuffer(raw,dtype="<f4").copy()
    assert len(data)>=54*16000 and np.isfinite(data).all()
    return data
vocal=read("vocal.mp3")
control=read("playback.mp3")
import torch
from qwen_asr import Qwen3ForcedAligner

t=time.perf_counter()
model=Qwen3ForcedAligner.from_pretrained(str(root/"qwen"),dtype=torch.float32,device_map="cpu",local_files_only=True)
report=dict(source="MEC" if mec else "Harpa3",loadSeconds=time.perf_counter()-t,
            independentRecognition=False,projection=False,cases={})
origin=22 if mec else 0
clip=vocal[origin*16000:(origin+26)*16000]
negative=control[origin*16000:(origin+26)*16000]
for key,x,script in (("original",clip,lines),("plus2",np.pad(clip,(32000,0)),lines),
                     ("incorrect",clip,lines[::-1]),("instrumental",negative,lines)):
    t=time.perf_counter()
    result=model.align(audio=(x,16000),text=" ".join(script),language="Portuguese")[0]
    spans=[(float(w.start_time),float(w.end_time)) for w in result.items]
    ok=[0<=a<b<=len(x)/16000+.05 for a,b in spans]
    row=dict(seconds=time.perf_counter()-t,count=len(spans),valid=sum(ok),
             wordsExpected=sum(len(words(s)) for s in script),spans=spans)
    report["cases"][key]=row
    print("Q114",key,{k:v for k,v in row.items() if k!="spans"},flush=True)
a,b=[report["cases"][k]["spans"] for k in ("original","plus2")]
if len(a)==len(b) and a:
    err=[abs(y[0]-x[0]-2) for x,y in zip(a,b)]
    report["delay"]=dict(medianError=float(np.median(err)),within350ms=sum(d<=.35 for d in err),total=len(a))
    print("Q114_DELAY",report["delay"])
Path("v114.json").write_text(json.dumps(report,allow_nan=False))
assert a and b
