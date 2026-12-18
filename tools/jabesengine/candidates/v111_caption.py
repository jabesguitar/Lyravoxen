"""Optional offline OCR for embedded captions. Only inspects the supplied video."""
import argparse
import json
from pathlib import Path
import re
import subprocess
import unicodedata

import numpy as np


def key(text):
    return " ".join(re.findall("[a-z0-9]+",unicodedata.normalize("NFKD",text)
                              .encode("ascii","ignore").decode().lower()))


def read(video, lines, lang="por", limit=90):
    if not 1<=limit<=300 or lang not in {"por","eng"}:
        raise ValueError("invalid OCR options")
    frame_bytes=640*120
    raw=subprocess.check_output(["ffmpeg","-nostdin","-v","error","-protocol_whitelist","file",
        "-i",str(Path(video).resolve(strict=True)),"-an","-t",str(limit),"-vf",
        "fps=2,scale=640:360,crop=640:120:0:240,format=gray","-f","rawvideo","-"],timeout=120)
    keys=[key(s) for s in lines]
    seen=None
    cached=None
    last=None
    calls=0
    found=[]
    for i in range(len(raw)//frame_bytes):
        data=raw[i*frame_bytes:(i+1)*frame_bytes]
        frame=np.frombuffer(data,dtype="u1").astype("i2")
        if seen is None or np.mean(abs(frame-seen))>1:
            seen=frame
            calls+=1
            text=subprocess.check_output(["tesseract","stdin","stdout","-l",lang,"--psm","6"],
                    input=b"P5\n640 120\n255\n"+data,timeout=12,stderr=subprocess.PIPE)
            k=key(text.decode("utf8","replace"))
            cached=keys.index(k)+1 if k and keys.count(k)==1 else None
        if cached is not None and cached==last and (not found or found[-1]["last"]!=i-1):
            found.append(dict(line=cached,firstVisible=(i-1)/2,last=i))
        elif found and cached==last and cached==found[-1]["line"]:
            found[-1]["last"]=i
        last=cached
    return dict(frames=len(raw)//frame_bytes,calls=calls,visible=found,automaticProjection=False)


def compare_captions(screen, cues):
    """Display onset versus planned preview, not an estimate of singing onset."""
    events=[]
    for cue in cues:
        matches=[r for r in screen["visible"] if r["line"]==cue["line"]]
        if len(matches)!=1:
            continue
        onset=matches[0]["firstVisible"]
        events.append(dict(line=cue["line"],visible=onset,
                           secondsAfterPreview=round(onset-cue["preview"],3)))
    return dict(frames=screen["frames"],ocrCalls=screen["calls"],offsets=events,
                automaticProjection=False)


if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("video")
    parser.add_argument("lyrics",type=Path)
    parser.add_argument("--lang",choices=["por","eng"],default="por")
    args=parser.parse_args()
    print(json.dumps(read(args.video,args.lyrics.read_text(encoding="utf-8-sig").splitlines(),args.lang)))

