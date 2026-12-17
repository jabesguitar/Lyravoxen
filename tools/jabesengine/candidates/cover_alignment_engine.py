"""Research-only cover retrieval and timing path, with independent output roles.
Essentia AGPL: isolated laboratory, not a distributed Lyravoxen dependency.
Sync Toolbox MIT: candidate time correspondence, NOT a lyric/recording certificate.
"""
import numpy as np
import librosa
import essentia.standard as es
from essentia.pytools.spectral import hpcpgram
from synctoolbox.dtw.mrmsdtw import sync_via_mrmsdtw
RATE=22050
HOP=441
def extract(y):
    y=np.asarray(y,np.float32)
    if y.ndim!=1 or not np.isfinite(y).all() or not 20*RATE<=len(y)<=330*RATE:raise ValueError("bounded mono PCM")
    if np.max(np.abs(y))<1e-6:return None
    # Separate tonal representations for cover retrieval and clock mapping.
    h=np.asarray(hpcpgram(y,sampleRate=RATE),dtype=np.float32)
    h=h[::4].copy()
    c=librosa.feature.chroma_cqt(y=y,sr=RATE,hop_length=512)
    # CQT hop 512 -> common 50Hz grid for multiresolution path.
    from scipy.signal import resample_poly
    c=np.maximum(resample_poly(c,512,HOP,axis=1),0).astype(np.float64)
    norms=np.linalg.norm(c,axis=0)
    c=np.divide(c,norms[None,:],out=np.zeros_like(c),where=norms[None,:]>1e-6)
    return h,c
class CoverEngine:
    def __init__(self,reference):
        self.reference=extract(reference)
        if self.reference is None:raise ValueError("silent reference")
    def compare(self,target):
        z=extract(target)
        if z is None:return dict(coverDistance=None,reason="silence",automaticProjection=False)
        h1,c1=self.reference;h2,c2=z
        crp=es.ChromaCrossSimilarity(frameStackSize=9,frameStackStride=1,binarizePercentile=.095,oti=True)(h1,h2)
        _,distance=es.CoverSongSimilarity(disOnset=.5,disExtension=.5,alignmentType="serra09",distanceType="asymmetric")(crp)
        # Independent global key hypothesis; no evaluation transform enters inference.
        # Onsets are deliberately not mixed into chroma: first benchmark actual
        # multiresolution alignment; add DLNCO in a subsequent qualified comparison.
        p=c1.mean(axis=1);q=c2.mean(axis=1)
        key=int(np.argmax([np.dot(p,np.roll(q,k)) for k in range(12)]))
        target_chroma=np.roll(c2,key,axis=0)
        wp=np.asarray(sync_via_mrmsdtw(f_chroma1=c1,f_chroma2=target_chroma,input_feature_rate=50,verbose=False))
        if wp.shape[0]!=2 or not np.isfinite(wp).all():raise ValueError("invalid path")
        if np.any(np.diff(wp,axis=1)<0):raise ValueError("nonmonotonic path")
        u,v=wp.astype(int)
        if min(u.min(),v.min())<0 or u.max()>=c1.shape[1] or v.max()>=c2.shape[1]:raise ValueError("path bounds")
        quality=float(np.mean(np.sum(c1[:,u]*target_chroma[:,v],axis=0)))
        # Mapping is diagnostic, never a proof that a path is correct.
        # Sample disjoint positions, not lyrics.
        times=[25.,48.,74.,100.,126.]
        mapped=[]
        for t in times:
            i=round(t*50)
            values=v[u==i]
            if not len(values):break
            mapped.append(float(np.median(values)/50))
        return dict(coverDistance=float(distance) if np.isfinite(distance) else None,keyShift=key,pathQuality=quality,clock=dict(source=times,mapped=mapped),automaticProjection=False)
