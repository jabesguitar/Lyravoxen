"""Local controls against the same authorized MEC recordings. Requires files in media/."""
import unittest,tempfile
from v278 import *
from v278_run import cached
class Test(unittest.TestCase):
    def test_binding(self):
        with self.assertRaises(ValueError):selective([],[],'a','b')
    def test_locks(self):
        x={'line':2,'target_start':3,'target_end':5}
        y=dict(x,line=1,target_start=1,target_end=2,tier='dual_decode_ctc_review')
        self.assertEqual(selective([x],[y,dict(y,line=2),dict(y,line=3)],'same','same'),[y,x])
        self.assertEqual(selective([x],[dict(y,tier='screen_only')],'same','same'),[x])
    def test_no_inference(self):
        self.assertIsNone(acoustic_transfer(1,2,(None,None,0,3,{})))
        self.assertEqual(lattice(inventory(),[]),{})
    def test_duplicate_occurrence(self):
        lines=['alpha beta','gamma delta','alpha beta']
        path=lattice(lines,[(t,i,i+.9,1) for i,t in enumerate('alpha beta gamma delta alpha beta'.split())])
        self.assertEqual([path[i][0] for i in [1,2,3]],[0,2,4])
    def test_cache(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/'k.json'
            self.assertEqual(cached(p,lambda:[1]),([1],False))
            self.assertEqual(cached(p,lambda:[2]),([1],True))
            p.write_text(p.read_text().replace('[1]','[7]'))
            self.assertEqual(cached(p,lambda:[2]),([2],False))
    def test_controlled(self):
        # Known shifts applied to real instrumental audio only. No vocal ground truth.
        x=decode(Path('media/instrumental.ogg'))[1][:65*SR]
        vals=[]
        with tempfile.TemporaryDirectory() as folder:
            root=Path(folder)
            def write(stem,data):
                subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar','16000','-ac','1','-i','pipe:0','-c:a','flac','-f','flac',str(root/(stem+'.ogg')),'-loglevel','error'],input=data.astype('<f4').tobytes(),check=True)
            write('choral',x)
            for delta in (.375,-.50,1.125):
                n=int(delta*SR);write('instrumental',np.r_[np.zeros(n),x] if n>0 else x[-n:])
                p=pair(root)
                for s in range(6,58,3):
                    r=acoustic_transfer(s,s+1.5,p)
                    vals.append(None if r is None else max(abs(r[0]-s-delta),abs(r[1]-s-1.5-delta)))
            write('instrumental',x[::-1])
            with self.assertRaises(ValueError):pair(root)
        valid=[x for x in vals if x is not None]
        print(json.dumps(dict(controls=len(vals),accepted=len(valid),worst_s=max(valid),p95_s=float(np.percentile(valid,95)),reverse_rejected=True)))
        self.assertGreater(len(valid),40)
        self.assertLess(max(valid),.02)
    def test_results(self):
        load=lambda n:json.loads(Path('results/'+n+'.json').read_text())
        if not Path('results/cold.json').is_file():self.skipTest('run benchmark first')
        self.assertEqual(load('cold')['candidates'],load('warm')['candidates'])
        self.assertEqual(load('negative')['total'],0)
        for row in load('cold')['candidates']:
            self.assertFalse(row['projection_authority'])
