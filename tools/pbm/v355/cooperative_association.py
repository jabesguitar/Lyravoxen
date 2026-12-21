"""V355 candidate pre-association, reconstructed from V352B documented contracts.
Local authorized PCM only. Two disjoint windows; rank-only harmony never proves identity.
No manifest publication, timestamps for lyrics, or projection authority.
"""
import numpy as np
from scipy import signal
from shared_backing_matcher import prepare,SharedBackingMatcher
from tonal_prefix_rank import features as tonal_features,SR,HOP,FFT
CORE=280;HALF=140;DT=HOP/SR

def spectral_features(x):
    f,_,z=signal.stft(x,fs=SR,nperseg=FFT,noverlap=FFT-HOP,boundary='zeros');a=np.abs(z)*FFT/2
    bins=55*2**(np.arange(37)/12)
    bass=np.array([np.sqrt(np.sum(a[(f>=l/2**(1/24))&(f<l*2**(1/24))]**2,axis=0)) for l in bins]);bass=np.log1p(bass);bass/=np.maximum(np.linalg.norm(bass,axis=0,keepdims=True),1e-8)
    bands=[40,100,200,400,800,1600,3200,6400,10000];energy=np.array([np.log1p(np.sum(a[(f>=l)&(f<h)],axis=0)) for l,h in zip(bands[:-1],bands[1:])]);flux=np.maximum(0,np.diff(energy,axis=1,prepend=energy[:,:1]))
    return [np.ascontiguousarray(bass.T),np.ascontiguousarray(flux.T)]

def scores(q,t):
    n=len(q);a=q-q.mean(axis=0);qn=np.linalg.norm(a)
    if qn<=1e-8:return np.zeros(len(t)-n+1)
    c=np.vstack((np.zeros((1,t.shape[1])),np.cumsum(t,axis=0)));c2=np.r_[0.,np.cumsum(np.sum(t*t,axis=1))];s=c[n:]-c[:-n];var=np.maximum(0.,c2[n:]-c2[:-n]-np.sum(s*s,axis=1)/n);den=qn*np.sqrt(var);dot=signal.fftconvolve(t,a[::-1],mode='valid',axes=0).sum(axis=1)
    return np.clip(np.divide(dot,den,out=np.zeros_like(dot),where=den>1e-8),-1,1)

def witness(q,t):
    if any(len(a)!=CORE for a in q) or any(len(b)<CORE+30 for b in t):return None
    v=[]
    for a,b in zip(q,t):
        n=len(b)-CORE+1;v.append((scores(a[:HALF],b)[:n],scores(a[HALF:],b)[HALF:HALF+n]))
    d=np.minimum(v[0][0],v[1][0]);h=np.minimum(v[0][1],v[1][1]);i=int(np.argmax(d));rival=d[np.abs(np.arange(len(d))-i)>15]
    if not len(rival):return None
    margin=float(d[i]-max(rival))
    if min(d[i],h[i])<.32 or margin<.15:return None
    return dict(index=i,score=float(min(d[i],h[i])),margin=margin)

def precompute(x):
    x=np.asarray(x,dtype=np.float64)
    if x.ndim!=1 or not SR*8<=len(x)<=SR*12 or not np.isfinite(x).all():return None
    tf=tonal_features(x)
    if tf is None:return None
    y=prepare(x,SR)
    return dict(wave=y,match=SharedBackingMatcher(y),spectral=spectral_features(x),tonal=tf[0])

def one(q,t):
    if q is None or t is None:return None
    hits=[(s,h) for s in (0.,1.,2.,3.,4.) if (h:=t['match'].match(q['wave'],s)) is not None]
    wave=None
    if len(hits)>=2:
        offsets=[h['playbackStart']-s for s,h in hits];signs={h.get('polarity',1) for _,h in hits}
        if max(offsets)-min(offsets)<=.10 and len(signs)==1:wave=float(np.median(offsets))
    j=100;h=witness([z[j:j+CORE] for z in q['spectral']],t['spectral']);spec=(h['index']-j)*DT if h else None
    if wave is not None and spec is not None and abs(wave-spec)>.15:return None
    offset=wave if wave is not None else spec
    if offset is None:return None
    lag=round(offset/DT);a,b=q['tonal'],t['tonal'];i=np.arange(max(25,-lag),min(len(a)-25,len(b)-lag-25));tone=float(np.mean(np.sum(a[i]*b[i+lag],axis=1))) if len(i)>=100 else 0.
    if tone<.80:return None
    return dict(offset=offset,route='waveform' if wave is not None else 'bass_rhythm',tonal=tone,wave_hits=len(hits),spectral=h)

def associate(query,candidates):
    """Inputs precomputed pair of excerpts; candidates unique caller IDs, no authority."""
    if len(query)!=2 or not 1<=len(candidates)<=40:raise ValueError('inventory')
    first=[(k,h) for k,p in candidates.items() if len(p)==2 and (h:=one(query[0],p[0])) is not None]
    if len(first)!=1:return dict(state='ambiguous_or_unavailable',winner=None,projection_authority=False,recording_verified=False)
    k,a=first[0];b=one(query[1],candidates[k][1]);ok=b is not None and abs(a['offset']-b['offset'])<=.15
    return dict(state='candidate_for_review' if ok else 'heldout_rejected',winner=k if ok else None,first=a,second=b,projection_authority=False,recording_verified=False)
