"""Audit both sealed selectors; keep adjudication separate from generation."""
import csv,json,hashlib
from pathlib import Path
from independent import fetch,lines_for,digest
from vocal390 import tokens
from asym393 import select
from link_lab393 import RECEIPTS
root=Path("sealed")
audit=[]
for i in range(3):
    p=root/"results"/f"{i}.json"
    assert digest(p)==RECEIPTS[i]
    d=json.loads(p.read_bytes())
    q=json.loads((root/f"{i}.proposal.json").read_bytes())
    assert q["sourceReceipt"]==digest(p) and q["pcm"]==d["pcm"] and not q["projection_authority"]
    lines=lines_for(i)
    assert digest(fetch(i,2))==q["text"]==d["text"]
    raw=select(lines,d["base"],d["current"])["rows"]
    chosen=q["review"]["rows"]
    ref=list(csv.DictReader(fetch(i,0).open(encoding="utf-8-sig",newline="")))
    assert [tokens(l) for l in lines]==[tokens(t["lyrics_line"]) for t in ref]
    def errors(rows):
        return {r["index"]:round(r["start"]-float(ref[r["index"]]["start_time"]),6) for r in rows}
    a,b=errors(raw),errors(chosen)
    delta=[(j,a.get(j),b.get(j)) for j in sorted(a.keys()|b.keys()) if a.get(j)!=b.get(j)]
    print("DELTA394",i,q["selected"],q.get("veto"),len(a),len(b),delta)
    audit.append(dict(track=q["track"],old=a,selected=b,changes=delta))
Path("audit.json").write_text(json.dumps(audit))
for key in ["old","selected"]:
    e=[abs(v) for song in audit for v in song[key].values()]
    print("AUDIT394",key,len(e),sum(v<=.5 for v in e),max(e))
# Inventory only. No annotations used for track selection.
import urllib.request
base="https://huggingface.co/api/datasets/jamendolyrics/jamendolyrics/tree/de188c963fd4539bc769b3feb83582e5a9595e36"
for suffix in ["","/subsets","/subsets/en/mp3"]:
    try:
        with urllib.request.urlopen(base+suffix,timeout=15) as stream:
            items=json.load(stream)
        print("INVENTORY394",suffix,len(items),[v["path"] for v in items[:15]])
    except OSError as ex:print("Inventory unavailable",ex)
