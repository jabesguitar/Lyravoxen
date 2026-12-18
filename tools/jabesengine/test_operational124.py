from pathlib import Path
import tempfile
import unittest
import wave
from unittest.mock import patch
from free_router import Route, ENDPOINTS, http_transport
from candidates.v112_forced import forced
from candidates.v122_structure import normalized


class OperationalGuards(unittest.TestCase):
    def test_external_needs_opt_in_and_key(self):
        route=Route("openrouter","test:free",ENDPOINTS["openrouter"],"0","0",True,1)
        with patch.dict("os.environ",{},clear=True), patch("http.client.HTTPSConnection") as client:
            with self.assertRaises(PermissionError):
                http_transport(route,{"model":"test:free"})
            client.assert_not_called()

    def test_paid_route_rejected_before_connection(self):
        route=Route("groq","test",ENDPOINTS["groq"],"0","1",True,1)
        with patch("http.client.HTTPSConnection") as client:
            with self.assertRaises(PermissionError):
                http_transport(route,{})
            client.assert_not_called()

    def test_sofa_rejects_wrong_language_before_execution(self):
        with tempfile.TemporaryDirectory() as d:
            root=Path(d)
            wav=root/"clip.wav"
            with wave.open(str(wav),"wb") as w:
                w.setnchannels(1);w.setsampwidth(2);w.setframerate(16000);w.writeframes(bytes(32000))
            txt=root/"clip.txt";txt.write_text("teste",encoding="utf8")
            model=root/"model.ckpt";model.write_bytes(b"not a model")
            dictionary=root/"dict.txt";dictionary.write_text("teste t e s t e",encoding="utf8")
            with patch("subprocess.run") as run:
                with self.assertRaisesRegex(ValueError,"pt-BR"):
                    forced(wav,txt,dict(provider="sofa",root=root,checkpoint=model,
                                        dictionary=dictionary,language="zh",singing_model=True))
                run.assert_not_called()
            with patch("subprocess.run") as run:
                with self.assertRaisesRegex(ValueError,"hash mismatch"):
                    forced(wav,txt,dict(provider="sofa",root=root,checkpoint=model,
                         dictionary=dictionary,language="pt-BR",singing_model=True))
                run.assert_not_called()


if __name__=="__main__":
    unittest.main()
