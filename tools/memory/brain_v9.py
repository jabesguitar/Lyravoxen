"""JABESMEMORY V9: locally trusted continuity reader, separate from product.
No remote writes, execution authorization, private data export or automatic certification.
Trust boundary: supply an independently stored manifest digest. A digest is not an ACL.
"""
import argparse, collections, datetime, hashlib, json, math, pathlib, re, sqlite3, time
from memory_engine import canonical, digest, norm, tokens, require, validate as v8_validate

# Independent minimum policy; more families/records may be added, never silently removed.
EXTRA=("v354_combinations","v354_clones","v355_rank","v355_ci")
ROUTES={"musical":("estrofe","refrao","canto","playback","harmonia","acorde","musica","letra","sincron","tom","instrumental","melodia","tonal","r5"),
        "visual":("ocr","tela","supervisao","velocidade","cartao","projecao"),
        "retomada":("retomar","continuar","lyravoxen","memoria","motor","avancar","compilacao")}
ROOTS={"musical":("harmonic_theory","intro_margin","structure_dev","structure_holdout","mec_proposals","v352b_audio","v355_association","v355_rank","v355_ci"),
       "visual":("ocr_record","ocr_repeat","intro_margin"),"retomada":()}
POLICY={"version":1,"routes":ROUTES,"roots":ROOTS,"extra":EXTRA,"all_historical_facts":True}
def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def unique(rows):
    ids=[r["id"] for r in rows]
    require(len(ids)==len(set(ids)),"duplicate record")
    return {r["id"]:r for r in rows}
def manifest(snapshot,inventory,prior=None):
    # V8 historical source remains byte-for-byte unchanged. New assessments are separate events.
    v8_validate(snapshot)
    f=unique(snapshot["facts"]+snapshot.get("documents",[]))
    require(set(EXTRA)<=set(f),"missing expanded baseline")
    require(len(snapshot.get("documents",[]))>0,"empty source documents")
    if prior:
        p=prior["knowledge"]; unique(p["facts"]+p.get("documents",[]))
        old=unique(p["facts"]+p.get("documents",[]))
        # Changed documents must be represented as new version IDs, not overwritten.
        require(all(k in f and digest(f[k])==digest(v) for k,v in old.items()),"historical record removed or rewritten")
        require(set(p["families"])<=set(snapshot["families"]),"family loss")
        require(set(map(tuple,p["links"]))<=set(map(tuple,snapshot["links"])),"relation loss")
    return {"schema":"jabesmemory-v9-manifest-1","knowledge":snapshot,"inventory":inventory,"policy":digest(POLICY)}
def profile(task):
    ts=tokens(task)
    return sorted(k for k,words in ROUTES.items() if any(t==w or (len(w)>=5 and t.startswith(w)) for t in ts for w in words))
def rrf(*lists):
    score=collections.defaultdict(float)
    for ranking in lists:
        for i,k in enumerate(dict.fromkeys(ranking),1):score[k]+=1/(60+i)
    return sorted(score,key=lambda k:(-score[k],k))
def ppr(ids,edges,seeds):
    g={i:set() for i in ids}
    for a,_,b in edges:
        if a in g and b in g:g[a].add(b);g[b].add(a)
    seeds=set(seeds)&set(g)
    if not seeds:return []
    prior={k:(1/len(seeds) if k in seeds else 0.) for k in g};v=prior.copy()
    for _ in range(20):
        w={k:.2*prior[k] for k in g}
        for a,neighbors in g.items():
            if neighbors:
                for b in sorted(neighbors):w[b]+=.8*v[a]/len(neighbors)
            else:
                for b in sorted(seeds):w[b]+=.8*v[a]/len(seeds)
        v=w
    return [k for k in sorted(v,key=lambda k:(-v[k],k)) if v[k]>0]
class Brain:
    def __init__(self,path):
        self.db=sqlite3.connect(path,timeout=10)
        self.db.executescript("""
        pragma journal_mode=WAL; pragma synchronous=FULL; pragma foreign_keys=ON;
        create table if not exists manifest(hash text primary key, body text not null);
        create table if not exists events(seq integer primary key, id text unique, body text not null, prev text not null, hash text not null);
        create virtual table if not exists fts using fts5(mid unindexed,id unindexed,title,body,tokenize='unicode61 remove_diacritics 2');
        create table if not exists reservation(sig text primary key, receipt text not null, created real not null);
        create table if not exists queue(id text primary key, body text not null, state text not null, attempts integer not null default 0, until real not null default 0, error text);
        create table if not exists embedding(key text primary key, vector blob not null);
        create trigger if not exists event_no_update before update on events begin select raise(abort,'append only'); end;
        create trigger if not exists event_no_delete before delete on events begin select raise(abort,'append only'); end;
        create trigger if not exists manifest_no_update before update on manifest begin select raise(abort,'append only'); end;
        create trigger if not exists manifest_no_delete before delete on manifest begin select raise(abort,'append only'); end;
        """)
    def tip(self):
        row=self.db.execute("select hash from events order by seq desc limit 1").fetchone()
        return row[0] if row else "0"
    def append(self,obj):
        # caller owns transaction; stable source-version ID prevents duplicate delivery.
        key=obj["id"];require(isinstance(key,str) and key.strip(),"missing event id")
        body=canonical(obj);row=self.db.execute("select body from events where id=?",(key,)).fetchone()
        if row:require(row[0]==body,"event collision");return False
        prev=self.tip()
        self.db.execute("insert into events(id,body,prev,hash) values(?,?,?,?)",(key,body,prev,digest([prev,key,body])))
        return True
    def verify(self,expected_tip):
        prev="0"
        for key,body,p,h in self.db.execute("select id,body,prev,hash from events order by seq"):
            require(p==prev and h==digest([prev,key,body]),"event chain damaged");prev=h
        require(prev==expected_tip,"external event anchor mismatch")
        return prev
    def import_manifest(self,m,expected,prior=None):
        require(digest(m)==expected,"manifest anchor mismatch")
        require(m==manifest(m["knowledge"],m["inventory"],prior),"invalid manifest/policy")
        s=m["knowledge"];rows=unique(s["facts"]+s.get("documents",[]))
        with self.db:
            self.db.execute("begin immediate")
            self.db.execute("insert or ignore into manifest values(?,?)",(expected,canonical(m)))
            # Derived index rebuilt from trusted originals. Never use search result as authority.
            self.db.execute("delete from fts where mid=?",(expected,))
            self.db.executemany("insert into fts values(?,?,?,?)",[(expected,k,r.get("title",""),canonical(r)) for k,r in rows.items()])
            self.append({"id":"manifest:"+expected,"kind":"manifest","digest":expected})
        return self.tip()
    def load(self,expected):
        r=self.db.execute("select body from manifest where hash=?",(expected,)).fetchone()
        require(r is not None,"missing anchored manifest");m=json.loads(r[0])
        require(digest(m)==expected and m==manifest(m["knowledge"],m["inventory"]),"manifest or policy damaged")
        return m
    def boot(self,expected,task,neural=()):
        m=self.load(expected);s=m["knowledge"];f=unique(s["facts"]);docs=unique(s.get("documents",[]));routes=profile(task)
        roots=set(k for p in routes for k in ROOTS[p])
        if "retomada" in routes:roots.update(f)
        # Full authoritative manifest is independent of ranking/budget. No silent truncation.
        obligations={k:digest(r) for k,r in f.items()}
        for k in roots:require(k in f,"missing task anchor")
        q=" OR ".join('"'+t+'"' for t in list(dict.fromkeys(tokens(task)))[:24] if len(t)>2)
        lex=[x[0] for x in self.db.execute("select id from fts where mid=? and fts match ? order by bm25(fts,0,0,4,1) limit 40",(expected,q))] if q else []
        graph=ppr(f,s["links"],roots|set(lex[:10]))
        ranked=[k for k in rrf(lex,graph,neural) if k in f or k in docs][:12]
        out={"schema":"jabesmemory-v9-boot-1","manifest":expected,"tip":self.tip(),"policy":digest(POLICY),"task":task,
          "profiles":routes,"obligations":obligations,"facts":list(f.values()),"families":s["families"],
          "protected":s["protected"],"current":s["current"],"documents":{k:digest(r) for k,r in docs.items()},
          "related":ranked,"mandatory_task_anchors":sorted(roots),"source_scope":s["source_scope"],
          "gaps":[] if routes else ["unknown_task"],"freshness_verified":False,"execution_permit":False}
        return dict(out,receipt=digest(out))
    def reserve_review(self,expected,task,plan,head,ttl=300):
        # Atomic, review-only receipt. Never grants permission to change product.
        with self.db:
            self.db.execute("begin immediate")
            b=self.boot(expected,task)
            require(not b["gaps"] and plan.get("receipt")==b["receipt"],"stale receipt or unknown task")
            require(plan.get("ack")==b["obligations"] and plan.get("families")==b["families"] and plan.get("protected")==b["protected"],"omission or altered contract")
            require(plan.get("production") is False and plan.get("player_changed") is False,"protected production/player")
            require(isinstance(head,str) and re.fullmatch("[0-9a-f]{40}",head) and plan.get("head")==head,"head mismatch")
            fields=("objective_id","relevant_code_sha","dataset_sha","method_id","parameters","protocol_id","environment_id","seed")
            require(all(isinstance(plan.get(k),str) and plan[k].strip() for k in fields),"missing typed fingerprint")
            require(all(re.fullmatch("[0-9a-f]{64}",plan[k]) for k in ("relevant_code_sha","dataset_sha")),"missing content hash")
            sig=digest({k:plan[k] for k in fields})
            require(not self.db.execute("select 1 from reservation where sig=?",(sig,)).fetchone(),"repeat or reserved")
            require(isinstance(plan.get("delta"),str) and plan["delta"].strip(),"missing delta")
            rec={"id":"review:"+sig,"kind":"review_reservation","manifest":expected,"receipt":b["receipt"],"head":head,"fingerprint":sig,"expires":time.time()+ttl,"status":"review_only"}
            self.append(rec);self.db.execute("insert into reservation values(?,?,?)",(sig,b["receipt"],time.time()))
            return dict(rec,execution_permit=False)
    def assessment(self,obj):
        # Separate observed proposals; cannot change historical formal status without independent adjudication.
        require(obj.get("kind")=="assessment" and obj.get("status")=="proposed" and obj.get("evidence") and isinstance(obj.get("value"),list),"assessment requires explicit evidence and proposal scope")
        with self.db:
            self.db.execute("begin immediate");return self.append(obj)
    def enqueue(self,obj):
        require(obj.get("source") and obj.get("object_id") and obj.get("version") and "payload" in obj,"incomplete source envelope")
        key=digest([obj["source"],obj["object_id"],obj["version"]]);body=canonical(obj)
        with self.db:
            self.db.execute("begin immediate")
            old=self.db.execute("select body from queue where id=?",(key,)).fetchone()
            if old:require(old[0]==body,"source-version collision");return key
            self.db.execute("insert into queue(id,body,state) values(?,?,'pending')",(key,body))
        return key
    def drain_one(self,now=None):
        # Ingest source event and mark done in the same transaction, resumable on crash.
        now=time.time() if now is None else now
        with self.db:
            self.db.execute("begin immediate")
            row=self.db.execute("select id,body from queue where state='pending' and until<=? order by rowid limit 1",(now,)).fetchone()
            if not row:return False
            key,body=row;obj=json.loads(body)
            self.append({"id":"source:"+key,"kind":"untrusted_source","envelope":obj})
            self.db.execute("update queue set state='done',attempts=attempts+1 where id=?",(key,))
        return True
    def health(self):
        return {"tip":self.tip(),"queue":dict(self.db.execute("select state,count(*) from queue group by state")),"events":self.db.execute("select count(*) from events").fetchone()[0],"remote_collection_verified":False,"execution_permit":False}
def read(p):return json.loads(pathlib.Path(p).read_text(encoding="utf-8-sig"))
def main():
    a=argparse.ArgumentParser();a.add_argument("--db",required=True);s=a.add_subparsers(dest="cmd",required=True)
    p=s.add_parser("import");p.add_argument("manifest");p.add_argument("--anchor",required=True)
    p=s.add_parser("boot");p.add_argument("--anchor",required=True);p.add_argument("task")
    p=s.add_parser("verify");p.add_argument("--tip",required=True)
    p=s.add_parser("collect");p.add_argument("inbox");p.add_argument("--watch",action="store_true");p.add_argument("--interval",type=int,default=30)
    s.add_parser("health")
    o=a.parse_args();b=Brain(o.db)
    if o.cmd=="import":out={"tip":b.import_manifest(read(o.manifest),o.anchor),"execution_permit":False}
    elif o.cmd=="boot":out=b.boot(o.anchor,o.task)
    elif o.cmd=="verify":out={"tip":b.verify(o.tip)}
    elif o.cmd=="health":out=b.health()
    else:
        require(o.interval>=5,"polling interval too short")
        # Local inbox only; no remote connector credentials or implicit service installation.
        while True:
            errors=[]
            for p in sorted(pathlib.Path(o.inbox).glob("*.json")):
                try:b.enqueue(read(p))
                except (ValueError,KeyError,TypeError,OSError) as e:errors.append({"file":p.name,"error":type(e).__name__})
            while b.drain_one():pass
            out=dict(b.health(),local_errors=errors)
            if not o.watch:break
            print(canonical(out),flush=True);time.sleep(o.interval)
    print(json.dumps(out,ensure_ascii=False,indent=2))
if __name__=="__main__":main()
