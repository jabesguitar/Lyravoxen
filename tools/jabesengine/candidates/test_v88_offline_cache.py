"""Network-free regression for offline reuse of already verified media."""
import hashlib,pathlib,tempfile,unittest
from unittest.mock import patch
from v79_media_resolution import resolve_asset,resolve_candidates
class OfflineCache(unittest.TestCase):
    def setUp(self):
        self.tmp=tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.root=pathlib.Path(self.tmp.name).resolve()
        self.cache=self.root/"media-cache";self.cache.mkdir()
        self.data=b"synthetic identity fixture, not acoustic evidence"
        self.digest=hashlib.sha256(self.data).hexdigest()
        self.dst=self.cache/(self.digest+".media")
        self.entry=dict(id="vocal",authorized=True,sha256=self.digest)
        p=patch("v79_media_resolution.urllib.request.build_opener",side_effect=AssertionError("unexpected network"))
        p.start();self.addCleanup(p.stop)
    def test_verified_offline(self):
        self.dst.write_bytes(self.data)
        item=resolve_asset(self.root,self.entry,set(),False)
        self.assertEqual(self.root/item["path"],self.dst)
    def test_corrupt_offline(self):
        self.dst.write_bytes(b"wrong bytes")
        with self.assertRaises(ValueError):resolve_asset(self.root,self.entry,set(),False)
    def test_missing_offline(self):
        with self.assertRaises(ValueError):resolve_asset(self.root,self.entry,set(),False)
    def test_authorization_required(self):
        self.dst.write_bytes(self.data)
        with self.assertRaises(ValueError):resolve_asset(self.root,dict(self.entry,authorized=False),set(),False)
    def test_symlink_rejected(self):
        other=self.root/"other";other.write_bytes(self.data);self.dst.symlink_to(other)
        with self.assertRaises(ValueError):resolve_asset(self.root,self.entry,set(),False)
    def test_cache_directory_symlink_rejected(self):
        self.cache.rmdir();other=self.root/"elsewhere";other.mkdir();self.cache.symlink_to(other,target_is_directory=True)
        (other/self.dst.name).write_bytes(self.data)
        with self.assertRaises(ValueError):resolve_asset(self.root,self.entry,set(),False)
    def test_parallel_catalogue_resolution(self):
        self.dst.write_bytes(self.data)
        t=self.root/"target";t.write_bytes(b"target")
        target=dict(id="t",path="target",authorized=True,sha256=hashlib.sha256(b"target").hexdigest())
        alternate=b"other reference";d=hashlib.sha256(alternate).hexdigest()
        (self.cache/(d+".media")).write_bytes(alternate)
        refs=[self.entry,dict(id="r2",authorized=True,sha256=d),dict(id="missing",authorized=True,sha256="0"*64)]
        _,good,bad=resolve_candidates(self.root,target,refs,set(),False)
        self.assertEqual([r["id"] for r in good],["vocal","r2"])
        self.assertEqual(bad,["missing"])
    def test_valid_local_path_unchanged(self):
        p=self.root/"local";p.write_bytes(self.data)
        self.assertEqual(resolve_asset(self.root,dict(self.entry,path="local"),set(),False)["path"],"local")
if __name__=="__main__":unittest.main(verbosity=2)
