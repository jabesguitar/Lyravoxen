"""V239: bounded metadata discovery in Brazilian hymnals; never promotes a recording."""
import argparse,csv,io,json,re,sqlite3,hashlib,time
from pathlib import Path
from v238_gospel_discovery import Network,discover as prior,query,norm,clean,video_id
BOOKS={"HC1999":("harpa_crista",640),"CC1971":("cantor_cristao",581)}
def col(k):return re.sub(r"[^a-z0-9]","",norm(k))
def parse_csv(raw,book,title):
    if book not in BOOKS or not isinstance(raw,str) or len(raw)>2_000_000:raise ValueError("CSV scope")
    reader=csv.DictReader(io.StringIO(raw))
    headers=[col(k) for k in (reader.fieldnames or [])]
    if not headers or len(headers)!=len(set(headers)):raise ValueError("CSV headers")
    result={}
    for i,row in enumerate(reader):
        if i>=2000:raise ValueError("CSV inventory")
        v={col(k):str(x or "").strip() for k,x in row.items() if k is not None}
        def pick(*keys):return next((v[k] for k in keys if v.get(k)),"")
        t=pick("title","texttitle","hymntitle")
        n=pick("number","hymnnumber","hymnalnumber","instanceid","hymn","hymnno")
        # Some exports contain the instance URL rather than separate number.
        link=pick("url","link","instanceurl","hymnurl","instancelink")
        ref=pick("hymnalid","hymnal","hymnalcode","hymnalidentifier")
        m=re.search(r"(?:^|/hymn/)(HC1999|CC1971)[/#:]\s*(\d{1,3})(?:$|[/?#])",link or n,re.I)
        if m:
            if m[1].upper()!=book:continue
            n=m[2]
        if ref and norm(ref) not in (norm(book),norm(BOOKS[book][0].replace("_"," "))):continue
        if not re.fullmatch(r"\d{1,3}",n) or not 1<=int(n)<=BOOKS[book][1] or norm(t)!=norm(title):continue
        num=int(n);result[num]=dict(hymnal_id=BOOKS[book][0],hymn_number=num,title=t[:200],
            source="hymnary",url=f"https://hymnary.org/hymn/{book}/{num}",
            tune=pick("tunetitle","tunename","tune")[:180] or None,
            author=pick("author","textauthor")[:180] or None,
            access_status="metadata_accessible",content_authorized=False,recording_verified=False)
    return list(result.values()),headers
def hymnal_search(title,net):
    if not title or len(title)>160:return [],["title_unavailable"]
    # Avoid injecting search syntax from untrusted metadata.
    title=norm(title);items=[];errors=[]
    for book in BOOKS:
        try:
            raw=net.get("hymnary_csv",query("https://hymnary.org/search",
                qu=f'hymnalNumber:{book} textTitle:"{title}" in:instances',export="csv"))
            rows,headers=parse_csv(raw,book,title);items.extend(rows)
            if not rows:errors.append(book+":no_exact_title;headers="+",".join(headers[:24]))
        except Exception as exc:errors.append(book+":"+type(exc).__name__)
    return items,errors
def extend(value,net):
    a=prior(value,net);a["schema"]="lyravoxen-discovery-v239"
    identity=a.get("query_identity") or {};title=identity.get("title","")
    h=identity.get("hymnal")
    if h:title=re.sub(r"\b(?:harpa(?: crista)?|cantor cristao)\s*(?:n(?:o)?\s*)?\d{1,3}\b"," ",title).strip()
    # Search hymnals only when an unresolved identity or explicit hymn marker exists.
    a["hymnal_candidates"]=[];a["hymnal_status"]="not_needed"
    if title and (h or a["identity_status"]=="unresolved"):
        rows,errors=hymnal_search(title,net)
        a["hymnal_candidates"]=rows;a["unresolved_reasons"].extend(errors)
        exact=[r for r in rows if h and (r["hymnal_id"],r["hymn_number"])==tuple(h)]
        a["hymnal_status"]="explicit_number_candidate" if len(exact)==1 else "ambiguous_title" if len(rows)>1 else "unverified_title_candidate" if rows else "no_candidate"
        if len(exact)==1:a["hymnal_preferred"]=exact[0]
    a["projection_authority"]=False;a["plan"]=None
    return a
class ResultCache:
    """Only sanitized discovery summaries; no lyrics, raw source responses, credentials or authority."""
    def __init__(self,path):
        self.path=str(path)
        with sqlite3.connect(self.path,timeout=5) as c:
            c.execute("create table if not exists discovery_v239(id text primary key, expires integer, payload text, digest text)")
    def get(self,v):
        with sqlite3.connect(self.path,timeout=5) as c:
            row=c.execute("select expires,payload,digest from discovery_v239 where id=?",(v,)).fetchone()
        if not row or row[0]<time.time() or len(row[1])>500000 or hashlib.sha256(row[1].encode()).hexdigest()!=row[2]:return None
        try:a=json.loads(row[1])
        except ValueError:return None
        if a.get("schema")!="lyravoxen-discovery-v239" or a.get("playback_id")!=v or a.get("projection_authority") is not False or a.get("plan") is not None:return None
        return a
    def put(self,v,a):
        if a.get("playback_id")!=v or a.get("projection_authority") is not False or a.get("plan") is not None:raise ValueError("cache scope")
        s=json.dumps(a,ensure_ascii=True,allow_nan=False,separators=(",",":"))
        if len(s)>500000:raise ValueError("cache limit")
        ttl=3600 if a.get("lyrics_candidates") or a.get("hymnal_candidates") else 120
        with sqlite3.connect(self.path,timeout=5) as c:
            c.execute("insert or replace into discovery_v239 values(?,?,?,?)",(v,int(time.time()+ttl),s,hashlib.sha256(s.encode()).hexdigest()))
def run(value,net,cache):
    v=video_id(value);a=cache.get(v)
    if a is not None:a["cache_hit"]=True;a["requests"]=0;return a
    a=extend(v,net);a["cache_hit"]=False;a["requests"]=net.calls;cache.put(v,a);return a
def main():
    p=argparse.ArgumentParser();p.add_argument("--video",required=True);p.add_argument("--db",required=True);p.add_argument("--budget",type=int,default=8)
    a=p.parse_args();print(json.dumps(run(a.video,Network(a.db,a.budget),ResultCache(a.db)),ensure_ascii=True,allow_nan=False))
if __name__=="__main__":main()
