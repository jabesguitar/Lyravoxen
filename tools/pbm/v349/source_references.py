"""Review-only composition references. Never import lyrics or audio from links.
Known target IDs are hints, requiring current title/credit consistency.
"""
import json,re
from pathlib import Path
from v238_gospel_discovery import norm
def references(id,metadata,index=None):
    if not re.fullmatch(r"[A-Za-z0-9_-]{11}",id):return []
    if not isinstance(metadata,dict):return []
    if index is None:index=json.loads(Path(__file__).with_name("source_index.json").read_text())
    if index.get("schema")!="lyravoxen-source-index-v349":return []
    raw=norm(metadata.get("title"))
    channel=norm(metadata.get("author_name"))
    if re.search(r"\b(medley|pot pourri|mash up)\b",raw):return []
    out=[]
    for x in index["entries"]:
        if x["target_id"]!=id:continue
        title=norm(x["title"])
        if (" "+title+" ") not in (" "+raw+" "):continue
        if x.get("hymnal"):
            if not re.search(r"\bharpa(?: crista)?\b",raw+" "+channel):continue
            explicit=re.search(r"\bharpa(?: crista)?\s*(?:n(?:o)?\s*)?(\d{1,3})\b",raw)
            if explicit and int(explicit[1])!=x["number"]:continue
        else:
            # A known target ID plus matching title is a composition clue only;
            # lack of artist credit must not be promoted to confirmed identity.
            pass
        out.append(dict(title=x["title"],artist=x.get("artist"),hymnal=x.get("hymnal"),number=x.get("number"),sources=x["sources"],
            target_id=id,identity_verified=False,recording_verified=False,content_authorized=False,projection_authority=False))
    return out
