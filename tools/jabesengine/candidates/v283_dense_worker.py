"""Anchored dense evidence, no standalone projection or invented waveform confidence."""
import numpy as np
from v203_tonal_clock_alignment import extract,SR
from v279_dense_clock import path_map,proposals
from v211_tonal_shadow_worker import pcm
from private_pair_batch import lines

def anchors_from_base(root,p,rows):
    a,b=p["reference"],p["target"]
    x,y=pcm(root,a),pcm(root,b)
    _,ref=lines(root,a,len(x)/SR)
    pairs=[]
    for r in rows:
        if r["status"]!="review" or min(r["discovery"],r["heldout"])<.32 or r["margin"]<.08:continue
        s=ref[r["line_id"]][0];t=r["start"]
        if not 0<s<len(x)/SR-.04 or not 0<t<len(y)/SR-.04:continue
        if pairs and (s-pairs[-1][0]<2 or t-pairs[-1][1]<2):continue
        pairs.append((s,t))
    return pairs

def prediction(x,y,ref,keys,anchors):
    if len(anchors)<2:return {}
    a,b=extract(x),extract(y)
    if a is None or b is None:return {}
    a,b=a[0],b[0]
    flux=lambda z:np.maximum(0,np.diff(z,axis=1,prepend=z[:,:1]))
    maps=[path_map(a,b,anchors),path_map(a,b,anchors,(flux(a),flux(b)))]
    out={}
    for k in keys:
        s,e=ref[k]
        if not any(u<=s for u,_ in anchors) or not any(u>=e for u,_ in anchors):continue
        row=dict(line=1,start=s,end=e)
        hits=[proposals(m,[row]) for m in maps]
        if not all(hits):continue
        p,q=[h[0] for h in hits]
        if max(abs(p[n]-q[n]) for n in ("target_start","target_end"))>.10:continue
        out[s]=q["target_start"];out[e]=q["target_end"]
    return out
