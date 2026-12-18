"""V126: bounded MFA configuration, without pretending a mocked call is inference."""
import tempfile
import unittest
import wave
from pathlib import Path
from unittest.mock import patch
from candidates.v112_forced import forced

class MFAContract(unittest.TestCase):
    def test_default_opt_in_and_invalid_beam(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d)
            wav=root/"clip.wav"
            with wave.open(str(wav),"wb") as w:
                w.setnchannels(1)
                w.setsampwidth(2)
                w.setframerate(16000)
                w.writeframes(bytes(32000))
            txt=root/"clip.txt"
            txt.write_text("teste",encoding="utf8")
            config=dict(provider="mfa",tier="words",dictionary=txt,acoustic=txt)
            with patch("candidates.v112_forced.subprocess.run") as run, patch("candidates.v112_forced.intervals",return_value=[(.1,.8,"teste")]):
                result=forced(wav,txt,config)
                self.assertNotIn("--beam",run.call_args.args[0])
                self.assertFalse(result["automaticProjection"])
                self.assertFalse(result["independentRecognition"])
                forced(wav,txt,dict(config,beam=100))
                self.assertEqual(run.call_args.args[0][-2:],["--beam","100"])
                run.reset_mock()
                for value in (True,9,201,"100",100.5):
                    with self.subTest(value=value), self.assertRaises(ValueError):
                        forced(wav,txt,dict(config,beam=value))
                run.assert_not_called()

    def test_mfa_eps_preserves_clock_and_rejects_empty(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d)
            wav=root/"clip.wav"
            with wave.open(str(wav),"wb") as w:
                w.setnchannels(1);w.setsampwidth(2);w.setframerate(16000)
                w.writeframes(bytes(32000))
            txt=root/"clip.txt";txt.write_text("hoje cedo",encoding="utf8")
            cfg=dict(provider="mfa",tier="words",dictionary=txt,acoustic=txt)
            rows=[(0,.1,"<eps>"),(.1,.3,"hoje"),(.3,.5,"<eps>"),(.5,.9,"cedo")]
            with patch("candidates.v112_forced.subprocess.run"), patch("candidates.v112_forced.intervals",return_value=rows):
                result=forced(wav,txt,cfg)
                self.assertEqual(result["intervals"],[rows[1],rows[3]])
                self.assertEqual(result["nonLexicalIntervals"],[rows[0],rows[2]])
            with patch("candidates.v112_forced.subprocess.run"), patch("candidates.v112_forced.intervals",return_value=[(0,.9,"<eps>")]):
                with self.assertRaisesRegex(ValueError,"no lexical"):
                    forced(wav,txt,cfg)
            with patch("candidates.v112_forced.subprocess.run"), patch("candidates.v112_forced.intervals",return_value=[(0,.5,"<eps>"),(.4,.9,"hoje")]):
                with self.assertRaisesRegex(ValueError,"overlapping"):
                    forced(wav,txt,cfg)

    def test_ufpalign_actual_output_contract_and_no_stale_data(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d)
            wav=root/"clip.wav"
            with wave.open(str(wav),"wb") as w:
                w.setnchannels(1);w.setsampwidth(2);w.setframerate(16000)
                w.writeframes(bytes(32000))
            txt=root/"clip.txt";txt.write_text("hoje",encoding="utf8")
            (root/"ufpalign.sh").write_text("# test only")
            kaldi=root/"kaldi";(kaldi/"egs").mkdir(parents=True)
            cfg=dict(provider="ufpalign",tier="words",root=root,kaldi_root=kaldi)
            with patch("candidates.v112_forced.subprocess.run") as run:
                with self.assertRaisesRegex(ValueError,"disposable"):
                    forced(wav,txt,cfg)
                run.assert_not_called()
            data=kaldi/"egs"/"UFPAlign"/"s5"/"data"
            def simulate(command,**kwargs):
                self.assertEqual(kwargs["env"]["KALDI_ROOT"],str(kaldi))
                (data/"tg").mkdir(parents=True)
                (data/"tg"/"clip.TextGrid").write_text("fixture")
            cfg["disposable_kaldi"]=True
            with patch("candidates.v112_forced.subprocess.run",side_effect=simulate) as run, patch("candidates.v112_forced.intervals",return_value=[(.1,.9,"hoje")]) as read_grid:
                self.assertEqual(forced(wav,txt,cfg)["intervals"],[(.1,.9,"hoje")])
                self.assertEqual(read_grid.call_args.args[1],"grafemas")
                run.reset_mock()
                with self.assertRaisesRegex(ValueError,"already exists"):
                    forced(wav,txt,cfg)
                run.assert_not_called()
            self.assertTrue((data/"tg"/"clip.TextGrid").is_file())
            self.assertFalse((kaldi/".lyravoxen-ufpalign.lock").exists())

if __name__=="__main__":
    unittest.main()
