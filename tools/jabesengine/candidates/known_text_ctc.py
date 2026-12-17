"""Constrained CTC evidence for known lines. Does not authorize timing or projection.
Search each line in acoustic logits, never force acceptance. Report order,
per-character confidence and coverage, not text. Blank-relative scores
allow an unknown start, while a minimum per-character gate rejects silence.
"""
import numpy as np
def search(logp,tokens,blank=0,rate=50):
    p=np.asarray(logp,np.float64)
    if p.ndim!=2 or not np.isfinite(p).all() or not 1<=len(tokens)<=200 or p.shape[0]>6000 or any(t==blank or not 0<=t<p.shape[1] for t in tokens):raise ValueError("bounded CTC inputs")
    ext=np.array([blank]+[x for t in tokens for x in (t,blank)])
    n=len(ext);prev=np.full(n,-np.inf);prev[0]=0
    back=np.zeros((len(p),n),np.int8)
    endpoints=np.full(len(p),-np.inf)
    skip=(ext!=blank)&(ext!=np.r_[blank,blank,ext[:-2]])
    # Token evidence relative to the most probable symbol in each frame.
    # Penalize errors but allow the unknown lead-in and trailing music.
    emission=p[:,ext]-p.max(axis=1,keepdims=True)
    for i in range(len(p)):
        stay=prev
        one=np.r_[-np.inf,prev[:-1]]
        two=np.where(skip,np.r_[-np.inf,-np.inf,prev[:-2]],-np.inf)
        options=np.stack([stay,one,two])
        choice=options.argmax(axis=0)
        curr=options.max(axis=0)+emission[i]
        curr[0]=0
        back[i]=choice
        endpoints[i]=curr[-2]
        prev=curr
    end=int(endpoints.argmax());score=float(endpoints[end])
    if not np.isfinite(score):return None
    state=n-2;i=end;path=[]
    while i>=0 and state>0:
        path.append((i,state));state-=int(back[i,state]);i-=1
    if state!=0:return None
    groups={j:[] for j in range(1,n,2)}
    for i,j in path:
        if j%2:groups[j].append(float(np.exp(p[i,ext[j]])))
    if any(not v for v in groups.values()):return None
    confidence=np.array([max(v) for v in groups.values()])
    start=min(i for i,j in path if j%2)
    duration=(end-start+1)/rate
    # Frozen, deliberately conservative evidence gates; not a clinical or universal confidence.
    coverage=float(np.mean(confidence>=.5))
    geometric=float(np.exp(np.log(np.maximum(confidence,1e-12)).mean()))
    accepted=bool(1<=duration<=18 and coverage>=.85 and geometric>=.55 and score/len(tokens)>=-1.5)
    return dict(start=start/rate,end=(end+1)/rate,coverage=coverage,geometricConfidence=geometric,relativeScorePerToken=score/len(tokens),candidate=accepted)
def evaluate(logp,lines):
    rows=[search(logp,t) for t in lines];prefix=0;last=-1
    for x in rows:
        if not x or not x["candidate"] or x["start"]<last:break
        prefix+=1;last=x["end"]
    return dict(rows=rows,proposed=sum(bool(x and x["candidate"]) for x in rows),orderedPrefix=prefix,automaticProjection=False)
def self_test():
    # Fabricated posteriors exercise CTC repeat, unknown offset, and negative.
    ids=np.zeros(250,dtype=int)
    for i,t in zip((60,80,100,120),(1,1,2,3)):ids[i:i+8]=t
    probs=np.full((len(ids),5),.0025);probs[np.arange(len(ids)),ids]=.99
    log=np.log(probs)
    r=search(log,[1,1,2,3])
    assert r and r["candidate"] and r["start"]==1.2
    neg=np.log(np.tile([.99,.0025,.0025,.0025,.0025],(250,1)))
    assert not search(neg,[1,1,2,3])["candidate"]
    z=evaluate(log,[[1,1,2,3],[1,1,2,3]])
    assert z["orderedPrefix"]==1 and not z["automaticProjection"]
    print("V50_CTC_CONSTRAINT_UNIT 3/3 PASS")
if __name__=="__main__":self_test()
