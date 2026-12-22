import unittest,itertools,random,json
from vocal390 import consensus,draft

class Consensus(unittest.TestCase):
    def test_exhaustive_oracle(self):
        rng=random.Random(392)
        for _ in range(2000):
            groups=[]
            for r in range(rng.randrange(1,7)):
                groups.append([(r,i,i+rng.randint(1,3)) for i in rng.sample(range(8),rng.randrange(4))])
            paths=[]
            for path in itertools.product(*[[None]+g for g in groups]):
                p=[x for x in path if x]
                if all(a[2]<=b[1] for a,b in zip(p,p[1:])):paths.append(p)
            best=max(map(len,paths))
            expected=set.intersection(*(set(p) for p in paths if len(p)==best))
            self.assertEqual(sorted(expected),consensus(groups,10))

    def propose(self,lyrics,heard):
        text=['Hoje começa a viagem','Outra estrada nos espera','Luzes brilham no céu']
        words=[dict(start=i*9+j*.4,end=i*9+j*.4+.3,text=w)
               for i,n in enumerate(heard) for j,w in enumerate(text[int(n)].split())]
        key='TGT00000001'
        req=dict(video=key,reference=key,duration=80,targetDuration=80,cards=[],revision='one',
                 words=words,plain=[text[int(n)] for n in lyrics])
        result=json.loads(json.dumps(draft(req,'same','same')))
        self.assertFalse(result['projection_authority'])
        return [p['start'] for p in result['phrases']]
    def test_repeat(self):self.assertEqual(self.propose('010','010'),[0,9,18])
    def test_extra(self):self.assertEqual(self.propose('012','0012'),[18,27])
    def test_cut(self):self.assertEqual(self.propose('0120','120'),[0,9,18])
    def test_missing(self):
        with self.assertRaises(ValueError):self.propose('010','02')
    def test_wrong_order(self):
        with self.assertRaises(ValueError):self.propose('012','210')
    def test_no_reuse(self):
        with self.assertRaises(ValueError):self.propose('001','01')
if __name__=='__main__':unittest.main()
