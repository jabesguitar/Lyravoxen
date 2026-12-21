from history_v9 import *
b=Brain(":memory:");h=History(b);checks={}
c=dict(runs=[dict(id=1,name="Harmonia funcional",status="completed"),dict(id=2,name="OCR",status="in_progress")])
iv=[dict(folders=[dict(id="f",name="Memoria",entries=[dict(id="a",name="V249")])])]
checks["ingest"]=h.ingest(sources(c,iv))==3
tip=b.tip();checks["replay"]=h.ingest(sources(c,iv))==0 and b.tip()==tip
checks["search"]=h.search("harmonia")[0]["object_id"]=="1"
checks["box_search"]=h.search("V249")[0]["source"]=="box_item_metadata"
c["runs"][1]["status"]="completed";checks["version"]=h.ingest(sources(c,iv))==1
cov=h.coverage();checks["coverage"]=cov["unique_objects"]=={"github_run_metadata":2,"box_item_metadata":1} and cov["metadata_versions"]==4
checks["not_evidence"]=not cov["logs_content_verified"] and not cov["execution_permit"]
h.rebuild();checks["rebuild"]=h.coverage()==cov
b.verify(b.tip());checks["chain"]=True
print("JABESMEMORY_V9_HISTORY "+json.dumps(dict(checks=checks,passed=sum(checks.values()),total=len(checks),scope="synthetic metadata")))
assert all(checks.values());b.db.close()
