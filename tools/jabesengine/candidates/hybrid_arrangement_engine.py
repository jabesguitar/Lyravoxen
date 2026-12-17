"""Complementary routing for authorized local audio. Existing algorithms unchanged.
Composition/clock candidates are diagnostic, not lyric timing authorization.
"""
import time
import numpy as np
from scipy.signal import resample_poly
from shared_backing_matcher import prepare
from recording_pair_router import classify
from cover_alignment_engine import CoverCatalogue
RATE=22050
class HybridArrangementEngine:
    def __init__(self,references):
        if not 2<=len(references)<=12:raise ValueError("bounded reference inventory")
        self.raw={k:np.asarray(y,dtype=np.float32) for k,y in references.items()}
        self.prepared={k:prepare(y,RATE) for k,y in self.raw.items()}
        self.cover=None
    def compare(self,target):
        t=time.perf_counter()
        y=np.asarray(target,dtype=np.float32)
        if y.ndim!=1 or not np.isfinite(y).all():raise ValueError("finite mono input")
        if not np.any(y):return dict(candidate=False,route="silence",alignmentCalls=0,automaticProjection=False,seconds=time.perf_counter()-t)
        z=prepare(y,RATE)
        probes={k:classify(x,z) for k,x in self.prepared.items()}
        winners=[k for k,x in probes.items() if x["route"]=="shared_backing_candidate"]
        base=dict(probeMatches={k:x.get("matched",0) for k,x in probes.items()},automaticProjection=False,alignmentCalls=0)
        if len(winners)>1:
            return dict(base,candidate=False,route="ambiguous_shared_backing",seconds=time.perf_counter()-t)
        if len(winners)==1:
            k=winners[0];p=probes[k]
            return dict(base,candidate=True,route="shared_backing",winner=k,offsetCandidateSeconds=p["offsetCandidateSeconds"],seconds=time.perf_counter()-t)
        # Do not initialize expensive feature catalogue until a case requires it.
        if self.cover is None:self.cover=CoverCatalogue(self.raw)
        result=self.cover.compare(y)
        return dict(base,**{k:v for k,v in result.items() if k not in base},alignmentCalls=result["alignmentCalls"],route="cover_alignment",seconds=time.perf_counter()-t)
