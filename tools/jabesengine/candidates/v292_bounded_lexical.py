"""Review-only, occurrence-bounded lexical witness; never emits target times."""
import math
import re
import unicodedata
from rapidfuzz.fuzz import ratio


def clean(s):
    return re.sub('[^a-z0-9]', '', unicodedata.normalize('NFKD', s.lower()).encode('ascii', 'ignore').decode())


def sound(s):
    for old, new in [('lh','li'),('nh','ni'),('qu','c'),('ch','x'),('ss','s'),('rr','r'),('h',''),('z','s'),('y','i')]:
        s = s.replace(old, new)
    return s


def select(words, line, lo, hi):
    """Keep V284 lexical floor .85; abstain on distinct near-tied spans."""
    if not all(math.isfinite(t) for t in (lo, hi)) or lo < 0 or hi <= lo or hi-lo > 30 or len(words) > 512:
        return None
    target = clean(line)
    if not target:
        return None
    obs = []
    last = -1.0
    for w, s, e, *_ in words:
        if not all(math.isfinite(t) for t in (s, e)) or not 0 <= s <= e or s < last:
            return None
        last = s
        if clean(w):
            obs.append((clean(w), s, e))
    hits = []
    ph = sound(target)
    for j, (_, start, _) in enumerate(obs):
        if start < lo-.15 or start > hi+.15:
            continue
        value = ''
        end = start
        for w, s, e in obs[j:j+16]:
            if e < end or s-end > 1.5:
                break
            end = e
            value += w
            if end > hi+.15 or len(value) > 1.55*len(target) or end-start > 10:
                break
            if len(value) < .55*len(target) or end-start < .45:
                continue
            raw = ratio(value, target)/100
            score = .75*raw+.25*ratio(sound(value), ph)/100
            if raw >= .55 and score >= .85:
                hits.append((start, end, score))
    if not hits:
        return None
    best = max(hits, key=lambda h: h[2])
    if any(best[2]-h[2] <= .05 and max(abs(best[0]-h[0]), abs(best[1]-h[1])) > .35 for h in hits):
        return None
    return (best[0], best[1], round(best[2], 4))
