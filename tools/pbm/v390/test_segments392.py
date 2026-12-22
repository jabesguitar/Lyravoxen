import unittest
import numpy as np
from segments392 import transfer_review

class Segments(unittest.TestCase):
    def setUp(self):
        self.x=np.random.default_rng(392).integers(-8000,8000,60*16000,dtype=np.int16)
        self.rows=[dict(start=t,end=t+2) for t in (1,18,29,33,48,56)]
    def apply(self,y):
        r=transfer_review(self.rows,self.x,y)
        self.assertFalse(r['projection_authority'])
        return [p['start'] for p in r['phrases']]
    def test_insert(self):
        x=self.x
        self.assertEqual(self.apply(np.r_[x[:480000],np.zeros(32000,np.int16),x[480000:]]),[1,18,35,50,58])
    def test_cut(self):
        self.assertEqual(self.apply(np.r_[self.x[:480000],self.x[576000:]]),[1,18,42,50])
    def test_reordered(self):self.assertEqual(self.apply(np.roll(self.x,480000)),[])
    def test_reversed(self):self.assertEqual(self.apply(self.x[::-1]),[])
    def test_ambiguous(self):self.assertEqual(self.apply(np.tile(self.x,2)),[])
    def test_polarity(self):self.assertEqual(self.apply(-self.x),[1,18,29,33,48,56])
    def test_corrupt_middle(self):
        x=self.x.copy()
        x[24*16000:36*16000]=0
        self.assertEqual(self.apply(x),[1,18,48,56])
if __name__=='__main__':unittest.main()
