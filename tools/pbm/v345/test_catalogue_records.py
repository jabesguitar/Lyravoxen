"""Compare all recovered exact catalogue records without exporting lyric text."""
import concurrent.futures, hashlib,json,pathlib,urllib.request,unicodedata,re,time
from v238_gospel_discovery import clean
CASES=[("Farao ou Deus","Shirley Carvalhaes",[23999977,23275835,11625341,10250580,34588350,39362781]),("Deixa","Maria Marcal",[10903080,12670068,24850242,25782391,34180299,34224909,40368701,42621951])]
def fetch(row):
    title,artist,i=row
    try:
        req=urllib.request.Request("https://lrclib.net/api/get/"+str(i),headers={"User-Agent":"Lyravoxen/1.0","Accept":"application/json"})
        with urllib.request.urlopen(req,timeout=8) as r:
            raw=r.read(200001)
        if len(raw)>200000:raise ValueError("size")
        a=json.loads(raw)
        if a.get("id")!=i or a.get("instrumental") is not False or clean(a.get("trackName"))!=clean(title) or clean(a.get("artistName"))!=clean(artist):
            return {"id":i,"status":"identity_mismatch"}
        t=a.get("plainLyrics")
        if not isinstance(t,str) or not t.strip():return {"id":i,"status":"no_text"}
        exact=t.replace("\r\n","\n").strip()
        # Keep accented characters, line boundaries, punctuation and ordering;
        # ignore only case and horizontal whitespace.
        norm="\n".join(" ".join(s.split()).casefold() for s in unicodedata.normalize("NFC",exact).split("\n"))
        return {"id":i,"status":"text","exact":hashlib.sha256(exact.encode()).hexdigest(),"normalized":hashlib.sha256(norm.encode()).hexdigest(),"lines":len(exact.splitlines())}
    except Exception as e:return {"id":i,"status":type(e).__name__}
out=[]
for title,artist,ids in CASES:
    with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:
        rows=list(pool.map(fetch,[(title,artist,i) for i in ids]))
    texts=[r for r in rows if r["status"]=="text"]
    report={"title":title,"artist":artist,"records":rows,"fetched":len(texts),"exact_groups":len({x["exact"] for x in texts}),"normalized_groups":len({x["normalized"] for x in texts}),"review_only":True}
    print("V346_RECORDS "+json.dumps(report),flush=True);out.append(report)
pathlib.Path("evidence").mkdir(exist_ok=True)
pathlib.Path("evidence/v346-records.json").write_text(json.dumps(out,indent=2))
