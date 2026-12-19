"""V216 consistent feature extraction and bounded cache for causal audio replay.
Audio supplied by an authorized local source, no player capture or projection.
"""
import hashlib,json,math
import numpy as np
from scipy.fft import rfft,rfftfreq
from v214_causal_feature_clock import CausalClock,HOP,normalized

SR=22050
SCHEMA="lyravoxen-chroma12-v216"
def frame(pcm):
    x=np.asarray(pcm,dtype=np.float64)
    if x.ndim!=1 or len(x) not in (5512,5513) or not np.isfinite(x).all():
        raise ValueError("frame")
    if np.sqrt(np.mean(x*x))<1e-5:return [0.]*12
    freq=rfftfreq(8192,1/SR)
    keep=(freq>=110)&(freq<1320)
    pc=np.rint(69+12*np.log2(freq[keep]/440)).astype(int)%12
    mag=np.abs(rfft(x*np.hanning(len(x)),8192))[keep]
    values=np.bincount(pc,weights=mag,minlength=12)
    return list(normalized(values.tolist()) or [0.]*12)
def extract(pcm):
    if np.ndim(pcm)!=1 or not 8*SR<=len(pcm)<=330*SR:raise ValueError("duration")
    for i in range(int(len(pcm)/(HOP*SR))):
        yield frame(pcm[round(i*SR*HOP):round((i+1)*SR*HOP)])
def cache(pcm,recording,source_sha):
    return json.dumps(dict(schema=SCHEMA,recording=recording,source_sha256=source_sha,
        hop=HOP,origin="frame_start",annotation_sha256=None,
        frames=list(extract(pcm))),allow_nan=False,separators=(",",":")).encode()
def open_cache(blob,digest,recording,source_sha):
    if len(blob)>2_000_000 or hashlib.sha256(blob).hexdigest()!=digest:raise ValueError("cache hash")
    d=json.loads(blob)
    if (d["schema"],d["recording"],d["source_sha256"],d["hop"],d["origin"])!=(SCHEMA,recording,source_sha,HOP,"frame_start"):raise ValueError("cache identity")
    if not 32<=len(d["frames"])<=1320:raise ValueError("inventory")
    # A silent reference frame cannot contribute positive similarity.
    rows=[normalized(v) or (0.,)*12 for v in d["frames"]]
    if sum(any(r) for r in rows)<32:raise ValueError("reference signal")
    return rows
