"""MIT Sync Toolbox route: pitch, note attacks and bass evidence.
No external service, no Essentia dependency, no lyric or projection approval.
"""
import numpy as np
from synctoolbox.feature.pitch import audio_to_pitch_features
from synctoolbox.feature.pitch_onset import audio_to_pitch_onset_features
from synctoolbox.feature.dlnco import pitch_onset_features_to_DLNCO
from synctoolbox.feature.chroma import pitch_to_chroma,quantize_chroma
from synctoolbox.dtw.mrmsdtw import sync_via_mrmsdtw
SR=22050
FR=50
def normalize(x):
    n=np.linalg.norm(x,axis=0)
    return np.divide(x,n[None,:],out=np.zeros_like(x),where=n[None,:]>1e-8)
def extract(y):
    y=np.asarray(y,np.float64)
    if y.ndim!=1 or not np.isfinite(y).all() or not 20*SR<=len(y)<=330*SR:raise ValueError("bounded PCM")
    if np.max(np.abs(y))<1e-6:return None
    p=audio_to_pitch_features(y,Fs=SR,feature_rate=FR,midi_min=36,midi_max=96,verbose=False)
    peaks=audio_to_pitch_onset_features(y,Fs=SR,midi_min=36,midi_max=96,verbose=False)
    end=max([float(np.max(z[0])) for z in peaks.values() if z.shape[1]]+[0.])
    n=max(p.shape[1],int(np.ceil(end*FR/1000))+2)
    p=np.pad(p,((0,0),(0,n-p.shape[1])))
    chroma=normalize(quantize_chroma(pitch_to_chroma(p,midi_min=36,midi_max=96)))
    bass=normalize(pitch_to_chroma(p,midi_min=36,midi_max=59))
    onset=pitch_onset_features_to_DLNCO(peaks,n,feature_rate=FR,midi_min=36,midi_max=96,visualize=False)
    assert chroma.shape==bass.shape==onset.shape and all(np.isfinite(x).all() for x in (chroma,bass,onset))
    return chroma,bass,onset
def compare(ref,target,with_onset):
    if ref is None or target is None:return None
    c,b,o=ref;d,e,p=target
    key=int(np.argmax([np.dot(c.mean(axis=1),np.roll(d.mean(axis=1),k)) for k in range(12)]))
    d,e,p=[np.roll(x,key,axis=0) for x in (d,e,p)]
    args=dict(f_chroma1=c,f_chroma2=d,input_feature_rate=FR,verbose=False)
    if with_onset:args.update(f_onset1=o,f_onset2=p)
    path=np.asarray(sync_via_mrmsdtw(**args))
    if path.shape[0]!=2 or not np.isfinite(path).all() or np.any(np.diff(path,axis=1)<0):raise ValueError("invalid path")
    i,j=path.astype(int)
    if min(i.min(),j.min())<0 or i.max()>=c.shape[1] or j.max()>=d.shape[1]:raise ValueError("path bounds")
    # Per-region agreement of bass, chroma and onset along the inferred clock.
    # This is complementary acoustic evidence, NOT independently annotated truth.
    rows=[]
    for t in (25.,48.,74.,100.,126.):
        indices=np.where(i==round(t*FR))[0]
        region=(i>=round((t-3)*FR))&(i<round((t+3)*FR))
        if not len(indices) or not np.any(region):continue
        u,v=i[region],j[region]
        bass_valid=(np.linalg.norm(b[:,u],axis=0)>.01)&(np.linalg.norm(e[:,v],axis=0)>.01)
        onset_a=normalize(o[:,u]);onset_b=normalize(p[:,v])
        onset_valid=(np.linalg.norm(o[:,u],axis=0)>.01)&(np.linalg.norm(p[:,v],axis=0)>.01)
        bass_quality=float(np.mean(np.sum(b[:,u[bass_valid]]*e[:,v[bass_valid]],axis=0))) if bass_valid.any() else 0.
        onset_quality=float(np.mean(np.sum(onset_a[:,onset_valid]*onset_b[:,onset_valid],axis=0))) if onset_valid.any() else 0.
        rows.append(dict(reference=t,target=float(np.median(j[indices])/FR),bass=bass_quality,onset=onset_quality,chroma=float(np.mean(np.sum(c[:,u]*d[:,v],axis=0))),bassFrames=int(bass_valid.sum()),onsetFrames=int(onset_valid.sum())))
    return dict(keyShift=key,withOnset=with_onset,regions=rows,bassMedian=float(np.median([r["bass"] for r in rows])) if rows else None,onsetMedian=float(np.median([r["onset"] for r in rows])) if rows else None,automaticProjection=False)
