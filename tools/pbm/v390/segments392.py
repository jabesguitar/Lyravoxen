"""Research-only local transfer across edits. Input PCM must already be authorized.
Returns evidence for review only. Never infer a time inside an unsupported span.
"""
import numpy as np
from scipy.signal import resample_poly
from shared_backing_matcher import prepare
from v98_verified_backing import VerifiedBackingMatcher

def pcm(x):
    if x.dtype!=np.int16 or x.ndim!=1 or not 18*16000<=len(x)<=600*16000:
        raise ValueError('expected bounded mono PCM16 at 16 kHz')
    return prepare(resample_poly(x.astype(float)/32768,441,320),22050)

def regions(source,target):
    x,y=pcm(source),pcm(target)
    matcher=VerifiedBackingMatcher(y)
    sr=matcher.rate
    groups=[]
    for start in range(0,len(x)//sr-5,6):
        hit=matcher.match(x,start)
        if not hit:continue
        a=start*sr
        b=round(sr*hit['playbackStart'])
        # Also reject partially changed discovery/verification windows.
        u=x[a:a+6*sr].reshape(6,sr)
        v=y[b:b+6*sr].reshape(6,sr)
        support=hit.get('polarity',1)*(u*v).sum(1)
        norm=np.linalg.norm(u,axis=1)*np.linalg.norm(v,axis=1)
        if np.any(norm<1e-8) or np.min(support/norm)<.32:continue
        offset=b-a
        if not groups or groups[-1][-1][0]+6!=start or abs(offset-groups[-1][0][1])>sr*.02:
            groups.append([])
        groups[-1].append((start,offset))
    stable=[]
    for group in groups:
        if len(group)<3:continue
        lo,hi=group[0][0],group[-1][0]+6
        delta=float(np.median([off for _,off in group])/sr)
        if stable and stable[-1]['end']+stable[-1]['offset']>lo+delta+.02:
            return []
        # Exclude boundaries where a cut may only partially cover a second.
        stable.append(dict(start=lo+.5,end=hi-.5,offset=delta,anchors=len(group)))
    return stable

def transfer_review(rows,source,target):
    spans=regions(source,target)
    phrases=[]
    last=0
    for i,row in enumerate(rows):
        a,b=row['start'],row['end']
        if not last<=a<b<=len(source)/16000:raise ValueError('order')
        last=b
        matches=[r for r in spans if r['start']<=a and b<=r['end']]
        if len(matches)!=1:continue
        delta=matches[0]['offset']
        if not 0<=a+delta<b+delta<=len(target)/16000:continue
        if phrases and a+delta<phrases[-1]['end']:raise ValueError('crossed target')
        phrases.append(dict(index=i,start=a+delta,end=b+delta))
    return dict(regions=spans,phrases=phrases,projection_authority=False)
