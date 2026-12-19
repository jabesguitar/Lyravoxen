"""Original synthesized audio in real encoded non-WAV files; no field claim."""
import unittest,tempfile,json,base64
from pathlib import Path
import soundfile as sf
import numpy as np
from test_v232_structural_causal_bridge import B,C,O,tone_pcm
from v232_structural_causal_bridge import grid_digest,prepare,Cache
from v79_media_resolution import sha
from v236_structural_evidence_builder import build
class Test(unittest.TestCase):
    def setUp(self):
        self.tmp=tempfile.TemporaryDirectory();self.root=Path(self.tmp.name)
        def asset(name,recording,pcm):
            p=self.root/name;sf.write(p,pcm,22050,format="FLAC")
            return dict(id=recording,path=name,sha256=sha(p),authorized=True,provenance="original generated laboratory signal")
        self.plan=dict(schema="lyravoxen-structural-plan-v236",authorized_local_inputs=True,binding=B.__dict__,chords=C.tolist(),
            occurrences=O,grid=grid_digest(C,O),score_provenance="original lab chord associations",
            reference=asset("reference.flac",B.reference,tone_pcm(0,4)),
            target=asset("target.flac",B.recording,tone_pcm(3,8)))
        self.path=self.root/"plan.json"
    def tearDown(self):self.tmp.cleanup()
    def run_plan(self):self.path.write_text(json.dumps(self.plan));return build(self.path)
    def test_non_wav_package(self):
        m,r=self.run_plan();self.assertEqual(r["proposed"],4);self.assertEqual(r["total"],4);self.assertFalse(r["projectionAuthority"])
        def unpack(c):return Cache(base64.b64decode(c["blob"]),c["digest"],c["source"])
        p=prepare(B,m["chords"],m["occurrences"],m["grid"],unpack(m["reference"]),unpack(m["target"]))
        self.assertEqual(len(p.lines),4)
        self.assertTrue(all(abs(t-g)<=.25 for (_,t),g in zip(p.lines,[2,6.75,11.5,16])))
    def test_wrong_hash(self):
        self.plan["target"]["sha256"]="0"*64
        with self.assertRaises(ValueError):self.run_plan()
    def test_no_authorization(self):
        self.plan["target"]["authorized"]=False
        with self.assertRaises(ValueError):self.run_plan()
    def test_wrong_recording(self):
        self.plan["target"]["id"]="other"
        with self.assertRaises(ValueError):self.run_plan()
    def test_missing_score_provenance(self):
        self.plan["score_provenance"]=""
        with self.assertRaises(ValueError):self.run_plan()
    def test_no_remote_extraction(self):
        self.plan["target"].pop("path")
        self.plan["target"]["direct_media_url"]="https://www.youtube.com/watch?v=M0phH2a8iFw"
        with self.assertRaises(ValueError):self.run_plan()
    def test_duplicate_json(self):
        self.path.write_text('{"schema":"bad",'+json.dumps(self.plan)[1:])
        with self.assertRaises(ValueError):build(self.path)
if __name__=="__main__":unittest.main(verbosity=2)
