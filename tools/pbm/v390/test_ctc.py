import unittest
import numpy as np
from ctc390 import align

class Checks(unittest.TestCase):
    def setUp(self):
        self.v=dict(zip('_ab|',range(4)))
        seq='__a_a_|_b_b_'
        self.p=np.full((len(seq),4),-12.)
        for i,c in enumerate(seq):self.p[i,self.v[c]]=0
    def test_repeat(self):
        result=align(self.p,0,self.v,['aa','bb'])
        self.assertEqual([x['start'] for x in result],[.04,.16])
    def test_bad(self):
        for p,lines in [(self.p,['aa','cc']),(self.p[:5],['aa','bb']),(self.p*np.nan,['a','b'])]:
            with self.assertRaises(ValueError):align(p,0,self.v,lines)
    def test_silent(self):
        p=self.p.copy()
        p[:]=-20
        p[:,0]=0
        rows=align(p,0,self.v,['aa','bb'])
        self.assertLess(max(r['support'] for r in rows),.001)
if __name__=='__main__':unittest.main()
