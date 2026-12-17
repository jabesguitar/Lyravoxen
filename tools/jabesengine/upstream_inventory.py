"""Bounded upstream version discovery; never downloads or executes code.
Run when the engine has internet, or in the read-only CI qualification lane.
"""
import concurrent.futures,json,os,pathlib,re,urllib.request,urllib.error,urllib.parse
from capability_router import TOOL_CATALOG,classification
CORE=[("synctoolbox","https://github.com/meinardmueller/synctoolbox","1.4.2"),("librosa","https://github.com/librosa/librosa","0.11.0"),("essentia","https://github.com/MTG/essentia","2.1b6.dev1389"),("onnxruntime","https://github.com/microsoft/onnxruntime","1.22.1"),("faster-whisper","https://github.com/SYSTRAN/faster-whisper","1.2.1"),("basic-pitch","https://github.com/spotify/basic-pitch",None),("ffmpeg","https://github.com/FFmpeg/FFmpeg","7.0.2"),("music-lyrics-ctc","https://huggingface.co/mrfakename/w2v-bert-2.0-music-lyrics-ctc","1be91455793f86de803ac0707303a0998e423ce1")]
def endpoint(url):
    p=urllib.parse.urlparse(url)
    if p.scheme!="https" or p.username or p.password or p.port not in (None,443):return None
    parts=p.path.strip("/").split("/")
    if len(parts)!=2 or any(not re.fullmatch(r"[A-Za-z0-9_.-]+",x) or x in (".","..") for x in parts):return None
    if p.hostname=="github.com":return "github","/".join(parts)
    if p.hostname=="huggingface.co":return "model","/".join(parts)
    return None
def inventory():
    rows={}
    for k,_,_,url,_ in TOOL_CATALOG:
        origin,tier=classification(k)
        rows[k]=dict(id=k,url=url,origin=origin,priority=tier,benchmarkVersion=None)
    for k,url,v in CORE:
        rows[k]=dict(rows.get(k,{}),id=k,url=url,origin="core",priority="active_or_benchmarked",benchmarkVersion=v)
    return list(rows.values())
def fetch(url,host):
    headers={"User-Agent":"JABESENGINE-version-monitor/50","Accept":"application/json"}
    token=os.environ.get("GH_TOKEN")
    if host=="github" and token:headers["Authorization"]="Bearer "+token
    # No redirect allowed: credentials remain bound to the API origin.
    class NoRedirect(urllib.request.HTTPRedirectHandler):
        def redirect_request(self,*args,**kwargs):return None
    opener=urllib.request.build_opener(NoRedirect())
    with opener.open(urllib.request.Request(url,headers=headers),timeout=12) as response:
        raw=response.read(2_000_001)
        if len(raw)>2_000_000:raise ValueError("response too large")
        return json.loads(raw)
def inspect(row,request=fetch):
    out=dict(row,automaticInstall=False,paidFallback=False)
    e=endpoint(row["url"])
    if not e:return dict(out,status="manual_source_review")
    host,repo=e
    try:
        if host=="model":
            d=request("https://huggingface.co/api/models/"+repo,host)
            version=d.get("sha")
            if not isinstance(version,str) or not re.fullmatch("[0-9a-f]{40}",version):raise ValueError("revision")
            kind="model_revision"
        else:
            try:
                d=request("https://api.github.com/repos/"+repo+"/releases/latest",host)
                version=d.get("tag_name");kind="release"
                if not isinstance(version,str) or not version:raise ValueError("release")
            except urllib.error.HTTPError as exc:
                if exc.code!=404:raise
                d=request("https://api.github.com/repos/"+repo+"/commits/HEAD",host)
                version=d.get("sha");kind="commit"
                if not isinstance(version,str) or not re.fullmatch("[0-9a-f]{40}",version):raise ValueError("revision")
        previous=row["benchmarkVersion"]
        # A different upstream identity is a qualification candidate, not evidence of upgrade.
        status="observed_unqualified" if previous is None else ("same_identity" if version.removeprefix("v")==previous.removeprefix("v") else "qualification_required")
        return dict(out,status=status,upstreamVersion=version,kind=kind)
    except (OSError,ValueError,KeyError,TypeError) as exc:
        return dict(out,status="unavailable",error=type(exc).__name__,httpStatus=getattr(exc,"code",None))
def self_test():
    assert endpoint("https://github.com/owner/repo")==("github","owner/repo")
    assert endpoint("https://github.com.evil.com/owner/repo") is None
    assert endpoint("https://user@github.com/owner/repo") is None
    assert endpoint("https://github.com/owner/../repo") is None
    r=dict(id="x",url="https://github.com/o/r",benchmarkVersion="1.0")
    assert inspect(r,lambda *_:{"tag_name":"v1.0"})["status"]=="same_identity"
    z=inspect(r,lambda *_:{"tag_name":"v2.0"})
    assert z["status"]=="qualification_required" and not z["automaticInstall"]
    assert inspect(r,lambda *_:{"tag_name":None})["status"]=="unavailable"
    assert len({x["id"] for x in inventory()})==len(inventory())
    print("V50_UPSTREAM_UNIT 8/8 PASS")
if __name__=="__main__":
    import argparse
    p=argparse.ArgumentParser();p.add_argument("--output",type=pathlib.Path);p.add_argument("--check",action="store_true");args=p.parse_args()
    self_test()
    if args.check:
        with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:rows=list(pool.map(inspect,inventory()))
        summary={k:sum(x["status"]==k for x in rows) for k in sorted({x["status"] for x in rows})}
        print("V50_UPSTREAM_SUMMARY",json.dumps(summary))
        if args.output:args.output.write_text(json.dumps(dict(summary=summary,rows=rows),indent=2),encoding="utf-8")
