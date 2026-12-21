"""V319: reuse V278 bounded local lag, with separate discovery and held-out seconds.
Three independent two-second blocks, each requiring .32/.32 and distinct-label margin .08.
A block needs broad evidence or two disjoint bands. All three blocks must agree within 35ms.
No interpolation, no expected target position, no projection authority. Preserve V317 first.
"""
import numpy as np
from scipy.signal import find_peaks,butter,sosfilt
from shared_backing_matcher import SharedBackingMatcher
from v317_occurrence_review import occurrence_review as previous
RATE=SharedBackingMatcher.rate
N=3*RATE
SIZE=2*N
BANDS=((100,350),(350,850),(850,1850))

def similarity(a,b):
    den=np.linalg.norm(a)*np.linalg.norm(b)
    return float(a@b/den) if den>1e-8 else 0.

def views(q,t):
    yield "broad",q,t
    for lo,hi in BANDS:
        sos=butter(3,[lo,hi],fs=RATE,btype="bandpass",output="sos")
        yield f"{lo}-{hi}",sosfilt(sos,q),sosfilt(sos,t)


from scipy.signal import fftconvolve
ONE=RATE
MAX_LAG=round(.035*RATE)
def one_scores(u,r):
    if len(r)!=ONE or len(u)<ONE or np.linalg.norm(r)<1e-8:return None
    p=np.r_[0.,np.cumsum(u*u)]
    den=np.sqrt(np.maximum(0,p[ONE:]-p[:-ONE]))*np.linalg.norm(r)
    z=fftconvolve(u,r[::-1],mode="valid")
    return np.divide(z,den,out=np.zeros_like(z),where=den>1e-8)

def local_candidates(q,t,starts):
    hits=[]
    for view,r,u in views(q,t):
        for block in range(3):
            off=2*block*ONE
            for half in (0,ONE):
                pos=off+half; other=off+ONE-half
                scores={k:one_scores(u,r[round(s*RATE)+pos:round(s*RATE)+pos+ONE]) for k,s in starts.items()}
                if any(z is None for z in scores.values()):continue
                for k,z in scores.items():
                    i=round(starts[k]*RATE)
                    peaks=find_peaks(z,height=.32,distance=RATE//4)[0].tolist()
                    for edge in (pos,len(u)-SIZE+pos):
                        if 0<=edge<len(z) and z[edge]>=.32:peaks.append(edge)
                    if len(peaks)>200:continue
                    for j in set(peaks):
                        a=j-pos
                        if a < -MAX_LAG or a+SIZE>len(u)+MAX_LAG:continue
                        if a+other<0 or a+other+ONE>len(u):continue
                        v=similarity(r[i+other:i+other+ONE],u[a+other:a+other+ONE])
                        rival=max((float(np.max(f[max(0,j-RATE//8):min(len(f),j+RATE//8+1)])) for h,f in scores.items() if h!=k),default=-1.)
                        margin=float(z[j])-rival
                        if v>=.32 and margin>=.08:
                            hits.append(dict(section=k,start=a,block=block,view=view,discovery=float(z[j]),heldout=v,margin=margin))
    return hits

def occurrence_review(reference,target,starts):
    old=previous(reference,target,starts)
    if old["sections"] or old["reason"] in ("invalid_input","invalid_template","silent_template","ambiguous_cover","search_budget_exceeded"):
        return old
    q=np.asarray(reference,dtype=float);t=np.asarray(target,dtype=float)
    if len(t)<SIZE:return old
    hits=local_candidates(q,t,starts)
    valid=[]
    # Combine acoustic witnesses at a common offset, not an inferred structural position.
    for k in starts:
        local=sorted([h for h in hits if h["section"]==k],key=lambda h:h["start"])
        for seed in local:
            g=[h for h in local if abs(h["start"]-seed["start"])<=MAX_LAG]
            blocks=[]
            for block in range(3):
                b=[h for h in g if h["block"]==block]
                broad=[h for h in b if h["view"]=="broad"]
                if broad:
                    blocks.append(max(broad,key=lambda h:min(h["discovery"],h["heldout"])))
                else:
                    pairs=[(x,y) for x in b for y in b if x["view"]!=y["view"] and abs(x["start"]-y["start"])<=round(.02*RATE)]
                    if not pairs:break
                    x,y=max(pairs,key=lambda p:min(p[0]["discovery"],p[0]["heldout"],p[1]["discovery"],p[1]["heldout"]))
                    blocks.append(dict(section=k,start=round((x["start"]+y["start"])/2),view=x["view"]+"+"+y["view"],discovery=min(x["discovery"],y["discovery"]),heldout=min(x["heldout"],y["heldout"]),margin=min(x["margin"],y["margin"])))
            if len(blocks)!=3 or max(h["start"] for h in blocks)-min(h["start"] for h in blocks)>MAX_LAG:continue
            a=max(0,min(len(t)-SIZE,round(float(np.median([h["start"] for h in blocks])))))
            h=dict(section=k,start=a,discovery=min(x["discovery"] for x in blocks),heldout=min(x["heldout"] for x in blocks),margin=min(x["margin"] for x in blocks))
            v=(a,a+SIZE,h,[f'{i}:{x["view"]}' for i,x in enumerate(blocks)])
            match=next((i for i,x in enumerate(valid) if x[2]["section"]==k and abs(x[0]-a)<=MAX_LAG),None)
            if match is None:valid.append(v)
            elif min(h["discovery"],h["heldout"])>min(valid[match][2]["discovery"],valid[match][2]["heldout"]):valid[match]=v
    # Preserve independently verified partials; collapse nearby duplicates.
    for r in old.get("partial_sections",[]):
        a=round(r["start"]*RATE)
        if not any(h[2]["section"]==r["section"] and abs(h[0]-a)<=MAX_LAG for h in valid):
            valid.append((a,a+SIZE,dict(section=r["section"],start=a,discovery=r["discovery"],heldout=r["heldout"],margin=r["margin"]),["v317"]))
    valid.sort(key=lambda x:x[0])
    paths=[];visits=0;budget=False
    cover_tol=round(.25*RATE)
    def walk(end,rows):
        nonlocal visits,budget
        visits+=1
        if visits>20000:budget=True;return
        if budget or len(paths)>1 or len(rows)>55:return
        if rows and abs(end-len(t))<=cover_tol:
            paths.append(tuple(rows));return
        for h in valid:
            if abs(h[0]-end)<=cover_tol and h[1]>end+RATE:walk(h[1],rows+[h])
    walk(0,[])
    if budget or len(paths)>1:
        return dict(reason="local_ambiguous",sections=[],projectionAuthority=False,requiresReview=True)
    if len(paths)!=1:return old
    counts={};rows=[]
    for a,b,h,band in paths[0]:
        k=h["section"];counts[k]=counts.get(k,0)+1
        rows.append(dict(section=k,start=a/RATE,end=b/RATE,occurrence=counts[k],discovery=h["discovery"],heldout=h["heldout"],margin=h["margin"],views=band,status="local_verified_backing_review"))
    return dict(reason="review_only",sections=rows,projectionAuthority=False,requiresReview=True)


def diagnostic(reference,target,starts):
    h=local_candidates(np.asarray(reference,dtype=float),np.asarray(target,dtype=float),starts)
    return [dict(block=b,views={v:sorted([x for x in h if x["block"]==b and x["view"]==v],key=lambda x:min(x["discovery"],x["heldout"]),reverse=True)[:3] for v in ["broad","100-350","350-850","850-1850"]}) for b in range(3)]
