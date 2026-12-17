"""Diagnostic multi-window tonal alignment. No projection authority.
CENS mitigates timbre changes, DTW handles limited local tempo changes.
Thresholds calibrated on V35 first three windows; V36 uses disjoint starts
on the same hymn, and other hymns as cross-composition negative controls.
"""
import numpy as np
from scipy import signal
import librosa
RATE=22050
HOP=2205
def features(y):
    y=np.asarray(y,dtype=np.float32)
    if y.ndim!=1 or not np.isfinite(y).all() or not 20*RATE<=len(y)<=310*RATE:raise ValueError("audio")
    if np.max(np.abs(y))<1e-6:return np.zeros((12,round(len(y)/HOP)))
    c=librosa.feature.chroma_cqt(y=y,sr=RATE,hop_length=512)
    c=librosa.feature.chroma_cens(C=c,win_len_smooth=9)
    n=max(1,round(len(y)/HOP))
    c=np.maximum(signal.resample_poly(c,512,HOP,axis=1)[:,:n],0)
    norm=np.linalg.norm(c,axis=0)
    return np.divide(c,norm[None,:],out=np.zeros_like(c),where=norm[None,:]>1e-6)
def locate(q,target):
    if not np.any(q) or not np.any(target):return None
    rows=[]
    for shift in range(12):
        s=np.roll(q,shift,axis=0)
        cost=np.clip(1-s.T@target,0,2)
        D,path=librosa.sequence.dtw(C=cost,subseq=True,backtrack=True,
           step_sizes_sigma=np.array([[1,1],[1,2],[2,1]]),weights_add=np.array([0.,.05,.05]))
        path=path[::-1];end=int(path[-1,1]);start=int(path[0,1])
        stretch=(end-start+1)/q.shape[1]
        score=1-float(D[-1,end])/len(path)
        if .65<=stretch<=1.6 and np.isfinite(score):
            rows.append(dict(score=score,shift=shift,start=start,end=end,stretch=stretch))
    if not rows:return None
    rows.sort(key=lambda r:r["score"],reverse=True)
    return rows[0]
def match_sequence(reference,target):
    for x in (reference,target):
        if x.ndim!=2 or x.shape[0]!=12 or x.shape[1]>3100 or not np.isfinite(x).all():raise ValueError("features")
    # Regions not used to choose the earlier V35 threshold.
    starts=[250,480,740,1000,1260];width=120
    if reference.shape[1]<starts[-1]+width or not np.any(target):
        return dict(candidate=False,reason="insufficient_audio_or_silence",windows=[],automaticProjection=False)
    windows=[]
    for start in starts:
        hit=locate(reference[:,start:start+width],target)
        windows.append(dict(reference=start,hit=hit))
    chosen=[w for w in windows if w["hit"] and w["hit"]["score"]>=.975]
    summary=dict(candidate=False,reason="insufficient_coherent_windows",windows=windows,acceptedWindows=len(chosen),automaticProjection=False)
    if len(chosen)<4:return summary
    if len({w["hit"]["shift"] for w in chosen})!=1:
        return dict(summary,reason="key_inconsistent")
    x=np.array([w["reference"]*.1 for w in chosen])
    y=np.array([w["hit"]["start"]*.1 for w in chosen])
    if np.any(np.diff(y)<=0):return dict(summary,reason="order_inconsistent")
    scale,offset=np.polyfit(x,y,1)
    err=float(np.max(np.abs(y-(scale*x+offset))))
    if not .65<=scale<=1.6 or err>1.0:return dict(summary,reason="clock_inconsistent",maxFitResidualSeconds=err)
    return dict(summary,candidate=True,reason="diagnostic_sequence_only",shift=chosen[0]["hit"]["shift"],timeScale=float(scale),offsetSeconds=float(offset),maxFitResidualSeconds=err)
