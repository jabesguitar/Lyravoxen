"""V345: reserve the first catalogue requests for exact text identity.
Only metadata candidates. No audio extraction, lyrics payload or projection.
Keep existing discovery as fallback and reuse the metadata already obtained.
"""
import re
from v238_gospel_discovery import query,video_id,row_candidate,clean,norm
from v245_vocal_reference import tidy
from v246_adaptive_search import discover as legacy

def hypotheses(meta):
    raw=str(meta.get("title",""))[:512]
    channel=tidy(meta.get("author_name",""))
    pairs=[]
    def add(t,a):
        t,a=tidy(t),tidy(a)
        if t and a and t!=a and len(t)<=160 and len(a)<=120 and (t,a) not in pairs:
            pairs.append((t,a))
    # Both orders are hypotheses; uploader is never a verified performer.
    chunks=re.split(r"\s+[-–—|]\s+",raw)
    if len(chunks)==2:
        a,b=chunks
        add(a,b);add(b,a)
    title=tidy(raw)
    if channel and (" "+channel+" ") in (" "+title+" "):
        add(re.sub(r"\b"+re.escape(channel)+r"\b"," ",title),channel)
    elif channel and len(chunks)==1:add(title,channel)
    return pairs[:3]

class ReuseMetadata:
    def __init__(self,net,meta):self.net=net;self.meta=meta
    def get(self,provider,url):
        if provider=="youtube_oembed" and self.meta is not None:return self.meta
        return self.net.get(provider,url)
    def __getattr__(self,k):return getattr(self.net,k)

def discover(value,net,key=None):
    v=video_id(value)
    meta=None;errors=[];found={};attempts=[]
    try:
        meta=net.get("youtube_oembed",query("https://www.youtube.com/oembed",url="https://www.youtube.com/watch?v="+v,format="json"))
        if not isinstance(meta,dict) or not isinstance(meta.get("title"),str):meta=None
    except Exception as exc:errors.append("v345_metadata:"+type(exc).__name__)
    if meta:
        for t,a in hypotheses(meta):
            # One search per exact hypothesis; reserve the remaining budget for legacy.
            if getattr(net,"left",0)<4:break
            attempts.append((t,a))
            try:
                rows=net.get("lrclib",query("https://lrclib.net/api/v2/search",track_name=t,artist_name=a))
                if not isinstance(rows,list):continue
                for row in rows[:20]:
                    c=row_candidate(row,[t],a)
                    if c and c["has_plain"] and not c["instrumental"]:found[c["id"]]=c
                if found:break
            except Exception as exc:errors.append("v345_text:"+type(exc).__name__);break
    a=legacy(v,ReuseMetadata(net,meta),key)
    # Preserve all legacy candidates, never silently discard conflicting texts.
    merged={x["id"]:x for x in a.get("lyrics_candidates",[])}
    merged.update(found)
    a["lyrics_candidates"]=list(merged.values())[:40]
    a["requests"]=net.calls
    a["v345_text_first"]={"attempts":len(attempts),"early_plain_candidates":len(found),"errors":errors}
    a["projection_authority"]=False;a["plan"]=None
    return a
