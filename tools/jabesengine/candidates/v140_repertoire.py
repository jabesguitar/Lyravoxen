"""Deterministic stratified repertoire discovery and official metadata probe.
No media downloads, no lyrics scraping, no claims of playback or acoustic validation.
"""
import json,random,pathlib,re,urllib.request,urllib.parse,urllib.error,time
from concurrent.futures import ThreadPoolExecutor
ROOT=pathlib.Path(__file__).resolve().parents[1]
def plan(doc):
    rng=random.Random(doc["seed"])
    groups=[]
    for period,artists in doc["periods"].items():
        people=list(dict.fromkeys(artists));rng.shuffle(people)
        groups.append((period,people))
    rng.shuffle(groups)
    rows=[]
    while any(artists for _,artists in groups):
        for period,artists in groups:
            if artists:
                artist=artists.pop()
                for lane in ("catalogue_anchor","album_sample"):
                    rows.append(dict(period=period,artist=artist,lane=lane,
                       query=artist+(" playback canções conhecidas" if lane=="catalogue_anchor" else " álbum completo playback faixas"),
                       popularity="unverified",release="unverified",lyricsAvailability="unknown",
                       playbackClass="unverified",metadataOnly=True))
    assert len(rows)==2*sum(len(set(v)) for v in doc["periods"].values())
    return rows
def probe(c):
    out=dict(c,metadataVerified=False,playbackVerified=False,acousticVerified=False)
    assert re.fullmatch(r"[A-Za-z0-9_-]{11}",c["id"])
    url="https://www.youtube.com/oembed?"+urllib.parse.urlencode({"url":"https://www.youtube.com/watch?v="+c["id"],"format":"json"})
    try:
        with urllib.request.urlopen(url,timeout=12) as resp:
            data=json.load(resp)
            out.update(http=resp.status,metadataVerified=bool(data.get("title") and data.get("author_name")),observedTitle=data.get("title"),observedAuthor=data.get("author_name"))
    except urllib.error.HTTPError as e:out.update(http=e.code)
    except Exception as e:out.update(errorType=type(e).__name__)
    return out
if __name__=="__main__":
    doc=json.loads((ROOT/"corpus/repertoire_v140.json").read_text(encoding="utf8"))
    rows=plan(doc)
    assert rows==plan(doc)
    candidates=list(doc["videoCandidates"]);random.Random(doc["seed"]).shuffle(candidates)
    assert len({x["id"] for x in candidates})==len(candidates)
    results=[]
    # Bounded concurrent official metadata reads; stop further groups on rate limit.
    for i in range(0,len(candidates),6):
        with ThreadPoolExecutor(max_workers=3) as pool:results.extend(pool.map(probe,candidates[i:i+6]))
        if any(x.get("http")==429 for x in results):break
    report=dict(schema="repertoire-v140",queryPlan=rows,metadata=results,albumSources=doc["albumSources"],cohorts=len(doc["periods"]),queries=len(rows),uniqueArtists=len({x["artist"] for x in rows}),attempted=len(results),metadataVerified=sum(x["metadataVerified"] for x in results),acousticVerified=0,automaticProjection=False,notAttempted=len(candidates)-len(results))
    pathlib.Path("v140-repertoire.json").write_text(json.dumps(report,ensure_ascii=False),encoding="utf8")
    print("V140_REPERTOIRE "+json.dumps({k:v for k,v in report.items() if k not in ("queryPlan","metadata","albumSources")}))
