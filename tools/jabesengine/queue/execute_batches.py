"""Finite resumable test queue. No scheduler, network, agent model or arbitrary shell.
Each shard records real subprocess results in SQLite; re-run on same database
and same compiled binary to resume. Never re-run a terminal case batch."""
import argparse,hashlib,json,pathlib,sqlite3,subprocess,time
def main():
    p=argparse.ArgumentParser()
    p.add_argument("--dll",required=True);p.add_argument("--db",required=True);p.add_argument("--shard",type=int,required=True)
    args=p.parse_args()
    if not 0<=args.shard<4:raise ValueError("shard")
    dll=pathlib.Path(args.dll).resolve(strict=True)
    fingerprint=hashlib.sha256(dll.read_bytes()).hexdigest()
    db=sqlite3.connect(args.db,timeout=30)
    db.execute("create table if not exists meta(key text primary key,value text not null)")
    db.execute("create table if not exists tasks(start integer primary key,count integer,state text,receipt text)")
    identity=f"{fingerprint}:{args.shard}:4096:128"
    with db:
        prior=db.execute("select value from meta where key='identity'").fetchone()
        if prior and prior[0]!=identity:raise ValueError("queue binary/shard mismatch")
        db.execute("insert or ignore into meta values('identity',?)",(identity,))
        db.executemany("insert or ignore into tasks values(?,128,'pending',null)",[(s,) for s in range(args.shard*1024,(args.shard+1)*1024,128)])
        # An interrupted subprocess is not evidence; only the exclusive shard owner
        # may resume the local database. No remote sharing of the live DB.
        db.execute("update tasks set state='pending' where state='running'")
    while True:
        with db:
            task=db.execute("select start,count from tasks where state='pending' order by start limit 1").fetchone()
            if task is None:break
            db.execute("update tasks set state='running' where start=?",(task[0],))
        a,n=task;start=time.monotonic()
        try:
            proc=subprocess.run(["dotnet",str(dll),str(a),str(n)],capture_output=True,text=True,timeout=60)
            doc=json.loads(proc.stdout.strip())
            if doc["first"]!=a or doc["count"]!=n or not 0<=doc["passed"]<=n or len(doc["failures"])!=n-doc["passed"]:raise ValueError("receipt mismatch")
            ok=proc.returncode==0 and doc["passed"]==n
            receipt={"result":doc,"exit":proc.returncode,"elapsed":time.monotonic()-start}
        except Exception as e:
            ok=False;receipt={"error":type(e).__name__,"elapsed":time.monotonic()-start}
        with db:db.execute("update tasks set state=?,receipt=? where start=?",("done" if ok else "failed",json.dumps(receipt),a))
        print("BATCH_RECEIPT",a,ok,flush=True)
    rows=db.execute("select start,count,state,receipt from tasks order by start").fetchall()
    done=sum(n for _,n,state,_ in rows if state=="done")
    report={"shard":args.shard,"planned":sum(n for _,n,_,_ in rows),"passed":done,"batches":len(rows),"terminal":all(s in ("done","failed") for _,_,s,_ in rows),"synthetic":True,"acoustic_verified":False,"results":[{"start":a,"count":n,"state":s,"receipt":json.loads(r) if r else None} for a,n,s,r in rows]}
    pathlib.Path(args.db+".json").write_text(json.dumps(report,indent=2))
    print("JABESENGINE_BATCH_QUEUE",json.dumps({k:v for k,v in report.items() if k!="results"}))
    db.close()
    return 0 if done==1024 else 1
if __name__=="__main__":raise SystemExit(main())
