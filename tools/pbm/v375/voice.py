"""First-stanza ablation. Only counts leave the temporary CI workspace."""
import hashlib,json,sys,time
from pathlib import Path
import numpy as np
from faster_whisper import WhisperModel
from huggingface_hub import snapshot_download
from scipy.signal import resample_poly
from v120_review import (identify,fit_clock,decode,align,mask,onset,attention,
                         candidates,first_stanza)
from pt_clock import load


def repair(model,voice,music,lines,old):
    # Only fill gaps. Require corroboration across distinct text contexts
    # and three independently rendered views per context.
    entrance=onset(voice,music)
    residual=mask(voice,music)
    out=dict(old)
    stats={}
    if not old:return out,{"no_baseline":1}
    def reject(key):
        stats[key]=stats.get(key,0)+1
    for i in range(len(lines)):
        if i in old:continue
        prior=max([k for k in old if k<i],default=None)
        following=min([k for k in old if k>i],default=None)
        votes=[]
        contexts=set()
        for n in (3,4,5,6):
            lo=max(0,min(i-1,len(lines)-n))
            hi=min(len(lines),lo+n)
            if (lo,hi) in contexts:continue
            contexts.add((lo,hi))
            if lo==0:left=entrance
            elif lo in old:left=old[lo][0]
            else:continue
            start=max(2,int(left)-3)
            if start+30>len(voice)/16000:continue
            group=lines[lo:hi]
            j=i-lo
            views=[attention(model,z,group,start-k) for k,z in enumerate((voice,voice,residual))]
            raw=np.array([p[0] for p in views])
            rev=np.array([p[1] for p in views])
            if not np.isfinite(raw).all() or not np.isfinite(rev).all():continue
            if np.mean(raw[:,:,2]-rev[:,:,2])<.04:reject("order");continue
            starts,ends,prob=raw[:,j,:].T
            a,b=float(np.median(starts)),float(np.median(ends))
            if i==0:
                if not np.any(abs(starts-entrance)<=.35):reject("onset");continue
                a=entrance
            elif np.ptp(starts)>.35 or a<=start+.15:reject("start");continue
            if b>=start+27.9 or np.ptp(ends)>.35 or not .45<=b-a<=12:reject("end");continue
            control=attention(model,music,group,start)[0][j]
            if np.median(prob)<.15 or np.median(prob)-control[2]<.08:reject("backing");continue
            if np.median(prob-rev[:,j,2])<-.05:reject("reverse");continue
            if (prior is not None and old[prior][1]>a) or (following is not None and b>old[following][0]):
                reject("overlap");continue
            votes.append((a,b))
        if len(votes)>=2 and np.max(np.ptp(votes,axis=0))<=.25:
            a,b=map(float,np.median(votes,axis=0))
            if all((k<i and end<=a) or (k>i and start>=b) for k,(start,end) in out.items()):
                out[i]=(a,b)
        else:reject("insufficient_consensus")
    return out,stats


