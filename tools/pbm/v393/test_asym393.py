import unittest
from asym393 import blocks, select

class Asymmetric(unittest.TestCase):
    def setUp(self):
        self.lines='a b c d e f g h a b c d e f k'.split()
        self.a=[dict(index=i,start=i*2.,end=i*2.+1,support=.6) for i in range(len(self.lines))]
        self.b=[dict(r) for r in self.a]
    def result(self):return select(self.lines,self.a,self.b)
    def test_locate(self):
        self.assertEqual(list(blocks(self.lines)),[(0,8,6)])
        self.assertEqual(list(blocks(['refrão']*14)),[])
    def test_repair_from_existing_observation(self):
        self.b[10].update(start=20.6)
        r=self.result()
        self.assertEqual(r['recovered'],[10])
        self.assertEqual(r['rows'][10]['start'],20)
        self.assertFalse(r['projection_authority'])
    def test_tie(self):
        self.b[10].update(start=20.2)
        self.a[10].update(start=19.8)
        self.assertIn(10,self.result()['abstained'])
    def test_edge(self):
        self.b[8].update(start=16.6)
        self.assertIn(8,self.result()['abstained'])
    def test_drift(self):
        for row in [self.a,self.b]:
            for i in range(8,len(row)):
                row[i]['start']+=(i-8)*.3
                row[i]['end']+=(i-8)*.3
        self.b[10]['start']+=.7
        self.assertIn(10,self.result()['abstained'])
    def test_solo_after(self):
        for row in [self.a,self.b]:
            for i in range(8,len(row)):
                row[i]['start']+=35;row[i]['end']+=35
        self.b[10]['start']+=.7
        self.assertEqual(self.result()['recovered'],[10])
    def test_invalid(self):
        self.b[3]['start']=0
        with self.assertRaises(ValueError):self.result()
if __name__=='__main__':unittest.main()
