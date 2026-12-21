"""V350 source-guided text discovery, advisory only.
Use previously researched composition hints, exact catalogue credits and explicit
hymn identity. Preserve all legacy metadata and vocal search; no lyric payload,
media capture, automatic timing or projection.
"""
import re,json
from pathlib import Path
from v238_gospel_discovery import norm,clean,query,row_candidate,video_id
from v345_text_first import hypotheses
from v246_adaptive_search import discover as legacy
from v346_selective_text import discover as previous
INDEX=Path(__file__).with_name("source_index.json")
def hymn_number(raw):
    s=norm(raw)
    patterns=(r"\bharpa(?: crista)?\s*(?:n(?:o)?\s*)?(\d{1,3})\b",
              r"\b(\d{1,3})\s+harpa(?: crista)?\b")
    numbers={int(n) for p in patterns for n in re.findall(p,s)}
    return next(iter(numbers)) if len(numbers)==1 and 1<=next(iter(numbers))<=640 else None
def source_hint(id,meta,index):
    raw=norm(meta.get("title"));channel=norm(meta.get("author_name"))
    if re.search(r"\b(medley|pot pourri|mash up)\b",raw):return None
    for x in index["entries"]:
        if x["target_id"]!=id:continue
        t=norm(x["title"])
        if " "+t+" " not in " "+raw+" ":continue
        if x.get("hymnal"):
            if not re.search(r"\bharpa(?: crista)?\b",raw+" "+channel) or hymn_number(raw)!=x["number"]:continue
        else:
            # Bound to known target ID, exact composition words and either the
            # documented artist or an otherwise uncredited title/format label.
            artist=norm(x["artist"])
            remainder=re.sub(r"\b"+re.escape(t)+r"\b"," ",raw)
            remainder=re.sub(r"\b"+re.escape(artist)+r"\b"," ",remainder)
            remainder=re.sub(r"\b(?:lyric|liryc|lyrics|video|playback|play back|oficial|official|instrumental|karaoke|legendado)\b"," ",remainder)
            if remainder.strip():continue
        return x
    return None
def hymn_candidate(z,h):
    if not isinstance(z,dict):return None
    title=clean(z.get("trackName"));artist=clean(z.get("artistName"));album=norm(z.get("albumName"))
    if not artist:return None
    # The title must be the exact hymn title, optionally surrounded by a
    # matching explicit number and hymnal label; arbitrary other words fail.
    number=hymn_number(title)
    if number is not None and number!=h["number"]:return None
    if title!=clean(h["title"]):
        stripped=re.sub(r"\bharpa(?: crista)?\b"," ",title)
        stripped=re.sub(r"\b0*"+str(h["number"])+r"\b"," ",stripped)
        if " ".join(stripped.split())!=clean(h["title"]):return None
    # Title-only homonyms are never accepted. Require explicit hymnal credit.
    if not re.search(r"\bharpa(?: crista)?\b",artist+" "+album+" "+title):return None
    return row_candidate(z,[title],artist)
def discover(value,net,key=None,index=None):
    v=video_id(value)
    if index is None:index=json.loads(INDEX.read_text(encoding="utf8"))
    if not any(x["target_id"]==v for x in index["entries"]):return previous(v,net,key)
    a=legacy(v,net,key)
    prior=net.calls;a["requests"]=prior;a["text_requests"]=0
    a["v350_source"]=dict(hint=False,attempts=0,found=0)
    if any(x.get("has_plain") and not x.get("instrumental") for x in a.get("lyrics_candidates",[])):return a
    if index is None:index=json.loads(INDEX.read_text(encoding="utf8"))
    hint=source_hint(v,a.get("metadata",{}),index)
    hs=hypotheses(a.get("metadata",{}))
    params=[]
    if hint:
        a["v350_source"]["hint"]=True
        if hint.get("hymnal"):
            params.append(dict(track_name=hint["title"],artist_name="Harpa Cristã"))
            params.append(dict(track_name=hint["title"]))
        else:
            params.append(dict(track_name=hint["title"],artist_name=hint["artist"]))
            params.append(dict(q=hint["title"]+" "+hint["artist"]))
    else:
        params=[dict(track_name=t,artist_name=artist) for t,artist in hs[:2]]
    old=net.left;net.left=2;found={}
    try:
        for p in params[:2]:
            if net.left<=0:break
            a["v350_source"]["attempts"]+=1
            try:
                rows=net.get("lrclib",query("https://lrclib.net/api/search",**p))
                if not isinstance(rows,list):continue
                for z in rows[:80]:
                    if hint and hint.get("hymnal"):c=hymn_candidate(z,hint)
                    elif hint:c=row_candidate(z,[clean(hint["title"])],clean(hint["artist"]))
                    else:c=row_candidate(z,[clean(p["track_name"])],clean(p["artist_name"]))
                    if c and c["has_plain"] and not c["instrumental"]:found[c["id"]]=c
                if found:break
            except Exception as e:
                a["unresolved_reasons"].append("v350_source:"+type(e).__name__);break
    finally:net.left=old
    merged={x["id"]:x for x in a.get("lyrics_candidates",[])}
    merged.update(found);a["lyrics_candidates"]=list(merged.values())[:40]
    a["text_requests"]=net.calls-prior;a["v350_source"]["found"]=len(found)
    return a
