"""V89 offline-first orchestration: network calls simulated, no actual network."""
import unittest,tempfile,pathlib,hashlib
from unittest.mock import patch
import v78_fastsync_integrated as v
class Search(unittest.TestCase):
    def setUp(self):
        tmp=tempfile.TemporaryDirectory();self.addCleanup(tmp.cleanup);self.root=pathlib.Path(tmp.name).resolve()
        def asset(name):
            p=self.root/name;p.write_bytes(name.encode())
            return dict(id=name,path=name,authorized=True,sha256=hashlib.sha256(p.read_bytes()).hexdigest())
        self.target=asset("target");self.refs=[asset("a"),asset("b")]
    def test_local_complete(self):
        with patch.object(v,"online_metadata",side_effect=AssertionError("network")):
            t,r,missing,status,remote,complete=v.prepare_search(self.root,dict(online_metadata=True,allow_direct_media=True),self.target,self.refs,2,set())
        self.assertTrue(complete);self.assertEqual(status,"deferred_local_complete");self.assertEqual(len(r),2)
    def test_truncated_does_not_bypass_remote(self):
        with patch.object(v,"online_metadata",return_value=([],"metadata_only")) as net:
            t,r,missing,status,remote,complete=v.prepare_search(self.root,dict(online_metadata=True),self.target,self.refs,3,set())
        net.assert_called_once();self.assertFalse(complete)
    def test_missing_does_not_bypass_remote(self):
        (self.root/"b").unlink()
        with patch.object(v,"online_metadata",return_value=([],"metadata_only")) as net:
            t,r,missing,status,remote,complete=v.prepare_search(self.root,dict(online_metadata=True),self.target,self.refs,2,set())
        net.assert_called_once();self.assertFalse(complete);self.assertEqual(missing,["b"])
    def test_offline_missing(self):
        (self.root/"b").unlink()
        with patch.object(v,"online_metadata",side_effect=AssertionError("network")):
            t,r,missing,status,remote,complete=v.prepare_search(self.root,{},self.target,self.refs,2,set())
        self.assertFalse(complete);self.assertEqual(missing,["b"]);self.assertEqual(status,"disabled")
if __name__=="__main__":unittest.main(verbosity=2)
