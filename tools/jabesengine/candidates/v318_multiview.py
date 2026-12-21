"""V318: preserve V317; search two disjoint halves and fixed disjoint bands.
No gate relaxation: 0.32 discovery+verification, 0.08 local rival,
two of three held-out seconds. Band-only evidence needs two independent
frequency bands agreeing in time. Never project or infer a lyric.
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

def occurrence_review(reference,target,starts):
    old=previous(reference,target,starts)
    if old["sections"] or old["reason"] in ("invalid_input","invalid_template","silent_template","ambiguous_cover","search_budget_exceeded"):
        return old
    q=np.asarray(reference,dtype=float);t=np.asarray(target,dtype=float)
    if len(t)<SIZE:return old
    candidates=[]
    for view,r,u in views(q,t):
        matcher=SharedBackingMatcher(u)
        for half in (0,N):
            other=N-half
            scores={}
            for k,s in starts.items():
                i=round(s*RATE)+half
                z=matcher.scores(r[i:i+N])
                if z is not None:scores[k]=z
            if len(scores)!=len(starts):continue
            for k,z in scores.items():
                i=round(starts[k]*RATE)
                peaks=find_peaks(z,height=.32,distance=RATE//2)[0].tolist()
                for edge in (half,len(t)-SIZE+half):
                    if 0<=edge<len(z) and z[edge]>=.32:peaks.append(edge)
                if len(peaks)>160:continue
                for j in set(peaks):
                    a=j-half
                    if a<0 or a+SIZE>len(t):continue
                    v=similarity(r[i+other:i+other+N],u[a+other:a+other+N])
                    support=sum(similarity(r[i+other+d:i+other+d+RATE],u[a+other+d:a+other+d+RATE])>=.32 for d in range(0,N,RATE))
                    rival=max((float(np.max(f[max(0,j-RATE//8):min(len(f),j+RATE//8+1)])) for h,f in scores.items() if h!=k),default=-1.)
                    margin=float(z[j])-rival
                    if v>=.32 and support>=2 and margin>=.08:
                        candidates.append(dict(section=k,start=a,view=view,half=half//N,discovery=float(z[j]),heldout=v,margin=margin))
    # Merge duplicate evidence for a single label and occurrence. Distinct
    # frequency bands must support the same alignment within 20 ms.
    tol=round(.02*RATE);hits=[]
    for h in sorted(candidates,key=lambda x:(x["section"],x["start"])):
        same=next((c for c in hits if c[0]["section"]==h["section"] and abs(c[0]["start"]-h["start"])<=tol),None)
        if same is None:hits.append([h])
        else:same.append(h)
    valid=[]
    for g in hits:
        bands={h["view"] for h in g}
        if "broad" not in bands and len(bands)<2:continue
        h=max(g,key=lambda h:min(h["discovery"],h["heldout"]))
        valid.append((h["start"],h["start"]+SIZE,h,sorted(bands)))
    # Preserve earlier verified partials as independent evidence, but not
    # if competing full arrangements exist. Deduplicate same labels.
    for r in old.get("partial_sections",[]):
        a=round(r["start"]*RATE)
        if not any(h[2]["section"]==r["section"] and abs(h[0]-a)<=tol for h in valid):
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
        return dict(reason="multiview_ambiguous",sections=[],projectionAuthority=False,requiresReview=True)
    if len(paths)!=1:return old
    counts={};rows=[]
    for a,b,h,band in paths[0]:
        k=h["section"];counts[k]=counts.get(k,0)+1
        rows.append(dict(section=k,start=a/RATE,end=b/RATE,occurrence=counts[k],discovery=h["discovery"],heldout=h["heldout"],margin=h["margin"],views=band,status="multiview_backing_review"))
    return dict(reason="review_only",sections=rows,projectionAuthority=False,requiresReview=True)

def diagnostic(reference,target,starts):
    # Harness only: score the known positions, never supply them to decoder.
    ans=[]
    for view,r,u in views(reference,target):
        for k,s in starts.items():
            i=round(s*RATE)
            if len(u)<SIZE:continue
            vals=[similarity(r[i+j*RATE:i+(j+1)*RATE],u[j*RATE:(j+1)*RATE]) for j in range(6)]
            ans.append(dict(view=view,section=k,first=similarity(r[i:i+N],u[:N]),second=similarity(r[i+N:i+SIZE],u[N:SIZE]),per_second=vals))
    return ans
