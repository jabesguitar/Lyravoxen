"""Experimental recurrence witness. Input: two nonnegative feature channels.
No lyric timings, no projection authority. Coordinates are frame indices.
"""
import numpy as np


def recurrence(features, source_start, length, candidates, *, exclusion=2,
               floor=.90, margin=.05):
    """Return unique non-overlapping occurrence or abstain.

    Both channels must agree on both disjoint halves. Features must represent
    the same recording and clock; no transposition or stretch is inferred.
    Search exhaustively over the supplied, bounded candidate starts.
    """
    if (type(source_start) is not int or type(length) is not int or
        type(exclusion) is not int or source_start < 0 or length < 8 or
        exclusion < 0 or not 0 < floor <= 1 or not 0 < margin < 1):
        return None
    if len(features) != 2 or len(candidates) > 4096 or length > 4096:
        return None
    a, b = (np.asarray(x, dtype=np.float64) for x in features)
    if (a.ndim != 2 or b.ndim != 2 or a.shape[1] != b.shape[1] or
        min(a.shape[0], b.shape[0]) < 2 or source_start+length > a.shape[1]):
        return None
    if any(type(s) is not int for s in candidates):
        return None
    def normalized(x):
        if not np.isfinite(x).all() or (x < 0).any() or (x > 1e12).any():
            return None
        norm = np.linalg.norm(x, axis=0)
        if (norm < 1e-8).any():
            return None
        return x/norm
    refs = [normalized(x[:, source_start:source_start+length]) for x in (a,b)]
    if any(x is None for x in refs):
        return None
    # Constant features cannot identify an occurrence.
    if any(np.mean(np.var(x, axis=1)) < 1e-4 for x in refs):
        return None
    hits = []
    for s in sorted(set(candidates)):
        if s < 0 or s+length > a.shape[1]:
            continue
        if not (s+length+exclusion <= source_start or source_start+length+exclusion <= s):
            continue
        scores = []
        for x, r in zip((a,b),refs):
            t = normalized(x[:, s:s+length])
            if t is None:
                break
            sim = np.sum(r*t, axis=0)
            scores.extend((float(np.mean(sim[:length//2])), float(np.mean(sim[length//2:]))))
        if len(scores) == 4:
            hits.append((s,min(scores)))
    if not hits:
        return None
    best = max(hits,key=lambda h:h[1])
    if best[1] < floor:
        return None
    # Adjacent frame starts can describe the same occurrence, but a competing
    # start more than one frame away makes the temporal proposal ambiguous.
    if any(abs(s-best[0])>1 and best[1]-v <= margin for s,v in hits):
        return None
    return {'source_start':source_start,'target_start':best[0], 'length':length,
            'score':best[1], 'projection_authority':False}
