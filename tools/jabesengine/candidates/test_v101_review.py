import unittest
from v101_review import review


class TestReview(unittest.TestCase):
    def setUp(self):
        rows = {k:[dict(offset=t,hits=[]) for t in range(0,61,12)]
                for k in ("negative", "raw", "isolated")}
        self.data = dict(rawAnchors=[dict(referenceStart=i,playbackStart=i+2)
                                     for i in range(1,40,6)],backingAnchors=[],lanes=rows)
        self.views = rows["raw"]
        self.hit = dict(line=1,start=20,end=24,minProb=.8)
        for v in self.views[:2]:
            v["hits"].append(self.hit.copy())

    def test_shift_and_preview(self):
        out = review(self.data)
        self.assertEqual(out["candidates"],[dict(line=1,start=22,end=26,preview=21)])
        self.assertFalse(out["automaticProjection"])

    def test_negative(self):
        self.data["lanes"]["negative"][0]["hits"].append(self.hit)
        self.assertFalse(review(self.data)["candidates"])

    def test_single(self):
        self.views[1]["hits"].clear()
        self.assertFalse(review(self.data)["candidates"])

    def test_drift(self):
        self.data["rawAnchors"][2]["playbackStart"] += .1
        self.assertFalse(review(self.data)["candidates"])

    def test_disagreement(self):
        self.views[1]["hits"][0]["start"] += 1
        self.assertFalse(review(self.data)["candidates"])

    def test_partial(self):
        self.views.pop()
        with self.assertRaises(ValueError):
            review(self.data)

    def test_low_probability(self):
        self.views[1]["hits"][0]["minProb"] = .2
        self.assertFalse(review(self.data)["candidates"])
