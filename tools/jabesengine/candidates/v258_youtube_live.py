"""Official YouTube metadata only, bounded single-run qualification.
Never print secrets, raw response bodies, description contents or request URLs."""
import os,json,sqlite3,urllib.request,urllib.parse,urllib.error,sys
from pathlib import Path
from v247_unified_discovery import run,Cache
from v238_gospel_discovery import Network,NoRedirect,query,ID
key=os.environ.get("LYRAVOXEN_YOUTUBE_API_KEY","").strip()
if not key:raise SystemExit("V258_SECRET_NOT_AVAILABLE")
if len(key)>256 or any(c.isspace() for c in key):raise SystemExit("V258_SECRET_FORMAT_INVALID")
# Preflight exact endpoint with API key in a header, no redirects.
ids=["M0phH2a8iFw","4zIwbXuygkY","WCfYHVDS-Sk"]
url=query("https://www.googleapis.com/youtube/v3/videos",part="snippet,contentDetails",id=",".join(ids))
try:
    req=urllib.request.Request(url,headers={"X-Goog-Api-Key":key,"User-Agent":"Lyravoxen-Discovery/1.0"})
    with urllib.request.build_opener(NoRedirect()).open(req,timeout=15) as response:
        raw=response.read(2_000_001)
    if len(raw)>2_000_000:raise ValueError("response limit")
    data=json.loads(raw)
except urllib.error.HTTPError as e:
    reason="unknown"
    try:
        x=json.loads(e.read(65536))
        reasons=x.get("error",{}).get("errors",[])
        allow={"quotaExceeded","dailyLimitExceeded","accessNotConfigured","forbidden","keyInvalid","ipRefererBlocked","badRequest","rateLimitExceeded","userRateLimitExceeded"}
        reason=next((v.get("reason") for v in reasons if v.get("reason") in allow),"other")
    except Exception:pass
    print("V258_API_HTTP",e.code,reason,flush=True)
    raise SystemExit(1) from None
except Exception as e:
    print("V258_API_FAILURE",type(e).__name__,flush=True)
    raise SystemExit(1) from None
items=data.get("items",[])
if not items or any(x.get("id") not in ids for x in items):raise SystemExit("V258_API_BINDING_FAILURE")
print("V258_API_OK",len(items),flush=True)
# Strip key from all outgoing URL parameters and use request header instead.
# Preserve the existing bounded Network accounting. Do not pass secrets to non-Google hosts.
class SecureNetwork(Network):
    def get(self,provider,url):
        p=urllib.parse.urlsplit(url);q=urllib.parse.parse_qsl(p.query,keep_blank_values=True)
        if provider.startswith("youtube_") and provider!="youtube_oembed":
            if p.scheme!="https" or p.netloc!="www.googleapis.com" or p.path not in ("/youtube/v3/videos","/youtube/v3/search","/youtube/v3/commentThreads"):raise ValueError("endpoint")
            # Existing Network creates requests internally. Use its accounting
            # through a local override of Request in this single-threaded job.
            original=urllib.request.Request
            safe=urllib.parse.urlunsplit(p._replace(query=urllib.parse.urlencode([(k,v) for k,v in q if k!="key"])))
            def request(u,*args,**kwargs):
                if u!=safe:raise ValueError("unexpected request")
                headers=dict(kwargs.pop("headers",{}));headers["X-Goog-Api-Key"]=key
                return original(u,*args,headers=headers,**kwargs)
            urllib.request.Request=request
            try:return super().get(provider,safe)
            finally:urllib.request.Request=original
        if any(k=="key" for k,v in q):raise ValueError("secret endpoint")
        return super().get(provider,url)
db=Path(sys.argv[1]);rows=[]
for vid in ids:
    try:
        net=SecureNetwork(db,8)
        a=run(vid,net,Cache(db),key)
        # Only allowlisted numeric/boolean fields and validated public IDs;
        # never persist or print raw descriptions, comments or errors.
        c=a.get("context",{})
        refs=[]
        for v in a["vocal_ref_candidates"]:
            if isinstance(v.get("video_id"),str) and ID.fullmatch(v["video_id"]):
                refs.append({k:v.get(k) for k in ("video_id","duration_seconds","target_difference_seconds","score")})
        row=dict(id=vid,api_metadata=c.get("api_metadata") is True,duration=a.get("target_duration_seconds"),description_credits=sum(len(c.get(k,[])) for k in ("composer_credits","album_credits","hymnal_credits")),searches=len(a.get("vocal_search_attempted",[])),references=refs,lyrics=len(a["lyrics_candidates"]),discography=len(a["discography_candidates"]),hymnals=len(a["hymnal_candidates"]),requests=a["requests"],authority=a["projection_authority"])
        cached=run(vid,SecureNetwork(db,8),Cache(db),key)
        row["cache_zero"]=cached["cache_hit"] and cached["requests"]==0
        rows.append(row);print("V258_CASE "+json.dumps(row),flush=True)
    except Exception as e:
        rows.append(dict(id=vid,error=type(e).__name__));print("V258_CASE_FAILURE",vid,type(e).__name__,flush=True)
report=dict(api_authenticated=True,rows=rows,acoustic_verified=False,projection_authority=False)
Path("v258-summary.json").write_text(json.dumps(report,indent=2))
if any(not a.get("api_metadata") or not a.get("duration") or not a.get("cache_zero") for a in rows):raise SystemExit("V258_INCOMPLETE")
print("V258_COMPLETE",flush=True)
