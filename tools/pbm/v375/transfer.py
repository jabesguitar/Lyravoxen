def witnessed_interval(start,end,proofs):
    """Map only if verified spans cover the entire phrase, with no offset jump."""
    if not 0 <= start < end:
        return None
    cursor=start
    first=last=None
    used=[]
    for lo,hi,slope,delta,hit in sorted(proofs,key=lambda p:p[0]):
        if hi<=cursor:continue
        if lo>cursor+.002 or not .9995<=slope<=1.0005:
            return None
        if first is None:
            if lo>start:return None
            first=start*slope+delta
        elif abs(cursor*slope+delta-last)>.002:
            return None
        cursor=min(hi,end)
        last=cursor*slope+delta
        used.append(hit)
        if cursor>=end:
            if abs((last-first)-(end-start))>.025:return None
            return first,last,{k:min(float(h[k]) for h in used) for k in ("discovery","heldout","margin")}
    return None
