"""Diagnostic shortlist only: pitch-class OTI + subsequence DTW, no clock authority."""
import numpy as np
from scipy import signal


def chroma(pcm,rate=22050):
    if not 4*rate<=len(pcm)<=300*rate or not np.isfinite(pcm).all():
        raise ValueError("duration or audio")
    # Four windows per second. Midrange peaks are folded to pitch classes.
    hop=rate//4
    f,_,power=signal.spectrogram(pcm,fs=rate,window="hann",nperseg=hop,
                                 noverlap=0,nfft=8192,mode="magnitude")
    keep=(f>=110)&(f<1320)
    pc=np.round(69+12*np.log2(f[keep]/440)).astype(int)%12
    z=np.array([power[keep][pc==i].sum(axis=0) for i in range(12)]).T
    return z/np.maximum(1e-8,np.linalg.norm(z,axis=1,keepdims=True))


def path(q,t,subsequence):
    cost=np.maximum(0,1-q@t.T)
    # Free leading/trailing frames only in the target. Limit runs of skips.
    n,m=cost.shape
    d=np.full((n+1,m+1),np.inf)
    d[0,0]=0
    if subsequence:
        d[0]=0
    for i in range(1,n+1):
        c=cost[i-1]
        d[i,1:]=d[i-1,:m]+c
        if i>1:
            d[i,1:]=np.minimum(d[i,1:],d[i-2,:m]+c+cost[i-2]+.07)
        d[i,2:]=np.minimum(d[i,2:],d[i-1,:m-1]+(c[:-1]+c[1:])/2+.07)
    end=int(np.argmin(d[n])) if subsequence else m
    return float(d[n,end]/n),end


def rank(query, catalog, transpose=True, subsequence=True):
    ranked=[]
    for name, ref in catalog.items():
        scores=[query.mean(0)@np.roll(ref.mean(0),k) for k in range(12)]
        shifts=np.argsort(scores)[::-1][:3] if transpose else [0]
        distance,end,k=min((*path(query,np.roll(ref,int(k),axis=1),subsequence),int(k))
                           for k in shifts)
        ranked.append((distance,name,k,end))
    ranked.sort()
    if len(ranked)<2 or ranked[0][0]>.18 or ranked[1][0]-ranked[0][0]<.06:
        return None
    d,name,k,end=ranked[0]
    return dict(reviewOnly=True,reference=name,shift=k,distance=d,endFrame=end,
                automaticProjection=False)
