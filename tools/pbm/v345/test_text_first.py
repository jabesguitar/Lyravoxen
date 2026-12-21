"""Paired baseline/candidate evaluation. No lyric content in evidence."""
import json,os,pathlib,sys,tempfile
from urllib.parse import urlparse,parse_qs
from v238_gospel_discovery import Network
from v246_adaptive_search import discover as baseline
from v345_text_first import discover as candidate,hypotheses
class Fixture:
    def __init__(self):
        self.left=8;self.calls=0;self.order=[]
    def get(self,p,u):
        assert self.left>0
        self.left-=1;self.calls+=1;self.order.append(p)
        if p=="youtube_oembed":return {"title":"Canção Teste - Cantor Teste (Playback)","author_name":"Canal de Teste"}
        if p=="lrclib":
            q=parse_qs(urlparse(u).query)
            if q.get("track_name")==["cancao teste"] and q.get("artist_name")==["cantor teste"]:
                return [{"id":7654321,"trackName":"Canção Teste","artistName":"Cantor Teste","instrumental":False,"hasPlainLyrics":True}]
            return [{"id":7654322,"trackName":"Canção Teste","artistName":"Outro Cantor","instrumental":False,"hasPlainLyrics":True}]
        if p=="hymnary_csv":return "title,number\n"
        if p=="apple_search":return {"results":[]}
        return {"items":[]}
f=Fixture()
a=candidate("M0phH2a8iFw",f)
assert f.order[:2]==["youtube_oembed","lrclib"]
assert any(r["id"]==7654321 for r in a["lyrics_candidates"])
assert not any(r["id"]==7654322 for r in a["lyrics_candidates"])
assert a["projection_authority"] is False and a["plan"] is None and a["requests"]<=8
assert ("cancao teste","cantor teste") in hypotheses({"title":"Cantor Teste — Canção Teste (Playback)"})
print("V345_FIXTURE_OK",flush=True)
cases=[("b2J_R3rIarY","Mar Bravio"),("zv9_FyyrTDs","Passar pela Moenda"),("PtJRxq4-0o0","Faraó ou Deus"),("q7aXxZZ-jQQ","Deixa")]
rows=[]
key=os.getenv("LYRAVOXEN_YOUTUBE_API_KEY") or os.getenv("YOUTUBE_API_KEY")
with tempfile.TemporaryDirectory() as d:
    db=pathlib.Path(d)/"shared.sqlite"
    for i,(vid,title) in enumerate(cases):
        results={}
        for mode,fn in ([("baseline",baseline),("candidate",candidate)] if i%2==0 else [("candidate",candidate),("baseline",baseline)]):
            n=Network(db,8)
            try:
                a=fn(vid,n,key)
                plain=[x for x in a.get("lyrics_candidates",[]) if x.get("has_plain") and not x.get("instrumental")]
                results[mode]={"plain_candidates":len(plain),"candidate_ids":[x["id"] for x in plain],"credits":[[x["title"],x["artist"]] for x in plain],"vocal_candidates":len(a.get("vocal_ref_candidates",[])),"requests":n.calls,"errors":a.get("unresolved_reasons",[]),"early":a.get("v345_text_first",{})}
                assert a.get("projection_authority") is False and a.get("plan") is None
            except Exception as e:results[mode]={"error":type(e).__name__,"requests":n.calls}
        row={"id":vid,"title":title,**results}
        rows.append(row)
        print("V345_CASE "+json.dumps(row,ensure_ascii=False),flush=True)
pathlib.Path("evidence").mkdir(exist_ok=True)
summary={"cases":rows,"baseline_with_text":sum(r.get("baseline",{}).get("plain_candidates",0)>0 for r in rows),"candidate_with_text":sum(r.get("candidate",{}).get("plain_candidates",0)>0 for r in rows),"scope":"metadata candidates only; no verified lyrics, audio, or projection"}
pathlib.Path("evidence/v345.json").write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding="utf-8")
print("V345_SUMMARY "+json.dumps({k:v for k,v in summary.items() if k!="cases"}),flush=True)
