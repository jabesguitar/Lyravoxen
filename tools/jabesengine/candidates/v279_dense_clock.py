"""V279 research-only dense transfer of existing donor timings.
No audio acquisition, player, storage or projection authority. Caller supplies verified media.
"""
import numpy as np
from synctoolbox.dtw.mrmsdtw import sync_via_mrmsdtw, sync_via_mrmsdtw_with_anchors

FR=50

def checked_features(a):
    a=np.asarray(a,dtype=float)
    if a.ndim!=2 or a.shape[0]!=12 or not 100<=a.shape[1]<=330*FR+1 or not np.isfinite(a).all():
        raise ValueError("finite bounded chroma")
    if np.any(a<0): raise ValueError("nonnegative chroma")
    return a/np.maximum(np.linalg.norm(a,axis=0,keepdims=True),1e-8)

def path_map(a,b,anchors=(),onsets=None):
    a,b=checked_features(a),checked_features(b)
    pairs=[tuple(map(float,p)) for p in anchors]
    prev=(0.,0.)
    for p in pairs+[((a.shape[1]-1)/FR,(b.shape[1]-1)/FR)]:
        if not all(np.isfinite(p)) or not all(x>y for x,y in zip(p,prev)):
            raise ValueError("nonmonotone or out-of-bounds anchor")
        if p[0]>(a.shape[1]-1)/FR or p[1]>(b.shape[1]-1)/FR:
            raise ValueError("anchor bounds")
        prev=p
    kw=dict(f_chroma1=a,f_chroma2=b,input_feature_rate=FR,verbose=False)
    if onsets is not None:
        x,y=map(np.asarray,onsets)
        if x.ndim!=2 or y.ndim!=2 or x.shape[0]!=y.shape[0] or x.shape[1]!=a.shape[1] or y.shape[1]!=b.shape[1] or not np.isfinite(x).all() or not np.isfinite(y).all():
            raise ValueError("onset shape")
        kw.update(f_onset1=x,f_onset2=y,alpha=.7)
    wp=np.asarray(sync_via_mrmsdtw_with_anchors(anchor_pairs=list(pairs),**kw) if pairs else sync_via_mrmsdtw(**kw))
    if wp.ndim!=2 or wp.shape[0]!=2 or not wp.shape[1] or not np.isfinite(wp).all() or not np.array_equal(wp,np.rint(wp)):
        raise ValueError("invalid path")
    i,j=wp.astype(np.int64)
    if min(i)<0 or min(j)<0 or max(i)>=a.shape[1] or max(j)>=b.shape[1] or np.any(np.diff(i)<0) or np.any(np.diff(j)<0):
        raise ValueError("path bounds or order")
    if any(not np.any((abs(i-x*FR)<=1.01)&(abs(j-y*FR)<=1.01)) for x,y in pairs):
        raise ValueError("mandatory anchor missed")
    sim=np.sum(a[:,i]*b[:,j],axis=0)
    uniq,first,count=np.unique(i,return_index=True,return_counts=True)
    target=np.array([np.median(j[k:k+n]) for k,n in zip(first,count)])
    support=np.array([np.median(sim[k:k+n]) for k,n in zip(first,count)])
    # Preserve exact waypoint time in the map only when the observed path passed it.
    for x,y in pairs:
        ix=int(round(x*FR))
        pos=np.searchsorted(uniq,ix)
        if pos<len(uniq) and uniq[pos]==ix:
            target[pos]=y*FR
    if np.any(np.diff(target)<-1e-9): raise ValueError("anchor conflicts with path")
    q=[float(np.median(z)) for z in np.array_split(sim,4)]
    ok=float(np.median(sim))>=.85 and min(q)>=.70
    return dict(reference=uniq/FR,target=target/FR,support=support,score=float(np.median(sim)),quarters=q,accepted=ok)

def proposals(mapping,rows,locked=()):
    """Rows carry genuine donor occurrence intervals, never invented text or timings."""
    locked=list(locked)
    if len({r["line"] for r in locked})!=len(locked): raise ValueError("duplicate locked ID")
    result={r["line"]:dict(r) for r in locked}
    ref,tgt,sup=(mapping[k] for k in ("reference","target","support"))
    if not mapping["accepted"]: return sorted(result.values(),key=lambda x:x["line"])
    for row in sorted(rows,key=lambda x:x["line"]):
        k=row["line"];s,e=float(row["start"]),float(row["end"])
        if k in result or not ref[0]<=s<e<=ref[-1]: continue
        # Do not bridge regions with insufficient local support.
        local=(ref>=s-.2)&(ref<=e+.2)
        if not local.any() or np.quantile(sup[local],.2)<.70: continue
        a,b=np.interp([s,e],ref,tgt)
        if not 0<=a<b or not .6<=(b-a)/(e-s)<=1.6: continue
        if any((j<k and x["target_end"]>a+.05) or (j>k and x["target_start"]<b-.05) for j,x in result.items()):continue
        result[k]=dict(line=k,target_start=float(a),target_end=float(b),tier="dense_review",projection_authority=False)
    return sorted(result.values(),key=lambda x:x["line"])
