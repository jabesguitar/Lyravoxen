"""V320 diagnostic complementary spectral envelope/onset witness.
V317 exact waveform is retained. This is not a new lyric recognizer.
Separate discovery/verification halves, two disjoint frequency bands,
distinct-label margin, unique complete chronological cover. Review only.
"""
import numpy as np
from scipy import signal
from v317_occurrence_review import occurrence_review as previous
RATE=4410
FR=50
N=3*FR
SIZE=2*N
BANDS=((100,350),(350,850),(850,1850))

def features(x):
    y=signal.resample_poly(np.asarray(x,dtype=float),400,441)
    f,_,z=signal.stft(y,fs=4000,nperseg=400,noverlap=320,nfft=512,boundary="zeros",padded=True)
    p=np.abs(z)**2
    n=round(len(x)/RATE*FR)
    out=[]
    for lo,hi in BANDS:
        v=np.log1p(1e5*p[(f>=lo)&(f<hi),:n]).T
        # Changes in each spectral bin, less sensitive to carrier phase.
        d=np.diff(v,axis=0,prepend=v[:1])
        out.append((v,d))
    return out

def scores(t,q):
    if len(q)!=N or len(t)<N:return None
    q=q-q.mean(axis=0)
    norm=np.linalg.norm(q)
    if norm<1e-6:return None
    c=np.r_[np.zeros((1,t.shape[1])),np.cumsum(t,axis=0)]
    p=np.r_[0.,np.cumsum(np.sum(t*t,axis=1))]
    den=np.sqrt(np.maximum(0,p[N:]-p[:-N]-np.sum((c[N:]-c[:-N])**2,axis=1)/N))*norm
    raw=sum(signal.fftconvolve(t[:,i],q[::-1,i],mode="valid") for i in range(t.shape[1]))
    return np.divide(raw,den,out=np.zeros_like(raw),where=den>1e-8)

def occurrence_review(reference,target,starts):
    old=previous(reference,target,starts)
    if old["sections"] or old["reason"] in ("invalid_input","invalid_template","silent_template","ambiguous_cover","search_budget_exceeded"):return old
    q=np.asarray(reference,dtype=float);t=np.asarray(target,dtype=float)
    if len(t)<6*RATE or np.sqrt(np.mean(t*t))<1e-6:return old
    ff,tt=features(q),features(t)
    nt=len(tt[0][0]);hits=[]
    for band,((r,rd),(u,ud)) in enumerate(zip(ff,tt)):
        for half in (0,N):
            other=N-half
            all_scores={}
            for k,s in starts.items():
                i=round(s*FR)
                all_scores[k]=(scores(u,r[i+half:i+half+N]),scores(u,r[i+other:i+other+N]),scores(ud,rd[i+half:i+half+N]),scores(ud,rd[i+other:i+other+N]))
            if any(any(a is None for a in a4) for a4 in all_scores.values()):continue
            for k,(a,b,c,d) in all_scores.items():
                peaks=signal.find_peaks(a,height=.65,distance=FR//2)[0].tolist()
                for edge in (half,nt-SIZE+half):
                    if 0<=edge<len(a) and a[edge]>=.65:peaks.append(edge)
                if len(peaks)>160:continue
                for j in set(peaks):
                    s=j-half;h=s+other
                    if s<0 or s+SIZE>nt or not 0<=h<len(b):continue
                    rival=max((float(np.max(z[0][max(0,j-3):min(len(z[0]),j+4)])) for key,z in all_scores.items() if key!=k),default=-1.)
                    # Both halves support the envelope and spectral changes;
                    # no acceptance from a single strong onset or one band.
                    if b[h]<.65 or c[j]<.30 or d[h]<.30 or a[j]-rival<.10:continue
                    hits.append(dict(section=k,start=s,band=band,discovery=float(a[j]),heldout=float(b[h]),margin=float(a[j]-rival),onset=min(float(c[j]),float(d[h]))))
    valid=[]
    for seed in hits:
        g=[h for h in hits if h["section"]==seed["section"] and abs(h["start"]-seed["start"])<=2]
        if len({h["band"] for h in g})<2:continue
        h=max(g,key=lambda z:min(z["discovery"],z["heldout"]))
        a=h["start"];v=(a,a+SIZE,h)
        if not any(x[2]["section"]==h["section"] and abs(x[0]-a)<=2 for x in valid):valid.append(v)
    for r in old.get("partial_sections",[]):
        a=round(r["start"]*FR)
        if not any(h[2]["section"]==r["section"] and abs(h[0]-a)<=2 for h in valid):
            valid.append((a,a+SIZE,dict(section=r["section"],start=a,discovery=r["discovery"],heldout=r["heldout"],margin=r["margin"],onset=None)))
    paths=[];visits=0;budget=False
    def walk(end,rows):
        nonlocal visits,budget
        visits+=1
        if visits>20000:budget=True;return
        if budget or len(paths)>1 or len(rows)>55:return
        if rows and abs(end-nt)<=12:paths.append(tuple(rows));return
        for h in valid:
            if abs(h[0]-end)<=12 and h[1]>end+FR:walk(h[1],rows+[h])
    walk(0,[])
    if budget or len(paths)>1:return dict(reason="spectral_ambiguous",sections=[],projectionAuthority=False,requiresReview=True)
    if len(paths)!=1:return old
    counts={};rows=[]
    for a,b,h in paths[0]:
        k=h["section"];counts[k]=counts.get(k,0)+1
        rows.append(dict(section=k,start=a/FR,end=b/FR,occurrence=counts[k],discovery=h["discovery"],heldout=h["heldout"],margin=h["margin"],onset=h["onset"],status="spectral_review"))
    return dict(reason="review_only",sections=rows,projectionAuthority=False,requiresReview=True)

def diagnostic(reference,target,starts):
    return {"feature_rate":FR,"bands":BANDS,"note":"no target position passed to recognition"}
