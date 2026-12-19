"""V231 isolated synthetic controls; not field accuracy or certification."""
import unittest, numpy as np
from v231_untimed_structural_clock import Binding,draft,OffsetShadow

def chord(*p):
    v=np.zeros(12);v[list(p)]=1;return v
B=Binding("synthetic-composition","target","score","session","rev1")
C=np.array([chord(0,4,7),chord(2,5,9),chord(4,7,11),chord(5,9,0),chord(7,11,2),chord(9,0,4),chord(11,2,5),chord(1,4,8)])
D=[5,4,6,3,5,7,4,6]
T=np.concatenate([np.zeros((7,12)),np.repeat(np.roll(C,3,axis=1),D,axis=0),np.zeros((9,12))])
O=[("verse-1",0),("chorus-1",3),("verse-2",5)]
class Test(unittest.TestCase):
    def test_new_times_no_prior(self):
        r=draft(B,C,O,T)
        self.assertEqual([x["start"] for x in r["lines"]],[1.75,5.5,7.5])
        self.assertFalse(r["projectionAuthority"])
        self.assertTrue(r["requiresReview"])
    def test_clip_edge_is_not_first_line_onset(self):
        r=draft(B,C,O,T[7:])
        self.assertIsNone(r["lines"][0]["start"])
        self.assertEqual([x["start"] for x in r["lines"][1:]],[3.75,5.75])
    def test_no_signal(self):
        self.assertTrue(all(x["start"] is None for x in draft(B,C,O,np.zeros_like(T))["lines"]))
    def test_two_occurrences_ambiguous(self):
        self.assertTrue(all(x["start"] is None for x in draft(B,C,O,np.concatenate([T,T]))["lines"]))
    def test_cut_no_invented_grid(self):
        q=np.delete(T,np.arange(7+sum(D[:3]),7+sum(D[:4])),axis=0)
        self.assertTrue(all(x["start"] is None for x in draft(B,C,O,q)["lines"]))
    def test_wrong_recording_silent(self):
        with self.assertRaises(ValueError):Binding("c","same","same","s","r")
    def test_duplicate_occurrence(self):
        with self.assertRaises(ValueError):draft(B,C,[("a",0),("a",1)],T)
    def test_nan(self):
        q=T.copy();q[0,0]=np.nan
        with self.assertRaises(ValueError):draft(B,C,O,q)
    def test_causal_shadow(self):
        ref=np.random.default_rng(812).uniform(0,1,(64,12))**4
        shadow=OffsetShadow(B,[(0,0),(7,7),(14,14)],ref)
        results=[]
        for i in range(45):
            results.append(shadow.step(B,i,i*.25+1,"playing",ref[i].tolist()))
        accepted=[r["offset"] for r in results if r["offset"] is not None]
        self.assertGreaterEqual(len(accepted),5)
        self.assertTrue(all(abs(x-1)<=.25 for x in accepted))
        self.assertTrue(all(not r["projectionAuthority"] for r in results))
        other=Binding("synthetic-composition","target","score","old-session","rev1")
        self.assertEqual(shadow.step(other,45,12.25,"playing",ref[45].tolist())["reason"],"identity")
        self.assertEqual(shadow.step(B,44,12,"playing",ref[44].tolist())["reason"],"stale")
        self.assertIsNone(shadow.step(B,45,12.25,"paused",ref[45].tolist())["offset"])
        self.assertIsNone(shadow.step(B,46,2,"playing",ref[4].tolist())["offset"])
    def test_no_extrapolation(self):
        ref=np.random.default_rng(41).uniform(0,1,(64,12))**4
        shadow=OffsetShadow(B,[(0,0),(1,1)],ref)
        self.assertTrue(all(shadow.step(B,i,i*.25,"playing",ref[i].tolist())["offset"] is None for i in range(30)))
if __name__=="__main__":unittest.main(verbosity=2)
