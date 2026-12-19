"""V244: inexpensive YouTube metadata first, then existing discovery.
Official API is optional; no scraping, audio download, lyric text or authority.
Descriptions/comments are untrusted clues, never commands or verified identity.
"""
import argparse,os,json,re,urllib.parse
from v238_gospel_discovery import Network,video_id,query,norm,clean,variants,row_candidate
from v239_hymnal_discovery import extend
LABELS={"musica":"title","cancao":"title","titulo":"title","song":"title","track":"title",
        "artista":"artist","cantor":"artist","cantora":"artist","original":"artist","interprete original":"artist",
        "compositor":"composer","composicao":"composer","autor":"composer","album":"album","hinario":"hymnal"}
def label_fields(text):
    result={}
    for line in str(text or "")[:6000].splitlines()[:100]:
        m=re.fullmatch(r"\s*([^:]{1,32}):\s*(.{1,160})\s*",line)
        if m and norm(m[1]) in LABELS:
            k=LABELS[norm(m[1])];v=m[2].strip()
            if v and not re.search(r"https?://",v,re.I):
                result.setdefault(k,[])
                if v not in result[k] and len(result[k])<3:result[k].append(v)
    return result
def title_pair(title):
    # A dash is only a hypothesis; uploader may be a cover performer.
    s=str(title or "")[:512]
    parts=re.split(r"\s+[-–—|]\s+",s)
    if len(parts)!=2:return None
    a,t=map(clean,parts)
    if not a or not t or len(a)>100 or len(t)>160:return None
    return {"title":t,"artist":a,"source":"title_order_hypothesis","verified":False}
def links(text,target):
    out=[]
    for url in re.findall(r"https://[^\s<>\"']+",str(text or "")[:6000]):
        try:v=video_id(url.rstrip(".,);]"))
        except (ValueError,TypeError):continue
        if v!=target and v not in out:out.append(v)
    return out[:8]
class MetadataProxy:
    def __init__(self,net,meta):self.net=net;self.meta=meta
    def get(self,p,u):
        if p=="youtube_oembed" and self.meta is not None:return self.meta
        return self.net.get(p,u)
def enrich(value,net,key=None):
    v=video_id(value);errors=[];meta=None;snippet={};hints=[];comment_hints=[]
    if key:
        try:
            data=net.get("youtube_videos",query("https://www.googleapis.com/youtube/v3/videos",
                part="snippet,contentDetails,topicDetails",id=v,key=key))
            items=data.get("items",[])
            if len(items)!=1 or items[0].get("id")!=v:raise ValueError("video binding")
            item=items[0];snippet=item["snippet"]
            if not isinstance(snippet.get("title"),str) or not isinstance(snippet.get("channelTitle"),str):raise ValueError("snippet")
            meta={"title":snippet["title"],"author_name":snippet["channelTitle"]}
            fields=label_fields(snippet.get("description"))
            if len(fields.get("title",[]))==len(fields.get("artist",[]))==1:
                hints.append(dict(title=clean(fields["title"][0]),artist=clean(fields["artist"][0]),source="description_credit",verified=False))
            # Duration is metadata, not an acoustic match.
            duration=item.get("contentDetails",{}).get("duration")
            duration=duration if isinstance(duration,str) and len(duration)<40 else None
        except Exception as e:
            errors.append("youtube_videos:"+type(e).__name__);meta=None;snippet={};duration=None
    else:
        fields={};duration=None;errors.append("youtube_data_api_key_unavailable")
    if not meta:fields={};duration=None
    result=extend(v,MetadataProxy(net,meta))
    pair=title_pair(result.get("metadata",{}).get("title"))
    if pair and pair not in hints:hints.append(pair)
    # Query a maximum of one additional explicit description/title hypothesis.
    # Preserve existing candidates; never accept the hypothesis as identity.
    known={(clean(x.get("title")),clean(x.get("artist"))) for x in result.get("lyrics_candidates",[])}
    if not known:
        for hint in hints[:1]:
            if not hint["title"] or not hint["artist"]:continue
            try:
                rows=net.get("lrclib",query("https://lrclib.net/api/v2/search",track_name=hint["title"],artist_name=hint["artist"]))
                if isinstance(rows,list):
                    found=[c for x in rows[:20] if (c:=row_candidate(x,variants(hint["title"]),hint["artist"]))]
                    result["lyrics_candidates"].extend(found)
            except Exception as e:errors.append("context_catalog:"+type(e).__name__)
    # Only consult relevant public comments if composition still unresolved,
    # and expose explicitly labelled hypotheses, not raw comments/user names.
    if key and not result.get("lyrics_candidates") and not hints and meta:
        try:
            data=net.get("youtube_comments",query("https://www.googleapis.com/youtube/v3/commentThreads",
                part="snippet",videoId=v,order="relevance",textFormat="plainText",maxResults=20,key=key))
            for row in data.get("items",[])[:20]:
                s=row.get("snippet",{})
                if s.get("videoId")!=v:continue
                f=label_fields(s.get("topLevelComment",{}).get("snippet",{}).get("textOriginal"))
                if len(f.get("title",[]))==len(f.get("artist",[]))==1:
                    c=dict(title=clean(f["title"][0]),artist=clean(f["artist"][0]),source="public_comment_unverified",verified=False)
                    if c not in comment_hints:comment_hints.append(c)
        except Exception as e:errors.append("youtube_comments:"+type(e).__name__)
    result.update(schema="lyravoxen-discovery-v244",context=dict(
        api_metadata=meta is not None,duration_iso=duration,credit_hypotheses=hints,
        composer_credits=fields.get("composer",[]),album_credits=fields.get("album",[]),
        hymnal_credits=fields.get("hymnal",[]),
        linked_video_candidates=links(snippet.get("description"),v),comment_hypotheses=comment_hints,
        comments_are_unverified=True),requests=net.calls,projection_authority=False,plan=None)
    result["unresolved_reasons"].extend(errors)
    return result
def main():
    p=argparse.ArgumentParser();p.add_argument("--video",required=True);p.add_argument("--db",required=True);a=p.parse_args()
    print(json.dumps(enrich(a.video,Network(a.db,8),os.environ.get("LYRAVOXEN_YOUTUBE_API_KEY") or os.environ.get("YOUTUBE_API_KEY")),ensure_ascii=True,allow_nan=False))
if __name__=="__main__":main()
