"""V138 independent synthetic challenge; no actual song or projection acceptance."""
import unittest
from unittest.mock import patch
import numpy as np
from v72_fastsync import FastSync, RATE, digest
from v105_follow import consensus,previews
from v73_fastsync_stream import ReceiptGate

class Binding(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        rng=np.random.default_rng(138)
        cls.a=rng.normal(0,.08,60*RATE).astype("f")
        cls.b=rng.normal(0,.08,60*RATE).astype("f")
        cls.engine=FastSync({"a":cls.a,"b":cls.b})
        cls.target=np.r_[np.zeros(RATE,dtype="f"),cls.a]
        cls.selection=cls.engine.select(cls.target,"b")
    def test_real_shared_backing(self):
        self.assertTrue(self.selection["candidate"])
        self.assertEqual(self.selection["winner"],"a")
        self.assertTrue(all(abs(h["playbackStart"]-h["referenceStart"]-1)<.025 for h in self.selection["anchors"]))
        self.assertEqual(self.selection["targetSha256"],digest(self.target))
    def test_stale_track_rejected_before_recovery(self):
        with patch("v72_fastsync.recover_short",side_effect=AssertionError("unexpected recovery")):
            report=self.engine.timeline(self.b,self.selection)
            self.assertFalse(report["candidate"])
    def test_wrong_winner_rejected(self):
        with patch("v72_fastsync.recover_short",side_effect=AssertionError("unexpected recovery")):
            self.assertFalse(self.engine.timeline(self.target,dict(self.selection,winner="b"))["candidate"])
    def test_unverified_claim_rejected(self):
        with patch("v72_fastsync.recover_short",side_effect=AssertionError("unexpected recovery")):
            self.assertFalse(self.engine.timeline(self.b,dict(candidate=True,winner="b",targetSha256=digest(self.b),automaticProjection=False))["candidate"])
    def test_reference_mutation_isolated(self):
        self.assertFalse(self.engine.refs["a"].flags.writeable)
        self.assertFalse(np.shares_memory(self.a,self.engine.refs["a"]))
    def test_verified_receipt_still_works(self):
        self.engine.seed_verified_receipt("a",self.target,[dict(start=3.,end=4.)])
        self.assertEqual(self.engine.timeline(self.target,self.selection)["covered"],1)
    def test_silence_rejects(self):
        self.assertFalse(self.engine.select(np.zeros_like(self.a))["candidate"])

class Votes(unittest.TestCase):
    def setUp(self):
        self.hit=dict(line=1,start=3.,end=4.,exact=True,first=True,last=True)
    def test_single_view_duplicate_reject(self):
        self.assertEqual(consensus([[self.hit,self.hit]]),[])
    def test_ambiguous_view_does_not_confirm(self):
        self.assertEqual(consensus([[self.hit,self.hit],[self.hit]]),[])
    def test_nonfinite_reject(self):
        self.assertEqual(consensus([[self.hit],[dict(self.hit,start=float("nan"))]]),[])
    def test_consensus_and_lead(self):
        rows=consensus([[self.hit],[dict(self.hit,start=3.1,end=4.1)]])
        self.assertEqual(len(rows),1)
        p=previews(rows,[dict(referenceStart=0,referenceEnd=8,playbackStart=2)])
        self.assertAlmostEqual(p[0]["start"]-p[0]["preview"],1.)
        self.assertFalse(p[0]["automaticProjection"])
    def test_disagreement_reject(self):
        self.assertEqual(consensus([[self.hit],[dict(self.hit,start=3.5,end=4.5)]]),[])

class Stream(unittest.TestCase):
    def test_schema_sequence_and_close(self):
        gate=ReceiptGate("g","h")
        e=dict(schema="fastsync-review-v73",generation="g",targetSha256="h",sequence=1,stage="identifying",automaticProjection=False)
        self.assertFalse(gate.accept(dict(e,sequence=True)))
        self.assertFalse(gate.accept(dict(e,schema="wrong")))
        self.assertFalse(gate.accept(dict(e,generation="old")))
        self.assertFalse(gate.accept(dict(e,automaticProjection=True)))
        self.assertTrue(gate.accept(e))
        self.assertFalse(gate.accept(e))
        self.assertTrue(gate.accept(dict(e,sequence=2,stage="audit_finished")))
        self.assertFalse(gate.accept(dict(e,sequence=3)))
if __name__=="__main__":unittest.main()
