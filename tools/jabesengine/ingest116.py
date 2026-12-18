"""JABESMEMORY offline. Copies a supplied export ZIP into private local storage.
Never extracts or executes attachments. No network, no background access to chats.
Python 3.11+ with SQLite FTS5. Use a private directory outside projects.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import sqlite3
import stat
import tempfile
import zipfile

PART = re.compile(r"(?:^|/)conversations(?:[-_]\d+)?\.json$", re.I)
GIB = 1 << 30


def digest(stream, target=None, maximum=64*GIB):
    h, size = hashlib.sha256(), 0
    for chunk in iter(lambda: stream.read(1 << 20), b""):
        size += len(chunk)
        if size > maximum:
            raise ValueError("size limit exceeded")
        h.update(chunk)
        if target is not None:
            target.write(chunk)
    return h.hexdigest(), size


def validate(info):
    name = info.orig_filename
    if (name != info.filename or ":" in name or "\\" in name or
            any(ord(c)<32 for c in name) or
            any(p in ("", ".", "..") for p in name.rstrip("/").split("/"))):
        raise ValueError("unsafe ZIP name")
    if info.flag_bits & 1 or stat.S_IFMT(info.external_attr >> 16) not in (
            0, stat.S_IFREG, stat.S_IFDIR):
        raise ValueError("encrypted or special ZIP member")


def encode(value):
    return json.dumps(value, ensure_ascii=True, separators=(",", ":"))


def strings(value):
    if isinstance(value, str):
        yield value
    elif isinstance(value, dict):
        for item in value.values():
            yield from strings(item)
    elif isinstance(value, list):
        for item in value:
            yield from strings(item)


def add_part(db, part, data, stats):
    if isinstance(data, dict):
        data = data.get("conversations", [data])
    if not isinstance(data, list):
        raise ValueError("unknown conversation format")
    for pos, conv in enumerate(data):
        mapping = conv.get("mapping")
        if not isinstance(mapping, dict):
            raise ValueError("missing conversation tree")
        title = conv.get("title") or ""
        chat_id = conv.get("id") or conv.get("conversation_id")
        cursor = db.execute("INSERT INTO chats VALUES(NULL,?,?,?,?,?)",
                             (chat_id,title,part,pos,conv.get("current_node")))
        chat = cursor.lastrowid
        stats["chats"] += 1
        for key, node in mapping.items():
            message = node.get("message")
            parent = node.get("parent")
            children = node.get("children") or []
            role = ((message or {}).get("author") or {}).get("role")
            missing = sum(ref not in mapping for ref in [parent,*children] if ref is not None)
            stats["unresolved_edges"] += missing
            stats["nodes"] += 1
            db.execute("INSERT INTO nodes VALUES (?,?,?,?,?,?,?)",
                       (chat,key,parent,encode(children),role,(message or {}).get("create_time"),encode(node)))
            if message is not None:
                stats["messages"] += 1
                db.execute("INSERT INTO lookup VALUES(?,?,?,?)",
                           (title,"\n".join(strings(message.get("content"))),chat,key))


def build(folder, sha, max_total, max_part):
    stats = dict(chats=0,nodes=0,messages=0,unresolved_edges=0,parts=0)
    members = []
    db = sqlite3.connect(folder/"index.sqlite3")
    try:
        db.executescript("""
        PRAGMA temp_store=MEMORY;
        CREATE TABLE chats (chat INTEGER PRIMARY KEY, original_id TEXT, title TEXT,
                            part TEXT, position INTEGER, current_node TEXT);
        CREATE TABLE nodes (chat INTEGER, node TEXT, parent TEXT, children_json TEXT,
                            role TEXT, created REAL, raw_json TEXT, PRIMARY KEY(chat,node));
        CREATE VIRTUAL TABLE lookup USING fts5(title, body, chat UNINDEXED, node UNINDEXED);
        """)
        with zipfile.ZipFile(folder/"original.zip") as z:
            if len(z.infolist()) > 250000:
                raise ValueError("too many ZIP entries")
            used, names = 0, set()
            for item in z.infolist():
                validate(item)
                name = item.filename
                if name in names:
                    raise ValueError("duplicate ZIP member")
                names.add(name)
                if item.file_size > max_total-used or (PART.search(name) and item.file_size > max_part):
                    raise ValueError("export exceeds configured limits")
                with z.open(item) as f:
                    checksum,length = digest(f,maximum=max_total-used)
                if length != item.file_size:
                    raise ValueError("incomplete ZIP member")
                used += length
                members.append(dict(path=name,bytes=length,sha256=checksum))
            for name in sorted(names):
                if PART.search(name):
                    add_part(db,name,json.loads(z.read(name)),stats)
                    stats["parts"] += 1
        if not stats["parts"]:
            raise ValueError("no conversations JSON found")
        db.commit()
    finally:
        db.close()
    with (folder/"index.sqlite3").open("rb") as f:
        index_hash,_ = digest(f,maximum=256*GIB)
    manifest = dict(format=1,source="supplied ZIP only",archive_sha256=sha,
                    index_sha256=index_hash,stats=stats,members=members)
    (folder/"manifest.json").write_text(encode(manifest),encoding="utf-8")
    return manifest


def ingest(source, private_root, max_total=64*GIB, max_part=512<<20):
    source, root = Path(source), Path(private_root)
    if source.is_symlink() or not source.is_file() or root.is_symlink():
        raise ValueError("regular ZIP and private directory required")
    root = root.resolve()
    if any((p/".git").exists() for p in [root,*root.parents]):
        raise ValueError("keep personal archives outside Git")
    root.mkdir(mode=0o700,parents=True,exist_ok=True)
    if os.name == "posix" and (root.stat().st_mode & 0o077 or root.stat().st_uid != os.geteuid()):
        raise PermissionError("choose an owner-only directory")
    stage = Path(tempfile.mkdtemp(prefix=".import-",dir=root))
    try:
        with source.open("rb") as inp, (stage/"original.zip").open("xb") as out:
            sha,_ = digest(inp,out,maximum=max_total+(128<<20))
        destination = root/sha
        if destination.is_symlink():
            raise ValueError("unexpected symlink")
        if destination.exists():
            manifest = json.loads((destination/"manifest.json").read_text(encoding="utf-8"))
            for filename,expected in (("original.zip",sha),("index.sqlite3",manifest["index_sha256"])):
                with (destination/filename).open("rb") as f:
                    if digest(f,maximum=256*GIB)[0]!=expected:
                        raise ValueError("previous archive damaged")
            if manifest["archive_sha256"] != sha:
                raise ValueError("previous manifest damaged")
            return destination,manifest["stats"]
        manifest = build(stage,sha,max_total,max_part)
        for path in stage.iterdir():
            path.chmod(0o600)
        stage.rename(destination)
        stage = None
        return destination,manifest["stats"]
    finally:
        if stage is not None:
            shutil.rmtree(stage)


def context(snapshot, phrase, limit=5):
    """Find a message and return root-to-hit node keys, retaining sibling links."""
    if not phrase.strip() or not 1 <= limit <= 50:
        raise ValueError("non-empty phrase and limit 1..50 required")
    db = sqlite3.connect((Path(snapshot)/"index.sqlite3").resolve().as_uri()+"?mode=ro",uri=True)
    try:
        query = '"'+phrase.replace('"','""')+'"'
        hits = db.execute("""SELECT chat,node,title,snippet(lookup,1,'[',']','…',24)
                             FROM lookup WHERE lookup MATCH ? ORDER BY rank LIMIT ?""",(query,limit))
        found=[]
        for chat,node,title,snippet in hits:
            trail, seen = [],set()
            while node is not None and node not in seen:
                seen.add(node)
                row = db.execute("SELECT parent,role,created,children_json FROM nodes WHERE chat=? AND node=?",
                                 (chat,node)).fetchone()
                if not row:
                    break
                trail.append(dict(node=node,role=row[1],created=row[2],children=json.loads(row[3])))
                node=row[0]
            found.append(dict(chat=chat,title=title,snippet=snippet,path=trail[::-1],incomplete=node is not None))
        return found
    finally:
        db.close()


if __name__=="__main__":
    cli=argparse.ArgumentParser()
    cli.add_argument("zip_file")
    cli.add_argument("private_directory")
    cli.add_argument("--find",help="optional local search; output can contain personal data")
    args=cli.parse_args()
    snapshot,stats=ingest(args.zip_file,args.private_directory)
    print(encode(dict(snapshot=snapshot.name,stats=stats)))
    if args.find:
        print(encode(context(snapshot,args.find)))
