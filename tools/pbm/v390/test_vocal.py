from vocal390 import draft,supplement431
import json,tempfile,unittest
from pathlib import Path
import numpy as np
from scipy.io.wavfile import write

class Test(unittest.TestCase):
    def setUp(self):
        d=tempfile.TemporaryDirectory();self.addCleanup(d.cleanup)
        self.a,self.b=[Path(d.name)/s for s in ('a.wav','b.wav')]
        self.r=dict(video='TGT00000001',reference='REF00000001',duration=32,targetDuration=32,revision='one',cards=[],words=[])
        for t,line in [(2,'Hoje começa a viagem'),(11,'Outra estrada nos espera'),(22,'Hoje começa a viagem')]:
            self.r['cards'].append(dict(start=t+1,end=t+3,text=line))
            for j,w in enumerate(line.split()):
                self.r['words'].append(dict(start=t+.4*j,end=t+.4*j+.32,text=w))
        rng=np.random.default_rng(390)
        self.x=rng.normal(0,3000,30*16000)
        write(self.a,16000,(self.x+rng.normal(0,1600,len(self.x))).astype('int16'))
        write(self.b,16000,np.r_[np.zeros(32000),self.x].astype('int16'))
    def test_supplement431(self):
        lines=[[[],x,0,32] for x in ['primeira','segunda','terceira','quarta','quinta']]
        def row(i,a,b):return dict(index=i,start=a,end=b,text=lines[i][1])
        exact=[row(0,2,3),row(2,10,11),row(4,20,21)]
        ctc=[row(0,2.1,3.1),row(1,5,6),row(2,10.1,11.1),row(3,15,16),row(4,20.1,21.1)]
        joined=supplement431(exact,ctc,lines,32)
        self.assertEqual(len(joined),5)
        self.assertEqual(joined[::2],exact)
        self.assertIsNone(supplement431(exact,[row(0,3,4),*ctc[1:]],lines,32))
        self.assertIsNone(supplement431(exact,[ctc[0],ctc[1]],lines,32))
        self.assertIsNone(supplement431(exact,[*ctc,ctc[-1]],lines,32))
        self.assertIsNone(supplement431(exact,[ctc[0],dict(ctc[1],text='wrong'),*ctc[2:]],lines,32))
        overlap=[ctc[0],row(1,5,12),*ctc[2:]]
        self.assertEqual(supplement431(exact,overlap,lines,32),[exact[0],exact[1],ctc[3],exact[2]])
        self.assertEqual(exact,[row(0,2,3),row(2,10,11),row(4,20,21)])
        print('SUPPLEMENT431 3->5 controlled, exact unchanged, incompatible candidates rejected')
    def test_verified(self):
        r=draft(self.r,self.a,self.b)
        path=self.a.with_suffix('.json');path.write_text(json.dumps(r))
        reloaded=json.loads(path.read_text())
        self.assertFalse(reloaded['projection_authority'])
        self.assertEqual([round(p['start'],2) for p in reloaded['phrases']],[4,13,24])
        print('DSP390',len(r['anchors']),r['offset'],len(r['phrases']))
    def test_residual(self):
        # Mono contains unrelated centre; side contains the verified accompaniment.
        rng=np.random.default_rng(429)
        mid=rng.normal(0,3000,len(self.x))
        stereo=self.a.with_name('stereo.wav')
        write(self.a,16000,mid.astype('int16'))
        write(stereo,16000,np.column_stack((mid+self.x,mid-self.x)).astype('int16'))
        with self.assertRaisesRegex(ValueError,'shared'):draft(self.r,self.a,self.b)
        r=draft(self.r,self.a,self.b,stereo)
        self.assertEqual(r['kind'],'residual_review')
        self.assertFalse(r['projection_authority'])
        self.assertEqual([round(x['start'],2) for x in r['phrases']],[4,13,24])
        self.assertGreaterEqual(len(r['anchors']),3)
        print('RESIDUAL429',len(r['anchors']),r['offset'],len(r['phrases']),'authority=false')
        write(stereo,16000,np.column_stack((mid,mid)).astype('int16'))
        with self.assertRaisesRegex(ValueError,'residual absent'):draft(self.r,self.a,self.b,stereo)
        other=rng.normal(0,3000,len(self.x))
        write(stereo,16000,np.column_stack((mid+other,mid-other)).astype('int16'))
        with self.assertRaisesRegex(ValueError,'shared'):draft(self.r,self.a,self.b,stereo)
    def test_residual_preserves_mono(self):
        # An unused or absent stereo file cannot change successful mono behavior.
        self.assertEqual(draft(self.r,self.a,self.b,self.a.with_name('absent.wav')),
                         draft(self.r,self.a,self.b))
    def test_other(self):
        write(self.b,16000,self.x[::-1].astype('int16'))
        with self.assertRaisesRegex(ValueError,'shared'):draft(self.r,self.a,self.b)
    def test_edit(self):
        write(self.b,16000,np.r_[self.x[:192000],np.zeros(32000),self.x[192000:]].astype('int16'))
        with self.assertRaisesRegex(ValueError,'offset'):draft(self.r,self.a,self.b)
    def test_same(self):
        self.r['reference']=self.r['video']
        self.assertEqual([p['start'] for p in draft(self.r,self.b,self.b)['phrases']],[2,11,22])
        self.r['words']=[]
        with self.assertRaisesRegex(ValueError,'missing'):draft(self.r,self.b,self.b)
    def test_plain(self):
        self.r['reference']=self.r['video']
        self.r['plain']=[c['text'] for c in self.r.pop('cards')[:2]]
        self.r['cards']=[]
        self.r['words']=self.r['words'][:8]
        self.assertEqual([p['start'] for p in draft(self.r,self.b,self.b)['phrases']],[2,11])
    def test_bad(self):
        self.r['reference']=self.r['video']
        for field,value in [('targetDuration',42),('words',self.r['words'][::-1]),('cards',self.r['cards'][::-1]),('reference','bad')]:
            with self.assertRaises(ValueError):draft(dict(self.r,**{field:value}),self.b,self.b)
if __name__=='__main__':unittest.main()
