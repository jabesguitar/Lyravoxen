"""Process an explicitly selected private inbox once. No account or network access."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import tempfile
from economy116 import compact
from ingest116 import ingest

def process(inbox, vault):
    src,root=Path(inbox),Path(vault)
    if src.is_symlink() or root.is_symlink() or not src.is_dir():
        raise ValueError("real folders required")
    src,root=src.resolve(),root.resolve()
    if src==root or any((p/".git").exists() for d in (src,root) for p in [d,*d.parents]):
        raise ValueError("keep separate folders outside Git")
    root.mkdir(mode=0o700,parents=True,exist_ok=True)
    if os.name=="posix" and (root.stat().st_mode & 0o077 or root.stat().st_uid!=os.geteuid()):
        raise PermissionError("private vault required")
    for file in sorted(src.iterdir()):
        suffix=file.suffix.lower()
        if file.is_symlink() or not file.is_file() or suffix not in (".zip",".log",".txt"):
            continue
        key=hashlib.sha256(os.fsencode(file)).hexdigest()
        try:
            if suffix==".zip":
                folder,stats=ingest(file,root/"exports")
                yield dict(key=key,archive=folder.name,stats=stats)
            else:
                pointer=root/(key+".json")
                previous=json.loads(pointer.read_text())["sha256"] if pointer.exists() else None
                preview,stats=compact(file,root/"logs",previous=previous)
                if stats["mode"]!="unchanged":
                    with tempfile.NamedTemporaryFile(dir=root,delete=False) as f:
                        f.write(json.dumps(dict(**stats,preview=preview.decode())).encode())
                    os.replace(f.name,pointer)
                yield dict(key=key,**stats)
        except Exception as exc:
            yield dict(key=key,error=type(exc).__name__)

if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("inbox")
    parser.add_argument("vault")
    args=parser.parse_args()
    failed=False
    for row in process(args.inbox,args.vault):
        print(json.dumps(row))
        failed |= "error" in row
    raise SystemExit(int(failed))
