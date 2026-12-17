"""V62: percussion-isolated matching as a distinct fallback.
Preserve V58 and independently qualify V61 short matches. No lyric authority."""
import numpy as np
from scipy import signal, ndimage
from v61_short_recovery import recover_short,ShortBackingMatcher,prepare,rate
def percussion(x):
    _,_,z=signal.stft(x,fs=rate,nperseg=1024,noverlap=768,boundary="zeros",padded=True)
    mag=np.abs(z)
    h=ndimage.median_filter(mag,size=(1,17))
    p=ndimage.median_filter(mag,size=(17,1))
    mask=p*p/(p*p+4*h*h+1e-12)
    _,y=signal.istft(z*mask,fs=rate,nperseg=1024,noverlap=768,boundary=True)
    return y[:len(x)]
def recover_percussion(ref,target):
    rows=recover_short(ref,target)
    if all(q["status"]!="unresolved" for q in rows):return rows
    # A new representation of both recordings; no change to old thresholds.
    x,y=prepare(percussion(ref),rate),prepare(percussion(target),rate)
    matcher=ShortBackingMatcher(y)
    for row in rows:
        if row["status"]!="unresolved":continue
        a,b=row["s"],row["e"]
        if b-a<4 or b>len(x)/matcher.rate:continue
        starts=np.linspace(a,b-4,max(2,int(np.ceil((b-a-4)/2))+1))
        hits=[matcher.match(x,float(s)) for s in starts]
        if not all(hits):continue
        offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
        if max(offsets)-min(offsets)>.005:continue
        u=a+float(np.median(offsets));v=b+float(np.median(offsets))
        if not 0<=u<v<=len(y)/matcher.rate:continue
        if any(q["start"] is not None and ((q["e"]<=a and q["end"]>u+.001) or (q["s"]>=b and q["start"]<v-.001) or (u<q["end"]-.001 and q["start"]<v-.001)) for q in rows if q is not row):continue
        row.update(status="percussion_review",start=u,end=v,discovery=min(h["discovery"] for h in hits),heldout=min(h["heldout"] for h in hits),margin=min(h["margin"] for h in hits))
    return rows
