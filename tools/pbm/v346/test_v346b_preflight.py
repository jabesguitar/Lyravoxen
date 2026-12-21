"""V346B cheap worker/cache preflight, real public-catalogue comparison.
No lyric text is printed; no timing or recording authority.
"""
import tempfile,pathlib,json,os,sqlite3
import v247_unified_discovery as worker
import v346_selective_text as selective
from v238_gospel_discovery import Network
from v246_adaptive_search import discover as baseline
v="M0phH2a8iFw"
with tempfile.TemporaryDirectory() as d:
    p=pathlib.Path(d)/"cache.sqlite"
    # Simulate pre-existing old schema with an invalid receipt.
    with sqlite3.connect(p) as c:
        c.execute("create table discovery_v247(id text, mode text, expires integer,payload text,digest text, primary key(id,mode))")
        c.execute("insert into discovery_v247 values(?,?,?,?,?)",(v,"public",9999999999,"old","old"))
    cache=worker.Cache(p)
    assert cache.get(v,"public") is None
    fixture=dict(schema=worker.SCHEMA,playback_id=v,composition_id=None,plan=None,projection_authority=False,
        lyrics_candidates=[],hymnal_candidates=[],vocal_ref_candidates=[],discography_candidates=[],discography_pairs=[],
        adaptive_agent=dict(identity_verified=False,planned_queries=[]),requests=8,text_requests=2)
    cache.put(v,"public",fixture)
    assert cache.get(v,"public")==fixture
    assert cache.get(v,"api") is None
    with sqlite3.connect(p) as c:
        assert c.execute("select payload from discovery_v247").fetchone()[0]=="old"
        c.execute("update discovery_v346 set digest='tampered'")
    assert cache.get(v,"public") is None
print("V346B_CACHE_PREFLIGHT_OK",flush=True)
# Prove supplementation preserves vocal candidates even when catalogue fails.
original=selective.legacy
class Net:
    calls=8;left=0
    def get(self,p,u):
        assert p=="lrclib" and self.left>0
        self.left-=1;self.calls+=1
        return [{"id":123,"trackName":"Canção Teste","artistName":"Cantor Teste","instrumental":False,"hasPlainLyrics":True}]
selective.legacy=lambda *a,**k:dict(metadata=dict(title="Canção Teste - Cantor Teste",author_name="Canal"),lyrics_candidates=[],vocal_ref_candidates=[dict(video_id="TEST0000001")],unresolved_reasons=[])
try:
    out=selective.discover(v,Net())
    assert out["requests"]==8 and out["text_requests"]==1 and len(out["lyrics_candidates"])==1
    assert out["vocal_ref_candidates"]==[dict(video_id="TEST0000001")]
finally:selective.legacy=original
print("V346B_SUPPLEMENT_PREFLIGHT_OK",flush=True)
key=os.getenv("LYRAVOXEN_YOUTUBE_API_KEY") or os.getenv("YOUTUBE_API_KEY")
rows=[]
with tempfile.TemporaryDirectory() as d:
    for vid in ["PtJRxq4-0o0","q7aXxZZ-jQQ"]:
        for name,fn in [("legacy",baseline),("selective",selective.discover)]:
            n=Network(pathlib.Path(d)/"budget.sqlite",8)
            a=fn(vid,n,key)
            row=dict(id=vid,method=name,text_candidates=sum(bool(x.get("has_plain")) and not x.get("instrumental") for x in a.get("lyrics_candidates",[])),
                vocal_candidates=len(a.get("vocal_ref_candidates",[])),calls=n.calls,text_requests=a.get("text_requests",0),projection_authority=a.get("projection_authority"))
            assert n.calls<=10 and a.get("projection_authority") is False
            print("V346B_SOURCE "+json.dumps(row),flush=True);rows.append(row)
pathlib.Path("evidence").mkdir(exist_ok=True)
pathlib.Path("evidence/v346b-preflight.json").write_text(json.dumps(rows,indent=2))
