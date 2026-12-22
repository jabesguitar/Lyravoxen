"""Optional second pass for an isolated WPF review. No time labels or trusted cues."""
import numpy as np
from ctc390 import align

def opportunities(rows):
    # Three preceding intervals must agree, allowing one subdivision.
    for i in range(4,len(rows)-1):
        prev,now,after=rows[i-1:i+2]
        a,b,c=np.diff([r['start'] for r in rows[i-4:i]])
        unit=(b+c)*.5
        if not (1<=unit<=8 and abs(b-c)<.10*unit and min(abs(a-unit),abs(2*a-unit))<.10*unit):continue
        if after['start']-now['end']<2*unit or now['start']-prev['start']<1.25*unit:continue
        if now['support']>=.25 or prev['support']<.1:continue
        yield i,prev['start']+unit,min(.35,.10*unit)

def reconsider(p,blank,v,lines,rows):
    out=list(rows)
    for i,centre,width in opportunities(rows):
        a=int(np.ceil((centre-width)/.02));b=int(np.floor((centre+width)/.02))
        # Require direct non-blank phonetic observations. A regular grid alone is rejected.
        letters=sorted({j for c,j in v.items() if c.isalpha()})
        if not letters or a<0 or b>=len(p):continue
        post=np.exp(p[a:b+1,letters])
        if (post.max(axis=1)>.1).sum()<2 or not np.isfinite(post).all():continue
        # Both ordinary and unbounded paths must agree on the local onset.
        proposals=[]
        for bounded in (True,False):
            try:r=align(p,blank,v,lines,bounded=bounded,onset_bands={i:(a,b)})
            except ValueError:break
            proposals.append(r)
        if len(proposals)!=2:continue
        first,second=proposals
        new=first[i]
        print('PATH435',i,'contrast',round(new['support'],3),'stability',round(abs(new['start']-second[i]['start']),3),
              'priorShift',round(first[i-1]['start']-rows[i-1]['start'],3))
        if abs(new['start']-second[i]['start'])>.20 or new['support']<.10:continue
        if not .35<=new['end']-new['start']<=18:continue
        before=out[i-1]
        if before['end']>new['start']:
            # An overlapping terminal phoneme must be independently re-aligned, never clipped.
            alt=first[i-1]
            if abs(alt['start']-before['start'])>.2 or alt['end']<=before['start'] or alt['end']>new['start']:continue
            if alt['support']<.10:continue
            out[i-1]=dict(alt,start=before['start'])
        out[i]=new
    if any(a['end']>b['start'] for a,b in zip(out,out[1:])):raise ValueError('overlap')
    return out
