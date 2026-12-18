"""Optional metadata-only LRCLIB discovery. No automatic lyrics promotion."""
import json
import re
from urllib.parse import urlencode
from urllib.request import Request,urlopen
from unicodedata import normalize


def key(s):
    return re.sub(r"[^a-z0-9]+"," ",normalize("NFKD",s).encode("ascii","ignore").decode().lower()).strip()


def shortlist(rows,title,artist,seconds):
    hits=[]
    for row in rows:
        if not isinstance(row,dict) or row.get("instrumental") is not False:
            continue
        if not row.get("syncedLyrics") or not row.get("duration"):
            continue
        if key(row.get("trackName") or "")!=key(title) or key(row.get("artistName") or "")!=key(artist):
            continue
        if abs(float(row["duration"])-seconds)<=2:
            hits.append(row["id"])
    return dict(candidates=hits,unique=len(hits)==1,automaticProjection=False)


def search(title,artist):
    if not key(title) or not key(artist):
        raise ValueError("missing public track metadata")
    url="https://lrclib.net/api/search?"+urlencode(dict(track_name=title,artist_name=artist))
    request=Request(url,headers={"User-Agent":"JABESENGINE/1.0 (https://github.com/jabesguitar/Lyravoxen)"})
    with urlopen(request,timeout=12) as res:
        rows=json.loads(res.read(2000000))
    if not isinstance(rows,list):
        raise ValueError("unexpected API response")
    return rows
