"""Exploratory chroma sequence candidate, not a cover identity or lyric certifier.
Derived from the private real-pair diagnostic. Requires mono 11025 Hz PCM16.
No audio or lyric content is embedded; no automatic acceptance threshold.
"""
import numpy as np
from scipy import signal, ndimage

def features(pcm):
    sr=11025; hop=2756
    x=np.asarray(pcm)
    if x.ndim!=1 or x.dtype!=np.int16 or not 25*sr<=len(x)<=600*sr:
        raise ValueError("bounded mono PCM16 required")
    f,t,z=signal.stft(x.astype(np.float64)/32768,fs=sr,nperseg=4096,
                      noverlap=4096-hop,nfft=8192,boundary="zeros",padded=True)
    mag=abs(z); mask=(f>=65)&(f<=2200)
    peaks=np.zeros_like(mag,dtype=bool)
    peaks[1:-1]=(mag[1:-1]>=mag[:-2])&(mag[1:-1]>=mag[2:])
    peaks &= mask[:,None]
    pclass=np.round(69+12*np.log2(np.maximum(f,1)/440)).astype(int)%12
    energy=np.sqrt(mag)*peaks
    chroma=np.stack([energy[pclass==i].sum(axis=0) for i in range(12)],axis=1)
    chroma=ndimage.gaussian_filter1d(chroma,1.2,axis=0)
    chroma/=np.maximum(np.linalg.norm(chroma,axis=1,keepdims=True),1e-9)
    return t,chroma

def compare(at,A,bt,B):
    # Discovery and holdout alternate in 8-second blocks. The global
    # unsupervised centering uses both halves; this is diagnostic, not
    # a fully independent human or cross-song holdout.
    if len(at)<100 or len(bt)<100 or A.shape!=(len(at),12) or B.shape!=(len(bt),12):
        raise ValueError("feature dimensions")
    if not np.isfinite(A).all() or not np.isfinite(B).all():raise ValueError("finite features required")
    mask=(at>=12)&(at<=at[-1]-12);t=at[mask]
    ref=A[mask]-A.mean(axis=0);ref/=np.maximum(np.linalg.norm(ref,axis=1,keepdims=True),1e-9)
    B=B-B.mean(axis=0);B/=np.maximum(np.linalg.norm(B,axis=1,keepdims=True),1e-9)
    train=np.floor(t/8).astype(int)%2==0;valid=~train
    if not train.any() or not valid.any():raise ValueError("insufficient temporal blocks")
    ratio=bt[-1]/at[-1];best=[]
    for k in range(12):
        R=np.roll(ref,k,axis=1);winner=(-2,None,None,None)
        for scale in ratio+np.linspace(-.008,.008,9):
            for offset in np.arange(-1.5,1.51,.25):
                ix=np.clip(np.rint((t*scale+offset)/(bt[1]-bt[0])).astype(int),0,len(B)-1)
                score=np.sum(R*B[ix],axis=1);d=float(score[train].mean());h=float(score[valid].mean())
                if d>winner[0]:winner=(d,h,float(scale),float(offset))
        best.append((k,*winner))
    best.sort(key=lambda r:r[1],reverse=True)
    k,d,h,scale,off=best[0]
    return dict(semitones=int(k if k<6 else k-12),discovery=d,holdout=h,
        margin=d-best[1][1],scale=scale,offset=off,diagnostic_only=True,automatic_projection=False)
