"""V75 optional melody and structural evidence, never an acceptance authority.
Monophonic/isolated vocal pitch only; no assumption of lead melody in a full mix."""
import numpy as np
from scipy import signal
RATE=22050
def pitch(x):
    x=np.asarray(x,dtype=np.float64)
    if x.ndim!=1 or not np.isfinite(x).all() or not RATE<=len(x)<=RATE*330:raise ValueError("bounded PCM")
    width=2048;hop=441
    out=[]
    for a in range(0,len(x)-width+1,hop):
        y=x[a:a+width];y=y-y.mean()
        if np.sqrt(np.mean(y*y))<1e-4:out.append(None);continue
        c=signal.correlate(y,y,mode="full",method="fft")[width-1:]
        peaks,_=signal.find_peaks(c[22:315])
        peaks=peaks+22
        if not len(peaks):out.append(None);continue
        # Normalize overlap energy, prefer first near-best periodic peak.
        power=np.r_[0.,np.cumsum(y*y)]
        norm=np.sqrt(power[width-peaks]*(power[width]-power[peaks]))
        v=c[peaks]/np.maximum(norm,1e-12)
        best=float(np.max(v))
        if best<.75:out.append(None);continue
        lag=int(peaks[np.flatnonzero(v>=max(.75,best*.95))[0]])
        out.append(float(69+12*np.log2((RATE/lag)/440)))
    return out
def compare_pitch(a,b):
    if len(a)!=len(b):raise ValueError("same clock required")
    pairs=[(u,v) for u,v in zip(a,b) if u is not None and v is not None]
    if len(pairs)<10:return dict(paired=len(pairs),shift=None,p95Residual=None)
    delta=np.array([v-u for u,v in pairs]);shift=float(np.median(delta))
    return dict(paired=len(pairs),shift=shift,p95Residual=float(np.percentile(abs(delta-shift),95)))
def structure(x):
    # 0.1s chroma representation reused from existing qualified acoustic engine.
    from v59_occurrence_core import features
    c,_=features(x)
    # Novelty at a boundary: difference between mean chroma on either side.
    w=10
    if len(c)<2*w+1:return []
    scores=np.zeros(len(c))
    for i in range(w,len(c)-w):
        a=c[i-w:i].mean(axis=0);b=c[i:i+w].mean(axis=0)
        scores[i]=1-np.dot(a,b)/max(np.linalg.norm(a)*np.linalg.norm(b),1e-8)
    peaks,_=signal.find_peaks(scores,height=.25,prominence=.15,distance=20)
    return [dict(seconds=float(i*.1),novelty=float(scores[i])) for i in peaks]
def evidence(vocal,accompaniment):
    return dict(pitchFrames=len(pitch(vocal)),boundaries=structure(accompaniment),diagnosticOnly=True,automaticProjection=False)
