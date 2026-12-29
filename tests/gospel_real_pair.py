"""Prepare a bounded CC BY real pair. No retries on access-denied or synthetic fallback."""
import hashlib,json,subprocess,sys,wave
from pathlib import Path
import numpy as np
import imageio_ffmpeg
root=Path(sys.argv[1]);root.mkdir(parents=True,exist_ok=True)
source="https://ccmixter.org/files/admiralbob77/34685"
base="https://ccmixter.org/content/admiralbob77/"
def fetch(name,url,expected):
    dest=root/(name+".flac")
    subprocess.run(["curl","--fail","--location","--max-time","45","--max-filesize","10000000","--referer",source,"--output",str(dest),url],check=True)
    if dest.stat().st_size!=expected: raise ValueError("publisher size mismatch")
    if dest.open("rb").read(4)!=b"fLaC": raise ValueError("not FLAC")
    subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),"-nostdin","-v","error","-i",str(dest),"-ac","1","-ar","22050","-c:a","pcm_s16le",str(root/(name+".wav"))],check=True)
    return {"role":name,"url":url,"sha256":hashlib.sha256(dest.read_bytes()).hexdigest(),"bytes":expected}
items=[fetch("vocal",base+"admiralbob77_-_What_Child_is_This_.flac",6577754),fetch("guitar",base+"admiralbob77_-_What_Child_is_This_2.flac",7292464)]
def read(name):
    with wave.open(str(root/(name+".wav")),"rb") as f:
        assert f.getframerate()==22050 and f.getnchannels()==1 and f.getsampwidth()==2
        return np.frombuffer(f.readframes(f.getnframes()),dtype="<i2").astype(np.float64)
def write(name,arr):
    with wave.open(str(root/(name+".wav")),"wb") as f:
        f.setnchannels(1);f.setsampwidth(2);f.setframerate(22050)
        f.writeframes(np.clip(arr,-32768,32767).astype("<i2").tobytes())
v,g=read("vocal"),read("guitar")
if abs(len(v)-len(g))>2205 or min(len(v),len(g))<160*22050: raise ValueError("stem clocks inconsistent")
n=min(len(v),len(g));v,g=v[:n],g[:n]
if min(np.std(v),np.std(g))<10: raise ValueError("silent stem")
write("mix",.5*v+.5*g);write("target",np.concatenate((np.zeros(44100),g)))
(root/"provenance.json").write_text(json.dumps({"attribution":"What Child is This? by Admiral Bob, CC BY 3.0","source":source,"license":"https://creativecommons.org/licenses/by/3.0/","recordings":items,"target":"guitar with 2 second digital prefix","reference":"vocal or constructed mix; same session, not independent recording"},indent=2))
