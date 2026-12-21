import json,tempfile,pathlib
from source_references import references
from v238_gospel_discovery import Network,query
index=json.loads(pathlib.Path(__file__).with_name("source_index.json").read_text())
assert references("b2J_R3rIarY",{"title":"Mar Bravio - Shirley Carvalhaes"},index)
assert not references("b2J_R3rIarY",{"title":"Outro louvor"},index)
assert not references("b2J_R3rIarY",{"title":"Mar Bravio medley"},index)
assert not references("NSeFBGOv_X8",{"title":"Harpa 305 Plena Paz"},index)
assert not references("nSy4aH6PPG8",{"title":"A Face Adorada de Jesus","author_name":"Outro canal"},index)
out=[]
with tempfile.TemporaryDirectory() as d:
    for row in index["entries"]:
        v=row["target_id"];net=Network(pathlib.Path(d)/"sources.sqlite",1)
        try:
            meta=net.get("youtube_oembed",query("https://www.youtube.com/oembed",url="https://www.youtube.com/watch?v="+v,format="json"))
            hits=references(v,meta,index)
            result=dict(id=v,metadata_title=meta.get("title"),source_count=sum(len(h["sources"]) for h in hits),recording_verified=False,content_authorized=False)
        except Exception as e:result=dict(id=v,error=type(e).__name__,source_count=0)
        out.append(result);print("V349_SOURCE "+json.dumps(result,ensure_ascii=False),flush=True)
pathlib.Path("evidence").mkdir(exist_ok=True)
pathlib.Path("evidence/v349.json").write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding="utf8")
print("V349_SUMMARY "+json.dumps(dict(cases=len(out),matched=sum(r["source_count"]>0 for r in out),references=sum(r["source_count"] for r in out),recording_verified=False)),flush=True)
