"""Diagnostic only. No lyrics, recordings or weights in the published report."""
import json,sys,subprocess,time,re,unicodedata
from pathlib import Path
import numpy as np
import imageio_ffmpeg
from bs4 import BeautifulSoup
from v112_ptbr import Evidence,words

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
cfg=root/"config.json"
cfg.write_text(json.dumps(dict(folder="apt-br",kind="apt-br",g2p="espeak-ng")))
t=time.perf_counter()
e=Evidence(cfg,lines)
print("V113_G2P",sorted(e.g2p.unsupported),e.g2p.empty,flush=True)
result=dict(source="MEC" if mec else "Harpa3",preparation=time.perf_counter()-t,
            lines=len(lines),usable=list(e.usable),windows=[],projection=False)
print("V113_START",result)
for n in offsets:
    t=time.perf_counter()
    a,b=n*16000,(n+30)*16000
    row=e.inspect(vocal[a:b],control[a:b],n,n)
    row.update(offset=n,seconds=time.perf_counter()-t)
    result["windows"].append(row)
    print("V113_VIEW",json.dumps(row))
result["votes"]={k:len(v) for k,v in e.votes.items()}
print("V113_VOTES",result["votes"])
Path("v113.json").write_text(json.dumps(result,allow_nan=False))
