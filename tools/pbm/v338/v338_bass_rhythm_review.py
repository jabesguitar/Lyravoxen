"""V338: selective bass/transient specialist adapted from V336.
For missing lyric cards only, requires existing waveform-confirmed bracketing
anchors AND independently measured disjoint-half acoustic evidence. Review only.
Does not segment a song into six-second lyric cards or authorize projection.
"""
import math,time
import numpy as np
from scipy.signal import fftconvolve
from v211_tonal_shadow_worker import pcm
from private_pair_batch import lines
SR=22050; HOP=441; DT=HOP/SR; CORE=280; HALF=140
MIN_SCORE=.32; MIN_MARGIN=.15
def features(x):
    import librosa
    a=np.abs(librosa.stft(x,n_fft=4096,hop_length=HOP))
    f=librosa.fft_frequencies(sr=SR,n_fft=4096)
    bins=55*2**(np.arange(37)/12)
    bass=np.array([np.sqrt(np.sum(a[(f>=l/2**(1/24))&(f<l*2**(1/24))]**2,axis=0)) for l in bins])
    bass=np.log1p(bass);bass/=np.maximum(np.linalg.norm(bass,axis=0,keepdims=True),1e-8)
    bands=[40,100,200,400,800,1600,3200,6400,10000]
    energy=np.array([np.log1p(np.sum(a[(f>=l)&(f<h)],axis=0)) for l,h in zip(bands[:-1],bands[1:])])
    flux=np.maximum(0,np.diff(energy,axis=1,prepend=energy[:,:1]))
    return [np.ascontiguousarray(bass.T,dtype=np.float64),np.ascontiguousarray(flux.T,dtype=np.float64)]
def scores(q,t):
    # Algebraically equivalent centered, normalized sliding-window dot
    # product to V332/V336; no materialized all-window tensor.
    n=len(q);a=q-q.mean(axis=0)
    qnorm=np.linalg.norm(a)
    if qnorm<=1e-8:return np.zeros(len(t)-n+1)
    c=np.vstack((np.zeros((1,t.shape[1])),np.cumsum(t,axis=0)))
    c2=np.r_[0.,np.cumsum(np.sum(t*t,axis=1))]
    sums=c[n:]-c[:-n]
    var=np.maximum(0.,c2[n:]-c2[:-n]-np.sum(sums*sums,axis=1)/n)
    den=qnorm*np.sqrt(var)
    dot=fftconvolve(t,a[::-1],mode="valid",axes=0).sum(axis=1)
    return np.clip(np.divide(dot,den,out=np.zeros_like(dot),where=den>1e-8),-1,1)
def witness(q,t):
    if any(len(a)!=CORE for a in q) or any(len(b)<CORE+30 for b in t):return None
    views=[]
    for a,b in zip(q,t):
        n=len(b)-CORE+1
        views.append((scores(a[:HALF],b)[:n],scores(a[HALF:],b)[HALF:HALF+n]))
    d=np.minimum(views[0][0],views[1][0])
    h=np.minimum(views[0][1],views[1][1])
    if not np.isfinite(d).all() or not np.isfinite(h).all():return None
    i=int(np.argmax(d))
    # Discovery ranks the candidate before held-out data is inspected.
    rival=d[np.abs(np.arange(len(d))-i)>15]
    if not len(rival):return None
    margin=float(d[i]-max(rival))
    if min(d[i],h[i])<MIN_SCORE or margin<MIN_MARGIN:return None
    return dict(index=i,discovery=float(d[i]),heldout=float(h[i]),margin=margin,
                views=[float(z[i]) for pair in views for z in pair])
def recover(x,y,ref,rows,original):
    # Original baseline rows are the only anchor witnesses, never new results.
    anchors=[(ref[r["line_id"]][0],r["start"]) for r in original
             if r["status"]=="review" and r["line_id"] in ref
             and min(r["discovery"],r["heldout"])>=.32 and r["margin"]>=.08]
    pending=[r for r in rows if r["status"]=="unresolved"]
    if not pending or len(pending)>12 or len(anchors)<2:return {},0
    todo=[]
    for r in pending:
        k=r["line_id"];s,e=ref[k]
        left=next(((a,b) for a,b in reversed(anchors) if a<s),None)
        right=next(((a,b) for a,b in anchors if a>e),None)
        if left is None or right is None or max(s-left[0],right[0]-e)>18:continue
        offsets=[b-a for a,b in (left,right)]
        if abs(offsets[0]-offsets[1])>.20 or e-s>5.0:continue
        j=max(10,min(round((s+e-CORE*DT)/2/DT),int(len(x)/HOP)-CORE-10))
        if j<10 or s<j*DT+.10 or e>(j+CORE)*DT-.10:continue
        todo.append((k,s,e,j,left,right,offsets))
    if not todo:return {},0
    rf,tf=features(x),features(y);out={};cache={}
    for k,s,e,j,left,right,offsets in todo:
        if j not in cache:cache[j]=witness([z[j:j+CORE] for z in rf],tf)
        hit=cache[j]
        if hit is None:continue
        offset=(hit["index"]-j)*DT
        if max(abs(offset-v) for v in offsets)>.12:continue
        u,v=s+offset,e+offset
        if not (0<=u<v<=len(y)/SR and left[1]<u<v<right[1]):continue
        out[k]=dict(line_id=k,status="review",start=u,end=v,display_at=max(0,u-1),
                    discovery=hit["discovery"],heldout=hit["heldout"],margin=hit["margin"],
                    method="v338_bass_rhythm_bracketed",witness_views=hit["views"])
    return out,len(todo)
def augment(root,p,base,original):
    t0=time.perf_counter();pending=[r for r in base["rows"] if r["status"]=="unresolved"]
    audit=dict(version="V338",invoked=False,recovered=0,eligible=0,projectionAuthority=False)
    if not pending:
        audit["reason"]="baseline_complete";base["v338"]=audit;return base
    if len(pending)>12 or len(original)<2:
        audit["reason"]="bounded_or_no_anchors";base["v338"]=audit;return base
    try:
        audit["invoked"]=True
        x,y=pcm(root,p["reference"]),pcm(root,p["target"])
        _,ref=lines(root,p["reference"],len(x)/SR)
        extra,n=recover(x,y,ref,base["rows"],original);audit["eligible"]=n
        rows=base["rows"]
        for i,r in enumerate(rows):
            if r["status"]!="unresolved" or r["line_id"] not in extra:continue
            v=extra[r["line_id"]]
            prev=next((z["start"] for z in reversed(rows[:i]) if z["status"]=="review"),-1)
            after=next((z["start"] for z in rows[i+1:] if z["status"]=="review"),float("inf"))
            if prev<v["start"]<after:rows[i]=v;audit["recovered"]+=1
        base["proposed"]=sum(r["status"]=="review" for r in rows)
        audit["reason"]="review_proposals" if audit["recovered"] else "abstained"
    except (ValueError,OSError,ImportError,RuntimeError,KeyError,IndexError,ArithmeticError) as e:
        audit["reason"]="specialist_unavailable:"+type(e).__name__
    audit["seconds"]=time.perf_counter()-t0;base["v338"]=audit
    return base
