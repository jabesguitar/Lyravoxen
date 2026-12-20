"""Evidence-led section decoder; no fixed verse/chorus grammar.
Templates are supplied as observed musical signatures, not inferred from label names.
Strict abstention for unknown interior sections and competing distinct arrangements.
Research-only; never produces lyric cues or projection authority.
"""
import numpy as np
from v231_untimed_structural_clock import Binding,features

def spans(template,target,minimum,maximum):
    """For every start, compute admissible duration and chord support."""
    k,n=len(template),len(target)
    p=np.pad(np.cumsum(template@target.T,axis=1),((0,0),(1,0)))
    L=k*maximum
    starts=np.arange(n+1)
    dp=np.full((n+1,L+1),-np.inf);dp[:,0]=0.
    for j in range(k):
        nxt=np.full_like(dp,-np.inf)
        for d in range(minimum,maximum+1):
            for end in range(j*minimum+d,(j+1)*maximum+1):
                a=end-d
                valid=starts+end<=n
                st=starts[valid]
                q=(p[j,st+end]-p[j,st+a])/d
                z=dp[valid,a]+q
                z[q<.88]=-np.inf
                nxt[valid,end]=np.maximum(nxt[valid,end],z)
        dp=nxt
    return dp/k

def decode(binding,templates,target,minimum=2,maximum=9):
    if not isinstance(binding,Binding):raise ValueError("binding")
    if not 2<=minimum<=maximum<=16 or not 1<=len(templates)<=32:raise ValueError("limits")
    if any(not isinstance(k,str) or not k for k in templates):raise ValueError("template IDs")
    ts={k:features(v,16) for k,v in templates.items()}
    if any(len(v)<3 or np.any(np.linalg.norm(v,axis=1)<.99) for v in ts.values()):raise ValueError("template")
    raw=features(target,1320)
    active=np.flatnonzero(np.linalg.norm(raw,axis=1)>.1)
    def out(reason,rows=(),score=None):
        return dict(reason=reason,sections=list(rows),score=score,requiresReview=True,projectionAuthority=False)
    if not len(active):return out("no_signal")
    lo,hi=int(active[0]),int(active[-1]+1)
    t=raw[lo:hi];n=len(t)
    # No skipping inside musical body. An unknown or missing section is not guessed.
    ranked=[]
    for shift in range(12):
        # Top two distinct section orders per boundary; collapse duplicate dwell paths.
        dp=[{} for _ in range(n+1)];dp[0][()]=(0.,())
        maps={k:spans(np.roll(v,shift,axis=1),t,minimum,maximum) for k,v in ts.items()}
        for start in range(n):
            if not dp[start]:continue
            for k,m in maps.items():
                for dur in np.flatnonzero(m[start]>=.93):
                    end=start+int(dur)
                    if end>n or end<=start:continue
                    for seq,(score,rows) in tuple(dp[start].items()):
                        if len(seq)>=40:continue
                        order=seq+(k,)
                        val=score+float(m[start,dur])*int(dur)
                        prior=dp[end].get(order)
                        if prior is None or val>prior[0]:
                            dp[end][order]=(val,rows+((k,start+lo,end+lo),))
                        if len(dp[end])>2:
                            worst=min(dp[end],key=lambda s:dp[end][s][0])
                            del dp[end][worst]
        for seq,(score,rows) in dp[n].items():
            ranked.append((score/n,seq,shift,rows))
    if not ranked:return out("unexplained_structure")
    ranked.sort(reverse=True)
    score,seq,shift,rows=ranked[0]
    # A distinct order or global key is a competing explanation; reject close rivals.
    rivals=[v for v,s,k,_ in ranked[1:] if s!=seq or k!=shift]
    if rivals and score-max(rivals)<.025:return out("ambiguous_structure")
    counts={};result=[]
    for k,a,b in rows:
        counts[k]=counts.get(k,0)+1
        result.append(dict(section=k,occurrence=counts[k],start_frame=a,end_frame=b,status="structural_review"))
    return out("review_only",result,float(score))
