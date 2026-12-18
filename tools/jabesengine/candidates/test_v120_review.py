import unittest
import numpy as np
from v120_review import fit_clock, reconcile, onset, identify, first_stanza

class Review(unittest.TestCase):
    def test_clock(self):
        a=[dict(referenceStart=6*k,playbackStart=6*k+.003) for k in range(10)]
        a[-1]["playbackStart"]+=1
        self.assertEqual(len(fit_clock(a)),9)
        a[-2]["playbackStart"]+=1
        with self.assertRaises(ValueError): fit_clock(a)

    def test_seam(self):
        self.assertEqual(reconcile({0:(1,3.1),1:(3,5)}),{0:(1,3),1:(3,5)})
        self.assertNotIn(1,reconcile({0:(1,3.6),1:(3,5)}))

    def test_no_voice(self):
        z=np.zeros(960000,dtype='f')
        with self.assertRaises(ValueError):onset(z,z)

    def test_ambiguous(self):
        rng=np.random.default_rng(83)
        a=rng.normal(size=22050*42).astype('f')
        with self.assertRaises(ValueError):identify(a,{"one":a,"two":a})

    def test_blind(self):
        self.assertEqual(first_stanza("<p>1<br>um<br>dois<br><br>2<br>fim</p>"),["um","dois"])
        with self.assertRaises(ValueError):first_stanza("<p>1<br>um</p><p>1<br>dois</p>")
