"""V363 scale normalization candidate, no target timestamps or projection.
Duration suggests bounded ratios, independent acoustic windows must confirm them.
Never overwrite an existing review proposal; explicit authorized pair only.
"""
import math, fractions, copy
import numpy as np
from scipy.signal import resample_poly
from shared_backing_matcher import SharedBackingMatcher,prepare
from private_pair_batch import lines
from v211_tonal_shadow_worker import pcm
from v360_adaptive_worker import review as baseline

def recover(x,y,intervals):
    sr=22050
    ratio=len(y)/len(x)
    if not .82<=ratio<=1.22 or abs(ratio-1)<.025:return {},{"reason":"scale_not_eligible"}
    choices=sorted(set(fractions.Fraction(n,d) for d in range(2,33) for n in range(1,40) if .82<=n/d<=1.22 and abs(n/d-ratio)<=.008),key=lambda q:(abs(float(q)-ratio),q.denominator))[:5]
    target=prepare(y,sr)
    m=SharedBackingMatcher(target)
    winners=[]
    for q in choices:
        z=prepare(resample_poly(x,q.numerator,q.denominator),sr)
        dur=len(z)/4410
        if dur<36:continue
        # Five disjoint six-second windows spread across full recording.
        points=np.linspace(3,dur-9,5)
        if min(np.diff(points))<6:continue
        hits=[m.match(z,float(s)) for s in points]
        if any(h is None for h in hits):continue
        offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
        if max(offsets)-min(offsets)>.025:continue
        winners.append((q,z,float(np.median(offsets)),hits))
    if len(winners)!=1:return {},{"reason":"scale_unconfirmed_or_ambiguous","candidates":len(choices),"winners":len(winners)}
    q,z,offset,hits=winners[0];dur=len(z)/4410;cache={}
    def witness(t):
        start=max(0,min(t-3,dur-6.01))
        key=round(start*4410)/4410
        if key not in cache:cache[key]=m.match(z,key)
        h=cache[key]
        if h is None or not h["referenceStart"]-.001<=t<=h["referenceEnd"]+.001:return None
        local=h["playbackStart"]-h["referenceStart"]
        if abs(local-offset)>.025:return None
        return t+local,h
    out={}
    for k,(s,e) in intervals.items():
        a,b=witness(s*float(q)),witness(e*float(q))
        if not a or not b or not 0<=a[0]<b[0]<=len(y)/sr:continue
        hh=[a[1],b[1],*hits]
        out[k]=dict(line_id=k,status="review",start=a[0],end=b[0],display_at=max(0,a[0]-1),discovery=min(h["discovery"] for h in hh),heldout=min(h["heldout"] for h in hh),margin=min(h["margin"] for h in hh),method="scale_normalized_waveform_review",agreement_seconds=max(abs(a[0]-(s*float(q)+offset)),abs(b[0]-(e*float(q)+offset))))
    return out,{"reason":"review_only","ratio":float(q),"anchors":len(hits),"candidates":len(choices),"proposed":len(out)}
def review(root,p):
    r=baseline(root,p)
    # Preserve every original proposal; run only when no prior candidate succeeded.
    if r["proposed"]!=0:
        r["v363"]={"reason":"prior_proposals_preserved"};return r
    a,b=p["reference"],p["target"]
    x,y=pcm(root,a),pcm(root,b)
    _,intervals=lines(root,a,len(x)/22050)
    out,diag=recover(x,y,intervals)
    rows=copy.deepcopy(r["rows"]);prev=-1
    for i,v in enumerate(rows):
        if v["status"]=="unresolved" and v["line_id"] in out:
            candidate=out[v["line_id"]]
            if candidate["start"]>prev:rows[i]=candidate;prev=candidate["start"]
    r["rows"]=rows;r["proposed"]=sum(v["status"]=="review" for v in rows)
    r["v363"]=diag
    assert r["automatic_projection"] is False and r["target_truth_used"] is False
    return r
