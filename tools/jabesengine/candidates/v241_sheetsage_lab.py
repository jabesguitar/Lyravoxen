"""Experimental adapter for exported SheetSage2-compatible chord LAB.
No model execution, no inference of lyric onsets. Only local verified artifact.
"""
import math,re,hashlib,json
from pathlib import Path
ROOT={"C":0,"D":2,"E":4,"F":5,"G":7,"A":9,"B":11}
QUAL={"maj":(0,4,7),"min":(0,3,7),"7":(0,4,7,10),"maj7":(0,4,7,11),"min7":(0,3,7,10),"dim":(0,3,6),"aug":(0,4,8),"sus2":(0,2,7),"sus4":(0,5,7)}
def read_lab(raw,duration):
    if not isinstance(raw,bytes) or len(raw)>500000 or not math.isfinite(duration) or not 0<duration<=3600:raise ValueError("bounds")
    out=[];last=0.0
    for line in raw.decode("utf-8-sig").splitlines():
        if not line.strip():continue
        if len(out)>=4096:raise ValueError("inventory")
        fields=line.split()
        if len(fields)!=3:raise ValueError("LAB schema")
        a,b=map(float,fields[:2]);label=fields[2]
        if not math.isfinite(a) or not math.isfinite(b) or a<last-1e-6 or a<0 or b<=a or b>duration+.001:raise ValueError("timeline")
        m=re.fullmatch(r"([A-G])([#b]?)(?::([a-z0-9]+))?",label)
        pitch=None
        if m and (m[3] or "maj") in QUAL:
            root=(ROOT[m[1]]+({"#":1,"b":-1,"":0}[m[2]]))%12
            pitch=sorted((root+n)%12 for n in QUAL[m[3] or "maj"])
        # Unknown labels including inversions are not guessed.
        out.append(dict(start=a,end=b,label=label,pitch_classes=pitch));last=b
    if not out:raise ValueError("empty")
    return out
def evidence(path,expected_sha,recording,audio_sha,duration,authorized):
    if authorized is not True or not recording or not re.fullmatch(r"[0-9a-f]{64}",audio_sha) or not re.fullmatch(r"[0-9a-f]{64}",expected_sha):raise ValueError("provenance")
    p=Path(path)
    if not p.is_file() or p.stat().st_size>500000:raise ValueError("file")
    raw=p.read_bytes()
    if hashlib.sha256(raw).hexdigest()!=expected_sha:raise ValueError("hash")
    events=read_lab(raw,duration)
    return dict(schema="lyravoxen-structural-observation-v241",recording=recording,audio_sha=audio_sha,lab_sha=expected_sha,
        provenance="caller_supplied_model_export",events=events,estimated=True,lyrics_aligned=False,projection_authority=False,plan=None)
