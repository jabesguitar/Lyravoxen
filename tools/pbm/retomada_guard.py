"""PBM continuity preflight. Independent deterministic check; not a chat agent.
Only reads historical CI via gh, never starts workflows or changes production.
Use: python tools/pbm/retomada_guard.py --live --plan plan.json
"""
import argparse, json, math, pathlib, re, subprocess, sys

REPO="jabesguitar/Lyravoxen"
SOURCES={
 "visual_record":(50548413259,155971757578,"V249_BENCH"),
 "visual_repeat":(50672407270,156359245988,"V249_BENCH"),
 "app":(50701458653,156451061618,"V180_RESULT"),
 "partial":(50701458653,156451061618,"V288_PARTIAL"),
 "mec":(50670566137,156353428982,"V301_CTC"),
 "structure":(50715568717,156495810520,"V336_GATE"),
 "holdout":(50716231437,156497926516,"V337_GATE"),
}
REQUIRED={"master","latest_checkpoint","route_map","repo_index","terminal_logs","integration_inventory"}
def require(ok,reason):
    if not ok: raise ValueError(reason)
def gh(*args):
    return subprocess.run(["gh",*args,"--repo",REPO],check=True,capture_output=True,text=True,timeout=120).stdout
def read_record(raw,marker):
    for line in reversed(raw.splitlines()):
        m=re.search(r"\b"+re.escape(marker)+r" (\{.*\})",line)
        if m:
            try:return json.loads(m.group(1))
            except json.JSONDecodeError:pass
    raise ValueError("missing terminal record: "+marker)
def live():
    cache={}; out={}
    for key,(run,job,marker) in SOURCES.items():
        if job not in cache:
            status=json.loads(gh("run","view",str(run),"--json","status,conclusion,jobs"))
            require(status["status"]=="completed" and status["conclusion"]=="success",f"run not successful: {run}")
            require(any(j["databaseId"]==job and j["conclusion"]=="success" for j in status["jobs"]),f"job not successful: {job}")
            cache[job]=gh("run","view","--job",str(job),"--log")
        out[key]=read_record(cache[job],marker)
    return out
def check_evidence(e):
    for key in ("visual_record","visual_repeat"):
        v=e[key]; row=next(x for x in v["variants"] if x["batch"]==16 and x["workers"]==2)
        expected=35.57859713354293 if key=="visual_record" else 28.71503290678954
        require(v["synthetic"] and v["source_duration"]==18 and row["frames"]==72 and row["cards"]==6 and math.isclose(row["throughput"],expected,rel_tol=1e-7),key+" evidence changed")
    require(e["app"]["passed"]==223 and e["app"]["failed"]==0 and e["partial"]["passed"]==27 and e["partial"]["total"]==27,"V324 baseline missing")
    require(e["mec"]["baseline"]==44 and e["mec"]["total"]==44,"MEC historical coverage lost")
    for key,n in (("structure",16),("holdout",13)):
        v=e[key];require(v["complete"]==n and v["negative_rejected"]==16 and v["wrong"]==0 and v["errors"]==0 and v["projectionAuthority"] is False and v["independent_song_truth"] is False,key+" scope or result changed")
    return {"visual_18s_record_x":35.57859713354293,"visual_18s_repeat_x":28.71503290678954,"windows_controls":250,"mec_proposals":[44,48],"structure_development":[16,16],"structure_same_pair_holdout":[13,16],"independent_certification":"not established by these logs"}
def check_plan(p):
    require(isinstance(p,dict),"missing plan")
    refs=p.get("sources",{})
    require(REQUIRED<=set(refs) and all(isinstance(refs[k],str) and refs[k].strip() for k in REQUIRED),"incomplete source receipts")
    require(p.get("player_preserved") is True and p.get("production") is False,"protected player/production")
    require(p.get("lab_150_is_field_failure") is False,"lab error is not field evidence")
    require(p.get("repeat_blocked_probe") is False,"blocked probe may not be repeated in this gate")
    require(p.get("new_hypothesis") is True and isinstance(p.get("delta"),str) and p["delta"].strip(),"missing concrete delta")
    require(p.get("historical_controls")==250,"lost integrated baseline")
    require(p.get("structure_baseline")==[16,16] and p.get("holdout_baseline")==[13,16],"lost structural baseline")
    require(p.get("mec_baseline")==[44,48],"lost temporal baseline")
    require(p.get("certification_claim")==[5,9],"certification change requires independent adjudication outside this gate")
    return "PLAN_CONTRACT_OK (source receipt text is not proof of private-source access)"
def self_test():
    p={"sources":{k:"fixture receipt" for k in REQUIRED},"player_preserved":True,"production":False,"lab_150_is_field_failure":False,"repeat_blocked_probe":False,"new_hypothesis":True,"delta":"fixture candidate","historical_controls":250,"structure_baseline":[16,16],"holdout_baseline":[13,16],"mec_baseline":[44,48],"certification_claim":[5,9]}
    check_plan(p); count=1
    for key,val in [("sources",{}),("player_preserved",False),("production",True),("lab_150_is_field_failure",True),("repeat_blocked_probe",True),("new_hypothesis",False),("delta",""),("historical_controls",249),("structure_baseline",[13,16]),("holdout_baseline",[16,16]),("mec_baseline",[43,48]),("certification_claim",[6,9])]:
        try:check_plan(dict(p,**{key:val}))
        except ValueError:count+=1
        else:raise AssertionError("guard accepted "+key)
    print("PBM_SELF_TEST",count)
def main():
    a=argparse.ArgumentParser();a.add_argument("--live",action="store_true");a.add_argument("--self-test",action="store_true");a.add_argument("--plan",type=pathlib.Path)
    o=a.parse_args();require(o.live or o.self_test,"select audit mode")
    if o.self_test:self_test()
    if o.live:print("PBM_LIVE_EVIDENCE "+json.dumps(check_evidence(live())))
    if o.plan:print(check_plan(json.loads(o.plan.read_text(encoding="utf-8"))))
    else:print("NO_EXECUTION_PERMIT: no candidate plan supplied")
if __name__=="__main__":
    try:main()
    except Exception as exc:sys.exit("PBM_BLOCKED: "+str(exc))
