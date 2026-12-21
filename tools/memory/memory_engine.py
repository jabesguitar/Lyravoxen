"""JABESMEMORY V8: private evidence graph + FTS5 + deterministic continuity gate.
No source content transmitted, no model download, no application mutation.
The optional neural model is a local, explicitly supplied SentenceTransformer.
"""
import argparse,hashlib,json,pathlib,re,sqlite3,unicodedata,datetime,math
def canonical(x):return json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(",",":"),allow_nan=False)
def digest(x):return hashlib.sha256(canonical(x).encode()).hexdigest()
def norm(x):return "".join(c for c in unicodedata.normalize("NFKD",str(x).casefold()) if not unicodedata.combining(c))
def tokens(x):return re.findall(r"[a-z0-9]+",norm(x))
def require(ok,message):
    if not ok:raise ValueError(message)
REQUIRED=("ocr_record","ocr_repeat","intro_margin","harmonic_theory","structure_dev","structure_holdout","mec_proposals","windows_base","v354_inheritance","v352b_audio","v355_association","certification")
KEYS=("id","component","title","value","unit","scope","stage","source","aliases","note")
def validate(s):
    require(s.get("schema")=="jabesmemory-knowledge-v1","unknown snapshot")
    facts=s.get("facts",[]); ids=[f.get("id") for f in facts]
    require(len(ids)==len(set(ids)) and set(REQUIRED)<=set(ids),"missing or duplicate protected facts")
    require(all(all(k in f for k in KEYS) and all(isinstance(f[k],str) and f[k].strip() for k in ("id","component","title","unit","scope","stage","source")) for f in facts),"invalid evidence record")
    require(len(s.get("families",[]))==11 and len(set(s["families"]))==11,"lost eleven capability families")
    for a,r,b in s.get("links",[]):require(a in ids and b in ids and bool(r),"dangling graph edge")
    by={f["id"]:f for f in facts}
    require(by["ocr_record"]["unit"]=="x_realtime" and by["ocr_record"]["value"]>=35.578597 and by["intro_margin"]["unit"]=="approx_margin_ratio","OCR/margin scope collision")
    require(by["harmonic_theory"]["unit"]=="capability" and "chordotomy" in norm(canonical(by["harmonic_theory"])) and "libsonare" in norm(canonical(by["harmonic_theory"])),"lost harmonic specialists")
    require(by["structure_dev"]["value"]==[16,16] and by["structure_holdout"]["value"]==[13,16] and by["structure_dev"]["scope"]!=by["structure_holdout"]["scope"],"lost or conflated structural evidence")
    require(by["mec_proposals"]["value"]==[44,48] and by["mec_proposals"]["unit"]=="proposals","lost temporal evidence")
    require(by["certification"]["value"]==s["current"]["formal"] and by["certification"]["unit"]=="formal_gates","certification scope")
    p=s["protected"];require(p["player"] is True and p["r1_r2"] is True and p["production"] is False and p["lead_seconds"]==1 and p["card_lines"]==[1,10],"protected contract")
    return by
def compare(old,new):
    a,b=validate(old),validate(new)
    for id,f in a.items():
        require(id in b,"lost historical fact "+id)
        require(digest(f)==digest(b[id]),"historical mutation "+id+"; append a new scoped record instead")
    require(set(old["families"])<=set(new["families"]),"lost capability family")
    require({tuple(x) for x in old["links"]}<={tuple(x) for x in new["links"]},"lost graph relation")
    return {"preserved":len(a),"added":len(b)-len(a),"historical_digest":digest(old)}
class Memory:
    def __init__(self,path):
        self.c=sqlite3.connect(path)
        self.c.executescript("""
        CREATE TABLE IF NOT EXISTS snapshots(sha TEXT PRIMARY KEY,payload TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS nodes(sha TEXT NOT NULL,id TEXT NOT NULL,kind TEXT NOT NULL,payload TEXT NOT NULL,PRIMARY KEY(sha,id));
        CREATE VIRTUAL TABLE IF NOT EXISTS search USING fts5(sha UNINDEXED,id UNINDEXED,title,body,tokenize='unicode61 remove_diacritics 2');
        CREATE TABLE IF NOT EXISTS edges(sha TEXT,a TEXT,r TEXT,b TEXT,PRIMARY KEY(sha,a,r,b));
        """)
    def ingest(self,s,inventory=None,prior=None):
        validate(s)
        if prior:compare(prior,s)
        sha=digest(s)
        nodes=[]
        for f in s["facts"]:nodes.append((f["id"],"fact",f["title"],canonical(f),f))
        for d in s.get("documents",[]):nodes.append((d["id"],"document",d.get("title",""),d.get("text",""),d))
        if inventory:
            for folder in inventory.get("folders",[]):
                for x in folder.get("entries",[]):
                    nodes.append(("file:"+x["id"],"metadata",x["name"],folder.get("name","")+" "+x["name"],x))
        # A changed inventory receives its own snapshot key; old entries remain.
        sha=digest({"knowledge":s,"inventory":inventory})
        seen=set()
        with self.c:
            self.c.execute("INSERT OR IGNORE INTO snapshots VALUES (?,?)",(sha,canonical(s)))
            for id,kind,title,body,p in nodes:
                if id in seen:continue
                seen.add(id)
                cur=self.c.execute("INSERT OR IGNORE INTO nodes VALUES (?,?,?,?)",(sha,id,kind,canonical(p)))
                if cur.rowcount:self.c.execute("INSERT INTO search VALUES (?,?,?,?)",(sha,id,title,body))
            self.c.executemany("INSERT OR IGNORE INTO edges VALUES (?,?,?,?)",[(sha,*e) for e in s["links"]])
        require(self.c.execute("PRAGMA integrity_check").fetchone()[0]=="ok","index corruption")
        return sha
    def get(self,sha,id):
        row=self.c.execute("SELECT kind,payload FROM nodes WHERE sha=? AND id=?",(sha,id)).fetchone()
        return {"id":id,"kind":row[0],"record":json.loads(row[1])} if row else None
    def search(self,sha,query,limit=12,neural_path=None):
        terms=list(dict.fromkeys(tokens(query)))[:32]
        if not terms:return []
        q=" OR ".join('"'+t+'"' for t in terms)
        rows=self.c.execute("SELECT id,bm25(search,0,0,4,1) AS score FROM search WHERE search MATCH ? AND sha=? ORDER BY score LIMIT ?",(q,sha,60)).fetchall()
        rank={id:1/(20+i) for i,(id,_) in enumerate(rows)}
        if neural_path:
            # Local optional encoder; never fetch weights or send private text.
            path=pathlib.Path(neural_path).resolve(strict=True)
            from sentence_transformers import SentenceTransformer
            import numpy as np
            model=SentenceTransformer(str(path),local_files_only=True,trust_remote_code=False)
            facts=[(id,json.loads(p)) for id,p in self.c.execute("SELECT id,payload FROM nodes WHERE sha=? AND kind='fact'",(sha,))]
            if facts:
                vectors=model.encode([query]+[canonical(p) for _,p in facts],normalize_embeddings=True)
                scores=np.asarray(vectors[1:])@np.asarray(vectors[0])
                for i,j in enumerate(np.argsort(-scores)[:40]):rank[facts[int(j)][0]]=rank.get(facts[int(j)][0],0)+1/(20+i)
        order=sorted(rank,key=lambda id:(-rank[id],id))[:limit]
        out=[]
        for id in order:
            item=self.get(sha,id)
            item["related"]=[{"relation":r,"id":b if a==id else a} for a,r,b in self.c.execute("SELECT a,r,b FROM edges WHERE sha=? AND (a=? OR b=?)",(sha,id,id))]
            out.append(item)
        return out
    def boot(self,sha,query=""):
        s=json.loads(self.c.execute("SELECT payload FROM snapshots WHERE sha=?",(sha,)).fetchone()[0]);validate(s)
        # Every protected fact and family returned even if lexical/neural search misses.
        facts={f["id"]:f for f in s["facts"]}
        return {"snapshot":sha,"current":s["current"],"facts":list(facts.values()),"families":s["families"],"protected":s["protected"],"graph":s["links"],"source_scope":s["source_scope"],"relevant":self.search(sha,query,8),"execution_permit":False,"freshness":"recheck latest private checkpoint and terminal CI before mutation"}
def check_plan(s,p):
    by=validate(s);require(p.get("snapshot_digest")==digest(s),"stale or mismatched snapshot")
    require(p.get("protected")==s["protected"],"protected contract missing")
    require(p.get("current")==s["current"],"stale base/candidate")
    require(set(p.get("facts",{}))==set(by),"incomplete knowledge recovery")
    for id,f in by.items():require(p["facts"][id]==digest(f),"fact changed: "+id)
    require(p.get("families")==s["families"],"missing capabilities")
    require(isinstance(p.get("delta"),str) and p["delta"].strip() and p.get("new_hypothesis") is True,"repeat/no concrete delta")
    require(p.get("production") is False and p.get("player_changed") is False,"unsafe scope")
    return {"contract":"pass","source_access_verified":False,"execution_permit":False}
def main():
    p=argparse.ArgumentParser();p.add_argument("snapshot",type=pathlib.Path);p.add_argument("--inventory",type=pathlib.Path);p.add_argument("--prior",type=pathlib.Path);p.add_argument("--db",default="jabesmemory.sqlite");p.add_argument("--query",default="");p.add_argument("--neural-model");p.add_argument("--plan",type=pathlib.Path);p.add_argument("--out",type=pathlib.Path);a=p.parse_args()
    read=lambda x:json.loads(x.read_text(encoding="utf8"))
    s=read(a.snapshot);m=Memory(a.db);sha=m.ingest(s,read(a.inventory) if a.inventory else None,read(a.prior) if a.prior else None)
    r=m.boot(sha,a.query)
    if a.neural_model:r["relevant"]=m.search(sha,a.query,8,a.neural_model)
    if a.plan:r["plan"]=check_plan(s,read(a.plan))
    payload=json.dumps(r,ensure_ascii=False,indent=2)
    if a.out:a.out.write_text(payload,encoding="utf8")
    else:print(payload)
if __name__=="__main__":main()
