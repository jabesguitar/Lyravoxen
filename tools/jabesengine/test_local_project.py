import unittest
import tempfile
from pathlib import Path

from capability_router import LOCAL_TRACKS,route
from local_project import pair_report, index, find


class TestLocal(unittest.TestCase):
    def test_catalog(self):
        for key,(_,local,other) in LOCAL_TRACKS.items():
            for tool in local+other:
                plan=route(tool)["local_plan"]
                self.assertIn(key,[row["topic"] for row in plan])
                self.assertFalse(any(row["automatic_install"] or row["automatic_network"]
                                     or row["paid_fallback"] for row in plan))

    def test_folder_isolation(self):
        with tempfile.TemporaryDirectory() as parent:
            root=Path(parent)
            doc=root/"private.md"
            doc.write_text("private")
            sub=root/"project"
            sub.mkdir()
            (sub/"paper.txt").write_text("Letras propostas")
            db,_=index(sub)
            self.assertFalse(find(db,"private")[0])
            self.assertEqual(find(db,"propostas letras")[0],["paper.txt"])
            db.close()

    def test_control_pair(self):
        import numpy as np
        from scipy.io.wavfile import write
        rng=np.random.default_rng(28)
        x=rng.normal(0,.1,16000*45)
        with tempfile.TemporaryDirectory() as tmp:
            root=Path(tmp)
            for name,data in [("ref",x),("ok",np.r_[np.zeros(8000),x]),("bad",rng.normal(0,.1,len(x)))]:
                write(root/(name+".wav"),16000,data.astype("f"))
            good=pair_report(root/"ref.wav",root/"ok.wav")
            self.assertAlmostEqual(good["clock"]["offset"],.5,places=3)
            self.assertFalse(good["automaticProjection"])
            bad=pair_report(root/"ref.wav",root/"bad.wav")
            self.assertIn("rejected",bad)
