"""Bounded arrangement hypotheses for existing V231 structural evidence.
Only observed/caller-authorized section candidates; no automatic projection.
No new media acquisition or lyric persistence.
"""
import numpy as np
from v231_untimed_structural_clock import Binding,features,path,draft

def choose(binding,sections,orders,target,minimum=2,maximum=16):
    if not isinstance(binding,Binding):raise ValueError("binding")
    if type(minimum)!=int or type(maximum)!=int or not 2<=minimum<=maximum<=32:raise ValueError("dwell")
    if not 1<=len(sections)<=16 or not 1<=len(orders)<=64:raise ValueError("inventory")
    if any(not isinstance(k,str) or not k for k in sections):raise ValueError("section id")
    prepared={k:features(v,64) for k,v in sections.items()}
    if any(len(v)<2 or np.any(np.linalg.norm(v,axis=1)<.99) for v in prepared.values()):raise ValueError("section chords")
    t=features(target,1320)
    orders=list(dict.fromkeys(tuple(o) for o in orders))
    if any(not 1<=len(o)<=20 or any(k not in prepared for k in o) for o in orders):raise ValueError("order")
    ranked=[]
    for order in orders:
        c=np.concatenate([prepared[k] for k in order])
        if not 4<=len(c)<=64:continue
        for shift in range(12):
            sim=np.roll(c,shift,axis=1)@t.T
            match=path(sim,minimum,maximum)
            if match is None:continue
            raw,bounds=match
            # All frames of the observed musical body must be explained. Intro/coda
            # allowance is bounded; shorter subpaths cannot win solely by mean score.
            coverage=(bounds[-1]-bounds[0])/len(t)
            if coverage<.80 or raw/len(c)<.93:continue
            ranked.append((raw/len(c)-.5*(1-coverage),order,shift,bounds))
    def out(reason,order=None,rows=()):
        return dict(reason=reason,order=order,occurrences=list(rows),requiresReview=True,projectionAuthority=False)
    if not ranked:return out("no_supported_arrangement")
    ranked.sort(reverse=True)
    score,order,shift,bounds=ranked[0]
    if len(ranked)>1 and score-ranked[1][0]<.025:return out("ambiguous_arrangement")
    chords=np.concatenate([prepared[k] for k in order])
    starts=np.cumsum([0]+[len(prepared[k]) for k in order[:-1]])
    counts={};occ=[]
    for k,i in zip(order,starts):
        counts[k]=counts.get(k,0)+1
        occ.append((f"{k}:{counts[k]}",int(i)))
    # Reuse V231's separate per-occurrence ambiguity veto. Do not mint times
    # simply because the sequence hypothesis wins.
    review=draft(binding,chords,occ,t,minimum,maximum)
    if review["reason"]!="candidate":return out("structural_guard")
    return out("review_only",list(order),review["lines"])
