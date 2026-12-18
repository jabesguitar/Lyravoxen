import unittest
from capability_router import route, CAT116
from candidates.v116_nemotron import compare

class Controls(unittest.TestCase):
    def test_catalog(self):
        self.assertEqual(len({r["nome"] for r in CAT116}),42)
        r=route("sincronismo Nemotron economia memória sem alterar o design","Lyravoxen")
        self.assertFalse(any(t["area"]=="design" or t["execution_authorized"] or
            t["estado"]=="identidade_pendente" for t in r["catalog116"]))
        self.assertTrue({"economia_local","memoria_privada","asr_controle"} <=
                        {p["topic"] for p in r["local_plan"]})
    def test_controls(self):
        for text,control,expected in [("um dois três","",2),("um dois três","um dois três",0),
                                     ("três dois um","",-2),("","",0)]:
            result=compare(["um dois três"],text,control)
            self.assertEqual(result["margin"],expected)
            self.assertFalse(result["projection"])

    def test_inbox(self):
        from inbox116 import process
        import tempfile
        from pathlib import Path
        with tempfile.TemporaryDirectory() as tmp:
            src=Path(tmp)/"inbox"
            src.mkdir()
            dest=Path(tmp)/"private"
            (src/"broken.zip").write_bytes(b"broken")
            log=src/"result.log"
            log.write_bytes(b"test\n")
            a,b=list(process(src,dest))
            self.assertEqual(a["error"],"BadZipFile")
            self.assertEqual(b["mode"],"full")
            self.assertEqual(list(process(src,dest))[1]["mode"],"unchanged")
            log.write_bytes(b"test\nerror\n")
            self.assertEqual(list(process(src,dest))[1]["mode"],"append")
