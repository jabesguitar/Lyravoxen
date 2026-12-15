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
    def test_path_spans_and_collapses(self):
        from benchmark_pair import path_profile
        path = np.array([[0, 0], [1, 1], [1, 2], [1, 3], [2, 4], [3, 4],
                         [4, 4], [5, 5], [5, 6]])
        x, y, stats = path_profile(path)
        np.testing.assert_allclose(x, np.arange(6) * .064)
        np.testing.assert_allclose(y, np.array([0, 2, 4, 4, 4, 5.5]) * .064)
        self.assertEqual(stats, dict(source_frames_with_multiple_targets=2,
                                     target_frames_with_multiple_sources=1,
                                     max_target_span_ms=128, max_source_span_ms=128))

    def test_path_matches_original_medians(self):
        from benchmark_pair import path_profile
        rng = np.random.default_rng(168)
        steps = np.array([[1, 0], [0, 1], [1, 1]])
        for n in (0, 1, 10, 100, 500):
            path = np.vstack(([0, 0], steps[rng.integers(3, size=n)])).cumsum(axis=0)
            x, y, stats = path_profile(path)
            expected = [np.median(path[path[:, 0] == k, 1]) for k in np.unique(path[:, 0])]
            np.testing.assert_array_equal(y, np.array(expected) * 1024 / SR)
            self.assertEqual(len(x), len(expected))
            self.assertEqual(stats['max_source_span_ms'],
                             64 * (np.bincount(path[:, 1]).max() - 1))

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
                self.assertIn('max_target_span_ms', x['path_diagnostics'])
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
