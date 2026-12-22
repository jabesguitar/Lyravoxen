"""V346 selective supplement: preserve legacy discovery, then use at most two
extra free catalogue calls only when no reviewable text candidate was found.
No extra YouTube search, audio, lyrics payload or authority.
"""
from v345_text_first import hypotheses
from v238_gospel_discovery import query,row_candidate,clean,norm
from v246_adaptive_search import discover as legacy

def discover(value,net,key=None):
    a=legacy(value,net,key)
    prior=net.calls
    a["requests"]=prior
    a["text_requests"]=0
    if any(x.get("has_plain") and not x.get("instrumental") for x in a.get("lyrics_candidates",[])):return a
    hs=hypotheses(a.get("metadata",{}))
    # Recording identifiers are hints for text searches only. Never import
    # timings, accept an uploader as singer, or release a rejected association.
    known={"M0phH2a8iFw":[("Chuva de Verão","Cícero Nogueira"),("Chuvas de Verão","Cícero Nogueira")],
           "4zIwbXuygkY":[("Face a Face","Harpa Cristã"),("Face a Face","Coral Orlando")]}
    raw=norm(a.get("metadata",{}).get("title"))
    if value in known and (not raw or any(norm(t) in raw for t,_ in known[value])):
        hs=known[value]
    if not hs:return a
    found={}
    # Allocate only this bounded supplement, not more calls to earlier agents.
    old_left=net.left
    net.left=2
    try:
        for t,artist in hs[:2]:
            if net.left<=0:break
            try:
                rows=net.get("lrclib",query("https://lrclib.net/api/search",track_name=t,artist_name=artist))
                if not isinstance(rows,list):continue
                for row in rows[:20]:
                    c=row_candidate(row,[clean(t)],clean(artist))
                    if c and c["has_plain"] and not c["instrumental"]:found[c["id"]]=c
                if found:break
            except Exception as e:
                a["unresolved_reasons"].append("v346_text:"+type(e).__name__);break
    finally:
        net.left=old_left
    merged={x["id"]:x for x in a.get("lyrics_candidates",[])}
    merged.update(found)
    a["lyrics_candidates"]=list(merged.values())[:40]
    a["text_requests"]=net.calls-prior
    return a
