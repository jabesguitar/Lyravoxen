import copy,json,time
from memory_engine import *
def fixture():
    facts=[]
    for id in REQUIRED:
        val,unit,scope,note=1,"count",id,"evidence"
        if id=="ocr_record":val,unit=35.57859713354293,"x_realtime"
        if id=="ocr_repeat":val,unit=28.71503290678954,"x_realtime"
        if id=="intro_margin":val,unit=6,"approx_margin_ratio"
        if id=="harmonic_theory":val,unit,note="Chordotomy libsonare","capability","campo harmônico funções tonais dominante secundária"
        if id=="structure_dev":val,unit=[16,16],"complete_cases"
        if id=="structure_holdout":val,unit=[13,16],"complete_cases"
        if id=="mec_proposals":val,unit=[44,48],"proposals"
        if id=="certification":val,unit=[5,9],"formal_gates"
        facts.append(dict(id=id,component=id,title=id.replace("_"," "),value=val,unit=unit,scope=scope,stage="fixture",source="test:"+id,aliases="supervisão velocidade OCR" if id.startswith("ocr") else "",note=note))
    return dict(schema="jabesmemory-knowledge-v1",facts=facts,families=["family"+str(i) for i in range(11)],links=[["harmonic_theory","supports","structure_dev"],["ocr_record","distinct_from","intro_margin"]],documents=[{"id":"doc","title":"harmonia funcional","text":"acordes e introdução"}],protected=dict(player=True,r1_r2=True,production=False,lead_seconds=1,card_lines=[1,10]),current={"formal":[5,9],"base":"fixture"},source_scope={"fixture":True})
s=fixture();m=Memory(":memory:");start=time.perf_counter();sha=m.ingest(s);checks={}
def ok(name,x):checks[name]=bool(x)
def reject(name,fn):
    try:fn()
    except ValueError:checks[name]=True
    else:checks[name]=False
def mutate(id,key,v):
    x=copy.deepcopy(s);next(f for f in x["facts"] if f["id"]==id)[key]=v;return x
ok("idempotent",m.ingest(s)==sha and m.c.execute("select count(*) from search").fetchone()[0]==len(s["facts"])+1)
ok("accent_ocr",any(x["id"]=="ocr_record" for x in m.search(sha,"supervisao velocidade")))
ok("harmonic_search",any(x["id"]=="harmonic_theory" for x in m.search(sha,"campo harmonico dominante secundaria")))
ok("graph",any(x["id"]=="harmonic_theory" and x["related"] for x in m.search(sha,"harmonia funcional campo harmônico")))
ok("boot_always_complete",len(m.boot(sha,"unrelated")["facts"])==len(REQUIRED))
reject("6x_as_ocr",lambda:validate(mutate("ocr_record","value",6)))
reject("margin_as_speed",lambda:validate(mutate("intro_margin","unit","x_realtime")))
reject("harmonic_omission",lambda:validate(dict(s,facts=[f for f in s["facts"] if f["id"]!="harmonic_theory"])))
reject("harmonic_tools_omitted",lambda:validate(mutate("harmonic_theory","value","unknown")))
reject("holdout_as_development",lambda:validate(mutate("structure_holdout","scope","structure_dev")))
reject("changed_historical_scope",lambda:compare(s,mutate("ocr_record","scope","whole_engine")))
reject("changed_historical_number",lambda:compare(s,mutate("ocr_record","value",99)))
reject("lost_graph",lambda:compare(s,dict(s,links=[])))
reject("lost_family",lambda:validate(dict(s,families=s["families"][:-1])))
reject("changed_lead",lambda:validate(dict(s,protected=dict(s["protected"],lead_seconds=0))))
reject("fake_certification",lambda:validate(mutate("certification","value",[9,9])))
p=dict(snapshot_digest=digest(s),facts={f["id"]:digest(f) for f in s["facts"]},families=s["families"],protected=s["protected"],current=s["current"],new_hypothesis=True,delta="new test",production=False,player_changed=False)
ok("valid_plan_no_permission",check_plan(s,p)["execution_permit"] is False)
reject("stale_plan",lambda:check_plan(s,dict(p,snapshot_digest="old")))
reject("omitted_fact_in_plan",lambda:check_plan(s,dict(p,facts={})))
reject("repeat_without_hypothesis",lambda:check_plan(s,dict(p,new_hypothesis=False)))
reject("production",lambda:check_plan(s,dict(p,production=True)))
reject("player_changed",lambda:check_plan(s,dict(p,player_changed=True)))
elapsed=time.perf_counter()-start
start=time.perf_counter()
for i in range(1000):m.boot(sha,"campo harmônico supervisão")
report=dict(checks=checks,passed=sum(checks.values()),total=len(checks),test_seconds=elapsed,fixture_boots=1000,fixture_boot_seconds=time.perf_counter()-start,neural_model_tested=False)
print("JABESMEMORY_V8_TEST "+json.dumps(report))
assert all(checks.values())
