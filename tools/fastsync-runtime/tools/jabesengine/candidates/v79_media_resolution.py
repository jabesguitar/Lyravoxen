"""Resolve authorized local/direct publisher media; no YouTube extraction.
Content-addressed cache; URLs must be explicitly allowlisted, HTTPS, pinned.
The catalogue is an input, not a claim of authorization or full discovery.
"""
import hashlib,json,pathlib,re,os,tempfile,urllib.parse,urllib.request,ipaddress
from concurrent.futures import ThreadPoolExecutor
LIMIT=60_000_000
def sha(path):
    with path.open("rb") as f:return hashlib.file_digest(f,"sha256").hexdigest()
def path_in(root,rel):
    p=(root/rel).resolve(strict=True)
    if not p.is_relative_to(root) or not p.is_file():raise ValueError("asset path")
    return p
def read_catalogue(root,name):
    p=path_in(root,name)
    if p.stat().st_size>2_000_000:raise ValueError("catalogue size")
    d=json.loads(p.read_text(encoding="utf-8"))
    if d.get("authorized_local_inputs") is not True:raise ValueError("catalogue authorization")
    entries=d["entries"]
    if not 2<=len(entries)<=500 or len({e["id"] for e in entries})!=len(entries):raise ValueError("catalogue inventory")
    return d
class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self,*args,**kwargs):return None
def url_allowed(url,hosts):
    u=urllib.parse.urlsplit(url)
    h=(u.hostname or "").lower().rstrip(".")
    if u.scheme!="https" or u.username or u.password or u.port not in (None,443) or not h or h not in hosts:return False
    if "." not in h or h.endswith((".local",".internal",".localhost")):return False
    if any(h==d or h.endswith("."+d) for d in ("youtube.com","youtu.be","googlevideo.com","youtube-nocookie.com")):return False
    try:ipaddress.ip_address(h);return False
    except ValueError:pass
    return True
def resolve_asset(root,entry,hosts,allow_direct):
    if entry.get("authorized") is not True:raise ValueError("asset authorization")
    digest=entry["sha256"]
    if not isinstance(digest,str) or not re.fullmatch("[0-9a-f]{64}",digest):raise ValueError("asset digest")
    e=dict(entry)
    if e.get("path"):
        p=path_in(root,e["path"])
        if not 0<p.stat().st_size<=LIMIT or sha(p)!=digest:raise ValueError("local asset identity")
        return e
    # Offline cache is content-addressed, authorized and verified on every reuse.
    # Network permission is required only for a cache miss, never for local reads.
    cache=root/"media-cache"
    dst=cache/(digest+".media")
    if cache.is_symlink() or not cache.resolve().is_relative_to(root):raise ValueError("cache root")
    if dst.is_symlink():raise ValueError("cache asset symlink")
    if dst.is_file() and 0<dst.stat().st_size<=LIMIT and sha(dst)==digest:
        e["path"]=str(dst.relative_to(root));return e
    if not allow_direct or not url_allowed(e.get("direct_media_url",""),hosts):raise ValueError("authorized media unavailable")
    cache.mkdir(exist_ok=True)
    fd,name=tempfile.mkstemp(prefix="asset-",suffix=".tmp",dir=cache);os.close(fd);temp=pathlib.Path(name)
    try:
        opener=urllib.request.build_opener(urllib.request.ProxyHandler({}),NoRedirect())
        request=urllib.request.Request(e["direct_media_url"],headers={"User-Agent":"Lyravoxen-FastSync/1"})
        h=hashlib.sha256();size=0
        with opener.open(request,timeout=15) as resp,temp.open("wb") as out:
            if not url_allowed(resp.geturl(),hosts):raise ValueError("redirect")
            mime=resp.headers.get_content_type()
            if not (mime.startswith(("audio/","video/")) or mime=="application/octet-stream"):raise ValueError("media MIME")
            while chunk:=resp.read(65536):
                size+=len(chunk)
                if size>LIMIT:raise ValueError("media size")
                out.write(chunk);h.update(chunk)
        if not size or h.hexdigest()!=digest:raise ValueError("download digest")
        os.replace(temp,dst)
        e["path"]=str(dst.relative_to(root));return e
    finally:temp.unlink(missing_ok=True)
def select_catalogue(root,manifest,rank):
    """A catalogue contains target plus sung references, not just a preselected pair."""
    if manifest.get("catalogue_file"):
        doc=read_catalogue(root,manifest["catalogue_file"])
        all_entries=doc["entries"]
        targets=[e for e in all_entries if e["id"]==manifest["target_id"] and e.get("role")=="playback"]
        if len(targets)!=1:raise ValueError("target not in authorized catalogue")
        target=targets[0]
        refs=[e for e in all_entries if e["id"]!=target["id"] and e.get("role")=="sung" and e.get("authorized") is True and e.get("lyrics")]
        if len(refs)<2:raise ValueError("insufficient sung references")
        ordered=rank(refs,target)
        # Bound work; explicit truncation is reported, never infer a global best.
        selected=ordered[:12]
        return target,selected,len(ordered),set(str(h).lower() for h in doc.get("approved_media_hosts",[]))
    target=manifest["target"];refs=manifest["references"]
    return target,refs,len(refs),set(str(h).lower() for h in manifest.get("approved_media_hosts",[]))
def resolve_candidates(root,target,refs,hosts,allow_direct):
    t=resolve_asset(root,target,hosts,allow_direct)
    def one(e):
        try:return resolve_asset(root,e,hosts,allow_direct),None
        except (ValueError,OSError,TimeoutError):return None,e["id"]
    with ThreadPoolExecutor(max_workers=2) as pool:results=list(pool.map(one,refs))
    good=[e for e,err in results if e is not None]
    unavailable=[err for e,err in results if err is not None]
    return t,good,unavailable
