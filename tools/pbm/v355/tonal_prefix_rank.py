"""Experimental rank-only local PCM comparison, no identity or projection authority."""
import numpy as np
from scipy import signal
SR=22050;HOP=441;FFT=4096

def unit(x):return x/np.maximum(np.linalg.norm(x,axis=-1,keepdims=True),1e-9)
def features(x):
    x=np.asarray(x,dtype=np.float64)
    if x.ndim!=1 or len(x)<SR*3 or not np.isfinite(x).all() or np.sqrt(np.mean(x*x))<1e-5:return None
    f,_,z=signal.stft(x,fs=SR,nperseg=FFT,noverlap=FFT-HOP,boundary='zeros');amp=np.abs(z)
    def pc(lo,hi):
        v=(f>=lo)&(f<=hi);p=np.round(69+12*np.log2(f[v]/440)).astype(int)%12
        return unit(np.array([amp[v][p==i].sum(axis=0) for i in range(12)]).T)
    c,b=pc(65,3000),pc(55,350)
    templates=np.zeros((24,12))
    for root in range(12):
        for k,third in enumerate((4,3)):templates[k*12+root,[(root+i)%12 for i in (0,third,7)]]=1
    triad=unit(np.maximum(c@unit(templates).T-.30,0)).reshape(-1,2,12)
    return c,b,triad

def compare(a,b,seconds=5,extended=True,shift_hint=None):
    if a is None or b is None:return None
    n=min(int(seconds*50),len(a[0]));start=25;mid=n//2;stop=n-25
    rates=[.86,.90,.94,.97,1.,1.03,1.06,1.10,1.14,1.17] if extended else [1.]
    shifts=range(12) if shift_hint is None else [shift_hint];shifts=list(shifts)
    lag=range(-30,31,2) if extended else range(-25,26)
    grid=np.array([(r,l) for r in rates for l in lag]);ts=np.arange(start,mid,3)
    ix=np.rint(grid[:,0,None]*ts+grid[:,1,None]).astype(int)
    ok=(ix>=0)&(ix<len(b[0]));valid=ok.sum(axis=1)>=max(15,len(ts)*.8);ix=np.clip(ix,0,len(b[0])-1)
    weights=(.65,.20,.15) if extended else (1.,0.,0.)
    rank=np.zeros((len(shifts),len(grid)))
    for q,t,w in zip(a,b,weights):
        if not w:continue
        for s,sh in enumerate(shifts):
            d=(np.roll(t,sh,axis=-1)[ix]*q[ts]).reshape(len(grid),len(ts),-1).sum(axis=2)
            rank[s]+=w*(d*ok).sum(axis=1)/np.maximum(ok.sum(axis=1),1)
    rank[:,~valid]=-1;s,g=np.unravel_index(np.argmax(rank),rank.shape);d=float(rank[s,g]);sh=int(shifts[s]);rate,l=grid[g]
    if d<0:return None
    hs=np.arange(mid+10,stop,3);ht=np.rint(rate*hs+l).astype(int);mask=(ht>=0)&(ht<len(b[0]));hs=hs[mask];ht=ht[mask]
    if len(hs)<10:return None
    h=[float((q[hs]*np.roll(t[ht],sh,axis=-1)).reshape(len(hs),-1).sum(axis=1).mean()) for q,t in zip(a,b)]
    held=float(np.dot(h,weights))
    return dict(score=min(d,held),discovery=d,heldout=held,shift=sh,rate=float(rate),lag_seconds=float(l/50),chroma_heldout=h[0],bass_heldout=h[1],triad_heldout=h[2])
