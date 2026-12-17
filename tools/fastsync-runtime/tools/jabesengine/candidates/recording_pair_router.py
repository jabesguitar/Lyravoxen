"""Conservative early arrangement routing for authorized local PCM.
This is a reusable inference adapter, not permission to project lyrics.
"""
import math,time
import numpy as np
from shared_backing_matcher import SharedBackingMatcher
RATE=4410
WINDOW_SECONDS=6
PROBE_COUNT=8

def classify(reference,target,clock=time.perf_counter):
    start=clock()
    reference=np.asarray(reference,dtype=np.float64)
    target=np.asarray(target,dtype=np.float64)
    if reference.ndim!=1 or target.ndim!=1 or not np.isfinite(reference).all() or not np.isfinite(target).all():
        raise ValueError("finite mono prepared audio required")
    if min(len(reference),len(target))<RATE*54 or max(len(reference),len(target))>RATE*600:
        return dict(route="insufficient_audio",anchors=[],automatic_projection=False,elapsedSeconds=clock()-start)
    matcher=SharedBackingMatcher(target)
    rows=[]
    # Fixed disjoint 6s probes; no target times or lyric truth enter discovery.
    for i in range(1,PROBE_COUNT+1):
        a=i*WINDOW_SECONDS
        m=matcher.match(reference,float(a))
        rows.append(dict(sourceStart=a,match=m,readySeconds=clock()-start))
    hits=[r["match"] for r in rows if r["match"] is not None]
    offsets=[m["playbackStart"]-m["referenceStart"] for m in hits]
    median=float(np.median(offsets)) if offsets else None
    agreement=sum(abs(v-median)<=.025 for v in offsets) if offsets else 0
    # Must have strong coverage AND agreement; one early match cannot
    # qualify a recording. Conflicts and edits remain a separate route.
    coherent=agreement>=6 and len(hits)>=6 and agreement==len(hits)
    ordered=all(a["playbackEnd"]<=b["playbackStart"]+.025 for a,b in zip(hits,hits[1:]))
    exact=coherent and ordered
    return dict(route="shared_backing_candidate" if exact else "arrangement_alignment_required",
                anchors=rows,matched=len(hits),agreement=agreement,
                offsetCandidateSeconds=median if exact else None,
                firstAnchorReadySeconds=next((r["readySeconds"] for r in rows if r["match"] is not None),None),
                elapsedSeconds=clock()-start,automatic_projection=False,
                independentlyValidatedLyrics=False)
