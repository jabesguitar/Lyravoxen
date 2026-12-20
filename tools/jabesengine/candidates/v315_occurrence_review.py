"""Occurrence-aware extension of V98 shared backing, review only.
Use the existing FFT score engine, not the harmonic decoder. The matching
contract covers six-second templates of the SAME accompaniment. No claim
about unrelated arrangements, tempo changes, lyrics or projection authority.
"""
import numpy as np
from scipy.signal import find_peaks
from shared_backing_matcher import SharedBackingMatcher

def occurrence_review(reference, target, starts):
    def out(reason, rows=()):
        return dict(reason=reason,sections=list(rows),projectionAuthority=False,requiresReview=True)
    q=np.asarray(reference,dtype=np.float64);t=np.asarray(target,dtype=np.float64)
    rate=SharedBackingMatcher.rate;n=3*rate;size=2*n
    if (q.ndim!=1 or t.ndim!=1 or not np.isfinite(q).all() or not np.isfinite(t).all()
            or not size<=len(q)<=600*rate or not size<=len(t)<=330*rate or not 1<=len(starts)<=16):
        return out("invalid_input")
    if any(not isinstance(k,str) or not k or not np.isfinite(s) or s<0 or round(s*rate)+size>len(q)
           for k,s in starts.items()):return out("invalid_template")
    matcher=SharedBackingMatcher(t)
    scores={}
    for label,s in starts.items():
        a=round(s*rate)
        z=matcher.scores(q[a:a+n])
        if z is not None:scores[label]=z
    if len(scores)!=len(starts):return out("silent_template")
    def sim(a,b):
        den=np.linalg.norm(a)*np.linalg.norm(b)
        return float(a@b/den) if den>1e-8 else 0.
    hits=[]
    # Different occurrences of the same label are permitted. Compete against
    # distinct labels at this location, not against the same label elsewhere.
    for label,z in scores.items():
        a=round(starts[label]*rate)
        peaks=find_peaks(z,height=.32,distance=rate//2)[0].tolist()
        for edge in (0,len(z)-1):
            if z[edge]>=.32 and (edge==0 and z[edge]>=z[1] or edge!=0 and z[edge]>=z[-2]):
                peaks.append(edge)
        if len(peaks)>160:return out("dense_ambiguity")
        for j in peaks:
            if j+size>len(t):continue
            verify=sim(q[a+n:a+size],t[j+n:j+size])
            support=sum(sim(q[a+n+k:a+n+k+rate],t[j+n+k:j+n+k+rate])>=.32
                        for k in range(0,n,rate))
            if verify<.32 or support<2:continue
            rival=max((float(np.max(v[max(0,j-rate//8):min(len(v),j+rate//8+1)]))
                      for other,v in scores.items() if other!=label),default=-1.)
            margin=float(z[j])-rival
            if margin<.08:continue
            hits.append((j,j+size,label,float(z[j]),verify,margin))
    if not hits:return out("no_verified_occurrences")
    # Exact chronological cover with bounded endpoint discrepancy. A gap is
    # unknown evidence, never a license to invent a label. Distinct paths veto.
    tol=round(.25*rate);hits.sort()
    paths=[]
    def walk(end,rows):
        if len(paths)>1 or len(rows)>55:return
        if rows and abs(end-len(t))<=tol:
            paths.append(tuple(rows));return
        for h in hits:
            if abs(h[0]-end)<=tol and h[1]>end+rate:
                walk(h[1],rows+[h])
    # Only allow a path if each occurrence is separated by verified audio.
    # Reject ambiguous complete arrangements rather than choosing a lucky path.
    walk(0,[])
    if len(paths)!=1:return out("ambiguous_cover" if paths else "unexplained_structure")
    counts={};rows=[]
    for a,b,k,d,h,m in paths[0]:
        counts[k]=counts.get(k,0)+1
        rows.append(dict(section=k,occurrence=counts[k],start=a/rate,end=b/rate,
                         discovery=d,heldout=h,margin=m,status="shared_backing_review"))
    return out("review_only",rows)
