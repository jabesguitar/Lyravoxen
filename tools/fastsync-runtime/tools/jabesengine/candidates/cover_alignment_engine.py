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
def cover_distance(reference,target):
    h1,_=reference;h2,_=target
    crp=es.ChromaCrossSimilarity(frameStackSize=9,frameStackStride=1,binarizePercentile=.095,oti=True)(h1,h2)
    _,distance=es.CoverSongSimilarity(disOnset=.5,disExtension=.5,alignmentType="serra09",distanceType="asymmetric")(crp)
    return float(distance) if np.isfinite(distance) else None

def align(reference,target):
    _,c1=reference;_,c2=target
    p=c1.mean(axis=1);q=c2.mean(axis=1)
    key=int(np.argmax([np.dot(p,np.roll(q,k)) for k in range(12)]))
    target_chroma=np.roll(c2,key,axis=0)
    wp=np.asarray(sync_via_mrmsdtw(f_chroma1=c1,f_chroma2=target_chroma,input_feature_rate=50,verbose=False))
    if wp.shape[0]!=2 or not np.isfinite(wp).all():raise ValueError("invalid path")
    if np.any(np.diff(wp,axis=1)<0):raise ValueError("nonmonotonic path")
    u,v=wp.astype(int)
    if min(u.min(),v.min())<0 or u.max()>=c1.shape[1] or v.max()>=c2.shape[1]:raise ValueError("path bounds")
    quality=float(np.mean(np.sum(c1[:,u]*target_chroma[:,v],axis=0)))
    times=[25.,48.,74.,100.,126.]
    mapped=[]
    for t in times:
        values=v[u==round(t*50)]
        if not len(values):break
        mapped.append(float(np.median(values)/50))
    return dict(keyShift=key,pathQuality=quality,clock=dict(source=times,mapped=mapped),automaticProjection=False)

class CoverEngine:
    def __init__(self,reference):
        self.reference=extract(reference)
        if self.reference is None:raise ValueError("silent reference")
    def compare(self,target):
        z=extract(target)
        if z is None:return dict(coverDistance=None,reason="silence",automaticProjection=False)
        return dict(coverDistance=cover_distance(self.reference,z),**align(self.reference,z))

# Frozen from the V38 DEVELOPMENT corpus, not an acceptance certificate.
MAX_DISTANCE=.09
MIN_MARGIN=.04
MIN_PATH_QUALITY=.95
class CoverCatalogue:
    """Precompute reference features. Rank all references before expensive DTW.
    Return diagnostic-only matches; never attach lyrics or authorize projection.
    """
    def __init__(self,references):
        if not 2<=len(references)<=24:raise ValueError("bounded competing reference inventory")
        self.references={k:extract(v) for k,v in references.items()}
        if any(v is None for v in self.references.values()):raise ValueError("silent reference")
    def compare(self,target):
        z=extract(target)
        empty=dict(candidate=False,reason="silence",rankings=[],alignmentCalls=0,automaticProjection=False)
        if z is None:return empty
        rows=[]
        for name,ref in self.references.items():
            d=cover_distance(ref,z)
            if d is not None:rows.append(dict(id=name,distance=d))
        rows.sort(key=lambda x:x["distance"])
        base=dict(empty,reason="distance_or_margin",rankings=rows)
        if len(rows)<2:return base
        winner,runner=rows[:2];margin=runner["distance"]-winner["distance"]
        base.update(winner=winner["id"],distance=winner["distance"],margin=margin)
        if winner["distance"]>MAX_DISTANCE or margin<MIN_MARGIN:return base
        result=align(self.references[winner["id"]],z)
        ok=result["pathQuality"]>=MIN_PATH_QUALITY and len(result["clock"]["mapped"])==5
        return dict(base,**result,candidate=ok,reason="diagnostic_cover_clock" if ok else "path_quality",alignmentCalls=1)
