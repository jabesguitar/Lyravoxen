import json,pathlib,tempfile,os
from source_guided_text import discover,source_hint,hymn_number,hymn_candidate
from v346_selective_text import discover as current
from v238_gospel_discovery import Network
index=json.loads(pathlib.Path(__file__).with_name("source_index.json").read_text(encoding="utf8"))
assert hymn_number("Harpa Cristã 304")==304
assert hymn_number("Plena Paz - 3 - Harpa Cristã.mpg")==3
assert hymn_number("Harpa 304 305 Harpa")==None
assert source_hint("zv9_FyyrTDs",{"title":"Liryc video - Passar pela Moenda - Play Back"},index)
assert not source_hint("b2J_R3rIarY",{"title":"Mar Bravio - Outro Cantor"},index)
assert not source_hint("NSeFBGOv_X8",{"title":"Plena Paz - 305 - Harpa Cristã"},index)
assert not source_hint("NSeFBGOv_X8",{"title":"Plena Paz - 3 - Harpa Cristã medley"},index)
h=index["entries"][2]
z=dict(id=123,trackName="Plena Paz",artistName="Harpa Cristã",instrumental=False,hasPlainLyrics=True)
assert hymn_candidate(z,h)
assert not hymn_candidate(dict(z,artistName="Outro Artista"),h)
assert not hymn_candidate(dict(z,trackName="Harpa 305 Plena Paz"),h)
print("V350_IDENTITY_CONTROLS_OK",flush=True)
key=os.getenv("LYRAVOXEN_YOUTUBE_API_KEY") or os.getenv("YOUTUBE_API_KEY")
cases=[(x["target_id"],x["title"]) for x in index["entries"]]+[("PtJRxq4-0o0","Faraó ou Deus"),("q7aXxZZ-jQQ","Deixa")]
out=[]
with tempfile.TemporaryDirectory() as d:
    # Distinct equal-budget databases prevent one arm consuming the other's quota.
    for i,(vid,title) in enumerate(cases):
        row=dict(id=vid,title=title)
        for method,fn in ([("current",current),("guided",discover)] if i%2==0 else [("guided",discover),("current",current)]):
            n=Network(pathlib.Path(d)/(method+"-"+vid+".sqlite"),8)
            try:
                a=fn(vid,n,key)
                plain=[x for x in a.get("lyrics_candidates",[]) if x.get("has_plain") and not x.get("instrumental")]
                assert n.calls<=10 and not a["projection_authority"] and a["plan"] is None
                row[method]=dict(text_candidates=len(plain),ids=[x["id"] for x in plain],credits=sorted({x["artist"] for x in plain}),vocal_candidates=len(a.get("vocal_ref_candidates",[])),calls=n.calls,source=a.get("v350_source"),errors=a.get("unresolved_reasons",[]))
            except Exception as e:row[method]=dict(error=type(e).__name__,calls=n.calls)
        print("V350_CASE "+json.dumps(row,ensure_ascii=False),flush=True);out.append(row)
report=dict(cases=out,current_found=sum(x["current"].get("text_candidates",0)>0 for x in out),guided_found=sum(x["guided"].get("text_candidates",0)>0 for x in out),scope="catalogue metadata; no recording or lyric truth")
pathlib.Path("evidence").mkdir(exist_ok=True)
pathlib.Path("evidence/v350.json").write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding="utf8")
print("V350_SUMMARY "+json.dumps({k:v for k,v in report.items() if k!="cases"}),flush=True)
