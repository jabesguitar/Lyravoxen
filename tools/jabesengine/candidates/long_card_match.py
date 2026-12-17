"""Long-card extension for shared-backing matching.
Every part of the card must be covered by six-second discovery/holdout
windows with mutually consistent offsets. No extrapolation across edits.
"""
import math
def match_card(m,reference,start,end):
    duration=len(reference)/m.rate
    if not all(math.isfinite(v) for v in (start,end)) or not 0<=start<end<=duration+.001 or duration<6:
        return None
    first=min(start,duration-6)
    last=min(max(first,end-6),duration-6)
    # Stride <= 3 seconds ensures overlapping holdouts throughout a card.
    # Cap work per card; long or ambiguous sections stay unresolved.
    if end-start>60:return None
    count=max(1,math.ceil((last-first)/3))
    starts=[first] if last==first else [first+(last-first)*i/count for i in range(count+1)]
    hits=[]
    for s in starts:
        hit=m.match(reference,s)
        if hit is None:return None
        hits.append(hit)
    offsets=[h["playbackStart"]-h["referenceStart"] for h in hits]
    if max(offsets)-min(offsets)>2/m.rate:return None
    # Each discovered window covers six seconds; take the first verified offset.
    offset=offsets[0]
    u=start+offset;v=end+offset
    if not 0<=u<v<=len(m.target)/m.rate:return None
    return dict(start=u,end=v,discovery=min(h["discovery"] for h in hits),
                heldout=min(h["heldout"] for h in hits),margin=min(h["margin"] for h in hits),
                windows=len(hits))
