import copy, tempfile, pathlib, json, time
from memory_engine import digest
from test_memory_engine import fixture
from brain_v9 import *
s=fixture()
for k in EXTRA:s["facts"].append(dict(s["facts"][0],id=k,title=k,component="association",source="test:"+k))
m=manifest(s,{"fixture":True});h=digest(m);checks={}
def ok(k,v):checks[k]=bool(v)
def reject(k,fn):
    try:fn()
    except (ValueError,sqlite3.IntegrityError):checks[k]=True
    else:checks[k]=False
with tempfile.TemporaryDirectory() as td:
    path=pathlib.Path(td)/"test.sqlite";b=Brain(path)
    tip=b.import_manifest(m,h);ok("idempotent",b.import_manifest(m,h)==tip)
    b.verify(tip);ok("external_tip",True)
    reject("wrong_tip",lambda:b.verify("bad"))
    reject("manifest_digest",lambda:b.import_manifest(m,"bad"))
    bad=copy.deepcopy(s);bad["documents"]*=2
    reject("duplicate_document",lambda:manifest(bad,{}))
    bad=copy.deepcopy(s);bad["documents"]=[]
    reject("document_removal",lambda:manifest(bad,{},m))
    bad=copy.deepcopy(s);bad["facts"]=bad["facts"][:-1]
    reject("four_facts_not_optional",lambda:manifest(bad,{}))
    bad=copy.deepcopy(s);bad["links"]=[]
    reject("edge_loss",lambda:manifest(bad,{},m))
    bad=copy.deepcopy(s);bad["facts"][0]["value"]=6
    reject("metric_collision",lambda:manifest(bad,{},m))
    x=b.boot(h,"Corrigir a segunda estrofe")
    ok("16_facts",len(x["facts"])==16 and len(x["obligations"])==16)
    ok("11_families",len(x["families"])==11)
    ok("implicit_harmony","harmonic_theory" in x["mandatory_task_anchors"])
    ok("scope_separation",next(f for f in x["facts"] if f["id"]=="ocr_record")["unit"]!=next(f for f in x["facts"] if f["id"]=="intro_margin")["unit"])
    ok("unknown_task",b.boot(h,"xyz")["gaps"]==["unknown_task"])
    ok("rank_cannot_remove",b.boot(h,"estrofe",["missing"])["obligations"]==x["obligations"])
    ok("ppr",ppr(["a","b","c"],[("a","uses","b"),("b","uses","c")],["a"])==["a","b","c"])
    ok("rrf",rrf(["a","b"],["b","c"])[0]=="b")
    head="a"*40
    p=dict(receipt=x["receipt"],ack=x["obligations"],families=x["families"],protected=x["protected"],production=False,player_changed=False,
      head=head,objective_id="music:section",relevant_code_sha="a"*64,dataset_sha="b"*64,method_id="m",parameters="{}",protocol_id="p",environment_id="cpu",seed="1",delta="new fixture")
    reject("omitted_ack",lambda:b.reserve_review(h,x["task"],dict(p,ack={}),head))
    reject("head",lambda:b.reserve_review(h,x["task"],dict(p,head="b"*40),head))
    reject("production",lambda:b.reserve_review(h,x["task"],dict(p,production=True),head))
    ok("review_no_grant",b.reserve_review(h,x["task"],p,head)["execution_permit"] is False)
    reject("stale_replay",lambda:b.reserve_review(h,x["task"],p,head))
    p["receipt"]=b.boot(h,x["task"])["receipt"]
    reject("atomic_repeat",lambda:b.reserve_review(h,x["task"],p,head))
    ok("new_proposal",b.assessment(dict(id="eval",kind="assessment",status="proposed",evidence=["test"],value=[6,9])))
    ok("old_assessment_preserved",b.boot(h,x["task"])["current"]["formal"]==[5,9])
    reject("fake_certification",lambda:b.assessment(dict(id="eval2",kind="assessment",status="verified",evidence=["test"],value=[9,9])))
    obj=dict(source="fixture",object_id="1",version="1",payload="untrusted text")
    key=b.enqueue(obj);ok("queue_replay",b.enqueue(obj)==key)
    reject("queue_collision",lambda:b.enqueue(dict(obj,payload="different")))
    b.db.close();b=Brain(path)
    ok("restart_queue",b.drain_one() and not b.drain_one())
    ok("queue_terminal",b.health()["queue"]=={"done":1})
    reject("append_only",lambda:b.db.execute("update events set body='{}'"))
    b.db.rollback()
    ok("protected_after_restart",b.boot(h,"retomar")["obligations"]==x["obligations"])
    times=[]
    for _ in range(100):
        t=time.perf_counter();z=b.boot(h,"estrofe");times.append((time.perf_counter()-t)*1000)
    ok("warm_boot_consistency",z["obligations"]==x["obligations"])
    b.db.close()
print("JABESMEMORY_V9_CORE "+json.dumps(dict(checks=checks,passed=sum(checks.values()),total=len(checks),warm_p95_ms=sorted(times)[94],scope="synthetic contract; no remote collection or authority")))
assert all(checks.values()),checks
