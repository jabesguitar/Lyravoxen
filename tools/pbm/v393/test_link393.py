import tempfile,unittest
from pathlib import Path
import numpy as np
from scipy.io.wavfile import write
from vocal390 import draft
class Integrated(unittest.TestCase):
    def test_cut_and_no_crossing(self):
        x=np.random.default_rng(393).integers(-12000,12000,60*16000,dtype=np.int16)
        y=np.r_[x[:480000],x[576000:]]
        lines=['A primeira frase','O canto segue','Uma frase cortada','Muito mais adiante','A primeira frase']
        words=[dict(start=t+i*.5,end=t+i*.5+.4,text=w) for line,t in zip(lines,[2,14,29,39,52])
               for i,w in enumerate(line.split())]
        r=dict(video='TGT00000001',reference='REF00000001',duration=54,targetDuration=54,
               cards=[],plain=lines,words=words,revision='one')
        with tempfile.TemporaryDirectory() as folder:
            a,b=[Path(folder)/p for p in ['a.wav','b.wav']]
            write(a,16000,x);write(b,16000,y)
            with self.assertRaisesRegex(ValueError,'offset'):draft(r,a,b)
            result=draft(dict(r,allowSegments=True),a,b)
            self.assertTrue(result['segmented'])
            self.assertFalse(result['projection_authority'])
            self.assertEqual([p['start'] for p in result['phrases']],[2,14,33,46])
if __name__=='__main__':unittest.main()
