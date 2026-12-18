"""Offline incremental review. Retain originals and the vault privately.
Use a separate UTF-8 log or transcript per stream. No network or model calls.
The preview may include sensitive data. Its byte budget is not a token estimate.
"""
import argparse
import gzip
import hashlib
import json
import os
from pathlib import Path
import re
import tempfile


ERROR = re.compile(r"erro(r)?|falh|fail|exception|traceback|timeout|bloque|cr[ií]tic", re.I)
ANCHOR = re.compile(r"https?://|\b[0-9a-f]{7,64}\b|#\d+|\bV\d+\b|"
                    r"\b(?:id|sha\d*|anchor|âncora|checkpoint|decis[aã]o|pendente)\b", re.I)
STAMP = re.compile(r"\d{1,2}:\d\d(?::\d\d)?|\d{4}-\d\d-\d\d|\d\d/\d\d/\d{4}")


def digest(data):
    return hashlib.sha256(data).hexdigest()


def _put(path, payload):
    """Publish a complete immutable file. A collision must never replace a file."""
    with tempfile.NamedTemporaryFile(dir=path.parent, delete=False) as f:
        temp = Path(f.name)
        try:
            f.write(payload)
            f.flush()
            os.fsync(f.fileno())
        except BaseException:
            f.close()
            temp.unlink()
            raise
    try:
        try:
            os.link(temp, path)
        except FileExistsError:
            if path.is_symlink() or path.read_bytes() != payload:
                raise ValueError("vault collision or corruption")
    finally:
        temp.unlink()


def restore(vault, sha):
    if not re.fullmatch("[0-9a-f]{64}", sha):
        raise ValueError("invalid SHA-256")
    path = Path(vault) / (sha + ".gz")
    if path.is_symlink():
        raise ValueError("vault links are not supported")
    raw = gzip.decompress(path.read_bytes())
    if digest(raw) != sha:
        raise ValueError("archive SHA-256 mismatch")
    return raw


def _ranges(numbers):
    ranges = []
    for n in numbers:
        if ranges and n == ranges[-1][1]+1:
            ranges[-1][1] = n
        else:
            ranges.append([n,n])
    return ranges


def _priority(line):
    if ERROR.search(line):
        return 0
    if re.search(r"\b(?:[QV]\d{2,}(?:_[A-Z0-9_]+)?|JABESENGINE_[A-Z0-9_]+)\s",line):
        return 1
    if ANCHOR.search(line):
        return 2
    if STAMP.search(line):
        return 3
    return 4


def compact(source, vault, budget=4096, previous=None):
    """Return a bounded byte preview and separate accounting metadata.

    The SHA identifies the complete current snapshot, including omitted lines.
    Only exact byte prefixes count as continued streams. Changes to an unfinished
    line include the full corrected line in the delta. Rotated logs start afresh.
    """
    if budget < 160:
        raise ValueError("budget must be at least 160 bytes")
    root = Path(vault)
    if root.is_symlink():
        raise ValueError("use a private, non-symlink vault")
    root.mkdir(parents=True, mode=0o700, exist_ok=True)
    raw = Path(source).read_bytes()
    sha = digest(raw)
    archive = root / (sha + ".gz")
    if archive.exists():
        if restore(root, sha) != raw:
            raise ValueError("archive differs from source")
    else:
        _put(archive, gzip.compress(raw, compresslevel=6, mtime=0))
    mode, offset = "full", 0
    if previous is not None:
        prior = restore(root, previous)
        if prior == raw:
            mode, offset = "unchanged", len(raw)
        elif raw.startswith(prior):
            mode, offset = "append", prior.rfind(b"\n")+1
        else:
            mode = "reset"

    # Exact duplicate lines alone are grouped. Retain every occurrence's
    # original line number, including different timestamps, hashes and links.
    groups = {}
    first = raw.count(b"\n",0,offset)+1
    for n, line in enumerate(raw[offset:].split(b"\n"), first):
        if line:
            groups.setdefault(line, []).append(n)
    rows = []
    for line, numbers in groups.items():
        text = line.decode("utf-8", errors="backslashreplace").rstrip("\r")
        rows.append({"line":numbers[0], "count":len(numbers), "ranges":_ranges(numbers),
                     "sha256":digest(line), "priority":_priority(text)})
    index = {"schema":1, "sha256":sha, "previous":previous, "mode":mode,
             "offset":offset, "rows":rows}
    encoded = json.dumps(index, separators=(",",":"), sort_keys=True).encode()
    index_name = digest(encoded) + ".json"
    _put(root / index_name, encoded)

    lines = list(groups)
    order = sorted(range(len(rows)), key=lambda i:(rows[i]["priority"], -rows[i]["line"]))
    head = f"sha256={sha} mode={mode} unique={len(rows)}"
    reserved = len((head+f" omitted={len(rows)}\n").encode())
    remaining = budget-reserved
    if remaining < 0:
        raise ValueError("budget insufficient for provenance")
    chosen = {}
    for i in order:
        r = rows[i]
        line = lines[i].decode("utf-8", errors="backslashreplace").rstrip("\r")
        entry = (f"L{r['line']} x{r['count']} " + json.dumps(line, ensure_ascii=False) + "\n").encode()
        if len(entry) <= remaining:
            chosen[i] = entry
            remaining -= len(entry)
    omitted = len(rows)-len(chosen)
    header = (head+f" omitted={omitted}\n").encode()
    preview = header + b"".join(chosen[i] for i in sorted(chosen))
    stats = {"sha256":sha, "mode":mode, "source_bytes":len(raw),
             "delta_bytes":len(raw)-offset, "preview_bytes":len(preview),
             "archive_bytes":archive.stat().st_size, "index_bytes":len(encoded),
             "index":index_name, "unique":len(rows), "omitted":omitted,
             "omitted_results":sum(r["priority"]==1 and i not in chosen for i,r in enumerate(rows)),
             "omitted_errors":sum(r["priority"]==0 and i not in chosen
                                  for i,r in enumerate(rows))}
    return preview, stats


def main():
    import sys
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source",type=Path)
    parser.add_argument("vault",type=Path)
    parser.add_argument("--budget",type=int,default=4096)
    parser.add_argument("--previous",help="SHA-256 of the last archived source")
    args = parser.parse_args()
    preview,stats = compact(args.source,args.vault,args.budget,args.previous)
    sys.stdout.buffer.write(preview)
    print(json.dumps(stats),file=sys.stderr)


if __name__=="__main__":
    main()
