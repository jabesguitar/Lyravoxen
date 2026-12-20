import json,sqlite3,pathlib,sys,hashlib
root=pathlib.Path("evidence");root.mkdir(exist_ok=True)
rows=json.loads((root/"batch-queue.json").read_text()) if (root/"batch-queue.json").exists() else []
db=pathlib.Path(sys.argv[1]);found={}
if db.exists():
    with sqlite3.connect(db.resolve().as_uri()+"?mode=ro",uri=True) as c:
        for i,payload in c.execute("select id,payload from discovery_v247"):
            a=json.loads(payload)
            found[i]={"lyrics":len(a["lyrics_candidates"]),"hymnals":len(a["hymnal_candidates"]),"vocal":len(a["vocal_ref_candidates"]),"discography":len(a["discography_candidates"]),"pairs":len(a["discography_pairs"]),"authority":a["projection_authority"],"queries":a["requests"],"apiMetadata":a.get("context",{}).get("api_metadata",False),"unresolved":a.get("unresolved_reasons",[])}
for row in rows:row["discovery"]=found.get(row["id"])
report={"actual_app":bool(rows),"playback_tested":False,"acoustic_verified":False,"rows":rows,"queued":sum(x["queued"] for x in rows),"imported":sum(x["imported"] for x in rows),"discovered":sum(x["discovery"] is not None for x in rows),"vocal_candidates":sum(x["discovery"]["vocal"] for x in rows if x["discovery"] is not None),"api_metadata":sum(bool(x["discovery"]["apiMetadata"]) for x in rows if x["discovery"] is not None),"screenshots_local_sha256":{p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in root.glob("*.png")}}
(root/"batch-result.json").write_text(json.dumps(report,indent=2))
print("V294_RESULT "+json.dumps(report),flush=True)
