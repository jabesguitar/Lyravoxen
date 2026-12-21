"""Exercise the merge gate in isolation. No DSP evidence or product approval."""
import unittest
from unittest.mock import patch
import numpy as np
import importlib.util
from pathlib import Path
import sys
from types import ModuleType

# Only external workers are mocked. Load the exact candidate source.
stubs = {}
for name,attr in (("phase_selective","review"),("scale_specialist","review"),
                  ("private_pair_batch","lines"),("v211_tonal_shadow_worker","pcm"),
                  ("shared_backing_matcher","prepare")):
    stubs[name]=ModuleType(name)
    setattr(stubs[name],attr,None)
path=Path(__file__).resolve().parents[1]/"v365"/"consensus_worker.py"
spec=importlib.util.spec_from_file_location("candidate",path)
engine=importlib.util.module_from_spec(spec)
with patch.dict(sys.modules,stubs):
    spec.loader.exec_module(engine)


class MergeGate(unittest.TestCase):
    def test_prior_proposal_guard(self):
        spans = {str(i):(i+.1,i+.8) for i in range(20)}
        pair = dict(reference=dict(duration_seconds=21),target=dict(duration_seconds=21))
        def row(i):
            s,e = spans[str(i)]
            return dict(line_id=str(i),status="review",start=s+.2,end=e+.2)
        for label in ("consistent","start_drift","end_drift","edge","two_missing",
                      "unresolved","metadata","nonmonotone","approved","neighbour"):
            with self.subTest(label=label):
                k = 0 if label=="edge" else 9
                prior = row(k)
                if label=="start_drift": prior["start"] += 2/engine.SR
                if label=="end_drift": prior["end"] -= 2/engine.SR
                if label=="unresolved": prior = dict(line_id=str(k),status="unresolved")
                rows = [dict(line_id=str(i),status="unresolved") for i in range(20)]
                rows[k] = prior
                rows[11] = dict(line_id="11",status="conflict")
                if label=="metadata": rows[11]["operator"]=True
                if label=="approved": rows[11]=dict(row(11),status="approved")
                candidate = {str(i):row(i) for i in range(20) if i!=k}
                if label=="two_missing": candidate.pop("12")
                if label=="nonmonotone": candidate["10"]["start"]=0.
                if label=="neighbour": candidate["10"]["end"]+=.003
                result = dict(rows=rows,requires_review=True,automatic_projection=False,target_truth_used=False)
                with patch.object(engine,"phase_review",return_value=result), \
                     patch.object(engine,"pcm",return_value=np.zeros(21*22050)), \
                     patch.object(engine,"lines",return_value=(None,spans)), \
                     patch.object(engine,"prepare",return_value=None), \
                     patch.object(engine,"consensus",return_value=(candidate,{})):
                    out = engine.review(None,pair)
                self.assertIs(out["rows"][k],prior)
                self.assertEqual(out["rows"][11]["status"]=="review",label=="consistent")
                if label!="consistent": self.assertIs(out["rows"][11],rows[11])
                self.assertFalse(out["automatic_projection"])


if __name__=="__main__":
    unittest.main()
