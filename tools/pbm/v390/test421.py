import tempfile,unittest
import numpy as np
from scipy.io.wavfile import write
from pathlib import Path
from nominate421 import nominate

class Test(unittest.TestCase):
    def test_secondary(self):
        from vocal390 import draft
        plain=['Hoje começa a viagem','Outra estrada nos espera']
        words=[dict(text=w,start=i,end=i+.5) for i,w in enumerate('Hoje começa aviagem Outra estrada nos espera'.split())]
        req=dict(plain=plain,words=words,duration=15,targetDuration=15,cards=[],video='TGT00000001',reference='TGT00000001',revision='v')
        with self.assertRaises(ValueError):draft(req,'x','x')
        req['localReview420']=True
        r=draft(req,'x','x')
        self.assertEqual(r['kind'],'phonetic_review')
        self.assertFalse(r['projection_authority'])
        self.assertEqual([x['start'] for x in r['phrases']],[0,3])
        words[1]['text']='diferente'
        with self.assertRaises(ValueError):draft(req,'x','x')
    def test_disjoint(self):
        with tempfile.TemporaryDirectory() as d:
            rng=np.random.default_rng(421)
            def audio(name,x):
                p=Path(d)/(name+'.wav')
                write(p,16000,x.astype('int16'))
                return p
            x=rng.normal(0,2700,(16000*66,2))
            y=rng.normal(0,2000,x.shape)
            bank=[audio('a',x),audio('b',y)]
            t=np.pad(x*.7,((12800,0),(0,0)))
            self.assertEqual(nominate(audio('gain',t),bank),0)
            side=np.repeat(((x[:,0]-x[:,1])*.35)[:,None],2,axis=1)
            self.assertEqual(nominate(audio('side',side),bank),0)
            self.assertIsNone(nominate(audio('other',x[::-1]),bank))
            self.assertIsNone(nominate(audio('cut',np.delete(x,slice(480000,496000),axis=0)),bank))
            self.assertIsNone(nominate(bank[0],[bank[0],bank[0]]))
if __name__=='__main__':unittest.main()
