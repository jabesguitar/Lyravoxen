import unittest
import numpy as np
from repeat392 import choose,structure,recurrence

class Repeat(unittest.TestCase):
    def test_first_gate(self):
        self.assertFalse(structure(['a']*12))
        self.assertFalse(structure([str(i) for i in range(16)]))
        self.assertTrue(structure(['sol','terra','lua','um','dois','tres']*2))
    def test_no_signal(self):
        self.assertIsNone(recurrence(np.zeros(320000,np.int16)))
    def test_noise(self):
        self.assertIsNone(recurrence(np.random.default_rng(389).integers(-2000,2000,640000,dtype=np.int16)))
    def setUp(self):
        self.z=np.ones((2000,1))
        self.rows=[dict(start=t,end=t+.7) for t in (3,6,9,23,27,29)]
        self.alt=self.rows.copy()
        self.alt[4]=dict(start=26,end=26.7)
    def select(self,*extra):
        return choose([self.rows,self.alt,*extra],self.z,1000)
    def test_observed(self):
        rows,diff=self.select()
        self.assertEqual(rows,self.alt)
        self.assertEqual(len(diff),1)
        self.assertEqual(self.rows[4]['start'],27)
    def test_no_local_support(self):
        self.z[:]=0
        self.assertEqual(self.select(),(self.rows,[]))
    def test_overlap(self):
        self.alt[4]['end']=29.1
        self.assertEqual(self.select(),(self.rows,[]))
    def test_tie(self):
        alt=self.rows.copy()
        alt[1]=dict(start=7,end=7.7)
        self.assertEqual(self.select(alt),(self.rows,[]))
    def test_wrong_clock(self):
        self.assertEqual(choose([self.rows,self.alt],self.z,700),(self.rows,[]))
if __name__=='__main__':unittest.main()
