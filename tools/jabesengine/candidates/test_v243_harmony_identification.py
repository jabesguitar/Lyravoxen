import unittest,numpy as np
from v243_harmony_identification import *
def progression(roots,dwell=5):
    v=[]
    for r in roots:
        x=np.zeros((2,12));x[0,[(r+k)%12 for k in (0,4,7)]]=1;x[1,r]=1
        v.extend([x.copy()]*dwell)
    return np.asarray(v)
A=progression([0,5,7,0,9,2,7,4,5,1,7,0])
B=progression([0,5,7,0,4,9,2,7,5,4,2,0])
class Test(unittest.TestCase):
    def test_shifted_fragment(self):
        q=np.roll(A[5:55],3,axis=2);r=rank(q,[Candidate("A","a",A),Candidate("B","b",B)])
        self.assertEqual(r["composition_candidate"],"A");self.assertFalse(r["projection_authority"])
    def test_identical_harmony_refuses(self):
        r=rank(A,[Candidate("A","a",A),Candidate("B","b",A.copy())]);self.assertIsNone(r["composition_candidate"])
    def test_duplicate_versions_not_votes(self):
        r=rank(A,[Candidate("A","a",A),Candidate("A","other",A),Candidate("B","b",A)])
        self.assertIsNone(r["composition_candidate"])
    def test_one_chord(self):
        q=np.repeat(A[:1],60,axis=0);self.assertEqual(rank(q,[Candidate("A","a",A),Candidate("B","b",B)])["reason"],"insufficient_harmonic_information")
    def test_silence(self):
        self.assertIsNone(rank(A*0,[Candidate("A","a",A),Candidate("B","b",B)])["composition_candidate"])
    def test_invalid_features(self):
        q=A.copy();q[0,0,0]=np.nan
        with self.assertRaises(ValueError):rank(q,[Candidate("A","a",A),Candidate("B","b",B)])
if __name__=="__main__":unittest.main(verbosity=2)
