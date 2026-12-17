"""Bounded, read-only research discovery. Results are leads, not executable instructions."""
import argparse, json, pathlib, re, urllib.parse, urllib.request, os, datetime
from upstream_inventory import fetch
TOPICS={
 "harmony": ["cover song identification chroma", "music chord alignment", "audio music structure alignment"],
 "lyrics": ["singing lyrics alignment CTC", "music forced alignment"],
 "neural_separation": ["music source separation ONNX CPU", "MDX-Net vocal separation", "RoFormer music source separation"],
 "independent_lyrics": ["lyrics alignment manual annotations dataset Portuguese", "singing voice word timestamps human annotation"],
 "engineering": ["Qwen audio music understanding", "music information retrieval"],
}
def discover(topic,request=fetch):
    if topic not in TOPICS:raise ValueError("unknown research topic")
    rows=[];errors=[];seen=set()
    for q in TOPICS[topic]:
        url="https://api.github.com/search/repositories?"+urllib.parse.urlencode(dict(q=q,sort="updated",order="desc",per_page=5))
        try:
            d=request(url,"github")
            for item in d.get("items",[])[:5]:
                name=item.get("full_name","")
                if not re.fullmatch(r"[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+",name) or name in seen:continue
                seen.add(name)
                rows.append(dict(source="github",id=name,url="https://github.com/"+name,query=q,updated=item.get("pushed_at"),license=(item.get("license") or {}).get("spdx_id"),state="unqualified",executionAuthorized=False,paidFallback=False))
        except (OSError,ValueError,TypeError,KeyError) as e:errors.append(dict(query=q,error=type(e).__name__))
    return dict(topic=topic,results=rows,errors=errors,automaticInstall=False,paidFallback=False)
def self_test():
    item=dict(full_name="example/project",license=dict(spdx_id="MIT"))
    d=discover("harmony",lambda *_:dict(items=[item,item,dict(full_name="../bad/path")]))
    assert len(d["results"])==1 and not d["results"][0]["executionAuthorized"]
    assert not d["automaticInstall"] and not d["paidFallback"]
    assert len(discover("lyrics",lambda *_:dict(items=[]))["results"])==0
    print("V54_RESEARCH_UNIT 3/3 PASS")
if __name__=="__main__":
    p=argparse.ArgumentParser();p.add_argument("--topic",choices=list(TOPICS),default="harmony");p.add_argument("--output",type=pathlib.Path);p.add_argument("--check",action="store_true");a=p.parse_args()
    self_test()
    if a.check:
        d=discover(a.topic);d["checkedAt"]=datetime.datetime.now(datetime.timezone.utc).isoformat()
        print("V54_RESEARCH_SUMMARY",json.dumps(dict(topic=a.topic,leads=len(d["results"]),errors=len(d["errors"]),qualified=0)))
        if a.output:a.output.write_text(json.dumps(d,indent=2),encoding="utf-8")
        if len(d["errors"])==len(TOPICS[a.topic]):raise SystemExit(1)
