"""Offline replica of an ingest116 snapshot. Use a trusted private local volume.

Rebuilds the manifest and index to detect changes, requiring compatible SQLite
and ingest116 versions and space for one extra temporary index. The caller
selects a local disk (mapped drives and physical independence aren't detected).
A snapshot is complete only when manifest.json is present. No subscriptions.
"""
import argparse
import os
from pathlib import Path
import re
import shutil
import stat
import tempfile

from ingest116 import build, digest, GIB


def _directory(value, create=False):
    path = Path(value)
    if ".." in path.parts or str(path).startswith(("//", "\\\\")):
        raise ValueError("choose a local directory without parent traversal")
    path = path.absolute()
    for p in reversed([path, *path.parents]):
        try:
            info = p.lstat()
        except FileNotFoundError:
            if not create:
                raise
            p.mkdir(mode=0o700)
            info = p.lstat()
        if (not stat.S_ISDIR(info.st_mode) or getattr(info, "st_file_attributes", 0) & 1024
                or os.path.lexists(p / ".git") or
                ((p/"HEAD").is_file() and (p/"objects").is_dir() and (p/"refs").is_dir())):
            raise ValueError("links, special folders and Git repositories forbidden")
    if os.name == "posix" and (info.st_mode & 0o077 or info.st_uid != os.geteuid()):
        raise PermissionError("owner-only directory required")
    return path


def _hash(path):
    with path.open("rb") as f:
        return digest(f, maximum=256*GIB)[0]


def _copy(source, destination, expected):
    info = source.lstat()
    if (not stat.S_ISREG(info.st_mode) or info.st_nlink != 1 or
            getattr(info, "st_file_attributes", 0) & 1024):
        raise ValueError("regular unlinked file required")
    with source.open("rb") as inp, destination.open("xb") as out:
        if not os.path.samestat(info, os.fstat(inp.fileno())):
            raise ValueError("source changed")
        destination.chmod(0o600)
        actual, _ = digest(inp, out, maximum=256*GIB)
        out.flush()
        os.fsync(out.fileno())
    if actual != expected or _hash(destination) != expected:
        raise ValueError("checksum mismatch: " + source.name)


def replicate(snapshot, private_root):
    """Return new snapshot path. Refuse all existing destinations."""
    src = _directory(snapshot)
    if not re.fullmatch("[a-f0-9]{64}", src.name):
        raise ValueError("invalid snapshot ID")
    if src in Path(private_root).absolute().parents or src == Path(private_root).absolute():
        raise ValueError("destination inside snapshot")
    root = _directory(private_root, create=True)
    target = root / src.name
    target.mkdir(mode=0o700)
    try:
        with tempfile.TemporaryDirectory(dir=root) as temp:
            work = Path(temp)
            _copy(src/"original.zip", work/"original.zip", src.name)
            rebuilt = build(work, src.name, 64*GIB, 512<<20)
            (work/"original.zip").rename(target/"original.zip")
            _copy(src/"index.sqlite3", target/"index.sqlite3", rebuilt["index_sha256"])
            _copy(src/"manifest.json", work/"verified.json", _hash(work/"manifest.json"))
            (work/"verified.json").rename(target/"manifest.json")
        return target
    except BaseException:
        shutil.rmtree(target)
        raise


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("snapshot")
    parser.add_argument("private_root")
    args = parser.parse_args()
    print(replicate(args.snapshot, args.private_root).name)
