import copy, tempfile, unittest
from pathlib import Path
import numpy as np
from scipy.io.wavfile import write
from benchmark_pair import benchmark, sha, SR


def render(path, durations, shift, extra):
    chunks=[]
    chords=[(60,64,67),(57,60,64),(65,69,72),(67,71,74),(62,65,69),(64,67,71)]
    for chord, dur in zip(chords, durations):
        t=np.arange(round(SR*dur))/SR
        env=np.minimum(1,t/.02)*np.minimum(1,(dur-t)/.05)
        y=.14*sum(np.sin(2*np.pi*440*2**((n+shift-69)/12)*t) for n in chord)*env
        if extra: y+=.07*np.sin(2*np.pi*440*2**((chord[0]+12-69)/12)*t)*env
        for f in (0,.33,.7):
            i=round(f*len(t)); k=np.arange(min(600,len(t)-i))/SR
            y[i:i+len(k)]+=.17*np.sin(2*np.pi*170*k)*np.exp(-80*k)
        chunks.append(y)
    write(path,SR,(np.clip(np.concatenate(chunks),-1,1)*32767).astype(np.int16))

class TestPair(unittest.TestCase):
    def test_pair(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d); a=root/'a.wav';b=root/'b.wav'
            s=[1.0]*6;t=[.95,1.15,.87,1.07,.9,1.13]
            render(a,s,0,True);render(b,t,3,False)
            m=dict(schema=1,scope='synthetic',rights_evidence='original deterministic signal',source=dict(path='a.wav',sha256=sha(a)),target=dict(path='b.wav',sha256=sha(b)),events=[dict(id=str(i),source_seconds=float(x),target_seconds=float(y)) for i,(x,y) in enumerate(zip(np.cumsum(s)[:-1],np.cumsum(t)[:-1]))])
            r=benchmark(m,root);print(r)
            self.assertFalse(r['automatic_projection']);self.assertFalse(r['rights_verified'])
            self.assertEqual(r['event_count'],5)
            self.assertEqual(len(r['results']),2)
            for x in r['results']:
                self.assertEqual(x['shift_mod12'],9)
                self.assertLess(x['p95_absolute_ms'],250)
            bad=copy.deepcopy(m);bad['target']['sha256']='0'*64
            with self.assertRaisesRegex(ValueError,'SHA-256'):benchmark(bad,root)
            bad=copy.deepcopy(m);bad['rights_evidence']=''
            with self.assertRaisesRegex(ValueError,'rights evidence'):benchmark(bad,root)
            bad=copy.deepcopy(m);bad['events'][1]['id']=bad['events'][0]['id']
            with self.assertRaisesRegex(ValueError,'duplicate'):benchmark(bad,root)
            bad=copy.deepcopy(m);bad['events'][1]['target_seconds']=999
            with self.assertRaisesRegex(ValueError,'out-of-range'):benchmark(bad,root)
            bad=copy.deepcopy(m);bad['target']=bad['source']
            with self.assertRaisesRegex(ValueError,'identical'):benchmark(bad,root)

if __name__=='__main__': unittest.main()
