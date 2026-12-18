"""Offline controls using temporary synthetic streams."""
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from economy116 import compact, restore


class TestEconomy(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.log = Path(temp.name)/"input.log"
        self.store = Path(temp.name)/"vault"

    def capture(self, raw, budget=4096, previous=None):
        self.log.write_bytes(raw)
        preview, meta = compact(self.log,self.store,budget,previous)
        self.assertEqual(self.log.read_bytes(),raw)
        self.assertEqual(restore(self.store,meta["sha256"]),raw)
        self.assertLessEqual(len(preview),budget)
        return preview.decode(),meta

    def test_exact_dedup(self):
        raw = b"line\nline\nextra\nline\n"
        p,m = self.capture(raw)
        idx = json.loads((self.store/m["index"]).read_bytes())
        self.assertEqual(idx["rows"][0]["ranges"],[[1,2],[4,4]])
        self.assertIn("L1 x3",p)
        self.assertEqual((p,m),self.capture(raw))

    def test_preserve(self):
        raw = "2026-12-18 02:03:04 erro #3 https://example.org abcde123\r\n".encode()
        p,m=self.capture(raw+b"\xff\x00\n")
        self.assertIn(raw.strip().decode(),p)
        self.assertEqual(m["omitted"],0)

    def test_budget(self):
        p,m=self.capture(b"big error "*200+b"\nERROR: retry\n"+b"regular\n"*100,160)
        self.assertIn("ERROR: retry",p)
        self.assertEqual(m["omitted_errors"],1)
        self.assertGreater(m["omitted"],0)

    def test_keep_acoustic_evidence(self):
        raw=b"V116_ASR test 0\n"+b"".join(f"https://example.org/{i}\n".encode() for i in range(80))
        preview,stats=self.capture(raw,200)
        self.assertIn("V116_ASR test 0",preview)
        self.assertEqual(stats["omitted_results"],0)

    def test_incremental(self):
        _,prev=self.capture(b"old\npartial")
        p,m=self.capture(b"old\npartial updated\n",previous=prev["sha256"])
        self.assertNotIn("old",p)
        self.assertIn("L2 x1",p)
        self.assertEqual(m["mode"],"append")
        _,same=self.capture(self.log.read_bytes(),previous=m["sha256"])
        self.assertEqual(same["delta_bytes"],0)
        _,rotated=self.capture(b"new data",previous=m["sha256"])
        self.assertEqual(rotated["mode"],"reset")

    def test_reject_corruption(self):
        import gzip
        _,m=self.capture(b"a\n")
        (self.store/(m["sha256"]+".gz")).write_bytes(gzip.compress(b"wrong"))
        with self.assertRaises(ValueError):
            compact(self.log,self.store)

    def test_distinct_events(self):
        p,m=self.capture(("01:02 ação\n01:03 ação\n").encode())
        self.assertEqual(m["unique"],2)
        self.assertIn("01:02 ação",p)
        self.assertIn("01:03 ação",p)


if __name__=="__main__":
    unittest.main()
