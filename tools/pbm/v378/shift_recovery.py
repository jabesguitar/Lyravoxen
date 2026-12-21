"""Extend only blind spots with verified six-second shifts, never interpolate."""
import json
from pathlib import Path
import numpy as np
from fractions import Fraction
from scipy.signal import resample_poly
from transfer import witnessed_interval


def extend(x,matcher,proofs,spans):
    if len(proofs)<6:return []
    groups={}
    for lo,hi,q,d,h in proofs:
        groups.setdefault(q,[]).append((lo,hi,d))
    targets=[(s,e) for s,e in spans if not witnessed_interval(s,e,proofs)]
    extra=[]
    for q,rows in groups.items():
        if len(rows)<6:continue
        ratio=Fraction(q).limit_denominator(24000)
        z=resample_poly(x,ratio.numerator,ratio.denominator)
        shift=float(np.median([d for _,_,d in rows]))
        seen=set()
        for s,e in targets:
            # Try centre then both endpoints. Refuse jumps and duplicated evidence.
            for center in ((s+e)/2,s,e):
                for adjust in (0,-1,1,-2,2):
                    a=round((center*q-3+adjust)*4410)
                    if a in seen or a<0 or a+6*4410>len(z):continue
                    seen.add(a)
                    lo=a/4410/q
                    hi=(a/4410+6)/q
                    if hi<=s or lo>=e:continue
                    if lo<rows[0][0]-6.01 or hi>rows[-1][1]+6.01:continue
                    h=matcher.match(z,a/4410)
                    if not h:continue
                    delta=h["playbackStart"]-a/4410
                    if abs(delta-shift)>.002:continue
                    if any(abs(t*q+delta-(t*other+off))>.002
                           for l,r,other,off,_ in proofs+extra if min(r,hi)>max(l,lo)
                           for t in (max(l,lo),min(r,hi))):continue
                    extra.append((lo,hi,q,delta,h))
    return extra


def recover(s,e,proofs,extra):
    prior=witnessed_interval(s,e,proofs)
    if prior:return prior
    return witnessed_interval(s,e,proofs+extra)

