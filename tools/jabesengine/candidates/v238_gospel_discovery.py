"""V238 discovery-only: official metadata, bounded catalog search, no media extraction.
Never returns lyrics, timing, authority or a fabricated V236 plan.
"""
import argparse,json,re,unicodedata,urllib.parse,urllib.request,urllib.error,os,sqlite3,datetime,time
from pathlib import Path
ID=re.compile(r"[A-Za-z0-9_-]{11}\Z")
YT={"youtube.com","www.youtube.com","m.youtube.com","music.youtube.com","youtu.be"}
def video_id(value):
    if ID.fullmatch(value):return value
    u=urllib.parse.urlparse(value)
    if u.scheme!="https" or u.hostname not in YT or u.username or u.password or u.port not in (None,443):raise ValueError("invalid YouTube URL")
    parts=u.path.strip("/").split("/")
    v=parts[0] if u.hostname=="youtu.be" else urllib.parse.parse_qs(u.query).get("v",[""])[0] if u.path=="/watch" else parts[1] if len(parts)==2 and parts[0] in ("embed","shorts","live") else ""
    if not ID.fullmatch(v):raise ValueError("invalid video id")
    return v
def norm(s):
    return " ".join(re.findall(r"[a-z0-9]+",unicodedata.normalize("NFKD",str(s or "")).encode("ascii","ignore").decode().lower()))
def clean(s):
    s=norm(s)
    return re.sub(r"\s+"," ",re.sub(r"\b(?:playback|legendado|instrumental|karaoke|clipe oficial|video oficial|topic|oficial|sem voz)\b"," ",s)).strip()
def variants(title):
    words=title.split()
    if not words:return []
    first=words[0]
    # Query expansion only: never proof of identity.
    alt=first[:-1] if first.endswith("s") and len(first)>3 else first+"s"
    return list(dict.fromkeys([title," ".join([alt]+words[1:])]))
def identity(meta):
    title=clean(meta.get("title"));channel=clean(meta.get("author_name"))
    artist=""
    # Only infer credit from both title and channel; Topic/official alone is not proof.
    if channel and re.search(r"\b"+re.escape(channel)+r"\b",title):
        title=re.sub(r"\b"+re.escape(channel)+r"\b"," ",title).strip();artist=channel
    hymn=re.search(r"\b(harpa(?: crista)?|cantor cristao)\s*(?:n(?:o)?\s*)?(\d{1,3})\b",norm(meta.get("title")))
    hymnal=None
    if hymn:
        kind="harpa_crista" if hymn[1].startswith("harpa") else "cantor_cristao"
        n=int(hymn[2]);hymnal=(kind,n) if 1<=n<=(640 if kind=="harpa_crista" else 581) else None
    return title,artist,channel,hymnal
class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self,*args,**kwargs):return None
class Network:
    def __init__(self,db,budget=8):
        self.db=str(db);self.left=max(0,min(8,budget));self.calls=0;self.blocked=set()
        with sqlite3.connect(self.db,timeout=5) as c:
            c.execute("create table if not exists usage(day text,provider text,n integer,primary key(day,provider))")
    def get(self,provider,url):
        if self.left<=0 or provider in self.blocked:raise RuntimeError("budget_or_circuit")
        day=datetime.datetime.now(datetime.timezone.utc).date().isoformat()
        # Charge before network access, including failures, atomic across workers.
        with sqlite3.connect(self.db,timeout=5) as c:
            c.execute("begin immediate")
            row=c.execute("select n from usage where day=? and provider=?",(day,provider)).fetchone()
            if row and row[0]>=20:raise RuntimeError("local_daily_budget")
            c.execute("insert into usage values(?,?,1) on conflict(day,provider) do update set n=n+1",(day,provider))
        self.left-=1;self.calls+=1
        try:
            req=urllib.request.Request(url,headers={"User-Agent":"Lyravoxen-Discovery/1.0","Accept":"text/csv" if provider=="hymnary_csv" else "application/json"})
            with urllib.request.build_opener(NoRedirect()).open(req,timeout=8) as resp:
                raw=resp.read(2_000_001)
            if len(raw)>2_000_000:raise ValueError("response limit")
            return raw.decode("utf-8-sig") if provider=="hymnary_csv" else json.loads(raw)
        except Exception:
            self.blocked.add(provider);raise
def query(endpoint,**params):return endpoint+"?"+urllib.parse.urlencode(params)
def row_candidate(row,titles,artist):
    if not isinstance(row,dict):return None
    rid=row.get("id");title=clean(row.get("trackName"));credit=clean(row.get("artistName"))
    if type(rid) is not int or rid<=0 or title not in titles or not artist or credit!=artist:return None
    instrumental=row.get("instrumental")
    has_text=row.get("hasPlainLyrics") is True or bool(isinstance(row.get("plainLyrics"),str) and row["plainLyrics"].strip())
    has_lrc=row.get("hasSyncedLyrics") is True or bool(isinstance(row.get("syncedLyrics"),str) and row["syncedLyrics"].strip())
    return dict(id=rid,title=str(row.get("trackName",""))[:256],artist=str(row.get("artistName",""))[:256],
        duration=row.get("duration") if type(row.get("duration")) in (int,float) and 0<row["duration"]<=10000 else None,
        album=str(row.get("albumName",""))[:256],instrumental=instrumental is True,
        has_plain=has_text,has_lrc=has_lrc,url="https://lrclib.net/api/get/"+str(rid),
        access_status="metadata_accessible",content_authorized=False,recording_verified=False,projection_authority=False)
def discover(value,net):
    v=video_id(value);errors=[];out=dict(schema="lyravoxen-discovery-v238",playback_id=v,composition_id=None,
        identity_status="unresolved",metadata={},lyrics_candidates=[],vocal_ref_candidates=[],score_candidates=[],
        authorized_audio_candidates=[],unresolved_reasons=errors,projection_authority=False,plan=None)
    def get(provider,url):
        try:return net.get(provider,url)
        except Exception as e:errors.append(provider+":"+type(e).__name__);return None
    meta=get("youtube_oembed",query("https://www.youtube.com/oembed",url="https://www.youtube.com/watch?v="+v,format="json"))
    if not isinstance(meta,dict) or not isinstance(meta.get("title"),str):return out
    out["metadata"]={k:str(meta.get(k,""))[:512] for k in ("title","author_name")}
    title,artist,channel,hymnal=identity(meta)
    if not title:errors.append("title_unresolved");return out
    out["query_identity"]=dict(title=title,artist=artist or None,channel=channel,hymnal=hymnal)
    # No automatic identification of a title-only hino.
    if hymnal:out["hymnal_hypothesis"]=list(hymnal)
    if artist:
        names=variants(title);accepted={}
        for t in names:
            rows=get("lrclib",query("https://lrclib.net/api/v2/search",track_name=t,artist_name=artist))
            if isinstance(rows,list):
                for row in rows[:20]:
                    c=row_candidate(row,names,artist)
                    if c:accepted[c["id"]]=c
        out["lyrics_candidates"]=sorted(accepted.values(),key=lambda x:(x["instrumental"],not x["has_plain"],x["id"]))
        if accepted:out["identity_status"]="candidate_title_artist"
    else:errors.append("artist_not_independently_supported")
    # Search is optional; results are discovery candidates, never acoustic proof.
    key=os.environ.get("LYRAVOXEN_YOUTUBE_API_KEY") or os.environ.get("YOUTUBE_API_KEY")
    if key and artist:
        result=get("youtube_search",query("https://www.googleapis.com/youtube/v3/search",part="snippet",type="video",maxResults=8,q=title+" "+artist+" cantado",key=key))
        if isinstance(result,dict):
            for item in result.get("items",[])[:8]:
                if not isinstance(item,dict):continue
                vid=item.get("id",{}).get("videoId","");sn=item.get("snippet",{})
                if not isinstance(vid,str) or not ID.fullmatch(vid) or vid==v:continue
                raw=str(sn.get("title",""));cl=clean(raw)
                if re.search(r"\b(playback|instrumental|karaoke|sem voz)\b",norm(raw)):continue
                if not any(t in cl for t in variants(title)) or artist not in cl:continue
                out["vocal_ref_candidates"].append(dict(video_id=vid,title=raw[:256],url="https://youtu.be/"+vid,
                    access_status="discovered",recording_verified=False,content_authorized=False))
    elif not key:errors.append("youtube_search_key_unavailable")
    errors.extend(["authorized_recording_audio_unresolved","score_occurrences_unresolved"])
    return out
def main():
    p=argparse.ArgumentParser();p.add_argument("--video",required=True);p.add_argument("--db",required=True);p.add_argument("--budget",type=int,default=8)
    a=p.parse_args();net=Network(a.db,a.budget);result=discover(a.video,net);result["requests"]=net.calls
    print(json.dumps(result,ensure_ascii=True,allow_nan=False))
if __name__=="__main__":main()
