"""Bounded speed-linked shared-recording transfer.
Qualifies discrete speed changes that also shift pitch. Not arbitrary
time-stretch, cover recognition, or independent transposition.
No target annotations or automatic projection.
"""
from fractions import Fraction
import math
import numpy as np
from scipy.signal import resample_poly
from shared_backing_matcher import SharedBackingMatcher
from long_card_match import match_card

class SpeedLinkedMatcher:
    rates=(.90,.95,1.,1.05,1.10)
    def __init__(self,reference,target):
        ref=np.asarray(reference,dtype=np.float64)
        if not 6*4410<=len(ref)<=540*4410 or not np.isfinite(ref).all():
            raise ValueError("bounded reference required")
        self.target=SharedBackingMatcher(target)
        self.references={}
        for rate in self.rates:
            ratio=Fraction(str(rate))
            self.references[rate]=ref if rate==1 else resample_poly(ref,ratio.numerator,ratio.denominator)
    def match(self,start,end):
        if not math.isfinite(start) or not math.isfinite(end) or not 0<=start<end or end-start>50:
            return None
        hits=[]
        for rate,ref in self.references.items():
            hit=match_card(self.target,ref,start*rate,end*rate)
            if hit is None:continue
            # Conservative extra gates for multi-hypothesis discovery.
            if min(hit["discovery"],hit["heldout"])<.55 or hit["margin"]<.10:
                continue
            hits.append(dict(hit,scale=rate,offset=hit["start"]-start*rate))
        # Do not pick a convenient winner when multiple time mappings survive.
        if len(hits)!=1:return None
        return hits[0]
