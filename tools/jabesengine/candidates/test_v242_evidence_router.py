import itertools,unittest,json
from v242_evidence_router import *
B=Binding("target","session","revision")
def e(kind,state,b=B,qualified=True,full=True,coverage=1):
    return Evidence(b,kind,state,"original laboratory observation",qualified,full,coverage)
def r(*obs):return decision(B,obs)
class Proof(unittest.TestCase):
    def test_exact_profile(self):
        x=r(e("profile","approved_exact"),e("lyrics","verified"));self.assertEqual(x["route"],Route.REUSE);self.assertFalse(x["projection_authority"])
    def test_profile_text_not_verified(self):
        self.assertNotEqual(r(e("profile","approved_exact"))["route"],Route.REUSE)
    def test_visual_first(self):
        x=r(e("visual","dynamic"),e("voice","backing"));self.assertEqual(x["route"],Route.VISUAL);self.assertNotIn("phonetic",x["agents"])
    def test_static_not_timing(self):
        self.assertEqual(r(e("visual","static"))["route"],Route.PROBE)
    def test_backing(self):
        self.assertEqual(r(e("voice","backing"))["route"],Route.PHONETIC)
    def test_lead(self):
        self.assertEqual(r(e("voice","lead"))["route"],Route.PHONETIC)
    def test_known_lyrics_only(self):
        x=r(e("lyrics","verified"));self.assertEqual(x["text_action"],"reuse_verified_text");self.assertTrue(x["requires_temporal_validation"])
    def test_pure_melody(self):
        self.assertEqual(r(e("visual","absent"),e("voice","absent"),e("melody","recognizable"))["route"],Route.MELODY)
    def test_pure_instrumental(self):
        self.assertEqual(r(e("visual","absent"),e("voice","absent"))["route"],Route.INSTRUMENTAL)
    def test_unknown_not_absence(self):
        self.assertEqual(r(e("voice","absent"))["route"],Route.PROBE)
    def test_partial_scan(self):
        x=r(e("visual","absent",coverage=.5),e("voice","absent"));self.assertEqual(x["route"],Route.PROBE);self.assertIn("absence_not_proven",x["diagnostics"])
    def test_stale(self):
        x=r(e("visual","dynamic",b=Binding("target","old","revision")));self.assertEqual(x["route"],Route.PROBE)
    def test_wrong_lyric(self):
        self.assertEqual(r(e("profile","approved_exact"),e("lyrics","wrong"),e("visual","dynamic"))["route"],Route.REVIEW_IDENTITY)
    def test_conflicting_agents(self):
        self.assertEqual(r(e("voice","lead"),e("voice","absent"))["route"],Route.REVIEW_IDENTITY)
    def test_unqualified(self):
        self.assertEqual(r(e("visual","dynamic",qualified=False))["route"],Route.PROBE)
    def test_no_full_scan(self):
        self.assertEqual(r(e("visual","absent",full=False),e("voice","absent"))["route"],Route.PROBE)
    def test_all_state_combinations(self):
        count=0;heavy=0
        for values in itertools.product(*[(None,*sorted(STATES[k])) for k in STATES]):
            obs=[e(k,v) for k,v in zip(STATES,values) if v is not None];x=decision(B,obs)
            self.assertFalse(x["projection_authority"])
            if x["heavy_instrumental"]:
                self.assertIn(x["signals"]["visual"],("static","absent"));self.assertEqual(x["signals"]["voice"],"absent");heavy+=1
            if x["route"]==Route.REUSE:self.assertEqual(x["signals"]["lyrics"],"verified")
            if x["signals"]["lyrics"]=="verified":self.assertEqual(x["text_action"],"reuse_verified_text")
            count+=1
        print("V242_MATRIX "+json.dumps(dict(combinations=count,heavy=heavy,authority_grants=0)))
        self.assertEqual(count,960)
if __name__=="__main__":unittest.main(verbosity=2)
