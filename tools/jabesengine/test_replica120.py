import json
import os
from pathlib import Path
import tempfile
import unittest
import zipfile

from ingest116 import context, ingest
from replica120 import replicate


class ReplicaTests(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.home = Path(tmp.name).resolve()
        self.dest = self.home / "backup"
        msg = dict(author=dict(role="user"), content=dict(parts=["música"]))
        with zipfile.ZipFile(self.home/"in.zip", "w") as out:
            out.writestr("conversations.json", json.dumps([dict(mapping={"x":dict(message=msg)})]))
            out.writestr("attachment.bin", b"synthetic")
        self.src, _ = ingest(self.home/"in.zip", self.home/"source")

    def test_copy_and_search(self):
        target = replicate(self.src, self.dest)
        self.assertEqual(target, self.dest/self.src.name)
        for child in self.src.iterdir():
            self.assertEqual(child.read_bytes(), (target/child.name).read_bytes())
        self.assertEqual(len(context(target,"música")), 1)
        with self.assertRaises(FileExistsError):
            replicate(self.src, self.dest)
        self.assertEqual(len(context(target,"música")), 1)

    def test_empty_target_preserved(self):
        self.dest.mkdir(mode=0o700)
        (self.dest/self.src.name).mkdir()
        with self.assertRaises(FileExistsError):
            replicate(self.src, self.dest)
        self.assertEqual(list((self.dest/self.src.name).iterdir()), [])

    def test_corruption_and_cleanup(self):
        for child in self.src.iterdir():
            with self.subTest(name=child.name):
                raw = child.read_bytes()
                child.write_bytes(raw+b" ")
                with self.assertRaises(ValueError):
                    replicate(self.src, self.dest)
                self.assertEqual(list(self.dest.iterdir()), [])
                child.write_bytes(raw)

    def test_git_and_nested(self):
        (self.home/".git").touch()
        with self.assertRaises(ValueError):
            replicate(self.src, self.dest)
        (self.home/".git").unlink()
        with self.assertRaises(ValueError):
            replicate(self.src, self.src/"nested")
        self.dest.mkdir(mode=0o700)
        (self.dest/".git").mkdir()
        with self.assertRaises(ValueError):
            replicate(self.src, self.dest/"nested")

    @unittest.skipUnless(os.name=="posix","POSIX permissions")
    def test_permissions(self):
        self.dest.mkdir()
        self.dest.chmod(0o755)
        with self.assertRaises(PermissionError):
            replicate(self.src, self.dest)

    @unittest.skipUnless(os.name=="posix","requires link privileges")
    def test_links(self):
        alias = self.home/"alias"
        alias.symlink_to(self.home, target_is_directory=True)
        with self.assertRaises(ValueError):
            replicate(self.src, alias/"backup")
        link = self.src/"index.sqlite3"
        other = self.home/"other"
        link.rename(other)
        link.symlink_to(other)
        with self.assertRaises(ValueError):
            replicate(self.src, self.dest)
        link.unlink()
        os.link(other,link)
        with self.assertRaises(ValueError):
            replicate(self.src, self.dest)


if __name__ == "__main__":
    unittest.main()
