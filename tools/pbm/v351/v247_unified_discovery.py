"""V247: one bounded worker for V239/V241/V244/V245/V246.
Discovery only; V242/V243 acoustic observations must be qualified separately.
No media extraction, lyrics payload, automatic plan or projection authority.
"""
import argparse,json,sqlite3,hashlib,time,os
from v238_gospel_discovery import Network,video_id,query
from source_guided_text import discover
from v248_visual_supervisor import coordinate,Binding
SCHEMA="lyravoxen-discovery-v247"
def validate(a,v):
    if not isinstance(a,dict) or a.get("schema")!=SCHEMA or a.get("playback_id")!=v or a.get("composition_id") is not None or a.get("plan") is not None or a.get("projection_authority") is not False:raise ValueError("scope")
    for k in ("lyrics_candidates","hymnal_candidates","vocal_ref_candidates","discography_candidates","discography_pairs"):
        rows=a.get(k)
        if not isinstance(rows,list) or len(rows)>40:raise ValueError("inventory")
        for c in rows:
            if not isinstance(c,dict) or c.get("recording_verified") is not False:raise ValueError("recording")
            if k=="discography_pairs":
                if c.get("projection_authority") is not False:raise ValueError("pair authority")
            elif c.get("content_authorized") is not False:raise ValueError("authorization")
    agent=a.get("adaptive_agent")
    if not isinstance(agent,dict) or agent.get("identity_verified") is not False:raise ValueError("identity")
    if not isinstance(agent.get("planned_queries"),list) or len(agent["planned_queries"])>32:raise ValueError("queries")
    if type(a.get("requests")) is not int or not 0<=a["requests"]<=8:raise ValueError("budget")
    if type(a.get("text_requests",0)) is not int or not 0<=a.get("text_requests",0)<=2:raise ValueError("text budget")
    return a
class Cache:
    def __init__(self,path):
        self.path=str(path)
        with sqlite3.connect(self.path,timeout=5) as c:
            c.execute("create table if not exists discovery_v351(id text, mode text, expires integer,payload text,digest text, primary key(id,mode))")
    def get(self,v,mode):
        with sqlite3.connect(self.path,timeout=5) as c:
            row=c.execute("select expires,payload,digest from discovery_v351 where id=? and mode=?",(v,mode)).fetchone()
        if not row or row[0]<time.time() or len(row[1])>500000 or hashlib.sha256(row[1].encode()).hexdigest()!=row[2]:return None
        try:return validate(json.loads(row[1]),v)
        except (ValueError,TypeError):return None
    def put(self,v,mode,a):
        s=json.dumps(validate(a,v),ensure_ascii=True,allow_nan=False,separators=(",",":"))
        if len(s)>500000:raise ValueError("size")
        # Keep partial/failed searches short-lived, especially when API unavailable.
        usable=any(r.get("has_plain") and not r.get("instrumental") for r in a["lyrics_candidates"])
        ttl=600 if usable and not a.get("failure_codes") else 120
        with sqlite3.connect(self.path,timeout=5) as c:
            c.execute("insert or replace into discovery_v351 values(?,?,?,?,?)",(v,mode,int(time.time()+ttl),s,hashlib.sha256(s.encode()).hexdigest()))
def run(value,net,cache,key=None):
    v=video_id(value);mode="api" if key else "public"
    mode+=":412"
    if getattr(net,"metadata_id",None)==v:
        mode+=":432:"+hashlib.sha256(json.dumps(net.metadata,sort_keys=True).encode()).hexdigest()
    a=cache.get(v,mode)
    if a is not None:
        a["cache_hit"]=True;a["requests"]=0;a["text_requests"]=0
        a["agent_coordination"]=coordinate(Binding(v,"discovery_only","unbound"),discovery=a)
        return a
    a=discover(v,net,key);a["schema"]=SCHEMA;a["cache_hit"]=False
    a["failure_codes"]=list(dict.fromkeys(getattr(net,"failures",[])))[:12]
    # No evidence of absence is manufactured from a title or an empty search.
    a["observation_status"]={"visual":"unknown","voice":"unknown","melody":"unknown","timing":"unverified"}
    # Deduplicate candidate rows by ID before crossing process boundary.
    for field,identity in (("lyrics_candidates","id"),("vocal_ref_candidates","video_id"),("discography_candidates","track_id")):
        items=a.get(field,[]);seen=set();kept=[]
        for item in items:
            k=item.get(identity)
            if k is not None and k not in seen:seen.add(k);kept.append(item)
        a[field]=kept[:40]
    a["agent_coordination"]=coordinate(Binding(v,"discovery_only","unbound"),discovery=a)
    validate(a,v);cache.put(v,mode,a)
    return a
class FieldNetwork(Network):
    def bind(self,v,raw):
        if not raw:return
        data=json.loads(raw)
        if not isinstance(data,dict) or data.get("video")!=v or video_id(v)!=v:raise ValueError("metadata binding")
        meta={k:data.get(k) for k in ("title","author_name")}
        if not all(isinstance(s,str) and len(s)<=512 for s in meta.values()) or not meta["title"].strip():raise ValueError("metadata")
        self.metadata_id=v
        self.metadata=meta

    # Keep the same atomic daily charge and circuit breaker across restarts.
    def get(self,provider,url):
        try:
            v=getattr(self,"metadata_id",None)
            if v and provider=="youtube_oembed" and url==query("https://www.youtube.com/oembed",url="https://www.youtube.com/watch?v="+v,format="json"):
                return self.metadata.copy()
            return super().get(provider,url)
        except Exception as e:
            reason=str(e) if str(e) in ("local_daily_budget","budget_or_circuit") else type(e).__name__
            if not hasattr(self,"failures"):self.failures=[]
            self.failures.append(provider+":"+reason)
            raise

def main():
    p=argparse.ArgumentParser();p.add_argument("--video",required=True);p.add_argument("--db",required=True);p.add_argument("--budget",type=int,default=8);p.add_argument("--metadata");a=p.parse_args()
    net=FieldNetwork(a.db,a.budget);net.bind(video_id(a.video),a.metadata)
    key=os.environ.get("LYRAVOXEN_YOUTUBE_API_KEY") or os.environ.get("YOUTUBE_API_KEY")
    print(json.dumps(run(a.video,net,Cache(a.db),key),ensure_ascii=True,allow_nan=False))
if __name__=="__main__":main()
