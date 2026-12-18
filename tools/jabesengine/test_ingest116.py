import hashlib
import json
from pathlib import Path
import sqlite3
import tempfile
import unittest
from zipfile import ZipFile, ZipInfo
from ingest116 import ingest,context


class ImportTests(unittest.TestCase):
    def setUp(self):
        tmp=tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root=Path(tmp.name)/"private"
        self.source=Path(tmp.name)/"data.zip"
        self.chat=dict(id="abc",title="Exemplo",current_node="b",mapping={
            "root":dict(parent=None,children=["a","b"],message=None),
            "a":dict(parent="root",children=["c"],message=dict(author=dict(role="user"),create_time=10,
                content=dict(parts=["pronúncia",dict(asset_pointer="f.png")]))),
            "b":dict(parent="root",children=[],message=dict(author=dict(role="assistant"),content=dict(parts=["variante"]))),
            "c":dict(parent="a",children=[],message=dict(author=dict(role="tool"),content=dict(parts=["fonemas"])))})
        with ZipFile(self.source,"w") as z:
            z.writestr("conversations-001.json",json.dumps([self.chat]))
            z.writestr("conversations-002.json","[]")
            z.writestr("assets/f.png",b"synthetic")

    def test_recovery(self):
        folder,s=ingest(self.source,self.root)
        self.assertEqual((s["parts"],s["nodes"],s["messages"]),(2,4,3))
        self.assertEqual((folder/"original.zip").read_bytes(),self.source.read_bytes())
        manifest=json.loads((folder/"manifest.json").read_text())
        self.assertEqual(manifest["members"][2]["sha256"],hashlib.sha256(b"synthetic").hexdigest())
        self.assertEqual([p["role"] for p in context(folder,"fonemas")[0]["path"]],[None,"user","tool"])
        self.assertEqual(context(folder,"pronuncia")[0]["path"][0]["children"],["a","b"])
        db=sqlite3.connect(folder/"index.sqlite3")
        try:
            self.assertEqual(json.loads(db.execute("SELECT raw_json FROM nodes WHERE node='a'").fetchone()[0]),self.chat["mapping"]["a"])
        finally:
            db.close()
        self.assertEqual(ingest(self.source,self.root)[0],folder)

    def test_tamper(self):
        folder,_=ingest(self.source,self.root)
        (folder/"original.zip").write_bytes(b"broken")
        with self.assertRaises(ValueError):
            ingest(self.source,self.root)

    def test_traversal(self):
        with ZipFile(self.source,"a") as z:
            z.writestr("../bad","bad")
        with self.assertRaises(ValueError):
            ingest(self.source,self.root)
        self.assertFalse(list(self.root.iterdir()))

    def test_link(self):
        with ZipFile(self.source,"a") as z:
            item=ZipInfo("link")
            item.external_attr=0o120777<<16
            z.writestr(item,"/bad")
        with self.assertRaises(ValueError):
            ingest(self.source,self.root)

    def test_limits(self):
        with self.assertRaises(ValueError):
            ingest(self.source,self.root,max_part=2)
        self.assertFalse(list(self.root.iterdir()))

    def test_git(self):
        (self.root/".git").mkdir(parents=True)
        with self.assertRaises(ValueError):
            ingest(self.source,self.root)

    def test_unsupported(self):
        with ZipFile(self.source,"w") as z:
            z.writestr("chat.html","synthetic")
        with self.assertRaises(ValueError):
            ingest(self.source,self.root)
        self.assertFalse(list(self.root.iterdir()))
