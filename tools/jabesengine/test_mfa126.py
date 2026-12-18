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

if __name__=="__main__":
    unittest.main()
